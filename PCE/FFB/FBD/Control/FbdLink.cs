using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
#if !HIST
using DXS.FieldBus.Foundation;
#endif
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class FbdLink : FBDElementBase//, IOfflineDownloadItem
    {
        #region Fields

        private FbdOutputPin sourceConnection;
        private FbdInputPin destinationConnection;
        private string formalParameter;
        private GoFbdLink goFbdLink;
        protected List<PointF> oldSourcePath;
        private int refLocalId = -1;
        private PointF relativePosition;
        protected List<PointF> relativelinkPoints;
        private double startTime;
        private int startPointIndex;
        private int endPointIndex;
        
        
        

        private double startTime1;

        [NonSerialized]
        private Fbd fbd;

        #endregion

        #region Properties

        public string LinkType
        {
            get { return "Link Type"; }

        }

        public Fbd FBD
        {
            get
            {
                return fbd;
            }
        }

        public int LinkLocalId { get; set; }
    
        public int EndPointIndex
        {
            get { return endPointIndex; }
        }

        public int StartPointIndex
        {
            get { return startPointIndex; }
        }

        public FbdElement ConnectedLHSBlock
        {
            get { return ConnectedBlocks(ConnectedLHSPin); }
        }

        public double StartTime
        {
            get { return startTime; }
            set { startTime = value; }
        }

        public double StartTime1
        {
            get { return startTime1; }
            set { startTime1 = value; }
        }
        public int SourceLocalId
        {
            get; set;
        }
        public int DestLocalId
        {
            get; set;

        }

       
        public FbdOutputPin SourceConnection
        {
            get
            {
                if (sourceConnection == null && ParentFbd!=null)
                {
                    var sourcBlock = ParentFbd.getBlock(SourceLocalId) as FbdFunctionFunctionBlockBase;
                    if (sourcBlock != null)
                        sourceConnection = sourcBlock.getPinByName(FormalParameter) as FbdOutputPin;
                }
                return sourceConnection;
            }
            set
            {
                if (destinationConnection == null && ParentFbd!=null)
                {
                    var destBlock = ParentFbd.getBlock(DestLocalId) as FbdFunctionFunctionBlockBase;
                    if (destBlock != null)
                        destinationConnection = destBlock.getPinByName(FormalParameter) as FbdInputPin;
                }
                sourceConnection = value;
                if (sourceConnection != null)
                {
                    formalParameter = sourceConnection.Name;
                    if (sourceConnection.ContainerBlock!=null)
                        refLocalId = sourceConnection.ContainerBlock.LocalId;
                    if (sourceConnection.ContainerBlock!=null)
                        SourceLocalId = sourceConnection.ContainerBlock.LocalId;
                    if (sourceConnection.OutputLinks!=null && !sourceConnection.OutputLinks.Contains(this))
                        sourceConnection.OutputLinks.Add(this);
                }

            }
        }

        public FbdInputPin DestinationConnection
        {
            get
            {
                if (destinationConnection == null && ParentFbd!=null)
                {
                    var destBlk = ParentFbd.getBlock(DestLocalId) as FbdFunctionFunctionBlockBase;
                    if (destBlk != null)
                    {
                        destinationConnection = destBlk.getPinByName(DestParameterName) as FbdInputPin;
                    }
                }
                return destinationConnection;
            }
            set
            {
                destinationConnection = value;
                if (value == null)
                    return;
                if (destinationConnection.ContainerBlock != null)
                {
                    DestLocalId = destinationConnection.ContainerBlock.LocalId;
                }
                if (destinationConnection != null)
                {
                    DestParameterName = destinationConnection.Name;
                    destinationConnection.InputLink = this;
                }
            }
        }
        public PointF RelativePosition
        {
            get { return relativePosition; }
            set { relativePosition = value; }
        }

        public int RefLocalId
        {
            get { return refLocalId; }
            set { refLocalId = value; }
        }

        public string FormalParameter
        {
            get { return formalParameter; }
            set { formalParameter = value; }
        }

        private string destParameterName;
        public string DestParameterName
        {
            get { return destParameterName; }
            set { destParameterName = value; }
        }

        public List<PointF> AbsoluteLinkPoints
        {
            get
            {
                if (goFbdLink == null)
                    return RelativeLinkPoints;
                var res = new List<PointF>();
                foreach (var f in RelativeLinkPoints)
                {
                    var p = new PointF(f.X+goFbdLink.Left, f.Y+goFbdLink.Top);
                    
                    res.Add(p);
                }
                return res;
            }
        }
        
        public List<PointF> RelativeLinkPoints
        {
            get
            {
                return relativelinkPoints;
            }
            set
            {
                relativelinkPoints = value;
                if (goFbdLink == null)
                    return;
                goFbdLink.SetPoints(AbsoluteLinkPoints.ToArray());
            }
        }

        public List<PointF> OldSourcePath
        {
            get
            {
                if (oldSourcePath != null)
                    return oldSourcePath;
                return new List<PointF>();
            }
        }

        public GoFbdLink GoFbdLink
        {
            get { return goFbdLink; }
            set 
            {
                try
                {
                    goFbdLink = value;
                    if (value == null)
                        return;

                    DestinationConnection = goFbdLink.DestPin;
                    SourceConnection = goFbdLink.SourcePin;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public FbdOutputPin ConnectedLHSPin
        {
            get
            {
                return sourceConnection;
            }
        }

        private static FbdElement ConnectedBlocks(FBDElementBase input)
        {
            FBDElementBase connectedPin_Element = input;
            if (connectedPin_Element is FbdFunctionFunctionBlockBase)
                return (FbdFunctionFunctionBlockBase) connectedPin_Element;
            if (connectedPin_Element is FBDPin)
                return ((FBDPin) connectedPin_Element).Container;
            return null;
        }

        [Browsable(false)]
        public override string Name
        {
            get { return ""; }
            set { }
        }

        [Browsable(false)]
        public override GoObject GoObject
        {
            get
            {
                return GoFbdLink;
            }
        }
        
        
        [Browsable(false)]
        public string Title
        {
            get
            {
                if (SourceConnection.BlockRefrencePin != null && SourceConnection.BlockRefrencePin.ContainerBlock!=null&&
                    DestinationConnection.BlockRefrencePin != null && DestinationConnection.BlockRefrencePin.ContainerBlock != null)
                return SourceConnection.BlockRefrencePin.ContainerBlock.BlockTag + "." +
                       SourceConnection.BlockRefrencePin.Name + "->" +
                       DestinationConnection.BlockRefrencePin.ContainerBlock.BlockTag + "." +
                       DestinationConnection.BlockRefrencePin.Name;
                return sourceConnection.Container.Name + "." + SourceConnection.Name + "." +
                       DestinationConnection.Container.Name + "." + DestinationConnection.Name;
            }
        }

        [Browsable(false)]
        public FbdFunctionBlock SourceFunctionBlock
        {
            get
            {
                try
                {
                    var outputPin = (FbdOutputPin)SourceConnection.BlockRefrencePin;
                    var sourceBlock = outputPin.Container as FbdFunctionBlock;
                    return sourceBlock;
                }
                catch (Exception e)
                {
                   
                }                
                return null;
            }
        }

        [Browsable(false)]
        public FbdFunctionBlock DestinationFunctionBlock
        {
            get
            {
                try
                {
                    var inputPin = (FbdInputPin)DestinationConnection.BlockRefrencePin;
                    var destBlock = inputPin.Container as FbdFunctionBlock;
                    return destBlock;
                }
                catch (Exception e)
                {
                    
                }
                return null;
            }
        }
        
        private static bool CheckIfPinIsBlock(FBDPin pin)
        {
            try
            {
                if (pin.ContainerBlock != null)
                    return true;
                if (pin.Container is FBDExpression)
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            return true;
        }
        [Browsable(false)]
        public bool IsBlockLink
        {
            get
            {
                var res = true;

                res &= SourceConnection != null && CheckIfPinIsBlock(SourceConnection);
                res &= DestinationConnection != null && CheckIfPinIsBlock(DestinationConnection);
                return res;
            }
        }

        #endregion

        #region Constructors

        public FbdLink(Fbd pParentFBD, GoFbdLink goLink):base(pParentFBD)
        {
            try
            {
                fbd = pParentFBD;
                relativelinkPoints = new List<PointF>();
                if (goLink != null)
                {
                    GoFbdLink = goLink;
                    goLink.FbdLink = this;
                    PointF position;
                    if (goLink.ToPort != null && goLink.ToNode != null)
                    {
                        position = new PointF
                                       {
                                           X =
                                               ((int)
                                                (((GoPort)goLink.ToPort).Position.X -
                                                 ((GoFbdElement)goLink.ToNode).Position.X)),
                                           Y =
                                               ((int)
                                                (((GoPort)goLink.ToPort).Position.Y -
                                                 ((GoFbdElement)goLink.ToNode).Position.Y))
                                       };
                        RelativePosition = position;
                    }
                    ImportSourcePath(goLink);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public FbdLink():base(null)
        {
            relativelinkPoints = new List<PointF>();
        }

        #endregion

        #region Methods

        #region Save & Load

        public void Save(XmlDocument doc, XmlElement node)
        {
            try
            {
                XmlElement newNode = doc.CreateElement("Link");
                XmlElement connectionNode = doc.CreateElement("Connection");
                XmlHandler.AddAttribute(doc, connectionNode, "refLocalId", SourceConnection.Container.LocalId.ToString());
                connectionNode.SetAttribute("StartTime", startTime.ToString());
                connectionNode.SetAttribute("StartTime1", startTime1.ToString());
                connectionNode.SetAttribute("LinkLocalId", LinkLocalId.ToString());

                if (!string.IsNullOrEmpty(FormalParameter))
                    XmlHandler.AddAttribute(doc, connectionNode, "formalParameter", FormalParameter);
                newNode.AppendChild(connectionNode);

                // the links should be taken from GoFBDLink because there is no evenet(I could'nt find any) that updates Link control when link points change
                if (RelativeLinkPoints != null) 
                    foreach (PointF position in RelativeLinkPoints)
                        Fbd.SavePoint(doc, newNode, position);
                node.AppendChild(newNode);
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static FbdLink Load(Fbd fbd, XmlNode Node)
        {
            FbdLink connec = LoadInstanceFrom(Node, fbd);
            if (Node.FirstChild != null && Node.FirstChild.Name.ToUpper() == "POSITION")
            {
                connec.RelativePosition = Fbd.LoadPoint(Node.FirstChild);//(PointF)LoadElement(Node.FirstChild);
            }
            return connec;
        }

        public static FbdLink LoadInstanceFrom(XmlNode node, Fbd parent)
        {
            var link = new FbdLink(parent, null);
            link.LoadFrom(node);
            return link;
        }

        private void LoadFrom(XmlNode Node)
        {
            foreach (XmlNode child in Node.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element && child.Name.ToUpper() == "CONNECTION")
                {
                    if (child.Attributes.GetNamedItem("StartTime") != null &&
                        child.Attributes.GetNamedItem("StartTime").Value != null)
                    {
                        StartTime = double.Parse(child.Attributes.GetNamedItem("StartTime").Value);
                    }
                    if (child.Attributes.GetNamedItem("StartTime1") != null &&
                        child.Attributes.GetNamedItem("StartTime1").Value != null)
                    {
                        StartTime1 = double.Parse(child.Attributes.GetNamedItem("StartTime1").Value);
                    }
                    if (child.Attributes.GetNamedItem("refLocalId") != null &&
                        child.Attributes.GetNamedItem("refLocalId").Value != null)
                    {
                        RefLocalId = int.Parse(child.Attributes.GetNamedItem("refLocalId").Value);
                    }
                    if (child.Attributes.GetNamedItem("formalParameter") != null &&
                        child.Attributes.GetNamedItem("formalParameter").Value != null)
                    {
                        FormalParameter = child.Attributes.GetNamedItem("formalParameter").Value;
                    }
                    if (child.Attributes.GetNamedItem("LinkLocalId") != null &&
                        child.Attributes.GetNamedItem("LinkLocalId").Value != null)
                    {
                        LinkLocalId = int.Parse(child.Attributes.GetNamedItem("LinkLocalId").Value);
                    }
                }
            }

            relativelinkPoints.Clear();
            foreach (XmlNode child in Node.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element && child.Name.ToUpper() == "POSITION")
                {
                    PointF result;
                    try
                    {
                        result = new PointF(0, 0);
                        if (child.Attributes.GetNamedItem("x") != null)
                            result = new PointF(float.Parse(child.Attributes.GetNamedItem("x").Value),
                                                float.Parse(child.Attributes.GetNamedItem("y").Value));
                        relativelinkPoints.Add(result);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
        }

        #endregion

        public void AttachTo(Fbd fbd)
        {
            this.fbd = fbd;
        }

        public virtual FbdLink Clone()
        {
            return Clone(ParentFbd);
        }
        public FbdLink Clone(Fbd newParentFbd)
        {
            var res = new FbdLink(newParentFbd, null) { relativePosition = relativePosition };
            try
            {
                res.SourceLocalId = SourceLocalId;
                res.DestLocalId = DestLocalId;
                res.FormalParameter = formalParameter;
                res.DestParameterName = DestParameterName;
                if (SourceFunctionBlock != null)
                {
    //                var NewSrcBlock = newParentFbd.getBlock(SourceFunctionBlock.BlockTag);
//                    var newSourceConnection = NewSrcBlock.getPinByName(SourceConnection.Name);
                
  //                  res.SourceConnection = newSourceConnection as FbdOutputPin;
                }
                if (DestinationFunctionBlock!= null)
                {
                    //var NewDestBlock = newParentFbd.getBlock(DestinationFunctionBlock.BlockTag);
                    //var NewDestConnection = NewDestBlock.getPinByName(DestinationConnection.Name);

                    //res.DestinationConnection = NewDestConnection as FbdInputPin;
                }

                res.RelativeLinkPoints = new List<PointF>(relativelinkPoints.Count);
                int w = 0;
                var d = res.DestinationConnection;
                foreach (PointF f in RelativeLinkPoints)
                {
                    res.RelativeLinkPoints.Add(new PointF(f.X,f.Y));
                    w++;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        public bool Check(out string errorMessage)
        {
            var sourcePinDataType = SourceConnection.ActualStorage;
            var sourceContainer = SourceConnection.Container;
            bool isConstantExpression = false;
            if (sourceContainer is FBDInputExpression )
            {
                var inpExp = sourceContainer as FBDInputExpression;
                isConstantExpression = inpExp.ResultExpression is Constant;
            }
            var destPinDataType = DestinationConnection.TypicalStorageDatatype;

            if (sourcePinDataType != null && destPinDataType != null)
            {
                if (!(TypeManager.Instance.IsTypeCompatible(sourcePinDataType.Name, destPinDataType.Name)))
                {
                    errorMessage = "Type \"" + sourcePinDataType.Name + "\" cannot be assigned to Type \"" +
                                    destPinDataType.Name + "\"";
                    return false;
                }
                //if (this.ParentFbd.BodyFBD.PouBase.IsControlStrategy&& (!(sourcePinDataType.Name.StartsWith("DS")) ||!(DestinationConnection.TypicalStorage.StartsWith("DS"))))
                //{
                //    errorMessage = "Pin of Type \"" + sourcePinDataType.Name + "\" cannot be linked in ControlStrategy. Please change type to an FF Standard Data Type and try again.\"" +
                //                    destPinDataType.Name + "\"";
                //    return false;
                //}
            }
            
            errorMessage = "";
            return true;
        }

        public override bool HasInputLink()
        {
            throw new System.NotImplementedException();
        }

        public override bool HasOutputLink()
        {
            throw new System.NotImplementedException();
        }

        public override void PreDispose()
        {
            //ParentFbd = null;
           // sourceConnection = null;
            //destinationConnection = null;
            goFbdLink = null;
        }

        public override List<FbdOutputPin> getConnectedLHSPins()
        {
            throw new System.NotImplementedException();
        }

        public override List<FbdInputPin> getRhsConnectedPins()
        {
            throw new System.NotImplementedException();
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            throw new System.NotImplementedException();
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            throw new System.NotImplementedException();
        }

        public override bool RhsConnectedTo(FbdElement elem)
        {
            throw new System.NotImplementedException();
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            throw new System.NotImplementedException();
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            throw new System.NotImplementedException();
        }

        public override bool CheckForCopy()
        {
            var sourcePinDataType = SourceConnection.ActualStorage;
            var destPinDataType = DestinationConnection.TypicalStorageDatatype;

            if (sourcePinDataType != null && destPinDataType != null)
                if (!(TypeManager.Instance.IsTypeCompatible(sourcePinDataType.Name, destPinDataType.Name)))
                    return false;

            return true;
        }

        public void ImportSourcePath(GoFbdLink goFbdLink)
        {
            oldSourcePath = new List<PointF>();
            
            foreach (var p in relativelinkPoints)
            {
                oldSourcePath.Add(p);
            }

            relativelinkPoints.Clear();
            
            if (goFbdLink != null)
            {

                for (int i = 0; i < goFbdLink.PointsCount; i++)
                {
                    var currentPoint = goFbdLink.GetPoint(i);
                    
                    if(currentPoint.Equals(goFbdLink.FromArrowEndPoint))
                    {
                        startPointIndex = i;
                    }
                    else if(currentPoint.Equals(goFbdLink.ToArrowEndPoint))
                    {
                        endPointIndex = i;
                    }
                    currentPoint = GoFbdLink.getRelativePoint(currentPoint);
                    relativelinkPoints.Add(currentPoint);
                }

            }
        }

        public bool IsPubsSubs
        {
            get
            {
                if (SourceFunctionBlock == null || DestinationFunctionBlock == null)
                {
                    return false;
                }
                var res = SourceFunctionBlock.DeployedOnDevice != null &&
                          DestinationFunctionBlock.DeployedOnDevice != null &&
                          !string.Equals(SourceFunctionBlock.DeployedOnDevice.DeviceTag.Trim(),
                                         DestinationFunctionBlock.DeployedOnDevice.DeviceTag.Trim(),
                                         StringComparison.InvariantCultureIgnoreCase);
                return res;
            }

        }
        internal GoFbdLink CreateGoLink(GoFbdEditorBase goFbdEditor)
        {
            try
            {
                if (SourceConnection == null || DestinationConnection == null)
                    return null;
                goFbdLink = new GoFbdLink();
                goFbdLink.GoFbdEditor = goFbdEditor;
                goFbdLink.FbdLink = this;
                if (sourceConnection != null && sourceConnection.Container != null && sourceConnection.Container.GoFbdElement!=null)
                    goFbdLink.FromPort = sourceConnection.Container.GoFbdElement.GetOutputPort(sourceConnection.Name);
                if (destinationConnection != null && destinationConnection.Container != null && destinationConnection.Container.GoFbdElement != null)
                    goFbdLink.ToPort = destinationConnection.Container.GoFbdElement.GetInputPort(destinationConnection.Name);
                goFbdLink.ClearPoints();
                foreach (PointF f in relativelinkPoints)
                {
                    goFbdLink.AddPoint(f);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return goFbdLink;
        }

        internal void UpdateGoLink()
        {
            goFbdLink.FromPort = sourceConnection.Container.GoFbdElement.GetOutputPort(sourceConnection.Name);
            goFbdLink.ToPort = destinationConnection.Container.GoFbdElement.GetInputPort(destinationConnection.Name);
        }

        internal void Remove()
        {
            try
            {
                if (sourceConnection != null )
                {
                    if (sourceConnection.OutputLinks != null)                    
                        sourceConnection.OutputLinks.Remove(this);
                    destinationConnection.InputLink = null;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError("FbdLink.Remove",e);
            }
        }

        internal void Relink()
        {
            sourceConnection.OutputLinks.Add(this);
            destinationConnection.InputLink = this;
        }

        public override void AddError(string errrorDesc)
        {
            throw new System.NotImplementedException();
        }
        public override void DoBeforeDelete()
        {
            base.DoBeforeDelete();
            Remove();
        }

        public void UpdateFbdLinkScheduleItem()
        {
            if (CanCreateScheduleLink())
            {

            }
        }

        public string CreateDeviceTagForScheduleItem()
        {
            string label = "";
            string sourceWay = "";
            string destinationWay = "";
            sourceWay = SourceFunctionBlock.DeployedOnDevice.DeviceTag;
            destinationWay = DestinationFunctionBlock.DeployedOnDevice.DeviceTag;

            //if (SourceFunctionBlock.DeployedOnDevice is ProjectExplorer.XmlTreeNodeType.GeneralHseDevice)
            //    sourceWay = SourceFunctionBlock.DeployedOnDevice.DeviceTag;
            //else
            //    sourceWay = SourceFunctionBlock.DeployedOnDevice.Node.Parent.Parent.Text + " : " +
            //                SourceFunctionBlock.DeployedOnDevice.Node.Parent.Text;
            //if (DestinationFunctionBlock.DeployedOnDevice is ProjectExplorer.XmlTreeNodeType.GeneralHseDevice)
            //    destinationWay = DestinationFunctionBlock.DeployedOnDevice.DeviceTag;
            //else
            //    destinationWay = DestinationFunctionBlock.DeployedOnDevice.Node.Parent.Parent.Text + " : " +
            //                     DestinationFunctionBlock.DeployedOnDevice.Node.Parent.Text;
            if (sourceWay == destinationWay)
                label = sourceWay;
            else
                label = sourceWay + " ==> " + destinationWay;
            return label;
        }

        public bool CanCreateScheduleLink()
        {
            try
            {
                if (DestinationConnection == null || !(DestinationConnection.BlockRefrencePin is FbdInputPin) || SourceConnection == null||
                    !(SourceConnection.BlockRefrencePin is FbdOutputPin))
                    return false;
                var inputPin = (FbdInputPin) DestinationConnection.BlockRefrencePin;
                if (SourceFunctionBlock == null || DestinationFunctionBlock == null ||
                    SourceFunctionBlock.DeviceName == DestinationFunctionBlock.DeviceName ||
                    !(inputPin.Container is FbdFunctionBlock) || !SourceFunctionBlock.Deployed ||
                    !DestinationFunctionBlock.Deployed)
                    return false;
               
            }
            catch (Exception e)
            {
                MainManager.WriteError("CanCreateScheduleLink:", e);
                return false;
            }
            return true;
        }

        public void AddLinkInteractive(CompositeUndoRedoAction compositeUndoRedoAction)
        {
             try
            {
                var canCrerateScheduleLink = CanCreateScheduleLink();
                if (!canCrerateScheduleLink)
                    return;
                var inputPin = (FbdInputPin) DestinationConnection.BlockRefrencePin;
                var outputPin = (FbdOutputPin) SourceConnection.BlockRefrencePin;
                string fb1PinName = outputPin.Name;
                string fb2PinName = inputPin.Name;
                var tag = "";  
               
            }
             catch (Exception e)
             {
                 MainManager.WriteError("On Link created:", e);
             }
        }


        public void RemoveLinkInteractive(CompositeUndoRedoAction compositeUndoRedoAction)
        {
            if(!CanCreateScheduleLink())
                return;

            ForceRemoveFbdLinkInteractive(compositeUndoRedoAction);
        }

        private void ForceRemoveFbdLinkInteractive(CompositeUndoRedoAction compositeUndoRedoAction)
        {
            try
            {
            }
            catch (Exception e)
            {
                MainManager.WriteError("ForceRemoveFbdLinkInteractive:", e);
            }
        }

      
        public override void ShowSelf()
        {
            try
            {
                //var page = /*fbd.*/ParentBody.PouBase.Body.GetPage();
                //Main.Docking.DesktopManager.Instance.OpenEditor(page, "ha", GoFbdLink.GoFbdEditor.BlockInstance);

                var relatedNode = ParentBody.PouBase.PouFarinehType.Node;
                MainManager.Instance.OpenNodeInEditor(relatedNode);
                fbd.BodyFBD.Editor.Selection.Clear();
                fbd.BodyFBD.Editor.Selection.Add(goFbdLink);
                fbd.BodyFBD.Editor.Focus();
                fbd.BodyFBD.Editor.ScrollRectangleToVisible(new RectangleF(goFbdLink.Location, goFbdLink.Size));
            }
            catch {return;}
        }


        #endregion

        public PointF FirstLinkPoint
        {
            get
            {
                if (GoFbdLink.PointsCount==0)
                    return new PointF(-1,-1);
                return GoFbdLink.GetPoint(0);
            }
        }
        public string GoLinkRelativeLinkPointsStr
        {
            get
            {
                var res = "";
                foreach (PointF pointF in GoLinkRelativeLinkPoints)
                {
                    var prefix = string.IsNullOrEmpty(res) ? "" : ", ";
                    res += prefix + "[" + (int)pointF.X + "," + (int)pointF.Y + "]";
                }
                res = "{" + res + "}";
                return res;
            }
        }
        public List<PointF> GoLinkRelativeLinkPoints
        {
            get
            {
                var res = new List<PointF>();
                for (int w=0;w<GoFbdLink.PointsCount-1; w++)
                {
                    var p = GoFbdLink.GetPoint(w);
                    var p1 = new PointF(p.X - FirstLinkPoint.X, p.Y - FirstLinkPoint.Y);
                    res.Add(p1);
                }
                return res;
            }
        }
      
    }

    class FbdLinkImpl : FbdLink
    {
    }
}
