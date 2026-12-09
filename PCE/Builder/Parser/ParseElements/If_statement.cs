using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class If_statement : Selection_statement
    {
        public Expression Condition;
        public Statements thenStatements;
        public Statements elseStatements;
        public Elseifs elseifs;

        public If_statement(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public If_statement(Statements pthenstatements, Statements pelseStatements, Verifier pVerifier)
            : base(pVerifier)
        {
            thenStatements = pthenstatements;
            elseStatements = pelseStatements;
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            string Str;
            string localIdent = ConfigFile.getTabs(identation);
            //TASHAROFI
            string result = string.Empty;
            int ifBPID;
          //  result += CreateCheckStatement(ref generatedCodePosition, out ifBPID);
            string condition = Condition.GetCode(out Str, identation);

            Position tempStart = generatedCodePosition.Clone();
            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);

            result += Str;

            result += localIdent + "if (";
            result += condition + "){\r\n" ;
            result += CreateCheckStatement(ref generatedCodePosition, out ifBPID);
            if (thenStatements != null)
            {
                generatedCodePosition = getNewPosition(tempStart, result);
               // result += CreateUncheckStatment(ref generatedCodePosition, ifBPID);
                result += thenStatements.GetCode(mapping, ref generatedCodePosition, identation + 1);
            }
            result += CreateUncheckStatment(ref generatedCodePosition, ifBPID);
            result += localIdent + "}\r\n";

            generatedCodePosition = getNewPosition(tempStart, result);

            if (elseifs != null)
                foreach (Elseif elseif in elseifs)
                {
                    string tmp_Str;
                   // result += CreateUncheckStatment(ref generatedCodePosition, ifBPID);
                    result += elseif.GetCode(out tmp_Str, mapping, ref generatedCodePosition, identation);
                }


            int elseifCount = elseifs != null ? elseifs.Count : 0;
            if (elseStatements != null)//Creating Else Statemnt Code
            {
                result += ConfigFile.getTabs(elseifCount + identation) + "else {\r\n";
                result += CreateCheckStatement(ref generatedCodePosition, out ifBPID);
               // result += Debugging.DebuggerDesignEngine.Instance.CreateUncheckStatment(ifBPID);
                generatedCodePosition = getNewPosition(tempStart, result);
                result += elseStatements.GetCode(mapping, ref generatedCodePosition, elseifCount + identation + 1);
                result += Debugging.DebuggerDesignEngine.Instance.CreateUncheckStatment(ifBPID);
                result += ConfigFile.getTabs(elseifCount + identation) + "}\r\n";
            }
            if (elseifs != null)
            {
                for (int i = 0; i < elseifs.Count; i++)
                    result += ConfigFile.getTabs(identation + elseifs.Count - i - 1) + "}\r\n";
            }
            if (elseStatements == null)
            {
                /*result += ConfigFile.getTabs(elseifCount + identation) + " else " + Debugging.DebuggerDesignEngine.Instance.CreateUncheckStatment(ifBPID)*/;
            }
            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart.Clone(), generatedCodePosition.Clone());
            return result;
        }

        public override bool Verify()
        {
            bool result = true;
            if (!verifier.VerifyBooleanExpression(Condition))
                result = false;
            if (!thenStatements.Verify())
                result = false;
            if (elseifs != null)
                if (!elseifs.Verify())
                    result = false;
            return result;
        }
    }
}