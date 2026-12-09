using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.CFF;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticsCFF
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            try
            {
                switch ((RuleConstantsCFF)production.Id)
                {
                        /// <c> <EOL_Closure> ::= EOL </c>
                    case RuleConstantsCFF.RULE_EOL_CLOSURE_EOL:
                        {
                            Position position ;
                            Position eposition ;
                            EOL_Closure eOL_Closure = new EOL_Closure(Semantics.Verifier);
                            stack.Pop(out position); // remove "EOL"
                            eposition = position;
                            eOL_Closure.StartPosition = position;
                            eOL_Closure.EndPosition = eposition;
                            eOL_Closure.ValidatePosition();
                            eOL_Closure.StartFromEndPoint();

                            stack.Push(eOL_Closure, position);
                            break;
                        }
                        /// <c> <EOL_Closure> ::= <EOL_Closure> EOL </c>
                    case RuleConstantsCFF.RULE_EOL_CLOSURE_EOL2:
                        {
                            stack.Pop(); // remove "EOL"
                            break;
                        }
                        /// <c> <common_file> ::= <info_section_list> </c>
                    case RuleConstantsCFF.RULE_COMMON_FILE:
                        {
                            Position position ;
                            CommonCFFFile commonCFFFile = new CommonCFFFile(Semantics.Verifier);
                            commonCFFFile.InfoSectionList = (InfoSectionList)stack.Pop(out position);
                            stack.Push(commonCFFFile, position);
                            break;
                        }
                        /// <c> <info_section_list> ::= <info_section> </c>
                    case RuleConstantsCFF.RULE_INFO_SECTION_LIST:
                        {
                            Position eposition ;
                            InfoSection infoSection = (InfoSection)stack.Pop(out eposition);
                            InfoSectionList newInfoSectionList = new InfoSectionList(Semantics.Verifier);
                            newInfoSectionList.Add(infoSection);

                            stack.Push(newInfoSectionList, eposition);
                            break;
                        }
                        /// <c> <info_section_list> ::= <info_section> <info_section_list> </c>
                    case RuleConstantsCFF.RULE_INFO_SECTION_LIST2:
                        {
                            Position eposition ;
                            InfoSectionList InfoSectionList = (InfoSectionList)stack.Pop();
                            InfoSection infoSection = (InfoSection)stack.Pop(out eposition);
                            ;
                            InfoSectionList newInfoSectionList = new InfoSectionList(Semantics.Verifier);
                            newInfoSectionList.Add(infoSection);
                            newInfoSectionList.Add(InfoSectionList);

                            stack.Push(newInfoSectionList, eposition);
                            break;
                        }
                        /// <c> <info_section_list> ::= <EOL_Closure> <info_section> </c>
                    case RuleConstantsCFF.RULE_INFO_SECTION_LIST3:
                        {
                            Position eposition ;
                            InfoSection infoSection = (InfoSection)stack.Pop(out eposition);
                            ;
                            stack.Pop(); // remove <EOL_Closure>
                            InfoSectionList newInfoSectionList = new InfoSectionList(Semantics.Verifier);
                            newInfoSectionList.Add(infoSection);

                            stack.Push(newInfoSectionList, eposition);
                            break;
                        }
                        /// <c> <info_section_list> ::= <EOL_Closure> <info_section> <info_section_list> </c>
                    case RuleConstantsCFF.RULE_INFO_SECTION_LIST4:
                        {
                            Position eposition ;
                            InfoSectionList InfoSectionList = (InfoSectionList)stack.Pop();
                            InfoSection infoSection = (InfoSection)stack.Pop(out eposition);
                            ;
                            stack.Pop(); //remove <EOL_Closure>
                            InfoSectionList newInfoSectionList = new InfoSectionList(Semantics.Verifier);
                            newInfoSectionList.Add(infoSection);
                            newInfoSectionList.Add(InfoSectionList);

                            stack.Push(newInfoSectionList, eposition);
                            break;
                        }
                        /// <c> <info_section> ::= label <section_expression_list> </c>
                    case RuleConstantsCFF.RULE_INFO_SECTION_LABEL:
                        {
                            Position eposition ;
                            InfoSection infoSection = new InfoSection(Semantics.Verifier);
                            infoSection.ExpressonList = (SectionExpressionList)stack.Pop(out eposition);
                            infoSection.Label = stack.PopString();

                            stack.Push(infoSection, eposition);
                            break;
                        }
                        /// <c> <section_expression_list> ::= <section_expression> </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION_LIST:
                        {
                            Position position ;
                            Position eposition ;
                            Section_expression section_expression =
                                (Section_expression)stack.Pop(out eposition);
                            position = eposition;
                            SectionExpressionList newSectionList = new SectionExpressionList(Semantics.Verifier);
                            newSectionList.Add(section_expression);
                            //							newSectionList.StartPosition = position;
                            //							newSectionList.EndPosition   = eposition;
                            //							newSectionList.ValidatePosition();
                            //							newSectionList.StartFromEndPoint();

                            stack.Push(newSectionList, position);
                            break;
                        }
                        /// <c> <section_expression_list> ::= <section_expression> <section_expression_list> </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION_LIST2:
                        {
                            Position position ;
                            Position eposition ;
                            SectionExpressionList sectionExprList =
                                (SectionExpressionList)stack.Pop(out eposition);
                            SectionExpressionList newSectionList = new SectionExpressionList(Semantics.Verifier);
                            newSectionList.Add((Section_expression)stack.Pop(out position));
                            newSectionList.Add(sectionExprList);
                            //							newSectionList.StartPosition = position;
                            //							newSectionList.EndPosition   = eposition;
                            //							newSectionList.ValidatePosition();
                            //							newSectionList.StartFromEndPoint();

                            stack.Push(newSectionList, position);
                            break;
                        }
                        /// <c> <section_expression> ::= EOL </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION_EOL:
                        {
                            Position position ;
                            stack.Pop(out position); // remove "EOL_Closure"
                            Section_expression_EOL section_expression_EOL = new Section_expression_EOL(Semantics.Verifier);

                            stack.Push(section_expression_EOL, position);
                            break;
                        }
                        /// <c> <section_expression> ::= <comment_string> EOL </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION_EOL2:
                        {
                            stack.Pop(); // remove EOL
                            Position position ;
                            Section_expression_Comment section_expression_Comment =
                                new Section_expression_Comment(Semantics.Verifier);
                            section_expression_Comment.Comment = stack.PopString(out position);
                            stack.Push(section_expression_Comment, position);
                            break;
                        }
                        /// <c> <section_expression> ::= <equation> EOL </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION_EOL3:
                        {
                            stack.Pop(); // remove EOL
                            Position position ;
                            Section_expression_Equation section_expression_Equation =
                                new Section_expression_Equation(Semantics.Verifier);
                            section_expression_Equation.Equation = (Equation)stack.Pop(out position);
                            stack.Push(section_expression_Equation, position);
                            break;
                        }
                        /// <c> <section_expression> ::= <equation> <comment_string> EOL </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION_EOL4:
                        {
                            Position position ;
                            Position eposition ;
                            Section_expression_EquationAndComment section_expression_EquationAndComment =
                                new Section_expression_EquationAndComment(Semantics.Verifier);
                            stack.Pop(out eposition); //remove EOL
                            section_expression_EquationAndComment.Comment = stack.PopString(); //remove Comment
                            Equation equation = (Equation)stack.Pop(out position);
                            section_expression_EquationAndComment.Equation = equation;

                            stack.Push(section_expression_EquationAndComment, position);
                            break;
                        }
                        /// <c> <section_expression> ::= <comment_string> </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION:
                        {
                            //here
                            Position position ;
                            Section_expression_Comment section_expression_Comment =
                                new Section_expression_Comment(Semantics.Verifier);
                            section_expression_Comment.Comment = stack.PopString(out position);
                            stack.Push(section_expression_Comment, position);
                            break;
                        }
                        /// <c> <section_expression> ::= <equation> </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION2:
                        {
                            //here                            
                            Position position ;
                            Section_expression_Equation section_expression_Equation =
                                new Section_expression_Equation(Semantics.Verifier);
                            section_expression_Equation.Equation = (Equation)stack.Pop(out position);
                            stack.Push(section_expression_Equation, position);
                            break;
                        }
                        /// <c> <section_expression> ::= <equation> <comment_string> </c>
                    case RuleConstantsCFF.RULE_SECTION_EXPRESSION3:
                        {
                            Position position ;
                            Position eposition ;
                            Section_expression_EquationAndComment section_expression_EquationAndComment =
                                new Section_expression_EquationAndComment(Semantics.Verifier);
                            section_expression_EquationAndComment.Comment = stack.PopString(out eposition); //remove Comment
                            Equation equation = (Equation)stack.Pop(out position);
                            section_expression_EquationAndComment.Equation = equation;
                            stack.Push(section_expression_EquationAndComment, position);
                            break;
                        }
                        /// <c> <comment_string> ::= &#39;visible_string&#39; </c>
                    case RuleConstantsCFF.RULE_COMMENT_STRING_VISIBLE_STRING:
                        {
                            //Do nothing
                            break;
                        }
                        /// <c> <equation> ::= &#39;visible_string&#39; &#39;=&#39; <value_list> </c>
                    case RuleConstantsCFF.RULE_EQUATION_VISIBLE_STRING_EQ:
                        {
                            Equation equation = new Equation(Semantics.Verifier);
                            Position eposition ;
                            equation.ValueList = (Value_ExpressionList)stack.Pop(out eposition);
                            stack.Pop(); // remove "="
                            equation.LeftSide = stack.PopString();

                            stack.Push(equation, eposition);
                            break;
                        }
                        /// <c> <equation> ::= &#39;visible_string&#39; &#39;=&#39; </c>
                    case RuleConstantsCFF.RULE_EQUATION_VISIBLE_STRING_EQ2:
                        {
                            //here
                            Equation equation = new Equation(Semantics.Verifier);
                            Position position ;
                            Position eposition ;
                            stack.Pop(out eposition); // remove "="
                            equation.LeftSide = stack.PopString(out position);
                            stack.Push(equation, eposition);
                            break;
                        }
                        /// <c> <value_list> ::= <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_LIST:
                        {
                            Position eposition ;
                            Value_ExpressionList valueList = new Value_ExpressionList(Semantics.Verifier);
                            valueList.Add((Value_Expression)stack.Pop(out eposition));

                            stack.Push(valueList, eposition);
                            break;
                        }
                        /// <c> <value_list> ::= <value_expression> &#39;,&#39; <value_list> </c>
                    case RuleConstantsCFF.RULE_VALUE_LIST_COMMA:
                        {
                            Position position ;
                            Position eposition ;
                            Value_ExpressionList valueList = (Value_ExpressionList)stack.Pop(out eposition);
                            stack.Pop(out position); // remoce ","
                            Value_ExpressionList newValueList = new Value_ExpressionList(Semantics.Verifier);
                            newValueList.Add((Value_Expression)stack.Pop());
                            newValueList.Add(valueList);
                            stack.Push(newValueList, eposition);
                            break;
                        }
                        /// <c> <value_list> ::= <value_list> &#39;,&#39; &#39;\&#39; EOL <value_list> </c>
                    case RuleConstantsCFF.RULE_VALUE_LIST_COMMA_BACKSLASH_EOL:
                        {
                            Position position ;
                            Position eposition ;
                            Value_ExpressionList valueList2 = (Value_ExpressionList)stack.Pop(out eposition);
                            stack.Pop(); // remove "EOL"
                            stack.Pop(); // remove "\"
                            stack.Pop(); // remove ","
                            Value_ExpressionList newValueList = new Value_ExpressionList(Semantics.Verifier);
                            Value_ExpressionList valueList1 = (Value_ExpressionList)stack.Pop(out position);
                            newValueList.Add(valueList1);
                            newValueList.Add(valueList2);
                            stack.Push(newValueList, eposition);
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;+&#39; <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_PLUS:
                        {
                            Position position ;
                            Position eposition ;
                            Value_Expression_TwoOperands Value_Expression_TwoOperands =
                                new Value_Expression_TwoOperands(Semantics.Verifier);
                            object obj = stack.Pop(out eposition);

                            if (obj is Simple_Value_Expression)
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Simple_Value_Expression)obj;
                            else
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Value_Expression_TwoOperands)obj;

                            Value_Expression_TwoOperands.Op = stack.PopString()[0];
                            Value_Expression_TwoOperands.LHSSimple_Value_Expression =
                                (Simple_Value_Expression)stack.Pop(out position);

                            stack.Push(Value_Expression_TwoOperands, eposition);
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;~&#39; <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_TILDE:
                        {
                            goto case RuleConstantsCFF.RULE_VALUE_EXPRESSION_PLUS;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;,&#39; <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_COMMA:
                        {
                            // here
                            goto case RuleConstantsCFF.RULE_VALUE_EXPRESSION_PLUS;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;\&#39; EOL &#39;+&#39; <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_BACKSLASH_EOL_PLUS:
                        {
                            Position eposition ;
                            Value_Expression_TwoOperands Value_Expression_TwoOperands =
                                new Value_Expression_TwoOperands(Semantics.Verifier);

                            object obj = stack.Pop(out eposition);

                            if (obj is Simple_Value_Expression)
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Simple_Value_Expression)obj;
                            else
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Value_Expression_TwoOperands)obj;

                            Value_Expression_TwoOperands.Op = stack.PopString(out eposition)[0];
                            stack.Pop(); //remove EOL
                            stack.Pop(); //remove \
                            Value_Expression_TwoOperands.LHSSimple_Value_Expression =
                                (Simple_Value_Expression)stack.Pop();

                            stack.Push(Value_Expression_TwoOperands, eposition);
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;\&#39; EOL &#39;~&#39; <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_BACKSLASH_EOL_TILDE:
                        {
                            Position position ;
                            Position eposition ;
                            Value_Expression_TwoOperands Value_Expression_TwoOperands =
                                new Value_Expression_TwoOperands(Semantics.Verifier);

                            object obj = stack.Pop(out eposition);

                            if (obj is Simple_Value_Expression)
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Simple_Value_Expression)obj;
                            else
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Value_Expression_TwoOperands)obj;


                            Value_Expression_TwoOperands.Op = stack.PopString()[0];
                            stack.Pop(); //remove EOL
                            stack.Pop(); //remove \
                            Value_Expression_TwoOperands.LHSSimple_Value_Expression =
                                (Simple_Value_Expression)stack.Pop(out position);

                            stack.Push(Value_Expression_TwoOperands, eposition);
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;\&#39; EOL &#39;,&#39; <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_BACKSLASH_EOL_COMMA:
                        {
                            //here
                            Position position ;
                            Position eposition ;
                            Value_Expression_TwoOperands Value_Expression_TwoOperands =
                                new Value_Expression_TwoOperands(Semantics.Verifier);

                            object obj = stack.Pop(out eposition);

                            if (obj is Simple_Value_Expression)
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Simple_Value_Expression)obj;
                            else
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Value_Expression_TwoOperands)obj;

                            Value_Expression_TwoOperands.Op = stack.PopString()[0];
                            stack.Pop(); //remove EOL
                            stack.Pop(); //remove \
                            Value_Expression_TwoOperands.LHSSimple_Value_Expression =
                                (Simple_Value_Expression)stack.Pop(out position);

                            stack.Push(Value_Expression_TwoOperands, eposition);
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;+&#39; &#39;\&#39; EOL <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_PLUS_BACKSLASH_EOL:
                        {
                            Position position ;
                            Position eposition ;
                            Value_Expression_TwoOperands Value_Expression_TwoOperands =
                                new Value_Expression_TwoOperands(Semantics.Verifier);

                            object obj = stack.Pop(out eposition);

                            if (obj is Simple_Value_Expression)
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Simple_Value_Expression)obj;
                            else
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Value_Expression_TwoOperands)obj;


                            stack.Pop(); //remove EOL
                            stack.Pop(); //remove \
                            Value_Expression_TwoOperands.Op = stack.PopString()[0];
                            Value_Expression_TwoOperands.LHSSimple_Value_Expression =
                                (Simple_Value_Expression)stack.Pop(out position);

                            stack.Push(Value_Expression_TwoOperands, eposition);
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;~&#39; &#39;\&#39; EOL <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_TILDE_BACKSLASH_EOL:
                        {
                            Position position ;
                            Position eposition ;
                            Value_Expression_TwoOperands Value_Expression_TwoOperands =
                                new Value_Expression_TwoOperands(Semantics.Verifier);

                            object obj = stack.Pop(out eposition);

                            if (obj is Simple_Value_Expression)
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Simple_Value_Expression)obj;
                            else
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Value_Expression_TwoOperands)obj;

                            stack.Pop(); //remove EOL
                            stack.Pop(); //remove \
                            Value_Expression_TwoOperands.Op = stack.PopString()[0];
                            Value_Expression_TwoOperands.LHSSimple_Value_Expression =
                                (Simple_Value_Expression)stack.Pop(out position);

                            stack.Push(Value_Expression_TwoOperands, eposition);
                            break;
                        }
                        /// <c> <value_expression> ::= <simple_value_expression> &#39;,&#39; &#39;\&#39; EOL <value_expression> </c>
                    case RuleConstantsCFF.RULE_VALUE_EXPRESSION_COMMA_BACKSLASH_EOL:
                        {
                            //here
                            Position position ;
                            Position eposition ;
                            Value_Expression_TwoOperands Value_Expression_TwoOperands =
                                new Value_Expression_TwoOperands(Semantics.Verifier);

                            object obj = stack.Pop(out eposition);

                            if (obj is Simple_Value_Expression)
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Simple_Value_Expression)obj;
                            else
                                Value_Expression_TwoOperands.RHS_Value_Expression =
                                    (Value_Expression_TwoOperands)obj;

                            stack.Pop(); //remove EOL
                            stack.Pop(); //remove \
                            Value_Expression_TwoOperands.Op = stack.PopString()[0];
                            Value_Expression_TwoOperands.LHSSimple_Value_Expression =
                                (Simple_Value_Expression)stack.Pop(out position);

                            stack.Push(Value_Expression_TwoOperands, eposition);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;integer_expression&#39; </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_INTEGER_EXPRESSION:
                        {
                            Simple_Value_Expression_integer val = new Simple_Value_Expression_integer(Semantics.Verifier);
                            Position p = new Position();

                            try
                            {
                                string s = stack.PopString(out p);
                                val.Value = int.Parse(s);
                            }
                            catch (Exception e)
                            {
                                Main.Migrate.MainManager.WriteError(e);
                            }
                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;+&#39; &#39;integer_expression&#39; </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_PLUS_INTEGER_EXPRESSION:
                        {
                            //here
                            Simple_Value_Expression_integer val = new Simple_Value_Expression_integer(Semantics.Verifier);
                            Position p ;
                            val.Value = int.Parse(stack.PopString(out p));
                            stack.Pop();
                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;-&#39; &#39;integer_expression&#39; </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_MINUS_INTEGER_EXPRESSION:
                        {
                            //here
                            Simple_Value_Expression_integer val = new Simple_Value_Expression_integer(Semantics.Verifier);
                            Position p;
                            val.Value = int.Parse(stack.PopString(out p));
                            val.Value = (val.Value) * (-1);
                            stack.Pop();
                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;floating_expression&#39; </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_FLOATING_EXPRESSION:
                        {
                            Simple_Value_Expression_float val = new Simple_Value_Expression_float(Semantics.Verifier);
                            Position p ;
                            val.Value = float.Parse(stack.PopString(out p));
                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= <exponential_expression> </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION:
                        {
                            break;
                        }
                        /// <c> <simple_value_expression> ::= <visible_string_expression> </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION2:
                        {
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;+&#39; <visible_string_expression> </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_PLUS:
                        {
                            // here
                            Simple_Value_Expression_VisibleString val =
                                new Simple_Value_Expression_VisibleString(Semantics.Verifier);
                            Position p ;
                            val.Value = "+" + stack.Pop(out p);
                            stack.Pop();
                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;-&#39; <visible_string_expression> </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_MINUS:
                        {
                            // here
                            Simple_Value_Expression_VisibleString val =
                                new Simple_Value_Expression_VisibleString(Semantics.Verifier);
                            Position p;
                            val.Value = "-" + stack.Pop(out p);
                            stack.Pop();
                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;hexadecimal_expression&#39; </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_HEXADECIMAL_EXPRESSION:
                        {
                            Simple_Value_Expression_Hexadecimal_Sequence hexVal =
                                new Simple_Value_Expression_Hexadecimal_Sequence(Semantics.Verifier);
                            Position pos = new Position();
                            string str = stack.PopString();
                            hexVal.HexVal = str; //byte.Parse(str,NumberStyles.HexNumber

                            stack.Push(hexVal, pos);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;Boolean_expression&#39; </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_BOOLEAN_EXPRESSION:
                        {
                            Simple_Value_Expression_Bool val = new Simple_Value_Expression_Bool(Semantics.Verifier);
                            Position p ;
                            string str = stack.PopString(out p);
                            if (str.Trim().ToUpper() == "TRUE" || str.Trim().ToUpper() == "1")
                                val.Value = true;
                            else
                                val.Value = false;

                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <simple_value_expression> ::= &#39;date_expression&#39; </c>
                    case RuleConstantsCFF.RULE_SIMPLE_VALUE_EXPRESSION_DATE_EXPRESSION:
                        {
                            // here
                            Simple_Value_Expression_VisibleString val =
                                new Simple_Value_Expression_VisibleString(Semantics.Verifier);
                            Position p ;
                            string str = stack.PopString(out p);
                            val.Value = str;
                            stack.Push(val, p);
                            break;
                        }
                        /// <c> <exponential_expression> ::= &#39;integer_expressionE&#39; &#39;integer_expression&#39; </c>
                    case RuleConstantsCFF.RULE_EXPONENTIAL_EXPRESSION_INTEGER_EXPRESSIONE_INTEGER_EXPRESSION:
                        {
                            Position position ;
                            Position eposition ;
                            string strExp = stack.PopString(out eposition);
                            string strBase = stack.PopString(out position); //integer_expressionE
                            strBase = strBase.Remove(strBase.Length - 1, 1); // remove "E"

                            Simple_Value_Expression_Exp val = new Simple_Value_Expression_Exp(Semantics.Verifier);
                            val.Base = int.Parse(strBase.Trim());
                            val.Exp = int.Parse(strExp.Trim());

                            stack.Push(val, eposition);
                            break;
                        }
                        /// <c> <exponential_expression> ::= &#39;floating_expressionE&#39; &#39;integer_expression&#39; </c>
                    case RuleConstantsCFF.RULE_EXPONENTIAL_EXPRESSION_FLOATING_EXPRESSIONE_INTEGER_EXPRESSION:
                        {
                            Position position ;
                            Position eposition ;
                            string strExp = stack.PopString(out eposition);
                            string strBase = stack.PopString(out position); //integer_expressionE
                            strBase = strBase.Remove(strBase.Length - 1, 1); // remove "E"

                            Simple_Value_Expression_Exp val = new Simple_Value_Expression_Exp(Semantics.Verifier);
                            val.Base = float.Parse(strBase.Trim());
                            val.Exp = int.Parse(strExp.Trim());

                            stack.Push(val, eposition);
                            break;
                        }
                        /// <c> <exponential_expression> ::= &#39;floating_expressionE&#39; &#39;+&#39; &#39;integer_expression&#39; </c>
                    case
                        RuleConstantsCFF.
                            RULE_EXPONENTIAL_EXPRESSION_FLOATING_EXPRESSIONE_PLUS_INTEGER_EXPRESSION:
                        {
                            Position position ;
                            Position eposition ;
                            string strExp = stack.PopString(out eposition);
                            stack.Pop();
                            string strBase = stack.PopString(out position); //integer_expressionE
                            strBase = strBase.Remove(strBase.Length - 1, 1); // remove "E"

                            Simple_Value_Expression_Exp val = new Simple_Value_Expression_Exp(Semantics.Verifier);
                            val.Base = float.Parse(strBase.Trim());
                            val.Exp = int.Parse(strExp.Trim());

                            stack.Push(val, eposition);
                            break;
                        }
                        /// <c> <exponential_expression> ::= &#39;floating_expressionE&#39; &#39;-&#39; &#39;integer_expression&#39; </c>
                    case
                        RuleConstantsCFF.
                            RULE_EXPONENTIAL_EXPRESSION_FLOATING_EXPRESSIONE_MINUS_INTEGER_EXPRESSION:
                        {
                            Position position ;
                            Position eposition ;
                            string strExp = stack.PopString(out eposition);
                            stack.Pop();
                            string strBase = stack.PopString(out position); //integer_expressionE
                            strBase = strBase.Remove(strBase.Length - 1, 1); // remove "E"

                            Simple_Value_Expression_Exp val = new Simple_Value_Expression_Exp(Semantics.Verifier);
                            val.Base = float.Parse(strBase.Trim());
                            val.Exp = (int.Parse(strExp.Trim())) * (-1);

                            stack.Push(val, eposition);
                            break;
                        }
                        /// <c> <exponential_expression> ::= &#39;integer_expressionE&#39; &#39;+&#39; &#39;integer_expression&#39; </c>
                    case
                        RuleConstantsCFF.RULE_EXPONENTIAL_EXPRESSION_INTEGER_EXPRESSIONE_PLUS_INTEGER_EXPRESSION
                        :
                        {
                            Position position ;
                            Position eposition ;
                            string strExp = stack.PopString(out eposition);
                            stack.Pop();
                            string strBase = stack.PopString(out position); //integer_expressionE
                            strBase = strBase.Remove(strBase.Length - 1, 1); // remove "E"

                            Simple_Value_Expression_Exp val = new Simple_Value_Expression_Exp(Semantics.Verifier);
                            val.Base = float.Parse(strBase.Trim());
                            val.Exp = int.Parse(strExp.Trim());

                            stack.Push(val, eposition);
                            break;
                        }
                        /// <c> <exponential_expression> ::= &#39;integer_expressionE&#39; &#39;-&#39; &#39;integer_expression&#39; </c>
                    case
                        RuleConstantsCFF.
                            RULE_EXPONENTIAL_EXPRESSION_INTEGER_EXPRESSIONE_MINUS_INTEGER_EXPRESSION:
                        {
                            Position position ;
                            Position eposition ;
                            string strExp = stack.PopString(out eposition);
                            stack.Pop();
                            string strBase = stack.PopString(out position); //integer_expressionE
                            strBase = strBase.Remove(strBase.Length - 1, 1); // remove "E"

                            Simple_Value_Expression_Exp val = new Simple_Value_Expression_Exp(Semantics.Verifier);
                            val.Base = float.Parse(strBase.Trim());
                            val.Exp = (int.Parse(strExp.Trim())) * (-1);

                            stack.Push(val, eposition);
                            break;
                        }
                        /// <c> <visible_string_expression> ::= &#39;visible_string&#39; </c>
                    case RuleConstantsCFF.RULE_VISIBLE_STRING_EXPRESSION_VISIBLE_STRING:
                        {
                            Position eposition ;
                            string str = Semantics.RemoveCoutes(stack.PopString(out eposition));

                            Simple_Value_Expression_VisibleString val =
                                new Simple_Value_Expression_VisibleString(Semantics.Verifier);
                            val.Value = str;

                            stack.Push(val, eposition);
                            break;
                        }
                        //	break;
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
    }
}
