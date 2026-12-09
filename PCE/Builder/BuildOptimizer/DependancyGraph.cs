using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.BuildOptimizer
{
    class DependancyGraph
    {
        private NodeList nodes = new NodeList();
        private Node Root;
        
        public DependancyGraph(PouBase pRoot)
        {
            Root = new Node(pRoot);
            nodes.Add(Root);
            recursivelyCreateGraph(Root);
        }

        public bool hasCycle()
        {
            return DFS(Root, new List<Node>());
        }

        private void recursivelyCreateGraph(Node root)
        {            
            foreach(PouBase pouChild in root.Pou.DependentUserDefinedPous)
            {
                Node child = nodes.get(pouChild);
                
                if(child == null)
                {
                    child = new Node(pouChild);
                    nodes.Add(child);                    
                }
                if (!root.isAdjacentTo(child))
                {
                    Edge edge = new Edge(child);
                    root.addEdge(edge);
                }
                else
                    continue;
                
                recursivelyCreateGraph(child);
            }
        }
        
        private bool DFS(Node root, List<Node> path)
        {            
            root.visit();
            path.Add(root);
            bool hasCycle = false;
            foreach (Edge edge in root.Adjacents)
            {
                Node adjacent = edge.Dst;
                if (!adjacent.isVisited())
                    hasCycle |= DFS(adjacent, path);
                else
                {
                    hasCycle |= path.Contains(adjacent);
                }
            }
            path.Remove(root);
            return hasCycle;            
        }

        public NodeList Nodes
        {
            get { return nodes; }
        }
    }

    internal class Node
    {
        private PouBase pou;
        private Boolean visited = false;
        private List<Edge> adjacents = new List<Edge>();

        public Node(PouBase pou)
        {
            this.pou = pou;            
        }

        public bool isAdjacentTo(Node dst)
        {
            foreach(Edge edge in adjacents)
            {
                if(edge.Dst == dst)
                    return true;
            }
            return false;
        }

        public void addEdge(Edge edge)
        {
            adjacents.Add(edge);
        }

        public PouBase Pou
        {
            get { return pou; }
        }

        public void visit()
        {
            visited = true;
        }

        public Boolean isVisited()
        {
            return visited;
        }

        public List<Edge> Adjacents
        {
            get { return adjacents; }
        }
    }

    internal class Edge
    {
        private Node dst;

        public Edge(Node b)
        {            
            dst = b;            
        }                

        public Node Dst
        {
            get { return dst; }
        }
    }
}
