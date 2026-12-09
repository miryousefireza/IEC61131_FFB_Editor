using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Interfaces;

namespace DXS.PCE.FFB.SFCLD
{
    [Serializable]
    public abstract class BodySFCLD : Body
    {
        public abstract bool ElemNameExists(string pElemName, SFCLDElement ignoreElement);

        public abstract bool ElemNameExists(string pElemName, SFCLDElement ignoreElement,
                                            SFCLDElementCollection otherLDElementCollection);

        public abstract bool ElemNameExists(string pElemName, SFCLDElement ignoreElement,
                                            List<string> otherNewNames);


        public BodySFCLD(BodyContainer pParent)
            : base(pParent)
        {
        }

        public BodySFCLD(XmlNode parentXMLNode, BodyContainer pParent, PouBase pouBase)
            : base(parentXMLNode, pParent, pouBase)
        {
        }

        public string getNewElemName(string strPrefix)
        {
            SFCLDElement elem = null;
            return getNewElemName(strPrefix, elem, new List<string>());
        }

        public string getNewElemName(string strPrefix, SFCLDElementCollection OtherExistingElementsCollection)
        {
            return getNewElemName(strPrefix, null, OtherExistingElementsCollection);
        }

        public string getNewElemName(string strPrefix, SFCLDElement ignoreElement,
                                     SFCLDElementCollection OtherExistingElementsCollection)
        {
            if (!(ElemNameExists(strPrefix, ignoreElement, OtherExistingElementsCollection)) &&
                (strPrefix.ToLower() != "true")
                && (strPrefix.ToLower() != "false"))

                return strPrefix;
            strPrefix = Regex.Replace(strPrefix, @"[0-9]", "");
            int w = 1;
            string wstr = (w < 10) ? "0" + w : "" + w;
            while (ElemNameExists(strPrefix + wstr, ignoreElement, OtherExistingElementsCollection))
            {
                w++;
                wstr = (w < 10) ? "0" + w : "" + w;
            }
            return strPrefix + wstr;
        }

        public string getNewElemName(string strPrefix, SFCLDElement ignoreElement,List<string> otherExistingNames)
        {
            if (!(ElemNameExists(strPrefix, ignoreElement, otherExistingNames)) &&
                (strPrefix.ToLower() != "true")
                && (strPrefix.ToLower() != "false"))

                return strPrefix;
            strPrefix = Regex.Replace(strPrefix, @"[0-9]", "");
            int w = 1;
            string wstr = (w < 10) ? "0" + w : "" + w;
            while (ElemNameExists(strPrefix + wstr, ignoreElement, otherExistingNames))
            {
                w++;
                wstr = (w < 10) ? "0" + w : "" + w;
            }
            return strPrefix + wstr;
        }

        public string getNewElemName(string strPrefix, SFCLDElement ignoreElement)
        {
            if (!(ElemNameExists(strPrefix, ignoreElement)) && (strPrefix.ToLower() != "true")
                && (strPrefix.ToLower() != "false"))
                return strPrefix;
            strPrefix = Regex.Replace(strPrefix, @"[0-9]", "");
            int w = 1;
            string wstr = (w < 10) ? "0" + w : "" + w;
            while (ElemNameExists(strPrefix + wstr, ignoreElement))
            {
                w++;
                wstr = (w < 10) ? "0" + w : "" + w;
            }
            return strPrefix + wstr;
        }

    }
}