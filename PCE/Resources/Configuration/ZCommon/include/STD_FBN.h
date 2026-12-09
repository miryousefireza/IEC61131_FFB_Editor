/*************************************************************************/
/*   DEFINITIONES OF STRUCTURE & PROTOTYPE FOR STANDARD FUNCTION BLOCKS  */
/*************************************************************************/
#ifndef STD_FBN
#define STD_FBN


/*************************************************************************/

/*//NAME : _farineh_SR*/

class _farineh_SR:public BlockBase
{
public:
	_farineh_SR();
	 ~_farineh_SR();

	/*//INPUTS*/
	bool S1;
	bool R;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q1;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();


protected:

public:
};
/*//END NAME*/

/*************************************************************************/

/***********************     2. _farineh_RS FUNCTION BLOCK       ******************/

/*//NAME : _farineh_RS*/
class _farineh_RS:public BlockBase
{
public:

	_farineh_RS();
	~_farineh_RS();

	/*//INPUTS*/
	bool S;
	bool R1;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q1;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/

/***********************     3. _farineh_S FUNCTION BLOCK       ******************/

/*//NAME : _farineh_S*/
class _farineh_S:public BlockBase
{
public:

	_farineh_S();
	~_farineh_S();


	/*//INPUTS*/
	bool S;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/

	

	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/
/***********************     4. _farineh_R FUNCTION BLOCK       ******************/

/*//NAME : _farineh_R*/
class _farineh_R:public BlockBase
{
public:

	_farineh_R();
	 ~_farineh_R();

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/

		/*//INPUTS*/
	bool R;
	/*//END INPUTS*/

	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/
/*************************************************************************/

/***********************     5. _farineh_SEMA FUNCTION BLOCK       ****************/

/*//NAME : _farineh_SEMA*/
class _farineh_SEMA:public BlockBase
{
public:

	_farineh_SEMA();
	~_farineh_SEMA();

	/*//INPUTS*/
	bool CLAIM;
	bool RELEASE;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool BUSY;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

	bool X;
protected:

	/*//LOCAL*/

public:
};
/*//END NAME*/

/*************************************************************************/

/***********************     6. _farineh_R_TRIG FUNCTION BLOCK       **************/

/*//NAME : _farineh_R_TRIG*/
class _farineh_R_TRIG:public BlockBase
{
public:

	_farineh_R_TRIG();
	 ~_farineh_R_TRIG();

	/*//INPUTS*/
	bool CLK;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

	bool M_r;

protected:	
	/*//LOCAL*/

public:
};
/*//END NAME*/

/*************************************************************************/



/***********************     7. F_TRIG FUNCTION BLOCK       **************/

/*//NAME : F_trig*/
class _farineh_F_TRIG:public BlockBase
{
public:

	_farineh_F_TRIG();
	 ~_farineh_F_TRIG();

	/*//INPUTS*/
	bool CLK;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

	bool M_f;
protected:
	/*//LOCAL*/
	/*//END LOCAL*/

public:
};
/*//END NAME*/
/*************************************************************************/


/***********************     8. _farineh_CTU FUNCTION BLOCK       *****************/
template<class T>
struct getPv 
{
	enum{ MIN = 0, MAX = 32767};
};

template<>
struct getPv<__int16>
{
	enum{ MIN = -32768, MAX = 32767};
};

template<>
struct getPv<__int32>
{
	enum{ MIN = -2147483648, MAX = 2147483647};
};

template<>
struct getPv<__int64>
{
	enum{ MIN = -2147483648, MAX = 2147483647};
};

template<>
struct getPv<u_int32>
{
	enum{ MIN = 0, MAX = 2147483647};
};

template<>
struct getPv<u_int64>
{
	enum{ MIN = 0, MAX = 2147483647};
};

/*//NAME : _farineh_CTU*/
template <class T>
class _farineh_CTU:public BlockBase
{
public:

	_farineh_CTU()
	{
		PvMax = getPv<T>::MAX;
		Initialize();
	}
	
	/*//INPUTS*/
	bool CU;
	bool R;
	T  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	T  CV;
	/*//END OUTPUTS*/


	void Initialize() 
	{
		Q = false;
		CU = false;
		R = false ;
		PV = 0; //TODO
		CV = 0;
	}
	void ControlAlgorithm()
	{
		if( R )
			CV = 0 ;
		else
		{
			if ( CU && ( CV < PvMax ))
				CV ++;
		}
		Q = ( CV >= PV ) ;
	}


protected:

	/*//LOCAL*/
	T PvMax;
	/*//END LOCAL*/

public:
};

/*//END NAME*/

/*************************************************************************/


/***********************     9. _farineh_CTD FUNCTION BLOCK       *****************/


/*//NAME : _farineh_CTD*/
template <class T>
class _farineh_CTD:public BlockBase
{
protected:

	/*//LOCAL*/
	T PvMin;
	/*//END LOCAL*/

public:
	_farineh_CTD()
	{
		PvMin = getPv<T>::MIN; 
		Initialize();
	}
	
	/*//INPUTS*/
	bool CD;
	bool LD;
	T  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	T  CV;
	/*//END OUTPUTS*/


	void Initialize()
	{
		CD = false;
		LD = false;
		Q = false ;
		PV = 0; //TODO
		CV = getPv<T>::MAX;
	}
	void ControlAlgorithm()
	{
		if( LD )
			CV = PV;
		else
		{
			if( CD && ( CV > PvMin ))
				CV--;
		}
		
		Q = (CV <= 0);		
	}
};
/*//END NAME*/

/*************************************************************************/


/***********************     10. _farineh_CTUD FUNCTION BLOCK       ****************/



/*//NAME : _farineh_CTUD*/
template <class T>
class _farineh_CTUD:public BlockBase
{
public:

	_farineh_CTUD()
	{
		PvMax = getPv<T>::MAX;
		PvMin = getPv<T>::MIN;
		Initialize();
	}
	
	/*//INPUTS*/
	bool CU;
	bool CD;
	bool R;
	bool LD;
	T  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool QU;
	bool QD;
	T  CV;
	/*//END OUTPUTS*/


	void Initialize()
	{
		CU = false;
		CD = false;
		R = false;
		LD = false ;
		QU = false;
		QD = false;
		PV = 0;
		CV = 0;
	}
	void ControlAlgorithm()
	{
		if( R )
			CV = 0;
		else
		{
			if( LD )
				CV = PV;
			else
			{
				if( CU && !CD )
				{
					if( CV < PvMax )
						CV++;
				}
				else if( CD && !CU )
				{
					if( CV > PvMin )
						CV--;
				}
			}
		}

		if( CV >= PV )
			QU = 1;
		if( CV < PV )
			QU = 0;
		if( CV <= 0 )
			QD = 1;
		if( CV > 0 )
			QD = 0;
	}

protected:

	/*//LOCAL*/
	T PvMax;
	T PvMin;
	/*//END LOCAL*/

public:
};
/*//END NAME*/

/*************************************************************************/


/***********************     11. _farineh_TON FUNCTION BLOCK       *****************/

/*//NAME : _farineh_TON*/
class _farineh_TON:public BlockBase
{
public:

	_farineh_TON();
	 ~_farineh_TON();

	/*//INPUTS*/
	bool INPUT;
	TimeValue PT;
	bool Reset;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	TimeValue ET;
	/*//END OUTPUTS*/

	bool prevInput;
	bool firstTime;

	TimeValue counting_start_time;

	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/

/***********************     12. _farineh_TP FUNCTION BLOCK       *****************/

/*//NAME : _farineh_TP*/
class _farineh_TP:public BlockBase
{
public:

	_farineh_TP();
	 ~_farineh_TP();

	/*//INPUTS*/
	bool INPUT;
	bool Reset;

	TimeValue PT;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	TimeValue ET;
	/*
	bool counting;
	bool canRaise;*/
	/*//END OUTPUTS*/



	bool prevInput;
	bool firstTime;

	TimeValue counting_start_time;

	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/

/*************************************************************************/

/***********************     13. _farineh_TOF FUNCTION BLOCK       ****************/

/*//NAME : _farineh_TOF*/
class _farineh_TOF:public BlockBase
{
public:

	_farineh_TOF();
	 ~_farineh_TOF();

	/*//INPUTS*/
	bool INPUT;
	TimeValue PT;
	bool Reset;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	TimeValue ET;
	/*//END OUTPUTS*/


	bool prevInput;
	bool firstTime;
	
	TimeValue counting_start_time;

	void Initialize();
	void ControlAlgorithm();
	void Run();

};
/*//END NAME*/

/*************************************************************************/

/***********************     14. _farineh_RTC FUNCTION BLOCK       ****************/

/*//NAME : _farineh_RTC*/
class _farineh_RTC:public BlockBase
{
public:

	_farineh_RTC();
	 ~_farineh_RTC();

	/*//INPUTS*/
	bool EN;
	float PDT;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	float CDT;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/

/***********************     1. IEC61131_SR FUNCTION BLOCK       ******************/

/*//NAME : IEC61131_SR*/
class IEC61131_SR
{
public:
	IEC61131_SR();
	virtual ~IEC61131_SR();

	/*//INPUTS*/
	bool S1;
	bool R;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q1;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();


protected:

public:
};
/*//END NAME*/

/*************************************************************************/


/***********************     2. IEC61131_RS FUNCTION BLOCK       ******************/

/*//NAME : IEC61131_RS*/
class IEC61131_RS:public BlockBase
{
public:

	IEC61131_RS();
	virtual ~IEC61131_RS();

	/*//INPUTS*/
	bool S;
	bool R1;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q1;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/

/***********************     3. IEC61131_S FUNCTION BLOCK       ******************/

/*//NAME : IEC61131_S*/
class IEC61131_S:public BlockBase
{
public:

	IEC61131_S();
	virtual ~IEC61131_S();


	/*//INPUTS*/
	bool S;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/

	

	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/
/***********************     4. IEC61131_R FUNCTION BLOCK       ******************/

/*//NAME : IEC61131_R*/
class IEC61131_R:public BlockBase
{
public:

	IEC61131_R();
	virtual ~IEC61131_R();

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/

		/*//INPUTS*/
	bool R;
	/*//END INPUTS*/

	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/
/*************************************************************************/

/***********************     5. IEC61131_SEMA FUNCTION BLOCK       ****************/

/*//NAME : IEC61131_SEMA*/
class IEC61131_SEMA:public BlockBase
{
public:

	IEC61131_SEMA();
	virtual ~IEC61131_SEMA();

	/*//INPUTS*/
	bool CLAIM;
	bool RELEASE;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool BUSY;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

	bool X;
protected:

	/*//LOCAL*/

public:
};
/*//END NAME*/

/*************************************************************************/

/***********************     6. IEC61131_R_TRIG FUNCTION BLOCK       **************/

/*//NAME : IEC61131_R_TRIG*/
class IEC61131_R_TRIG:public BlockBase
{
public:

	IEC61131_R_TRIG();
	virtual ~IEC61131_R_TRIG();

	/*//INPUTS*/
	bool CLK;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

	bool M_r;

protected:	
	/*//LOCAL*/

public:
};
/*//END NAME*/

/*************************************************************************/

/***********************     7. F_TRIG FUNCTION BLOCK       **************/

/*//NAME : F_trig*/
class IEC61131_F_TRIG:public BlockBase
{
public:

	IEC61131_F_TRIG();
	virtual ~IEC61131_F_TRIG();

	/*//INPUTS*/
	bool CLK;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

	bool M_f;
protected:
	/*//LOCAL*/
	/*//END LOCAL*/

public:
};
/*//END NAME*/

/*************************************************************************/

/***********************     8. IEC61131_CTU FUNCTION BLOCK       *****************/

struct getPv_n_int16
{
	enum{ MIN = 0, MAX = 32767};
};

struct getPv_int16
{
	enum{ MIN = -32768, MAX = 32767};
};

struct getPv_int32
{
	enum{ MIN = -2147483648, MAX = 2147483647};
};

struct getPv_int64
{
	enum{ MIN = -2147483648, MAX = 2147483647};
};

struct getPv_u_int32
{
	enum{ MIN = 0, MAX = 2147483647};
};

struct getPv_u_int64
{
	enum{ MIN = 0, MAX = 2147483647};
};

/*//NAME : IEC61131_CTU*/
class IEC61131_CTU:public BlockBase
{
public:

	IEC61131_CTU();

	/*//INPUTS*/
	bool CU;
	bool R;
	__int16  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	__int16  CV;
	/*//END OUTPUTS*/


	void Initialize() ;
	void ControlAlgorithm();
	void Run();


protected:

	/*//LOCAL*/
	__int16 PvMax;
	/*//END LOCAL*/

public:
};

/*//END NAME*/

class IEC61131_CTU_DINT:public BlockBase
{
public:

     IEC61131_CTU_DINT();
	
	/*//INPUTS*/
	bool CU;
	bool R;
	__int32  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	__int32  CV;
	/*//END OUTPUTS*/


	void Initialize() ;
	void ControlAlgorithm();
	void Run();


protected:

	/*//LOCAL*/
	__int32 PvMax;
	/*//END LOCAL*/

public:
};

/*//END NAME*/


class IEC61131_CTU_LINT:public BlockBase
{
public:

     IEC61131_CTU_LINT();
	
	/*//INPUTS*/
	bool CU;
	bool R;
	__int64  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	__int64  CV;
	/*//END OUTPUTS*/


	void Initialize() ;
	void ControlAlgorithm();
	void Run();


protected:

	/*//LOCAL*/
	__int64 PvMax;
	/*//END LOCAL*/

public:
};

/*//END NAME*/


class IEC61131_CTU_ULINT:public BlockBase
{
public:

    IEC61131_CTU_ULINT();
	
	/*//INPUTS*/
	bool CU;
	bool R;
	u_int64  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	u_int64  CV;
	/*//END OUTPUTS*/


	void Initialize() ;
	void ControlAlgorithm();
	void Run();


protected:

	/*//LOCAL*/
	u_int64 PvMax;
	/*//END LOCAL*/

public:
};

/*//END NAME*/


class IEC61131_CTU_UDINT:public BlockBase
{
public:

    IEC61131_CTU_UDINT();
	
	/*//INPUTS*/
	bool CU;
	bool R;
	u_int32  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	u_int32  CV;
	/*//END OUTPUTS*/


	void Initialize() ;
	void ControlAlgorithm();
	void Run();


protected:

	/*//LOCAL*/
	u_int32 PvMax;
	/*//END LOCAL*/

public:
};

/*//END NAME*/


/*************************************************************************/


/***********************     9. IEC61131_CTD FUNCTION BLOCK       *****************/



/*//NAME : IEC61131_CTD*/

class IEC61131_CTD:public BlockBase
{
protected:

	/*//LOCAL*/
	short int PvMin;
	/*//END LOCAL*/

public:
	IEC61131_CTD();
	
	/*//INPUTS*/
	bool CD;
	bool LD;
	short int  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	short int  CV;
	/*//END OUTPUTS*/

	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/



class IEC61131_CTD_DINT:public BlockBase
{
protected:

	/*//LOCAL*/
	int PvMin;
	/*//END LOCAL*/

public:
	IEC61131_CTD_DINT();
	
	/*//INPUTS*/
	bool CD;
	bool LD;
	int  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	int  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/


class IEC61131_CTD_LINT:public BlockBase
{
protected:

	/*//LOCAL*/
	__int64 PvMin;
	/*//END LOCAL*/

public:
	IEC61131_CTD_LINT();
	
	/*//INPUTS*/
	bool CD;
	bool LD;
	__int64  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	__int64  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/




class IEC61131_CTD_UDINT:public BlockBase
{
protected:

	/*//LOCAL*/
	u_int32 PvMin;
	/*//END LOCAL*/

public:
	IEC61131_CTD_UDINT();
	
	/*//INPUTS*/
	bool CD;
	bool LD;
	u_int32  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	u_int32  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/


class IEC61131_CTD_ULINT:public BlockBase
{
protected:

	/*//LOCAL*/
	u_int64 PvMin;
	/*//END LOCAL*/

public:
	IEC61131_CTD_ULINT();
	
	/*//INPUTS*/
	bool CD;
	bool LD;
	u_int64  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	u_int64  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/



/*************************************************************************/


/***********************     10. IEC61131_CTUD FUNCTION BLOCK       ****************/



/*//NAME : IEC61131_CTUD*/
class IEC61131_CTUD:public BlockBase
{
public:

	IEC61131_CTUD();
	
	/*//INPUTS*/
	bool CU;
	bool CD;
	bool R;
	bool LD;
	__int16  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool QU;
	bool QD;
	__int16  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

	/*//LOCAL*/
	__int16 PvMax;
	__int16 PvMin;
	/*//END LOCAL*/

public:
};
/*//END NAME*/



/*//NAME : IEC61131_CTUD*/
class IEC61131_CTUD_DINT:public BlockBase
{
public:

	IEC61131_CTUD_DINT();
	
	/*//INPUTS*/
	bool CU;
	bool CD;
	bool R;
	bool LD;
	__int32  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool QU;
	bool QD;
	__int32  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

	/*//LOCAL*/
	__int32 PvMax;
	__int32 PvMin;
	/*//END LOCAL*/

public:
};
/*//END NAME*/



/*//NAME : IEC61131_CTUD*/
class IEC61131_CTUD_LINT:public BlockBase
{
public:

	IEC61131_CTUD_LINT();
	
	/*//INPUTS*/
	bool CU;
	bool CD;
	bool R;
	bool LD;
	__int64  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool QU;
	bool QD;
	__int64  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

	/*//LOCAL*/
	__int64 PvMax;
	__int64 PvMin;
	/*//END LOCAL*/

public:
};
/*//END NAME*/




/*//NAME : IEC61131_CTUD*/
class IEC61131_CTUD_ULINT:public BlockBase
{
public:

	IEC61131_CTUD_ULINT();
	
	/*//INPUTS*/
	bool CU;
	bool CD;
	bool R;
	bool LD;
	u_int64  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool QU;
	bool QD;
	u_int64  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

	/*//LOCAL*/
	u_int64 PvMax;
	u_int64 PvMin;
	/*//END LOCAL*/

public:
};
/*//END NAME*/





/*//NAME : IEC61131_CTUD*/
class IEC61131_CTUD_UDINT:public BlockBase
{
public:

	IEC61131_CTUD_UDINT();
	
	/*//INPUTS*/
	bool CU;
	bool CD;
	bool R;
	bool LD;
	u_int32  PV;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool QU;
	bool QD;
	u_int32  CV;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

	/*//LOCAL*/
	u_int32 PvMax;
	u_int32 PvMin;
	/*//END LOCAL*/

public:
};
/*//END NAME*/


/*************************************************************************/

/***********************     11. IEC61131_TON FUNCTION BLOCK       *****************/

/*//NAME : IEC61131_TON*/
class IEC61131_TON:public BlockBase
{
public:

	IEC61131_TON();
	virtual ~IEC61131_TON();

	/*//INPUTS*/
	bool INPUT;
	TimeValue PT;
	bool Reset;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	TimeValue ET;
	/*//END OUTPUTS*/

	bool prevInput;
	bool firstTime;

	TimeValue counting_start_time;

	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/

/*************************************************************************/

/***********************     12. IEC61131_TP FUNCTION BLOCK       *****************/

/*//NAME : IEC61131_TP*/
class IEC61131_TP:public BlockBase
{
public:

	IEC61131_TP();
	virtual ~IEC61131_TP();

	/*//INPUTS*/
	bool INPUT;
	bool Reset;

	TimeValue PT;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	TimeValue ET;
	/*
	bool counting;
	bool canRaise;*/
	/*//END OUTPUTS*/



	bool prevInput;
	bool firstTime;

	TimeValue counting_start_time;

	void Initialize();
	void ControlAlgorithm();
	void Run();
};
/*//END NAME*/

/*************************************************************************/

/***********************     13. IEC61131_TOF FUNCTION BLOCK       ****************/

/*//NAME : IEC61131_TOF*/
class IEC61131_TOF:public BlockBase
{
public:

	IEC61131_TOF();
	virtual ~IEC61131_TOF();

	/*//INPUTS*/
	bool INPUT;
	TimeValue PT;
	bool Reset;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	TimeValue ET;
	/*//END OUTPUTS*/


	bool prevInput;
	bool firstTime;
	
	TimeValue counting_start_time;

	void Initialize();
	void ControlAlgorithm();
	void Run();

};
/*//END NAME*/

/*************************************************************************/

/***********************     14. IEC61131_RTC FUNCTION BLOCK       ****************/

/*//NAME : IEC61131_RTC*/
class IEC61131_RTC:public BlockBase
{
public:

	IEC61131_RTC();
	virtual ~IEC61131_RTC();

	/*//INPUTS*/
	bool EN;
	TimeDifference PDT;
	/*//END INPUTS*/

	/*//OUTPUTS*/
	bool Q;
	TimeDifference CDT;
	/*//END OUTPUTS*/


	void Initialize();
	void ControlAlgorithm();
	void Run();

protected:

public:
};
/*//END NAME*/

/*************************************************************************/
/******     END OF DEFINITIONES FOR STANDARD FUNCTION BLOCKS         *****/
/*************************************************************************/

#endif //STD_FBN
