using System;
using System.Collections.Generic;
using System.Drawing;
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
        private bool _formatting;

        public NativeLogGrid()
        {
            _rootTable = new NativeGridRootTable(this);
            AutoGenerateColumns = true;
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
            CellFormatting += OnCellFormatting;
        }

        public event EventHandler<NativeRowLoadEventArgs> FormattingRow;
        public event EventHandler<NativeGroupsChangedEventArgs> GroupsChanged;

        public ImageList ImageList
        {
            get { return _imageList; }
            set { _imageList = value; }
        }

        public NativeGridRootTable RootTable
        {
            get { return DataSource == null ? null : _rootTable; }
        }

        public NativeGridSelectedItemCollection SelectedItems
        {
            get { return new NativeGridSelectedItemCollection(this); }
        }

        public NativeGridLines GridLines
        {
            get { return NativeGridLines.Default; }
            set
            {
                if (value == NativeGridLines.None) CellBorderStyle = DataGridViewCellBorderStyle.None;
                else if (value == NativeGridLines.Horizontal) CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                else if (value == NativeGridLines.Vertical) CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
                else CellBorderStyle = DataGridViewCellBorderStyle.Single;
            }
        }

        public NativeGridLineStyle GridLineStyle
        {
            get { return NativeGridLineStyle.Default; }
            set
            {
                if (value == NativeGridLineStyle.None) CellBorderStyle = DataGridViewCellBorderStyle.None;
                else CellBorderStyle = DataGridViewCellBorderStyle.Single;
            }
        }

        public bool RecordNavigator { get; set; }
        public bool GroupByBoxVisible { get; set; }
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
            get { return NativeVisualStyle.Standard; }
            set
            {
                EnableHeadersVisualStyles = value != NativeVisualStyle.Office2003;
                ColumnHeadersDefaultCellStyle.BackColor = value == NativeVisualStyle.Office2003 ? SystemColors.Control : SystemColors.ControlLight;
            }
        }

        public NativeThemedArea ThemedAreas
        {
            get { return NativeThemedArea.None; }
            set { EnableHeadersVisualStyles = value == NativeThemedArea.All; }
        }

        public void SetDataBinding(object dataSource, string dataMember)
        {
            DataSource = dataSource;
        }

        public void RetrieveStructure()
        {
            AutoGenerateColumns = true;
            Invalidate();
        }

        public void ExpandGroups()
        {
            foreach (DataGridViewRow row in Rows)
                row.Visible = true;
        }

        public void CollapseGroups()
        {
            // Native DataGridView has no implicit group rows. Grouping is represented by
            // the column group collection when a group is selected by the user.
        }

        internal void NotifyGroupsChanged()
        {
            var handler = GroupsChanged;
            if (handler != null)
                handler(this, new NativeGroupsChangedEventArgs());
        }

        private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_formatting || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var column = Columns[e.ColumnIndex];
            if (string.Equals(column.DataPropertyName, "LType", StringComparison.OrdinalIgnoreCase) &&
                _imageList != null && e.Value != null)
            {
                var imageKey = Convert.ToString(e.Value) + ".ico";
                if (_imageList.Images.ContainsKey(imageKey))
                {
                    e.Value = _imageList.Images[imageKey];
                    e.FormattingApplied = true;
                }
            }

            var rowHandler = FormattingRow;
            if (rowHandler != null && !_formatting)
            {
                _formatting = true;
                try
                {
                    rowHandler(this, new NativeRowLoadEventArgs(new NativeGridRow(this, Rows[e.RowIndex])));
                }
                finally
                {
                    _formatting = false;
                }
            }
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
                    var value = row.Cells[column.Index].FormattedValue;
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
                imageColumn.DataPropertyName = _column.DataPropertyName;
                imageColumn.HeaderText = _column.HeaderText;
                imageColumn.Width = _column.Width;
                imageColumn.Visible = _column.Visible;
                imageColumn.Resizable = _column.Resizable;
                _grid.Columns.Remove(_column);
                _grid.Columns.Insert(index, imageColumn);
            }
        }
    }

    internal sealed class NativeGridGroupCollection : List<NativeGridGroup>
    {
        internal NativeGridGroupCollection(NativeLogGrid grid) { }
    }

    internal sealed class NativeGridGroup
    {
        public NativeGridColumn Column { get; set; }
    }

    internal sealed class NativeGridSelectedItemCollection
    {
        private readonly NativeLogGrid _grid;
        internal NativeGridSelectedItemCollection(NativeLogGrid grid) { _grid = grid; }
        public int Count { get { return _grid.SelectedRows.Count; } }
        public NativeGridSelectedItem this[int index]
        {
            get { return index >= 0 && index < Count ? new NativeGridSelectedItem(_grid.SelectedRows[index]) : null; }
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
        public object DataRow { get { return _row.DataBoundItem; } }
    }

    internal sealed class NativeGridRow
    {
        private readonly NativeLogGrid _grid;
        private readonly DataGridViewRow _row;
        internal NativeGridRow(NativeLogGrid grid, DataGridViewRow row) { _grid = grid; _row = row; }
        public NativeRowType RowType { get { return NativeRowType.Record; } }
        public NativeGridCellCollection Cells { get { return new NativeGridCellCollection(_grid, _row); } }
        public string GroupCaption { get; set; }
        public int Children { get { return 0; } }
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
                return cell == null ? null : new NativeGridCell(_grid, cell);
            }
        }
    }

    internal sealed class NativeGridCell
    {
        private readonly NativeLogGrid _grid;
        private readonly DataGridViewCell _cell;
        internal NativeGridCell(NativeLogGrid grid, DataGridViewCell cell) { _grid = grid; _cell = cell; }
        public string Text { get { return Convert.ToString(_cell.FormattedValue); } }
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
