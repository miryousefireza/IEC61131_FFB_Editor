using System;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.DataTypes.ParamDisplayTypes;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public class VariableFF : Variable
    {
        private bool rangeCheck;
        private string validRange;


        public VariableFF(VarCollection vc) : base(vc)
        {
        }
      
        public VariableFF(VarCollection parent, string varname, string vartype) : base(parent, varname, vartype)
        {
        }

        [Browsable(false)]
        public string ValidRange
        {
            get { return validRange; }
            set { validRange = value; }
        }

        [Browsable(false)]
        public bool RangeCheck
        {
            get { return rangeCheck; }
            set { rangeCheck = value; }
        }
   
        [Browsable(false)]
        public override ParameterModel Model
        {
            get
            {
                return model;
            }
            set
            {
                model = value;
            }
        }

        //[Browsable(false)]
        //public override uint RelativeIndex
        //{
        //    get
        //    {
        //        return relativeIndex;
        //    }
        //    set { relativeIndex = value; }
        //}
        //[Browsable(false)]
        //public override uint RelativeIndex
        //{
        //    get { return relativeIndex; }
        //    set { relativeIndex = value; }
        //}

        protected override void LoadXmlNodeAttributes(XmlNode parent)
        {
            try
            {
                // TODO: DDITEMID 
                if (parent == null)
                    return;
                base.LoadXmlNodeAttributes(parent);
                
                var xmlModel = parent.Attributes.GetNamedItem("model");
                if (xmlModel != null && !string.IsNullOrEmpty(xmlModel.Value))
                {
                    Model =
                        (ParameterModel)
                        System.Enum.Parse(typeof (ParameterModel), xmlModel.Value);
                }
                var xmlRelativeIndex = parent.Attributes.GetNamedItem("relativeIndex");
                if (xmlRelativeIndex != null)
                {
                    try
                    {
                        RelativeIndex = uint.Parse(xmlRelativeIndex.Value);
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError("LoadRelativeIndex",e);
                    }
                }
                var xmlValidRange = parent.Attributes.GetNamedItem("validRange");
                if (xmlValidRange != null)
                {
                    ValidRange = xmlValidRange.Value;
                }
                var xmlReadOnly = parent.Attributes.GetNamedItem("readOnly");
                if (xmlReadOnly != null)
                {
                    ReadOnly = bool.Parse(xmlReadOnly.Value);
                }
                var xmlRangeCheck = parent.Attributes.GetNamedItem("rangeCheck");
                if (xmlRangeCheck != null)
                {
                    RangeCheck = bool.Parse(xmlRangeCheck.Value);
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
        [Browsable(false)]
        public override bool Modified
        {
            get
            {
                if (this.VarClass != VariableClass.Input  )
                    return base.Modified;
                if (this.Name == "ENI" )
                    return false;
                if (VariableManager == null || (VariableManager.ContainerFBInstance == null) || VariableManager.ContainerFBInstance.RelatedBlock == null )
                    return base.Modified;
                try
                {
                    var fbdInputPin = VariableManager.ContainerFBInstance.RelatedBlock.getPinByName(Name) as FFB.FBD.Control.FbdInputPin;

                    var relatedVariable = VariableManager.ContainerFBInstance.RelatedBlock.getPinByName(Name);
                    if (fbdInputPin != null && fbdInputPin.InputLink != null && fbdInputPin.InputLink.SourceConnection != null && fbdInputPin.InputLink.SourceConnection.Container is FFB.FBD.Control.FBDInputExpression)
                    {
                        var cont = (FFB.FBD.Control.FBDInputExpression)fbdInputPin.InputLink.SourceConnection.Container;
                        if (cont.ResultExpression != null && cont.ResultExpression is Builder.Parser.ParseElements.Constant)
                        {
                            if (relatedVariable.BlockRefrencePin.Container.ParentBody is FFD.BodyFFD)
                                return true;
                            else return false;
                        }
                    }
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                return base.Modified;
            }
            set { base.Modified = value; }
        }

        public override void Import(VariableBase source)
        {
            base.Import(source);
            if (!(source is VariableFF))
                return;
            var src = source as VariableFF;
            Model = src.Model;
            ValidRange = src.ValidRange;
            if (source.ParamDisplayType != null)
                ParamDisplayType = src.ParamDisplayType.Clone();
            RangeCheck = src.RangeCheck;
            ReadOnly = src.ReadOnly;
            //setId(src.getId(false));
        }

        protected override void AddXMLNodeAttributes(XmlDocument doc, XmlElement varNode)
        {
            base.AddXMLNodeAttributes(doc, varNode);
            varNode = XmlHandler.AddAttribute(doc, varNode, "validRange", ValidRange);
            XmlHandler.AddAttribute(doc, varNode, "relativeIndex", RelativeIndex.ToString());
            XmlHandler.AddAttribute(doc, varNode, "readOnly", ReadOnly.ToString());
            XmlHandler.AddAttribute(doc, varNode, "rangeCheck", RangeCheck.ToString());
        }

        public override VariableBase Clone(VarCollection parent)
        {
            Variable result = new VariableFF(parent);
            result.Import(this);
            return result;
        }

        public override bool Equals(Variable variable)
        {
            if (!base.Equals(variable))
            {
                return false;
            }
//            if (RangeCheck != variableFF.RangeCheck)
//            {
//                return false;
//            }
//            if (ValidRange != variableFF.ValidRange)
//            {
//                return false;
//            }
            return true;
        }
    

    }
}
