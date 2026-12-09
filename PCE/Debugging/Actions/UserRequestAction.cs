using System;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.Debugging.Actions
{
    public abstract class UserRequestAction : IAction
    {
        private FbdFunctionBlock fbdInstnace;

        public FbdFunctionBlock FbdInstnace
        {
            get { return fbdInstnace; }
            set { fbdInstnace = value; }
        }

        protected void InternalExecute(int action0, int action1)
        {
            MainManager.WriteError(string.Format("Action Executed {0} , {1}", action0, action1));

            InternalExecute(FbdInstnace ,action0,action1);
        }
        private static void InternalExecute(FbdFunctionBlock fbd, int action0, int action1)
        {
            if (fbd == null) throw new ArgumentNullException("fbd");

//            lock (F3IMServiceWraper.F3IMWraper.F3IMInstance)
            {
                try
                {
                   

                }
                catch
                {
                }
            }
        }

        public abstract void Execute();
    }
}
