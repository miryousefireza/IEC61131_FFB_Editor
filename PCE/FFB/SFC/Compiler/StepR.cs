using System.Collections.Generic;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class StepR
    {
        public string Name
        {
            get { return FName; }
            set { FName = value; }
        }

        public int TransitionCount
        {
            get { return getTransitionCount(); }
        }

        public int ActionBlockCount
        {
            get { return getActionBlockCount(); }
        }

        public int StepIndex
        {
            get { return FIndex; }
            set { FIndex = value; }
        }

        public List<TransitionR> FTransitions = null;
        public List<ActionBlockR> FActionBlocks = null;
        public string FName = null;
        public int FIndex = 0;

        public TransitionR AddTransition()
        {
            TransitionR result = null;
            result = new TransitionR();
            result.AddUpStep(this);
            FTransitions.Add(result);
            return result;
        }

        public void setTransition(TransitionR ATransition)
        {
            FTransitions.Add(ATransition);
        }

        //Constructor  Create()
        public StepR()
        {
            FTransitions = new List<TransitionR>();
            FActionBlocks = new List<ActionBlockR>();
        }

        public TransitionR getTransition(int Index)
        {
            TransitionR result = null;
            result = FTransitions[Index];
            return result;
        }

        public int getTransitionCount()
        {
            int result = 0;
            result = FTransitions.Count;
            return result;
        }

        public ActionBlockR getActionBlock(int Index)
        {
            ActionBlockR result = null;
            result = (ActionBlockR) FActionBlocks[Index];
            return result;
        }

        public int getActionBlockCount()
        {
            int result;
            result = FActionBlocks.Count;
            return result;
        }

        public void setActionBlock(ActionBlockR AActionBlock)
        {
            FActionBlocks.Add(AActionBlock);
        }
    } // end TStepR
}