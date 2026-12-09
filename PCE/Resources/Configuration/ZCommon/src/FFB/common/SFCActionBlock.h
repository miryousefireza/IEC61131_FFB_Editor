#ifndef SFCACTIONBLOCK_H_
#define SFCACTIONBLOCK_H_

// class SFCBase;   // forward declaration

class SFCActionBlock
{
public:
    __Sfc_Activation* sfcActivation;
    bool toBeActivated;
    bool toBeDeactivated;

    SFCActionBlock(ActionQualifier aQ, SFCAction* action, bool isVariableTime);
    ~SFCActionBlock();

    void Activate();
    void Deactivate();
    void Run();
    bool IsActive();
    void ResetAction();
    TimeDifference UpdateTime();
    static TimeValue GetCurrentTime();

    void SetActivationVariable(__Sfc_Activation* val);
    void SetSFCBase(SFCBase* that);
    SFCBase* GetSFCBase();
    double GetActionTime();
    void SetActionTimeVariable(double* val);
    void SetActionTime(double val);
    void SetIsVariableTime(bool val);
    void SetVariableName(char* val);
    void SetIsBooleanAction(bool val);
    void SetBooleanVariable(bool* val);
    void SetByteVariable(Unsigned8* val);
    void SetBooleanVariableName(char* val);
    void ResetBooleanVariable();

    ActionQualifier GetActionQualifier();
    char* GetVariableName();
    SFCAction* GetAction();
    bool GetIsVariableTime();
    bool GetToBeActivated();
    bool GetToBeDeactivated();
    void SetToBeDeactivated(bool val);
    TimeValue GetLastActivatedTime();
    TimeDifference GetTotalActivationTime();
    TimeDifference GetElapsedTime();
    void SetToBeActivated(bool val);
    SFCBase* sfcBase;

private:
    ActionQualifier actionQualifier;
    SFCAction* action;
    bool isVariableTime;
    bool IsBooleanAction;
    bool* BooleanVariable;
    Unsigned8* ByteVariable;
    char booleanVariableName[MAX_NAME_LEN];
    double* actionTimeVariable;
    double actionTime;
    char variableName[MAX_NAME_LEN];

    bool alive;
    TimeValue activationCalledTime;
    bool firstTime;

    void RunAction();
    void Activated();
    void Deactivated();
};

#endif