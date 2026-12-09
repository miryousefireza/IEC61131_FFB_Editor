#ifndef $pouName$_H 
#define $pouName$_H 

#include "FunctionBlock.h"
#include "ResourceBlock.h"
#include "$pouNameClass$.h"
#include <math.h>

#define GEN_TRUE	0x01
#define GEN_FALSE	0x00

/* #undef   FFBBase
#define  FFBBase $pouName$ */

class $pouName$ : public FunctionBlock
{
public:
	$pouName$(void);
	~$pouName$(void);
	FBResultEnum Initialize();
	FBResultEnum Finalize();
	ReasonCodeEnum FB_Write(Unsigned16 paramIndex, Unsigned8 subIndex, OctetString *data);
	//ReasonCodeEnum FB_Read( Unsigned16 paramIndex, Unsigned8 subIndex, OctetString *data );
	void ControlAlgorithm(void);
	void SnapIn(void) ;
	void SnapOut(void);
    void Run(void);
    Param_Unsigned32	pmc_DDITEM_ID ;
	Param_Unsigned32	pmc_PERIOD_OF_EXECUTION ;
	Param_VisibleString	pmc_NEXT_FB_TAG ;
$VariablesDefinitionCode$
};

#endif
