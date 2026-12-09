using System;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    [Serializable]
    public class SourceCodeLocation : IEditorLocation, IGeneratedCodeLocation
    {
        private int startLineNo;

        public int StartLineNo
        {
            get { return startLineNo; }
            set { startLineNo = value; }
        }

        private int startColNo;

        public int StartColNo
        {
            get { return startColNo; }
            set { startColNo = value; }
        }

        private int endLineNo;

        public int EndLineNo
        {
            get { return endLineNo; }
            set { endLineNo = value; }
        }

        private int endColNo;

        public int EndColNo
        {
            get { return endColNo; }
            set { endColNo = value; }
        }

        public SourceCodeLocation(Position startPosition, Position endPosition)
        {
            if (endPosition==null || startPosition==null)
                return;
            if (endPosition.Len > 0)
            {
                endPosition.ColNo += endPosition.Len;
                endPosition.Len = 0;
            }
            startLineNo = startPosition.LineNo;
            startColNo = startPosition.ColNo;
            endLineNo = endPosition.LineNo;
            endColNo = endPosition.ColNo;
        }

        public Position Start
        {
            get { return new Position(startLineNo, startColNo, 0); }
            set
            {
                startLineNo = value.LineNo;
                startColNo = value.ColNo;
            }
        }

        public Position End
        {
            get { return new Position(endLineNo, endColNo, 0); }
            set
            {
                EndLineNo = value.LineNo;
                EndColNo = value.ColNo;
            }
        }

        public bool IsInside(ILocation plocation)
        {
            if (!(plocation is SourceCodeLocation))
                return false;
            SourceCodeLocation location = (SourceCodeLocation) plocation;
            if (location.Start.IsBefore(Start) ||
                location.End.IsAfter(End))
                return false;
            return true;
        }
    }
}