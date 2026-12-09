using System;
using System.Collections.Generic;
namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ParamAssignments : PositionableList
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        public ParamAssignments(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public ParamAssignment this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (ParamAssignment)(List[index]);
                return null;
            }
        }

        /// <summary>
        /// Add element
        /// </summary>
        /// <param name="paramAssignment"></param>
        public void Add(ParamAssignment paramAssignment)
        {
            List.Add(paramAssignment);
        }

        /// <summary>
        /// Add list
        /// </summary>
        /// <param name="paramAssignments"></param>
        public void Add(ParamAssignments paramAssignments)
        {
            for (int i = 0; i <= paramAssignments.Count - 1; i++)
            {
                List.Add(paramAssignments[i]);
            }
        }

        /// <summary>
        /// Remove element
        /// </summary>
        /// <param name="index"></param>
        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public bool findParamByName()
        {
            bool result = false;
            foreach (ParamAssignment paramAssignment in this)
                    if (! string.IsNullOrEmpty(paramAssignment.ParameterName))
                        result = true;
            return result;
        }

        public ParamAssignment GetParamAssignmentByParamName(string paramName)
        {
            foreach(ParamAssignment pa in this)
                if (string.Equals(pa.ParameterName,paramName,StringComparison.CurrentCultureIgnoreCase))
                    return pa;
            return null;
        }

        private ParamAssignments getProperOrder()
        {
            if (!findParamByName())
                return this;
            return this; //TODO: complete to return Appropriate Order
        }

        public override string GetCode(int identation)
        {
            ParamAssignments subject = this;
            if (!findParamByName())
                subject = this.getProperOrder();
            string result = "";
            if (subject.Count > 0)
                result = subject[0].GetCode(identation);
            for (int i = 1; i <= subject.Count - 1; i++)
                result += "," + subject[i].GetCode(identation);
            return result;
        }

        public ParamAssignments getInparamAssignmentList()
        {
            ParamAssignments result = new ParamAssignments(verifier);
            foreach (ParamAssignment pa in this)
                if (pa is ParamAssignment_InParam)
                    result.Add(pa);
            return result;
        }

        public override bool Verify()
        {
            foreach (ParamAssignment p in this)
                if (!p.Verify())
                    return false;
            return true;
        }

        public List<ParamAssignment_InParam> InParamAssignments
        {
            get
            {
                var res = new List<ParamAssignment_InParam>();
                foreach (var o in this)
                if (o is ParamAssignment_InParam)
                {
                    res.Add((ParamAssignment_InParam)o);
                }
                return res;
            }
        }
        public List<ParamAssignment_OutParam> OutParamAssignments
        {
            get
            {
                var res = new List<ParamAssignment_OutParam>();
                foreach (var o in this)
                if (o is ParamAssignment_OutParam)
                {
                    res.Add((ParamAssignment_OutParam)o);
                }
                return res;
            }
        }
    }
}