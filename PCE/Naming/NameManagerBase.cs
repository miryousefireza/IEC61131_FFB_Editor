using System.Collections;
using System.Collections.Generic;

namespace DXS.PCE.Naming
{
    public enum NamingElementType
    {
        Function,
        FunctionBlock,
        TreeNode,
        Variable,
        Action,
        Transition,
        SFCElement
    }

    public abstract class NameManagerBase
    {
        public static object lockObject = new object();

        public abstract object GetElement(string elemName);
        public abstract string GetNewName(NamingElementType type, string baseName, List<string> ignoreList);
        public abstract bool AddElement(object element);
        public abstract bool RemoveElement(object element);
        public abstract bool RenameElement(NamingElementType type, string oldName, string newName, object value);
        public abstract bool ElementNameExists(NamingElementType type, string name, object bypassElement);
        public abstract void ClearAll();



        public virtual object GetElement(NamingElementType type, string elemName)
        {
            return null;
        }

        public bool ElementNameExists(NamingElementType type, string name)
        {
            return ElementNameExists(type, name, null);
        }

        public static string[] ConvertToArray(ICollection collection)
        {
            if (collection == null)
                return new string[0];

            var array = new string[collection.Count];
            collection.CopyTo(array, 0);
            return array;
        }

    }
}