
TimeValue DateTimeUtil::MakeDateTime(int year, int month, int day, int hour, int min, int sec, int millisec)
{
    // TODO: Implement millisec
    //  baraye saakhte time_t az rooye tm, bayad year - 1900 she va month - 1. Tebghe http://www.cplusplus.com/reference/clibrary/ctime/FFmktime.html
    struct tm retTm;
    retTm.tm_sec = sec;
    retTm.tm_min = min;
    retTm.tm_hour = hour;
    retTm.tm_mday = day;
    retTm.tm_mon = month - 1;
    retTm.tm_year = year - 1900;
    time_t timeToMake = 0;
    timeToMake = FFmktime(&retTm);

    // In block dare tarikhe 1/1/1971 ro misaze baraye diff gereftan
    struct tm _tm;
    _tm.tm_year = 71;
    _tm.tm_mon = 0;
    _tm.tm_mday = 0;
    _tm.tm_hour = 0;
    _tm.tm_min = 0;
    _tm.tm_sec = 0;
    time_t time1970 = 0;
    time1970 = FFmktime(&_tm);

    long diff = (long)FFdifftime(timeToMake, time1970);
    TimeValue  res = (TimeValue)((diff - 63072000L /*+ (int)(millisec / 1000)*/) * 32000LL );
    return res;
}

TimeValue DateTimeUtil::MakeDate(int year, int month, int day)
{
    return MakeDateTime(year, month, day, 0, 0, 0, 0);
}

TimeDifference DateTimeUtil::MakeTime(float hour, float min, float sec, float millisec)
{
    return MakeTime(0, hour, min, sec, millisec);
}

TimeDifference DateTimeUtil::MakeTime(unsigned int days, unsigned int hour, unsigned int min, unsigned int sec, unsigned int millisec)
{
    TimeDifference td;
    td.numberOfDays = (Unsigned16)days;
    td.numberOfMilliseconds = ((days - (Unsigned16)days) * 24 + hour) * 60 * 60 * 1000 + min * 60 * 1000 + sec * 1000 + millisec;

    return td;
}

TimeDifference DateTimeUtil::MakeTime(TimeValue timeToSet)
{
    TimeDifference td;

    Unsigned64 timeToSetInMillis = timeToSet / 32000;
    td.numberOfDays = timeToSetInMillis / (24 * 60 * 60 * 1000);
    td.numberOfMilliseconds = timeToSetInMillis % (24 * 60 * 60 * 1000);

    return td;
}
/******************************************************* */


Date1::Date1(Unsigned16 year, Unsigned8 month, Unsigned8 day)
{
    this->Year = year - 1900;
    this->Month = month - 1;
    this->Day = day;
}

Date1::Date1(Date &date)
{
    this->Year = date.Year;
    this->Month = date.Month;
    this->Day = date.Day;
}

Date1::Date1()
{
    Year = 106;
    Month = 0;
    Day = 1;
}

Date1::operator TimeValue()
{
    struct tm retTm;
    retTm.tm_sec = 0;
    retTm.tm_min = 0;
    retTm.tm_hour = 0;
    retTm.tm_mday = Day;
    retTm.tm_mon = Month;
    retTm.tm_year = Year;
    time_t timeToMake = 0;
    timeToMake = FFmktime(&retTm);


    // In block dare tarikhe 1/1/1971 ro misaze baraye diff gereftan
    struct tm _tm;
    _tm.tm_year = 71;
    _tm.tm_mon = 0;
    _tm.tm_mday = 0;
    _tm.tm_hour = 0;
    _tm.tm_min = 0;
    _tm.tm_sec = 0;
    time_t time1970 = 0;
    time1970 = FFmktime(&_tm);

    long diff = 0;
    diff = (long)FFdifftime(timeToMake, time1970);
    TimeValue res = (TimeValue)((diff - 63072000L /*+ (int)(millisec / 1000)*/) * 32000L);
    return res;
}

Date1 &Date1::operator=(TimeValue &tv)
{
    time_t seconds = tv / 32000 + 63072000L;
    struct tm _tm;
    _tm.tm_year = 71;
    _tm.tm_mon = 0;
    _tm.tm_mday = 0;
    _tm.tm_hour = 0;
    _tm.tm_min = 0;
    _tm.tm_sec = 0;
    time_t time1970 = 0;
    time1970 = FFmktime(&_tm);
    seconds += time1970;
    struct tm *_tm1;
    _tm1 = FFlocaltime(&seconds);
    this->Day = _tm1->tm_mday;
    this->Month = _tm1->tm_mon;
    this->Year = _tm1->tm_year;
    return *this;
}

Date1 &Date1::operator=(Date &date)
{
    this->Year = date.Year;
    this->Month = date.Month;
    this->Day = date.Day;
    return *this;
}

Date1::operator struct Date()
{
    struct Date dt;
    dt.Year = Year;
    dt.Month = Month;
    dt.Day = Day;
    dt.Hour = 0;
    dt.Minute = 0;
    dt.milliSecond = 0;
    return dt;
}
/********************************************* */

TimeOfDay1::TimeOfDay1()
{
    this->Hour = 0;
    this->Minute = 0;
    this->Second = 0;
    this->milliSecond = 0;
}

TimeOfDay1::TimeOfDay1(Unsigned8 Hour, Unsigned8 Minute, Unsigned8 Second, Unsigned16 milliSecond)
{
    this->Hour = Hour;
    this->Minute = Minute;
    this->Second = Second;
    this->milliSecond = milliSecond;
}

TimeOfDay1::TimeOfDay1(TimeOfDay &that)
{
    this->milliSecond = that.numberOfMillisecondsSinceMidnight % 1000;
    Unsigned32 timeToSec = that.numberOfMillisecondsSinceMidnight / 1000;
    this->Second = timeToSec % 60;
    Unsigned32 timeToMin = timeToSec / 60;
    this->Minute = timeToMin % 60;
    Unsigned16 hour = timeToMin / 60;
    this->Hour = hour % 24;
}

TimeOfDay1::TimeOfDay1(TimeValue &that)
{
    Unsigned64 timeToMiliSec = that / 32;
    this->milliSecond = timeToMiliSec % 1000;
    Unsigned32 timeToSec = timeToMiliSec / 1000;
    this->Second = timeToSec % 60;
    Unsigned32 timeToMin = timeToSec / 60;
    this->Minute = timeToMin % 60;
    Unsigned16 hour = timeToMin / 60;
    this->Hour = hour % 24;
}

TimeOfDay1::operator TimeValue()
{
    TimeValue tv;
    tv = ((Hour * 3600 + Minute * 60 + Second) * 1000 + milliSecond) * 32;
    return tv;
}

TimeOfDay1 &TimeOfDay1::operator=(TimeValue &that)
{
    Unsigned64 timeToMiliSec = that / 32;
    this->milliSecond = timeToMiliSec % 1000;
    Unsigned32 timeToSec = timeToMiliSec / 1000;
    this->Second = timeToSec % 60;
    Unsigned32 timeToMin = timeToSec / 60;
    this->Minute = timeToMin % 60;
    Unsigned16 hour = timeToMin / 60;
    this->Hour = hour % 24;
    return *this;
}


TimeOfDay1 &TimeOfDay1::operator= (TimeOfDay &that)
{
	this->milliSecond = that.numberOfMillisecondsSinceMidnight % 1000;
	Unsigned32 timeToSec = that.numberOfMillisecondsSinceMidnight / 1000;
	this->Second = timeToSec % 60;
	Unsigned32 timeToMin = timeToSec / 60;
	this->Minute = timeToMin % 60;
	Unsigned16 hour = timeToMin / 60;
	this->Hour = hour % 24;	
	return *this;
}

TimeOfDay1::operator struct TimeOfDay()
{
	struct TimeOfDay td;
	td.numberOfMillisecondsSinceMidnight = (Hour * 3600 + Minute * 60 + Second) * 1000 + milliSecond;
	td.numberOfDaysSince01_01_84 = 0; //TODO
	return td;
}

/**********************************************************************/


Date1 DateTime::makeDate(Unsigned16 year, Unsigned8 month, Unsigned8 day)
{
    Date1 date(year, month, day);
    return date;
}

TimeOfDay1 DateTime::makeTimeOfDay(Unsigned8 Hour, Unsigned8 Minute, Unsigned8 Second, Unsigned16 milliSecond)
{
    TimeOfDay1 timeOfDay(Hour, Minute, Second, milliSecond);
    return timeOfDay;
}

DateTime DateTime::makeDateTime(Unsigned16 year, Unsigned8 month, Unsigned8 day, Unsigned8 hour,Unsigned8 min, Unsigned16 sec, Unsigned16 millisec)
{
	DateTime  dateTime (year, month, day, hour, min, sec, millisec);
	return dateTime;	
}

DateTime::DateTime(unsigned short Year, unsigned char Month, unsigned char Day, unsigned char Hour, unsigned char Minute,
                   unsigned short Second, unsigned short milliSecond)
{
    this->milliSecond = milliSecond;
    this->Second = Second;
    this->Minute = Minute;
    this->Hour = Hour;
    this->Day = Day;
    this->Month = Month - 1;
    this->Year = Year - 1900;
}

DateTime::DateTime(Date &that)
{
    milliSecond = that.milliSecond % 1000;
    Second = that.milliSecond / 1000;
    Minute = that.Minute;
    Hour = that.Hour;
    Day = that.Day;
    Month = that.Month;
    Year = that.Year;
}

DateTime::DateTime(TimeValue &tv)
{
    Unsigned64 timeToSetInMillis = tv / 32;
    this->milliSecond = (timeToSetInMillis % 1000);
    time_t seconds = timeToSetInMillis / 1000 + 63072000L;

    struct tm _tm;
    _tm.tm_year = 71;
    _tm.tm_mon = 0;
    _tm.tm_mday = 0;
    _tm.tm_hour = 0;
    _tm.tm_min = 0;
    _tm.tm_sec = 0;
    time_t time1970 = 0;
    time1970 = FFmktime(&_tm);
    seconds += time1970;

    struct tm *_tm1;
    _tm1 = FFlocaltime(&seconds);
    this->Second = _tm1->tm_sec;
    this->Minute = _tm1->tm_min;
    this->Hour = _tm1->tm_hour;
    this->Day = _tm1->tm_mday;
    this->Month = _tm1->tm_mon;
    this->Year = _tm1->tm_year;
}

DateTime &DateTime::operator=(Date1 &that)
{
    this->milliSecond = 0;
    this->Second = 0;
    this->Minute = 0;
    this->Hour = 0;
    this->Day = that.Day;
    this->Month = that.Month;
    this->Year = that.Year;
    return *this;
}

DateTime DateTime::operator=(DateTime that)
{
    this->milliSecond = that.milliSecond;
    this->Second = that.Second;
    this->Minute = that.Minute;
    this->Hour = that.Hour;
    this->Day = that.Day;
    this->Month = that.Month;
    this->Year = that.Year;

    return *this;
}

DateTime DateTime::operator=(TimeValue tv)
{

    Unsigned64 timeToSetInMillis = tv / 32;
    this->milliSecond = (timeToSetInMillis % 1000);
    time_t seconds = timeToSetInMillis / 1000 + 63072000L;

    struct tm _tm;
    _tm.tm_year = 71;
    _tm.tm_mon = 0;
    _tm.tm_mday = 0;
    _tm.tm_hour = 0;
    _tm.tm_min = 0;
    _tm.tm_sec = 0;
    time_t time1970 = 0;
    time1970 = FFmktime(&_tm);
    seconds += time1970;

    struct tm *_tm1;
    _tm1 = FFlocaltime(&seconds);
    this->Second = _tm1->tm_sec;
    this->Minute = _tm1->tm_min;
    this->Hour = _tm1->tm_hour;
    this->Day = _tm1->tm_mday;
    this->Month = _tm1->tm_mon;
    this->Year = _tm1->tm_year;
    return *this;
}

DateTime::operator TimeValue()
{
    return DateTimeUtil::MakeDateTime(Year + 1900, Month + 1, Day, Hour, Minute, Second, milliSecond);
}


double DateTime::DiffTime(DateTime t1, DateTime t2)
{
	return FFdifftime(t1.getInnerTime(), t2.getInnerTime());
}

time_t DateTime::getInnerTime()
{
	struct tm newTime;
	time_t t;
	newTime.tm_year  = Year;
	newTime.tm_mon   = Month;
	newTime.tm_mday  = Day;
	newTime.tm_hour  = Hour;
	newTime.tm_min   = Minute;
	newTime.tm_sec   = Second;
	newTime.tm_isdst = 0;

	t = FFmktime( &newTime );

	return t;
}

DateTime::operator struct Date()
{
	struct Date dt;

	dt.Year= Year ;
	dt.Month = Month;
	dt.Day = Day;
	dt.Hour = Hour;
	dt.Minute  = Minute;
	dt.milliSecond= 1000*Second + milliSecond;

	return dt;
}	

Unsigned64 GetCurrentTimeInSecs()
{
     TimeValue now = GetTimeStamp();
     return (Unsigned64)(now / 32000);
    return 0;
}
