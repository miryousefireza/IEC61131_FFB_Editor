using System;

namespace DXS.PCE.Versioning
{
    public class VersionManager
    {
        public static string UpdateVersion(object o)
        {
            return DateTime.Now.Ticks.ToString();
        }
    }

    //todo move these classes to a separate file
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ExcludedAttribute : Attribute
    {
    }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class LogicalAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ToBeSavedAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class CompositeNotPropagateAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class CompositeExperssionUpdateAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ExcelImportExportAttribute : Attribute
    {
        public string Key { get; private set; }
        public ExcelImportExportAttribute(string key)
        {
            Key = key;
        }
    }


    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ForceRefreshScheduleAttribute : Attribute
    {
    }


    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class VariableAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class GraphicalAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class SmartObjectAttribute : Attribute
    {
    }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class BlockInstanceEditorRelatedAttribute : Attribute
    {
    }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
    public class MultipleNotAllowedAttribute : Attribute
    {
    }

    /// <summary>
    /// Each Property that is essential to represent an object
    /// which can/may later be exported using excel must have
    /// this attribute
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class StorableAttribute : Attribute
    {
    }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
    public class PersistentAttribute : Attribute
    {
    }
}
