#ifndef SELECTIONFUNCTIONS_H_
#define SELECTIONFUNCTIONS_H_
#include <stdio.h>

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

// #include "BlockBase.h"
//
//------------------------------------------- Selection Functions ------------------------------------
template <class T>
T _farineh_MUX(int k, T* IN, int N)
{
	if(k < N)
		return IN[k];
	T error = (T) 0;
	return error;
}

template <class T>
T _farineh_SEL(bool G, T IN1, T IN2)
{
	return (G ? IN2 : IN1);
}

template <class T>
T _farineh_SEL4(bool G1,bool G0, T IN0, T IN1, T IN2, T IN3)
{

	if (G1)
		return (G0 ? IN3 : IN2);
	return (G0 ? IN1 : IN0);
}


template <class T>
T getMax(T IN1, T IN2)
{
	if(IN1 >= IN2)
		return IN1;
	
	return IN2;
}

template <class T>
T getMin(T IN1, T IN2)
{
	if(IN1 <= IN2)
		return IN1;
	
	return IN2;
}

template <class T>
T _farineh_LIMIT(T MN, T IN, T MX)
{
	return getMin(MX, getMax(IN, MN));
}


template <class T>
T _farineh_MAX(T* IN, int N)
{
	T max = IN[0];
	int n = N - 1;
	int i = 1;
	while(n > 0)
	{
		max = getMax(max, IN[i]);
		n--;
		i++;
	}
	return max;
}


template <class T>
T _farineh_MIN(T* IN, int N)
{
	T min = IN[0];
	int n = N - 1;
	int i = 1;
	while(n > 0)
	{
		min = getMin(min, IN[i]);
		n--;
		i++;
	}
	return min;

}


//------------------------------------------- End Selection Functions ------------------------------------

#endif /*SELECTIONFUNCTIONS_H_*/
