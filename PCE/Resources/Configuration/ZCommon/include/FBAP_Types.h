/*
 * FBAP_Types.h
 *
 *  Created on: Jun 19, 2019
 *      Author: javad.ghods
 */
#pragma once

#ifndef INCLUDE_FBAP_TYPES_H_
#define INCLUDE_FBAP_TYPES_H_

#include <stdio.h>
#include <string.h>
#include <DataTypes.h>
#include <time.h>

#include <Arguments_Results.h>

#include <RTTime.h>
#include <Timer_Helper.hpp>

/****************************************************************************
 * ============================ FBAP defines=================================
 * ***************************************************************************/
#define __NAME_LENGTH		32

/*
The status attribute enumeration value = 64*Quality + 4*Quality Substatus + Limit
Where:
	Quality - The quality used will be determined by the highest priority condition as reflected by the status sub-status.(0-3)
	Quality Substatus - Highest priority Error or alarm condition for the block (0-15)
	Limit - Limit condition associated with the value (0-3)
See the following attribute definitions for quality, sub-status, and limit descriptions.
*/

/*
Status Quality - The quality used will be determined by the highest priority condition .
*/
#define __SS_s_B	0		// 64 * 0 = Bad - The value is not useful.
#define __SS_s_U	64		// 64 * 1 = Uncertain - The quality of the value is less than normal, but the value may still be useful.
#define __SS_s_GN	128		// 64 * 2 = Good (Non-cascade) - The quality of the value is good. Possible alarm conditions may be indicated by the sub-status. Alarm indication is applies only to the PV and primary output parameters not in the cascade path.
#define __SS_s_GC	192		// 64 * 3 = Good (Cascade) - The value may be used in control.

/*
Status BAD Sub-status:
	0 = Non-specific - There is no specific reason why the value is bad. Used for propagation.
	1 = Configuration Error - Set if the value is not useful because there is some other problem with the block, depending on what a specific manufacturer can detect.
	2 = Not Connected - Set if this input is not referenced in by a link object within the resource.
	3 = Device Failure - Set if the source of the value is affected by a device failure.
	4 = Sensor Failure - Set if the device can determine this condition. The Limits define which direction has been exceeded.
	5 = No Communication, with last usable value - Set if this value had been set by communication, which has now failed.
	6 = No Communication, with no usable value - Set if there has never been any communication with this value since it was last Out of Service.
	7 = Out of Service - The value is not reliable because the block is not being evaluated, and may be under construction by a configurer. Set if the block mode is O/S.
*/
#define __SS_Bns	0		// ( 64 * 0 ) + ( 4 * 0 )
#define __SS_Bce	4		// ( 64 * 0 ) + ( 4 * 1 )
#define __SS_Bnc	8		// ( 64 * 0 ) + ( 4 * 2 )
#define __SS_Bdf	12		// ( 64 * 0 ) + ( 4 * 3 )
#define __SS_Bsf	16		// ( 64 * 0 ) + ( 4 * 4 )
#define __SS_Bncu	20		// ( 64 * 0 ) + ( 4 * 5 )
#define __SS_Bncn	24		// ( 64 * 0 ) + ( 4 * 6 )
#define __SS_Bos	28		// ( 64 * 0 ) + ( 4 * 7 )

/*
Status Uncertain Sub-status:
	0 = Non-specific - There is no specific reason why the value is uncertain. Used for propagation.
	1 = Last Usable Value - Whatever was writing this value has stopped doing so. (This happens when an input is disconnected by a configurer.)
	2 = Substitute - Set when the value is written when the block is not Out of Service.
	3 = Initial Value - Set when the value of an input parameter is written while the block is Out of Service.
	4 = Sensor Conversion not Accurate - Set if the value is at one of the sensor limits. The Limits define which direction has been exceeded. Also set if the device can determine that the sensor has reduced accuracy (e.g. degraded analyzer), in which case no limits are set.
	5 = Engineering Unit Range Violation - Set if the value lies outside of the range of values defined for this parameter. The Limits define which direction has been exceeded.
	6 = Sub-normal - Set if a value derived from multiple values has less than the required number of Good sources.
*/
#define __SS_Uns	64		// ( 64 * 1 ) + ( 4 * 0 )
#define __SS_Ulu	68		// ( 64 * 1 ) + ( 4 * 1 )
#define __SS_Usb	72		// ( 64 * 1 ) + ( 4 * 2 )
#define __SS_Uiv	76		// ( 64 * 1 ) + ( 4 * 3 )
#define __SS_Usa	80		// ( 64 * 1 ) + ( 4 * 4 )
#define __SS_Uuv	84		// ( 64 * 1 ) + ( 4 * 5 )
#define __SS_Usn	88		// ( 64 * 1 ) + ( 4 * 6 )

/*
Status Good (Non-cascade) Sub-status:
	0 = Non-specific - There is no specific reason why the value is good. No error or special condition is associated with this value.
	1 = Active Block Alarm - Set if the value is good and the block has an active Block Alarm.
	2 = Active Advisory Alarm - Set if the value is good and the block has an active Alarm with a priority less than 8.
	3 = Active Critical Alarm - Set if the value is good and the block has an active Alarm with a priority greater than or equal to 8.
	4 = Unacknowledged Block Alarm - Set if the value is good and the block has an unacknowledged Block Alarm.
	5 = Unacknowledged Advisory Alarm - Set if the value is good and the block has an unacknowledged Alarm with a priority less than 8.
	6 = Unacknowledged Critical Alarm - Set if the value is good and the block has an unacknowledged Alarm with a priority greater than or equal to 8.
*/
#define __SS_GNns	128			// ( 64 * 2 ) + ( 4 * 0 )
#define __SS_GNaba	132			// ( 64 * 2 ) + ( 4 * 1 )
#define __SS_GNaaa	136			// ( 64 * 2 ) + ( 4 * 2 )
#define __SS_GNaca	140			// ( 64 * 2 ) + ( 4 * 3 )
#define __SS_GNuba	144			// ( 64 * 2 ) + ( 4 * 4 )
#define __SS_GNuaa	148			// ( 64 * 2 ) + ( 4 * 5 )
#define __SS_GNuca	152			// ( 64 * 2 ) + ( 4 * 6 )

/*
Status Good (Cascade) Sub-status:
	0 = Non-specific - There is no specific reason why the value is good. No error or special condition is associated with this value.
	1 = Initialization Acknowledge(IA) - The value is an initialized value from a source (cascade input, remote-cascade in, and remote-output in parameters).
	2 = Initialization Request(IR) - The value is an initialization value for a source (back calculation input parameter), because the lower loop is broken or the mode is wrong.
	3 = Not Invited (NI) - The value is from a block which does not have a target mode that would use this input. This covers all cases other than Fault State Active, Local Override, and Not Selected. The target mode can be the next permitted mode of higher priority in the case of shedding a supervisory computer.
	4 = Not Selected(NS) - The value is from a Control Selector which has not selected the corresponding input. This tells the upper block to limit in one direction, not to initialize.
	5 = Reserved6 = Local Override(LO) - The value is from a block that has been overriden by a local key switch or is a Complex AO/DO with interlock logic active. The failure of normal control must be propagated to a PID block for alarm and display purposes. This also implies Not Invited.
	7 = Fault State Active(FSA) - The value is from a block that has Fault State active. The failure of normal control must be propagated to a PID block for alarm and display purposes. This also implies Not Invited.
	8 = Initiate Fault State(IFS) - The value is from a block that wants its downstream output block (e.g. AO) to go to Fault State. This is determined by a block option to initiate Fault State if the status of the primary input and/or cascade input goes Bad. See the status options table in Part 2 and 3.
*/
#define __SS_GCns	192			// ( 64 * 3 ) + ( 4 * 0 )
#define __SS_GCia	196			// ( 64 * 3 ) + ( 4 * 1 )
#define __SS_GCir	200			// ( 64 * 3 ) + ( 4 * 2 )
#define __SS_GCni	204			// ( 64 * 3 ) + ( 4 * 3 )
#define __SS_GCnsl	208			// ( 64 * 3 ) + ( 4 * 4 )
#define __SS_GClo	216			// ( 64 * 3 ) + ( 4 * 5 )
#define __SS_GCfsa	220			// ( 64 * 3 ) + ( 4 * 6 )
#define __SS_GCifs	224			// ( 64 * 3 ) + ( 4 * 7 )

/*
Status Limit : The following limit conditions will be always available in the status attribute.
The four cases are mutually exclusive. A constant cannot also be limited in just one direction.
	0 = Not limited - The value is free to move.
	1 = Low limited - The value is from a block that cannot generate or use a lower value because it is limited in that direction, either internally or by the transducer.
	2 = High limited - The value is from a block that cannot generate or use a higher value because it is limited in that direction, either internally or by the transducer.
	3 = Constant (high and low limited) - The value cannot move, no matter what the process does.
*/
#define __SS_l_nl	0
#define __SS_l_ll	1
#define __SS_l_hl	2
#define __SS_l_c	3

#define __SS_s		192		// 1100 0000	Finding 64*Quality
#define __SS_ss		60		// 0011 1100	Finding 4*Sub-Status
#define __SS_l		3		// 0000 0011	Finding Limit
#define __SS_QSS	252		// 1111 1100	Masking Limit

#define __TFB_Gain				1
#define __TFB_Ratio				2
#define __TFB_ManualLoader		3
#define __TFB_PD				4
#define __TFB_PID				5
#define __TFB_ControlSelector	6
#define __TFB_AnalogInput		7
#define __TFB_AnalogOutput		8

#define __BILLION  1000000000L

#define __Positive_Inf			0x7f800000
#define __Negative_Inf			0xff800000
/*********** Object Description Types******************/
#define __ODT_Null					0
#define __ODT_Domain				2 + 16
#define __ODT_ProgramInvocation		3 + 16
#define __ODT_Event					4 + 16
#define __ODT_DataType				5 + 16
#define __ODT_DataTypeStructure		6 + 16
#define __ODT_Simple				7 + 16
#define __ODT_Array					8 + 16
#define __ODT_Record				9 + 16
#define __ODT_VariableList			10 + 16

/*========================================*/
/*****************************************/

typedef long long 			Integer64;

typedef unsigned char byte;
typedef unsigned short int WORD;

/********************** FmsFasConstants*********************/
//#define MAX_LENGTH_OF_DLSDU 256
#define MAX_NUM_OF_H1_INVOKE_ID 10
#define ALL_INVOKE_IDS 1
#define SPECIFIC_INVOKE_ID 2
#define DEFAULT_DLSAP_ADDRESS 0x07
#define FMS_FEATURE_LENGTH 8
#define FMS_ADDITIONAL_DESCRIPTION_LENGTH 16
/*******************FBAP constants**********************/
#define __MAX_TRANSDUCERBLOCKS 	1
#define __MAX_ALERTOBJECTS 		3
#define __MAX_FFBTYPES			0
#define __MAX_NUMOFFFBPARAMETERS 0
#define __MAX_FBINSTANCEPERTYPE 	10
#define __MAX_FFBINSTANCEPERTYPE 	0
#define __MAX_FUNCTIONBLOCKTYPES 	(100 + __MAX_FFBTYPES)
#define __MAX_FUNCTIONBLOCKS 		( __MAX_FUNCTIONBLOCKTYPES * __MAX_FBINSTANCEPERTYPE )
#define __MAX_BLOCKENTRIES 		(( (__MAX_FUNCTIONBLOCKS-__MAX_FFBTYPES) * 30 )+(  __MAX_FFBTYPES*__MAX_NUMOFFFBPARAMETERS*__MAX_FFBINSTANCEPERTYPE))
#define __MAX_DIRECTORYOBJECTS 	( __MAX_FUNCTIONBLOCKS / 15 )
#define __MAX_ACTIONOBJECTS 		1
#define __MAX_LINKOBJECTS 		300			//100		// azar changed to increase maximum number of links
#define MAX_NUM_OF_FFBs 0

/* SMK state types*/
#define SMK_OPERATIONAL 4
#define SMK_NO_ADDRESS 0
#define SMK_NO_TAG 2

/*************************OPA CONSTANSTS*****************/
#define MAX_NUM_OF_HSE_VFD 6
#define MAX_NUM_OF_NON_NMA_VFDs 1+ACTUAL_NUM_OF_NON_NMA_VFDs+MAX_NUM_OF_H1_INTERFACES
#define ACTUAL_NUM_OF_NON_NMA_VFDs 1
#define NUM_OF_INSTALLED_INTERFACES 4
#define MAX_NUM_OF_FB_SCH_DOMIAN 3
#define MAX_NUM_OF_FB_SCH_DOMAIN_OCTETES (60*1024)
#define MAX_NUM_OF_SUBSCHEL_PER_SCHEL 3
#define MAX_NUM_OF_FB_START_PER_SUBSCHEL 4000
#define MAX_NUM_OF_SOFTWARE_DOWNLOAD_DOMAINS (20+MAX_NUM_OF_FFBs)
#define MAX_NUM_OF_MULTI_DOMAIN_DESCPS 1
#define FIRST_INDEX_OF_SOFTWARE_DOWLOAD_HEADERS 1000
#define FIRST_INDEX_OF_SOFTWARE_DOWLOAD_DOMAIN_OBJECTS 2000
#define MAX_NUM_OF_OCTETS_DOWNLOAD_DOMAIN 1024*1024

/*****************NVRAM map*********************/

#define ___NVR_NONVOLATILE_SIZE		(4 * 1024)
#define ___NVR_INTERNALS_SIZE		(0*64)
#define ___NVR_LINKS_SIZE			(0*64)
#define ___NVR_SETTINGS_SIZE		(0*64)
#define ___NVR_STATIC_SIZE			(32*64)
#define ___NVR_DYNAMIC_SIZE			(0*64)


#define __NVR_MARKER 0
#define __NVR_FB_NONVOLATILE_BASE 		0
#define __NVR_FB_INTERNAL_BASE 			__NVR_FB_NONVOLATILE_BASE 	+ ___NVR_NONVOLATILE_SIZE
#define __NVR_FB_LINKS_BASE 			__NVR_FB_INTERNAL_BASE 		+ ___NVR_INTERNALS_SIZE
#define __NVR_FB_IO_SETTING_BASE 		__NVR_FB_LINKS_BASE 		+ ___NVR_LINKS_SIZE
#define __NVR_FB_STATIC_BASE 			__NVR_FB_IO_SETTING_BASE 	+ ___NVR_SETTINGS_SIZE
#define __NVR_FB_DYNAMIC_BASE 			__NVR_FB_STATIC_BASE 		+ ___NVR_STATIC_SIZE

/********************* HSE Object Types*****************/
#define HSE_NULL_OBJECT 0
#define EVENT_OBJECT 18
#define DATA_TYPE_OBJECT 19
#define DATA_TYPE_STRUCT_OBJECT 20
#define SIMPLE_VAR_OBJECT 21
#define ARRAY_OBJECT 22
#define RECORD_OBJECT 23
#define OD_OBJECT 16

enum RspType
{
	POS = 0
  , NEG = 1
};

enum EventTypeEnum
{
	ALARM_DEQUEUE = 0
  , ALARM_CLEAR_DEQUEUE = 1
  , ACK_RECEIVED = 2
  , EVENT_UPDATE = 4
  , CONFIRM_RECEIVED = 5
  , CONFIRM_TIMEOUT = 6
};

enum ReportingState
{
	NOT_SENDING = 0
  , SENDING_WITHOUT_RETRIES = 1
  , SENDING_WITH_RETRIES = 2
};

enum AckOptionEnum
{
	AUTO_ACK_ENABLED = 1
  , AUTO_ACK_DISABLED = 0
};

enum AlertTypesEnum
{
	UNDEFINED = 0
  , ANALOG_ALARM = 1
  , DISCRETE_ALARM = 2
  , UPDATE_EVENT = 3
};

enum ObjectsTypeEnum
{
	OTE_FB = 9
  , OTE_TRANSDUCER = 10
  , OTE_RESOURCE = 11
  , OTE_VIEW = 12
  , OTE_DATA_TYPE = 13
  , OTE_DATA_STRUCTURE = 14
  , OTE_MVCVL = 15
  , OTE_HEADER = 16
  , OTE_BLOCK = 17
  , OTE_LINK = 0
  , OTE_ALERT = 1
  , OTE_MVC = 2
  , OTE_TREND = 4
  , OTE_MVCREVISION = 3
  , OTE_DPI = 5
  , OTE_DOMAIN = 6
  , OTE_DIRECTORY = 7
  , OTE_ACTION = 8
  , OTE_UNKNOWN = -1
};

enum LinkStatusEnum
{
	UNINITIALIZED = 0
  , INITIALIZING = 1
  , INITIALIZED = 2
};

enum ActionTask
{
	_ACTIONTASK_CREATE = 1
  , _ACTIONTASK_DELETE = 2
};

enum TrendingEnum
{
	TREND_NOT_INITIALIZED = 0
  , TREND_INSTANT = 1
  , TREND_AVERAGE = 2
};

enum RunCycleEnum //TB_LocalIO Phases
{//called via RationalRoseRT from FBManager.Run ?
	RCE_Reset 			= 0,	//Reset relating actions
	RCE_ActiveInspection= 1,	//Do all the phases except SnapIn and SnapOut
	RCE_RoleIdentify	= 2,    //Used in power on for identifying role in redundancy
	RCE_BlockTransfer 	= 3,    //Used in synchronization for Redundancy
	RCE_PreFBRun 		= 4,	//Currently: Inspection->cardSnapOut->CardSnapIn (Snapout of PostFBRun has been moved to here for some seen issues)
	RCE_PostFBRun		= 5,	//Currently: Does nothing
	RCE_TimeSync 		= 6,	//Something regarding cards
	RCE_Restore 		= 7,	//Call the RestoreConfiguration
	RCE_UpdateSettings	= 8,	//Do Inspections and BlockTransfer ? maybe regarding CardSetting
	RCE_Refresh			= 9,	//=?
	RCE_EndOfRun 		= 10,	// Do some synchronization actions if system has remaining time
	// This is called via RationalRoseRT from FBManager.Run:
	// before calling this from Rational, LinkManager::Publish transition and MVCManager::EndofFBRun transition are Trigged.


	RCE_KickWatchDog	= 11,	//Aware watchdog about the MPU alivedness
	RCE_IOHeartBeat		= 12
};
/*********************************************
 *  ==============Unions=====================
 *********************************************/
union EventAccessSpecification_u
{
public:
	Unsigned32 index;
	char * eventName;
};


class Object
{
public:
	IndexType Index;
	Unsigned32 DDItemId;
	Unsigned32 DataLength;
	Unsigned8 NumberOfFields;
	Unsigned32 * SubIndexAddresses;
	Unsigned32 * SubIndexLengths;
	Object( void );
	ErrorType Read( int subIndex, OctetString * out );
};

class BlockTypeInformation
{
public:
	Unsigned32 DDItemId;
	char Name[ 40 ];
	Unsigned16 NumberOfParameters;
	Unsigned16 MaxNumberOfType;
	Unsigned16 NumberOfFixed;
	Unsigned16 NumberOfInstantiated;
	IndexType StartingODIndex;
	bool 	  IsIOBlock;
};

class FbapDirectoryStarts
{
public:
	static IndexType S_OD;
	static IndexType ActionObjects;
	static IndexType Blocks;
	static IndexType LinkObjects;
	static IndexType AlertObjects;
};

class QueueType
{
public:
	IndexType BlockIndex;
	Unsigned8 AlertKey;
	Unsigned8 StandardType;
	Unsigned8 MfrType;
	Unsigned8 MessageType;
	Unsigned8 Priority;
	TimeValue TimeStamp;
	bool AutoAckEnabled;
	AlertTypesEnum Selector;
	IndexType RelativeIndex;
	Unsigned16 SubCode;
	Unsigned16 UnitIndex;
	Unsigned8 Value_u8;
	FloatingPoint Value_f;
	Unsigned16 Value_u16;
	QueueType( void );
	QueueType & operator=( const QueueType & rtg_arg );
};

class VoidRspType
{
public:
	ErrorType result;
	RspType selector;
	Unsigned32 invokeId;
	Unsigned32 vcrId;
};

class EventAccessSpecificationType
{
public:
	EventAccessSpecification_u eventAccessSpecification;
	int selector;
	EventAccessSpecificationType( void );
	EventAccessSpecificationType & operator=( const EventAccessSpecificationType & rtg_arg );
};

class EventNotificationType
{
public:
	EventAccessSpecificationType accessSpecification;
	Unsigned32 eventNumber;
	OctetString eventData;
	Unsigned32 invokeId;
	Unsigned32 vcrId;
	Unsigned8 accessSpecificationType;
	EventNotificationType( void );
	EventNotificationType & operator=( const EventNotificationType & rtg_arg );
};

struct AcknowledgeEventNotificationType
{
	IndexType accessSpecification;
	Unsigned32 eventNumber;
	Unsigned32 invokeId;
	Unsigned32 vcrId;
};

class GetOdRspType
{
public:
	ErrorType error;
	GetOdPosResult GetResult;
	RspType result;
};

class InfoByIndex
{
public:
	IndexType Offset;
	ObjectsTypeEnum Type;
};

struct AccessData
{
public:
	/**		\public \var Unsigned16 BlockIdentifier
	 * 	is the element number of type of fucntion block  in InfoTable
	 * 	\see InfoTable
	 */
	Unsigned16 BlockIdentifier;
	/**		\public \var Unsigned16 IndexInType
	 * 	is the element number of fucntion block itself in its type in InfoTable[type].FBs
	 * 	\see InfoTable
	 */
	Unsigned16 IndexInType;
};

class SetVcr
{
public:
	Unsigned32 vcrId;
	ActionTask command;
};

class MVCData
{
public:
	Unsigned32 InvokeId;
	Unsigned64 prevTimeStamp;
	Unsigned64 prevClockCycle;
	Unsigned32 countNetproblems;
	Unsigned32 countTimeproblem;
	Unsigned32 countDDCTimeproblem;
	Unsigned32 countDDTimeproblem;
	int sendError;
	Unsigned64 diffCycle;
	int diff;
	int sockNum;
};

struct VcrListEntry
{
	Unsigned32 vcrId;
	Unsigned32 invokeId;
};

class VcrTable
{
public:
	VcrListEntry vcrList[__MAX_LINKOBJECTS];
	unsigned int number;
	void Initialize(void);
};


class Block;
typedef struct stRunFBStruct
{
	Block*	FbPtr;
	uint32_t waitForStart;
	uint32_t TimeToRun;
	uint16_t FbIndex;
	Timer_Helper*	TimerPtr;
	uint32_t endTime;		/// the time that this FB should be run
} stRunFBStruct;

typedef struct stFbStartEntryType
{
	Unsigned32 fbOdIndex;			/// first object of scheduler
	Unsigned32 vfdRef;
	Unsigned32 startTimeOffset;
	uint32_t endMCTime;
	bool hasOverRun;
	Unsigned16 index;
	stRunFBStruct* pFBScheduleList;
	uint16_t lenFBScheduleList;
	uint8_t MCMode ;
} stFbStartEntryType;

inline void rtc_get (tm * currTime, bool forced)
{

}



#endif /* INCLUDE_FBAP_TYPES_H_ */
