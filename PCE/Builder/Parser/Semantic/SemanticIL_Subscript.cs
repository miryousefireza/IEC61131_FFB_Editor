using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticIL_Subscript
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            switch ((RuleConstantsIL)production.Id)
            {
                #region Subscript

                /// <c> <subscripts> ::= <subscript> </c>	147
                case RuleConstantsIL.RULE_SUBSCRIPTS:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        SubScripts subScripts = new SubScripts(Semantics.Verifier);
                        SubScript subscript = (SubScript)stack.Pop(out position);

                        subScripts.StartPosition = position;
                        subScripts.EndPosition = eposition;
                        subScripts.ValidatePosition();
                        subScripts.StartFromEndPoint();
                        subScripts.Add(subscript);

                        stack.Push(subScripts, position);
                        break;
                    }
                /// <c> <subscripts> ::= <subscript> &#39;,&#39; <subscripts> </c>	148
                case RuleConstantsIL.RULE_SUBSCRIPTS_COMMA:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        SubScripts subScripts = (SubScripts)stack.Pop(out eposition);
                        stack.PopString(); // remove ","
                        SubScript subscript = (SubScript)stack.Pop(out position);
                        SubScripts newSubscripts = new SubScripts(Semantics.Verifier);
                        newSubscripts.Add(subscript);
                        newSubscripts.Add(subScripts);
                        newSubscripts.StartPosition = position;
                        newSubscripts.EndPosition = eposition;
                        newSubscripts.ValidatePosition();
                        newSubscripts.StartFromEndPoint();
                        newSubscripts.Add(subscript);

                        stack.Push(newSubscripts, position);
                        break;
                    }
                /// <c> <subscript_list> ::= &#39;[&#39; <subscripts> &#39;]&#39; </c>	149
                case RuleConstantsIL.RULE_SUBSCRIPT_LIST_LBRACKET_RBRACKET:
                    {
                        stack.Pop();
                        stack.Remove(1);
                        break;
                    }
                /// <c> <subscript> ::= <expression> </c>	150
                case RuleConstantsIL.RULE_SUBSCRIPT:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        SubScript subScript = new SubScript(Semantics.Verifier, (Expression)stack.Pop());

                        subScript.StartPosition = position;
                        subScript.EndPosition = eposition;
                        subScript.ValidatePosition();
                        subScript.StartFromEndPoint();


                        stack.Push(subScript, position);
                        break;
                    }

                #endregion Subscript
            }
        }
    }
}
