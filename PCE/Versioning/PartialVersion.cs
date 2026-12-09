using System;

namespace DXS.PCE.Versioning
{
    public interface IVersion : ICloneable { }
    [Serializable]
    public class PartialVersion:IVersion
    {
        private long value;

        public PartialVersion()
        {
            Value = 0;
        }

        public PartialVersion(string str)
        {
            try
            {
                long val = long.Parse(str);
                Value = val;
            }
            catch (Exception)
            {
                Value = 0;
            }
        }

        public void setValue(string str)
        {
            try
            {
                value = long.Parse(str);
            }
            catch (FormatException)
            {
                value = 0;
            }
        }

        public PartialVersion(long value)
        {
            Value = value;
        }

        public long Value
        {
            get { return value; }
            set
            {
                if (Validated(value))
                    this.value = value;
            }
        }

        private bool Validated(long val)
        {
            return val >= 0;
        }

        public void Update()
        {
            Value = DateTime.Now.Ticks;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is PartialVersion))
                return false;
            return ((PartialVersion) obj).value == value;
        }

        public override string ToString()
        {
            return value.ToString();
        }

        public object Clone()
        {
            return new PartialVersion(value);
        }

        public string ToHexString()
        {
            return value.ToString("X");
        }

        public bool IsNewer(PartialVersion partialVersion)
        {
            return Value > partialVersion.Value;
        }
    }
}