using System;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.VariableManagement
{
    /// <summary>
    /// Summary description for VariableManagerPou.
    /// </summary>
    [Serializable]
    public class GlobalVariableManager : VariableManagerBase
    {
        public GlobalVariableManager():base(null)
        {}
        private VarCollection globalVars;

        public VarCollection GlobalVars
        {
            get { return globalVars; }
            set { globalVars = value; }
        }

        protected override void CreateVariableLists()
        {
            base.CreateVariableLists();
            globalVars = new VarCollection(this, VariableClass.Global);
            varCollections.Add(globalVars);
        }

         public override VariableBase CreateVariable(VarCollection vc)
        {
            return new Variable(vc);
        }

         public override int Count
         {
             get { return globalVars.Count; }
         }

        public override string getDefinitionCode(int lineNumber)
        {
            throw new NotImplementedException();
        }

        public override string getParamCode(int lineNumber){

            throw new NotImplementedException();
        }




        public override bool SimilarTo(VariableManagerBase vm)
        {
            return true;
        }

        protected override bool NeedsNewVersion()
        {
            try
            {
               var undoable = MainManager.CurFocusedUndoable;
               if (undoable != null && undoable.UndoManager != null)
                    return undoable.UndoManager.ContainsActionOfType(ActionType.globalVariableAction);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return false;
        }
    }
}