using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.Ladder;

using DXS.PCE.Naming.Tools;

namespace DXS.PCE.DataTypes
{
    public class StringList
    {
        private ArrayList data;

        /// <summary>
        /// Constructor
        /// </summary>
        public StringList()
        {
            data = new ArrayList();
        }

        /// <summary>
        /// Wheter it sorted now or not
        /// </summary>
        public bool Sorted { get; set; }

        /// <summary>
        /// Indexer
        /// </summary>
        public string this[int index]
        {
            get
            {
                if (index >=0 && index < data.Count)
                    return (string) data[index];
                return "";
            }
            set
            {
                if (index >= 0 && index < data.Count)
                    data[index] = value;
            }
        }

        /// <summary>
        /// Get number of inputs
        /// </summary>
        public int Count
        {
            get { return data.Count; }
        }

        /// <summary>
        /// Access content as a flat string
        /// </summary>
        public string Text
        {
            get { return GetText(); }
            set { SetText(value); }
        }

        /// <summary>
        /// Distructor
        /// </summary>
        ~StringList()
        {
            data = null;
        }

        /// <summary>
        /// Add Line
        /// </summary>
        /// <param name="str"></param>
        public void Add(string str)
        {
            data.Add(str);
            if (Sorted)
                Sort();
        }

        /// <summary>
        /// Sort Lines
        /// </summary>
        private void Sort()
        {
            data.Sort();
        }

        /// <summary>
        /// Clear
        /// </summary>
        public void Clear()
        {
            data.Clear();
        }

        /// <summary>
        /// Import from a source StringList
        /// </summary>
        /// <param name="src"></param>
        public void Import(StringList src)
        {
            data.Clear();
            for (int i = 0; i <= src.Count - 1; i++)
            {
                Add(src[i]);
            }
        }

        /// <summary>
        /// Get index of a specified string
        /// </summary>
        /// <param name="AValue"></param>
        /// <returns></returns>
        public int IndexOf(string AValue)
        {
            return data.IndexOf(AValue);
        }

        private string GetText()
        {
            string result = "";
            for (int i = 0; i <= Count - 1; i++)
            {
                result += this[i] + "\n\r";
            }
            return result;
        }

        private void SetText(string text)
        {
            try
            {
                Clear();
                if (string.IsNullOrEmpty(text))
                    return;
                string tmpStr = text;
                tmpStr = tmpStr.Replace("\r\n", "\n\r");
                tmpStr = tmpStr.Replace("\n\r", "\n");
                tmpStr = tmpStr.Replace("\r", "\n");
                while (!string.IsNullOrEmpty(tmpStr))
                {
                    if (tmpStr.IndexOf("\n") < 0)
                    {
                        if (tmpStr.Length > 0)
                        {
                            Add(tmpStr);
                            tmpStr = null;
                        }
                    }
                    else
                    {
                        Add(tmpStr.Substring(0, tmpStr.IndexOf("\n")));
                        tmpStr = tmpStr.Substring(tmpStr.IndexOf("\n") + 1, tmpStr.Length - tmpStr.IndexOf("\n") - 1);
                    }
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public string getNames(int index)
        {
            string s = this[index];
            if (s.IndexOf("=") >= 0)
                return s.Substring(0, s.IndexOf("="));
            return "";
        }

        public string getValues(string Name)
        {
            for (int i = 0; i <= Count - 1; i++)
                if (getNames(i).Trim().ToUpper() == Name.Trim().ToLower())
                {
                    string s = this[i];
                    return s.Substring(s.IndexOf("=") + 1, s.Length - s.IndexOf("=") - 1);
                }

            return "";
        }
    }

    public delegate void ChangeItem(object sender, ErrorElementBase item);

    public delegate void TNotifyEvent(Object Sender);

    public delegate void TNotifyActionTransitionAdd(Object Sender, PouBase pou);

    public delegate void TgetVarEvent(Object Sender, string VarName, ref float Value, ref bool Found);

    public delegate void TParseErrorEvent(Object Sender, int ParseError, ref float Value, ref bool Found);

    public delegate void TgetVariableTypeEvent(Object Sender, string VariableName, ref string VariableType);

    public delegate void TgetFunctionTypeEvent(Object Sender, string FunctionName, ref string FunctionType);

    public delegate void TgetFunctionInputCountEvent(Object Sender, string FunctionName, ref int FunctionInputCount);

    public delegate void TgetFunctionInputNameEvent(
        Object Sender, string FunctionName, int InputNo, ref string FunctionInputName);

    public delegate void TgetFunctionInputTypeEvent(
        Object Sender, string FunctionName, int InputNo, ref string FunctionInputType);

    public delegate void TBindIOVariableEvent(Object Sender, string aFormal, string VType, VariableClass VClass,
                                              ref string anActual, ref bool anIsConstant, LDPin relatedPin);

    /// <summary>
    /// Summary description for Class2.
    /// </summary>
    public enum TDrawMode
    {
        Normal,
        Highlight,
        Outline,
        Active,
        Error,
        HighLightError,
        //PartialHighlight
    }

    public enum BodyTypeEnum
    {
        None,
        ST, //1131
        IL, //1131
        SFC, //1131
        Ladder, //1131
        FBD, //1131
        FBD1499,
        FFD,
        ECC
    }

    [Flags]
    public enum VariableClass
    {
        None = 1,
        Input = 2,
        Output = 4,
        Local = 8,
        Extern = 16,
        InOut = 32,
        FunctionBock = 64,
        Function = 128,
        Temp = 256,
        Global = 512,
        ImplicitLocal = 1024,
        InputEvent = 2048,
        OutputEvent = 4096,
        AccessVar = 8192,
        StaticLocal = 16384,
        Field = 32786,
        Data = 65536,

    }

    public enum TAccessType
    {
        None,
        ReadOnly,
        ReadWrite,
    }

    [Flags]
    public enum TUserRight
    {
        EditName = 1,
        EditType = 4,
        EditInitialValue = 8,
        EditAccessAlias = 16,
        EditAccessType = 32,
        None = 64
    }

    public enum TVariableKind
    {
        Simple,
        Array,
        Structure,
        FunctionBlock,
    }

    public enum PouType
    {
        None,
        Program,
        FunctionBlock,
        Function
    }

    public enum TScrollDirection
    {
        None,
        North,
        South,
        West,
        East,
        NorthWest,
        NorthEast,
        SouthWest,
        SouthEast,
    }

    public enum GraphicalEditorState
    {
        Normal,
        SelectRegion,
        SelectingRegion,
        Scroll,
        Scrolling,
        Insert,
        Moving,
        Pasting,
    }

    public enum TUndoType
    {
        DeleteElement,
        CutElement,
        PasteElement,
        AddElement,
        MoveElement,
        MoveForward,
        MoveBackward,
        ChangeVariable,
        ChangeActionBlockQualifier,
        ChangeActionBlockType,
        ChangeActionBlockTime,
        ChangeTransitionType,
        ChangeTransitionCondition,
        ChangeJumpReverse,
        None
    }

    public class Constants
    {
        #region FFFunctionBlockType enum

        public static readonly int FFFunctionBlockType_COUNT = 11;

        public enum FFFunctionBlockType
        {
            None                                = 0,
            AnalogInput                         = 1 ,
            AnalogOutput                        = 2 ,
            DiscreteInput                       = 3 ,
            DiscreteOutput                      = 4 ,
            Bias_Gain                           = 5,
            ManualLoader                        = 6,
            PDControl                           = 7,
            PIDControl                          = 8,
            Ratio                               = 9,
            ControlSelector                     =10,
            Resource                            =11,
            Advance_PV                          =12,
            Basic_PV                            =13,
            Discrete_PV                         =14,
            Flow_Cal                            =15,
            Pressure_Cal_Basic                  =16,
            Radarlevel_Cal_Basic                =17,
            Temperature_Cal_Basic               =18,
            DeviceControl                       =19,
            OutputSplitter                      =20,
            SignalCharacterizer                 =21,
            LeadLag                             =22,
            DeadTime                            =23,
            Integrator                          =24,
            Pulse_Input                         =25,
            Complex_AO                          =26,
            Complex_Do                          =27,
            Step_Output_Pid                     =28,
            SetpointRampGenerator               =29,
            Arithmetic                          =30,
            Calculate_Analog                    =31,
            Timer                               =32,
            AnalogAlarm                         =33,
            DiscreteAlarm                       =34,
            Analog_Human_Interface              =35,
            Discrete_Human_Interface            =36,
            MDI                                 =37,
            MDO                                 =38,
            MAI                                 =39,
            MAO                                 =40,
            Resource_Block_2                    =41,
            Calculate_Discrete                  =42,
            Input_Selector                      =43,
            FFB                                 =44,
            AngCntRateLimit                     =45,
            AngCntScaler                        =46,
            AngCntSignalGenerator               =47,
            AngCntSignalSelector                =48,
            AngContFilter                       =49,
            AngContLimit                        =50,
            AngContRamp                         =51,
            LogicalAnd                          =52,
            LogicalBidirectionalEdgeTrigger     = 53,
            LogicalBooleanFanInput              = 54,
            LogicalBooleanFanOutput             = 55,
            LogicalMultiplexer                  = 56,
            LogicalNegativeEdgeTrigger          = 57,
            LogicalNot                          = 58,
            LogicalOr                           = 59,
            LogicalPositiveEdgeTrigger          = 60,
            LogicalResetSetFlipFlop             = 61,
            LogicalSetResetFlipFlop             = 62,
            LogicalTransfer                     = 63,
            MathAbsoluteValue                   = 64,
            MathAdd                             = 65,
            MathComparator                      = 66,
            MathDivide                          = 67,
            MathMultiply                        = 68,
            MathSubtract                        = 69,
            TimerCounter                        = 70,
            TimerDateTimeEvent                  = 71,
            TimerOffDelayTimer                  = 72,
            TimerOnDelayTimer                   = 73,
            TimerRetentiveTimerFunction         = 74,
            TimerTimedPulseFunction             = 75,
            DescreteAlarm                       = 76,
            PIDAutoTune                         = 77,
            //MODBUS_Read_Register32              = 78,
            //MODBUS_Write_Register_32            = 79,
            //MODBUS_Read_Bits64                  = 80,
            //MODBUS_Write_Bits_64                = 81

            Modbus_ReadBit                      = 78,// 0x80020E01,
            Modbus_ReadBits_8                   = 79,//= 0x80020E02,
            Modbus_ReadBits_64                  = 80,//= 0x80020E03,
            Modbus_WriteBit                     = 81,//= 0x80020E04,
            Modbus_WriteBits_8                  = 82,//= 0x80020E05,
            Modbus_WriteBits_64                 = 83,//= 0x80020E06,
            Modbus_ReadRegister                 = 84,//= 0x80020E07,
            Modbus_ReadRegisters_8              = 85,//= 0x80020E08,
            Modbus_ReadRegisters_32             = 86,//= 0x80020E09,
            Modbus_WriteRegister                = 87,//= 0x80020E0A,
            Modbus_WriteRegisters_8             = 88,// 0x80020E0B,
            Modbus_WriteRegisters_32            = 89,//= 0x80020E0C



        }


        public static ulong MakeDateTime(int year, int month, int day, int hour, int min, int sec, int millisec)
        {
            //TODO: Implement millisec
            // baraye saakhte time_t az rooye tm, bayad year - 1900 she va month - 1. Tebghe http://www.cplusplus.com/reference/clibrary/ctime/mktime.html
            var retTm = new DateTime(year, month, day, hour, min, sec, millisec);

            //In block dare tarikhe 1/1/1971 ro misaze baraye diff gereftan
            var _tm = new DateTime(1971, 1, 1, 0, 0, 0, 0);
            var diff = retTm - _tm;

            ulong res =(ulong)diff.Milliseconds * 32 ;
            return res;
        }

        #endregion

        public static readonly int MAX_INPUT_COUNT = 10;

        public static readonly List<string> NumericElementaryTypeNames = new List<String>{
                                                    "BOOL","SINT", "INT", "DINT", "LINT", "USINT",
                                                    "UINT", "UDINT", "ULINT", "REAL", "LREAL"
                                                };

        public static readonly string[] counterTypes = {
                                                           "INT", "DINT", "LINT", "UDINT", "ULINT"
                                                       };

        public static readonly List<string> UnsignedNumericElementaryTypeNames = new List<string> { "USINT", "UINT", "UDINT", "ULINT" };
        public static readonly List<string> BitWiseElementaryTypes = new List<string> { "BOOL", "BYTE", "WORD", "DWORD", "LWORD" };

        public static readonly List<string> FFFixParamsStr = new List<string>{ "Attributes"  ,  
                                                            "ST_REV"      , 
                                                            "TAG_DESC"    , 
                                                            "STRATEGY"    , 
                                                            "ALERT_KEY"   ,
                                                            "MODE_BLK"    , 
                                                            "BLOCK_ERR"   ,                                                            
                                                };

        private static Font _defaultFont = SystemFonts.DefaultFont;
        public static Font TryGetFont(string fntName, float fntSize, FontStyle fntStyle)
        {
            var res = _defaultFont;
            try
            {
                var f = SystemFonts.GetFontByName(fntName);
                if (f != null)
                    res = new Font(fntName, fntSize, fntStyle);
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return res;
        }

    
       
       
       
        public static readonly TUserRight urAll = TUserRight.EditName | TUserRight.EditType |
                                                  TUserRight.EditInitialValue | TUserRight.EditAccessAlias |
                                                  TUserRight.EditAccessType;

        public static readonly Color ValueColor = Color.Green;

        public static readonly VariableClass vcAll = VariableClass.Input        | 
                                                     VariableClass.Output       |
                                                     VariableClass.Local        |
                                                     VariableClass.Temp         |
                                                     VariableClass.Extern       |                                                     
                                                     VariableClass.InOut        |   
                                                     VariableClass.Function     |
                                                     VariableClass.FunctionBock |
                                                     VariableClass.ImplicitLocal|
                                                     VariableClass.StaticLocal  |
                                                     VariableClass.Data;

        public static readonly VariableClass vcReadable = VariableClass.Input        | 
                                                          VariableClass.Output       |
                                                          VariableClass.Local        | 
                                                          VariableClass.Extern       |
                                                          VariableClass.Extern       |
                                                          VariableClass.Temp         |
                                                          VariableClass.InOut        |
                                                          VariableClass.Function     |
                                                          VariableClass.FunctionBock |
                                                          VariableClass.ImplicitLocal|
                                                          VariableClass.Data;

      

        public static readonly VariableClass vcWritable = VariableClass.Output | 
                                                          VariableClass.Local  |
                                                          VariableClass.Temp   |
                                                          VariableClass.Extern | 
                                                          VariableClass.InOut  |
                                                          VariableClass.Extern |
                                                          VariableClass.InOut  |
                                                          VariableClass.Function |
                                                          VariableClass.FunctionBock |
                                                          VariableClass.ImplicitLocal|
                                                          VariableClass.Data;

        public static uint[] BlockDDItemId =
            {
                2147615184, // analog_input_block                       //0
                2147615216, // analog_output_block                      //1
                2147615248, // discrete_input_block                     //2
                2147615280, // discrete_output_block                    //3
                2147615312, // bias_gain_block                          //4
                2147615344, // manual_loader_block                      //5
                2147615376, // proportional_derivative_block            //6 
                2147615408, // proportional_integral_derivative_block   //7
                2147615440, // ratio_block                              //8
                2147615472, // control_selector_block                   //9 
                2147615504, // resource_block                           //10
                2147616048, // advanced_pv_basic                        //11
                2147616112, // basic_pv_basic                           //12
                2147616176, // discrete_pv_basic                        //13
                2147616240, // flow_cal_basic                           //14 
                2147616304, // pressure_cal_basic                       //15
                2147616368, // radarlevel_cal_basic                     //16
                2147616464, // temperature_cal_basic                    //17
                2147616528, // device_control                           //18
                2147616560, // output_splitter                          //19
                2147616592, // signal_characterizer                     //20
                2147616624, // lead_lag                                 //21
                2147616656, // deadtime                                 //22
                2147616688, // integrator                               //23
                2147616720, // pulse_input                              //24
                2147616752, // complex_ao                               //25
                2147616784, // complex_do                               //26
                2147616816, // step_output_pid                          //27
                2147616848, // setpoint_ramp_generator                  //28
                2147616912, // arithmetic                               //29
                2147616944, // calculate_analog                         //30
                2147616976, // timer                                    //31
                2147617008, // analog_alarm                             //32
                2147617040, // discrete_alarm                           //33
                2147617072, // analog_human_interface                   //34
                2147617104, // discrete_human_interface                 //35
                2147617136, // mdi_block                                //36
                2147617168, // mdo_block                                //37
                2147617200, // mai_block                                //38
                2147617232, // mao_block                                //39
                2147617520, // resource_block_                          //40
                2147618576, // calculate_discrete                       //41
                2147647600, // input_selector                           //42
                4294967294, // flexible_function_block                  //43
                0xFA000025,//AngCntRateLimit                            =45,                  
                0xFA000026,//AngCntScaler                               =46,
                0xFA000027,//AngCntSignalGenerator                      =47,
                0xFA000028,//AngCntSignalSelector                       =48,
                0xFA000029,//AngContFilter                              =49,
                0xFA000030,//AngContLimit                               =50,
                0xFA000031,//AngContRamp                                =51,
                0xFA000002,//LogicalAnd                                 =52,
                0xFA000004,//LogicalBidirectionalEdgeTrigge             = 53,
                0xFA000008,//LogicalBooleanFanInput                     = 54,
                0xFA000009,//LogicalBooleanFanOutput                    = 55,
                0xFA000012,//LogicalMultiplexer                         = 56,
                0xFA000005,//LogicalNegativeEdgeTrigger                 = 57,
                0xFA000001,//LogicalNot                                 = 58,
                0xFA000003,//LogicalOr                                  = 59,
                0xFA000006,//LogicalPositiveEdgeTrigger                 = 60,
                0xFA000011,//LogicalResetSetFlipFlop                    = 61,
                0xFA000010,//LogicalSetResetFlipFlop                    = 62,
                0xFA000007,//LogicalTransfer                            = 63,
                0xFA000017,//MathAbsoluteValue                          = 64,
                0xFA000013,//MathAdd                                    = 65,
                0xFA000018,//MathComparator                             = 66,
                0xFA000016,//MathDivide                                 = 67,
                0xFA000015,//MathMultiply                               = 68,
                0xFA000014,//MathSubtract                               = 69,
                0xFA000022,//TimerCounter                               = 70,
                0xFA000021,//TimerDateTimeEvent                         = 71,
                0xFA000023,//TimerOffDelayTimer                         = 72,
                0xFA000024,//TimerOnDelayTimer                          = 73,
                0xFA000020,//TimerRetentiveTimerFunction                = 74,
                0xFA000019,//TimerTimedPulseFunction                    = 75,
                0xFA100001,//DescreteAlarm                              = 76,
                0xFA000000,//PIDAutoTune                                = 77,
                //0x80020E03,//MODBUS Read Register 32                    = 78,
                //0x80020E07, //MODBUS Write Register 32                  = 79,
                //0x80020E01,//MODBUS Read Bits 64                        = 80,
                //0x80020E05, //MODBUS Write Bits 64                      = 81,
                0x80020E01,//               Modbus_ReadBit                      = 78,// 
                0x80020E02,//Modbus_ReadBits_8                   = 79,//= ,
                0x80020E03,// Modbus_ReadBits_64                  = 80,//=
                0x80020E04,// Modbus_WriteBit                     = 81,//=
                0x80020E05,// Modbus_WriteBits_8                  = 82,//=
                0x80020E06,// Modbus_WriteBits_64                 = 83,//=
                0x80020E07,// Modbus_ReadRegister                 = 84,//=
                0x80020E08,// Modbus_ReadRegisters_8              = 85,//=
                0x80020E09,// Modbus_ReadRegisters_32             = 86,//=
                0x80020E0A,// Modbus_WriteRegister                = 87,//=
                0x80020E0B,// Modbus_WriteRegisters_8             = 88,// 
                0x80020E0C// Modbus_WriteRegisters_32            = 89,//=

           
            };



        public Constants()
        {
            //
            // TODO: Add constructor logic here
            //
        }


        public static bool IsStandardFB(string AFBName)
        {
            bool Result = (AFBName == "CTU") || (AFBName == "CTD") || (AFBName == "CTUD") || (AFBName == "F_TRIG") ||
                          (AFBName == "R_TRIG") || (AFBName == "RS") || (AFBName == "RTC") || (AFBName == "SEMA") ||
                          (AFBName == "SR") || (AFBName == "TOF") || (AFBName == "TON") || (AFBName == "ADD");
            return Result;
        }

        public static string GetGuidsStr(List<Guid> guids)
        {
            var res = "";
            if (guids.Count > 0)
                res += guids[0];
            for (int w = 1; w < guids.Count; w++)
            {
                res += ", " + guids[w];
            }
            return res;
        }
        public static string GetListStr(List<string> stringList)
        {
            var res = "";
            if (stringList.Count > 0)
                res += stringList[0];
            for (int w = 1; w < stringList.Count; w++)
            {
                res += ", " + stringList[w];
            }
            return res;
        }
        public static string GetArrayStr(string[] array)
        {
            var res = "";
            if (array.Length > 0)
                res += array[0];
            for (int w = 1; w < array.Length; w++)
            {
                res += ", " + array[w];
            }
            return res;
        }
        public static int getLineCount(string s)
        {
            var sl = new StringList {Text = s};
            return sl.Count;
        }

        public static int getLineLastLineLen(string s)
        {
            var sl = new StringList {Text = s};
            if (sl.Count == 0)
                return 0;
            return sl[sl.Count - 1].Length;
        }

        public string MakeStringCommaSeparated(List<string> stringList)
        {
            if (stringList.Count == 0)
                return "";

            var res = stringList[0];

            for (int w = 1; w < stringList.Count - 1; w++)
            {
                res += ", " + (stringList[w]);
            }
            return res;
        }
        //public static string DDItemId2BlockTypeName(StandardBlocksDDItemId ddItemId)
        //{
        //    var ffFunctionBlockType = DDItemId2FFBlockType(ddItemId);
        //    return FFFunctionBlockTypeTitles[(int) ffFunctionBlockType];
        //}

        //public static FFFunctionBlockType DDItemId2FFBlockType(StandardBlocksDDItemId pDDItemId)
        //{
        //    return DDItemId2FFBlockType((uint) pDDItemId);
        //}

        public static FFFunctionBlockType DDItemId2FFBlockType(uint pDDItemId)
        {
            var w = (int) FFFunctionBlockType.None; // 0
            FFFunctionBlockType result;
            foreach (uint dditemId in BlockDDItemId)
            {
                w++;
                if (dditemId == pDDItemId)
                {
                    result = (FFFunctionBlockType) w;
                    return result;
                }
            }
            return FFFunctionBlockType.None;
        }

        //public static string getFBTitle(FFFunctionBlockType functionBlockType)
        //{
        //    return FFFunctionBlockTypeTitles[(int) functionBlockType];
        //}

        public static bool IsValidName(string Name)
        {
            return NameValidityChecker.IsValidStructurally(Name, StructureType.General);
        }

        public static string HYBRID_Project_NAME = "CortexM3FlexiblePart";//"CortexM3WholeProject";

    }

    public class CSet : object
    {
        // Union
        public static object Or(object A, object B)
        {
            if ((A == null) || (B == null)) throw (new ArgumentNullException());
            if (A.GetType() != B.GetType()) throw (new Exception("Different set types"));
            return (int) A | (int) B;
        }

        public static object Union(object A, object B)
        {
            if ((A == null) || (B == null)) throw (new ArgumentNullException());
            if (A.GetType() != B.GetType()) throw (new Exception("Different set types"));
            return (int) A | (int) B;
        }

        // Intersection
        public static object And(object A, object B)
        {
            if ((A == null) || (B == null)) throw (new ArgumentNullException());
            if (A.GetType() != B.GetType()) throw (new Exception("Different set types"));
            return (int) A & (int) B;
        }

        public static object Intersection(object A, object B)
        {
            if ((A == null) || (B == null)) throw (new ArgumentNullException());
            if (A.GetType() != B.GetType()) throw (new Exception("Different set types"));
            return (int) A & (int) B;
        }

        // Difference 
        public static object Xor(object A, object B)
        {
            if ((A == null) || (B == null)) throw (new ArgumentNullException());
            if (A.GetType() != B.GetType()) throw (new Exception("Different set types"));
            return ((int) A | (int) B) ^ (int) B;
        }

        public static object Diff(object A, object B)
        {
            if ((A == null) || (B == null)) throw (new ArgumentNullException());
            if (A.GetType() != B.GetType()) throw (new Exception("Different set types"));
            return ((int) A | (int) B) ^ (int) B;
        }

        // Membership - A in B, A can be a single value or a set. 
        public static bool In(object A, object B)
        {
            if ((A == null) || (B == null)) throw (new ArgumentNullException());
            if (A.GetType() != B.GetType()) throw (new Exception("Different set types"));
            return (((int) A & (int) B) == (int) A);
        }

        public static bool IsMember(object ASet, object AElem)
        {
            return In(AElem, ASet);
        }
    }

    public class FarinehConvert
    {
        public static string POUTypeToString(PouType POUType)
        {
            if (POUType == PouType.Function)
                return "FUNCTION";

            if (POUType == PouType.Program)
                return "PROGRAM";

            if (POUType == PouType.FunctionBlock)
                return "FUNCTION_BLOCK";

            return ""; // by defualt
        }

        public static PouType StringToPOUType(string s)
        {
            // Convert s to upper case
            s = s.ToUpper();

            if (s == "FUNCTION")
                return PouType.Function;

            if (s == "PROGRAM")
                return PouType.Program;

            if (s == "FUNCTION_BLOCK")
                return PouType.FunctionBlock;

            return PouType.None; // by defualt
        }
    }

    public class ArraySubrange
    {
        public int RangeEnd;
        public int RangeStart;

        public ArraySubrange(int pStart, int pEnd)
        {
            RangeStart = pStart;
            RangeEnd = pEnd;
        }

        public bool IsInRange(int Value)
        {
            return ((Value >= RangeStart) &&
                    (Value <= RangeEnd));
        }
    }

    public class ArraySubranges : CollectionBase
    {
        public ArraySubrange this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (ArraySubrange) (List[index]);
                return null;
            }
        }

        public void Add(ArraySubrange arraySubrange)
        {
            List.Add(arraySubrange);
        }

        public void Add(ArraySubranges arraySubranges)
        {
            foreach (ArraySubrange arraySubrange in arraySubranges)
                List.Add(arraySubrange);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }
    }

    public static class FileUtils
    {
        public static void DeleteRecursiveDirectory(string path)
        {
            foreach (string file in Directory.GetFiles(path))
                try
                {
                    var myFile = new FileInfo(file);
                    myFile.Attributes -= FileAttributes.ReadOnly;
                    myFile.IsReadOnly = false;
                    myFile.Delete();
                    File.Delete(file);
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            foreach (string dir in Directory.GetDirectories(path))
                DeleteRecursiveDirectory(dir);
            Directory.Delete(path);
        }
    }
    public enum ExportStatus
    {
    None,    Data, Event, DataAndEvent
    }

    public enum ModbusBulkReadFunctionCode
    {
        Unspecified = 0,
        ReadCoils = 0x01,
        ReadDiscreteInputs = 0x02,
        ReadHoldingRegisters = 0x03,
        ReadInputRegisters = 0x04,
    }
    public enum ModbusBulkWriteFunctionCode
    {
        UnSpecified = 0       ,
        WriteMultipleCoils     = 0x0F,
        WriteMultipleregisters = 0x10 
    }

    public enum PouParallelActionType
    {
        None,
        ClearStructDtCache,
        UpdtaeStructDtCache,
        AddPouToDepository
    }

    public enum CheckProjectResult
    {
        Error,
        Succeeded,
        UserCanceled
    }
    public enum ProjectType
    {
        Library,
        SFC,
        FBD,
        ST,
        LD
    }
    public enum SaveValueModeEnum
    {
        SwitchToSafeValue,
        KeepLastValue
    }
    public enum HCVarType
    {
        T_ushort,
        T_short,
        T_uint,
        T_int,
        T_float,
        T_string,
        T_array

    };
}
