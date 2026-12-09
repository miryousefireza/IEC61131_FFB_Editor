using System;
using DXS.PCE.DataTypes;

namespace DXS.PCE.FFB.ST_IL.Blocks.Scops.VarableScope
{
    public static class VariableCodeGenerator
    {
        private readonly static string[] numericTypes = { "SINT", "INT", "DINT", "LINT",
                                                        "USINT", "UINT", "UDINT", "ULINT",
                                                        "REAL", "LREAL"};

        private static readonly string[] dateType = {"DATE", "TIME_OF_DAY", "TOD", "DATE_AND_TIME", "DT"};

        private static readonly string[] bitType = { "BYTE", "WORD", "DWORD", "LWORD"};
        private static readonly string boolvar = "bool";
        
        public static string getVariabeDeclerationCode( VariableBase variable)
        {
            string code = "\t\t" + variable.Name + " : " + variable.TypeName  + ":=";

            if( isNumericVariable( variable.TypeName ) )
            {
                code += variable.TypeName + "#" + ((Convert.ToInt64(variable.InitialValue) >= 0) ? "+" : "-") + variable.InitialValue;   
            }
            else if( isDateVariable( variable.TypeName ))
            {
                
            }else if( isBoolVariable( variable.TypeName ) )
            {
                code += variable.TypeName + "#" + variable.InitialValue;
            }
            
            return code + ";\n";
        }

        private static bool isBoolVariable( string name )
        {
            return name.ToLower().Equals( boolvar );
        }

        private static bool isNumericVariable(  string  typeName )
        {
            foreach( string s in numericTypes )
                if( typeName.ToLower().Equals(s.ToLower()))
                    return true;
            return false;
        }

        private static bool isDateVariable(string typeName)
        {
            foreach (string s in dateType)
                if (typeName.ToLower().Equals(s.ToLower()))
                    return true;
            return false;
        }

        private static bool isBitVariable(string typeName)
        {
            foreach (string s in bitType)
                if (typeName.ToLower().Equals(s.ToLower()))
                    return true;
            return false;
        }
    }
}