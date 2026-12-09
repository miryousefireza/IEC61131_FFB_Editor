using System;
using System.Drawing;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    internal class SearchedPinUsageItem : SearchedProjectItem, IEquatable<SearchedPinUsageItem>
    {
        private readonly GraphicalEditorElement connectedElem;

        public SearchedPinUsageItem(GraphicalEditorElement elem, XmlTreeNode relatedNode)
            : base(relatedNode, new[] { "Name", "Path", "Type" })
        {
            string path = RelatedNode.FullPath;
            connectedElem = elem;
            if (elem is FBDElementBase)
            {
                string type = "N/A";
                if (connectedElem is FbdOutputPin)
                    type = "setter";
                else if (connectedElem is FbdInputPin)
                    type = "getter";

                values = new[] { connectedElem.ToString(),path,  type};
            }
            else if (elem is LadderElement)
            {
                values = new[] { connectedElem.ToString(), path,  "N/A" };
            }
        }


        public bool Equals(SearchedPinUsageItem searchedPinUsageItem)
        {
            if (searchedPinUsageItem == null) return false;
            if (searchedPinUsageItem.relatedNode != null)
                return
                    Equals(connectedElem, searchedPinUsageItem.connectedElem) &&
                    searchedPinUsageItem.relatedNode.Equals(relatedNode);
            return Equals(connectedElem, searchedPinUsageItem.connectedElem) && relatedNode == null;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj as SearchedPinUsageItem);
        }

        public override int GetHashCode()
        {
            return connectedElem != null ? connectedElem.GetHashCode() : 0;
        }

        public override void showSelf()
        {
            MainManager.Instance.OpenNodeInEditor(relatedNode);
            if (connectedElem is FBDPin)
            {
                var fbdp = connectedElem as FBDPin;
                GoFbdEditorBase editor;
                    if (fbdp.ContainerBlock != null)
                    {
                        GoFunctionFunctionBlockBase father = fbdp.ContainerBlock.GoFunctionFunctionBlockBase;
                        editor = father.GoFbdEditor;
                        editor.Selection.Clear();
                        editor.Selection.Add(father.getPinViewByName(fbdp.Name));
                        editor.Focus();
                        editor.ScrollRectangleToVisible(new RectangleF(father.Location, father.Size));
                    }
                    else
                    {
                        FbdElement c = fbdp.Container;
                        editor = c.GoFbdElement.GoFbdEditor;
                        editor.Selection.Clear();
                        editor.Selection.Add(c.GoFbdElement);
                        editor.Focus();
                        editor.ScrollRectangleToVisible(new RectangleF(c.GoFbdElement.Location, c.GoFbdElement.Size));
                    }
            }
            else if (connectedElem is LDFunctionBlock)
            {
                var ldElement = connectedElem as LDFunctionBlock;
                if (ldElement != null && ldElement.Editor != null)
                {
                    var ladderEditor = (LadderEditor) ldElement.Editor;
                    ladderEditor.BodyLD.DeselectAll();
                    ldElement.Select();
                    ladderEditor.Focus();
                    ladderEditor.RefreshLadder(ladderEditor);
                }
            }
            else
            {
                MainManager.WriteInfo("Pin usage is not a pin or variable or expression.");
            }
        }
    }
}
