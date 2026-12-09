//Version=$version$
#include "$pouName$.h"
#include <stdio.h>
#include <string.h>
#include <math.h>

Unsigned16 $FFBNumberOfParamDecl$ ;
extern "C" FunctionBlock* CtorFFB_$ddItemId$()
{
    return new $pouName$() ;
}
extern "C" void DtorFFB_$ddItemId$( FunctionBlock *p )
{
    delete p ;
}

bool breakPoints[$BreakpointsCount$ + 1];

$pouName$::$pouName$(void):FunctionBlock(),
    pmc_DDITEM_ID("DDITEM_ID" , _OU_Contained , _OS_Static , false , _PU_PV , _MB_ROut , 1 , 1) ,
	pmc_PERIOD_OF_EXECUTION("PERIOD_OF_EXECUTION" , _OU_Contained , _OS_Static , false , _PU_PV , _MB_ROut , 1 , 1) ,
	pmc_NEXT_FB_TAG("NEXT_FB_TAG" , _OU_Contained , _OS_Static , false , _PU_PV , _MB_ROut , 1 , 1) ,
$VaribalesCreationCode$
$InstpouNameClass$()
{
	const char *blockName = new char[7] ;
	blockName = "$pouName$" ;
	strncpy( Attributes.SubIndex.BlockTag, blockName, strlen( blockName )) ;
	BlockCharacterDDItemID = 0x22223;
	Attributes.SubIndex.DDItemId = $ddItemId$ ;
	Attributes.SubIndex.DDMemberId = 0;
	Attributes.SubIndex.DDRevision = 0x02;
	Attributes.SubIndex.Profile = 0xFFFE;
	Attributes.SubIndex.ProfileRevision = 0x0401;
	Attributes.SubIndex.ExecutionTime = 32000;
	Attributes.SubIndex.PeriodOfExecution = 300;
	
	Attributes.SubIndex.NumberOfParameters = $VariableCount$ ;//+1 ;
	Attributes.SubIndex.NextFBtoExecute = 0;

	InputParamsCount =  $InputParamsCount$ ;
	OutputParamsCount = $OutputParamsCount$;

}

ReasonCodeEnum $pouName$::FB_Write(Unsigned16 paramIndex, Unsigned8 subIndex, OctetString *data)
{
	    ReasonCodeEnum result;
		result = FunctionBlock::FB_Write_Local(paramIndex, subIndex, data);
		if ((paramIndex == 0) && subIndex == 1)
		{
	//		printf("Setting MQTT Topic of Block %s\n" , Attributes.SubIndex.BlockTag) ;
			MQTT_topic = string(DeviceManager->DeviceID) + "/FBBlocks/" + string(Attributes.SubIndex.BlockTag) + "/ChangedParameters";
		}
		return result;
}


$pouName$::~$pouName$(void)
{

}

FBResultEnum $pouName$::Initialize()
{ 
    int  i = 0 ;
	Parameters = new Parameter*[ Attributes.SubIndex.NumberOfParameters ];
	Parameters[i++] = &Attributes;
	Parameters[ i++ ]  = &BlockTag;
	Parameters[ i++ ]  = &ExecutionTime ;
	Parameters[ i++ ]  = &pmc_TAG_DESC;
	Parameters[ i++ ]  = &pmc_DDITEM_ID ;
	Parameters[ i++ ]  = &pmc_PERIOD_OF_EXECUTION ;

$if (hasExternalParameter)$

for( i = 1 ; i <= InputParamsCount ; i++ )
				InputParamsIndices[ i ] = i + 6 ;

			for( i = 1 ; i <= OutputParamsCount ; i++ )
                OutputParamsIndices [ i ] = i + 6 + InputParamsCount  ;

$pouBasePointerKey$.blockManager = BlockManagerPtr;
$endif$
    if( isFirstInit )
	{
		InputParamsIndices = new Unsigned16[ InputParamsCount +1] ;
		OutputParamsIndices = new Unsigned16[ OutputParamsCount +1 ] ;
		Parameters = new Parameter*[ Attributes.SubIndex.NumberOfParameters ] ;
		if( InputParamsIndices && OutputParamsIndices && Parameters )
		{
	    //Filling the Parameters array with Varibale Pointers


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
    pmc_DDITEM_ID.SubIndex = Attributes.SubIndex.DDItemId ;
	pmc_PERIOD_OF_EXECUTION.SubIndex = Attributes.SubIndex.PeriodOfExecution ;
    strcpy(pmc_NEXT_FB_TAG.SubIndex , "null") ;
    return FunctionBlock::Initialize();
}

FBResultEnum $pouName$::Finalize()
{
	return FunctionBlock::Finalize();
}


void $pouName$::SnapIn()
{	
      CallInputLinks() ; 
	  $SnapInCode$	  
	
}
void $pouName$::SnapOut()
{
    $SnapOutCode$
	CallOutputLinks() ;
}


void $pouName$::Run(void)
{
	SnapIn();
	ControlAlgorithm();
	SnapOut();
    FunctionBlock::Run() ;
	isFirstRun = false;
}

void $pouName$::ControlAlgorithm()
{
     $InstpouNameClass$.Run();
}

FunctionBlock* createInstance()
{
	return new $pouName$();
}


//Writting the generated code into cpp file
