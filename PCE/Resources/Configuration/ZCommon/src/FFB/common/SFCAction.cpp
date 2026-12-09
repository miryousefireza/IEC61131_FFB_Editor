// #include "SFCAction.h"
// #include "SFCBase.h"
// #include "SFCActionBlock.h"

SFCAction::SFCAction()
{
	Owner = NULL;
	ActionID = 0 ;
	// VariableName = NULL;
	lastRunningActionBlock = NULL;
}

SFCAction::SFCAction(void* owner)
{
	Owner = owner;
	ActionID = 0 ;
	// VariableName = NULL;
	lastRunningActionBlock = NULL;
}

SFCAction::~SFCAction()
{
}
