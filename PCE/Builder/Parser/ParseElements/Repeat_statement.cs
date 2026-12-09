using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Repeat_statement : Iteration_statement
    {
        public Statements statements;
        public Expression Condition;

        public Repeat_statement(Verifier pVerifier)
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
            string result = "";
            string condition = Condition.GetCode(out Str, identation + 1);

            Position tempStart = generatedCodePosition.Clone();

            string localIdent = ConfigFile.getTabs(identation);

            result += localIdent + "do {\r\n";
            Mapping mappingElem = new Mapping(this);
            mapping.Add(mappingElem);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);

            generatedCodePosition = getNewPosition(tempStart, result);
            result += statements.GetCode(mapping, ref generatedCodePosition, identation + 1);

            //TODO: Generating the proper code for its condition
            Mapping conditionMappingElem = new Mapping(this);
            conditionMappingElem.editorLocation =
                new SourceCodeLocation(this.Condition.StartPosition, this.Condition.EndPosition);

           // result = CreateDebugStatement(ref generatedCodePosition, result);

            mapping.Add(conditionMappingElem /*this.Condition*/);
            Position conditionStart = getNewPosition(tempStart, result);

            result += Str;
            result += localIdent + "} while ( ";
            result += condition + " );\r\n";

            result = CreateDebugStatement(ref generatedCodePosition, result);

            //setting the end and start position of the generated code
            generatedCodePosition = getNewPosition(tempStart, result);
            conditionMappingElem.GeneratedCodeLocation =
                new SourceCodeLocation(conditionStart, generatedCodePosition.Clone());
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            return result;
        }

        
        public override bool Verify()
        {
            bool result = true;
            if (!verifier.VerifyBooleanExpression(Condition))
                result = false;
            foreach (Statement st in statements)
            {
                if (!st.Verify())
                    result = false;
            }
            return result;
        }
    }
}