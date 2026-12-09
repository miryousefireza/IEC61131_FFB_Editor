using System;
using System.Collections;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser.content;
using DXS.PCE.Builder.Parser.commons;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.structure
{
    /// <summary>
    /// EntryCollection is a type-safe list of Entry items.
    /// </summary>
    public class EntryCollection : IEnumerable
    {
        private IList list;

        public EntryCollection()
        {
            list = new ArrayList();
        }

        public Entry this[int index]
        {
            get { return Get(index); }
        }

        public int Count
        {
            get { return list.Count; }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        public int Add(Entry entry)
        {
            return list.Add(entry);
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder str = new StringBuilder();
            foreach (Entry entry in this)
            {
                str.Append(entry.ToString());
                str.Append("\n");
            }
            return str.ToString();
        }

        public Entry Get(int index)
        {
            if (index < 0 || index >= list.Count)
                return null;
            else
                return list[index] as Entry;
        }
    }

    /// <summary>
    /// Each record in the file structure contains one or more of these Entry objects.
    /// 
    /// </summary>
    public abstract class Entry
    {
        public byte ToByteValue()
        {
            ByteEntry entry = this as ByteEntry;
            if (entry == null)
                throw new CGTContentException("Entry is not a byte");
            return entry.Value;
        }

        public bool ToBoolValue()
        {
            BooleanEntry entry = this as BooleanEntry;
            if (entry == null)
                throw new CGTContentException("Entry is not a boolean");
            return entry.Value;
        }

        public int ToIntValue()
        {
            IntegerEntry entry = this as IntegerEntry;
            if (entry == null)
                throw new CGTContentException("Entry is not an integer");
            return entry.Value;
        }

        public string ToStringValue()
        {
            StringEntry entry = this as StringEntry;
            if (entry == null)
                throw new CGTContentException("Entry is not a string");
            return entry.Value;
        }
    }

    public class EmptyEntry : Entry
    {
        public EmptyEntry()
        {
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "Empty";
        }
    }

    public class ByteEntry : Entry
    {
        private byte value;

        public ByteEntry(CalithaBinReader reader)
        {
            value = reader.ReadByte();
        }

        public byte Value
        {
            get { return value; }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return (String.Format("{0}: {1}", GetType(), value));
        }
    }

    public class BooleanEntry : Entry
    {
        private bool value;

        public BooleanEntry(CalithaBinReader reader)
        {
            value = reader.ReadBoolean();
        }

        public bool Value
        {
            get { return value; }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return (String.Format("{0}: {1}", GetType(), value));
        }
    }

    public class IntegerEntry : Entry
    {
        private short value;

        public IntegerEntry(CalithaBinReader reader)
        {
            value = reader.ReadInt16();
        }

        public short Value
        {
            get { return value; }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return (String.Format("{0}: {1}", GetType(), value));
        }
    }

    public class StringEntry : Entry
    {
        private string value;

        public StringEntry(CalithaBinReader reader)
        {
            value = reader.ReadUnicodeString();
        }

        public string Value
        {
            get { return value; }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return (String.Format("{0}: {1}", GetType(), value));
        }
    }
}