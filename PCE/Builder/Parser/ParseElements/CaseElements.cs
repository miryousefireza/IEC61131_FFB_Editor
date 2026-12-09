using System;
using System.Collections;
using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main.Migrate;
using DXS.PCE.NetworkTreeView;
using Enum = System.Enum;
namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class CaseElements : PositionableList
    {
        public CaseElements(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public CaseElement this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (CaseElement)(List[index]);
                return null;
            }
        }

        public void Add(CaseElement caseElement)
        {
            List.Add(caseElement);
        }

        public void Add(CaseElements caseElements)
        {
            foreach (CaseElement caseElement in caseElements)
            {
                List.Add(caseElement);
            }
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public override string GetCode(List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            string localIdent = ConfigFile.getTabs(identation);
            string result = "";
            if (Count > 0)
                result = localIdent + this[0].GetCode(mapping, ref generatedCodePosition, identation);
            for (int i = 1; i <= Count - 1; i++)
            {
                if (result.Length > 0 && result.Substring(result.Length - 1, 1) != "\n")
                    result += "\r\n" + localIdent + this[i].GetCode(mapping, ref generatedCodePosition, identation);
                else
                    result += localIdent + this[i].GetCode(mapping, ref generatedCodePosition, identation);
            }
            return result;
        }

        public override bool Verify()
        {
            foreach (CaseElement p in this)
                if (!p.Verify())
                    return false;
            return true;
        }
    }
}