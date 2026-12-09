/*************************************************************************/
/********    START OF C_CODE FOR STANDARD FUNCTION BLOCKS      ***********/
/*************************************************************************/

BlockBase::BlockBase()
{
	//Initialize(); //Here, calling a virtual function in the constructor will not cause any problem
	ENI = true;
}

BlockBase::~BlockBase()
{
}

bool BlockBase::Enable()
{
	if (!ENI)
		ENO = false;
	else
		ENO = true;
	return ENI;
}

// void BlockBase::Run()
// {
// 	if (!ENI)
// 		ENO = false;
// 	else
// 		ENO = true;

// 	if (ENI)
// 		ControlAlgorithm();
// }

void BlockBase::Initialize()
{
	ENI = true;
}
