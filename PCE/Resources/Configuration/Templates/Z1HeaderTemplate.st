
$if (isBodySFC)$
class $POUName$ : public SFCBase : public extensionBase
$else$
class $POUName$ : public extensionBase 
{
public:
	$POUName$();
	~$POUName$();


    void 	Ctor(void *ld);
	void 	initialize();
	void 	run_logic();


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

};



void $POUName$::Ctor(void *ld)
{
      
	nParameters = 0;
	pParameters = NULL;
	loaderAddress = ld;
$Z_CTOR$
}


void $POUName$::run_logic()
{
	$Run$
}

void $POUName$::initialize()
{

	if (pParameters)
		free(pParameters);

$Z_PARAM$
	}

}


$if (isBodySFC)$
Headerpoucod part

$Headerpoucod$
Initialization part
 $Initialization$
$endif$

