#ifndef STD_TimeDifference
#define STD_TimeDifference

inline TimeDifference operator+(TimeDifference first, TimeDifference second)
{
    TimeDifference sum;
    sum.numberOfDays = first.numberOfDays + second.numberOfDays;
    Unsigned32 temp = first.numberOfMilliseconds + second.numberOfMilliseconds;
    sum.numberOfDays += temp / (24 * 60 * 60 * 1000);
    sum.numberOfMilliseconds = temp % (24 * 60 * 60 * 1000);
    return sum;
}

#endif