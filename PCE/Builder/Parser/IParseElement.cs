using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;

namespace DXS.PCE.Builder.Parser
{
    public interface IParseElement 
    {
        Position StartPosition { get; set; }

        /// <summary>
        /// Start Position of text that ParseElement collection(PositionableList) ends
        /// </summary>
        Position EndPosition { get; set; }

        /// <summary>
        /// Verifier object (It is being taken from LalrParser)
        /// </summary>
        Verifier verifier { get; set; }

        SourceCodeLocation SourceCodeLocation { get; }
        void ValidatePosition();

        /// <summary>
        /// This method makes start end end point zero length, so that start point exactly points to the start point and end point points to last point
        /// </summary>
        void StartFromEndPoint();

        /// <summary>
        /// verifing elements in collection
        /// </summary>
        /// <returns></returns>
        bool Verify();

        //string GetCode(List<Mapping> mapping, Position generatedCodePosition);


        string GetCode(int identation);
    }
}