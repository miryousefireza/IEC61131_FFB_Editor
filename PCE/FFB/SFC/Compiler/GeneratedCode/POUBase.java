/*
 * Created on Jan 3, 2005
 *
 * TODO To change the template for this generated file go to
 * Window - Preferences - Java - Code Style - Code Templates
 */

/**
 * @author mehdi
 *
 * TODO To change the template for this generated type comment go to
 * Window - Preferences - Java - Code Style - Code Templates
 */
public class SFCBase {
	public CSFCStep[] Steps;
	public int StepCount;
	
	public CSFCTransition[] Transitions;
	public int TransitionCount;
	
	public POUBase[] FunctionBlocks;
	public int FunctionBlockCount;
	public CSFCAction[] Actions;
	public int ActionCount;
    public CSFCActionBlock[] ActionBlocks;
	public int ActionBlockCount;

	public CLocalVariableManager LocalVariableManager;
	
	public int ResetVariableAddress;

    public SFCBase() {
        m_nLanguageCode = LANG_SFC;
    }

    public void Init(long UnitId){
        m_nId = UnitId;
        m_nMonitSessionId = UnitId;
	    VariableInit(UnitId);
        LookupInit();
        StructureInit();
        StructureFinalize();
	    Steps[1].ToBeActivated = TRUE; // Activate start step
    printf("\nSFC base initialization finished.");
    }


    public void Run()
    {
	    for(int __i = 0; __i < FunctionBlockCount; __i++)
		    FunctionBlocks[__i].ProcessCommissioning();
	    ReadInput();
	    UpdateStepTimes();
	    CheckStoredActions();
	    CheckTransitions();
	    RunActiveActions();
	    WriteOutput();
    }

    public void Reset()
    {
	    int __i;
	    for(__i = 0; __i < ActionCount; __i++) {
		    Actions[__i].Active = FALSE;
		    Actions[__i].Stored = FALSE;
	    }
	    for(__i = 0; __i < StepCount; __i++) {
		    Steps[__i].Deactivate();
		    Steps[__i].ToBeActivated = FALSE;
		    Steps[__i].ToBeDeactivated = FALSE;
	    }
	    VariableReset();
	    Steps[1].ToBeActivated = TRUE; // Activate start step
    }

    //Init
    int VariableReset() {
        return 0;
    } //virtual 

    int VariableInit(long UnitId) {
        return 0;
    } //virtual 

    int LookupInit() {
        return 0;
    } //virtual 

    int StructureInit() {
        return 0;
    } //virtual 

    protected void StructureFinalize(){
	    for (int __i = 0; __i < StepCount; __i++)
		    for (int __j = 0; __j < Steps[__i].TransitionCount; __j++)
                Steps[__i].Transitions[__j].UpStepCount++;
	    for (__i = 0; __i < TransitionCount; __i++) {
		    Transitions[__i].UpSteps = new CSFCStep[Transitions[__i].UpStepCount];
		    Transitions[__i].UpStepCount = 0;
	    }
        for (__i = 0; __i < StepCount; __i++) {
		    for (int __j = 0; __j < Steps[__i].TransitionCount; __j++)
                Steps[__i].Transitions[__j].UpSteps[Steps[__i].Transitions[__j].UpStepCount++] = Steps[__i];
	    }
    }

    //Run
    void ReadInput() {}; //virtual 
	void WriteOutput() {}; //virtual 
    
    protected void CheckStoredActions() {
        // Check to see if it is time for "stored and time delayed" actions to be activated
        // Check to see if it is time for "stored and time limited" actions to be deactivated
        for (int __i = 0; __i < ActionCount; __i++)
            if (Actions[__i].Stored)
                if (Actions[__i].IsActivationTime()) {
                    Actions[__i].Stored = FALSE;
                    Actions[__i].Active = TRUE;
                    Actions[__i].Delayed = FALSE;
                }
                else if (Actions[__i].IsDeactivationTime()) {
                    Actions[__i].Stored = FALSE;
                    Actions[__i].Active = FALSE;
                }
    }

    protected void RunActiveActions() {
        for (int __i = 0; __i < ActionCount; __i++)
            if (Actions[__i].Active) {
                Actions[__i].Run();
		    }
    }

    protected void CheckTransitions() {
        if (ResetVariableAddress >= 0)
		    if (LocalVariableManager.GetValue(ResetVariableAddress).BOOLValue == TRUE) {
			    Reset();
			    return;
		    }

	    // Decide that which steps are to be activated and which steps are to be deactivated
        bool AllUpStepsActive;
        for (int __i = 0; __i < StepCount; __i++) {
            for (int __j = 0; Steps[__i].Active && (__j < Steps[__i].TransitionCount); __j++) {
                AllUpStepsActive = TRUE;
                for (int k = 0; k < Steps[__i].Transitions[__j].UpStepCount; k++) {
                    if(!Steps[__i].Transitions[__j].UpSteps[k].Active) {
					    AllUpStepsActive = FALSE;
					    break;
				    }
			    }
                if (AllUpStepsActive && Steps[__i].Transitions[__j].CheckCondition()) {
                    Steps[__i].ToBeDeactivated = TRUE;
                    for (k = 0; k < Steps[__i].Transitions[__j].DownStepCount; k++)
                        Steps[__i].Transitions[__j].DownSteps[k].ToBeActivated = TRUE;
                    break;
                }
            }
	    }
        // Update Steps list
        for (__i = 0; __i < StepCount; __i++)
            if (Steps[__i].ToBeDeactivated) {
                Steps[__i].ToBeDeactivated = FALSE;
                if (Steps[__i].Active) {
                    Steps[__i].Deactivate();
			    }
            }
        for (__i = 0; __i < StepCount; __i++)
            if (Steps[__i].ToBeActivated) {
                Steps[__i].ToBeActivated = FALSE;
                if (!Steps[__i].Active) {
                    Steps[__i].Activate();
//    printf("\n%d %dSteps[%d]", StepCount, TransitionCount, __i);
			    }
            }
    }

    protected void UpdateStepTimes()
    {
	    for(int __i = 0; __i < StepCount; __i++)
		    Steps[__i].UpdateTime();
    }

}


