/*
   version 1.0.1
*/

#include "FlexibleWrapper.h"
#include "FBburner.h"
#include "NumericFunctions.h"
#include "BlockBase.h"
#include "POUBase.h"



void FlexibleWrapper::Initialize ()
{
	//POUBase::POInitialize();
	MB_Register=(unsigned short*)(0xA0D00000);
	
	addr_SaveActive=19901;
	addr_IsFirstInit=19900;
	addr_SaveFlag=4095;
	addr_CycleTimeInMSec=23;
	SavingCounter=0;
	CRCCheck=0;
	OldCRCCheck=0;
	SaveNumber=0;
	IsFirstInit= *(uint16_t *) (MB_Register + addr_IsFirstInit);
	SaveActive=*(uint16_t *) (MB_Register + addr_SaveActive);
	*(uint16_t *) (MB_Register + addr_SaveFlag)=0;	  
 
	$FFBsInitCode$	
	
	if(IsFirstInit==1)
    {
		*(uint16_t *) (MB_Register + addr_SaveActive)=2;  
    } 
	
}

void FlexibleWrapper::Run() 
{
	$FFBsRunCode$

	//==================== Saving Request======================================//
	/*==== C++ Function Blocks Only Set SaveFlag to True for Saving Request====//
	//==== After Save, SaveFlag Address Set to Zero Value======================//
	//==== Function Blocks Read and Write SaveFlag Periodically================//
    //==== For Avoid Consecutive Saving and EPROM SAFTY, We Do Saving with=====//
	//==== Interval Time 2 seconds=============================================//
	//==== For Flexible FB We Use CRC Check For PerSist Data Table=============*/
	
	SaveActive=*(uint16_t *) (MB_Register + addr_SaveActive);	
	SaveFlag=*(uint16_t *) (MB_Register + addr_SaveFlag)? true:false;
	CycleTimeInMSec=*(uint16_t *) (MB_Register + addr_CycleTimeInMSec);	
	if(SavingCounter<32000) SavingCounter+=CycleTimeInMSec;	
	CRCCheck=ModRTU_CRC(3500, 4094);  
	if(CRCCheck!=OldCRCCheck)
	{
		if(SaveNumber<32000) SaveNumber++;
		OldCRCCheck=CRCCheck;
		SaveFlag=true;
	}
	*(uint16_t *) (MB_Register + 4096)=SaveNumber;
	
	if(SaveFlag && SaveActive==0 && SavingCounter>2000) 
    {
		*(uint16_t *) (MB_Register + addr_SaveActive)=1;
		*(uint16_t *) (MB_Register + addr_SaveFlag)=0; 
        SavingCounter=0;		
    } 	
}


void FlexibleWrapper::DoPOU()
{
}

// Compute the MODBUS RTU CRC
unsigned short FlexibleWrapper:: ModRTU_CRC(unsigned short StartAddress, unsigned short StopAddress)
{
  int len=StopAddress-StartAddress+1;
	unsigned short crc = 0xFFFF;
	for (int pos = 0; pos < len; pos++) {
    crc ^= (unsigned short)*(uint16_t*) (MB_Register+pos+StartAddress);          // XOR byte into least sig. byte of crc
  
    for (int i = 8; i != 0; i--) {    // Loop over each bit
      if ((crc & 0x0001) != 0) {      // If the LSB is set
        crc >>= 1;                    // Shift right and XOR 0xA001
        crc ^= 0xA001;
      }
      else                            // Else LSB is not set
        crc >>= 1;                    // Just shift right
    }
  }
  // Note, this number has low and high bytes swapped, so use it accordingly (or swap bytes)
  return crc;  
}
