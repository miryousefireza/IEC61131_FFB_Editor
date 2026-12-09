using System;
using System.Collections;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Versioning;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData
{
    public abstract class ExcelSheetRow
    {
        public Hashtable GetSheetFirstRow()
        {
            var hash = new Hashtable();
            var properties = GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                try
                {
                    ExcelImportExportAttribute attribute = null;
                    var propertyAttributes = propertyInfo.GetCustomAttributes(typeof (ExcelImportExportAttribute), true);
                    if (propertyAttributes.Length > 0)
                        attribute = propertyAttributes[0] as ExcelImportExportAttribute;
                    if (attribute == null)
                        continue;
                    hash.Add(propertyInfo.Name, attribute.Key);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            return hash;
        }

        public Hashtable GetSheetRow()
        {
            var hash = new Hashtable();
            var properties = GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                try
                {
                    ExcelImportExportAttribute attribute = null;
                    var propertyAttributes = propertyInfo.GetCustomAttributes(typeof(ExcelImportExportAttribute), true);
                    if (propertyAttributes.Length > 0)
                        attribute = propertyAttributes[0] as ExcelImportExportAttribute;
                    if (attribute == null)
                        continue;
                    var propValue = propertyInfo.GetValue(this, null);
                    hash.Add(attribute.Key, propValue);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            return hash;
        }

        public void SetObjectValues(Hashtable hashRow, Hashtable columnsAndIndices)
        {
            var properties = GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                try
                {
                    if (!columnsAndIndices.ContainsKey(propertyInfo.Name))
                        continue;
                    var hashValue = hashRow[columnsAndIndices[propertyInfo.Name]];
                    if (hashValue == null)
                        continue;
                    var value = hashValue.ToString();
                    if (string.IsNullOrEmpty(value))
                        continue;
                    if (propertyInfo.PropertyType.IsEnum)
                    {
                        var propValue = System.Enum.Parse(propertyInfo.PropertyType, value.ToString(), true);
                        propertyInfo.SetValue(this, propValue, null);
                    }
                    else
                    {
                        var objValue = Convert.ChangeType(value, propertyInfo.PropertyType);
                        propertyInfo.SetValue(this, objValue, null);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public bool VerifyExcelWorksheetColimnsAndIndeces(Hashtable columnsAndIndices, out string errorMessage, string workSheetName = "")
        {
            errorMessage = "";
            var properties = GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                try
                {
                    ExcelImportExportAttribute attribute = null;
                    var propertyAttributes = propertyInfo.GetCustomAttributes(typeof(ExcelImportExportAttribute), true);
                    if (propertyAttributes.Length > 0)
                        attribute = propertyAttributes[0] as ExcelImportExportAttribute;
                    if (attribute == null)
                        continue;
                    if (!columnsAndIndices.ContainsKey(propertyInfo.Name))
                    {
                        errorMessage = string.Format("Property with name '{0}' not found in worksheet {1}.",
                                                     propertyInfo.Name, workSheetName);
                        return false;
                    }
                    if (columnsAndIndices[propertyInfo.Name].ToString() != attribute.Key)
                    {
                        errorMessage = string.Format("Index of property with name '{0}' are different from excel columns index of worksheet {1}.",
                                                  propertyInfo.Name, workSheetName);                     
                        return false;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    return false;
                }
            }
            return true;            
        }

        public virtual bool IsValidRow(out string errorMessage, int sheetRowIndex)
        {
            errorMessage = "";
            return true;
        }
    }
}
