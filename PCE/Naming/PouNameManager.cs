using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;

namespace DXS.PCE.Naming
{
    public abstract class PouNameManager:NameManagerBase
    {
        protected ManagedNameList functionBlocks;

        protected PouNameManager()
        {
            functionBlocks = new ManagedNameList(StructureType.BlockTag);
        }

        public ICollection FunctionBlocks
        {
            get { return functionBlocks.Values; }
        }

        public ICollection FunctionBlockNames
        {
            get { return functionBlocks.Names; }
        }

        public override string GetNewName(NamingElementType type, string baseName, List<string> externalList)
        {
            lock (lockObject)
            {
                if (type == NamingElementType.FunctionBlock)
                    return functionBlocks.GetNextAvailableNewName(baseName, externalList);
            }
            return null;
        }

        public override bool AddElement(object element)
        {
            try
            {
                if (element is FbdFunctionBlock)
                    return functionBlocks.Add(((FbdFunctionBlock) element).BlockTag, element);

            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return false;
        }

        public override bool RemoveElement(object element)
        {
            if (element is FbdFunctionBlock)
                return functionBlocks.Remove(((FbdFunctionFunctionBlockBase) element).BlockTag);
            if(element is string)
                return functionBlocks.Remove(element as string);
            return false;
        }

        public override bool RenameElement(NamingElementType type, string oldName, string newName, object value)
        {
            if (type == NamingElementType.FunctionBlock)
                return functionBlocks.Rename(oldName, newName, value);
            return false;
        }

        public override bool ElementNameExists(NamingElementType type, string name, object bypassElement)
        {
            if(type == NamingElementType.FunctionBlock)
            {
                bool available = functionBlocks.IsAvailable(name);
                return bypassElement == null
                           ? !available
                           : !available && !bypassElement.Equals(functionBlocks[name]);
            }
            return false;
        }

        public override object GetElement(string elemName)
        {
            return functionBlocks[elemName];
        }

        public override object GetElement(NamingElementType type, string elemName)
        {
            if (type == NamingElementType.FunctionBlock)
                return functionBlocks[elemName];
            return null;
        }

        public override void ClearAll()
        {
            try
            {
                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("Starting PouNameManager.ClearAll: ");
                    MainManager.WriteInfo("\tfunctionBlocks.Names.Count, before: " + functionBlocks.Names.Count);
                }
                functionBlocks.Clear();
                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("\tfunctionBlocks.Names.Count, after: " + functionBlocks.Names.Count);
                    MainManager.WriteInfo("PouNameManager.ClearAll Done: ");
                    if (functionBlocks.Names.Count != 0 )
                        DialogManager.ShowError(
                            string.Format(
                                "ERROR: functionBlocks.Names.Count={0}",functionBlocks.Names.Count),
                            "Error on Clear project");

                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
 
    }
}
