using System;

namespace DXS.PCE.FFB.SFC
{
    public sealed class BaseTypes
    {
        private BaseTypes()
        {
        } //this can be deleted after changing sealed class to static class in C#v2.0

        public const int PEN_WIDTH = 1;
        public const int FONT_SIZE = 10;

        public static string StepTypeToString(TStepType StepType)
        {
            return StepType.ToString();
//            switch (StepType)
//            {
//                case TStepType.None:
//					return "None";
//				case TStepType.StartStep:
//					return "StartStep";
//				case TStepType.EndStep:
//					return "EndStep";
//				case TStepType.MedianStep:
//					return "MedianStep";
//				default:
//					return "";
//			}
        }

        public static TStepType StringToStepType(string S)
        {
            return (TStepType) Enum.Parse(typeof (TStepType), S);
//            TStepType result;
//            if (S == "None")
//                result = TStepType.None;
//            else if (S == "StartStep")
//                result = TStepType.StartStep;
//            else if (S == "EndStep")
//                result = TStepType.EndStep;
//            else if (S == "MedianStep")
//                result = TStepType.MedianStep;
//            else
//                result = TStepType.None;
//            return result;
        }

        public static string MacroStepTypeToString(TMacroStepType MacroStepType)
        {
            return MacroStepType.ToString();
//            string result = null;
//            if( MacroStepType == TMacroStepType.None)
//            {
//                // under construction
//                result = "None";
//            }
//            else 
//            {
//                result = "";
//            }
//            return result;
        }

        public static TMacroStepType StringToMacroStepType(string S)
        {
            return (TMacroStepType) Enum.Parse(typeof (TMacroStepType), S);
//            TMacroStepType result;
//            // under construction
//            result = TMacroStepType.None;
//            return result;
        }

//        public static string TransitionTypeToString(TTransitionType TransitionType)
//        {
//            return TransitionType.ToString();
////            string result = null;
////            if( TransitionType == TTransitionType.None)
////            {
////                // under construction
////                result = "None";
////            }
////            else 
////            {
////                result = "";
////            }
////            return result;
//        }

//        public static TTransitionType StringToTransitionType(string S)
//        {
//            return (TTransitionType)Enum.Parse(typeof(TTransitionType), S);
////            TTransitionType result;
////            // under construction
////            result = TTransitionType.None;
////            return result;
//        }

        public static string ActionTypeToString(TActionType ActionType)
        {
            string result = null;
            //if( ActionType == TActionType.actBooleanVariable)
            //{
            //    result = "Boolean Variable";
            //}
            //else if(ActionType == TActionType.actFBD )
            //{
            //    result = "FBD Action";
            //}
            //else if (ActionType == TActionType.actIL )
            //{
            //    result = "IL Action";
            //}
            //else if (ActionType == TActionType.actLadder )
            //{
            //    result = "Ladder Action";
            //}
            //else if (ActionType == TActionType.actSFC )
            //{
            //    result = "SFC Action";
            //}
            //else if (ActionType == TActionType.actST )
            //{
            //    result = "ST Action";
            //}
            //else 
            //{
            //    result = "";
            //}
            return result;
        }

        public static TActionType StringToActionType(string S)
        {
            TActionType result = TActionType.Assignment;
            //if (S == "Boolean Variable")
            //{
            //    result = TActionType.actBooleanVariable;
            //}
            //else if (S == "IL Action")
            //{
            //    result = TActionType.actIL;
            //}
            //else if (S == "ST Action")
            //{
            //    result = TActionType.actST;
            //}
            //else if (S == "SFC Action")
            //{
            //    result = TActionType.actSFC;
            //}
            //else if (S == "Ladder Action")
            //{
            //    result = TActionType.actLadder;
            //}
            //else 
            //{
            //    result = TActionType.actFBD;
            //}
            return result;
        }

        public static TActionLanguage StringToActionLanguage(string S)
        {
            TActionLanguage result = TActionLanguage.None;
            if (S == "FBD")
            {
                result = TActionLanguage.FBD;
            }
            else if (S == "IL")
            {
                result = TActionLanguage.IL;
            }
            else if (S == "ST")
            {
                result = TActionLanguage.ST;
            }
            else if (S == "SFC")
            {
                result = TActionLanguage.SFC;
            }
            else if (S == "Ladder")
            {
                result = TActionLanguage.Ladder;
            }

            return result;
        }

        public static string ActionLanguageToString(TActionLanguage ActionLanguage)
        {
            string result = null;

            if (ActionLanguage == TActionLanguage.FBD)
            {
                result = "FBD";
            }
            else if (ActionLanguage == TActionLanguage.IL)
            {
                result = "IL";
            }
            else if (ActionLanguage == TActionLanguage.Ladder)
            {
                result = "Ladder";
            }
            else if (ActionLanguage == TActionLanguage.SFC)
            {
                result = "SFC";
            }
            else if (ActionLanguage == TActionLanguage.ST)
            {
                result = "ST";
            }
            else
            {
                result = "";
            }
            return result;
        }

        public static string ActionQualifierToString(TActionQualifier ActionQualifier)
        {
            return ActionQualifier.ToString();
//            string result = null;
//            if (ActionQualifier == TActionQualifier.None)
//            {
//                result = "None";
//            }
//            else if(ActionQualifier == TActionQualifier.N)
//            {
//                result = "N";
//            }
//            else if(ActionQualifier == TActionQualifier.R)
//            {
//                result = "R";
//            }
//            else if(ActionQualifier == TActionQualifier.S)
//            {
//                result = "S";
//            }
//            else if(ActionQualifier == TActionQualifier.L)
//            {
//                result = "L";
//            }
//            else if(ActionQualifier == TActionQualifier.D)
//            {
//                result = "D";
//            }
//            else if(ActionQualifier == TActionQualifier.P)
//            {
//                result = "P";
//            }
//            else if(ActionQualifier == TActionQualifier.SD)
//            {
//                result = "SD";
//            }
//            else if(ActionQualifier == TActionQualifier.DS)
//            {
//                result = "DS";
//            }
//            else if(ActionQualifier == TActionQualifier.SL)
//            {
//                result = "SL";
//            }
//            else 
//            {
//                result = "";
//            }
//            return result;
        }

        public static TActionQualifier StringToActionQualifier(string S)
        {
            return (TActionQualifier) Enum.Parse(typeof (TActionQualifier), S);
//            switch (S)
//            {
//                case "None":
//                    // under construction
//                    return TActionQualifier.None;
//                case "N":
//                    return TActionQualifier.N;
//                case "R":
//                    return TActionQualifier.R;
//                case "S":
//                    return TActionQualifier.S;
//                case "L":
//                    return TActionQualifier.L;
//                case "D":
//                    return TActionQualifier.D;
//                case "P":
//                    return TActionQualifier.P;
//                case "SD":
//                    return TActionQualifier.SD;
//                case "DS":
//                    return TActionQualifier.SD;
//                case "SL":
//                    return TActionQualifier.SL;
//                default:
//                    return TActionQualifier.None;
//            }
        }


        internal static string ActionLanguageToString(object p)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }

    public enum SFCElementType
    {
        None,
        SFC,
        Transition,
        Step,
        ActionBlock,
        MacroStep,
        AND,
        OR,
        Branch,
        ORBranch,
        ANDBranch,
        Loop,
        Jump,
        Comment,
    }

    public enum TStepType
    {
        None,
        StartStep,
        EndStep,
        MedianStep,
    }

    public enum TActionType
    {
        Assignment,
        FBInvocation,
    } // TActionType = (actNone, actBooleanVariable, actST, actIL, actLadder, actFBD, actSFC);

    public enum TActionLanguage
    {
        None,
        Ladder,
        SFC,
        ST,
        FBD,
        IL,
    }

    public enum TActionQualifier
    {
        None,
        N,
        R,
        S,
        L,
        D,
        P,
        SD,
        DS,
        SL,
    }

    // Boolean Variable of action must be writeable
    public enum TMacroStepType
    {
        None,
        Ladder,
        SFC,
        ST,
        FBD,
        IL,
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
}