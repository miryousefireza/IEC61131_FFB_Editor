using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace DXS.PCE.Versioning
{
    class SFCVersionData :VersionData
    {
        private Hashtable actions = new Hashtable();
        private Hashtable transitions = new Hashtable();

        public SFCVersionData(FullVersion version) : base(version)
        {

        }

        public Hashtable Actions
        {
            get { return actions; }
        }

        public Hashtable Transitions
        {
            get { return transitions; }
        }

        public void addAction(string name, VersionData version)
        {
            actions[name] = version;
        }

        public void addTransition(string name, VersionData version)
        {
            transitions[name] = version;
        }
    }
}
