using System;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Type_init_decls : PositionableList
    {
        public Type_init_decls(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Type_init_decl this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Type_init_decl)(List[index]);
                return null;
            }
        }

        public void Add(Type_init_decl type_init_decl)
        {
            List.Add(type_init_decl);
        }

        public void Add(Type_init_decls type_init_decls)
        {
            foreach (Type_init_decl type_init_decl in type_init_decls)
                Add(type_init_decl);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public override bool Verify()
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}