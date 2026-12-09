using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class FBDLabel : FBDNonBlockElelemnt
    {
        #region Fields

        private string label;
        
        private bool showFrame;

        #endregion

        #region Constructors

        public FBDLabel(Fbd fbd, GoFbdElement pGoLabel, string pCaption) : base(fbd, pGoLabel)
        {
            outputPin = new FbdOutputPin(ParentFbd, this, "", "");
            label = pCaption;
        }
        [Browsable(false)]

        #endregion

        #region Properties

        public override string Name
        {
            get { return Label; }
            set { Label = value; }
        }

        [Browsable(true)]
        public string Label
        {
            get { return label; }
            set { setLabel(value); }
        }

        [Browsable(false)]
        public GoLabel GoLabel
        {
            get { return (GoLabel) GoFbdElement; }
        }

        [ToBeSaved]
        [Browsable(true)]
        public bool ShowFrame
        {
            get { return showFrame; }
            set
            {
                if (GoFbdElement.GoFbdEditor.LabelIsRefferedByJumps(GoLabel))
                    return;
                GoLabel.ShowFrame = value;
                showFrame = value;
            }
        }

        [Browsable(true)]
        [DisplayName("FontSize")]
        public float FontSizeForPropertyGrid
        {
            get { return FontSize; }
            set { FontSize = (int) value; }
        }

        [Browsable(true)]
        [DisplayName("FontColor")]
        public Color FontColorForProperyGrid
        {
            get
            {
                return FontColor;
            }
            set
            {
                FontColor = value;
            }
        }
        #endregion
        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                               XmlTreeNode relatedNode)
        {
            var result = new List<SearchedProjectItem>();
            if (arg == SearchArg.Tag || arg == SearchArg.All)
            {
                if (!SearchUtil.isEmpty(txt) && ProjectSearcher.isMatch(Name, txt))
                    result.Add(new SearchedFBDNonBlockElelemntItem(relatedNode, this));
            }
            return result;
        }

        private void setLabel(string value)
        {
            if (GoFbdElement!=null&& GoFbdElement.GoFbdEditor!=null&&GoFbdElement.GoFbdEditor.Document!=null)
            GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = true;
//			GoFbdElement.GoFbdEditor.PushAction(new PropertyChangedAction(this, "Label", Label, value));

            label = value;
            if (GoLabel != null)
                GoLabel.Text = value;
            if (GoFbdElement != null && GoFbdElement.GoFbdEditor != null && GoFbdElement.GoFbdEditor.Document != null)
                GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = false;
        }

        public override void CopyTo(GoFbdElement pGoElement)
        {
            base.CopyTo(pGoElement);
            ((FBDLabel)pGoElement.FbdElement).Label = Label;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool HasInputLink()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool HasOutputLink()
        {
            return false;
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            if (elemCollec == null) throw new ArgumentNullException("elemCollec");
            return InputPin != null && InputPin.IsDependentTo(elemCollec);
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            return InputPin != null && InputPin.IsDependentTo(elem);
        }

        public override bool RhsConnectedTo(FbdElement elem)
        {
            return OutputPin != null && OutputPin.RhsConnectedTo(elem);
        }

        public override FbdElement Clone(Fbd newFbd)
        {
            var clone = new FBDLabel(newFbd, null, label);
            CopyTo(clone);
            return clone;
        }

        public override void CopyTo(FbdElement fbdElement)
        {
            base.CopyTo(fbdElement);
            var destLabel =  fbdElement as FBDLabel;
            if(destLabel == null )
                return;
            destLabel.Label = Label;
        }

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                XmlElement newNode = doc.CreateElement("label");
                XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "height", Height.ToString());
                XmlHandler.AddAttribute(doc, newNode, "width", Width.ToString());
                XmlHandler.AddAttribute(doc, newNode, "label", Label);
                XmlHandler.AddAttribute(doc, newNode, "executionOrderId", ExecutionOrderId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "documentation", Documentation);
                Fbd.SavePoint(doc, newNode, Location);
                SaveAppearance(doc, newNode);
                if (newNode != null)
                    parentNode.AppendChild(newNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override string GetPinVariable(FBDPin pin)
        {
            return "";
        }

        public static FBDLabel Load(Fbd fbd, XmlNode Node)
        {
            FBDLabel label;
            if (Node.Attributes.GetNamedItem("label") == null ||
                Node.Attributes.GetNamedItem("label").Value == null)
                return null;
            label = new FBDLabel(fbd, null, Node.Attributes.GetNamedItem("label").Value);
            label.LocalId = int.Parse(Node.Attributes.GetNamedItem("localId").Value);

            if (Node.Attributes.GetNamedItem("width") != null &&
                Node.Attributes.GetNamedItem("width").Value != null)
            {
                label.Width = float.Parse(Node.Attributes.GetNamedItem("width").Value);
            }
            if (Node.Attributes.GetNamedItem("height") != null &&
                Node.Attributes.GetNamedItem("height").Value != null)
            {
                label.Height = float.Parse(Node.Attributes.GetNamedItem("height").Value);
            }
            /*if (Node.Attributes.GetNamedItem("executionOrderId") != null &&
                Node.Attributes.GetNamedItem("executionOrderId").Value != null)
            {
                label.ExecutionOrderId =
                    int.Parse(Node.Attributes.GetNamedItem("executionOrderId").Value);
            }
             */
            if (Node.Attributes.GetNamedItem("documentation") != null &&
                Node.Attributes.GetNamedItem("documentation").Value != null)
            {
                label.Documentation = Node.Attributes.GetNamedItem("documentation").Value;
            }

            #region Load Appearance

            label.LoadAppearance(fbd,Node);

            #endregion

            label.Location = Fbd.LoadPoint(Node.FirstChild);//(PointF)LoadElement(Node.FirstChild);
            PointF pos = label.Location;
            label.Location = pos;
            return label;
        }

        #endregion
    }
}