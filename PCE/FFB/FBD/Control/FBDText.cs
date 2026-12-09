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
    public class FBDText : FBDNonBlockElelemnt
    {
        private string text;

        private bool showFrame = false;

        public FBDText(Fbd fbd, GoFbdElement pGoText, string pCaption)
            : base(fbd, pGoText)
        {
            outputPin = new FbdOutputPin(ParentFbd, this, "", "");
            text = pCaption;
        }

        [Browsable(false)]
        public override string Name
        {
            get { return Text; }
            set { Text = value; }
        }


        [Browsable(true)]
        [ToBeSaved]
        public string Text
        {
            get { return text; }
            set { setText(value); }
        }

        [Browsable(false)]
        public GoFbdText GoText
        {
            get { return (GoFbdText) GoFbdElement; }
        }

        [Browsable(true)]
        [ToBeSaved]
        public bool ShowFrame
        {
            get { return showFrame; }
            set
            {
                GoText.ShowFrame = value;
                showFrame = value;
            }
        }

        [Browsable(true)]
        [DisplayName("FontSize")]
        public float FontSizeForPropertyGrid
        {
            get { return FontSize; }
            set
            {
                FontSize = (int) value;
                UpdateUI();
            }
        }

        [Browsable(true)]
        [DisplayName("FontColor")]
        public Color FontColorForProperyGrid
        {
            get { return FontColor; }
            set
            {
                FontColor = value;
                UpdateUI();
            }
        }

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

        private void setText(string value)
        {
            try
            {
                GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = true;
                //			GoFbdElement.GoFbdEditor.PushAction(new PropertyChangedAction(this, "Text", Text, value));

                text = value;
                if (GoText != null)
                    GoText.Text = value;
                GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void CopyTo(GoFbdElement pGoElement)
        {
            base.CopyTo(pGoElement);
            ((FBDText) pGoElement.FbdElement).Text = Text;
            ((FBDText) pGoElement.FbdElement).ShowFrame = ShowFrame;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            return "";
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            return "";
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

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                var newNode = doc.CreateElement("text");
                XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "height", Height.ToString());
                XmlHandler.AddAttribute(doc, newNode, "width", Width.ToString());
                XmlHandler.AddAttribute(doc, newNode, "text", Text);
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

        public static FBDText Load(Fbd fbd, XmlNode Node)
        {
            if (Node.Attributes.GetNamedItem("text") == null ||
                Node.Attributes.GetNamedItem("text").Value == null)
                return null;
            var fbdText = new FBDText(fbd, null, Node.Attributes.GetNamedItem("text").Value);
            fbdText.LocalId = int.Parse(Node.Attributes.GetNamedItem("localId").Value);

            if (Node.Attributes.GetNamedItem("width") != null &&
                Node.Attributes.GetNamedItem("width").Value != null)
            {
                fbdText.Width = float.Parse(Node.Attributes.GetNamedItem("width").Value);
            }
            if (Node.Attributes.GetNamedItem("height") != null &&
                Node.Attributes.GetNamedItem("height").Value != null)
            {
                fbdText.Height = float.Parse(Node.Attributes.GetNamedItem("height").Value);
            }
            /*
             if (Node.Attributes.GetNamedItem("executionOrderId") != null &&
                 Node.Attributes.GetNamedItem("executionOrderId").Value != null)
             {
                 fbdText.ExecutionOrderId =
                     int.Parse(Node.Attributes.GetNamedItem("executionOrderId").Value);
             }
             */
            if (Node.Attributes.GetNamedItem("documentation") != null &&
                Node.Attributes.GetNamedItem("documentation").Value != null)
            {
                fbdText.Documentation = Node.Attributes.GetNamedItem("documentation").Value;
            }

            #region Load Appearance

            fbdText.LoadAppearance(fbd, Node);

            #endregion

            fbdText.Location = Fbd.LoadPoint(Node.FirstChild); //(PointF)LoadElement(Node.FirstChild);
            PointF pos = fbdText.Location;
            fbdText.Location = pos;
            return fbdText;
        }

        #endregion

        public override FbdElement Clone(Fbd newFbd)
        {
            var clone = new FBDText(newFbd, null, text);
            CopyTo(clone);
            return clone;
        }

        public override void CopyTo(FbdElement fbdElement)
        {
            base.CopyTo(fbdElement);
            var destFbdText = fbdElement as FBDText;
            if(destFbdText == null)
                return;
            destFbdText.text = text;
            destFbdText.showFrame = showFrame;
        }

    }
}