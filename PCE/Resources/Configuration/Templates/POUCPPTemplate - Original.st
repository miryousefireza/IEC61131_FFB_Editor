//RM TEST 
/*
<VERSIONS>
     VersionNumber:$versionNumber$
</VERSIONS>
*/
#include "$POUFileName$.h"
$if (hasExternalParameter)$
#include "Block.h";
$endif$

//Constructors and Distructors
$POUName$ :: $POUName$ ()
{
$if (hasExternalParameter)$
blockManager=NULL;
$endif$


$ConstructorCode$ 
}
 
$POUName$::~$POUName$()
{
/*$DestructorCode$ */
}

void $POUName$ :: PreRun()
{
    $PreRun$    
}

void $POUName$ :: PostRun()
{
    $PostRun$    
}

$if (isBodySFC)$
bool $POUName$::CheckForRestartAndRestartIfNecessary1()
{
	if (!RST_SEQ)
		return false;
	
	RestartSequence1();
	return true;
}

bool $POUName$::RunStepAdmition()
{
	return(!STP_OVR_RUN || STEP_RUN_SWITCH);
}

void $POUName$::setSTEP_RUN_SWITCH(bool value)
{
	STEP_RUN_SWITCH = value;
}

bool $POUName$::CheckIfTransitionIsForced(int ID)
{
	$TransitionsForceCheckCode$
}

void $POUName$ :: VariableInit()
{
    $VariableInit$    
}


int $POUName$ :: StructureInit()
{
    $StructureInit$
}

bool $POUName$ :: CheckTransitionCondition(int index){		
$TransitionsCheckCode$
}


void $POUName$ :: RunActiveAction(int index){
$ActionsRunCode$
}
$endif$

$if (!isBodySFC)$

void $POUName$ ::Run(){
//POUBase::DoPOU();
$if (!(isBodyFBD))$
	$jump$
$endif$

$Run$
}

void $POUName$ ::Initialize() 
$Initialization$


$endif$

void $POUName$ ::Finalize() 
{
$Finalization$
}

