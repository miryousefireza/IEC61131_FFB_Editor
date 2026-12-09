#ifndef SFCBase_H
#define SFCBase_H

// #include "POUBase.h"

// Forward declarations
class SFCStep;
class SFCTransition;
class SFCAction;
class SFCActionBlock;


// Callback function types
typedef bool (*CheckRestartFunc)(void* context);
typedef bool (*RunStepAdmitionFunc)(void* context);
typedef void (*SetStepRunSwitchFunc)(void* context, bool value);
typedef bool (*CheckTransitionForcedFunc)(void* context, int id);
typedef bool (*CheckTransitionConditionFunc)(void* context, int id);
typedef void (*RunActiveActionFunc)(void* context, int id);
typedef int  (*StructureInitFunc)(void* context);
typedef void (*VariableInitFunc)(void* context);
typedef void (*PreRunFunc)(void* context);
typedef void (*PostRunFunc)(void* context);

class SFCBase : public POUBase
{
public:
    SFCBase();
    ~SFCBase();                         // non‑virtual

    void Initialize();                  // no longer virtual
    void Finalize();                    // no longer virtual
    void Run();                         // no longer virtual
    void Resume();                      // no longer virtual

    void RemoveAliveAction(SFCActionBlock* setActionToBeRemoved);
    bool RestartSequence1();

    // Callback pointers (must be set by derived class)
    void* context;
    CheckRestartFunc          checkForRestart;
    RunStepAdmitionFunc       runStepAdmition;
    SetStepRunSwitchFunc      setStepRunSwitch;
    CheckTransitionForcedFunc checkIfTransitionIsForced;
    CheckTransitionConditionFunc checkTransitionCondition;
    RunActiveActionFunc       runActiveAction;
    StructureInitFunc         structureInit;
    VariableInitFunc          variableInit;
    PreRunFunc                preRun;
    PostRunFunc               postRun;

protected:
    // Data structures
    SFCStep** Steps;
    int StepsCount;
    SFCTransition** Transitions;
    int TransitionsCount;
    SFCAction** Actions;
    int ActionsCount;
    SFCActionBlock** actionBlocks;
    int actionBlocksCount;

    // SFCStep** activeSteps;
    // int activeStepsCount;
    // SFCStep** toBeActivatedSteps;
    // int toBeActivatedStepsCount;
    // SFCStep** toBeDeactivatedSteps;
    // int toBeDeactivatedStepsCount;
    // SFCActionBlock** aliveActionBlocks;
    // int aliveActionBlocksCount;
    // SFCActionBlock** toBeActivatedAliveActionBlocks;
    // int toBeActivatedAliveActionBlocksCount;

    SFCStepList activeSteps;
    SFCStepList toBeActivatedSteps;
    SFCStepList toBeDeactivatedSteps;
    SFCActionBlockList aliveActionBlocks;
    SFCActionBlockList toBeActivatedAliveActionBlocks;
    // std::list<SFCActionBlock*> aliveActionBlocks;
    // std::list<SFCActionBlock*> toBeActivatedAliveActionBlocks;

    // Internal methods
    void StructureFinalize();
    void DeactivateAll();
    void ActivateStartStep();
    void UpdateTimes();
    void RunMethod(bool resume);
    void DumpSteps();
};

#endif