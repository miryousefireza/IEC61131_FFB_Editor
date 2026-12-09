using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;

namespace DXS.PCE.DataTypes
{
    public class GraphicalElementLocation:IEditorLocation
    {
        private int localId;
        public int Id
        {
            get { return localId; }
            set { localId = value; }
        }
        public int LocalId
        {
            get { return localId; }
            set { localId = value; }
        }

        public GraphicalElementLocation(int pID)
        {
            localId = pID;
        }


        #region ILocation Members

        public bool IsInside(ILocation location)
        {
            if (!(location is GraphicalElementLocation))
                return false;
            GraphicalElementLocation fbdLoc = (GraphicalElementLocation)location;
            return fbdLoc.Id == this.Id;
        }

        #endregion
    }
}
