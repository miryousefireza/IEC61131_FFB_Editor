using DXS.PCE.DataTypes;

public enum FFBBaseVarType
{
    INPUT,
    OUTPUT,
    CONTAINED
} ;

namespace DXS.PCE.DataTypes
{
    public static class GeneratedCodeTypeManager
    {

      public static string CMappedType(string type)//TODO: This list (method should Cover all Datatypes)
        {
            switch (type.ToUpper())
            {
                case "BOOL":
                    return "Param_Boolean";

                case "SINT":
                    return "Param_Integer8";

                case "INT":
                    return "Param_Integer16";

                case "DINT":
                    return "Param_Integer32";

                case "ANY_INT":
                case "LINT":
                    return "Param_Integer64";
                    //return "Param_Integer32";

                case "USINT":
                    return "Param_Unsigned8";

                case "UINT":
                    return "Param_Unsigned16";

                case "UDINT":
                    return "Param_Unsigned32";

                case "ULINT":
                    return "Param_Unsigned64";

                case "REAL":
                    return "Param_Float";

                case "ANY":
                case "ANY_NUM":
                case "ANY_REAL":
                case "ANY_ELEMENTARY":
                case "LREAL":
                    return "Param_Float";
//                    return "Float64";

                case "TIME":
                    return "Param_TimeDifference"; // "Param_Time";

                case "DATE":
                    return "Param_Date";

                case "TIME_OF_DAY":
                case "TOD":
                    return "Param_TimeOfDay";

                case "DATE_AND_TIME":
                case "DT":
                    return "Param_Date";

                case "STRING":
                    return "Param_VisibleString";

                case "BYTE":
                    return "Param_Integer8"; //"Param_BitString8";

                case "WORD":
                    return "Param_Integer16"; // "Param_BitString16";

                case "DWORD":
                    return "Param_Integer32"; //"Param_BitString32";

                case "ANY_BIT":
                case "LWORD":
                    return "Param_Integer32"; //"Param_BitString64";

                case "WSTRING":
                    return "Param_VisibleString";

                case "DS66":
                    return "IOParam_Discrete";

                case "DS65":
                    return "IOParam_Float";
                case "DS67":
                    return "IOParam_BitString16";
                case "DS157":
                    return "IOParam_BitString32";
                case "DS158":
                    return "IOParam_BitString64";
                case "DS69":
                    return "Param_Mode";
                case "DS83":
                    return "Param_SimulateDiscrete";
                case "DS82":
                    return "Param_SimulateFloat";
                case "DS71": //32
                    return "Param_AlarmFloat";
               case "DS72": //26
                    return "Param_AlarmDiscrete";
               case "DS73": //26
                    return "Param_EventUpdate";
               case "DS74": //16
                    return "Param_AlarmSummary";
               case "DS192": //16
               case "FC_STATUS": //16
                    return "Param_ModbusFCStatus";
               //case "DS82": //16
               //     return "Param_SimulateFloat";

                default:
                    var tp = TypeManager.Instance.GetDataType(type);
                    if (tp!=null )
                        if (tp.getComposition()==TComposition.Array)
                        {
                            return "Param_Array";
                        }
                    return type;
            }
        }
      public static uint CMappedSize(string type)//TODO: This list (method should Cover all Datatypes)
        {
            switch (type.ToUpper())
            {
                case "BOOL":
                    return 2;///Param_Boolean);

                case "SINT":
                    return 8;//"Param_Integer8";

                case "INT":
                    return 8;// "Param_Integer16";

                case "DINT":
                    return 12;// "Param_Integer32";

                case "ANY_INT":
                case "LINT":
                    return 16;//"Param_Integer64";
                    //return "Param_Integer32";

                case "USINT":
                    return 8;//"Param_Unsigned8";

                case "UINT":
                    return 8;//"Param_Unsigned16";

                case "UDINT":
                    return 12;//"Param_Unsigned32";

                case "ULINT":
                    return 16;//"Param_Unsigned64";

                case "REAL":
                    return 136;////"Param_Float";

                case "ANY":
                case "ANY_NUM":
                case "ANY_REAL":
                case "ANY_ELEMENTARY":
                case "LREAL":
                    return 136; //"Param_Float";
//                    return "Float64";

                case "TIME":
                    return 12;// "Param_TimeDifference"; // "Param_Time";

                case "DATE":
                    return 136;//"Param_Date";

                case "TIME_OF_DAY":
                case "TOD":
                    return 12;// "Param_TimeOfDay";

                case "DATE_AND_TIME":
                case "DT":
                    return 16;// "Param_Date";

                case "STRING":
                    return 66;// "Param_VisibleString";

                case "BYTE":
                    return 8;// "Param_Integer8"; //"Param_BitString8";

                case "WORD":
                    return 8;// "Param_Integer16"; // "Param_BitString16";

                case "DWORD":
                    return 12;// "Param_Integer32"; //"Param_BitString32";

                case "ANY_BIT":
                case "LWORD":
                    return 12;// "Param_Integer32"; //"Param_BitString64";

                case "WSTRING":
                    return 66;// "Param_VisibleString";

                case "DS66":
                    return 24;// "IOParam_Discrete";

                case "DS65":
                    return 10;// "IOParam_Float";
                case "DS69":
                    return 4;
                case "DS83": //Param_SimulateDiscrete
                    return 10;
                case "DS82": //Param_SimulateFloat
                    return 22;

                case "DS71": //"Param_AlarmFloat"
                    return 32;
                case "DS72": //"Param_AlarmDiscrete"//
                    return 26;
                case "DS73": //"Param_EventUpdate"
                    return 26;
                case "DS74": //"Param_AlarmSummary"
                    return 16;
                default:
                    return 2;
            }
        }

    }
}