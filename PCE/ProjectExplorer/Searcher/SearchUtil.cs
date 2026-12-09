using System;
using System.Collections;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.FBD;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class SearchUtil
    {
        public static void AddUnexisting(IList list, object obj)
        {
            if (list == null || obj == null)
                return;

            if (!list.Contains(obj))
            {
                list.Add(obj);
            }
            else //KE: This code was added at 910607 because Contains for this list seems to compare "Name" only
            {
                if (list[list.IndexOf(obj)] != obj)
                    list.Add(obj);
            }
        }

        public static void AddUnexisting(IList list, IList obj)
        {
            if (list == null || obj == null || obj.Count == 0)
                return;
            foreach (object o in obj)
                if (!list.Contains(o))
                    list.Add(o);
        }

        public static void AddAllUnexisting(IList list, IEnumerable toBeAddeds)
        {
            if (list == null || toBeAddeds == null)
                return;

            foreach (object obj in toBeAddeds)
            {
                if (!list.Contains(obj))
                    list.Add(obj);
            }
        }

        public static bool NodeNameStartsWith(TreeNode node, string text)
        {
            return node.Text.StartsWith(text, StringComparison.CurrentCultureIgnoreCase) ||
                   node.Name.StartsWith(text, StringComparison.CurrentCultureIgnoreCase);
        }

        public static bool isEmpty(string regexStr)
        {
            return regexStr.Equals("\\S*");
        }

        public static bool deviceNameMatched(FbdFunctionFunctionBlockBase ffbInst1, string deviceName)
        {
            if (string.IsNullOrEmpty(deviceName))
                return true;
            bool matchesEmptyStr = deviceName.Trim().Equals("\\S*");
            if (!(ffbInst1 is FbdDeviceBlock))
                return matchesEmptyStr;

            var ffbInst = (FbdDeviceBlock) ffbInst1;
            if ((Regex.IsMatch(deviceName, "unassigned", RegexOptions.IgnoreCase) &&
                 ffbInst.DeployedOnDevice == null)
                ||
                (ffbInst.DeployedOnDevice != null &&
                 ProjectSearcher.isMatch(ffbInst.DeployedOnDevice.NodeName, deviceName))
                ||
                (ffbInst.DeployedOnDevice == null && matchesEmptyStr))
                return true;
            return false;
        }

        public static bool typeNameMatched(FbdFunctionFunctionBlockBase fbBase, string typeName)
        {
            if (typeName == null)
                return true;

            if (fbBase.TypeName != null && ProjectSearcher.isExactMatch(fbBase.TypeName, typeName))
                return true;
            return false;
        }

        public static bool tagNameMatched(FbdFunctionFunctionBlockBase fbBase, string tagName)
        {
            if (ProjectSearcher.isMatch(fbBase.Description, tagName))
                return true;
            return false;
        }

        public static bool varNameMatched(VariableBase var, string name)
        {
            if (name == null)
                return true;

            if (var!=null&& ProjectSearcher.isMatch(var.Name, name))
                return true;
            return false;
        }

        public static bool varTypeMatched(VariableBase var, string type)
        {
            if (type == null)
                return true;

            if (ProjectSearcher.isMatch(var.TypeName, type))
                return true;
            return false;
        }

        public static bool varClassMatched(VariableBase v, VariableClass varClass)
        {
            if (varClass == VariableClass.None || v.VarClass == varClass)
                return true;
            return false;
        }
    }
}