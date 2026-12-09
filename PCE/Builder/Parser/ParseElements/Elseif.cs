using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Elseif : ParseElement
    {
        
        public Expression Condition;

        
        public Statements statements;

        public Elseif(Verifier pVerifier)
            : base(pVerifier)
        {
            statements = new Statements(pVerifier);
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            string localIdent = ConfigFile.getTabs(identation);
            generatedCode = new Dictionary<string, string>();


            Position tempStart = generatedCodePosition.Clone();
            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);

            string result = "";
            string Str;
            result += localIdent + "else {\r\n";
            int elseifId;
           // result += CreateCheckStatement(ref generatedCodePosition, out elseifId);
            //AddDebuggingCheck(ref result);

            string condition = Condition.GetCode(out Str, identation + 1);
            result += Str;
            result += ConfigFile.getTabs(identation + 1) + "if( ";
            result += condition + " ){\r\n" ;
            result += CreateCheckStatement(ref generatedCodePosition, out elseifId);
            generatedCodePosition = getNewPosition(tempStart, result);
            if (statements != null)
            {
                result += statements.GetCode(mapping, ref generatedCodePosition, identation + 2);
            }

            result += CreateUncheckStatment(ref generatedCodePosition, elseifId);
            result += ConfigFile.getTabs(identation + 1) + "}\r\n";

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());
            //result += CreateUncheckStatment(ref generatedCodePosition, elseifId);
            return result;
        }



        
        public override bool Verify()
        {
            bool result = true;
            try
            {
                if (!verifier.VerifyBooleanExpression(Condition))
                    result = false;
                foreach (Statement statement in statements)
                    if (!statement.Verify())
                        result = false;
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return result;
        }
    }
}