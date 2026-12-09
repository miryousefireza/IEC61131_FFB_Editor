using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticIL_SubrangeEnum
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            switch ((RuleConstantsIL)production.Id)
            {
                #region Subrange / Enumerated

                /// <c> <subrange> ::= NumDot &#39;.&#39; <signed_integer> </c>
                case RuleConstantsIL.RULE_SUBRANGE_DOTDOT:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Subrange subrange = new Subrange(Semantics.Verifier);
                        long intVal = stack.PopInteger(out eposition);
                        if ((int)intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                           intVal.ToString() +
                                                           " Is out of range.( Integer expected )");
                        }
                        subrange.RangeEnd = (int)intVal;
                        stack.PopString(); // remove ".."
                        intVal = stack.PopInteger(out position);
                        if ((int)intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                           intVal.ToString() +
                                                           " Is out of range.( Integer expected )");
                        }
                        subrange.RangeStart = (int)intVal;
                        subrange.StartPosition = position;
                        subrange.EndPosition = eposition;
                        subrange.ValidatePosition();
                        subrange.StartFromEndPoint();

                        stack.Push(subrange, position);
                        break;
                    }
                /// <c> <subranges> ::= <subrange> </c>	107
                case RuleConstantsIL.RULE_SUBRANGES:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Subrange subrange = (Subrange)stack.Pop();
                        position = subrange.StartPosition;
                        eposition = subrange.EndPosition;
                        Subranges subranges = new Subranges(Semantics.Verifier);
                        subranges.Add(subrange);
                        subranges.StartPosition = position;
                        subranges.EndPosition = eposition;
                        subranges.ValidatePosition();
                        subranges.StartFromEndPoint();

                        stack.Push(subranges, position);
                        break;
                    }
                /// <c> <subranges> ::= <subrange> &#39;,&#39; <subranges> </c>	108
                case RuleConstantsIL.RULE_SUBRANGES_COMMA:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Subranges subranges = (Subranges)stack.Pop();
                        eposition = subranges.EndPosition;
                        stack.PopString(); // remove ","
                        Subrange subrange = (Subrange)stack.Pop();
                        position = subrange.StartPosition;
                        subranges.Add(subrange);
                        subranges.StartPosition = position;
                        subranges.EndPosition = eposition;
                        subranges.ValidatePosition();
                        subranges.StartFromEndPoint();

                        stack.Push(subranges, position);
                        break;
                    }
                /// <c> <enumerated_values> ::= <enumerated_value> </c>
                case RuleConstantsIL.RULE_ENUMERATED_VALUES:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Enumerated_Value enumerated_Value = (Enumerated_Value)stack.Pop();
                        position = enumerated_Value.StartPosition;
                        eposition = enumerated_Value.EndPosition;
                        Enumerated_Values Enumerated_Values = new Enumerated_Values(Semantics.Verifier);
                        Enumerated_Values.Add(enumerated_Value);
                        Enumerated_Values.StartPosition = position;
                        Enumerated_Values.EndPosition = eposition;
                        Enumerated_Values.ValidatePosition();
                        Enumerated_Values.StartFromEndPoint();

                        stack.Push(Enumerated_Values, position);
                        break;
                    }
                /// <c> <enumerated_values> ::= <enumerated_value> &#39;,&#39; <enumerated_values> </c>
                case RuleConstantsIL.RULE_ENUMERATED_VALUES_COMMA:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Enumerated_Values enumerated_Values = stack.popEnumerated_Values();
                        eposition = enumerated_Values.EndPosition;
                        stack.PopString(); // Remove ","
                        Enumerated_Value enumerated_Value = stack.popEnumerated_Value();
                        position = enumerated_Value.StartPosition;
                        enumerated_Values.Add(enumerated_Value);
                        enumerated_Value.StartPosition = position;
                        enumerated_Value.EndPosition = eposition;
                        enumerated_Value.ValidatePosition();
                        enumerated_Value.StartFromEndPoint();

                        stack.Push(enumerated_Values, position);
                        break;
                    }

                /// <c> <enumerated_value> ::= identifierNumSign identifier </c>
                case RuleConstantsIL.RULE_ENUMERATED_VALUE_IDENTIFIERNUMSIGN_IDENTIFIER:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        string Value = stack.PopString(out eposition);
                        string TypeName = stack.PopString(out position); // pop identifierNumSign
                        TypeName = TypeName.Substring(0, TypeName.Length - 1); // remove "#"
                        Enumerated_Value enVal = new Enumerated_Value(Semantics.Verifier, TypeName, Value);
                        enVal.StartPosition = position;
                        enVal.EndPosition = eposition;
                        enVal.ValidatePosition();
                        enVal.StartFromEndPoint();

                        stack.Push(enVal, position);
                        break;
                    }

                #endregion
            }
        }
    }
}
