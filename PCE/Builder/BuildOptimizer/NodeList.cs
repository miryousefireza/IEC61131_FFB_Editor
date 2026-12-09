using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.BuildOptimizer
{
    class NodeList
    {
        private List<Node> list = new List<Node>();

        public void Add(Node node)
        {
            list.Add(node);
        }

        public bool contains(PouBase node)
        {
            foreach (Node node1 in list)
            {
                if (node == node1.Pou)
                    return true;
            }
            return false;
        }

        public Node get(PouBase node)
        {
            foreach (Node node1 in list)
            {
                if (node1.Pou == node)
                    return node1;
            }
            return null;
        }

        public List<Node> List
        {
            get { return list; }
        }
    }
}
