using System;
using System.Collections;
using System.IO;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class PouEditSaveAction : SaveAction
    {
        private static Hashtable savedPous;

        private PouFarinehType pouFarinehType;
        private string path;

        public PouEditSaveAction(PouFarinehType pouFarinehType)
        {
            this.pouFarinehType = pouFarinehType;
            path = pouFarinehType.PouFilePath;
        }

        public override bool DoAction()
        {
            if (savedPous == null)
            {
                savedPous = new Hashtable();
            }
            if (!File.Exists(path))
            {
                MainManager.WriteError(
                    string.Format("Trying to save Pou '{0}' failed since the Pou does not exist.", path));
                return false;
            }
            if (savedPous[path] != null)
            {
                return true;
            }
            try
            {
                return pouFarinehType.Pou.StoreTo(path.Substring(0, path.LastIndexOf('\\')), ActionSaveMode.Replace);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            savedPous[path] = pouFarinehType;
            return true;
        }

        public override void UpdatePath(string oldPrefix, string newPrefix)
        {
        }
    }
}
