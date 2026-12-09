using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;

namespace DXS.PCE.Project
{
    public interface IProject
    {
        float DefaultPinSpacing { get; set; }
        int LinkCount { get; }
        string PCEPath { get; }
        string Name { get; set; }

        
        string FileName { get; set; }

       
        string FullPath { get; set; }

        string ExternalFfbPath { get; }
        string OutputPath { get; }
        string OutputPathCS { get; }
        string OutputPathCPP { get; }
        string OutputPathCommon { get; }
        Color DefUndeployedColor1 { get; set; }
        Color DefDeployedColor1 { get; set; }
        Color DefUndeployedColor2 { get; set; }
        Color DefDeployedColor2 { get; set; }
        ProjectVersion ProjectVersion { get; set; }

        [Browsable(false)]
        int TotalCSFunctionBlockCount { get; }

        [Browsable(false)]
        int TotalFlexibleParameterCount { get; }

        [Browsable(false)]
        bool ExceedsEvaluationLimits { get; }

        ProjectExplorer.XmlTreeNodeType.Project ProjectNode { get; }

      
        event TNotifyEvent OnChange;

        void Close();
        void LoadProject(string file, XmlDocument doc);
        void SaveProject(string file);
        void OnChangeProject(object Sender);
        event OccurError OccurError;
        void Pou_AfterOccursError(OccurErrorArgs args);
        void InitializeNewProject();
        void LoadUnloadedPous();
        void DoAfterAddNewProject(string file);
    }
}