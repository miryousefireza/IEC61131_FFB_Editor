// #include "SFCActionBlock.h"
// #include "SFCActionBlockFactory.h"
// #include "POUBase.h"

SFCActionBlock* SFCActionBlockFactory::GetInstance(ActionQualifier aq, SFCAction* action)
{
	// SFCActionBlock* ret = new SFCActionBlock(aq, action , false);
    SFCActionBlock *ret = static_cast<SFCActionBlock*>(z_cpp_new(sizeof(SFCActionBlock)));
	new (ret) SFCActionBlock(aq, action , false);
	return ret;
}




