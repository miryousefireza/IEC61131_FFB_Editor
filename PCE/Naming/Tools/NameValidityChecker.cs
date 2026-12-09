using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Naming.Tools
{
    public enum StructureType
    {
        Pou,
        Variable,
        Element,
        TreeNode,
        General,
        BlockTag
    }

    public class NameValidityChecker
    {
        private static readonly List<string> reservedWords;

        static NameValidityChecker()
        {
            reservedWords = new List<string>();
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "ReservedWords.txt");

            if (!File.Exists(path))
                return;

            StreamReader sr = File.OpenText(path);
            string content = sr.ReadToEnd();
            sr.Close();
            var names = content.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var name in names)
                reservedWords.Add(name.Trim().ToLower());
        }

        public static bool IsValidVariableName(string name, PouBase pou,out string additionalInfo)
        {
            if (!IsValidUnreservedName(name, null, StructureType.Variable,out additionalInfo))
                return false;
            if (pou != null && pou.Body is BodyFbd)
            {
                if (pou.NameManager.ElementNameExists(NamingElementType.Function, name)
                    || pou.NameManager.ElementNameExists(NamingElementType.FunctionBlock, name))
                {
                    additionalInfo = "Name already exists";
                    return false;
                }
                /*
                                var blocks = new List<FbdFunctionBlock>();
                                ((BodyFbd) pou.Body).getAllBlocks(blocks, false);
                                foreach (FbdFunctionBlock block in blocks)
                                    if (block.BlockTag.Equals(name, StringComparison.InvariantCultureIgnoreCase))
                */
            }
            additionalInfo = "";
            return true;
        }

        //to be removed
        public static bool IsDuplicate(string name, IList<string> existings)
        {
            foreach (string cur in existings)
                if (string.Equals(name, cur, StringComparison.CurrentCultureIgnoreCase))
                    return true;
            return false;
        }

        public static bool IsValidUnreservedName(string name, PouBase self, StructureType type,out string additionalInfo)
        {
            var res = true;
            if (!IsValidStructurally(name, type))
            {
                additionalInfo = "Invalid Structure";
                res = false;
                return res;
            }
            if(IsExistingPouName(name, self))
            {
                additionalInfo = "Is existing \"PouName\"";
                res = false;
                return res;

            }
            additionalInfo = "";
            return res;
        }

        public static bool IsValidStructurally(string name, StructureType type)
        {
            var regex = GetStructure(type);
            bool res = !string.IsNullOrEmpty(name) && regex.IsMatch(name);
            res &= !IsKeyWord(name);
            return res;
        }

        public static bool IsReservedWordOrExistingPouName(string name, PouBase self)
        {
            bool isReserved = IsKeyWord(name);
            if (!isReserved)
                isReserved = IsExistingPouName(name, self);

            return isReserved;
        }

        private static Regex GetStructure(StructureType type)
        {
            switch (type)
            {
                case StructureType.Pou:
                    return new Regex("^[_a-zA-Z][_a-zA-Z0-9_]*$", RegexOptions.Compiled);
                case StructureType.Variable:
                    return new Regex("^[_a-zA-Z][_a-zA-Z0-9_]*$", RegexOptions.Compiled);
                case StructureType.Element:
                    return new Regex("^[a-zA-Z][_a-zA-Z0-9_]*$", RegexOptions.Compiled);
                case StructureType.TreeNode:
                    return new Regex("^[a-zA-Z][_a-zA-Z0-9_]*$", RegexOptions.Compiled);
                case StructureType.General:
                    return new Regex("^[a-zA-Z][_a-zA-Z0-9_]*$", RegexOptions.Compiled);
                case StructureType.BlockTag:
                    return new Regex("^[a-zA-Z][_a-zA-Z0-9_]*$", RegexOptions.Compiled);
                default:
                    return new Regex("^[a-zA-Z][_a-zA-Z0-9_]*$", RegexOptions.Compiled);
            }
        }

        private static bool IsExistingPouName(string name, PouBase self)
        {
            bool isReserved = false;
            var fd = BlockDepository.Instance.FunctionDepository[name];
            isReserved |= fd != null && ((self == null) ? true : !fd.Equals(self));
            var fbd = BlockDepository.Instance.FunctionBlockDepository[name];
            isReserved |= (fbd != null ) && ((self == null) ? true : !fbd.Equals(self));
            return isReserved;
        }

        private static bool IsKeyWord(string name)
        {
            return reservedWords.Contains(name.ToLower());
        }

       
    }
}