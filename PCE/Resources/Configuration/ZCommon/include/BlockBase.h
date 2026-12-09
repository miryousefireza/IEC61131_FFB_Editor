/*************************************************************************/
/*   DEFINITIONES OF STRUCTURE & PROTOTYPE FOR STANDARD FUNCTION BLOCKS  */
/*************************************************************************/
#ifndef BLOCK_BASE
#define BLOCK_BASE

// #include "time.h"

/*//NAME : BlockBase*/
class BlockBase
{
public:
    bool ENI;
    bool ENO;
    bool Enable();

//protected:
	BlockBase();
	~BlockBase();
    void Initialize();
};

#endif //BLOCK_BASE
