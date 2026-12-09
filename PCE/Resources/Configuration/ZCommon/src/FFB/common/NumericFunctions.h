#ifndef _farineh_NUMERICFUNCTIONS
#define _farineh_NUMERICFUNCTIONS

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

#include "string.h"
#include <wchar.h>
#include <math.h>
#include <stdlib.h>
// #include "BlockBase.h"
//------------------------------------------- Numerical ------------------------------------

template<class T>
T _farineh_MOD(T IN1, T IN2)
{
	if(IN2 == 0)
		return 0;
	return (IN1 % IN2);

}

template<class T>
T _farineh_DIV(T IN1, T IN2)
{
	if(IN2 == 0)
		return 0;
	return (IN1 / IN2);

}

double _farineh_EXPT(double IN1, double IN2);

double _farineh_ABS(double IN);


double _farineh_SQRT(double IN);


double _farineh_LN(double IN);


double _farineh_LOG(double IN);

double _farineh_EXP(double IN);

double _farineh_SIN(double IN);

double _farineh_COS(double IN);

double _farineh_TAN(double IN);

double _farineh_ASIN(double IN);

double _farineh_ACOS(double IN);

double _farineh_ATAN(double IN);

//------------------------------------------- End Numerical ------------------------------------
#endif
