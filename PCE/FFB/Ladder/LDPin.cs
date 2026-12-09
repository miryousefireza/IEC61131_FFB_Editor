using System;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.DataTypes;
using DXS.PCE.Interfaces;

namespace DXS.PCE.FFB.Ladder
{
    public enum ParamDirection
    {
        Input,
        OutPut,
        InOut,
    }

    /// <summary>
    /// Summary description for TFBInput.
    /// </summary>
    [Serializable]
    public class LDPin:IPinBase
    {
        public LDPin(ParamDirection pParamDirection):this(pParamDirection,"","",null)
        {
        }

        public LDPin(ParamDirection paramDirection, string name, string connectedTo, string typeName)
        {
            ParamDirection = paramDirection;
            Name = name;
            ConnectedTo = connectedTo;
            Tag = "";
            TypeName = typeName;
        }

        public ParamDirection ParamDirection { get; set; }

        public bool IsConstant;
        // TFBInOut
        //Constructor  Create()
        [ReadOnly(true)]
        public string Name { get; set; }

        public List<GraphicalEditorElement> ConnectedElements
        {
            //todo: to be implemented
            get { return new List<GraphicalEditorElement>(); }
        }
        public string getHint()
        {
            return "Name: " + VariableName + "\n" +
                   "Type: " + TypeName;
        }

        public string ConnectedTo{get; set;}

        public string Tag { get; set; }

        public string TypeName { get; set; }
        public string VariableName
        {
            get
            {
                return Name;
            }
        }
        public string BindedToVariable
        {
            get
            {
                return ConnectedTo;
            }
        }
        public virtual LDPin DoCreateCopy()
        {
            var result = new LDPin(ParamDirection,Name,"",TypeName);
            CopyParams(ref result);
            return result;
        }

        internal virtual void CopyParams(ref LDPin ACopy)
        {
            CopyParams(ref ACopy, true);
        }

        internal virtual void CopyParams(ref LDPin ACopy, bool connectTo)
        {
            if(connectTo)
                ACopy.ConnectedTo = ConnectedTo;
            ACopy.Name = Name;
            ACopy.Tag = Tag;
        }

        public LDPin DoCreateOutputCopy()
        {
            var result = new LDPin(ParamDirection,Name,"",TypeName);
            CopyParams(ref result, false);
            return result;
        }
    }
}