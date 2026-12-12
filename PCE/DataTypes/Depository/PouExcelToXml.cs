using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Excel;
using DXS.PCE.VariableManagement;
using DXS.PCE.DataTypes.ParamDisplayTypes;

namespace DXS.PCE.DataTypes.Depository
{
    public class PouExcelToXml
    {
        private static string initializeDalXmlPath = "d:\\";

        private static ParameterModel getModel(string pModel, out VariableClass variableClass)
        {
            variableClass = VariableClass.Local;
            string model = pModel.Trim();
            switch (model.Substring(0, 1).ToUpper())
            {
                case "I":
                    variableClass = VariableClass.Input;
                    break;
                case "O":
                    variableClass = VariableClass.Output;
                    break;
                case "C":
                    variableClass = VariableClass.Local;
                    break;
            }

            switch (pModel.Trim())
            {
                case "C/Contained":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Contained;
                case "C/Alarm Summary":
                    variableClass = VariableClass.Local;
                    return ParameterModel.AlarmSummary;
                case "C/Alert Key":
                    variableClass = VariableClass.Local;
                    return ParameterModel.AlertKey;
                case "I/Back-Calculation Input":
                    variableClass = VariableClass.Input;
                    return ParameterModel.BackCalculationInput;
                case "O/Back-Calculation Output":
                    variableClass = VariableClass.Output;
                    return ParameterModel.BackCalculationOutput;
                case "C/Alarm":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Alarm;
                case "C/Block Error":
                    variableClass = VariableClass.Local;
                    return ParameterModel.BlockError;
                case "I/Cascade Input":
                    variableClass = VariableClass.Input;
                    return ParameterModel.CascadeInput;
                case "C/Channel":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Channel;
                case "C/DD Resource":
                    variableClass = VariableClass.Local;
                    return ParameterModel.DDResource;
                case "C/Alert Priority":
                    variableClass = VariableClass.Local;
                    return ParameterModel.AlertPriority;
                case "C/Scaling":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Scaling;
                case "I /Input":
                    variableClass = VariableClass.Input;
                    return ParameterModel.Input;
                case "O/Output":
                    variableClass = VariableClass.Output;
                    return ParameterModel.Output;
                case "C/Access Permissio":
                    variableClass = VariableClass.Local;
                    return ParameterModel.AccessPermission;
                case "C/Mode":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Mode;
                case "C/Process Variable":
                    variableClass = VariableClass.Local;
                    return ParameterModel.ProcessVariable;
                case "O/Primary Output":
                    variableClass = VariableClass.Output;
                    return ParameterModel.PrimaryOutput;
                case "C/Remote-Cascade In":
                    variableClass = VariableClass.Local;
                    return ParameterModel.RemoteCascadeIn;
                case "C/Remote-Cascade Out":
                    variableClass = VariableClass.Local;
                    return ParameterModel.RemoteOutputOut;
                case "C/Remote-Output In":
                    variableClass = VariableClass.Local;
                    return ParameterModel.RemoteOutputIn;
                case "C/Remotr-Output Out":
                case "C/Remote-Output Out":
                    variableClass = VariableClass.Local;
                    return ParameterModel.RemoteOutputOut;
                case "C/Resource State":
                    variableClass = VariableClass.Local;
                    return ParameterModel.ResourceState;
                case "C/Shed Option":
                    variableClass = VariableClass.Local;
                    return ParameterModel.ShedOption;
                case "C/SimulationRun":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Simulate;
                case "C/Setpoint":
                    variableClass = VariableClass.Local;
                    return ParameterModel.SetPoint;
                case "C/Static Revision":
                    variableClass = VariableClass.Local;
                    return ParameterModel.StaticRevision;
                case "C/Strategy":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Strategy;
                case "C/Tag Description":
                    variableClass = VariableClass.Local;
                    return ParameterModel.TagDescription;
                case "C/Test":
                    variableClass = VariableClass.Local;
                    return ParameterModel.Test;
                case "I/Input":
                    variableClass = VariableClass.Input;
                    return ParameterModel.Input;
                case "C/Event Update":
                    variableClass = VariableClass.Local;
                    return ParameterModel.EventUpdate;
                case "I/Back-Calculation":
                    variableClass = VariableClass.Input;
                    return ParameterModel.BackCalculation;
                case "O/ Back-Calculation Output":
                    variableClass = VariableClass.Output;
                    return ParameterModel.BackCalculationOutput;
                case "C/Access Permission":
                    variableClass = VariableClass.Local;
                    return ParameterModel.AccessPermission;
                case "I/Primary Input":
                    variableClass = VariableClass.Input;
                    return ParameterModel.PrimaryInput;
            }
            return ParameterModel.None;
        }

        private static ParameterUnitsModifierType getUnit(string pUnit)
        {
            switch (pUnit.Trim())
            {
                case "na":
                    return ParameterUnitsModifierType.Na;
                case "%":
                    return ParameterUnitsModifierType.Percentage;
                case "none":
                    return ParameterUnitsModifierType.None;
                case "Sec":
                    return ParameterUnitsModifierType.Sec;
                case "OUT":
                case "Output":
                    return ParameterUnitsModifierType.Out;
                case "PV":
                    return ParameterUnitsModifierType.PV;
                case "E":
                    return ParameterUnitsModifierType.E;
                case "1/32 millisec":
                    return ParameterUnitsModifierType.rat1_32Milliseconds;
                case "FF":
                    return ParameterUnitsModifierType.FF;
                case "On/Off":
                    return ParameterUnitsModifierType.OnOff;
                case "XD":
                    return ParameterUnitsModifierType.XD;
                case "PV/Sec":
                    return ParameterUnitsModifierType.PV_SEC;
                case "TRK":
                    return ParameterUnitsModifierType.TRK;
            }
            return ParameterUnitsModifierType.None;
        }

        private static ParameterStorageType getStorage(string pStorage)
        {
            switch (pStorage.Trim())
            {
                case "S":
                    return ParameterStorageType.S;
                case "mix":
                    return ParameterStorageType.M;
                case "N":
                    return ParameterStorageType.N;
                case "D":
                    return ParameterStorageType.D;
            }
            return ParameterStorageType.None;
        }

        private static string getDataType(string pDTName)
        {
            switch (pDTName.Trim())
            {
                case "Bit String":
                    return "BitString";
                case "Octet String":
                case "Visible String":
                    return "String";
                default:
                    return pDTName;
            }
        }

        private static void AddParamToFB(uint index, VariableManager variableManager, string ParamName,
                                         PouBase CurrentFB)
        {
            if (variableManager.FindVariable(ParamName) == null)
            {
                DialogManager.ShowError("Addparameter Error: " + ParamName + " not found");
                return;
            }
            Variable variable = (Variable) variableManager.FindVariable(ParamName);
            if (variable is VariableFF)
                variable.RelativeIndex = index;
            VarCollection vlc = CurrentFB.VariableManager.GetVarCollection(variable.VarClass);
            Variable cloneVariable = (Variable) variable.Clone(vlc);
            vlc.Add(cloneVariable);
        }

        private static List<PouBase> ImportFromExcel(string xlsFile)
        {
            Excel.Application app = new Excel.Application();
            app.Visible = false;
            app.DisplayAlerts = false;
            app.Workbooks.Open(xlsFile,
                               Type.Missing, Type.Missing, Type.Missing,
                               Type.Missing, Type.Missing, Type.Missing,
                               Type.Missing, Type.Missing, Type.Missing,
                               Type.Missing, Type.Missing, Type.Missing,
                               Type.Missing, Type.Missing);

            ArrayList FFBlockNames = new ArrayList();
            ArrayList ddItemIDs = new ArrayList();
            ArrayList FFBlockParamNames = new ArrayList();
            Worksheet ws;
            Range rng;
            int row;
            foreach (Worksheet worksheet in app.Sheets)
                if (worksheet.Name != "FBAPs Parameters")
                {
                    if (worksheet.Name == "Bias Gain")
                        FFBlockNames.Add("Bias/Gain");
                    else
                        FFBlockNames.Add(worksheet.Name);
                    ws = worksheet;
                    rng = (Range) app.Cells[1, 1];

                    if (rng == null || rng.Value2 == null)
                        break;

                    ArrayList parameters = new ArrayList();
                    row = 2;
                    do
                    {
                        rng = (Range) ws.Cells[row, 2];
                        if (rng == null || rng.Value2 == null)
                            break;
                        parameters.Add(rng.Value2.ToString().Trim());
                        row++;
                    } while (!(rng.Value2 == null));
                    FFBlockParamNames.Add(parameters);

                    rng = (Range) ws.Cells[2, 4];
                    ddItemIDs.Add(rng.Value2.ToString());
                }
            ws = (Worksheet) app.Worksheets[1];

            row = 2;
            VariableManagerFF FFParametersVariableManager = new VariableManagerFF(null,VariableManagerType.Pou);
            do
            {
                rng = (Range) ws.Cells[row, 1];
                if (rng == null || rng.Value2 == null)
                    break;
                //Name
                string s1 = "";
                rng = (Range) ws.Cells[row, 1];
                if (rng.Value2 != null)
                    s1 = rng.Value2.ToString().Trim();

                //ObjType
                rng = (Range) ws.Cells[row, 2];
                string strObjType = "";
                if (rng.Value2 != null)
                    strObjType = rng.Value2.ToString().Trim();

                //Type
                rng = (Range) ws.Cells[row, 3];
                string typeName = "";
                if (rng.Value2 != null)
                    typeName = getDataType(rng.Value2.ToString().Trim());


                //Initial Value
                string s3 = "";
                rng = (Range) ws.Cells[row, 8];
                if (rng.Value2 != null)
                    s3 = rng.Value2.ToString().Trim();

                //Model
                VariableClass variableClass = VariableClass.None;
                rng = (Range) ws.Cells[row, 4];
                ParameterModel s4 = ParameterModel.None;
                if (rng.Value2 != null)
                    s4 = getModel(rng.Value2.ToString().Trim(), out variableClass);

                //Unit
                rng = (Range) ws.Cells[row, 10];
                ParameterUnitsModifierType s5 = ParameterUnitsModifierType.None;
                if (rng.Value2 != null)
                    s5 = getUnit(rng.Value2.ToString().Trim());

                //RangeCheck
                bool s6 = false;
                rng = (Range) ws.Cells[row, 14];
                if (rng.Value2 != null)
                    s6 = rng.Value2.ToString().Trim().ToUpper() == "TRUE" ||
                         rng.Value2.ToString().Trim().ToUpper() == "YES";

                // valid Range
                rng = (Range) ws.Cells[row, 7];
                string validRangeStr = "";
                if (rng.Value2 != null)
                    validRangeStr = rng.Value2.ToString().Trim(); //"ValidRange"

                //DisplayType
                rng = (Range) ws.Cells[row, 15];
                ParamDisplayType paramDisplayType = null;
                if (rng.Value2 != null)
                {
                    switch (rng.Value2.ToString().Trim().ToUpper())
                    {
                        case "ENUM":
                            paramDisplayType = new ParamDisplayType_Enum();
                            ((ParamDisplayType_Enum) paramDisplayType).enumElemsStr = validRangeStr;
                            break;
                        case "SET":
                            paramDisplayType = new ParamDisplayType_Set();
                            ((ParamDisplayType_Set) paramDisplayType).setElemsStr = validRangeStr;
                            break;
                        case "RANGE":
                            DataType dataType =
                                TypeManager.Instance.GetDataType(typeName).GetLeafType();
                            if (!(dataType.BaseType is ElementaryType))
                                break;

                            object startRange;
                            object endRange;
                            ((ElementaryType) dataType.BaseType).getRange(out startRange, out endRange);
                            paramDisplayType = new ParamDisplayType_Subrange(startRange, endRange, validRangeStr);
                            break;
                    }
                }

                //ReadOnly
                rng = (Range) ws.Cells[row, 13];
                bool s7 = false;
                if (rng.Value2 != null)
                    s7 = rng.Value2.ToString().Trim().ToUpper() == "RO";

                // ActualStorage
                rng = (Range) ws.Cells[row, 5];
                ParameterStorageType s8 = ParameterStorageType.None;
                if (rng.Value2 != null)
                    s8 = getStorage(rng.Value2.ToString().Trim()); //"StorageType"

                // size
                rng = (Range) ws.Cells[row, 6];
                int s9 = 0;
                if (rng.Value2 != null)
                    s9 = int.Parse(rng.Value2.ToString().Trim());


                if (strObjType.ToUpper() == "A") // Object Type is Array
                {
                    if (typeName.ToUpper().Trim() == "FLOAT")
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.REAL].Length;
                    else if (typeName.ToUpper().Trim() == "Unsigned8".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.USINT].Length;
                    else if (typeName.ToUpper().Trim() == "Unsigned16".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.UINT].Length;
                    else if (typeName.ToUpper().Trim() == "Unsigned32".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.UDINT].Length;
                    else if (typeName.ToUpper().Trim() == "Unsigned64".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.ULINT].Length;

                    else if (typeName.ToUpper().Trim() == "integer8".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.SINT].Length;
                    else if (typeName.ToUpper().Trim() == "integer16".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.UINT].Length;
                    else if (typeName.ToUpper().Trim() == "integer32".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.DINT].Length;
                    else if (typeName.ToUpper().Trim() == "integer64".ToUpper())
                        s9 = s9/TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.LINT].Length;
                }
                if (strObjType.ToUpper() == "R") // Object Type is Array
                    s9 = TypeManager.Instance.GetDataType(typeName).Length;

                FFParametersVariableManager.AddVariable(variableClass,
                                                        s1, //Name
                                                        typeName, //Type
                                                        s3, //Initial Value
                                                        s4, //Model
                                                        s5, //Unit
                                                        s6, //RangeCheck
                                                        s7, //ReadOnly
                                                        s8, //ActualStorage
                                                        s9 // size
                                                        , validRangeStr,
                                                        paramDisplayType);
                row++;
            } while (true);
            int w = 0;
            List<PouBase> fbs = new List<PouBase>();
            foreach (string FFName in FFBlockNames)
            {
                PouBase fb = new PouBase(FFName, PouType.FunctionBlock,BlockPouTypeEnum.StandardFFPou);
                fbs.Add(fb);
                fb.InputCount = 1;
                fb.OutputCount = 1;
                fb.Category = "FF";
                ArrayList parameters = (ArrayList) FFBlockParamNames[w];
                AddParamsToFB(FFParametersVariableManager, parameters, fb);
                fb.EnableInputIndex = -1;
                fb.EnableOutputIndex = -1;
               string ddItemStr = (string) ddItemIDs[w];
                if (ddItemStr[0] == '0' && (ddItemStr.Length > 1 && char.ToLower(ddItemStr[1]) == 'x'))
                    fb.DDItemID = UInt32.Parse(ddItemStr.Substring(2), NumberStyles.HexNumber);
                else
                    fb.DDItemID = UInt32.Parse(ddItemStr, NumberStyles.Integer);
                w++;
            }
            app.Workbooks.Close();
            app.Quit();
            return fbs;
        }

        private static void ExportToXml(List<PouBase> fbs, string dir)
        {
            foreach (PouBase fb in fbs)
                fb.StoreTo(dir, ActionSaveMode.Insert);
        }

        private static void AddParamsToFB(VariableManager variableManager, ArrayList paramNames, PouBase fb)
        {
            fb.VariableManager.Clear();
            uint w = 1;
            foreach (string ParamName in paramNames)
            {
                AddParamToFB(w, variableManager, ParamName, fb);
                w++;
            }
        }

        public static void ConvertTo()
        {
            string extention = "";
            extention += "Excel files (*.xls)|*.xls|";
            extention += "all files (*.*)|*.*";
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = initializeDalXmlPath;
            openFileDialog.AddExtension = true;
            openFileDialog.DereferenceLinks = true;
            openFileDialog.Filter = extention;

            openFileDialog.FilterIndex = 0;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ExportToXml(ImportFromExcel(openFileDialog.FileName), Path.GetDirectoryName(openFileDialog.FileName));
        }

        [STAThread]
        public static void Main(string[] args)
        {
            ConvertTo();
        }
    }
}