using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class While_statement : Iteration_statement
    {
        public Expression Condition;
        public Statements statements;

        public While_statement(Verifier pVerifier)
            : base(pVerifier)
        {
            statements = new Statements(pVerifier);
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            string Str;
            string result = string.Empty;

            Position tempStart = generatedCodePosition.Clone();
            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            string localIdnet = ConfigFile.getTabs(identation);

            string condition = Condition.GetCode(out Str, identation);
            result += Str;

            mapping.Add(mappingElem);

            result += localIdnet + "while ( ";
            //result = CreateDebugStatement(ref generatedCodePosition, result);

            result += condition + " ){\r\n";

            generatedCodePosition = getNewPosition(tempStart, result);
            result += statements.GetCode(mapping, ref generatedCodePosition, identation + 1);

            Str = ConfigFile.InsertTabs(1, Str);
            result += Str;
            result += localIdnet + "}\r\n";
            result = CreateDebugStatement(ref generatedCodePosition, result);

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            return result;
        }

        
        public override bool Verify()
        {
            bool result = true;
            if (!verifier.VerifyBooleanExpression(Condition))
                result = false;
            foreach (Statement st in statements)
                if (!st.Verify())
                    result = false;
            return result;
        }
    }
}