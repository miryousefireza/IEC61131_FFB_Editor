using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Case_statement : Selection_statement
    {
        public Expression caseExpression;
        public CaseElements caseElements;
        public Statements elseCase_statement;

        public Case_statement(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            Position tempStart = generatedCodePosition.Clone();
            string localIdent = ConfigFile.getTabs(identation);
            string result = localIdent;
            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);

            string Str;
            result += localIdent + "switch (" + caseExpression.GetCode(out Str, identation) + "){" +
                      ConfigFile.InsertEndLine();
            if (caseElements != null)
                foreach (CaseElement element in caseElements)
                {
                    generatedCodePosition = getNewPosition(tempStart, result);
                    result += element.GetCode(mapping, ref generatedCodePosition, identation + 1);
                }

            if (elseCase_statement != null)
            {
                result += ConfigFile.getTabs(identation + 1) + "default:\r\n";
                Mapping tempMappingElem = new Mapping(this);
                tempMappingElem.editorLocation =
                    new SourceCodeLocation(elseCase_statement.StartPosition, elseCase_statement.EndPosition);
                mapping.Add(tempMappingElem);

                generatedCodePosition = getNewPosition(tempStart, result);
                foreach (Statement st in elseCase_statement)
                {
                    Position tempStart2 = generatedCodePosition.Clone();
                    string caseItemCode = st.GetCode(mapping, ref generatedCodePosition, identation + 2);

                    result += caseItemCode;
                    tempMappingElem.GeneratedCodeLocation =
                        new SourceCodeLocation(tempStart2, generatedCodePosition.Clone());
                }

            }

            ConfigFile.DecIndent();
            result += localIdent + "}\r\n";

            result = CreateDebugStatement(ref generatedCodePosition, result);

            generatedCodePosition = getNewPosition(tempStart, Str + result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            return Str + result;
        }

        
        public override bool Verify()
        {
            bool result = true;
            if (!caseExpression.Verify())
                result = false;

            ExpandedCaseValues expandedCaseValues = new ExpandedCaseValues();
            foreach (CaseElement caseElement in caseElements)
            {
                /// checking caseElement statemets validity
                if (!caseElement.Verify())
                    result = false;
                foreach (CaseValue caseValue in caseElement.ValueList)
                    if (caseValue is CaseValue_Enum)
                    {
                        CaseValue_Enum e = (CaseValue_Enum)caseValue;
                        if (!expandedCaseValues.Add(e.enumerated_Value.enumerated_value))
                        {
                            verifier.ShowVerificationError(e.StartPosition, e.EndPosition,
                                                           "Duplicate case label \"" + e.enumerated_Value + "\"");
                            result = false;
                        }
                    }
                    else if (caseValue is Casevalue_Integer)
                    {
                        Casevalue_Integer e = (Casevalue_Integer)caseValue;
                        if (!expandedCaseValues.Add(e.Value))
                        {
                            verifier.ShowVerificationError(e.StartPosition, e.EndPosition,
                                                           "Duplicate case label \"" + e.Value + "\"");
                            result = false;
                        }
                    }
                    else if (caseValue is Casevalue_Subrange)
                    {
                        Casevalue_Subrange e = (Casevalue_Subrange)caseValue;
                        for (int i = e.subrange.RangeStart; i <= e.subrange.RangeEnd; i++)
                        {
                            if (!expandedCaseValues.Add(i))
                            {
                                verifier.ShowVerificationError(e.StartPosition, e.EndPosition,
                                                               "Duplicate case label \"" + e.subrange + "\" Value " + i);
                                result = false;
                            }
                        }
                    }
            }
            if (elseCase_statement != null)
            {
                foreach (Statement statement in elseCase_statement)
                {
                    if (!statement.Verify())
                        result = false;
                }
            }

            return result;
        }
    }

}