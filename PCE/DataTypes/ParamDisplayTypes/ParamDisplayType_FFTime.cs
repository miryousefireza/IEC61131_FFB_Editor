using System;
using System.Collections;
using System.Xml;
using DXS.PCE.Builder;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ElementaryValues;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class ParamDisplayType_FFTime : ParamDisplayType
    {
        private float value;
        public ParamDisplayType_FFTime()
        {
        }

        public ParamDisplayType_FFTime(XmlNode node)
        {
            LoadFrom(node);
        }
        public string getDisplayValue(float pValue)
        {
            TIMEValue timeValue = new TIMEValue(pValue);
            return timeValue.ToString();

        }



        public static ParamDisplayType_FFTime LoadElementFrom(XmlNode parentnode)
        {
            var res = new ParamDisplayType_FFTime(parentnode);
            return res;
        }

        public override ParamDisplayType Clone()
        {
            var clone = new ParamDisplayType_FFTime();
            return clone;
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            return;
        }

        public override void LoadFrom(XmlNode parentnode)
        {
            base.LoadFrom(parentnode);
            return;
        }

        public override string ToString(string value)
        {
            try
            {
                var timeValue = new TIMEValue(float.Parse(value));
                return timeValue.ToString();
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return "";
        }


        public override string ToString(uint value)
        {
            throw new NotImplementedException();
        }

        public override string FromString(string value)
        {
            ExpressionParser expressionParser = BlockDepository.Instance.ExpressionParser;// new ExpressionParser();
            string message;
            Expression expression;

            expressionParser.ParseExpression(null,null, value, out message, out expression);

            if(expression is TIME || expression is Duration)
            {
                TIMEValue timeValue = ((Duration) expression).Value;
                return timeValue.timeValue.ToString();
            }
            return "";

        }

    }
}
