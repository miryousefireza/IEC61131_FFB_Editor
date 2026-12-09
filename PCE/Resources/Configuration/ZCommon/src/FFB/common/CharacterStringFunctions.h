#ifndef CHARACTERSTRINGFUNCTIONS_H_
#define CHARACTERSTRINGFUNCTIONS_H_
// #include "BlockBase.h"
#include <string>
using namespace std;
//------------------------------------------- Character char* Functions ------------------------------------
int _farineh_LEN(string IN);

string _farineh_LEFT(string IN, int L);

string _farineh_RIGHT(string IN, int R);

string _farineh_MID(string IN, int L, int P);

string _farineh_CONCAT(string* IN, int N);

string _farineh_INSERT(string IN1, string IN2, int P);

string _farineh_DELETE(string IN, int L, int P);

string _farineh_REPLACE(string IN1, string IN2, int L, int P);

int _farineh_FIND(string IN1, string IN2);

//------------------------------------------- End Character char* Functions ------------------------------------

#endif /*CHARACTERSTRINGFUNCTIONS_H_*/
