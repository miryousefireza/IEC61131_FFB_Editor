using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Preferences;
using DXS.PCE.Project;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.Main.Migrate
{
    public interface IMainManager
    {
    }
    public class MainManagerBase
    {
        public static IMainManager MainManager
        { get; set; }
    }

}

