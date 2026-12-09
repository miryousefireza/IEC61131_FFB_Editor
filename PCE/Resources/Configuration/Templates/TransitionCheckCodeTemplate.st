case $TransitionID$ :
{
$if (isBooleanTransition)$
	return $NegateStr$ ( $TransitionResult$ );
		
$endif$
$if ((!isBooleanTransition) && isBodyLD)$
    int CurRungNo =  0;
    int NextRungNo = 0;
    bool State = false;
    bool RungsFinished = false;    
$endif$
$if ((!isBooleanTransition) && isBodyIL)$
    //Accumulator\r\n";
    void *Accumulator;
    void *tempAcc;
    stack<void*, deque<void*> > stack1;     
$endif$
$if (!isBooleanTransition)$
$Run$
	return $NegateStr$ ( $TransitionResult$ );
$endif$
}
