using DXS.PCE.DataTypes;

namespace DXS.PCE.VariableManagement
{
    /// <summary>
    /// 
    /// </summary>
    public class BaseTypes
    {
        #region Enums

        public enum TIECLanguage
        {
            lt_None,
            lt_Ladder,
            lt_SFC,
            lt_FBD,
            lt_IL,
            lt_ST,
        }

        #endregion

        #region Constants

        public const TUserRight GTUserRight =
            TUserRight.EditAccessAlias | TUserRight.EditAccessType | TUserRight.EditInitialValue | TUserRight.EditName |
            TUserRight.EditType | TUserRight.None;

        public const int IEC_GENERIC_TYPE_COUNT = 6;
        public const int IEC_TYPE_COUNT = 20;
        public const int VT_BOOL = 1;
        public const int VT_BYTE = 16;
        public const int VT_DATE = 13;
        public const int VT_DINT = 4;
        public const int VT_DT = 15;
        public const int VT_DWORD = 18;
        public const int VT_INT = 2;
        public const int VT_LINT = 5;
        public const int VT_LREAL = 11;
        public const int VT_LWORD = 19;
        public const int VT_NONE = 0;
        public const int VT_REAL = 10;
        public const int VT_SINT = 3;
        public const int VT_TIME = 12;
        public const int VT_TOD = 14;
        public const int VT_UDINT = 8;
        public const int VT_UINT = 7;
        public const int VT_ULINT = 9;
        public const int VT_USINT = 6;
        public const int VT_WORD = 17;

        #endregion

        /*const
		vcReadable = [vcInput, vcLocal, vcExtern, vcInOut];
		vcWritable = [vcOutput, vcLocal, vcExtern, vcInOut];
		vcAll = [vcInput, vcOutput, vcLocal, vcExtern, vcInOut];
		urAll = [urEditName, urEditType,urEditInitialValue, urEditAccessAlias, urEditAccessType];*/

        public static readonly string[] IECElementaryDataTypes = new string[IEC_TYPE_COUNT]
            {
                "BOOL", "SINT", "INT", "DINT",
                "LINT", "USINT", "UINT", "UDINT", "ULINT", "REAL", "LREAL", "TIME", "DATE", "TOD", "DT",
                "STRING", "BYTE", "WORD", "DWORD", "LWORD"
            };

        public static readonly string[] IECGenericDataTypes = new string[IEC_GENERIC_TYPE_COUNT]
            {
                "ANY", "ANY_NUM", "ANY_REAL",
                "ANY_INT", "ANY_BIT", "ANY_DATE"
            };

        public static VariableClass GvcAll = VariableClass.Extern | VariableClass.InOut |
                                             VariableClass.Input | VariableClass.Local |
                                             VariableClass.Local | VariableClass.None |
                                             VariableClass.None | VariableClass.Output;

        public static TIECLanguage StringToLanguage(string S)
        {
            TIECLanguage result = TIECLanguage.lt_None;
            if ((S == "Ladder"))
            {
                result = TIECLanguage.lt_Ladder;
            }
            else
            {
                if ((S == "SFC"))
                {
                    result = TIECLanguage.lt_SFC;
                }
                else
                {
                    if ((S == "FBD"))
                    {
                        result = TIECLanguage.lt_FBD;
                    }
                    else
                    {
                        if ((S == "IL"))
                        {
                            result = TIECLanguage.lt_IL;
                        }
                        else
                        {
                            if ((S == "ST"))
                            {
                                result = TIECLanguage.lt_ST;
                            }
                        }
                    }
                }
            }
            return result;
        }

        public static string LanguageToString(TIECLanguage ALanguage)
        {
            string result = null;
            if (ALanguage == TIECLanguage.lt_Ladder)
            {
                result = "Ladder";
            }
            else if (ALanguage == TIECLanguage.lt_SFC)
            {
                result = "SFC";
            }
            else if (ALanguage == TIECLanguage.lt_FBD)
            {
                result = "FBD";
            }
            else if (ALanguage == TIECLanguage.lt_IL)
            {
                result = "IL";
            }
            else if (ALanguage == TIECLanguage.lt_ST)
            {
                result = "ST";
            }
            else
            {
                result = "";
            }
            return result;
        }

        public static string getSize(string AType)
        {
            string result = null;
            if (AType == "SINT")
            {
                result = "1";
            }
            else
            {
                if (AType == "INT")
                {
                    result = "2";
                }
                else
                {
                    if (AType == "DINT")
                    {
                        result = "4";
                    }
                    else
                    {
                        if (AType == "LINT")
                        {
                            result = "8";
                        }
                        else
                        {
                            if (AType == "USINT")
                            {
                                result = "1";
                            }
                            else
                            {
                                if (AType == "UINT")
                                {
                                    result = "2";
                                }
                                else
                                {
                                    if (AType == "UDINT")
                                    {
                                        result = "4";
                                    }
                                    else
                                    {
                                        if (AType == "ULINT")
                                        {
                                            result = "8";
                                        }
                                        else
                                        {
                                            if (AType == "REAL")
                                            {
                                                result = "4";
                                            }
                                            else
                                            {
                                                if (AType == "LREAL")
                                                {
                                                    result = "8";
                                                }
                                                else
                                                {
                                                    if (AType == "BOOL")
                                                    {
                                                        result = "1";
                                                    }
                                                    else
                                                    {
                                                        if (AType == "BYTE")
                                                        {
                                                            result = "1";
                                                        }
                                                        else
                                                        {
                                                            if (AType == "WORD")
                                                            {
                                                                result = "2";
                                                            }
                                                            else
                                                            {
                                                                if (AType == "DWORD")
                                                                {
                                                                    result = "4";
                                                                }
                                                                else
                                                                {
                                                                    if (AType == "LWORD")
                                                                    {
                                                                        result = "8";
                                                                    }
                                                                    else
                                                                    {
                                                                        if (AType == "TIME")
                                                                        {
                                                                            result = "4";
                                                                        }
                                                                        else
                                                                        {
                                                                            if (AType == "DATE")
                                                                            {
                                                                                result = "8";
                                                                            }
                                                                            else
                                                                            {
                                                                                if (AType == "TOD")
                                                                                {
                                                                                    result = "8";
                                                                                }
                                                                                else
                                                                                {
                                                                                    if (AType == "DT")
                                                                                    {
                                                                                        result = "8";
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        result = "0";
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }

        public static bool IsStandardType(string AType)
        {
            bool result = false;
            result = false;
            if (((AType == "SINT") || (AType == "INT") || (AType == "DINT") || (AType == "LINT") || (AType == "USINT") ||
                 (AType == "UINT") || (AType == "UDINT") || (AType == "ULINT") || (AType == "REAL") ||
                 (AType == "LREAL") || (AType == "BOOL") || (AType == "BYTE") || (AType == "WORD") || (AType == "DWORD") ||
                 (AType == "LWORD") || (AType == "STRING")))
            {
                result = true;
            }
            return result;
        }

        public static string POUTypeToString(PouType AType)
        {
            string result = null;
            result = "";
            if (AType == PouType.Program)
            {
                result = "PROGRAM";
            }
            else if (AType == PouType.FunctionBlock)
            {
                result = "FUNCTION_BLOCK";
            }
            else if (AType == PouType.Function)
            {
                result = "FUNCTION";
            }
            else
            {
                result = "";
            }
            return result;
        }

        public static string VariableClassToString(VariableClass aClass)
        {
            string result = null;
            result = aClass.ToString();
            return result;
            /*if ((aClass == VariableClass.None))
            {
                result = "None";
            }
            else
            {
                if ((aClass == VariableClass.Input))
                {
                    result = "Input";
                }
                else
                {
                    if ((aClass == VariableClass.Output))
                    {
                        result = "Output";
                    }
                    else
                    {
                        if ((aClass == VariableClass.Local))
                        {
                            result = "Local";
                        }
                        else
                        {
                            if ((aClass == VariableClass.Extern))
                            {
                                result = "External";
                            }
                            else
                            {
                                if ((aClass == VariableClass.InOut))
                                {
                                    result = "InOut";
                                }
                            }
                        }
                    }
                }
            }
            return result;*/
        }

        public static VariableClass StringToVariableClass(string S)
        {
            VariableClass result;
            if (S == null)
                return  VariableClass.None;
            S = S.ToUpper();
            if (S == "INPUT")
            {
                result = VariableClass.Input;
            }
            else
            {
                if (S == "OUTPUT")
                {
                    result = VariableClass.Output;
                }
                else
                {
                    if (S == "LOCAL")
                    {
                        result = VariableClass.Local;
                    }
                    else
                    {
                        if (S == "EXTERNAL")
                        {
                            result = VariableClass.Extern;
                        }
                        else
                        {
                            if (S == "INOUT")
                            {
                                result = VariableClass.InOut;
                            }
                            else
                            {
                                result = VariableClass.None;
                            }
                        }
                    }
                }
            }
            return result;
        }

        public static PouType StringToPOUType(string S)
        {
            PouType result = PouType.None;
            S = S.ToUpper();
            if ((S == "PROGRAM"))
            {
                result = PouType.Program;
            }
            else
            {
                if ((S == "FUNCTION_BLOCK"))
                {
                    result = PouType.FunctionBlock;
                }
                else
                {
                    if ((S == "FUNCTION"))
                    {
                        result = PouType.Function;
                    }
                    else
                    {
                        result = PouType.None;
                    }
                }
            }
            return result;
        }

        public static string UserRightToString(TUserRight aUserRight)
        {
            string result = null;
            if (aUserRight == TUserRight.EditName)
            {
                result = "EditName";
            }
            else if (aUserRight == TUserRight.EditType)
            {
                result = "EditType";
            }
            else if (aUserRight == TUserRight.EditInitialValue)
            {
                result = "EditInitialValue";
            }
            else if (aUserRight == TUserRight.EditAccessAlias)
            {
                result = "EditAccessAlias";
            }
            else if (aUserRight == TUserRight.EditAccessType)
            {
                result = "EditAccessType";
            }
            else
            {
                result = "";
            }
            return result;
        }

        public static TUserRight StringToUserRight(string S)
        {
            TUserRight result = TUserRight.None;
            S = S.ToUpper();
            if ((S == "EDITNAME"))
            {
                result = TUserRight.EditName;
            }
            else
            {
                if ((S == "EDITTYPE"))
                {
                    result = TUserRight.EditType;
                }
                else
                {
                    if ((S == "EDITINITIALVALUE"))
                    {
                        result = TUserRight.EditInitialValue;
                    }
                    else
                    {
                        if ((S == "EDITACCESSALIAS"))
                        {
                            result = TUserRight.EditAccessAlias;
                        }
                        else
                        {
                            if ((S == "EDITACCESSTYPE"))
                            {
                                result = TUserRight.EditAccessType;
                            }
                        }
                    }
                }
            }
            return result;
        }

        public static string BooleanToString(bool aBool)
        {
            string result = null;
            if (aBool)
            {
                result = "True";
            }
            else
            {
                result = "False";
            }
            return result;
        }

        public static bool StringToBoolean(string S)
        {
            bool result = false;
            S = S.ToUpper();
            if (S == "TRUE")
            {
                result = true;
            }
            else
            {
                result = false;
            }
            return result;
        }

        public static string AccessTypeToString(TAccessType aAccessType)
        {
            string result = null;
            if (aAccessType == TAccessType.ReadOnly)
            {
                result = "READ_ONLY";
            }
            else if (aAccessType == TAccessType.ReadWrite)
            {
                result = "READ_WRITE";
            }
            else
            {
                result = "";
            }
            return result;
        }

        public static TAccessType StringToAccessType(string S)
        {
            TAccessType result = TAccessType.None;
            S = S.ToUpper();
            if (S == "READ_ONLY")
            {
                result = TAccessType.ReadOnly;
            }
            else
            {
                if (S == "READ_WRITE")
                {
                    result = TAccessType.ReadWrite;
                }
                else
                {
                    result = TAccessType.None;
                }
            }
            return result;
        }

        public static string IECTypeToName(int AType)
        {
            string result = null;
            if ((AType == VT_NONE))
            {
                result = "";
            }
            else
            {
                result = IECElementaryDataTypes[AType - 1];
            }
            return result;
        }

        public static int IECNameToType(string AName)
        {
            int result = 0;
            int I = 0;
            for (I = 0; I <= IEC_TYPE_COUNT - 1; I ++)
            {
                if ((IECElementaryDataTypes[I] == AName))
                {
                    result = I + 1;
                    return result;
                }
            }
            result = VT_NONE;
            return result;
        }

        public static bool IsANY_INT(string AType)
        {
            bool result = false;
            result = (AType == "LINT") || (AType == "DINT") || (AType == "INT") || (AType == "SINT") ||
                     (AType == "ULINT") || (AType == "UDINT") || (AType == "UINT") || (AType == "USINT");
            return result;
        }

        public static bool IsANY_BIT(string AType)
        {
            bool result = false;
            result = (AType == "LWORD") || (AType == "DWORD") || (AType == "WORD") || (AType == "BYTE") ||
                     (AType == "BOOL");
            return result;
        }

        public static bool IsTypeCompatible(string AGenericType, string AType)
        {
            bool result = false;
            result = (AGenericType == "ANY") || (AGenericType == AType) ||
                     ((AGenericType == "ANY_BIT") && IsANY_BIT(AType)) ||
                     ((AGenericType == "ANY_INT") && IsANY_INT(AType)) ||
                     ((AGenericType == "ANY_REAL") && ((AType == "LREAL") || (AType == "REAL"))) ||
                     ((AGenericType == "ANY_DATE") && ((AType == "DT") || (AType == "DATE") || (AType == "TOD"))) ||
                     ((AGenericType == "DT") && ((AType == "DATE") || (AType == "TOD"))) ||
                     ((AGenericType == "ANY_NUM") && (IsANY_INT(AType) || IsTypeCompatible("ANY_REAL", AType)));
            return result;
        }

        public static bool IsGenericType(string AType)
        {
            bool result = false;
            int I = 0;
            result = false;
            for (I = 0; I <= IEC_GENERIC_TYPE_COUNT - 1; I ++)
            {
                if ((AType == IECGenericDataTypes[I]))
                {
                    result = true;
                    break;
                }
            }
            return result;
        }

        public static string VariableKindToString(TVariableKind AVariableKind)
        {
            string result = null;
            result = "";
            if (AVariableKind == TVariableKind.Simple)
            {
                result = "SIMPLE";
            }
            else if (AVariableKind == TVariableKind.Array)
            {
                result = "ARRAY";
            }
            else if (AVariableKind == TVariableKind.Structure)
            {
                result = "STRUCTURE";
            }
            else if (AVariableKind == TVariableKind.FunctionBlock)
            {
                result = "FUNCTION_BLOCK";
            }
            return result;
        }

        public static TVariableKind StringToVariableKind(string S)
        {
            TVariableKind result = TVariableKind.Simple;
            S = S.ToUpper();
            if (S == "SIMPLE")
            {
                result = TVariableKind.Simple;
            }
            else
            {
                if (S == "ARRAY")
                {
                    result = TVariableKind.Array;
                }
                else
                {
                    if (S == "STRUCTURE")
                    {
                        result = TVariableKind.Structure;
                    }
                    else
                    {
                        if (S == "FUNCTION_BLOCK")
                        {
                            result = TVariableKind.FunctionBlock;
                        }
                    }
                }
            }
            return result;
        }
    }
}