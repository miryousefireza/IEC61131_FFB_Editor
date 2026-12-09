using System;
using System.Collections.Generic;
using DXS.PCE.FFB.FBD.Control;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public abstract class GoNonBlockElement : GoFbdElement
    {
        public GoNonBlockElement(GoFbdEditorBase pEditor) : base(pEditor /*,Color.White,Color.White,pHeight*/)
        {
        }

        public virtual GoPort LeftPort
        {
            get { return null; }
        }

        public virtual GoPort RightPort
        {
            get { return null; }
        }

        public FBDNonBlockElelemnt RelatedFbdElement
        {
            get { return FbdElement as FBDNonBlockElelemnt; }
            set { FbdElement = value; }
        }

        public override List<GoFbdLink> ConnectedLinks
        {
            get
            {
                var res = new List<GoFbdLink>();
                if (RightPort != null)
                    foreach (GoLink link in RightPort.Links)
                        if (link is GoFbdLink)
                        {
                            res.Add(link as GoFbdLink);
                        }
                if (LeftPort != null)
                    foreach (GoLink link in LeftPort.Links)
                        if (link is GoFbdLink)
                        {
                            res.Add(link as GoFbdLink);
                        }
                return res;
            }
        }

        public override void InitComponents()
        {
            base.InitComponents();
            InitFrame();
        }

        public override FbdInputPin GetInputPinConnectedToLink(GoFbdLink goLink)
        {
            return RelatedFbdElement.InputPin;
        }

        public override FbdOutputPin GetOutputPinConnectedToLink(GoFbdLink goLink)
        {
            return RelatedFbdElement.OutputPin;
        }

        public override GoPort GetInputPort(string name)
        {
            return LeftPort;
        }

        public override GoPort GetOutputPort(string name)
        {
            return RightPort;
        }
    }
}