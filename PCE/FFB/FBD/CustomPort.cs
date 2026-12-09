#region Using directives

using System;
using Northwoods.Go;

#endregion

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class CustomPort : GoPort
    {
        private readonly GoObject parent;

        public CustomPort(GoObject pParent)
        {
            parent = pParent;
            base.IsValidDuplicateLinks = false;
            base.IsValidSelfNode = true;
            base.Style = GoPortStyle.Rectangle;
            Width = GoFbdPin.PortWidth;
        }

        public new GoObject Parent
        {
            get { return parent; }
        }
    }
}