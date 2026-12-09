#ifndef POUBASE
#define POUBASE


class POUBase
{
public:
    POUBase()
    {
        Modified = false ;
        m_nLanguageCode = 0 ;
        m_bMonitMode = false ;
        m_nMonitSessionId = 0 ;
        m_nId = 0;
    };
    ~POUBase(){};

    void Initialize(){};
    void Finalize(){};
    void Run(){};
    void DoPOU(){Run();};

    bool Modified;
    unsigned char m_nLanguageCode;
    bool ENI;
    bool ENO;

protected:
    void SendMonitoringData() {};
    bool m_bMonitMode;
    unsigned short m_nMonitSessionId;
    unsigned long m_nId;
};

class FunctionBlockBase: public POUBase
{
public:
    FunctionBlockBase() {}
    ~FunctionBlockBase() {}
};

class FunctionBase: public POUBase
{
public:
    FunctionBase() {}
    ~FunctionBase() {}
};

class ProgramBase: public POUBase
{
public:
    ProgramBase() {}
    ~ProgramBase() {}

    void AccessRead() {}    // now non-virtual, can be overridden
    void AccessWrite() {}

protected:
    void PreRun()  { AccessWrite(); }
    void PostRun() { AccessRead(); }
};

// ... definitions of CPU MODES, constants remain unchanged ...
#define modeWRITEDATA       1
#define modeREADDATA        2
#define modeNoDATAEXCHANGE  3
#define COMM_MSG            4
#define COMM_TRXEVENT       0
#define COMM_TRXMESSAGE     1
#define MONITORING_DATA     0x03
#define MAX_LOOKUP          500
#define MAX_SFC_STEPS       100

#define NT_NONE     0
#define NT_CONSTANT 1
#define NT_VARIABLE 2
#define NT_FBIO     3
#define NT_OPERATOR 4
#define NT_FUNCTION 5

#define Op_XOR  0
#define Op_OR   1
#define Op_AND  2
#define Op_L    3
#define Op_LE   4
#define Op_G    5
#define Op_GE   6
#define Op_E    7
#define Op_NE   8
#define Op_ADD  9
#define Op_SUB 10
#define Op_MULT 11
#define Op_DIV 12
#define Op_MOD 13
#define Op_POWER 14
#define Op_MINUS 15
#define Op_NOT  16

#define AQ_None     0x000
#define AQ_N        0x001
#define AQ_S        0x002
#define AQ_R        0x004
#define AQ_L        0x008
#define AQ_D        0x010
#define AQ_P        0x020
#define AQ_SD       0x040
#define AQ_DS       0x080
#define AQ_SL       0x100

#define BooleanAction       1
#define AssignmentAction    2
#define FBInvocationAction  3

#endif // POUBASE