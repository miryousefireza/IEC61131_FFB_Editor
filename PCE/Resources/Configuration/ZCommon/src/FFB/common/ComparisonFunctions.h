#ifndef COMPARISONFUNCTIONS_H_
#define COMPARISONFUNCTIONS_H_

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
#include <string.h>
#include <string>
// #include "BlockBase.h"

//------------------------------------------- Comparison Functions ------------------------------------

template <class T>
bool _farineh_GT(bool b, T IN1, T IN2)
{
	return IN1 > IN2;
}

template <class T>
bool _farineh_GE(bool b, T IN1, T IN2)
{
	return IN1 >= IN2;
}

template <class T>
bool _farineh_EQ(bool b, T IN1, T IN2)
{
	return IN1 == IN2;
}

template <class T>
bool _farineh_LE(bool b, T IN1, T IN2)
{
	return IN1 <= IN2;
}

template <class T>
bool _farineh_LT(bool b, T IN1, T IN2)
{
	return IN1 < IN2;
}

template <class T>
bool _farineh_NE(bool b, T IN1, T IN2)
{
	return IN1 != IN2;
}
//------------------------------------------- End Comparison Functions ------------------------------------

#endif /*COMPARISONFUNCTIONS_H_*/
