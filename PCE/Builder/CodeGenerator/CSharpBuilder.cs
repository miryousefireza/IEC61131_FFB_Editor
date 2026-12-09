using System;
using System.CodeDom.Compiler;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using Microsoft.CSharp;

namespace DXS.PCE.Builder.CodeGenerator
{
    public class CSharpBuilder
    {
        private CompilerParameters compilerParameters;
        private CSharpCodeProvider cSarpCodeProvider;
/*
        private string[] defaultFileSources;
*/

        public CSharpBuilder()
        {
            cSarpCodeProvider = new CSharpCodeProvider();
            compilerParameters = new CompilerParameters();
            // Generate a class library instead of executable.
            compilerParameters.GenerateExecutable = false;

            // Set the assembly file name to generate.

            compilerParameters.OutputAssembly = "FFB.dll";

            // Generate debug information.
            compilerParameters.IncludeDebugInformation = true;

            // Add an assembly reference.            
            compilerParameters.ReferencedAssemblies.Add("System.dll");
            compilerParameters.ReferencedAssemblies.Add("PouBase.dll");
            //compilerParameters.ReferencedAssemblies.Add("FarineHMIDAL.dll");


            // Save the assembly as a physical file.            

            compilerParameters.GenerateInMemory = false;


            // Set the level at which the compiler 
            // should start displaying warnings.
            compilerParameters.WarningLevel = 3;

            // Set whether to treat all warnings as errors.
            compilerParameters.TreatWarningsAsErrors = false;

            // Set compiler argument to optimize output.
            //"/nowarn:183,184,602,612,626,672,679,1030,1200,1201,1202,1203,1522,1570,1574,1580,1581,1584,1589,1590,1592,1596,1598,1607,2002,2014,2023,3012,5000"
            compilerParameters.CompilerOptions = "/optimize";

            // Set a temporary files collection.
            // The TempFileCollection stores the temporary files
            // generated during a build in the current directory,
            // and does not delete them after compilation.
            compilerParameters.TempFiles = new TempFileCollection(".", false);
        }

        public CompilerResults BuildAssembly(string[] sources)
        {
            string sourceFileName = Path.ChangeExtension(compilerParameters.OutputAssembly, "cs");
            StreamWriter w = new StreamWriter(sourceFileName);
            try
            {
                w.Write(sources[0]);
                w.Close();
                string[] sourceFileNames = new string[1];
                sourceFileNames[0] = sourceFileName;
                CompilerResults compilerResults =
                    cSarpCodeProvider.CompileAssemblyFromFile(compilerParameters, sourceFileNames);
                if (compilerResults.Errors.HasErrors)
                    DialogManager.ShowError(compilerResults.Errors[0].ToString());
                return compilerResults;
            }
            catch (Exception e)
            {
                w.Close();
                DialogManager.ShowError(e.Message);
                return null;
            }
        }
    }
}