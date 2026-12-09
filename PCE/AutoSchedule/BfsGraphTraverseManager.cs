using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.AutoSchedule
{
    public class BfsGraphTraverseManager : GraphTraverseManager
    {
        public BfsGraphTraverseManager(ScheduleGraph graph)
        {
            Graph = graph;
        }

        public override List<GraphNode> GetNodesInOrder()
        {
            Graph.ChangeRightNodesOrder();

            SorterManager.ProgressManager.MainTaskName = "Find Start Nodes in Graph";
            var startNodes = Graph.GetStartNodes();
            SorterManager.ProgressManager.MainValue++;
            SorterManager.ProgressManager.MainTaskName = "Breadth First Search on Graph";
            var gnodeList = new List<GraphNode>();
            var nodeInOrders = BreadthFirstSearch(Graph.GraphNodes/*startNodes*/);
            SorterManager.ProgressManager.MainValue++;

            return nodeInOrders;

            //Remain Nodes are blocks in full loop //no Input Function Block Was Found
            int testKE;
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
                  
                    var subNodeInOrders = BreadthFirstSearch(subStartNodes);
                    nodeInOrders.AddRange(subNodeInOrders);
                }
            }
            var remainNodesCheck2 = Graph.GraphNodes.Except(nodeInOrders).ToList();
            nodeInOrders.AddRange(remainNodesCheck2);
            nodeInOrders = nodeInOrders.Distinct().ToList();
            return nodeInOrders;
        }

        private void AssignLevelIndexRecursive(GraphNode node,ref List<GraphNode> visitedNodes)
        {
            if (visitedNodes.IndexOf(node) >= 0)
                return;
            visitedNodes.Add(node);
            if (node.LeftNodes.Count == 0)
                node.LevelIndex = 1;
            foreach (GraphNode leftNode in node.LeftNodes)
            {
                if (leftNode.LevelIndex<1 && visitedNodes.IndexOf(leftNode)<0)
                    AssignLevelIndexRecursive(leftNode,ref visitedNodes);
                var lNodeLevel = leftNode.LevelIndex;
                if (lNodeLevel + 1 > node.LevelIndex)
                    node.LevelIndex = lNodeLevel + 1;
            }

        }

        private List<GraphNode> BreadthFirstSearch(List<GraphNode> startNodes)
        {
            List<GraphNode> visitedNodes0 = new List<GraphNode>();
            foreach (GraphNode gnode in startNodes)
            {
                if (visitedNodes0.IndexOf(gnode) < 0)
                    AssignLevelIndexRecursive(gnode,ref visitedNodes0);
            }
            return visitedNodes0 ;


            //Commented

            var queue = new Queue<GraphNode>();
            var visitedNodes = new List<GraphNode>();
            foreach (var graphNode in startNodes)
            {
                if (graphNode.LevelIndex <1)
                    graphNode.LevelIndex = 1;
                queue.Enqueue(graphNode);
            }
            while (queue.Count > 0)
            {
                var curr = queue.Dequeue();
                if (!visitedNodes.Contains(curr))
                {
                    visitedNodes.Add(curr);
                    foreach (var next in curr.RightNodes)
                    {
                        if (!visitedNodes.Contains(next))
                        {
                            if (next.LevelIndex < curr.LevelIndex + 1)
                                next.LevelIndex = curr.LevelIndex + 1;
                            queue.Enqueue(next);
                        }
                        else //check if level from this path is higher than current assign level no=> if yes: Reassign new level
                        {
                            if (curr.LevelIndex + 1 > next.LevelIndex) // Should change levelIndex if level from new path is more than current level
                                next.LevelIndex = curr.LevelIndex + 1;
                        }
                    }
                }                           
            }
            return visitedNodes;
        }
    }
}
