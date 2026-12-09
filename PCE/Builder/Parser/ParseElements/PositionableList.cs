using System.Collections;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    /// <summary>
    /// Parse element witch is a collection of other parse elements
    /// it intherits CollectionBase properties and methods and also has 
    /// ParseElement properties such as StartPosition,Verify
    /// </summary>
    public abstract class PositionableList : CollectionBase, IParseElement
    {
        /// <summary>
        /// Start Position of text that ParseElement collection(PositionableList) starts from
        /// </summary>
        private Position startPosition;

        public Position StartPosition
        {
            get { return startPosition; }
            set { startPosition = value; }
        }

        /// <summary>
        /// Start Position of text that ParseElement collection(PositionableList) ends
        /// </summary>
        private Position endPosition;

        public Position EndPosition
        {
            get { return endPosition; }
            set { endPosition = value; }
        }

        /// <summary>
        /// Verifier object (It is being taken from LalrParser)
        /// </summary>
        private Verifier _verifier;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        public PositionableList(Verifier pVerifier)
        {
            verifier = pVerifier;
        }

        /// <summary>
        /// BlockDepository that is being taken from POU
        /// </summary>
        /// <summary>
        /// The method for validating position (Checking for start and endposition to be assigned)
        /// </summary>
        public void ValidatePosition()
        {
            if ((EndPosition.LineNo == 0) || (EndPosition.ColNo == 0))
            {
                EndPosition.LineNo = StartPosition.LineNo;
                EndPosition.ColNo = StartPosition.ColNo + StartPosition.Len;
                EndPosition.Len = 0;
                StartPosition.Len = 0;
            }
        }

        /// <summary>
        /// This method makes start end end point zero length, so that start point exactly points to the start point and end point points to last point
        /// </summary>
        public void StartFromEndPoint()
        {
            EndPosition.ColNo = EndPosition.ColNo + EndPosition.Len;
            EndPosition.Len = 0;
        }

        /// <summary>
        /// verifing elements in collection
        /// </summary>
        /// <returns></returns>
        public abstract bool Verify();

        public virtual string GetCode(List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            return "";
        }

        //public virtual string GetCode(ref int lineNumber, List<Mapping> mapping)
        //{
        //    return "";

        //}
        public virtual string GetCode(out string initializationCode, int identation)
        {
            initializationCode = "";
            return "";
        }

        public virtual string GetCode(int identation)
        {
            return "";
        }


        public string getCheckingBreakpointCode(int lineNumber, int identation)
        {
            string result = "if (breakPoint[" + lineNumber + "] == true)\r\n{\r\n";
            result += ConfigFile.getTabs(identation) + "\tprogramIP = mapping[" + lineNumber + "];\r\n";
            result += ConfigFile.getTabs(identation) + "\treturn;\r\n";
            result += ConfigFile.getTabs(identation) + "}\r\n";
            return result;
        }

        public Position getNewPosition(Position currPos, string generatedCode)
        {
            Position newPosition = new Position();
            StringList strList = new StringList();
            strList.Text = generatedCode;
            newPosition.LineNo = currPos.LineNo + strList.Count;
            if (!generatedCode.Equals("") && !generatedCode.EndsWith("\r\n"))
                newPosition.LineNo--;
            if (strList.Count > 1)
                newPosition.ColNo = strList[strList.Count - 1].Length;
            else if (strList.Count == 1)
                newPosition.ColNo = currPos.ColNo + strList[strList.Count - 1].Length;
            return newPosition;
        }

        #region IParseElement Members

        public Verifier verifier
        {
            get { return _verifier; }
            set { _verifier = value; }
        }

        public SourceCodeLocation SourceCodeLocation
        {
            get { return new SourceCodeLocation(startPosition, EndPosition); }
        }

        #endregion

        #region IParseElement Members

        #endregion
    }
}
