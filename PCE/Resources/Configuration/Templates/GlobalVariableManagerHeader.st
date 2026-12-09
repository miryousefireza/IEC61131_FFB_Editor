#ifndef FFBBase_H 
#define FFBBase_H 
#include "BitStringFunctions.h"
#include "CharacterStringFunctions.h"
#include "ComparisonFunctions.h"
#include "NumericFunctions.h"
#include "SelectionFunctions.h"
#include "TimeFunctions.h"
#include "TypeConversionFunctions.h"
#include "ComplexFunctionBlock.h"
#include "debugger.h"
#include "$pouName$.h"
#include <math.h>
class FFBBase : public ComplexFunctionBlock
{
public:
	FFBBase(void);
	~FFBBase(void);
	FBResultEnum Initialize();
	FBResultEnum Finalize();
	void ControlAlgorithm();
	void SnapIn() ;
	void SnapOut();
private:
	Debugger *debugger;
	void ContainedSnapIn() ;
	void ContainedSnapOut() ;
	void CalcFlags() ;
	void BlockSpecificModeCalculation() ;
	void AlertCalculation() ;
//=============== Block Parameters ===============\r\npublic:\r\n\t";
$VariablesDefinitionCode$
};

#endif
