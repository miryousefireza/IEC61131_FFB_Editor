// #include "SFCActionBlock.h"
// #include <time.h>
// #include "SFCTIMEDEFF.h"
// #include "BitStringFunctions.h"
// #include "STD_FBN.h"
// #include "SFCBase.h"   // for access to RemoveAliveAction

// TimeDifference operator+(TimeDifference first, TimeDifference second);

SFCActionBlock::SFCActionBlock(ActionQualifier aQ, SFCAction *action, bool isVariableTime)
    : alive(false),
      firstTime(true)
{
    this->actionQualifier = aQ;
    this->action = action;
    BooleanVariable = 0;
    ByteVariable = 0;
    sfcActivation = NULL;
    activationCalledTime = 0;
    sfcBase = reinterpret_cast<SFCBase *>(action->Owner);
}

SFCActionBlock::~SFCActionBlock()
{
}

void SFCActionBlock::Activate()
{
    switch (actionQualifier)
    {
    case N:
    {
        Activated();
        break;
    }
    case S:
    {
        if (!alive)
        {
            alive = true;
            if (action->GetLastRunningActionBlock() == NULL)
                action->SetLastRunningActionBlock(this);
            //   else
            //   log_print("Error in SFCSetActionBlock \n");
            Activated();
        }
        break;
    }
    case R:
    {
        Activated();
        break;
    }
    case L:
        if (!alive)
        {
            alive = true;
            activationCalledTime = GetCurrentTime();
            Activated();
        }
        break;

    case D:
        if (!alive)
        {
            activationCalledTime = GetCurrentTime();
            alive = true;
        }
        break;

    case P:
        Activated();
        break;

    case SD:
        if (!alive)
        {
            activationCalledTime = GetCurrentTime();
            alive = true;
            if (action->GetLastRunningActionBlock() == NULL)
                action->SetLastRunningActionBlock(this);
            // else
            // log_print("Error in SD \n");
        }
        break;

    case DS:
        if (!alive)
        {
            alive = true;
            activationCalledTime = GetCurrentTime();
            if (action->GetLastRunningActionBlock() == NULL)
                action->SetLastRunningActionBlock(this);
            // else
            //    log_print("Error in DS \n");
        }
        break;

    case SL:
        if (!alive)
        {
            alive = true;
            activationCalledTime = GetCurrentTime();
            if (action->GetLastRunningActionBlock() == NULL)
                action->SetLastRunningActionBlock(this);
            //  else
            //      log_print("Error in SL \n");
            Activated();
        }
        break;

    default:
        break;
    }
}

void SFCActionBlock::Deactivate()
{
    switch (actionQualifier)
    {
    case N:
        Deactivated();
        ResetBooleanVariable();
        break;

    case S:
        // DO Nothing
        break;

    case R:
        Deactivated();
        ResetBooleanVariable();
        break;

    case L:
        alive = false;
        Deactivated();
        ResetBooleanVariable();
        Deactivated();
        break;

    case D:
        alive = false;
        Deactivated();
        ResetBooleanVariable();
        break;

    case P:
        Deactivated();
        ResetBooleanVariable();
        firstTime = true;
        break;

    case SD:
        // DO Nothing
        break;

    case DS:
        if (!IsActive())
            ResetAction();
        break;

    case SL:
        // DO Nothing
        break;

    default:
        break;
    }
}

void SFCActionBlock::Run()
{
    switch (actionQualifier)
    {
    case N:
        if (IsActive())
            RunAction();
        break;

    case S:
        if (IsActive())
        {
            if (!sfcActivation->active)
                Activated();
            RunAction();
        }
        break;

    case R:
        if (IsActive())
        {
            SFCActionBlock *last = action->GetLastRunningActionBlock();
            if (last != NULL)
                last->ResetAction();
        }
        break;

    case L:
    {
        TimeValue diff = GetCurrentTime() - activationCalledTime;
        if (alive && diff > GetActionTime())
        {
            ResetBooleanVariable();
            Deactivated();
            return;
        }
        if (!IsActive())
            return;
        RunAction();
        break;
    }

    case D:
        if (!IsActive())
            return;
        else
        {
            if (!sfcActivation->active)
                Activated();
            RunAction();
        }
        break;

    case P:
        if (!IsActive())
            return;
        RunAction();
        firstTime = false;
        break;

    case SD:
        if (!IsActive())
            return;
        if (!sfcActivation->active)
            Activated();
        RunAction();
        break;

    case DS:
        if (!IsActive())
            return;
        RunAction();
        break;

    case SL:
        if (!IsActive())
            ResetAction();
        else
            RunAction();
        break;

    default:
        break;
    }
}

bool SFCActionBlock::IsActive()
{
    TimeValue diff;
    switch (actionQualifier)
    {
    case N:
        return sfcActivation->active;

    case S:
        return alive;

    case R:
        return sfcActivation->active;

    case L:
        diff = GetCurrentTime() - activationCalledTime;
        return (alive && diff <= GetActionTime());

    case D:
        diff = GetCurrentTime() - activationCalledTime;
        return (alive && diff >= (TimeValue)GetActionTime());

    case P:
        return (sfcActivation->active && firstTime);

    case SD:
        diff = GetCurrentTime() - activationCalledTime;
        return (alive && diff >= (TimeValue)GetActionTime());

    case DS:
        diff = GetCurrentTime() - activationCalledTime;
        return (alive && diff >= (TimeValue)GetActionTime());

    case SL:
        diff = GetCurrentTime() - activationCalledTime;
        return (alive && diff <= (TimeValue)GetActionTime());

    default:
        return false;
    }
}

void SFCActionBlock::ResetAction()
{
    switch (actionQualifier)
    {
    case N:
    case L:
    case D:
    case P:
        // DO Nothing
        break;

    case S:
        alive = false;
        if (action->GetLastRunningActionBlock() == this)
            action->SetLastRunningActionBlock(NULL);
        if (sfcBase)
            sfcBase->RemoveAliveAction(this);
        Deactivated();
        ResetBooleanVariable();
        break;

    case R:
        // DO Nothing
        break;

    case SD:
        alive = false;
        if (action->GetLastRunningActionBlock() == this)
            action->SetLastRunningActionBlock(NULL);
        if (sfcBase)
            sfcBase->RemoveAliveAction(this);
        Deactivated();
        ResetBooleanVariable();
        break;

    case DS:
        alive = false;
        if (action->GetLastRunningActionBlock() == this)
            action->SetLastRunningActionBlock(NULL);
        if (sfcBase)
            sfcBase->RemoveAliveAction(this);
        Deactivated();
        ResetBooleanVariable();
        break;

    case SL:
        alive = false;
        if (action->GetLastRunningActionBlock() == this)
            action->SetLastRunningActionBlock(NULL);
        if (sfcBase)
            sfcBase->RemoveAliveAction(this);
        Deactivated();
        ResetBooleanVariable();
        break;

    default:
        break;
    }
}

void SFCActionBlock::ResetBooleanVariable()
{
    if (IsBooleanAction)
    {
        if (BooleanVariable != 0)
            *(BooleanVariable) = false;
        else if (ByteVariable != 0)
            *(ByteVariable) = 0;
    }
}

/************************SFCActivable************************** */
// 1 (Activated)
void SFCActionBlock::Activated()
{
    if (sfcActivation->active)
        return;
    sfcActivation->active = true;
    sfcActivation->lastActivatedTime = GetCurrentTime();
    sfcActivation->elapsedTime = DateTimeUtil::MakeTime(0);
}

// 2 (Deactivated)

void SFCActionBlock::Deactivated()
{
    sfcActivation->active = false;
    TimeDifference elapsed = UpdateTime();
    sfcActivation->totalActivationTime = sfcActivation->totalActivationTime + elapsed;
    sfcActivation->elapsedTime = DateTimeUtil::MakeTime(0);
}

// 3 (GetCurrentTime)

TimeValue SFCActionBlock::GetCurrentTime()
{
    return GetTimeStamp();
}

// 4 (UpdateTime)
TimeDifference SFCActionBlock::UpdateTime()
{
    if (!IsActive())
    {
        sfcActivation->totalActivationTime = sfcActivation->totalActivationTime + sfcActivation->elapsedTime;
        sfcActivation->elapsedTime = DateTimeUtil::MakeTime(0);
    }
    else
    {
        TimeValue now = GetCurrentTime();
        TimeValue diff = now - sfcActivation->lastActivatedTime;
        sfcActivation->elapsedTime = DateTimeUtil::MakeTime(diff);
    }
    return sfcActivation->elapsedTime;
}

void SFCActionBlock::RunAction()
{
    if (!IsBooleanAction)
    {
        if (sfcBase && sfcBase->runActiveAction)
        {
            sfcBase->runActiveAction(sfcBase->context, action->ActionID);
        }
        else
        {
            log_print("ERROR: runActiveAction or sfcBase is NULL\n");
        }
    }
    else
    {
        if (BooleanVariable)
            *BooleanVariable = true;
        else if (ByteVariable)
            *ByteVariable = 1;
    }
}

double SFCActionBlock::GetActionTime()
{
    if (GetIsVariableTime())
        return *actionTimeVariable;
    else
        return actionTime;
}

// Setter Method

void SFCActionBlock::SetSFCBase(SFCBase *that)
{
    sfcBase = that;
}

void SFCActionBlock::SetToBeDeactivated(bool val)
{
    toBeDeactivated = val;
}

// Getter Method

SFCBase *SFCActionBlock::GetSFCBase()
{
    return sfcBase;
}

ActionQualifier SFCActionBlock::GetActionQualifier() { return actionQualifier; }
char *SFCActionBlock::GetVariableName() { return variableName; }
SFCAction *SFCActionBlock::GetAction() { return action; }
bool SFCActionBlock::GetIsVariableTime() { return isVariableTime; }

bool SFCActionBlock::GetToBeActivated()
{
    return toBeActivated;
}

bool SFCActionBlock::GetToBeDeactivated()
{
    return toBeDeactivated;
}

// ==================== ====================
void SFCActionBlock::SetActivationVariable(__Sfc_Activation *val)
{
    sfcActivation = val;
}

void SFCActionBlock::SetVariableName(char *val)
{
    strncpy(variableName, val, MAX_NAME_LEN - 1);
}

void SFCActionBlock::SetIsBooleanAction(bool val)
{
    IsBooleanAction = val;
}

void SFCActionBlock::SetActionTime(double val)
{
    actionTime = val;
}

void SFCActionBlock::SetActionTimeVariable(double *val)
{
    actionTimeVariable = val;
    isVariableTime = true;
}

void SFCActionBlock::SetBooleanVariable(bool *val)
{
    BooleanVariable = val;
}

void SFCActionBlock::SetByteVariable(Unsigned8 *val)
{
    ByteVariable = val;
}

void SFCActionBlock::SetBooleanVariableName(char *val)
{
    strncpy(booleanVariableName, val, MAX_NAME_LEN - 1);
}

void SFCActionBlock::SetToBeActivated(bool val)
{
    toBeActivated = val;
}

TimeValue SFCActionBlock::GetLastActivatedTime()
{
    return sfcActivation ? sfcActivation->lastActivatedTime : 0;
}

TimeDifference SFCActionBlock::GetTotalActivationTime()
{
    return sfcActivation ? sfcActivation->totalActivationTime : DateTimeUtil::MakeTime(0);
}

TimeDifference SFCActionBlock::GetElapsedTime()
{
    return sfcActivation ? sfcActivation->elapsedTime : DateTimeUtil::MakeTime(0);
}

/*
TimeDifference operator+(TimeDifference first, TimeDifference second)
{
    TimeDifference sum;
    sum.numberOfDays = first.numberOfDays + second.numberOfDays;
    Unsigned32 temp = first.numberOfMilliseconds + second.numberOfMilliseconds;
    sum.numberOfDays += temp / (24 * 60 * 60 * 1000);
    sum.numberOfMilliseconds = temp % (24 * 60 * 60 * 1000);

    return sum;
} */
