#ifndef TypeStructs_H
#define TypeStructs_H

#pragma pack(push, 1)
struct __Sfc_Activation{
	Unsigned8  active;
	TimeDifference  elapsedTime;
	TimeDifference  totalActivationTime;
	DateTime  lastActivatedTime;
};
#pragma pack(pop)

#endif
