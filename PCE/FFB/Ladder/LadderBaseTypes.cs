using System;
using System.Collections;
using System.Drawing;
using DXS.PCE.DataTypes;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// Summary description for LadderBaseTypes.
    /// </summary>
    public enum ParamClass
    {
        Input,
        Output,
    }

    public enum SearchOption
    {
        CaseSensitive,
        WholeWordsOnly,
    }

    public enum SearchDirection
    {
        Forward,
        Backward,
    }

    public enum SearchOrigin
    {
        FromCurrent,
        EntireScope,
    }

    public enum SearchElement
    {
        Contact,
        Coil,
        Label,
        Jump,
        Function,
        FunctionBlock,
        FunctionInput,
        FunctionOutput,
        FunctionBlockInput,
        FunctionBlockOutput,
    }

    public enum BlockHitTestType
    {
        None,
        Body,
        Input,
        Output,
    }

    public struct BlockHitTestResult
    {
        public int HTPos;
        public BlockHitTestType HTType;
    }

    public enum LadderEditorState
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

    public enum LastAction
    {
        Modified = 0,
        ToBeModified = 1
    } ;

    public enum LadderElementType
    {
        None,
        Ladder,
        Rung,
        Coil,
        Contact,
        Branch,
        FunctionBlock,
        Function,
        Jump,
        Return,
        Label,
        Comment,
        OR,
        OrRung
    } ;

    public enum ContactType
    {
        None,
        Normal,
        Negated,
        Positive,
        Negative
    } ;

    public enum CoilType
    {
        None,
        Normal,
        Negated,
        Positive,
        Negative,
        Set,
        Reset,
    } ;

    public class LadderBaseTypes
    {
        #region TScrollDirection enum

        public enum TScrollDirection
        {
            None = 0,
            North = 1,
            South = 2,
            West = 3,
            East = 4,
            NorthWest = 5,
            NorthEast = 6,
            SouthWest = 7,
            SouthEast = 8
        } ;

        #endregion

        public const int FONT_SIZE = 11;
        public const int PEN_WIDTH = 1;
        public const int ShadePixels = 2;

        public static readonly int IndentSize = 4;
        public static readonly int LOCAL_COUNT = 10;
        public static readonly int MAX_STACK_SIZE = 300;
        public readonly Color ValueColor = Color.Green;


        public static int Coef(char C)
        {
            int result;
            result = 1;
            if ((new ArrayList(new char[] {'s', 'S'}).Contains(C)))
            {
                result = 1000;
            }
            return result;
        }

        public static string ConvertConstant(String S)
        {
            string result;

            int MilliSeconds;
            double FloatNumber;
            string Number;
            char C;
            int K;
            result = S;
            if (!(new ArrayList(new char[] {'t', 'T'}).Contains(S[1])))
            {
                return result;
            }
            K = 1;
            while ((S[K] != '#'))
            {
                K ++;
            }
            K ++;
            C = S[K];
            K ++;
            Number = "";
            while (new ArrayList(new char[] {'0', '.'}).Contains(C))
            {
                Number = Number + C;
                C = S[K];
                K ++;
            }
            if ((C == '.'))
            {
                Number = Number + '.';
                while (C >= '0' && C <= '9')
                {
                    Number = Number + C;
                    C = S[K];
                    K ++;
                }
            }
            FloatNumber = Convert.ToSingle(Number);
            MilliSeconds = (int) (Coef(C)*FloatNumber);
            result = (MilliSeconds).ToString();

            return result;
        }

        public static string AccessTypeToString(TAccessType AnAccessType)
        {
            string result;
            if (AnAccessType == TAccessType.ReadOnly)
            {
                result = "READ_ONLY";
            }
            else if (AnAccessType == TAccessType.ReadWrite)
            {
                result = "READ_WRITE";
            }
            else
            {
                result = "";
            }

            return result;
        }

        // Utility routines
        public static string ElementTypeToString(LadderElementType AType)
        {
            string result = null;
            switch (AType)
            {
                case LadderElementType.None:
                    result = "";
                    break;
                case LadderElementType.Ladder:
                    result = "Ladder";
                    break;
                case LadderElementType.Rung:
                    result = "Rung";
                    break;
                case LadderElementType.Coil:
                    result = "Coil";
                    break;
                case LadderElementType.Contact:
                    result = "Contact";
                    break;
                case LadderElementType.Branch:
                    result = "Branch";
                    break;
                case LadderElementType.FunctionBlock:
                    result = "Function Block";
                    break;
                case LadderElementType.Function:
                    result = "Function";
                    break;
                case LadderElementType.Jump:
                    result = "Jump";
                    break;
                case LadderElementType.Return:
                    result = "Return";
                    break;
                case LadderElementType.Label:
                    result = "Label";
                    break;
                case LadderElementType.Comment:
                    result = "Comment";
                    break;
            }
            return result;
        }

        public static LadderElementType GetElementType(LadderElement AElement)
        {
            LadderElementType result;
            if (AElement == null)
            {
                result = LadderElementType.None;
            }
            else
            {
                if (AElement is Ladder)
                {
                    result = LadderElementType.Ladder;
                }
                else
                {
                    if ((AElement is LDORRung) || (AElement is LDOR))
                    {
                        result = LadderElementType.Branch;
                    }
                    else
                    {
                        if ((AElement is LDRung))
                        {
                            result = LadderElementType.Rung;
                        }
                        else
                        {
                            if ((AElement is LDContact))
                            {
                                result = LadderElementType.Contact;
                            }
                            else
                            {
                                if ((AElement is LDCoil))
                                {
                                    result = LadderElementType.Coil;
                                }
                                else
                                {
                                    if ((AElement is LDReturn))
                                    {
                                        result = LadderElementType.Return;
                                    }
                                    else
                                    {
                                        if ((AElement is LDJump))
                                        {
                                            result = LadderElementType.Jump;
                                        }
                                        else
                                        {
                                            if ((AElement is LDLabel))
                                            {
                                                result = LadderElementType.Label;
                                            }
                                            else
                                            {
                                                if ((AElement is LDComment))
                                                {
                                                    result = LadderElementType.Comment;
                                                }
                                                else
                                                {
                                                    if ((AElement is LDRung))
                                                    {
                                                        result = LadderElementType.Rung;
                                                    }
                                                    else
                                                    {
                                                        if ((AElement is LDFunctionBlock))
                                                        {
                                                            result = LadderElementType.FunctionBlock;
                                                        }
                                                        else
                                                        {
                                                            if ((AElement is LDFunction))
                                                            {
                                                                result = LadderElementType.Function;
                                                            }
                                                            else
                                                            {
                                                                result = LadderElementType.None;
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
    }
}