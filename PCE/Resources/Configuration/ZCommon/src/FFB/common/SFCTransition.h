#ifndef SFCTransition_H
#define SFCTransition_H

class SFCStep; 
 
class SFCTransition
{
	int m_id ;

public:
 	SFCTransition() ;
	SFCTransition( void *owner);
 	~SFCTransition() ;

	bool AllUpStepsActive();

	bool*		ConditionResult;
	int			ID;
	void*		Owner;
	SFCStep**	UpSteps;
	SFCStep**	DownSteps;
	int			UpStepsCount;
	int			DownStepsCount;
	char		Transition[MAX_NAME_LEN];
	int         GeneralID;
};

#endif

/*
	char* getVariableName();
	void  setVariableName(char* value);
	bool getConditionResult();
	void setConditionResult(bool value);
*/
