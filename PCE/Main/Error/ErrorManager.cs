using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Main.Docking;

namespace DXS.PCE.Main.Error
{
    public class ErrorManager
    {
        #region Fields

        private readonly Hashtable errorItem2ListView = new Hashtable();
        private ErrorlistView errorListView /*= new ErrorlistView()*/;
        private readonly Hashtable owner2ErrorList = new Hashtable();
        private readonly bool[] showTypes;
        private static ErrorManager instance;
        #endregion

        #region Properties


        public ErrorlistView ErrorListView
        {
            get
            {
                if (errorListView == null)
                    errorListView = MainManager.ErrorlistView1;
                return errorListView;
            }
        }

        public static ErrorManager Instance
        {
            get
            {
                if (instance == null && MainManager.Instance != null && MainManager.ErrorlistView1!=null)
                    instance = new ErrorManager(MainManager.ErrorlistView1);
                return instance;
            }
        }
        //public ListView.SelectedListViewItemCollection SelectedItems
        //{
        //    get { return errorListView.LstErrors.SelectedItems; }
        //}


        #endregion

        #region Methods

        public void ShowType(ErrorListType type)
        {
            foreach (DictionaryEntry entry in errorItem2ListView)
            {
                var item = (ErrorListItem) entry.Key;
                if (item.Type == type && !errorListView.Items.Contains((ErrorListViewItem) entry.Value))
                {
                    errorListView.Items.Add((ErrorListViewItem)entry.Value);
                }
            }

            showTypes[(int) type] = true;
        }

        public void RemoveType(ErrorListType type)
        {
            foreach (DictionaryEntry entry in errorItem2ListView)
            {
                var item = (ErrorListItem) entry.Key;
                if (item.Type == type && errorListView.Items.Contains((ErrorListViewItem)entry.Value))
                {
                    errorListView.Items.Remove((ErrorListViewItem)entry.Value);
                }
            }
            showTypes[(int) type] = false;
        }

        internal void AddErrors(List<ErrorElementBase> errorElementBases)
        {
            MainManager.ClearErrorList();
            
            foreach (ErrorElementBase errorElementBase in errorElementBases)
            {
                var item = MainManager.MakeErrorErrorListViewItem(errorElementBase);
                MainManager.Instance.AddErrorItemToView(errorElementBase, item,false);
            }
            MainManager.WriteInfo("AddErrors(List<ErrorElementBase> errorElementBases)");
                        MainManager.ShowControl(MainManager.ErrorlistView1);
            ErrorListView.RefreshItemsForceUpdate();
        }


        public void Add(ErrorListItem item)
        {
            if (errorItem2ListView.Contains(item))
                return;
            try //checkin for type of the Error
            {
                bool result = showTypes[(int) item.Type];
            }
            catch 
            {
                return; //we do not support this error type
            }

            var str = new[] {"", item.Source, item.Item, item.Description, item.Device};
            var listViewItem = new ErrorListViewItem(str) {ImageIndex = ((int) item.Type)};

            List<ErrorListItem> errorList;
            if (!owner2ErrorList.Contains(item.Owner))
            {
                errorList = new List<ErrorListItem>();
                owner2ErrorList.Add(item.Owner, errorList);
            }
            else
                errorList = (List<ErrorListItem>) owner2ErrorList[item.Owner];
            errorList.Add(item);
            listViewItem.Tag = item;
            if (showTypes[(int) item.Type])
                ErrorListView.Items.Add(listViewItem);
            errorItem2ListView.Add(item, listViewItem);
        }

        public void Clear()
        {
            errorItem2ListView.Clear();
            owner2ErrorList.Clear();
            errorListView.Clear();
        }

        public void RemoveAll(object owner)
        {
            var list = (List<ErrorListItem>) owner2ErrorList[owner];
            if (list == null)
                return;
            foreach (ErrorListItem item in list)
            {
                ErrorListView.Items.Remove((ErrorListViewItem)errorItem2ListView[item]);
                errorItem2ListView.Remove(item);
            }

            owner2ErrorList.Remove(owner);
        }

        public ErrorElementCollection CurrentErrors
        {
            get
            {
                return MainManager.Instance.Errors;
            }
        }
        public void Remove(object owner, ErrorListItem item)
        {
            var list = (List<ErrorListItem>) owner2ErrorList[owner];
            if (list == null)
                return;
            list.Remove(item);
            ErrorListView.Items.Remove((ErrorListViewItem) errorItem2ListView[item]);
            errorItem2ListView.Remove(item);
            if (list.Count == 0)
                RemoveAll(owner);
        }

        #endregion

        #region Constructors

        public ErrorManager(ErrorlistView errorlistView)
        {
            int size = Enum.GetValues(typeof (ErrorListType)).Length;
            if (size > 0)
            {
                showTypes = new bool[size];
                for (int i = 0; i < showTypes.Length; i++)
                    showTypes[i] = true;
            }
            errorListView = errorlistView;
            if (errorlistView != null)
                errorlistView.LstErrors.MouseDoubleClick += lstError_MouseDoubleClick;
        }

        private void lstError_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null || grid.SelectedRows.Count == 0)
                return;
            var row = grid.SelectedRows[0];
            if (row != null && row.DataBoundItem != null)
            {
                var errorListItem = row.DataBoundItem as ErrorListViewItem;
                if (errorListItem != null)
                {
                    var ge = errorListItem.Tag as ErrorListItem;
                    var errBase = errorListItem.Tag as ErrorElementBase;
                    if (ge != null)
                        ge.ShowError();
                    else if (errBase is FBDErrorElement)
                    {
                        var fbdElem = (errBase as FBDErrorElement).ErrorElement;
                        if (errBase.Body.EditorBase == null)
                        {
                            var page = errBase.Body.GetPage();       
                        }
                        var GoFbdEditor = errBase.Body.EditorBase as DXS.PCE.FFB.FBD.GoFbdEditorBase;
                        {
                            GoFbdEditor.ShowElement(fbdElem);
                        }

                    }
                    else if (errBase is VariableErrorElement)
                    {
                        var VarErrorElem = (errBase as VariableErrorElement).ErrorElement;
                        var fb = VarErrorElem.VariableManager.ContainerFBInstance;
                        if (VarErrorElem.VariableManager.ContainerFBInstance != null
                            && VarErrorElem.VariableManager.ContainerFBInstance.POU !=null
                            && VarErrorElem.VariableManager.ContainerFBInstance.POU.Body.EditorBase == null)
                        {
                            var page = VarErrorElem.VariableManager.ContainerFBInstance.POU.Body.GetPage();
                            DesktopManager.Instance.OpenEditor(page, "", VarErrorElem.VariableManager.ContainerFBInstance);
                        //    page.Editor.UndoManager.PushAction(new ForceSaveAction(null));
                        }
                        var GoFbdEditor = errBase.Body.EditorBase as DXS.PCE.FFB.FBD.GoFbdEditorBase;
                        {
                            //MainManager.variableBrowser1.VariableTree.FillTree(VarErrorElem.VariableManager.ContainerFBInstance.POU.VariableManager, true);
                            DataTypes.PouBase pou ;
                            if (VarErrorElem.VariableManager.ContainerFBInstance != null)
                                pou = VarErrorElem.VariableManager.ContainerFBInstance.POU;
                            else
                                pou = VarErrorElem.VariableManager.VariableManagerContainer.PouBase;

                            var page = pou.Body.GetPage();
                            DesktopManager.ShowEditor(page);
                            VariableBrowser.VariableTreeNode parent = null;
                            if (VarErrorElem is DataTypes.DataVariable) 
                                parent = MainManager.variableBrowser1.VariableTree.DataVariables;
                            else if ( VarErrorElem.VarClass == DataTypes.VariableClass.Local)
                                parent = MainManager.variableBrowser1.VariableTree.LocalVariables;
                            else if ( VarErrorElem.VarClass == DataTypes.VariableClass.Input)
                                parent = MainManager.variableBrowser1.VariableTree.InputVariables;
                            else if ( VarErrorElem.VarClass == DataTypes.VariableClass.Output)
                                parent = MainManager.variableBrowser1.VariableTree.OutputVariables;
                            if (parent == null)
                                return;
                            var errTreeNode = MainManager.variableBrowser1.FindVariableTreeNode(parent, VarErrorElem);

                            if (errTreeNode != null)
                            {
//                                MainManager.variableBrowser1.VariableTree.TreeView.SelectedNode.Clear();
                                
                                MainManager.variableBrowser1.VariableTree.TreeView.SelectedNode = errTreeNode;
  //                              MainManager.variableBrowser1.DoVariableTreeAfterSelect();

                            }
                            //GoFbdEditor.ShowElement(VarErrorElem);
                        }

                    }
                }
            }
            //var lv = (ListView) sender;
            //var listViewItem = lv.GetItemAt(e.X, e.Y);
            //if (listViewItem != null)
            //{
            //    foreach (DictionaryEntry entry in errorItem2ListView)
            //    {
            //        if (entry.Value == listViewItem)
            //            ((ErrorListItem) entry.Key).ShowError();
            //    }
            //    lv.Invalidate(listViewItem.Bounds);
            //}
            //if(listViewItem!=null&& listViewItem.Tag is ErrorListItem)
            //{
            //    var ge = (ErrorListItem) listViewItem.Tag;
            //    ge.ShowError();
            //}
        }

        #endregion

    }
}