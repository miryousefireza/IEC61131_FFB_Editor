#ifndef DATETIME_H_
#define DATETIME_H_

class DateTimeUtil
{
	public:
		DateTimeUtil(){};
		~DateTimeUtil(){} ;
		static TimeValue MakeDateTime(int year, int month, int day, int hour, int min, int sec, int millisec);
		static TimeValue MakeDate(int year, int month, int day);
		static TimeDifference MakeTime(float hour, float min, float sec, float millisec);
		static TimeDifference MakeTime(unsigned int days, unsigned int hour, unsigned int min, unsigned int sec, unsigned int millisec);
		static TimeDifference MakeTime(TimeValue timeToSet);
};

class Date1
{
	public:
		Unsigned8	Day ;			
		Unsigned8	Month ;			// 0..11
		Unsigned16	Year;			// 0..99
		
		Date1(Unsigned16 year, Unsigned8 month, Unsigned8 day);
		Date1(Date &date);
		Date1();
		operator TimeValue();
		Date1 &operator=(TimeValue &tv);
		Date1 &operator=(Date &date);
		operator struct Date();
};

class TimeOfDay1
{
	public:
		Unsigned16	milliSecond ;	// 0..999;
		Unsigned8	Second;
		Unsigned8	Minute;		// 0..59;
		Unsigned8	Hour;			// 0..23, Positive:Standard Time, Negative:Summer Time
		
		TimeOfDay1();
		TimeOfDay1(Unsigned8 Hour, Unsigned8 Minute, Unsigned8 Second, Unsigned16 milliSecond);
		TimeOfDay1(TimeOfDay& that);
		TimeOfDay1(TimeValue &that);

		operator TimeValue();
		TimeOfDay1 & operator= (TimeValue &that) ;
		// static TimeOfDay1 makeTimeOfDay(Unsigned8 Hour, Unsigned8 Minute, Unsigned8 Second, Unsigned16 milliSecond);
		TimeOfDay1 &operator=(TimeOfDay &that);
		operator struct TimeOfDay();
	
};

class DateTime
{
	public:
		//time_t innerTime; 
		unsigned short	milliSecond ;	// 0..59999;
		unsigned short	Second ;		// 0..59;
		unsigned char	Minute ;		// 0..59;
		unsigned char	Hour ;			// 0..23, Positive:Standard Time, Negative:Summer Time
		unsigned char	Day ;			// Upper three bits: Day of week(1..7), and lower five bits: Day of month(1..31)
		unsigned char	Month ;			// 1..12
		unsigned short	Year;			// 0..99
		time_t getInnerTime();
		
	public:
		static Date1 makeDate(Unsigned16 year, Unsigned8 month, Unsigned8 day);
		static TimeOfDay1 makeTimeOfDay(Unsigned8 Hour, Unsigned8 Minute, Unsigned8 Second, Unsigned16 milliSecond);
		static DateTime makeDateTime(Unsigned16 year, Unsigned8 month, Unsigned8 day, Unsigned8 hour,Unsigned8 min, Unsigned16 sec, Unsigned16 millisec);
		DateTime(){};
		~DateTime(){};
		DateTime(unsigned short Year, unsigned char Month, unsigned char Day, unsigned char	Hour, unsigned char	Minute, 
			unsigned short Second, unsigned short milliSecond);
		DateTime(Date &that);
		DateTime(TimeValue &tv);
		DateTime &operator=(Date1 &that);
		DateTime operator= (DateTime that);
		DateTime operator=(TimeValue tv);
		operator TimeValue();

		// DateTime &operator= (Date &that);
		operator struct Date();
		static double DiffTime(DateTime t1, DateTime t2);

};


#endif /*DATETIME_H_*/
