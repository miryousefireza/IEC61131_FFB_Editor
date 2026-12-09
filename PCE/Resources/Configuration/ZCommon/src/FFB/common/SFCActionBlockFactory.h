#ifndef SFCACTIONBLOCKFACTORY_H_
#define SFCACTIONBLOCKFACTORY_H_

class SFCActionBlock;
class SFCAction;

#include "POUBase.h"

class SFCActionBlockFactory
{
public:
	static SFCActionBlock* GetInstance(ActionQualifier, SFCAction*);
};

#endif /*SFCACTIONBLOCKFACTORY_H_*/
