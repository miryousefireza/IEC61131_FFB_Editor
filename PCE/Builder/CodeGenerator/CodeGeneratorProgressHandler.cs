using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Progress;

namespace DXS.PCE.Builder.CodeGenerator
{
    public enum States
    {
        Cleaning,
        CompilingPPC,
        CompilingX86,
        CompilingX86Simulation,
        Linking
    }
    static class CodeGeneratorProgressManager
    {
        static private long buildPortion;
        static private long buildTempCounter;
        static private bool progressFinished;
        static private int updateMessageCount;
        static private ProgressForm compileProgressForm;
        static private int fileCount;
        static private long portion;
        static private long tempCounter;
        static private FileStream processOutputLogFile;
        static private StreamWriter processOutputLogger;
        static private FileStream errorFile;
        static private StreamWriter errStream;
        static private States state;
        static private bool initializationStatus;
        static private bool everyThingIsOk;
        private const int countOfMessagesInBatchFile = 3;
        private const int numberOfTaskValueParts = 3;
        static private int taskProgressBaseValueForCompiling;
        static private int taskProgressBaseValueForLinking;
        static private bool canceled;

        static bool topLevelState;
        static bool frmBuildVisibility;

        public static void HideBuildProgressForm()
        {
            if (compileProgressForm == null)
                return;
            topLevelState = compileProgressForm.TopLevel;
            frmBuildVisibility = compileProgressForm.Visible;
            compileProgressForm.TopLevel = false;
            compileProgressForm.Hide();

        }
        public static void RestoreBuildProgressForm()
        {
            if (compileProgressForm != null)
            {
                compileProgressForm.TopLevel = topLevelState;
                compileProgressForm.Visible = frmBuildVisibility;
            }

        }


        static CodeGeneratorProgressManager()
        {
            
            EveryThingIsOk = true;
            progressFinished = false;
            updateMessageCount = 0;
            fileCount = 0;
            portion = 0;
            tempCounter = 0;
            buildPortion = 0;
            buildTempCounter = 0;
            state = States.Cleaning;
            taskProgressBaseValueForLinking = 0;
            taskProgressBaseValueForCompiling = 0;
        }

        private static void CancelEventHandler()
        {
            if (DialogManager.ShowQuestion("Are you sure you want to cancel build operation?", "Cancel Build Conformation") == DialogResult.Yes)
            {
                canceled = true;
                compileProgressForm.SubTaskText = "Canceling, please wait ...";
                compileProgressForm.MessageText = "";
                compileProgressForm.Refresh();
                Application.DoEvents();

                Cursor pcursor = MainManager.Cursor;
                MainManager.Cursor = Cursors.WaitCursor;

                CodeGenerator.CancelBuildThread();
                //if (CodeGenerator.BuildThread.IsAlive)
                //    CodeGenerator.BuildThread.Resume();
                MainManager.Cursor = pcursor;
                
            }
        }

        public static bool EveryThingIsOk
        {
            get { return everyThingIsOk; }
            set { everyThingIsOk = value; }
        }
        private static  void closeLogFiles()
        {
            
            processOutputLogger.Close();
            processOutputLogFile.Close();
            errStream.Close();
            errorFile.Close();
        }
        private static void updateProgressCompilingX86SimulationCase(string processOutput)
        {
            if (processOutput.Contains(".cpp"))
            {
                if (portion >= 1)
                {
                    if (compileProgressForm.SubTaskValue + (int)portion < 100)
                    {
                        compileProgressForm.SubTaskValue +=
                        (int)portion;
                    }
                }
                else
                {
                    if ((int)tempCounter == 0)
                    {
                        compileProgressForm.SubTaskValue++;
                        tempCounter = portion!=0? 1/portion : 1;
                    }
                    else
                    {
                        tempCounter--;
                    }
                }
                compileProgressForm.TaskValue = taskProgressBaseValueForCompiling + 
                    (compileProgressForm.SubTaskValue / numberOfTaskValueParts);

            }
            else if (processOutput.Contains("lib \"/OUT:"))
            {
                compileProgressForm.SubTaskValue = 90;
            }
            else if (processOutput.Equals("endOfCommon"))
            {
                compileProgressForm.SubTaskValue = 100;
                state = States.Linking;
                taskProgressBaseValueForLinking = compileProgressForm.TaskValue;
            }
        }
        private static void updateProgressCompilingX86Case(string processOutput)
        {
            if (processOutput.Contains("qcc -Vgcc_ntox86 -c -Wc"))
            {
                if (portion >= 1)
                {
                    if (compileProgressForm.SubTaskValue + (int)portion < 100)
                    {
                        compileProgressForm.SubTaskValue +=
                        (int)portion;
                    }
                    

                }
                else
                {
                    if ((int)tempCounter == 0)
                    {
                        compileProgressForm.SubTaskValue++;
                        if (portion > 0)//ke
                            tempCounter = 1 / portion;
                        else//ke
                            tempCounter = 1;//ke
                    }
                    else
                    {
                        tempCounter--;
                    }
                }
                compileProgressForm.TaskValue = taskProgressBaseValueForCompiling +
                    (compileProgressForm.SubTaskValue / numberOfTaskValueParts);

            }
            else if (processOutput.Contains("cd x86simulation"))
            {
                state = States.CompilingX86Simulation;
                compileProgressForm.SubTaskValue = 55;
            }
        }
        private static void updateProgressCompilingPPCCase(string processOutput)
        {
            try
            {
                if (processOutput.Contains("qcc -Vgcc_ntoppc -c  -Wc"))
                {
                    if (portion >= 1)
                    {
                        if (compileProgressForm.SubTaskValue + (int)portion < 100)
                        {
                            compileProgressForm.SubTaskValue +=
                            (int)portion;
                        }

                    }
                    else
                    {
                        if ((int)tempCounter == 0)
                        {
                            compileProgressForm.SubTaskValue++;
                            if (portion != 0)//ke
                                tempCounter = 1 / portion;
                            else//ke
                                tempCounter = 1;//ke
                        }
                        else
                        {
                            tempCounter--;
                        }
                    }
                }
                else if (processOutput.Contains("make -j 1 -Cx86 -fMakefile all"))
                {
                    state = States.CompilingX86;
                    compileProgressForm.SubTaskValue = 30;
                }
                compileProgressForm.TaskValue = taskProgressBaseValueForCompiling +
                        (compileProgressForm.SubTaskValue / numberOfTaskValueParts);
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }
        private static void updateProgressCleaningCase(string processOutput)
        {
            if (processOutput.Contains("make -j 1 -Cx86 -fMakefile clean"))
            {
                compileProgressForm.SubTaskValue = 2;
            }
            else if (processOutput.Contains("make all"))
            {
                compileProgressForm.SubTaskValue = 5;
                state = States.CompilingPPC;
            }
            compileProgressForm.TaskValue = taskProgressBaseValueForCompiling +
                    (compileProgressForm.SubTaskValue / numberOfTaskValueParts);
        }
        private static void updateProgressLinkingCase(string processOutput)
        {
            if(processOutput.Equals("updateProgress"))
            {
                if (buildPortion >= 1)
                {
                    if(compileProgressForm.SubTaskValue + (int)buildPortion < 100)
                    {
                        compileProgressForm.SubTaskValue +=
                        (int)buildPortion;
                    }
                   
                }
                else
                {
                    if ((int)buildTempCounter == 0)
                    {
                        compileProgressForm.SubTaskValue++;
                        if (buildPortion == 0)
                            buildPortion++;
                        buildTempCounter = 1 / buildPortion;
                    }
                    else
                    {
                        buildTempCounter--;
                    }
                }
                updateMessageCount--;
                if(updateMessageCount <= 0 )
                {
                    compileProgressForm.SubTaskValue = 100;
                    compileProgressForm.TaskValue = 100;
                    return;
                }
                if (compileProgressForm.TaskValue + (compileProgressForm.SubTaskValue / numberOfTaskValueParts) < 100)
                {
                    compileProgressForm.TaskValue = taskProgressBaseValueForLinking + 
                        (compileProgressForm.SubTaskValue / numberOfTaskValueParts);
                }
            }
        }
        private static int getFileCounts(string addr, string pattern)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(addr);
            return directoryInfo.GetFiles(pattern).Length;
        }
        static public void updateProgressForm(string processOutput)
        {
            try
            {
                string message = "";
                if (!canceled && compileProgressForm!=null)
                {
                    if (!compileProgressForm.Disposing)
                    {
                        switch (state)
                        {
                            case States.Cleaning:
                                message = "Cleaning...\n";
                                updateProgressCleaningCase(processOutput);
                                break;
                            case States.CompilingPPC:
                                message = "Compiling For PPC...\n";
                                updateProgressCompilingPPCCase(processOutput);
                                break;
                            case States.CompilingX86:
                                message = "Compiling For X86...\n";
                                updateProgressCompilingX86Case(processOutput);
                                break;
                            case States.CompilingX86Simulation:
                                message = "Compiling For X86Simulation...\n";
                                updateProgressCompilingX86SimulationCase(processOutput);
                                break;
                            case States.Linking:
                                message = "Linking...\n";
                                updateProgressLinkingCase(processOutput);
                                break;
                            default:
                                break;
                        }
                        compileProgressForm.SubTaskText = message;

                        compileProgressForm.MessageText = "Compiling... ";// processOutput;
                        compileProgressForm.Update();
                        Application.DoEvents();
                        if (compileProgressForm.TaskValue >= 100)
                        {
                            progressFinished = true;
                            compileProgressForm.Close();
                        }
                        if (compileProgressForm.SubTaskValue >= 100)
                        {
                            compileProgressForm.SubTaskValue = 0;
                            //                    waitHandle.Set();//wake it up- process will live the show() method
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        private static void initializeLogFiles()
        {
            processOutputLogFile = new FileStream("messages.txt",
                                  FileMode.Create,
                                  FileAccess.ReadWrite);
            processOutputLogger = new StreamWriter(processOutputLogFile);
            errorFile = new FileStream("errorFile.txt", FileMode.Create
                , FileAccess.ReadWrite);
            errStream = new StreamWriter(errorFile);
            initializationStatus = true;
        }
        public static bool initializeFilesToBeCompiledPath(string cpath)
        {
            var externalFilePath = Path.Combine(MainManager.CurrentProject.FullPath, "External");
            if (!Directory.Exists(externalFilePath))
            {
                Directory.CreateDirectory(externalFilePath);
            }
        //    CodeGenerator.CopyFolder(externalFilePath, cpath);
            fileCount = getFileCounts(cpath, "*.cpp");
            if (fileCount == 0)
                return true;// false;
            portion = 25 / fileCount;
            tempCounter = fileCount / 25;

            return true;
        }

        public static void Show()
        {
            compileProgressForm.TopMost = true;
            compileProgressForm.Show(MainFormNew.Instance);
        }

        public static DialogResult showDialog()
        {
            compileProgressForm.TopMost = true;
            return compileProgressForm.ShowDialog(MainFormNew.Instance);
        }
        public static void logErrors(string data)
        {
            errStream.WriteLine(data);
            errStream.Flush();
        }
        public static void logStandardOutputMessages(string processOutput)
        {
            processOutputLogger.WriteLine(processOutput);
            processOutputLogger.Flush();
        }
        public static bool ProgressBarIsVisislbe
        {
            get { return compileProgressForm != null && compileProgressForm.Visible; }
        }
        public static void initialize()
        {
            canceled = false;
            taskProgressBaseValueForLinking = 0;
            taskProgressBaseValueForCompiling = 0;
            
            compileProgressForm = new ProgressForm();
            compileProgressForm.canceled += new ProgressForm.cancelDelegate(CancelEventHandler);
            compileProgressForm.Text = "Build Progress";
//            compileProgressForm.terminateTask += handleDisposeEvent;
            compileProgressForm.TaskMax = 100;
            compileProgressForm.SubTaskMax = 100;
            compileProgressForm.SubTaskValue = 0;
            compileProgressForm.SubTaskValue = 0;
            updateMessageCount = 0;
            progressFinished = false;
            EveryThingIsOk = true;
            fileCount = 0;
            portion = 0;
            tempCounter = 0;
            buildPortion = 0;
            buildTempCounter = 0;
            state = States.Cleaning;
            if(initializationStatus)
            {
                closeLogFiles();
                initializationStatus = false;
            }
//            initializeLogFiles();
        }
//        public void errorHandler()
//        {
////            if (!compileProgressForm.Disposing)
////            {
////                compileProgressForm.Close();
////            }
////            EveryThingIsOk = false; 
//            MainManager.WriteError("Building error : some error occured during compile process");
//        }
        public static bool closed()
        {
            return compileProgressForm.Disposing;
        }
//        private void handleDisposeEvent(object sender, EventArgs e)
//        {
//            if (!progressFinished)
//            {
//                EveryThingIsOk = false;
//            }
//        }
        public static void initializeForBuild(int inputPouCount)
        {
            updateMessageCount = inputPouCount * countOfMessagesInBatchFile;
            buildTempCounter = (inputPouCount * countOfMessagesInBatchFile) / 100;
            if(inputPouCount == 0)
            {
                progressFinished = true;
                compileProgressForm.TaskValue = 100;
                Application.DoEvents();
                compileProgressForm.Close();
                return;
            }
            buildPortion = 100 / (inputPouCount * countOfMessagesInBatchFile);
        }
        public static void CloseProgressDialog()
        {
            try
            {
                if (!compileProgressForm.Disposing && compileProgressForm.IsHandleCreated)
                {
                    compileProgressForm.Close();
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static void updateForPouCompile(string pouName)
        {
            if (!canceled)
            {
                tempCounter--;
                if (compileProgressForm.SubTaskValue + (int) portion >= 100 || tempCounter == 0)
                {
                    compileProgressForm.SubTaskValue = 100;
                }
                else
                {
                    compileProgressForm.SubTaskValue += (int) portion;
                }
                compileProgressForm.TaskValue = compileProgressForm.SubTaskValue/numberOfTaskValueParts;
                compileProgressForm.SubTaskText = "Generating Code for " + pouName;
                Application.DoEvents();
                //this job has been finished
                if (tempCounter == 0)
                {
                    compileProgressForm.SubTaskValue = 0;
                    taskProgressBaseValueForCompiling = compileProgressForm.TaskValue;
                }
            }
            
        }

        public static void initializeForPouCompile(int pouCount)
        {
            tempCounter = pouCount;
            if(pouCount != 0)
            {
                portion = 100 / pouCount;
            }
            else
            {
                taskProgressBaseValueForCompiling = 100/numberOfTaskValueParts;
            }
        }
    }
}
