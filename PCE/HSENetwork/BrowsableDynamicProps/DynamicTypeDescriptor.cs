using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using DXS.PCE.NetworkTreeView.BrowsableDynamicProps;

namespace DXS.PCE.HSENetwork.BrowsableDynamicProps
{
    /// <summary>
    /// Summary description for DynamicTypeDescriptor.
    /// </summary>
    public class DynamicTypeDescriptor
    {
        public static PropertyDescriptorCollection GetProperties(object component)
        {
            PropertyInfo[] propsInfo = component.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var list = new ArrayList(propsInfo.Length);

            foreach (PropertyInfo prop in propsInfo)
            {
                var attributeList = new ArrayList();
                if (!prop.CanWrite)
                    attributeList.Add(new ReadOnlyAttribute(true));
                foreach (Attribute attrib in prop.GetCustomAttributes(true))
                {
                    if (attrib is DependsOnPropertyAttribute)
                        attributeList.Add(((DependsOnPropertyAttribute) attrib).Evaluate(component));
                    else
                        attributeList.Add(attrib);
                }
                list.Add(new PropertyInfoDescriptor(prop, (Attribute[]) attributeList.ToArray(typeof (Attribute))));
            }
            return new PropertyDescriptorCollection((PropertyDescriptor[]) list.ToArray(typeof (PropertyDescriptor)));
        }
    }
}