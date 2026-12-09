using System;
using System.ComponentModel;
using System.Reflection;

namespace DXS.PCE.HSENetwork.BrowsableDynamicProps
{
    /// <summary>
    /// Base class for all dynamic attributes.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public abstract class DependsOnPropertyAttribute : Attribute
    {
        private readonly object[] _index;
        private readonly string _property;

        /// <summary>
        /// Create new instance of class
        /// </summary>
        protected DependsOnPropertyAttribute(string property)
        {
            _property = property;
            _index = null;
        }

        /// <summary>
        /// Create new instance of class
        /// </summary>
        /// <param name="property">Property name</param>
        /// <param name="index">Property element index</param>
        protected DependsOnPropertyAttribute(string property, int index)
        {
            _property = property;
            _index = new object[] {index};
        }

        /// <summary>
        /// Evaluate attribute using property container supplied
        /// </summary>
        /// <param name="container">Object that contains property to evaluate</param>
        /// <returns>Dynamically evaluated attribute</returns>
        public Attribute Evaluate(object container)
        {
            return OnEvaluateComplete(RuntimeEvaluator.Eval(container, _property, _index));
        }

        /// <summary>
        /// Specific dynamic attribute check implementation
        /// </summary>
        /// <param name="value">Evaluated value</param>
        /// <returns>Dynamically evaluated attribute</returns>
        protected abstract Attribute OnEvaluateComplete(object value);

        #region Nested type: RuntimeEvaluator

        private class RuntimeEvaluator
        {
            public static object Eval(object container, string property, object[] index)
            {
                try
                {
                    PropertyInfo pInfo = container.GetType().GetProperty(property);
                    if (pInfo != null)
                        return pInfo.GetValue(container, index);

                    return null;
                }
                catch(Exception e)
                {
                    return null;
                }
            }
        }

        #endregion
    }

    public class DynamicReadonlyAttribute : DependsOnPropertyAttribute
    {
        public DynamicReadonlyAttribute(string property) : base(property)
        {
        }

        public DynamicReadonlyAttribute(string property, int index) : base(property, index)
        {
        }

        protected override Attribute OnEvaluateComplete(object value)
        {
            Attribute output;
            try
            {
                // check if value is provided
                if (value == null)
                    value = false; // asume default
                // create attribute
                output = new ReadOnlyAttribute((bool) value);
            }
            catch
            {
                output = new ReadOnlyAttribute(false);
            }
            return output;
        }
    }

    /*public class DynamicReadonlyStringAttribute : DynamicReadonlyAttribute 
    {
        public DynamicReadonlyStringAttribute(string property) : base(property)
        {
        }

        public DynamicReadonlyStringAttribute(string property, int index) : base(property, index)
        {
        }

        protected override Attribute OnEvaluateComplete(object value)
        {
            Attribute output;
            try
            {
                if (value != null && value is string && 
                    (string.Equals((string)value, "eno", StringComparison.CurrentCultureIgnoreCase) ||
                    (string.Equals((string)value, "eni", StringComparison.CurrentCultureIgnoreCase) )))
                    output = new ReadOnlyAttribute(true);
                else
                    output = new ReadOnlyAttribute(false);

            }
            catch
            {
                output = new ReadOnlyAttribute(false);
            }
            return output;
        }
    }*/

    public class DynamicBrowsableAttribute : DependsOnPropertyAttribute
    {
        public DynamicBrowsableAttribute(string property) : base(property)
        {
        }

        public DynamicBrowsableAttribute(string property, int index) : base(property, index)
        {
        }

        protected override Attribute OnEvaluateComplete(object value)
        {
            Attribute output;
            try
            {
                // check if value is provided
                if (value == null)
                    value = true; // asume default
                // create attribute
                if (value is bool)
                    output = new BrowsableAttribute((bool) value);
                else
                    output = new BrowsableAttribute((int) value == 0);
            }
            catch
            {
                output = new ReadOnlyAttribute(true);
            }
            return output;
        }
    }
}