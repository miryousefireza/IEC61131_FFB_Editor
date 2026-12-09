using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Preferences;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.ExcelImportExport;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Tree;
using DXS.PCE.Main.Find;
using DXS.PCE.Versioning;
using ExcelImportExport;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public interface INonCardRedandantableModule
    {
        bool RedundancyActive { get; set; }
    }

    [Serializable]
    public class GeneralHseDevice
    {
      

    }
}
