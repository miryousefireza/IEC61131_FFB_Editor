using System;
using DXS.PCE.DataTypes;

namespace DXS.PCE.DataTypes.ErrorElements
{
    public class OccurErrorArgs : EventArgs
    {
        public OccurErrorArgs()
        {
        }

        public OccurErrorArgs(Body body, ErrorElementBase error)
        {
            this.body = body;
            Error = error;
        }

        public Body body; // should be an IPage that will be used when double clicking and ...
        public ErrorElementBase Error;
    }
}