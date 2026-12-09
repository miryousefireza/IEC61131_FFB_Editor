using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class CaseElement : ParseElement
    {
        public CaseValues ValueList;
        public Statements statements;

        public CaseElement(Verifier pVerifier)
            : base(pVerifier)
        {
            ValueList = new CaseValues(pVerifier);
            statements = new Statements(pVerifier);
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            string localIdent = ConfigFile.getTabs(identation);
            generatedCode = new Dictionary<string, string>();


            Position tempStart = generatedCodePosition.Clone();

            string rightSideCode = "";
            
       
           
            rightSideCode += "{" + ConfigFile.InsertEndLine();
            //ConfigFile.IncIndent();

            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);

            mapping.Add(mappingElem);

            if (statements != null)
            {
                foreach (Statement statement in statements)
                {
                    generatedCodePosition = getNewPosition(tempStart, rightSideCode);
                    rightSideCode += statement.GetCode(mapping, ref generatedCodePosition, identation + 1);
                }
            }
            rightSideCode += localIdent + "break;" + ConfigFile.InsertEndLine();
            //ConfigFile.DecIndent();
            rightSideCode += localIdent + "}" + ConfigFile.InsertEndLine();

            generatedCodePosition = getNewPosition(tempStart, rightSideCode);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart.Clone(), generatedCodePosition.Clone());

            
            //AddDebuggingUnCheck(ref result);

            string finalResult = "";
            string eachCaseCode = ""; // = "case: x" + rightSideCode 
            string caseSubrangeElementCode = "";
            foreach(CaseValue caseValue in ValueList)
            {
                if(caseValue is Casevalue_Subrange)
                {
                    Casevalue_Subrange casevalue_Subrange = caseValue as Casevalue_Subrange;
                    
                    for (int i = casevalue_Subrange.subrange.RangeStart; i <= casevalue_Subrange.subrange.RangeEnd; i++)
                    {
                        caseSubrangeElementCode = localIdent + "case " + i + ":" + "\r\n"; // +label;
                        eachCaseCode = caseSubrangeElementCode + rightSideCode;
                        eachCaseCode = CreateDebugStatement(ref generatedCodePosition, eachCaseCode);
                        finalResult += eachCaseCode;

                    }


                }
                else
                {
                    eachCaseCode = caseValue.GetCode(identation) + rightSideCode;
                    eachCaseCode = CreateDebugStatement(ref generatedCodePosition, eachCaseCode);
                    finalResult += eachCaseCode;
                }

                
            }
          
            
            return finalResult;
        }

        
        public override bool Verify()
        {
            bool result = true;
            // just stand alone test is being made
            if (!this.ValueList.Verify())
                result = false;
            foreach (Statement statement in statements)
                if (!statement.Verify())
                    result = false;
            return result;
        }
    }
}