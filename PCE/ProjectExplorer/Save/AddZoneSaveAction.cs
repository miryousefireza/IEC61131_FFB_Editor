using System;
using System.IO;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class AddZoneSaveAction : AddSaveAction
    {
        public AddZoneSaveAction(string path) : base(path)
        {
        }

        public override bool DoAction()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }
    }
}
