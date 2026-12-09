using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public class SemanticsST_Declarations
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            try
            {
                switch ((RuleConstantsST) production.Id)
                {
                        /// <c> <var_specification> ::= ARRAY &#39;[&#39; <subranges> &#39;]&#39; OF <non_generic_type_name> </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_ARRAY_LBRACKET_RBRACKET:
                        {
                            Position position;
                            Position eposition;
                            Var_specification_ARRAY var_specification =
                                new Var_specification_ARRAY(Semantics.Verifier);
                            var_specification.ArrayTypeName = stack.PopString(out eposition);
                            stack.PopString(); // Remove "OF"
                            stack.PopString(); // Remove "]"

                            var_specification.ArraySubranges = (Subranges) stack.Pop(out position);
                            stack.PopString(); // Remove "["
                            stack.PopString(out position); // Remove "ARRAY"
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = eposition;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_specification> ::= STRUCT <structure_element_declarations> &#39;END_STRUCT&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_STRUCT_END_STRUCT:
                        {
                            Position position;
                            Position eposition;
                            Var_specification_STRUCT var_specification =
                                new Var_specification_STRUCT(Semantics.Verifier);
                            stack.PopString(out eposition); // Remove "END_STRUCT"
                            var_specification.structure_element_declarations =
                                (Structure_element_declarations) stack.Pop(out position);
                            stack.PopString(out position); // Remove "STRUCT"
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = eposition;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_specification> ::= STRING </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_STRING:
                        {
                            Position position;
                            Var_specification_STRING var_specification =
                                new Var_specification_STRING(Semantics.Verifier);
                            stack.PopString(out position);
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = position;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_specification> ::= STRING &#39;[&#39; integer &#39;]&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_STRING_LBRACKET_INTEGER_RBRACKET:
                        {
                            Position position;
                            Position eposition;
                            Var_specification_STRING_integer var_specification =
                                new Var_specification_STRING_integer(Semantics.Verifier);
                            stack.PopString(); // Remove "]"
                            long intVal = stack.PopInteger(out eposition);
                            if ((int) intVal != intVal)
                            {
                                Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                         intVal +
                                                                         " Is out of range.( Integer expected )");
                            }
                            var_specification.Length = (int) intVal;
                            stack.PopString(); // Remove "["
                            stack.PopString(out position);
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = eposition;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_specification> ::= WSTRING </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_WSTRING:
                        {
                            Position position;
                            Var_specification_WSTRING var_specification =
                                new Var_specification_WSTRING(Semantics.Verifier);
                            var_specification.Value = stack.PopString(out position);
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = position;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_specification> ::= WSTRING &#39;[&#39; integer &#39;]&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_WSTRING_LBRACKET_INTEGER_RBRACKET:
                        {
                            Position position;
                            Position eposition;
                            Var_specification_WSTRING_integer var_specification =
                                new Var_specification_WSTRING_integer(Semantics.Verifier);
                            stack.PopString(); // Remove "]"
                            long intVal = stack.PopInteger(out eposition);
                            if ((int) intVal != intVal)
                            {
                                Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                         intVal +
                                                                         " Is out of range.( Integer expected )");
                            }
                            var_specification.Length = (int) intVal;
                            stack.PopString(); // Remove "["
                            var_specification.Value = stack.PopString(out position);
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = eposition;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_initialization> ::= <constant> </c>
                    case RuleConstantsST.RULE_VAR_INITIALIZATION:
                        {
                            Position position;
                            Position eposition;
                            Constant constant = (Constant) stack.Pop(out position);
                            Var_Initialization_Constant var_initialization =
                                new Var_Initialization_Constant(Semantics.Verifier);
                            position = constant.StartPosition;
                            eposition = constant.EndPosition;
                            var_initialization.Value = constant;
                            var_initialization.StartPosition = position;
                            var_initialization.EndPosition = eposition;
                            var_initialization.ValidatePosition();
                            var_initialization.StartFromEndPoint();

                            stack.Push(var_initialization, position);
                            break;
                        }
                        /// <c> <var_initialization> ::= <enumerated_value> </c>
                    case RuleConstantsST.RULE_VAR_INITIALIZATION2:
                        {
                            Position position;
                            Enumerated_Value enumerated_Value = (Enumerated_Value) stack.Pop(out position);
                            Var_Initialization_EnumeratedValue var_initialization =
                                new Var_Initialization_EnumeratedValue(Semantics.Verifier);
                            var_initialization.Value = enumerated_Value;
                            var_initialization.StartPosition = position;
                            var_initialization.EndPosition = position;
                            var_initialization.ValidatePosition();
                            var_initialization.StartFromEndPoint();

                            stack.Push(var_initialization, position);
                            break;
                        }
                        /// <c> <var_initialization> ::= <array_initialization> </c>
                    case RuleConstantsST.RULE_VAR_INITIALIZATION3:
                        {
                            Position position;
                            Position eposition;
                            Array_Initialization array_Initialization =
                                (Array_Initialization) stack.Pop(out position);
                            Var_Initialization_array var_initialization =
                                new Var_Initialization_array(Semantics.Verifier);
                            var_initialization.array_Initialization = array_Initialization;
                            position = array_Initialization.StartPosition;
                            eposition = array_Initialization.EndPosition;
                            var_initialization.StartPosition = position;
                            var_initialization.EndPosition = eposition;
                            var_initialization.ValidatePosition();
                            var_initialization.StartFromEndPoint();

                            stack.Push(var_initialization, position);
                            break;
                        }
                        /// <c> <var_initialization> ::= <structure_initialization> </c>
                    case RuleConstantsST.RULE_VAR_INITIALIZATION4:
                        {
                            // Do Nothing
                            break;
                        }
                        /// <c> <var_list> ::= identifier </c>
                    case RuleConstantsST.RULE_VAR_LIST_IDENTIFIER:
                        {
                            Position position;
                            Position eposition;
                            VarName_List varName_List = new VarName_List(Semantics.Verifier);
                            SimpleVarRefrence vr =
                                new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position));
                            varName_List.Add(vr);
                            varName_List.StartPosition = position;
                            varName_List.EndPosition = position;
                            varName_List.ValidatePosition();
                            varName_List.StartFromEndPoint();
                            vr.StartPosition = position;
                            vr.EndPosition = position;
                            vr.ValidatePosition();
                            vr.StartFromEndPoint();

                            stack.Push(varName_List, position);
                            break;
                        }
                        /// <c> <var_list> ::= identifier &#39;,&#39; <var_list> </c>
                    case RuleConstantsST.RULE_VAR_LIST_IDENTIFIER_COMMA:
                        {
                            Position position;
                            Position eposition;
                            VarName_List varName_List = (VarName_List) stack.Pop();
                            eposition = varName_List.EndPosition;
                            stack.PopString(); // remove ","
                            VarName_List newvarList = new VarName_List(Semantics.Verifier);
                            SimpleVarRefrence vr =
                                new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position));
                            newvarList.Add(vr);
                            vr.StartPosition = new Position(position.LineNo, position.ColNo, position.Len);
                            vr.EndPosition = eposition;
                            vr.ValidatePosition();
                            vr.StartFromEndPoint();
                            newvarList.Add(varName_List);
                            newvarList.StartPosition =
                                new Position(position.LineNo, position.ColNo, position.Len);
                            newvarList.EndPosition =
                                new Position(eposition.LineNo, eposition.ColNo, eposition.Len);
                            newvarList.ValidatePosition();
                            newvarList.StartFromEndPoint();

                            stack.Push(newvarList, position);
                            break;
                        }
                        /*	/// <c> <fb_name> ::= identifier </c>
case RuleConstants.RULE_FB_NAME_IDENTIFIER:
{
    break;
}*/
                        /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "END_VAR"
                            Var_declarations varDeclarations =
                                new Var_declarations(VariableClass.Output, Semantics.Verifier, true, true,
                                                     (Var_init_decls) stack.Pop());
                            varDeclarations.retain = true;
                            stack.PopString(out position); // remove "VAR_OUTPUT"
                            varDeclarations.StartPosition = position;
                            varDeclarations.EndPosition = eposition;
                            varDeclarations.ValidatePosition();
                            varDeclarations.StartFromEndPoint();

                            stack.Push(varDeclarations, position);
                            break;
                        }
                        /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; RETAIN <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_RETAIN_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "END_VAR"
                            Var_declarations Var_declarations =
                                new Var_declarations(VariableClass.Output, Semantics.Verifier, true, true,
                                                     (Var_init_decls) stack.Pop());
                            Var_declarations.retain = true;
                            stack.PopString(); // remove "RETAIN"
                            stack.PopString(out position); // remove "VAR_OUTPUT"
                            Var_declarations.StartPosition = position;
                            Var_declarations.EndPosition = eposition;
                            Var_declarations.ValidatePosition();
                            Var_declarations.StartFromEndPoint();

                            stack.Push(Var_declarations, position);
                            break;
                        }
                        /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; &#39;NON_RETAIN&#39; <var_init_decls> &#39;END_VAR&#39; </c>
                        /// 
                    case RuleConstantsST.RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_NON_RETAIN_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "END_VAR"
                            Var_declarations Var_declarations =
                                new Var_declarations(VariableClass.Output, Semantics.Verifier, false, false,
                                                     (Var_init_decls) stack.Pop());
                            Var_declarations.retain = false;
                            stack.PopString(); // remove "RETAIN"
                            stack.PopString(out position); // remove "VAR_OUTPUT"
                            Var_declarations.StartPosition = position;
                            Var_declarations.EndPosition = eposition;
                            Var_declarations.ValidatePosition();
                            Var_declarations.StartFromEndPoint();

                            stack.Push(Var_declarations, position);
                            break;
                        }
                        /// <c> <var_init_decls> ::= <var_init_decl> &#39;;&#39; </c>
                    case RuleConstantsST.RULE_VAR_INIT_DECLS_SEMI:
                        {
                            Position position;
                            Position eposition;
                            Var_init_decls var_init_decls = new Var_init_decls(Semantics.Verifier);
                            stack.PopString(out eposition); // remove ";"
                            var_init_decls.Add((Var_init_decl) stack.Pop());
                            //	position = var_init_decls.StartPosition;
                            position = var_init_decls[0].StartPosition;
                            var_init_decls.StartPosition = position;
                            var_init_decls.EndPosition = eposition;
                            var_init_decls.ValidatePosition();
                            var_init_decls.StartFromEndPoint();

                            stack.Push(var_init_decls, position);
                            break;
                        }
                        /// <c> <var_init_decls> ::= <var_init_decl> &#39;;&#39; <var_init_decls> </c>
                    case RuleConstantsST.RULE_VAR_INIT_DECLS_SEMI2:
                        {
                            Position position;
                            Position eposition;
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            eposition = var_init_decls.EndPosition;
                            stack.PopString(); // remove ";"
                            Var_init_decls newvar_init_decls = new Var_init_decls(Semantics.Verifier);
                            Var_init_decl var_init_decl = (Var_init_decl) stack.Pop();
                            position = var_init_decl.StartPosition;
                            newvar_init_decls.Add(var_init_decl);

                            newvar_init_decls.Add(var_init_decls);
                            newvar_init_decls.StartPosition = position;
                            newvar_init_decls.EndPosition = eposition;
                            newvar_init_decls.ValidatePosition();
                            newvar_init_decls.StartFromEndPoint();

                            stack.Push(newvar_init_decls, position);
                            break;
                        }
                        /// <c> <input_output_declarations> ::= &#39;VAR_IN_OUT&#39; <var_declarations> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_INPUT_OUTPUT_DECLARATIONS_VAR_IN_OUT_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "end_var"
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            stack.PopString(out position); // remove "VAR_INPUT"
                            Var_declarations inputOutputVarDeclarations =
                                new Var_declarations(VariableClass.InOut, Semantics.Verifier, false, false,
                                                     var_init_decls);
                            inputOutputVarDeclarations.Declarations = var_init_decls;
                            inputOutputVarDeclarations.StartPosition = position;
                            inputOutputVarDeclarations.EndPosition = eposition;
                            inputOutputVarDeclarations.ValidatePosition();
                            inputOutputVarDeclarations.StartFromEndPoint();

                            stack.Push(inputOutputVarDeclarations, position);
                            break;
                        }
                        /// <c> <var_declarations> ::= VAR <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_VAR_DECLARATIONS_VAR_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); //Remove "End_VAR"
                            Var_declarations var_declarations =
                                new Var_declarations(VariableClass.Local, Semantics.Verifier);
                            ;
                            var_declarations.Declarations = (Var_init_decls) stack.Pop();
                            var_declarations.constant = false;
                            var_declarations.retain = false;
                            stack.PopString(out position); //Remove "VAR"
                            var_declarations.StartPosition = position;
                            var_declarations.EndPosition = eposition;
                            var_declarations.ValidatePosition();
                            var_declarations.StartFromEndPoint();

                            stack.Push(var_declarations, position);
                            break;
                        }
                        /// <c> <var_declarations> ::= VAR CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); //Remove "End_VAR"
                            Var_declarations var_declarations =
                                new Var_declarations(VariableClass.Local, Semantics.Verifier);
                            var_declarations.Declarations = (Var_init_decls) stack.Pop();
                            var_declarations.constant = true;
                            var_declarations.retain = false;
                            stack.PopString(out position); //Remove "VAR"
                            var_declarations.StartPosition = position;
                            var_declarations.EndPosition = eposition;
                            var_declarations.ValidatePosition();
                            var_declarations.StartFromEndPoint();

                            stack.Push(var_declarations, position);
                            break;
                        }
                        /// <c> <external_var_declarations> ::= &#39;VAR_EXTERNAL&#39; <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); //Remove "End_VAR"
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            Var_declarations var_declarations =
                                new Var_declarations(VariableClass.Extern, Semantics.Verifier, false, false,
                                                     var_init_decls);
                            var_declarations.constant = false;
                            var_declarations.retain = false;
                            stack.PopString(out position); //Remove "VAR"
                            var_declarations.StartPosition = position;
                            var_declarations.EndPosition = eposition;
                            var_declarations.ValidatePosition();
                            var_declarations.StartFromEndPoint();

                            stack.Push(var_declarations, position);
                            break;
                        }
                        /// <c> <external_var_declarations> ::= &#39;VAR_EXTERNAL&#39; CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_CONSTANT_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); //Remove "End_VAR"
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            Var_declarations var_declarations =
                                new Var_declarations(VariableClass.Extern, Semantics.Verifier, false, true,
                                                     var_init_decls);
                            var_declarations.constant = true;
                            var_declarations.retain = false;
                            stack.PopString(out position); //Remove "VAR"
                            var_declarations.StartPosition = position;
                            var_declarations.EndPosition = eposition;
                            var_declarations.ValidatePosition();
                            var_declarations.StartFromEndPoint();

                            stack.Push(var_declarations, position);
                            break;
                        }
                        /// <c> <retentive_var_declarations> ::= VAR RETAIN <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_RETENTIVE_VAR_DECLARATIONS_VAR_RETAIN_END_VAR:
                        {
                            Position position;
                            Position eposition;

                            stack.PopString(out eposition); // remove "END_VAR"
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop(out position);
                            Var_declarations var_declarations =
                                new Var_declarations(VariableClass.Local, Semantics.Verifier, true, false,
                                                     var_init_decls);
                            var_declarations.retain = true;
                            stack.PopString();
                            stack.PopString(out position); // remove "VAR RETAIN"
                            var_declarations.StartPosition = position;
                            var_declarations.EndPosition = eposition;
                            var_declarations.ValidatePosition();
                            var_declarations.StartFromEndPoint();

                            stack.Push(var_declarations, position);
                            break;
                        }
                        /// <c> <located_var_decls> ::= <located_var_decl> &#39;;&#39; </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECLS_SEMI:
                        {
                            break;
                        }
                        /// <c> <located_var_decls> ::= <located_var_decl> &#39;;&#39; <located_var_decls> </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECLS_SEMI2:
                        {
                            break;
                        }
                        /// <c> <located_var_declarations> ::= VAR CONSTANT <located_var_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR:
                        {
                            break;
                        }
                        /// <c> <located_var_declarations> ::= VAR RETAIN <located_var_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR:
                        {
                            break;
                        }
                        /// <c> <located_var_declarations> ::= VAR &#39;NON_RETAIN&#39; <located_var_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR:
                        {
                            break;
                        }
                        /// <c> <located_var_decl> ::= <location> &#39;:&#39; <var_specification> </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECL_COLON:
                        {
                            break;
                        }
                        /// <c> <located_var_decl> ::= <location> &#39;:&#39; <var_specification> &#39;:=&#39; <var_initialization> </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECL_COLON_COLONEQ:
                        {
                            break;
                        }
                        /// <c> <located_var_decl> ::= identifier <location> &#39;:&#39; <var_specification> </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON:
                        {
                            break;
                        }
                        /// <c> <located_var_decl> ::= identifier <location> &#39;:&#39; <var_specification> &#39;:=&#39; <var_initialization> </c>
                    case RuleConstantsST.RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON_COLONEQ:
                        {
                            break;
                        }
                        /// <c> <location> ::= AT <direct_variable> </c>
                    case RuleConstantsST.RULE_LOCATION_AT:
                        {
                            break;
                        }
                        /// <c> <temp_var_declList> ::= <var_init_decl> &#39;;&#39; </c>
                    case RuleConstantsST.RULE_TEMP_VAR_DECLLIST_SEMI:
                        {
                            goto case RuleConstantsST.RULE_VAR_INIT_DECLS_SEMI;
                        }
                        /// <c> <temp_var_declList> ::= <var_init_decl> &#39;;&#39; <temp_var_declList> </c>
                    case RuleConstantsST.RULE_TEMP_VAR_DECLLIST_SEMI2:
                        {
                            goto case RuleConstantsST.RULE_VAR_INIT_DECLS_SEMI2;
                        }
                        /// <c> <temp_var_decls> ::= &#39;VAR_TEMP&#39; <temp_var_declList> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_TEMP_VAR_DECLS_VAR_TEMP_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.Pop(out eposition); //remove "End_var"
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            stack.Pop(out position); //remove "var_temp"
                            Var_declarations temp_var_decls =
                                new Var_declarations(VariableClass.Temp, Semantics.Verifier, false, false,
                                                     var_init_decls);
                            temp_var_decls.Declarations = var_init_decls;
                            temp_var_decls.constant = false;
                            temp_var_decls.StartPosition = position;
                            temp_var_decls.EndPosition = eposition;
                            temp_var_decls.ValidatePosition();
                            temp_var_decls.StartFromEndPoint();

                            stack.Push(temp_var_decls, position);
                            break;
                        }
                        /// <c> <incompl_located_var_decls> ::= <incompl_located_var_decl> &#39;;&#39; </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI:
                        {
                            break;
                        }
                        /// <c> <incompl_located_var_decls> ::= <incompl_located_var_decl> &#39;;&#39; <incompl_located_var_decls> </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI2:
                        {
                            break;
                        }
                        /// <c> <incompl_located_var_declarations> ::= VAR <incompl_located_var_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_END_VAR:
                        {
                            break;
                        }
                        /// <c> <incompl_located_var_declarations> ::= VAR RETAIN <incompl_located_var_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR:
                        {
                            break;
                        }
                        /// <c> <incompl_located_var_declarations> ::= VAR &#39;NON_RETAIN&#39; <incompl_located_var_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR:
                        {
                            break;
                        }
                        /// <c> <incompl_located_var_decl> ::= identifier <incompl_location> &#39;:&#39; <var_specification> </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATED_VAR_DECL_IDENTIFIER_COLON:
                        {
                            break;
                        }
                        /// <c> <incompl_location> ::= &#39;AT%I*&#39; </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATION_ATPERCENTITIMES:
                        {
                            break;
                        }
                        /// <c> <incompl_location> ::= &#39;AT%Q*&#39; </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATION_ATPERCENTQTIMES:
                        {
                            break;
                        }
                        /// <c> <incompl_location> ::= &#39;AT%M*&#39; </c>
                    case RuleConstantsST.RULE_INCOMPL_LOCATION_ATPERCENTMTIMES:
                        {
                            break;
                        }
                        /// <c> <access_name> ::= identifier </c>
                    case RuleConstantsST.RULE_ACCESS_NAME_IDENTIFIER:
                        {
                            break;
                        }
                        /// <c> <direction> ::= &#39;READ_WRITE&#39; </c>
                    case RuleConstantsST.RULE_DIRECTION_READ_WRITE:
                        {
                            break;
                        }
                        /// <c> <direction> ::= &#39;READ_ONLY&#39; </c>
                    case RuleConstantsST.RULE_DIRECTION_READ_ONLY:
                        {
                            break;
                        }
                        /// <c> <program_type_name> ::= identifier </c>
                    case RuleConstantsST.RULE_PROGRAM_TYPE_NAME_IDENTIFIER:
                        {
                            break;
                        }
                        /// <c> <Program_var_declaration> ::= <io_var_declarations> </c>
                    case RuleConstantsST.RULE_PROGRAM_VAR_DECLARATION:
                        {
                            break;
                        }
                        /// <c> <Program_var_declaration> ::= <other_var_declarations> </c>
                    case RuleConstantsST.RULE_PROGRAM_VAR_DECLARATION2:
                        {
                            break;
                        }
                        /// <c> <Program_var_declaration> ::= <located_var_declarations> </c>
                    case RuleConstantsST.RULE_PROGRAM_VAR_DECLARATION3:
                        {
                            break;
                        }
                        /// <c> <Program_var_declaration> ::= <program_access_decls> </c>
                    case RuleConstantsST.RULE_PROGRAM_VAR_DECLARATION4:
                        {
                            break;
                        }
                        /// <c> <Program_var_declarations> ::= <Program_var_declaration> </c>
                    case RuleConstantsST.RULE_PROGRAM_VAR_DECLARATIONS:
                        {
                            Position position;
                            Position eposition;
                            VarDeclarationsList varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            Var_declarations var_declarations = (Var_declarations) stack.Pop(out position);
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
                        /// <c> <Program_var_declarations> ::= <Program_var_declaration> <Program_var_declarations> </c>
                    case RuleConstantsST.RULE_PROGRAM_VAR_DECLARATIONS2:
                        {
                            Position position;
                            Position eposition;
                            VarDeclarationsList varDeclarationsList = (VarDeclarationsList) stack.Pop();
                            eposition = varDeclarationsList.EndPosition;
                            VarDeclarationsList newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                            Var_declarations var_declarations = (Var_declarations) stack.Pop();
                            newVarDeclarationsList.Add(var_declarations);
                            position = var_declarations.StartPosition;
                            newVarDeclarationsList.Add(varDeclarationsList);
                            newVarDeclarationsList.StartPosition = position;
                            newVarDeclarationsList.EndPosition = eposition;
                            newVarDeclarationsList.ValidatePosition();
                            newVarDeclarationsList.StartFromEndPoint();

                            stack.Push(newVarDeclarationsList, position);
                            break;
                        }

                        /// <c> <io_var_declarations> ::= <input_declarations> </c>
                    case RuleConstantsST.RULE_IO_VAR_DECLARATIONS:
                        {
                            break;
                        }
                        /// <c> <io_var_declarations> ::= <output_declarations> </c>
                    case RuleConstantsST.RULE_IO_VAR_DECLARATIONS2:
                        {
                            break;
                        }
                        /// <c> <io_var_declarations> ::= <input_output_declarations> </c>
                    case RuleConstantsST.RULE_IO_VAR_DECLARATIONS3:
                        {
                            break;
                        }
                        /// <c> <function_var_decls> ::= VAR <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_VAR_DECLS_VAR_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.Pop(out eposition);
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            stack.Pop(out position);
                            Var_declarations function_var_decls =
                                new Var_declarations(VariableClass.Local, Semantics.Verifier);
                            function_var_decls.Declarations = var_init_decls;
                            function_var_decls.constant = false;
                            function_var_decls.StartPosition = position;
                            function_var_decls.EndPosition = eposition;
                            function_var_decls.ValidatePosition();
                            function_var_decls.StartFromEndPoint();

                            stack.Push(function_var_decls, position);
                            break;
                        }
                        /// <c> <function_var_decls> ::= VAR CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_FUNCTION_VAR_DECLS_VAR_CONSTANT_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.Pop(out eposition);
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            stack.Pop(out position);
                            Var_init_decls Declarations = var_init_decls;
                            Var_declarations function_var_decls =
                                new Var_declarations(VariableClass.Local, Semantics.Verifier, false, true,
                                                     Declarations);
                            function_var_decls.constant = true;
                            function_var_decls.StartPosition = position;
                            function_var_decls.EndPosition = eposition;
                            function_var_decls.ValidatePosition();
                            function_var_decls.StartFromEndPoint();

                            stack.Push(function_var_decls, position);
                            break;
                        }
                        /// <c> <other_var_declarations> ::= <external_var_declarations> </c>
                    case RuleConstantsST.RULE_OTHER_VAR_DECLARATIONS:
                        {
                            break;
                        }
                        /// <c> <other_var_declarations> ::= <var_declarations> </c>
                    case RuleConstantsST.RULE_OTHER_VAR_DECLARATIONS2:
                        {
                            break;
                        }
                        /// <c> <other_var_declarations> ::= <retentive_var_declarations> </c>
                    case RuleConstantsST.RULE_OTHER_VAR_DECLARATIONS3:
                        {
                            break;
                        }
                        /// <c> <other_var_declarations> ::= &#39;non_retentive_var_declarations&#39; </c>
                    case RuleConstantsST.RULE_OTHER_VAR_DECLARATIONS_NON_RETENTIVE_VAR_DECLARATIONS:
                        {
                            break;
                        }
                        /// <c> <other_var_declarations> ::= <temp_var_decls> </c>
                    case RuleConstantsST.RULE_OTHER_VAR_DECLARATIONS4:
                        {
                            break;
                        }
                        /// <c> <other_var_declarations> ::= <incompl_located_var_declarations> </c>
                    case RuleConstantsST.RULE_OTHER_VAR_DECLARATIONS5:
                        {
                            break;
                        }


                        /// <c> <type_init_decl> ::= identifier &#39;:&#39; <type_spec_init> </c>
                    case RuleConstantsST.RULE_TYPE_INIT_DECL_IDENTIFIER_COLON:
                        {
                            Position position;
                            Position eposition;
                            Type_init_decl type_init_decl = new Type_init_decl(Semantics.Verifier);
                            type_init_decl.spec_init = (Spec_init) stack.Pop();
                            eposition = type_init_decl.spec_init.EndPosition;
                            stack.PopString(); // remove ":"
                            type_init_decl.TypeName = stack.PopString(out position);

                            type_init_decl.StartPosition = position;
                            type_init_decl.EndPosition = eposition;
                            type_init_decl.ValidatePosition();
                            type_init_decl.StartFromEndPoint();

                            stack.Push(type_init_decl, position);
                            break;
                        }
                        /// <c> <type_declarations> ::= <type_init_decl> &#39;;&#39; </c>
                    case RuleConstantsST.RULE_TYPE_DECLARATIONS_SEMI:
                        {
                            Position position;
                            Position eposition;
                            Type_init_decls type_init_decls = new Type_init_decls(Semantics.Verifier);
                            stack.PopString(out eposition); // remove ";"
                            Type_init_decl type_init_decl = (Type_init_decl) stack.Pop();
                            position = type_init_decl.StartPosition;
                            eposition = type_init_decl.EndPosition;
                            type_init_decls.Add(type_init_decl);
                            type_init_decls.StartPosition = position;
                            type_init_decls.EndPosition = eposition;
                            type_init_decls.ValidatePosition();
                            type_init_decls.StartFromEndPoint();

                            stack.Push(type_init_decls, position);
                            break;
                        }
                        /// <c> <type_declarations> ::= <type_init_decl> &#39;;&#39; <type_declarations> </c>
                    case RuleConstantsST.RULE_TYPE_DECLARATIONS_SEMI2:
                        {
                            Position position;
                            Position eposition;
                            Type_init_decls type_init_decls = (Type_init_decls) stack.Pop();
                            eposition = type_init_decls.EndPosition;
                            stack.PopString(); // remove ";"
                            Type_init_decls newtype_init_decls = new Type_init_decls(Semantics.Verifier);
                            Type_init_decl type_init_decl = (Type_init_decl) stack.Pop();
                            position = type_init_decls.StartPosition;
                            newtype_init_decls.Add(type_init_decl);
                            newtype_init_decls.Add(type_init_decls);
                            newtype_init_decls.StartPosition = position;
                            newtype_init_decls.EndPosition = eposition;
                            newtype_init_decls.ValidatePosition();
                            newtype_init_decls.StartFromEndPoint();

                            stack.Push(newtype_init_decls, position);
                            break;
                        }
                        /// <c> <type_initialization> ::= <constant> </c>
                    case RuleConstantsST.RULE_TYPE_INITIALIZATION:
                        {
                            goto case RuleConstantsST.RULE_VAR_INITIALIZATION;
                        }
                        /// <c> <type_initialization> ::= <enumerated_value> </c>
                    case RuleConstantsST.RULE_TYPE_INITIALIZATION2:
                        {
                            goto case RuleConstantsST.RULE_VAR_INITIALIZATION2;
                        }
                        /// <c> <type_initialization> ::= <array_initialization> </c>
                    case RuleConstantsST.RULE_TYPE_INITIALIZATION3:
                        {
                            goto case RuleConstantsST.RULE_VAR_INITIALIZATION3;
                        }
                        /// <c> <type_initialization> ::= <structure_initialization> </c>
                    case RuleConstantsST.RULE_TYPE_INITIALIZATION4:
                        {
                            goto case RuleConstantsST.RULE_VAR_INITIALIZATION4;
                        }
                        /// <c> <type_specification> ::= ARRAY &#39;[&#39; <subranges> &#39;]&#39; OF <non_generic_type_name> </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_ARRAY_LBRACKET_RBRACKET:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_ARRAY_LBRACKET_RBRACKET;
                        }
                        /// <c> <type_specification> ::= STRUCT <structure_element_declarations> &#39;END_STRUCT&#39; </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_STRUCT_END_STRUCT:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_STRUCT_END_STRUCT;
                        }
                        /// <c> <data_type_declaration> ::= TYPE <type_declarations> &#39;END_TYPE&#39; </c>
                    case RuleConstantsST.RULE_DATA_TYPE_DECLARATION_TYPE_END_TYPE:
                        {
                            stack.Pop();
                            stack.Remove(1);
                            break;
                        }
                        /// <c> <input_declarationlist> ::= <input_declaration> &#39;;&#39; </c>	154
                    case RuleConstantsST.RULE_INPUT_DECLARATIONLIST_SEMI:
                        {
                            goto case RuleConstantsST.RULE_VAR_INIT_DECLS_SEMI;
                        }

                        /// <c> <input_declarationlist> ::= <input_declaration> &#39;;&#39; <input_declarationlist> </c>
                    case RuleConstantsST.RULE_INPUT_DECLARATIONLIST_SEMI2:
                        {
                            goto case RuleConstantsST.RULE_VAR_INIT_DECLS_SEMI2;
                        }
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
    }
}