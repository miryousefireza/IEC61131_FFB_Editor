using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.IO;
using System.Collections;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.ControlLibrary.ImportFFB
{
    class FfbImportUtil
    {
        private string unzippedDirectory;
        private string zipOutput;
        public string ZipOutput
        {
            get { return zipOutput; }
        }

        public FfbImportUtil()
        {
            unzippedDirectory = string.Empty; // to be filled later
        }
        /// <summary>
        /// Unzip matlab output zip file
        /// </summary>
        /// <param name="path">path of zip file</param>
        /// <returns>7zip commandline output</returns>
        public bool UnzipDirectory(string path)
        {
            if (!File.Exists(path))
            {
                Main.Migrate.MainManager.WriteError("Import FFB : input file doesn't exist");
                return false;
            }

            string dest = Path.Combine(Main.Migrate.MainManager.CurrentProject.ExternalFfbPath, path.Substring(path.LastIndexOf("\\") + 1, path.LastIndexOf('.') - path.LastIndexOf("\\") - 1));

            return unzip(path, dest, true);
        }

        private bool unzip(string path, string unzippedFolderPath, bool firstRecursion)
        {
            string outPut = string.Empty;

            if (Directory.Exists(unzippedFolderPath))
            {
                if (DialogManager.ShowQuestion("Unit with this name already exists! \r\n would you like to overwrite it?", "Alert") == System.Windows.Forms.DialogResult.No)
                {
                    outPut = "Stopped By User";
                    return false;
                }
                else
                    Directory.Delete(unzippedFolderPath, true);
            }
          

            Process p = new Process();
            p.EnableRaisingEvents = false;
            //Redirect the output stream of the child process.
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.FileName = "cmd.exe";
            p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            p.StartInfo.Arguments = "/C " + Main.Configs.CompressionPath + "\\7za.exe x " + path + " -o" + unzippedFolderPath + " * -ry";
            p.Start();
            outPut += p.StandardOutput.ReadToEnd() + '\n';
            p.WaitForExit();


            if (!firstRecursion)
                File.Delete(path);


            string[] files = Directory.GetFiles(unzippedFolderPath);
            foreach (string file in files)
            {
                if (file.Split(new char[] { '.' })[1].ToLower().Equals("zip"))
                    unzip(file, Path.Combine(unzippedFolderPath, file.Substring(file.LastIndexOf("\\") + 1, file.LastIndexOf('.') - file.LastIndexOf("\\") - 1)), false);
            }
            Main.Migrate.MainManager.WriteInfo(outPut);
            return true;
        }
               
        public string ManageFilesForPCE(string modelName)
        {
            string outputPath = Path.Combine(Main.Migrate.MainManager.CurrentProject.
                ExternalFfbPath, modelName);//path for common directory of the project
            string filePath = Path.Combine(outputPath, "sDirFiles");

            RenameCtoCPP(outputPath);
  
            copyFiles(filePath, outputPath);
            
            filePath += "\\" + modelName + "_ert_rtw";
            copyFiles(filePath, outputPath);

            //deleting ert_main.cpp!!
            File.Delete(Path.Combine(outputPath, "ert_main.cpp"));

            foreach (string dir in Directory.GetDirectories(Path.Combine(outputPath, "sDirFiles")))
            {
                if (dir.Substring(dir.LastIndexOf("\\") + 1) == "emcprj")
                {
                    try
                    {
                        foreach (string subDir in Directory.GetDirectories(Path.Combine(dir, "rtwlib")))
                            foreach (string file in Directory.GetFiles(subDir))
                                if (file.Substring(file.LastIndexOf("\\") + 1, file.LastIndexOf('.') - file.LastIndexOf("\\") - 1) ==
                                    subDir.Substring(subDir.LastIndexOf("\\") + 1))
                                {
                                    File.Copy(file, Path.Combine(outputPath, file.Substring(file.LastIndexOf('\\') + 1)));
                                    File.Delete(file);
                                }



                    }
                    catch
                    {
                        DialogManager.ShowError("Zipped file is corrupted!!");
                        return null;
                    }
                }

            }

            Directory.Delete(filePath);
            return outputPath; //Path.Combine()
        }
       
        private void copyFiles(string src, string dest)
        {
            string[] files = Directory.GetFiles(src);
            foreach (string file in files)
            {
                try
                {
                    File.Copy(file, Path.Combine(dest, file.Substring(file.LastIndexOf('\\') + 1, file.Length - file.LastIndexOf('\\') - 1)));
                    File.Delete(file);
                }
                catch(Exception esdefa)
                {}
            }
        }
        
        private void RenameCtoCPP(string topDirectory)
        {
            foreach (string dir in Directory.GetDirectories(topDirectory))
                RenameCtoCPP(dir);
            string[] files = Directory.GetFiles(topDirectory);
            foreach (string file in files)
                if (file.Substring(file.LastIndexOf('.')).Equals(".c"))
                    File.Move(file, file.Substring(0, file.LastIndexOf('.')) + ".cpp");
        }

       
        /// <returns>A  hashtable of arraylist of variables</returns>
        public Hashtable VariableReader(string path)
        {
            Hashtable variables = new Hashtable();
            ArrayList Locals = new ArrayList();
            ArrayList Inputs = new ArrayList();
            ArrayList Outputs = new ArrayList();
            variables.Add("Locals", Locals);
            variables.Add("Inputs", Inputs);
            variables.Add("Outputs", Outputs);
            string[] tokens = null;
            string line = string.Empty;

            try
            {
                StreamReader reader = new StreamReader(path);
                line = reader.ReadLine();
                line = line.Trim(); // for end of variables!!
                while (line != null)
                {
                    line = line.Trim();
                    tokens = line.Split(' ');
                    if (tokens.Length < 2)
                    {
                        line = reader.ReadLine();
                        continue;
                    }
                    if (tokens[0].StartsWith("//===") && tokens[1].Equals("Input"))
                        VariableReader(reader, Inputs);
                    else if (tokens[0].StartsWith("//===") && tokens[1].Equals("Output"))
                        VariableReader(reader, Outputs);
                    else if (tokens[0].StartsWith("//===") && tokens[1].Equals("Local"))
                        VariableReader(reader, Locals);

                    line = reader.ReadLine();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
               Main.Migrate.MainManager.WriteError(ex.Message);
            }


            return variables;
        }

        private void VariableReader(StreamReader reader, ArrayList list)
        {
            string line = string.Empty;
            line = reader.ReadLine();
            line = line.Trim();
            while (line != null && line != "" && (!line.StartsWith("//==")))
            {
                list.Add(line.Substring(0, line.IndexOf(';')));

                line = reader.ReadLine();
                line = line.Trim();
            }

        }

    }
}
