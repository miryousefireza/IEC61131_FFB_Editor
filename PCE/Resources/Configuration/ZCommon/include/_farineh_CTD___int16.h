#ifndef _farineh_CTD___int16_H
#define _farineh_CTD___int16_H


struct getPv__int16
{
	enum{ MIN = -32768, MAX = 32767};
};


class _farineh_CTD___int16
{
protected:

	/*//LOCAL*/
	__int16 PvMin;
	/*//END LOCAL*/

public:
	_farineh_CTD___int16()
	{
		PvMin = getPv__int16::MIN; 
		Initialize();
	}
	bool ENI;
        bool ENO;
	/*//INPUTS*/
	bool CD;
	bool LD;
	__int16  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	__int16  CV;
	__int16  S;
	/*//END OUTPUTS*/


	void Initialize()
	{
		CD = false;
		LD = false;
		Q = false ;
		PV = 0; //TODO
		S = 0;
		CV = getPv__int16::MAX;
	}
	void ControlAlgorithm()
	{
		if( LD )
			CV = PV;
		else
		{
			if( CD && ( CV > PvMin ))
				CV = CV - S;
		}
		
		Q = (CV <= 0);		
	}
       void Run(){
        if(ENI)
        ControlAlgorithm();
        ENO=ENI;
        }
};
/*//END NAME*/
#endif