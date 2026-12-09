using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.DataTypes;
using ExcelImportExport;
using Enum = System.Enum;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport
{
    public abstract class ImportFromExcel : ProjectImportExport
    {
        public static bool IsImportFromExcel { get; set; }
        protected List<int> ExperssionsLocalIds
        {
            get
            {
                var experssionsLocalIds = FbdInputExpressions.Select(k => k.LocalId).ToList();
                return experssionsLocalIds;
            }
        }                       

        public virtual bool ReadFileAndCheckIt()
        {
            try
            {
                ProjectImportExport.ExcelProgressManager.MainTaskName = "Read Excel from file...";
                ClearAllList();
                var importer = new ExcelImporter();
                ExcelProgressManager.HideProgressForm();
                var filePath = Util.OpenInteractive();
                ExcelProgressManager.RestoreProgressForm();
                Hashtable sheets = importer.ReadExcelFile(filePath);
                if (sheets == null)
                {
                    MainManager.WriteError("Error On Checking Excel File, Import Failed.");
                    return false;
                }

                FunctionSheet = (ExcelWorksheet) sheets[FunctionSheetName];
                ExpressionSheet = (ExcelWorksheet) sheets[ExpressionSheetName];
                LinkSheet = (ExcelWorksheet) sheets[LinkSheetName];
                ParameterSheet = (ExcelWorksheet) sheets[ParameterSheetName];
                ChannelSheet = (ExcelWorksheet) sheets[ChannelSheetName];
                RackSheet = (ExcelWorksheet) sheets[RackSheetName];
                ModbusLinks = (ExcelWorksheet)sheets[ModbusLinkName];
                SlotSheet = (ExcelWorksheet) sheets[SlotSheetName];
                DeviceSheet = (ExcelWorksheet) sheets[DeviceSheetName];
                ControlStrategiesSheet = (ExcelWorksheet) sheets[ControlStrategiesName];
                LabelSheet = (ExcelWorksheet) sheets[LabelSheetName];
                ScheduleSheet = (ExcelWorksheet) sheets[SchedulesSheetName];
                H1LinksSheet = (ExcelWorksheet)sheets[H1LinkName];
                ProjectImportExport.ExcelProgressManager.MainTaskName = "Check Excel...";
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }

        }

        protected virtual bool CheckWorkSheet()
        {
            return true;
        }

        public virtual bool DoImportFromExcel()
        {
            Main.Docking.DesktopManager.Instance.CloseAll();           
            return true;
        }

        #region Import Methods

        private TreeNode FindTreeNodeForImportDevice(string parentName)
        {
            var parts = parentName.Split('.');
            var node = ProjectExplorer.Instance.FindNode(parts[0]);
            for (int i = 1; i < parts.Length; i++)
            {
                foreach (TreeNode childNode in node.Nodes)
                {
                    if(childNode.Text == parts[i])
                    {
                        node = childNode;
                        break;
                    } 
                }
            }
            return node;
        }

        protected void ImportDevices()
        {
           
        }

       

        

        protected void ImportFunctionBlocks(out int numberOfImportedBlocks, List<string> mustUpdateSchedule)
        {
            Page currentPage = null;
            numberOfImportedBlocks = 0;
            IsImportFromExcel = true;
            try
            {
                MainManager.WriteInfo("Start Importing FunctionBlocks....");

                var fbTags1 = new List<string>();
                int w = 0;
                numberOfImportedBlocks = 0;
                ExcelProgressManager.SetSubProgress(FbdFunctionBlocks.Count * 2);
                foreach (SheetRowFbdFunctionBlock fbs in FbdFunctionBlocks)
                {
                    Application.DoEvents();
                    ExcelProgressManager.SubTaskName = "Reading Block \""+fbs.BlockTag+"\" from Excel... " ;
                    if (fbTags1.Contains(fbs.BlockTag))
                        MainManager.WriteError("Duplicate FB "+fbs.BlockTag + " Indexes "+FbdFunctionBlocks.IndexOf(fbs)+" and "+w);
                    fbTags1.Add(fbs.BlockTag);
                    w++;
                    ExcelProgressManager.SubTaskValue++;
                    if (ExcelProgressManager.Cancel)
                    {
                        numberOfImportedBlocks = w;
                        return;
                    }
                }
                numberOfImportedBlocks = w;                
            
                
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                IsImportFromExcel = false;
                SaveCurrentPage(currentPage);
                MainManager.WriteInfo("Import FunctionBlocks Done.");
            }
        }

        

        protected void ImportLabels()
        {
            Page currentPage = null;
            try
            {                
                MainManager.WriteInfo("Start Importing Labels....");
                ExcelProgressManager.SetSubProgress(Labels.Count);            
                foreach (var fbdSheetRow in Labels)
                {
                    ExcelProgressManager.SubTaskName = "Improt Label " + fbdSheetRow.Label;                                      
                     continue;
                    
    
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                SaveCurrentPage(currentPage);
                MainManager.WriteInfo("Import FunctionBlocks Done.");
            }
        }

        protected void ImportLinks()
        {
            try
            {
                MainManager.WriteInfo("Start Importing Links....");
                ExcelProgressManager.SetSubProgress(Links.Count);
                foreach (var sheetRow in Links)
                {
                    ExcelProgressManager.SubTaskName = "Improt Link " + sheetRow.ToString(); 
                    sheetRow.AddLink();
                    ExcelProgressManager.SubTaskValue++;
                    if (ExcelProgressManager.Cancel)
                        return;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                MainManager.WriteInfo("Import Links Done.");
            }
        }

        protected void ImportExperssions()
        {
            Page currentPage = null;
            try
            {
                MainManager.WriteInfo("Start Experssions Links....");
                ExcelProgressManager.SetSubProgress(FbdInputExpressions.Count);  
                foreach (var sheetRow in FbdInputExpressions)
                {
                    ExcelProgressManager.SubTaskName = "Improt Expressions " + sheetRow.Expression;                 
                    
            
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                SaveCurrentPage(currentPage);
                MainManager.WriteInfo("Import Experssions Done.");
            }
        }

        protected void ImportParameters()
        {
            Page currentPage = null;
            try
            {
                MainManager.WriteInfo("Start Import Parameters ....");                          
                var blockParameterDic = new Dictionary<string, List<SheetRowParameterValue>>();
                foreach (var sheetRow in Parameters)
                {
                    var key = sheetRow.GroupingBlockKey;
                    if (!blockParameterDic.ContainsKey(key))
                        blockParameterDic.Add(key, new List<SheetRowParameterValue>());
                    blockParameterDic[key].Add(sheetRow);
                }
                ExcelProgressManager.SetSubProgress(blockParameterDic.Count);
                foreach (var blockParameter in blockParameterDic)
                {
                    if (blockParameter.Value.Count > 0)
                    {
                        ExcelProgressManager.SubTaskName = "Improt Parameter of Block " + blockParameter.Key;
                        FbdFunctionBlock fb = null;
                        var blockOfParameter = blockParameter.Value[0];
                        
                        
                        if (fb != null)
                            foreach (var sheetRowParameterValue in blockParameter.Value)
                            {
                                SetBlockParameter(fb, sheetRowParameterValue);
                            }
                        var page = fb.ParentBody.GetPage();
                        if (currentPage == null)
                            currentPage = page;
                        MainManager.CollectGC();

                        if (page != currentPage)
                            SavePrvPageAnsSetCurrentPage(page,ref currentPage);
                   
                        ExcelProgressManager.SubTaskValue++;
                        if (ExcelProgressManager.Cancel)
                            return;
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                SaveCurrentPage(currentPage);
                MainManager.WriteInfo("Import Parameters Done.");
            }
        }

        protected void SetBlockParameter(FbdFunctionBlock fbdFunctionBlock, SheetRowParameterValue parameterValue)
        {
            try
            {                              
                var variable = fbdFunctionBlock.InstanceVariableManager.InOutVars[parameterValue.VariableName];
                if(variable == null)
                    variable = fbdFunctionBlock.InstanceVariableManager.InputVars[parameterValue.VariableName];
                if (variable == null)
                    variable = fbdFunctionBlock.InstanceVariableManager.OutputVars[parameterValue.VariableName];
               if (variable == null)
                   variable = fbdFunctionBlock.InstanceVariableManager.LocalVars[parameterValue.VariableName];
                
                 //var variable = variables[parameterValue.VariableName];
                    if (variable == null)
                    {
                        MainManager.WriteError("ImportFromExcel: Variable " + fbdFunctionBlock.BlockTag + "." +
                                               parameterValue.VariableName + " was not found");
                        return;
                    }
                    if (!string.IsNullOrEmpty(parameterValue.FieldName))
                    {
                        var strctType = variable.Type.SourceDT.GetLeafType().BaseType as Struct;
                        var arrayType = variable.Type.SourceDT.GetLeafType().BaseType as DataTypes.Array;
                        if (strctType != null)
                        {
                            var field = strctType.Fields[parameterValue.FieldName];
                            variable.SetFieldValueFromDisplayValue(parameterValue.VariableValue, field.Name);
                            variable.HasPendingOffLineChanges = true;
                            variable.Modified = true;
                        }
                        if(arrayType != null)
                        {
                            var index = int.Parse(parameterValue.FieldName);
                            var variableArray = variable.InitialValueObj as ArrayValue;
                            if (variableArray != null)
                            {
                                variableArray.ArrayValues[index].Value = new LiteralValue(parameterValue.VariableValue);
                            }
                            variable.HasPendingOffLineChanges = true;
                            variable.Modified = true;
                        }
                    }
                    else
                    {
                        try
                        {
                            var res = variable.GetOfflineValueFromDisplayText(parameterValue.VariableValue);
                            if (res != "-1")
                                variable.InitialValue = res;
                            else
                                variable.InitialValue = parameterValue.VariableValue;
                        }
                        catch (Exception e)
                        {
                            variable.InitialValue = parameterValue.VariableValue;
                        }
                        var v = variable.DisplayOfflineValue;
                        variable.HasPendingOffLineChanges = true;
                        variable.Modified = true;
                    }
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        #endregion

        #region Check Methods

        protected string ExcelRowIndexMessage(int rowIndex, string sheetName)
        {
            var res = string.Format(" Excel Work Sheet is: '{0}', Row Index  is: '{1}'", sheetName, rowIndex);
            return res;
        }

        protected bool CheckFlexibleBlock()
        {
            try
            {
                var ffbRootNode = XmlTreeView.Instance.GetChildInWholeTree("Flexible Function Blocks", null);
                if (ffbRootNode == null)
                {
                    var err = new GeneralErrorElement("Library Node not found.");
                    AddError(err);
                    return false;
                }
                var res = true;
                var rowIndex = 2;
                foreach (var sheetRow in FbdFunctionBlocks)
                {
                    if (sheetRow.DDItemID > 3000)
                    {
                        rowIndex++;
                        continue;
                    }
                    var flexibleNode = XmlTreeView.Instance.GetChildInWholeTree(sheetRow.Type, ffbRootNode);
                    if (flexibleNode == null)
                    {
                        res = false;
                        var err = new GeneralErrorElement(string.Format(
                            "Flexible with type '{0}' not found in project for importing '{1}' block." +
                            ExcelRowIndexMessage(rowIndex, FunctionSheetName), sheetRow.Type, sheetRow.BlockTag));
                        AddError(err);
                    }
                    rowIndex++;
                }
                return res;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        private Dictionary<string, FbdFunctionBlock> GetControlStrategiesBlockNames()
        {
            var res =/* (from f in ControlStrategiesRoot.GetBlocks()
                       where f.ContainerControlStrategy != null
                       group f by f.ContainerControlStrategy.PouName
                       into g
                       select new
                                  {
                                      Key = g.Key,
                                      Value = g.Select(k => k).ToList()
                                  }).ToDictionary(k => k.Key, k => k.Value);*/
                new Dictionary<string, FbdFunctionBlock>();
            
            return res;
        }

       

        private void AddError(ErrorElementBase error)
        {
            Errors.Add(error);
        }
        protected bool CheckKeys()
        {
            var rowIndex = 2;
            var checkKeyErrors = new List<string>();
            try
            {

                foreach (var sheetRow in DeviceFarinehTypes)
                {
                    if (!DevicesRacksSlots.ContainsKey(sheetRow.DeviceTag))
                        DevicesRacksSlots.Add(sheetRow.DeviceTag, new Dictionary<string, List<string>>());
                    else
                    {
                        var errMsg = string.Format(
                            "Device Tag '{0}' must be unique." + ExcelRowIndexMessage(rowIndex, DeviceSheetName),
                            sheetRow.DeviceTag);
                        var ErrorElement = new GeneralErrorElement(errMsg);
                        AddError(ErrorElement);
                    }
                    rowIndex++;
                }
                rowIndex = 2;

                var selectedNodePath = "";
                var selectedNode = XmlTreeView.Instance.SelectedNode;
                            
                rowIndex = 2;
                rowIndex = 2;
                rowIndex = 2;

                rowIndex = 2;
                var blockNames_Blocks = GetControlStrategiesBlockNames();
                var  blockNamesFromOtherCses = new Dictionary<string,FbdFunctionBlock>();
               
                foreach (var blockName in blockNames_Blocks)
                {
                    blockNamesFromOtherCses.Add(blockName.Key,blockName.Value);
                }
                foreach (var sheetRow in FbdFunctionBlocks)
                {

                    if (blockNamesFromOtherCses.ContainsKey(sheetRow.BlockTag))
                    {
                        var errMsg = string.Format(
                            "BlockTag '{0}' must be unique; Existing block \"" +
                             "." +
                            sheetRow.BlockTag + "\" contains block with the same tag." +
                            ExcelRowIndexMessage(rowIndex, FunctionSheetName),
                            sheetRow.BlockTag);
                        var err = new FBDErrorElement(errMsg, blockNamesFromOtherCses[sheetRow.BlockTag]);
                        AddError(err);
                    }


                    if (!BlocksKeys.ContainsKey(sheetRow.BlockTag))
                        BlocksKeys.Add(sheetRow.BlockTag,null);
                    else
                    {
                        var errMsg = string.Format(
                            "BlockTag '{0}' must be unique." + ExcelRowIndexMessage(rowIndex, FunctionSheetName),
                            sheetRow.BlockTag);
                        var err = new FBDErrorElement(errMsg, BlocksKeys[sheetRow.BlockTag]);
                    }

                    if (true)
                    {
                        var errMsg = string.Format(
                            "ControlSterategy of block with tag '{0}' is not found in ControlSterategy list." +
                            ExcelRowIndexMessage(rowIndex, FunctionSheetName));

                        var err = new GeneralErrorElement(errMsg);
                        AddError(err)
                        ;}
                    
                    rowIndex++;
                }

                rowIndex = 2;
                

                rowIndex = 2;
                foreach (var sheetRow in Parameters)
                {
                    if (!BlocksKeys.ContainsKey(sheetRow.BlockTag))
                    {
                        var msg = string.Format(
                            "block with tag '{0}' of variable '{1}' is not found in blocks list." +
                            ExcelRowIndexMessage(rowIndex, ParameterSheetName),
                            sheetRow.BlockTag, sheetRow.VariableName);
                        var err =new GeneralErrorElement(msg);
                        AddError(err);}
                    rowIndex++;
                }
                rowIndex = 2;

                foreach (var sheetRow in Links)
                {

                    if (!BlocksKeys.ContainsKey(sheetRow.SourceBlockTag) && !ExperssionsLocalIds.Contains(sheetRow.SourceID))
                    {
                        var msg = string.Format(
                                "Link Source block ('{0}') was not found in blocks list" +
                                ExcelRowIndexMessage(rowIndex, LinkSheetName),
                                sheetRow.SourceBlockTag);

                        var genErr = new GeneralErrorElement(msg);
                        AddError(genErr);
                    }

                    if (!BlocksKeys.ContainsKey(sheetRow.DestinationBlockTag) && !ExperssionsLocalIds.Contains(sheetRow.DestinationID))
                    {
                        var msg = string.Format(
                            "Link Destination Block ('{0}') invalid" +
                            ExcelRowIndexMessage(rowIndex, LinkSheetName),
                            sheetRow.DestinationBlockTag);
                        AddError(new GeneralErrorElement(msg));
                    }
                    if (!string.IsNullOrEmpty(sheetRow.SourceBlockTag) && !BlocksKeys.ContainsKey(sheetRow.SourceBlockTag) && ExperssionsLocalIds.Contains(sheetRow.SourceID))
                    {
                        if (!blockNamesFromOtherCses.ContainsKey(sheetRow.SourceBlockTag))
                        {
                            var msg = string.Format(
                                  "Link Source block ('{0}') was not found in blocks list for create Experssions Link" +
                                  ExcelRowIndexMessage(rowIndex, LinkSheetName),
                                  sheetRow.SourceBlockTag);

                            var genErr = new GeneralErrorElement(msg);
                            AddError(genErr);
                        }
                    }
                    if (!string.IsNullOrEmpty(sheetRow.DestinationBlockTag) && !BlocksKeys.ContainsKey(sheetRow.DestinationBlockTag) && ExperssionsLocalIds.Contains(sheetRow.DestinationID))
                    {
                        if (!blockNamesFromOtherCses.ContainsKey(sheetRow.DestinationBlockTag))
                        {
                            var msg = string.Format(
                                  "Link Destination block ('{0}') was not found in blocks list for create Experssions Link" +
                                  ExcelRowIndexMessage(rowIndex, LinkSheetName),
                                  sheetRow.SourceBlockTag);

                            var genErr = new GeneralErrorElement(msg);
                            AddError(genErr);
                        }
                    }
                    rowIndex++;
                }
                rowIndex = 2;
                foreach (var sheetRow in FbdInputExpressions)
                {
                    

                    if (sheetRow.Expression.Contains(".") && sheetRow.IsConstantExpression == false.ToString())
                    {
                        var blockName = sheetRow.Expression.Split('.')[0];
                        if (blockName.StartsWith("(") && !blockName.EndsWith(")"))
                            blockName = blockName.TrimStart('(');
                        var foundBlockInCs = false;
                        if (!foundBlockInCs)
                        {
                            foreach (var fbSheetRow in FbdFunctionBlocks)
                            {
                                if (string.Equals(fbSheetRow.BlockTag , blockName , StringComparison.OrdinalIgnoreCase)&& false)
                                {
                                    foundBlockInCs = true;
                                    break;
                                }
                            }
                        
                        }
                        if (!foundBlockInCs)
                        {
                            var msg = string.Format(
                              "block '{0}' of Expressions is not found in ControlSterategy {1}." +
                              ExcelRowIndexMessage(rowIndex, ExpressionSheetName),
                              blockName, "");
                            var genErr = new GeneralErrorElement(msg);
                            AddError(genErr);
                        }

                    }
                    rowIndex++;
                }

              

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            var res = Errors.Count == 0;//(checkKeyErrors.Count == 0);
            //Errors.AddRange(checkKeyErrors);
            //MainManager.ErrorManager.AddErrors(Errors);
            return res;
        }

        protected bool CheckImportDevices()
        {
            try
            {
                string errorMessage;
                var verify = new SheetRowDeviceFarinehType();
                var b = verify.VerifyExcelWorksheetColimnsAndIndeces(DeviceSheet.columnsAndIndices, out errorMessage);
                if (!b && !string.IsNullOrEmpty(errorMessage))
                    Errors.Add(new GeneralErrorElement(errorMessage));
                var rowIndex = 2;
                foreach (var sheetRow in DeviceFarinehTypes)
                {
                    string err;
                    b &= sheetRow.IsValidRow(out err, rowIndex);
                    if (!string.IsNullOrEmpty(err))
                        Errors.Add(new GeneralErrorElement(err));
                    rowIndex++;
                }
                return b;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

  

   

        protected bool CheckImportFunctionBlocks()
        {
            try
            {
                string errorMessage;
                var verify = new SheetRowFbdFunctionBlock();
                var b = verify.VerifyExcelWorksheetColimnsAndIndeces(FunctionSheet.columnsAndIndices, out errorMessage);
                if (!b && !string.IsNullOrEmpty(errorMessage))
                    Errors.Add(new GeneralErrorElement(errorMessage));
                var rowIndex = 2;
                foreach (var sheetRow in FbdFunctionBlocks)
                {
                    string err;
                    b &= sheetRow.IsValidRow(out err, rowIndex);
                    if (!string.IsNullOrEmpty(err))
                        Errors.Add(new GeneralErrorElement(err));
                    rowIndex++;
                }
                return b;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        protected bool CheckImportLabels()
        {
            try
            {
                string errorMessage;
                var verify = new SheetRowFbdLabel();
                var b = verify.VerifyExcelWorksheetColimnsAndIndeces(LabelSheet.columnsAndIndices, out errorMessage);
                if (!b && !string.IsNullOrEmpty(errorMessage))
                    Errors.Add(new GeneralErrorElement(errorMessage));
                var rowIndex = 2;
                foreach (var sheetRow in Labels)
                {
                    string err;
                    b &= sheetRow.IsValidRow(out err, rowIndex);
                    if (!string.IsNullOrEmpty(err))
                        Errors.Add(new GeneralErrorElement(err));
                    rowIndex++;
                }
                return b;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        protected bool CheckImportLinks()
        {
            try
            {
                string errorMessage;
                var verify = new SheetRowFbdLink();
                var b = verify.VerifyExcelWorksheetColimnsAndIndeces(LinkSheet.columnsAndIndices, out errorMessage);
                if (!b && !string.IsNullOrEmpty(errorMessage))
                    Errors.Add(new GeneralErrorElement(errorMessage));
                var rowIndex = 2;
                foreach (var sheetRow in Links)
                {
                    string err;
                    b &= sheetRow.IsValidRow(out err, rowIndex, ExperssionsLocalIds);
                    if (!string.IsNullOrEmpty(err))
                        Errors.Add(new GeneralErrorElement(err));
                    rowIndex++;
                }
                return b;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        protected bool CheckImportExperssions()
        {
            try
            {
                string errorMessage;
                var verify = new SheetRowFBDInputExpression();
                var b = verify.VerifyExcelWorksheetColimnsAndIndeces(ExpressionSheet.columnsAndIndices, out errorMessage);
                if (!b && !string.IsNullOrEmpty(errorMessage))
                    Errors.Add(new GeneralErrorElement(errorMessage));
                var rowIndex = 2;
                foreach (var sheetRow in FbdInputExpressions)
                {
                    string err;
                    b &= sheetRow.IsValidRow(out err, rowIndex);
                    if (!string.IsNullOrEmpty(err))
                        Errors.Add(new GeneralErrorElement(err));
                    rowIndex++;
                }
                return b;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        protected bool CheckImportParameters()
        {
            try
            {
                string errorMessage;
                var verify = new SheetRowParameterValue();
                var b = verify.VerifyExcelWorksheetColimnsAndIndeces(ParameterSheet.columnsAndIndices, out errorMessage);
                if (!b && !string.IsNullOrEmpty(errorMessage))
                    Errors.Add(new GeneralErrorElement(errorMessage));
                var rowIndex = 2;
                foreach (var sheetRow in Parameters)
                {
                    string err;
                    b &= sheetRow.IsValidRow(out err, rowIndex);
                    if (!string.IsNullOrEmpty(err))
                        Errors.Add(new GeneralErrorElement(err));
                    rowIndex++;
                }
                return b;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        protected bool CheckImportLocalIds()
        {
            try
            {
                var excelLocalIdsInCses = new Dictionary<string, List<int>>();
                
                             



                var localIdsInCses = new Dictionary<string, List<int>>();
                var b = true;
                var rowIndex = 2;
               
           
                rowIndex = 2;            
                foreach (var sheetRow in FbdInputExpressions)
                {
                   
                    b &= CheckLocalIds(localIdsInCses, "" , sheetRow.LocalId, rowIndex, ExpressionSheetName);
                    rowIndex++;
                }

                rowIndex = 2;
                
                return b;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

       
        private bool CheckLocalIds(Dictionary<string, List<int>> localIdsInCses, string csName, int localId, int rowIndex, string sheetName)
        {
            try
            {
                if(localId < 1)
                    return true;
                if (!localIdsInCses.ContainsKey(csName))
                    localIdsInCses.Add(csName, new List<int>());
                if (localIdsInCses[csName].Contains(localId))
                {
                    var errorMessage =
                        string.Format(
                            "Local Id in ControlSterategy '{0}' must be uniqe in row '{1}' in '{2}' sheet",
                            csName, rowIndex, sheetName);
                    Errors.Add(new GeneralErrorElement(errorMessage));
                    return false;
                }
                localIdsInCses[csName].Add(localId);
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }

        }

        protected void CheckWorkSheet(ExcelWorksheet excelWorksheet, string excelWorckSheetName, ExcelSheetRow verify)
        {
            if (excelWorksheet == null)
                Errors.Add(new GeneralErrorElement(string.Format("Sheet with name '{0}' not found in Excel file.", excelWorckSheetName)));
            else
            {
                string errorMessage;
                var b = verify.VerifyExcelWorksheetColimnsAndIndeces(excelWorksheet.columnsAndIndices, out errorMessage, excelWorckSheetName);
                if (!b && !string.IsNullOrEmpty(errorMessage))
                    Errors.Add(new GeneralErrorElement(errorMessage));
            }
        }


        #endregion
       
        public Dictionary<string, string> GetSchedulePrvItemCollection()
        {
        
            return null;                                                                      

        }

        private static Page SavePrvPageAnsSetCurrentPage(Page page, ref Page currentPage)
        {
            try
            {
                if (currentPage!=null)
                    SaveCurrentPage(currentPage);
                currentPage = page;
                DesktopManager.Instance.OpenEditor(page, "", null);
                page.Editor.UndoManager.PushAction(new ForceSaveAction(page.Editor));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return currentPage;
        }

        private static void SaveCurrentPage(Page currentPage)
        {
            if (currentPage != null && AutoSavedProject)
            {
                var name = currentPage.Text;
                if (currentPage.RelatedTreeNode != null)
                    name = currentPage.RelatedTreeNode.Text;
                MainManager.WriteInfo("Saving Editor " + name + " ...");
                currentPage.Editor.SaveEditorData();
                MainManager.WriteInfo("Saving Editor " + name + " succeeded...");
                MainManager.WriteInfo("Closing Page " + name + " ...");
                DesktopManager.Instance.ClosePage(currentPage);
            }
            else if (currentPage != null)
            {
                DesktopManager.Instance.OpenEditor(currentPage, "", null);
                currentPage.Editor.UndoManager.PushAction(new ForceSaveAction(null));
                currentPage.Editor.SaveEditorData();
                DesktopManager.MarkPageNameAsDirty(currentPage);
                DesktopManager.Instance.ClosePage(currentPage);
            }
        }
    }

    public class ProjectImportFromExcel : ImportFromExcel
    {        
        public override bool ReadFileAndCheckIt()
        {
            try
            {
                MainManager.WriteInfo("Start Check Importing....");
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();
                var readBase = base.ReadFileAndCheckIt();
                if(!readBase)
                    return false;
                if (!CheckWorkSheet())
                    return false;
                LoadAllSheetRows();

                bool check = true;
                ExcelProgressManager.SetSubProgress(14);
                ExcelProgressManager.SubTaskName = "Checking Devices...";
                check &= CheckImportDevices();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                                          


                

                ExcelProgressManager.SubTaskName = "Checking Local Ids...";
                check &= CheckImportLocalIds();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Blocks...";
                check &= CheckImportFunctionBlocks();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Links...";
                check &= CheckImportLinks();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Experssions...";
                check &= CheckImportExperssions();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Parameters...";
                check &= CheckImportParameters();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Valid Keys...";
                check &= CheckKeys();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Blocks...";
                check &= CheckFlexibleBlock();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Labels...";
                check &= CheckImportLabels();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                if (!check || Errors.Count > 0)
                {
                    var errors = string.Join(Environment.NewLine, Errors);
                    MainManager.WriteError("Error On Checking Excel File, Import Failed.");
                                           //" Errors Are:" + Environment.NewLine + errors);
                    return false;
                }
                MainManager.WriteInfo("Check Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            finally
            {
                MainManager.ErrorManager.AddErrors(Errors);
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;
        }

        protected override bool CheckWorkSheet()
        {
            CheckWorkSheet(FunctionSheet, FunctionSheetName, new SheetRowFbdFunctionBlock());
            CheckWorkSheet(ExpressionSheet, ExpressionSheetName, new SheetRowFBDInputExpression());
            CheckWorkSheet(LinkSheet, LinkSheetName, new SheetRowFbdLink());
            CheckWorkSheet(ParameterSheet, ParameterSheetName, new SheetRowParameterValue());
            CheckWorkSheet(H1LinksSheet, H1LinkName, new SheetRowH1_ItemSheetrow());
            CheckWorkSheet(DeviceSheet, DeviceSheetName, new SheetRowDeviceFarinehType());
            CheckWorkSheet(LabelSheet, LabelSheetName, new SheetRowFbdLabel());
            return Errors.Count == 0;
        }

        public override bool DoImportFromExcel()
        {
            try
            {
                MainManager.WriteInfo("Start Importing....");
                base.DoImportFromExcel();
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();

                #region Import Actions

                ExcelProgressManager.MainTaskName = "Import Devices..."; 
                ImportDevices();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }

                
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

               
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

               
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Blocks...";

                int numberOfImportedBlocks = 0;
                var mustUpdateSchedule = new List<string>();
                ImportFunctionBlocks(out numberOfImportedBlocks, mustUpdateSchedule);
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Experssions...";
                ImportExperssions();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Links...";
                ImportLinks();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Parameters...";
                ImportParameters();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Labels...";
                ImportLabels();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                //Auto Schedule
                //ScheduleCollection.Instance.UpdateDeviceList();
                //foreach (var deviceSchedule in ScheduleCollection.Instance.DeviceSchedules)
                //{
                //    if (mustUpdateSchedule.Contains(deviceSchedule.DeviceTagName))
                //        deviceSchedule.AutomaticScheduleClusterLevel();
                //} 
                               
                XmlTreeView.Instance.AddAction(new ForceSaveAction(XmlTreeView.Instance));
                MainManager.SaveProject(true);
                Main.Docking.DesktopManager.Instance.CloseAll();
                
                #endregion

                MainManager.WriteInfo(" Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            finally
            {
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;

        }
    }

    public class ControlStrategyImportFromExcel : ImportFromExcel
    {
        public string CsName { get; set; }
        public ControlStrategyImportFromExcel(string csName)
        {
            CsName = csName;
        }

        public override bool ReadFileAndCheckIt()
        {
            try
            {
                MainManager.WriteInfo("Start Check Importing....");
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();


                {
                    MainManager.WriteError(string.Format("Control Strategy '{0}' not found.", CsName));
                    return false;
                }
                var readBase = base.ReadFileAndCheckIt();
                if (!readBase)
                    return false;
                if (!CheckWorkSheet())
                    return false;
               

                LoadAllSheetRows();

                bool check = true;


                //For Check Names
                CsKeys.Add(CsName);
                foreach (TreeNode node in HseNetwork.Instance.Node.Nodes)
                {
                    if (!DevicesRacksSlots.ContainsKey(node.Text))
                        DevicesRacksSlots.Add(node.Text, new Dictionary<string, List<string>>());
                }

                ExcelProgressManager.SetSubProgress(7);
                ExcelProgressManager.SubTaskName = "Checking Labels...";
                check &= CheckImportLabels();
                if(ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Local Ids...";
                check &= CheckImportLocalIds();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Blocks...";
                check &= CheckImportFunctionBlocks();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Links...";
                check &= CheckImportLinks();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Experssions...";
                check &= CheckImportExperssions();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Valid Keys...";
                check &= CheckKeys();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Flixible Blocks...";
                check &= CheckFlexibleBlock();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;
                
                
                if (!check || Errors.Count > 0)
                {
                    var errors = string.Join(Environment.NewLine, Errors);
                    MainManager.WriteError("Error On Checking Excel File, Import Failed");
                                           //". Errors Are:" +Environment.NewLine + errors);
                    return false;
                }
                MainManager.WriteInfo("Check Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            finally
            {
                MainManager.ErrorManager.AddErrors(Errors);
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;
        }

        protected override bool CheckWorkSheet()
        {
            CheckWorkSheet(FunctionSheet, FunctionSheetName, new SheetRowFbdFunctionBlock());
            CheckWorkSheet(ExpressionSheet, ExpressionSheetName, new SheetRowFBDInputExpression());
            CheckWorkSheet(LinkSheet, LinkSheetName, new SheetRowFbdLink());
            CheckWorkSheet(LabelSheet, LabelSheetName, new SheetRowFbdLabel());
            return Errors.Count == 0;         
        }

        public override bool DoImportFromExcel()
        {
            try
            {
                MainManager.WriteInfo("Start Importing....");
                base.DoImportFromExcel();
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();

             
                    return false;
               
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            finally
            {
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;

        }
    }

    public class ParameterImportFromExcel : ImportFromExcel
    {
        public override bool ReadFileAndCheckIt()
        {
            try
            {
                MainManager.WriteInfo("Start Check Importing....");
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();
                var readBase = base.ReadFileAndCheckIt();
                if(!readBase)
                    return false;
                if (!CheckWorkSheet())
                    return false;
                if (!LoadAllSheetRows())
                    return false;

                bool check = true;

                //For Check Names
                foreach (var sheetRowParameterValue in Parameters)
                {
                    if(!BlocksKeys.ContainsKey(sheetRowParameterValue.BlockTag))
                        BlocksKeys.Add(sheetRowParameterValue.BlockTag,null);
                }

                ExcelProgressManager.SetSubProgress(2);
                ExcelProgressManager.SubTaskName = "Checking Parameters...";
                check &= CheckImportParameters();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                ExcelProgressManager.SubTaskName = "Checking Valid Keys...";
                check &= CheckKeys();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;
                
                
                if (!check || Errors.Count > 0)
                {
                    var errors = string.Join(Environment.NewLine, Errors);
                    MainManager.WriteError("Error On Checking Excel File, Import Failed."); 
                                            //+ " Errors Are:" +Environment.NewLine + errors);
                    return false;
                }
                MainManager.WriteInfo("Check Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                MainManager.ErrorManager.AddErrors(Errors);
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;
        }

        public override bool DoImportFromExcel()
        {
            try
            {
                MainManager.WriteInfo("Start Importing....");
                base.DoImportFromExcel();
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();

                #region Import Actions
                ExcelProgressManager.MainTaskName = "Import Parameters...";
                ImportParameters();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                #endregion

                MainManager.WriteInfo(" Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            finally
            {
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;

        }

        protected override bool CheckWorkSheet()
        {
            CheckWorkSheet(ParameterSheet, ParameterSheetName, new SheetRowParameterValue());
            return Errors.Count == 0;          
        }

        public List<string> BlockNames()
        {
            var blockNames = new List<string>();
            foreach (SheetRowParameterValue sheetRowParameterValue in Parameters)
            {
                if(!blockNames.Contains(sheetRowParameterValue.BlockTag))
                    blockNames.Add(sheetRowParameterValue.BlockTag);
            }
            return blockNames;
        }
    }

    public class DevicesImportFromExcel : ImportFromExcel
    {
        public override bool ReadFileAndCheckIt()
        {
            try
            {
                MainManager.WriteInfo("Start Check Importing....");
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();
                var readBase = base.ReadFileAndCheckIt();
               if (!readBase)
                   return false;
                if (!CheckWorkSheet())
                    return false;
                LoadAllSheetRows();

                bool check = true;

                ExcelProgressManager.SetSubProgress(6);
                ExcelProgressManager.SubTaskName = "Checking Devices...";
                check &= CheckImportDevices();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                            

                ExcelProgressManager.SubTaskName = "Checking Valid Keys...";
                check &= CheckKeys();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                if (!check || Errors.Count > 0)
                {
                    var errors = string.Join(Environment.NewLine, Errors);
                    MainManager.WriteError("Error On Checking Excel File, Import Failed.");
                                        //"Errors Are:" + Environment.NewLine + errors);
                    return false;
                }
                MainManager.WriteInfo("Check Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                MainManager.ErrorManager.AddErrors(Errors);
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;
        }

        public override bool DoImportFromExcel()
        {
            try
            {
                MainManager.WriteInfo("Start Importing....");
                base.DoImportFromExcel();
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();

                #region Import Actions


                ExcelProgressManager.MainTaskName = "Import Devices...";
                ImportDevices();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                
               

                #endregion

                MainManager.WriteInfo(" Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            finally
            {
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;

        }

        protected override bool CheckWorkSheet()
        {
            CheckWorkSheet(DeviceSheet, DeviceSheetName, new SheetRowDeviceFarinehType());
            return Errors.Count == 0;         
        }
    }

   

    public class FolderImportFromExcel : ImportFromExcel
    {
        public string FolderName { get; set; }
        public FolderImportFromExcel(string folderName)
        {
            FolderName = folderName;
        }

        public override bool ReadFileAndCheckIt()
        {
            try
            {
                MainManager.WriteInfo("Start Importing....");
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();



                return false;
            }
            catch
            {
                return false;

            }
        }

        public override bool DoImportFromExcel()
        {
            try
            {
                MainManager.WriteInfo("Start Importing....");
                base.DoImportFromExcel();
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();

                #region Import Actions

               

                ExcelProgressManager.MainTaskName = "Import Blocks...";
                int numberOfImportedBlocks;
                var mustUpdateSchedule = new List<string>();
                ImportFunctionBlocks(out numberOfImportedBlocks, mustUpdateSchedule);
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Experssions...";
                ImportExperssions();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Links...";
                ImportLinks();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                ExcelProgressManager.MainTaskName = "Import Labels...";
                ImportLabels();
                if (ExcelProgressManager.Cancel)
                {
                    SetProgressManagerToNull();
                    return false;
                }
                ExcelProgressManager.MainValue++;

                //Auto Schedule
             
                bool autoSaveEnabled = false;
                XmlTreeView.Instance.AddAction(new ForceSaveAction(XmlTreeView.Instance));
                if (AutoSavedProject)
                    autoSaveEnabled = true;
                else if (numberOfImportedBlocks> 100)
                {
                    var msgRes =ProjectImportFromExcel.ExcelProgressManager.ShowMessageBox("Due to large number of Importing Blocks, PCE has to autosave during the import parameters, Please ensure that you have backed up your project before \"Import Operation\". Are you sure you want to continue with AutoSave?",
                                                "AutoSave Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                    if (msgRes!=DialogResult.Yes)
                        return false;
                    autoSaveEnabled = true;
                }
               
                MainManager.SaveProject(true);
                Main.Docking.DesktopManager.Instance.CloseAll();
              
                
                #endregion

                MainManager.WriteInfo(" Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            finally
            {
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;

        }

        protected override bool CheckWorkSheet()
        {
            CheckWorkSheet(FunctionSheet, FunctionSheetName, new SheetRowFbdFunctionBlock());
            CheckWorkSheet(ExpressionSheet, ExpressionSheetName, new SheetRowFBDInputExpression());
            CheckWorkSheet(LinkSheet, LinkSheetName, new SheetRowFbdLink());
            CheckWorkSheet(LabelSheet, LabelSheetName, new SheetRowFbdLabel());
            return Errors.Count == 0;         
        }
    }

    public class ScheduleImportFromExcel : ImportFromExcel
    {
        public string ScheduleDevicTag { get; set; }
        public ScheduleImportFromExcel(string scheculeDeviceTag)
        {
            ScheduleDevicTag = scheculeDeviceTag;
        }

        public override bool ReadFileAndCheckIt()
        {
            try
            {
                MainManager.WriteInfo("Start Importing....");
                MainManager.MainPage.Enabled = false;
                var currentTime = DateTime.Now;
                Application.DoEvents();
               
                var readBase = base.ReadFileAndCheckIt();
                if (!readBase)
                    return false;
                if (!CheckWorkSheet())
                    return false;
                LoadAllSheetRows();

                bool check = true;

                

                ExcelProgressManager.SubTaskName = "Checking Valid Keys...";
                check &= CheckKeys();
                if (ExcelProgressManager.Cancel)
                    return false;
                ExcelProgressManager.SubTaskValue++;

                if (!check || Errors.Count > 0)
                {
                    var errors = string.Join(Environment.NewLine, Errors);
                    MainManager.WriteError("Error On Checking Excel File, Import Failed. ");
                    //"Errors Are:" +Environment.NewLine + errors);
                    return false;
                }
                MainManager.WriteInfo("Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                MainManager.ErrorManager.AddErrors(Errors);
                MainManager.MainPage.Enabled = true;
                Application.DoEvents();
            }
            return true;
        }

         public override bool DoImportFromExcel()
         {
             try
             {
                 MainManager.WriteInfo("Start Importing....");
                 base.DoImportFromExcel();
                 MainManager.MainPage.Enabled = false;
                 var currentTime = DateTime.Now;
                 Application.DoEvents();

                 #region Import Actions

                 ExcelProgressManager.MainTaskName = "Import Schedules...";
                 if (ExcelProgressManager.Cancel)
                 {
                     SetProgressManagerToNull();
                     return false;
                 }
                 ExcelProgressManager.MainValue++;
      
                 #endregion

                 MainManager.WriteInfo(" Improt Excel Done. Time :" + DateTime.Now.Subtract(currentTime));

             }
             catch (Exception e)
             {
                 MainManager.WriteError(e);
                 return false;
             }
             finally
             {
                 MainManager.MainPage.Enabled = true;
                 Application.DoEvents();
             }
             return true;
         }

         protected override bool CheckWorkSheet()
         {
             return Errors.Count == 0;
         }
    }


}
