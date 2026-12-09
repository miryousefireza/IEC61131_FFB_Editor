#ifndef SFCStep_H
#define SFCStep_H

// #include "BitStringFunctions.h"
// #include "TypeStructs.h"

class SFCActionBlock;
class SFCBase;
class SFCTransition;


class SFCStep
{
public:
    __Sfc_Activation* sfcActivation;
    bool toBeActivated;
    bool toBeDeactivated;

    SFCStep();
    SFCStep(void* owner);
    ~SFCStep();

    void Activated();
    void Deactivated();
    TimeDifference UpdateTime();
    static TimeValue GetCurrentTime();
    void Run();
    bool IsActive();
    void ActivateAndRun(SFCActionBlockList& aliveActionBlocks);
    void ActivateDeactivateRelatedSteps(SFCBase* sfcBase,
                                        SFCStepList& toBeActivatedSteps,
                                        SFCStepList& toBeDeactivatedSteps);
    void Deactivate();
    void ResetAction();

    // Getters/Setters
    TimeDifference GetTotalActivationTime();
    TimeValue GetLastActivatedTime();
    TimeDifference GetElapsedTime();
    void SetActivationVariable(__Sfc_Activation* val);
    bool GetToBeActivated() const;
    bool GetToBeDeactivated() const;
    void SetToBeActivated(bool val);
    void SetToBeDeactivated(bool val);

    char* GetVariableName() { return VariableName; }
    SFCActionBlock** actionBlocks;
    int actionBlocksCount;
    char VariableName[MAX_NAME_LEN];
    int ID;
    void* Owner;
    SFCTransition** FollowingTransitions;
    int FollowingTransitionsCount;
    int m_id;

private:
    void AddAliveActionBlock(SFCActionBlockList& aliveActionBlocks, SFCActionBlock* toBeAdded);
};

#endif