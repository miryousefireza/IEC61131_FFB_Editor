#ifndef TYPECONVERSIONFUNCTIONS_H_

#define TYPECONVERSIONFUNCTIONS_H_
#include <stdlib.h>
#include <string.h>
#include <string>
#include <math.h>
	#include "FBAP_DataStructures.h"

#ifndef QNX
	typedef unsigned char uint8_t;
	// typedef char int8_t;
	#define clock_gettime(a,b) _ftime64(b)
	#define timespec2nsec(x) ((1000*(*x).time+(*x).millitm)*1000)
	#define tv_sec time
	#define tv_nsec millitm
	#include <sys/timeb.h>
	//typedef _timeb timespec;
#else
	#include "time.h"
	#include <inttypes.h>
#endif
#include "BlockBase.h"
#include "basicTypes.h"
//------------------------------------------- Type ConversionFunctions ------------------------------------
using namespace std;


//------------------------------------------------- Real2TwoWord ---------------------------------------------------

class Real2TwoWord : public BlockBase {
public:
	Real2TwoWord ();
	~Real2TwoWord ();

	void PreRun();
	void PostRun();
	//Function instances
	//============= Input =====================
	bool  ENI;
	float  InputVar0;
	//============= Output =====================
	bool  ENO;
	u_int16  OutputVar0;
	u_int16  OutputVar1;
	//============= Local =====================
	DS166  Attributes;
	__int16  ST_REV;
	string  TAG_DESC;
	__int16  STRATEGY;
	__int8  ALERT_KEY;
	DS69  MODE_BLK;
	u_int16  BLOCK_ERR;
	//============= StaticLocal =====================
	string  _Version;
	//============= FunctionBock =====================
	//_farineh_CTD<__int16>  CTD1;


public: 
    void Run();
	void Initialize();
//    void Initialize();
    void Finalize();
	void ControlAlgorithm()
	{
		int IntegralPart = (int)((long)InputVar0);
		int DecimalPart = (int)((InputVar0 - IntegralPart) * 10000);
		OutputVar0 = IntegralPart;
		OutputVar1 = DecimalPart;
	};


};
//////______________________________________________________ real2twoWord End _____________________________________________
////
//////------------------------------------------------- twoWord2real ---------------------------------------------------
class TwoWord2Real : public BlockBase {
public:
	TwoWord2Real();
	~TwoWord2Real();

	void PreRun();
	void PostRun();
	//Function instances
	//============= Input =====================
	bool  ENI;
	u_int16  InputVar0;
	u_int16  InputVar1;
	//============= Output =====================
	bool  ENO;
	float  OutputVar0;
	//============= Local =====================
	DS166  Attributes;
	__int16  ST_REV;
	string  TAG_DESC;
	__int16  STRATEGY;
	__int8  ALERT_KEY;
	DS69  MODE_BLK;
	u_int16  BLOCK_ERR;
	//============= StaticLocal =====================
	string  _Version;
	//============= FunctionBock =====================
	//_farineh_CTD<__int16>  CTD1;



public:

public: 
    void Run();
	void Initialize();
//    void Initialize();
    void Finalize();
	void ControlAlgorithm(){};


};
//______________________________________________________ twoWord2real End _____________________________________________

//------------------------------------------------- W2F --------------------------------------------------- 
class TwoWord2Float : public BlockBase {
public:
	TwoWord2Float();
	~TwoWord2Float();

	void PreRun();
	void PostRun();
	//Function instances
	//============= Input =====================
	bool  ENI;
	u_int16 IN0;
	u_int16 IN1;
	//============= Output =====================
	bool  ENO;
	float  Output;
	//============= Local =====================
	DS166  Attributes;
	__int16  ST_REV;
	string  TAG_DESC;
	__int16  STRATEGY;
	__int8  ALERT_KEY;
	DS69  MODE_BLK;
	u_int16  BLOCK_ERR;
	//============= StaticLocal =====================
	string  _Version;
	//============= FunctionBock =====================
	TwoWord2Real  TwoWord2Real1;


public:

public: 
    void Run();
	void Initialize();
//    void Initialize();
    void Finalize();

	void ControlAlgorithm(){};

};
//______________________________________________________ W2F End _____________________________________________



//------------------------------------------------- F2W ---------------------------------------------------
class Float2TwoWord : public BlockBase{
public:
	Float2TwoWord();
	~Float2TwoWord();

	void PreRun();
	void PostRun();
	//Function instances
	//============= Input =====================
	bool  ENI;
	float  Input;
	//============= Output =====================
	bool  ENO;
	__int16 Out0;
	__int16 Out1;
	//============= Local =====================
	DS166  Attributes;
	__int16  ST_REV;
	string  TAG_DESC;
	__int16  STRATEGY;
	__int8  ALERT_KEY;
	DS69  MODE_BLK;
	u_int16  BLOCK_ERR;
	//============= StaticLocal =====================
	string  _Version;
	//============= FunctionBock =====================
	Real2TwoWord  Real2TwoWord1;

public:

public: 
    void Run();
	void Initialize();
	void ControlAlgorithm(){};
    void Finalize();


};
//______________________________________________________ F2W End _____________________________________________


//-------------------------------------------------  ---------------------------------------------------

double _farineh_TRUNC(float IN);

string _farineh_BOOL_TO_STRING(bool IN);

string _farineh_LREAL_TO_STRING(double IN);

string _farineh_REAL_TO_STRING(float IN);

string _farineh_ULINT_TO_STRING(unsigned long IN);

string _farineh_LINT_TO_STRING(long IN);

string _farineh_UDINT_TO_STRING(unsigned int IN);

string _farineh_DINT_TO_STRING(int IN);

string _farineh_UINT_TO_STRING(unsigned short IN);

string _farineh_INT_TO_STRING(short IN);

string _farineh_USINT_TO_STRING(uint8_t IN);

string _farineh_SINT_TO_STRING(int8_t IN);

//BCD

template <class T>
u_int8  TO_BYTE(T IN)
{
	u_int8 bcd;
	uint8_t div = IN / 10;
	if(div > 0)
	{
		uint8_t mod = IN % 10;
		bcd = TO_BYTE(IN / 10);
		bcd = bcd << 4;
		bcd += mod;
	}
	else
	{
		bcd = IN;
	}
	return bcd;
}
template <class T>
u_int16 TO_WORD(T IN)
{
	u_int16 bcd;
	uint8_t div = IN / 10;
	if(div > 0)
	{
		uint8_t mod = IN % 10;
		bcd = TO_WORD(IN / 10);
		bcd = bcd << 4;
		bcd += mod;
	}
	else
	{
		bcd = IN;
	}
	return bcd;
}
template <class T>
u_int32 TO_DWORD(T IN)
{
	u_int32 bcd;
	uint8_t div = IN / 10;
	if(div > 0)
	{
		uint8_t mod = IN % 10;
		bcd = TO_DWORD(IN / 10);
		bcd = bcd << 4;
		bcd += mod;
	}
	else
	{
		bcd = IN;
	}
	return bcd;
}

template <class T>
u_int64 TO_LWORD(T IN)
{
	u_int64 bcd;
	uint8_t div = IN / 10;
	if(div > 0)
	{
		uint8_t mod = IN % 10;
		bcd = TO_LWORD(IN / 10);
		bcd = bcd << 4;
		bcd += mod;
	}
	else
	{
		bcd = IN;
	}
	return bcd;
}



//TO BYTE
u_int8 _farineh_USINT_TO_BCD_BYTE(u_int8 IN);
u_int8 _farineh_UINT_TO_BCD_BYTE(u_int16 IN);
u_int8 _farineh_UDINT_TO_BCD_BYTE(u_int32 IN);
u_int8 _farineh_ULINT_TO_BCD_BYTE(u_int64 IN);

//TO WORD
u_int16 _farineh_USINT_TO_BCD_WORD(u_int8 IN);
u_int16 _farineh_UINT_TO_BCD_WORD(u_int16 IN);
u_int16 _farineh_UDINT_TO_BCD_WORD(u_int32 IN);
u_int16 _farineh_ULINT_TO_BCD_WORD(u_int64 IN);

//TO DWORD
u_int32 _farineh_USINT_TO_BCD_DWORD(u_int8 IN);
u_int32 _farineh_UINT_TO_BCD_DWORD(u_int16 IN);
u_int32 _farineh_UDINT_TO_BCD_DWORD(u_int32 IN);
u_int32 _farineh_ULINT_TO_BCD_DWORD(u_int64 IN);

//TO LWORD
u_int64 _farineh_USINT_TO_BCD_LWORD(u_int8 IN);
u_int64 _farineh_UINT_TO_BCD_LWORD(u_int16 IN);
u_int64 _farineh_UDINT_TO_BCD_LWORD(u_int32 IN);
u_int64 _farineh_ULINT_TO_BCD_LWORD(u_int64 IN);

u_int32 TO_UDINTMEMCPY(u_int32 IN);




template <class T>
u_int8 TO_USINT(T IN)
{
	u_int8 bcd_size = sizeof(IN);
	char* bcd;
	bcd = (char*) &IN;

	u_int8 integer = 0;
	for(int i = 0 ; i < bcd_size ; ++i)
	{
		integer += (((bcd[i] & 0xf0) >> 4) * 10 + (bcd[i] & 0x0f)) * ((u_int64) pow((float)10, i));
	}

	return integer;
}

template <class T>
u_int16 TO_UINT(T IN)
{
	u_int8 bcd_size = sizeof(IN);
	char* bcd;
	bcd = (char*) &IN;

	u_int16 integer = 0;
	for(int i = 0 ; i < bcd_size ; ++i)
	{
		integer += (((bcd[i] & 0xf0) >> 4) * 10 + (bcd[i] & 0x0f)) * ((u_int64) pow((float)10, i));
	}

	return integer;
}

template <class T>
u_int32 TO_UDINT(T IN)
{
	u_int8 bcd_size = sizeof(IN);
	char* bcd;
	bcd = (char*) &IN;

	u_int32 integer = 0;
	for(int i = 0 ; i < bcd_size ; ++i)
	{
		integer += (((bcd[i] & 0xf0) >> 4) * 10 + (bcd[i] & 0x0f)) * ((u_int64) pow((float)10, i));
	}

	return integer;
}
/*
u_int32 TO_UDINTMEMCPY1(u_int32 IN)
{
	u_int8 bcd_size = sizeof(IN);
	//char* bcd;
	//bcd = (char*) &IN;

	//u_int32 integer = 0;
	//for(int i = 0 ; i < bcd_size ; ++i)
	//{
	//	integer += (((bcd[i] & 0xf0) >> 4) * 10 + (bcd[i] & 0x0f)) * ((u_int64) pow((float)10, i));
	//}
	u_int16 res = IN;
	return res                                                                ;
}
*/
template <class T>
u_int64 TO_ULINT(T IN)
{
	u_int8 bcd_size = sizeof(IN);
	char* bcd;
	bcd = (char*) &IN;

	u_int64 integer = 0;
	for(int i = 0 ; i < bcd_size ; ++i)
	{
		integer += (((bcd[i] & 0xf0) >> 4) * 10 + (bcd[i] & 0x0f)) * ((u_int64) pow((float)10, i));
	}

	return integer;
}




//BCD TO USINT
u_int8 _farineh_BYTE_BCD_TO_USINT(u_int8 bcd);
u_int8 _farineh_WORD_BCD_TO_USINT(u_int16 bcd);
u_int8 _farineh_DWORD_BCD_TO_USINT(u_int32 bcd);
u_int8 _farineh_LWORD_BCD_TO_USINT(u_int64 bcd);

//BCD TO UINT
u_int16 _farineh_BYTE_BCD_TO_UINT(u_int8 bcd);
u_int16 _farineh_WORD_BCD_TO_UINT(u_int16 bcd);
u_int16 _farineh_DWORD_BCD_TO_UINT(u_int32 bcd);
u_int16 _farineh_LWORD_BCD_TO_UINT(u_int64 bcd);

//BCD TO UDINT
u_int32 _farineh_BYTE_BCD_TO_UDINT(u_int8 bcd);
u_int32 _farineh_WORD_BCD_TO_UDINT(u_int16 bcd);
u_int32 _farineh_DWORD_BCD_TO_UDINT(u_int32 bcd);
u_int32 _farineh_LWORD_BCD_TO_UDINT(u_int64 bcd);

//BCD TO ULINT
u_int64 _farineh_BYTE_BCD_TO_ULINT(u_int8 bcd);
u_int64 _farineh_WORD_BCD_TO_ULINT(u_int16 bcd);
u_int64 _farineh_DWORD_BCD_TO_ULINT(u_int32 bcd);
u_int64 _farineh_LWORD_BCD_TO_ULINT(u_int64 bcd);
//double _farineh_TIME_TO_REAL(TimeDifference timediff);

u_int64 _farineh_TIME_TO_ULINT(TimeDifference time);
unsigned int _farineh_TIME_TO_UINT(TimeDifference time);
float _farineh_TIME_TO_REAL(TimeDifference time);

static TimeDifference REAL_TO_TIME_RESULT;
static TimeDifference ULINT_TO_TIME_RESULT;
static TimeDifference UINT_TO_TIME_RESULT;

TimeDifference _farineh_REAL_TO_TIME(float time);
TimeDifference _farineh_ULINT_TO_TIME(u_int64 time);
TimeDifference _farineh_UINT_TO_TIME(u_int32 time);

#endif /*TYPECONVERSIONFUNCTIONS_H_*/

