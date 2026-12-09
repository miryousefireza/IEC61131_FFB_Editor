using System;
using System.Collections;
using System.IO;
using System.Xml;
using DXS.PCE.Main;


namespace DXS.PCE.DataTypes
{
    class InstanceVariablesId
    {
        public HashtableSerializable table;
        static private Hashtable instances = new Hashtable();
        private XmlReader xmlReader;
        private string name;
        public static InstanceVariablesId Instance
        {
            get
            {
                InstanceVariablesId instanceVariablesId = null;
                if (instances.Values.Count >= 1)
                {
                    IDictionaryEnumerator enumerator = (IDictionaryEnumerator) instances.Values.GetEnumerator();

                    if (enumerator.MoveNext())
                        instanceVariablesId = (InstanceVariablesId) enumerator.Value;
                }
                return instanceVariablesId;
            }
            
        }


        static public InstanceVariablesId getAndCreateInstance(string name)
        {
                if(string.IsNullOrEmpty(name))
                    return null;
                var instanceVariablesId = (InstanceVariablesId) instances[name];
                if (instanceVariablesId == null)
                {
                    instanceVariablesId = new InstanceVariablesId(name);
                    instances.Add(name, instanceVariablesId);
                }
                
                return instanceVariablesId;
        }

        static public InstanceVariablesId getInstance(string name)
        {
            var instanceVariablesId = (InstanceVariablesId)instances[name];
            return instanceVariablesId;
        }

        public void add(string name, FlatVariableId ID)
        {
            table.Add(name, ID);
        }
        public FlatVariableId get(string name)
        {
            var ID = (FlatVariableId) table[name];
            return ID;
        }

        public void save()
        {
            XmlWriter xmlWriter;
            foreach (var key in instances.Keys)
            {
                var instance = (InstanceVariablesId)instances[key];
                if (File.Exists(instance.address))
                    File.Delete(instance.address);
                xmlWriter = XmlWriter.Create(instance.address);
                if (xmlWriter != null)
                {
                    instance.table.WriteXml(xmlWriter);
                    xmlWriter.Flush();
                    xmlWriter.Close();
                }
            }
            
        }
        public void load()
        {
            table.ReadXml(xmlReader);
        }
        public string address
        {
            get
            {
                return Configs.CurrentProjectPCEPath + name + ".xml";
            }
        }
        public void reset()
        {
            foreach (var key in instances.Keys)
            {
                var instance = (InstanceVariablesId) instances[key];
                if (File.Exists(instance.address))
                    File.Delete(instance.address);
            }
            instances.Clear();
        }
        public void close()
        {
            save();
            instances.Clear();
        }
        private InstanceVariablesId(string name)
        {
            this.name = name;
            table = new HashtableSerializable();
            try
            {
                xmlReader = XmlReader.Create(address);
            }
            catch (Exception)
            {
                xmlReader = null;
            }
            
            if (xmlReader != null)
            {
                load();
                xmlReader.Close();
            }
           
        }
    }
}
