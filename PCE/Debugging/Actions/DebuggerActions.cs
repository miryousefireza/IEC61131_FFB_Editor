namespace DXS.PCE.Debugging.Actions
{
    public enum DebuggerActions
    {
        Done = -2,
        StepIn = 0,
        StepOut = 1,
        StepOver = 2,
        Run = 3,
        InternalUseReserved = 4,  
        Attach = 5,
        Detach = 6 ,
        Pause = 7,
        SetBreakPoint = 8,
        ClearBreakPoint = 9,
        ClearAllBreakPoints = 10,
        RunToCursor = 11,
        HitLocation = 12
    }
}
