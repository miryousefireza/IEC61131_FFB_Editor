using System;
using System.Linq;
using System.Xml;
using DXS.PCE.DataTypes.ParamDisplayTypes;
using Microsoft.Office.Interop.Excel;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    internal sealed class VariableParameter : VariableFF
    {
        //        public static List<Parameter> testparams = new List<Parameter>();
        // todo: must be deleted if everything was good

        //private readonly Parameter parameter; // this is omited because of the backward compatibility for saving and loading projects
        /*public Parameter Parameter
        {
            get { return parameter; }
        }*/

        public VariableParameter(VarCollection parent, Parameter parameter)
            : base(parent, null, GetTypeName(parameter))
        {
            StorageType = ParameterStorageType.None;
            // todo: Kambiz, pls add display type information here (for each element)
            //
        }

        private VariableParameter(VarCollection parent, string name, string type, uint relativeIndex,
                                  ParameterModel model, int size, bool readOnly)
            : base(parent)
        {
            RelativeIndex = relativeIndex;
            Name = name;
            TypeName = type;
            Model = model;
            ReadOnly = readOnly;
            Size = size;
        }

        public override VariableBase Clone(VarCollection parent)
        {
            var variableParameter = new VariableParameter(parent, Name, TypeName, RelativeIndex, Model, Size, ReadOnly);
            if (InitialValueObj != null)
                variableParameter.InitialValueObj = (Value)InitialValueObj.Clone();
            else variableParameter.InitialValue = InitialValue.ToString();
            variableParameter.Import(this);
            return variableParameter;
        }

        private static string GetTypeName(Parameter param)
        {
            var xdoc = new XmlDocument();
            return "";


        }

        /*private static void Test(Parameter param, DataType dt) // todo: must be deleted if everything was good
        {
            foreach (var element in param.Elements)
            {
                if ((dt.BaseType) is Struct && dt.getFieldByName(element.Label) == null)
                    testparams.Add(param);
            }
        }*/

    }
}
