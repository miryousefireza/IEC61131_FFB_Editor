using System;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Project
{
    public class LibraryProject : Project
    {

        public delegate void RefreshSFCMonitoringDelegate(RefreshSFCMonitoringEventargs eventargs);

        public delegate void RefreshWatchDelegate();

        public LibraryProject( string name, string path)
        {
            Name = name;
            FullPath = path;
            FileName = path + name + ".prj";
        }


        public class RefreshSFCMonitoringEventargs : EventArgs
        {
            public RefreshSFCMonitoringEventargs()
            {
            }

            private PouBase pou;
            private VariableBase v;

            public VariableBase V
            {
                get { return v; }
                set { v = value; }
            }

            public PouBase Pou
            {
                get { return pou; }
                set { pou = value; }
            }
        }


        public override ProjectType ProjectType
        {
            get
            {
                return ProjectType.Library;
            }
        }
    }
}