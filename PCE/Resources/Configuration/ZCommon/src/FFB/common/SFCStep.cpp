// #include <time.h>
// #include "SFCTIMEDEFF.h"
// #include "BitStringFunctions.h"
// #include "STD_FBN.h"

// #include "SFCStep.h"
// #include "POUBase.h"
// #include "SFCActionBlock.h"
// #include "SFCBase.h"
// #include "SFCTransition.h"

using namespace std;

class SFCStepList;

SFCStep::SFCStep(void *owner)
{
	SFCStep();
	Owner = owner;
}

SFCStep::SFCStep()
{

	sfcActivation = NULL;
	actionBlocks = NULL;
	actionBlocksCount = 0;
	// VariableName = NULL ;
	ID = 0;
	Owner = NULL;
	FollowingTransitions = NULL;
	FollowingTransitionsCount = 0;
	m_id = 0;
	m_id++;

	SetToBeActivated(false);
	SetToBeDeactivated(false);
}

SFCStep::~SFCStep()
{
#if enhancedSFCLog
	log_print("SFCStep::~SFCStep()");
#endif
}

TimeDifference SFCStep::UpdateTime()
{
	for (int i = 0; i < actionBlocksCount; i++)
	{
		SFCActionBlock *curActionBlock = actionBlocks[i];
		curActionBlock->UpdateTime();
	}

	// step update time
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

void SFCStep::ActivateAndRun(SFCActionBlockList &aliveActionBlocks)
{
	for (int i = 0; i < actionBlocksCount; i++)
	{
		SFCActionBlock *curActionBlock = ((SFCActionBlock **)actionBlocks)[i];
		curActionBlock->Activate();
		// log_print("SFCStep::ActivateAndRun->curActionBlock= %x8x , This= %x8x \r\n", curActionBlock, this);
		curActionBlock->Run();

		ActionQualifier aq = curActionBlock->GetActionQualifier();
		if (aq == S || aq == SD || aq == DS || aq == SL)
		{
			AddAliveActionBlock(aliveActionBlocks, curActionBlock);
		}
	}

	Activated();
}

void SFCStep::AddAliveActionBlock(SFCActionBlockList &aliveActionBlocks, SFCActionBlock *toBeAdded)
{
	aliveActionBlocks.push_back(toBeAdded);
}

void SFCStep::Deactivate()
{
	for (int i = 0; i < actionBlocksCount; i++)
	{
		((SFCActionBlock **)actionBlocks)[i]->Deactivate();
	}
	Deactivated();
}

void SFCStep::Run()
{
	// TODO: Should do nothing
}

void SFCStep::ResetAction()
{
	// Do nothing
}

bool SFCStep::IsActive()
{
	return sfcActivation->active;
}

/**
 * Gets the lists of toBeActivatedSteps and ToBeDeactivatedSteps and
 * updates them according to its related transitions
 */
void SFCStep::ActivateDeactivateRelatedSteps(SFCBase *sfcBase,
											 SFCStepList &toBeActivatedSteps,
											 SFCStepList &toBeDeactivatedSteps)
{

	// log_print("SFCStep::ActivateDeactivateRelatedSteps %d, %p ", FollowingTransitionsCount, sfcBase);
	for (int j = 0; j < FollowingTransitionsCount; j++)
	{
		SFCTransition *transition = ((SFCTransition **)(FollowingTransitions))[j];
		// log_print("SFCStep::ActivateDeactivateRelatedSteps1 %p, %d ", transition, FollowingTransitionsCount);
		bool AllUpStepsActive = transition->AllUpStepsActive();
		// log_print("SFCStep::ActivateDeactivateRelatedSteps %p,%d ", transition, AllUpStepsActive);

		if (AllUpStepsActive)
		{
			bool stepAdmition = false;
			if (sfcBase->runStepAdmition)
				stepAdmition = sfcBase->runStepAdmition(sfcBase->context);
			else
				log_print("ERROR: runStepAdmition is NULL in SFCStep\n");
			// log_print("SFCStep::stepAdmitio %d ", stepAdmition);
			if (stepAdmition)
			{
				bool condOk = false;
				if (sfcBase->checkTransitionCondition)
					condOk = sfcBase->checkTransitionCondition(sfcBase->context, transition->ID);
				else
					log_print("ERROR: checkTransitionCondition is NULL\n");
				bool forced = false;
				if (sfcBase->checkIfTransitionIsForced)
					forced = sfcBase->checkIfTransitionIsForced(sfcBase->context, transition->GeneralID);
				else
					log_print("ERROR: checkIfTransitionIsForced is NULL\n");
				// log_print("SFCStep::condOk || forced %d, %d ", condOk ,forced);

				if (condOk || forced)
				{
					for (int k = 0; k < transition->UpStepsCount; k++)
					{
						transition->UpSteps[k]->SetToBeDeactivated(true);
						// log_print("SFCStep::toBeDeactivatedSteps.push_back Up %d ", k);
						toBeDeactivatedSteps.push_back(transition->UpSteps[k]);
					}
					for (int k = 0; k < transition->DownStepsCount; k++)
					{
						transition->DownSteps[k]->SetToBeActivated(true);
						// log_print("SFCStep::toBeDeactivatedSteps.push_back Down %d ", k);
						toBeActivatedSteps.push_back(transition->DownSteps[k]);
					}
					if (sfcBase->setStepRunSwitch)
						sfcBase->setStepRunSwitch(sfcBase->context, false);
					break;
				}
			}
		}
	}

	if (GetToBeDeactivated())
	{
		toBeActivatedSteps.remove(this);
	}
}
void SFCStep::Activated()
{
	if (sfcActivation->active)
		return;
	sfcActivation->lastActivatedTime = GetCurrentTime();
	sfcActivation->active = true;
	sfcActivation->elapsedTime = DateTimeUtil::MakeTime(0);
}

void SFCStep::Deactivated()
{
	TimeDifference elapsed = UpdateTime();

	sfcActivation->totalActivationTime = sfcActivation->totalActivationTime + elapsed;
	sfcActivation->active = false;
	sfcActivation->elapsedTime = DateTimeUtil::MakeTime(0);
}

TimeValue SFCStep::GetCurrentTime()
{
	return GetTimeStamp();
}

// ====================  Setter/Getter ====================
void SFCStep::SetToBeActivated(bool val)
{
	toBeActivated = val;
}

void SFCStep::SetToBeDeactivated(bool val)
{
	toBeDeactivated = val;
}

bool SFCStep::GetToBeActivated() const
{
	return toBeActivated;
}

bool SFCStep::GetToBeDeactivated() const
{
	return toBeDeactivated;
}

void SFCStep::SetActivationVariable(__Sfc_Activation *val)
{
	sfcActivation = val;
}

TimeDifference SFCStep::GetTotalActivationTime()
{
	return sfcActivation ? sfcActivation->totalActivationTime : DateTimeUtil::MakeTime(0);
}

TimeValue SFCStep::GetLastActivatedTime()
{
	return sfcActivation ? sfcActivation->lastActivatedTime : 0;
}

TimeDifference SFCStep::GetElapsedTime()
{
	return sfcActivation ? sfcActivation->elapsedTime : DateTimeUtil::MakeTime(0);
}
