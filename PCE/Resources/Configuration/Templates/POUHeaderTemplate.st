#ifndef $POUName$_H 
#define $POUName$_H
//#if _MSC_VER > 1020
$if (!IsHybridController)$
namespace std{}
using namespace std;
#include "POUBase.h"
#include "basicTypes.h" //basic definition for types
#include "std_fbn.h"
#include "BitStringFunctions.h"
#include "CharacterStringFunctions.h"
#include "ComparisonFunctions.h"
#include "NumericFunctions.h"
#include "SelectionFunctions.h"
#include "TypeConversionFunctions.h"
#include "TimeFunctions.h"
#include "IECAnalogAlarm.h"
#include "debugger.h" //ke
$if (hasExternalParameter)$
#include "FBAP_Block_Manager.h"
#include "FBAP_SimpleParameters.h"
$endif$
#include "SFCActionBlockFactory.h"
#include <stack>
#include "basicTypes.h" //basic definition for types
$if (isBodySFC)$
#include "SFCBase.h"
//#include "SFCAction.h"
//#include "SFCTransition.h"
//#include "SFCActionBlock.h"
//#include "SFCStep.h"
$endif$
$else$
#include <stdint.h>
#include "basicTypes.h" //basic definition for types
#include "std_fbn.h"
$endif$


//Dictionary<string, string> typeDeclaration = TypeManager.Instance.getDefinitionCode();
//foreach (string key in typeDeclaration.Keys)
//{ 
//    StreamWriter sw = File.CreateText(OutputPathCPP + key);
//    if (key.EndsWith(".h"))
//        #include "" + key + ""
//    sw.Write(typeDeclaration[key]);
//    sw.Close();
//}
$Header$

$if (isBodySFC)$
class $POUName$ : public SFCBase 
$else$
class $POUName$ : public POUBase 
$endif$
{
public:
	$POUName$();
	~$POUName$();

	virtual void PreRun();
	virtual void PostRun();
$if (hasExternalParameter)$
	Block_Manager * blockManager;
$endif$

	//Function instances
	$FunctionInst$
	$VariableDeclaration$


$if (isBodySFC)$
    void VariableInit();
    int StructureInit();
    virtual void RunActiveAction(int index);
    virtual bool CheckTransitionCondition(int index);
    bool CheckForRestartAndRestartIfNecessary1();
	bool RunStepAdmition();
	void setSTEP_RUN_SWITCH(bool value);
	bool CheckIfTransitionIsForced(int ID);

//Code += "virtual void Init()\r\n{\r\n";
//else {
$endif$

public:

$if (isBodyIL)$
    //Accumulator\r\n";
    void *Accumulator;
    void *tempAcc;
    stack<void*, deque<void*> > stack1; 
$endif$

$if (isBodyLD)$
    int CurRungNo;
    int NextRungNo;
    bool State;
    bool RungsFinished;
$endif$

$if (!isBodySFC)$
public: 
    virtual void Run();
	virtual void Initialize();
$endif$

//    void Initialize();
    void Finalize();


};
#endif


