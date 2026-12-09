using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;
using Enum=System.Enum;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public class SemanticsST_Declarations2
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            try
            {
                switch ((RuleConstantsST) production.Id)
                {
                        /// <c> <non_generic_type_name> ::= <elementary_type_name> </c>	69
                    case RuleConstantsST.RULE_NON_GENERIC_TYPE_NAME:
                        {
                            break;
                        }
                        /// <c> <elementary_type_name> ::= <numeric_type_name> </c>	70
                    case RuleConstantsST.RULE_ELEMENTARY_TYPE_NAME: // It works for all "Elementary Types"
                        {
                            //						Position position ;
                            //						Position eposition ;
                            //						string type_name = stack.PopString(out position);					
                            //						TypeRefrence typeRefrence = new TypeRefrence(type_name) ;
                            //						typeRefrence.StartPosition = position;
                            //						typeRefrence.EndPosition   = eposition;
                            //						typeRefrence.ValidatePosition();
                            //						typeRefrence.StartFromEndPoint();
                            //
                            //						stack.Push(typeRefrence,position);
                            break;
                        }
                        /// <c> <elementary_type_name> ::= &#39;date_type_name&#39; </c>
                    case RuleConstantsST.RULE_ELEMENTARY_TYPE_NAME_DATE_TYPE_NAME:
                        {
                            break;
                        }
                        /// <c> <elementary_type_name> ::= <bit_string_type_name> </c>	72
                    case RuleConstantsST.RULE_ELEMENTARY_TYPE_NAME2:
                        {
                            break;
                        }
                        /// <c> <elementary_type_name> ::= STRING </c>	73
                    case RuleConstantsST.RULE_ELEMENTARY_TYPE_NAME_STRING:
                        {
                            break;
                        }
                        /// <c> <elementary_type_name> ::= WSTRING </c>	74
                    case RuleConstantsST.RULE_ELEMENTARY_TYPE_NAME_WSTRING:
                        {
                            break;
                        }
                        /// <c> <numeric_type_name> ::= <real_type_name> </c>	77
                    case RuleConstantsST.RULE_NUMERIC_TYPE_NAME_REAL_TYPE_NAME:
                        {
                            break;
                        }
                        /*					/// <c> <real_type_name> ::= REAL </c>	88
            case RuleConstants.RULE_REAL_TYPE_NAME_REAL:
            {
                break;
            }
                /// <c> <real_type_name> ::= LREAL </c>	89
            case RuleConstants.RULE_REAL_TYPE_NAME_LREAL:
            {
                break;
            }*/
                        /// <c> <bit_string_type_name> ::= BOOL </c>	95
                    case RuleConstantsST.RULE_BIT_STRING_TYPE_NAME_BOOL:
                        {
                            break;
                        }
                        /// <c> <bit_string_type_name> ::= BYTE </c>	96
                    case RuleConstantsST.RULE_BIT_STRING_TYPE_NAME_BYTE:
                        {
                            break;
                        }
                        /// <c> <bit_string_type_name> ::= WORD </c>	97	
                    case RuleConstantsST.RULE_BIT_STRING_TYPE_NAME_WORD:
                        {
                            break;
                        }
                        /// <c> <bit_string_type_name> ::= DWORD </c>	98
                    case RuleConstantsST.RULE_BIT_STRING_TYPE_NAME_DWORD:
                        {
                            break;
                        }
                        /// <c> <bit_string_type_name> ::= LWORD </c>	99
                    case RuleConstantsST.RULE_BIT_STRING_TYPE_NAME_LWORD:
                        {
                            break;
                        }
                        /// <c> <array_initialization> ::= &#39;[&#39; <array_initial_elementsList> &#39;]&#39; </c>	109
                    case RuleConstantsST.RULE_ARRAY_INITIALIZATION_LBRACKET_RBRACKET:
                        {
                            stack.Pop(); // remove "]"
                            stack.Remove(1); // remove "["
                            break;
                        }
                        /// <c> <array_initial_elementsList> ::= <array_initial_elements> </c>	110
                    case RuleConstantsST.RULE_ARRAY_INITIAL_ELEMENTSLIST:
                        {
                            Position position;
                            Position eposition;
                            ArrayCell_initialization arrayCell_initialization =
                                (ArrayCell_initialization) stack.Pop();
                            Array_Initialization newArray_Initialization =
                                new Array_Initialization(Semantics.Verifier);
                            newArray_Initialization.Add(arrayCell_initialization);
                            position = arrayCell_initialization.StartPosition;
                            eposition = arrayCell_initialization.EndPosition;
                            newArray_Initialization.StartPosition = position;
                            newArray_Initialization.EndPosition = eposition;
                            newArray_Initialization.ValidatePosition();
                            newArray_Initialization.StartFromEndPoint();

                            stack.Push(newArray_Initialization, position);
                            break;
                        }
                        /// <c> <array_initial_elementsList> ::= <array_initial_elements> &#39;,&#39; <array_initial_elementsList> </c>111
                    case RuleConstantsST.RULE_ARRAY_INITIAL_ELEMENTSLIST_COMMA:
                        {
                            Position position;
                            Position eposition;
                            Array_Initialization array_Initialization = (Array_Initialization) stack.Pop();
                            stack.Pop();
                            ArrayCell_initialization arrayCell_initialization =
                                (ArrayCell_initialization) stack.Pop();
                            array_Initialization.Add(arrayCell_initialization);
                            position = arrayCell_initialization.StartPosition;
                            eposition = array_Initialization.EndPosition;
                            array_Initialization.StartPosition = position;
                            array_Initialization.EndPosition = eposition;
                            array_Initialization.ValidatePosition();
                            array_Initialization.StartFromEndPoint();

                            stack.Push(array_Initialization, position);
                            break;
                        }
                        /// <c> <array_initial_elements> ::= <array_initial_element> </c>	112
                    case RuleConstantsST.RULE_ARRAY_INITIAL_ELEMENTS:
                        {
                            // Do nothing
                            break;
                        }
                        /// <c> <array_initial_elements> ::= integer &#39;(&#39; &#39;)&#39; </c>	113
                    case RuleConstantsST.RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN:
                        {
                            //TODO: fill
                            //						Position position ;
                            //						Position eposition ;
                            //						ArrayCell_initialization_Simple arrayCellInitialization = new ArrayCell_initialization_Simple();
                            //						stack.PopString(out eposition); // remove ")" 
                            //						stack.PopString();				// remove "(" 
                            //						int intValue = stack.PopInteger(out position);				
                            //						arrayCellInitialization.Value = new Var_Initialization_Constant()
                            //						date_and_time.StartPosition = position;
                            //						date_and_time.EndPosition   = eposition;
                            //						date_and_time.ValidatePosition();
                            //						date_and_time.StartFromEndPoint();
                            //
                            //						stack.Push(date_and_time,position);

                            break;
                        }
                        /// <c> <array_initial_elements> ::= integer &#39;(&#39; <array_initial_element> &#39;)&#39; </c>	114
                    case RuleConstantsST.RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN2:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove ")" 
                            ArrayCell_initialization_Simple arrayCellInitialization =
                                (ArrayCell_initialization_Simple) stack.Pop();
                            stack.PopString(); // remove "(" 
                            long RepetitionValue = stack.PopInteger(out position);
                            if (!(RepetitionValue > int.MaxValue && RepetitionValue < int.MinValue))
                            {
                                Semantics.Verifier.ShowVerificationError(position, position,
                                                                         RepetitionValue +
                                                                         " Is out of range.( Integer expected )");
                            }
                            arrayCellInitialization.Value = new Var_Initialization_Constant(Semantics.Verifier);
                            arrayCellInitialization.RepetitionValue = (int) RepetitionValue;
                            arrayCellInitialization.StartPosition = position;
                            arrayCellInitialization.EndPosition = eposition;
                            arrayCellInitialization.ValidatePosition();
                            arrayCellInitialization.StartFromEndPoint();

                            stack.Push(arrayCellInitialization, position);
                            break;
                        }
                        /// <c> <array_initial_element> ::= <var_initialization> </c>
                    case RuleConstantsST.RULE_ARRAY_INITIAL_ELEMENT:
                        {
                            ArrayCell_initialization_Simple arrayCell_initialization_Simple =
                                new ArrayCell_initialization_Simple(Semantics.Verifier);
                            Var_initialization var_initialization = (Var_initialization) stack.Pop();
                            arrayCell_initialization_Simple.Value = var_initialization;
                            arrayCell_initialization_Simple.StartPosition = var_initialization.StartPosition;
                            arrayCell_initialization_Simple.EndPosition = var_initialization.EndPosition;

                            stack.Push(arrayCell_initialization_Simple,
                                       arrayCell_initialization_Simple.StartPosition);
                            break;
                        }
                        /// <c> <structure_initialization> ::= &#39;(&#39; <structure_element_initializations> &#39;)&#39; </c>		119
                    case RuleConstantsST.RULE_STRUCTURE_INITIALIZATION_LPARAN_RPARAN:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove ")"
                            Structure_initialization structure_initialization =
                                (Structure_initialization) stack.Pop();
                            stack.PopString(out position); // remove "("
                            Var_Initialization_structure var_Initialization_structure =
                                new Var_Initialization_structure(Semantics.Verifier);
                            var_Initialization_structure.structure_initialization = structure_initialization;
                            var_Initialization_structure.StartPosition = position;
                            var_Initialization_structure.EndPosition = eposition;
                            var_Initialization_structure.ValidatePosition();
                            var_Initialization_structure.StartFromEndPoint();

                            stack.Push(var_Initialization_structure, position);
                            break;
                        }
                        /// <c> <structure_element_initializations> ::=  <structure_element_initialization> &#39;,&#39;<structure_element_initializations> </c>	120
                    case RuleConstantsST.RULE_STRUCTURE_ELEMENT_INITIALIZATIONS_COMMA:
                        {
                            Position position;
                            Position eposition;
                            Structure_initialization structure_initialization =
                                (Structure_initialization) stack.Pop();
                            eposition = structure_initialization.EndPosition;
                            stack.PopString(); // remove ","
                            Structure_element_initialization structure_element_initialization =
                                (Structure_element_initialization) stack.Pop(out position);
                            position = structure_initialization.StartPosition;
                            structure_initialization.Add(structure_element_initialization);
                            structure_initialization.StartPosition = position;
                            structure_initialization.EndPosition = eposition;
                            structure_initialization.ValidatePosition();
                            structure_initialization.StartFromEndPoint();

                            stack.Push(structure_initialization, position);
                            break;
                        }
                        /// <c> <structure_element_initializations> ::= <structure_element_initialization> </c>		120
                    case RuleConstantsST.RULE_STRUCTURE_ELEMENT_INITIALIZATIONS:
                        {
                            Position position;
                            Position eposition;
                            Structure_element_initialization structure_element_initialization =
                                (Structure_element_initialization) stack.Pop();
                            position = structure_element_initialization.StartPosition;
                            eposition = structure_element_initialization.EndPosition;
                            Structure_initialization structure_element_initializations =
                                new Structure_initialization(Semantics.Verifier);
                            structure_element_initializations.Add(structure_element_initialization);
                            structure_element_initializations.StartPosition = position;
                            structure_element_initializations.EndPosition = eposition;
                            structure_element_initializations.ValidatePosition();
                            structure_element_initializations.StartFromEndPoint();

                            stack.Push(structure_element_initializations, position);
                            break;
                        }
                        /// <c> <structure_element_declarations> ::= <structure_element_declaration> &#39;;&#39; </c>	121
                    case RuleConstantsST.RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove ";"
                            Structure_element_declaration structure_element_declaration =
                                (Structure_element_declaration) stack.Pop();
                            position = structure_element_declaration.StartPosition;
                            Structure_element_declarations structure_element_declarations =
                                new Structure_element_declarations(Semantics.Verifier);
                            structure_element_declarations.Add(structure_element_declaration);
                            structure_element_declarations.StartPosition = position;
                            structure_element_declarations.EndPosition = eposition;
                            structure_element_declarations.ValidatePosition();
                            structure_element_declarations.StartFromEndPoint();

                            stack.Push(structure_element_declarations, position);
                            break;
                        }
                        /// <c> <structure_element_declarations> ::= <structure_element_declaration> &#39;;&#39; <structure_element_declarations> </c>	122
                    case RuleConstantsST.RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI2:
                        {
                            Position position;
                            Position eposition;
                            Structure_element_declarations structure_element_declarations =
                                (Structure_element_declarations) stack.Pop();
                            eposition = structure_element_declarations.EndPosition;
                            stack.PopString(); // remove ";"
                            Structure_element_declaration structure_element_declaration =
                                (Structure_element_declaration) stack.Pop();
                            position = structure_element_declaration.StartPosition;
                            Structure_element_declarations newstructure_element_declarations =
                                new Structure_element_declarations(Semantics.Verifier);
                            newstructure_element_declarations.Add(structure_element_declaration);
                            newstructure_element_declarations.Add(structure_element_declarations);
                            newstructure_element_declarations.StartPosition = position;
                            newstructure_element_declarations.EndPosition = eposition;
                            newstructure_element_declarations.ValidatePosition();
                            newstructure_element_declarations.StartFromEndPoint();

                            stack.Push(newstructure_element_declarations, position);
                            break;
                        }
                        /// <c> <structure_element_name> ::= identifier </c>	123
                    case RuleConstantsST.RULE_STRUCTURE_ELEMENT_NAME_IDENTIFIER:
                        {
                            break;
                        }
                        /// <c> <structure_element_declaration> ::= <structure_element_name> &#39;:&#39; <var_spec_init> </c>	124
                    case RuleConstantsST.RULE_STRUCTURE_ELEMENT_DECLARATION_COLON:
                        {
                            Position position;
                            Position eposition;
                            Structure_element_declaration structure_element_declaration =
                                new Structure_element_declaration(Semantics.Verifier);
                            structure_element_declaration.spec_init = (Spec_init) stack.Pop();
                            eposition = structure_element_declaration.spec_init.EndPosition;
                            stack.PopString(); // remove ":"
                            structure_element_declaration.Structure_element_name =
                                stack.PopString(out position);

                            structure_element_declaration.StartPosition = position;
                            structure_element_declaration.EndPosition = eposition;
                            structure_element_declaration.ValidatePosition();
                            structure_element_declaration.StartFromEndPoint();

                            stack.Push(structure_element_declaration, position);
                            break;
                        }
                        /// <c> <structure_element_initialization> ::= <structure_element_name> &#39;:=&#39; <var_initialization> </c>
                    case RuleConstantsST.RULE_STRUCTURE_ELEMENT_INITIALIZATION_COLONEQ:
                        {
                            Position position;
                            Position eposition;
                            Structure_element_initialization struct_elem_init =
                                new Structure_element_initialization(Semantics.Verifier);
                            struct_elem_init.Value = (Var_initialization) stack.Pop();
                            stack.Pop(); // remove ":="
                            struct_elem_init.FieldName = stack.PopString(out position);
                            eposition = struct_elem_init.Value.EndPosition;

                            struct_elem_init.StartPosition = position;
                            struct_elem_init.EndPosition = eposition;
                            struct_elem_init.ValidatePosition();
                            struct_elem_init.StartFromEndPoint();

                            stack.Push(struct_elem_init, position);
                            break;
                        }
                        /// <c> <variable> ::= <direct_variable> </c>	126
                    case RuleConstantsST.RULE_VARIABLE:
                        {
                            break;
                        }
                        /// <c> <variable> ::= <symbolic_variable> </c>	127
                    case RuleConstantsST.RULE_VARIABLE2:
                        {
                            break;
                        }
                        /// <c> <symbolic_variable> ::= identifier </c>
                    case RuleConstantsST.RULE_SYMBOLIC_VARIABLE_IDENTIFIER:
                        {
                            Position position;
                            SimpleVarRefrence symbolicVariable_simple =
                                new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position));
                            symbolicVariable_simple.StartPosition = position;
                            symbolicVariable_simple.EndPosition = position;
                            symbolicVariable_simple.ValidatePosition();
                            symbolicVariable_simple.StartFromEndPoint();

                            stack.Push(symbolicVariable_simple, position);
                            break;
                        }
                        /// <c> <symbolic_variable> ::= <multi_element_variable> </c>	129
                    case RuleConstantsST.RULE_SYMBOLIC_VARIABLE:
                        {
                            break;
                        }
                        /// <c> <direct_variable> ::= integerAddress
                    case RuleConstantsST.RULE_DIRECT_VARIABLE_INTEGERADDRESS:
                        {
                            Position position;
                            Integers integers = new Integers(Semantics.Verifier);

                            string IntegerAddres = stack.PopString(out position);
                            string prefix = "";
                            for (int i = 0; i <= IntegerAddres.Length - 1; i++) //bypass first char "%"
                            {
                                if (!Char.IsDigit(IntegerAddres[i]))
                                    prefix = prefix + IntegerAddres[i];
                                else
                                {
                                    string strint = "";
                                    for (int j = i; j <= IntegerAddres.Length - 1; j++)
                                    {
                                        if ((IntegerAddres[j] != '.') && (j != IntegerAddres.Length - 1))
                                            strint = strint + IntegerAddres[j];
                                        else
                                        {
                                            if ((j == IntegerAddres.Length - 1))
                                                strint = strint + IntegerAddres[j];
                                            integers.Add(int.Parse(strint));
                                            strint = "";
                                        }
                                    }
                                    break;
                                }
                            }
                            string locationPrefix = prefix.Substring(1, 1);
                            string sizePrefix = "";
                            if (prefix.Length > 2)
                                sizePrefix = prefix.Substring(2, 1);
                            DirectVarLocation directVarLocation;
                            directVarLocation =
                                (DirectVarLocation) Enum.Parse(typeof (DirectVarLocation), locationPrefix);
                            DirectVarSize directVarSize = DirectVarSize.None;
                            if (sizePrefix != null)
                            {
                                directVarSize =
                                    (DirectVarSize) Enum.Parse(typeof (DirectVarSize), sizePrefix);
                            }
                            DirectVariableName directVariableName =
                                new DirectVariableName(integers, Semantics.Verifier);
                            directVariableName.directVarLocation = directVarLocation;
                            directVariableName.directVarSize = directVarSize;
                            directVariableName.integers = integers;
                            SimpleVarRefrence directVarRefrence =
                                new SimpleVarRefrence(Semantics.Verifier, directVariableName);
                            directVarRefrence.StartPosition = position;
                            directVarRefrence.EndPosition = position;
                            directVarRefrence.ValidatePosition();
                            directVarRefrence.StartFromEndPoint();

                            stack.Push(directVarRefrence, position);
                            break;
                        }
                        /// <c> <multi_element_variable> ::= <array_variable> </c>	143
                    case RuleConstantsST.RULE_MULTI_ELEMENT_VARIABLE:
                        {
                            //Do nothing
                            break;
                        }
                        /// <c> <multi_element_variable> ::= <structured_variable> </c>	144
                    case RuleConstantsST.RULE_MULTI_ELEMENT_VARIABLE2:
                        {
                            //Do nothing
                            break;
                        }
                        /// <c> <array_variable> ::= <subscripted_variable> <subscript_list> </c>	145
                    case RuleConstantsST.RULE_ARRAY_VARIABLE:
                        {
                            Position position;
                            Position eposition;
                            ArrayVarRefrence arrayVarRefrence = new ArrayVarRefrence(Semantics.Verifier);

                            arrayVarRefrence.subScripts = (SubScripts) stack.Pop();
                            ;
                            eposition = arrayVarRefrence.subScripts.EndPosition;
                            arrayVarRefrence.SubscriptedVariableRefrence = (VariableRefrence) stack.Pop();
                            position = arrayVarRefrence.SubscriptedVariableRefrence.StartPosition;
                            arrayVarRefrence.StartPosition = position;
                            arrayVarRefrence.EndPosition = eposition;
                            arrayVarRefrence.ValidatePosition();
                            arrayVarRefrence.StartFromEndPoint();

                            stack.Push(arrayVarRefrence, position);
                            break;
                        }
                        /// <c> <subscripted_variable> ::= <symbolic_variable> </c>	146
                    case RuleConstantsST.RULE_SUBSCRIPTED_VARIABLE:
                        {
                            break;
                        }
                        /// <c> <structured_variable> ::= <symbolic_variable> &#39;.&#39; identifier </c>
                    case RuleConstantsST.RULE_STRUCTURED_VARIABLE_DOT_IDENTIFIER:
                        {
                            Position position;
                            Position eposition;
                            string field = stack.PopString(out eposition);
                            stack.PopString(); // remove "."
                            VariableRefrence recordVariableRefrence = (VariableRefrence) stack.Pop();
                            position = recordVariableRefrence.StartPosition;

                            StructureVarRefrence structure_variable = new StructureVarRefrence(Semantics.Verifier);
                            structure_variable.recordVariableRefrence = recordVariableRefrence;
                            structure_variable.FieldName = field;
                            structure_variable.StartPosition = position;
                            structure_variable.EndPosition = eposition;
                            structure_variable.ValidatePosition();
                            structure_variable.StartFromEndPoint();


                            stack.Push(structure_variable, position);
                            break;
                        }
                        /// <c> <input_declarations> ::= &#39;VAR_INPUT&#39; <input_declarationlist> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_INPUT_DECLARATIONS_VAR_INPUT_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "end_var"
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();

                            stack.PopString(out position); // remove "VAR_INPUT"
                            Var_declarations Var_declarations =
                                new Var_declarations(VariableClass.Input, Semantics.Verifier, false, false,
                                                     var_init_decls);
                            Var_declarations.Declarations = var_init_decls;
                            Var_declarations.StartPosition = position;
                            Var_declarations.EndPosition = eposition;
                            Var_declarations.ValidatePosition();
                            Var_declarations.StartFromEndPoint();

                            stack.Push(Var_declarations, position);
                            break;
                        }
                        /// <c> <input_declarations> ::= &#39;VAR_INPUT NON_RETAIN&#39; <input_declarationlist> &#39;END_VAR&#39; </c>
                    case RuleConstantsST.RULE_INPUT_DECLARATIONS_VAR_INPUT_NON_RETAIN_END_VAR:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "end_var"
                            Var_init_decls var_init_decls = (Var_init_decls) stack.Pop();
                            stack.PopString(); // remove "NON_RETAIN"
                            stack.PopString(out position); // remove "VAR_INPUT"
                            Var_declarations Var_declarations =
                                new Var_declarations(VariableClass.Input, Semantics.Verifier, false, false,
                                                     var_init_decls);
                            Var_declarations.Declarations = var_init_decls;
                            Var_declarations.StartPosition = position;
                            Var_declarations.EndPosition = eposition;
                            Var_declarations.ValidatePosition();
                            Var_declarations.StartFromEndPoint();

                            stack.Push(Var_declarations, position);
                            break;
                        }
                        /// <c> <input_declaration> ::= <var_init_decl> </c>
                    case RuleConstantsST.RULE_INPUT_DECLARATION:
                        {
                            // do nothing
                            break;
                        }
                        /// <c> <input_declaration> ::= <edge_declaration> </c>
                    case RuleConstantsST.RULE_INPUT_DECLARATION2:
                        {
                            // do nothing
                            break;
                        }
                        /// <c> <edge_declaration> ::= <var_list> &#39;:&#39; BOOL &#39;R_EDGE&#39; </c>
                    case RuleConstantsST.RULE_EDGE_DECLARATION_COLON_BOOL_R_EDGE:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "R_Edge"
                            stack.PopString(); // remove "BOOL"
                            stack.PopString(); // remove ":"
                            Var_init_decl var_init_decl = new Var_init_decl(Semantics.Verifier);
                            var_init_decl.var_list = (VarName_List) stack.Pop();
                            position = var_init_decl.var_list.StartPosition;
                            var_init_decl.spec_init = new Spec_init(Semantics.Verifier);
                            Var_Specification_Edge varSpec = new Var_Specification_Edge(Semantics.Verifier);
                            varSpec.edgeType = EdgeType.R_Edge;
                            var_init_decl.spec_init.var_specification = varSpec;
                            var_init_decl.StartPosition = position;
                            var_init_decl.EndPosition = eposition;
                            var_init_decl.ValidatePosition();
                            var_init_decl.StartFromEndPoint();

                            stack.Push(var_init_decl, position);
                            break;
                        }
                        /// <c> <edge_declaration> ::= <var_list> &#39;:&#39; BOOL &#39;F_EDGE&#39; </c>
                    case RuleConstantsST.RULE_EDGE_DECLARATION_COLON_BOOL_F_EDGE:
                        {
                            Position position;
                            Position eposition;
                            stack.PopString(out eposition); // remove "R_Edge"
                            stack.PopString(); // remove "BOOL"
                            stack.PopString(); // remove ":"
                            Var_init_decl var_init_decl = new Var_init_decl(Semantics.Verifier);
                            var_init_decl.var_list = (VarName_List) stack.Pop();
                            position = var_init_decl.var_list.StartPosition;
                            var_init_decl.spec_init = new Spec_init(Semantics.Verifier);
                            Var_Specification_Edge varSpec = new Var_Specification_Edge(Semantics.Verifier);
                            varSpec.edgeType = EdgeType.F_Edge;
                            var_init_decl.spec_init.var_specification = varSpec;
                            var_init_decl.StartPosition = position;
                            var_init_decl.EndPosition = eposition;
                            var_init_decl.ValidatePosition();
                            var_init_decl.StartFromEndPoint();

                            stack.Push(var_init_decl, position);
                            break;
                        }
                        /// <c> <var_init_decl> ::= <var_list> &#39;:&#39; <var_spec_init> </c>
                    case RuleConstantsST.RULE_VAR_INIT_DECL_COLON:
                        {
                            Position position;
                            Position eposition;
                            Var_init_decl var_init_decl = new Var_init_decl(Semantics.Verifier);
                            var_init_decl.spec_init = (Spec_init) stack.Pop();
                            eposition = var_init_decl.spec_init.EndPosition;
                            stack.PopString(); // Remove ":"
                            var_init_decl.var_list = (VarName_List) stack.Pop(out position);
                            position = var_init_decl.var_list.StartPosition;
                            var_init_decl.StartPosition = position;
                            var_init_decl.EndPosition = eposition;
                            var_init_decl.ValidatePosition();
                            var_init_decl.StartFromEndPoint();

                            stack.Push(var_init_decl, position);
                            break;
                        }
                        /// <c> <var_spec_init> ::= <var_specification> </c>
                    case RuleConstantsST.RULE_VAR_SPEC_INIT:
                        {
                            Position position;
                            Position eposition;
                            Spec_init spec_init = new Spec_init(Semantics.Verifier);
                            spec_init.var_specification = (Var_specification) stack.Pop();
                            position = spec_init.var_specification.StartPosition;
                            eposition = spec_init.var_specification.EndPosition;
                            spec_init.StartPosition = position;
                            spec_init.EndPosition = eposition;
                            spec_init.ValidatePosition();
                            spec_init.StartFromEndPoint();

                            stack.Push(spec_init, position);
                            break;
                        }
                        /// <c> <var_spec_init> ::= <var_specification> &#39;:=&#39; <var_initialization> </c>
                    case RuleConstantsST.RULE_VAR_SPEC_INIT_COLONEQ:
                        {
                            Position position;
                            Position eposition;
                            Spec_init spec_init = new Spec_init(Semantics.Verifier);
                            spec_init.var_Initialization = (Var_initialization) stack.Pop();
                            eposition = spec_init.var_Initialization.EndPosition;
                            stack.PopString(); // Remove ":="
                            spec_init.var_specification = (Var_specification) stack.Pop();
                            position = spec_init.var_specification.StartPosition;
                            spec_init.StartPosition = position;
                            spec_init.EndPosition = eposition;
                            spec_init.ValidatePosition();
                            spec_init.StartFromEndPoint();

                            stack.Push(spec_init, position);
                            break;
                        }
                        /// <c> <var_specification> ::= &#39;signed_integer_type_name&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <var_specification> ::= &#39;unsigned_integer_type_name&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <var_specification> ::= &#39;real_type_name&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_REAL_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <var_specification> ::= <date_type_name> </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_DATE_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <var_specification> ::= <bit_string_type_name> </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <var_specification> ::= identifier </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER:
                        {
                            Position position;
                            Var_specification_Simple var_specification =
                                new Var_specification_Simple(Semantics.Verifier);
                            var_specification.Type_name = stack.PopString(out position);
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = position;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_specification> ::= identifier &#39;(&#39; <subrange> &#39;)&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN:
                        {
                            Position position;
                            Position eposition;
                            Var_specification_Subrange var_specification =
                                new Var_specification_Subrange(Semantics.Verifier);
                            stack.PopString(); // Remove ")"
                            var_specification.subRange = (Subrange) stack.Pop(out eposition);
                            stack.PopString(); // Remove "("
                            var_specification.TypeName = stack.PopString(out position);
                            var_specification.StartPosition = position;
                            var_specification.EndPosition = eposition;
                            var_specification.ValidatePosition();
                            var_specification.StartFromEndPoint();

                            stack.Push(var_specification, position);
                            break;
                        }
                        /// <c> <var_specification> ::= &#39;(&#39; <enumerated_values> &#39;)&#39; </c>
                    case RuleConstantsST.RULE_VAR_SPECIFICATION_LPARAN_RPARAN:
                        {
                            throw new Exception("this rule has not been implemented");
                            /*Position position ;
                Position eposition ;
                Var_specification_enumerated var_specification = new Var_specification_enumerated();
                stack.PopString(out eposition); // Remove ")"
                var_specification.enumerated_Values = (Enumerated_Values) stack.Pop(out position);
                stack.PopString(out position); // Remove "("
                var_specification.StartPosition = position;
                var_specification.EndPosition   = eposition;
                var_specification.ValidatePosition();
                var_specification.StartFromEndPoint();

                stack.Push(var_specification,position);*/
                        }
                        /// <c> <type_specification> ::= &#39;signed_integer_type_name&#39; </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <type_specification> ::= &#39;unsigned_integer_type_name&#39; </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <type_specification> ::= <real_type_name> </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_REAL_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <type_specification> ::= &#39;date_type_name&#39; </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_DATE_TYPE_NAME:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <type_specification> ::= <bit_string_type_name> </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <type_specification> ::= identifier </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_IDENTIFIER:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER;
                        }
                        /// <c> <type_specification> ::= identifier &#39;(&#39; <subrange> &#39;)&#39; </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN;
                        }
                        /// <c> <type_specification> ::= &#39;(&#39; <enumerated_values> &#39;)&#39; </c>
                    case RuleConstantsST.RULE_TYPE_SPECIFICATION_LPARAN_RPARAN:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPECIFICATION_LPARAN_RPARAN;
                        }
                        /// <c> <type_spec_init> ::= <type_specification> </c>
                    case RuleConstantsST.RULE_TYPE_SPEC_INIT:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPEC_INIT;
                        }
                        /// <c> <type_spec_init> ::= <type_specification> &#39;:=&#39; <type_initialization> </c>
                    case RuleConstantsST.RULE_TYPE_SPEC_INIT_COLONEQ:
                        {
                            goto case RuleConstantsST.RULE_VAR_SPEC_INIT_COLONEQ;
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