using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DXS.PCE.AutoSchedule
{
    public class DfsGraphTraverseManager: GraphTraverseManager
    {
        public DfsGraphTraverseManager(ScheduleGraph graph)
        {
            Graph = graph;
        }

        public override List<GraphNode> GetNodesInOrder()
        {
            Graph.ChangeRightNodesOrder(true);
            SorterManager.ProgressManager.MainTaskName = "Find Start Nodes in Graph";
            var startNodes = Graph.GetStartNodes();
            SorterManager.ProgressManager.MainValue++;
            SorterManager.ProgressManager.MainTaskName = "Depth First Search on Graph";
            var nodeInOrders = DepthFirstSearch(startNodes);
            SorterManager.ProgressManager.MainValue++;
            //Remain Nodes are blocks in full loop //no Input Function Block Was Found
            var remainNodes = Graph.GraphNodes.Except(nodeInOrders).ToList();
            if (remainNodes.Count > 0)
            {
                ScheduleGraph subGraphForRemains;
                if (Graph.DeviceFarinehType != null)
                    subGraphForRemains = new ScheduleGraph(Graph.DeviceFarinehType);
                else
                    subGraphForRemains = new ScheduleGraph(Graph.DeviceFunctionBlocks);
                subGraphForRemains.GraphNodes.AddRange(remainNodes);
                var subSubGraphs = subGraphForRemains.GetSubGraphClusters();
                foreach (var scheduleGraph in subSubGraphs)
                {
                    var subStartNodes = scheduleGraph.GetStartNodes();
                    var subNodeInOrders = DepthFirstSearch(subStartNodes);
                    nodeInOrders.AddRange(subNodeInOrders);
                }
            }
            var remainNodesCheck2 = Graph.GraphNodes.Except(nodeInOrders).ToList();
            nodeInOrders.AddRange(remainNodesCheck2);
            nodeInOrders = nodeInOrders.Distinct().ToList();
            return nodeInOrders;
        }

        private List<GraphNode> DepthFirstSearch(List<GraphNode> startNodes)
        {
            var index = 0;
            var stack = new Stack<GraphNode>();
            var visitedNodes = new List<GraphNode>();
            for (int i = startNodes.Count - 1; i >= 0; i--)
            {
                stack.Push(startNodes[i]);
            }
            while (stack.Count > 0)
            {
                var curr = stack.Pop();
                curr.LevelIndex = index++;
                if (!visitedNodes.Contains(curr))
                {
                    visitedNodes.Add(curr);
                    foreach (var next in curr.RightNodes)
                    {
                        if (!visitedNodes.Contains(next))
                            stack.Push(next);
                    }
                }
            }
            return visitedNodes;
        }
    }
}
