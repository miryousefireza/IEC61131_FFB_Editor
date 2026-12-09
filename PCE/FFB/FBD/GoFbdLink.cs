#region Using directives

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using Northwoods.Go;

#endregion

namespace DXS.PCE.FFB.FBD
{
    public enum LinkShape
    {
        Horizental,
        Vertical,
        None
    }

    [Serializable]
    public class GoFbdLink : GoLink, IGoFBDVisualElement
    {
        private PointF contextPopupPoint;
        private FbdLink fbdLink;
        [NonSerialized] private GoFbdEditorBase goFBDEditor;


        public GoFbdLink()
        {
            Style = GoStrokeStyle.RoundedLineWithJumpOvers;
            Reshapable = true;
            HighlightWhenSelected = false;
            Pen = new Pen(Color.Black, 2);
            Brush = Brushes.Black;
            ToArrow = true;
            //AvoidsNodes = true;
            goFBDEditor = null;
            Orthogonal = true;
            AdjustingStyle = GoLinkAdjustingStyle.End;
            DraggableOrthogonalSegments = true;

        }

        public void UpdateColor()
        {
            if (FbdLink!=null&& FbdLink.IsPubsSubs)
            {
                BrushMidColor = System.Drawing.Color.SaddleBrown;
                BrushColor = System.Drawing.Color.SaddleBrown;
                PenColor = System.Drawing.Color.SaddleBrown;
            }
            else
            {
                BrushColor = System.Drawing.Color.Black;
            }
        }

        public uint OccuranceNo { get; set; }

        public FBDElementBase FbdElementBase
        {
            get { return FbdLink; }
            set
            {
                if (value is FbdLink)
                    fbdLink = (FbdLink) value;
            }
        }

        public void PreDispose()
        {
            goFBDEditor = null;
            if (fbdLink != null)
            {
                fbdLink.PreDispose();
                fbdLink.Detach();
            }

        }

        public FbdOutputPin SourcePin
        {
            get
            {
                if (FromNode == null)
                    return null;
                return ((GoFbdElement) FromNode).GetOutputPinConnectedToLink(this);
            }
        }

        public FbdInputPin DestPin
        {
            get
            {
                if (ToNode == null)
                    return null;
                return ((GoFbdElement) ToNode).GetInputPinConnectedToLink(this);
            }
        }

        public FbdLink FbdLink
        {
            get { return fbdLink; }
            set { fbdLink = value; }
        }

        public List<bool> IsVertical
        {
            get
            {
                var res = new List<bool>();
                for (int i = 0; i < PointsCount - 1; i++)
                {
                    bool isVert = GetPoint(i).Y - GetPoint(i).Y != 0;
                    res.Add(isVert);
                }
                return res;
            }
        }

        #region IGoFBDVisualElement Members

        public GoFbdEditorBase GoFbdEditor
        {
            get { return goFBDEditor; }
            set { goFBDEditor = value; }
        }

        #endregion

        public override GoObject CopyObject(GoCopyDictionary env)
        {
            try
            {
                if (GoFbdEditor == null)
                    GoFbdEditor = GoFbdEditorBase.pasteEditor;
                var goCopyDictionary = new GoCopyDictionary();
                //goCopyDictionary.Add(); 
                var gs = (GoStroke) base.CopyObject(goCopyDictionary);

                var copy = new GoFbdLink();
                copy.ClearPoints();
                foreach (PointF f in gs.CopyPointsArray())
                {
                    copy.AddPoint(f);
                }
                copy.goFBDEditor = GoFbdEditor;

                var outputPin = (fbdLink != null)?fbdLink.SourceConnection:null;
                GoFbdElement source = null;
                var srckey = (outputPin != null && outputPin.Container != null) ? SearchByLocalIdInClipboard(env, outputPin.Container.LocalId) : null;
                if (srckey != null)
                    source = (GoFbdElement)env[srckey];

                var inputPin = (fbdLink != null)?fbdLink.DestinationConnection:null;
                GoFbdElement dest = null;
                var destkey = (inputPin != null && inputPin.Container != null) ? SearchByLocalIdInClipboard(env, inputPin.Container.LocalId) : null;
                if (destkey != null)
                    dest = (GoFbdElement)env[destkey];

                if (env.Count <= 1)
                    //as a copied object, this 'copy' is invalid, but as a link just being created, it's valid
                    return (GoFbdEditor != null && GoFbdEditor.State == GraphicalEditorState.Pasting)?null:copy;

                if (!copy.UpdateSourceDest(outputPin, inputPin, source, dest))
                    return null;
                env.Add(this, copy);

                var diff = new List<PointF>();
                int w = 0;
                copy.fbdLink.RelativeLinkPoints.Clear();
                foreach (PointF linkPoint in this.fbdLink.RelativeLinkPoints)
                {
//                    var diffP = new PointF(copy.fbdLink.RelativeLinkPoints[w].X-linkPoint.X,copy.FbdLink.RelativeLinkPoints[w].Y-linkPoint.Y);
  //                  diff.Add(diffP);
                    copy.fbdLink.RelativeLinkPoints.Add(new PointF(linkPoint.X, linkPoint.Y));
                    w++;
//                    MainManager .WriteInfo("Point "+w+":X="+diffP.X+",Y="+diffP.Y+"\r\n");
                }
                
                return copy;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public bool UpdateSourceDest(FbdOutputPin outputPin, FbdInputPin inputPin, GoFbdElement source, GoFbdElement dest)
        {
            try
            {
                if (source != null)
                    FromPort = source.GetOutputPort(outputPin.Name);

                if (dest != null)
                    ToPort = dest.GetInputPort(inputPin.Name);

                if (FromPort == null || ToPort == null)
                    return false;

                var copiedFbdLink = new FbdLink(GoFbdEditor!=null? GoFbdEditor.Fbd:null, this);
                fbdLink = copiedFbdLink;
                //var relativePoints = new List<PointF>();
                //foreach (PointF f in fbdLink.RelativeLinkPoints)
                //{
                //    var relativePoint = new PointF(f.X - fbdLink.GoFbdLink.Left, f.Y - fbdLink.GoFbdLink.Top);
                //    relativePoints.Add(relativePoint);
                //}
                //ClearPoints();
                //foreach (PointF f in CopyPointsArray())
                //{
                //    AddPoint(f);
                //}
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }

        private static GoFbdElement SearchByLocalIdInClipboard(GoCopyDictionary env, int localId)
        {
            foreach (object o in env.Keys)
            {
                if (o is GoFbdElement)
                {
                    if (((GoFbdElement) o).FbdElement.LocalId == localId)
                    {
                        return (GoFbdElement) o;
                    }
                }
            }
            return null;
        }

        //protected override void OnBoundsChanged(RectangleF old)
        //{
        //    base.OnBoundsChanged(old);
        //}
        public void UpdateFbdLinkPoints()
        {
            fbdLink.ImportSourcePath(this);
        }

        public override void CalculateStroke()
        {
            base.CalculateStroke();

            if (PointsCount == 0 && fbdLink != null)
            {
                SetPoints(fbdLink.RelativeLinkPoints.ToArray());
            }
        }

        public override void OnGotSelection(GoSelection sel)
        {
            Color color = sel.First == this ? sel.View.PrimarySelectionColor : sel.View.SecondarySelectionColor;
            Pen = new Pen(color, 2);
            base.OnGotSelection(sel);
        }

        public override void OnLostSelection(GoSelection sel)
        {
            Pen = new Pen(Color.Black, 2);
            base.OnLostSelection(sel);
        }

        public override void UpdateRoute()
        {
            base.UpdateRoute();
            if (fbdLink != null)
            {
                fbdLink.ImportSourcePath(this);
            }
        }

        public bool ArePointsMergable(PointF p1, PointF p2,out LinkShape mergeType)
        {
            // In similar X and have a ignorable Y diffrence
            if (p1.X.Equals(p2.X) && Math.Abs(p1.Y - p2.Y) < goFBDEditor.MinPointDistance)
            {
                mergeType = LinkShape.Vertical;
                return true;
            }
            // In similar Y and have a ignorable X diffrence
            if (p1.Y.Equals(p2.Y) && Math.Abs(p1.X - p2.X) < goFBDEditor.MinPointDistance)
            {
                mergeType = LinkShape.Horizental;
                return true;
            }
            mergeType = LinkShape.None;
            return false;
        }

        private void Normalize()
        {
            for (int i = PointsCount - 2; i >= 0; i--)
            {
                var Point = GetPoint(i);
                var nextPoint = GetPoint(i + 1);
                if ((Point.X - nextPoint.X) < 1)
                    Point.X = nextPoint.X;
                if ((Point.Y - nextPoint.Y) < 1)
                    Point.Y = nextPoint.Y;
            }
            while (true)
            {
                if (!RemoveMergableAdjacentPoints())
                    break;
            }

            //for (int i = 0; i < PointsCount - 1; i++)
            //{
            //    var Point = GetPoint(i);
            //    var nextPoint = GetPoint(i + 1);
            //    if (i >= 2 && i < PointsCount - 2 && ArePointsMergable(Point, nextPoint))
            //    {
            //        RemovePoint(i + 2);
            //        if (i<PointsCount -4 )
            //        {
            //            RemoveMidPointIfFeasible(i);
            //        }
            //    }
            //}
            //for (int i = 2; i < PointsCount - 4; i++)
            //{

            //    RemoveMidPointIfFeasible(i);
            //}
        }

        private bool RemoveMergableAdjacentPoints()        
        {
            for (int i = PointsCount - 3; i >= 2; i--)
            {
                var Point = GetPoint(i);
                var prevPoint = GetPoint(i - 1);
                {
                    LinkShape mergeType; 
                    if (ArePointsMergable(Point, prevPoint,out mergeType))
                    {
                            if (i-2>1 && i+1<PointsCount-2)
                            {
                                var preprevPoint = GetPoint(i - 2);
                                var nextNextPoint = GetPoint(i + 1);
                                if (mergeType == LinkShape.Horizental)
                                {
                                    preprevPoint.X = nextNextPoint.X;
                                }
                                else
                                {
                                    preprevPoint.Y = nextNextPoint.Y;
                                }
                                SetPoint(i - 2, preprevPoint);
                                SetPoint(i + 1, nextNextPoint);
                            }
                        RemovePoint(i);
                        RemovePoint(i - 1);
                        return true;
                    }
                }
            }
            this.UpdateRoute();
            
            return false;
        }

        private void RemoveMidPointIfFeasible(int firstPointIndex)
        {
            // A---------------B--------------C
            //          or
            //          A
            //          |
            //          |
            //          B
            //          |
            //          |
            //          C
            if (firstPointIndex + 2 < PointsCount - 1)
                return;

            var pointA = GetPoint(firstPointIndex);
            var pointB = GetPoint(firstPointIndex + 1);
            var pointC = GetPoint(firstPointIndex + 2);
            if (pointA.X == pointB.X && pointB.X == pointC.X ||
                pointA.Y == pointB.Y && pointB.Y == pointC.Y)
            {
                RemovePoint(firstPointIndex + 1);
            }
        }

        public override void DoResize(GoView view, RectangleF origRect, PointF newPoint, int whichHandle,
                                      GoInputState evttype, SizeF min, SizeF max)
        {
            int index = whichHandle - 1000000 - LastHandle;
            if (index < 2)
                return;
            base.DoResize(view, origRect, newPoint, whichHandle, evttype, min, max);

            if (evttype != GoInputState.Finish)
                return;
            //   if (index < PointsCount - 3)
            //   {
            //       var nextPoint = GetPoint(index + 1);
            //       var twoNextPoint = GetPoint(index + 2);
            //       if (ArePointsMergable(nextPoint, twoNextPoint))
            //       {
            //           RemovePoint(index + 2);
            ////           RemovePoint(index + 1);
            //       }
            //   }
            //if (index > 2)
            //{
            //    var point = GetPoint(index);
            //    var prePoint = GetPoint(index - 1);
            //    if (ArePointsMergable(point, prePoint))
            //    {
            //        RemovePoint(index);
            //        RemovePoint(index - 1);
            //    }
            //}
            Normalize();
            //  base.DoResize(view,origRect,newPoint,whichHandle,evttype,min,max);
        }


        public int getCorrespondingPartialLineIndex(PointF pointF)
        {
            for (int i = 0; i < PointsCount - 1; i++)
            {
                var p0 = GetPoint(i);
                var p1 = GetPoint(i + 1);
                PointF firstPoint;
                PointF secondPoint;
                if (IsVertical[i] && (p0.X < p1.X) || !IsVertical[i] && p0.Y < p1.Y)
                {
                    firstPoint = p0;
                    secondPoint = p1;
                }
                else
                {
                    firstPoint = p0;
                    secondPoint = p1;
                }

                RectangleF rectangleF;
                if (IsVertical[i])
                    rectangleF = new RectangleF(new PointF(firstPoint.X - GoFbdEditor.MinPointDistance, firstPoint.Y),
                                                new SizeF(GoFbdEditor.MinPointDistance*2, secondPoint.Y - firstPoint.Y));
                else
                    rectangleF = new RectangleF(new PointF(firstPoint.X, firstPoint.Y - GoFbdEditor.MinPointDistance),
                                                new SizeF(secondPoint.X - firstPoint.X, GoFbdEditor.MinPointDistance*2));
                if (rectangleF.Contains(pointF))
                    return i;
            }
            return -1;
        }

        public override void AddSelectionHandles(GoSelection sel, GoObject selectedObj)
        {
            try
            {
                RemoveSelectionHandles(sel);
                //AddHandleToPoint(GetPoint(1), GoHandleStyle.Diamond, sel, selectedObj, RelinkableFromHandle, 1);
                //AddHandleToPoint(GetPoint(2), GoHandleStyle.Rectangle, sel, selectedObj, 0, 2);
                for (int i = 2; i < PointsCount - 3; i++)
                {
                    var middlePoint = new PointF((GetPoint(i).X + GetPoint(i + 1).X)/2,
                                                 (GetPoint(i).Y + GetPoint(i + 1).Y)/2);
                    AddHandleToPoint(middlePoint, GoHandleStyle.None, sel, selectedObj, i + LastHandle + 1000000, i);
                    AddHandleToPoint(GetPoint(i + 1), GoHandleStyle.Rectangle, sel, selectedObj, 0, i + 1);
                }
                if(PointsCount>1)
                AddHandleToPoint(GetPoint(PointsCount - 1), GoHandleStyle.Diamond, sel, selectedObj, RelinkableToHandle,
                                 PointsCount - 1);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void AddHandleToPoint(PointF point, GoHandleStyle style, GoSelection sel, GoObject selectedObj,
                                      int handleId, int index)
        {
            try
            {
                Color color = sel.First == selectedObj
                                  ? sel.View.PrimarySelectionColor
                                  : sel.View.SecondarySelectionColor;
                var handle = new GoHandle {Size = sel.View.ResizeHandleSize};
                if (style == GoHandleStyle.Diamond)
                {
                    handle.Width = handle.Width*4/3;
                    handle.Height = handle.Height*4/3;
                }
                handle.HandleID = handleId;
                handle.Brush = new SolidBrush(color);
                handle.Style = style;
                if (handleId > 1000000)
                {
                    bool isVert = GetPoint(index).Y - point.Y != 0;
                    handle.CursorName = isVert ? "col-resize" : "row-resize";
                    if (isVert)
                        handle.Height = Math.Abs(GetPoint(index).Y - GetPoint(index + 1).Y);
                    else
                        handle.Width = Math.Abs(GetPoint(index).X - GetPoint(index + 1).X);
                }
                handle.Position = new PointF(point.X - handle.Width/2, point.Y - handle.Height/2);
                handle.SelectedObject = selectedObj;
                sel.AddHandle(selectedObj, handle);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void AddPoint_OnClick(object sender, EventArgs e)
        {
            try
            {
                var pnt = new PointF(contextPopupPoint.X, contextPopupPoint.Y);
                int index = GetSegmentNearPoint(pnt);
                if (index < 0)
                    return;
                bool isVert = GetPoint(index).Y - GetPoint(index + 1).Y != 0;
                if (isVert)
                    pnt.X = GetPoint(index + 1).X;
                else
                    pnt.Y = GetPoint(index + 1).Y;
                InsertPoint(index + 1, pnt);
                InsertPoint(index + 1, pnt);
                AddSelectionHandles(goFBDEditor.Selection, this);
            }
            catch (Exception e1)
            {
                MainManager.WriteError(e1);
            }
        }

        public override bool OnContextClick(GoInputEventArgs evt, GoView view)
        {
            try
            {
                var viewPoint = new Point(evt.MouseEventArgs.X, evt.MouseEventArgs.Y);
                var partLineIndex = getCorrespondingPartialLineIndex(viewPoint);
                if (partLineIndex >= 0 && (partLineIndex <= 1 || partLineIndex >= PointsCount - 3))
                    return base.OnContextClick(evt, View);
                contextPopupPoint = view.ConvertViewToDoc(viewPoint);
                var contextMenu1 = new GoContextMenu(view);
                var addPoint = new MenuItem {Text = "&Add Point"};
                addPoint.Click += AddPoint_OnClick;
                contextMenu1.MenuItems.AddRange(new[] {addPoint});
                contextMenu1.Show(view, new Point(evt.MouseEventArgs.X, evt.MouseEventArgs.Y));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return base.OnContextClick(evt, view);
        }

        internal static PointF getRelativePoint(PointF absolutePoint)
        {
            //    var res = new PointF(absolutePoint.X + Left, absolutePoint.Y + Left);
            return absolutePoint; // res;
        }

        public override string GetToolTip(GoView view)
        {            
            if (FbdLink==null || FbdLink.ConnectedLHSPin==null)
                return "";
            return FbdLink.ConnectedLHSPin.HasStatusError ? "Status: " + FbdLink.ConnectedLHSPin.MonitoringStatusStr : "";
        }

        public void LinkResetRoutClicked(object sender, EventArgs e)
        {
            ResetPath();
        }

        public override GoContextMenu GetContextMenu(GoView view)
        {
            var res = /*new GoContextMenu(view);//*/base.GetContextMenu(view);
            //var resetRouteItem = new MenuItem("Reset Rout", LinkResetRoutClicked);
            //res.MenuItems.Add(resetRouteItem);
            return res;
        }
    }
}
