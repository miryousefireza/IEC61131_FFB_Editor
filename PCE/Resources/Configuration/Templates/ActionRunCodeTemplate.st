case $index$://$ActionName$
//printf("ActionRun_$ActionName$");
$if(isBodyLD)$
    int CurRungNo =  0;
    int NextRungNo = 0;
    bool State = false;
    bool RungsFinished = false;
$endif$
$if (isBodyIL)$
    //Accumulator\r\n";
    void *Accumulator;
    void *tempAcc;
    stack<void*, deque<void*> > stack1; 
$endif$
$Run$break;
