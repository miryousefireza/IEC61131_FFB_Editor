/*
   version 1.0.1
*/
#include "POUBase.h"
#include "std_fbn.h"
//#include "FBDX.h"

$FFBsIncludeCode$

class FlexibleWrapper//: public POUBase
{
public:
	void Run (); 
	void Initialize();
	void DoPOU();	
	unsigned short SaveActive;
	unsigned short IsFirstInit;
	unsigned short*	 MB_Register;
	unsigned short  CycleTimeInMSec;
	unsigned short  SavingCounter;
	bool SaveFlag;
	unsigned short addr_SaveActive;
	unsigned short addr_IsFirstInit; 
	unsigned short addr_SaveFlag;
	unsigned short addr_CycleTimeInMSec;
    unsigned short  ModRTU_CRC(unsigned short StartAddress, unsigned short StopAddress);
    unsigned short CRCCheck;
    unsigned short OldCRCCheck;
	int SaveNumber;  //only for test
private:
	unsigned char myArray[50];
	$FFBsDeclarationCode$
	int mycount;
}; 
