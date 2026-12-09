using System.Collections;
using System.Collections.Generic;

namespace DXS.PCE.DataTypes
{
    public class MultiVariableInstance:IEnumerable
    {
        private readonly List<Variable> vars = new List<Variable>();

        public List<Variable> Vars
        {
            get { return vars; }
        }

        public IEnumerator GetEnumerator()
        {
            return Vars.GetEnumerator();
        }

        public Variable MultipleVar
        {
            get
            {
                if (Vars.Count == 0)
                    return null;
                return Vars[0];
            }
        }
        public int Multiplicity
        {
            get
            {
                return MultipleVar.Multiplicity;
            }
            set
            {
                UpdateMultipleVarInstaneCount(value);
            }
        }

        public MultiVariableInstance(VarCollection vc,Variable multiVar) 
        {
            try
            {
                Parent = vc;
                Vars.Add(multiVar);
                UpdateMultipleVarInstaneCount( Multiplicity);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
        public int  Count
        {
            get
            {
                return vars.Count;
            }
        }

        public VarCollection Parent { get; set; }

        public string PureMultiVarName
        {
            get
            {
                Variable variableBase = MultipleVar;
                if (variableBase== null)
                    return "IN";

                return variableBase.PureMultiVarName;
            }
        }
        private void UpdateMultipleVarInstaneCount(int newCount)
        {

            try                
            {
                var firstRelIndex = MultipleVar.RelativeIndex;
                if (vars.Count < newCount)
                    for (int i = Count + 1; i <= newCount; i++)
                    {
                        var v = (Variable)MultipleVar.Clone(null); //new Variable(vl, "IN" + i, VariableInputPins[0].TypeName);
                        v.RelativeIndex = (uint) (firstRelIndex+i-1);
                        v.Name = PureMultiVarName + i;
                        v.MaxCount = 0;
                        v.MinCount = 0;
                        Vars.Add(v);
                    }
                else if (Vars.Count > newCount)
                {
                    int VariableInputCount = vars.Count;
                    for (int i = VariableInputCount; i > newCount; i--)
                    {
                        Vars.RemoveAt(i-1);
                    }
                }
                int w = 1;

                foreach (var variable in vars)
                if (variable.Name!=PureMultiVarName + w++)
                {
                    variable.Name = PureMultiVarName + w++;
                }
                MultipleVar.Multiplicity = newCount;
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
        public bool IsLastVariable(Variable v)
        {
            return Vars.IndexOf(v) == Count;
        }
    }
}
