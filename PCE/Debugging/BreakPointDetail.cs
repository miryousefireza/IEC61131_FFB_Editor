using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.Debugging
{
    public class BreakPointDetail
    {
        #region Fields
        private FbdFunctionBlock fbInstance;
        private ProgrammingLocation programmingLocation;
        #endregion

        #region Properties

        public FbdFunctionBlock FbInstance
        {
            get { return fbInstance; }
            set { fbInstance = value; }
        }

        public ProgrammingLocation ProgrammingLocation
        {
            get { return programmingLocation; }
            set { programmingLocation = value; }
        }
        #endregion
    }
}
