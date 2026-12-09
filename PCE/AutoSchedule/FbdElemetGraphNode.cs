using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.AutoSchedule
{
    public class FbdElementGraphNode : GraphNode
    {
        public FbdElement FbdElement { get; set; }

        public override string NodeName
        {
            get
            {
                if (FbdElement != null)
                    return FbdElement.Name;
                return "";
            }
        }

        public FbdElementGraphNode(FbdElement functionBlock)
        {
            FbdElement = functionBlock;
        }

        public override string ToString()
        {
            return "FbdElement: " + NodeName;
        }
    }
}
