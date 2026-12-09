using System;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for Value.
    /// </summary>
    [Serializable]
    public class EnumElement
    {
        private string name;
        private int value;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name"></param>
        public EnumElement(string name)
        {
            this.name = name;
        }

        /// <summary>
        /// DataType Name
        /// </summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// Enumerated Value
        /// </summary>
        public int Value
        {
            get { return value; }
            set { this.value = value; }
        }

        /// <summary>
        /// Check for similarity with another "Enumerated Element"
        /// </summary>
        /// <param name="enumElement2"></param>
        /// <returns></returns>
        public bool IsSimilarWith(EnumElement enumElement2)
        {
            if (!(Name != enumElement2.Name) ||
                (!(value != enumElement2.Value)))
                return false;
            return true;
        }
    }
}