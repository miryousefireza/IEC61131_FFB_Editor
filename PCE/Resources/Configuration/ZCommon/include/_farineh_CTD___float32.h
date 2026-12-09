#ifndef _farineh_CTD___float32_H
#define _farineh_CTD___float32_H

class _farineh_CTD___float32
{
protected:

	/*//LOCAL*/
	__float32 PvMin;
	/*//END LOCAL*/

public:
	_farineh_CTD___float32()
	{
		PvMin = 0; 
		Initialize();
	}
	bool ENI;
        bool ENO;
	/*//INPUTS*/
	bool CD;
	bool LD;
	__float32  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	__float32  CV;
	__float32  S;
	/*//END OUTPUTS*/


	void Initialize()
	{
		CD = false;
		LD = false;
		Q = false ;
		S = 0;
		PV = 0; //TODO
		CV = 32768.0;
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