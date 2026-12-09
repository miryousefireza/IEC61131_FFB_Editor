#ifndef SFCAction_H 
#define SFCAction_H 

// #include "POUBase.h"
class SFCActionBlock;

class SFCAction
{
    private:
        SFCActionBlock* lastRunningActionBlock;

    public:
        void * Owner;
        SFCAction();
        ~SFCAction() ;
        SFCAction(void* owner);
        bool	IsActivationTime();
        bool	IsDeactivationTime();
        TimeValue	getActionTime();
        void	ImportTime(void* sourceAB);
        void	Run();

        int		ActionID;
        bool*	MonitoringActivationVariable;
        char	VariableName[MAX_NAME_LEN];

        void SetLastRunningActionBlock(SFCActionBlock* last){lastRunningActionBlock = last;}
        SFCActionBlock* GetLastRunningActionBlock(){return lastRunningActionBlock;}

};

#endif

