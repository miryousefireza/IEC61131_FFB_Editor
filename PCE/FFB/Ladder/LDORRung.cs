using System;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFCLD;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// LDOrRung visual element
    /// </summary>
    [Serializable]
    public class LDORRung : LDRung
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public LDORRung(Ladder ladder) : base(ladder)
        {
            Name = "ORRung";
            ElementType = LadderElementType.OrRung;
        }
        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
         
            XmlElement Node;
            Node = doc.CreateElement("ORRung");
            XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            parent.AppendChild(Node);
            return Node;
        
        }

        public override bool Accepts(SFCLDElement AElement)
        {
            bool result;
            if ((AElement is LDContact) || (AElement is LDCoil) || (AElement is LDOR) || (AElement is LDComment) ||
                (AElement is LDFunctionBlock) || (AElement is LDFunction)|| (AElement is LDLabel))
            {
                result = true;
            }
            else
            {
                if (AElement is LDJump)
                    return (!HasJump);
                result = false;
            }
            return result;
        }

        public override bool Accepts(System.Enum elemType)
        {
            if (elemType.Equals(LadderElementType.Contact) || elemType.Equals(LadderElementType.Coil) ||
                elemType.Equals(LadderElementType.OR) || elemType.Equals(LadderElementType.Comment) ||
                elemType.Equals(LadderElementType.FunctionBlock) || elemType.Equals(LadderElementType.Function)
                || elemType.Equals(LadderElementType.Branch)|| elemType.Equals(LadderElementType.Label))
                return true;
            if (elemType.Equals(LadderElementType.Jump))
                return !HasJump;
            return false;
        }
        protected override LadderElement DoCreateCopy()
        {
            LDORRung result;
            result = new LDORRung(ParentLadder);
            return result;
        }
    }
}