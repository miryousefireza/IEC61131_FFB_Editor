namespace DXS.PCE.FFB.FBD
{
    /// <summary>
    /// Summary description for InOutPinView.
    /// </summary>
    public class InOutPinView
    {
        private readonly GoFunctionFunctionBlockBase parent;
        private GoFbdPin leftPin;
        private GoFbdPin rightPin;

        public InOutPinView(GoFunctionFunctionBlockBase pParent /*,FBPin Related*/)
        {
            parent = pParent;
            //	leftPin = new GoFBPin(parent);
        }

        public GoFbdPin LeftPin
        {
            get { return leftPin; }
            set { leftPin = value; }
        }

        public GoFbdPin RightPin
        {
            get { return rightPin; }
            set { rightPin = value; }
        }

        public GoFunctionFunctionBlockBase Parent
        {
            get { return parent; }
        }
    }
}