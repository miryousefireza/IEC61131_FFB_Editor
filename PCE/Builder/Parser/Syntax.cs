using System;
using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using Enum=System.Enum;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.Builder.Parser.ParseElements.CFF;
using DXS.PCE.Builder.Parser.Semantic;

namespace DXS.PCE.Builder.Parser
{
    public enum CompileLanguageTypeEnum
    {
        ST,
        IL,
        CFF,
        None,
    }

    
    public class Semantics
    {
        private CompileLanguageTypeEnum compileLanguageType = CompileLanguageTypeEnum.ST;
        private static Verifier verifier;
        public static Verifier Verifier
        {
            get
            {
                return verifier;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        public Semantics(Verifier pVerifier)
        {
            verifier = pVerifier;
        }

        public CompileLanguageTypeEnum CompileLanguageType
        {
            get { return compileLanguageType; }
            set { compileLanguageType = value; }
        }

        /// <summary>
        /// This property is used to identify that compiling language is either ST or IL
        /// </summary>
        public static ANY_INTLiteral GetAnyIntValue(string anyIntText)
        {
            // ULINT from                          0 to 18,446,744,073,709,551,615
            // LINT  from -9,223,372,036,854,775,808 to  9,223,372,036,854,775,807
            // UDINT from                          0 to              4,294,967,295
            // DINT  from             -2,147,483,648 to              2,147,483,647
            // UINT  from                          0 to                     65,535
            // INT   from                     -32768 to                     32,767
            // USINT from                          0 to                        255
            // SINT  from                       -128 to                        127

            Decimal tmpValue = Decimal.Parse(anyIntText);
            ANY_INTLiteral result;
            if ((tmpValue > 18446744073709551615) || (tmpValue < -9223372036854775808))
            {
                return null;
                //result = new ANY_INTLiteral(this.verifier);
                //result.ANYINT_Value = tmpValue;
            }
            else if ((tmpValue > 9223372036854775807))
            {
                result = new ULINTLiteral((ulong) tmpValue, verifier);
//				return "ULINT";
            }
            else if ((tmpValue > 4294967295) || (tmpValue < -2147483648))
            {
                result = new LINTLiteral((long) tmpValue, verifier);
//				return "LINT";
            }
            else if ((tmpValue > 2147483647))
            {
                result = new UDINTLiteral((uint) tmpValue, verifier);
                ///return "UDINT";
            }
            else if ((tmpValue > 65535) || (tmpValue < -32768))
            {
                result = new DINTLiteral((int) tmpValue, verifier);
                //return "DINT";
            }
            else if ((tmpValue > 32767))
            {
                result = new UINTLiteral((ushort) tmpValue, verifier);
//				return "UINT";
            }
            else if ((tmpValue > 255) || (tmpValue < -128))
            {
                result = new INTLiteral((short) tmpValue, verifier);
//				return "INT";
            }
            else if ((tmpValue > 127))
            {
                result = new USINTLiteral((byte) tmpValue, verifier);
//				return "USINT";
            }
            else
            {
                result = new SINTLiteral((sbyte) tmpValue, verifier);
//				return "SINT";
            }
            return result;
        }

        public static string RemoveCoutes(string value)
        {
            string result = value;
            if (value.Length < 2)
                return value;
            if (result.Substring(0, 1) == "\'" || result.Substring(0, 1) == "\"")
                result = result.Remove(0, 1);
            if (result.Substring(result.Length - 1, 1) == "\'" || result.Substring(result.Length - 1, 1) == "\"")
                result = result.Remove(result.Length - 1, 1);
            return result;
        }

        /// <summary>
        /// This method is being used to Apply Secmantics to stack
        /// When this method is called, we know that top of stack is matched to the right hand side of one grammer rule,
        /// So by calling this method, the top of stack that matchs with that rule will be replaced with the left hand side of the rule 
        /// </summary>
        /// <param name="production"></param>
        /// <param name="stack"></param>
        public void Apply(Verifier pVerifier,Rule production, SyntaxStack stack)
        {
            try
            {
                verifier = pVerifier;
                switch (CompileLanguageType)
                {
                    case CompileLanguageTypeEnum.ST:
                        {
                            #region ST

                            SemanticsST.Apply(production, stack);
                        } // ST end

                        #endregion ST

                        break;
                    case CompileLanguageTypeEnum.IL:
                        {
                            #region IL

                            SemanticsIL.Apply(production, stack);

                            #endregion IL

                            break;
                        }
                    case CompileLanguageTypeEnum.CFF:

                        #region CFF

                        SemanticsCFF.Apply(production, stack);
                        break;

                        #endregion CFF
                }
                /*			switch ((RuleConstants)production.m_ID)
							{   /// <c> <Program> ::= <program_declaration> </c>= 0
				   case RuleConstants.RULE_PROGRAM:
									{
										Position position = new Position();
					   Position eposition = new Position();
					   Module module = new Module();
										module.POU = (BasePOU)stack.Pop(out position);
										module.StartPosition = position;
										module.EndPosition   = eposition;
										module.ValidatePosition();
										module.StartFromEndPoint();
					
										stack.Push(module,position);
										break;
									}  
				   /// <c> <Program> ::= <function_block_declaration> </c>= 1
								case RuleConstants.RULE_PROGRAM2:
									{
										break;
									}

							}*/
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        

    }
}