// #include "SFCTransition.h"
// #include "SFCStep.h"

SFCTransition::SFCTransition()
{
	ConditionResult = NULL;
	ID = 0;
	GeneralID = 0;
	Owner = NULL;
	UpSteps = NULL;
	DownSteps = NULL;
	UpStepsCount = 0;
	DownStepsCount = 0;
	// Transition = NULL;
	m_id = 0 ;
	m_id++ ;
}
SFCTransition::~SFCTransition()
{
}

SFCTransition::SFCTransition(void* owner)
{
	SFCTransition() ;
	Owner = owner;
}

bool SFCTransition::AllUpStepsActive()
{
	// log_print("SFCTransition::AllUpStepsActive( %d) ", UpStepsCount);	
	bool AllUpStepsActive = true;
	for (int i=0;i<UpStepsCount;i++)
	{
		// log_print("SFCTransition::AllUpStepsActive1(%p) ", UpSteps[i]);	
		if (!UpSteps[i]->IsActive())
		{
			AllUpStepsActive = false;
			break;
		}
	}
	return AllUpStepsActive;
}

//char* CSFCTransition::getVariableName()
//{
//    return _variableName;
//}
//
//void  CSFCTransition::setVariableName(char* value)
//{
//   _variableName = value; 
//}

//bool CSFCTransition::getConditionResult()
//{
//    _conditionResult = ((SFCBase*)Owner)->GetValue(_variableName);
//    return _conditionResult;
//}
//void CSFCTransition::setConditionResult(bool value)
//{
//    _conditionResult = value;
//    ((SFCBase*)Owner)->SetValue(_variableName, (void*)value);
//}
//
