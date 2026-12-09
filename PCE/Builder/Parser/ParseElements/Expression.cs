using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    [Serializable]
    public abstract class Expression : ParseElement
    {
        protected Expression(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        protected string cast;
        public string Cast
        {
            get
            {
                if (string.IsNullOrEmpty(cast))
                    return DefaultCast;
                return cast;

            }
            set
            {
                cast = value;
            }
        }

        public override bool Verify()
        {
            if ( !string.IsNullOrEmpty(Cast) && (CastDataType!=null&&  (CastDataType.getComposition() != TComposition.Basic/* && CastDataType.getComposition() != TComposition.Enumerated&&
                CastDataType.getComposition() != TComposition.Subrange*/)||(CastDataType!=null&&CastDataType !=TypeManager.Instance.GetDataType(GenericTypesEnum.ANY.ToString())&&this.NonCastResultType.getComposition()!=TComposition.None&&  this.NonCastResultType.getComposition()!=CastDataType.getComposition()) ))
                return false;

            return true;
        }


        public abstract string DefaultCast
        {
            get;
        }
       
        public abstract DataType NonCastResultType { get; }

        public DataType CastDataType
        {
            get
            {

                if (string.IsNullOrEmpty(Cast))
                    return TypeManager.Instance.GetDataType(GenericTypesEnum.ANY.ToString());
                var dt = TypeManager.Instance.GetDataType(Cast);
                return dt;

            }
        }

        public override DataType getResultType()
        {
            if (!string.IsNullOrEmpty(Cast) && Cast.ToLower() != GenericTypesEnum.ANY.ToString().ToLower())
            {
                var dt = CastDataType;
                if (dt != null)
                    return dt;
            }
            var res = NonCastResultType;
            return res;
        }

    }

}