#ifndef FBAP_ENUMERATIONS_H
#define FBAP_ENUMERATIONS_H

enum TypeIndexEnum
{
	_TI_Boolean			= 1 ,
	_TI_Integer8		= 2 ,
	_TI_Integer16		= 3 ,
	_TI_Integer32		= 4 ,
	_TI_Unsigned8		= 5 ,
	_TI_Unsigned16		= 6 ,
	_TI_Unsigned32		= 7 ,
	_TI_Float			= 8 ,
	_TI_VisibleString	= 9 ,
	_TI_OctetString		= 10 ,
	_TI_Date			= 11 ,
	_TI_TimeOfDay		= 12 ,
	_TI_TimeDifference	= 13 ,
	_TI_BitString		= 14 ,
	_TI_Integer64		= 15 ,
	_TI_Unsigned64		= 16 ,
	_TI_Double			= 17 ,
	_TI_TimeValue		= 21,
	_TI_SFC_Activation	= 22
};
enum TypeSizeEnum
{
	_TZ_Boolean			= 1 ,
	_TZ_Integer8		= 1 ,
	_TZ_Integer16		= 2 ,
	_TZ_Integer32		= 4 ,
	_TZ_Unsigned8		= 1 ,
	_TZ_Unsigned16		= 2 ,
	_TZ_Unsigned32		= 4 ,
	_TZ_Float			= 4 ,
	_TZ_VisibleString	= 32 ,
	_TZ_OctetString 	= 32 ,
	_TZ_Date			= 7 ,
	_TZ_TimeOfDay		= 6 ,
	_TZ_TimeDifference	= 6 ,
	_TZ_BitString		= 2 ,
	_TZ_Integer64		= 8 ,
	_TZ_Unsigned64		= 8 ,
	_TZ_Double			= 8 ,
	_TZ_TimeValue		= 8
};
enum ReasonCodeEnum
{
	_RC_OK							= 0 ,
	_RC_ParameterCheck				= 1 ,
	_RC_ExceedsParameterLimits		= 2 ,
	_RC_WrongModeForRequest			= 3 ,
	_RC_WriteLockSwitch				= 4 ,
	_RC_NeverWriteable				= 5 ,
	_RC_InstantiateUnsuccessful		= 6 ,
	_RC_DeleteUnsuccessful			= 7 ,
	_RC_AlarmAlreadyAcknowledged	= 8 ,
	_RC_NULL						= 9 ,
	_RC_DataEntryWarning			= 16 ,	//Default value set.
	_RC_SetToNearestPossibleValue	= 17 ,	//Set to nearest possible value.
	_RC_ParameterNotImplemented		= 18 ,	//Parameter not implemented.
	_RC_IncorrectFormat				= 19 ,	//Incorrect format.
	_RC_InvalidDate					= 20 ,  //Invalid date.
	_RC_ModeError					= 21 ,  //Parameter change not permitted while associated AI block is in current mode.
	_RC_AppliedProcessOutOfRange	= 22 ,	//Applied process out of range.
	_RC_AutomaticZeroFailure		= 23 ,	//Automatic zero failure.
	_RC_DeviceBusy					= 24 ,	//Device busy.
	_RC_UpdateFailed				= 25 ,	//Update failed.
	_RC_InvalidConfigForRequest		= 26 ,	//Invalid configuration for request.
	_RC_ExcessCorrection			= 27 ,	//Excess correction.
	_RC_CalibrationFailed			= 28 ,	//Calibration failed.
	_RC_CalibrationInProgress		= 29	//Calibration in progress.
};
enum ObjectUsageEnum
{
	_OU_Unknown		= 0
  ,	_OU_Input		= 1
  , _OU_Output		= 2
  , _OU_Contained	= 3
};
enum ObjectStorageEnum
{
	_OS_Static		= 1
  , _OS_NonVolatile = 2
  , _OS_Dynamic		= 3
  , _OS_Mix			= 4
  , _OS_Internal	= 5
};
enum MetaTypeEnum
{
	_MT_Undefined	= 0
  , _MT_Simple		= 1
  , _MT_Record		= 2
  , _MT_Array		= 3
};
enum ModeBitStringEnum
{
	_MB_ROut	= 1 ,		// Remote Output
	_MB_RCas	= 2 ,		// Remote Cascade
	_MB_Cas		= 4 ,		// Cascade
	_MB_Auto	= 8 ,		// Automatic
	_MB_Man		= 16 ,		// Manual
	_MB_LO		= 32 ,		// Local Override
	_MB_IMan	= 64 ,		// Initialization Manual
	_MB_OS		= 128		// Out of Service
};
enum ModePriorityEnum
{
	_MP_ROut	= 0 ,		// Remote Output
	_MP_RCas	= 1 ,		// Remote Cascade
	_MP_Cas		= 2 ,		// Cascade
	_MP_Auto	= 3 ,		// Automatic
	_MP_Man		= 4 ,		// Manual
	_MP_LO		= 5 ,		// Local Override
	_MP_IMan	= 6 ,		// Initialization Manual
	_MP_OS		= 7			// Out of Service
};

enum ParameterUnitEnum
{
	_PU_PV		= 1 ,
	_PU_OUT		= 2 ,
	_PU_FF		= 3 ,
	_PU_TRK		= 4 ,
	_PU_XD		= 5 ,
	_PU_Sec		= 6 ,	//Seconds
	_PU_Percent = 7 ,	//%
	_PU_OnOff	= 8 ,	//Discrete state
	_PU_E		= 9 ,	//Enumeration
	_PU_None	= 10,	//No specified units
	_PU_NA		= 11	//For BitStrings
};
enum FBResultEnum
{
	_FBR_OK			= 1 ,
	_FBR_LowMemory	= 2
};
enum AlarmStateEnum
{
	_ALMST_Undefined			= 0 ,
	_ALMST_ClearReported		= 1 ,
	_ALMST_ClearNotReported		= 2 ,
	_ALMST_ActiveReported		= 3 ,
	_ALMST_ActiveNotReported	= 4
};
enum AlarmTypesEnum
{
	//Standard block alarm.
	_ALMT_StandardBlockAlarm	= 1 ,
	//Standard block alarm plus standard HI_HI, HI, LO, and LO_LO alarms applied to OUT.
	_ALMT_StandardOnOUT			= 2 ,
	//Standard block alarm plus standard HI_HI, HI, LO, and LO_LO alarms applied to PV.
	_ALMT_StandardOnPV			= 4 ,
	//Standard block alarm plus standard HI_HI, HI, DV_HI, DV_LO, LO, and LO_LO alarms applied to PV.
	_ALMT_DeviationOnPV			= 8 ,
	//plus standard discrete alarm applied to ... .
	_ALMT_DiscreteAlarm 		= 16
};
/*
Alarm Summary
Bits of the bitstring are associated with the following alarms:
	0 = Discrete alarm (LSB) *
	1 = High high alarm
	2 = High alarm
	3 = Low low alarm
	4 = Low alarm
	5 = Deviation high alarm
	6 = Deviation low alarm
	7 = Block Alarm
	8-15 defined by block profile.
*/
enum AlarmSummaryEnum
{
	_ALMSU_Discrete			= 1 ,
	_ALMSU_HighHigh			= 2 ,
	_ALMSU_High				= 4 ,
	_ALMSU_LowLow			= 8 ,
	_ALMSU_Low				= 16 ,
	_ALMSU_DeviationHigh	= 32 ,
	_ALMSU_DeviationLow		= 64 ,
	_ALMSU_BlockAlarm		= 128
};
enum UpdateStateEnum
{
	_UPDST_Undefined			= 0 ,
	_UPDST_UpdateReported		= 1 ,
	_UPDST_UpdateNotReported	= 2
};

enum UnacknowledgedEnum
{
	_UNACK_Undefined		= 0 ,
	_UNACK_Acknowledged		= 1 ,
	_UNACK_Unacknowledged	= 2
};
 /*
Standard type will have the following enumerated values.
0 = Undefined
1 = LO - Low limit
2 = HI - High limit
3 = LO LO - Critical low limit
4 = HI HI - Critical high limit
5 = DV LO - Deviation low
6 = DV HI - Deviation high
7 = DISC - Discrete
8 = BLOCK - Block Alarm
9 = UPDATE - Static data update
10 = WRITE - Write protect changed.
11 = UPDATE - Link associated with function block
12 = UPDATE - Trend associated with block
13 = IGNORE  One or more bits in the IGNORE bit string has changed state
14 = RESET  Integrator has been reset and report option enabled
15-64 = Reserved by FF for future use
*/
enum AlertStandardTypeEnum
{
	_ALTST_Undefined			= 0 ,
	_ALTST_LO					= 1 ,
	_ALTST_HI					= 2 ,
	_ALTST_LOLO					= 3 ,
	_ALTST_HIHI					= 4 ,
	_ALTST_DVLO					= 5 ,
	_ALTST_DVHI					= 6 ,
	_ALTST_Discrete				= 7 ,
	_ALTST_BlockAlarm			= 8 ,
	_ALTST_StaticUpdate 		= 9 ,
	_ALTST_WriteProtect 		= 10 ,
	_ALTST_LinkUpdate			= 11 ,
	_ALTST_TrendUpdate			= 12 ,
	_ALTST_IGNORE				= 13 ,
	_ALTST_RESET				= 14 ,
	_ALTST_RedundancySwitch 	= 70,
	_ALTST_IOCardPluggedIn 		= 71,
	_ALTST_IOCardPluggedOut 	= 72,
	_ALTST_IOCardErrorWarning	= 73,
	//_ALTST_IOCardWarning 		= 74,
	_ALTST_IOCardChannelDiag 	= 75,
	_ALTST_OverRunOccured 		= 76,
    _ALTST_RedundantPairPluggedIn 	= 77,
	_ALTST_RedundantPairPluggedOut 	= 78,
	_ALTST_SynchronizationStarted 	= 79,
	_ALTST_SynchronizationFinished 	= 80,
	_ALTST_SynchronizationFailed 	= 81,
	_ALTST_IOCardPluggedInMismatch	= 82

};
enum AlertMessageTypeEnum
{
	_ALTMT_Undefined	= 0 ,
	_ALTMT_EventNotify	= 1 ,
	_ALTMT_AlarmClear	= 2 ,
	_ALTMT_AlarmOccur	= 3 ,
	_ALTMT_BitClear		= 4 ,
	_ALTMT_BitOccur		= 5
};
/*
The alert priority enumeration value is:
	0 = the associated alert may clear when the priority is changed to 0, but it will never occur.
	1 = the associated alert is not sent as a notification. If the priority is above 1, then the alert must be reported.
	2 = reserved for alerts that do not require the attention of a plant operator, e.g. diagnostic and system alerts.
		Block alarm, error alarm, and update event have a fixed priority of 2.
	3-7 = increasing higher priorities - advisory alarms.
	8-15 = increasing higher priority - critical alarms.
*/
enum AlertPriorityEnum
{
	_ALTP_NeverOccur	= 0 ,	//The associated alert may clear when the priority is changed to 0, but it will never occur.
	_ALTP_NoReport		= 1 ,	//The associated alert is not sent as a notification. If the priority is above 1, then the alert must be reported.
	_ALTP_NoAttention	= 2 ,	//Reserved for alerts that do not require the attention of a plant operator, e.g. diagnostic and system alerts. Block alarm, error alarm, and update event have a fixed priority of 2.
	_ALTP_AdvisoryL1	= 3 ,
	_ALTP_AdvisoryL2	= 4 ,
	_ALTP_AdvisoryL3	= 5 ,
	_ALTP_AdvisoryL4	= 6 ,
	_ALTP_AdvisoryL5	= 7 ,
	_ALTP_CriticalL1	= 8 ,
	_ALTP_CriticalL2	= 9 ,
	_ALTP_CriticalL3	= 10 ,
	_ALTP_CriticalL4	= 11 ,
	_ALTP_CriticalL5	= 12 ,
	_ALTP_CriticalL6	= 13 ,
	_ALTP_CriticalL7	= 14 ,
	_ALTP_CriticalL8	= 15
};
//Block error conditions will be reflected (0= inactive, 1 = active) in the bitstring as follows:
enum BlockErrorEnum
{
	//Bit-0 = Other (LSB) *
	_BLKER_Other = 1 ,
	//Bit-1 = Block Configuration Error
	_BLKER_BlockConfigError = 2 ,
	//Bit-2 = Link Configuration Error
	_BLKER_LinkConfigError = 4 ,
	//Bit-3 = Simulate Active**
	_BLKER_SimulateActive = 8 ,
	//Bit-4 = Local Override
	_BLKER_LocalOverride = 16 ,
	//Bit-5 = Device Fault State Set
	_BLKER_DeviceFaultStateSet = 32 ,
	//Bit-6 = Device Needs Maintenance Soon
	_BLKER_DeviceNeedsMaintenanceSoon = 64 ,
	//Bit-7 = Sensor Failure detected by this block/process variable has a status of BAD, Sensor Failure
	_BLKER_SensorFailure = 128 ,
	//Bit-8 = Output Failure detected by this block/backcalculation input has a status of BAD, Device Failure
	_BLKER_OutputFailure = 256 ,
	//Bit-9 = Memory Failure
	_BLKER_MemoryFailure = 512 ,
	//Bit-10 = Lost Static Data
	_BLKER_LostStaticData = 1024 ,
	//Bit-11 = Lost NV Data
	_BLKER_LostNVData = 2048 ,
	//Bit-12 = Readback Check Failed
	_BLKER_ReadbackCheckFailed = 4096 ,
	//Bit-13 = Device Needs Maintenance Now
	_BLKER_DeviceNeedsMaintenanceNow = 8192 ,
	//Bit-14 = Power-up
	_BLKER_PowerUp = 16384 ,
	//Bit-15 = Out-of-Service (MSB) *
	_BLKER_OutOfService = 32768
};
enum SubCodeEnum
{
	_SC_OTHER							= 0,
	_SC_BLOCK_CONFIGURATION_ERROR		= 1 ,
	_SC_LINK_CONFIGURATION_ERROR		= 2 ,
	_SC_SIMULATE_ACTIVE					= 3 ,
	_SC_LOCAL_OVERRIDE					= 4 ,
	_SC_DEVICE_FAIL_SAFE_SET			= 5 ,
	_SC_DEVICE_NEEDS_MAINTENANCE_SOON	= 6 ,
	_SC_INPUT_FAILURE					= 7 ,
	_SC_OUTPUT_FAILURE					= 8 ,
	_SC_MEMORY_FAILURE					= 9 ,
	_SC_LOST_STATIC_DATA				= 10 ,
	_SC_LOST_NV_DATA					= 11 ,
	_SC_READBACK_CHECK_FAILED			= 12 ,
	_SC_DEVICE_NEEDS_MAINTENANCE_NOW	= 13 ,
	_SC_POWER_UP						= 14 ,
	_SC_OUT_OF_SERVICE					= 15 ,
	_SC_UnspecifiedError				= 16 ,	//An error has occurred that was not identified.
	_SC_GeneralError					= 17 ,	//An error has occurred that could not be classified as one of the errors below.
	_SC_CalibrationError				= 18 ,	//An error occurred during calibration of the device or a calibration error has been detected during operation of the device.
	_SC_ConfigurationError				= 19 ,	//An error occurred during configuration of the device or a configuration error has been detected during operation of the device.
	_SC_ElectronicsFailure				= 20 ,	//An electronic component has failed.
	_SC_MechanicalFailure				= 21 ,	//A mechanical component has failed.
	_SC_IOFailure						= 22 ,	//An I/O failure has occurred
	_SC_DataIntegrityError				= 23 ,	//Indicates that data stored within the system may no longer be valid due to NVM checksum failure, Data verify after write failure, etc.
	_SC_SoftwareError					= 24 ,	//The software has detected an error. This could be caused by an improper interrupt service routine, an arithmetic overflow, a watchdog timer, etc.
	_SC_AlgorithmError					= 25	//The algorithm used in the transducer block produced an error. This could be due to an overflow, data reasonableness failure, etc.
};
enum FunctionBlockTypeEnum
{
	_FBT_Undefined		= 0 ,
	_FBT_ForwardPath	= 1	,	// can be used in forward path
	_FBT_Control		= 2	,	// control
	_FBT_Arithmetic		= 4	,	// arithmetic (calculation)
	_FBT_Input			= 8	,	// input
	_FBT_Output			= 16, 	// output
	_FBT_ActOnIR		= 32,	// acting in IR
	_FBT_ControlFW		= _FBT_Control | _FBT_ForwardPath
};

/*
The RESTART parameter allows degrees of initialization of the resource.
They are Run (1), Restart resource (2), Restart with defaults (3),  Restart processor (4),
and Restart with factory defaults (5, 6, 7, 8, 9, 10).
*/
enum ResourceRestartParameterEnum
{
	_RRP_Run					= 1,
	_RRP_Restart				= 2,
	_RRP_RestartWithDefaults	= 3,
	_RRP_RestartProcessor		= 4,
	_RRP_RestoreNewConfig		= 5,
	_RRP_ResetFbLinks			= 6,
	_RRP_RestoreInternals		= 7,
	_RRP_RestoringNewConfig		= 8,
	_RRP_RestoredNewConfig		= 9
	// 5-10 is used for restart with factory defaults
};
enum ResourceStateEnum
{
	_RSS_Undefined = 0 ,
	_RSS_StartRestart = 1 ,
	_RSS_Initialization = 2 ,
	_RSS_OnlineLinking = 3 ,
	_RSS_Online = 4 ,
	_RSS_Standby = 5 ,
	_RSS_Failure = 6
};
/*
FEATURES and FEATURE_SEL, Things that this resource supports :
	Bit-0 Unicode strings (LSB)
	Bit-1 Reports supported
	Bit-2 Fault State supported
	Bit-3 Soft Write lock supported
	Bit-4 Hard Write lock supported
	Bit-5 Output readback supported
	Bit-6 Direct write to output hardware
	Bit-7 Change of BYPASS in an automatic mode
	Bit-8 MVC Report Distribution supported***
	Bit-9 MVC Publishing/Subscribing supported
	Bit-10 Multi-bit Alarm (Bit-Alarm) Support
	Bit-11 Restart/Relink required after using FB_Action
	Bit-12 Deferral of Inter-Parameter Write Checks
*/
enum ResourceFeaturesEnum
{
	_RSF_Undefined = 0 ,
	_RSF_UnicodeStrings = 1 ,
	_RSF_Reports = 2 ,
	_RSF_FaultState = 4 ,
	_RSF_SoftWriteLock = 8 ,
	_RSF_HardWriteLock = 16 ,
	_RSF_OutputReadback = 32 ,
	_RSF_DirectWriteOutputHW = 64 ,
	_RSF_ChangeBYPASSinAuto = 128 ,
	_RSF_MVCReportDist = 256 ,
	_RSF_MVCPubSub = 512 ,
	_RSF_MultiBitAlarm = 1024,
	_RSF_RestartRelinkUsingFB_Action = 2048,
	_RSF_DeferralOfInterParameterWriteChecks = 4096
};
/*
CYCLE_TYPE and CYCLE_SEL, Types of cycle supported
	Bit-0 Scheduled (LSB)
	Bit-1 Completion of block execution
	Bit-2 Manufacturer specific
*/
enum ResourceCycleTypeEnum
{
	_RSC_Scheduled = 1 ,
	_RSC_CompletionOfBlockExecution = 2 ,
	_RSC_ManufacturerSpecific = 4
};

enum SchedOptionsEnum
{
	//0 = Undefined - Invalid
	_SHOPT_Undefined = 0 ,
	//1 = Normal shed, normal return - Actual mode changes to the next lowest priority non-remote mode permitted but returns to the target remote mode when the remote computer completes the initialization handshake.
	_SHOPT_NormShedNormRet = 1 ,
	//2 = Normal shed, no return - Target mode changes to the next lowest priority non-remote mode permitted. The target remote mode is lost, so there is no return to it.
	_SHOPT_NormShedNoRet = 2 ,
	//3 = Shed to Auto, normal return
	_SHOPT_ShedAutoNormRet = 3 ,
	//4 = Shed to Auto, no return - Target mode changes to Auto on detection of a shed condition.
	_SHOPT_ShedAutoNoRet = 4 ,
	//5 = Shed to Manual, normal return
	_SHOPT_ShedManNormRet = 5 ,
	//6 = Shed to Manual, no return - Target mode changes to Man on detection of a shed condition. When the target mode is set to Manual, the Retained bits will be set to zero (0).
	_SHOPT_ShedManNoRet = 6 ,
	//7 = Shed to Retained target, normal return
	_SHOPT_ShedRetainNormRet = 7 ,
	//8 = Shed to Retained target, no return (change target to retained target)
	_SHOPT_ShedRetainNoRet = 8
};
/*
CONTROL_OPTS : Control block options
*/
enum ControlOptionsEnum
{
	//Bit-0(LSB) Bypass Enable : PD, PID
	_CLOPT_BypassEnable		= 1 ,		//2^0
	//Bit-1 SP-PV Track in Man : PD, PID, R
	_CLOPT_SPPV_TrackMan	= 2 ,		//2^1
	//Bit-2 SP-PV Track in ROut : PD, PID
	_CLOPT_SPPV_TrackRout	= 4 ,		//2^2
	//Bit-3 SP-PV Track in LO or IMan : PD, PID, R
	_CLOPT_SPPV_TrackIManLO	= 8 ,		//2^3
	//Bit-4 SP Track retained target : PD, PID, R
	_CLOPT_SP_TrackTarget	= 16 ,		//2^4
	//Bit-5 Direct Acting : PD, PID
	_CLOPT_DirectActing		= 32 ,		//2^5
	//Bit-6 Track if Bad TRK_IN_D : ML, BG, PD, PID, R
	_CLOPT_TrackifBadTRK_IN_D	= 64 ,		//2^6
	//Bit-7 Track Enable : ML, BG, PD, PID, R
	_CLOPT_TrackEnable		= 128 ,		//2^7
	//Bit-8 Track in Manual : ML, BG, PD, PID, R
	_CLOPT_TrackMan			= 256 ,		//2^8
	//Bit-9 Use PV for BKCAL_OUT : PD, PID, R
	_CLOPT_PV_BKCAL_OUT		= 512 ,		//2^9
	//Bit-10 Act on IR : BG, PD, R
	_CLOPT_ActOnIR			= 1024 ,	//2^10
	//Bit-11 Use BKCAL_OUT with IN_1 : BG, R
	_CLOPT_BCKAL_OUTwithIN1	= 2048 ,	//2^11
	//Bit-12 Obey SP limits if Cas or RCas : BG, PD, PID, R
	_CLOPT_ObeySPifCasRCas	= 4096 ,	//2^12
	//Bit-13 No OUT limits in Manual : ML, BG, CS, PD, PID, R
	_CLOPT_NoOUTlimitsMan	= 8192		//2^13
};
/*
STATUS_OPTS : Status options for all blocks
*/
enum StatusOptionsEnum
{
	//Bit-0(LSB) IFS if BAD IN
	_STOPT_IFSifBadIN			= 1 ,
	//Bit-1 IFS if BAD CAS_IN
	_STOPT_IFSifBadCAS_IN		= 2 ,
	//Bit-2 Use Uncertain as Good
	_STOPT_UncertainAsGood		= 4 ,
	//Bit-3 Propagate Fault Forward
	_STOPT_PropFaultFWD			= 8 ,
	//Bit-4 Propagate Fault Backward
	_STOPT_PropFaultBWD			= 16 ,
	//Bit-5 Target to Manual if BAD IN
	_STOPT_TgtToManualIfBadIN	= 32 ,
	//Bit-6 Uncertain if Limited
	_STOPT_UncertainIfLimited	= 64 ,
	//Bit-7 BAD if Limited
	_STOPT_BadIfLimited			= 128 ,
	//Bit-8 Uncertain if Man mode
	_STOPT_UncertainIfMan		= 256 ,
	//Bit-9 Target to next permitted mode if BAD CAS_IN
	_STOPT_NextTgtIfBadCAS_IN	= 512,
	//Bit-10 Ignore Back Calculation
	_STOPT_IgnoreBackCal	= 1024
};
/*
IO_OPTS : Input and Output block options
*/
enum IOOptionsEnum
{
	//Bit-0 Invert (LSB)
	_IOOPT_Invert							= 1 ,
	//Bit-1 SP-PV Track in Man
	_IOOPT_SPPV_TrackMan					= 2 ,
	//Bit-2 Reserved
	//Bit-3 SP-PV Track in LO
	_IOOPT_SPPV_TrackLO						= 8 ,
	//Bit-4 SP Track retained target
	_IOOPT_SP_TrackTarget					= 16 ,
	//Bit-5 Increase to close
	_IOOPT_IncreaseToClose					= 32 ,
	//Bit-6 Fault State to value
	_IOOPT_FaultStateToValue				= 64 ,
	//Bit-7 Use Fault State value on restart
	_IOOPT_UseFaultStateValueOnRestart		= 128 ,
	//Bit-8 Target to Man if Fault State activated
	_IOOPT_TargetToManIfFaultStateActivated = 256 ,
	//Bit-9 Use PV for BKCAL_OUT
	_IOOPT_UsePVforBKCAL_OUT				= 512 ,
	//Bit-10 Low cutoff
	_IOOPT_LowCutoff						= 1024
	//Bit-11 Reserved
	//Bit-12 Reserved
	//Bit-13 Reserved
	//Bit-14 Reserved
	//Bit-15 Reserved
};
/*
MO_OPTS : Input and Output block options
*/
enum MOOptionsEnum
{
	//Bit-0 FaultState to Value 1 (LSB)
	_MOOPT_FaultStateToValue1				= 1 ,
	//Bit-1 FaultState to Value 2
	_MOOPT_FaultStateToValue2				= 2 ,
	//Bit-2 FaultState to Value 3
	_MOOPT_FaultStateToValue3				= 4 ,
	//Bit-3 FaultState to Value 4
	_MOOPT_FaultStateToValue4				= 8 ,
	//Bit-4 FaultState to Value 5
	_MOOPT_FaultStateToValue5				= 16 ,
	//Bit-5 FaultState to Value 6
	_MOOPT_FaultStateToValue6				= 32 ,
	//Bit-6 FaultState to Value 7
	_MOOPT_FaultStateToValue7				= 64 ,
	//Bit-7 FaultState to Value 8
	_MOOPT_FaultStateToValue8				= 128 ,
	//Bit-8 Use FaultState Value on Restart 1
	_MOOPT_UseFaultStateValueOnRestart1		= 256 ,
	//Bit-9 Use FaultState Value on Restart 2
	_MOOPT_UseFaultStateValueOnRestart2		= 512 ,
	//Bit-10 Use FaultState Value on Restart 3
	_MOOPT_UseFaultStateValueOnRestart3		= 1024 ,
	//Bit-11 Use FaultState Value on Restart 4
	_MOOPT_UseFaultStateValueOnRestart4		= 2048 ,
	//Bit-12 Use FaultState Value on Restart 5
	_MOOPT_UseFaultStateValueOnRestart5		= 4096 ,
	//Bit-13 Use FaultState Value on Restart 6
	_MOOPT_UseFaultStateValueOnRestart6		= 8192 ,
	//Bit-14 Use FaultState Value on Restart 7
	_MOOPT_UseFaultStateValueOnRestart7		= 16384 ,
	//Bit-15 Use FaultState Value on Restart 8
	_MOOPT_UseFaultStateValueOnRestart8		= 32768 ,
};

enum LTYPE_Enum
{
	_LTYPE_Direct		= 1,
	_LTYPE_Indirect		= 2,
	_LTYPE_IndSqrRoot	= 3
};

enum BlockFlags {
	_Blkf_BadInput		= 1 ,
	_Blkf_InvalidEnum	= 2 ,
	_Blkf_FaultCondition = 4 ,
	_Blkf_NoFinalElement = 8
};

enum LinkTypeEnum
{
	_LT_Local = 1,
	_LT_Publisher = 2,
	_LT_Subscriber = 3,
	_LT_Client = 4,
	_LT_Server = 5,
	_LT_AlertNotify = 6,
	_LT_TrendReport = 7,
	_LT_MvcPub = 8,
	_LT_MvcSub = 9,
	_LT_MvcReport = 10,
	_LT_Deactive = 16,
};

enum PIStateEnum
{
	_PIState_UnRunnable	= 1,
	_PIState_Running	= 2,
	_PIState_Starting	= 3,
	_PIState_Resuming	= 4,
	_PIState_Idle		= 5,
	_PIState_Stopped	= 6,
	_PIState_Stopping	= 7,
	_PIState_Resetting	= 8
};

enum DomainStateEnum
{
	_DSE_Existent	= 1,
	_DSE_Loading	= 2,
	_DSE_Incomplete	= 3,
	_DSE_Complete	= 4,
	_DSE_Ready		= 5,
	_DSE_InUse		= 6
};

enum UploadStateEnum
{
	_USE_NonExistent	= 0,
	_USE_Uploading		= 1,
	_USE_Uploaded		= 2
};

#endif
