using System;
using System.Collections;

namespace DXS.PCE.FFB.SFC
{
    public class FBInvocationStatus
    {
        public string FBName
        {
            get { return FFBName; }
            set { FFBName = value; }
        }

        public string FFBName = null;
        public DataTypes.StringList InputVariableNames = null;
        public DataTypes.StringList OutputVariableNames = null;
        //Constructor  Create()
        public FBInvocationStatus()
        {
            FBName = "";
            InputVariableNames = new DataTypes.StringList();
            OutputVariableNames = new DataTypes.StringList();
        }

        public void Destroy()
        {
            InputVariableNames = null;
            OutputVariableNames = null;
        }

        public string getInputVariableName(int Index)
        {
            string result = null;
            if (Index >= InputVariableNames.Count)
            {
                result = "";
            }
            else
            {
                result = InputVariableNames[Index];
            }
            return result;
        }

        public string getOutputVariableName(int Index)
        {
            string result = null;
            if (Index >= OutputVariableNames.Count)
            {
                result = "";
            }
            else
            {
                result = OutputVariableNames[Index];
            }
            return result;
        }

        public void setInputVariableName(int Index, string Value)
        {
            while (Index >= InputVariableNames.Count)
            {
                InputVariableNames.Add("");
            }
            InputVariableNames[Index] = Value;
        }

        public void setOutputVariableName(int Index, string Value)
        {
            while (Index >= OutputVariableNames.Count)
            {
                OutputVariableNames.Add("");
            }
            OutputVariableNames[Index] = Value;
        }

        public void Import(FBInvocationStatus Source)
        {
            FBName = Source.FBName;
            InputVariableNames.Import(Source.InputVariableNames);
            OutputVariableNames.Import(Source.OutputVariableNames);
        }
    } // end TFBInvocationStatus
}