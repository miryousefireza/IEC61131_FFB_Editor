using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace DXS.PCE.DataTypes
{
    public class HashtableSerializable : Hashtable, IXmlSerializable
    {
        public XmlSchema GetSchema()
        {
            throw new System.NotImplementedException();
        }

        public void ReadXml(XmlReader reader)
        {
            // Start to use the reader.
            reader.Read();
            // Read the first element i.e. root of this object
            reader.ReadStartElement("dictionary");

            // Read all elements
            while (reader.NodeType != XmlNodeType.EndElement)
            {
                // parsing the item
                reader.ReadStartElement("item");

                // Parsing the key and value 
                string key = reader.ReadElementString("key");
                FlatVariableId value = new FlatVariableId(reader.ReadElementString("value"));
                

                // end reading the item.
                reader.ReadEndElement();
                reader.MoveToContent();

                // add the item
                this.Add(key, value);
            }

            // Extremely important to read the node to its end.
            // next call of the reader methods will crash if not called.
            reader.ReadEndElement();

        }

        public void WriteXml(XmlWriter writer)
        {
            // Write the root element 
            writer.WriteStartElement("dictionary");

            // Foreach object in this (as i am a Hashtable)
            foreach(object key in this.Keys)
            {
                object value = this[key];
                // Write item, key and value
                writer.WriteStartElement("item");
                writer.WriteElementString("key", key.ToString()); 
                writer.WriteElementString("value", value.ToString());
                // write </item>
                writer.WriteEndElement();
             }
         
             // write </dictionary>
             writer.WriteEndElement();
        }

    }
            
}
