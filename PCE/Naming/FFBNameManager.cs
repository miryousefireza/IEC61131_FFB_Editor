using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;

namespace DXS.PCE.Naming
{
    public class FFBNameManager : PouNameManager
    {
        private readonly ManagedNameList functions;
        private readonly ManagedNameList variables;

        public FFBNameManager()
        {
            functions = new ManagedNameList(StructureType.Pou);
            variables = new ManagedNameList(StructureType.Variable);
        }

        public ICollection Functions
        {
            get { return functions.Values; }
        }

        public ICollection FunctionNames
        {
            get { return functions.Names; }
        }

        public ICollection VariableNames
        {
            get 
            {
                return variables.Names;
            }
        }

        public override string GetNewName(NamingElementType type, string baseName, List<string> externalList)
        {
            switch (type)
            {
                case NamingElementType.Function:
                    return functions.GetNextAvailableNewName(baseName, externalList);
                case NamingElementType.FunctionBlock:
                    return functionBlocks.GetNextAvailableNewName(baseName, externalList);
                case NamingElementType.Variable:
                    return variables.GetNextAvailableNewName(baseName, externalList);
                default:
                    return null;
            }
        }

        public override bool AddElement(object element)
        {
            try
            {
                if (element is FBDFunction)
                    return functions.Add(((FBDFunction) element).ResultVariableName, element);

                if (element is FbdFunctionBlock)
                    return functionBlocks.Add(((FbdFunctionBlock) element).BlockTag, element);


                if (element is Variable)
                    return variables.Add(((Variable) element).Name, element);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return false;
        }

        public override bool RemoveElement(object element)
        {
            if (element is FBDFunction)
                return functions.Remove(((FBDFunction)element).ResultVariableName);

            if (element is FbdFunctionBlock)
                return functionBlocks.Remove(((FbdFunctionFunctionBlockBase) element).BlockTag);

            if (element is Variable)
                return variables.Remove(((Variable)element).Name);
            return false;
        }

        public override bool RenameElement(NamingElementType type, string oldName, string newName, object value)
        {
            var res = false;
            switch (type)
            {
                case NamingElementType.Function:
                    res = functions.Rename(oldName, newName, value);
                    break;
                case NamingElementType.FunctionBlock:
                    res = functionBlocks.Rename(oldName, newName, value);
                    break;
                case NamingElementType.Variable:
                    res = variables.Rename(oldName, newName, value);
                    break;
            }
            return res;
        }

        public override bool ElementNameExists(NamingElementType type, string name, object bypassElement)
        {
            bool available;
            switch (type)
            {
                case NamingElementType.Function:
                    available = functions.IsAvailable(name);
                    return bypassElement == null ? !available : !available && !bypassElement.Equals(functions[name]);
                case NamingElementType.FunctionBlock:
                    available = functionBlocks.IsAvailable(name);
                    return bypassElement == null
                               ? !available
                               : !available && !bypassElement.Equals(functionBlocks[name]);
                case NamingElementType.Variable:
                    available = variables.IsAvailable(name);
                    return bypassElement == null ? !available : !available && !bypassElement.Equals(variables[name]);
            }
            return false;
        }

        public override object GetElement(string elemName)
        {
            return functions[elemName] ?? functionBlocks[elemName] ?? variables[elemName];
        }

        public override object GetElement(NamingElementType type, string elemName)
        {
            switch (type)
            {
                case NamingElementType.Function:
                    return functions[elemName];
                case NamingElementType.FunctionBlock:
                    return functionBlocks[elemName];
                case NamingElementType.Variable:
                    return variables[elemName];
                default:
                    return null;
            }
        }

        public override void ClearAll()
        {
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("Starting FFBNameManager.ClearAll: ");
                MainManager.WriteInfo("\tfunctions.Names.Count, before: " + functions.Names.Count);
                MainManager.WriteInfo("\tfunctionBlocks.Names.Count, before: " + functionBlocks.Names.Count);
                MainManager.WriteInfo("\tvariables.Names.Count, before: " + variables.Names.Count);
            }
            functions.Clear();
            functionBlocks.Clear();
            variables.Clear();
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("\tfunctions.Names.Count, after: " + functions.Names.Count);
                MainManager.WriteInfo("\tfunctionBlocks.Names.Count, after: " + functionBlocks.Names.Count);
                MainManager.WriteInfo("\tvariables.Names.Count, after: " + variables.Names.Count);
                MainManager.WriteInfo("FFBNameManager.ClearAll Done.");
                if (functions.Names.Count != 0 || functionBlocks.Names.Count != 0 || variables.Names.Count != 0)
                    DialogManager.ShowError(
                        string.Format(
                            "ERROR: functions.Names.Count={0}, functionBlocks.Names.Count={1}, variables.Names.Count={2}",
                            functions.Names.Count, functionBlocks.Names.Count, variables.Names.Count),
                        "Error on Clear project");

              
            }
        }
    }
}