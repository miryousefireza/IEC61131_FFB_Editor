using System.Collections.Generic;
using DXS.PCE.ProjectExplorer.Searcher;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public enum SearchArg
    {
        All,
        Expression,
        Pin,
        Tag,
        Usage,
        Variable,
        SFC,
        FBD,
        ST,
        IL,
        Ladder,
        FFB,        
        Folder,
        ExecutionOrder,
        DDItemId
    }

    public interface ISearchable
    {
        //override FindDialog method of GraphicalEditorElement in order to use this Search where there's a ParentBody (as FbdUnit) 
        List<SearchedProjectItem> Search(string txt, string type, string devClass, SearchArg arg);
        List<SearchedProjectItem> NodeMatch(string tagName, string[] nodeTypes);
    }
}