using System;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.Literals;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticsST
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            try
            {
                SemanticsST_Declarations.Apply(production, stack);
                SemanticsST_Declarations2.Apply(production, stack);
                SemanticsST_DeclarationsLiterals.Apply(production,stack);
                SemanticsST_Program.Apply(production, stack);
                switch ((RuleConstantsST) production.Id)
                {
                        #region Subrange / Enumerated

                        /// <c> <subrange> ::= NumDot &#39;.&#39; <signed_integer> </c>
                    case RuleConstantsST.RULE_SUBRANGE_DOTDOT:
                        {
                            Position position ;
                            Position eposition ;
                            var subrange = new Subrange(Semantics.Verifier);
                            long intVal = stack.PopInteger(out eposition);
                            if ((int) intVal != intVal)
                            {
                                Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                         string.Format("{0} Is out of range.( Integer expected )", intVal.ToString()));
                            }
                            subrange.RangeEnd = (int) intVal;
                            stack.PopString(); // remove ".."
                            intVal = stack.PopInteger(out position);
                            if ((int) intVal != intVal)
                            {
                                Semantics.Verifier.ShowVerificationError(position, position,
                                                                         string.Format("{0} Is out of range.( Integer expected )", intVal.ToString()));
                            }
                            subrange.RangeStart = (int) intVal;
                            subrange.StartPosition = position;
                            subrange.EndPosition = eposition;
                            subrange.ValidatePosition();
                            subrange.StartFromEndPoint();

                            stack.Push(subrange, position);
                            break;
                        }
                        /// <c> <subranges> ::= <subrange> </c>	107
                    case RuleConstantsST.RULE_SUBRANGES:
                        {
                            var subrange = (Subrange) stack.Pop();
                            Position position = subrange.StartPosition;
                            Position eposition = subrange.EndPosition;
                            Subranges subranges;
                            subranges = new Subranges(Semantics.Verifier);
                            subranges.Add(subrange);
                            subranges.StartPosition = position;
                            subranges.EndPosition = eposition;
                            subranges.ValidatePosition();
                            subranges.StartFromEndPoint();

                            stack.Push(subranges, position);
                            break;
                        }
                        /// <c> <subranges> ::= <subrange> &#39;,&#39; <subranges> </c>	108
                    case RuleConstantsST.RULE_SUBRANGES_COMMA:
                        {
                            var subranges = (Subranges) stack.Pop();
                            Position eposition = subranges.EndPosition;
                            stack.PopString(); // remove ","
                            var subrange = (Subrange) stack.Pop();
                            Position position = subrange.StartPosition;
                            subranges.Add(subrange);
                            subranges.StartPosition = position;
                            subranges.EndPosition = eposition;
                            subranges.ValidatePosition();
                            subranges.StartFromEndPoint();

                            stack.Push(subranges, position);
                            break;
                        }
                        /// <c> <enumerated_values> ::= identifier </c>
                    case RuleConstantsST.RULE_ENUMERATED_VALUES_IDENTIFIER:
                        {
                            Position position ;
                            var var_specification =
                                new Var_specification_enumerated(Semantics.Verifier);
                            var_specification.Add(stack.PopString(out position));
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = position;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <enumerated_values> ::= identifier &#39;,&#39; <enumerated_values> </c>
                    case RuleConstantsST.RULE_ENUMERATED_VALUES_IDENTIFIER_COMMA:
                        {
                            Position position ;
                            var var_specification_enumerated =
                                (Var_specification_enumerated) stack.Pop();
                            Position eposition = var_specification_enumerated.EndPosition;
                            stack.PopString(); // Remove ","
                            string EnumVal = stack.PopString(out position);
                            var newvar_specification_enumerated =
                                new Var_specification_enumerated(Semantics.Verifier);
                            newvar_specification_enumerated.Add(EnumVal);
                            newvar_specification_enumerated.Add(var_specification_enumerated);
                            position = var_specification_enumerated.StartPosition;
                            newvar_specification_enumerated.StartPosition = position;
                            newvar_specification_enumerated.EndPosition = eposition;
                            newvar_specification_enumerated.ValidatePosition();
                            newvar_specification_enumerated.StartFromEndPoint();

                            stack.Push(newvar_specification_enumerated, position);
                            break;
                        }

                        /// <c> <enumerated_value> ::= identifierNumSign identifier </c>
                    case RuleConstantsST.RULE_ENUMERATED_VALUE_IDENTIFIERNUMSIGN_IDENTIFIER:
                        {
                            Position position ;
                            Position eposition ;
                            string Value = stack.PopString(out eposition);
                            string TypeName = stack.PopString(out position); // pop identifierNumSign
                            TypeName = TypeName.Substring(0, TypeName.Length - 1); // remove "#"
                            Enumerated_Value enVal;
                            enVal = new Enumerated_Value(Semantics.Verifier, TypeName, Value);
                            enVal.StartPosition = position;
                            enVal.EndPosition = eposition;
                            enVal.ValidatePosition();
                            enVal.StartFromEndPoint();

                            stack.Push(enVal, position);
                            break;
                        }

                        #endregion

                        #region Subscripts

                        /// <c> <subscripts> ::= <subscript> </c>	147
                    case RuleConstantsST.RULE_SUBSCRIPTS:
                        {
                            var subScripts = new SubScripts(Semantics.Verifier);
                            var subscript = (SubScript) stack.Pop();
                            Position position = subscript.StartPosition;
                            Position eposition = subscript.EndPosition;

                            subScripts.StartPosition = position;
                            subScripts.EndPosition = eposition;
                            subScripts.ValidatePosition();
                            subScripts.StartFromEndPoint();
                            subScripts.Add(subscript);

                            stack.Push(subScripts, position);
                            break;
                        }
                        /// <c> <subscripts> ::= <subscript> &#39;,&#39; <subscripts> </c>	148
                    case RuleConstantsST.RULE_SUBSCRIPTS_COMMA:
                        {
                            var subScripts = (SubScripts) stack.Pop();
                            Position eposition = subScripts.EndPosition;
                            stack.PopString(); // remove ","
                            var subscript = (SubScript) stack.Pop();
                            var position = subscript.StartPosition;
                            SubScripts newSubscripts;
                            newSubscripts = new SubScripts(Semantics.Verifier);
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
                    case RuleConstantsST.RULE_SUBSCRIPT_LIST_LBRACKET_RBRACKET:
                        {
                            stack.Pop();
                            stack.Remove(1);
                            break;
                        }
                        /// <c> <subscript> ::= <expression> </c>	150
                    case RuleConstantsST.RULE_SUBSCRIPT:
                        {
                            var exp = (Expression) stack.Pop();
                            var subScript = new SubScript(Semantics.Verifier, exp);
                            var position = exp.StartPosition;
                            Position eposition = exp.EndPosition;

                            subScript.StartPosition = position;
                            subScript.EndPosition = eposition;
                            subScript.ValidatePosition();
                            subScript.StartFromEndPoint();


                            stack.Push(subScript, position);
                            break;
                        }

                        #endregion

                        #region expression

                        /// <c> <expression> ::= <xor_expression> </c>
                    case RuleConstantsST.RULE_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <expression> ::= <xor_expression> OR <expression> </c>
                    case RuleConstantsST.RULE_EXPRESSION_OR:
                        {
                            var orExpression = new OrExpression(Semantics.Verifier);
                            orExpression.Operand2 = stack.PopExpression();
                            Position eposition = orExpression.Operand2.EndPosition;
                            stack.PopString(); // remove "OR"
                            orExpression.Operand1 = stack.PopExpression();
                            Position position = orExpression.Operand1.StartPosition;
                            orExpression.StartPosition = position;
                            orExpression.EndPosition = eposition;
                            orExpression.ValidatePosition();
                            orExpression.StartFromEndPoint();

                            stack.Push(orExpression, position);
                            break;
                        }
                        /// <c> <and_expressions> ::= <and_expression> </c>
                    case RuleConstantsST.RULE_AND_EXPRESSIONS:
                        {
                            break;
                        }
                        /// <c> <and_expressions> ::= <and_expression> XOR <and_expressions> </c>
                    case RuleConstantsST.RULE_AND_EXPRESSIONS_XOR:
                        {
                            XorExpression xorexpression;
                            xorexpression = new XorExpression(Semantics.Verifier);
                            xorexpression.Operand2 = (Expression) stack.Pop();
                            var eposition = xorexpression.Operand2.EndPosition;
                            stack.PopString(); // Remove "XOR"
                            xorexpression.Operand1 = (Expression) stack.Pop();
                            Position position = xorexpression.Operand2.StartPosition;
                            xorexpression.StartPosition = position;
                            xorexpression.EndPosition = eposition;
                            xorexpression.ValidatePosition();
                            xorexpression.StartFromEndPoint();

                            stack.Push(xorexpression, position);
                            break;
                        }
                        /// <c> <xor_expression> ::= <and_expressions> </c>
                    case RuleConstantsST.RULE_XOR_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <and_expression> ::= <comparisons> </c>
                    case RuleConstantsST.RULE_AND_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <comparisons> ::= <comparison> </c>
                    case RuleConstantsST.RULE_COMPARISONS:
                        {
                            break;
                        }
                        /// <c> <comparisons> ::= <comparison> &#39;&#38;&#39; <comparisons> </c>
                    case RuleConstantsST.RULE_COMPARISONS_AMP:
                        {
                            var andExpression = new AndExpression(Semantics.Verifier);
                            andExpression.Operand2 = (Expression) stack.Pop();
                            Position eposition = andExpression.Operand2.EndPosition;
                            stack.PopString(); // remove "&"
                            andExpression.Operand1 = stack.PopExpression();
                            Position position = andExpression.Operand1.StartPosition;
                            andExpression.StartPosition = position;
                            andExpression.EndPosition = eposition;
                            andExpression.ValidatePosition();
                            andExpression.StartFromEndPoint();

                            stack.Push(andExpression, position);
                            break;
                        }
                        /// <c> <comparisons> ::= <comparison> AND <comparisons> </c>
                    case RuleConstantsST.RULE_COMPARISONS_AND:
                        {
                            goto case RuleConstantsST.RULE_COMPARISONS_AMP;
                        }
                        /// <c> <comparison> ::= <equ_expressions> </c>
                    case RuleConstantsST.RULE_COMPARISON:
                        {
                            break;
                        }
                        /// <c> <equ_expressions> ::= <equ_expression> </c>
                    case RuleConstantsST.RULE_EQU_EXPRESSIONS:
                        {
                            break;
                        }
                        /// <c> <equ_expressions> ::= <equ_expression> &#39;=&#39; <equ_expressions> </c>
                    case RuleConstantsST.RULE_EQU_EXPRESSIONS_EQ:
                        {
                            Position position ;
                            ComparisonExpression comparisonExpression;
                            comparisonExpression = new ComparisonExpression(Semantics.Verifier);
                            comparisonExpression.Operand2 = (Expression) stack.Pop();
                            Position eposition = comparisonExpression.Operand2.EndPosition;
                            string op = stack.PopString(); //remove "="
                            switch (op.Trim().ToUpper())
                            {
                                case "=":
                                    {
                                        comparisonExpression.op = ComparisonOp.Equal;
                                        break;
                                    }
                                case "<>":
                                    {
                                        comparisonExpression.op = ComparisonOp.NotEqual;
                                        break;
                                    }
                                case "<":
                                    {
                                        comparisonExpression.op = ComparisonOp.LessThan;
                                        break;
                                    }
                                case "<=":
                                    {
                                        comparisonExpression.op = ComparisonOp.LessThanEqual;
                                        break;
                                    }
                                case ">":
                                    {
                                        comparisonExpression.op = ComparisonOp.Greater;
                                        break;
                                    }
                                case ">=":
                                    {
                                        comparisonExpression.op = ComparisonOp.GreaterThanEqual;
                                        break;
                                    }
                            }

                            comparisonExpression.Operand1 = (Expression) stack.Pop(out position);
                            position = comparisonExpression.Operand1.StartPosition;
                            comparisonExpression.StartPosition = position;
                            comparisonExpression.EndPosition = eposition;
                            comparisonExpression.ValidatePosition();
                            comparisonExpression.StartFromEndPoint();

                            stack.Push(comparisonExpression, position);
                            break;
                        }
                        /// <c> <equ_expressions> ::= <equ_expression> &#39;<>&#39; <equ_expressions> </c>
                    case RuleConstantsST.RULE_EQU_EXPRESSIONS_LTGT:
                        {
                            goto case RuleConstantsST.RULE_EQU_EXPRESSIONS_EQ;
                        }
                        /// <c> <equ_expression> ::= <add_expressions> </c>
                    case RuleConstantsST.RULE_EQU_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <add_expressions> ::= <add_expression> </c>
                    case RuleConstantsST.RULE_ADD_EXPRESSIONS:
                        {
                            break;
                        }
                        /// <c> <add_expressions> ::= <add_expression> <comparison_operator> <add_expressions> </c>
                    case RuleConstantsST.RULE_ADD_EXPRESSIONS2:
                        {
                            Position eposition ;
                            var comparisonExpression = new ComparisonExpression(Semantics.Verifier);
                            comparisonExpression.Operand2 = stack.PopExpression();
                            eposition = comparisonExpression.Operand2.EndPosition;
                            comparisonExpression.op = (ComparisonOp) stack.Pop(); // remove "="
                            comparisonExpression.Operand1 = stack.PopExpression();
                            Position position = comparisonExpression.Operand1.StartPosition;
                            comparisonExpression.StartPosition = position;
                            comparisonExpression.EndPosition = eposition;
                            comparisonExpression.ValidatePosition();
                            comparisonExpression.StartFromEndPoint();

                            stack.Push(comparisonExpression, position);
                            break;
                        }
                        /// <c> <comparison_operator> ::= &#39;<&#39; </c>
                    case RuleConstantsST.RULE_COMPARISON_OPERATOR_LT:
                        {
                            Position position ;
                            stack.PopString(out position); // remove "<"

                            ComparisonOp cp;
                            cp = ComparisonOp.LessThan;

                            stack.Push(cp, position);
                            break;
                        }
                        /// <c> <comparison_operator> ::= &#39;>&#39; </c>
                    case RuleConstantsST.RULE_COMPARISON_OPERATOR_GT:
                        {
                            Position position ;
                            stack.PopString(out position); // remove ">"

                            ComparisonOp cp;
                            cp = ComparisonOp.Greater;
                            stack.Push(cp, position);
                            break;
                        }
                        /// <c> <comparison_operator> ::= &#39;<=&#39; </c>
                    case RuleConstantsST.RULE_COMPARISON_OPERATOR_LTEQ:
                        {
                            Position position ;
                            stack.PopString(out position); // remove "<="

                            ComparisonOp cp;
                            cp = ComparisonOp.LessThanEqual;
                            stack.Push(cp, position);
                            break;
                        }
                        /// <c> <comparison_operator> ::= &#39;>=&#39; </c>
                    case RuleConstantsST.RULE_COMPARISON_OPERATOR_GTEQ:
                        {
                            Position position ;
                            stack.PopString(out position); // remove ">="

                            ComparisonOp cp;
                            cp = ComparisonOp.GreaterThanEqual;
                            stack.Push(cp, position);
                            break;
                        }
                        /// <c> <add_expression> ::= <term> </c>
                    case RuleConstantsST.RULE_ADD_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <add_expression> ::= <term> &#39;+&#39; <add_expression> </c>
                    case RuleConstantsST.RULE_ADD_EXPRESSION_PLUS:
                        {
                            Position position ;
                            Position eposition ;
                            AddExpression addExpression = new AddExpression(Semantics.Verifier);
                            addExpression.Operand2 = stack.PopExpression();
                            eposition = addExpression.Operand2.EndPosition;
                            stack.PopString(); // Remove "+"
                            addExpression.op = AddOp.Add;
                            addExpression.Operand1 = stack.PopExpression(out position);
                            position = addExpression.Operand1.StartPosition;
                            addExpression.StartPosition = position;
                            addExpression.EndPosition = eposition;
                            addExpression.ValidatePosition();
                            addExpression.StartFromEndPoint();

                            stack.Push(addExpression, position);
                            break;
                        }
                        /// <c> <add_expression> ::= <term> &#39;-&#39; <add_expression> </c>
                    case RuleConstantsST.RULE_ADD_EXPRESSION_MINUS:
                        {
                            Position position ;
                            Position eposition ;
                            AddExpression addExpression = new AddExpression(Semantics.Verifier);
                            addExpression.Operand2 = stack.PopExpression();
                            eposition = addExpression.Operand2.EndPosition;
                            stack.PopString(); // Remove "-"
                            addExpression.op = AddOp.Subtract;
                            addExpression.Operand1 = stack.PopExpression();
                            position = addExpression.Operand1.StartPosition;
                            addExpression.StartPosition = position;
                            addExpression.EndPosition = eposition;
                            addExpression.ValidatePosition();
                            addExpression.StartFromEndPoint();

                            stack.Push(addExpression, position);
                            break;
                        }
                        /// <c> <term> ::= <power_expression> </c>
                    case RuleConstantsST.RULE_TERM:
                        {
                            break;
                        }
                        /// <c> <term> ::= <power_expression> <multiply_operator> <term> </c>
                    case RuleConstantsST.RULE_TERM2:
                        {
                            Position position ;
                            Position eposition ;
                            MultiplyExpression multiplyExpression = new MultiplyExpression(Semantics.Verifier);
                            multiplyExpression.Operand2 = stack.PopExpression();
                            eposition = multiplyExpression.Operand2.EndPosition;
                            multiplyExpression.op = ((MultOp) (stack.Pop())).Value;
                            multiplyExpression.Operand1 = stack.PopExpression();
                            position = multiplyExpression.Operand1.StartPosition;
                            multiplyExpression.StartPosition = position;
                            multiplyExpression.EndPosition = eposition;
                            multiplyExpression.ValidatePosition();
                            multiplyExpression.StartFromEndPoint();

                            stack.Push(multiplyExpression, position);
                            break;
                        }
                        /// <c> <multiply_operator> ::= &#39;*&#39; </c>
                    case RuleConstantsST.RULE_MULTIPLY_OPERATOR_TIMES:
                        {
                            Position position ;
                            MultOp mo = new MultOp(MultiplyOp.Multiply);
                            stack.Pop(out position); // remove "*"

                            stack.Push(mo, position);
                            break;
                        }
                        /// <c> <multiply_operator> ::= &#39;/&#39; </c>
                    case RuleConstantsST.RULE_MULTIPLY_OPERATOR_DIV:
                        {
                            Position position ;
                            stack.PopString(out position); // remove "/"

                            stack.Push(new MultOp(MultiplyOp.Divide), position);
                            break;
                        }
                        /// <c> <multiply_operator> ::= MOD </c>
                    case RuleConstantsST.RULE_MULTIPLY_OPERATOR_MOD:
                        {
                            Position position ;
                            stack.PopString(out position); // remove "MOD"

                            stack.Push(new MultOp(MultiplyOp.Mod), position);
                            break;
                        }
                        /// <c> <power_expression> ::= <unary_expression> </c>
                    case RuleConstantsST.RULE_POWER_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <power_expression> ::= <unary_expression> &#39;**&#39; <power_expression> </c>
                    case RuleConstantsST.RULE_POWER_EXPRESSION_TIMESTIMES:
                        {
                            Position position ;
                            Position eposition ;
                            PowerExpression powerExpression = new PowerExpression(Semantics.Verifier);
                            powerExpression.Power = stack.PopExpression();
                            eposition = powerExpression.Power.EndPosition;
                            stack.PopString(); // Remove "**"
                            powerExpression.Base = stack.PopExpression(out position);
                            position = powerExpression.Base.StartPosition;

                            powerExpression.StartPosition = position;
                            powerExpression.EndPosition = eposition;
                            powerExpression.ValidatePosition();
                            powerExpression.StartFromEndPoint();
                            stack.Push(powerExpression, position);
                            break;
                        }
                        /// <c> <unary_expression> ::= <primary_expression> </c>
                    case RuleConstantsST.RULE_UNARY_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <unary_expression> ::= <unary_operator> <primary_expression> </c>
                    case RuleConstantsST.RULE_UNARY_EXPRESSION2:
                        {
                            Position position ;
                            Position eposition ;
                            UnaryExpression unaryExpression = new UnaryExpression(Semantics.Verifier);
                            unaryExpression.Operand = stack.PopExpression();
                            eposition = unaryExpression.Operand.EndPosition;
                            unaryExpression.op = (UnaryOp) stack.Pop(out position);

                            unaryExpression.StartPosition = position;
                            unaryExpression.EndPosition = eposition;
                            unaryExpression.ValidatePosition();
                            unaryExpression.StartFromEndPoint();
                            stack.Push(unaryExpression, position);
                            break;
                        }
                        /// <c> <unary_operator> ::= &#39;-&#39; </c>
                    case RuleConstantsST.RULE_UNARY_OPERATOR_MINUS:
                        {
                            Position position ;
                            stack.PopString(out position); // remove "-"

                            stack.Push(UnaryOp.Negate, position);
                            break;
                        }
                        /// <c> <unary_operator> ::= NOT </c>
                    case RuleConstantsST.RULE_UNARY_OPERATOR_NOT:
                        {
                            Position position ;
                            stack.PopString(out position); // remove "not"

                            stack.Push(UnaryOp.Not, position);
                            break;
                        }
                        /// <c> <primary_expression> ::= <constant> </c>
                    case RuleConstantsST.RULE_PRIMARY_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <primary_expression> ::= <enumerated_value> </c>
                    case RuleConstantsST.RULE_PRIMARY_EXPRESSION2:
                        {
                            break;
                        }
                        /// <c> <primary_expression> ::= &#39;(&#39; <expression> &#39;)&#39; </c>
                    case RuleConstantsST.RULE_PRIMARY_EXPRESSION_LPARAN_RPARAN:
                        {
                            stack.Pop(); // Remove ")"
                            stack.Remove(1); // Remove "("
                            break;
                        }

                        /// <c> &lt;primary_expression&gt; ::= ( cast &lt;expression&gt; as &lt;non_generic_type_name&gt; ) </c>
                    case RuleConstantsST.RULE_PRIMARY_EXPRESSION_LPARAN_CAST_AS_RPARAN:
                        {
                            Position position ;
                            Position eposition ;
                            stack.PopString(); // remove ")"
                            string castTo = stack.PopString(out eposition);
                            stack.PopString(); // remove "AS"


                            Expression Expression = stack.PopExpression();
                            stack.PopString(); //remove "cast"
                            stack.PopString(out position); //remove "("
                            Expression.Cast = castTo;

                            Expression.StartPosition = position;
                            Expression.EndPosition = eposition;
                            Expression.ValidatePosition();
                            Expression.StartFromEndPoint();
                            stack.Push(Expression, position);
                            break;
                        }

                        /// <c> &lt;primary_expression&gt; ::= ( cast &lt;expression&gt; as identifier ) </c>
                    case RuleConstantsST.RULE_PRIMARY_EXPRESSION_LPARAN_CAST_AS_IDENTIFIER_RPARAN:
                        goto case RuleConstantsST.RULE_PRIMARY_EXPRESSION_LPARAN_CAST_AS_RPARAN;
                        /// <c> <primary_expression> ::= <function_call> </c>
                    case RuleConstantsST.RULE_PRIMARY_EXPRESSION3:
                        {
                            Position position ;
                            Fb_invocationStatement func_call_st =
                                (Fb_invocationStatement) stack.Pop(out position);
                            func_call_st.functioncall.StartPosition = func_call_st.StartPosition;
                            func_call_st.functioncall.EndPosition = func_call_st.EndPosition;

                            stack.Push(func_call_st.functioncall, position);
                            break;
                        }

                        #endregion

                        #region param Assignment

                        /// <c> <param_assignments> ::= <param_assignment> </c>
                    case RuleConstantsST.RULE_PARAM_ASSIGNMENTS:
                        {
                            Position position ;
                            Position eposition ;
                            ParamAssignments paramAssignments = new ParamAssignments(Semantics.Verifier);
                            ParamAssignment paramAssignment = (ParamAssignment) stack.Pop();
                            position = paramAssignment.StartPosition;
                            eposition = paramAssignment.EndPosition;
                            paramAssignments.Add(paramAssignment);
                            paramAssignments.StartPosition = position;
                            paramAssignments.EndPosition = eposition;
                            paramAssignments.ValidatePosition();
                            paramAssignments.StartFromEndPoint();

                            stack.Push(paramAssignments, position);
                            break;
                        }
                        /// <c> <param_assignments> ::= <param_assignment> &#39;,&#39; <param_assignments> </c>
                    case RuleConstantsST.RULE_PARAM_ASSIGNMENTS_COMMA:
                        {
                            Position position;
                            Position eposition;
                            ParamAssignments paramAssignments = (ParamAssignments)stack.Pop(out eposition);
                            ParamAssignments newParamAssignments = new ParamAssignments(Semantics.Verifier);
                            stack.PopString(); // remove ","
                            ParamAssignment paramAssignment = (ParamAssignment)stack.Pop(out position);
                            position = paramAssignment.StartPosition;
                            newParamAssignments.Add(paramAssignment);
                            newParamAssignments.Add(paramAssignments);

                            for (int i = 0; i <= newParamAssignments.Count - 1; i++)
                                if (newParamAssignments[i] is ParamAssignment_InParam)
                                    ((ParamAssignment_InParam) newParamAssignments[i]).Index = i;

                            stack.Push(newParamAssignments, position);
                            break;
                        }
                        /// <c> <param_assignment> ::= <expression> </c>
                    case RuleConstantsST.RULE_PARAM_ASSIGNMENT:
                        {
                            Position position ;
                            Position eposition ;
                            Expression expression = stack.PopExpression();
                            eposition = expression.EndPosition;
                            position = expression.StartPosition;
                            ParamAssignment_InParam paramAssignment_InParam =
                                new ParamAssignment_InParam(Semantics.Verifier);
                            paramAssignment_InParam.expression = expression;
                            paramAssignment_InParam.StartPosition = position;
                            paramAssignment_InParam.EndPosition = eposition;
                            paramAssignment_InParam.ValidatePosition();
                            paramAssignment_InParam.StartFromEndPoint();

                            stack.Push(paramAssignment_InParam, position);
                            break;
                        }
                        /// <c> <param_assignment> ::= identifier &#39;:=&#39; <expression> </c>
                    case RuleConstantsST.RULE_PARAM_ASSIGNMENT_IDENTIFIER_COLONEQ:
                        {
                            Position position ;
                            Position eposition ;
                            Expression expression = stack.PopExpression();
                            eposition = expression.EndPosition;
                            stack.PopString(); // remove ":="

                            ParamAssignment_InParam paramAssignment_inParam =
                                new ParamAssignment_InParam(Semantics.Verifier);
                            //paramAssignment_ByVarName.variableRefrence = new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position));
                            paramAssignment_inParam.ParameterName = stack.PopString(out position);
                            paramAssignment_inParam.expression = expression;
                            paramAssignment_inParam.StartPosition = position;
                            paramAssignment_inParam.EndPosition = eposition;
                            paramAssignment_inParam.ValidatePosition();
                            paramAssignment_inParam.StartFromEndPoint();

                            stack.Push(paramAssignment_inParam, position);
                            break;
                        }
                        /// <c> <param_assignment> ::= identifier &#39;=>&#39; <variable> </c>
                    case RuleConstantsST.RULE_PARAM_ASSIGNMENT_IDENTIFIER_EQGT:
                        {
                            Position position ;
                            ParamAssignment_OutParam paramAssignment_OutParam =
                                new ParamAssignment_OutParam(Semantics.Verifier);
                            paramAssignment_OutParam.AssignedVariable =
                                (VariableRefrence) stack.Pop(out position);
                            Position eposition = paramAssignment_OutParam.AssignedVariable.EndPosition;
                            stack.PopString(); // remove ":="
                            //TODO: fill Correctly
                            paramAssignment_OutParam.ParameterName = stack.PopString(out position);
                            paramAssignment_OutParam.StartPosition = position;
                            paramAssignment_OutParam.EndPosition = eposition;
                            paramAssignment_OutParam.ValidatePosition();
                            paramAssignment_OutParam.StartFromEndPoint();

                            stack.Push(paramAssignment_OutParam, position);
                            break;
                        }
                        /// <c> <param_assignment> ::= NOT identifier &#39;=>&#39; <variable> </c>
                    case RuleConstantsST.RULE_PARAM_ASSIGNMENT_NOT_IDENTIFIER_EQGT:
                        {
                            //TODO: fill Correctly
                            Position position ;
                            Expression expression = stack.PopExpression();
                            Position eposition = expression.EndPosition;
                            stack.PopString(); // remove ":="

                            var paramAssignment_InParam =
                                new ParamAssignment_InParam(Semantics.Verifier);
                            paramAssignment_InParam.ParameterName = stack.PopString(out position);
                            paramAssignment_InParam.expression = expression;
                            paramAssignment_InParam.StartPosition = position;
                            paramAssignment_InParam.EndPosition = eposition;
                            paramAssignment_InParam.ValidatePosition();
                            paramAssignment_InParam.StartFromEndPoint();

                            stack.Push(paramAssignment_InParam, position);
                            break;
                        }

                        #endregion

                        #region Statements

                        /// <c> <statement_list> ::= <statement> &#39;;&#39; </c>
                    case RuleConstantsST.RULE_STATEMENT_LIST_SEMI:
                        {
                            Position position ;
                            Position eposition ;
                            Statements statements = new Statements(Semantics.Verifier);
                            stack.PopString(out eposition); // remove ";"
                            Statement statement = (Statement) stack.Pop();
                            position = statement.StartPosition;
                            statements.Add(statement);
                            statements.StartPosition = position;
                            statements.EndPosition = eposition;
                            statements.ValidatePosition();
                            statements.StartFromEndPoint();

                            stack.Push(statements, position);
                            break;
                        }
                        /// <c> <statement_list> ::= <statement> &#39;;&#39; <statement_list> </c>
                    case RuleConstantsST.RULE_STATEMENT_LIST_SEMI2:
                        {
                            Position position ;
                            Position eposition ;
                            Statements statements = (Statements) stack.Pop();
                            eposition = statements.EndPosition;
                            Statements newstatements = new Statements(Semantics.Verifier);
                            stack.PopString(); // Remove ";"
                            Statement statement = stack.PopStatement();
                            position = statement.StartPosition;
                            newstatements.Add(statement);
                            for (int i = 0; i <= statements.Count - 1; i++)
                                newstatements.Add(statements[i]);
                            newstatements.StartPosition = position;
                            newstatements.EndPosition = eposition;
                            newstatements.ValidatePosition();
                            newstatements.StartFromEndPoint();

                            stack.Push(newstatements, position);
                            break;
                        }

                        /// <c> <statement> ::= <assignment_statement> </c>
                    case RuleConstantsST.RULE_STATEMENT:
                        {
                            break;
                        }
                        /// <c> <statement> ::= <iteration_statement> </c>
                    case RuleConstantsST.RULE_STATEMENT2:
                        {
                            break;
                        }
                        /// <c> <statement> ::= <subprogram_control_statement> </c>
                    case RuleConstantsST.RULE_STATEMENT3:
                        {
                            break;
                        }
                        /// <c> <statement> ::= <selection_statement> </c>
                    case RuleConstantsST.RULE_STATEMENT4:
                        {
                            break;
                        }                        
                        /// <statement> ::= <assembly_statement>
                    case RuleConstantsST.RULE_STATEMENT5:
                        {
                            break;
                        }
                    /// <assembly_statement_body> ::= AssmemblyText
                    case RuleConstantsST.RULE_ASSEMBLY_STATEMENT_BODY_ASSMEMBLYTEXT:
                        {

                            Position position;
                            var assemblyCodeStr = stack.PopString(out position);
                            assemblyCodeStr = assemblyCodeStr.Remove(0, 4);//Remove "^asm " from beggining
                            assemblyCodeStr = assemblyCodeStr.Remove(assemblyCodeStr.Length - 8, 8);
                            var assemblyStatement = new AssemblyStatement(Semantics.Verifier, assemblyCodeStr);
                            stack.Push(assemblyStatement, position);
                            break;
                        }
                   /// <assembly_statement> ::= <assembly_statement_body>
                    case RuleConstantsST.RULE_ASSEMBLY_STATEMENT:
                        {
                            break;
                        }
                        /// <c> <assignment_statement> ::= <variable> &#39;:=&#39; <expression> </c>
                    case RuleConstantsST.RULE_ASSIGNMENT_STATEMENT_COLONEQ:
                        {
                            Position position ;
                            Position eposition ;
                            Assignment_statement assignment_statement = new Assignment_statement(Semantics.Verifier);
                            assignment_statement.expression = stack.PopExpression();
                            eposition = assignment_statement.expression.EndPosition;
                            stack.PopString(); // Remove ":="
                            assignment_statement.variableRefrence = (VariableRefrence) stack.Pop();
                            position = assignment_statement.variableRefrence.StartPosition;
                            assignment_statement.StartPosition = position;
                            assignment_statement.EndPosition = eposition;
                            assignment_statement.ValidatePosition();
                            assignment_statement.StartFromEndPoint();

                            stack.Push(assignment_statement, position);
                            break;
                        }
                        /// <c> <subprogram_control_statement> ::= <fb_invocation> </c>
                    case RuleConstantsST.RULE_SUBPROGRAM_CONTROL_STATEMENT:
                        {
                            break;
                        }
                        /// <c> <subprogram_control_statement> ::= RETURN </c>
                    case RuleConstantsST.RULE_SUBPROGRAM_CONTROL_STATEMENT_RETURN:
                        {
                            Position position ;
                            stack.Pop(out position);
                            Return_statement ret = new Return_statement(Semantics.Verifier);
                            ret.StartPosition = position;
                            ret.EndPosition = position;
                            ret.ValidatePosition();
                            ret.StartFromEndPoint();

                            stack.Push(ret, position);
                            break;
                        }
                        /// <c> <function_call> ::= identifier &#39;(&#39; &#39;)&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_CALL_IDENTIFIER_LPARAN_RPARAN:
                        {
                            Position position ;
                            Position eposition ;
                            Fb_invocationStatement fb_invocationStatement =
                                new Fb_invocationStatement(Semantics.Verifier);
                            stack.PopString(out eposition); //Remove ")"
                            stack.PopString(); //Remove "("
                            string fbName = stack.PopString(out position);
                            fb_invocationStatement.functioncall.CalledBlockName = fbName;
                            fb_invocationStatement.StartPosition = position;
                            fb_invocationStatement.EndPosition = eposition;
                            fb_invocationStatement.functioncall.StartPosition =
                                fb_invocationStatement.StartPosition;
                            fb_invocationStatement.functioncall.EndPosition =
                                fb_invocationStatement.EndPosition;
                            fb_invocationStatement.ValidatePosition();
                            fb_invocationStatement.StartFromEndPoint();

                            stack.Push(fb_invocationStatement, position);
                            break;
                        }
                        /// <c> <function_call> ::= identifier &#39;(&#39; <param_assignments> &#39;)&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_CALL_IDENTIFIER_LPARAN_RPARAN2:
                        {
                            Position position ;
                            Position eposition ;
                            Fb_invocationStatement fb_invocationStatement =
                                new Fb_invocationStatement(Semantics.Verifier);
                            stack.PopString(out eposition); //Remove ")"
                            fb_invocationStatement.functioncall.paramAssignments =
                                (ParamAssignments) stack.Pop(out position);
                            stack.PopString(); //Remove "("
                            string fbName = stack.PopString(out position);
                            fb_invocationStatement.functioncall.CalledBlockName = fbName;
                            fb_invocationStatement.StartPosition = position;
                            fb_invocationStatement.EndPosition = eposition;
                            fb_invocationStatement.functioncall.StartPosition =
                                fb_invocationStatement.StartPosition;
                            fb_invocationStatement.functioncall.EndPosition =
                                fb_invocationStatement.EndPosition;
                            fb_invocationStatement.ValidatePosition();
                            fb_invocationStatement.StartFromEndPoint();

                            stack.Push(fb_invocationStatement, position);
                            break;
                        }
                        /// <c> <selection_statement> ::= <if_statement> </c>
                    case RuleConstantsST.RULE_SELECTION_STATEMENT:
                        {
                            break;
                        }
                        /// <c> <selection_statement> ::= <case_statement> </c>
                    case RuleConstantsST.RULE_SELECTION_STATEMENT2:
                        {
                            break;
                        }
                        /// <c> <elsif> ::= ELSIF <expression> THEN <statement_list> </c>
                    case RuleConstantsST.RULE_ELSIF_ELSIF_THEN:
                        {
                            Position position ;
                            Position eposition ;
                            Elseif elseif = new Elseif(Semantics.Verifier);
                            elseif.statements = (Statements) stack.Pop(out eposition);
                            stack.Pop(); // remove "THEN"
                            elseif.Condition = (Expression) stack.Pop();
                            stack.Pop(out position); // remove "ELSIF"
                            elseif.StartPosition = position;
                            elseif.EndPosition = eposition;
                            stack.Push(elseif, position);
                            break;
                        }
                        /// <c> <elsifs> ::= <elisif> </c>
                    case RuleConstantsST.RULE_ELSIFS:
                        {
                            Position position ;
                            Position eposition ;
                            Elseifs elseifs = new Elseifs(Semantics.Verifier);
                            Elseif elseif = (Elseif) stack.Pop(out position);
                            eposition = position;
                            elseifs.Add(elseif);
                            elseifs.StartPosition = position;
                            elseifs.EndPosition = eposition;
                            elseifs.ValidatePosition();
                            elseifs.StartFromEndPoint();

                            stack.Push(elseifs, position);
                            break;
                        }
                        /// <c> <elsifs> ::= <elisif> <elsifs> </c>
                    case RuleConstantsST.RULE_ELSIFS2:
                        {
                            Position position ;
                            Position eposition ;
                            Elseifs elseifs = (Elseifs) stack.Pop();
                            eposition = elseifs.EndPosition;
                            Elseifs newElsifs = new Elseifs(Semantics.Verifier);
                            Elseif elseif = (Elseif) stack.Pop();
                            position = elseif.StartPosition;
                            newElsifs.Add(elseif);
                            newElsifs.Add(elseifs);
                            newElsifs.StartPosition = position;
                            newElsifs.EndPosition = eposition;
                            newElsifs.ValidatePosition();
                            newElsifs.StartFromEndPoint();

                            stack.Push(newElsifs, position);
                            break;
                        }


                        /// <c> <if_statement> ::= IF <expression> THEN <statement_list> &#39;END_IF&#39; </c>
                    case RuleConstantsST.RULE_IF_STATEMENT_IF_THEN_END_IF:
                        {
                            Position position ;
                            Position eposition ;
                            If_statement if_statement = new If_statement(Semantics.Verifier);
                            stack.PopString(out eposition); //END_IF
                            if_statement.thenStatements = (Statements) stack.Pop(out position);
                            stack.PopString(); //THEN
                            if_statement.Condition = (Expression) stack.Pop(out position);
                            stack.PopString(out position); // remove "If"
                            if_statement.StartPosition = position;
                            if_statement.EndPosition = eposition;
                            if_statement.ValidatePosition();
                            if_statement.StartFromEndPoint();

                            stack.Push(if_statement, position);
                            break;
                        }
                        /// <c> <if_statement> ::= IF <expression> THEN <statement_list> ELSE <statement_list> &#39;END_IF&#39; </c>
                    case RuleConstantsST.RULE_IF_STATEMENT_IF_THEN_ELSE_END_IF:
                        {
                            Position position ;
                            Position eposition ;
                            If_statement if_statement = new If_statement(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_IF"
                            if_statement.elseStatements = (Statements) stack.Pop(out position);
                            stack.PopString(); // remove "else"
                            if_statement.thenStatements = (Statements) stack.Pop(out position);
                            stack.PopString(); // remove "THEN"
                            if_statement.Condition = (Expression) stack.Pop(out position);
                            stack.PopString(out position); // remove "If"
                            if_statement.StartPosition = position;
                            if_statement.EndPosition = eposition;
                            if_statement.ValidatePosition();
                            if_statement.StartFromEndPoint();

                            stack.Push(if_statement, position);
                            break;
                        }
                        /// <c> <if_statement> ::= IF <expression> THEN <statement_list> <elsifs> &#39;END_IF&#39; </c>
                    case RuleConstantsST.RULE_IF_STATEMENT_IF_THEN_END_IF2:
                        {
                            Position position ;
                            Position eposition ;
                            If_statement if_statement = new If_statement(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_IF"
                            if_statement.elseifs = (Elseifs) stack.Pop(out position);
                            if_statement.thenStatements = (Statements) stack.Pop(out position);
                            stack.PopString(); // remove "THEN"
                            if_statement.Condition = (Expression) stack.Pop(out position);
                            stack.PopString(out position); // remove "IF"
                            if_statement.StartPosition = position;
                            if_statement.EndPosition = eposition;
                            if_statement.ValidatePosition();
                            if_statement.StartFromEndPoint();

                            stack.Push(if_statement, position);
                            break;
                        }
                        /// <c> <if_statement> ::= IF <expression> THEN <statement_list> <elsifs> ELSE <statement_list> &#39;END_IF&#39; </c>
                    case RuleConstantsST.RULE_IF_STATEMENT_IF_THEN_ELSE_END_IF2:
                        {
                            Position position ;
                            Position eposition ;
                            If_statement if_statement = new If_statement(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_IF"
                            if_statement.elseStatements = (Statements) stack.Pop(out position);
                            stack.PopString(); // remove "ELSE"
                            if_statement.elseifs = (Elseifs) stack.Pop(out position);
                            if_statement.thenStatements = (Statements) stack.Pop(out position);
                            stack.PopString(); // remove "THEN"
                            if_statement.Condition = (Expression) stack.Pop(out position);
                            stack.PopString(out position); // remove "IF"
                            if_statement.StartPosition = position;
                            if_statement.EndPosition = eposition;
                            if_statement.ValidatePosition();
                            if_statement.StartFromEndPoint();

                            stack.Push(if_statement, position);
                            break;
                        }
                        /// <c> <case_elements> ::= <case_element> </c>
                    case RuleConstantsST.RULE_CASE_ELEMENTS:
                        {
                            Position position ;
                            Position eposition ;
                            CaseElement caseElement = (CaseElement) stack.Pop(out position);
                            position = caseElement.StartPosition;
                            eposition = caseElement.EndPosition;
                            CaseElements caseElements = new CaseElements(Semantics.Verifier);
                            caseElements.Add(caseElement);
                            caseElements.StartPosition = position;
                            caseElements.EndPosition = eposition;
                            caseElements.ValidatePosition();
                            caseElements.StartFromEndPoint();


                            stack.Push(caseElements, position);
                            break;
                        }
                        /// <c> <case_elements> ::= <case_element> <case_elements> </c>
                    case RuleConstantsST.RULE_CASE_ELEMENTS2:
                        {
                            Position position ;
                            Position eposition ;
                            CaseElements caseElements = (CaseElements) stack.Pop(out eposition);
                            CaseElements newcaseElements = new CaseElements(Semantics.Verifier);
                            CaseElement caseElement = (CaseElement) stack.Pop(out position);
                            position = caseElement.StartPosition;
                            newcaseElements.Add(caseElement);
                            eposition = caseElements.EndPosition;
                            newcaseElements.Add(caseElements);
                            newcaseElements.StartPosition = position;
                            newcaseElements.EndPosition = eposition;
                            newcaseElements.ValidatePosition();
                            newcaseElements.StartFromEndPoint();

                            stack.Push(newcaseElements, position);
                            break;
                        }
                        /// <c> <of> ::= of </c>
                    case RuleConstantsST.RULE_OF_OF:
                        {
                            break;
                        }

                        /// <c> <case_statement> ::= CASE <expression> OF <case_elements> &#39;END_CASE&#39; </c>
                    case RuleConstantsST.RULE_CASE_STATEMENT_CASE_END_CASE:
                        {
                            Position position ;
                            Position eposition ;
                            Case_statement case_statement = new Case_statement(Semantics.Verifier);
                            stack.PopString(out eposition); // Remove "END_CASE"
                            case_statement.caseElements = (CaseElements) (stack.Pop());
                            stack.PopString(); // Remove "OF"
                            case_statement.caseExpression = (Expression) (stack.Pop());
                            stack.PopString(out position); // Remove "CASE"
                            case_statement.StartPosition = position;
                            case_statement.EndPosition = eposition;
                            case_statement.ValidatePosition();
                            case_statement.StartFromEndPoint();

                            stack.Push(case_statement, position);
                            break;
                        }
                        /// <c> <case_statement> ::= CASE <expression> OF <case_elements> ELSE <statement_list> &#39;END_CASE&#39; </c>
                    case RuleConstantsST.RULE_CASE_STATEMENT_CASE_ELSE_END_CASE:
                        {
                            Position position ;
                            Position eposition ;
                            Case_statement case_statement = new Case_statement(Semantics.Verifier);
                            stack.PopString(out eposition); // Remove "END_CASE"
                            case_statement.elseCase_statement = (Statements) (stack.Pop());
                            stack.PopString(); // Remove "ELSE"
                            case_statement.caseElements = (CaseElements) (stack.Pop());
                            stack.PopString(); // Remove "OF"
                            case_statement.caseExpression = (Expression) (stack.Pop());
                            stack.PopString(out position); // Remove "CASE"
                            case_statement.StartPosition = position;
                            case_statement.EndPosition = eposition;
                            case_statement.ValidatePosition();
                            case_statement.StartFromEndPoint();

                            stack.Push(case_statement, position);
                            break;
                        }
                        /// <c> <case_element> ::= <CaseValues> &#39;:&#39; <statement_list> </c>
                    case RuleConstantsST.RULE_CASE_ELEMENT_COLON:
                        {
                            Position position ;
                            Position eposition ;
                            CaseElement caseElement = new CaseElement(Semantics.Verifier);
                            caseElement.statements = (Statements) stack.Pop();
                            eposition = caseElement.statements.EndPosition;
                            stack.PopString(); // Remove ":"
                            caseElement.ValueList = (CaseValues) stack.Pop(out position);
                            position = caseElement.ValueList.StartPosition;
                            caseElement.StartPosition = position;
                            caseElement.EndPosition = eposition;
                            caseElement.ValidatePosition();
                            caseElement.StartFromEndPoint();

                            stack.Push(caseElement, position);
                            break;
                        }
                        /// <c> <CaseValues> ::= <CaseValue> </c>
                    case RuleConstantsST.RULE_CASEVALUES:
                        {
                            Position position ;
                            Position eposition ;
                            CaseValues caseValues = new CaseValues(Semantics.Verifier);
                            CaseValue caseValue = (CaseValue) stack.Pop();
                            position = caseValue.StartPosition;
                            eposition = caseValue.EndPosition;
                            caseValues.Add(caseValue);
                            caseValues.StartPosition = position;
                            caseValues.EndPosition = eposition;
                            caseValues.ValidatePosition();
                            caseValues.StartFromEndPoint();

                            stack.Push(caseValues, position);
                            break;
                        }
                        /// <c> <CaseValues> ::= <CaseValue> &#39;,&#39; <CaseValues> </c>
                    case RuleConstantsST.RULE_CASEVALUES_COMMA:
                        {
                            Position position ;
                            Position eposition ;
                            CaseValues caseValues = (CaseValues) stack.Pop();
                            eposition = caseValues.EndPosition;
                            stack.PopString(); // remove ","
                            CaseValue caseValue = (CaseValue) stack.Pop();
                            position = caseValues.StartPosition;
                            CaseValues newcaseValues = new CaseValues(Semantics.Verifier);
                            newcaseValues.Add(caseValue);
                            newcaseValues.Add(caseValues);
                            newcaseValues.StartPosition = position;
                            newcaseValues.EndPosition = eposition;
                            newcaseValues.ValidatePosition();
                            newcaseValues.StartFromEndPoint();

                            stack.Push(newcaseValues, position);
                            break;
                        }
                        /// <c> <CaseValue> ::= <subrange> </c>
                    case RuleConstantsST.RULE_CASEVALUE:
                        {
                            Position position ;
                            Position eposition ;
                            Casevalue_Subrange casevalue_Subrange = new Casevalue_Subrange(Semantics.Verifier);
                            casevalue_Subrange.caseValueType = CaseValueType.subrange;
                            casevalue_Subrange.subrange = (Subrange) stack.Pop();
                            position = casevalue_Subrange.subrange.StartPosition;
                            eposition = casevalue_Subrange.subrange.EndPosition;
                            casevalue_Subrange.StartPosition = position;
                            casevalue_Subrange.EndPosition = eposition;
                            casevalue_Subrange.ValidatePosition();
                            casevalue_Subrange.StartFromEndPoint();

                            stack.Push(casevalue_Subrange, position);
                            break;
                        }
                        /// <c> <CaseValue> ::= &#39;<signed_integer>&#39; </c>
                    case RuleConstantsST.RULE_CASEVALUE2:
                        {
                            Position position ;
                            Position eposition ;
                            ANY_INTLiteral intLiteralValue = (ANY_INTLiteral) stack.Pop();
                            position = intLiteralValue.StartPosition;
                            eposition = intLiteralValue.EndPosition;
                            Casevalue_Integer c =
                                new Casevalue_Integer((int) intLiteralValue.ANYINT_Value, Semantics.Verifier);
                            c.StartPosition = position;
                            c.EndPosition = eposition;
                            c.ValidatePosition();
                            c.StartFromEndPoint();

                            stack.Push(c, position);
                            break;
                        }
                        /// <c> <CaseValue> ::= <enumerated_value> </c>
                    case RuleConstantsST.RULE_CASEVALUE3:
                        {
                            Position position ;
                            Position eposition ;
                            CaseValue_Enum casevalue_Enum = new CaseValue_Enum(Semantics.Verifier);
                            casevalue_Enum.caseValueType = CaseValueType.enumerated_value;
                            casevalue_Enum.enumerated_Value = (Enumerated_Value) stack.Pop();
                            position = casevalue_Enum.enumerated_Value.StartPosition;
                            eposition = casevalue_Enum.enumerated_Value.EndPosition;
                            casevalue_Enum.StartPosition = position;
                            casevalue_Enum.EndPosition = eposition;
                            casevalue_Enum.ValidatePosition();
                            casevalue_Enum.StartFromEndPoint();
                            //temp	caseElement.ValueList.Add(enumCasevalue);
                            stack.Push(casevalue_Enum, position);
                            break;
                        }
                        /// <c> <iteration_statement> ::= <for_statement> </c>
                    case RuleConstantsST.RULE_ITERATION_STATEMENT:
                        {
                            break;
                        }
                        /// <c> <iteration_statement> ::= <while_statement> </c>
                    case RuleConstantsST.RULE_ITERATION_STATEMENT2:
                        {
                            break;
                        }
                        /// <c> <iteration_statement> ::= <repeat_statement> </c>
                    case RuleConstantsST.RULE_ITERATION_STATEMENT3:
                        {
                            break;
                        }
                        /// <c> <iteration_statement> ::= <exit_statement> </c>
                    case RuleConstantsST.RULE_ITERATION_STATEMENT4:
                        {
                            break;
                        }
                        /// <c> <for_statement> ::= FOR <control_variable> &#39;:=&#39; <for_list> DO <statement_list> &#39;END_FOR&#39; </c>
                    case RuleConstantsST.RULE_FOR_STATEMENT_FOR_COLONEQ_DO_END_FOR:
                        {
                            Position position ;
                            Position eposition ;
                            For_statement for_statement = new For_statement(Semantics.Verifier);
                            stack.PopString(out eposition); // Remove "END_FOR"
                            for_statement.statements = (Statements) stack.Pop(out position);
                            stack.PopString(); // Remove "Do"
                            for_statement.forList = (ForList) stack.Pop(out position);
                            stack.PopString(); // Remove ":"
                            for_statement.controlVariableRefrence =
                                (SimpleVarRefrence) stack.Pop(out position);
                            stack.PopString(out position); // Remove "for"
                            for_statement.StartPosition = position;
                            for_statement.EndPosition = eposition;
                            for_statement.ValidatePosition();
                            for_statement.StartFromEndPoint();

                            stack.Push(for_statement, position);
                            break;
                        }
                        /// <c> <control_variable> ::= indentifier </c>
                    case RuleConstantsST.RULE_CONTROL_VARIABLE_IDENTIFIER:
                        {
                            Position position ;
                            SimpleVarRefrence var =
                                new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position));
                            var.StartPosition = position;
                            var.EndPosition = position;
                            var.ValidatePosition();
                            var.StartFromEndPoint();

                            stack.Push(var, position);
                            break;
                        }
                        /// <c> <for_list> ::= <expression> TO <expression> </c>
                    case RuleConstantsST.RULE_FOR_LIST_TO:
                        {
                            Position position ;
                            Position eposition ;
                            ForList forList = new ForList(Semantics.Verifier);
                            forList.ToExpression = stack.PopExpression();
                            eposition = forList.ToExpression.EndPosition;
                            stack.PopString(); // remove "TO"
                            forList.FromExpression = stack.PopExpression();
                            position = forList.FromExpression.StartPosition;
                            forList.StartPosition = position;
                            forList.EndPosition = eposition;
                            forList.ValidatePosition();
                            forList.StartFromEndPoint();

                            stack.Push(forList, position);
                            break;
                        }
                        /// <c> <for_list> ::= <expression> TO <expression> BY <expression> </c>
                    case RuleConstantsST.RULE_FOR_LIST_TO_BY:
                        {
                            Position position ;
                            Position eposition ;
                            ForList forList = new ForList(Semantics.Verifier);
                            forList.ByExpression = stack.PopExpression(out eposition);
                            stack.PopString(); // remove "BY"
                            forList.ToExpression = stack.PopExpression();
                            stack.PopString(); // remove "TO"
                            forList.FromExpression = stack.PopExpression(out position);
                            forList.StartPosition = position;
                            forList.EndPosition = eposition;
                            forList.ValidatePosition();
                            forList.StartFromEndPoint();

                            stack.Push(forList, position);
                            break;
                        }
                        /// <c> <while_statement> ::= WHILE <expression> DO <statement_list> &#39;END_WHILE&#39; </c>
                    case RuleConstantsST.RULE_WHILE_STATEMENT_WHILE_DO_END_WHILE:
                        {
                            Position position ;
                            Position eposition ;
                            While_statement while_statement = new While_statement(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_WHILE"
                            while_statement.statements = (Statements) stack.Pop();
                            stack.PopString(); // remove "DO"
                            while_statement.Condition = (Expression) stack.Pop(out position);
                            stack.PopString(out position); // remove "WHILE"
                            while_statement.StartPosition = position;
                            while_statement.EndPosition = eposition;
                            while_statement.ValidatePosition();
                            while_statement.StartFromEndPoint();

                            stack.Push(while_statement, position);
                            break;
                        }
                        /// <c> <repeat_statement> ::= REPEAT <statement_list> UNTIL <expression> &#39;END_REPEAT&#39; </c>
                    case RuleConstantsST.RULE_REPEAT_STATEMENT_REPEAT_UNTIL_END_REPEAT:
                        {
                            Position position ;
                            Position eposition ;
                            Repeat_statement repeat_statement = new Repeat_statement(Semantics.Verifier);
                            stack.PopString(); // remove END_REPEAT
                            repeat_statement.Condition = (Expression) stack.Pop(out eposition);
                            stack.PopString(); // remove UNTIL
                            repeat_statement.statements = (Statements) stack.Pop(out position);
                            stack.PopString(out position); // remove REPEAT
                            repeat_statement.StartPosition = position;
                            repeat_statement.EndPosition = eposition;
                            repeat_statement.ValidatePosition();
                            repeat_statement.StartFromEndPoint();

                            stack.Push(repeat_statement, position);
                            break;
                        }
                        /// <c> <exit_statement> ::= EXIT </c>
                    case RuleConstantsST.RULE_EXIT_STATEMENT_EXIT:
                        {
                            Position position ;
                            stack.Pop(out position);
                            Exit_statement e = new Exit_statement(Semantics.Verifier);
                            e.StartPosition = position;
                            e.EndPosition = position;
                            e.ValidatePosition();
                            e.StartFromEndPoint();

                            stack.Push(e, position);
                            break;
                        }
                        /// <c> <func_decls> ::= <io_var_declarations> </c>
                    case RuleConstantsST.RULE_FUNC_DECLS:
                        {
                            Position position ;
                            Position eposition ;
                            VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            Var_declarations var_declarations = (Var_declarations) stack.Pop();
                            position = var_declarations.StartPosition;
                            eposition = var_declarations.EndPosition;
                            varDeclarationsList.Add(var_declarations);
                            varDeclarationsList.StartPosition = position;
                            varDeclarationsList.EndPosition = eposition;
                            varDeclarationsList.ValidatePosition();
                            varDeclarationsList.StartFromEndPoint();

                            stack.Push(varDeclarationsList, position);
                            break;
                        }
                        /// <c> <func_decls> ::= <function_var_decls> </c>
                    case RuleConstantsST.RULE_FUNC_DECLS2:
                        {
                            Position position ;
                            Position eposition ;
                            VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            Var_declarations var_declarations = (Var_declarations) stack.Pop();
                            varDeclarationsList.Add(var_declarations);
                            position = var_declarations.StartPosition;
                            eposition = var_declarations.EndPosition;
                            varDeclarationsList.StartPosition = position;
                            varDeclarationsList.EndPosition = eposition;
                            varDeclarationsList.ValidatePosition();
                            varDeclarationsList.StartFromEndPoint();

                            stack.Push(varDeclarationsList, position);
                            break;
                        }
                        /// <c> <func_decls> ::= <io_var_declarations> <func_decls> </c>
                    case RuleConstantsST.RULE_FUNC_DECLS3:
                        {
                            Position position ;
                            Position eposition ;
                            VarDeclarationsList varDeclarationsList =
                                (VarDeclarationsList) stack.Pop(out eposition);
                            VarDeclarationsList newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            Var_declarations var_declarations = (Var_declarations) stack.Pop();
                            newVarDeclarationsList.Add(var_declarations);
                            eposition = var_declarations.EndPosition;
                            newVarDeclarationsList.Add(varDeclarationsList);
                            position = varDeclarationsList.StartPosition;
                            newVarDeclarationsList.StartPosition = position;
                            newVarDeclarationsList.EndPosition = eposition;
                            newVarDeclarationsList.ValidatePosition();
                            newVarDeclarationsList.StartFromEndPoint();

                            stack.Push(newVarDeclarationsList, position);
                            break;
                        }
                        /// <c> <func_decls> ::= <function_var_decls> <func_decls> </c>
                    case RuleConstantsST.RULE_FUNC_DECLS4:
                        {
                            goto case RuleConstantsST.RULE_FUNC_DECLS3;
                        }

                        #endregion
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
    }
}