using System;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Array_Initialization : PositionableList // ArrayInitialization is a seri of ArrayCellInitialization
    {
        
        public Array_Initialization(Verifier pVerifier)
            : base(pVerifier)
        {
            //		FValue = new ArrayValue();
        }

        
        public ArrayCell_initialization this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (ArrayCell_initialization)(List[index]);
                return null;
            }
        }

        
        public void Add(ArrayCell_initialization arrayCell_initialization)
        {
            List.Add(arrayCell_initialization);
        }

        
        public void Add(Array_Initialization array_initialization)
        {
            foreach (ArrayCell_initialization arrayCell_initialization in array_initialization)
            {
                Add(arrayCell_initialization);
            }
        }

        
        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        private ArrayValue getArrayValue()
        {
            var result = new ArrayValue();
            foreach (ArrayCell_initialization arrayCell in this)
                for (int repetVal = 1; repetVal <= arrayCell.RepetitionValue;repetVal++ )
                {
                    var arrayValueItem = new ArrayValueItem();
                    switch (arrayCell.type)
                    {
                        case Array_initializationCellType.SimpleValue:
                            {
                                arrayValueItem.Value = ((ArrayCell_initialization_Simple)arrayCell).Value.toValue;
                                break;
                            }
                        case Array_initializationCellType.RecursiveArrayInitialization:
                            {
                                arrayValueItem.Value = ((ArrayCell_initialization_RecursiveArray)arrayCell).Value.toValue;
                                break;
                            }
                    }
                    result.ArrayValues.Add(arrayValueItem);
                }
            return result;
        }

        
        public ArrayValue toValue
        {
            get { return getArrayValue(); }
        }

        private int getCellCount()
        {
            int result = 0;
            foreach (ArrayCell_initialization arrayCell_initialization in this)
                result += arrayCell_initialization.RepetitionValue;
            return result;
        }

        
        public int CellCount
        {
            get { return getCellCount(); }
        }

        
        public ArrayCell_initialization getArrayCell_initialization(int CellIndex)
        {
            int elementFirstCellIndex = 0;
            foreach (ArrayCell_initialization arrayCell_initialization in this)
            {
                if (CellIndex >= elementFirstCellIndex &&
                    CellIndex < elementFirstCellIndex + arrayCell_initialization.RepetitionValue)
                    return arrayCell_initialization;
                elementFirstCellIndex += arrayCell_initialization.RepetitionValue;
            }
            return null;
        }

        public override string GetCode(int identation)
        {
            string result = "";
            if (Count > 0)
                result = this[0].GetCode(identation);
            for (int i = 1; i <= Count - 1; i++)
            {
                result += "," + this[i].GetCode(identation);
            }
            return "{" + result + "}";
        }

        public override bool Verify()
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}