using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class ArrayCell_initialization : ParseElement
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        public ArrayCell_initialization(Verifier pVerifier)
            : base(pVerifier)
        {
            RepetitionValue = 1;
        }

        private int FRepetitionValue;

        /// <summary>
        /// RepetitionValue
        /// </summary>
        public int RepetitionValue
        {
            get { return FRepetitionValue; }
            set { FRepetitionValue = value; }
        }

        /// <summary>
        /// Virtual property for representing the DataType of ArrayCell Initialization
        /// </summary>
        public Array_initializationCellType type
        {
            get
            {
                if (this is ArrayCell_initialization_Simple)
                    return Array_initializationCellType.SimpleValue;
                else //if (this is ArrayCell_initialization_RecursiveArray)
                    return Array_initializationCellType.RecursiveArrayInitialization;
            }
        }

        /// <summary>
        /// Retrive value in PLC Open format
        /// </summary>
        public virtual Value toValue
        {
            get { return null; }
        }
    }
}