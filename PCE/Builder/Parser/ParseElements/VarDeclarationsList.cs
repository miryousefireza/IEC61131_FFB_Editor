using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    //public abstract class IO_Var_declarations : Var_declarations
    //{
    //    public IO_Var_declarations(Verifier pVerifier) : base(pVerifier) { }
    //}
    ///// <summary>
    /// Parse element representing "InputVarDeclarations"
    /// </summary>
    /// <summary>
    /// Parse element representing base class for "IO_Var_declarations"
    /// </summary>
    //public abstract class Other_Var_declarations : Var_declarations
    //{
    //    public Other_Var_declarations(Verifier pVerifier) : base(pVerifier) { }
    //}
    ///// <summary>
    ///// Parse element representing "InputVarDeclarations"
    ///// </summary>
    //public class TempVarDeclarations : Other_Var_declarations
    //{
    //    public TempVarDeclarations(Verifier pVerifier, bool pRetain, bool pConstant, Var_init_decls pVar_init_decls)
    //        : base(pVerifier)
    //    {
    //        verifier = pVerifier;
    //        Declarations = pVar_init_decls;
    //        retain = pRetain;
    //        constant = pConstant;
    //    }
    //    /// <summary>
    //    /// Overrided Verify
    //    /// </summary>
    //    /// <returns></returns>
    //    public override bool Verify()
    //    {
    //        bool result = true;
    //        if (!verifier.VerifyAndAddInputVarList(BlockDepository, constant, retain, Declarations))
    //            result = false;
    //        return result;
    //    }
    //}
    ///// <summary>
    ///// Parse element representing "InputVarDeclarations"
    ///// </summary>
    //public class InputVarDeclarations : IO_Var_declarations
    //{
    //    public InputVarDeclarations(Verifier pVerifier, bool pRetain, bool pConstant, Var_init_decls pVar_init_decls)
    //        : base(pVerifier)
    //    {
    //        verifier = pVerifier;
    //        Declarations = pVar_init_decls;
    //        retain = pRetain;
    //        constant = pConstant;
    //    }
    //    /// <summary>
    //    /// Overrided Verify
    //    /// </summary>
    //    /// <returns></returns>
    //    public override bool Verify()
    //    {
    //        bool result = true;
    //        if (!verifier.VerifyAndAddInputVarList(BlockDepository, constant, retain, Declarations))
    //            result = false;
    //        return result;
    //    }
    //}
    ///// <summary>
    ///// Parse element representing "OutputVarDeclarations"
    ///// </summary>
    //public class OutputVarDeclarations : IO_Var_declarations
    //{
    //    //public Var_init_decls Declarations;
    //    public OutputVarDeclarations(Verifier pVerifier, bool pRetain, bool pConstant, Var_init_decls pVar_init_decls)
    //        : base(pVerifier)
    //    {
    //        verifier = pVerifier;
    //        Declarations = pVar_init_decls;
    //        retain = pRetain;
    //        constant = pConstant;
    //    }
    //    /// <summary>
    //    /// Overrided Verify
    //    /// </summary>
    //    /// <returns></returns>
    //    public override bool Verify()
    //    {
    //        bool result = true;
    //        if (!verifier.VerifyAndAddOutputVarList(BlockDepository, constant, retain, Declarations))
    //            result = false;
    //        return result;
    //    }
    //}
    ///// <summary>
    ///// Parse element representing "InputOutputVarDeclarations"
    ///// </summary>
    //public class InputOutputVarDeclarations : IO_Var_declarations
    //{
    //    //public Var_init_decls Declarations;
    //    public InputOutputVarDeclarations(Verifier pVerifier, bool pRetain, bool pConstant, Var_init_decls pVar_init_decls)
    //        : base(pVerifier)
    //    {
    //        verifier = pVerifier;
    //        Declarations = pVar_init_decls;
    //        retain = pRetain;
    //        constant = pConstant;
    //    }
    //    /// <summary>
    //    /// Overrided Verify
    //    /// </summary>
    //    /// <returns></returns>
    //    public override bool Verify()
    //    {
    //        if (!verifier.VerifyAndAddInOutVarList(BlockDepository, constant, retain, this.Declarations))
    //            return false;
    //        return true;
    //    }
    //}
    ///// <summary>
    ///// Parse element representing "ExternalVarDeclarations"
    ///// </summary>
    //public class ExternalVarDeclarations : Var_declarations
    //{
    //    //public Var_init_decls Declarations;
    //    public ExternalVarDeclarations(Verifier pVerifier, bool pConstant, Var_init_decls pVar_init_decls)
    //        : base(pVerifier)
    //    {
    //        verifier = pVerifier;
    //        Declarations = pVar_init_decls;
    //        constant = pConstant;
    //    }
    //    /// <summary>
    //    /// Overrided Verify
    //    /// </summary>
    //    /// <returns></returns>
    //    public override bool Verify()
    //    {
    //        bool result = true;
    //        if (!verifier.VerifyAndAddExternalVarList(BlockDepository, constant, false, Declarations))
    //            result = false;
    //        return result;
    //    }
    //}
    ///// <summary>
    ///// Parse element representing "LocalVarDeclarations"
    ///// </summary>
    //public class LocalVarDeclarations : Var_declarations
    //{
    //    //public Var_init_decls Declarations;
    //    public LocalVarDeclarations(Verifier pVerifier)
    //        : base(pVerifier)
    //    {
    //        verifier = pVerifier;
    //    }
    //    public LocalVarDeclarations(Verifier pVerifier, bool pRetain, bool pConstant, Var_init_decls pVar_init_decls)
    //        : base(pVerifier)
    //    {
    //        verifier = pVerifier;
    //        Declarations = pVar_init_decls;
    //        retain = pRetain;
    //        constant = pConstant;
    //    }
    //    /// <summary>
    //    /// Overrided Verify
    //    /// </summary>
    //    /// <returns></returns>
    //    public override bool Verify()
    //    {
    //        bool result = true;
    //        if (!verifier.VerifyAndAddLocalVarList(BlockDepository, constant, retain, Declarations))
    //            result = false;
    //        return result;
    //    }
    //}
    /*public class Io_var_declarations
    {
        public InputVarDeclarations			inputvarDeclarations;
        public OutputVarDeclarations		outputvarDeclarations;
        public InputOutputVarDeclarations	inputoutputvarDeclarations;
        public Io_var_declarations(	InputVarDeclarations		pInputVar_init_decls,
                                    OutputVarDeclarations		pOutputVar_init_decls,
                                    InputOutputVarDeclarations	pInputoutputVar_init_decls)
        {
            inputvarDeclarations		= pInputVar_init_decls;
            outputvarDeclarations		= pOutputVar_init_decls;
            inputoutputvarDeclarations	= pInputoutputVar_init_decls;
        }
    }*/

    public class VarDeclarationsList : PositionableList
    {
        public VarDeclarationsList(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Var_declarations this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Var_declarations)(List[index]);
                return null;
            }
        }
        public List<string> VarNames
        {
            get
            {
                List<string> varNames = new List<string>();
                foreach (Var_declarations var_decls in this)
                    varNames.AddRange(var_decls.VarNames.ToArray());
                return varNames;
            }
        }
        public bool Add(Var_declarations varDeclarations)
        {
            if (List.IndexOf(varDeclarations) >= 0)
                return false; // element already exists

            List.Add(varDeclarations);
            return true;
        }

        public bool Add(VarDeclarationsList varDeclarationlist)
        {
            foreach (Var_declarations var_declarations in varDeclarationlist)
            {
                if (!this.Add(var_declarations))
                    return false;
            }
            return true;
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        
        public override bool Verify()
        {
            bool result = true;
            foreach (Var_declarations var_declarations in this)
            {
                if (!var_declarations.Verify())
                    result = false;
            }
            return result;
        }
    }

}