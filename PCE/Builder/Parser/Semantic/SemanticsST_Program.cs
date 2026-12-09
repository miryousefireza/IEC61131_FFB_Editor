using System;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticsST_Program
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            try
            {
                #region Program

                switch ((RuleConstantsST) production.Id)
                {
                        /// <c> <Program> ::= <Type_init_decls> <ProgramDecl> </c>
                    case RuleConstantsST.RULE_PROGRAM:
                        {
                            Position position;
                            Position eposition;
                            Module module = (Module) stack.Pop(out eposition);
                            module.POU.type_init_decls = (Type_init_decls) stack.Pop(out position);
                            module.StartPosition = position;
                            module.EndPosition = eposition;
                            module.ValidatePosition();
                            module.StartFromEndPoint();


                            stack.Push(module, position);
                            break;
                        }

                        /// <c> <Program> ::= <ProgramDecl> </c>
                    case RuleConstantsST.RULE_PROGRAM2:
                        {
                            // Do nothing
                            break;
                        }
                        /// <c> <ProgramDecl> ::= &#39;Expression@&#39; <expression> </c>
                    case RuleConstantsST.RULE_PROGRAMDECL_EXPRESSIONAT:
                        {
                            stack.Remove(1); ////Remove "Expression@"
                            break;
                        }
                        /// <c> <ProgramDecl> ::= <program_declaration> </c>
                    case RuleConstantsST.RULE_PROGRAMDECL:
                        {
                            Module module = new Module(Semantics.Verifier);
                            Position position ;
                            Position eposition = new Position();
                            module.POU = (BasePOU) stack.Pop(out position);
                            module.StartPosition = position;
                            module.EndPosition = eposition;
                            module.ValidatePosition();
                            module.StartFromEndPoint();

                            stack.Push(module, position);
                            break;
                        }
                        /// <c> <ProgramDecl> ::= <function_block_declaration> </c>
                    case RuleConstantsST.RULE_PROGRAMDECL2:
                        {
                            goto case RuleConstantsST.RULE_PROGRAMDECL;
                        }
                        /// <c> <ProgramDecl> ::= <function_declaration> </c>
                    case RuleConstantsST.RULE_PROGRAMDECL3:
                        {
                            goto case RuleConstantsST.RULE_PROGRAMDECL2;
                        }
                        /// <c> <ProgramDecl> ::= <data_type_declaration> </c>
                    case RuleConstantsST.RULE_PROGRAMDECL4:
                        {
                            break;
                        }
                        /// <c> <ProgramDecl> ::= &#39;VarInitialization@&#39; <var_initialization> </c>
                    case RuleConstantsST.RULE_PROGRAMDECL_VARINITIALIZATIONAT:
                        {
                            stack.Remove(1); //Remove "VarInitialization@"
                            break;
                        }
                        /// <c> <ProgramDecl> ::= &#39;Body@&#39; <function_block_body> </c>
                    case RuleConstantsST.RULE_PROGRAMDECL_BODYAT:
                        {
                            stack.Remove(1);
                            break;
                        }

                        /// /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <elementary_type_name> <func_decls> <function_body> &#39;END_FUNCTION&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION:
                        {
                            Position position ;
                            Position eposition ;;
                            Function function = new Function(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_FUNCTION"
                            function.body = (Pou_body) stack.Pop(out position);
                            function.varDeclarationsList = (VarDeclarationsList) stack.Pop();
                            function.ReturnType = stack.PopString();
                            stack.Pop(); // Remove ":"
                            function.Name = stack.PopString();
                            stack.PopString(out position); // remove "FUNCTION"
                            function.StartPosition = position;
                            function.EndPosition = eposition;
                            function.ValidatePosition();
                            function.StartFromEndPoint();

                            stack.Push(function, position);
                            break;
                        }
                        /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; identifier <func_decls> <function_body> &#39;END_FUNCTION&#39; </c>
                    case
                        RuleConstantsST.
                            RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_IDENTIFIER_END_FUNCTION:
                        {
                            Position position ;
                            Position eposition ;;
                            Function function = new Function(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_FUNCTION"
                            function.body = (Pou_body) stack.Pop(out position);
                            function.varDeclarationsList = (VarDeclarationsList) stack.Pop();
                            function.ReturnType = stack.PopString();
                            stack.PopString(); // remove ":"
                            function.Name = stack.PopString();
                            stack.PopString(out position); // remove "FUNCTION"
                            function.StartPosition = position;
                            function.EndPosition = eposition;
                            function.ValidatePosition();
                            function.StartFromEndPoint();

                            stack.Push(function, position);
                            break;
                        }
                        /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <elementary_type_name> <function_body> &#39;END_FUNCTION&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2:
                        {
                            Position position ;
                            Position eposition ;;
                            Function function = new Function(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_PROGRAM"
                            function.body = (Pou_body) stack.Pop(out position);
                            function.ReturnType = stack.PopString();
                            stack.Pop(); // Remove ":"
                            function.Name = stack.PopString();
                            stack.PopString(out position); // remove "PROGRAM"
                            function.StartPosition = position;
                            function.EndPosition = eposition;
                            function.ValidatePosition();
                            function.StartFromEndPoint();

                            stack.Push(function, position);
                            break;
                        }
                        /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; identifier <function_body> &#39;END_FUNCTION&#39; </c>
                    case
                        RuleConstantsST.
                            RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_IDENTIFIER_END_FUNCTION2:
                        {
                            Position position ;
                            Position eposition ;;
                            Function function = new Function(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_FUNCTION"
                            function.body = (Pou_body) stack.Pop(out position);
                            function.Name = stack.PopString();
                            stack.PopString(out position); // remove "FUNCTION"
                            function.StartPosition = position;
                            function.EndPosition = eposition;
                            function.ValidatePosition();
                            function.StartFromEndPoint();

                            stack.Push(function, position);
                            break;
                        }
                        /// <c> <function_body> ::= &#39;ladder_diagram&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_BODY_LADDER_DIAGRAM:
                        {
                            break;
                        }
                        /// <c> <function_body> ::= &#39;function_block_diagram&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_BODY_FUNCTION_BLOCK_DIAGRAM:
                        {
                            break;
                        }
                        /*					/// <c> <function_body> ::= <instruction_list> </c>
                        case RuleConstants.RULE_FUNCTION_BODY:
                        {
                            break;
                        }*/
                        /// <c> <function_body> ::= <statement_list> </c>
                    case RuleConstantsST.RULE_FUNCTION_BODY:
                        {
                            Position position ;
                            Position eposition ;;
                            Pou_body function_body = new Pou_body(Semantics.Verifier);
                            function_body.functionBodyType = FunctionBodyType.statement_list;
                            function_body.statements = (Statements) stack.Pop();
                            position = function_body.statements.StartPosition;
                            eposition = function_body.statements.EndPosition;
                            function_body.StartPosition = position;
                            function_body.EndPosition = eposition;
                            function_body.ValidatePosition();
                            function_body.StartFromEndPoint();

                            stack.Push(function_body, position);
                            break;
                        }
                        /// <c> <derived_function_block_name> ::= identifier </c>
                    case RuleConstantsST.RULE_DERIVED_FUNCTION_BLOCK_NAME_IDENTIFIER:
                        {
                            break;
                        }
                        /// <c> <function_block_var_declarations> ::= <io_var_declarations> </c>
                    case RuleConstantsST.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS:
                        {
                            Position position ;
                            Position eposition ;;
                            VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            Var_declarations var_declarations = (Var_declarations) stack.Pop(out position);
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
                    case RuleConstantsST.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS2:
                        {
                            Position position ;
                            Position eposition ;;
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
                        /// <c> <function_block_var_declarations> ::= <io_var_declarations> <function_block_var_declarations> </c>
                    case RuleConstantsST.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS3:
                        {
                            Position position ;
                            Position eposition ;
                            VarDeclarationsList varDeclarationsList = (VarDeclarationsList) stack.Pop(out position);
                            VarDeclarationsList newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            newVarDeclarationsList.Add((Var_declarations) stack.Pop());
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
                    case RuleConstantsST.RULE_FUNCTION_BLOCK_VAR_DECLARATIONS4:
                        {
                            Position position ;
                            Position eposition ;;
                            VarDeclarationsList varDeclarationsList = (VarDeclarationsList) stack.Pop();
                            eposition = varDeclarationsList.EndPosition;
                            VarDeclarationsList newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            Var_declarations var_declarations = (Var_declarations) stack.Pop();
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
                        /// <c> <function_block_declaration> ::= &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <function_block_var_declarations> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK:
                        {
                            Position position ;
                            Position eposition ;;
                            FunctionBlock functionBlock = new FunctionBlock(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_PROGRAM"
                            functionBlock.body = (Pou_body) stack.Pop(out position);
                            functionBlock.varDeclarationsList = (VarDeclarationsList) stack.Pop();
                            functionBlock.Name = stack.PopString(); //<derived_function_block_name>
                            stack.PopString(out position); // remove "PROGRAM"
                            functionBlock.StartPosition = position;
                            functionBlock.EndPosition = eposition;
                            functionBlock.ValidatePosition();
                            functionBlock.StartFromEndPoint();

                            stack.Push(functionBlock, position);
                            break;
                        }
                        /// <c> <function_block_declaration> ::= &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2:
                        {
                            Position position ;
                            Position eposition ;;
                            FunctionBlock functionBlock = new FunctionBlock(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_PROGRAM"
                            functionBlock.body = (Pou_body) stack.Pop(out position);
                            functionBlock.Name = stack.PopString(); //<derived_function_block_name>
                            stack.PopString(out position); // remove "PROGRAM"
                            functionBlock.StartPosition = position;
                            functionBlock.EndPosition = eposition;
                            functionBlock.ValidatePosition();
                            functionBlock.StartFromEndPoint();

                            stack.Push(functionBlock, position);
                            break;
                        }
                        /// <c> <function_block_body> ::= <statement_list> </c>
                    case RuleConstantsST.RULE_FUNCTION_BLOCK_BODY:
                        {
                            goto case RuleConstantsST.RULE_FUNCTION_BODY;
                        }
                        /// <c> <program_declaration> ::= PROGRAM <program_type_name> <function_block_body> &#39;END_PROGRAM&#39;  </c>
                    case RuleConstantsST.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM:
                        {
                            Position position ;
                            Position eposition ;;
                            Program program = new Program(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_PROGRAM"
                            program.body = (Pou_body) stack.Pop(out position);
                            program.Name = stack.PopString();
                            stack.PopString(out position); // remove "PROGRAM"
                            program.StartPosition = position;
                            program.EndPosition = eposition;
                            program.ValidatePosition();
                            program.StartFromEndPoint();

                            stack.Push(program, position);
                            break;
                        }
                        /// <c> <program_declaration> ::= PROGRAM <program_type_name>  <Program_var_declarations> <EOL_Closure> <function_block_body> &#39;END_PROGRAM&#39; </c>
                    case RuleConstantsST.RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2:
                        {
                            Position position ;
                            Position eposition ;;
                            Program program = new Program(Semantics.Verifier);
                            stack.PopString(out eposition); // remove "END_PROGRAM"
                            program.body = (Pou_body) stack.Pop(out position);
                            program.varDeclarationsList = (VarDeclarationsList) stack.Pop(out position);
                            program.Name = stack.PopString();
                            stack.PopString(out position); // remove "PROGRAM"
                            program.StartPosition = position;
                            program.EndPosition = eposition;
                            program.ValidatePosition();
                            program.StartFromEndPoint();

                            stack.Push(program, position);
                            break;
                        }
                        /// <c> <program_access_declClosure> ::= <program_access_decl> &#39;;&#39; </c>
                    case RuleConstantsST.RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI:
                        {
                            break;
                        }
                        /// <c> <program_access_declClosure> ::= <program_access_decl> &#39;;&#39; <program_access_declClosure> </c>
                    case RuleConstantsST.RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI2:
                        {
                            break;
                        }
                        /// <c> <program_access_decls> ::= &#39;VAR_ACCESS&#39; <program_access_declClosure> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_PROGRAM_ACCESS_DECLS_VAR_ACCESS_END_VAR:
                        {
                            break;
                        }
                        /// <c> <program_access_decl> ::= <access_name> &#39;:&#39; <symbolic_variable> &#39;:&#39; <non_generic_type_name> </c>
                    case RuleConstantsST.RULE_PROGRAM_ACCESS_DECL_COLON_COLON:
                        {
                            //TODO: complete as soon as possible
                            //						Position position ;
                            //						Position eposition ;;
                            //						Var_init_decl var = new Program(Semantics.Verifier);
                            //						stack.PopString(out eposition);  // remove "END_PROGRAM"
                            //						program.ParentBody = (Function_body)stack.Pop(out position);
                            //						program.varDeclarationsList = (VarDeclarationsList)stack.Pop(out position);
                            //						program.Name = stack.PopString();
                            //						stack.PopString(out position);  // remove "PROGRAM"
                            //						program.StartPosition = position;
                            //						program.EndPosition   = eposition;
                            //						program.ValidatePosition();
                            //						program.StartFromEndPoint();
                            //
                            //						stack.Push(program,position);
                            break;
                        }
                        /// <c> <program_access_decl> ::= <access_name> &#39;:&#39; <symbolic_variable> &#39;:&#39; <non_generic_type_name> <direction> </c>
                    case RuleConstantsST.RULE_PROGRAM_ACCESS_DECL_COLON_COLON2:
                        {
                            break;
                        }
                }

                #endregion
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
    }
}