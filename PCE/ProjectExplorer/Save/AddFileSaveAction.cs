using System;
using System.IO;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class AddFileSaveAction : AddSaveAction
    {
        private PouFarinehType pouFarinehType;

        public AddFileSaveAction(string path, PouFarinehType pouFarinehType) : base(path)
        {
            this.pouFarinehType = pouFarinehType;
        }

        public override bool DoAction()
        {
            if (File.Exists(path))
            {
               // return false;
            }
            try
            {
                //pouFarinehType.Pou.StoreTo(path.Substring(0, path.LastIndexOf('\\')), ActionSaveMode.Insert);
                pouFarinehType.Pou.StoreToWithAbsolutePath(path);
                if (!File.Exists(path))
                {
                    MainManager.WriteError("could not save the file : " +path);
                }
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
