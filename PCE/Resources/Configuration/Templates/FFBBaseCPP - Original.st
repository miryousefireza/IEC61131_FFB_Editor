//Version=$version$
#include "FFBBase.h"
#include <memory.h>
#include <stdio.h>
#include <string.h>
#include "DateTime.h"

#undef	IN
Unsigned16 $FFBNumberOfParamDecl$ ;
extern "C" FunctionBlock* CtorFFB_$ddItemId$()
{
    return new FFBBase() ;
}
extern "C" void DtorFFB_$ddItemId$( FunctionBlock *p )
{
    delete p ;
}

bool breakPoints[$BreakpointsCount$ + 1];

FFBBase::FFBBase(void) : ComplexFunctionBlock(),

$VaribalesCreationCode$
{
	debugger = new Debugger();
	for(int i=0; i<= $BreakpointsCount$; i++)
		breakPoints[i] = false;
	const char *blockName = new char[7] ;
	blockName = "FFBBase" ;
	strncpy( Attributes.SubIndex.BlockTag, blockName, strlen( blockName )) ;
	BlockCharacterDDItemID = 0x22223;
	Attributes.SubIndex.DDItemId = $ddItemId$ ;
	Attributes.SubIndex.DDMemberId = 0;
	Attributes.SubIndex.DDRevision = 0x02;
	Attributes.SubIndex.Profile = 0xFFFE;
	Attributes.SubIndex.ProfileRevision = 0x0401;
	Attributes.SubIndex.ExecutionTime = 32000;
	Attributes.SubIndex.PeriodOfExecution = 0;
	
	Attributes.SubIndex.NumberOfParameters = $VariableCount$ ;//+1 ;
	Attributes.SubIndex.NextFBtoExecute = 0;
	Attributes.SubIndex.StartingIndexOfViews = 0;
	Attributes.SubIndex.NumberOfVIEW_3 = $NumberOfVIEW_3$;
	Attributes.SubIndex.NumberOfVIEW_4 = $NumberOfVIEW_4$;
	InputParamsCount =  $InputParamsCount$  +1;
	OutputParamsCount = $OutputParamsCount$ +1;

    NumOfVIEW1Items = $NumOfVIEW1Items$;
    NumOfVIEW2Items = $NumOfVIEW2Items$ ;
    NumOfVIEW3Items[0] = $NumOfVIEW3Items$ ;
    NumOfVIEW4Items[0] = $NumOfVIEW4Items$ ;
    
	//--------------------- Alarm Types --------------------------\r\n";
	SupportedAlarmTypes = _ALMT_StandardBlockAlarm;
	//--------------------------------------------------------\r\n";
	//Supported Modes\r\n";
	pmc_MODE_BLK.SupportedModes = _MB_OS | _MB_IMan | _MB_Man | _MB_Auto;
}



FFBBase::~FFBBase(void)
{
	if(debugger != NULL)
		delete debugger;
}

FBResultEnum FFBBase::Initialize()
{ 
$if (hasExternalParameter)$

$pouBasePointerKey$.blockManager = BlockManagerPtr;
$endif$
    if( isFirstInit )
	{
		IndexType	view_1[] = { $View1Indexes$ };
		IndexType	view_2[] = { $View2Indexes$ };
		IndexType	view_3[] = { $View3Indexes$ }; 
		IndexType	view_4[] = { $View4Indexes$ }; 
		
		VIEW_1 = new IndexType[ NumOfVIEW1Items ] ;
		VIEW_2 = new IndexType[ NumOfVIEW2Items ] ;
		VIEW_3[0] = new IndexType[ NumOfVIEW3Items[0] ] ;
		VIEW_4[0] = new IndexType[ NumOfVIEW4Items[0] ] ;
		if(( VIEW_1 == NULL ) || ( VIEW_2 == NULL ) || ( VIEW_3 == NULL ) || ( VIEW_4 == NULL ))
			return _FBR_LowMemory ;
		memcpy( (void*)VIEW_1, (void*)view_1, sizeof( view_1 ) );
		memcpy( (void*)VIEW_2, (void*)view_2, sizeof( view_2 ) );
		memcpy( (void*)VIEW_3[0], (void*)view_3, sizeof( view_3 ) );
		memcpy( (void*)VIEW_4[0], (void*)view_4, sizeof( view_4 ) );
		InputParamsIndices = new Unsigned16[ InputParamsCount ] ;
		OutputParamsIndices = new Unsigned16[ OutputParamsCount ] ;
		Parameters = new Parameter*[ Attributes.SubIndex.NumberOfParameters ] ;
		if( InputParamsIndices && OutputParamsIndices && Parameters )
		{
	    //Filling the Parameters array with Varibale Pointers
			Parameters[0] = &Attributes;
			Parameters[1] = &pmc_ST_REV;
			Parameters[2] = &pmc_TAG_DESC;
			Parameters[3] = &pmc_STRATEGY;
			Parameters[4] = &pmc_ALERT_KEY;
			Parameters[5] = &pmc_MODE_BLK;
			Parameters[6] = &pmc_BLOCK_ERR;

			$ParameterCode$
		}
		else
		{
			Finalize() ;
			return _FBR_LowMemory ;
		}
	}

    $if (!StaticNumsisCSharp)$
    {
        //============= debugging vars init =====================\r\n";      
       $debuggingVarsInit$
    }
	SnapIn();
    $pouBasePointerKey$.Initialize();
    $InitializaFFBInputVars$
	SnapOut();
	isFirstInit = false ;

    return ComplexFunctionBlock::Initialize() ;
}

FBResultEnum FFBBase::Finalize()
{
	$pouBasePointerKey$.Finalize();
	return ComplexFunctionBlock::Finalize();
}


void FFBBase::SnapIn()
{	//From locals to ports\r\n";
    ;//printf("SnapIn()") ;
$if (hasExternalParameter)$
if ($pouBasePointerKey$.blockManager == NULL)
	{
//		printf("$pouBasePointerKey$.blockManager != NULL\r\n");
		$pouBasePointerKey$.blockManager = BlockManagerPtr;    
	}
$endif$
CallInputLinks() ;

    bool printValues = false;
    string PouParamName;
	
	$SnapInCode$
	
    debugger->Action = pmd_Action.SubIndex;
    debugger->Action0 = pmd_Action0.SubIndex;
    debugger->ActionResult = pmd_ActionResult.SubIndex;
	
}
void FFBBase::SnapOut()
{
	//if (ManualMode)
	//	return;
	if(isFirstInit |( pmc_MODE_BLK.SubIndex.Actual != _MB_OS &&pmc_MODE_BLK.SubIndex.Actual !=_MB_Man ))
	{
    //From ports to locals;
	$SnapOutCode$
	 pmd_Action.SubIndex = debugger->Action;
	 pmd_Action0.SubIndex = debugger->Action0;
	 pmd_ActionResult.SubIndex = debugger->ActionResult;
    }
	//TODO: Call the links after Run\r\n";
    CallOutputLinks() ;
}


// this.getContainedSnapInCode();

// this.getContainedSnapOutCode();

void FFBBase::ControlAlgorithm()
{
/*
	#ifndef X86SIMULATION
	
	Debugger::Instance = debugger;
	;//printf("In run\n");
	debugger->ReturnHereAfterBreak();
	if(debugger->fromBreak)
	{
		;//printf("After Beake\n");
		return;	 
	}
	
	if(debugger->ManageAction())
	{
		;//printf("After ActionMa\n");
		return;
	}
	;//printf("Before Control\n");
		
	#endif
	
//    ;//printf("ControlAlgorithm() ") ;

    if (!pmc_ManualMode.SubIndex) pmc_ManualModeActive.SubIndex = 0 ;
//            result += "if (pmc_ManualModeActive.SubIndex) \r\n\t return ;\r\n";
 //   ;//printf(\"ControlAlgorithmRun \");
//	if (!ManualMode)*/
		$pouBasePointerKey$.DoPOU();
		;//printf("afetr Control\n");
}

void FFBBase::AlertCalculation() 
{
	ComplexFunctionBlock::AlertCalculation() ;
}

void FFBBase::CalcFlags()
{
	BlkFlags = 0 ;
}

void FFBBase::BlockSpecificModeCalculation() 
{
    ResourceReport resourceReport;
    PreviousMode = pmc_MODE_BLK.SubIndex.Actual;
    pmc_MODE_BLK.SubIndex.Actual = pmc_MODE_BLK.GetTarget();

    resourceReport = BlockManagerPtr->GetResourceReport();

    if (resourceReport.ActualMode == _MB_OS)
    {
		if (pmc_MODE_BLK.SubIndex.Actual != _MB_OS)
		{
			pmc_MODE_BLK.SubIndex.Actual = _MB_OS;	
			pmc_BLOCK_ERR.SubIndex |= _BLKER_OutOfService;	
			pmc_UPDATE_EVT.SubIndex.UpdateState = _UPDST_Undefined;	
			pmc_UPDATE_EVT.SubIndex.Unacknowledged = _UNACK_Undefined;

			CheckBlockAlarm();
		}
    }
    else if (pmc_MODE_BLK.GetTarget() == _MB_Auto)
    {
        if (pmc_MODE_BLK.SubIndex.Actual != _MB_Auto)
        {
            pmc_MODE_BLK.SubIndex.Actual = _MB_Auto;
            pmc_BLOCK_ERR.SubIndex &= ~_BLKER_OutOfService;
            if (PreviousMode == _MB_OS)
            {
                if (pmc_ST_REV.SubIndex != LastReportedST_REV)
                {
                    pmc_UPDATE_EVT.SubIndex.TimeStamp = GetTimeStamp();
                    pmc_UPDATE_EVT.SubIndex.StaticRevision = pmc_ST_REV.SubIndex;
                    pmc_UPDATE_EVT.SubIndex.RelativeIndex = 0;
                    SendUpdateEvent( &pmc_UPDATE_EVT, _ALTST_StaticUpdate, pmc_ALERT_KEY.SubIndex);
                }
            }
            CheckBlockAlarm();
        }
    }
}

#ifndef QNX
FunctionBlock* createInstance()
{
	return new FFBBase();
}
#endif


//Writting the generated code into cpp file
