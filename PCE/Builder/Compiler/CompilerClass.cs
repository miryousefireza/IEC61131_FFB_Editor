using System;
using System.Collections;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main.Dialog;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.Builder.Compiler
{
    [Serializable]
    public class CompilerClass
    {
        public const int MaxStackElements = 255;

        public CompilerClass(VariableManager pVariableManager)
        {
            // defaults
            variableManager = pVariableManager;
            ParseString = "";
            SpaceIsAllowed = true;
            stack = new Stack();
            PreorderToken = new TToken();
            CaseSensitive = false;
        }

        public int Position
        {
            get { return FPosition; }
            set { SetPosition(value); }
        }

        public TToken Token
        {
            get { return FToken; }
            set { FToken = value; }
        }

        public TErrorCode ErrorCode
        {
            get { return FErrorCode; }
            set { SetErrorCode(value); }
        }

        public string ErrorMessage
        {
            get { return GetErrorMessage(ErrorCode); }
        }

        public int ErrorRow
        {
            get { return FErrorRow; }
            set { FErrorRow = value; }
        }

        public int ErrorColumn
        {
            get { return FErrorColumn; }
            set { FErrorColumn = value; }
        }

        public object OnGetVar
        {
            get { return FOnGetVar; }
            set { FOnGetVar = value; }
        }

        public object OnParseError
        {
            get { return FOnParseError; }
            set { FOnParseError = value; }
        }

        public string ParseString
        {
            get { return FInput; }
            set
            {
                FInput = value;
                Position = 0; //ke 1;
                FRow = 1;
                FColumn = 1;
                FErrorCode = TErrorCode.NO_ERROR;
            }
        }

        public TgetVariableTypeEvent OnGetVariableType
        {
            get { return FgetVariableType; }
            set { FgetVariableType = value; }
        }

        public TgetFunctionTypeEvent OngetFunctionType
        {
            get { return FgetFunctionType; }
            set { FgetFunctionType = value; }
        }

        public TgetFunctionInputCountEvent OngetFunctionInputCount
        {
            get { return FgetFunctionInputCount; }
            set { FgetFunctionInputCount = value; }
        }

        public TgetFunctionInputNameEvent OngetFunctionInputName
        {
            get { return FgetFunctionInputName; }
            set { FgetFunctionInputName = value; }
        }

        public TgetFunctionInputTypeEvent OngetFunctionInputType
        {
            get { return FgetFunctionInputType; }
            set { FgetFunctionInputType = value; }
        }

        public BlockDepository BlockDepository
        {
            get
            {
                if (variableManager == null)
                    return null;
                return BlockDepository.Instance;
            }
        }

        #region Fields

        private readonly bool CaseSensitive = false;
        private readonly TToken PreorderToken = null;
        private readonly Stack stack = null;
        private int FColumn = 0;
        private TErrorCode FErrorCode;
        private int FErrorColumn = 0;
        private int FErrorRow = 0;
        private TgetFunctionInputCountEvent FgetFunctionInputCount = null;
        private TgetFunctionInputNameEvent FgetFunctionInputName = null;
        private TgetFunctionInputTypeEvent FgetFunctionInputType = null;
        private TgetFunctionTypeEvent FgetFunctionType = null;
        private TgetVariableTypeEvent FgetVariableType = null;
        private string FInput = null;
        private object FOnGetVar = null;
        private object FOnParseError = null;
        private int FPosition = 0; //ke 1;
        private int FRow = 0;
        private TToken FToken = null;

        // Protected declarations
        public bool ParseError = false;
        public double ParseValue = 0;
        private bool SpaceIsAllowed = false;
        private VariableManager variableManager;

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        #endregion

        public void Push()
        {
            TStackElement stackElement = new TStackElement();

            stackElement.Position = Position;
            stackElement.Row = FRow;
            stackElement.Column = FColumn;
            stack.Push(stackElement);
        }

        public void Pop()
        {
            TStackElement stackElement;
            // Unsupported property or method: 'AtLeast'
            if (stack.Count >= 1)
            {
                stackElement = (TStackElement) stack.Pop();
                Position = stackElement.Position;
                FRow = stackElement.Row;
                FColumn = stackElement.Column;
                if ((FErrorRow == 0))
                {
                    FErrorRow = FRow;
                    FErrorColumn = FColumn;
                }
                // Unsupported property or method: 'dispose'
                //ke
            }
            else
            {
                throw new Exception("Unable to Pop() from empty stack");
            }
        }

        public void DeleteTop()
        {
            if (stack.Count >= 1)
            {
                stack.Pop();
            }
            else
            {
                throw new Exception("Unable to delete from empty stack");
            }
        }

        //Constructor  Create( AOwner)		

        private void IncPosition()
        {
            IncPosition(1);
        }

        private void IncPosition(int Value)
        {
            if (FInput[Position] == '\r') //13 
            {
                FRow ++;
                FColumn = 1;
            }
            else
            {
                if (FInput[Position] != '\n') //10
                {
                    FColumn += Value;
                }
            }
            Position = Position + Value;
        }

        private void SetPosition(int Value)
        {
            FPosition = Value;
        }

        private void SetErrorCode(TErrorCode Value)
        {
            if ((FErrorCode == TErrorCode.NO_ERROR) || (FRow > FErrorRow) ||
                (FRow == FErrorRow) && (FColumn > FErrorColumn))
            {
                FErrorCode = Value;
                FErrorRow = 0;
                FErrorColumn = 0;
            }
        }

        private void SetErrorPosition()
        {
            if (FErrorRow == 0)
            {
                FErrorRow = FRow;
                FErrorColumn = FColumn;
            }
        }

        public string GetErrorMessage(TErrorCode pErrorCode)
        {
            switch (pErrorCode)
            {
                case TErrorCode.NO_ERROR:
                    return "No error encountered";
                case TErrorCode.ERROR_EXPRESSION_EXPECTED:
                    return "Expression expected";
                case TErrorCode.ERROR_BIT_EXPRESSION_EXPECTED:
                    return "Bit expression expected";
                case TErrorCode.ERROR_TYPE_MISMATCH:
                    return "Type mismatch";
                case TErrorCode.ERROR_NUMERIC_EXPRESSION_EXPECTED:
                    return "Numeric expression expected";
                case TErrorCode.ERROR_NUMERIC_OR_TIME_EXPRESSION_EXPECTED:
                    return "Numeric or Time expression expected";
                case TErrorCode.ERROR_FUNCTION_NOT_DEFINED:
                    return "Function not defined";
                case TErrorCode.ERROR_CLOSE_PARENTHESIS_EXPECTED:
                    return "Close parenthesis expected";
                case TErrorCode.ERROR_TOO_MANY_PARAMETERS:
                    return "Too many parameters";
                case TErrorCode.ERROR_NOT_ENOUGH_PARAMETERS:
                    return "Not enough parameters";
                case TErrorCode.ERROR_INPUT_PARAMETER_NAME_DOES_NOT_MATCH:
                    return "Input parameter name does not match";
                case TErrorCode.ERROR_INPUT_PARAMETER_TYPE_DOES_NOT_MATCH:
                    return "Input parameter type does not match";
                case TErrorCode.ERROR_COMMA_WAS_NOT_EXPECTED:
                    return "Comma was not expected";
                case TErrorCode.ERROR_CLOSED_BRACE_EXPECTED:
                    return "Closed brace expected";
                case TErrorCode.ERROR_FIELD_NAME_EXPECTED:
                    return "Field name expected";
                case TErrorCode.ERROR_YEAR_OUT_OF_RANGE:
                    return "Year value out of range";
                case TErrorCode.ERROR_MONTH_OUT_OF_RANGE:
                    return "Month must be between 1 and 12";
                case TErrorCode.ERROR_DAY_OUT_OF_RANGE:
                    return "Day must be between 1 and 31";
                case TErrorCode.ERROR_HOUR_OUT_OF_RANGE:
                    return "Hour must be between 0 and 24";
                case TErrorCode.ERROR_MINUTE_OUT_OF_RANGE:
                    return "Minute must be between 1 and 59";
                case TErrorCode.ERROR_SECOND_OUT_OF_RANGE:
                    return "Second must be between 1 and 59";
                case TErrorCode.LastError:
                    return "End of statement expected";
                default:
                    return "Unknown error (" + ((int) ErrorCode) + ")";
            }
        }

        private void ResetErrorCode()
        {
            FErrorCode = TErrorCode.NO_ERROR;
        }

        //GetVariableType(AVariableName: string): string;
        private string GetVariableType(string AVariableName)
        {
            VariableBase var = VariableManager.FindVariable(AVariableName);
            if (var == null)
                return "";
            return var.TypeName;
//			string TmpString = null;
//			if (FgetVariableType == null)
//			{
//				throw new Exception("OnGetVariableType has not been assigned");
//			}
//			FgetVariableType((Object)this, AVariableName,ref TmpString);
//			return TmpString;
        }


        private string getFunctionType(string AFunctionName)
        {
            return BlockDepository.FunctionDepository.GetOutputType(AFunctionName);
        }


        private int getFunctionInputCount(string AFunctionName)
        {
            //int result = 0;
            //int TmpCount = 0;
            //if (FgetFunctionInputCount==null) 
            //    throw new Exception("OnGetFunctionInputCount has not been assigned");
            //    FgetFunctionInputCount(this, AFunctionName,ref TmpCount);
            //result = TmpCount;
            //return result;
            return BlockDepository.FunctionDepository.GetFunctionInputCount(AFunctionName);
        }

        private string getFunctionInputName(string AFunctionName, int AInputNo)
        {
            //string result = null;
            //string TmpString = null;
            //if (FgetFunctionInputName == null)
            //{
            //    throw new Exception("OngetFunctionInputName has not been assigned");
            //}
            //FgetFunctionInputName(this, AFunctionName, AInputNo,ref TmpString);
            //result = TmpString;            
            //return result;
            return BlockDepository.FunctionDepository.GetInputName(AFunctionName, AInputNo);
        }

        private string getFunctionInputType(string AFunctionName, int AInputNo)
        {
            //string result;
            //string TmpString = null;
            //if (FgetFunctionInputType == null)
            //{
            //    throw new Exception("OngetFunctionInputType has not been assigned");
            //}
            //FgetFunctionInputType(this, AFunctionName, AInputNo,ref TmpString);
            //result = TmpString;
            //return result;
            return BlockDepository.FunctionDepository.GetInputType(AFunctionName, AInputNo);
        }

        private bool CheckFunction(ref TToken AToken)
        {
            bool result;
            try
            {
                AToken.StorageType = getFunctionType(AToken.Text);
                if (AToken.StorageType == null)
                {
                    ErrorCode = TErrorCode.ERROR_FUNCTION_NOT_DEFINED;
                    result = false;
                }
                else if (AToken.Elements.Count > getFunctionInputCount(AToken.Text))
                {
                    ErrorCode = TErrorCode.ERROR_TOO_MANY_PARAMETERS;
                    result = false;
                }
                else if (AToken.Elements.Count < getFunctionInputCount(AToken.Text))
                {
                    ErrorCode = TErrorCode.ERROR_NOT_ENOUGH_PARAMETERS;
                    result = false;
                }
                else
                {
                    result = true;
                    for (int i = 0; i <= AToken.Elements.Count - 1; i++)
                    {
                        if ((AToken.getElement(i).Elements.Count > 1) &&
                            (AToken.getElement(i).getElement(1).Text != getFunctionInputName(AToken.Text, i)))
                        {
                            ErrorCode = TErrorCode.ERROR_INPUT_PARAMETER_NAME_DOES_NOT_MATCH;
                            result = false;
                            break;
                        }
                        ;
                        if (!TypeManager.Instance.IsSubType(AToken.getElement(i).getElement(0).StorageType,
                                                            getFunctionInputType(AToken.Text, i)))
                        {
                            ErrorCode = TErrorCode.ERROR_INPUT_PARAMETER_TYPE_DOES_NOT_MATCH;
                            result = false;
                            break;
                        }
                        ;
                    }
                    ;
                }
                ;
            }
            catch (Exception e)
            {
                DialogManager.ShowError(e.Message);
                result = false;
            }
            return result;
        }

        public bool Test(string AString, TKind AKind)
        {
            bool result;
            result = false;
            SpaceIsAllowed = !((AKind == TKind._constant) || (AKind == TKind._identifier));
            ParseString = AString ?? "";
            if (Is_(AKind, ref FToken))
            {
                if (WholeStringUsed())
                {
                    result = true;
                    CompactToken(ref FToken);
                }
                else
                {
                    FErrorCode = TErrorCode.LastError;
                    FToken = null;
                }
            }
            return result;
        }

        public string InOrder(string AString)
        {
            return AString; //TODO: 
//            if (Test(AString, DXS.Compiler.TKind._expression))
//            {
//                return ConvertToInorder(FToken);
//            }
//            else
//            {
//                return "";
//            }
        }

        public string ConvertToInorder(TToken AToken)
        {
            return ""; //TODO: 
//            int i = 0;
//            double TimeValue = 0;
//            TToken CurrentToken = null;
//            if (AToken.Kind == TKind._expression || AToken.Kind == TKind._xor_expression || AToken.Kind == TKind._and_expression || AToken.Kind == TKind._power_expression)
//            {
//                for (i = 0; i <= AToken.Elements.Count - 2; i++)
//                {
//                    PreorderToken.addElement(AToken);
//                    ConvertToPreorder(AToken.getElement(i));
//                }
//                ConvertToPreorder(AToken.getElement(AToken.Elements.Count - 1));
//            }
//            else if (AToken.Kind == TKind._comparison)
//            {
//                PreorderToken.addElement(AToken.getElement(1));
//                ConvertToPreorder(AToken.getElement(0));
//                ConvertToPreorder(AToken.getElement(2));
//            }
//            else if (AToken.Kind == TKind._add_expression || AToken.Kind == TKind._term)
//            {
//                for (i = 0; i <= AToken.Elements.Count / 2 - 1; i++)
//                {
//                    ConvertToPreorder(AToken.getElement(i * 2 + 1));
//                    ConvertToPreorder(AToken.getElement(i * 2));
//                }
//                ConvertToPreorder(AToken.getElement(AToken.Elements.Count - 1));
//            }
//            else if (AToken.Kind == TKind._unary_expression)
//            {
//                ConvertToPreorder(AToken.getElement(0));
//                ConvertToPreorder(AToken.getElement(1));
//            }
//            else if (AToken.Kind == TKind._function_name || AToken.Kind == TKind._standard_function_name || AToken.Kind == TKind._derived_function_name)
//            {
//                PreorderToken.addElement(AToken);
//                for (i = 0; i <= AToken.Elements.Count - 1; i++)
//                {
//                    ConvertToPreorder(AToken.getElement(i));
//                }
//            }
//            else if (AToken.Kind == TKind._duration)
//            {
//                PreorderToken.addElement(AToken);
//                TimeValue = 0;
//                CurrentToken = AToken;
//                while (CurrentToken.Elements.Count > 0)
//                {
//                    if (CurrentToken.getElement(0).Kind == TKind._days)
//                    {
//                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text) * 24 * 60 * 60 * 1000;
//                    }
//                    else if (CurrentToken.getElement(0).Kind == TKind._hours)
//                    {
//                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text) * 60 * 60 * 1000;
//                    }
//                    else if (CurrentToken.getElement(0).Kind == TKind._minutes)
//                    {
//                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text) * 60 * 1000;
//                    }
//                    else if (CurrentToken.getElement(0).Kind == TKind._seconds)
//                    {
//                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text) * 1000;
//                    }
//                    else if (CurrentToken.getElement(0).Kind == TKind._milliseconds)
//                    {
//                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text);
//                    }
//                    CurrentToken = CurrentToken.getElement(0);
//                }
//                AToken.Text = (Convert.ToInt64(TimeValue)).ToString();
//            }
//            else
//            {
//                PreorderToken.addElement(AToken);
//            }
        }

        private void ConvertToPreorder(TToken AToken)
        {
            int i;
            TToken CurrentToken;
            if (AToken.Kind == TKind._expression || AToken.Kind == TKind._xor_expression ||
                AToken.Kind == TKind._and_expression || AToken.Kind == TKind._power_expression)
            {
                for (i = 0; i <= AToken.Elements.Count - 2; i++)
                {
                    PreorderToken.addElement(AToken);
                    ConvertToPreorder(AToken.getElement(i));
                }
                ConvertToPreorder(AToken.getElement(AToken.Elements.Count - 1));
            }
            else if (AToken.Kind == TKind._comparison)
            {
                PreorderToken.addElement(AToken.getElement(1));
                ConvertToPreorder(AToken.getElement(0));
                ConvertToPreorder(AToken.getElement(2));
            }
            else if (AToken.Kind == TKind._add_expression || AToken.Kind == TKind._term)
            {
                for (i = 0; i <= AToken.Elements.Count/2 - 1; i++)
                {
                    ConvertToPreorder(AToken.getElement(i*2 + 1));
                    ConvertToPreorder(AToken.getElement(i*2));
                }
                ConvertToPreorder(AToken.getElement(AToken.Elements.Count - 1));
            }
            else if (AToken.Kind == TKind._unary_expression)
            {
                ConvertToPreorder(AToken.getElement(0));
                ConvertToPreorder(AToken.getElement(1));
            }
            else if (AToken.Kind == TKind._function_name || AToken.Kind == TKind._standard_function_name ||
                     AToken.Kind == TKind._derived_function_name)
            {
                PreorderToken.addElement(AToken);
                for (i = 0; i <= AToken.Elements.Count - 1; i++)
                {
                    ConvertToPreorder(AToken.getElement(i));
                }
            }
            else if (AToken.Kind == TKind._duration)
            {
                PreorderToken.addElement(AToken);
                double TimeValue = 0;
                CurrentToken = AToken;
                while (CurrentToken.Elements.Count > 0)
                {
                    if (CurrentToken.getElement(0).Kind == TKind._days)
                    {
                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text)*24*60*60*1000;
                    }
                    else if (CurrentToken.getElement(0).Kind == TKind._hours)
                    {
                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text)*60*60*1000;
                    }
                    else if (CurrentToken.getElement(0).Kind == TKind._minutes)
                    {
                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text)*60*1000;
                    }
                    else if (CurrentToken.getElement(0).Kind == TKind._seconds)
                    {
                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text)*1000;
                    }
                    else if (CurrentToken.getElement(0).Kind == TKind._milliseconds)
                    {
                        TimeValue = TimeValue + Convert.ToSingle(CurrentToken.getElement(0).Text);
                    }
                    CurrentToken = CurrentToken.getElement(0);
                }
                AToken.Text = (Convert.ToInt64(TimeValue)).ToString();
            }
            else
            {
                PreorderToken.addElement(AToken);
            }
        }

        public TToken PreOrder(string AString)
        {
            TToken result;
            if (Test(AString, TKind._expression))
            {
                PreorderToken.Elements.Clear();
                ConvertToPreorder(FToken);
                result = PreorderToken;
            }
            else
            {
                result = null;
            }
            return result;
        }

        public bool WholeStringUsed()
        {
            bool result;
            result = Position >= FInput.Length;
            return result;
        }

        private void CompactToken(ref TToken AToken)
        {
            int i;
            TToken TmpToken;
            for (i = 0; i <= AToken.Elements.Count - 1; i ++)
            {
                TmpToken = AToken.getElement(i);
                CompactToken(ref TmpToken);
            }
            if ((AToken.Elements.Count == 1) && ((AToken.Text == null)) || (AToken.Text == ""))
            {
                TmpToken = AToken.getElement(0);
                AToken.clearElements();
                for (i = 0; i <= TmpToken.Elements.Count - 1; i ++)
                {
                    AToken.addElement(TmpToken.getElement(i));
                }
                AToken.Kind = TmpToken.Kind;
                AToken.Text = TmpToken.Text;
                AToken.StorageType = TmpToken.StorageType;
                TmpToken.clearElements();
            }
        }

        private bool Is_(TKind AKind, ref TToken AToken)
        {
            try
            {
                bool result;
                TToken TmpToken = null;
                result = false;
                Push();
                if (SpaceIsAllowed)
                {
                    while ((Position < FInput.Length) &&
                           ((FInput[Position] == ' ') || (FInput[Position] == '\r') || (FInput[Position] == '\n')))
                    {
                        IncPosition();
                    }
                }
                if (Position < FInput.Length)
                {
                    int SavedPosition;
                    switch (AKind)
                    {
                        case TKind._letter:
                            if ((FInput[Position] >= 'A') && (FInput[Position] <= 'Z') ||
                                (FInput[Position] >= 'a') && (FInput[Position] <= 'z'))
                            {
                                IncPosition();
                                result = true;
                            }
                            break;
                        case TKind._digit:
                            if ((FInput[Position] >= '0') && (FInput[Position] <= '9'))
                            {
                                IncPosition();
                                result = true;
                            }
                            break;
                        case TKind._octal_digit:
                            if ((FInput[Position] >= '0') && (FInput[Position] <= '7'))
                            {
                                IncPosition();
                                result = true;
                            }
                            break;
                        case TKind._hex_digit:
                            if ((FInput[Position] >= 'A') && (FInput[Position] <= 'F') ||
                                (FInput[Position] >= 'a') && (FInput[Position] <= 'f'))
                            {
                                IncPosition();
                                result = true;
                            }
                            else
                            {
                                result = Is_(TKind._digit);
                            }
                            break;
                        case TKind._identifier:
                            SavedPosition = Position;
                            SpaceIsAllowed = false;
                            if (Is_(TKind._letter) || Is_("_") && (Is_(TKind._letter) || Is_(TKind._digit)))
                            {
                                result = true;
                                while (true)
                                {
                                    if (Is_("_"))
                                    {
                                        if (!(Is_(TKind._letter) || Is_(TKind._digit)))
                                        {
                                            result = false;
                                            break;
                                        }
                                        else
                                        {
                                        }
                                    }
                                    else
                                    {
                                        if (!(Is_(TKind._letter) || Is_(TKind._digit)))
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            SpaceIsAllowed = true;
                            if (result)
                            {
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text =
                                    FInput.Substring(SavedPosition,
                                                     Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            }
                            break;
                        case TKind._constant:
                            SpaceIsAllowed = false;
                            result = Is_(TKind._numeric_literal, ref AToken) || Is_(TKind._character_string, ref AToken) ||
                                     Is_(TKind._time_literal, ref AToken) || Is_(TKind._boolean_constant, ref AToken);
                            SpaceIsAllowed = true;
                            break;
                        case TKind._numeric_literal:
                            result = Is_(TKind._real_literal, ref AToken) || Is_(TKind._integer_literal, ref AToken);
                            break;
                        case TKind._integer_literal:
                            if (Is_(TKind._binary_integer, ref AToken) || Is_(TKind._octal_integer, ref AToken) ||
                                Is_(TKind._hex_integer, ref AToken) || Is_(TKind._signed_integer, ref AToken))
                            {
                                result = true;
                                AToken.StorageType = "ANY_INT";
                            }
                            break;
                        case TKind._signed_integer:
                            string TmpString;
                            if (Is_("+"))
                            {
                                TmpString = "+";
                            }
                            else
                            {
                                if (Is_("-"))
                                {
                                    TmpString = "-";
                                }
                                else
                                {
                                    TmpString = "";
                                }
                            }
                            if (Is_(TKind._integer, ref AToken))
                            {
                                result = true;
                                if ((TmpString != ""))
                                {
                                    AToken.Kind = AKind;
                                }
                                AToken.Text = TmpString + AToken.Text;
                            }
                            break;
                        case TKind._integer:
                            SavedPosition = Position;
                            if (Is_(TKind._digit))
                            {
                                result = true;
                                while (true)
                                {
                                    if (Is_("_"))
                                    {
                                        if (!Is_(TKind._digit))
                                        {
                                            result = false;
                                            break;
                                        }
                                        else
                                        {
                                        }
                                    }
                                    else
                                    {
                                        if (!Is_(TKind._digit))
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            if (result)
                            {
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text =
                                    FInput.Substring(SavedPosition,
                                                     Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            }
                            break;
                        case TKind._binary_integer:
                            SavedPosition = Position + 2;
                            if (Is_("2#") && Is_(TKind._bit))
                            {
                                result = true;
                                while (true)
                                {
                                    if (Is_("_"))
                                    {
                                        if (!Is_(TKind._bit))
                                        {
                                            result = false;
                                            break;
                                        }
                                        else
                                        {
                                        }
                                    }
                                    else
                                    {
                                        if (!Is_(TKind._bit))
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            if (result)
                            {
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text =
                                    FInput.Substring(SavedPosition,
                                                     Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            }
                            break;
                        case TKind._bit:
                            result = Is_("1") || Is_("0");
                            break;
                        case TKind._octal_integer:
                            SavedPosition = Position + 2;
                            if (Is_("8#") && Is_(TKind._octal_digit))
                            {
                                result = true;
                                while (true)
                                {
                                    if (Is_("_"))
                                    {
                                        if (!Is_(TKind._octal_digit))
                                        {
                                            result = false;
                                            break;
                                        }
                                        else
                                        {
                                        }
                                    }
                                    else
                                    {
                                        if (!Is_(TKind._octal_digit))
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            if (result)
                            {
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text =
                                    FInput.Substring(SavedPosition,
                                                     Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            }
                            break;
                        case TKind._hex_integer:
                            SavedPosition = Position + 2;
                            if (Is_("16#") && Is_(TKind._hex_digit))
                            {
                                result = true;
                                while (true)
                                {
                                    if (Is_("_"))
                                    {
                                        if (!Is_(TKind._hex_digit))
                                        {
                                            result = false;
                                            break;
                                        }
                                        else
                                        {
                                        }
                                    }
                                    else
                                    {
                                        if (!Is_(TKind._hex_digit))
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            if (result)
                            {
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text =
                                    FInput.Substring(SavedPosition,
                                                     Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            }
                            break;
                        case TKind._real_literal:
                            if (Is_(TKind._signed_integer, ref AToken))
                            {
                                TmpString = AToken.Text;
                                // Unsupported property or method: 'Free'
                                AToken = null;
                                if (Is_("."))
                                {
                                    if (Is_(TKind._integer, ref AToken))
                                    {
                                        TmpString = TmpString + "." + AToken.Text;
                                        // Unsupported property or method: 'Free'
                                        AToken = null;
                                        result = true;
                                        if (!Is_(TKind._exponent))
                                        {
                                            AToken = new TToken();
                                        }
                                        AToken.Kind = AKind;
                                        AToken.StorageType = "ANY_REAL";
                                        AToken.Text = TmpString + AToken.Text;
                                    }
                                }
                            }
                            break;
                        case TKind._exponent:
                            if ((Is_("E") || Is_("E")))
                            {
                                if (Is_(TKind._signed_integer, ref AToken))
                                {
                                    result = true;
                                    AToken.Kind = AKind;
                                    AToken.Text = "E" + AToken.Text;
                                }
                            }
                            break;
                        case TKind._character_string:
                            if (Is_("'"))
                            {
                                SavedPosition = Position;
                                while (Is_(TKind._character_representation))
                                {
                                }
                                if (Is_("'"))
                                {
                                    result = true;
                                    AToken = new TToken();
                                    AToken.Kind = AKind;
                                    AToken.StorageType = "STRING";

                                    AToken.Text =
                                        FInput.Substring(SavedPosition,
                                                         Math.Min(FInput.Length - SavedPosition,
                                                                  Position - SavedPosition - 1));
                                }
                            }
                            break;
                        case TKind._character_representation:
                            if (Is_("$"))
                            {
                                if (Is_("$") || Is_("'") || Is_("L") || Is_("N") || Is_("P") || Is_("R") || Is_("T") ||
                                    Is_("l") || Is_("n") || Is_("p") || Is_("r") || Is_("t") ||
                                    Is_(TKind._hex_digit) && Is_(TKind._hex_digit))
                                {
                                    result = true;
                                }
                                else
                                {
                                }
                            }
                            else
                            {
                                if ((FInput[Position] >= ' ') && (FInput[Position] != '$') && (FInput[Position] != '\''))
                                {
                                    // <any printable character except "$" AND "'">
                                    IncPosition();
                                    result = true;
                                }
                            }
                            break;
                        case TKind._time_literal:
                            result = Is_(TKind._duration, ref AToken) || Is_(TKind._time_of_day, ref AToken) ||
                                     Is_(TKind._date, ref AToken) || Is_(TKind._date_and_time, ref AToken);
                            break;
                        case TKind._duration:
                            if ((Is_("T") || Is_("t") || Is_("TIME") || Is_("time")) && Is_("#"))
                            {
                                if (Is_("-"))
                                {
                                }
                                if (Is_(TKind._interval, ref AToken))
                                {
                                    result = true;
                                    AToken.Kind = AKind;
                                    AToken.Text = "T#";
                                    AToken.StorageType = "TIME";
                                }
                            }
                            break;
                        case TKind._interval:
                            if (Is_(TKind._milliseconds, ref TmpToken) || Is_(TKind._seconds, ref TmpToken) ||
                                Is_(TKind._minutes, ref TmpToken) || Is_(TKind._hours, ref TmpToken) ||
                                Is_(TKind._days, ref TmpToken))
                            {
                                result = true;
                                AToken = new TToken();
                                AToken.addElement(TmpToken);
                            }
                            break;
                        case TKind._days:
                            Push();
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if (Is_("d") || Is_("D"))
                                {
                                    Is_("_");
                                    result = true;
                                    AToken.Kind = AKind;
                                    DeleteTop();
                                    if (Is_(TKind._hours, ref TmpToken))
                                    {
                                        AToken.addElement(TmpToken);
                                    }
                                }
                                else
                                {
                                    Pop();
                                    if (Is_(TKind._fixed_point, ref AToken))
                                    {
                                        if (Is_("d") || Is_("D"))
                                        {
                                            AToken.Kind = AKind;
                                            result = true;
                                        }
                                        else
                                        {
                                            // Unsupported property or method: 'Free'
                                            AToken = null;
                                        }
                                    }
                                }
                            }
                            break;
                        case TKind._fixed_point:
                            if (Is_(TKind._integer, ref AToken))
                            {
                                TmpString = AToken.Text;
                                if (Is_("."))
                                {
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                    if (Is_(TKind._integer, ref AToken))
                                    {
                                        AToken.Text = TmpString + "." + AToken.Text;
                                        AToken.Kind = AKind;
                                        result = true;
                                    }
                                }
                                else
                                {
                                    AToken.Text = TmpString;
                                    AToken.Kind = TKind._integer;
                                    result = true;
                                }
                            }
                            break;
                        case TKind._hours:
                            Push();
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if (Is_("h") || Is_("H"))
                                {
                                    Is_("_");
                                    result = true;
                                    DeleteTop();
                                    AToken.Kind = AKind;
                                    if (Is_(TKind._minutes, ref TmpToken))
                                    {
                                        AToken.addElement(TmpToken);
                                    }
                                }
                                else
                                {
                                    Pop();
                                    if (Is_(TKind._fixed_point, ref AToken))
                                    {
                                        if (Is_("h") || Is_("H"))
                                        {
                                            AToken.Kind = AKind;
                                            result = true;
                                        }
                                        else
                                        {
                                            // Unsupported property or method: 'Free'
                                            AToken = null;
                                        }
                                    }
                                }
                            }
                            break;
                        case TKind._minutes:
                            Push();
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if (Is_("m") || Is_("M"))
                                {
                                    Is_("_");
                                    result = true;
                                    DeleteTop();
                                    AToken.Kind = AKind;
                                    if (Is_(TKind._seconds, ref TmpToken))
                                    {
                                        AToken.addElement(TmpToken);
                                    }
                                }
                                else
                                {
                                    Pop();
                                    if (Is_(TKind._fixed_point, ref AToken))
                                    {
                                        if (Is_("m") || Is_("M"))
                                        {
                                            AToken.Kind = AKind;
                                            result = true;
                                        }
                                        else
                                        {
                                            // Unsupported property or method: 'Free'
                                            AToken = null;
                                        }
                                    }
                                }
                            }
                            break;
                        case TKind._seconds:
                            Push();
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if (Is_("s") || Is_("S"))
                                {
                                    Is_("_");
                                    result = true;
                                    DeleteTop();
                                    AToken.Kind = AKind;
                                    if (Is_(TKind._milliseconds, ref TmpToken))
                                    {
                                        AToken.addElement(TmpToken);
                                    }
                                }
                                else
                                {
                                    Pop();
                                    if (Is_(TKind._fixed_point, ref AToken))
                                    {
                                        if (Is_("s") || Is_("S"))
                                        {
                                            AToken.Kind = AKind;
                                            result = true;
                                        }
                                        else
                                        {
                                            // Unsupported property or method: 'Free'
                                            AToken = null;
                                        }
                                    }
                                }
                            }
                            break;
                        case TKind._milliseconds:
                            if (Is_(TKind._fixed_point, ref AToken) && (Is_("ms") || Is_("MS")))
                            {
                                result = true;
                                AToken.Kind = AKind;
                            }
                            break;
                        case TKind._time_of_day:
                            if ((Is_("TIME_OF_DAY") || Is_("time_of_day") || Is_("TOD") || Is_("tod")) && Is_("#") &&
                                Is_(TKind._daytime, ref AToken))
                            {
                                result = true;
                                AToken.Kind = AKind;
                                AToken.StorageType = "TOD";
                            }
                            break;
                        case TKind._daytime:
                            AToken = new TToken();
                            if (Is_(TKind._day_hour, ref TmpToken))
                            {
                                AToken.Text = TmpToken.Text;
                                // Unsupported property or method: 'Free'
                                TmpToken = null;
                                if (Is_(":") && Is_(TKind._day_minute, ref TmpToken))
                                {
                                    AToken.Text = AToken.Text + ':' + TmpToken.Text;
                                    // Unsupported property or method: 'Free'
                                    TmpToken = null;
                                    if (Is_(":") && Is_(TKind._day_second, ref TmpToken))
                                    {
                                        AToken.Text = AToken.Text + ':' + TmpToken.Text;
                                        // Unsupported property or method: 'Free'
                                        result = true;
                                    }
                                    else
                                    {
                                        AToken.Text = AToken.Text + ":0";
                                    }
                                }
                                else
                                {
                                    AToken.Text = AToken.Text + ":0:0";
                                }
                            }
                            if (!result)
                            {
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        case TKind._day_hour:
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if ((Convert.ToInt32(AToken.Text) >= 0) && (Convert.ToInt32(AToken.Text) < 24))
                                {
                                    result = true;
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_HOUR_OUT_OF_RANGE;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            break;
                        case TKind._day_minute:
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if ((Convert.ToInt32(AToken.Text) >= 0) && (Convert.ToInt32(AToken.Text) < 60))
                                {
                                    result = true;
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_MINUTE_OUT_OF_RANGE;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            break;
                        case TKind._day_second:
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if ((Convert.ToInt32(AToken.Text) >= 0) && (Convert.ToInt32(AToken.Text) < 60))
                                {
                                    result = true;
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_SECOND_OUT_OF_RANGE;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            break;
                        case TKind._date:
                            if ((Is_("DATE") || Is_("date") || Is_("D") || Is_("d")) && Is_("#") &&
                                Is_(TKind._date_literal, ref AToken))
                            {
                                result = true;
                                AToken.Kind = AKind;
                                AToken.StorageType = "DATE";
                            }
                            break;
                        case TKind._date_literal:
                            AToken = new TToken();
                            if (Is_(TKind._year, ref TmpToken))
                            {
                                AToken.Text = TmpToken.Text;
                                // Unsupported property or method: 'Free'
                                TmpToken = null;
                                if (Is_("-") && Is_(TKind._month, ref TmpToken))
                                {
                                    AToken.Text = AToken.Text + '/' + TmpToken.Text;
                                    // Unsupported property or method: 'Free'
                                    TmpToken = null;
                                    if (Is_("-") && Is_(TKind._day, ref TmpToken))
                                    {
                                        AToken.Text = AToken.Text + '/' + TmpToken.Text;
                                        // Unsupported property or method: 'Free'
                                        result = true;
                                    }
                                    else
                                    {
                                        AToken.Text = AToken.Text + "/1";
                                    }
                                }
                                else
                                {
                                    AToken.Text = AToken.Text + "/1/1";
                                }
                            }
                            if (!result)
                            {
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        case TKind._year:
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if ((Convert.ToInt32(AToken.Text) >= 0) && (Convert.ToInt32(AToken.Text) < 3000))
                                {
                                    result = true;
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_YEAR_OUT_OF_RANGE;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            break;
                        case TKind._month:
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if ((Convert.ToInt32(AToken.Text) > 0) && (Convert.ToInt32(AToken.Text) <= 12))
                                {
                                    result = true;
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_MONTH_OUT_OF_RANGE;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            break;
                        case TKind._day:
                            if (Is_(TKind._integer, ref AToken))
                            {
                                if ((Convert.ToInt32(AToken.Text) > 0) && (Convert.ToInt32(AToken.Text) <= 31))
                                {
                                    result = true;
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_DAY_OUT_OF_RANGE;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            break;
                        case TKind._date_and_time:
                            if ((Is_("DATE_AND_TIME") || Is_("date_and_time") || Is_("DT") || Is_("dt")) && Is_("#"))
                            {
                                AToken = new TToken();
                                if (Is_(TKind._date_literal, ref TmpToken))
                                {
                                    AToken.Text = TmpToken.Text;
                                    // Unsupported property or method: 'Free'
                                    TmpToken = null;
                                    if (Is_("-") && Is_(TKind._daytime, ref TmpToken))
                                    {
                                        AToken.Text = AToken.Text + ',' + TmpToken.Text;
                                        // Unsupported property or method: 'Free'
                                        result = true;
                                    }
                                    else
                                    {
                                        AToken.Text = AToken.Text + ",0:0:0";
                                    }
                                }
                                if (result)
                                {
                                    AToken.StorageType = "DT";
                                    AToken.Kind = AKind;
                                }
                                else
                                {
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                }
                            }
                            break;
                        case TKind._boolean_constant:
                            if (Is_("TRUE"))
                            {
                                AToken = new TToken();
                                AToken.StorageType = "BOOL";
                                AToken.Kind = AKind;
                                AToken.Text = "TRUE";
                                result = true;
                            }
                            else
                            {
                                if (Is_("FALSE"))
                                {
                                    AToken = new TToken();
                                    AToken.StorageType = "BOOL";
                                    AToken.Kind = AKind;
                                    AToken.Text = "FALSE";
                                    result = true;
                                }
                                else
                                {
                                    result = false;
                                }
                            }
                            break;
                        case TKind._data_type_name:
                            result = Is_(TKind._non_generic_type_name) || Is_(TKind._generic_type_name);
                            break;
                        case TKind._non_generic_type_name:
                            result = Is_(TKind._elementary_type_name) || Is_(TKind._derived_type_name);
                            break;
                        case TKind._elementary_type_name:
                            result = Is_(TKind._numeric_type_name) || Is_(TKind._date_type_name) ||
                                     Is_(TKind._bit_string_type_name) || Is_("STRING") || Is_("TIME");
                            break;
                        case TKind._numeric_type_name:
                            result = Is_(TKind._integer_type_name) || Is_(TKind._real_type_name);
                            break;
                        case TKind._integer_type_name:
                            result = Is_(TKind._signed_integer_type_name) || Is_(TKind._unsigned_integer_type_name);
                            break;
                        case TKind._signed_integer_type_name:
                            result = Is_("SINT") || Is_("INT") || Is_("DINT") || Is_("LINT");
                            break;
                        case TKind._unsigned_integer_type_name:
                            result = Is_("USINT") || Is_("UINT") || Is_("UDINT") || Is_("ULINT");
                            break;
                        case TKind._real_type_name:
                            result = Is_("REAL") || Is_("LREAL");
                            break;
                        case TKind._date_type_name:
                            result = Is_("DATE") || Is_("TIME_OF_DAY") || Is_("TOD") || Is_("DATE_AND_TIME") ||
                                     Is_("DT");
                            break;
                        case TKind._bit_string_type_name:
                            result = Is_("BOOL") || Is_("BYTE") || Is_("WORD") || Is_("DWORD") || Is_("LWORD");
                            break;
                        case TKind._generic_type_name:
                            result = Is_("ANY") || Is_("ANY_NUM") || Is_("ANY_REAL") || Is_("ANY_INT") || Is_("ANY_BIT") ||
                                     Is_("ANY_DATE");
                            break;
                        case TKind._derived_type_name:
                            result = Is_(TKind._single_element_type_name) || Is_(TKind._array_type_name) ||
                                     Is_(TKind._structure_type_name);
                            break;
                        case TKind._single_element_type_name:
                            result = Is_(TKind._simple_type_name) || Is_(TKind._subrange_type_name) ||
                                     Is_(TKind._enumerated_type_name);
                            break;
                        case TKind._simple_type_name:
                            result = Is_(TKind._identifier);
                            break;
                        case TKind._subrange_type_name:
                            result = Is_(TKind._identifier);
                            break;
                        case TKind._enumerated_type_name:
                            result = Is_(TKind._identifier);
                            break;
                        case TKind._array_type_name:
                            result = Is_(TKind._identifier);
                            break;
                        case TKind._structure_type_name:
                            result = Is_(TKind._identifier);
                            break;
                        case TKind._enumerated_value:
                            // _data_type_declaration: _type_declaration: _single_element_type_declaration: _simple_type_declaration: _simple_spec_init: _simple_specification: _subrange_type_declaration: _subrange_spec_init: _subrange_specification: _subrange: _enumerated_type_declaration: _enumerated_spec_init: _enumerated_specification:
                            result = Is_(TKind._identifier);
                            break;
                        case TKind._variable:
                            // _array_type_declaration: _array_spec_init: _array_specification: _array_initialization:_array_initial_elements: _array_initial_element: _structure_type_declaration: _structure_specification:_initialize_structure:
                            // _structure_declaration:_structure_element_declaration:_structure_element_name: _structure_initialization: _structure_element_initialization:
                            // Is_(_direct_variable, AToken) or
                            result = Is_(TKind._symbolic_variable, ref AToken);
                            break;
                        case TKind._symbolic_variable:
                            if (Is_(TKind._multi_element_variable, ref AToken) || Is_(TKind._variable_name, ref AToken))
                            {
                                AToken.StorageType = GetVariableType(AToken.Text);
                                if ((AToken.StorageType != "") && (AToken.StorageType != null))
                                {
                                    result = true;
                                    AToken.Kind = AKind;
                                }
                            }
                            break;
                        case TKind._variable_name:
                            result = Is_(TKind._identifier, ref AToken);
                            break;
                        case TKind._direct_variable:
                            SavedPosition = Position;
                            if (Is_("%") && Is_(TKind._location_prefix) && Is_(TKind._size_prefix) &&
                                Is_(TKind._integer))
                            {
                                result = true;
                                while (true)
                                {
                                    if (Is_("."))
                                    {
                                        if (!Is_(TKind._integer))
                                        {
                                            result = false;
                                            break;
                                        }
                                        else
                                        {
                                        }
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                            if (result)
                            {
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text =
                                    FInput.Substring(SavedPosition,
                                                     Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            }
                            break;
                        case TKind._location_prefix:
                            result = Is_("I") || Is_("Q") || Is_("M");
                            break;
                        case TKind._size_prefix:
                            if (Is_("X") || Is_("b") || Is_("W") || Is_("D") || Is_("L"))
                            {
                            }
                            result = true;
                            break;
                        case TKind._multi_element_variable:
                            // result is always true for this case
                            // result := Is_(_array_variable) or Is_(_structured_variable);
                            result = Is_(TKind._variable_name, ref AToken);
                            while (result)
                            {
                                if (Is_("."))
                                {
                                    if (Is_(TKind._variable_name, ref TmpToken))
                                    {
                                        AToken.Text = AToken.Text + "." + TmpToken.Text;
                                    }
                                    else
                                    {
                                        ErrorCode = TErrorCode.ERROR_FIELD_NAME_EXPECTED;
                                        SetErrorPosition();
                                        result = false;
                                    }
                                }
                                else
                                {
                                    if (Is_(TKind._subscript_list, ref TmpToken))
                                    {
                                        AToken.Text = AToken.Text + TmpToken.Text;
                                        TmpToken = null;
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                            break;
                        case TKind._array_variable:
                            result = Is_(TKind._subscripted_variable) && Is_(TKind._subscript_list);
                            break;
                        case TKind._subscripted_variable:
                            result = Is_(TKind._symbolic_variable);
                            break;
                        case TKind._subscript_list:
                            if (Is_("[") && Is_(TKind._subscript, ref AToken))
                            {
                                result = true;
                                AToken.Text = '[' + AToken.Text;
                                while (Is_(","))
                                {
                                    if (!Is_(TKind._subscript, ref TmpToken))
                                    {
                                        ErrorCode = TErrorCode.ERROR_COMMA_WAS_NOT_EXPECTED;
                                        SetErrorPosition();
                                        result = false;
                                        break;
                                    }
                                    else
                                    {
                                        AToken.Text = AToken.Text + ',' + TmpToken.Text;
                                        TmpToken = null;
                                    }
                                }
                                if (!Is_("]"))
                                {
                                    ErrorCode = TErrorCode.ERROR_CLOSED_BRACE_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                                else
                                {
                                    AToken.Text = AToken.Text + ']';
                                }
                            }
                            break;
                        case TKind._subscript:
                            result = Is_(TKind._direct_variable, ref AToken) || Is_(TKind._variable_name, ref AToken) ||
                                     Is_(TKind._signed_integer, ref AToken);
                            break;
                        case TKind._structured_variable:
                            result = Is_(TKind._record_variable, ref AToken) && Is_(".") &&
                                     Is_(TKind._field_selector, ref AToken);
                            break;
                        case TKind._record_variable:
                            result = Is_(TKind._symbolic_variable, ref AToken);
                            break;
                        case TKind._field_selector:
                            result = Is_(TKind._identifier, ref AToken);
                            break;
                        case TKind._function_name:
                            // B.1.4.3
                            // B.1.5
                            // B.1.5.1
                            result = Is_(TKind._standard_function_name, ref AToken) ||
                                     Is_(TKind._derived_function_name, ref AToken);
                            break;
                        case TKind._standard_function_name:
                            SavedPosition = Position;
                            string funcname =
                                FInput.Substring(SavedPosition,
                                                 Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            if (BlockDepository.Instance.FunctionDepository[funcname] != null)
                            {
                                AToken.Kind = AKind;
                                AToken.Text = funcname;
                                break;
                            }
                            result = Is_("X_TO_XX") || Is_("TRUNC") || Is_("BCD_TO_INT") || Is_("INT_TO_BCD") ||
                                     Is_("LN") || Is_("LOG") || Is_("EXP") || Is_("SIN") || Is_("COS") || Is_("TAN") ||
                                     Is_("ASIN") || Is_("ACOS") || Is_("ATAN") || Is_("ADD") || Is_("MUL") || Is_("SUB") ||
                                     Is_("DIV") || Is_("MOD") || Is_("EXPT") || Is_("MOVE") || Is_("SHL") || Is_("SHR") ||
                                     Is_("ROR") || Is_("ROL") || Is_("AND") || Is_("OR") || Is_("XOR") || Is_("NOT") ||
                                     Is_("GT") || Is_("GE") || Is_("EQ") || Is_("LE") || Is_("LT") || Is_("NE") ||
                                     Is_("LEN") || Is_("LEFT") || Is_("RIGHT") || Is_("MID") || Is_("CONCAT") ||
                                     Is_("INSERT") || Is_("DELETE") || Is_("REPLACE") || Is_("FIND") || Is_("SEL") ||
                                     Is_("MUX");
                            if (result)
                            {
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text =
                                    FInput.Substring(SavedPosition,
                                                     Math.Min(FInput.Length - SavedPosition, Position - SavedPosition));
                            }
                            break;
                        case TKind._derived_function_name:
                            result = Is_(TKind._identifier, ref AToken);
                            break;
                        case TKind._expression:
                            // B.1.5.2
                            // B.1.5.3
                            // B.1.6
                            // B.1.7
                            // B.2
                            // B.2.1
                            // B.2.2
                            AToken = new TToken();
                            if (Is_(TKind._xor_expression, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && Is_("OR"))
                            {
                                if (Is_(TKind._xor_expression, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_BIT_EXPRESSION_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            int i;
                            if (result)
                            {
                                AToken.Kind = AKind;
                                AToken.StorageType = AToken.getElement(0).StorageType;
                                for (i = 1; i <= AToken.Elements.Count - 1; i ++)
                                {
                                    AToken.StorageType =
                                        TypeManager.Instance.getCommonParent(AToken.StorageType,
                                                                             AToken.getElement(i).StorageType).
                                            Name;
                                }
                                if ((AToken.Elements.Count > 1) &&
                                    !TypeManager.Instance.IsSubType(AToken.StorageType, "ANY_BIT"))
                                {
                                    ErrorCode = TErrorCode.ERROR_BIT_EXPRESSION_EXPECTED;
                                    result = false;
                                    AToken = null;
                                }
                            }
                            else
                            {
                                ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                AToken = null;
                            }
                            break;
                        case TKind._xor_expression:
                            AToken = new TToken();
                            if (Is_(TKind._and_expression, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && Is_("XOR"))
                            {
                                if (Is_(TKind._and_expression, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_BIT_EXPRESSION_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            if (result)
                            {
                                AToken.Kind = AKind;
                                AToken.StorageType = AToken.getElement(0).StorageType;
                                for (i = 1; i <= AToken.Elements.Count - 1; i ++)
                                {
                                    AToken.StorageType =
                                        TypeManager.Instance.getCommonParent(AToken.StorageType,
                                                                             AToken.getElement(i).StorageType).
                                            Name;
                                }
                                if ((AToken.Elements.Count > 1) &&
                                    !TypeManager.Instance.IsSubType(AToken.StorageType, "ANY_BIT"))
                                {
                                    ErrorCode = TErrorCode.ERROR_BIT_EXPRESSION_EXPECTED;
                                    result = false;
                                    AToken = null;
                                }
                            }
                            else
                            {
                                ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                AToken = null;
                            }
                            break;
                        case TKind._and_expression:
                            AToken = new TToken();
                            if (Is_(TKind._comparison, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && (Is_("&") || Is_("AND")))
                            {
                                if (Is_(TKind._comparison, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_BIT_EXPRESSION_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            if (result)
                            {
                                AToken.Kind = AKind;
                                AToken.StorageType = AToken.getElement(0).StorageType;
                                for (i = 1; i <= AToken.Elements.Count - 1; i ++)
                                {
                                    AToken.StorageType =
                                        TypeManager.Instance.getCommonParent(AToken.StorageType,
                                                                             AToken.getElement(i).StorageType).
                                            Name;
                                }
                                DataType ATokenStorageType = TypeManager.Instance.GetDataType(AToken.StorageType);
                                if (
                                    ATokenStorageType.GetLeafType().BaseType is
                                    ElementaryType)
                                    if ((AToken.Elements.Count > 1) &&
                                        !TypeManager.Instance.IsSubType(
                                             ATokenStorageType.GetLeafType(),
                                             TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_BIT]))
                                    {
                                        ErrorCode = TErrorCode.ERROR_BIT_EXPRESSION_EXPECTED;
                                        result = false;
                                        AToken = null;
                                    }
                            }
                            else
                            {
                                ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        case TKind._comparison:
                            AToken = new TToken();
                            if (Is_(TKind._add_expression, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && Is_(TKind._comparison_operator, ref TmpToken))
                            {
                                AToken.addElement(TmpToken);
                                if (Is_(TKind._add_expression, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            if (result)
                            {
                                AToken.Kind = AKind;
                                AToken.StorageType = AToken.getElement(0).StorageType;
                                for (i = 1; i <= (AToken.Elements.Count - 1)/2; i ++)
                                {
                                    AToken.StorageType =
                                        TypeManager.Instance.getCommonParent(AToken.StorageType,
                                                                             AToken.getElement(i*2).StorageType).
                                            Name;
                                }
                                if ((AToken.Elements.Count > 1))
                                {
                                    if (TypeManager.Instance.IsSubType(AToken.StorageType, "ANY_NUM") ||
                                        TypeManager.Instance.IsSubType(AToken.StorageType, "ANY_DATE") ||
                                        TypeManager.Instance.IsSubType(AToken.StorageType, "TIME") ||
                                        TypeManager.Instance.IsSubType(AToken.StorageType, "STRING"))
                                    {
                                        AToken.StorageType = "BOOL";
                                    }
                                    else
                                    {
                                        if (!TypeManager.Instance.IsSubType(AToken.StorageType, "ANY_BIT"))
                                        {
                                            ErrorCode = TErrorCode.ERROR_TYPE_MISMATCH;
                                            result = false;
                                            // Unsupported property or method: 'Free'
                                            AToken = null;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        case TKind._comparison_operator:
                            if (Is_("<="))
                            {
                                result = true;
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text = "LE";
                            }
                            else
                            {
                                if (Is_(">="))
                                {
                                    result = true;
                                    AToken = new TToken();
                                    AToken.Kind = AKind;
                                    AToken.Text = "GE";
                                }
                                else
                                {
                                    if (Is_("<>"))
                                    {
                                        result = true;
                                        AToken = new TToken();
                                        AToken.Kind = AKind;
                                        AToken.Text = "NE";
                                    }
                                    else
                                    {
                                        if (Is_("<"))
                                        {
                                            result = true;
                                            AToken = new TToken();
                                            AToken.Kind = AKind;
                                            AToken.Text = "L";
                                        }
                                        else
                                        {
                                            if (Is_(">"))
                                            {
                                                result = true;
                                                AToken = new TToken();
                                                AToken.Kind = AKind;
                                                AToken.Text = "G";
                                            }
                                            else
                                            {
                                                if (Is_("="))
                                                {
                                                    result = true;
                                                    AToken = new TToken();
                                                    AToken.Kind = AKind;
                                                    AToken.Text = "E";
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            break;
                        case TKind._add_expression:
                            AToken = new TToken();
                            if (Is_(TKind._term, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && Is_(TKind._add_operator, ref TmpToken))
                            {
                                AToken.addElement(TmpToken);
                                if (Is_(TKind._term, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            if (result)
                            {
                                AToken.Kind = AKind;
                                AToken.StorageType = AToken.getElement(0).StorageType;
                                for (i = 1; i <= (AToken.Elements.Count - 1)/2; i ++)
                                {
                                    string s = AToken.StorageType;
                                    string t2 = AToken.getElement(i*2).StorageType;
                                    AToken.StorageType = TypeManager.Instance.getCommonParent(s, t2).Name;
                                }
                                if ((AToken.Elements.Count > 1) &&
                                    !TypeManager.Instance.IsSubType(AToken.StorageType, "ANY_NUM") &&
                                    !(AToken.StorageType == "TIME"))
                                {
                                    ErrorCode = TErrorCode.ERROR_NUMERIC_OR_TIME_EXPRESSION_EXPECTED;
                                    result = false;
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                }
                            }
                            else
                            {
                                ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        case TKind._add_operator:
                            if (Is_("+"))
                            {
                                result = true;
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text = "ADD";
                            }
                            else
                            {
                                if (Is_("-"))
                                {
                                    result = true;
                                    AToken = new TToken();
                                    AToken.Kind = AKind;
                                    AToken.Text = "SUB";
                                }
                            }
                            break;
                        case TKind._term:
                            AToken = new TToken();
                            if (Is_(TKind._power_expression, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && Is_(TKind._multiply_operator, ref TmpToken))
                            {
                                AToken.addElement(TmpToken);
                                if (Is_(TKind._power_expression, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            if (result)
                            {
                                AToken.Kind = AKind;
                                AToken.StorageType = AToken.getElement(0).StorageType;
                                for (i = 1; i <= (AToken.Elements.Count - 1)/2; i ++)
                                {
                                    AToken.StorageType =
                                        TypeManager.Instance.getCommonParent(AToken.StorageType,
                                                                             AToken.getElement(i*2).StorageType).
                                            Name;
                                }
                                if ((AToken.Elements.Count > 1) &&
                                    !TypeManager.Instance.IsSubType(AToken.StorageType, "ANY_NUM"))
                                {
                                    ErrorCode = TErrorCode.ERROR_NUMERIC_EXPRESSION_EXPECTED;
                                    result = false;
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                }
                            }
                            else
                            {
                                ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        case TKind._multiply_operator:
                            if (Is_("*"))
                            {
                                result = true;
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text = "MULT";
                            }
                            else
                            {
                                if (Is_("/"))
                                {
                                    result = true;
                                    AToken = new TToken();
                                    AToken.Kind = AKind;
                                    AToken.Text = "DIV";
                                }
                                else
                                {
                                    if (Is_("MOD"))
                                    {
                                        result = true;
                                        AToken = new TToken();
                                        AToken.Kind = AKind;
                                        AToken.Text = "MOD";
                                    }
                                }
                            }
                            break;
                        case TKind._power_expression:
                            AToken = new TToken();
                            if (Is_(TKind._unary_expression, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && Is_("**"))
                            {
                                if (Is_(TKind._unary_expression, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                    SetErrorPosition();
                                    result = false;
                                }
                            }
                            if (result)
                            {
                                AToken.Kind = AKind;
                                AToken.StorageType = AToken.getElement(0).StorageType;
                                if ((AToken.Elements.Count > 1) &&
                                    !(TypeManager.Instance.IsSubType(AToken.getElement(0).StorageType, "ANY_REAL") &&
                                      TypeManager.Instance.IsSubType(AToken.getElement(1).StorageType, "ANY_NUM")))
                                {
                                    ErrorCode = TErrorCode.ERROR_TYPE_MISMATCH;
                                    result = false;
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                }
                            }
                            else
                            {
                                ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        case TKind._unary_expression:
                            AToken = new TToken();
                            if (Is_(TKind._primary_expression, ref TmpToken))
                            {
                                result = true;
                                AToken.Kind = AKind;
                                AToken.StorageType = TmpToken.StorageType;
                                AToken.addElement(TmpToken);
                            }
                            else
                            {
                                if (Is_(TKind._unary_operator, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                    if (Is_(TKind._primary_expression, ref TmpToken))
                                    {
                                        if (
                                            TypeManager.Instance.IsSubType(TmpToken.StorageType,
                                                                           AToken.getElement(0).StorageType))
                                        {
                                            result = true;
                                            AToken.Kind = AKind;
                                            AToken.StorageType = TmpToken.StorageType;
                                            AToken.addElement(TmpToken);
                                        }
                                        else
                                        {
                                            ErrorCode = TErrorCode.ERROR_TYPE_MISMATCH;
                                            SetErrorPosition();
                                            // Unsupported property or method: 'Free'
                                            AToken = null;
                                        }
                                    }
                                    else
                                    {
                                        ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                        SetErrorPosition();
                                        // Unsupported property or method: 'Free'
                                        AToken = null;
                                    }
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                }
                            }
                            break;
                        case TKind._unary_operator:
                            if (Is_("-"))
                            {
                                result = true;
                                AToken = new TToken();
                                AToken.Kind = AKind;
                                AToken.Text = "MINUS";
                                AToken.StorageType = "ANY_NUM";
                            }
                            else
                            {
                                if (Is_("NOT"))
                                {
                                    result = true;
                                    AToken = new TToken();
                                    AToken.Kind = AKind;
                                    AToken.Text = "NOT";
                                    AToken.StorageType = "ANY_BIT";
                                }
                            }
                            break;
                        case TKind._primary_expression:
                            AToken = null;
                            Push();
                            if (Is_(TKind._function_name, ref AToken) && Is_("("))
                            {
                                DeleteTop();
                                if (Is_(TKind._st_function_inputs, ref AToken))
                                {
                                }
                                if (Is_(")"))
                                {
                                    result = CheckFunction(ref AToken);
                                }
                                else
                                {
                                    ErrorCode = TErrorCode.ERROR_CLOSE_PARENTHESIS_EXPECTED;
                                    SetErrorPosition();
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                }
                            }
                            else
                            {
                                Pop();
                                if (AToken != null)
                                {
                                    // Unsupported property or method: 'Free'
                                    AToken = null;
                                }
                                if (Is_(TKind._constant, ref AToken) || Is_(TKind._variable, ref AToken))
                                {
                                    result = true;
                                }
                                else
                                {
                                    if (Is_("(") && Is_(TKind._expression, ref AToken))
                                    {
                                        if (Is_(")"))
                                        {
                                            result = true;
                                        }
                                        else
                                        {
                                            ErrorCode = TErrorCode.ERROR_CLOSE_PARENTHESIS_EXPECTED;
                                        }
                                    }
                                    else
                                    {
                                        ErrorCode = TErrorCode.ERROR_EXPRESSION_EXPECTED;
                                    }
                                }
                            }
                            break;
                        case TKind._st_function_inputs:
                            if (Is_(TKind._st_function_input, ref TmpToken))
                            {
                                result = true;
                                AToken.addElement(TmpToken);
                            }
                            while (result && Is_(","))
                            {
                                if (Is_(TKind._st_function_input, ref TmpToken))
                                {
                                    AToken.addElement(TmpToken);
                                }
                                else
                                {
                                    result = false;
                                }
                            }
                            break;
                        case TKind._st_function_input:
                            // Push();
                            AToken = new TToken();
                            if (Is_(TKind._expression, ref TmpToken))
                            {
                                // if Is_(_identifier, TmpToken) then
                                // Here it must be _variable_name not _identifier but because no type checking is necessary
                                // if Is_(':=') then begin DeleteTop; AToken.addElement(TmpToken); end else TmpToken = null else Pop();
                                result = true;
                                AToken.Kind = AKind;
                                AToken.Elements.Insert(0, TmpToken);
                            }
                            else
                            {
                                // Unsupported property or method: 'Free'
                                AToken = null;
                            }
                            break;
                        default:
                            result = false;
                            break;
                    }
                } //case end
                if (result)
                {
                    // case
                    ResetErrorCode();
                    DeleteTop();
                }
                else
                {
                    Pop();
                }
                return result;
            }
            catch (Exception e)
            {
                DialogManager.ShowError(e.Message);
            }
            return false;
        }

        private bool Is_(TKind AKind)
        {
            TToken GarbageToken = null;
            return Is_(AKind, ref GarbageToken);
        }

        private bool Is_(string AString)
        {
            bool result;
            if (!CaseSensitive)
                AString = AString.ToUpper();
            if (SpaceIsAllowed)
                while ((Position < FInput.Length) &&
                       ((FInput[Position] == ' ') | (FInput[Position] == 13) | (FInput[Position] == 10)))
                    IncPosition();
            ;
            if ((Position < FInput.Length) &&
                ((FInput.Substring(Position, Math.Min(FInput.Length - Position, AString.Length)).ToUpper() == AString) |
                 !CaseSensitive &&
                 (FInput.Substring(Position, Math.Min(FInput.Length - Position, AString.Length)).ToUpper()) ==
                 AString.ToUpper()))
            {
                if ((AString == "OR") || (AString == "XOR") || (AString == "AND") || (AString == "NOT") ||
                    (AString == "TRUE") || (AString == "FALSE"))
                {
                    Push();
                    IncPosition(AString.Length);
                    bool SavedSpaceIsAllowed = SpaceIsAllowed;
                    SpaceIsAllowed = false;
                    result = !(Is_(TKind._letter) | Is_(TKind._digit));
                    SpaceIsAllowed = SavedSpaceIsAllowed;
                    Pop();
                }
                else
                    result = true;
                if (result)
                    IncPosition(AString.Length);
            }
            else
                result = false;
            return result;
        }
    }
}