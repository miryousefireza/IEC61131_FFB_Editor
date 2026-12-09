using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.VariableManagement;
using System.Collections.Generic;

/*using DXS.FunctionDepository;
using FunctionBlockDepository;
using SFCEditor;
using Compiler;
using Constants;
using POULibraryManager;
using TypeManager;*/

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class TransitionR
    {
        public int UpStepCount
        {
            get { return getUpStepCount(); }
        }

        public int DownStepCount
        {
            get { return getDownStepCount(); }
        }
        public string NegateStr
        {
            get
            {
                if (negate)
                    return "!";
                return "";

            }
        }

        public SFCElement SFCElement { get; set; }

        public string Condition
        {
            get 
            { 
                return condition; 
            }
            set 
            { 
                condition = value;                 
            }
        }
        public bool Negate
        {
            get { return negate; }
            set
            {
                negate = value;
            }
        }
        private Expression expression;
        private bool negate = false;
        public Expression Expression
        {
            get
            {
                return expression;
            }
            set
            {
                expression = value;
            }
        }

        private string transitionName;

        public string TransitionName
        {
            get { return transitionName; }
            set { transitionName = value; }
        }

        public int TransitionID
        {
            get { return index; }
            set { index = value; }
        }

        private int generalId = 0;
        public int GeneralID
        {
            get { return generalId; }
            set { generalId = value; }
        }
        private List<StepR> FUpSteps = null;
        private List<StepR> FDownSteps = null;
        private string condition = null;
        private int index = 0;
        private bool isBooleanTransition;

        public bool IsBooleanTransition
        {
            get { return isBooleanTransition; }
            set { isBooleanTransition = value; }
        }

        public TransitionR()
        {
            FUpSteps = new List<StepR>();
            FDownSteps = new List<StepR>();
        }

        ~TransitionR()
        {
            FUpSteps = null;
            FDownSteps = null;
        }

        public StepR AddDownStep()
        {
            StepR result = null;
            result = new StepR();
            FDownSteps.Add(result);
            return result;
            // Unsupported property or method: 'Add'
        }

        public void setDownStep(StepR AStep)
        {
            // Unsupported property or method: 'Add'
            FDownSteps.Add(AStep);
        }

        public void AddUpStep(StepR AUpStep)
        {
            // Unsupported property or method: 'Add'
            FUpSteps.Add(AUpStep);
        }


        public StepR getDownStep(int Index)
        {
            StepR result = null;
            result = FDownSteps[Index];
            return result;
        }

        public int getDownStepCount()
        {
            int result = 0;
            result = FDownSteps.Count;
            return result;
        }

        public StepR getUpStep(int Index)
        {
            StepR result = null;
            result = FUpSteps[Index];
            return result;
        }

        public int getUpStepCount()
        {
            int result = 0;
            result = FUpSteps.Count;
            return result;
        }
    } // end TTransitionR
}