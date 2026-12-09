using System;
using System.Collections.Generic;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Statements : PositionableList
    {
        public Statements(Verifier pVerifier)
            : base(pVerifier)
        {
        }


        public Statement this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Statement) (List[index]);
                return null;
            }
        }


        public void Add(Statement statement)
        {
            List.Add(statement);
        }


        public void Remove(int index)
        {
            List.RemoveAt(index);
        }


        public override bool Verify()
        {
            bool result = true;
            foreach (Statement statement in this)
                try
                {
                    if (!statement.Verify())
                        result = false;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            return result;
        }


        public override string GetCode(List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            Position tempStart = generatedCodePosition.Clone();
            string result = "";
            ConfigFile.IncIndent();
            long statementGetCodeTime = 0;
            foreach (Statement statement in this)
            {
                try
                {
                    if (CodeGenerator.CodeGenerator.ShouldCancelBuildThread)
                        return result;
                    generatedCodePosition = getNewPosition(tempStart, result);
                    long t1 = DateTime.Now.Ticks;
                    var assignmentCode = statement.GetCode(mapping, ref generatedCodePosition, identation);
                    result += assignmentCode;
                    statementGetCodeTime += DateTime.Now.Ticks - t1;
                    result += ConfigFile.InsertEndLine();
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            TimeSpan ts = new TimeSpan(statementGetCodeTime);
            //if (verifier != null && verifier.VariableManager != null && verifier.VariableManager.Pou != null)
            //    MainManager.WriteInfo("Statement GetCode Time for " + verifier.VariableManager.Pou.Name + " :" + ts);

            ConfigFile.DecIndent();
            return result;
        }
    }
}