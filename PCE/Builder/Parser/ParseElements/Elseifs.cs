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
    public class Elseifs : PositionableList
    {
        public Elseifs(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Elseif this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Elseif)(List[index]);
                return null;
            }
        }

        public void Add(Elseif elseif)
        {
            List.Add(elseif);
        }

        public void Add(Elseifs elseifs)
        {
            foreach (Elseif elseif in elseifs)
                List.Add(elseif);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public override string GetCode(List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            string result = "";
            if (this.Count > 0)
            {
                result += this[0].GetCode(mapping, ref generatedCodePosition, identation);
            }
            for (int i = 1; i <= Count - 1; i++)
            {
                result += this[i].GetCode(mapping, ref generatedCodePosition, identation);
            }
            return result;
        }

        public override bool Verify()
        {
            try
            {
                foreach (Elseif p in this)
                    if (!p.Verify())
                        return false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }
    }
}