using System;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public enum TTransitionStatus
    {
        Nil,
        None,
        Begin,
        End,
        Both,
    } // end TTransitionStatus

    public enum TCompileResult
    {
        Ok,
        CodeGenerationError,
        CompileError,
    } // end TCompileResult
}