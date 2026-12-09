#ifndef BITSTRINGFUNCTIONS_
#define BITSTRINGFUNCTIONS_

#undef IN

//
//
//------------------------------------------- Bit String ------------------------------------
template <class T, class S>
T _farineh_SHL(T IN, S N)
{
	return (IN << N);
}

template <class T, class S>
T _farineh_SHR(T IN, S N)
{
	return (IN >> N);
}

template <class T, class S>
T _farineh_ROL(T IN, S N)
{
	int shiftCount = (N - ((N / 64) * 64));
	int remainedCount = 64 - shiftCount;
	T temp = (IN >> remainedCount); ;
	T ROL = (IN << shiftCount);
	ROL = ROL | temp;
	return ROL;
}

template <class T, class S>
T _farineh_ROR(T IN, S N)
{
	int shiftCount = (N - ((N / 64) * 64));
	int remainedCount = 64 - shiftCount;
	T temp = (IN << remainedCount); ;
	T ROR = (IN >> shiftCount);
	ROR = ROR | temp;
	return ROR;
}
//------------------------------------------- End Bit String Functions ------------------------------------

#endif /*BITSTRINGFUNCTIONS_*/
