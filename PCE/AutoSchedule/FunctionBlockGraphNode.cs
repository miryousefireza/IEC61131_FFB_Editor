using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.AutoSchedule
{
    public class FunctionBlockGraphNode : GraphNode
    {
        public FbdFunctionFunctionBlockBase FunctionBlock { get; set; }

        public override string NodeName
        {
            get
            {
                if (FunctionBlock != null)
                    return FunctionBlock.Name;
                return "";
            }
        }

        public FunctionBlockGraphNode(FbdFunctionFunctionBlockBase functionBlock)
        {
            FunctionBlock = functionBlock;
        }

        public override string ToString()
        {
            return "Block: " + NodeName;
        }
    }
}
