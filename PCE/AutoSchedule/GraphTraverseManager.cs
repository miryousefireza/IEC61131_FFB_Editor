using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DXS.PCE.AutoSchedule
{
    public abstract class GraphTraverseManager
    {
        public ScheduleGraph Graph { get; set; }

        public virtual List<GraphNode> GetNodesInOrder()
        {
            return new List<GraphNode>();
        }

    }
}
