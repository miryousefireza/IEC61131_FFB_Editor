#include <zephyr/kernel.h>
#include <zephyr/llext/symbol.h>
#include <stdlib.h>
#include <string>
#include <stdarg.h>
#include <stdio.h>
#include <vector>
#include "memory.h"
#include "time.h"
#include "string.h"
// #include <iostream>
#include <stdexcept>
#include <algorithm>   

// typedef unsigned char uint8_t;
#define clock_gettime(a,b) _ftime64(b)
#define timespec2nsec(x) ((1000*(*x).time+(*x).millitm)*1000)
#define tv_sec time
#define tv_nsec millitm
#include <sys/timeb.h>
#include <math.h>


#include <basicTypes.h>
#include <FBAP_TypeDefs.h>
#include <FBAP_DataStructures.h>
#include <FBAP_Enumerations.h>
#include <_farineh_CTD___int16.h>
#include <_farineh_CTD___float32.h>

#include "DateTime.h"
#include "STDTIMEDEFF.h"
#include "TypeStructs.h"
#include "ActionQualifier.h"
#include "BitStringFunctions.h"
#include "POUBase.h"


extern "C" {
    void *InstantiateFB(void*, char *);
    void log_exension_messages(void*, char *);
    int64_t ffb_us_ticker();
    void* z_cpp_new(size_t size);
    void* z_cpp_new_arr(size_t size);
    void z_cpp_delete(void* ptr, size_t size);
    void z_cpp_delete_arr(void* ptr, size_t size);
    time_t FFmktime(struct tm* _tm);
    double FFdifftime (time_t __time1, time_t __time0);
    TimeValue GetTimeStamp();
    struct tm* FFlocaltime(time_t* __time1);
}


#define EXTENSION_NAME  "MYExtension"
#define MAX_NAME_LEN 32



using namespace std;