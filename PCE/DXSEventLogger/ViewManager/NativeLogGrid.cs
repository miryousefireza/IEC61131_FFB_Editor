using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security;
using System.Text;
using System.Windows.Forms;
using DXS.EventLogger.LogManager;

namespace DXS.EventLogger.ViewManager
{
    internal sealed class NativeLogGrid : DataGridView
    {
        private readonly NativeGridRootTable _rootTable;
        private ImageList _imageList;
        private IList _sourceItems;
        private Type _itemType;
        private string _filterText = string.Empty;
        private string _groupByColumnName = string.Empty;
        private string _sortColumnName = string.Empty;
        private ListSortDirection _sortDirection = ListSortDirection.Ascending;
        private bool _groupByBoxVisible = true;
        private bool _recordNavigator;
        private NativeGridLines _gridLines = NativeGridLines.Default;
        private NativeGridLineStyle _gridLineStyle = NativeGridLineStyle.Default;
        private NativeVisualStyle _visualStyle = NativeVisualStyle.Standard;
        private NativeThemedArea _themedAreas = NativeThemedArea.None;
        private readonly HashSet<string> _collapsedGroups = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);

        public NativeLogGrid()
        {
            _rootTable = new NativeGridRootTable(this);
            AutoGenerateColumns = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToOrderColumns = true;
            AllowUserToResizeRows = true;
            ReadOnly = true;
            MultiSelect = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            RowHeadersVisible = false;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            BackgroundColor = SystemColors.Window;
            BorderStyle = BorderStyle.Fixed3D;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ColumnHeaderMouseClick += OnColumnHeaderMouseClick;
            CellDoubleClick += OnCellDoubleClick;
            CellPainting += OnCellPainting;
            ApplyVisualSettings();
        }

        public event EventHandler<NativeRowLoadEventArgs> FormattingRow;
        public event EventHandler<NativeGroupsChangedEventArgs> GroupsChanged;
        public event EventHandler GroupByBoxVisibleChanged;
        public event EventHandler RecordNavigatorChanged;
        public event EventHandler CurrentRecordChanged;

        public ImageList ImageList
        {
            get { return _imageList; }
            set { _imageList = value; }
        }

        public NativeGridRootTable RootTable
        {
            get { return _sourceItems == null ? null : _rootTable; }
        }

        public NativeGridSelectedItemCollection SelectedItems
        {
            get { return new NativeGridSelectedItemCollection(this); }
        }

        public NativeGridLines GridLines
        {
            get { return _gridLines; }
            set
            {
                _gridLines = value;
                ApplyGridLineSettings();
            }
        }

        public NativeGridLineStyle GridLineStyle
        {
            get { return _gridLineStyle; }
            set
            {
                _gridLineStyle = value;
                ApplyGridLineSettings();
            }
        }

        private void ApplyGridLineSettings()
        {
            if (_gridLineStyle == NativeGridLineStyle.None || _gridLines == NativeGridLines.None ||
                _gridLineStyle == NativeGridLineStyle.Dotted)
            {
                CellBorderStyle = DataGridViewCellBorderStyle.None;
                Invalidate();
                return;
            }

            if (_gridLines == NativeGridLines.Horizontal)
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            else if (_gridLines == NativeGridLines.Vertical)
                CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            else
                CellBorderStyle = DataGridViewCellBorderStyle.Single;

            Invalidate();
        }

        private void OnCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (_gridLineStyle != NativeGridLineStyle.Dotted || _gridLines == NativeGridLines.None ||
                e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);
            using (var pen = new Pen(GridColor))
            {
                pen.DashStyle = DashStyle.Dot;
                if (_gridLines == NativeGridLines.Default || _gridLines == NativeGridLines.Horizontal ||
                    _gridLines == NativeGridLines.Both)
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                if (_gridLines == NativeGridLines.Default || _gridLines == NativeGridLines.Vertical ||
                    _gridLines == NativeGridLines.Both)
                    e.Graphics.DrawLine(pen, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
            }
            e.Handled = true;
        }

        public bool RecordNavigator
        {
            get { return _recordNavigator; }
            set
            {
                if (_recordNavigator == value)
                    return;
                _recordNavigator = value;
                var handler = RecordNavigatorChanged;
                if (handler != null)
                    handler(this, EventArgs.Empty);
            }
        }

        public int RecordCount
        {
            get { return GetVisibleRecordRows().Count; }
        }

        public int CurrentRecordNumber
        {
            get
            {
                if (CurrentCell == null)
                    return 0;
                var recordNumber = 0;
                foreach (DataGridViewRow row in Rows)
                {
                    if (row.Visible && IsRecordRow(row))
                        recordNumber++;
                    if (row.Index == CurrentCell.RowIndex)
                        return recordNumber;
                }
                return recordNumber;
            }
        }

        public void MoveToFirstRecord()
        {
            MoveToRecord(0);
        }

        public void MoveToPreviousRecord()
        {
            var records = GetVisibleRecordRows();
            var currentIndex = FindCurrentRecordIndex(records);
            if (records.Count > 0)
                MoveToRecord(currentIndex <= 0 ? 0 : currentIndex - 1);
        }

        public void MoveToNextRecord()
        {
            var records = GetVisibleRecordRows();
            var currentIndex = FindCurrentRecordIndex(records);
            if (records.Count > 0)
                MoveToRecord(currentIndex < 0 ? 0 : Math.Min(records.Count - 1, currentIndex + 1));
        }

        public void MoveToLastRecord()
        {
            var records = GetVisibleRecordRows();
            if (records.Count > 0)
                MoveToRecord(records.Count - 1);
        }

        public bool GroupByBoxVisible
        {
            get { return _groupByBoxVisible; }
            set
            {
                if (_groupByBoxVisible == value)
                    return;
                _groupByBoxVisible = value;
                var handler = GroupByBoxVisibleChanged;
                if (handler != null)
                    handler(this, EventArgs.Empty);
            }
        }

        public string FilterText
        {
            get { return _filterText; }
            set
            {
                value = value ?? string.Empty;
                if (string.Equals(_filterText, value, StringComparison.Ordinal))
                    return;
                _filterText = value;
                ApplyView();
            }
        }

        public string GroupByColumnName
        {
            get { return _groupByColumnName; }
            set
            {
                value = value ?? string.Empty;
                if (string.Equals(_groupByColumnName, value, StringComparison.Ordinal))
                    return;
                if (!string.IsNullOrEmpty(_groupByColumnName) && Columns.Contains(_groupByColumnName))
                    Columns[_groupByColumnName].Visible = true;
                _groupByColumnName = value;
                _collapsedGroups.Clear();
                ApplyView();
                NotifyGroupsChanged();
            }
        }

        public bool AlternatingColors
        {
            get { return AlternatingRowsDefaultCellStyle.BackColor != Color.Empty; }
            set { AlternatingRowsDefaultCellStyle.BackColor = value ? SystemColors.ControlLight : Color.Empty; }
        }

        public NativeInheritableBoolean RowHeaders
        {
            get { return RowHeadersVisible ? NativeInheritableBoolean.True : NativeInheritableBoolean.False; }
            set { RowHeadersVisible = value == NativeInheritableBoolean.True; }
        }

        public NativeVisualStyle VisualStyle
        {
            get { return _visualStyle; }
            set
            {
                _visualStyle = value;
                ApplyVisualSettings();
            }
        }

        public NativeThemedArea ThemedAreas
        {
            get { return _themedAreas; }
            set
            {
                _themedAreas = value;
                ApplyVisualSettings();
            }
        }

        private void ApplyVisualSettings()
        {
            EnableHeadersVisualStyles = _themedAreas == NativeThemedArea.All &&
                                        _visualStyle != NativeVisualStyle.Office2003;
            ColumnHeadersDefaultCellStyle.BackColor = _visualStyle == NativeVisualStyle.Office2003
                ? SystemColors.Control
                : SystemColors.ControlLight;
        }

        public void SetDataBinding(object dataSource, string dataMember)
        {
            var enumerable = dataSource as IEnumerable;
            if (enumerable == null)
            {
                _sourceItems = null;
                _itemType = null;
                Columns.Clear();
                Rows.Clear();
                NotifyCurrentRecordChanged();
                return;
            }

            var items = new ArrayList();
            foreach (var item in enumerable)
                if (item != null)
                    items.Add(item);

            _sourceItems = items;
            var newType = items.Count > 0 ? items[0].GetType() : GetListItemType(dataSource);
            if (_itemType != newType || Columns.Count == 0)
            {
                _itemType = newType;
                CreateColumns();
            }
            ApplyView();
        }

        public void RetrieveStructure()
        {
            if (_itemType != null)
                CreateColumns();
            ApplyView();
        }

        public string[] GetGroupableColumnNames()
        {
            var names = new List<string>();
            foreach (DataGridViewColumn column in Columns)
                if (!(column is DataGridViewImageColumn) && !string.IsNullOrEmpty(column.Name))
                    names.Add(column.Name);
            return names.ToArray();
        }

        public void ExpandGroups()
        {
            if (_collapsedGroups.Count == 0)
                return;
            _collapsedGroups.Clear();
            ApplyView();
        }

        public void CollapseGroups()
        {
            if (string.IsNullOrEmpty(_groupByColumnName) || _sourceItems == null)
                return;

            _collapsedGroups.Clear();
            foreach (var item in GetFilteredItems())
                _collapsedGroups.Add(GetGroupKey(item, _groupByColumnName));
            ApplyView();
        }

        internal void NotifyGroupsChanged()
        {
            var handler = GroupsChanged;
            if (handler != null)
                handler(this, new NativeGroupsChangedEventArgs());
        }

        internal object GetPropertyValue(object item, string propertyName)
        {
            if (item == null || string.IsNullOrEmpty(propertyName))
                return null;
            var property = TypeDescriptor.GetProperties(item)[propertyName];
            return property == null ? null : property.GetValue(item);
        }

        internal string GetGroupCaptionColumnName()
        {
            foreach (DataGridViewColumn column in Columns)
                if (column.Visible && !(column is DataGridViewImageColumn) &&
                    !string.Equals(column.Name, _groupByColumnName, StringComparison.Ordinal))
                    return column.Name;
            foreach (DataGridViewColumn column in Columns)
                if (!(column is DataGridViewImageColumn) &&
                    !string.Equals(column.Name, _groupByColumnName, StringComparison.Ordinal))
                    return column.Name;
            return Columns.Count > 0 ? Columns[0].Name : null;
        }

        private static Type GetListItemType(object dataSource)
        {
            if (dataSource == null)
                return null;
            var type = dataSource.GetType();
            if (type.IsArray)
                return type.GetElementType();
            if (type.IsGenericType)
                return type.GetGenericArguments()[0];
            return null;
        }

        private void CreateColumns()
        {
            Columns.Clear();
            if (_itemType == null)
                return;

            var properties = TypeDescriptor.GetProperties(_itemType);
            foreach (PropertyDescriptor property in properties)
            {
                var browsable = property.Attributes[typeof(BrowsableAttribute)] as BrowsableAttribute;
                if (browsable != null && !browsable.Browsable)
                    continue;

                DataGridViewColumn column;
                if (string.Equals(property.Name, "LType", StringComparison.OrdinalIgnoreCase))
                {
                    column = new DataGridViewImageColumn
                    {
                        Name = property.Name,
                        HeaderText = string.Empty,
                        DataPropertyName = string.Empty,
                        ImageLayout = DataGridViewImageCellLayout.Normal,
                        Width = 24,
                        SortMode = DataGridViewColumnSortMode.Programmatic
                    };
                }
                else
                {
                    column = new DataGridViewTextBoxColumn
                    {
                        Name = property.Name,
                        HeaderText = string.IsNullOrEmpty(property.DisplayName) ? property.Name : property.DisplayName,
                        DataPropertyName = property.Name,
                        SortMode = DataGridViewColumnSortMode.Programmatic
                    };
                }
                column.ReadOnly = true;
                Columns.Add(column);
            }
        }

        private void ApplyView()
        {
            if (_sourceItems == null || _itemType == null || Columns.Count == 0)
            {
                Rows.Clear();
                return;
            }

            var filtered = GetFilteredItems();
            Rows.Clear();

            if (!string.IsNullOrEmpty(_groupByColumnName) && Columns.Contains(_groupByColumnName))
            {
                var groups = new SortedDictionary<string, List<object>>(StringComparer.CurrentCultureIgnoreCase);
                foreach (var item in filtered)
                {
                    var key = GetGroupKey(item, _groupByColumnName);
                    if (!groups.ContainsKey(key))
                        groups.Add(key, new List<object>());
                    groups[key].Add(item);
                }

                foreach (var pair in groups)
                {
                    SortItems(pair.Value);
                    AddGroupHeader(pair.Key, pair.Value.Count);
                    if (!_collapsedGroups.Contains(pair.Key))
                        foreach (var item in pair.Value)
                            AddDataRow(item);
                }
            }
            else
            {
                SortItems(filtered);
                foreach (var item in filtered)
                    AddDataRow(item);
            }

            Invalidate();
            NotifyCurrentRecordChanged();
        }

        private List<DataGridViewRow> GetVisibleRecordRows()
        {
            var records = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in Rows)
                if (row.Visible && IsRecordRow(row))
                    records.Add(row);
            return records;
        }

        private static bool IsRecordRow(DataGridViewRow row)
        {
            return row != null && row.Tag != null && !(row.Tag is NativeGroupHeader);
        }

        private int FindCurrentRecordIndex(List<DataGridViewRow> records)
        {
            if (CurrentCell == null)
                return -1;
            for (var i = 0; i < records.Count; i++)
                if (records[i].Index == CurrentCell.RowIndex)
                    return i;
            return -1;
        }

        private void MoveToRecord(int recordIndex)
        {
            var records = GetVisibleRecordRows();
            if (recordIndex < 0 || recordIndex >= records.Count)
                return;

            var row = records[recordIndex];
            for (var columnIndex = 0; columnIndex < Columns.Count; columnIndex++)
            {
                if (!Columns[columnIndex].Visible)
                    continue;
                CurrentCell = row.Cells[columnIndex];
                row.Selected = true;
                if (row.Index >= 0 && row.Index < Rows.Count)
                    FirstDisplayedScrollingRowIndex = row.Index;
                break;
            }
            NotifyCurrentRecordChanged();
        }

        private void NotifyCurrentRecordChanged()
        {
            var handler = CurrentRecordChanged;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        protected override void OnCurrentCellChanged(EventArgs e)
        {
            base.OnCurrentCellChanged(e);
            NotifyCurrentRecordChanged();
        }

        private List<object> GetFilteredItems()
        {
            var result = new List<object>();
            if (_sourceItems == null)
                return result;

            foreach (var item in _sourceItems)
            {
                if (item == null)
                    continue;
                if (!string.IsNullOrWhiteSpace(_filterText) && !MatchesFilter(item, _filterText))
                    continue;
                result.Add(item);
            }
            return result;
        }

        private static bool MatchesFilter(object item, string filter)
        {
            var properties = TypeDescriptor.GetProperties(item);
            foreach (PropertyDescriptor property in properties)
            {
                var browsable = property.Attributes[typeof(BrowsableAttribute)] as BrowsableAttribute;
                if (browsable != null && !browsable.Browsable)
                    continue;
                var value = property.GetValue(item);
                if (value != null && Convert.ToString(value).IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private void SortItems(List<object> items)
        {
            if (string.IsNullOrEmpty(_sortColumnName))
                return;
            items.Sort(delegate(object left, object right)
            {
                var comparison = CompareValues(GetPropertyValue(left, _sortColumnName), GetPropertyValue(right, _sortColumnName));
                return _sortDirection == ListSortDirection.Ascending ? comparison : -comparison;
            });
        }

        private static int CompareValues(object left, object right)
        {
            if (ReferenceEquals(left, right))
                return 0;
            if (left == null)
                return -1;
            if (right == null)
                return 1;
            var comparable = left as IComparable;
            if (comparable != null && left.GetType() == right.GetType())
                return comparable.CompareTo(right);
            return StringComparer.CurrentCultureIgnoreCase.Compare(Convert.ToString(left), Convert.ToString(right));
        }

        private static string GetGroupKey(object item, string columnName)
        {
            var property = TypeDescriptor.GetProperties(item)[columnName];
            var value = property == null ? null : property.GetValue(item);
            return value == null ? string.Empty : Convert.ToString(value);
        }

        private void AddGroupHeader(string groupKey, int childCount)
        {
            var values = new object[Columns.Count];
            var captionColumn = GetGroupCaptionColumnName();
            if (!string.IsNullOrEmpty(captionColumn) && Columns.Contains(captionColumn))
                values[Columns[captionColumn].Index] = groupKey.Length == 0 ? "(Blank)" : groupKey;
            var rowIndex = Rows.Add(values);
            var row = Rows[rowIndex];
            row.Tag = new NativeGroupHeader(groupKey, childCount);
            row.ReadOnly = true;
            row.Height = Math.Max(row.Height, 22);
            row.DefaultCellStyle.BackColor = SystemColors.ControlLight;
            row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
            row.DefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
            NotifyFormattingRow(row);
        }

        private void AddDataRow(object item)
        {
            var values = new object[Columns.Count];
            foreach (DataGridViewColumn column in Columns)
            {
                if (column is DataGridViewImageColumn)
                    continue;
                values[column.Index] = GetPropertyValue(item, column.DataPropertyName);
            }

            var rowIndex = Rows.Add(values);
            var row = Rows[rowIndex];
            row.Tag = item;
            NotifyFormattingRow(row);
        }

        private void NotifyFormattingRow(DataGridViewRow row)
        {
            var handler = FormattingRow;
            if (handler != null)
                handler(this, new NativeRowLoadEventArgs(new NativeGridRow(this, row)));
        }

        private void OnColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= Columns.Count || Columns[e.ColumnIndex] is DataGridViewImageColumn)
                return;

            var column = Columns[e.ColumnIndex];
            if (string.Equals(_sortColumnName, column.Name, StringComparison.Ordinal))
                _sortDirection = _sortDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            else
            {
                _sortColumnName = column.Name;
                _sortDirection = ListSortDirection.Ascending;
            }

            foreach (DataGridViewColumn item in Columns)
                item.HeaderCell.SortGlyphDirection = SortOrder.None;
            column.HeaderCell.SortGlyphDirection = _sortDirection == ListSortDirection.Ascending ? SortOrder.Ascending : SortOrder.Descending;
            ApplyView();
        }

        private void OnCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= Rows.Count)
                return;
            var group = Rows[e.RowIndex].Tag as NativeGroupHeader;
            if (group == null)
                return;

            if (_collapsedGroups.Contains(group.Key))
                _collapsedGroups.Remove(group.Key);
            else
                _collapsedGroups.Add(group.Key);
            ApplyView();
        }

        internal sealed class NativeGroupHeader
        {
            public string Key { get; private set; }
            public int Count { get; private set; }
            public NativeGroupHeader(string key, int count) { Key = key; Count = count; }
        }
    }

    internal sealed class NativeLogGridExporter
    {
        public NativeLogGrid Grid { get; set; }

        public void Export(Stream stream)
        {
            if (Grid == null)
                throw new InvalidOperationException("No log grid is attached to the exporter.");

            var builder = new StringBuilder();
            builder.Append("<html><head><meta charset=\"utf-8\"></head><body><table border=\"1\"><thead><tr>");
            foreach (DataGridViewColumn column in Grid.Columns)
            {
                if (column.Visible)
                    builder.Append("<th>").Append(Escape(column.HeaderText)).Append("</th>");
            }
            builder.Append("</tr></thead><tbody>");

            foreach (DataGridViewRow row in Grid.Rows)
            {
                if (row.IsNewRow || !row.Visible)
                    continue;
                builder.Append("<tr>");
                foreach (DataGridViewColumn column in Grid.Columns)
                {
                    if (!column.Visible)
                        continue;
                    object value = row.Cells[column.Index].FormattedValue;
                    if (string.Equals(column.Name, "LType", StringComparison.OrdinalIgnoreCase) &&
                        row.Tag != null && !(row.Tag is NativeLogGrid.NativeGroupHeader))
                        value = Grid.GetPropertyValue(row.Tag, "LType");
                    builder.Append("<td>").Append(Escape(value == null ? string.Empty : Convert.ToString(value))).Append("</td>");
                }
                builder.Append("</tr>");
            }

            builder.Append("</tbody></table></body></html>");
            var bytes = Encoding.UTF8.GetBytes(builder.ToString());
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush();
        }

        private static string Escape(string value)
        {
            return SecurityElement.Escape(value ?? string.Empty) ?? string.Empty;
        }
    }

    internal sealed class NativeGridRootTable
    {
        private readonly NativeLogGrid _grid;
        internal NativeGridRootTable(NativeLogGrid grid) { _grid = grid; }
        public NativeGridColumnCollection Columns { get { return new NativeGridColumnCollection(_grid); } }
        public NativeGridGroupCollection Groups { get { return new NativeGridGroupCollection(_grid); } }
    }

    internal sealed class NativeGridColumnCollection
    {
        private readonly NativeLogGrid _grid;
        internal NativeGridColumnCollection(NativeLogGrid grid) { _grid = grid; }
        public int Count { get { return _grid.Columns.Count; } }
        public NativeGridColumn this[int index] { get { return index >= 0 && index < Count ? new NativeGridColumn(_grid, _grid.Columns[index]) : null; } }
        public NativeGridColumn this[string name]
        {
            get
            {
                var column = _grid.Columns[name];
                return column == null ? null : new NativeGridColumn(_grid, column);
            }
        }
    }

    internal sealed class NativeGridColumn
    {
        private readonly NativeLogGrid _grid;
        private readonly DataGridViewColumn _column;
        internal NativeGridColumn(NativeLogGrid grid, DataGridViewColumn column) { _grid = grid; _column = column; }
        public bool Visible { get { return _column.Visible; } set { _column.Visible = value; } }
        public int Width { get { return _column.Width; } set { _column.Width = value; } }
        public bool AllowSize { get { return _column.Resizable != DataGridViewTriState.False; } set { _column.Resizable = value ? DataGridViewTriState.True : DataGridViewTriState.False; } }
        public string Caption { get { return _column.HeaderText; } set { _column.HeaderText = value; } }
        public NativeColumnType ColumnType
        {
            get { return _column is DataGridViewImageColumn ? NativeColumnType.Image : NativeColumnType.Text; }
            set
            {
                if (value != NativeColumnType.Image || _column is DataGridViewImageColumn)
                    return;
                var index = _column.Index;
                var imageColumn = new DataGridViewImageColumn();
                imageColumn.Name = _column.Name;
                imageColumn.DataPropertyName = string.Empty;
                imageColumn.HeaderText = _column.HeaderText;
                imageColumn.Width = _column.Width;
                imageColumn.Visible = _column.Visible;
                imageColumn.Resizable = _column.Resizable;
                imageColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
                _grid.Columns.Remove(_column);
                _grid.Columns.Insert(index, imageColumn);
                foreach (DataGridViewRow row in _grid.Rows)
                {
                    if (row.Tag == null || row.Tag is NativeLogGrid.NativeGroupHeader)
                        continue;
                    var type = Convert.ToString(_grid.GetPropertyValue(row.Tag, "LType"));
                    var key = type + ".ico";
                    if (_grid.ImageList != null && _grid.ImageList.Images.ContainsKey(key))
                        row.Cells[index].Value = _grid.ImageList.Images[key];
                }
            }
        }
    }

    internal sealed class NativeGridGroupCollection : List<NativeGridGroup>
    {
        internal NativeGridGroupCollection(NativeLogGrid grid)
        {
            if (!string.IsNullOrEmpty(grid.GroupByColumnName))
            {
                var column = grid.Columns[grid.GroupByColumnName];
                if (column != null)
                    Add(new NativeGridGroup { Column = new NativeGridColumn(grid, column) });
            }
        }
    }

    internal sealed class NativeGridGroup
    {
        public NativeGridColumn Column { get; set; }
    }

    internal sealed class NativeGridSelectedItemCollection
    {
        private readonly NativeLogGrid _grid;
        internal NativeGridSelectedItemCollection(NativeLogGrid grid) { _grid = grid; }
        public int Count
        {
            get
            {
                var count = 0;
                foreach (DataGridViewRow row in _grid.SelectedRows)
                    if (row.Tag != null && !(row.Tag is NativeLogGrid.NativeGroupHeader))
                        count++;
                return count;
            }
        }
        public NativeGridSelectedItem this[int index]
        {
            get
            {
                if (index < 0)
                    return null;
                var current = 0;
                foreach (DataGridViewRow row in _grid.SelectedRows)
                {
                    if (row.Tag == null || row.Tag is NativeLogGrid.NativeGroupHeader)
                        continue;
                    if (current++ == index)
                        return new NativeGridSelectedItem(row);
                }
                return null;
            }
        }
    }

    internal sealed class NativeGridSelectedItem
    {
        private readonly DataGridViewRow _row;
        internal NativeGridSelectedItem(DataGridViewRow row) { _row = row; }
        public NativeGridSelectedRow GetRow() { return new NativeGridSelectedRow(_row); }
    }

    internal sealed class NativeGridSelectedRow
    {
        private readonly DataGridViewRow _row;
        internal NativeGridSelectedRow(DataGridViewRow row) { _row = row; }
        public object DataRow { get { return _row.Tag is NativeLogGrid.NativeGroupHeader ? null : _row.Tag; } }
    }

    internal sealed class NativeGridRow
    {
        private readonly NativeLogGrid _grid;
        private readonly DataGridViewRow _row;
        internal NativeGridRow(NativeLogGrid grid, DataGridViewRow row) { _grid = grid; _row = row; }
        public NativeRowType RowType { get { return _row.Tag is NativeLogGrid.NativeGroupHeader ? NativeRowType.GroupHeader : NativeRowType.Record; } }
        public NativeGridCellCollection Cells { get { return new NativeGridCellCollection(_grid, _row); } }
        public string GroupCaption
        {
            get
            {
                var name = _grid.GetGroupCaptionColumnName();
                return name != null && _row.Cells[name] != null ? Convert.ToString(_row.Cells[name].Value) : string.Empty;
            }
            set
            {
                var name = _grid.GetGroupCaptionColumnName();
                if (name != null && _row.Cells[name] != null)
                    _row.Cells[name].Value = value;
            }
        }
        public int Children
        {
            get
            {
                var group = _row.Tag as NativeLogGrid.NativeGroupHeader;
                return group == null ? 0 : group.Count;
            }
        }
    }

    internal sealed class NativeGridCellCollection
    {
        private readonly NativeLogGrid _grid;
        private readonly DataGridViewRow _row;
        internal NativeGridCellCollection(NativeLogGrid grid, DataGridViewRow row) { _grid = grid; _row = row; }
        public NativeGridCell this[string name]
        {
            get
            {
                var cell = _row.Cells[name];
                return cell == null ? null : new NativeGridCell(_grid, _row, cell);
            }
        }
    }

    internal sealed class NativeGridCell
    {
        private readonly NativeLogGrid _grid;
        private readonly DataGridViewRow _row;
        private readonly DataGridViewCell _cell;
        internal NativeGridCell(NativeLogGrid grid, DataGridViewRow row, DataGridViewCell cell) { _grid = grid; _row = row; _cell = cell; }
        public string Text
        {
            get
            {
                if (string.Equals(_cell.OwningColumn.Name, "LType", StringComparison.OrdinalIgnoreCase) && _row.Tag != null)
                    return Convert.ToString(_grid.GetPropertyValue(_row.Tag, "LType"));
                return Convert.ToString(_cell.FormattedValue);
            }
        }
        public string ImageKey
        {
            set
            {
                if (_grid.ImageList != null && _grid.ImageList.Images.ContainsKey(value))
                    _cell.Value = _grid.ImageList.Images[value];
            }
        }
    }

    internal sealed class NativeRowLoadEventArgs : EventArgs
    {
        public NativeGridRow Row { get; private set; }
        internal NativeRowLoadEventArgs(NativeGridRow row) { Row = row; }
    }

    internal sealed class NativeGroupsChangedEventArgs : EventArgs { }
}
