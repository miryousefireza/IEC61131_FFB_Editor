using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData;
using DXS.PCE.ProjectExplorer.ExcelImportExport.Export;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using ExcelImportExport;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport
{
    public abstract class ExportToExcel : ProjectImportExport
    {
        public ExportingParameterSelectedType ExportingParameterSelectedType { get; set; }

        public ExportToExcel()
        {
            ExportingParameterSelectedType = ExportingParameterSelectedType.All;
        }

        protected virtual void InitializeWorkSheets()
        {

        }


        public void GetDataIntoSheets(List<DeviceFarinehType> deviceFarinehTypes)
        {
           
        }

        public void GetDataIntoSheets(GeneralHseDevice hseDeviceFarinehType)
        {


        }


        public virtual void GetDataIntoSheets(List<ProgrammingToolsElement> elements , bool exportParameters = true, ExportingParameterType exportingParameterType = ExportingParameterType.Initial)
        {

            ExcelProgressManager.SetSubProgress(elements.Count);
        
            var exportDataParameters = new ExportDataParameters();
            if (exportParameters && ExportingParameterSelectedType.Selected == ExportingParameterSelectedType)
                exportDataParameters.LoadData();
            foreach (ProgrammingToolsElement programmingToolsElement in elements)
            {
               
                if (programmingToolsElement is FbdFunctionBlock)
                {
                
                    var fbdFunctionBlock = programmingToolsElement as FbdFunctionBlock;
                    ExcelProgressManager.SubTaskName = "Export FbdFunctionBlock: " + fbdFunctionBlock.BlockTag;                           
                    AddBlockToSheet(fbdFunctionBlock);
                    if (exportParameters)
                    {
                        if (ExportingParameterSelectedType.Selected == ExportingParameterSelectedType)
                        {
                            if (exportDataParameters.SelectedVarNames.ContainsKey(fbdFunctionBlock.TypeName))
                                //continue;
                                ExportBlockParametersToSheet(fbdFunctionBlock, exportingParameterType,
                                                             ExportingParameterSelectedType,
                                                             exportDataParameters.SelectedVarNames[
                                                                 fbdFunctionBlock.TypeName]);
                        }
                        else
                            ExportBlockParametersToSheet(fbdFunctionBlock, exportingParameterType,
                                                         ExportingParameterSelectedType,
                                                         new List<SelectedExportParameter>());
                    }
                }
                if (programmingToolsElement is FBDInputExpression)
                {
                    var experssion = programmingToolsElement as FBDInputExpression;
                    ExcelProgressManager.SubTaskName = "Export FBDInputExpression: " + experssion.Name;                                           
                    var experssionSheet = new SheetRowFBDInputExpression(experssion);
                    var experssionRow = experssionSheet.GetSheetRow();
                    ExpressionSheet.AddNewRow(experssionRow);
                }
                if(programmingToolsElement is FBDLabel)
                {
                    var fbdLabel = programmingToolsElement as FBDLabel;
                    ExcelProgressManager.SubTaskName = "Export FBDLabel: " + fbdLabel.Name;                           
                    var fbdLabelSheet = new SheetRowFbdLabel(fbdLabel);
                    var fbdLabelRow = fbdLabelSheet.GetSheetRow();
                    LabelSheet.AddNewRow(fbdLabelRow);         
                }
                ExcelProgressManager.SubTaskValue++;
                if (ExcelProgressManager.Cancel)
                    break;
            }
        }



        protected void ExportBlockParametersToSheet(FbdFunctionBlock fbdFunctionBlock, ExportingParameterType exportingParameterType, ExportingParameterSelectedType exportingParameterSelectedType, List<SelectedExportParameter> exportDataParameters)
        {
            var localVars = fbdFunctionBlock.ActualInstanceVariableManager.LocalVars;
            var inOutVars = fbdFunctionBlock.ActualInstanceVariableManager.InOutVars;
            var inputVars = fbdFunctionBlock.ActualInstanceVariableManager.InputVars;
            var outputVars = fbdFunctionBlock.ActualInstanceVariableManager.OutputVars;

            foreach (VariableBase variable in localVars)
            {
                AddParameter(variable, exportingParameterType, exportingParameterSelectedType, exportDataParameters, ParameterType.Local);
            }

            foreach (VariableBase variable in inOutVars)
            {
                AddParameter(variable, exportingParameterType, exportingParameterSelectedType, exportDataParameters, ParameterType.InOut);
            }

            foreach (VariableBase variable in inputVars)
            {
                AddParameter(variable, exportingParameterType, exportingParameterSelectedType, exportDataParameters, ParameterType.Input);
            }

            foreach (VariableBase variable in outputVars)
            {
                AddParameter(variable, exportingParameterType, exportingParameterSelectedType, exportDataParameters, ParameterType.Output);
            }
        }

        private void AddBlockToSheet(FbdFunctionBlock fbdFunctionBlock)
        {
            var fbdBlock = new SheetRowFbdFunctionBlock(fbdFunctionBlock);
            var blockRow = fbdBlock.GetSheetRow();
            FunctionSheet.AddNewRow(blockRow);
            foreach (FbdInputPin fbdInputPin in fbdFunctionBlock.InputPins)
            {
                if (fbdInputPin.InputLink != null)
                {
                    var linkSheet = new SheetRowFbdLink(fbdInputPin);
                    var linkRow = linkSheet.GetSheetRow();
                    LinkSheet.AddNewRow(linkRow);
                }
            }
        }

        public void AddParameter(VariableBase variable, ExportingParameterType exportingParameterType , ExportingParameterSelectedType exportingParameterSelectedType, List<SelectedExportParameter> exportDataParameters ,ParameterType parameterType)
        {
            if (exportingParameterSelectedType == ExportingParameterSelectedType.Modified && !variable.Modified)
                return;
            var exportKeys = new List<string>();
            foreach (var selectedExportParameter in exportDataParameters)
            {
               exportKeys.Add(selectedExportParameter.Key);
            }

            if (exportingParameterType == ExportingParameterType.Initial)
            {
                if (variable.InitialValueObj is StructValue)
                {
                    var structValues = variable.InitialValueObj as StructValue;
                    foreach (StructValueItem structValue in structValues.StructValues)
                    {
                        var variableSheet = new SheetRowParameterValue(variable, structValue, exportingParameterType, parameterType);
                        if (exportingParameterSelectedType == ExportingParameterSelectedType.Selected && !exportKeys.Contains(variableSheet.IsStringKey))
                            continue;
                        var variableRow = variableSheet.GetSheetRow();
                        ParameterSheet.AddNewRow(variableRow);
                    }
                }
                else if (variable.InitialValueObj is ArrayValue)
                {
                    var arrayValues = variable.InitialValueObj as ArrayValue;
                    for (int i = 0; i < arrayValues.ArrayValues.Count;i++ )
                    {
                        var variableSheet = new SheetRowParameterValue(variable, arrayValues.ArrayValues[i], i.ToString(), exportingParameterType, parameterType);
                        if (exportingParameterSelectedType == ExportingParameterSelectedType.Selected && !exportKeys.Contains(variableSheet.IsStringKey))
                            continue;
                        var variableRow = variableSheet.GetSheetRow();
                        ParameterSheet.AddNewRow(variableRow);
                    }                                    
                }
                else
                {
                    var variableSheet = new SheetRowParameterValue(variable, variable.InitialValueObj, exportingParameterType, parameterType);
                    if (exportingParameterSelectedType == ExportingParameterSelectedType.Selected && !exportKeys.Contains(variableSheet.IsStringKey))
                        return;
                    var variableRow = variableSheet.GetSheetRow();
                    ParameterSheet.AddNewRow(variableRow);
                }
            }
            else if (exportingParameterType == ExportingParameterType.Online)
            {
                if (variable.MonitoringValueObj is StructValue)
                {
                    var structValues = variable.MonitoringValueObj as StructValue;
                    foreach (StructValueItem structValue in structValues.StructValues)
                    {
                        var variableSheet = new SheetRowParameterValue(variable, structValue, exportingParameterType, parameterType);
                        if (exportingParameterSelectedType == ExportingParameterSelectedType.Selected && !exportKeys.Contains(variableSheet.IsStringKey))
                            continue;
                        var variableRow = variableSheet.GetSheetRow();
                        ParameterSheet.AddNewRow(variableRow);
                    }
                }
                else if (variable.MonitoringValueObj is ArrayValue)
                {
                    var arrayValues = variable.MonitoringValueObj as ArrayValue;
                    for (int i = 0; i < arrayValues.ArrayValues.Count; i++)
                    {
                        var variableSheet = new SheetRowParameterValue(variable, arrayValues.ArrayValues[i], i.ToString(), exportingParameterType, parameterType);
                        if (exportingParameterSelectedType == ExportingParameterSelectedType.Selected && !exportKeys.Contains(variableSheet.IsStringKey))
                            continue;
                        var variableRow = variableSheet.GetSheetRow();
                        ParameterSheet.AddNewRow(variableRow);
                    }
                }
                else
                {
                    var variableSheet = new SheetRowParameterValue(variable, variable.MonitoringValueObj, exportingParameterType, parameterType);
                    if (exportingParameterSelectedType == ExportingParameterSelectedType.Selected && !exportKeys.Contains(variableSheet.IsStringKey))
                        return;
                    var variableRow = variableSheet.GetSheetRow();
                    ParameterSheet.AddNewRow(variableRow);
                }
            }
        }
    }

    public class ProjectExportToExcel : ExportToExcel
    {   
        public ProjectExportToExcel()
        {
            InitializeWorkSheets();
            sheets.Add(SchedulesSheetName, ScheduleSheet);    
            sheets.Add(LabelSheetName, LabelSheet);
            sheets.Add(ExpressionSheetName, ExpressionSheet);
            sheets.Add(LinkSheetName, LinkSheet);
            sheets.Add(ParameterSheetName, ParameterSheet);
            sheets.Add(ControlStrategiesName, ControlStrategiesSheet);
            sheets.Add(FunctionSheetName, FunctionSheet);
            sheets.Add(ChannelSheetName, ChannelSheet);
            sheets.Add(SlotSheetName, SlotSheet);
            sheets.Add(RackSheetName, RackSheet);
            sheets.Add(ModbusLinkName, ModbusLinks);
            sheets.Add(DeviceSheetName, DeviceSheet);
            sheets.Add(H1LinkName, DeviceSheet);           
        }

        protected override void InitializeWorkSheets()
        {
            FunctionSheet = new ExcelWorksheet();
            ExpressionSheet = new ExcelWorksheet();
            LinkSheet = new ExcelWorksheet();
            ParameterSheet = new ExcelWorksheet();
            ChannelSheet = new ExcelWorksheet();
            RackSheet = new ExcelWorksheet();
            ModbusLinks = new ExcelWorksheet();
            SlotSheet = new ExcelWorksheet();
            DeviceSheet = new ExcelWorksheet();
            ControlStrategiesSheet = new ExcelWorksheet();
            LabelSheet = new ExcelWorksheet();
            ScheduleSheet = new ExcelWorksheet();

            try
            {
                var functionWorkSheet = new SheetRowFbdFunctionBlock();
                var functionWorkSheetHash = functionWorkSheet.GetSheetFirstRow();
                foreach (DictionaryEntry dictionaryEntry in functionWorkSheetHash)
                {
                    FunctionSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
                }

                var expressionWorkSheet = new SheetRowFBDInputExpression();
                var expressionWorkSheetHash = expressionWorkSheet.GetSheetFirstRow();
                foreach (DictionaryEntry dictionaryEntry in expressionWorkSheetHash)
                {
                    ExpressionSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
                }

                var linkWorkSheet = new SheetRowFbdLink();
                var linkWorkSheetHash = linkWorkSheet.GetSheetFirstRow();
                foreach (DictionaryEntry dictionaryEntry in linkWorkSheetHash)
                {
                    LinkSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
                }

                var parameterSheet = new SheetRowParameterValue();
                var parameterWorkSheetHash = parameterSheet.GetSheetFirstRow();
                foreach (DictionaryEntry dictionaryEntry in parameterWorkSheetHash)
                {
                    ParameterSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
                }

               

                var deviceSheet = new SheetRowDeviceFarinehType();
                var deviceWorkSheetHash = deviceSheet.GetSheetFirstRow();
                foreach (DictionaryEntry dictionaryEntry in deviceWorkSheetHash)
                {
                    DeviceSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
                }


               
               
                var labelWorkSheet = new SheetRowFbdLabel();
                var labelWorkSheetHash = labelWorkSheet.GetSheetFirstRow();
                foreach (DictionaryEntry dictionaryEntry in labelWorkSheetHash)
                {
                    LabelSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
                }

                var scheduleWorkSheet = new SheetRowScheduleItem();
               
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
    }

    public class ControlStrategyExportToExcel : ExportToExcel
    {
        public ControlStrategyExportToExcel()
        {
            InitializeWorkSheets();
            sheets.Add(LabelSheetName, LabelSheet); 
            sheets.Add(ExpressionSheetName, ExpressionSheet);
            sheets.Add(LinkSheetName, LinkSheet);
            sheets.Add(FunctionSheetName, FunctionSheet);            
        }

        protected override void InitializeWorkSheets()
        {
            FunctionSheet = new ExcelWorksheet();
            ExpressionSheet = new ExcelWorksheet();
            LinkSheet = new ExcelWorksheet();
            LabelSheet = new ExcelWorksheet();

            var functionWorkSheet = new SheetRowFbdFunctionBlock();
            var functionWorkSheetHash = functionWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in functionWorkSheetHash)
            {
                FunctionSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }

            var expressionWorkSheet = new SheetRowFBDInputExpression();
            var expressionWorkSheetHash = expressionWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in expressionWorkSheetHash)
            {
                ExpressionSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }

            var linkWorkSheet = new SheetRowFbdLink();
            var linkWorkSheetHash = linkWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in linkWorkSheetHash)
            {
                LinkSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }

            var labelWorkSheet = new SheetRowFbdLabel();
            var labelWorkSheetHash = labelWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in labelWorkSheetHash)
            {
                LabelSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }
        }
    }

    public class ParameterExportToExcel : ExportToExcel
    {
    
        public ParameterExportToExcel():base()
        {
            InitializeWorkSheets();
            sheets.Add(ParameterSheetName, ParameterSheet);
        }
     
        protected override void InitializeWorkSheets()
        {
            ParameterSheet = new ExcelWorksheet();
            var parameterSheet = new SheetRowParameterValue();
            var parameterWorkSheetHash = parameterSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in parameterWorkSheetHash)
            {
                ParameterSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }
        }

        public override void GetDataIntoSheets(List<ProgrammingToolsElement> elements, bool exportParameters = true, ExportingParameterType exportingParameterType = ExportingParameterType.Initial)
        {
            ExcelProgressManager.SetSubProgress(elements.Count);
            var exportDataParameters = new ExportDataParameters();
            if (exportParameters && ExportingParameterSelectedType.Selected == ExportingParameterSelectedType)
                exportDataParameters.LoadData();
            foreach (ProgrammingToolsElement programmingToolsElement in elements)
            {
                var fbdFunctionBlock = programmingToolsElement as FbdFunctionBlock;
                if (fbdFunctionBlock != null)
                {
                    ExcelProgressManager.SubTaskName = "Export Parameter of " + fbdFunctionBlock.BlockTag;
                    if (ExportingParameterSelectedType.Selected == ExportingParameterSelectedType)
                    {
                        if (exportDataParameters.SelectedVarNames.ContainsKey(fbdFunctionBlock.TypeName))
                            //continue;
                        ExportBlockParametersToSheet(fbdFunctionBlock, exportingParameterType,
                                                     ExportingParameterSelectedType,
                                                     exportDataParameters.SelectedVarNames[fbdFunctionBlock.TypeName]);
                    }
                    else
                        ExportBlockParametersToSheet(fbdFunctionBlock, exportingParameterType,
                                                     ExportingParameterSelectedType,
                                                     new List<SelectedExportParameter>());




                }
                ExcelProgressManager.SubTaskValue++;
                if(ExcelProgressManager.Cancel)
                    break;
            }
        }
    }
   
    public class DevicesExportToExcel : ExportToExcel
    {
        public DevicesExportToExcel()
        {
            InitializeWorkSheets();
            sheets.Add(ChannelSheetName, ChannelSheet);
            sheets.Add(SlotSheetName, SlotSheet);
            sheets.Add(RackSheetName, RackSheet);
            sheets.Add(ModbusLinkName, ModbusLinks);
            sheets.Add(DeviceSheetName, DeviceSheet);
        }

        protected override void InitializeWorkSheets()
        {

            ChannelSheet = new ExcelWorksheet();
            RackSheet = new ExcelWorksheet();
            SlotSheet = new ExcelWorksheet();
            DeviceSheet = new ExcelWorksheet();
            ModbusLinks = new ExcelWorksheet();

            

            var deviceSheet = new SheetRowDeviceFarinehType();
            var deviceWorkSheetHash = deviceSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in deviceWorkSheetHash)
            {
                DeviceSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }


        }
    }


    public class FolderExportToExcel : ExportToExcel
    {
        public FolderExportToExcel()
        {
            InitializeWorkSheets();
            sheets.Add(LabelSheetName, LabelSheet); 
            sheets.Add(ExpressionSheetName, ExpressionSheet);
            sheets.Add(LinkSheetName, LinkSheet);
            sheets.Add(FunctionSheetName, FunctionSheet);
            sheets.Add(ControlStrategiesName, ControlStrategiesSheet);            
        }

        protected override void InitializeWorkSheets()
        {
            FunctionSheet = new ExcelWorksheet();
            ExpressionSheet = new ExcelWorksheet();
            LinkSheet = new ExcelWorksheet();          
            ControlStrategiesSheet = new ExcelWorksheet();
            LabelSheet = new ExcelWorksheet();


            var functionWorkSheet = new SheetRowFbdFunctionBlock();
            var functionWorkSheetHash = functionWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in functionWorkSheetHash)
            {
                FunctionSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }

            var expressionWorkSheet = new SheetRowFBDInputExpression();
            var expressionWorkSheetHash = expressionWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in expressionWorkSheetHash)
            {
                ExpressionSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }

            var linkWorkSheet = new SheetRowFbdLink();
            var linkWorkSheetHash = linkWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in linkWorkSheetHash)
            {
                LinkSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }
        
          

            var labelWorkSheet = new SheetRowFbdLabel();
            var labelWorkSheetHash = labelWorkSheet.GetSheetFirstRow();
            foreach (DictionaryEntry dictionaryEntry in labelWorkSheetHash)
            {
                LabelSheet.columnsAndIndices.Add(dictionaryEntry.Key, dictionaryEntry.Value);
            }

        }
    }


    public enum ParameterType
    {
        Local,
        InOut,
        Input,
        Output
    }
}