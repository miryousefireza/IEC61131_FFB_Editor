using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.IL;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticIL_Instructions
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            switch ((RuleConstantsIL)production.Id)
            {
                #region IL_Instructions

                /// <c> <EOL_Closure> ::= EOL </c>
                case RuleConstantsIL.RULE_EOL_CLOSURE_EOL:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        EOL_Closure eOL_Closure = new EOL_Closure(Semantics.Verifier);
                        stack.PopString(out position); // remove "EOL_Closure"
                        eOL_Closure.StartPosition = position;
                        eOL_Closure.EndPosition = eposition;
                        eOL_Closure.ValidatePosition();
                        eOL_Closure.StartFromEndPoint();

                        stack.Push(eOL_Closure, position);
                        break;
                    }

                /// <c> <EOL_Closure> ::= <EOL_Closure> EOL </c>
                case RuleConstantsIL.RULE_EOL_CLOSURE_EOL2:
                    {
                        stack.Pop(); // Remove "EOL "
                        //Do Nothing More
                        break;
                    }
                /// <c> <instruction_list> ::= <il_instruction> </c>
                case RuleConstantsIL.RULE_INSTRUCTION_LIST:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instructions Il_instructions = new Il_Instructions(Semantics.Verifier);
                        Il_Instruction il_Instruction = (Il_Instruction)stack.Pop();
                        position = il_Instruction.StartPosition;
                        eposition = il_Instruction.EndPosition;
                        Il_instructions.Add(il_Instruction);
                        Il_instructions.StartPosition = il_Instruction.StartPosition;
                        Il_instructions.EndPosition = il_Instruction.EndPosition;
                        Il_instructions.ValidatePosition();
                        Il_instructions.StartFromEndPoint();

                        stack.Push(Il_instructions, position);
                        break;
                    }
                /// <c> <instruction_list> ::= <il_instruction> <EOL_Closure> </c>
                case RuleConstantsIL.RULE_INSTRUCTION_LIST2:
                    {
                        stack.Remove(0); //remove  <EOL_Closure>

                        goto case RuleConstantsIL.RULE_INSTRUCTION_LIST;
                    }
                /// <c> <instruction_list> ::= <il_instruction> <EOL_Closure> <instruction_list> </c>							
                case RuleConstantsIL.RULE_INSTRUCTION_LIST3:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instructions il_instructions = (Il_Instructions)stack.Pop();
                        eposition = il_instructions.EndPosition;
                        stack.Pop(); // Remove <EOL_Closure>
                        Il_Instructions newIl_instructions = new Il_Instructions(Semantics.Verifier);
                        Il_Instruction il_Instruction = (Il_Instruction)stack.Pop();
                        position = il_Instruction.StartPosition;
                        newIl_instructions.Add(il_Instruction);
                        newIl_instructions.Add(il_instructions);
                        newIl_instructions.StartPosition = il_Instruction.StartPosition;
                        newIl_instructions.EndPosition = il_instructions.EndPosition;
                        newIl_instructions.ValidatePosition();
                        newIl_instructions.StartFromEndPoint();

                        stack.Push(newIl_instructions, position);
                        break;
                    }
                /// <c> <Il_instruction> ::= <il_simple_operation> 
                case RuleConstantsIL.RULE_IL_INSTRUCTION:
                    {
                        // Do nothing
                        break;
                    }
                /// <c> <Il_instruction> ::= <il_expression> 
                case RuleConstantsIL.RULE_IL_INSTRUCTION2:
                    {
                        // Do Nothing
                        break;
                    }
                /// <c> <Il_instruction> ::= <ILExp_or_fbformalCallNoParam> </c>
                case RuleConstantsIL.RULE_IL_INSTRUCTION3:
                    {
                        //Do nothing
                        break;
                    }
                /// <c> <Il_instruction> ::= <il_jump_operation>
                case RuleConstantsIL.RULE_IL_INSTRUCTION4:
                    {
                        // Do nothing
                        break;
                    }
                /// <c> <Il_instruction> ::= <il_fb_call> 
                case RuleConstantsIL.RULE_IL_INSTRUCTION5:
                    {
                        // Do nothing
                        break;
                    }
                /// <c> <Il_instruction> ::= <il_formal_funct_call> 
                case RuleConstantsIL.RULE_IL_INSTRUCTION6:
                    {
                        // Do nothing
                        break;
                    }
                /// <c> <Il_instruction> ::= il_return_operator
                case RuleConstantsIL.RULE_IL_INSTRUCTION_IL_RETURN_OPERATOR:
                    {
                        Position position = new Position();
                        Position eposition = new Position();

                        Il_return_operator il_return_operator =
                            new Il_return_operator(stack.PopString(out position), Semantics.Verifier);
                        Il_Instruction_return Il_instruction_return =
                            new Il_Instruction_return(il_return_operator, Semantics.Verifier);
                        Il_instruction_return.il_return_operator =
                            (Il_return_operator)stack.Pop(out position);
                        Il_instruction_return.StartPosition = position;
                        Il_instruction_return.EndPosition = eposition;
                        Il_instruction_return.ValidatePosition();
                        Il_instruction_return.StartFromEndPoint();

                        stack.Push(Il_instruction_return, position);
                        break;
                    }
                /// <c> <Il_instruction> ::= <Label> &#39;:&#39; <il_simple_operation> </c>
                case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instruction Il_instruction = (Il_Instruction)stack.Pop();
                        eposition = Il_instruction.EndPosition;
                        stack.PopString(); // remove ":"
                        Il_instruction.label = stack.PopString(out position);
                        Il_instruction.StartPosition = position;
                        Il_instruction.EndPosition = eposition;
                        Il_instruction.ValidatePosition();
                        Il_instruction.StartFromEndPoint();

                        stack.Push(Il_instruction, position);
                        break;
                    }
                /// <c> <Il_instruction> ::= <Label> &#39;:&#39; <il_expression> </c>
                case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON2:
                    {
                        goto case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON;
                    }
                /// <c> <Il_instruction> ::= <Label> &#39;:&#39; <il_jump_operation> </c>
                case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON3:
                    {
                        goto case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON;
                    }
                /// <c> <Il_instruction> ::= <Label> &#39;:&#39; <il_fb_call> </c>
                case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON4:
                    {
                        goto case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON;
                    }
                /// <c> <Il_instruction> ::= <Label> &#39;:&#39; <il_formal_funct_call> </c>
                case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON5:
                    {
                        goto case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON;
                    }
                /// <c> <Il_instruction> ::= <Label> &#39;:&#39; &#39;il_return_operator&#39; </c>
                case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON_IL_RETURN_OPERATOR:
                    {
                        goto case RuleConstantsIL.RULE_IL_INSTRUCTION_COLON;
                    }
                /// <c> <label> ::= identifier </c>
                case RuleConstantsIL.RULE_LABEL_IDENTIFIER:
                    {
                        // do nothing;
                        break;
                    }
                /// <c> <il_simple_operation> ::= identifier </c>
                case RuleConstantsIL.RULE_IL_SIMPLE_OPERATION_IDENTIFIER:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instruction il_simple_operation;
                        string str = stack.PopString(out position);
                        if (Il_simple_operator.IsSimpleOperator(str))
                        {
                            Il_simple_operator il_simple_operator =
                                new Il_simple_operator(str, Semantics.Verifier);
                            il_simple_operator.StartPosition = position;
                            il_simple_operator.EndPosition = eposition;
                            il_simple_operation =
                                new Il_Instruction_SimpleOp(Semantics.Verifier, il_simple_operator);
                        }
                        else if (Il_expr_operator.Is_expr_oprator(str))
                        {
                            Il_expr_operator il_expr_operator = new Il_expr_operator(str, Semantics.Verifier);
                            il_expr_operator.StartPosition = position;
                            il_expr_operator.EndPosition = eposition;
                            il_simple_operation =
                                new Il_Instruction_Expression(Semantics.Verifier, il_expr_operator);
                        }
                        else
                        {
                            il_simple_operation = new Il_Instruction_function(Semantics.Verifier, str);
                        }

                        il_simple_operation.StartPosition = position;
                        il_simple_operation.EndPosition = eposition;
                        il_simple_operation.ValidatePosition();
                        il_simple_operation.StartFromEndPoint();

                        stack.Push(il_simple_operation, position);
                        break;
                    }
                /// <c> <il_simple_operation> ::= identifier  <il_operand_list> </c>
                case RuleConstantsIL.RULE_IL_SIMPLE_OPERATION_IDENTIFIER2:
                    {
                        // function_name il_operand_list |
                        //	<il_simple_operator> <il_operand> ====> identifier <il_operand_list>
                        //	<il_epxr_operator>	 <il_operand> ====> identifier <il_operand_list>
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_operands il_operands = (Il_operands)stack.Pop();
                        eposition = il_operands.EndPosition;
                        Il_Instruction Il_instruction;
                        string str = stack.PopString(out position);
                        if (Il_simple_operator.IsSimpleOperator(str))
                            Il_instruction =
                                new Il_Instruction_SimpleOp(Semantics.Verifier,
                                                            new Il_simple_operator(str, Semantics.Verifier),
                                                            il_operands[0]);
                        else if (Il_expr_operator.Is_expr_oprator(str))
                            Il_instruction =
                                new Il_Instruction_Expression(Semantics.Verifier,
                                                              new Il_expr_operator(str, Semantics.Verifier),
                                                              il_operands[0]);
                        else
                        {
                            IL_ParamElements il_ParamElements = new IL_ParamElements(Semantics.Verifier);
                            foreach (Il_operand il_operand in il_operands)
                            {
                                IL_ParamElement_ilOperand il_ParamElement =
                                    new IL_ParamElement_ilOperand(Semantics.Verifier);
                                il_ParamElement.il_operand = il_operand;
                                il_ParamElements.Add(il_ParamElement);
                            }
                            Il_instruction =
                                new Il_Instruction_function(Semantics.Verifier, str, il_ParamElements, Semantics.Verifier);
                        }
                        Il_instruction.StartPosition = position;
                        Il_instruction.EndPosition = eposition;
                        Il_instruction.ValidatePosition();
                        Il_instruction.StartFromEndPoint();

                        stack.Push(Il_instruction, position);
                        break;
                    }
                /// <c> <ILExp_or_fbformalCallNoParam> ::= identifier &#39;(&#39; <EOL_Closure> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_ILEXP_OR_FBFORMALCALLNOPARAM_IDENTIFIER_LPARAN_RPARAN:
                    {
                        //"ILExpression" or "name funciton Call with No Parameter"
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.Pop(out eposition); // remove ")"
                        stack.Pop(); // remove "EOL_Closure"
                        stack.Pop(); // remove "("
                        Il_Instruction il_simple_operation;
                        string str = stack.PopString(out position);
                        if (Il_expr_operator.Is_expr_oprator(str))
                            il_simple_operation =
                                new Il_Instruction_Expression(Semantics.Verifier,
                                                              new Il_expr_operator(str, Semantics.Verifier));
                        else
                            il_simple_operation = new Il_Instruction_function(Semantics.Verifier, str);
                        il_simple_operation.StartPosition = position;
                        il_simple_operation.EndPosition = eposition;
                        il_simple_operation.ValidatePosition();
                        il_simple_operation.StartFromEndPoint();

                        stack.Push(il_simple_operation, position);
                        break;
                    }
                /// <c> <il_expression> ::= identifier &#39;(&#39; <il_operand> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.Pop(out eposition); // remove ")"
                        Il_operand il_operand = (Il_operand)stack.Pop();
                        stack.Pop(); // remove "("
                        string str = stack.PopString(out position);
                        Il_Instruction_Expression il_expression =
                            new Il_Instruction_Expression(Semantics.Verifier, new Il_expr_operator(str, Semantics.Verifier));
                        il_expression.il_operand = il_operand;
                        //il_expression.il_expr_operator = new Il_expr_operator(str);
                        il_expression.il_expr_operator.StartPosition = position;
                        il_expression.il_expr_operator.EndPosition = eposition;
                        il_expression.StartPosition = position;
                        il_expression.EndPosition = eposition;
                        il_expression.ValidatePosition();
                        il_expression.StartFromEndPoint();

                        stack.Push(il_expression, position);
                        break;
                    }
                /// <c> <il_expression> ::= identifier &#39;(&#39; <EOL_Closure> <simple_instr_list> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN2:
                    {
                        //  identifier '('  		 <EOL_Closure> <simple_instr_list> ')'
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.Pop(out eposition); // remove ")"
                        Il_Instructions il_instructions = (Il_Instructions)stack.Pop();
                        stack.Pop(); // remove "EOL_Closure"
                        stack.Pop(); // remove "("
                        string str = stack.PopString(out position);
                        Il_Instruction_Expression il_instruction =
                            new Il_Instruction_Expression(Semantics.Verifier, new Il_expr_operator(str, Semantics.Verifier));
                        il_instruction.il_operand = null;
                        il_instruction.instructionList = il_instructions;
                        il_instruction.StartPosition = position;
                        il_instruction.EndPosition = eposition;
                        il_instruction.ValidatePosition();
                        il_instruction.StartFromEndPoint();

                        stack.Push(il_instruction, position);
                        break;
                    }
                /// <c> <il_expression> ::= identifier &#39;(&#39; <il_operand> <EOL_Closure> <simple_instr_list> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN3:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.Pop(out eposition); // remove ")"
                        Il_Instructions il_instructions = (Il_Instructions)stack.Pop();
                        stack.Pop(); // remove "EOL_Closure"
                        Il_operand il_operand = (Il_operand)stack.Pop();
                        stack.Pop(); // remove "("
                        string str = stack.PopString(out position);
                        Il_Instruction_Expression il_expression =
                            new Il_Instruction_Expression(Semantics.Verifier);
                        il_expression.instructionList = il_instructions;
                        il_expression.il_expr_operator = new Il_expr_operator(str, Semantics.Verifier);
                        il_expression.il_expr_operator.StartPosition = position;
                        il_expression.il_expr_operator.EndPosition = eposition;
                        il_expression.il_operand = il_operand;
                        il_expression.StartPosition = position;
                        il_expression.EndPosition = eposition;
                        il_expression.ValidatePosition();
                        il_expression.StartFromEndPoint();

                        stack.Push(il_expression, position);
                        break;
                    }
                ///il_expression ::= il_expr_operator '(' [il_operand] EOL {EOL} [simple_instr_list] ')'
                /// <c> <il_expression> ::= identifier &#39;(&#39; <il_operand> <EOL_Closure> <simple_instr_list> &#39;)&#39; </c>	
                case RuleConstantsIL.RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN4:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.Pop(out eposition); // remove ")"
                        //il_Instruction_Expression.il_expr_operator = instructionList
                        Il_Instruction_Expression il_Instruction_Expression =
                            new Il_Instruction_Expression(Semantics.Verifier);
                        il_Instruction_Expression.instructionList = (Il_Instructions)stack.Pop();
                        stack.Pop(); // remove "Eol_Closure"
                        il_Instruction_Expression.il_operand = (Il_operand)stack.Pop();
                        stack.Pop(); // remove "("
                        string str = stack.PopString(out position);
                        il_Instruction_Expression.il_expr_operator = new Il_expr_operator(str, Semantics.Verifier);
                        il_Instruction_Expression.il_expr_operator.StartPosition = position;
                        il_Instruction_Expression.il_expr_operator.EndPosition = eposition;
                        il_Instruction_Expression.StartPosition = position;
                        il_Instruction_Expression.EndPosition = eposition;
                        il_Instruction_Expression.ValidatePosition();
                        il_Instruction_Expression.StartFromEndPoint();

                        stack.Push(il_Instruction_Expression, position);
                        break;
                    }
                /// <c> <il_jump_operation> ::= &#39;il_jump_operator&#39; <Label> </c>
                case RuleConstantsIL.RULE_IL_JUMP_OPERATION_IL_JUMP_OPERATOR:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instruction_jump_operation Il_instruction_jump_operation =
                            new Il_Instruction_jump_operation(Semantics.Verifier);
                        Il_instruction_jump_operation.jumpLabel = stack.PopString(out eposition);
                        Il_instruction_jump_operation.jump_operator =
                            new Il_jump_operator(stack.PopString(out position), Semantics.Verifier);
                        Il_instruction_jump_operation.jump_operator.StartPosition = position;
                        Il_instruction_jump_operation.jump_operator.EndPosition = eposition;
                        Il_instruction_jump_operation.StartPosition = position;
                        Il_instruction_jump_operation.EndPosition = eposition;
                        Il_instruction_jump_operation.ValidatePosition();
                        Il_instruction_jump_operation.StartFromEndPoint();

                        stack.Push(Il_instruction_jump_operation, position);
                        break;
                    }
                /// <c> <Il_fb_arguments> ::= <EOL_Closure> </c>
                case RuleConstantsIL.RULE_IL_FB_ARGUMENTS:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_fb_arguments_Eol_Closure il_fb_arguments_Eol_Closure =
                            new Il_fb_arguments_Eol_Closure(Semantics.Verifier);
                        stack.Pop(out position); //remove "EOL_CLOSURE"
                        il_fb_arguments_Eol_Closure.StartPosition = position;
                        il_fb_arguments_Eol_Closure.EndPosition = eposition;
                        il_fb_arguments_Eol_Closure.ValidatePosition();
                        il_fb_arguments_Eol_Closure.StartFromEndPoint();

                        stack.Push(il_fb_arguments_Eol_Closure, position);
                        break;
                    }
                /// <c> <Il_fb_arguments> ::= <EOL_Closure> <il_param_list> </c>
                case RuleConstantsIL.RULE_IL_FB_ARGUMENTS2:
                    {
                        stack.Remove(1);
                        // Do nothing more
                        break;
                    }
                /// <c> <Il_fb_arguments> ::= <il_operand_list> </c>
                case RuleConstantsIL.RULE_IL_FB_ARGUMENTS3:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        IL_ParamElements iL_ParamElements = new IL_ParamElements(Semantics.Verifier);
                        Il_operands il_operands = (Il_operands)stack.Pop(out position);
                        eposition = position;
                        foreach (Il_operand op in il_operands)
                        {
                            IL_ParamElement_ilOperand iL_ParamElement_ilOperand =
                                new IL_ParamElement_ilOperand(Semantics.Verifier);
                            iL_ParamElement_ilOperand.il_operand = op;
                            iL_ParamElement_ilOperand.StartPosition = op.StartPosition;
                            iL_ParamElement_ilOperand.EndPosition = op.EndPosition;
                            iL_ParamElements.Add(iL_ParamElement_ilOperand);
                        }
                        iL_ParamElements.StartPosition = position;
                        iL_ParamElements.StartPosition = position;
                        iL_ParamElements.EndPosition = eposition;
                        iL_ParamElements.ValidatePosition();
                        iL_ParamElements.StartFromEndPoint();

                        stack.Push(iL_ParamElements, position);

                        break;
                    }
                /// <c> <il_fb_call> ::= &#39;il_call_operator&#39; identifier </c>
                case RuleConstantsIL.RULE_IL_FB_CALL_IL_CALL_OPERATOR_IDENTIFIER:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_fb_call il_fb_call = new Il_fb_call(Semantics.Verifier);
                        il_fb_call.fb_name = stack.PopString(out eposition);
                        il_fb_call.il_call_operator =
                            new Il_call_operator(stack.PopString(out position), Semantics.Verifier);
                        il_fb_call.il_call_operator.StartPosition = position;
                        il_fb_call.il_call_operator.EndPosition = eposition;
                        il_fb_call.StartPosition = position;
                        il_fb_call.EndPosition = eposition;
                        il_fb_call.ValidatePosition();
                        il_fb_call.StartFromEndPoint();

                        stack.Push(il_fb_call, position);
                        break;
                    }
                /// <c> <il_fb_call> ::= &#39;il_call_operator&#39; identifier &#39;(&#39; &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_FB_CALL_IL_CALL_OPERATOR_IDENTIFIER_LPARAN_RPARAN:
                    {
                        stack.Pop(); // remove ")"
                        stack.Pop(); // remove "("
                        goto case RuleConstantsIL.RULE_IL_FB_CALL_IL_CALL_OPERATOR_IDENTIFIER;
                    }
                /// <c> <il_fb_call> ::= &#39;il_call_operator&#39; identifier &#39;(&#39; <Il_fb_arguments> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_FB_CALL_IL_CALL_OPERATOR_IDENTIFIER_LPARAN_RPARAN2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_fb_call il_fb_call = new Il_fb_call(Semantics.Verifier);
                        stack.PopString(out eposition); // remove ")"
                        il_fb_call.il_ParamElements = (IL_ParamElements)stack.Pop(); // remove ")"
                        stack.PopString(); // remove "("
                        il_fb_call.fb_name = stack.PopString(out position);
                        il_fb_call.il_call_operator =
                            new Il_call_operator(stack.PopString(out position), Semantics.Verifier);
                        il_fb_call.StartPosition = position;
                        il_fb_call.EndPosition = eposition;
                        il_fb_call.ValidatePosition();
                        il_fb_call.StartFromEndPoint();

                        stack.Push(il_fb_call, position);
                        break;
                    }

                /// <c> <il_formal_funct_call> ::= identifier &#39;(&#39; &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_FORMAL_FUNCT_CALL_IDENTIFIER_LPARAN_RPARAN:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instruction_function il_formal_funct_call =
                            new Il_Instruction_function(Semantics.Verifier);
                        stack.PopString(out eposition); // remove ")"
                        stack.PopString(); // remove "("
                        il_formal_funct_call.function_name = stack.PopString(out position);
                        il_formal_funct_call.StartPosition = position;
                        il_formal_funct_call.EndPosition = eposition;
                        il_formal_funct_call.ValidatePosition();
                        il_formal_funct_call.StartFromEndPoint();

                        stack.Push(il_formal_funct_call, position);
                        break;
                    }
                /// <c> <il_formal_funct_call> ::= identifier &#39;(&#39; <il_param_list> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_FORMAL_FUNCT_CALL_IDENTIFIER_LPARAN_RPARAN2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instruction_function il_formal_funct_call =
                            new Il_Instruction_function(Semantics.Verifier);
                        stack.PopString(out eposition); // remove ")"
                        il_formal_funct_call.il_ParamElements = (IL_ParamElements)stack.Pop();
                        stack.PopString(); // remove "("
                        il_formal_funct_call.function_name = stack.PopString(out position);
                        il_formal_funct_call.StartPosition = position;
                        il_formal_funct_call.EndPosition = eposition;
                        il_formal_funct_call.ValidatePosition();
                        il_formal_funct_call.StartFromEndPoint();

                        stack.Push(il_formal_funct_call, position);
                        break;
                    }
                /// <c> <il_formal_funct_call> ::= identifier &#39;(&#39; <EOL_Closure> <il_param_list> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_FORMAL_FUNCT_CALL_IDENTIFIER_LPARAN_RPARAN3:
                    {
                        stack.Remove(2); // remove "<EOL_Closure>"
                        goto case RuleConstantsIL.RULE_IL_FORMAL_FUNCT_CALL_IDENTIFIER_LPARAN_RPARAN2;
                    }
                /// <c> <il_operand> ::= <constant> </c>
                case RuleConstantsIL.RULE_IL_OPERAND:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_operand_Constant il_operand_Constant = new Il_operand_Constant(Semantics.Verifier);
                        il_operand_Constant.constantValue = (Constant)stack.Pop();
                        position = il_operand_Constant.constantValue.StartPosition;
                        eposition = il_operand_Constant.constantValue.EndPosition;
                        il_operand_Constant.StartPosition = position;
                        il_operand_Constant.EndPosition = eposition;
                        il_operand_Constant.ValidatePosition();
                        il_operand_Constant.StartFromEndPoint();

                        stack.Push(il_operand_Constant, position);
                        break;
                    }
                /// <c> <il_operand> ::= <variable> </c>
                case RuleConstantsIL.RULE_IL_OPERAND2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_operand_Variable il_operand_Variable = new Il_operand_Variable(Semantics.Verifier);
                        il_operand_Variable.variableRefrenceValue = (VariableRefrence)stack.Pop();
                        position = il_operand_Variable.variableRefrenceValue.StartPosition;
                        eposition = il_operand_Variable.variableRefrenceValue.EndPosition;
                        il_operand_Variable.StartPosition = position;
                        il_operand_Variable.EndPosition = eposition;
                        il_operand_Variable.ValidatePosition();
                        il_operand_Variable.StartFromEndPoint();

                        stack.Push(il_operand_Variable, position);
                        break;
                    }
                /// <c> <il_operand> ::= <enumerated_value> </c>
                case RuleConstantsIL.RULE_IL_OPERAND3:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_operand_Enumerated_Value il_operand_Enumerated_Value =
                            new Il_operand_Enumerated_Value(Semantics.Verifier);
                        il_operand_Enumerated_Value.enumeratedValue = (Enumerated_Value)stack.Pop();
                        position = il_operand_Enumerated_Value.enumeratedValue.StartPosition;
                        eposition = il_operand_Enumerated_Value.enumeratedValue.EndPosition;
                        il_operand_Enumerated_Value.StartPosition = position;
                        il_operand_Enumerated_Value.EndPosition = eposition;
                        il_operand_Enumerated_Value.ValidatePosition();
                        il_operand_Enumerated_Value.StartFromEndPoint();

                        stack.Push(il_operand_Enumerated_Value, position);
                        break;
                    }
                /// <c> <il_operand_list> ::= <il_operand> </c>
                case RuleConstantsIL.RULE_IL_OPERAND_LIST:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_operands il_operands = new Il_operands(Semantics.Verifier);
                        Il_operand il_operand = (Il_operand)stack.Pop();
                        position = il_operand.StartPosition;
                        eposition = il_operand.EndPosition;
                        il_operands.Add(il_operand);
                        il_operands.StartPosition = position;
                        il_operands.EndPosition = eposition;
                        il_operands.ValidatePosition();
                        il_operands.StartFromEndPoint();

                        stack.Push(il_operands, position);
                        break;
                    }
                /// <c> <il_operand_list> ::= <il_operand> &#39;,&#39; <il_operand_list> </c>
                case RuleConstantsIL.RULE_IL_OPERAND_LIST_COMMA:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_operands il_operands = (Il_operands)stack.Pop();
                        eposition = il_operands.EndPosition;
                        Il_operands newil_operands = new Il_operands(Semantics.Verifier);
                        stack.PopString(); // remove ","
                        Il_operand il_operand = (Il_operand)stack.Pop();
                        position = il_operands.StartPosition;
                        newil_operands.Add(il_operand);
                        newil_operands.Add(il_operands);
                        newil_operands.StartPosition = position;
                        newil_operands.EndPosition = eposition;
                        newil_operands.ValidatePosition();
                        newil_operands.StartFromEndPoint();

                        stack.Push(newil_operands, position);
                        break;
                    }
                /// <c> <simple_instr_list> ::= <il_simple_instruction> </c>
                case RuleConstantsIL.RULE_SIMPLE_INSTR_LIST:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instructions Il_instructions = new Il_Instructions(Semantics.Verifier);
                        Il_Instruction il_Instruction = (Il_Instruction)stack.Pop();
                        position = il_Instruction.StartPosition;
                        eposition = il_Instruction.EndPosition;
                        Il_instructions.Add(il_Instruction);
                        Il_instructions.StartPosition = il_Instruction.StartPosition;
                        Il_instructions.EndPosition = il_Instruction.EndPosition;
                        Il_instructions.ValidatePosition();
                        Il_instructions.StartFromEndPoint();

                        stack.Push(Il_instructions, position);
                        break;
                    }
                /// <c> <simple_instr_list> ::= <il_simple_instruction> <simple_instr_list> </c>
                case RuleConstantsIL.RULE_SIMPLE_INSTR_LIST2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_Instructions il_simple_instructionList = (Il_Instructions)stack.Pop();
                        eposition = il_simple_instructionList.EndPosition;
                        Il_Instruction il_simple_instruction = (Il_Instruction)stack.Pop();
                        position = il_simple_instructionList.StartPosition;
                        Il_Instructions newIl_simple_instructionList = new Il_Instructions(Semantics.Verifier);
                        newIl_simple_instructionList.Add(il_simple_instruction);
                        newIl_simple_instructionList.Add(il_simple_instructionList);
                        newIl_simple_instructionList.StartPosition = position;
                        newIl_simple_instructionList.EndPosition = eposition;
                        newIl_simple_instructionList.ValidatePosition();
                        newIl_simple_instructionList.StartFromEndPoint();

                        stack.Push(newIl_simple_instructionList, position);
                        break;
                    }
                /// <c> <il_simple_instruction> ::= <il_simple_operation> <EOL_Closure> </c>
                case RuleConstantsIL.RULE_IL_SIMPLE_INSTRUCTION:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.Pop(out eposition); // remove "Eol_closure"
                        Il_Instruction il_simple_operation_simpleOp =
                            (Il_Instruction)stack.Pop(out position);
                        il_simple_operation_simpleOp.StartPosition = position;
                        il_simple_operation_simpleOp.EndPosition = eposition;
                        il_simple_operation_simpleOp.ValidatePosition();
                        il_simple_operation_simpleOp.StartFromEndPoint();

                        stack.Push(il_simple_operation_simpleOp, position);
                        break;
                    }
                /// <c> <il_simple_instruction> ::= <il_expression> &#39;<EOL_CLOSURE>&#39; </c>
                case RuleConstantsIL.RULE_IL_SIMPLE_INSTRUCTION2:
                    {
                        stack.Pop(); //remove "<EOL_CLOSURE>"						
                        //Do nothing more
                        break;
                    }

                /// <c> <il_simple_instruction> ::= <il_formal_funct_call> &#39;EOL_CLOSURE&#39; </c>
                case RuleConstantsIL.RULE_IL_SIMPLE_INSTRUCTION3:
                    {
                        stack.Pop(); //remove "<EOL_CLOSURE>"						
                        //Do nothing more
                        break;
                    }
                /// <c> <il_param_elements> ::= <il_param_element> </c>
                case RuleConstantsIL.RULE_IL_PARAM_ELEMENTS:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        IL_ParamElements il_ParamElements = new IL_ParamElements(Semantics.Verifier);
                        IL_ParamElement il_paramElement = (IL_ParamElement)stack.Pop();
                        position = il_paramElement.StartPosition;
                        eposition = il_paramElement.EndPosition;
                        il_ParamElements.Add(il_paramElement);
                        il_ParamElements.StartPosition = position;
                        il_ParamElements.EndPosition = eposition;
                        il_ParamElements.ValidatePosition();
                        il_ParamElements.StartFromEndPoint();

                        stack.Push(il_ParamElements, position);
                        break;
                    }
                /// <c> <il_param_elements> ::= <il_param_element> &#39;,&#39; <EOL_Closure> <il_param_elements> </c>
                case RuleConstantsIL.RULE_IL_PARAM_ELEMENTS_COMMA:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        IL_ParamElements il_ParamElements = (IL_ParamElements)stack.Pop();
                        eposition = il_ParamElements.EndPosition;
                        stack.Pop(); // Remove "<EOL_Closure>"
                        stack.Pop(); // Remove ","
                        IL_ParamElement il_ParamElement = (IL_ParamElement)stack.Pop(out position);
                        position = il_ParamElement.StartPosition;
                        IL_ParamElements newIL_ParamElements = new IL_ParamElements(Semantics.Verifier);
                        newIL_ParamElements.Add(il_ParamElement);
                        newIL_ParamElements.Add(il_ParamElements);
                        newIL_ParamElements.StartPosition = position;
                        newIL_ParamElements.EndPosition = eposition;
                        newIL_ParamElements.ValidatePosition();
                        newIL_ParamElements.StartFromEndPoint();

                        stack.Push(newIL_ParamElements, position);
                        break;
                    }
                /// <c> <il_param_element> ::= <il_param_assignment> </c>
                case RuleConstantsIL.RULE_IL_PARAM_ELEMENT:
                    {
                        // Do nothing
                        break;
                    }
                /// <c> <il_param_element> ::= <il_param_out_assignment> </c>
                case RuleConstantsIL.RULE_IL_PARAM_ELEMENT2:
                    {
                        // Do nothing
                        break;
                    }
                /// <c> <il_param_assignment> ::= identifier &#39;:=&#39; <il_operand> </c>
                case RuleConstantsIL.RULE_IL_PARAM_ASSIGNMENT_IDENTIFIER_COLONEQ:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        IL_ParamElement_ilOperand il_param_assignment =
                            new IL_ParamElement_ilOperand(Semantics.Verifier);
                        il_param_assignment.il_operand = (Il_operand)stack.Pop(out eposition);
                        stack.Pop(); // Remove ":=" 
                        il_param_assignment.paramType = IL_ParamType.in_param;
                        il_param_assignment.ParameterName = stack.PopString(out position);
                        il_param_assignment.StartPosition = position;
                        il_param_assignment.EndPosition = eposition;
                        il_param_assignment.ValidatePosition();
                        il_param_assignment.StartFromEndPoint();

                        stack.Push(il_param_assignment, position);
                        break;
                    }
                /// <c> <il_param_assignment> ::= identifier &#39;:=&#39; &#39;(&#39; <EOL_Closure> <simple_instr_list> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_IL_PARAM_ASSIGNMENT_IDENTIFIER_COLONEQ_LPARAN_RPARAN:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        IL_ParamElement il_ParamElement =
                            new IL_ParamElement_SimpleInstructionList(Semantics.Verifier);
                        stack.PopString(out eposition); //remove ")"
                        IL_ParamElement_SimpleInstructionList il_param_assignment =
                            new IL_ParamElement_SimpleInstructionList(Semantics.Verifier);
                        ((IL_ParamElement_SimpleInstructionList)il_ParamElement).SimpleInstructionList
                            = (Il_Instructions)stack.Pop();
                        stack.Pop(); //remove "Eol_closure"
                        stack.PopString(out eposition); //remove "("
                        stack.Pop(); // Remove ":="
                        ((IL_ParamElement_SimpleInstructionList)il_ParamElement).ParameterName =
                            stack.PopString(out position); //<il_assign_operator>
                        il_ParamElement.StartPosition = position;
                        il_ParamElement.EndPosition = eposition;
                        il_ParamElement.ValidatePosition();
                        il_ParamElement.StartFromEndPoint();

                        stack.Push(il_ParamElement, position);
                        break;
                    }
                /// <c> <il_param_out_assignment> ::= <il_assign_out_operator> <variable> </c>
                case RuleConstantsIL.RULE_IL_PARAM_OUT_ASSIGNMENT:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Il_operand_Variable il_operand_Variable = new Il_operand_Variable(Semantics.Verifier);
                        il_operand_Variable.variableRefrenceValue = (VariableRefrence)stack.Pop();
                        eposition = il_operand_Variable.variableRefrenceValue.EndPosition;
                        Il_assign_out_operator il_assign_out_operator =
                            (Il_assign_out_operator)stack.Pop();
                        position = il_operand_Variable.variableRefrenceValue.StartPosition;
                        IL_ParamElement il_ParamElement;
                        if (il_assign_out_operator.not)
                            il_ParamElement = new IL_ParamElement_ilOperandBoolean(true, Semantics.Verifier);
                        else
                            il_ParamElement = new IL_ParamElement_ilOperand(Semantics.Verifier);
                        ((IL_ParamElement_ilOperand)il_ParamElement).paramType = IL_ParamType.out_param;
                        ((IL_ParamElement_ilOperand)il_ParamElement).ParameterName =
                            il_assign_out_operator.VariableName;
                        ((IL_ParamElement_ilOperand)il_ParamElement).il_operand = il_operand_Variable;
                        il_ParamElement.StartPosition = position;
                        il_ParamElement.EndPosition = eposition;
                        il_ParamElement.ValidatePosition();
                        il_ParamElement.StartFromEndPoint();

                        stack.Push(il_ParamElement, position);
                        break;
                    }
                /// <c> <il_assign_out_operator> ::= identifier &#39;=>&#39; </c>
                case RuleConstantsIL.RULE_IL_ASSIGN_OUT_OPERATOR_IDENTIFIER_EQGT:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.PopString(out eposition); //remove "=>"
                        Il_assign_out_operator il_assign_out_operator =
                            new Il_assign_out_operator(Semantics.Verifier);
                        il_assign_out_operator.not = false;
                        il_assign_out_operator.VariableName = stack.PopString(out position);
                        il_assign_out_operator.StartPosition = position;
                        il_assign_out_operator.EndPosition = eposition;
                        il_assign_out_operator.ValidatePosition();
                        il_assign_out_operator.StartFromEndPoint();

                        stack.Push(il_assign_out_operator, position);
                        break;
                    }
                /// <c> <il_assign_out_operator> ::= notoperator identifier &#39;=>&#39; </c>
                case RuleConstantsIL.RULE_IL_ASSIGN_OUT_OPERATOR_NOTOPERATOR_IDENTIFIER_EQGT:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        stack.PopString(out eposition); //remove "=>"
                        Il_assign_out_operator il_assign_out_operator =
                            new Il_assign_out_operator(Semantics.Verifier);
                        il_assign_out_operator.not = true;
                        il_assign_out_operator.VariableName = stack.PopString(out position);
                        il_assign_out_operator.StartPosition = position;
                        il_assign_out_operator.EndPosition = eposition;
                        il_assign_out_operator.ValidatePosition();
                        il_assign_out_operator.StartFromEndPoint();

                        stack.Push(il_assign_out_operator, position);
                        break;
                    }

            }
                #endregion IL_Instructions
        }
    }
}
