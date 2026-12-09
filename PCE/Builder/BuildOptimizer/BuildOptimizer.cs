using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.BuildOptimizer
{
    class Optimizer
    {
        private PouBase rootFFBinCS;
        private DependancyGraph graph;
        
        public Optimizer(PouBase root)
        {
            rootFFBinCS = root;
            graph = new DependancyGraph(rootFFBinCS);
        }
        
        public bool hasCycle()
        {
            return graph.hasCycle();
        }

        public List<PouBase> getPous()
        {
            List<PouBase> result = new List<PouBase>();
            foreach (Node node in graph.Nodes.List)
            {
                result.Add(node.Pou);
            }
            return result;
        }
        
    }          

                
/*
private static bool checkDependancy(List<PouBase> list, PouBase pou)
        {
            List<Node> blocksTree = new List<Node>();
            Node root = null;
            foreach (PouBase po in list)
            {
                Node newNode = new Node(po);
                blocksTree.Add(newNode);
                if (po == pou)
                    root = newNode;
            }
            foreach(Node node in blocksTree)
            {
                
            }

            return DFS(root);
        }

        private static bool DFS(Node root)
        {
            if(root == null)
                return true;
            if (root.isVsited())
                return false;
            else
            {
                root.visit();

            }

        }
  */

}
