#ifndef FBAP_DATASTRUCTURES_H
#define FBAP_DATASTRUCTURES_H

#include <cstring>
#include <time.h>

#define DayMiliSeconds 86400000  // 24 * 3600 * 1000

#pragma pack(push, 1)

/**
 * Index:11	Type:Data	Name:Date
 */
struct Date
{
	Unsigned16	milliSecond ;	// 0..59999;
	Unsigned8	Minute ;		// 0..59;
	Unsigned8	Hour ;			// 0..23, Positive:Standard Time, Negative:Summer Time
	Unsigned8	Day ;			// Upper three bits: Day of week(1..7), and lower five bits: Day of month(1..31)
	Unsigned8	Month ;			// 1..12
	Unsigned8	Year;			// 0..99
};
/**
 * Index:12	Type:Data	Name:Time of Day
 */
struct TimeOfDay
{
	Unsigned32	numberOfMillisecondsSinceMidnight;
	Unsigned16	numberOfDaysSince01_01_84;
	/*
	The Data Type Time Of Day consists of a time and an optional date.
	The time is stated in milliseconds since midnight. At midnight the counting starts with the value zero.
	The date is stated in days relatively to the first of January 1984. On the first of January 1984 the date starts with the value zero.
	Coding:
	The time is represented as a 32 bit binary value. The first four (MSB) bits shall have the value zero.
	The (optional) date is encoded as a 16 bit (2 octets) binary value.
	The Time Of Day is a string of 4 or 6 octets.
	(FMS, Page 95)
	*/

	TimeOfDay()
	{
	}
	TimeOfDay(TimeValue &that)
	{
		numberOfMillisecondsSinceMidnight = (Unsigned32)(that/32);
		numberOfDaysSince01_01_84 = (Unsigned16)(that / ( 24.0 * 3600.0 * 32000.0 ));
	}
	TimeOfDay(float that)
	{
		numberOfMillisecondsSinceMidnight = (Unsigned32)(that/32);
		numberOfDaysSince01_01_84 = (Unsigned16)(that/(24.0*3600.0* 32000.0));
	}
	TimeOfDay & operator= (TimeValue &that)
	{
		this->numberOfMillisecondsSinceMidnight = (Unsigned32)that/32;
		this->numberOfDaysSince01_01_84 = (Unsigned16)(that/(24.0*3600.0* 32000.0));
		return *this;
	}
	operator TimeValue()
	{
		TimeValue tv ;
		tv = (TimeValue)(((this->numberOfDaysSince01_01_84 * 24 *3600000)+this->numberOfMillisecondsSinceMidnight)*32);
		return tv;
	}

};
/**
 * Index:13	Type:Data	Name:Time Difference
 */
struct TimeDifference
{
	Unsigned32	numberOfMilliseconds;
	Unsigned16	numberOfDays;

	/*
	The Data Type Time Difference consists of a time in milliseconds and an optional day count. The structure is equivalent to the structure of
	the Time Of Day but it states in this case a Time Difference.
	Coding:
	The time is represented as a 32 bit binary value. The first four (MSB) bits shall have the value zero. The (optional) date is encoded as a 16
	bit (2 octets) binary value. The Time Difference is a string of 4 or 6 octets.
	(FMS, Page 96)
	*/


	TimeDifference()
	{
	}

	TimeDifference(float that)
	{
		numberOfMilliseconds = (Unsigned32)(((Unsigned32)that / 32) % (DayMiliSeconds));
		numberOfDays = (((Unsigned32)that / 32) / (DayMiliSeconds));
	}

	TimeDifference(char* s)
	{
	
	}
	
	TimeDifference(TimeValue val)
	{
		TimeValue timeToSetInMillis = val / 32;
		numberOfMilliseconds = (Unsigned32)(timeToSetInMillis % DayMiliSeconds);
		numberOfDays = (Unsigned16)(timeToSetInMillis / DayMiliSeconds);
	}



	TimeDifference(unsigned int that)
	{
		numberOfMilliseconds = (Unsigned32)(((Unsigned32)that / 32) % (DayMiliSeconds));
		numberOfDays = (((Unsigned32)that / 32) / (DayMiliSeconds));
	}

	operator Unsigned32()
	{
		return toUINT();
	}

	operator TimeValue()
	{
		TimeValue tv = ToULINT();
		return tv;
	}

	TimeValue ToULINT()
	{
		TimeValue tv ;
		Unsigned64  usllnumberOfDays  = numberOfDays ;
		Unsigned64  usllnumberOfMilliseconds = numberOfMilliseconds ;
		Unsigned64 usllDayMiliSeconds = DayMiliSeconds;
		Unsigned64 res = ((usllnumberOfDays  * usllDayMiliSeconds)+usllnumberOfMilliseconds);
		tv = (TimeValue)(res);
		tv *= 32;
		return tv;
	}

	unsigned int toUINT()
	{
		unsigned int res= ((numberOfMilliseconds + (numberOfDays  * DayMiliSeconds)))*32;
		return res;
	}

	TimeDifference & operator= (TimeValue &that)
	{
		TimeValue timeToSetInMillis = that / 32;
		numberOfMilliseconds = (Unsigned32)(timeToSetInMillis % DayMiliSeconds);
		numberOfDays = (Unsigned16)(timeToSetInMillis / DayMiliSeconds);
		return *this;
	}

	/*operator float()
	{
		float tv ;
		tv = (float)(((numberOfDays * DayMiliSeconds)+numberOfMilliseconds));
		tv *= 32;
		return tv;
	}*/

	float ToFloat()
	{
		float tv ;
		tv = (float)(((numberOfDays * DayMiliSeconds)+numberOfMilliseconds));
		tv *= 32;
		return tv;
	}


	TimeDifference multiply(double mul)
	{
		TimeValue tv ;
		tv = (TimeValue)(*this);
		tv = (TimeValue) ((double)tv * mul);
		TimeDifference td;
		td = tv;
		return td;
	}

	TimeDifference divide(double div)
	{
		TimeValue tv ;
		tv = (TimeValue)(*this);
		if(div > 0)
			tv = (TimeValue) ((double)tv / div);
		TimeDifference td;
		td = tv;
		return td;
	}

	TimeDifference add(TimeDifference timeDifferece)
	{
		TimeValue tv;
		TimeValue tv1 ;
		TimeValue tv2;
		tv1 = (TimeValue)(*this);
		tv2 = (TimeValue) timeDifferece;
		tv = tv1 + tv2;
		TimeDifference td;
		td = tv;
		return td;
	}

	TimeDifference sub(TimeDifference timeDifferece)
	{
		TimeValue tv;
		TimeValue tv1 ;
		TimeValue tv2;
		tv1 = (TimeValue)(*this);
		tv2 = (TimeValue) timeDifferece;
		tv = tv1 > tv2 ? tv1 - tv2 : 0;
		TimeDifference td;
		td = tv;
		return td;
	}
	/*bool & operator<=(TimeDifference timeDifferece)
	{
		TimeValue tv;
		long tv1 ;
		long tv2;
		tv1 = (long)(*this);
		tv2 = (long) timeDifferece;
		return tv1 <= tv2 ;
	}
	bool & operator>=(TimeDifference timeDifferece)
	{
		TimeValue tv;
		long tv1 ;
		long tv2;
		tv1 = (long)(*this);
		tv2 = (long) timeDifferece;
		return tv1 >= tv2 ;
	}*/

};
/**
 * Index:64	Type:Structure	Name: Block
 * This data structure consists of the attributes of a block. The associated view objects are contiguous and in order in the OD - View 1 through
 * View 4. Only one View 1 and one View 2 object are allowed, Multiple View 3 and View 4 objects may be required to represent all
 * dynamic and configuration information within the maximum packet size.
 * Number of Elements = 13
 * Length = 62
 *
 */
struct DS64
{
	///Block Tag � is defined to be unique throughout the control system at one plant site. The tag may be changed using the FB_TagQuery service. Any attempt to write to the Tag attribute will be rejected unless the block is in out-of-service mode. When writing to the block object, the Block Tag will be treated as read-write (r,w) if the block is in O/S mode and read-only ( r) in all other modes.
	char			BlockTag[32];			//1
	//DD Member Id � A unique number which identified the function of the block that is developed as part of its Device Description A DD member Id is assigned if an object is defined as part of a structure. A value of zero (0000) will be used for the DD member Id if the object is not part of a structure.
	Unsigned32		DDMemberId;				//2
	//DD Item Id � A unique number which identifies the description of the object that is developed as part of its Device Description.
	Unsigned32		DDItemId;				//3
	//DD Revision � The DD revision number assigned to this block. Any change in the number or definition of parameters used by the block will be designated by a change in the DD revision number.
	Unsigned16		DDRevision;				//4
	//Profile � Number assigned by the Fieldbus Foundation which uniquely identifies the profile on which the block is based.
	Unsigned16		Profile;				//5
	//Profile Revision � The revision number of the profile on which the block definition is based.
	Unsigned16		ProfileRevision;		//6
	//Execution Time � The total time required for the block algorithm to execute. This time in 1/32 of a millisecond is used by a configuration device in developing a schedule for function block execution.
	Unsigned32		ExecutionTime;			//7
	//Period of Execution � Time between initiation of block execution - for periodic execution. This time in 1/32 of a millisecond is used by a configuration device in developing a schedule for function block execution.
	Unsigned32		PeriodOfExecution;		//8
	//Number of Parameters � number of parameters associated with the function block including the block objects.
	Unsigned16		NumberOfParameters;		//9
	//Next Block to Execute � OD Index for the block object of a block which will be invoked to execute following the completion of execution of this block
	Unsigned16		NextFBtoExecute;		//10
	//Starting OD Index of Views � OD Index for VIEW_1. Block views will be listed contiguously in the OD starting with VIEW_1. VIEW_1 and VIEW_2 will consist of one entry each. VIEW_3 and VIEW_4 may have multiple entries to allow the associated data in each to be maintained within 128 byte message (including overhead).
	Unsigned16		StartingIndexOfViews;	//11
	//Number of VIEW_3 Object � Number of consecutive entries in the OD for VIEW_3 support.
	Unsigned8		NumberOfVIEW_3;			//12
	//Number of VIEW_4 Object � Number of consecutive entries in the OD for VIEW_4 support.
	Unsigned8		NumberOfVIEW_4;			//13
};
/**
 * Index:65	Type:Structure	Name: Value&Status - Float
 * This data structure consists of the value and status of floating point parameters that are Inputs or Outputs.
 * Data Type: Value&Status - Floating Point
 * Number of Elements = 2
 * Length = 5
 */
struct DS65
{
	Unsigned8		Status;	//1
	FloatingPoint	Value;	//2
};
/**
 * Index:66	Type:Structure	Name: Value&Status - Discrete
 * This data structure consists of the value and status of discrete value parameters.
 * Number of Elements = 2
 * Length = 2
 */
struct DS66
{
	Unsigned8	Status;	//1
	Unsigned8	Value;	//2
};
/**
 * Index:67	Type:Structure	Name: Value&Status - BitString
 * This data structure consists of the value and status of bit string value parameters.
 * Number of Elements = 2
 * Length = 3
 */
struct DS67
{
	Unsigned8	Status ;	//1
	Unsigned16	Value ;		//2
};
/**
 * Index:68	Type:Structure	Name: Scaling
 * This data structure consists of the static data used to scale floating point values for display purposes.
 * Number of Elements = 4
 * Length = 11
 */
struct DS68
{
	FloatingPoint	EU_at_100;		//1
	FloatingPoint	EU_at_000;		//2
	Unsigned16		UnitsIndex;		//3
	Integer8		DecimalPoint;	//4
};
/**
 * Index:69	Type:Structure	Name: Mode
 * This data structure consists of bit strings for target, actual, permitted, and normal modes.
 * Number of Elements = 4
 * Length = 4
 *
 */
struct DS69
{
	Unsigned8	Target ;	//1
	Unsigned8	Actual ;	//2
	Unsigned8	Permitted ;	//3
	Unsigned8	Normal ;	//4
};
/**
 * Index:70	Type:Structure	Name: Access Permissions
 * This data structure consists of access control flags for access to block parameters.
 * Number of Elements = 2
 * Length = 2
 */
struct DS70
{
	Unsigned8	Grant;	//1
	Unsigned8	Deny;	//2
};
/**
 * Index:71	Type:Structure	Name: Alarm - Float
 * This data structure consists of data that describes floating point alarms.
 * Number of Elements = 5
 * Length = 16
 */
struct DS71
{
	Unsigned8		Unacknowledged;	//1
	Unsigned8		AlarmState;		//2
	TimeValue		TimeStamp;		//3
	Unsigned16		Subcode;		//4
	FloatingPoint	Value;			//5
};
/**
 * Index:72	Type:Structure	Name: Alarm - Discrete
 * This data structure consists of data that describes discrete alarms.
 * Number of Elements = 5
 * Length = 13
 */
struct DS72
{
	Unsigned8	Unacknowledged;	//1
	Unsigned8	AlarmState;		//2
	TimeValue	TimeStamp;		//3
	Unsigned16	Subcode;		//4
	Unsigned8	Value;			//5
};
/**
 * Index:73	Type:Structure	Name: Event - Update
 * This data structure consists of data that describes a static revision alarm.
 * Number of Elements = 5
 * Length = 14
 */
struct DS73
{
	Unsigned8	Unacknowledged;	//1
	Unsigned8	UpdateState;	//2
	TimeValue	TimeStamp;		//3
	Unsigned16	StaticRevision;	//4
	Unsigned16	RelativeIndex;	//5
};
/**
 * Index:74	Type:Structure	Name: Alarm - Summary
 * This data structure consists of data that summarizes 16 alerts.
 * Number of Elements = 4
 * Length = 8
 */
struct DS74
{
	Unsigned16	Current;		//1
	Unsigned16	Unacknowledged;	//2
	Unsigned16	Unreported;		//3
	Unsigned16	Disabled;		//4
};
/**
 * Index:75	Type:Structure	Name: Alert- Analog
 * This data structure consists of data that describes analog notifications.
 * Number of Elements = 11
 * Length = 25
 */
struct DS75
{
    Unsigned16		BlockIndex ;	//1
	Unsigned8		AlertKey ;		//2
	Unsigned8		StandardType ;	//3
	Unsigned8		MfrType ;		//4
	Unsigned8		MessageType ;	//5
	Unsigned8		Priority ;		//6
	TimeValue		TimeStamp ;		//7
	Unsigned16		Subcode ;		//8
	FloatingPoint	Value  ;		//9
	Unsigned16		RelativeIndex ;	//10
	Unsigned16		UnitIndex ;		//11
};
/**
 * Index:76	Type:Structure	Name: Alert - Discrete
 * This data structure consists of data that describes discrete notifications.
 * Number of Elements = 11
 * Length = 22
 */
struct DS76
{
    Unsigned16	BlockIndex ;	//1
	Unsigned8	AlertKey ;		//2
	Unsigned8	StandardType ;	//3
	Unsigned8	MfrType ;		//4
	Unsigned8	MessageType ;	//5
	Unsigned8	Priority ;		//6
	TimeValue	TimeStamp ;		//7
	Unsigned16	Subcode ;		//8
	Unsigned8	Value  ;		//9
	Unsigned16	RelativeIndex ;	//10
	Unsigned16	UnitIndex ;		//11
};
/**
 * Index:77	Type:Structure	Name: Alert - Update
 * This data structure consists of data that describes changes to the static data base.
 * Number of Elements = 9
 * Length = 19
 */
struct DS77
{
    Unsigned16	BlockIndex ;		//1
	Unsigned8	AlertKey ;			//2
	Unsigned8	StandardType ;		//3
	Unsigned8	MfrType ;			//4
	Unsigned8	MessageType ;		//5
	Unsigned8	Priority ;			//6
	TimeValue	TimeStamp ;			//7
	Unsigned16	StaticRevision ;	//8
	Unsigned16	RelativeIndex ;		//9
};
/**
 * Index:78	Type:Structure	Name: Trend - Float
 * This data structure consists of data that describes floating point trend data.
 * Number of Elements = 37
 * Length = 97
 */
struct DS78
{
	Unsigned16		BlockIndex ;				//1
	Unsigned16		ParameterRelativeIndex ;	//2
	Unsigned8		SampleType ;				//3
	Unsigned32		SampleInterval ;			//4
	TimeValue		LastUpdate ;				//5
	Unsigned8		Statuses[ 16 ] ;			//6
	FloatingPoint	Samples[ 16 ] ;				//7
};
/**
 * Index:79	Type:Structure	Name: Trend - Discrete
 * This data structure consists of data that describes discrete trend data.
 * Number of Elements = 37
 * Length = 49
 */
struct DS79
{
	Unsigned16	BlockIndex ;				//1
	Unsigned16	ParameterRelativeIndex ;	//2
	Unsigned8	SampleType ;				//3
	Unsigned32	SampleInterval ;			//4
	TimeValue	LastUpdate ;				//5
	Unsigned8	Statuses[ 16 ] ;			//6
	Unsigned8	Samples[ 16 ] ;				//7
};
/**
 * Index:80	Type:Structure	Name: Trend - BitString
 * This data structure consists of data that describes bit string trend data.
 * Number of Elements = 37
 * Length = 65
 */
struct DS80
{
	Unsigned16	BlockIndex ;				//1
	Unsigned16	ParameterRelativeIndex ;	//2
	Unsigned8	SampleType ;				//3
	Unsigned32	SampleInterval ;			//4
	TimeValue	LastUpdate ;				//5
	Unsigned8	Statuses[ 16 ] ;			//6
	Unsigned16	Samples[ 16 ] ;				//7
};
/**
 * Index:81	Type:Structure	Name: FB Link
 * This data structure consists of function block link data.
 * Number of Elements = 5
 * Length = 8
 */
struct DS81
{
	Unsigned16	LocalIndex ;		//1
	Unsigned16	VCRNumber ;			//2
	Unsigned16	RemoteIndex ;		//3
	Unsigned8	ServiceOperation ;	//4
	Unsigned8	StaleCountLimit ;	//5
};
/**
 * Index:82	Type:Structure	Name: Simulate - Float
 * This data structure consists of a simulate and transducer floating point value and status and a simulate enable/disable discrete.
 * Number of Elements = 5
 * Length = 11
 */
struct DS82
{
	Unsigned8		SimulateStatus;		//1
	FloatingPoint	SimulateValue;		//2
	Unsigned8		TransducerStatus;	//3
	FloatingPoint	TransducerValue;	//4
	Unsigned8		SimulateEnDisable;	//5
};

/**
 * Index:83	Type:Structure	Name: Simulate - Discrete
 * This data structure consists of a simulate and transducer discrete value and status and a simulate enable/disable discrete.
 * Number of Elements = 5
 * Length = 5
 */
struct DS83
{
	Unsigned8	SimulateStatus;		//1
	Unsigned8	SimulateValue;		//2
	Unsigned8	TransducerStatus;	//3
	Unsigned8	TransducerValue;	//4
	Unsigned8	SimulateEnDisable;	//5
};
/**
 * Index:84	Type:Structure	Name: Simulate - BitString
 * This data structure consists of a simulate and transducer BitString value and status and a simulate enable/disable discrete.
 * Number of Elements = 5
 * Length = 7
*/
struct DS84
{
	Unsigned8	SimulateStatus;		//1
	Unsigned16	SimulateValue;		//2
	Unsigned8	TransducerStatus;	//3
	Unsigned16	TransducerValue;	//4
	Unsigned8	SimulateEnDisable;	//5
};
/**
 * Index:85	Type:Structure	Name: Test
 * This data structure consists of function block test read/write data.
 * Number of Elements = 15
 * Length = 112
*/
struct DS85
{
	Generic_bool	Value1 ;		//1
	Integer8		Value2 ;		//2
	Integer16		Value3 ;		//3
	Integer32		Value4 ;		//4
	Unsigned8		Value5 ;		//5
	Unsigned16		Value6 ;		//6
	Unsigned32		Value7 ;		//7
	FloatingPoint	Value8 ;		//8
	char			Value9[32];		//9
	Unsigned8		Value10[32];	//10
	Date			Value11 ;		//11
	TimeOfDay		Value12 ;		//12
	TimeDifference	Value13 ;		//13
	Unsigned16		Value14 ;		//14
	TimeValue		Value15 ;		//15
};
/**
 * Index:86	Type:Structure	Name: Action - Instantiate/Delete
 * This data structure consists of an action identifier and associated information concerning the type, function, and occurrence for their related
 * object or block.
 * Number of Elements = 3
 * Length = 7
 */
struct DS86
{
	Unsigned8	Action ;		//1
	Unsigned32	Function ;		//2
	Unsigned16	Occurrence ;	//3
};
/**
 * Index:87	Type:Structure	Name: track the alarm states FF-912 FD
 * The Field data type of DS-87 is used to track the alarm states in the parameters FD_FAILED_ALM, FD_MAINT_ALM, FD_OFFSPEC_ALM, and FD_CHECK_ALM. However the use of subcode and value are unique to the Field Diagnostics alarms.
 * Number of Elements = 5
 * Length = 15
 */
struct DS87
{
	Unsigned8		Unacknowledged ;		//1
	Unsigned8		AlarmState; 	//2
	TimeValue		TimeStamp ;		//3
	Unsigned32		Subcode ;		//4
	Unsigned8	Value  ;		//5
};
/**
 * Index:89	Type:Structure	Name: Field Diagnostics Simulation FF-912 FD
 * The FD_SIMULATE parameter is provided for simulation of diagnostic conditions.
 * Number of Elements = 3
 * Length =9
 */
struct DS89
{
	Unsigned8	DiagnosticSimulateValue[4] ; 		//3
	Unsigned8	DiagnosticValue[4] ;
	Unsigned8	Enable;

};
/**
 * Index:141	Type:Structure	Name: Value&Status � Boolean
 * This data structure consists of the value and status of boolean value parameters.
 * Data Type: Value&Status - Boolean
 * Number of Elements = 3
 * Length = 4
*/
struct DS141
{
	Unsigned8		Reserved[2] ;	//1
	Unsigned8		Status ;		//2
	Generic_bool	Value ;			//3
};
/**
 * Index:142 Type:Structure	Name: Value&Status � Integer8
 * This data structure consists of the value and status of Integer8 value parameters.
 * Number of Elements = 3
 * Length = 4
*/
struct DS142
{
	Unsigned8	Reserved[2] ;	//1
	Unsigned8	Status ;		//2
	Integer8	Value ;			//3
	DS142 &operator=(int rhs)
	{
		memset(Reserved, rhs, sizeof(Reserved));
		Status = rhs;
		Value = rhs;
		return *this;
	}
};
/**
 * Index:143 Type:Structure	Name: Value&Status � Integer16
 * This data structure consists of the value and status of Integer16 value parameters.
 * Number of Elements = 3
 * Length = 4
*/
struct DS143
{
	Unsigned8	Reserved ;	//1
	Unsigned8	Status ;	//2
	Integer16	Value ;		//3
	DS143 &operator=(int rhs)
	{
		Reserved = rhs;
		Status = rhs;
		Value = rhs;
		return *this;
	}	
};
/**
 * Index:144 Type:Structure	Name: Value&Status � Integer32
 * This data structure consists of the value and status of Integer32 value parameters.
 * Number of Elements = 3
 * Length = 8
*/
struct DS144
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Integer32	Value ;			//3
};
/**
 * Index:145 Type:Structure	Name: Value&Status � Unsigned16
 * This data structure consists of the value and status of unsigned16 value parameters.
 * Number of Elements = 3
 * Length = 4
*/
struct DS145
{
	Unsigned8	Reserved ;	//1
	Unsigned8	Status ;	//2
	Unsigned16	Value ;		//3
	DS145 &operator=(int rhs)
	{
		Reserved = rhs;
		Status = rhs;
		Value = rhs;
		return *this;
	}
};
/**
 * Index:146 Type:Structure	Name: Value&Status � Unsigned32
 * This data structure consists of the value and status of unsigned32 value parameters.
 * Number of Elements = 3
 * Length = 8
*/
struct DS146
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned32	Value ;			//3
	DS146 &operator=(int rhs)
	{
		memset(Reserved, rhs, sizeof(Reserved));
		Status = rhs;
		Value = rhs;
		return *this;
	}
};

/**
 * Index:152 Type:Structure	Name: Value&Status – OctetString(240)
 * This data structure consists of the value and status of octet sting(240) value parameters.
 * Number of Elements = 3
 * Length = 244
 */
/**
 * Index:147	Type:Structure	Name: Value&Status � VisibleString(64)
 * This data structure consists of the value and status of visiblesting(64) value parameters.
 * Number of Elements = 3
 * Length = 68
*/
struct DS147
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	char		Value[64] ;		//3
};
/**
 * Index:148 Type:Structure	Name: Value&Status � VisibleString(128)
 * This data structure consists of the value and status of visiblesting(128) value parameter.
 * Number of Elements = 3
 * Length = 132
*/
struct DS148
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	char		Value[128] ;	//3
};
/**
 * Index:149 Type:Structure	Name: Value&Status � VisibleString(240)
 * This data structure consists of the value and status of visiblesting(240) value parameters.
 * Number of Elements = 3
 * Length = 244
*/
struct DS149
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	char		Value[240] ;	//3
};
/**
 * Index:150 Type:Structure	Name: Value&Status � OctetString(64)
 * This data structure consists of the value and status of octet sting(64) value parameters.
 * Number of Elements = 3
 * Length = 68
 */
struct DS150
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value[64] ;		//3
};
/**
 * Index:151 Type:Structure	Name: Value&Status � OctetString(128)
 * This data structure consists of the value and status of octet sting(128) value parameters.
 * Number of Elements = 3
 * Length = 132
 */
struct DS151
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value[128] ;	//3
};
struct DS152
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value[240] ;	//3
};
/**
 * Index:153 Type:Structure	Name: Value&Status � Date
 * This data structure consists of the value and status of date value parameters.
 * Number of Elements = 2
 * Length = 8
 */
struct DS153
{
	Unsigned8	Status ;	//1
	Date		Value ;		//2
};
/**
 * Index:154 Type:Structure	Name: Value&Status � Time of Day
 * This data structure consists of the value and status of time of day value parameters.
 * Number of Elements = 3
 * Length = 8
 */
struct DS154
{
	Unsigned8	Reserved ;	//1
	Unsigned8	Status ;	//2
	TimeOfDay	Value ;		//3
};
/**
 * Index:155 Type:Structure	Name: Value&Status � Time Difference
 * This data structure consists of the value and status of time difference value parameters.
 * Number of Elements = 3
 * Length = 8
 */
struct DS155
{
	Unsigned8		Reserved ;	//1
	Unsigned8		Status ;	//2
	TimeDifference	Value ;		//3
};
/**
 * Index:156 Type:Structure	Name: Value&Status � Time
 * This data structure consists of the value and status of time value parameters.
 * Number of Elements = 3
 * Length = 12
*/
struct DS156
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	TimeValue	Value ;			//3
};
/**
 * Index:157 Type:Structure	Name: Value&Status � BitString(32)
 * This data structure consists of the value and status of bitstring(32) value parameters.
 * Number of Elements = 3
 * Length = 8
*/
struct DS157
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value[4] ;		//3
};
/**
 * Index:158 Type:Structure	Name: Value&Status � BitString(64)
 * This data structure consists of the value and status of bitstring(64) value parameters.
 * Number of Elements = 3
 * Length = 12
*/
struct DS158
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value[8] ;		//3
};
/**
 * Index:159 Type:Structure	Name: Value&Status � Unsigned8(8)
 * This data structure consists of the value and status of unsigned8(8) value parameters.
 * Number of Elements = 10
 * Length = 12
*/
struct DS159
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value_1 ;		//3
	Unsigned8	Value_2 ;		//4
	Unsigned8	Value_3 ;		//5
	Unsigned8	Value_4 ;		//6
	Unsigned8	Value_5 ;		//7
	Unsigned8	Value_6 ;		//8
	Unsigned8	Value_7 ;		//9
	Unsigned8	Value_8 ;		//10
};
/**
 * Index:160 Type:Structure	Name: Value&Status � Unsigned8(16)
 * This data structure consists of the value and status of unsigned8(16) value parameters.
 * Number of Elements = 18
 * Length = 20
*/
struct DS160
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value_1 ;		//3
	Unsigned8	Value_2 ;		//4
	Unsigned8	Value_3 ;		//5
	Unsigned8	Value_4 ;		//6
	Unsigned8	Value_5 ;		//7
	Unsigned8	Value_6 ;		//8
	Unsigned8	Value_7 ;		//9
	Unsigned8	Value_8 ;		//10
	Unsigned8	Value_9 ;		//11
	Unsigned8	Value_10 ;		//12
	Unsigned8	Value_11 ;		//13
	Unsigned8	Value_12 ;		//14
	Unsigned8	Value_13 ;		//15
	Unsigned8	Value_14 ;		//16
	Unsigned8	Value_15 ;		//17
	Unsigned8	Value_16 ;		//18
};
/**
 * Index:161 Type:Structure	Name: Value&Status � Unsigned8(32)
 * This data structure consists of the value and status of unsigned8(32) value parameters.
 * Number of Elements = 34
 * Length = 36
*/
struct DS161
{
	Unsigned8	Reserved[3] ;	//1
	Unsigned8	Status ;		//2
	Unsigned8	Value_1 ;		//3
	Unsigned8	Value_2 ;		//4
	Unsigned8	Value_3 ;		//5
	Unsigned8	Value_4 ;		//6
	Unsigned8	Value_5 ;		//7
	Unsigned8	Value_6 ;		//8
	Unsigned8	Value_7 ;		//9
	Unsigned8	Value_8 ;		//10
	Unsigned8	Value_9 ;		//11
	Unsigned8	Value_10 ;		//12
	Unsigned8	Value_11 ;		//13
	Unsigned8	Value_12 ;		//14
	Unsigned8	Value_13 ;		//15
	Unsigned8	Value_14 ;		//16
	Unsigned8	Value_15 ;		//17
	Unsigned8	Value_16 ;		//18
	Unsigned8	Value_17 ;		//19
	Unsigned8	Value_18 ;		//20
	Unsigned8	Value_19 ;		//21
	Unsigned8	Value_20 ;		//22
	Unsigned8	Value_21 ;		//23
	Unsigned8	Value_22 ;		//24
	Unsigned8	Value_23 ;		//25
	Unsigned8	Value_24 ;		//26
	Unsigned8	Value_25 ;		//27
	Unsigned8	Value_26 ;		//28
	Unsigned8	Value_27 ;		//29
	Unsigned8	Value_28 ;		//30
	Unsigned8	Value_29 ;		//31
	Unsigned8	Value_30 ;		//32
	Unsigned8	Value_31 ;		//33
	Unsigned8	Value_32 ;		//34
};
/**
 * Index:162 Type:Structure	Name: Value&Status � Float(8)
 * This data structure consists of the value and status of float(8) value parameters.
 * Number of Elements = 10
 * Length = 36
*/
struct DS162
{
	Unsigned8		Reserved[3] ;	//1
	Unsigned8		Status ;		//2
	FloatingPoint	Value_1 ;		//3
	FloatingPoint	Value_2 ;		//4
	FloatingPoint	Value_3 ;		//5
	FloatingPoint	Value_4 ;		//6
	FloatingPoint	Value_5 ;		//7
	FloatingPoint	Value_6 ;		//8
	FloatingPoint	Value_7 ;		//9
	FloatingPoint	Value_8 ;		//10
};
/**
 * Index:163 Type:Structure	Name: Value&Status � Float(16)
 * This data structure consists of the value and status of float(16) value parameters.
 * Number of Elements = 18
 * Length = 68
*/
struct DS163
{
	Unsigned8		Reserved[3] ;	//1
	Unsigned8		Status ;		//2
	FloatingPoint	Value_1 ;		//3
	FloatingPoint	Value_2 ;		//4
	FloatingPoint	Value_3 ;		//5
	FloatingPoint	Value_4 ;		//6
	FloatingPoint	Value_5 ;		//7
	FloatingPoint	Value_6 ;		//8
	FloatingPoint	Value_7 ;		//9
	FloatingPoint	Value_8 ;		//10
	FloatingPoint	Value_9 ;		//11
	FloatingPoint	Value_10 ;		//12
	FloatingPoint	Value_11 ;		//13
	FloatingPoint	Value_12 ;		//14
	FloatingPoint	Value_13 ;		//15
	FloatingPoint	Value_14 ;		//16
	FloatingPoint	Value_15 ;		//17
	FloatingPoint	Value_16 ;		//18
};
/**
 * Index:164 Type:Structure	Name: Value&Status � Float(24)
 * This data structure consists of the value and status of float(24) value parameters.
 * Number of Elements = 34
 * Length = 100
*/
struct DS164
{
	Unsigned8		Reserved[3] ;	//1
	Unsigned8		Status ;		//2
	FloatingPoint	Value_1 ;		//3
	FloatingPoint	Value_2 ;		//4
	FloatingPoint	Value_3 ;		//5
	FloatingPoint	Value_4 ;		//6
	FloatingPoint	Value_5 ;		//7
	FloatingPoint	Value_6 ;		//8
	FloatingPoint	Value_7 ;		//9
	FloatingPoint	Value_8 ;		//10
	FloatingPoint	Value_9 ;		//11
	FloatingPoint	Value_10 ;		//12
	FloatingPoint	Value_11 ;		//13
	FloatingPoint	Value_12 ;		//14
	FloatingPoint	Value_13 ;		//15
	FloatingPoint	Value_14 ;		//16
	FloatingPoint	Value_15 ;		//17
	FloatingPoint	Value_16 ;		//18
	FloatingPoint	Value_17 ;		//19
	FloatingPoint	Value_18 ;		//20
	FloatingPoint	Value_19 ;		//21
	FloatingPoint	Value_20 ;		//22
	FloatingPoint	Value_21 ;		//23
	FloatingPoint	Value_22 ;		//24
	FloatingPoint	Value_23 ;		//25
	FloatingPoint	Value_24 ;		//26
	FloatingPoint	Value_25 ;		//27
	FloatingPoint	Value_26 ;		//28
	FloatingPoint	Value_27 ;		//29
	FloatingPoint	Value_28 ;		//30
	FloatingPoint	Value_29 ;		//31
	FloatingPoint	Value_30 ;		//32
	FloatingPoint	Value_31 ;		//33
	FloatingPoint	Value_32 ;		//34
};
/**
 * Index:165 Type:Structure	Name: HSE Link
 * This data structure consists of function block link data.
 * Number of Elements = 7
 * Length = 16
*/
struct DS165
{
	Unsigned32	LocalIndex ;		//1
	Unsigned16	VCRLinkId ;			//2
	Unsigned16	VCRNumber ;			//3
	Unsigned32	RemoteIndex ;		//4
	Unsigned8	ServiceOperation ;	//5
	Unsigned8	StaleCountLimit ;	//6
	Unsigned16	H1SubscriberIndex ;	//7
};
/**
 * Index:166 Type:Structure	Name: Block (HSE)
 * This data structure consists of the attributes of a block. The associated view objects are contiguous and in order in the OD - View 1 through
 * View 4. Only one View 1 and one View 2 object are allowed, Multiple View 3 and View 4 objects may be required to represent all
 * dynamic and configuration information within the maximum packet size.
 * Number of Elements = 13
 * Length = 66
*/
struct DS166
{
	//Block Tag � is defined to be unique throughout the control system at one plant site. The tag may be changed using the FB_TagQuery service. Any attempt to write to the Tag attribute will be rejected unless the block is in out-of-service mode. When writing to the block object, the Block Tag will be treated as read-write (r,w) if the block is in O/S mode and read-only ( r) in all other modes.
	char			BlockTag[32];			//1
	//DD Member Id � A unique number which identified the function of the block that is developed as part of its Device Description A DD member Id is assigned if an object is defined as part of a structure. A value of zero (0000) will be used for the DD member Id if the object is not part of a structure.
	Unsigned32		DDMemberId;				//2
	//DD Item Id � A unique number which identifies the description of the object that is developed as part of its Device Description.
	Unsigned32		DDItemId;				//3
	//DD Revision � The DD revision number assigned to this block. Any change in the number or definition of parameters used by the block will be designated by a change in the DD revision number.
	Unsigned16		DDRevision;				//4
	//Profile � Number assigned by the Fieldbus Foundation which uniquely identifies the profile on which the block is based.
	Unsigned16		Profile;				//5
	//Profile Revision � The revision number of the profile on which the block definition is based.
	Unsigned16		ProfileRevision;		//6
	//Execution Time � The total time required for the block algorithm to execute. This time in 1/32 of a millisecond is used by a configuration device in developing a schedule for function block execution.
	Unsigned32		ExecutionTime;			//7
	//Period of Execution � Time between initiation of block execution - for periodic execution. This time in 1/32 of a millisecond is used by a configuration device in developing a schedule for function block execution.
	Unsigned32		PeriodOfExecution;		//8
	//Number of Parameters � number of parameters associated with the function block including the block objects.
	Unsigned16		NumberOfParameters;		//9
	//Next Block to Execute � OD Index for the block object of a block which will be invoked to execute following the completion of execution of this block
	Unsigned32		NextFBtoExecute;		//10
	//Starting OD Index of Views � OD Index for VIEW_1. Block views will be listed contiguously in the OD starting with VIEW_1. VIEW_1 and VIEW_2 will consist of one entry each. VIEW_3 and VIEW_4 may have multiple entries to allow the associated data in each to be maintained within 128 byte message (including overhead).
	Unsigned32		StartingIndexOfViews;	//11
	//Number of VIEW_3 Object � Number of consecutive entries in the OD for VIEW_3 support.
	Unsigned8		NumberOfVIEW_3;			//12
	//Number of VIEW_4 Object � Number of consecutive entries in the OD for VIEW_4 support.
	Unsigned8		NumberOfVIEW_4;			//13
};
/**
 * Index:167 Type:Structure	Name: Alert - Analog (HSE)
 * This data structure consists of data that describes analog notifications.
 * Number of Elements = 11
 * Length = 29
*/
struct DS167
{
    Unsigned32		BlockIndex ;	//1
	Unsigned8		AlertKey ;		//2
	Unsigned8		StandardType ;	//3
	Unsigned8		MfrType ;		//4
	Unsigned8		MessageType ;	//5
	Unsigned8		Priority ;		//6
	TimeValue		TimeStamp ;		//7
	Unsigned16		Subcode ;		//8
	FloatingPoint	Value  ;		//9
	Unsigned32		RelativeIndex ;	//10
	Unsigned16		UnitIndex ;		//11
};
/**
 * Index:168 Type:Structure	Name: Alert - Discrete (HSE)
 * This data structure consists of data that describes discrete notifications.
 * Number of Elements = 11
 * Length = 26
*/
struct DS168
{
    Unsigned32	BlockIndex ;	//1
	Unsigned8	AlertKey ;		//2
	Unsigned8	StandardType ;	//3
	Unsigned8	MfrType ;		//4
	Unsigned8	MessageType ;	//5
	Unsigned8	Priority ;		//6
	TimeValue	TimeStamp ;		//7
	Unsigned16	Subcode ;		//8
	Unsigned8	Value  ;		//9
	Unsigned32	RelativeIndex ;	//10
	Unsigned16	UnitIndex ;		//11
};
/**
 * Index:169 Type:Structure	Name: Alert - Update (HSE)
 * This data structure consists of data that describes changes to the static data base.
 * Number of Elements = 9
 * Length = 23
*/
struct DS169
{
    Unsigned32	BlockIndex ;		//1
	Unsigned8	AlertKey ;			//2
	Unsigned8	StandardType ;		//3
	Unsigned8	MfrType ;			//4
	Unsigned8	MessageType ;		//5
	Unsigned8	Priority ;			//6
	TimeValue	TimeStamp ;			//7
	Unsigned16	StaticRevision ;	//8
	Unsigned32	RelativeIndex ;		//9
};
/**
 * Index:170 Type:Structure	Name: Trend - Float (HSE)
 * This data structure consists of data that describes floating point trend data.
 * Number of Elements = 37
 * Length = 99
*/
struct DS170
{
	Unsigned32		BlockIndex ;				//1
	Unsigned16		ParameterRelativeIndex ;	//2
	Unsigned8		SampleType ;				//3
	Unsigned32		SampleInterval ;			//4
	TimeValue		LastUpdate ;				//5
	Unsigned8		Statuses[ 16 ] ;			//6
	FloatingPoint	Samples[ 16 ] ;				//7
};
/**
 * Index:171 Type:Structure	Name: Trend - Discrete (HSE)
 * This data structure consists of data that describes discrete trend data.
 * Number of Elements = 3
 * Length = 51
 */
struct DS171
{
	Unsigned32	BlockIndex ;				//1
	Unsigned16	ParameterRelativeIndex ;	//2
	Unsigned8	SampleType ;				//3
	Unsigned32	SampleInterval ;			//4
	TimeValue	LastUpdate ;				//5
	Unsigned8	Statuses[ 16 ] ;			//6
	Unsigned8	Samples[ 16 ] ;				//7
};
/**
 * Index:172 Type:Structure	Name: Trend - BitString (HSE)
 * This data structure consists of data that describes bit string trend data.
 * Number of Elements = 37
 * Length = 67
*/
struct DS172
{
	Unsigned32	BlockIndex ;				//1
	Unsigned16	ParameterRelativeIndex ;	//2
	Unsigned8	SampleType ;				//3
	Unsigned32	SampleInterval ;			//4
	TimeValue	LastUpdate ;				//5
	Unsigned8	Statuses[ 16 ] ;			//6
	Unsigned16	Samples[ 16 ] ;				//7
};
/**
 * Index = 174
 * Data Type: Group of 16 Floating Point Values & Statuses, Overall Status
 * Number of Elements = 34
 * Length = 84
 */
struct DS174
{
	Unsigned8		Reserved[3] ;	//1	OctetString
	Unsigned8		Overall_Status ;//2
	Unsigned8		Status1 ;		//3
	Unsigned8		Status2 ;		//4
	Unsigned8		Status3 ;		//5
	Unsigned8		Status4 ;		//6
	Unsigned8		Status5 ;		//7
	Unsigned8		Status6 ;		//8
	Unsigned8		Status7 ;		//9
	Unsigned8		Status8 ;		//10
	Unsigned8		Status9 ;		//11
	Unsigned8		Status10 ;		//12
	Unsigned8		Status11 ;		//13
	Unsigned8		Status12 ;		//14
	Unsigned8		Status13 ;		//15
	Unsigned8		Status14 ;		//16
	Unsigned8		Status15 ;		//17
	Unsigned8		Status16 ;		//18
	FloatingPoint	Value1 ;	//19
	FloatingPoint	Value2 ;	//20
	FloatingPoint	Value3 ;	//21
	FloatingPoint	Value4 ;	//22
	FloatingPoint	Value5 ;	//23
	FloatingPoint	Value6 ;	//24
	FloatingPoint	Value7 ;	//25
	FloatingPoint	Value8 ;	//26
	FloatingPoint	Value9 ;	//27
	FloatingPoint	Value10 ;	//28
	FloatingPoint	Value11 ;	//29
	FloatingPoint	Value12 ;	//30
	FloatingPoint	Value13 ;	//31
	FloatingPoint	Value14 ;	//32
	FloatingPoint	Value15 ;	//33
	FloatingPoint	Value16 ;	//34
};
/**
 * Index = 175
 * Data Type: HART Device Information
 * Number of Elements = 13
 * Length = 20
*/
struct DS175
{
	Unsigned16	Address;
	Unsigned8	Medium;
	Unsigned8	Version;
	Unsigned8	NumOfProcessVariables;
	Unsigned8	DDRevision;
	Unsigned8	DeviceRevision;
	Unsigned8	Reserved_u8_1;
	Unsigned16	DeviceType;
	Unsigned16	ManufacturerID;
	Unsigned16	DistributorID;
	Unsigned8	Reserved_u8_2;
	Unsigned8	DeviceProfile;
	Unsigned32	DeviceID;
};
/**
 * Index = 176
 * Data Type: Association Element Expected
 * Number of Elements = 5
 * Length = 39
 */
struct DS176
{
	char			Expd_Tag[32] ;		//1	OctetString(32)
	Unsigned32		Expd_Type ;			//2
	Unsigned8		Expd_Min_Vers ;		//3
	Unsigned8		Nxt_Redund_Posn ;	//4
	Unsigned8		Expd_Disab ;		//5	Boolean
};
/**
 * Index = 177
 * Data Type: Association Element Actual
 * Number of Elements = 6
 * Length = 77
*/
struct DS177
{
	char			Actl_Tag[32] ;		//1
	Unsigned32		Actl_Type ;			//2
	Unsigned32		Actl_Mfgr_Id ;		//3
	Unsigned8		Actl_Vers ;			//4
	Unsigned8		Actl_Dev_Id[32] ;	//5	OctetString(32)
	Unsigned32		Vfd_Idx ;			//6
};
/**
 * Index = 178
 * Association Element Status
 * Number of Elements = 3
 * Length = 3
*/
struct DS178
{
	Unsigned8		Elem_Mismatch ;	//1
	Unsigned8		Elem_Stat ;		//2
	Unsigned8		Redund_Stat ;	//3
	//Unsigned8		Elem_FD_Stat;	//4 BitString
};
/**
 * Index = 179
 * Data Type: IO Threshold
 * Number of Elements = 6
 * Length = 24
*/
struct DS179
{
	FloatingPoint		OVERRNG_BAD ;	//1
	FloatingPoint		OVERRNG_UNC ;	//2
	FloatingPoint		UNDERRNG_UNC ;	//3
	FloatingPoint		UNDERRNG_BAD ;	//4
	FloatingPoint		OVERRNG_LIM ;	//5
	FloatingPoint		UNDERRNG_LIM ;	//6
};
/**
 * Index = 183
 * Data Type: HART Burst control
 * Number of Elements = 21
 * Length = 32
 */
struct DS183
{
	Unsigned8	PublishControl; //Unsigned8 used instead of enumeration!
	Unsigned8	HARTCommandExpansion;
	Unsigned8	DeviceVariableCode0;
	Unsigned8	DeviceVariableCode1;
	Unsigned8	DeviceVariableCode2;
	Unsigned8	DeviceVariableCode3;
	Unsigned8	DeviceVariableCode4;
	Unsigned8	DeviceVariableCode5;
	Unsigned8	DeviceVariableCode6;
	Unsigned8	DeviceVariableCode7;
	Unsigned8	PublishDataMessageRef;
	Unsigned8	MaxPublishCount;
	Unsigned16	HARTCommandNumber;
	Unsigned16  Reserved1;
	FloatingPoint	MinimumUpdatePeriod;
	FloatingPoint	MaximumUpdatePeriod;
	Unsigned8	TriggerMode;					//Unsigned8 used instead of enumeration!
	Unsigned8	DeviceVariableClassification;	//Unsigned8 used instead of enumeration!
	Unsigned8	HARTUnit;						//Unsigned8 used instead of enumeration!
	Unsigned8	Reserved2;
	FloatingPoint	TriggerLevel;
};
/**
 * Index = 184
 * Data Type: AlarmForeignProtInd
 * Number of Elements = 6
 * Length = 268
 */
struct DS184
{
	Unsigned8	Unacknowledged;
	Unsigned8	AlarmState;
	TimeValue	TimeStamp;
	Unsigned8	Reserved_u8;
	Unsigned8	ResponseCode;
	Unsigned8	ResponseMessage[256] ;		//3
};
/**
 * Index = 190
 * Data Type: ModbusLinkSetting
 * Number of Elements = 7
 * Length = 9
 */
struct DS190
{
	Unsigned8 	LineDriverMode;
	Unsigned8 	BaudRate;
	Unsigned8 	ParityMode;
	Unsigned16 	UnicastTimeout;
	Unsigned16 	BroadcastTimeout;
	Unsigned8 	RetryCount;
	Unsigned8 	LoopBack;
};
/**
 * Index = 191
 * Data Type: ModbusLinkDiagnostics
 * Number of Elements = 11
 * Length = 56
 */
struct DS191
{
	Unsigned32 	RequestCount;
	Unsigned32 	ResponseCount;
	Unsigned32 	TotalRetryCount;
	Unsigned32 	TimeoutErrorCount;
	Unsigned32 	CRCErrorCount;
	Unsigned32 	ParityErrorCount;
	Unsigned32 	FrameErrorCount;
	Unsigned32 	ExceptionResponseCount;
	Unsigned64 	CycleResponseTime;
	Unsigned64 	MaxResponseTime;
	Unsigned64 	MinResponseTime;
};
/**
 * Index = 192
 * Data Type: ModbusFCStatus
 * Number of Elements = 4
 * Length = 15
 */
struct DS192
{
	Unsigned64 	ResponseTime;
	Unsigned32 	NoResponseCount;
	Unsigned8 	ExceptionCode;
	Unsigned16 	Status;
};
/**
 * Index = 193
 * Data Type: IEC104LinkSetting
 * Number of Elements = 14
 * Length = 49
 */
struct DS193
{
	Unsigned32	T0;
	Unsigned32	T1;
	Unsigned32	T2;
	Unsigned32	T3;
	Unsigned32	W;
	Unsigned32	K ;
	Unsigned32	SyncTime;
	Unsigned32	GI;
	Unsigned32	LocalAddress;
	Unsigned16	Port ;
	Unsigned32	RemoteAddress;
	Unsigned16	CommonAddress;
	Unsigned8	OriginatorAddress;
	Unsigned32	Index;
};
/**
 * Index = 194
 * Data Type: IEC104LinkDiagnostics
 * Number of Elements = 7
 * Length = 40
 */
struct DS194
{
	Unsigned32 	RequestCount;
	Unsigned32 	ResponseCount;
	Unsigned32 	TotalRetryCount;
	Unsigned32 	TimeoutErrorCount;
	Unsigned64 	CycleResponseTime;
	Unsigned64 	MaxResponseTime;
	Unsigned64 	MinResponseTime;
};


//=============================================================================================
//
//=============================================================================================
/**
 *
 */
struct ObjectType
{
	Unsigned8		MetaType ;
	Unsigned16		TypeIndex ;
};
/**
 *
 */
struct AnalogAlarmIndices
{
	Unsigned16	HIHI_ALM ;
	Unsigned16	HIHI_LIM ;
	Unsigned16	HIHI_PRI ;

	Unsigned16	HI_ALM ;
	Unsigned16	HI_LIM ;
	Unsigned16	HI_PRI ;

	Unsigned16	LO_ALM ;
	Unsigned16	LO_LIM ;
	Unsigned16	LO_PRI ;

	Unsigned16	LOLO_ALM ;
	Unsigned16	LOLO_LIM ;
	Unsigned16	LOLO_PRI ;

	Unsigned16	DVHI_ALM ;
	Unsigned16	DVHI_LIM ;
	Unsigned16	DVHI_PRI ;

	Unsigned16	DVLO_ALM ;
	Unsigned16	DVLO_LIM ;
	Unsigned16	DVLO_PRI ;
};
/**
 *
 */
struct ResourceReport
{
	Unsigned8	ActualMode ;
	Unsigned16	BLOCK_ERR ;
	Unsigned32	SHED_RCAS ;
	Unsigned32	SHED_ROUT ;
	Unsigned8	FAULT_STATE ;
	TimeValue	TIME_OF_LAST_RUN;
	Unsigned8	RedundancyRole;
};
/**
 *
 */
class Block;
struct BlockInfoStruct
{
	bool			IsFixed ;
	Unsigned16		TypeIdentifier ;
	IndexType		BlockIndex ;
	Unsigned32		DDItemId ;
	char 			name[50];
	Unsigned16  	paramCount;
	Unsigned16 		MaxCount;
	Block* 			pBlock;
};

#pragma pack(pop)

#endif
