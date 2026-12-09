#ifndef FBAP_TYPEDEFS_H
#define FBAP_TYPEDEFS_H

#ifdef HSE
	typedef unsigned int	IndexType ;					//Unsigned32
	#ifdef  QNX
		typedef  unsigned long long LocalAddressType;	//Unsigned64
	#else
		 typedef  unsigned __int64 LocalAddressType;	//Unsigned64
	#endif
#endif

typedef unsigned short	IndexType ;					//Unsigned16
typedef unsigned int	LocalAddressType ;			//Unsigned32

//Index:1	Type:Data	Name:Boolean
typedef bool Boolean;
typedef unsigned char Generic_bool;
//Index:2	Type:Data	Name:Integer 8
typedef signed char Integer8;
//Index:3	Type:Data	Name:Integer 16
typedef short int Integer16;
//Index:4	Type:Data	Name:Integer 32
typedef int Integer32;
//Index:5	Type:Data	Name:Unsigned 8
typedef unsigned char Unsigned8;
//Index:6	Type:Data	Name:Unsigned 16
typedef unsigned short Unsigned16;
//Index:7	Type:Data	Name:Unsigned 32
typedef unsigned int Unsigned32;
//Index:8	Type:Data	Name:Floating Point
typedef float FloatingPoint;
//Index:17	Type:Data	Name:Double
typedef double Double;
//Index:9	Type:Data	Name:Visible String
//Index:21	Type:Data	Name:Time Value
/* This data type is used to represent date and time in the required precision for application clock synchronization. It is a 64-bit signed fixedpoint
								number, which is the time in 1/32s of a millisecond. When SN bit is 1, the data is negative and in two�s complement representation,
								while the data is positive when SN bit is 0.
								(FMS, Page 97)
								*/
typedef unsigned char byte;
typedef unsigned short int WORD;

typedef long long 			TimeValue;
typedef unsigned long long 	Unsigned64;
typedef long long 			Integer64;

#endif
