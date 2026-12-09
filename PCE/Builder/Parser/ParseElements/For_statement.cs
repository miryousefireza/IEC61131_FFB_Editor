using System;
using System.Collections.Generic;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class For_statement : Iteration_statement
    {
        public For_statement(Verifier pVerifier)
            : base(pVerifier)
        {
            forList = new ForList(pVerifier);
            statements = new Statements(pVerifier);
        }

        public VariableRefrence controlVariableRefrence;
        public ForList forList;
        public Statements statements;

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            string result = "";
            try
            {
                Position tempStart = generatedCodePosition.Clone();
                Mapping mappingElem = new Mapping(this);
                string localIdent = ConfigFile.getTabs(identation);
                mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);


                string fromExp;
                string toExp;
                string byExp = "";
                string fromString = forList.FromExpression.GetCode(out fromExp, identation);
                string toString = forList.ToExpression.GetCode(out toExp, identation);
                string byString = "";
                if (forList.ByExpression != null)
                    byString = forList.ByExpression.GetCode(out byExp, identation);
                result += fromExp + toExp + byExp;
                result += "for ( ";
                result += controlVariableRefrence.GetCode(identation) + " = ";
                result += fromString + "; ";
                result += controlVariableRefrence.GetCode(identation) + " <= ";
                result += toString + "; ";
                if (forList.ByExpression != null)
                {
                    result += controlVariableRefrence.GetCode(identation) + " += ";
                    result += byString + "  ){\r\n";
                }
                else
                    result += controlVariableRefrence.GetCode(identation) + " += 1" + "  ){\r\n";

                generatedCodePosition = getNewPosition(tempStart, result);
                result += statements.GetCode(mapping, ref generatedCodePosition, identation + 1);

                result += ConfigFile.InsertTabs(1, fromExp) + ConfigFile.InsertTabs(1, toExp) +
                          ConfigFile.InsertTabs(1, byExp);
                result += localIdent + "}\r\n";

                generatedCodePosition = getNewPosition(tempStart, result);
                mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());
                mapping.Add(mappingElem);

                result = CreateDebugStatement(ref generatedCodePosition, result);

                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return "";
            }
        }

        
        public override bool Verify()
        {
            bool result = true;
            //verifing contrl Variable
            if (!controlVariableRefrence.Verify())
                result = false;
            //verifing for list
            if (!forList.Verify())
                result = false;
            //verifing Statements
            foreach (Statement tmpstatement in statements)
                if (!tmpstatement.Verify())
                    result = false;
            return result;
        }
    }
}