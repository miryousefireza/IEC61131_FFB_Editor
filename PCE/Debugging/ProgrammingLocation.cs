using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;

namespace DXS.PCE.Debugging
{
	public abstract class ProgrammingLocation
	{
	    protected Body body;
	    public Body Body
	    {
	        get { return body; }
	    }

	    public ProgrammingLocation(Body body)
	    {
	        this.body = body;
	    }

	    public abstract void HitActive(FbdFunctionBlock fbInstance);

	    public abstract void HitInactive();

	    public abstract void RemoveActive_Inacitve();

	    public abstract bool IsEqual(ProgrammingLocation element);

	    public virtual XmlElement StoreTo(XmlDocument parentDoc)
	    {
	        XmlElement plElement = parentDoc.CreateElement("ProgrammingLocation");
            XmlHandler.AddAttribute(parentDoc, plElement, "ElemType",ElemType );
            XmlHandler.AddAttribute(parentDoc, plElement, "PouName", body.PouBase.Name);
            return plElement;
	    }
        public ProgrammingLocation(XmlNode element)
        {
            LoadFrom(element);
        }
        public static ProgrammingLocation LoadFrom(XmlNode element)
        {
            string ElemType = "";
            if (element.Attributes.GetNamedItem("ElemType") != null)
                ElemType = element.Attributes.GetNamedItem("ElemType").Value;
            PouBase pou = BlockDepository.Instance.UserDefinedPous[element.Attributes.GetNamedItem("PouName").Value];

            if (ElemType == "FBDLocation")
            {
                int localId = int.Parse(element.Attributes.GetNamedItem("LocalId").Value);
                BodyFbd bodyFbd =pou.Body as BodyFbd;

                if (bodyFbd != null)
                {
                    FbdElement e = bodyFbd.FBD.getBlock(localId);
                    return new FbdProgrammingLocation(bodyFbd, e);
                }
            }
            else if (ElemType == "SFCLocation")
            {
                int localId = int.Parse(element.Attributes.GetNamedItem("LocalId").Value);
                BodySFC bodySFC = pou.Body as BodySFC;

                if (bodySFC != null)
                {
                    SFCElement e = bodySFC.SFC[localId];
                    return new SfcProgrammingLocation(bodySFC, e);
                }
            }
            else if (ElemType == "LadderLocation")
            {
                int localId = int.Parse(element.Attributes.GetNamedItem("LocalId").Value);
                BodyLD bodyLadder = pou.Body as BodyLD;

                if (bodyLadder != null)
                {
                    if (bodyLadder.Ladder != null)
                    {
                        LadderElement e = bodyLadder.Ladder[localId];
                        return new LadderProgrammingLocation(bodyLadder, e);
                    }
                }
            }
            else if (ElemType == "TextualLocation")
            {
                int lineNumber = int.Parse(element.Attributes.GetNamedItem("STLineNumber").Value);
                BodyTextual bodyTextual = pou.Body as BodyTextual;
                StringList sl = new StringList();
                if (bodyTextual == null)
                    return null;
                sl.Text = bodyTextual.Text;

                return new TextualProgrammingLocation(bodyTextual, lineNumber);
            }
            
            return null;
        }

	    public abstract string ElemType{ get;}
	}

    public class FbdProgrammingLocation : ProgrammingLocation
    {
        public FbdProgrammingLocation(BodyFbd body, FbdElement fbdElement) : base(body)
        {
            this.fbdElement = fbdElement;
        }

        public BodyFbd bodyFbd
        {
            get
            {
                return (BodyFbd) body;
            }
        }

        private readonly FbdElement fbdElement;

        public FbdElement FbdElement
        {
            get { return fbdElement; }
        }

        public override string ElemType
        {
            get { return "FBDLocation"; }
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            fbdElement.HitActive(fbInstance);
        }

        public override void HitInactive()
        {
            fbdElement.HitInactive();
        }

        public override void RemoveActive_Inacitve()
        {
            fbdElement.RemoveActive_Inacitve();
        }

        public override bool IsEqual(ProgrammingLocation element)
        {
            if (!(element is FbdProgrammingLocation) || body != element.Body)
                return false;
            if(((FbdProgrammingLocation)element).FbdElement != FbdElement)
                return false;
            return true;
        }

        public override XmlElement StoreTo(XmlDocument parentDoc)
        {
            XmlElement plElement = base.StoreTo(parentDoc);
            if (fbdElement!=null)
                XmlHandler.AddAttribute(parentDoc, plElement, "LocalId", fbdElement.LocalId.ToString());
            return plElement;
        }
    }
    public class SfcProgrammingLocation : ProgrammingLocation
    {
        private readonly SFCElement sfcElement;

        public SfcProgrammingLocation(Body body, SFCElement sfcElement) : base(body)
        {
            this.sfcElement = sfcElement;
        }

        public BodySFC BodySfc
        {
            get
            {
                return (BodySFC)body;
            }
        }

        public SFCElement SfcElement
        {
            get { return sfcElement; }
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            sfcElement.HitActive(fbInstance);
        }

        public override void HitInactive()
        {
            sfcElement.HitInactive();
        }

        public override void RemoveActive_Inacitve()
        {
            sfcElement.RemoveActive_Inacitve();
        }

        public override bool IsEqual(ProgrammingLocation element)
        {
            if (!(element is SfcProgrammingLocation) || body != element.Body)
                return false;
            if (((SfcProgrammingLocation)element).SfcElement != SfcElement)
                return false;
            return true;
        }

        public override XmlElement StoreTo(XmlDocument parentDoc)
        {
            XmlElement plElement = base.StoreTo(parentDoc);
            XmlHandler.AddAttribute(parentDoc, plElement, "LocalId", sfcElement.LocalId.ToString());
            return plElement;
        }
        public override string ElemType
        {
            get { return "FBDLocation"; }
        }
    }

    public class TextualProgrammingLocation : ProgrammingLocation
    {
        private readonly int lineNumber;
        public TextualProgrammingLocation(BodyTextual body, int lineNumber) : base(body)
        {
            this.lineNumber = lineNumber;
        }

        public BodyTextual BodyTextual
        {
            get
            {
                return (BodyTextual)body;
            }
        }

        public int LineNumber
        {
            get { return lineNumber; }
        }

        public override string ElemType
        {
            get 
            { 
                return "TextualLocation"; 
            }
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            if (BodyTextual.Editor != null)
            {
                ITextualEditor ce = BodyTextual.Editor;
                ce.ApplyCurrentToUI(LineNumber);
            }
        }

        public override void HitInactive()
        {
            if (BodyTextual.Editor != null)
            {
                ITextualEditor ce = BodyTextual.Editor;
                ce.ApplyInactiveToUI(LineNumber,true);
            }
        }

        public override void RemoveActive_Inacitve()
        {
            if (BodyTextual.Editor != null)
            {
                ITextualEditor ce = BodyTextual.Editor;
                ce.RemoveCurrentFromUI();
            }
        }

        public override bool IsEqual(ProgrammingLocation element)
        {
            if (!(element is TextualProgrammingLocation) || body != element.Body)
                return false;
            if (((TextualProgrammingLocation)element).LineNumber != LineNumber)
                return false;
            return true;
        }

        public override XmlElement StoreTo(XmlDocument parentDoc)
        {
            XmlElement parentNode = base.StoreTo(parentDoc);
            XmlHandler.AddAttribute(parentDoc, parentNode , "STLineNumber", lineNumber.ToString());
            return parentNode;
        }
    }

    public class LadderProgrammingLocation : ProgrammingLocation
    {
        private LadderElement ladderElement;

        public LadderProgrammingLocation(Body body, LadderElement ladderElement) : base(body)
        {
            this.ladderElement = ladderElement;
        }

        public LadderElement LadderElement
        {
            get { return ladderElement; }
        }

        public override string ElemType
        {
            get 
            {             
                return "LadderLocation"; 
            } 
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            ladderElement.HitActive(fbInstance);
        }

        public override void HitInactive()
        {
            ladderElement.HitInactive();
        }

        public override void RemoveActive_Inacitve()
        {
            ladderElement.RemoveActive_Inacitve();
        }

        public override bool IsEqual(ProgrammingLocation element)
        {
            if (!(element is LadderProgrammingLocation) || body != element.Body)
                return false;
            if (((LadderProgrammingLocation)element).LadderElement.LocalId != LadderElement.LocalId)
                return false;
            return true;
        }

        public override XmlElement StoreTo(XmlDocument parentDoc)
        {
            XmlElement parentNode = base.StoreTo(parentDoc);
            XmlHandler.AddAttribute(parentDoc, parentNode, "LocalId", ladderElement.LocalId.ToString());
            return parentNode;
        }
    }


}
