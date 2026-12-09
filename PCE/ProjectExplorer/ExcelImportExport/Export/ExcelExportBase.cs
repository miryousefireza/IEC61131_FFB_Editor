using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Windows.Forms;
using DXS.PCE.Main.Migrate;
using ExcelImportExport;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.Export
{
    public abstract class ExcelExportBase
    {
        //the resulting excelworksheets
        protected Dictionary<string, ExcelWorksheet> sheets;

        public ExcelExportBase()
        {
            sheets = new Dictionary<string, ExcelWorksheet>();
        }



        //the return type shows that if the operation has been successful to 
        //gather any data to show it to user or not
        public bool WriteDataToExcel( string excelFileName)
        {
            try
            {
                if (sheets.Count < 1 && !(this is BlockHMIViewExport))
                    return false;
                var sheetNames = new ArrayList(sheets.Keys);
                var exporter = new ExcelExporter(sheetNames);

                foreach (string sheetName in sheetNames)
                {
                    try
                    {
                        MainManager.WriteInfo("Writing \"" + sheetName + "\" to Excel with " + sheets[sheetName].Rows.Count +" Rows");
                        exporter.WriteDataToSheet((ExcelWorksheet) sheets[sheetName], sheetName);
                        MainManager.WriteInfo("Writing \"" + sheetName + "\" to Excel finished");
                        MainManager.CollectGC();
                        Application.DoEvents();

                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError("Sheetname:" +sheetName + "\t"  + e.Message);
                    }
                }

                var destFilePath = Util.GetDestFileNameInteractive(excelFileName); 
                if(string.IsNullOrEmpty(destFilePath))
                    return false;
                Main.Migrate.MainManager.WriteInfo("Finalizing "+destFilePath);
                exporter.Finalize(destFilePath);             
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return false;
        }
    }
}
