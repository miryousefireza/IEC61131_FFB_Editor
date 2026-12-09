using System;
using System.Collections.Generic;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using System.Collections;
using System.Reflection;
using DXS.PCE.Versioning;
using ExcelImportExport;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.Export
{
    public class BlockHMIViewExport : ExcelExportBase
    {

        #region variables

        //used to keep track of number of properties dynamically added to the cardSheet 

        private ExcelWorksheet BlockViewSheet;
        //this sheet is used to maintain assemblyQualifiedNames to be used by reflection in import operation
        private ExcelWorksheet mapperSheet;

        #endregion

        #region Constructors

        public BlockHMIViewExport()
        {
            Initialize();
        }

        /// <summary>
        /// this function is used to add multiple hse devices' prop.s to one file
        /// </summary>
        public BlockHMIViewExport(Hashtable passedSheets)
        {
            BlockViewSheet = (ExcelWorksheet)passedSheets["blockview sheet"];
            mapperSheet = (ExcelWorksheet)passedSheets["mapper sheet"];

            Initialize();
        }

        private void Initialize()
        {
            //initializations and adding static column names for each type of object

            if (BlockViewSheet == null || BlockViewSheet.columnsAndIndices.Count == 0)
            {
                BlockViewSheet = new ExcelWorksheet();
                BlockViewSheet.columnsAndIndices.Add("BlockTag", 1);
                BlockViewSheet.columnsAndIndices.Add("View1Count", 2);
                BlockViewSheet.columnsAndIndices.Add("View2Count", 3);
                BlockViewSheet.columnsAndIndices.Add("View3Count", 4);
                BlockViewSheet.columnsAndIndices.Add("View4Count", 5);
                BlockViewSheet.columnsAndIndices.Add("TotalCount", 6);
                BlockViewSheet.columnsAndIndices.Add("Used in HMI", 7);
                BlockViewSheet.columnsAndIndices.Add("HMI Use Description", 8);
                BlockViewSheet.columnsAndIndices.Add("View1Size", 9);
                BlockViewSheet.columnsAndIndices.Add("View2Size", 10);
                BlockViewSheet.columnsAndIndices.Add("View3Size", 11);
                BlockViewSheet.columnsAndIndices.Add("View4Size", 12);
                sheets.Add("BlockViewCount",BlockViewSheet);
            }

            if (mapperSheet == null || mapperSheet.columnsAndIndices.Count == 0)
            {
                mapperSheet = new ExcelWorksheet();
                mapperSheet.columnsAndIndices.Add("name", 1);
                mapperSheet.columnsAndIndices.Add("qualifiedName", 2);
                mapperSheet.VisibleToUser = false;
            }

            sheets.Add("mapper sheet", mapperSheet);
        }

        #endregion

        #region Methods

        /// <summary>
        /// This function iteratively reads and exports the values for objects under HardwareConfiguration
        /// </summary>
        public void GetDataIntoSheets(Dictionary<FbdFunctionBlock,List<string>> fbsViewCount)
        {
            //used to check for the columnNames added previously to the cardSheet
            ArrayList currentcardpropertyColumnName;
            ArrayList addedMapperClassNames;

            Hashtable mapperRow;

            addedMapperClassNames = new ArrayList();

            //one work sheet for all racks
            foreach (KeyValuePair<FbdFunctionBlock, List<string>> pair in fbsViewCount)
            {
                var fb = pair.Key as FbdFunctionBlock;
                var viewCounts = pair.Value ;

                //evaluating and adding row to rack worksheet here
                var fbRow = new Hashtable();
                fbRow.Add(1, fb.BlockTag);
                fbRow.Add(2, viewCounts[0]);
                fbRow.Add(3, viewCounts[1]);
                fbRow.Add(4, viewCounts[2]);
                fbRow.Add(5, viewCounts[3]);
                fbRow.Add(6, viewCounts[4]);
                fbRow.Add(7, fb.UsedInHMI);
                fbRow.Add(8, fb.UseInHMIDescription);
                fbRow.Add(9, viewCounts[5]);
                fbRow.Add(10, viewCounts[6]);
                fbRow.Add(11, viewCounts[7]);
                fbRow.Add(12, viewCounts[8]);

                //if (BlockViewSheet.Rows != 0)
                BlockViewSheet.AddNewRow(fbRow);

            }//end of foreach(RackConfiguration...
        }

        /// <summary>
        /// this function calls Exporter class functions to write the extracted object data to excel file
        /// </summary>
        public void WriteDataToExcel()
        {
            if (BlockViewSheet == null )
                return;

            if (!Util.ExcelIsInstalled())
                return;

            base.WriteDataToExcel("BlockViewCount");
            
        }

        /// <summary>
        /// returns made sheets without writing them to file
        /// called from exporter of parent objects!!
        /// </summary>
        /// <returns>Hashtable of ExcelWorksheet</returns>
        public Dictionary<string,ExcelWorksheet> GetSheets()
        {
            if (BlockViewSheet == null )
                return null;

            return sheets;
        }

        #endregion

    }


}

