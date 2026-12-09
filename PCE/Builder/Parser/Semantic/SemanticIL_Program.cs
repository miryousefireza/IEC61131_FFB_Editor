using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticIL_Program
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            switch ((RuleConstantsIL)production.Id)
            {
                #region program
                /// <c> <Program> ::= <data_type_declaration> <ProgramDecl> </c>
                case RuleConstantsIL.RULE_PROGRAM:
                    {
                        Module module = new Module(Semantics.Verifier);
                        Position position = new Position();
                        Position eposition = new Position();
                        module.POU = (BasePOU)stack.Pop(out position);
                        module.StartPosition = position;
                        module.EndPosition = eposition;
                        module.ValidatePosition();
                        module.StartFromEndPoint();

                        module.POU.type_init_decls = (Type_init_decls)stack.Pop();

                        stack.Push(module, position);
                        break;
                    }
                /// <c> <Program> ::= <ProgramDecl> </c>
                case RuleConstantsIL.RULE_PROGRAM2:
                    {
                        Module module = new Module(Semantics.Verifier);
                        Position position = new Position();
                        Position eposition = new Position();
                        module.POU = (BasePOU)stack.Pop(out position);
                        module.StartPosition = position;
                        module.EndPosition = eposition;
                        module.ValidatePosition();
                        module.StartFromEndPoint();

                        stack.Push(module, position);
                        // Do Nothing
                        break;
                    }
                ///// <c> <Program> ::= <ProgramDecl> </c>
                //case RuleConstantsIL.RULE_PROGRAM2:
                //    {
                //        Module module = new Module(Semantics.Verifier);
                //        Position position = new Position();
                //        Position eposition = new Position();
                //        module.POU = (BasePOU)stack.Pop(out position);
                //        module.StartPosition = position;
                //        module.EndPosition = eposition;
                //        module.ValidatePosition();
                //        module.StartFromEndPoint();

                //        stack.Push(module, position);
                //        // Do Nothing
                //        break;
                //    }
                /// <c> <program_declaration> ::= PROGRAM <program_type_name> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; </c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Program program = new Program(Semantics.Verifier);
                        //								stack.Pop(out eposition);  // remove "Eol_closure"
                        stack.PopString(); // remove "END_PROGRAM"
                        program.body = (Pou_body)stack.Pop(out position);
                        stack.Pop(out eposition); // remove "Eol_closure"
                        //	stack.PopString(out eposition);  // remove "Eol_closure"
                        program.Name = stack.PopString();
                        stack.PopString(out position); // remove "PROGRAM"
                        program.StartPosition = position;
                        program.EndPosition = eposition;
                        program.ValidatePosition();
                        program.StartFromEndPoint();

                        stack.Push(program, position);
                        break;
                    }
                /// <c> <program_declaration>           ::= PROGRAM <program_type_name> <EOL_Closure> <Program_var_declarations> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; </c>
                /// /// <c> &lt;program_declaration&gt; ::= PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;Program_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM </c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Program program = new Program(Semantics.Verifier);
                        stack.PopString(); // remove "END_PROGRAM"
                        program.body = (Pou_body)stack.Pop(out position);
                        stack.Pop(out eposition); // remove "Eol_closure"
                        program.varDeclarationsList = (VarDeclarationsList)stack.Pop();
                        stack.Pop(out eposition); // remove "Eol_closure"
                        program.Name = stack.PopString();
                        stack.PopString(out position); // remove "PROGRAM"
                        program.StartPosition = position;
                        program.EndPosition = eposition;
                        program.ValidatePosition();
                        program.StartFromEndPoint();

                        stack.Push(program, position);
                        break;
                    }
                /// <c> <program_declaration> ::= PROGRAM <program_type_name> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM3:
                    {
                        Position position = new Position();
                        stack.Pop(out position); // remove "Eol_closure"

                        goto case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM;
                    }
                /// <c> <program_declaration> ::= PROGRAM <program_type_name> <EOL_Closure> <Program_var_declarations> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM4:
                    {
                        Position position = new Position();
                        stack.Pop(out position); // remove "Eol_closure"
                        goto case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2;
                    }
                /// <c> <program_declaration> ::= <EOL_Closure> PROGRAM <program_type_name> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; </c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM5:
                    {
                        Position position = new Position();
                        stack.Remove(5); // remove "Eol_closure"
                        goto case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM;
                    }
                /// <c> <program_declaration> ::= <EOL_Closure> PROGRAM <program_type_name> <EOL_Closure> <Program_var_declarations> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39;</c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM6:
                    {
                        Position position = new Position();
                        stack.Remove(7); // remove "Eol_closure"
                        goto case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2;
                    }
                /// <c> <program_declaration> ::= <EOL_Closure> PROGRAM <program_type_name> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM7:
                    {
                        Position position = new Position();
                        stack.Remove(6); // remove "Eol_closure"
                        stack.Pop(out position); // remove "Eol_closure"
                        goto case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM;
                    }
                /// <c> <program_declaration> ::= <EOL_Closure> PROGRAM <program_type_name> <EOL_Closure> <Program_var_declarations> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM8:
                    {
                        Position position = new Position();
                        stack.Remove(8); // remove "Eol_closure"
                        stack.Pop(out position); // remove "Eol_closure"
                        goto case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2;
                    }
                ///// <c> <program_declaration> ::= <EOL_Closure> PROGRAM <program_type_name> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; </c>
                //case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM1:
                //    {
                //        Position position = new Position();
                //        Position eposition = new Position();
                //        Program program = new Program(Semantics.Verifier);
                //        stack.PopString();  // remove "END_PROGRAM"
                //        program.ParentBody = (Pou_body)stack.Pop(out position);
                //        stack.Pop(out eposition);  // remove "Eol_closure"
                //        program.Name = stack.PopString();
                //        stack.PopString(out position);  // remove "PROGRAM"
                //        stack.Pop(out eposition);  // remove "Eol_closure"
                //        program.StartPosition = position;
                //        program.EndPosition = eposition;
                //        program.ValidatePosition();
                //        program.StartFromEndPoint();

                //        stack.Push(program, position);
                //        break;
                //    }
                ///// <c> <program_declaration> ::= <EOL_Closure> PROGRAM <program_type_name> <EOL_Closure> <Program_var_declarations> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; </c>
                //case RuleConstantsIL.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM8:
                //    {
                //        Position position = new Position();
                //        Position eposition = new Position();
                //        Program program = new Program(Semantics.Verifier);
                //        stack.PopString();  // remove "END_PROGRAM"
                //        program.ParentBody = (Pou_body)stack.Pop(out position);
                //        stack.Pop(out eposition);  // remove "Eol_closure"
                //        program.varDeclarationsList = (VarDeclarationsList)stack.Pop();
                //        stack.Pop(out eposition);  // remove "Eol_closure"
                //        program.Name = stack.PopString();
                //        stack.PopString(out position);  // remove "PROGRAM"
                //        stack.Pop(out eposition);  // remove "Eol_closure"
                //        program.StartPosition = position;
                //        program.EndPosition = eposition;
                //        program.ValidatePosition();
                //        program.StartFromEndPoint();

                //        stack.Push(program, position);
                //        break;
                //    }
                /// <c> <function_block_body> ::= <instruction_list> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_BODY:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Pou_body function_block_body = new Pou_body(Semantics.Verifier);
                        function_block_body.functionBodyType = FunctionBodyType.instruction_list;
                        function_block_body.Il_Instructions = (Il_Instructions)stack.Pop();
                        position = function_block_body.Il_Instructions.StartPosition;
                        eposition = function_block_body.Il_Instructions.EndPosition;
                        function_block_body.StartPosition = position;
                        function_block_body.EndPosition = eposition;
                        function_block_body.ValidatePosition();
                        function_block_body.StartFromEndPoint();

                        stack.Push(function_block_body, position);
                        break;
                    }

                /// <c> <function_block_var_declarations> ::= <io_var_declarations> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        Var_declarations var_declarations = (Var_declarations)stack.Pop(out position);
                        position = var_declarations.StartPosition;
                        eposition = var_declarations.StartPosition;
                        varDeclarationsList.Add(var_declarations);
                        varDeclarationsList.StartPosition = position;
                        varDeclarationsList.EndPosition = eposition;
                        varDeclarationsList.ValidatePosition();
                        varDeclarationsList.StartFromEndPoint();

                        stack.Push(varDeclarationsList, position);
                        break;
                    }
                /// <c> <function_block_var_declarations> ::= <other_var_declarations> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        Var_declarations var_declarations = (Var_declarations)stack.Pop();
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
                /// <c> <function_block_var_declarations> ::= <io_var_declarations> <function_block_var_declarations> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS3:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        VarDeclarationsList varDeclarationsList = (VarDeclarationsList)stack.Pop();
                        eposition = varDeclarationsList.EndPosition;
                        VarDeclarationsList newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        newVarDeclarationsList.Add((Var_declarations)stack.Pop());
                        eposition = varDeclarationsList.StartPosition;
                        newVarDeclarationsList.Add(varDeclarationsList);
                        newVarDeclarationsList.StartPosition = position;
                        newVarDeclarationsList.EndPosition = eposition;
                        newVarDeclarationsList.ValidatePosition();
                        newVarDeclarationsList.StartFromEndPoint();

                        stack.Push(newVarDeclarationsList, position);
                        break;
                    }
                /// <c> <function_block_var_declarations> ::= <other_var_declarations> <function_block_var_declarations> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS4:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        VarDeclarationsList varDeclarationsList = (VarDeclarationsList)stack.Pop();
                        eposition = varDeclarationsList.EndPosition;
                        VarDeclarationsList newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        Var_declarations var_declarations = (Var_declarations)stack.Pop();
                        position = var_declarations.StartPosition;
                        newVarDeclarationsList.Add(var_declarations);
                        newVarDeclarationsList.Add(varDeclarationsList);
                        newVarDeclarationsList.StartPosition = position;
                        newVarDeclarationsList.EndPosition = eposition;
                        newVarDeclarationsList.ValidatePosition();
                        newVarDeclarationsList.StartFromEndPoint();

                        stack.Push(newVarDeclarationsList, position);
                        break;
                    }
                /// <c> &lt;function_block_declaration&gt; ::= FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        FunctionBlock functionBlock = new FunctionBlock(Semantics.Verifier);
                        stack.PopString(out eposition); // remove "END_FUNCTION_BLOCK"
                        functionBlock.body = (Pou_body)stack.Pop(out position);
                        stack.Pop(out eposition); // remove "Eol_closure"
                        functionBlock.varDeclarationsList = (VarDeclarationsList)stack.Pop();
                        stack.Pop(out eposition); // remove "Eol_closure"
                        functionBlock.Name = stack.PopString(); //<derived_function_block_name>
                        stack.PopString(out position); // remove "FUNCTION_BLOCK"
                        functionBlock.StartPosition = position;
                        functionBlock.EndPosition = eposition;
                        functionBlock.ValidatePosition();
                        functionBlock.StartFromEndPoint();

                        stack.Push(functionBlock, position);
                        break;
                    }
                /// <c> &lt;function_block_declaration&gt; ::= FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        FunctionBlock functionBlock = new FunctionBlock(Semantics.Verifier);
                        stack.PopString(out eposition); // remove "END_PROGRAM"
                        functionBlock.body = (Pou_body)stack.Pop(out position);
                        stack.Pop(out eposition); // remove "Eol_closure"
                        functionBlock.Name = stack.PopString(); //<derived_function_block_name>
                        stack.PopString(out position); // remove "PROGRAM"
                        functionBlock.StartPosition = position;
                        functionBlock.EndPosition = eposition;
                        functionBlock.ValidatePosition();
                        functionBlock.StartFromEndPoint();

                        stack.Push(functionBlock, position);
                        break;
                    }
                /// <c> <function_block_declaration> ::= &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_var_declarations> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; <EOL_Closure> </c>                        
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK3:
                    {
                        stack.Remove(0); // remove <EOL_Closure>
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK;
                    }
                /// <c> <function_block_declaration> ::= &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK4:
                    {
                        stack.Remove(0); // remove <EOL_Closure>
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2;
                    }
                /// /// <c> <function_block_declaration> ::= <EOL_Closure> &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_var_declarations> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK5:
                    {
                        stack.Remove(7);
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK;
                    }
                /// <c> <function_block_declaration> ::= <EOL_Closure> &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK6:
                    {
                        stack.Remove(5);
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2;
                    }
                /// <c> <function_block_declaration> ::= <EOL_Closure> &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_var_declarations> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK7:
                    {
                        stack.Remove(7);
                        stack.Remove(0);
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK;
                    }
                /// <c> <function_block_declaration> ::= <EOL_Closure> &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK8:
                    {
                        stack.Remove(5);
                        stack.Remove(0);
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2;
                    }
                ///// <c> <function_block_declaration> ::= <EOL_Closure> &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_var_declarations> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
                //                    case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK7:
                //                        {
                //                            Position position = new Position();
                //                            Position eposition = new Position();
                //                            FunctionBlock functionBlock = new FunctionBlock(Semantics.Verifier);
                //                            stack.PopString(out eposition);  // remove "END_FUNCTION_BLOCK"
                //                            functionBlock.ParentBody = (Pou_body)stack.Pop(out position);
                //                            stack.Pop(out eposition);  // remove "Eol_closure"
                //                            functionBlock.varDeclarationsList = (VarDeclarationsList)stack.Pop();
                //                            stack.Pop(out eposition);  // remove "Eol_closure"
                //                            functionBlock.Name = stack.PopString();//<derived_function_block_name>
                //                            stack.PopString(out position);  // remove "END_FUNCTION_BLOCK"
                //                            stack.Pop(out eposition);  // remove "Eol_closure"
                //                            functionBlock.StartPosition = position;
                //                            functionBlock.EndPosition = eposition;
                //                            functionBlock.ValidatePosition();
                //                            functionBlock.StartFromEndPoint();

                //                            stack.Push(functionBlock, position);
                //                            break;
                //                        }
                ///// <c> <function_block_declaration> ::= <EOL_Closure> &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <EOL_Closure> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
                //                    case RuleConstantsIL.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK8:
                //                        {
                //                            Position position = new Position();
                //                            Position eposition = new Position();
                //                            FunctionBlock functionBlock = new FunctionBlock(Semantics.Verifier);
                //                            stack.PopString(out eposition);  // remove "END_FUNCTION_BLOCK"
                //                            functionBlock.ParentBody = (Pou_body)stack.Pop(out position);
                //                            stack.Pop(out eposition);  // remove "Eol_closure"
                //                            functionBlock.Name = stack.PopString();//<derived_function_block_name>
                //                            stack.PopString(out position);  // remove "END_FUNCTION_BLOCK"
                //                            stack.Pop(out eposition);  // remove "Eol_closure"
                //                            functionBlock.StartPosition = position;
                //                            functionBlock.EndPosition = eposition;
                //                            functionBlock.ValidatePosition();
                //                            functionBlock.StartFromEndPoint();
                //                            break;
                //                        }

                /// <c> <func_decls> ::= <io_var_declarations> </c>
                case RuleConstantsIL.RULE_FUNC_DECLS:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        Var_declarations var_declarations = (Var_declarations)stack.Pop();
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
                case RuleConstantsIL.RULE_FUNC_DECLS2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        Var_declarations var_declarations = (Var_declarations)stack.Pop();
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
                case RuleConstantsIL.RULE_FUNC_DECLS3:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        VarDeclarationsList varDeclarationsList =
                            (VarDeclarationsList)stack.Pop(out eposition);
                        VarDeclarationsList newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        Var_declarations var_declarations = (Var_declarations)stack.Pop();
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
                case RuleConstantsIL.RULE_FUNC_DECLS4:
                    {
                        goto case RuleConstantsIL.RULE_FUNC_DECLS3;
                    }
                /// <c> <ProgramDecl> ::= &#39;Body@&#39; <function_block_body> </c>
                case RuleConstantsIL.RULE_PROGRAMDECL_BODYAT:
                    {
                        stack.Remove(1);
                        break;
                    }
                /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Function function = new Function(Semantics.Verifier);
                        stack.Pop(); // remove "Eol_Closure"
                        stack.PopString(out eposition); // remove "END_FUNCTION"
                        function.body = (Pou_body)stack.Pop(out position);
                        stack.Pop(); // remove "Eol_Closure"
                        function.Name = stack.PopString();
                        stack.PopString(out position); // remove "FUNCTION"
                        function.StartPosition = position;
                        function.EndPosition = eposition;
                        function.ValidatePosition();
                        function.StartFromEndPoint();

                        stack.Push(function, position);
                        break;
                    }
                /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <func_decls> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2:
                    {
                        Position position = new Position();
                        Position eposition = new Position();
                        Function function = new Function(Semantics.Verifier);
                        stack.Pop(); // remove "Eol_Closure"
                        stack.PopString(out eposition); // remove "END_FUNCTION"
                        function.body = (Pou_body)stack.Pop(out position);
                        stack.Pop(); // remove "Eol_Closure"
                        function.varDeclarationsList = (VarDeclarationsList)stack.Pop();
                        stack.Pop(); // remove "Eol_Closure"
                        function.Name = stack.PopString();
                        stack.PopString(out position); // remove "FUNCTION"
                        function.StartPosition = position;
                        function.EndPosition = eposition;
                        function.ValidatePosition();
                        function.StartFromEndPoint();

                        stack.Push(function, position);
                        break;
                    }
                /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION3:
                    {
                        stack.Pop(); // remove "Eol_Closure"
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION;
                    }

                /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <func_decls> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION4:
                    {
                        stack.Pop(); // remove "Eol_Closure"
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2;
                    }
                /// <c> <function_declaration> ::= <EOL_Closure> FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION5:
                    {
                        stack.Remove(8); // remove "Eol_Closure"
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION;
                    }

                /// <c> <function_declaration> ::= <EOL_Closure> FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <func_decls> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION6:
                    {
                        stack.Remove(10); // remove "Eol_Closure"
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2;
                    }
                /// <c> <function_declaration> ::= <EOL_Closure> FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION7:
                    {
                        stack.Remove(8); // remove "Eol_Closure"
                        stack.Remove(0); // remove "Eol_Closure"
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION;
                    }

                /// <c> <function_declaration> ::= <EOL_Closure> FUNCTION identifier &#39;:&#39; <non_generic_type_name> <EOL_Closure> <func_decls> <EOL_Closure> <function_body> &#39;END_FUNCTION&#39; <EOL_Closure> </c>
                case RuleConstantsIL.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION8:
                    {
                        stack.Remove(10); // remove "Eol_Closure"
                        stack.Remove(0); // remove "Eol_Closure"
                        goto case
                            RuleConstantsIL.
                                RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2;
                    }
            }
                #endregion Program
        }
    }
}
