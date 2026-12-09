using System;
using System.ComponentModel;
using System.Reflection;

namespace DXS.PCE.NetworkTreeView.BrowsableDynamicProps
{
    /// <summary>
    /// Summary description for PropertyInfoDescriptor.
    /// </summary>
    public class PropertyInfoDescriptor : PropertyDescriptor
    {
        private PropertyInfo propInfo;

        public PropertyInfoDescriptor(PropertyInfo prop, Attribute[] attribs) : base(prop.Name, attribs)
        {
            propInfo = prop;
        }

        private object DefaultValue
        {
            get
            {
                if (propInfo.IsDefined(typeof (DefaultValueAttribute), false))
                {
                    return
                        ((DefaultValueAttribute) propInfo.GetCustomAttributes(typeof (DefaultValueAttribute), false)[0])
                            .Value;
                }
                return null;
            }
        }

        public override bool IsReadOnly
        {
            get { return Attributes.Contains(new ReadOnlyAttribute(true)); }
        }

        public override Type ComponentType
        {
            get { return propInfo.DeclaringType; }
        }

        public override Type PropertyType
        {
            get { return propInfo.PropertyType; }
        }

        public override object GetValue(object component)
        {
            try
            {
                return propInfo.GetValue(component, null);
            }
            catch
            {
                return null;
            }
        }

        public override bool CanResetValue(object component)
        {
            return (!IsReadOnly & (DefaultValue != null && !DefaultValue.Equals(GetValue(component))));
        }

        public override void ResetValue(object component)
        {
            SetValue(component, DefaultValue);
        }

        public override void SetValue(object component, object value)
        {
            propInfo.SetValue(component, value, null);
        }

        public override bool ShouldSerializeValue(object component)
        {
            return (!IsReadOnly & (DefaultValue != null && !DefaultValue.Equals(GetValue(component))));
        }
    }
}