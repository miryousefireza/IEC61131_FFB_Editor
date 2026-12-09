internal enum SymbolConstants : int
{
    /// <c> (EOF) </c>
    SYMBOL_EOF = 0,
    /// <c> (Error) </c>
    SYMBOL_ERROR = 1,
    /// <c> (Whitespace) </c>
    SYMBOL_WHITESPACE = 2,
    /// <c> &#39;-&#39; </c>
    SYMBOL_MINUS = 3,
    /// <c> &#39;--&#39; </c>
    SYMBOL_MINUSMINUS = 4,
    /// <c> &#39;!&#39; </c>
    SYMBOL_EXCLAM = 5,
    /// <c> &#39;!=&#39; </c>
    SYMBOL_EXCLAMEQ = 6,
    /// <c> &#39;%&#39; </c>
    SYMBOL_PERCENT = 7,
    /// <c> &#39;%=&#39; </c>
    SYMBOL_PERCENTEQ = 8,
    /// <c> &#39;&#38;&#39; </c>
    SYMBOL_AMP = 9,
    /// <c> &#39;&#38;&#38;&#39; </c>
    SYMBOL_AMPAMP = 10,
    /// <c> &#39;&#38;=&#39; </c>
    SYMBOL_AMPEQ = 11,
    /// <c> &#39;(&#39; </c>
    SYMBOL_LPARAN = 12,
    /// <c> &#39;)&#39; </c>
    SYMBOL_RPARAN = 13,
    /// <c> &#39;*&#39; </c>
    SYMBOL_TIMES = 14,
    /// <c> &#39;*=&#39; </c>
    SYMBOL_TIMESEQ = 15,
    /// <c> &#39;,&#39; </c>
    SYMBOL_COMMA = 16,
    /// <c> &#39;.&#39; </c>
    SYMBOL_DOT = 17,
    /// <c> &#39;/&#39; </c>
    SYMBOL_DIV = 18,
    /// <c> &#39;/=&#39; </c>
    SYMBOL_DIVEQ = 19,
    /// <c> &#39;:&#39; </c>
    SYMBOL_COLON = 20,
    /// <c> &#39;;&#39; </c>
    SYMBOL_SEMI = 21,
    /// <c> &#39;?&#39; </c>
    SYMBOL_QUESTION = 22,
    /// <c> &#39;[&#39; </c>
    SYMBOL_LBRACKET = 23,
    /// <c> &#39;]&#39; </c>
    SYMBOL_RBRACKET = 24,
    /// <c> &#39;^&#39; </c>
    SYMBOL_CARET = 25,
    /// <c> &#39;^=&#39; </c>
    SYMBOL_CARETEQ = 26,
    /// <c> &#39;{&#39; </c>
    SYMBOL_LBRACE = 27,
    /// <c> &#39;|&#39; </c>
    SYMBOL_PIPE = 28,
    /// <c> &#39;||&#39; </c>
    SYMBOL_PIPEPIPE = 29,
    /// <c> &#39;|=&#39; </c>
    SYMBOL_PIPEEQ = 30,
    /// <c> &#39;}&#39; </c>
    SYMBOL_RBRACE = 31,
    /// <c> &#39;~&#39; </c>
    SYMBOL_TILDE = 32,
    /// <c> &#39;+&#39; </c>
    SYMBOL_PLUS = 33,
    /// <c> &#39;++&#39; </c>
    SYMBOL_PLUSPLUS = 34,
    /// <c> &#39;+=&#39; </c>
    SYMBOL_PLUSEQ = 35,
    /// <c> &#39;<&#39; </c>
    SYMBOL_LT = 36,
    /// <c> &#39;<<&#39; </c>
    SYMBOL_LTLT = 37,
    /// <c> &#39;<<=&#39; </c>
    SYMBOL_LTLTEQ = 38,
    /// <c> &#39;<=&#39; </c>
    SYMBOL_LTEQ = 39,
    /// <c> &#39;=&#39; </c>
    SYMBOL_EQ = 40,
    /// <c> &#39;-=&#39; </c>
    SYMBOL_MINUSEQ = 41,
    /// <c> &#39;==&#39; </c>
    SYMBOL_EQEQ = 42,
    /// <c> &#39;>&#39; </c>
    SYMBOL_GT = 43,
    /// <c> &#39;->&#39; </c>
    SYMBOL_MINUSGT = 44,
    /// <c> &#39;>=&#39; </c>
    SYMBOL_GTEQ = 45,
    /// <c> &#39;>>&#39; </c>
    SYMBOL_GTGT = 46,
    /// <c> &#39;>>=&#39; </c>
    SYMBOL_GTGTEQ = 47,
    /// <c> abstract </c>
    SYMBOL_ABSTRACT = 48,
    /// <c> add </c>
    SYMBOL_ADD = 49,
    /// <c> as </c>
    SYMBOL_AS = 50,
    /// <c> assembly </c>
    SYMBOL_ASSEMBLY = 51,
    /// <c> base </c>
    SYMBOL_BASE = 52,
    /// <c> bool </c>
    SYMBOL_BOOL = 53,
    /// <c> break </c>
    SYMBOL_BREAK = 54,
    /// <c> byte </c>
    SYMBOL_BYTE = 55,
    /// <c> case </c>
    SYMBOL_CASE = 56,
    /// <c> catch </c>
    SYMBOL_CATCH = 57,
    /// <c> char </c>
    SYMBOL_CHAR = 58,
    /// <c> CharLiteral </c>
    SYMBOL_CHARLITERAL = 59,
    /// <c> checked </c>
    SYMBOL_CHECKED = 60,
    /// <c> class </c>
    SYMBOL_CLASS = 61,
    /// <c> const </c>
    SYMBOL_CONST = 62,
    /// <c> continue </c>
    SYMBOL_CONTINUE = 63,
    /// <c> decimal </c>
    SYMBOL_DECIMAL = 64,
    /// <c> DecLiteral </c>
    SYMBOL_DECLITERAL = 65,
    /// <c> default </c>
    SYMBOL_DEFAULT = 66,
    /// <c> delegate </c>
    SYMBOL_DELEGATE = 67,
    /// <c> do </c>
    SYMBOL_DO = 68,
    /// <c> double </c>
    SYMBOL_DOUBLE = 69,
    /// <c> else </c>
    SYMBOL_ELSE = 70,
    /// <c> enum </c>
    SYMBOL_ENUM = 71,
    /// <c> event </c>
    SYMBOL_EVENT = 72,
    /// <c> explicit </c>
    SYMBOL_EXPLICIT = 73,
    /// <c> extern </c>
    SYMBOL_EXTERN = 74,
    /// <c> false </c>
    SYMBOL_FALSE = 75,
    /// <c> field </c>
    SYMBOL_FIELD = 76,
    /// <c> finally </c>
    SYMBOL_FINALLY = 77,
    /// <c> fixed </c>
    SYMBOL_FIXED = 78,
    /// <c> float </c>
    SYMBOL_FLOAT = 79,
    /// <c> for </c>
    SYMBOL_FOR = 80,
    /// <c> foreach </c>
    SYMBOL_FOREACH = 81,
    /// <c> get </c>
    SYMBOL_GET = 82,
    /// <c> goto </c>
    SYMBOL_GOTO = 83,
    /// <c> HexLiteral </c>
    SYMBOL_HEXLITERAL = 84,
    /// <c> Identifier </c>
    SYMBOL_IDENTIFIER = 85,
    /// <c> if </c>
    SYMBOL_IF = 86,
    /// <c> implicit </c>
    SYMBOL_IMPLICIT = 87,
    /// <c> in </c>
    SYMBOL_IN = 88,
    /// <c> int </c>
    SYMBOL_INT = 89,
    /// <c> interface </c>
    SYMBOL_INTERFACE = 90,
    /// <c> internal </c>
    SYMBOL_INTERNAL = 91,
    /// <c> is </c>
    SYMBOL_IS = 92,
    /// <c> lock </c>
    SYMBOL_LOCK = 93,
    /// <c> long </c>
    SYMBOL_LONG = 94,
    /// <c> method </c>
    SYMBOL_METHOD = 95,
    /// <c> module </c>
    SYMBOL_MODULE = 96,
    /// <c> namespace </c>
    SYMBOL_NAMESPACE = 97,
    /// <c> new </c>
    SYMBOL_NEW = 98,
    /// <c> null </c>
    SYMBOL_NULL = 99,
    /// <c> object </c>
    SYMBOL_OBJECT = 100,
    /// <c> operator </c>
    SYMBOL_OPERATOR = 101,
    /// <c> out </c>
    SYMBOL_OUT = 102,
    /// <c> override </c>
    SYMBOL_OVERRIDE = 103,
    /// <c> param </c>
    SYMBOL_PARAM = 104,
    /// <c> params </c>
    SYMBOL_PARAMS = 105,
    /// <c> private </c>
    SYMBOL_PRIVATE = 106,
    /// <c> property </c>
    SYMBOL_PROPERTY = 107,
    /// <c> protected </c>
    SYMBOL_PROTECTED = 108,
    /// <c> public </c>
    SYMBOL_PUBLIC = 109,
    /// <c> readonly </c>
    SYMBOL_READONLY = 110,
    /// <c> RealLiteral </c>
    SYMBOL_REALLITERAL = 111,
    /// <c> ref </c>
    SYMBOL_REF = 112,
    /// <c> remove </c>
    SYMBOL_REMOVE = 113,
    /// <c> return </c>
    SYMBOL_RETURN = 114,
    /// <c> sbyte </c>
    SYMBOL_SBYTE = 115,
    /// <c> sealed </c>
    SYMBOL_SEALED = 116,
    /// <c> set </c>
    SYMBOL_SET = 117,
    /// <c> short </c>
    SYMBOL_SHORT = 118,
    /// <c> sizeof </c>
    SYMBOL_SIZEOF = 119,
    /// <c> stackalloc </c>
    SYMBOL_STACKALLOC = 120,
    /// <c> static </c>
    SYMBOL_STATIC = 121,
    /// <c> string </c>
    SYMBOL_STRING = 122,
    /// <c> StringLiteral </c>
    SYMBOL_STRINGLITERAL = 123,
    /// <c> struct </c>
    SYMBOL_STRUCT = 124,
    /// <c> switch </c>
    SYMBOL_SWITCH = 125,
    /// <c> this </c>
    SYMBOL_THIS = 126,
    /// <c> throw </c>
    SYMBOL_THROW = 127,
    /// <c> true </c>
    SYMBOL_TRUE = 128,
    /// <c> try </c>
    SYMBOL_TRY = 129,
    /// <c> type </c>
    SYMBOL_TYPE = 130,
    /// <c> typeof </c>
    SYMBOL_TYPEOF = 131,
    /// <c> uint </c>
    SYMBOL_UINT = 132,
    /// <c> ulong </c>
    SYMBOL_ULONG = 133,
    /// <c> unchecked </c>
    SYMBOL_UNCHECKED = 134,
    /// <c> unsafe </c>
    SYMBOL_UNSAFE = 135,
    /// <c> ushort </c>
    SYMBOL_USHORT = 136,
    /// <c> using </c>
    SYMBOL_USING = 137,
    /// <c> virtual </c>
    SYMBOL_VIRTUAL = 138,
    /// <c> void </c>
    SYMBOL_VOID = 139,
    /// <c> volatile </c>
    SYMBOL_VOLATILE = 140,
    /// <c> while </c>
    SYMBOL_WHILE = 141,
    /// <c> <Accessor Dec> </c>
    SYMBOL_ACCESSORDEC = 142,
    /// <c> <Add Exp> </c>
    SYMBOL_ADDEXP = 143,
    /// <c> <And Exp> </c>
    SYMBOL_ANDEXP = 144,
    /// <c> <Arg List> </c>
    SYMBOL_ARGLIST = 145,
    /// <c> <Arg List Opt> </c>
    SYMBOL_ARGLISTOPT = 146,
    /// <c> <Argument> </c>
    SYMBOL_ARGUMENT = 147,
    /// <c> <Array Initializer> </c>
    SYMBOL_ARRAYINITIALIZER = 148,
    /// <c> <Array Initializer Opt> </c>
    SYMBOL_ARRAYINITIALIZEROPT = 149,
    /// <c> <Assign Tail> </c>
    SYMBOL_ASSIGNTAIL = 150,
    /// <c> <Attrib List> </c>
    SYMBOL_ATTRIBLIST = 151,
    /// <c> <Attrib Opt> </c>
    SYMBOL_ATTRIBOPT = 152,
    /// <c> <Attrib Section> </c>
    SYMBOL_ATTRIBSECTION = 153,
    /// <c> <Attrib Target Spec Opt> </c>
    SYMBOL_ATTRIBTARGETSPECOPT = 154,
    /// <c> <Attribute> </c>
    SYMBOL_ATTRIBUTE = 155,
    /// <c> <Base Type> </c>
    SYMBOL_BASETYPE = 156,
    /// <c> <Block> </c>
    SYMBOL_BLOCK = 157,
    /// <c> <Block or Semi> </c>
    SYMBOL_BLOCKORSEMI = 158,
    /// <c> <Catch Clause> </c>
    SYMBOL_CATCHCLAUSE = 159,
    /// <c> <Catch Clauses> </c>
    SYMBOL_CATCHCLAUSES = 160,
    /// <c> <Class Base List> </c>
    SYMBOL_CLASSBASELIST = 161,
    /// <c> <Class Base Opt> </c>
    SYMBOL_CLASSBASEOPT = 162,
    /// <c> <Class Decl> </c>
    SYMBOL_CLASSDECL = 163,
    /// <c> <Class Item> </c>
    SYMBOL_CLASSITEM = 164,
    /// <c> <Class Item Decs Opt> </c>
    SYMBOL_CLASSITEMDECSOPT = 165,
    /// <c> <Compare Exp> </c>
    SYMBOL_COMPAREEXP = 166,
    /// <c> <Compilation Unit> </c>
    SYMBOL_COMPILATIONUNIT = 167,
    /// <c> <Conditional Exp> </c>
    SYMBOL_CONDITIONALEXP = 168,
    /// <c> <Constant Dec> </c>
    SYMBOL_CONSTANTDEC = 169,
    /// <c> <Constant Declarator> </c>
    SYMBOL_CONSTANTDECLARATOR = 170,
    /// <c> <Constant Declarators> </c>
    SYMBOL_CONSTANTDECLARATORS = 171,
    /// <c> <Constructor Dec> </c>
    SYMBOL_CONSTRUCTORDEC = 172,
    /// <c> <Constructor Declarator> </c>
    SYMBOL_CONSTRUCTORDECLARATOR = 173,
    /// <c> <Constructor Init> </c>
    SYMBOL_CONSTRUCTORINIT = 174,
    /// <c> <Constructor Init Opt> </c>
    SYMBOL_CONSTRUCTORINITOPT = 175,
    /// <c> <Conversion Operator Decl> </c>
    SYMBOL_CONVERSIONOPERATORDECL = 176,
    /// <c> <Delegate Decl> </c>
    SYMBOL_DELEGATEDECL = 177,
    /// <c> <Destructor Dec> </c>
    SYMBOL_DESTRUCTORDEC = 178,
    /// <c> <Dim Separators> </c>
    SYMBOL_DIMSEPARATORS = 179,
    /// <c> <Enum Base Opt> </c>
    SYMBOL_ENUMBASEOPT = 180,
    /// <c> <Enum Body> </c>
    SYMBOL_ENUMBODY = 181,
    /// <c> <Enum Decl> </c>
    SYMBOL_ENUMDECL = 182,
    /// <c> <Enum Item Dec> </c>
    SYMBOL_ENUMITEMDEC = 183,
    /// <c> <Enum Item Decs> </c>
    SYMBOL_ENUMITEMDECS = 184,
    /// <c> <Enum Item Decs Opt> </c>
    SYMBOL_ENUMITEMDECSOPT = 185,
    /// <c> <Equality Exp> </c>
    SYMBOL_EQUALITYEXP = 186,
    /// <c> <Event Accessor Decs> </c>
    SYMBOL_EVENTACCESSORDECS = 187,
    /// <c> <Event Dec> </c>
    SYMBOL_EVENTDEC = 188,
    /// <c> <Expression> </c>
    SYMBOL_EXPRESSION = 189,
    /// <c> <Expression List> </c>
    SYMBOL_EXPRESSIONLIST = 190,
    /// <c> <Expression Opt> </c>
    SYMBOL_EXPRESSIONOPT = 191,
    /// <c> <Field Dec> </c>
    SYMBOL_FIELDDEC = 192,
    /// <c> <Finally Clause Opt> </c>
    SYMBOL_FINALLYCLAUSEOPT = 193,
    /// <c> <Fixed Ptr Dec> </c>
    SYMBOL_FIXEDPTRDEC = 194,
    /// <c> <Fixed Ptr Decs> </c>
    SYMBOL_FIXEDPTRDECS = 195,
    /// <c> <For Condition Opt> </c>
    SYMBOL_FORCONDITIONOPT = 196,
    /// <c> <For Init Opt> </c>
    SYMBOL_FORINITOPT = 197,
    /// <c> <For Iterator Opt> </c>
    SYMBOL_FORITERATOROPT = 198,
    /// <c> <Name Param> </c>
    SYMBOL_FORMALPARAM = 199,
    /// <c> <Name Param List> </c>
    SYMBOL_FORMALPARAMLIST = 200,
    /// <c> <Name Param List Opt> </c>
    SYMBOL_FORMALPARAMLISTOPT = 201,
    /// <c> <Indexer Dec> </c>
    SYMBOL_INDEXERDEC = 202,
    /// <c> <Indexer This> </c>
    SYMBOL_INDEXERTHIS = 203,
    /// <c> <Integral Type> </c>
    SYMBOL_INTEGRALTYPE = 204,
    /// <c> <Interface Accessors> </c>
    SYMBOL_INTERFACEACCESSORS = 205,
    /// <c> <Interface Base Opt> </c>
    SYMBOL_INTERFACEBASEOPT = 206,
    /// <c> <Interface Decl> </c>
    SYMBOL_INTERFACEDECL = 207,
    /// <c> <Interface Empty Body> </c>
    SYMBOL_INTERFACEEMPTYBODY = 208,
    /// <c> <Interface Event Dec> </c>
    SYMBOL_INTERFACEEVENTDEC = 209,
    /// <c> <Interface Indexer Dec> </c>
    SYMBOL_INTERFACEINDEXERDEC = 210,
    /// <c> <Interface Item Dec> </c>
    SYMBOL_INTERFACEITEMDEC = 211,
    /// <c> <Interface Item Decs Opt> </c>
    SYMBOL_INTERFACEITEMDECSOPT = 212,
    /// <c> <Interface Method Dec> </c>
    SYMBOL_INTERFACEMETHODDEC = 213,
    /// <c> <Interface Property Dec> </c>
    SYMBOL_INTERFACEPROPERTYDEC = 214,
    /// <c> <Literal> </c>
    SYMBOL_LITERAL = 215,
    /// <c> <Local Var Decl> </c>
    SYMBOL_LOCALVARDECL = 216,
    /// <c> <Logical And Exp> </c>
    SYMBOL_LOGICALANDEXP = 217,
    /// <c> <Logical Or Exp> </c>
    SYMBOL_LOGICALOREXP = 218,
    /// <c> <Logical Xor Exp> </c>
    SYMBOL_LOGICALXOREXP = 219,
    /// <c> <Method> </c>
    SYMBOL_METHOD2 = 220,
    /// <c> <Method Dec> </c>
    SYMBOL_METHODDEC = 221,
    /// <c> <Methods Opt> </c>
    SYMBOL_METHODSOPT = 222,
    /// <c> <Mod Opt> </c>
    SYMBOL_MODOPT = 223,
    /// <c> <Modifier> </c>
    SYMBOL_MODIFIER = 224,
    /// <c> <Mult Exp> </c>
    SYMBOL_MULTEXP = 225,
    /// <c> <Namespace Dec> </c>
    SYMBOL_NAMESPACEDEC = 226,
    /// <c> <Namespace Item> </c>
    SYMBOL_NAMESPACEITEM = 227,
    /// <c> <Namespace Item Decl> </c>
    SYMBOL_NAMESPACEITEMDECL = 228,
    /// <c> <Namespace Item Opt> </c>
    SYMBOL_NAMESPACEITEMOPT = 229,
    /// <c> <New Opt> </c>
    SYMBOL_NEWOPT = 230,
    /// <c> <Non Array Creation Exp> </c>
    SYMBOL_NONARRAYCREATIONEXP = 231,
    /// <c> <Non Array Type> </c>
    SYMBOL_NONARRAYTYPE = 232,
    /// <c> <Normal Stm> </c>
    SYMBOL_NORMALSTM = 233,
    /// <c> <Operator Dec> </c>
    SYMBOL_OPERATORDEC = 234,
    /// <c> <Or Exp> </c>
    SYMBOL_OREXP = 235,
    /// <c> <Other Type> </c>
    SYMBOL_OTHERTYPE = 236,
    /// <c> <Overload Op> </c>
    SYMBOL_OVERLOADOP = 237,
    /// <c> <Overload Operator Decl> </c>
    SYMBOL_OVERLOADOPERATORDECL = 238,
    /// <c> <Pointer Opt> </c>
    SYMBOL_POINTEROPT = 239,
    /// <c> <Primary> </c>
    SYMBOL_PRIMARY = 240,
    /// <c> <Primary Array Creation Exp> </c>
    SYMBOL_PRIMARYARRAYCREATIONEXP = 241,
    /// <c> <Primary Exp> </c>
    SYMBOL_PRIMARYEXP = 242,
    /// <c> <Primary Method> </c>
    SYMBOL_PRIMARYMETHOD = 243,
    /// <c> <Property Dec> </c>
    SYMBOL_PROPERTYDEC = 244,
    /// <c> <Qualified ID> </c>
    SYMBOL_QUALIFIEDID = 245,
    /// <c> <Rank Specifier> </c>
    SYMBOL_RANKSPECIFIER = 246,
    /// <c> <Rank Specifiers> </c>
    SYMBOL_RANKSPECIFIERS = 247,
    /// <c> <Rank Specifiers Opt> </c>
    SYMBOL_RANKSPECIFIERSOPT = 248,
    /// <c> <Resource> </c>
    SYMBOL_RESOURCE = 249,
    /// <c> <Semicolon Opt> </c>
    SYMBOL_SEMICOLONOPT = 250,
    /// <c> <Shift Exp> </c>
    SYMBOL_SHIFTEXP = 251,
    /// <c> <Statement> </c>
    SYMBOL_STATEMENT = 252,
    /// <c> <Statement Exp> </c>
    SYMBOL_STATEMENTEXP = 253,
    /// <c> <Statement Exp List> </c>
    SYMBOL_STATEMENTEXPLIST = 254,
    /// <c> <Stm List> </c>
    SYMBOL_STMLIST = 255,
    /// <c> <Struct Decl> </c>
    SYMBOL_STRUCTDECL = 256,
    /// <c> <Switch Label> </c>
    SYMBOL_SWITCHLABEL = 257,
    /// <c> <Switch Labels> </c>
    SYMBOL_SWITCHLABELS = 258,
    /// <c> <Switch Section> </c>
    SYMBOL_SWITCHSECTION = 259,
    /// <c> <Switch Sections Opt> </c>
    SYMBOL_SWITCHSECTIONSOPT = 260,
    /// <c> <Then Stm> </c>
    SYMBOL_THENSTM = 261,
    /// <c> <Type> </c>
    SYMBOL_TYPE2 = 262,
    /// <c> <Type Decl> </c>
    SYMBOL_TYPEDECL = 263,
    /// <c> <Unary Exp> </c>
    SYMBOL_UNARYEXP = 264,
    /// <c> <Using Directive> </c>
    SYMBOL_USINGDIRECTIVE = 265,
    /// <c> <Using Directives Opt> </c>
    SYMBOL_USINGDIRECTIVESOPT = 266,
    /// <c> <Variable Declarator> </c>
    SYMBOL_VARIABLEDECLARATOR = 267,
    /// <c> <Variable Decs> </c>
    SYMBOL_VARIABLEDECS = 268,
    /// <c> <Variable Initializer> </c>
    SYMBOL_VARIABLEINITIALIZER = 269,
    /// <c> <Variable Initializer List> </c>
    SYMBOL_VARIABLEINITIALIZERLIST = 270,
    /// <c> <Variable Initializer List Opt> </c>
    SYMBOL_VARIABLEINITIALIZERLISTOPT = 271
} ;

internal enum RuleConstants : int
{
    /// <c> <Block or Semi> ::= <Block> </c>
    RULE_BLOCKORSEMI = 0,
    /// <c> <Block or Semi> ::= &#39;;&#39; </c>
    RULE_BLOCKORSEMI_SEMI = 1,
    /// <c> <Qualified ID> ::= <Qualified ID> &#39;.&#39; Identifier </c>
    RULE_QUALIFIEDID_DOT_IDENTIFIER = 2,
    /// <c> <Qualified ID> ::= Identifier </c>
    RULE_QUALIFIEDID_IDENTIFIER = 3,
    /// <c> <Semicolon Opt> ::= &#39;;&#39; </c>
    RULE_SEMICOLONOPT_SEMI = 4,
    /// <c> <Semicolon Opt> ::=  </c>
    RULE_SEMICOLONOPT = 5,
    /// <c> <Literal> ::= true </c>
    RULE_LITERAL_TRUE = 6,
    /// <c> <Literal> ::= false </c>
    RULE_LITERAL_FALSE = 7,
    /// <c> <Literal> ::= DecLiteral </c>
    RULE_LITERAL_DECLITERAL = 8,
    /// <c> <Literal> ::= HexLiteral </c>
    RULE_LITERAL_HEXLITERAL = 9,
    /// <c> <Literal> ::= RealLiteral </c>
    RULE_LITERAL_REALLITERAL = 10,
    /// <c> <Literal> ::= CharLiteral </c>
    RULE_LITERAL_CHARLITERAL = 11,
    /// <c> <Literal> ::= StringLiteral </c>
    RULE_LITERAL_STRINGLITERAL = 12,
    /// <c> <Literal> ::= null </c>
    RULE_LITERAL_NULL = 13,
    /// <c> <Type> ::= <Non Array Type> </c>
    RULE_TYPE = 14,
    /// <c> <Type> ::= <Non Array Type> &#39;*&#39; </c>
    RULE_TYPE_TIMES = 15,
    /// <c> <Type> ::= <Non Array Type> <Rank Specifiers> </c>
    RULE_TYPE2 = 16,
    /// <c> <Type> ::= <Non Array Type> <Rank Specifiers> &#39;*&#39; </c>
    RULE_TYPE_TIMES2 = 17,
    /// <c> <Pointer Opt> ::= &#39;*&#39; </c>
    RULE_POINTEROPT_TIMES = 18,
    /// <c> <Pointer Opt> ::=  </c>
    RULE_POINTEROPT = 19,
    /// <c> <Non Array Type> ::= <Other Type> </c>
    RULE_NONARRAYTYPE = 20,
    /// <c> <Non Array Type> ::= <Integral Type> </c>
    RULE_NONARRAYTYPE2 = 21,
    /// <c> <Non Array Type> ::= <Qualified ID> </c>
    RULE_NONARRAYTYPE3 = 22,
    /// <c> <Base Type> ::= <Other Type> </c>
    RULE_BASETYPE = 23,
    /// <c> <Base Type> ::= <Integral Type> </c>
    RULE_BASETYPE2 = 24,
    /// <c> <Other Type> ::= float </c>
    RULE_OTHERTYPE_FLOAT = 25,
    /// <c> <Other Type> ::= double </c>
    RULE_OTHERTYPE_DOUBLE = 26,
    /// <c> <Other Type> ::= decimal </c>
    RULE_OTHERTYPE_DECIMAL = 27,
    /// <c> <Other Type> ::= bool </c>
    RULE_OTHERTYPE_BOOL = 28,
    /// <c> <Other Type> ::= void </c>
    RULE_OTHERTYPE_VOID = 29,
    /// <c> <Other Type> ::= object </c>
    RULE_OTHERTYPE_OBJECT = 30,
    /// <c> <Other Type> ::= string </c>
    RULE_OTHERTYPE_STRING = 31,
    /// <c> <Integral Type> ::= sbyte </c>
    RULE_INTEGRALTYPE_SBYTE = 32,
    /// <c> <Integral Type> ::= byte </c>
    RULE_INTEGRALTYPE_BYTE = 33,
    /// <c> <Integral Type> ::= short </c>
    RULE_INTEGRALTYPE_SHORT = 34,
    /// <c> <Integral Type> ::= ushort </c>
    RULE_INTEGRALTYPE_USHORT = 35,
    /// <c> <Integral Type> ::= int </c>
    RULE_INTEGRALTYPE_INT = 36,
    /// <c> <Integral Type> ::= uint </c>
    RULE_INTEGRALTYPE_UINT = 37,
    /// <c> <Integral Type> ::= long </c>
    RULE_INTEGRALTYPE_LONG = 38,
    /// <c> <Integral Type> ::= ulong </c>
    RULE_INTEGRALTYPE_ULONG = 39,
    /// <c> <Integral Type> ::= char </c>
    RULE_INTEGRALTYPE_CHAR = 40,
    /// <c> <Rank Specifiers Opt> ::= <Rank Specifiers Opt> <Rank Specifier> </c>
    RULE_RANKSPECIFIERSOPT = 41,
    /// <c> <Rank Specifiers Opt> ::=  </c>
    RULE_RANKSPECIFIERSOPT2 = 42,
    /// <c> <Rank Specifiers> ::= <Rank Specifiers> <Rank Specifier> </c>
    RULE_RANKSPECIFIERS = 43,
    /// <c> <Rank Specifiers> ::= <Rank Specifier> </c>
    RULE_RANKSPECIFIERS2 = 44,
    /// <c> <Rank Specifier> ::= &#39;[&#39; <Dim Separators> &#39;]&#39; </c>
    RULE_RANKSPECIFIER_LBRACKET_RBRACKET = 45,
    /// <c> <Dim Separators> ::= <Dim Separators> &#39;,&#39; </c>
    RULE_DIMSEPARATORS_COMMA = 46,
    /// <c> <Dim Separators> ::=  </c>
    RULE_DIMSEPARATORS = 47,
    /// <c> <Expression Opt> ::= <Expression> </c>
    RULE_EXPRESSIONOPT = 48,
    /// <c> <Expression Opt> ::=  </c>
    RULE_EXPRESSIONOPT2 = 49,
    /// <c> <Expression List> ::= <Expression> </c>
    RULE_EXPRESSIONLIST = 50,
    /// <c> <Expression List> ::= <Expression> &#39;,&#39; <Expression List> </c>
    RULE_EXPRESSIONLIST_COMMA = 51,
    /// <c> <Expression> ::= <Conditional Exp> &#39;=&#39; <Expression> </c>
    RULE_EXPRESSION_EQ = 52,
    /// <c> <Expression> ::= <Conditional Exp> &#39;+=&#39; <Expression> </c>
    RULE_EXPRESSION_PLUSEQ = 53,
    /// <c> <Expression> ::= <Conditional Exp> &#39;-=&#39; <Expression> </c>
    RULE_EXPRESSION_MINUSEQ = 54,
    /// <c> <Expression> ::= <Conditional Exp> &#39;*=&#39; <Expression> </c>
    RULE_EXPRESSION_TIMESEQ = 55,
    /// <c> <Expression> ::= <Conditional Exp> &#39;/=&#39; <Expression> </c>
    RULE_EXPRESSION_DIVEQ = 56,
    /// <c> <Expression> ::= <Conditional Exp> &#39;^=&#39; <Expression> </c>
    RULE_EXPRESSION_CARETEQ = 57,
    /// <c> <Expression> ::= <Conditional Exp> &#39;&#38;=&#39; <Expression> </c>
    RULE_EXPRESSION_AMPEQ = 58,
    /// <c> <Expression> ::= <Conditional Exp> &#39;|=&#39; <Expression> </c>
    RULE_EXPRESSION_PIPEEQ = 59,
    /// <c> <Expression> ::= <Conditional Exp> &#39;%=&#39; <Expression> </c>
    RULE_EXPRESSION_PERCENTEQ = 60,
    /// <c> <Expression> ::= <Conditional Exp> &#39;<<=&#39; <Expression> </c>
    RULE_EXPRESSION_LTLTEQ = 61,
    /// <c> <Expression> ::= <Conditional Exp> &#39;>>=&#39; <Expression> </c>
    RULE_EXPRESSION_GTGTEQ = 62,
    /// <c> <Expression> ::= <Conditional Exp> </c>
    RULE_EXPRESSION = 63,
    /// <c> <Conditional Exp> ::= <Or Exp> &#39;?&#39; <Or Exp> &#39;:&#39; <Conditional Exp> </c>
    RULE_CONDITIONALEXP_QUESTION_COLON = 64,
    /// <c> <Conditional Exp> ::= <Or Exp> </c>
    RULE_CONDITIONALEXP = 65,
    /// <c> <Or Exp> ::= <Or Exp> &#39;||&#39; <And Exp> </c>
    RULE_OREXP_PIPEPIPE = 66,
    /// <c> <Or Exp> ::= <And Exp> </c>
    RULE_OREXP = 67,
    /// <c> <And Exp> ::= <And Exp> &#39;&#38;&#38;&#39; <Logical Or Exp> </c>
    RULE_ANDEXP_AMPAMP = 68,
    /// <c> <And Exp> ::= <Logical Or Exp> </c>
    RULE_ANDEXP = 69,
    /// <c> <Logical Or Exp> ::= <Logical Or Exp> &#39;|&#39; <Logical Xor Exp> </c>
    RULE_LOGICALOREXP_PIPE = 70,
    /// <c> <Logical Or Exp> ::= <Logical Xor Exp> </c>
    RULE_LOGICALOREXP = 71,
    /// <c> <Logical Xor Exp> ::= <Logical Xor Exp> &#39;^&#39; <Logical And Exp> </c>
    RULE_LOGICALXOREXP_CARET = 72,
    /// <c> <Logical Xor Exp> ::= <Logical And Exp> </c>
    RULE_LOGICALXOREXP = 73,
    /// <c> <Logical And Exp> ::= <Logical And Exp> &#39;&#38;&#39; <Equality Exp> </c>
    RULE_LOGICALANDEXP_AMP = 74,
    /// <c> <Logical And Exp> ::= <Equality Exp> </c>
    RULE_LOGICALANDEXP = 75,
    /// <c> <Equality Exp> ::= <Equality Exp> &#39;==&#39; <Compare Exp> </c>
    RULE_EQUALITYEXP_EQEQ = 76,
    /// <c> <Equality Exp> ::= <Equality Exp> &#39;!=&#39; <Compare Exp> </c>
    RULE_EQUALITYEXP_EXCLAMEQ = 77,
    /// <c> <Equality Exp> ::= <Compare Exp> </c>
    RULE_EQUALITYEXP = 78,
    /// <c> <Compare Exp> ::= <Compare Exp> &#39;<&#39; <Shift Exp> </c>
    RULE_COMPAREEXP_LT = 79,
    /// <c> <Compare Exp> ::= <Compare Exp> &#39;>&#39; <Shift Exp> </c>
    RULE_COMPAREEXP_GT = 80,
    /// <c> <Compare Exp> ::= <Compare Exp> &#39;<=&#39; <Shift Exp> </c>
    RULE_COMPAREEXP_LTEQ = 81,
    /// <c> <Compare Exp> ::= <Compare Exp> &#39;>=&#39; <Shift Exp> </c>
    RULE_COMPAREEXP_GTEQ = 82,
    /// <c> <Compare Exp> ::= <Compare Exp> is <Type> </c>
    RULE_COMPAREEXP_IS = 83,
    /// <c> <Compare Exp> ::= <Compare Exp> as <Type> </c>
    RULE_COMPAREEXP_AS = 84,
    /// <c> <Compare Exp> ::= <Shift Exp> </c>
    RULE_COMPAREEXP = 85,
    /// <c> <Shift Exp> ::= <Shift Exp> &#39;<<&#39; <Add Exp> </c>
    RULE_SHIFTEXP_LTLT = 86,
    /// <c> <Shift Exp> ::= <Shift Exp> &#39;>>&#39; <Add Exp> </c>
    RULE_SHIFTEXP_GTGT = 87,
    /// <c> <Shift Exp> ::= <Add Exp> </c>
    RULE_SHIFTEXP = 88,
    /// <c> <Add Exp> ::= <Add Exp> &#39;+&#39; <Mult Exp> </c>
    RULE_ADDEXP_PLUS = 89,
    /// <c> <Add Exp> ::= <Add Exp> &#39;-&#39; <Mult Exp> </c>
    RULE_ADDEXP_MINUS = 90,
    /// <c> <Add Exp> ::= <Mult Exp> </c>
    RULE_ADDEXP = 91,
    /// <c> <Mult Exp> ::= <Mult Exp> &#39;*&#39; <Unary Exp> </c>
    RULE_MULTEXP_TIMES = 92,
    /// <c> <Mult Exp> ::= <Mult Exp> &#39;/&#39; <Unary Exp> </c>
    RULE_MULTEXP_DIV = 93,
    /// <c> <Mult Exp> ::= <Mult Exp> &#39;%&#39; <Unary Exp> </c>
    RULE_MULTEXP_PERCENT = 94,
    /// <c> <Mult Exp> ::= <Unary Exp> </c>
    RULE_MULTEXP = 95,
    /// <c> <Unary Exp> ::= &#39;!&#39; <Unary Exp> </c>
    RULE_UNARYEXP_EXCLAM = 96,
    /// <c> <Unary Exp> ::= &#39;~&#39; <Unary Exp> </c>
    RULE_UNARYEXP_TILDE = 97,
    /// <c> <Unary Exp> ::= &#39;-&#39; <Unary Exp> </c>
    RULE_UNARYEXP_MINUS = 98,
    /// <c> <Unary Exp> ::= &#39;++&#39; <Unary Exp> </c>
    RULE_UNARYEXP_PLUSPLUS = 99,
    /// <c> <Unary Exp> ::= &#39;--&#39; <Unary Exp> </c>
    RULE_UNARYEXP_MINUSMINUS = 100,
    /// <c> <Unary Exp> ::= &#39;(&#39; <Expression> &#39;)&#39; <Primary Exp> </c>
    RULE_UNARYEXP_LPARAN_RPARAN = 101,
    /// <c> <Unary Exp> ::= <Primary Exp> </c>
    RULE_UNARYEXP = 102,
    /// <c> <Primary Exp> ::= typeof &#39;(&#39; <Type> &#39;)&#39; </c>
    RULE_PRIMARYEXP_TYPEOF_LPARAN_RPARAN = 103,
    /// <c> <Primary Exp> ::= sizeof &#39;(&#39; <Type> &#39;)&#39; </c>
    RULE_PRIMARYEXP_SIZEOF_LPARAN_RPARAN = 104,
    /// <c> <Primary Exp> ::= checked &#39;(&#39; <Expression> &#39;)&#39; </c>
    RULE_PRIMARYEXP_CHECKED_LPARAN_RPARAN = 105,
    /// <c> <Primary Exp> ::= unchecked &#39;(&#39; <Expression> &#39;)&#39; </c>
    RULE_PRIMARYEXP_UNCHECKED_LPARAN_RPARAN = 106,
    /// <c> <Primary Exp> ::= <Primary Array Creation Exp> </c>
    RULE_PRIMARYEXP = 107,
    /// <c> <Primary Exp> ::= <Non Array Creation Exp> </c>
    RULE_PRIMARYEXP2 = 108,
    /// <c> <Primary Exp> ::= <Primary Method> </c>
    RULE_PRIMARYEXP3 = 109,
    /// <c> <Primary Exp> ::= &#39;(&#39; <Expression> &#39;)&#39; </c>
    RULE_PRIMARYEXP_LPARAN_RPARAN = 110,
    /// <c> <Primary Array Creation Exp> ::= new <Non Array Type> &#39;[&#39; <Expression List> &#39;]&#39; <Rank Specifiers Opt> <Array Initializer Opt> </c>
    RULE_PRIMARYARRAYCREATIONEXP_NEW_LBRACKET_RBRACKET = 111,
    /// <c> <Primary Array Creation Exp> ::= new <Non Array Type> <Rank Specifiers> <Array Initializer> </c>
    RULE_PRIMARYARRAYCREATIONEXP_NEW = 112,
    /// <c> <Non Array Creation Exp> ::= new <Non Array Type> &#39;(&#39; <Arg List Opt> &#39;)&#39; </c>
    RULE_NONARRAYCREATIONEXP_NEW_LPARAN_RPARAN = 113,
    /// <c> <Primary Method> ::= <Primary> <Methods Opt> </c>
    RULE_PRIMARYMETHOD = 114,
    /// <c> <Primary> ::= this </c>
    RULE_PRIMARY_THIS = 115,
    /// <c> <Primary> ::= base </c>
    RULE_PRIMARY_BASE = 116,
    /// <c> <Primary> ::= Identifier </c>
    RULE_PRIMARY_IDENTIFIER = 117,
    /// <c> <Primary> ::= <Literal> </c>
    RULE_PRIMARY = 118,
    /// <c> <Arg List Opt> ::= <Arg List> </c>
    RULE_ARGLISTOPT = 119,
    /// <c> <Arg List Opt> ::=  </c>
    RULE_ARGLISTOPT2 = 120,
    /// <c> <Arg List> ::= <Arg List> &#39;,&#39; <Argument> </c>
    RULE_ARGLIST_COMMA = 121,
    /// <c> <Arg List> ::= <Argument> </c>
    RULE_ARGLIST = 122,
    /// <c> <Argument> ::= <Expression> </c>
    RULE_ARGUMENT = 123,
    /// <c> <Argument> ::= ref <Expression> </c>
    RULE_ARGUMENT_REF = 124,
    /// <c> <Argument> ::= out <Expression> </c>
    RULE_ARGUMENT_OUT = 125,
    /// <c> <Stm List> ::= <Stm List> <Statement> </c>
    RULE_STMLIST = 126,
    /// <c> <Stm List> ::= <Statement> </c>
    RULE_STMLIST2 = 127,
    /// <c> <Statement> ::= Identifier &#39;:&#39; </c>
    RULE_STATEMENT_IDENTIFIER_COLON = 128,
    /// <c> <Statement> ::= <Local Var Decl> &#39;;&#39; </c>
    RULE_STATEMENT_SEMI = 129,
    /// <c> <Statement> ::= if &#39;(&#39; <Expression> &#39;)&#39; <Statement> </c>
    RULE_STATEMENT_IF_LPARAN_RPARAN = 130,
    /// <c> <Statement> ::= if &#39;(&#39; <Expression> &#39;)&#39; <Then Stm> else <Statement> </c>
    RULE_STATEMENT_IF_LPARAN_RPARAN_ELSE = 131,
    /// <c> <Statement> ::= for &#39;(&#39; <For Init Opt> &#39;;&#39; <For Condition Opt> &#39;;&#39; <For Iterator Opt> &#39;)&#39; <Statement> </c>
    RULE_STATEMENT_FOR_LPARAN_SEMI_SEMI_RPARAN = 132,
    /// <c> <Statement> ::= foreach &#39;(&#39; <Type> Identifier in <Expression> &#39;)&#39; <Statement> </c>
    RULE_STATEMENT_FOREACH_LPARAN_IDENTIFIER_IN_RPARAN = 133,
    /// <c> <Statement> ::= while &#39;(&#39; <Expression> &#39;)&#39; <Statement> </c>
    RULE_STATEMENT_WHILE_LPARAN_RPARAN = 134,
    /// <c> <Statement> ::= lock &#39;(&#39; <Expression> &#39;)&#39; <Statement> </c>
    RULE_STATEMENT_LOCK_LPARAN_RPARAN = 135,
    /// <c> <Statement> ::= using &#39;(&#39; <Resource> &#39;)&#39; <Statement> </c>
    RULE_STATEMENT_USING_LPARAN_RPARAN = 136,
    /// <c> <Statement> ::= fixed &#39;(&#39; <Type> <Fixed Ptr Decs> &#39;)&#39; <Statement> </c>
    RULE_STATEMENT_FIXED_LPARAN_RPARAN = 137,
    /// <c> <Statement> ::= <Normal Stm> </c>
    RULE_STATEMENT = 138,
    /// <c> <Then Stm> ::= if &#39;(&#39; <Expression> &#39;)&#39; <Then Stm> else <Then Stm> </c>
    RULE_THENSTM_IF_LPARAN_RPARAN_ELSE = 139,
    /// <c> <Then Stm> ::= for &#39;(&#39; <For Init Opt> &#39;;&#39; <For Condition Opt> &#39;;&#39; <For Iterator Opt> &#39;)&#39; <Then Stm> </c>
    RULE_THENSTM_FOR_LPARAN_SEMI_SEMI_RPARAN = 140,
    /// <c> <Then Stm> ::= foreach &#39;(&#39; <Type> Identifier in <Expression> &#39;)&#39; <Then Stm> </c>
    RULE_THENSTM_FOREACH_LPARAN_IDENTIFIER_IN_RPARAN = 141,
    /// <c> <Then Stm> ::= while &#39;(&#39; <Expression> &#39;)&#39; <Then Stm> </c>
    RULE_THENSTM_WHILE_LPARAN_RPARAN = 142,
    /// <c> <Then Stm> ::= lock &#39;(&#39; <Expression> &#39;)&#39; <Then Stm> </c>
    RULE_THENSTM_LOCK_LPARAN_RPARAN = 143,
    /// <c> <Then Stm> ::= using &#39;(&#39; <Resource> &#39;)&#39; <Then Stm> </c>
    RULE_THENSTM_USING_LPARAN_RPARAN = 144,
    /// <c> <Then Stm> ::= fixed &#39;(&#39; <Type> <Fixed Ptr Decs> &#39;)&#39; <Then Stm> </c>
    RULE_THENSTM_FIXED_LPARAN_RPARAN = 145,
    /// <c> <Then Stm> ::= <Normal Stm> </c>
    RULE_THENSTM = 146,
    /// <c> <Normal Stm> ::= switch &#39;(&#39; <Expression> &#39;)&#39; &#39;{&#39; <Switch Sections Opt> &#39;}&#39; </c>
    RULE_NORMALSTM_SWITCH_LPARAN_RPARAN_LBRACE_RBRACE = 147,
    /// <c> <Normal Stm> ::= do <Normal Stm> while &#39;(&#39; <Expression> &#39;)&#39; &#39;;&#39; </c>
    RULE_NORMALSTM_DO_WHILE_LPARAN_RPARAN_SEMI = 148,
    /// <c> <Normal Stm> ::= try <Block> <Catch Clauses> <Finally Clause Opt> </c>
    RULE_NORMALSTM_TRY = 149,
    /// <c> <Normal Stm> ::= checked <Block> </c>
    RULE_NORMALSTM_CHECKED = 150,
    /// <c> <Normal Stm> ::= unchecked <Block> </c>
    RULE_NORMALSTM_UNCHECKED = 151,
    /// <c> <Normal Stm> ::= unsafe <Block> </c>
    RULE_NORMALSTM_UNSAFE = 152,
    /// <c> <Normal Stm> ::= break &#39;;&#39; </c>
    RULE_NORMALSTM_BREAK_SEMI = 153,
    /// <c> <Normal Stm> ::= continue &#39;;&#39; </c>
    RULE_NORMALSTM_CONTINUE_SEMI = 154,
    /// <c> <Normal Stm> ::= goto Identifier &#39;;&#39; </c>
    RULE_NORMALSTM_GOTO_IDENTIFIER_SEMI = 155,
    /// <c> <Normal Stm> ::= goto case <Expression> &#39;;&#39; </c>
    RULE_NORMALSTM_GOTO_CASE_SEMI = 156,
    /// <c> <Normal Stm> ::= goto default &#39;;&#39; </c>
    RULE_NORMALSTM_GOTO_DEFAULT_SEMI = 157,
    /// <c> <Normal Stm> ::= return <Expression Opt> &#39;;&#39; </c>
    RULE_NORMALSTM_RETURN_SEMI = 158,
    /// <c> <Normal Stm> ::= throw <Expression Opt> &#39;;&#39; </c>
    RULE_NORMALSTM_THROW_SEMI = 159,
    /// <c> <Normal Stm> ::= <Statement Exp> &#39;;&#39; </c>
    RULE_NORMALSTM_SEMI = 160,
    /// <c> <Normal Stm> ::= &#39;;&#39; </c>
    RULE_NORMALSTM_SEMI2 = 161,
    /// <c> <Normal Stm> ::= <Block> </c>
    RULE_NORMALSTM = 162,
    /// <c> <Block> ::= &#39;{&#39; <Stm List> &#39;}&#39; </c>
    RULE_BLOCK_LBRACE_RBRACE = 163,
    /// <c> <Block> ::= &#39;{&#39; &#39;}&#39; </c>
    RULE_BLOCK_LBRACE_RBRACE2 = 164,
    /// <c> <Variable Decs> ::= <Variable Declarator> </c>
    RULE_VARIABLEDECS = 165,
    /// <c> <Variable Decs> ::= <Variable Decs> &#39;,&#39; <Variable Declarator> </c>
    RULE_VARIABLEDECS_COMMA = 166,
    /// <c> <Variable Declarator> ::= Identifier </c>
    RULE_VARIABLEDECLARATOR_IDENTIFIER = 167,
    /// <c> <Variable Declarator> ::= Identifier &#39;=&#39; <Variable Initializer> </c>
    RULE_VARIABLEDECLARATOR_IDENTIFIER_EQ = 168,
    /// <c> <Variable Initializer> ::= <Expression> </c>
    RULE_VARIABLEINITIALIZER = 169,
    /// <c> <Variable Initializer> ::= <Array Initializer> </c>
    RULE_VARIABLEINITIALIZER2 = 170,
    /// <c> <Variable Initializer> ::= stackalloc <Non Array Type> &#39;[&#39; <Non Array Type> &#39;]&#39; </c>
    RULE_VARIABLEINITIALIZER_STACKALLOC_LBRACKET_RBRACKET = 171,
    /// <c> <Constant Declarators> ::= <Constant Declarator> </c>
    RULE_CONSTANTDECLARATORS = 172,
    /// <c> <Constant Declarators> ::= <Constant Declarators> &#39;,&#39; <Constant Declarator> </c>
    RULE_CONSTANTDECLARATORS_COMMA = 173,
    /// <c> <Constant Declarator> ::= Identifier &#39;=&#39; <Expression> </c>
    RULE_CONSTANTDECLARATOR_IDENTIFIER_EQ = 174,
    /// <c> <Switch Sections Opt> ::= <Switch Sections Opt> <Switch Section> </c>
    RULE_SWITCHSECTIONSOPT = 175,
    /// <c> <Switch Sections Opt> ::=  </c>
    RULE_SWITCHSECTIONSOPT2 = 176,
    /// <c> <Switch Section> ::= <Switch Labels> <Stm List> </c>
    RULE_SWITCHSECTION = 177,
    /// <c> <Switch Labels> ::= <Switch Label> </c>
    RULE_SWITCHLABELS = 178,
    /// <c> <Switch Labels> ::= <Switch Labels> <Switch Label> </c>
    RULE_SWITCHLABELS2 = 179,
    /// <c> <Switch Label> ::= case <Expression> &#39;:&#39; </c>
    RULE_SWITCHLABEL_CASE_COLON = 180,
    /// <c> <Switch Label> ::= default &#39;:&#39; </c>
    RULE_SWITCHLABEL_DEFAULT_COLON = 181,
    /// <c> <For Init Opt> ::= <Local Var Decl> </c>
    RULE_FORINITOPT = 182,
    /// <c> <For Init Opt> ::= <Statement Exp List> </c>
    RULE_FORINITOPT2 = 183,
    /// <c> <For Init Opt> ::=  </c>
    RULE_FORINITOPT3 = 184,
    /// <c> <For Iterator Opt> ::= <Statement Exp List> </c>
    RULE_FORITERATOROPT = 185,
    /// <c> <For Iterator Opt> ::=  </c>
    RULE_FORITERATOROPT2 = 186,
    /// <c> <For Condition Opt> ::= <Expression> </c>
    RULE_FORCONDITIONOPT = 187,
    /// <c> <For Condition Opt> ::=  </c>
    RULE_FORCONDITIONOPT2 = 188,
    /// <c> <Statement Exp List> ::= <Statement Exp List> &#39;,&#39; <Statement Exp> </c>
    RULE_STATEMENTEXPLIST_COMMA = 189,
    /// <c> <Statement Exp List> ::= <Statement Exp> </c>
    RULE_STATEMENTEXPLIST = 190,
    /// <c> <Catch Clauses> ::= <Catch Clause> <Catch Clauses> </c>
    RULE_CATCHCLAUSES = 191,
    /// <c> <Catch Clauses> ::=  </c>
    RULE_CATCHCLAUSES2 = 192,
    /// <c> <Catch Clause> ::= catch &#39;(&#39; <Qualified ID> Identifier &#39;)&#39; <Block> </c>
    RULE_CATCHCLAUSE_CATCH_LPARAN_IDENTIFIER_RPARAN = 193,
    /// <c> <Catch Clause> ::= catch &#39;(&#39; <Qualified ID> &#39;)&#39; <Block> </c>
    RULE_CATCHCLAUSE_CATCH_LPARAN_RPARAN = 194,
    /// <c> <Catch Clause> ::= catch <Block> </c>
    RULE_CATCHCLAUSE_CATCH = 195,
    /// <c> <Finally Clause Opt> ::= finally <Block> </c>
    RULE_FINALLYCLAUSEOPT_FINALLY = 196,
    /// <c> <Finally Clause Opt> ::=  </c>
    RULE_FINALLYCLAUSEOPT = 197,
    /// <c> <Resource> ::= <Local Var Decl> </c>
    RULE_RESOURCE = 198,
    /// <c> <Resource> ::= <Statement Exp> </c>
    RULE_RESOURCE2 = 199,
    /// <c> <Fixed Ptr Decs> ::= <Fixed Ptr Dec> </c>
    RULE_FIXEDPTRDECS = 200,
    /// <c> <Fixed Ptr Decs> ::= <Fixed Ptr Decs> &#39;,&#39; <Fixed Ptr Dec> </c>
    RULE_FIXEDPTRDECS_COMMA = 201,
    /// <c> <Fixed Ptr Dec> ::= Identifier &#39;=&#39; <Expression> </c>
    RULE_FIXEDPTRDEC_IDENTIFIER_EQ = 202,
    /// <c> <Local Var Decl> ::= <Qualified ID> <Rank Specifiers> <Pointer Opt> <Variable Decs> </c>
    RULE_LOCALVARDECL = 203,
    /// <c> <Local Var Decl> ::= <Qualified ID> <Pointer Opt> <Variable Decs> </c>
    RULE_LOCALVARDECL2 = 204,
    /// <c> <Local Var Decl> ::= <Base Type> <Rank Specifiers> <Pointer Opt> <Variable Decs> </c>
    RULE_LOCALVARDECL3 = 205,
    /// <c> <Local Var Decl> ::= <Base Type> <Pointer Opt> <Variable Decs> </c>
    RULE_LOCALVARDECL4 = 206,
    /// <c> <Statement Exp> ::= <Qualified ID> &#39;[&#39; <Expression List> &#39;]&#39; <Methods Opt> <Assign Tail> </c>
    RULE_STATEMENTEXP_LBRACKET_RBRACKET = 207,
    /// <c> <Statement Exp> ::= <Qualified ID> &#39;.&#39; Identifier &#39;(&#39; <Arg List Opt> &#39;)&#39; <Methods Opt> <Assign Tail> </c>
    RULE_STATEMENTEXP_DOT_IDENTIFIER_LPARAN_RPARAN = 208,
    /// <c> <Statement Exp> ::= <Qualified ID> &#39;->&#39; Identifier <Methods Opt> <Assign Tail> </c>
    RULE_STATEMENTEXP_MINUSGT_IDENTIFIER = 209,
    /// <c> <Statement Exp> ::= <Qualified ID> &#39;++&#39; <Methods Opt> <Assign Tail> </c>
    RULE_STATEMENTEXP_PLUSPLUS = 210,
    /// <c> <Statement Exp> ::= <Qualified ID> &#39;--&#39; <Methods Opt> <Assign Tail> </c>
    RULE_STATEMENTEXP_MINUSMINUS = 211,
    /// <c> <Statement Exp> ::= <Qualified ID> <Assign Tail> </c>
    RULE_STATEMENTEXP = 212,
    /// <c> <Assign Tail> ::= &#39;++&#39; </c>
    RULE_ASSIGNTAIL_PLUSPLUS = 213,
    /// <c> <Assign Tail> ::= &#39;--&#39; </c>
    RULE_ASSIGNTAIL_MINUSMINUS = 214,
    /// <c> <Assign Tail> ::= &#39;=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_EQ = 215,
    /// <c> <Assign Tail> ::= &#39;+=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_PLUSEQ = 216,
    /// <c> <Assign Tail> ::= &#39;-=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_MINUSEQ = 217,
    /// <c> <Assign Tail> ::= &#39;*=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_TIMESEQ = 218,
    /// <c> <Assign Tail> ::= &#39;/=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_DIVEQ = 219,
    /// <c> <Assign Tail> ::= &#39;^=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_CARETEQ = 220,
    /// <c> <Assign Tail> ::= &#39;&#38;=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_AMPEQ = 221,
    /// <c> <Assign Tail> ::= &#39;|=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_PIPEEQ = 222,
    /// <c> <Assign Tail> ::= &#39;%=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_PERCENTEQ = 223,
    /// <c> <Assign Tail> ::= &#39;<<=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_LTLTEQ = 224,
    /// <c> <Assign Tail> ::= &#39;>>=&#39; <Expression> </c>
    RULE_ASSIGNTAIL_GTGTEQ = 225,
    /// <c> <Methods Opt> ::= <Methods Opt> <Method> </c>
    RULE_METHODSOPT = 226,
    /// <c> <Methods Opt> ::=  </c>
    RULE_METHODSOPT2 = 227,
    /// <c> <Method> ::= &#39;.&#39; Identifier </c>
    RULE_METHOD_DOT_IDENTIFIER = 228,
    /// <c> <Method> ::= &#39;.&#39; Identifier &#39;(&#39; <Arg List Opt> &#39;)&#39; </c>
    RULE_METHOD_DOT_IDENTIFIER_LPARAN_RPARAN = 229,
    /// <c> <Method> ::= &#39;[&#39; <Expression List> &#39;]&#39; </c>
    RULE_METHOD_LBRACKET_RBRACKET = 230,
    /// <c> <Method> ::= &#39;->&#39; Identifier </c>
    RULE_METHOD_MINUSGT_IDENTIFIER = 231,
    /// <c> <Method> ::= &#39;++&#39; </c>
    RULE_METHOD_PLUSPLUS = 232,
    /// <c> <Method> ::= &#39;--&#39; </c>
    RULE_METHOD_MINUSMINUS = 233,
    /// <c> <Compilation Unit> ::= <Using Directives Opt> <Attrib Opt> </c>
    RULE_COMPILATIONUNIT = 234,
    /// <c> <Compilation Unit> ::= <Using Directives Opt> <Namespace Item> </c>
    RULE_COMPILATIONUNIT2 = 235,
    /// <c> <Namespace Dec> ::= <Attrib Opt> namespace <Qualified ID> &#39;{&#39; <Using Directives Opt> <Namespace Item Opt> &#39;}&#39; <Semicolon Opt> </c>
    RULE_NAMESPACEDEC_NAMESPACE_LBRACE_RBRACE = 236,
    /// <c> <Using Directives Opt> ::= <Using Directives Opt> <Using Directive> </c>
    RULE_USINGDIRECTIVESOPT = 237,
    /// <c> <Using Directives Opt> ::=  </c>
    RULE_USINGDIRECTIVESOPT2 = 238,
    /// <c> <Using Directive> ::= using Identifier &#39;=&#39; <Qualified ID> &#39;;&#39; </c>
    RULE_USINGDIRECTIVE_USING_IDENTIFIER_EQ_SEMI = 239,
    /// <c> <Using Directive> ::= using <Qualified ID> &#39;;&#39; </c>
    RULE_USINGDIRECTIVE_USING_SEMI = 240,
    /// <c> <Namespace Item Opt> ::= <Namespace Item> </c>
    RULE_NAMESPACEITEMOPT = 241,
    /// <c> <Namespace Item Opt> ::=  </c>
    RULE_NAMESPACEITEMOPT2 = 242,
    /// <c> <Namespace Item> ::= <Namespace Item Decl> </c>
    RULE_NAMESPACEITEM = 243,
    /// <c> <Namespace Item> ::= <Namespace Item> <Namespace Item Decl> </c>
    RULE_NAMESPACEITEM2 = 244,
    /// <c> <Namespace Item Decl> ::= <Namespace Dec> </c>
    RULE_NAMESPACEITEMDECL = 245,
    /// <c> <Namespace Item Decl> ::= <Type Decl> </c>
    RULE_NAMESPACEITEMDECL2 = 246,
    /// <c> <Type Decl> ::= <Class Decl> </c>
    RULE_TYPEDECL = 247,
    /// <c> <Type Decl> ::= <Struct Decl> </c>
    RULE_TYPEDECL2 = 248,
    /// <c> <Type Decl> ::= <Interface Decl> </c>
    RULE_TYPEDECL3 = 249,
    /// <c> <Type Decl> ::= <Enum Decl> </c>
    RULE_TYPEDECL4 = 250,
    /// <c> <Type Decl> ::= <Delegate Decl> </c>
    RULE_TYPEDECL5 = 251,
    /// <c> <Mod Opt> ::= <Mod Opt> <Modifier> </c>
    RULE_MODOPT = 252,
    /// <c> <Mod Opt> ::=  </c>
    RULE_MODOPT2 = 253,
    /// <c> <Modifier> ::= abstract </c>
    RULE_MODIFIER_ABSTRACT = 254,
    /// <c> <Modifier> ::= extern </c>
    RULE_MODIFIER_EXTERN = 255,
    /// <c> <Modifier> ::= internal </c>
    RULE_MODIFIER_INTERNAL = 256,
    /// <c> <Modifier> ::= new </c>
    RULE_MODIFIER_NEW = 257,
    /// <c> <Modifier> ::= override </c>
    RULE_MODIFIER_OVERRIDE = 258,
    /// <c> <Modifier> ::= private </c>
    RULE_MODIFIER_PRIVATE = 259,
    /// <c> <Modifier> ::= protected </c>
    RULE_MODIFIER_PROTECTED = 260,
    /// <c> <Modifier> ::= public </c>
    RULE_MODIFIER_PUBLIC = 261,
    /// <c> <Modifier> ::= readonly </c>
    RULE_MODIFIER_READONLY = 262,
    /// <c> <Modifier> ::= sealed </c>
    RULE_MODIFIER_SEALED = 263,
    /// <c> <Modifier> ::= static </c>
    RULE_MODIFIER_STATIC = 264,
    /// <c> <Modifier> ::= unsafe </c>
    RULE_MODIFIER_UNSAFE = 265,
    /// <c> <Modifier> ::= virtual </c>
    RULE_MODIFIER_VIRTUAL = 266,
    /// <c> <Modifier> ::= volatile </c>
    RULE_MODIFIER_VOLATILE = 267,
    /// <c> <Class Decl> ::= <Attrib Opt> <Mod Opt> class Identifier <Class Base Opt> &#39;{&#39; <Class Item Decs Opt> &#39;}&#39; <Semicolon Opt> </c>
    RULE_CLASSDECL_CLASS_IDENTIFIER_LBRACE_RBRACE = 268,
    /// <c> <Class Base Opt> ::= &#39;:&#39; <Class Base List> </c>
    RULE_CLASSBASEOPT_COLON = 269,
    /// <c> <Class Base Opt> ::=  </c>
    RULE_CLASSBASEOPT = 270,
    /// <c> <Class Base List> ::= <Class Base List> &#39;,&#39; <Non Array Type> </c>
    RULE_CLASSBASELIST_COMMA = 271,
    /// <c> <Class Base List> ::= <Non Array Type> </c>
    RULE_CLASSBASELIST = 272,
    /// <c> <Class Item Decs Opt> ::= <Class Item Decs Opt> <Class Item> </c>
    RULE_CLASSITEMDECSOPT = 273,
    /// <c> <Class Item Decs Opt> ::=  </c>
    RULE_CLASSITEMDECSOPT2 = 274,
    /// <c> <Class Item> ::= <Constant Dec> </c>
    RULE_CLASSITEM = 275,
    /// <c> <Class Item> ::= <Field Dec> </c>
    RULE_CLASSITEM2 = 276,
    /// <c> <Class Item> ::= <Method Dec> </c>
    RULE_CLASSITEM3 = 277,
    /// <c> <Class Item> ::= <Property Dec> </c>
    RULE_CLASSITEM4 = 278,
    /// <c> <Class Item> ::= <Event Dec> </c>
    RULE_CLASSITEM5 = 279,
    /// <c> <Class Item> ::= <Indexer Dec> </c>
    RULE_CLASSITEM6 = 280,
    /// <c> <Class Item> ::= <Operator Dec> </c>
    RULE_CLASSITEM7 = 281,
    /// <c> <Class Item> ::= <Constructor Dec> </c>
    RULE_CLASSITEM8 = 282,
    /// <c> <Class Item> ::= <Destructor Dec> </c>
    RULE_CLASSITEM9 = 283,
    /// <c> <Class Item> ::= <Type Decl> </c>
    RULE_CLASSITEM10 = 284,
    /// <c> <Constant Dec> ::= <Attrib Opt> <Mod Opt> const <Type> <Constant Declarators> &#39;;&#39; </c>
    RULE_CONSTANTDEC_CONST_SEMI = 285,
    /// <c> <Field Dec> ::= <Attrib Opt> <Mod Opt> <Type> <Variable Decs> &#39;;&#39; </c>
    RULE_FIELDDEC_SEMI = 286,
    /// <c> <Method Dec> ::= <Attrib Opt> <Mod Opt> <Type> <Qualified ID> &#39;(&#39; <Name Param List Opt> &#39;)&#39; <Block or Semi> </c>
    RULE_METHODDEC_LPARAN_RPARAN = 287,
    /// <c> <Name Param List Opt> ::= <Name Param List> </c>
    RULE_FORMALPARAMLISTOPT = 288,
    /// <c> <Name Param List Opt> ::=  </c>
    RULE_FORMALPARAMLISTOPT2 = 289,
    /// <c> <Name Param List> ::= <Name Param> </c>
    RULE_FORMALPARAMLIST = 290,
    /// <c> <Name Param List> ::= <Name Param List> &#39;,&#39; <Name Param> </c>
    RULE_FORMALPARAMLIST_COMMA = 291,
    /// <c> <Name Param> ::= <Attrib Opt> <Type> Identifier </c>
    RULE_FORMALPARAM_IDENTIFIER = 292,
    /// <c> <Name Param> ::= <Attrib Opt> ref <Type> Identifier </c>
    RULE_FORMALPARAM_REF_IDENTIFIER = 293,
    /// <c> <Name Param> ::= <Attrib Opt> out <Type> Identifier </c>
    RULE_FORMALPARAM_OUT_IDENTIFIER = 294,
    /// <c> <Name Param> ::= <Attrib Opt> params <Type> Identifier </c>
    RULE_FORMALPARAM_PARAMS_IDENTIFIER = 295,
    /// <c> <Property Dec> ::= <Attrib Opt> <Mod Opt> <Type> <Qualified ID> &#39;{&#39; <Accessor Dec> &#39;}&#39; </c>
    RULE_PROPERTYDEC_LBRACE_RBRACE = 296,
    /// <c> <Accessor Dec> ::= get <Block or Semi> </c>
    RULE_ACCESSORDEC_GET = 297,
    /// <c> <Accessor Dec> ::= get <Block or Semi> set <Block or Semi> </c>
    RULE_ACCESSORDEC_GET_SET = 298,
    /// <c> <Accessor Dec> ::= set <Block or Semi> </c>
    RULE_ACCESSORDEC_SET = 299,
    /// <c> <Accessor Dec> ::= set <Block or Semi> get <Block or Semi> </c>
    RULE_ACCESSORDEC_SET_GET = 300,
    /// <c> <Event Dec> ::= <Attrib Opt> <Mod Opt> event <Type> <Variable Decs> &#39;;&#39; </c>
    RULE_EVENTDEC_EVENT_SEMI = 301,
    /// <c> <Event Dec> ::= <Attrib Opt> <Mod Opt> event <Type> <Qualified ID> &#39;{&#39; <Event Accessor Decs> &#39;}&#39; </c>
    RULE_EVENTDEC_EVENT_LBRACE_RBRACE = 302,
    /// <c> <Event Accessor Decs> ::= add <Block or Semi> </c>
    RULE_EVENTACCESSORDECS_ADD = 303,
    /// <c> <Event Accessor Decs> ::= add <Block or Semi> remove <Block or Semi> </c>
    RULE_EVENTACCESSORDECS_ADD_REMOVE = 304,
    /// <c> <Event Accessor Decs> ::= remove <Block or Semi> </c>
    RULE_EVENTACCESSORDECS_REMOVE = 305,
    /// <c> <Event Accessor Decs> ::= remove <Block or Semi> add <Block or Semi> </c>
    RULE_EVENTACCESSORDECS_REMOVE_ADD = 306,
    /// <c> <Indexer Dec> ::= <Attrib Opt> <Mod Opt> <Type> <Indexer This> &#39;[&#39; <Name Param List> &#39;]&#39; &#39;{&#39; <Accessor Dec> &#39;}&#39; </c>
    RULE_INDEXERDEC_LBRACKET_RBRACKET_LBRACE_RBRACE = 307,
    /// <c> <Indexer This> ::= this </c>
    RULE_INDEXERTHIS_THIS = 308,
    /// <c> <Indexer This> ::= <Qualified ID> </c>
    RULE_INDEXERTHIS = 309,
    /// <c> <Operator Dec> ::= <Attrib Opt> <Mod Opt> <Overload Operator Decl> <Block or Semi> </c>
    RULE_OPERATORDEC = 310,
    /// <c> <Operator Dec> ::= <Attrib Opt> <Mod Opt> <Conversion Operator Decl> <Block or Semi> </c>
    RULE_OPERATORDEC2 = 311,
    /// <c> <Overload Operator Decl> ::= <Type> operator <Overload Op> &#39;(&#39; <Type> Identifier &#39;)&#39; </c>
    RULE_OVERLOADOPERATORDECL_OPERATOR_LPARAN_IDENTIFIER_RPARAN = 312,
    /// <c> <Overload Operator Decl> ::= <Type> operator <Overload Op> &#39;(&#39; <Type> Identifier &#39;,&#39; <Type> Identifier &#39;)&#39; </c>
    RULE_OVERLOADOPERATORDECL_OPERATOR_LPARAN_IDENTIFIER_COMMA_IDENTIFIER_RPARAN = 313,
    /// <c> <Conversion Operator Decl> ::= implicit operator <Type> &#39;(&#39; <Type> Identifier &#39;)&#39; </c>
    RULE_CONVERSIONOPERATORDECL_IMPLICIT_OPERATOR_LPARAN_IDENTIFIER_RPARAN = 314,
    /// <c> <Conversion Operator Decl> ::= explicit operator <Type> &#39;(&#39; <Type> Identifier &#39;)&#39; </c>
    RULE_CONVERSIONOPERATORDECL_EXPLICIT_OPERATOR_LPARAN_IDENTIFIER_RPARAN = 315,
    /// <c> <Overload Op> ::= &#39;+&#39; </c>
    RULE_OVERLOADOP_PLUS = 316,
    /// <c> <Overload Op> ::= &#39;-&#39; </c>
    RULE_OVERLOADOP_MINUS = 317,
    /// <c> <Overload Op> ::= &#39;!&#39; </c>
    RULE_OVERLOADOP_EXCLAM = 318,
    /// <c> <Overload Op> ::= &#39;~&#39; </c>
    RULE_OVERLOADOP_TILDE = 319,
    /// <c> <Overload Op> ::= &#39;++&#39; </c>
    RULE_OVERLOADOP_PLUSPLUS = 320,
    /// <c> <Overload Op> ::= &#39;--&#39; </c>
    RULE_OVERLOADOP_MINUSMINUS = 321,
    /// <c> <Overload Op> ::= true </c>
    RULE_OVERLOADOP_TRUE = 322,
    /// <c> <Overload Op> ::= false </c>
    RULE_OVERLOADOP_FALSE = 323,
    /// <c> <Overload Op> ::= &#39;*&#39; </c>
    RULE_OVERLOADOP_TIMES = 324,
    /// <c> <Overload Op> ::= &#39;/&#39; </c>
    RULE_OVERLOADOP_DIV = 325,
    /// <c> <Overload Op> ::= &#39;%&#39; </c>
    RULE_OVERLOADOP_PERCENT = 326,
    /// <c> <Overload Op> ::= &#39;&#38;&#39; </c>
    RULE_OVERLOADOP_AMP = 327,
    /// <c> <Overload Op> ::= &#39;|&#39; </c>
    RULE_OVERLOADOP_PIPE = 328,
    /// <c> <Overload Op> ::= &#39;^&#39; </c>
    RULE_OVERLOADOP_CARET = 329,
    /// <c> <Overload Op> ::= &#39;<<&#39; </c>
    RULE_OVERLOADOP_LTLT = 330,
    /// <c> <Overload Op> ::= &#39;>>&#39; </c>
    RULE_OVERLOADOP_GTGT = 331,
    /// <c> <Overload Op> ::= &#39;==&#39; </c>
    RULE_OVERLOADOP_EQEQ = 332,
    /// <c> <Overload Op> ::= &#39;!=&#39; </c>
    RULE_OVERLOADOP_EXCLAMEQ = 333,
    /// <c> <Overload Op> ::= &#39;>&#39; </c>
    RULE_OVERLOADOP_GT = 334,
    /// <c> <Overload Op> ::= &#39;<&#39; </c>
    RULE_OVERLOADOP_LT = 335,
    /// <c> <Overload Op> ::= &#39;>=&#39; </c>
    RULE_OVERLOADOP_GTEQ = 336,
    /// <c> <Overload Op> ::= &#39;<=&#39; </c>
    RULE_OVERLOADOP_LTEQ = 337,
    /// <c> <Constructor Dec> ::= <Attrib Opt> <Mod Opt> <Constructor Declarator> <Block or Semi> </c>
    RULE_CONSTRUCTORDEC = 338,
    /// <c> <Constructor Declarator> ::= Identifier &#39;(&#39; <Name Param List Opt> &#39;)&#39; <Constructor Init Opt> </c>
    RULE_CONSTRUCTORDECLARATOR_IDENTIFIER_LPARAN_RPARAN = 339,
    /// <c> <Constructor Init Opt> ::= <Constructor Init> </c>
    RULE_CONSTRUCTORINITOPT = 340,
    /// <c> <Constructor Init Opt> ::=  </c>
    RULE_CONSTRUCTORINITOPT2 = 341,
    /// <c> <Constructor Init> ::= &#39;:&#39; base &#39;(&#39; <Arg List Opt> &#39;)&#39; </c>
    RULE_CONSTRUCTORINIT_COLON_BASE_LPARAN_RPARAN = 342,
    /// <c> <Constructor Init> ::= &#39;:&#39; this &#39;(&#39; <Arg List Opt> &#39;)&#39; </c>
    RULE_CONSTRUCTORINIT_COLON_THIS_LPARAN_RPARAN = 343,
    /// <c> <Destructor Dec> ::= <Attrib Opt> <Mod Opt> &#39;~&#39; Identifier &#39;(&#39; &#39;)&#39; <Block> </c>
    RULE_DESTRUCTORDEC_TILDE_IDENTIFIER_LPARAN_RPARAN = 344,
    /// <c> <Struct Decl> ::= <Attrib Opt> <Mod Opt> struct Identifier <Class Base Opt> &#39;{&#39; <Class Item Decs Opt> &#39;}&#39; <Semicolon Opt> </c>
    RULE_STRUCTDECL_STRUCT_IDENTIFIER_LBRACE_RBRACE = 345,
    /// <c> <Array Initializer Opt> ::= <Array Initializer> </c>
    RULE_ARRAYINITIALIZEROPT = 346,
    /// <c> <Array Initializer Opt> ::=  </c>
    RULE_ARRAYINITIALIZEROPT2 = 347,
    /// <c> <Array Initializer> ::= &#39;{&#39; <Variable Initializer List Opt> &#39;}&#39; </c>
    RULE_ARRAYINITIALIZER_LBRACE_RBRACE = 348,
    /// <c> <Array Initializer> ::= &#39;{&#39; <Variable Initializer List> &#39;,&#39; &#39;}&#39; </c>
    RULE_ARRAYINITIALIZER_LBRACE_COMMA_RBRACE = 349,
    /// <c> <Variable Initializer List Opt> ::= <Variable Initializer List> </c>
    RULE_VARIABLEINITIALIZERLISTOPT = 350,
    /// <c> <Variable Initializer List Opt> ::=  </c>
    RULE_VARIABLEINITIALIZERLISTOPT2 = 351,
    /// <c> <Variable Initializer List> ::= <Variable Initializer> </c>
    RULE_VARIABLEINITIALIZERLIST = 352,
    /// <c> <Variable Initializer List> ::= <Variable Initializer List> &#39;,&#39; <Variable Initializer> </c>
    RULE_VARIABLEINITIALIZERLIST_COMMA = 353,
    /// <c> <Interface Decl> ::= <Attrib Opt> <Mod Opt> interface Identifier <Interface Base Opt> &#39;{&#39; <Interface Item Decs Opt> &#39;}&#39; <Semicolon Opt> </c>
    RULE_INTERFACEDECL_INTERFACE_IDENTIFIER_LBRACE_RBRACE = 354,
    /// <c> <Interface Base Opt> ::= &#39;:&#39; <Class Base List> </c>
    RULE_INTERFACEBASEOPT_COLON = 355,
    /// <c> <Interface Base Opt> ::=  </c>
    RULE_INTERFACEBASEOPT = 356,
    /// <c> <Interface Item Decs Opt> ::= <Interface Item Decs Opt> <Interface Item Dec> </c>
    RULE_INTERFACEITEMDECSOPT = 357,
    /// <c> <Interface Item Decs Opt> ::=  </c>
    RULE_INTERFACEITEMDECSOPT2 = 358,
    /// <c> <Interface Item Dec> ::= <Interface Method Dec> </c>
    RULE_INTERFACEITEMDEC = 359,
    /// <c> <Interface Item Dec> ::= <Interface Property Dec> </c>
    RULE_INTERFACEITEMDEC2 = 360,
    /// <c> <Interface Item Dec> ::= <Interface Event Dec> </c>
    RULE_INTERFACEITEMDEC3 = 361,
    /// <c> <Interface Item Dec> ::= <Interface Indexer Dec> </c>
    RULE_INTERFACEITEMDEC4 = 362,
    /// <c> <Interface Method Dec> ::= <Attrib Opt> <New Opt> <Type> Identifier &#39;(&#39; <Name Param List Opt> &#39;)&#39; <Interface Empty Body> </c>
    RULE_INTERFACEMETHODDEC_IDENTIFIER_LPARAN_RPARAN = 363,
    /// <c> <New Opt> ::= new </c>
    RULE_NEWOPT_NEW = 364,
    /// <c> <New Opt> ::=  </c>
    RULE_NEWOPT = 365,
    /// <c> <Interface Property Dec> ::= <Attrib Opt> <New Opt> <Type> Identifier &#39;{&#39; <Interface Accessors> &#39;}&#39; </c>
    RULE_INTERFACEPROPERTYDEC_IDENTIFIER_LBRACE_RBRACE = 366,
    /// <c> <Interface Indexer Dec> ::= <Attrib Opt> <New Opt> <Type> this &#39;[&#39; <Name Param List> &#39;]&#39; &#39;{&#39; <Interface Accessors> &#39;}&#39; </c>
    RULE_INTERFACEINDEXERDEC_THIS_LBRACKET_RBRACKET_LBRACE_RBRACE = 367,
    /// <c> <Interface Accessors> ::= <Attrib Opt> get <Interface Empty Body> </c>
    RULE_INTERFACEACCESSORS_GET = 368,
    /// <c> <Interface Accessors> ::= <Attrib Opt> set <Interface Empty Body> </c>
    RULE_INTERFACEACCESSORS_SET = 369,
    /// <c> <Interface Accessors> ::= <Attrib Opt> get <Interface Empty Body> <Attrib Opt> set <Interface Empty Body> </c>
    RULE_INTERFACEACCESSORS_GET_SET = 370,
    /// <c> <Interface Accessors> ::= <Attrib Opt> set <Interface Empty Body> <Attrib Opt> get <Interface Empty Body> </c>
    RULE_INTERFACEACCESSORS_SET_GET = 371,
    /// <c> <Interface Event Dec> ::= <Attrib Opt> <New Opt> event <Type> Identifier <Interface Empty Body> </c>
    RULE_INTERFACEEVENTDEC_EVENT_IDENTIFIER = 372,
    /// <c> <Interface Empty Body> ::= &#39;;&#39; </c>
    RULE_INTERFACEEMPTYBODY_SEMI = 373,
    /// <c> <Interface Empty Body> ::= &#39;{&#39; &#39;}&#39; </c>
    RULE_INTERFACEEMPTYBODY_LBRACE_RBRACE = 374,
    /// <c> <Enum Decl> ::= <Attrib Opt> <Mod Opt> enum Identifier <Enum Base Opt> <Enum Body> <Semicolon Opt> </c>
    RULE_ENUMDECL_ENUM_IDENTIFIER = 375,
    /// <c> <Enum Base Opt> ::= &#39;:&#39; <Integral Type> </c>
    RULE_ENUMBASEOPT_COLON = 376,
    /// <c> <Enum Base Opt> ::=  </c>
    RULE_ENUMBASEOPT = 377,
    /// <c> <Enum Body> ::= &#39;{&#39; <Enum Item Decs Opt> &#39;}&#39; </c>
    RULE_ENUMBODY_LBRACE_RBRACE = 378,
    /// <c> <Enum Body> ::= &#39;{&#39; <Enum Item Decs> &#39;,&#39; &#39;}&#39; </c>
    RULE_ENUMBODY_LBRACE_COMMA_RBRACE = 379,
    /// <c> <Enum Item Decs Opt> ::= <Enum Item Decs> </c>
    RULE_ENUMITEMDECSOPT = 380,
    /// <c> <Enum Item Decs Opt> ::=  </c>
    RULE_ENUMITEMDECSOPT2 = 381,
    /// <c> <Enum Item Decs> ::= <Enum Item Dec> </c>
    RULE_ENUMITEMDECS = 382,
    /// <c> <Enum Item Decs> ::= <Enum Item Decs> &#39;,&#39; <Enum Item Dec> </c>
    RULE_ENUMITEMDECS_COMMA = 383,
    /// <c> <Enum Item Dec> ::= <Attrib Opt> Identifier </c>
    RULE_ENUMITEMDEC_IDENTIFIER = 384,
    /// <c> <Enum Item Dec> ::= <Attrib Opt> Identifier &#39;=&#39; <Expression> </c>
    RULE_ENUMITEMDEC_IDENTIFIER_EQ = 385,
    /// <c> <Delegate Decl> ::= <Attrib Opt> <Mod Opt> delegate <Type> Identifier &#39;(&#39; <Name Param List Opt> &#39;)&#39; &#39;;&#39; </c>
    RULE_DELEGATEDECL_DELEGATE_IDENTIFIER_LPARAN_RPARAN_SEMI = 386,
    /// <c> <Attrib Opt> ::= <Attrib Opt> <Attrib Section> </c>
    RULE_ATTRIBOPT = 387,
    /// <c> <Attrib Opt> ::=  </c>
    RULE_ATTRIBOPT2 = 388,
    /// <c> <Attrib Section> ::= &#39;[&#39; <Attrib Target Spec Opt> <Attrib List> &#39;]&#39; </c>
    RULE_ATTRIBSECTION_LBRACKET_RBRACKET = 389,
    /// <c> <Attrib Section> ::= &#39;[&#39; <Attrib Target Spec Opt> <Attrib List> &#39;,&#39; &#39;]&#39; </c>
    RULE_ATTRIBSECTION_LBRACKET_COMMA_RBRACKET = 390,
    /// <c> <Attrib Target Spec Opt> ::= assembly &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_ASSEMBLY_COLON = 391,
    /// <c> <Attrib Target Spec Opt> ::= field &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_FIELD_COLON = 392,
    /// <c> <Attrib Target Spec Opt> ::= event &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_EVENT_COLON = 393,
    /// <c> <Attrib Target Spec Opt> ::= method &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_METHOD_COLON = 394,
    /// <c> <Attrib Target Spec Opt> ::= module &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_MODULE_COLON = 395,
    /// <c> <Attrib Target Spec Opt> ::= param &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_PARAM_COLON = 396,
    /// <c> <Attrib Target Spec Opt> ::= property &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_PROPERTY_COLON = 397,
    /// <c> <Attrib Target Spec Opt> ::= return &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_RETURN_COLON = 398,
    /// <c> <Attrib Target Spec Opt> ::= type &#39;:&#39; </c>
    RULE_ATTRIBTARGETSPECOPT_TYPE_COLON = 399,
    /// <c> <Attrib Target Spec Opt> ::=  </c>
    RULE_ATTRIBTARGETSPECOPT = 400,
    /// <c> <Attrib List> ::= <Attribute> </c>
    RULE_ATTRIBLIST = 401,
    /// <c> <Attrib List> ::= <Attrib List> &#39;,&#39; <Attribute> </c>
    RULE_ATTRIBLIST_COMMA = 402,
    /// <c> <Attribute> ::= <Qualified ID> &#39;(&#39; <Expression List> &#39;)&#39; </c>
    RULE_ATTRIBUTE_LPARAN_RPARAN = 403,
    /// <c> <Attribute> ::= <Qualified ID> &#39;(&#39; &#39;)&#39; </c>
    RULE_ATTRIBUTE_LPARAN_RPARAN2 = 404,
    /// <c> <Attribute> ::= <Qualified ID> </c>
    RULE_ATTRIBUTE = 405
} ;