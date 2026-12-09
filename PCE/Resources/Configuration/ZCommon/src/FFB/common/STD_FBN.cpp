/*************************************************************************/
/********    START OF C_CODE FOR STANDARD FUNCTION BLOCKS      ***********/
/*************************************************************************/

/***********************     1. _farineh_SR FUNCTION BLOCK       ******************/
_farineh_SR::_farineh_SR() : BlockBase()
{
}

_farineh_SR::~_farineh_SR()
{
}

void _farineh_SR::Initialize()
{
	BlockBase::Initialize();
	Q1 = 0;
}

void _farineh_SR::ControlAlgorithm()
{
	Q1 = S1 || (!R && Q1);
}

void _farineh_SR::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}
/***********************     2. _farineh_RS FUNCTION BLOCK       ******************/

_farineh_RS::_farineh_RS() : BlockBase()
{
}

_farineh_RS::~_farineh_RS()
{
}

void _farineh_RS::Initialize()
{
	BlockBase::Initialize();
	Q1 = 0;
}

void _farineh_RS::ControlAlgorithm()
{
	Q1 = !R1 && (Q1 || S);
}

void _farineh_RS::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     3. _farineh_SEMA FUNCTION BLOCK      *****************/

_farineh_SEMA::_farineh_SEMA() : BlockBase()
{
}

_farineh_SEMA::~_farineh_SEMA()
{
}

void _farineh_SEMA::Initialize()
{
	BlockBase::Initialize();
	BUSY = 0;
	X = 0;
}

void _farineh_SEMA::ControlAlgorithm()
{
	//  tim_val = timing;
	BUSY = X;
	if(CLAIM)
		X = 1;
	else
		if(RELEASE)
		{
			X = 0;
			BUSY = X;
		}
}
void _farineh_SEMA::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     4. _farineh_R_TRIG FUNCTION BLOCK      ***************/

_farineh_R_TRIG::_farineh_R_TRIG() : BlockBase()
{
}

_farineh_R_TRIG::~_farineh_R_TRIG()
{
}

void _farineh_R_TRIG::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
	M_r = 1;
}

void _farineh_R_TRIG::ControlAlgorithm()
{
	Q = !M_r && CLK;
	M_r = CLK;
}
void _farineh_R_TRIG::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     5. F_TRIG FUNCTION BLOCK      ***************/

_farineh_F_TRIG::_farineh_F_TRIG() : BlockBase()
{
}

_farineh_F_TRIG::~_farineh_F_TRIG()
{
}

void _farineh_F_TRIG::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
	M_f = 1;
}

void _farineh_F_TRIG::ControlAlgorithm()
{
	Q  =  !M_f && !CLK;
	M_f = !CLK;
}
void _farineh_F_TRIG::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     6. _farineh_CTU FUNCTION BLOCK      ******************/
/*
_farineh_CTU::_farineh_CTU() : BlockBase()
{
}

_farineh_CTU::~_farineh_CTU()
{
}

void _farineh_CTU::Initialize()
{
	Q = 0;
	CV = 0;
	M_ctu = 0;

}

void _farineh_CTU::ControlAlgorithm()
{
 if (R)
	CV = 0 ;
 else if (CU && (CV < PvMax))
     CV ++;
 Q = (CV >= PV) ;
}
*/
/***********************     7. _farineh_CTD FUNCTION BLOCK      ******************/
/*
_farineh_CTD::_farineh_CTD() : BlockBase()
{
}

_farineh_CTD::~_farineh_CTD()
{
}

void _farineh_CTD::Initialize()
{
	Q = 0;
	CV = PV;
	M_ctd = 0;
}

void _farineh_CTD::ControlAlgorithm()
{
	if(LD)
		CV = PV;
	else
	{
		if(!M_ctd && CD)
			if(CV > PvMin)
				CV--;
	}

	if(CV <=  0)
		Q = 1;

	if(CV > 0)
		Q = 0;
	M_ctd = CD;
}
*/
/***********************     8. _farineh_CTUD FUNCTION BLOCK      *****************/
/*
_farineh_CTUD::_farineh_CTUD() : BlockBase()
{
}

_farineh_CTUD::~_farineh_CTUD()
{
}

void _farineh_CTUD::Initialize()
{
	QU = 0;
	QD = 0;
	CV = 0;
	M_cu = 0;
	M_cd = 0;
}

void _farineh_CTUD::ControlAlgorithm()
{
	if(R)
		CV = 0;
	else
	{
		if(LD)
			CV = PV;
		else
		{
			//if(!M_cu && CU)
			//	if(CV < PvMax)
			//		CV++;
			if(!(CU && CD))
				if(CU && (CV < PvMax))
					CV++;
			else if((CV > PvMin) && CD)
					CV--;
		}
	}

	if(CV >= PV)
		QU = 1;
	if(CV < PV)
		QU = 0;
	if(CV <=  0)
		QD = 1;
	if(CV > 0)
		QD = 0;
	M_cu = CU;
	M_cd = CD;
}
*/
/***********************     9. _farineh_TON FUNCTION BLOCK      ******************/
_farineh_TON::_farineh_TON() : BlockBase()
{
}

_farineh_TON::~_farineh_TON()
{
}

void _farineh_TON::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
	ET = 0;
	counting_start_time = 0;
	firstTime = true;
	prevInput = false;
	Reset= false;
}

void _farineh_TON::ControlAlgorithm()
{
	bool RaisingEdge = false;
	bool FallingEdge = false;
	if (Reset)
		Initialize();
	if (firstTime)
	{
		if (INPUT)
		{
			RaisingEdge = true;
		}
		prevInput = INPUT;
		firstTime = false;
	}
	if (!prevInput && INPUT)
		RaisingEdge = true;
	else if (prevInput && !INPUT)
		FallingEdge = true;

	if(RaisingEdge)
	{
		counting_start_time	= GetTimeStamp();
		Q=0;
		ET=0;
	}
	else
	{
		if (INPUT)
		{
			if (counting_start_time>0) // Supposed that a raising edge was seen a while later
			{
				TimeValue now = GetTimeStamp();
				ET = now - counting_start_time;
				Q=ET >= PT ;
				if (ET >= PT)
					counting_start_time = 0;
			}
			else if (firstTime)
			{
				ET = 0;
				Q=0;
			}
		}
	}
	if (!INPUT)
		{
			Q = 0;
			counting_start_time = 0;
			ET = 0;
		}
	prevInput = INPUT;
}
void _farineh_TON::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     10. _farineh_TP FUNCTION BLOCK      ******************/
_farineh_TP::_farineh_TP() : BlockBase()
{
}

_farineh_TP::~_farineh_TP()
{
}

void _farineh_TP::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
	ET = 0;
	counting_start_time = 0;
	firstTime = true;
	Reset= false;
}

void _farineh_TP::ControlAlgorithm()
{
	bool RaisingEdge = false;
	if (Reset)
		Initialize();
	if (firstTime)
	{
		prevInput = INPUT;
		firstTime = false;
		if(INPUT)
		{
			Q = 0;
			RaisingEdge = true;
		}
	}
	if (!prevInput && INPUT)
	{
		RaisingEdge = true;
	}

	if(Q)					// Q = TRUE
	{
		if (counting_start_time>0) // Supposed that a raising edge was seen a while later
		{
			TimeValue now = GetTimeStamp();
			ET = now - counting_start_time;
			if (ET >= PT )
			{
				Q=0;
			//	ET =0;
				counting_start_time = 0;
			}
		}
		else
		{
			Q=0;
			ET =0;
			counting_start_time = 0;
		}
	}
	else 
		if (RaisingEdge)  // Q = FALSE
		{
			Q = 1;
			counting_start_time	= GetTimeStamp();
		}
		else
		{
			ET = 0;
			counting_start_time = 0;
		}

	prevInput = INPUT;

}
void _farineh_TP::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     11. _farineh_TOF FUNCTION BLOCK      *****************/
_farineh_TOF::_farineh_TOF() : BlockBase()
{
}

_farineh_TOF::~_farineh_TOF()
{
}

void _farineh_TOF::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
	ET = 0;
	counting_start_time = 0;
	firstTime = true;
	prevInput = false;
	Reset= false;
}

void _farineh_TOF::ControlAlgorithm()
{
	bool FallingEdge = false;
	if (Reset)
		Initialize();
	if (firstTime)
	{
		firstTime = false;
		prevInput = INPUT;
		//if(!INPUT)
		//	FallingEdge = true;
	}
	
	if (prevInput && !INPUT)
		FallingEdge = true;
	
	if(!INPUT)					// Q = TRUE
	{
		if (counting_start_time>0) // Supposed that a raising edge was seen a while later
		{
			TimeValue now = GetTimeStamp();
			ET = now - counting_start_time;
			if (ET >= PT )
			{
				Q=0;
		//		ET =0;
				counting_start_time = 0;
			}
		}
		else if (FallingEdge)
		{
			Q = 1;
			counting_start_time	= GetTimeStamp();
		}
		else
		{
			Q=0;
			//ET =0;
			counting_start_time = 0;
		}
	}
	else //INPUT = TRUE
	{
		Q = 1;
		ET = 0;
		counting_start_time = 0;
	}
	prevInput = INPUT;
}
void _farineh_TOF::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     12. _farineh_RTC FUNCTION BLOCK      *****************/
_farineh_RTC::_farineh_RTC() : BlockBase()
{
}

_farineh_RTC::~_farineh_RTC()
{
}

void _farineh_RTC::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
	CDT = 0;
}

void _farineh_RTC::ControlAlgorithm()
{
	if(EN)
		CDT = PDT;
	Q = EN;
}
void _farineh_RTC::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     13. _farineh_S FUNCTION BLOCK      *****************/
_farineh_S::_farineh_S() : BlockBase()
{
}

_farineh_S::~_farineh_S()
{
}

void _farineh_S::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
}

void _farineh_S::ControlAlgorithm()
{
	Q = S || Q;
}
void _farineh_S::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/***********************     14. _farineh_R FUNCTION BLOCK      *****************/
_farineh_R::_farineh_R() : BlockBase()
{
}

_farineh_R::~_farineh_R()
{
}

void _farineh_R::Initialize()
{
	BlockBase::Initialize();
	Q = 0;
}

void _farineh_R::ControlAlgorithm()
{
	Q = !Q || R ? false : Q;
}
void _farineh_R::Run()
{
	if(BlockBase::Enable())
		ControlAlgorithm();
}

/*************************************************************************/
/******************    END OF STANDARD FUNCTION BLOCKS     ***************/
/*************************************************************************/
