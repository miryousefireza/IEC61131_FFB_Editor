using System.Collections.Generic;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;

namespace DXS.PCE.HSENetwork
{
    public static class StaticNums
    {
        public static bool haveBreakpoint = false;
        public static bool isCSharp = false;
        public static List<PouBase> pouList = new List<PouBase>();
        private static XmlTreeView projectTree;

        public static XmlTreeView ProjectTree
        {
            get { return projectTree; }
            set { projectTree = value; }
        }

       
        public static void Reset()
        {
            pouList = new List<PouBase>();
        }

    }
}