using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.AutoSchedule
{
    public abstract class GraphNode
    {        
        public int ClusterIndex { get; set; }

        private int levelIndex = -1 ;
        public int LevelIndex { get
        {
            return levelIndex;
        }
            set
            {
                levelIndex = value;
                if (RelatedFBDElement != null)
                    RelatedFBDElement.LevelInteractive = value;
            }
        }

        public FbdElement RelatedFBDElement { get; private set; }
        private readonly List<GraphNode>  _leftNodes = new List<GraphNode>();
        private readonly List<GraphNode> _rightNodes = new List<GraphNode>();

        public static GraphNode CreateGraphNode(FbdElement elem)
        {
            GraphNode res ;
            if (elem is FbdFunctionFunctionBlockBase)
            {
                res = new FunctionBlockGraphNode(elem as FbdFunctionFunctionBlockBase);
            }
            else
            {
                res = new FbdElementGraphNode(elem);
            }
            res.RelatedFBDElement = elem;
            return res;
        }
        public virtual string NodeName
        {
            get { return ""; }
        }

        public List<string> LeftNodeNames
        {
            get { return LeftNodes.Select(k => k.NodeName).ToList(); }
        }

        public List<string> RightNodeNames
        {
            get { return RightNodes.Select(k => k.NodeName).ToList(); }
        }

        public List<GraphNode> LeftNodes { get { return _leftNodes; } }
        public List<GraphNode> RightNodes { get { return _rightNodes; } }

        public List<GraphNode> LeftRightNodes
        {
            get 
            {
                var res = new List<GraphNode>();
                res.AddRange(RightNodes);
                foreach (var graphNode in LeftNodes)
                {
                    if(!res.Contains(graphNode))
                        res.Add(graphNode);
                }
                return res;
            }
        } 

        public void AddRightNode(GraphNode blocksNode)
        {
            if(!RightNodes.Contains(blocksNode))
                RightNodes.Add(blocksNode);
        }

        public void AddLeftNode(GraphNode blocksNode)
        {
            if (!LeftNodes.Contains(blocksNode))
                LeftNodes.Add(blocksNode);
        }

        public void RemoveRightNode(GraphNode graphNode)
        {
            if (RightNodes.Contains(graphNode))
                RightNodes.Remove(graphNode);
        }
        
        public void RemoveLeftNode(GraphNode graphNode)
        {
            if (LeftNodes.Contains(graphNode))
                LeftNodes.Remove(graphNode);
        }

        public void ChengeRightNodesOrder(bool reverseOrder)
        {
            if (RightNodes.Count <= 1)
                return;
            var startNodes = new List<GraphNode>();
            foreach (var graphNode in RightNodes)
            {
                var leftCount = GetLeftNodeCountConsiderOnlyRightBlock(graphNode);
                if(leftCount == 0)
                    startNodes.Add(graphNode);
            }
            if(startNodes.Count == 0)
                startNodes.Add(RightNodes[0]);
            var dfsList = DFSOnlyOnRightNodes(startNodes);
            RightNodes.Clear();
            if (reverseOrder)
                dfsList.Reverse();
            RightNodes.AddRange(dfsList);
        }

        private List<GraphNode> DFSOnlyOnRightNodes(List<GraphNode> startNodes)
        {
            var stack = new Stack<GraphNode>();
            var visitedNodes = new List<GraphNode>();
            for (int i = startNodes.Count - 1; i >= 0; i--)
            {
                stack.Push(startNodes[i]);
            }
            while (stack.Count > 0)
            {
                var curr = stack.Pop();
                if (!visitedNodes.Contains(curr))
                {
                    visitedNodes.Add(curr);
                    foreach (var next in curr.RightNodes)
                    {
                        if(!RightNodes.Contains(next))
                            continue;
                        if (!visitedNodes.Contains(next))
                            stack.Push(next);
                    }
                }
            }
            return visitedNodes;
        }

        private int GetLeftNodeCountConsiderOnlyRightBlock(GraphNode graphNode)
        {
            var res = 0;
            foreach (var leftNode in graphNode.LeftNodes)
            {
                if (RightNodes.Contains(leftNode))
                    res++;
            }
            return res;
        }

        public void UpdateRightBlocks()
        {
            //Becuse of Experrsions, some blocks was not added
            foreach (var graphNode in LeftNodes)
            {
                graphNode.AddRightNode(this);
            }

        }
    }
}
