using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DXS.PCE.Builder.BuildOptimizer;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.FFD;
using DXS.PCE.Main;
using DXS.PCE.Main.CheckProject;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Preferences;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning;
using Version = DXS.PCE.Versioning;
using Antlr.StringTemplate;

namespace DXS.PCE.Builder.CodeGenerator
{
    public static class CodeGenerator
    {
        #region Private Fields

        private const string CommonDirectory = "ZCommon";

        private const string OutCommonDirectory = "Common";


        #endregion

        #region Static Fields

        private static ErrorElementCollection errorList;
        private static bool lastBuildResult = true;
        private static List<string> includeFilePaths; //for compiling ExternalUnits
        private static bool buildProcessValidity = true;
        private static Thread buildThread;
        private static Hashtable csBuiltVersions;
        private static bool justForTest;
        private static bool PouBuilt;
        private static bool shouldCancelBuildThread;
        public static int tmpFileIndex;

        static List<FbdFunctionBlock> toBeLinkedForPpc;
        static List<FbdFunctionBlock> toBeLinkedForX86;
        static List<FbdFunctionBlock> toBeLinkedForSimulation;
        static List<FbdFunctionBlock> changedFlexibles;
        static List<string> changedFlexibleBlockNames;
        static List<string> changedBlockPouDDItemIDs;

        internal static ReaderWriterLockSlim FfbBaseCodeGeneratorParametersReadWriteLock = new ReaderWriterLockSlim();

        #endregion

        #region Static Properties

        public static bool LastBuildResult
        {
            get { return lastBuildResult; }
        }
       
        public static bool BuildProcessValidity
        {
            get { return buildProcessValidity; }
            set { buildProcessValidity = value; }
        }

        public static Thread BuildThread
        {
            get { return buildThread; }
        }

        internal static string OutputPathCPP
        {
            get { return MainManager.CurrentProject.OutputPathCPP; }
        }

        internal static string CommonFolderPath
        {
            get
            {
                string cpath = OutputPathCPP + @"\" + CommonDirectory;
                return cpath;
            }
        }

        internal static string OutputPathCS
        {
            get { return MainManager.CurrentProject.OutputPathCS; }
        }

        public static bool ShouldCancelBuildThread
        {
            get { return shouldCancelBuildThread; }
            set { shouldCancelBuildThread = value; }
        }

        internal static string CurrentBuildBachSubject = "";

        public static TimeSpan TotalCommonProcessTime { get; set; }

        public static TimeSpan TotalBuildPouTime { get; set; }

        public static bool BuildSimulation { get; set; }
        
        public static bool BuildDevice { get; set; }
        
        public static bool CheckWholeProject { get; set; }
        
        private static bool WaitForBuildCommonOnThread { get; set; }

        #endregion

        #region Methods

        public static DialogResult ShowMessageBox(string message, string caption, MessageBoxButtons messageBoxButtons)
        {
            var checkProgressFormState = ProjectProgressManager.IsCheckProgressVisisble;
            if (ProjectProgressManager.IsCheckProgressVisisble)
                ProjectProgressManager.HideProgressForm();
            CodeGeneratorProgressManager.HideBuildProgressForm();
            var res = DialogManager.Show(message, caption, messageBoxButtons);
            CodeGeneratorProgressManager.RestoreBuildProgressForm();
            if (checkProgressFormState )
                ProjectProgressManager.RestoreProgressForm();
            return res;
        }

        public static void DeleteDirectory(string path)
        {
            if (!Directory.Exists(path))
                return;
            foreach (string file in Directory.GetFiles(path))
                try
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                    //if(file.EndsWi6th("FFB.dll"))
                    //    MainManager.WriteError("salam");
                    File.Delete(file);
                }
                catch (Exception)
                {
                    string tmpFile = file + tmpFileIndex++ + ".tmp";
                    while (File.Exists(tmpFile))
                        tmpFile = file + tmpFileIndex++ + ".tmp";
                    File.Move(file, tmpFile);
                }

            foreach (string dir in Directory.GetDirectories(path))
                try
                {
                    //                    Directory.SetAccessControl(dir, new System.Security.AccessControl.DirectorySecurity(y.Normal);
                    MainManager.WriteInfo("Deleting Directory \"" + dir + "\"");
                    DeleteDirectory(dir);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            try
            {
                Directory.Delete(path);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            Thread.Sleep(100);
        }

        internal static void CopyFolder(string sourceDir, string destDir)
        {
            string[] files = Directory.GetFiles(sourceDir);
            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);
            foreach (string file in files)
            {
                try
                {
                    if (destDir.Substring(destDir.Length - 1) != @"\")
                        destDir += @"\";
                    string DestFilePath = destDir + Path.GetFileName(file);
                    if (File.Exists(DestFilePath))
                    {
                        var sourceFileLastModificationTime = File.GetLastWriteTime(file);

                        const FileAttributes fa = FileAttributes.Normal;
                        if (!File.GetLastWriteTime(DestFilePath).Equals(sourceFileLastModificationTime))
                        {
                            File.SetAttributes(DestFilePath, fa);
                            File.Delete(DestFilePath);
                        }
                        else
                        {
                            File.SetAttributes(DestFilePath, FileAttributes.Normal);
                            continue;
                        }
                    }
                    File.Copy(file, DestFilePath, true);
                    File.SetAttributes(DestFilePath, FileAttributes.Normal);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }


            string[] directories = Directory.GetDirectories(sourceDir);
            if (destDir.Substring(destDir.Length - 1) != @"\")
                destDir += @"\";
            foreach (string dir in directories)
            {
                string s = dir.Substring(dir.LastIndexOf(@"\") + 1, dir.Length - (dir.LastIndexOf(@"\") + 1));

                string copDir = destDir + s;
                if (!Directory.Exists(copDir))
                    Directory.CreateDirectory(copDir);

                CopyFolder(dir, destDir + s);
            }
        }

        private static string getC_Sharp_Code(bool pAddVariableDeclarationCode, PouBase pou, string instanceCode,
                                              IDictionary<string, string> pouCode)
        {
            //            string baseClasssName = bodytype.ToString()+"Base";
            const string baseClasssName = "POUBaseRun";

            string Code = "using System;\r\n";
            Code += "using System.Collections;\r\n";
            Code += "using System.Collections.Generic;\r\n";
            Code += "using PouBaseRun;\r\n";
            Code += pouCode["Header"];
            Code += "namespace PouBaseRun\r\n";
            Code += "{\r\n";
            if (pouCode.ContainsKey("extern"))
                Code += pouCode["extern"];
            Code += "public class " + pou.SingleName + "Class : " + baseClasssName + " //, DXS.DAL.INode \r\n";
            Code += "{\r\n";
            if (pouCode.ContainsKey("TypeDeclaration"))
                Code += pouCode["TypeDeclaration"];
            if (pAddVariableDeclarationCode && pouCode.ContainsKey("VariableDeclaration"))
                Code += pouCode["VariableDeclaration"];
            Code += "//Function instances\r\n";
            Code += instanceCode;
            Code += pouCode["constructor"];
            if (pouCode.ContainsKey("StructureInit"))
                Code += pouCode["StructureInit"];
            //            Code += "}\r\n}\r\n ";
            return Code;
        }

        public static bool IsRebuild { get; set; }
        public static bool BuildProject(CSharpBuilder cshBuilder, out string[] sourcesStr, ErrorElementCollection errors,bool pIsRebuild = false)
        {
            bool compiledProject = true;
            bool allRight = true;
            IsRebuild = pIsRebuild;
            errorList = errors;
            PouBuilt = false;
            bool result;
            ShouldCancelBuildThread = false;
            var sources = new ArrayList();
            var lineNumbers = new Hashtable();
            if (!Directory.Exists(OutputPathCS))
                Directory.CreateDirectory(OutputPathCS);
            if (!Directory.Exists(OutputPathCPP))
                Directory.CreateDirectory(OutputPathCPP);

            foreach (PouBase pou in BlockDepository.Instance.DefaultDevicePous)
                if (!pou.IsBasic)
                {
                    // New Added 
                    string instanceCode = "";
                    string ActionRunCode = "";
                    string TransitionCheckCode = "";
                    int index = 0;
                    string POUOutputCSFolder = OutputPathCS; //ke851205 +pou.Name + @"\";
                    if (!Directory.Exists(POUOutputCSFolder))
                        Directory.CreateDirectory(POUOutputCSFolder);

                    #region SFC actions and transitions code generation

                    if (pou.Body is BodySFC)
                    {
                        ActionRunCode += "public override void RunActiveAction(int index){\r\n";
                        ActionRunCode += "switch (index){\r\n";
                        Dictionary<string, string> l;
                        ((BodySFC)pou.Body).SfcCompiler.Compile(errors, out l);
                        foreach (SFCAction action in pou.Actions)
                        {
                            Dictionary<string, string> generatedCode;
                            var Pos = new Position(0, 0, 0);
                            action.Body.CodeMapping.Clear();
                            compiledProject &= action.Body.Compile(action, null, out generatedCode, ref Pos);
                            if (compiledProject)
                            {
                                ActionRunCode += "case " + index + ":\r\n";
                                instanceCode += generatedCode["FunctionInst"] + "\r\n";
                                if (action.Body is BodyLD)
                                {
                                    ActionRunCode += "int CurRungNo =  0;\r\n";
                                    ActionRunCode += "int NextRungNo = 0;\r\n";
                                    ActionRunCode += "bool State = false;\r\n";
                                    ActionRunCode += "bool RungsFinished = false;\r\n";
                                }
                                else if (action.Body is BodyIL)
                                {
                                    ActionRunCode += "//Accumulator\r\n";
                                    ActionRunCode += "object Accumulator = null;\r\n";
                                    ActionRunCode += "object tempAcc;\r\n";
                                    ActionRunCode += "Stack<object> stack1 = new Stack<object>(); \r\n";
                                }
                                var ActionStr = new StringList { Text = ActionRunCode };
                                foreach (Mapping map in action.Body.CodeMapping)
                                {
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += ActionStr.Count + 1;
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += ActionStr.Count + 1;
                                }
                                ActionRunCode += generatedCode["Run"];
                                ActionRunCode += "break; \r\n";
                                index++;
                            }
                            else
                                allRight = false;
                        }
                        ActionRunCode += "}\r\n";
                        ActionRunCode += "}\r\n";
                        index = 0;
                        //LineNumber = 0;
                        TransitionCheckCode += " public override bool CheckTransitionCondition(int index){\r\n";
                        TransitionCheckCode += "switch (index){\r\n";

                        //                                    foreach (Transition transition in pou.Transitions)
                        foreach (TransitionR t in ((BodySFC)pou.Body).SfcCompiler.TransitionList)
                        {
                            var Pos = new Position(0, 0, 0);
                            const string negateStr = "";
                            if (t.Condition.ToUpper() == "TRUE" || t.Condition.ToUpper() == "FALSE")
                            {
                                TransitionCheckCode += "case " + index++ /*t.TransitionIndex /*index*/+ ":\r\n";
                                TransitionCheckCode += " return " + t.NegateStr + t.Condition.ToLower() + ";\r\n";
                                index++;
                                continue;
                            }
                            Transition transition = pou.Transitions[t.Condition];
                            if (t.IsBooleanTransition || transition == null)
                            {
                                TransitionCheckCode += "case " + index + ":\r\n";
                                TransitionCheckCode += "return " + negateStr + t.Condition + ":\r\n";

                                continue;
                            }
                            transition.Body.CodeMapping.Clear();
                            Dictionary<string, string> generatedCode;
                            compiledProject &= transition.Body.Compile(transition, null, out generatedCode, ref Pos);
                            if (compiledProject)
                            {
                                TransitionCheckCode += "case " + index + ":\r\n";
                                instanceCode += generatedCode["FunctionInst"] + "\r\n";
                                if (transition.Body is BodyLD)
                                {
                                    TransitionCheckCode += "int CurRungNo =  0;\r\n";
                                    TransitionCheckCode += "int NextRungNo = 0;\r\n";
                                    TransitionCheckCode += "bool State = false;\r\n";
                                    TransitionCheckCode += "bool RungsFinished = false;\r\n";
                                }
                                if (transition.Body is BodyIL)
                                {
                                    TransitionCheckCode += "//Accumulator\r\n";
                                    TransitionCheckCode += "object Accumulator = null;\r\n";
                                    TransitionCheckCode += "object tempAcc;\r\n";
                                    TransitionCheckCode += "Stack<object> stack1 = new Stack<object>(); \r\n";
                                }
                                var TransitionStr = new StringList { Text = TransitionCheckCode };
                                foreach (Mapping map in transition.Body.CodeMapping)
                                {
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo +=
                                        TransitionStr.Count + 1;
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo +=
                                        TransitionStr.Count +
                                        1;
                                }
                                TransitionCheckCode +=
                                    generatedCode["Run"].Replace("return", "return " + transition.Name);
                                TransitionCheckCode += "return " + transition.Name + ";\r\n";
                                TransitionCheckCode += "break; \r\n";
                            }
                            index++;
                        }
                        //                                    TransitionCheckCode += "default: return true;";
                        TransitionCheckCode += "}\r\n";

                        TransitionCheckCode += "return true;\r\n}\r\n";
                    }

                    #endregion

                    Dictionary<string, string> pouCode;

                    var bodyPos = new Position(0, 0, 0);
                    pou.Body.CodeMapping.Clear();
                    compiledProject &= pou.Body.Compile(pou, errorList, out pouCode, ref bodyPos);

                    if (compiledProject)
                    {
                        if (pou.Body is BodySFC)
                        {
                            string Code = "using System;\r\n";
                            Code += "using System.Collections;\r\n";
                            Code += "using System.Collections.Generic;\r\n";
                            Code += "using POUBaseRun;\r\n";
                            Code += pouCode["Header"];
                            Code += "namespace POUBaseRun\r\n";
                            Code += "{\r\n";
                            Code += pouCode["extern"];
                            Code += "public class " + pou.SingleName + "Class : SFCBase //, DXS.DAL.INode \r\n";
                            Code += "{\r\n";
                            Code += pouCode["VariableDeclaration"];
                            Code += "//Function instances\r\n";
                            Code += instanceCode;
                            Code += pouCode["constructor"];
                            Code += pouCode["VariableInit"];
                            Code += pouCode["StructureInit"];

                            var CodeStr = new StringList { Text = Code };
                            foreach (Transition transition in pou.Transitions)
                            {
                                foreach (Mapping map in transition.Body.CodeMapping)
                                {
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += CodeStr.Count;
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += CodeStr.Count;
                                }
                            }
                            Code += TransitionCheckCode;
                            CodeStr = new StringList { Text = Code };
                            foreach (SFCAction action in pou.Actions)
                            {
                                foreach (Mapping map in action.Body.CodeMapping)
                                {
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += CodeStr.Count;
                                    ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += CodeStr.Count;
                                }
                            }
                            Code += ActionRunCode;
                            Code += pouCode["SnapIn"] + "\r\n";
                            Code += pouCode["SnapOut"] + "\r\n";
                            Code += "}\r\n}\r\n ";
                            sources.Add(Code);
                            StreamWriter sw = File.CreateText(POUOutputCSFolder + pou.SingleName + ".CS");
                            sw.Write(Code);
                            sw.Close();
                        }
                        else if (pou.Body is BodyFbd)
                        {
                            //instanceCode += pouCode["FunctionInst"];
                            string Code = getC_Sharp_Code(true, pou, instanceCode, pouCode);
                            Code += "public override void Init()\r\n";
                            Code += pouCode["Initialization"] + "\r\n";
                            Code += "public override void Run()\r\n{\r\n";
                            var sl = new StringList { Text = Code };

                            foreach (Mapping map in pou.Body.CodeMapping)
                            {
                                ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += sl.Count;
                                ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += sl.Count;
                            }
                            Code += pouCode["Run"] + "\r\n";
                            Code += "Console.WriteLine(\"executed\"); \r\n";
                            Code += "}\r\n";
                            Code += pouCode["SnapIn"] + "\r\n";
                            Code += pouCode["SnapOut"] + "\r\n";

                            Code += "}\r\n}\r\n ";

                            sources.Add(Code);
                            StreamWriter sw = File.CreateText(POUOutputCSFolder + pou.SingleName + ".CS");
                            sw.Write(Code);
                            sw.Close();
                        }
                        else
                        {
                            //TODO: Eliminating lineNiumbers of CSharp codes(FFBBase, ...).
                            if (!lineNumbers.ContainsKey(pou.SingleName))
                                lineNumbers.Add(pou.SingleName, pouCode["lineNumber"]);
                            //instanceCode += pouCode["FunctionInst"];
                            string Code = getC_Sharp_Code(true, pou, instanceCode, pouCode);
                            if (pou.Body is BodyIL)
                            {
                                Code += "//Accumulator\r\n";
                                Code += "public object Accumulator = null;\r\n";
                                Code += "public object tempAcc;\r\n";
                                Code += "public Stack<object> stack1 = new Stack<object>(); \r\n";
                            }
                            else if (pou.Body is BodyLD)
                            {
                                Code += "public int CurRungNo;\r\n";
                                Code += "public int NextRungNo;\r\n";
                                Code += "public bool State;\r\n";
                                Code += "public bool RungsFinished;\r\n";
                            }
                            Code += "public override void Init()\r\n";
                            Code += pouCode["Initialization"] + "\r\n";
                            Code += "public override void Run()\r\n{\r\n";
                            var headerString = new StringList { Text = Code };
                            foreach (Mapping map in pou.Body.CodeMapping)
                            {
                                ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += headerString.Count + 1;
                                ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += headerString.Count + 1;
                            }
                            Code += pouCode["Run"] + "\r\n";
                            // Code += "Console.WriteLine(\"executed\"); \r\n";
                            Code += "}\r\n";
                            Code += pouCode["SnapIn"] + "\r\n";
                            Code += pouCode["SnapOut"] + "\r\n";

                            Code += "}\r\n ";
                            Code += "}\r\n ";

                            sources.Add(Code);
                            StreamWriter sw = File.CreateText(POUOutputCSFolder + pou.SingleName + ".CS");
                            sw.Write(Code);
                            sw.Close();
                        }
                    }
                    else
                        allRight = false;
                }

            // Generating Type Declaration Code
            Dictionary<string, string> typeDeclaration = TypeManager.Instance.getDefinitionCode();
            string typeCode = "using System;\r\n";
            typeCode += "using System.Collections;\r\n";
            typeCode += "using System.Collections.Generic;\r\n";
            typeCode += "using POUBaseRun;\r\n";
            typeCode += "namespace POUBaseRun\r\n";
            typeCode += "{\r\n";
            typeCode += typeDeclaration[""] + "\r\n";
            typeCode += "}\r\n";
            sources.Add(typeCode);
            StreamWriter Typew =
                File.CreateText(MainManager.CurrentProject.OutputPathCS + "TypeDeclaration" + ".CS");
            Typew.Write(typeCode);
            Typew.Close();

            #region CSharpBuilder

            sourcesStr = new string[sources.Count];
            if (allRight)
            {
                for (int i = 0; i < sources.Count; i++)
                    sourcesStr[i] = sources[i].ToString();
                result = true;
               
            }
            else
            {
                result = false;
                //                  biDebugProject.Enabled = false;
            }

            #endregion

            return result;
        }

        public static bool BuildProject(ErrorElementCollection errors)
        {
            return BuildProject(errors);
        }
        public static bool BuildProject(ErrorElementCollection errors,  bool pIsRebuild = false)
        {
            justForTest = false;
            ShouldCancelBuildThread = false;
            IsRebuild = pIsRebuild;
            PouBuilt = false;
            errorList = errors;
            TotalBuildPouTime = new TimeSpan(0);
            TotalCommonProcessTime = new TimeSpan(0);           

           
            TotalCommonProcessTime = new TimeSpan(0);
            TotalBuildPouTime = new TimeSpan(0);

            CodeGeneratorProgressManager.initialize();

            buildThread = new Thread(buildProjectThreadMethod);
            buildThread.Start();
            
            
            if (BlockDepository.Instance.UserDefinedPous.Count == 0)
            {
                if (!MainManager.CommandLineShowDialog)
                    DialogManager.ShowInfo("No user defined blocks to be built!", "Information");
                return true;
            }

            CodeGeneratorProgressManager.Show();
            if (!BuildProcessValidity /*|| !progressHandler.EveryThingIsOk*/)
            {
                lastBuildResult = false;
                return false;
            }
            CleanUpBuild();
            
            lastBuildResult = true;
            
            return lastBuildResult;
        }
        private static void CleanUpBuild()
        {
               if (!PreferenceAppSettings.CleanUpBuildEnabled)
                return;
            if (Directory.Exists(CommonFolderPath))
                try
                {

                    var files = Directory.GetFiles(CommonFolderPath);
                    foreach (string subFile in files)
                    {
                        var fl = Path.GetFileName(subFile);
                        var fileInfo = new FileInfo(fl);
                        if (fileInfo.Extension.ToLower() == ".h" || fileInfo.Extension.ToLower() == ".cpp")
                            continue;
                    }
                    //FileUtils.DeleteRecursiveDirectory(CommonFolderPath);
                    var directories = Directory.GetDirectories(CommonFolderPath);
                    foreach (string subDir in directories)
                    {
                        DeleteDirectory(subDir);
                    }
                    //FileUtils.DeleteRecursiveDirectory(CommonFolderPath);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            string SharedObjectsFolderPath = Path.Combine(OutputPathCPP, @"CommonSFCLibrary");
            if (Directory.Exists(SharedObjectsFolderPath))
                try
                {
                    FileUtils.DeleteRecursiveDirectory(SharedObjectsFolderPath);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
        }

        private static bool SimilarTypeBlockExists(List<FbdFunctionBlock> existingBlocks, FbdFunctionBlock newBlock)
        {
            foreach (var existingBlock in existingBlocks)
            {
                if (string.Equals(existingBlock.TypeName, newBlock.TypeName, StringComparison.CurrentCultureIgnoreCase))
                    return true;
            }
            return false;
        }
     
        private static void BuildCommonOnThread(string cPath)
        {
            WaitForBuildCommonOnThread = true;
            try
            {
                if (!BuildCommonBatchFile(cPath))
                {
                    BuildProcessValidity = false;
                    CloseFilesAndForms();
                    ShouldCancelBuildThread = true;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                WaitForBuildCommonOnThread = false;
            }
        }

        private static void buildProjectThreadMethod()
        {
            var fastBuild = PreferenceAppSettings.FastBuild;
            if (fastBuild)
                MainManager.WriteInfo("Fast Build Project (Parallel Build)");

            CheckWholeProject = true;
            var startTime = DateTime.Now;
            MainManager.BuildInProgress = true;
            BuildProcessValidity = true;
            DebuggerDesignEngine.Instance.ResetMapperBeforBuilding();


            //var toBeBuiltFlexibels = new Dictionary<KeyValuePair<string, string>, FbdFunctionBlock>();
            var toBeBuiltFlexibels = new Dictionary<string, FbdFunctionBlock>();
           
            if (ShouldCancelBuildThread)
            {
                return;
            }

            if (!BuildCommon(errorList))
            {
                BuildProcessValidity = false;
                CloseFilesAndForms();
                ShouldCancelBuildThread = true;
            }

            if (ShouldCancelBuildThread)
            {
                return;
            }

             

            while (WaitForBuildCommonOnThread)
            {
                Thread.Sleep(100);
            }

            var runFfbBaseBuildBatchTime = DateTime.Now;
           
            MainManager.WriteInfo("RunFFBBaseBuildBachFiles Done. Time: " + DateTime.Now.Subtract(runFfbBaseBuildBatchTime));


            CodeGeneratorProgressManager.CloseProgressDialog();
            if (BuildProcessValidity)
            {
                MainManager.WriteInfo("Build Successful." + " Total build time: " + DateTime.Now.Subtract(startTime));
                MainManager.CurrentProject.ProjectVersion.UpdatePceApplicationResourcesLastBuildVersion();
            }
            else
                MainManager.WriteInfo("Build UnSuccessfull");
            MainManager.WriteInfo("end of buildProjectThreadMethod method... Time" + DateTime.Now.Subtract(startTime));

            MainManager.BuildInProgress = false;
        }


    
   
        static List<string> LinkLastValueDeclarations = new List<string>();
        static List<string> LinkLastValueComparison = new List<string>();
        static List<string> LinkLastValueAssigment = new List<string>();


        

        public static void ClearBuildData()
        {
            if (csBuiltVersions != null)
                csBuiltVersions.Clear();                      
        }
      

        private static bool NeedsRelink()
        {
            if (csBuiltVersions == null || PouBuilt )
                return true;

          
            return false;
        }

        

        internal static void CloseFilesAndForms()
        {
            CodeGeneratorProgressManager.CloseProgressDialog();
            MainManager.BuildInProgress = false;
        }

        internal static string getPouOutPutPath(PouBase pou)
        {
            return OutputPathCPP + "\\ZCommon\\src";
        }

        internal static bool VariableVersionChangedSinceLastBuild(string root, string curVersion)
        {
            var reader = new StreamReader(root + "\\" + "FFBBase.cpp");
            string line = reader.ReadLine();
            if (line == null || !line.StartsWith("//"))
            {
                reader.Close();
                return true;
            }
            string[] parts = line.Split(new[] { '=' });
            if (parts.Length != 2)
            {
                reader.Close();
                return true;
            }
            reader.Close();
            return !curVersion.Equals(parts[1]);
        }

        internal static void RemoveExistingFiles(string adrs)
        {
            try
            {
                if (File.Exists(adrs + "\\" + "mainExt.cpp"))
                    File.Delete(adrs + "\\" + "mainExt.cpp");
                if (File.Exists(adrs + "\\" + "LLExtension.cpp"))
                    File.Delete(adrs + "\\" + "LLExtension.cpp");
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal static bool IsFirstBuild(string adrs)
        {
            return !(File.Exists(adrs + "\\" + "mainExt.cpp") && File.Exists(adrs + "\\" + "LLExtension.cpp"));
        }

        public static bool CompilePou(PouBase pou, string commonFolder)
        {
            MainManager.WriteInfo(pou.Name + " needs rebuild");

            pou.tempVarCount = 0;
            bool compiledProjectResult = true;
            try
            {
                if (pou.IsExternal)
                    return true;
                if (pou.UserDefined && pou.VariableManager.FindVariable("ManualMode") == null)
                    pou.VariableManager.AddManualParameters(pou);

                //             if (pou.UserDefined && pou.PouType == PouType.Function)
                //               POUName = pou.SingleName + "Function";
                //           else
                string POUName = pou.SingleName;
                // New Added 
                //name = pou.Name;
                string Code = "";
                const string TransitionCheckCode = "";
                // #region SFC Transitions and Actions

                Dictionary<string, string> pouCode;

                var bodyPos = new Position(0, 0, 0);
                pou.Body.CodeMapping.Clear();
                pou.VariableManager.RemoveTextualAddedVariables();

                foreach (SFCAction ac in pou.Actions)
                    if (ac.Body != null && ac.Body is BodyFbd)
                    {
                        var bodyFbd = ac.Body as BodyFbd;
                        if (bodyFbd != null)
                            bodyFbd.FBD.AddLatchVariablesToVariableManager();
                    }
                foreach (Transition tra in pou.Transitions)
                    if (tra.Body != null && tra.Body is BodyFbd)
                    {
                        var bodyFbd = tra.Body as BodyFbd;
                        if (bodyFbd != null)
                            bodyFbd.FBD.AddLatchVariablesToVariableManager();
                    }

                compiledProjectResult &= pou.Body.Compile(pou, errorList, out pouCode, ref bodyPos);

                if (compiledProjectResult)
                {
                    if (pou.Body is BodySFC)
                    {
                        var CodeStr = new StringList { Text = Code };
                        foreach (Transition transition in pou.Transitions)
                        {
                            foreach (Mapping map in transition.Body.CodeMapping)
                            {
                                ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += CodeStr.Count;
                                ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += CodeStr.Count;
                            }
                        }
                        Code += TransitionCheckCode;
                        CodeStr = new StringList { Text = Code };
                        foreach (SFCAction action in pou.Actions)
                        {
                            foreach (Mapping map in action.Body.CodeMapping)
                            {
                                ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += CodeStr.Count;
                                ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += CodeStr.Count;
                            }
                        }
                    }
                    // else // ST , IL, FBD, Ladder
                    string CPPCode;
                    string HeaderCode="";
                    string InterfaceCode="";
                    string CmakeCode="";
                    string CmakeCode1 = File.ReadAllText(Configs.TemplatesPath + "\\" + "ZCMakeLists1.st");
                    string CmakeCode2 = File.ReadAllText(Configs.TemplatesPath+"\\"+"ZCMakeLists2.st");                    

                    if (pou.Body is BodySFC)
                    {
                        Dictionary<string, string> result =
                            PouCodeGenerator.getPOUCPPCode(ref compiledProjectResult, pouCode, pou, errorList);
                        CPPCode = result["Code"];
                        HeaderCode = PouCodeGenerator.getPouHeaderCode(pouCode, pou);
                        InterfaceCode = PouCodeGenerator.getPouInterfaceCode(pouCode, pou);
                        CmakeCode = PouCodeGenerator.getPouCmakeCode(pouCode, pou);

                    }
                    else
                    {
                        HeaderCode = PouCodeGenerator.getPouHeaderCode(pouCode, pou);
                        InterfaceCode = PouCodeGenerator.getPouInterfaceCode(pouCode, pou);
                        CmakeCode = PouCodeGenerator.getPouCmakeCode(pouCode, pou);
                        CPPCode =
                            PouCodeGenerator.getPOUCPPCode(ref compiledProjectResult, pouCode, pou, errorList)["Code"];
                    }
                    StreamWriter sw =
                        File.CreateText(commonFolder + "\\src" + "\\FFB" +"\\" + POUName + ".h");
                    sw.Write(HeaderCode);
                    sw.Close();

                    sw = File.CreateText(commonFolder  + "\\src" + "\\FFB" + "\\" + POUName + ".cpp");
                    sw.Write(CPPCode);
                    sw.Close();
                }
                else
                    return false;
            }
            catch (Exception e)
            {
                compiledProjectResult = true;
                MainManager.WriteError(e);
            }
            return compiledProjectResult;
        }

        public static List<uint> UsedDDItemIDs
        {
            get
            {
                var dditemIds = new List<uint>();
                var pouNamesIds = new List<string>();
                try
                {
                    //    var dditem_pouName = new Dictionary<uint, string>();
                    foreach (PouBase definedFarinehFunctionBlock in BlockDepository.Instance.FunctionBlockDepository.UserDefinedFarinehFunctionBlocks)
                    {
                        dditemIds.Add(definedFarinehFunctionBlock.DDItemID);
                        pouNamesIds.Add(definedFarinehFunctionBlock.DisplayName);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return dditemIds;
            }
        }
        
        public static bool CheckDDItemIdUniqueness()
        {
            List<GeneralErrorElement> errs;
            var b = CheckDDItemIdUniqueness(out errs);
            if (errorList != null)
                foreach (GeneralErrorElement err in errs)
                {
                    errorList.Add(err);
                }
            return b;
        }

        public static bool CheckDDItemIdUniqueness(out List<GeneralErrorElement> errors)
        {
            var dditemIds = new List<uint>();
            var pouNamesIds = new List<string>();
            bool res = true;
            errors = new List<GeneralErrorElement>();
            try
            {
                //    var dditem_pouName = new Dictionary<uint, string>();
                foreach (PouBase definedFarinehFunctionBlock in BlockDepository.Instance.FunctionBlockDepository.UserDefinedFarinehFunctionBlocks)
                {
                    try
                    {
                        string errString = "";
                        bool errBool = false;
                        if (definedFarinehFunctionBlock.DDItemID < 2000 || definedFarinehFunctionBlock.DDItemID > 3000)
                        {
                            errString = "Pou \"" + definedFarinehFunctionBlock.DisplayName + "\"  DDItemId (" + definedFarinehFunctionBlock.DDItemID + ") Invalid ";
                            errBool = true;
                        }
                        else
                            if (dditemIds.IndexOf(definedFarinehFunctionBlock.DDItemID) >= 0)
                            {
                                errString = "DDItemId " + definedFarinehFunctionBlock.DDItemID + " conflict for \"" +
                                            pouNamesIds[dditemIds.IndexOf(definedFarinehFunctionBlock.DDItemID)] + "\" and \"" +
                                            definedFarinehFunctionBlock.DisplayName + "\"";
                                errBool = true;
                            }
                        if (errBool)
                        {
                            var ErrorElement = new GeneralErrorElement(errString);
                            errors.Add(ErrorElement);
                            res = false;
                        }

                        dditemIds.Add(definedFarinehFunctionBlock.DDItemID);
                        pouNamesIds.Add(definedFarinehFunctionBlock.DisplayName);
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }
                }
                return res;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        //public static bool CheckProject(ErrorElementCollection pErrors)
        //{
        //    return CheckProject(pErrors, true);
        //}
        //public static bool CheckProject(ErrorElementCollection pErrors, bool updateUI, bool checkIfBuildForDownload, bool checkIfBuildForSimulation)
        //{
        //    return CheckProject(pErrors, updateUI, false, checkIfBuildForDownload, checkIfBuildForSimulation);
        //}


        private static bool NeedsRebuild(PouBase pou, string commonFolder,bool makeModification = false)
        {
#if IsHybridConfigurator
            if (IsRebuild)
                return true;
#endif
            if (pou == null) throw new ArgumentNullException("pou");
            if (pou.Name.ToLower().StartsWith("controlstrategy")) //HACK by KE, LAUGH by AP 
                return false; //TODO: This line should be removed when related bug was solved
            string cppPath = commonFolder + "\\" + pou.Name + ".cpp";
            string hPath = commonFolder + "\\" + pou.Name + ".h";
            var res = false;
            if (!PreferenceAppSettings.CleanUpBuildEnabled &!File.Exists(cppPath) | !File.Exists(hPath))
                res = true;
            if (!res)
            {
                string cmnt = readVersionInComment(cppPath);
                if (cmnt == null)
                {
                    if (makeModification)
                    {
                        File.Delete(cppPath);
                        File.Delete(commonFolder + "\\" + pou.Name + ".h");
                    }
                }
                else
                {
                    VersionData versionData = FullVersion.CreateInstance(cmnt.Trim());
                    if (!pou.Body.FullVersion.NeedsRebuild(versionData))
                        return false;
                    if (makeModification)
                    {
                        File.Delete(cppPath);
                        File.Delete(commonFolder + "\\" + pou.Name + ".h");
                    }
                    else
                    {
                        PouBuilt = true;
                        return false;
                    }
                }
                PouBuilt = true;
                return true;
            }
            PouBuilt = true;
            return true;
        }

        private static string readVersionInComment(string path)
        {
            var reader = new StreamReader(path);
            string all = reader.ReadToEnd();
            string[] parts =
                all.Split(new[] { "<VERSIONS>", "</VERSIONS>" }, StringSplitOptions.RemoveEmptyEntries);
            reader.Close();
            return (parts.Length != 3) ? null : parts[1];
            //            string result= "";
            //            string line = "";
            //            while (!(line = reader.ReadLine()).Contains("VersionNumber")){}
            //            result += line;
            //            do
            //            {
            //                line = reader.ReadLine();
            //                result += line;
            //            } while (!line.EndsWith("</ENDVERSION>"));
            //            return result;
        }

        public static bool ProjectNeedsRebuild()
        {
            
            return false;
        }

        private static bool ChangedSinceLastBuild(IEnumerable<PouBase> toBeCheckedList,bool MakeModification=false)
        {
            foreach (PouBase pouBase in toBeCheckedList)
            {
                if (NeedsRebuild(pouBase, OutputPathCPP + "\\Common") ||
                    ChangedSinceLastBuild(pouBase.DependentUserDefinedPous, MakeModification))
                    return true;
            }
            return false;
        }

        private static bool BuildRecursively(PouBase toBeBuiltPou, ICollection<string> builtPouNames)
        {
            var list = new List<PouBase> { toBeBuiltPou };
            return BuildRecursively(list, builtPouNames);
        }
        public static string ExternalSourceFolderPath
        {
            get
            {
                var res=  Path.Combine(MainManager.CurrentProject.FullPath, @"External\");
                return res;
            }
        }

        static void BuildFFBExternalLibrary()
        {
            foreach (PouBase ffb in BlockDepository.Instance.UserDefinedPous)
                if ( ffb.IsExternalSource)
                {
                    var externalSourceName = Path.Combine(ExternalSourceFolderPath, ffb.Name);
                    var sourceHeaderFile = externalSourceName + ".h";
                    var sourceCppFile = externalSourceName + ".cpp";
                    var destHeaderFile = Path.Combine(MainManager.CurrentProject.OutputPathCommon, ffb.Name + ".h");
                    var destCPPFile = Path.Combine(MainManager.CurrentProject.OutputPathCommon, ffb.Name + ".cpp");

                    if (File.Exists(destHeaderFile))
                    {
                        File.SetAttributes(destHeaderFile, FileAttributes.Normal);
                        File.Delete(destHeaderFile);
                    }

                    if (File.Exists(destCPPFile))
                    {
                        File.SetAttributes(destCPPFile, FileAttributes.Normal);
                        File.Delete(destCPPFile);
                    }
                    File.Copy(sourceHeaderFile, destHeaderFile);
                    MainManager.WriteInfo("Writing External file \"" + destHeaderFile + "\" to project folder succeeded.");
                    File.Copy(sourceCppFile, destCPPFile);
                    MainManager.WriteInfo("Writing External file \"" + sourceCppFile + "\" to project folder succeeded.");
                }

            string extPath = Path.Combine(MainManager.CurrentProject.FullPath, @"External\Library");
            if (Directory.Exists(extPath))
                CopyFolder(extPath, MainManager.CurrentProject.OutputPathCommon);

            foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                if (pou.IsExternalFFBBase)
                {
                    var sourceFFBFolder = Path.Combine(ExternalSourceFolderPath, "FFB" + pou.DDItemID);
                    var destFolder = getPouOutPutPath(pou);
                    if (!Directory.Exists(sourceFFBFolder))
                    {
                        MainManager.WriteError("POU " + pou.Name + ": Directory \"" + sourceFFBFolder + "\" missing");
                        return;
                    }
                    CopyFolder(sourceFFBFolder, /*MainManager.CurrentProject.OutputPath*/destFolder);
                }
        }
        private static bool BuildRecursively(IEnumerable<PouBase> toBeBuiltList, ICollection<string> builtPouNames)
        {
            BuildFFBExternalLibrary();
            foreach (PouBase pouBase in toBeBuiltList)
            {
                var dependents = pouBase.DependentUserDefinedPous;
                if (dependents.Count > 0)
                    BuildRecursively(dependents, builtPouNames);
                //Adding compilation of MATLAB generated functions here(exactly don't compile them)!!!???

                if (pouBase.IsExternal)
                {
                    var b = false;
                    try
                    {
                        b = Directory.Exists(Path.Combine(MainManager.CurrentProject.ExternalFfbPath,
                                                          pouBase.Name.Substring(0, pouBase.Name.LastIndexOf('_'))));
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    if (b)//!!!???pouBase.Name
                    {
                        PouBuilt = false;
                        //  ExtractIncludePaths(includeFilePaths, MainManager.CurrentProject.ExternalFfbPath.poubase.name);
                        
                     
                        List<string> includePaths = CopyExternalUnitFilesToCommon(pouBase.Name);
                        if (includePaths == null)
                            return false;
                        else
                            PouBuilt = true;
                        foreach (string s in includePaths)
                            if (!includeFilePaths.Contains(s))
                                includeFilePaths.Add(s);
                        if (!builtPouNames.Contains(pouBase.Name))
                            builtPouNames.Add(pouBase.Name);
                    }
                    else
                        return false;
                }
                else if (pouBase.IsExternalSource)
                {
                    if (!builtPouNames.Contains(pouBase.Name))
                        builtPouNames.Add(pouBase.Name);
                    PouBuilt = true;
                }
                else
                {
                    string commonFolder = OutputPathCPP + "\\ZCommon";
                    if (!builtPouNames.Contains(pouBase.Name))
                        builtPouNames.Add(pouBase.Name);
                    if (!pouBase.IsExternalSource)
                    if (!BuildPou(commonFolder, pouBase))
                        return false;
                }
            }
            return true;
        }

        private static List<string> CopyExternalUnitFilesToCommon(string pouName)
        {
            string dirName = pouName.Substring(0, pouName.LastIndexOf('_'));
            string ffbDirPath = Path.Combine(MainManager.CurrentProject.ExternalFfbPath, dirName);

            //CopyFolder(ffbDirLibPath, MainManager.CurrentProject.OutputPathCommon);

            List<string> includePaths = new List<string>();

            if (!Directory.Exists(ffbDirPath))
                return null;

            //this part of code is dependant to matlab output and also manipulations made by ffbImportUtil!!
            foreach (string dir in Directory.GetDirectories(ffbDirPath))
                includePaths.AddRange( CopyAndAddDirectoryToIncludes(dir, MainManager.CurrentProject.OutputPathCommon));

            foreach (string file in Directory.GetFiles(ffbDirPath))
                File.Copy(file, Path.Combine(MainManager.CurrentProject.OutputPathCommon, Path.GetFileName(file)), true);

            return includePaths;
        }

        private static List<string> CopyAndAddDirectoryToIncludes(string srcDirPath, string destDirPath)
        {
            List<string> result = new List<string>();

            if (!Directory.Exists(destDirPath))
                Directory.CreateDirectory(destDirPath);

            foreach (string directory in Directory.GetDirectories(srcDirPath))
                result.AddRange(CopyAndAddDirectoryToIncludes(directory, Path.Combine(destDirPath, directory.EndsWith("\\") ? Path.GetDirectoryName(directory) : Path.GetFileName(directory))));

            string[] files = Directory.GetFiles(srcDirPath);
            if (files.Length > 0)
            {
                result.Add(destDirPath);
                foreach (string file in files)
                    File.Copy(file, Path.Combine(destDirPath, Path.GetFileName(file)), true);
            }

            return result;
        }

        private static bool BuildCommon(ErrorElementCollection pErrors)
        {
            includeFilePaths = new List<string>();

            try
            {
                if (BlockDepository.Instance.UserDefinedPous.Count == 0)
                    return true;

                var checkProjectStartTime = DateTime.Now.Ticks;
                
                //#if !IsEmbedConfigurator
                MainManager.WriteInfo("Check Project took " + new TimeSpan(DateTime.Now.Ticks - checkProjectStartTime));
                Project.Project.UseCache = true;
                // commonBuildProcessValidity = true;
                CodeGeneratorProgressManager.updateProgressForm("Copying needed files");
                string cpath = OutputPathCPP + @"\" + CommonDirectory;
                //creating and copy common file from configuration

                CopyFolder(Path.Combine(Configs.ConfigurationPath, CommonDirectory), cpath);
                string SharedObjectsFolderPath = Path.Combine(OutputPathCPP, @"CommonSFCLibrary");
                //creating CommonSFCLibrary and it's subfolders 
                CopyFolder(Path.Combine(Configs.ConfigurationPath, @"CommonSFCLibrary"), SharedObjectsFolderPath);
                string ppcsharedPath = Path.Combine(Path.Combine(cpath, "ppc"), @"shareobjects");
                /*
                //ppcSharedObjects folder contains libsfclibrary
                string[] files = Directory.GetFiles(ppcsharedPath);
                //if ppcSharedObjects folder contains only file libCoreSfclibrary, source files are copied from cppBack folder
                if (files.Length == 1)
                {
                    CopyFolder(Path.Combine(Configs.ConfigurationPath, @"CppBack"), cpath);
                }
                //if libsfclibrary exists, obj files will be copied
                else
                    CopyFolder(Path.Combine(Configs.ConfigurationPath, @"Common\\x86simulation\\shareobjects"),
                               Path.Combine(cpath, @"x86simulation"));  */
                //all ppc shared object files except libcorelibrary are moved
/*
                foreach (string file in Directory.GetFiles(ppcsharedPath))
                {
                    string fileName = Path.GetFileName(file);
                    if (fileName.ToLower().Equals("libCoreLibrary_g.so".ToLower()) ||
                        fileName.ToLower().Equals("libCoreLibrary_g".ToLower()))
                        continue;
                    DateTime sourceFileLastModificationTime = File.GetLastWriteTime(file);
                    string ppcSharedObjectPath = Path.Combine(SharedObjectsFolderPath, "ppcSharedObjects");
                    string destFilePath = Path.Combine(ppcSharedObjectPath, fileName);
                    if (!File.GetLastWriteTime(destFilePath).Equals(sourceFileLastModificationTime))
                    {
                        if (File.Exists(destFilePath))
                        {
                            File.Delete(destFilePath);
                        }

                        File.Move(file, destFilePath);
                    }
                }
                //all x86simulation shared object files are moved
                foreach (string file in Directory.GetFiles(cpath + @"\" + "x86simulation\\shareobjects"))
                {
                    //string simulationsharedObjectPath = Path.Combine(cpath, "x86simulation\\shareobjects");
                    string fileName = Path.GetFileName(file);
                    if (fileName.ToLower().Equals("libBlocks.lib".ToLower()) ||
                        fileName.ToLower().Equals("libBlocks".ToLower()))
                        continue;
                    string x86SharedObjectPath = Path.Combine(SharedObjectsFolderPath, "x86SharedObjects");
                    DateTime sourceFileLastModificationTime = File.GetLastWriteTime(file);
                    string destFilePath = Path.Combine(x86SharedObjectPath, fileName);
                    if (!File.GetLastWriteTime(destFilePath).Equals(sourceFileLastModificationTime))
                    {
                        if (File.Exists(destFilePath))
                        {
                            File.Delete(destFilePath);
                        }
                        File.Move(file, Path.Combine(x86SharedObjectPath, fileName));
                    }
                }  */
                //#endif

                GenerateGlobalVarManagerCode();
                //   GenerateTypeStructsCode();


                CodeGeneratorProgressManager.initializeForPouCompile(BlockDepository.Instance.UserDefinedPous.Count);
                CodeGeneratorProgressManager.updateProgressForm("Compiling...");
                var wholePous = new List<PouBase>();
                var wholePouNames = new List<string>();

                try
                {
                    var builtPouNames = new List<string>();
                    //   foreach (ControlStrategy cs in csr.ControlStrategies)
                    //foreach(PouBase poubase in FfbRoot.Instance.FlexiblePous)
                    {
                        var pous = FfbRoot.Instance.FlexiblePous;// cs.GetAppliedUserDefinedPous();
                        int w = 0;
                        var pouNames = new List<string>();
                            foreach (PouBase p in pous)
                        {
                           
                            //if (p.Body.Elements.Count == 0)
                            //    continue;
                            //if (!CheckWholeProject && (p.Body.EditorBase == null || !p.LogicallyModified))
                            //    continue;
                            pouNames.Add(p.Name);
                            if (wholePouNames.IndexOf(p.Name) < 0)
                            {
                                wholePouNames.Add(p.Name);
                                wholePous.Add(p);
                            }
                            w++;
                        }

                    }
                    if (!BuildRecursively(wholePous, builtPouNames))
                        return false;
                    //Building not used blocks
                    if (builtPouNames.Count < BlockDepository.Instance.UserDefinedPous.Count)
                    {
                        MainManager.WriteInfo("Checking Undeployed UserDefined Pous ...");
                        //var pous = MainManager.GetPousListPriorarity();
                        //foreach (KeyValuePair<int, List<PouBase>> keyValuePair in pous)
                        //{
                        //    var shouldReturn = true;
                        //    Parallel.ForEach(keyValuePair.Value, (pou, loopState) =>
                        //                          {

                        //                              var buildReRecursively = BuildRecursively(pou, builtPouNames);
                        //                              shouldReturn &= buildReRecursively;
                        //                              if (!buildReRecursively)
                        //                                  loopState.Break();
                        //                          }

                        //   );
                        //    foreach (PouBase pouBase in keyValuePair.Value)
                        //        builtPouNames.Add(pouBase.Name);
                        //    if (!shouldReturn)
                        //        return false;
                        //}

                        foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)

                        {
                           
                            if (!builtPouNames.Contains(pou.Name) && !BuildRecursively(pou, builtPouNames))
                                return false;
                        }
                    }
                    CopyUnexistingCommonFiles();
                    GenerateTypeStructsCode();
                    if (includeFilePaths.Count > 0)  //adding include path for externals
                        if (!AddIncludePaths(Path.Combine(MainManager.CurrentProject.OutputPathCommon, "common.mk")))
                            return false;
                }
                catch (Exception e)
                {
                    //commonBuildProcessValidity = false;
                    MainManager.WriteError(e);
                    return false;
                }
                //RunProcesses will become false, if no file is available for compiling
                bool runProcesses = CodeGeneratorProgressManager.initializeFilesToBeCompiledPath(cpath);


                if (runProcesses == false)
                {
                    //commonBuildProcessValidity = false;
                    MainManager.WriteInfo("No file found for building.");
                    CodeGeneratorProgressManager.CloseProgressDialog();
                    return false;
                }


                //#if !IsEmbedConfigurator
                var buildCommonThread = new Thread(() => BuildCommonOnThread(cpath));
                //#else
                //#endif
                buildCommonThread.Start();
                Project.Project.UseCache = false;
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                //commonBuildProcessValidity = false;
                return false;
            }
        }

        private static bool BuildCommonBatchFile(string cpath)
        {
            if (PouBuilt)
            {
                RunBuildCommonBatchFile(cpath);
                //progressHandler.show(); //will wait here until the progressBar become full or some error occures

                if (!BuildProcessValidity)
                    //Maybe has been set during pr process's run in the pr_standardOutputDataReceived method 
                {
                    MainManager.WriteInfo("Common built was not Successful.");
                    return false;
                }
            }
            MainManager.WriteInfo("Common HSEDevice built Successful.");
            if (PouBuilt && BuildSimulation)
            {
                var cpathSimul = Path.Combine(cpath, @"x86simulation");
                RunBuildCommonBatchFile(cpathSimul);
                //progressHandler.show(); //will wait here until the progressBar become full or some error occures

                if (!BuildProcessValidity)
                    //Maybe has been set during pr process's run in the pr_standardOutputDataReceived method 
                {
                    MainManager.WriteInfo("Common built for simulation was not Successful.");
                    return false;
                }
            }
            MainManager.WriteInfo("Common built Successful.");
            return true;
        }       

        //private static bool AddIncludePaths(List<string> includeFilePaths, string commonPath)
        //{
        //    List<string> outputfile = new List<string>();
        //    bool lineHasNotBeenInserted = true;
        //    string readLine = string.Empty;
        //    StreamReader reader;
        //    StreamWriter writer;

        //    try
        //    {  //Path.Combine(MainManager.CurrentProject.OutputPathCommon, "common.mk")
        //        reader = new StreamReader(commonPath);
        //    }
        //    catch (Exception e)
        //    {
        //        Main.Migrate.MainManager.WriteError(e.Message);
        //        return false;
        //    }
        //    readLine = reader.ReadLine();
        //    while (readLine != null)
        //    {
        //        if (lineHasNotBeenInserted && readLine.Contains("EXTRA_INCVPATH+="))
        //        {
        //            outputfile.Add(readLine);
        //            readLine = reader.ReadLine();
        //            while (readLine != "" && (!readLine.TrimStart().StartsWith("#")))
        //            {
        //                outputfile.Add(readLine + " \\");
        //                readLine = reader.ReadLine();
        //            }
        //            lineHasNotBeenInserted = false;
        //            foreach (string s in includeFilePaths)
        //                outputfile.Add("\t" + s + "  \\");
        //            outputfile.Add("");
        //        }
        //        else
        //            outputfile.Add(readLine);
        //        readLine = reader.ReadLine();
        //    }

        //    reader.Close();
        //    try
        //    {
        //        writer = new StreamWriter(Path.Combine(MainManager.CurrentProject.OutputPathCommon, "common.mk"));
        //        foreach (string s in outputfile)
        //            writer.WriteLine(s);
        //        writer.Close();
        //    }
        //    catch (Exception e)
        //    {
        //        MainManager.WriteError(e.Message);
        //        return false;
        //    }
        //    return true;
        //}

        public static bool AddIncludePaths( string commonPath)
        {
            List<string> outputfile = new List<string>();
            string readLine = string.Empty;
            StreamReader reader;
            StreamWriter writer;

            if (includeFilePaths.Count < 1)
                return false;
            try
            {  //Path.Combine(MainManager.CurrentProject.OutputPathCommon, "common.mk")
                reader = new StreamReader(commonPath);
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e.Message);
                return false;
            }
            readLine = reader.ReadLine();
            while (readLine != null)
            {                   
                outputfile.Add(readLine);
                readLine = reader.ReadLine();
            }
            reader.Close();
            outputfile.Add(" ");
            for (int counter = 0; counter < includeFilePaths.Count; counter++ )
            {
                if (counter == 0)
                {
                    if(includeFilePaths.Count == 1)
                    outputfile.Add("EXTRA_INCVPATH+=" + includeFilePaths[counter]);
                    else
                        outputfile.Add("EXTRA_INCVPATH+=" + includeFilePaths[counter] + "  \\");
                }
                else if(counter == includeFilePaths.Count - 1)
                    outputfile.Add("\t" + includeFilePaths[counter]);
                else
                    outputfile.Add("\t" + includeFilePaths[counter] + "  \\");
            }
           // outputfile.Add("");
                
            
            try
            {
                writer = new StreamWriter(commonPath);
                foreach (string s in outputfile)
                    writer.WriteLine(s);
                writer.Close();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e.Message);
                return false;
            }
            return true;
        }

        private static void GenerateTypeStructsCode()
        {
            DictionaryEntry StructTypesFile = TypeManager.Instance.getStructFileContent();
            StreamWriter sw = File.CreateText(OutputPathCPP + @"\" +
                            CommonDirectory + @"\" + StructTypesFile.Key);

            sw.Write(StructTypesFile.Value);

            sw.Close();
        }

        private static void GenerateGlobalVarManagerCode()
        {
            string globalVariablesCode = getGlobalVariableManagerCode();

            StreamWriter sw = File.CreateText(OutputPathCPP + @"\" +
                                              CommonDirectory + @"\" + "GlobalVariableManager.h");
            sw.Write(globalVariablesCode);
            sw.Close();
        }

        private static void CopyUnexistingCommonFiles()
        {
            var missingFiles = new List<string>();
            CheckNecessaryCommonFilesExistance(missingFiles);
            foreach (string filePath in missingFiles)
            {
                string fileName = Path.GetFileName(filePath);
                File.Copy(filePath, OutputPathCPP + "\\" + CommonDirectory + "\\" + fileName);
            }
        }

        private static bool MatchDirectoriesContentsRecursively(string srcPath, string toBeMatchedWith,
                                                                ICollection<string> missings)
        {
            foreach (string file in Directory.GetFiles(toBeMatchedWith))
                if (!File.Exists(srcPath + "\\" + Path.GetFileName(file)))
                {
                    missings.Add(file);
                    return false;
                }

            foreach (string dir in Directory.GetDirectories(toBeMatchedWith))
            {
                string dirSrcPath = srcPath + "\\" + Path.GetFileName(dir);
                if (!Directory.Exists(dirSrcPath))
                    Directory.CreateDirectory(dirSrcPath);

                if (!MatchDirectoriesContentsRecursively(dirSrcPath, dir, missings))
                    return false;
            }

            return true;
        }

        private static void CheckNecessaryCommonFilesExistance(ICollection<string> missings)
        {
            if (missings == null)
                throw new ArgumentNullException("missings");
            MatchDirectoriesContentsRecursively(OutputPathCPP + @"\" + CommonDirectory,
                                                Configs.ConfigurationPath + @"\" + CommonDirectory, missings);
            string filePath = OutputPathCPP + @"\" + CommonDirectory + @"\" + "GlobalVariableManager.h";
            if (!File.Exists(filePath))
                GenerateGlobalVarManagerCode();

            filePath = OutputPathCPP + @"\" + CommonDirectory + @"\" + TypeManager.StructFileName;
            //    if (!File.Exists(filePath))
            //         GenerateTypeStructsCode();
        }
       
        private static bool BuildPou(string cpath, PouBase pou)
        {

            if (!NeedsRebuild(pou, cpath,true))
                return true;

            var BuildPouStartTime = DateTime.Now.Ticks;
            CodeGeneratorProgressManager.updateForPouCompile(pou.Name);
            if (!(pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock))
                return true;

            BuildProcessValidity = CompilePou(pou, cpath);
            if (!BuildProcessValidity)
            {
                CodeGeneratorProgressManager.CloseProgressDialog();
                MainManager.WriteInfo("Common built was not Successful.");
                return false;
            }
            var pouBuildPouTime = new TimeSpan(DateTime.Now.Ticks - BuildPouStartTime);
            TotalBuildPouTime += pouBuildPouTime;
            return true;
        }

        private static void RunBuildCommonBatchFile(string cpath)
        {

          

            //foreach (Directory dir in ExternalSourceLibrary)ss
            //{ }
            var startBuildCommonProcessTime = DateTime.Now.Ticks;
            var pr = new Process();
            // ReSharper disable ConvertToConstant
            bool showBuildProgress = false;
            // ReSharper disable ConditionIsAlwaysTrueOrFalse
            pr.StartInfo.CreateNoWindow = !showBuildProgress;
            pr.StartInfo.RedirectStandardInput = !showBuildProgress;
            pr.StartInfo.RedirectStandardOutput = !showBuildProgress;
            pr.StartInfo.RedirectStandardError = !showBuildProgress;
            pr.StartInfo.UseShellExecute = showBuildProgress;
            pr.StartInfo.WorkingDirectory = cpath;
            pr.StartInfo.FileName = "CMD.exe";
            pr.StartInfo.Arguments = "/C " + cpath + "\\build.bat";

            if (showBuildProgress)
                pr.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
            // ReSharper restore ConvertToConstant

            MainManager.WriteInfo("Building Common...");

            //set eventHandler for Asynchronous read
            //CurrentBuildBachSubject = CurrentBuildBachSubject = "FFBBase:" + fb.BlockTag + "(" + fb.PouName + ") FFBBase " + fb.Pou.DDItemID;


            CurrentBuildBachSubject = "Common:";
            pr.OutputDataReceived += pr_standardOutputDataReceived;
            pr.ErrorDataReceived += pr_standardErrorDataReceived;

            pr.Start();

            //start Asynchronous read
            pr.BeginOutputReadLine();
            pr.BeginErrorReadLine();

            while (!pr.HasExited)
            {
                if (ShouldCancelBuildThread)
                {
                    pr.Kill();
                    BuildProcessValidity = false;
                }
            }
            try
            {
              
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            TotalCommonProcessTime = new TimeSpan(DateTime.Now.Ticks - startBuildCommonProcessTime);
        }

        private static string getGlobalVariableManagerCode()
        {
            //      StringTemplateGroup group = new StringTemplateGroup("myGroup", Configs.TemplatesPath);
            //            StringTemplate POUCPPTemplate = group.GetInstanceOf("GlobalVariableManagerTemplate");
            //            POUCPPTemplate.SetAttribute("GlobalVarsCode", BlockDepository.Instance.GlobalVariableManager.);
            return "";
        }

        internal static void pr_standardOutputDataReceived(object sendingProcess,
                                                           DataReceivedEventArgs outLine)
        {
            if (!String.IsNullOrEmpty(outLine.Data))
            {
                if (outLine.Data.Equals("endOfCommon") || outLine.Data.Equals("updateProgress") || justForTest)
                {
                    justForTest = !justForTest;
                }
                string messageToBeProcessedForProgressHandler = outLine.Data;

                //remove project path from the message
                messageToBeProcessedForProgressHandler.Replace(MainManager.Instance.GetCurrentProjectPath(), "");

                //no compiler warnin is received here due to the fact that warnin level of compilers are set to 0 ----> "CCFLAGS+= -w0" (in common.mk)  and "cl /w" (in /common/x86Simulation/built.bat)
                //we decided to do this because there may be some warning on variables whose names containes "error" 
                //in this condition the code below assumes the warning as an error in build process
                if (BuildProcessValidity && !CodeGeneratorProgressManager.closed())
                {
                    if (BuildProcessValidity &&
                             (messageToBeProcessedForProgressHandler.ToLower().Contains("error")) && !(
                     (messageToBeProcessedForProgressHandler.ToLower().Contains("0 error") )))
                    {
                        if (messageToBeProcessedForProgressHandler.Contains("* **Fatal - Error while processing elf / dwarf file"))
                        {
                            MainManager.WriteWarning(/*"Build Commandline Error for " +*/
                                                   CurrentBuildBachSubject + ":" +
                                                   messageToBeProcessedForProgressHandler);
                        }
                        else
                        {
                            MainManager.WriteError(/*"Build Commandline Error for " +*/CurrentBuildBachSubject + ":" +messageToBeProcessedForProgressHandler);
                            ShouldCancelBuildThread = true;
                            buildProcessValidity = false;
                        }
                        //                        progressHandler.errorHandler();
                    }
                    else if (messageToBeProcessedForProgressHandler.ToLower().Contains("warning"))
                        MainManager.WriteWarning(messageToBeProcessedForProgressHandler);
                    else
                        MainManager.WriteInfo(messageToBeProcessedForProgressHandler);
                    CodeGeneratorProgressManager.updateProgressForm(messageToBeProcessedForProgressHandler);
                }
                //                progressHandler.logStandardOutputMessages(outLine.Data);
            }
        }

        internal static void pr_standardErrorDataReceived(object sender, DataReceivedEventArgs outLine)
        {
            if (!String.IsNullOrEmpty(outLine.Data))
            {
                string messageToBeProcessedForProgressHandler = outLine.Data;

                //remove project path from the message
                messageToBeProcessedForProgressHandler.Replace(MainManager.Instance.GetCurrentProjectPath(), "");

                //no compiler warning is received here due to the fact that warnin level of compilers are set to 0 ----> "CCFLAGS+= -w0" (in common.mk)  and "cl /w" (in /common/x86Simulation/built.bat)
                //we decided to do this because there may be some warning on variables whose names containes "error" 
                //in this condition the code below assumes the warning as an error in build process
                if (!(messageToBeProcessedForProgressHandler.ToLower().Contains("error"))&&(
                    messageToBeProcessedForProgressHandler.ToLower().Contains("warning") ||
                   messageToBeProcessedForProgressHandler.ToLower().Contains("has virtual")))
                {
                    if (PreferenceAppSettings.ShowLowLevelBuildWarnings)
                        MainManager.WriteWarning(messageToBeProcessedForProgressHandler);
                }
                else if (/*BuildProcessValidity /*&&
                    (messageToBeProcessedForProgressHandler.ToLower().Contains("error"))&&
                    (!(messageToBeProcessedForProgressHandler.ToLower().Contains("0 error") ))*/true)
                {
                    string err = messageToBeProcessedForProgressHandler;

                    if (err.StartsWith("Program Size: Code="))
                    {
                        MainManager.WriteWarning(err);
                        //BuildProcessValidity = false;
                        //ShouldCancelBuildThread = true;

                    }
                    else
                    {
                        if (messageToBeProcessedForProgressHandler.StartsWith("Finished:")
                            && (messageToBeProcessedForProgressHandler.Contains("0 error")))
                        {
                            MainManager.WriteWarning(err);
                            BuildProcessValidity = false;

                        }
                        else
                        {
                            if (messageToBeProcessedForProgressHandler.ToLower().Contains("error"))
                            {
                                err = "Build Commandline Error for " + CurrentBuildBachSubject + ":" + err;
                                MainManager.WriteError(err);
                                BuildProcessValidity = false;
                                ShouldCancelBuildThread = true;
                            }
                            else 
                            {
                                err = "Build Commandline Message for " + CurrentBuildBachSubject + ":" + err;
                                MainManager.WriteWarning(err);
                                //BuildProcessValidity = false;
                                //ShouldCancelBuildThread = true;
                            }
                        }
                    }
                    //                    progressHandler.errorHandler();
                }

                else
                    if (PreferenceAppSettings.ShowLowLevelBuildWarnings)
                        MainManager.WriteInfo(messageToBeProcessedForProgressHandler);
                //                progressHandler.logErrors(outLine.Data);
            }
        }

        public static void CancelBuildThread()
        {
            ShouldCancelBuildThread = true;
}

#endregion

        
    }
}
