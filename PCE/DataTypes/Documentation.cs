using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents the Documentation for Types,Variables(Comformable with PLCOpen)
    /// </summary>
    [Serializable]
    public class Documentation
    {
        private string document;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="documnet"></param>
        public Documentation(string documnet)
        {
            Document = documnet;
        }

        public string Document
        {
            get { return document; }
            set { document = value; }
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            var docNode = doc.CreateElement("documentation");
            docNode.InnerText = document;
            node.AppendChild(docNode);
        }

        public bool Equals(Documentation doc)
        {
            return document == doc.document;
        }
    }
}