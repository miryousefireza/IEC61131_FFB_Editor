#ifndef IECANALOGALARM_H_
#define IECANALOGALARM_H_

// #include "POUBase.h"
#include "BlockBase.h"
#include "basicTypes.h" //basic definition for types
class _farineh_IECAnalogAlarm:public BlockBase
{

private:
	
	enum 
	{
		_AA_HI_HI = 8 ,
		_AA_HI = 4 ,
		_AA_LO_LO = 2 ,
		_AA_LO = 1 

	};
	

	
	
public:
	
		/*//OUTPUTS*/
	bool 		HI_HI;
	bool 		HI;
	bool 		LO_LO;
	bool 		LO;
	/*//END OUTPUTS*/
	
	/*//INPUTS*/

	float 		INPUT;
	float 		Deviation;
	float		HI_HI_LIM ;
	float		HI_LIM ;
	float		LO_LIM ;
	float		LO_LO_LIM ;
	/*//END INPUTS*/

	
	_farineh_IECAnalogAlarm();
	virtual ~_farineh_IECAnalogAlarm();

	void Initialize();
	void ControlAlgorithm();
	void Run();
	


private:
	Unsigned8 	prev_alarmFlags;

};


#endif /*IECANALOGALARM_H_*/

