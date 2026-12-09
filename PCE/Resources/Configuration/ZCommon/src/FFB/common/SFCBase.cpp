// #include "SFCBase.h"
// #include "SFCStep.h"
// #include "SFCTransition.h"
// #include "SFCActionBlock.h"
// #include "SFCAction.h"

// #ifdef DUMP_INFO
// #include "iostream"
// using namespace std;
// #endif

using namespace std;

SFCBase::SFCBase()
{
    Steps = NULL;
    StepsCount = 0;
    Transitions = NULL;
    TransitionsCount = 0;
    Actions = NULL;
    ActionsCount = 0;
    actionBlocks = NULL;
    actionBlocksCount = 0;

    activeSteps.clear();
    aliveActionBlocks.clear();
    toBeActivatedSteps.clear();
    toBeDeactivatedSteps.clear();
    toBeActivatedAliveActionBlocks.clear();

    // Initialize all callbacks to NULL
    context = NULL;
    checkForRestart = NULL;
    runStepAdmition = NULL;
    setStepRunSwitch = NULL;
    checkIfTransitionIsForced = NULL;
    checkTransitionCondition = NULL;
    runActiveAction = NULL;
    structureInit = NULL;
    variableInit = NULL;
    preRun = NULL;
    postRun = NULL;
}

SFCBase::~SFCBase()
{
}

void SFCBase::Initialize()
{
    log_print("SFCBase::Initialize START\n");
    // Callbacks must be set by derived class (SFC1 does this)
    if (structureInit)
        structureInit(context);
    if (variableInit)
        variableInit(context);
    StructureFinalize();
    ActivateStartStep();
    log_print("SFCBase::Initialize END\n");
}

void SFCBase::Finalize()
{
/*
    for (int i = 0; i < ActionsCount; ++i)
    {
        delete[] Actions[i]->VariableName;
        delete Actions[i];
    }
    delete[] Actions;

    for (int i = 0; i < actionBlocksCount; ++i)
        delete actionBlocks[i];
    delete[] actionBlocks;

    for (int i = 0; i < StepsCount; ++i)
    {
        delete[] Steps[i]->VariableName;
        if (Steps[i]->actionBlocksCount != 0)
            delete[] Steps[i]->actionBlocks;
        if (Steps[i]->FollowingTransitionsCount != 0)
            delete[] Steps[i]->FollowingTransitions;
        delete Steps[i];
    }
    delete[] Steps;

    for (int i = 0; i < TransitionsCount; ++i)
    {
        delete[] Transitions[i]->Transition;
        if (Transitions[i]->DownStepsCount != 0)
            delete[] Transitions[i]->DownSteps;
        if (Transitions[i]->UpStepsCount != 0)
            delete[] Transitions[i]->UpSteps;
        delete Transitions[i];
    }
    delete[] Transitions;
*/

    for (int i = 0; i < ActionsCount; ++i)
    {
        Actions[i]->~SFCAction();
        z_cpp_delete(Actions[i], sizeof(SFCAction));
    }
    z_cpp_delete_arr(Actions, ActionsCount * sizeof(SFCAction*));

    for (int i = 0; i < actionBlocksCount; ++i)
    {
        actionBlocks[i]->~SFCActionBlock();
        z_cpp_delete(actionBlocks[i], sizeof(SFCActionBlock));
    }
    z_cpp_delete_arr(actionBlocks, actionBlocksCount * sizeof(SFCActionBlock*));

    for (int i = 0; i < StepsCount; ++i)
    {
        if (Steps[i]->actionBlocksCount != 0)
            z_cpp_delete_arr(Steps[i]->actionBlocks, Steps[i]->actionBlocksCount * sizeof(SFCActionBlock*));
        if (Steps[i]->FollowingTransitionsCount != 0)
            z_cpp_delete_arr(Steps[i]->FollowingTransitions, Steps[i]->FollowingTransitionsCount * sizeof(SFCTransition*));
        Steps[i]->~SFCStep();                
        z_cpp_delete(Steps[i], sizeof(SFCStep));
    }
    z_cpp_delete_arr(Steps, StepsCount * sizeof(SFCStep*));

    for (int i = 0; i < TransitionsCount; ++i)
    {
        if (Transitions[i]->DownStepsCount != 0)
            z_cpp_delete_arr(Transitions[i]->DownSteps, Transitions[i]->DownStepsCount * sizeof(SFCStep*));
        if (Transitions[i]->UpStepsCount != 0)
            z_cpp_delete_arr(Transitions[i]->UpSteps, Transitions[i]->UpStepsCount * sizeof(SFCStep*));
        Transitions[i]->~SFCTransition();
        z_cpp_delete(Transitions[i], sizeof(SFCTransition));
    }
    z_cpp_delete_arr(Transitions, TransitionsCount * sizeof(SFCTransition*));
}

void SFCBase::Run()
{
    // log_print("\nSFC ver 1.0.3.");
    // log_print("SFCBase::Run() this=%x8x \r\n", this);
    if (preRun)
        preRun(context);
    else
        log_print("WARNING: preRun is NULL\n");
    RunMethod(false);
    if (postRun)
        postRun(context);
    else
        log_print("WARNING: postRun is NULL\n");
}

void SFCBase::Resume()
{
    RunMethod(true);
}

void SFCBase::RunMethod(bool resume)
{
    // log_print("SFCBase::RunMethod\r\n");

    SFCStepList NewToBeActivatedSteps;
    SFCStepList NewToBeDeactivatedSteps;
    SFCActionBlockList NewToBeActivatedAliveActionBlocks;

    // Restart if requested (callback must exist)
    if (checkForRestart && checkForRestart(context))
        RestartSequence1();

    DumpSteps();
    UpdateTimes();

    // log_print("SFCBase::RunMethod activeSteps %d", activeSteps.size());
    // log_print("SFCBase::RunMethod toBeActivatedSteps %d", toBeActivatedSteps.size());
    // log_print("SFCBase::RunMethod toBeDeactivatedSteps %d", toBeDeactivatedSteps.size());

    SFCStepList currentActiveSteps;
    currentActiveSteps.insert(currentActiveSteps.begin(), activeSteps.begin(), activeSteps.end());
    currentActiveSteps.insert(currentActiveSteps.begin(), toBeActivatedSteps.begin(), toBeActivatedSteps.end());
    activeSteps.unique();
    toBeActivatedSteps.clear();

    

    // 1. Execute each active step
    for (SFCStepList::iterator iter1 = activeSteps.begin(); iter1 != activeSteps.end(); ++iter1)
    {
        SFCStep *curStep = *iter1;
        if (!curStep)
        {
            log_print("ERROR: null step in activeSteps SFCBase::RunMethod(\n");
            continue;
        }
        curStep->ActivateAndRun(toBeActivatedAliveActionBlocks);
        curStep->ActivateDeactivateRelatedSteps(this, NewToBeActivatedSteps, NewToBeDeactivatedSteps);
    }

    // log_print("Running alive set action blocks...");

    // 2. Run alive set action blocks
    for (SFCActionBlockList::iterator iter2 = aliveActionBlocks.begin(); iter2 != aliveActionBlocks.end(); ++iter2)
    {
        SFCActionBlock *curAliveActionBlock = *iter2;

        if (!curAliveActionBlock)
        {
            log_print("ERROR: null action block in aliveActionBlocks SFCBase::RunMethod\n");
            continue;
        }

        if (runActiveAction) // new
            curAliveActionBlock->Run();
    }

    // log_print("Unifying steps...");

    toBeDeactivatedSteps.unique();
    toBeActivatedSteps.unique();

    // log_print("Deactivating steps...");
    // 3. Deactivate steps
    for (SFCStepList::iterator iter3 = toBeDeactivatedSteps.begin(); iter3 != toBeDeactivatedSteps.end(); ++iter3)
    {
        SFCStep *curStep = *iter3;
        curStep->SetToBeDeactivated(false);
        curStep->Deactivate();
        currentActiveSteps.remove(curStep);
    }
    toBeDeactivatedSteps.clear();

    // log_print("Merging toBeActivatedAliveActionBlocks...");
    // 4. Merge newly activated set action blocks
    aliveActionBlocks.merge(toBeActivatedAliveActionBlocks);
    aliveActionBlocks.unique();

    // log_print("Updating active steps list...");
    // 5. Update active steps list
    activeSteps.clear();
    activeSteps.insert(activeSteps.begin(), currentActiveSteps.begin(), currentActiveSteps.end());

    // log_print("Transfering newly discovered steps...");
    // 6. Transfer newly discovered steps
    for (SFCStepList::iterator iter3 = NewToBeDeactivatedSteps.begin(); iter3 != NewToBeDeactivatedSteps.end(); ++iter3)
        toBeDeactivatedSteps.push_back(*iter3);
    for (SFCStepList::iterator iter3 = NewToBeActivatedSteps.begin(); iter3 != NewToBeActivatedSteps.end(); ++iter3)
        toBeActivatedSteps.push_back(*iter3);

    // log_print("SFCBase::RunMethod activeSteps %d", activeSteps.size());
    // log_print("SFCBase::RunMethod toBeActivatedSteps %d", toBeActivatedSteps.size());
    // log_print("SFCBase::RunMethod toBeDeactivatedSteps %d", toBeDeactivatedSteps.size());

}

void SFCBase::ActivateStartStep()
{
    if (StepsCount > 1 && Steps[1])
    {
        Steps[1]->SetToBeActivated(true);
        activeSteps.push_back(Steps[1]);
    }
}

void SFCBase::StructureFinalize()
{
    for (int i = 0; i < StepsCount; ++i)
    {
        SFCStep *step = Steps[i];
        for (int j = 0; j < step->FollowingTransitionsCount; ++j)
        {
            SFCTransition *trans = step->FollowingTransitions[j];
            trans->UpStepsCount++;
        }
    }

    for (int i = 0; i < TransitionsCount; ++i)
    {
        SFCTransition *trans = Transitions[i];
        if (trans->UpStepsCount > 0)
        {
            // trans->UpSteps = new SFCStep*[trans->UpStepsCount];
            trans->UpSteps = static_cast<SFCStep **>(z_cpp_new_arr(trans->UpStepsCount * sizeof(SFCStep *)));
            memset(trans->UpSteps, 0, trans->UpStepsCount * sizeof(SFCStep*));
        }
    }

    for (int i = 0; i < StepsCount; ++i)
    {
        SFCStep *step = Steps[i];
        for (int j = 0; j < step->FollowingTransitionsCount; ++j)
        {
            SFCTransition *trans = step->FollowingTransitions[j];
            for (int k = 0; k < trans->UpStepsCount; ++k)
            {
                if (trans->UpSteps[k] == NULL)
                {
                    trans->UpSteps[k] = step;
                    break;
                }
            }
        }
    }
}

void SFCBase::DeactivateAll()
{
    for (SFCStepList::iterator it = activeSteps.begin(); it != activeSteps.end(); ++it)
    {
        (*it)->SetToBeDeactivated(false);
        (*it)->SetToBeActivated(false);
        (*it)->Deactivate();
    }

    SFCActionBlockList copy = aliveActionBlocks;
    for (SFCActionBlockList::iterator it = copy.begin(); it != copy.end(); ++it)
        (*it)->ResetAction();

    activeSteps.clear();
    aliveActionBlocks.clear();
}

void SFCBase::UpdateTimes()
{
    for (SFCStepList::iterator it = activeSteps.begin(); it != activeSteps.end(); ++it)
        (*it)->UpdateTime();

    for (SFCActionBlockList::iterator it = aliveActionBlocks.begin(); it != aliveActionBlocks.end(); ++it)
        (*it)->UpdateTime();
}

bool SFCBase::RestartSequence1()
{
    DeactivateAll();
    // variableInit callback is always set by SFC1, so no fallback needed
    if (variableInit)
        variableInit(context);
    ActivateStartStep();
    return true;
}

void SFCBase::RemoveAliveAction(SFCActionBlock *setActionToBeRemoved)
{
    aliveActionBlocks.remove(setActionToBeRemoved);
}

void SFCBase::DumpSteps()
{
    // cout << "------------------" << endl;
    // cout << "Steps:" << endl;
    // for (SFCStepList::iterator iter = activeSteps.begin(); iter != activeSteps.end(); ++iter)
    // {
    //     SFCStep *curStep = *iter;
    //     cout << "Step:\t" << curStep->VariableName
    //          << "\tL:" << curStep->GetLastActivatedTime()
    //          << "\tT:" << curStep->GetTotalActivationTime()
    //          << "\tE:" << curStep->GetElapsedTime()
    //          << endl;

    //     for (int i = 0; i < curStep->actionBlocksCount; i++)
    //     {
    //         cout << "\t" << curStep->actionBlocks[i]->GetActionQualifier()
    //              << "\t" << curStep->actionBlocks[i]->GetVariableName()
    //              << "\t" << curStep->actionBlocks[i]->IsActive()
    //              << endl;
    //     }
    // }

    // cout << "Set Action Blocks" << endl;
    // for (SFCActionBlockList::iterator iter = aliveActionBlocks.begin(); iter != aliveActionBlocks.end(); ++iter)
    // {
    //     SFCActionBlock *curAliveActionBlock = *iter;
    //     cout << "\t" << curAliveActionBlock->GetActionQualifier()
    //          << "\t" << curAliveActionBlock->GetVariableName()
    //          << "\tL:" << curAliveActionBlock->GetLastActivatedTime()
    //          << "\tT:" << curAliveActionBlock->GetTotalActivationTime()
    //          << "\tE:" << curAliveActionBlock->GetElapsedTime()
    //          << endl;
    // }
}