using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    /// <summary>
    /// A treeview with inbuilt drag-drop support and custom cursor/icon dragging.
    /// </summary>
    [
        ToolboxBitmap(typeof (TreeViewDragDrop), "Sloppycode.UI.DragDropTreeView.bmp"),
        Description("A treeview with inbuilt drag-drop support and custom cursor/icon dragging.")
    ]
    public class TreeViewDragDrop : TreeView
    {
        #region Win32 api import, events

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int wMsg, IntPtr wParam, int lParam);

        /// <summary>
        /// Occurs when an item is starting to be dragged. This
        /// event can be used to cancel dragging of particular items.
        /// </summary>
        [
            Description(
                "Occurs when an item is starting to be dragged. This event can be used to cancel dragging of particular items."
                ),
        ]
        public event DragItemEventHandler DragStart;

        /// <summary>
        /// Occurs when an item is dragged and dropped onto another.
        /// </summary>
        [
            Description("Occurs when an item is dragged and dropped onto another."),
        ]
        public event DragCompleteEventHandler DragComplete;

        public event DragCompleteEventHandler BeforeDragComplete;

        /// <summary>
        /// Occurs when an item is dragged, and the drag is cancelled.
        /// </summary>
        [
            Description("Occurs when an item is dragged, and the drag is cancelled."),
        ]
        public event DragItemEventHandler DragCancel;

        #endregion

        #region Public properties

        /// <summary>
        /// The imagelist control from which DragImage icons are taken.
        /// </summary>
        [
            Description("The imagelist control from which DragImage icons are taken."),
            Category("Drag and drop")
        ]
        public ImageList DragImageList
        {
            get { return _formDrag.imageList1; }
            set
            {
                if (value == _formDrag.imageList1)
                {
                    return;
                }

                _formDrag.imageList1 = value;

                // Change the picture box to use this image
                if (_formDrag.imageList1.Images.Count > 0 && _formDrag.imageList1.Images[_dragImageIndex] != null)
                {
                    _formDrag.pictureBox1.Image = _formDrag.imageList1.Images[_dragImageIndex];
                    _formDrag.Height = _formDrag.pictureBox1.Image.Height;
                }

                if (!base.IsHandleCreated)
                {
                    return;
                }
                SendMessage((IntPtr) 4361, 0, ((value == null) ? IntPtr.Zero : value.Handle), 0);
            }
        }

        /// <summary>
        /// The default image index for the DragImage icon.
        /// </summary>
        [
            Description("The default image index for the DragImage icon."),
            Category("Drag and drop"),
            TypeConverter(typeof (ImageIndexConverter)),
            Editor("System.Windows.Forms.Design.ImageIndexEditor", typeof (UITypeEditor))
        ]
        public int DragImageIndex
        {
            get
            {
                if (_formDrag.imageList1 == null)
                {
                    return -1;
                }

                if (_dragImageIndex >= _formDrag.imageList1.Images.Count)
                {
                    return Math.Max(0, (_formDrag.imageList1.Images.Count - 1));
                }
                else

                    return _dragImageIndex;
            }
            set
            {
                // Change the picture box to use this image
                if (_formDrag.imageList1.Images.Count > 0 && _formDrag.imageList1.Images[value] != null)
                {
                    _formDrag.pictureBox1.Image = _formDrag.imageList1.Images[value];
                    _formDrag.Size = new Size(_formDrag.Width, _formDrag.pictureBox1.Image.Height);
                    _formDrag.labelText.Size = new Size(_formDrag.labelText.Width, _formDrag.pictureBox1.Image.Height);
                }

                _dragImageIndex = value;
            }
        }

        /// <summary>
        /// The custom cursor to use when dragging an item, if DragCursor is set to Custom.
        /// </summary>
        [
            Description("The custom cursor to use when dragging an item, if DragCursor is set to Custom."),
            Category("Drag and drop")
        ]
        public Cursor DragCursor
        {
            get { return _dragCursor; }
            set
            {
                if (value == _dragCursor)
                {
                    return;
                }

                _dragCursor = value;
                if (!base.IsHandleCreated)
                {
                    return;
                }
            }
        }

        /// <summary>
        /// The cursor type to use when dragging - None uses the default drag and drop cursor, DragIcon uses an icon and label, Custom uses a custom cursor.
        /// </summary>
        [
            Description(
                "The cursor type to use when dragging - None uses the default drag and drop cursor, DragIcon uses an icon and label, Custom uses a custom cursor."
                ),
            Category("Drag and drop")
        ]
        public DragCursorType DragCursorType
        {
            get { return _dragCursorType; }
            set { _dragCursorType = value; }
        }

        /// <summary>
        /// Sets the font for the dragged node (shown as ghosted text/icon).
        /// </summary>
        [
            Description("Sets the font for the dragged node (shown as ghosted text/icon)."),
            Category("Drag and drop")
        ]
        public Font DragNodeFont
        {
            get { return _formDrag.labelText.Font; }
            set
            {
                _formDrag.labelText.Font = value;

                // Set the drag form height to the font height
                _formDrag.Size = new Size(_formDrag.Width, (int) _formDrag.labelText.Font.GetHeight());
                _formDrag.labelText.Size =
                    new Size(_formDrag.labelText.Width, (int) _formDrag.labelText.Font.GetHeight());
            }
        }

        /// <summary>
        /// Sets the opacity for the dragged node (shown as ghosted text/icon).
        /// </summary>
        [
            Description("Sets the opacity for the dragged node (shown as ghosted text/icon)."),
            Category("Drag and drop"),
            TypeConverter(typeof (OpacityConverter))
        ]
        public double DragNodeOpacity
        {
            get { return _formDrag.Opacity; }
            set { _formDrag.Opacity = value; }
        }

        /// <summary>
        /// The background colour of the node being dragged over.
        /// </summary>
        [
            Description("The background colour of the node being dragged over."),
            Category("Drag and drop")
        ]
        public Color DragOverNodeBackColor
        {
            get { return _dragOverNodeBackColor; }
            set { _dragOverNodeBackColor = value; }
        }

        /// <summary>
        /// The foreground colour of the node being dragged over.
        /// </summary>
        [
            Description("The foreground colour of the node being dragged over."),
            Category("Drag and drop")
        ]
        public Color DragOverNodeForeColor
        {
            get { return _dragOverNodeForeColor; }
            set { _dragOverNodeForeColor = value; }
        }

        /// <summary>
        /// The drag mode (move,copy etc.)
        /// </summary>
        [
            Description("The drag mode (move,copy etc.)"),
            Category("Drag and drop")
        ]
        public DragDropEffects DragMode
        {
            get { return _dragMode; }
            set { _dragMode = value; }
        }

        #endregion

        #region Private members

        private Cursor _dragCursor = null;
        private DragCursorType _dragCursorType;
        private int _dragImageIndex;
        private DragDropEffects _dragMode = DragDropEffects.Move;
        private Color _dragOverNodeBackColor = SystemColors.Highlight;
        private Color _dragOverNodeForeColor = SystemColors.HighlightText;
        private FormDrag _formDrag = new FormDrag();
        private TreeNode _previousNode;
        private TreeNode _selectedNode;

        #endregion

        #region Constructor

        public TreeViewDragDrop()
        {
            base.SetStyle(ControlStyles.DoubleBuffer, true);
            AllowDrop = true;

            // Set the drag form to have ambient properties
            _formDrag.labelText.Font = Font;
//			this._formDrag.BackColor = this.BackColor;

            // Custom cursor handling
            if (_dragCursorType == DragCursorType.Custom && _dragCursor != null)
            {
                DragCursor = _dragCursor;
            }

            _formDrag.Visible = false;

//			this._formDrag.Show();
        }

        #endregion

        #region Over-ridden methods

        private bool isDragComplete = true;
        public TreeNode OverDragDataNode;
        public TreeNode OverDragTargetNode;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="m"></param>
        protected override void WndProc(ref Message m)
        {
            //System.Diagnostics.Debug.WriteLine(m);
            // Stop erase background message
            if (m.Msg == (int) 0x0014)
            {
                m.Msg = (int) 0x0000; // Set to null
            }

            base.WndProc(ref m);
        }

        /// <summary>
        /// Raises GiveFeedback event.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnGiveFeedback(GiveFeedbackEventArgs e)
        {
            if (e.Effect == _dragMode)
            {
                e.UseDefaultCursors = false;

                if (_dragCursorType == DragCursorType.Custom && _dragCursor != null)
                {
                    // Custom cursor
                    Cursor = _dragCursor;
                }
                else if (_dragCursorType == DragCursorType.DragIcon)
                {
                    // This removes the default drag + drop cursor
                    Cursor = Cursors.Default;
                }
                else
                {
                    e.UseDefaultCursors = true;
                }
            }
            else
            {
                e.UseDefaultCursors = true;
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Raises ItemDrag event.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnItemDrag(ItemDragEventArgs e)
        {
            _selectedNode = (TreeNode) e.Item;

            // Call dragstart event
            if (DragStart != null)
            {
                DragItemEventArgs ea = new DragItemEventArgs();
                ea.Node = _selectedNode;

                DragStart(this, ea);
            }
            // Change any previous node back 
            if (_previousNode != null)
            {
//				this._previousNode.BackColor = SystemColors.HighlightText;
                _previousNode.ForeColor = SystemColors.ControlText;
            }

            // Move the form with the icon/label on it
            // A better width measurement algo for the form is needed here

            int width = Width = _selectedNode.Text.Length*(int) _formDrag.labelText.Font.Size;
            if (_selectedNode.Text.Length < 5)
                width += 20;

            _formDrag.Size = new Size(width, _formDrag.Height);

            _formDrag.labelText.Size = new Size(width, _formDrag.labelText.Size.Height);
            _formDrag.labelText.Text = _selectedNode.Text;

            // Start drag drop
            DoDragDrop(e.Item, _dragMode);
        }

        /// <summary>
        /// Raises DragOver event.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnDragOver(DragEventArgs e)
        {
            try
            {
                TreeNode node = e.Data.GetData(typeof (TreeNode)) as TreeNode;
                if (node != null)
                    OverDragDataNode = node;
            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
            }


            // Change any previous node back
            if (_previousNode != null)
            {
//				this._previousNode.BackColor = SystemColors.HighlightText;
                _previousNode.ForeColor = SystemColors.ControlText;
            }

            // Get the node from the mouse position, colour it
            Point pt = ((TreeView) this).PointToClient(new Point(e.X, e.Y));
            TreeNode treeNode = GetNodeAt(pt);
            if (treeNode != null)
            {
//                treeNode.BackColor = this._dragOverNodeBackColor;
                treeNode.ForeColor = _dragOverNodeForeColor;
                OverDragTargetNode = treeNode;
            }

            // Move the icon form
            if (_dragCursorType == DragCursorType.DragIcon)
            {
                _formDrag.Location = new Point(e.X + 5, e.Y - 5);
                _formDrag.Visible = true;
            }

            // Scrolling down/up
            if (pt.Y + 10 > ClientSize.Height)
                SendMessage(Handle, 277, (IntPtr) 1, 0);
            else if (pt.Y < Top + 10)
                SendMessage(Handle, 277, (IntPtr) 0, 0);

            // Remember the target node, so we can set it back
            _previousNode = treeNode;
        }

        /// <summary>
        /// Raises DragLeave event.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnDragLeave(EventArgs e)
        {
            if (_selectedNode != null)
            {
                SelectedNode = _selectedNode;
            }

            if (_previousNode != null)
            {
//				this._previousNode.BackColor = this._dragOverNodeBackColor;
                _previousNode.ForeColor = _dragOverNodeForeColor;
            }

            _formDrag.Visible = false;
            Cursor = Cursors.Default;

            // Call cancel event
            if (DragCancel != null)
            {
                DragItemEventArgs ea = new DragItemEventArgs();
                ea.Node = _selectedNode;

                DragCancel(this, ea);
            }
        }

        /// <summary>
        /// Raises DragEnter event.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnDragEnter(DragEventArgs e)
        {
            e.Effect = _dragMode;

            // Reset the previous node var
            _previousNode = null;
            _selectedNode = null;
            //Debug.WriteLine(this._formDrag.labelText.Size);
        }

        /// <summary>
        /// Raises DragDrop event.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnDragDrop(DragEventArgs e)
        {
            // Custom cursor handling
            if (_dragCursorType == DragCursorType.DragIcon)
            {
                Cursor = Cursors.Default;
            }

            _formDrag.Visible = false;

            // Check it's a treenode being dragged
            if (e.Data.GetDataPresent("System.Windows.Forms.TreeNode", false))
            {
                TreeNode dragNode = (TreeNode) e.Data.GetData("System.Windows.Forms.TreeNode");

                // Get the target node from the mouse coords
                Point pt = ((TreeView) this).PointToClient(new Point(e.X, e.Y));
                TreeNode targetNode = GetNodeAt(pt);

                // De-color it
                if (targetNode != null)
                {
                    //ke     targetNode.BackColor = SystemColors.HighlightText;
                    targetNode.ForeColor = SystemColors.ControlText;

                    // 1) Check we're not dragging onto ourself
                    // 2) Check we're not dragging onto one of our children 
                    // (this is the lazy way, will break if there are nodes with the same name,
                    // but it's quicker than checking all nodes below is)
                    // 3) Check we're not dragging onto our parent
                    if (targetNode != dragNode && !targetNode.FullPath.StartsWith(dragNode.FullPath) &&
                        dragNode.Parent != targetNode)
                    {
                        // Call drag complete event
                        if (BeforeDragComplete != null)
                        {
                            DragCompleteEventArgs ea = new DragCompleteEventArgs();
                            ea.SourceNode = dragNode;
                            ea.TargetNode = targetNode;

                            BeforeDragComplete(this, ea);
                        }

                        if (IsDragComplete)
                        {
                            // Copy the node, add as a child to the destination node
                            TreeNode newTreeNode = (TreeNode) dragNode.Clone();
                            targetNode.Nodes.Add(newTreeNode);
                            targetNode.Expand();

                            // Remove Original Node, set the dragged node as selected
                            dragNode.Remove();
                            SelectedNode = newTreeNode;

                            Cursor = Cursors.Default;

                            // Call drag complete event
                            if (DragComplete != null)
                            {
                                DragCompleteEventArgs ea = new DragCompleteEventArgs();
                                ea.SourceNode = dragNode;
                                ea.TargetNode = targetNode;

                                DragComplete(this, ea);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        ///  Raises KeyUP event.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (_selectedNode != null)
                {
                    SelectedNode = _selectedNode;
                }

                if (_previousNode != null)
                {
//					this._previousNode.BackColor = SystemColors.HighlightText;
                    _previousNode.ForeColor = SystemColors.ControlText;
                }

                Cursor = Cursors.Default;
                _formDrag.Visible = false;

                // Call cancel event
                if (DragCancel != null)
                {
                    DragItemEventArgs ea = new DragItemEventArgs();
                    ea.Node = _selectedNode;

                    DragCancel(this, ea);
                }
            }
        }

        // Custom double buffering courtesy of http://www.bobpowell.net/tipstricks.htm
        // (doesn't seem to work with this treeview, the wndproc method is the only solution)
        //	protected override void onpaint(painteventargs e) 
        //	{ 
        //		if(this._backbuffer==null) 
        //		{ 
        //			this._backbuffer=new bitmap(this.clientsize.width,this.clientsize.height); 
        //		} 
        //		graphics g=graphics.fromimage(this._backbuffer); 
        //    
        //		//paint your graphics on g here 
        //		g.dispose(); 
        //
        //		//copy the back buffer to the screen 
        //		e.graphics.drawimageunscaled(this._backbuffer,0,0); 
        //
        //		base.onpaint (e); //optional but not recommended 
        //	}
        //
        //	protected override void onpaintbackground(painteventargs e) 
        //	{ 
        //		//don't allow the background to paint
        //	} 
        //
        //	protected override void onsizechanged(eventargs e) 
        //	{ 
        //		if(this._backbuffer!=null) 
        //		{ 
        //			this._backbuffer.dispose(); 
        //			this._backbuffer=null; 
        //		} 
        //		base.onsizechanged (e); 
        //	} 

        #endregion

        #region FormDrag form

        public bool IsDragComplete
        {
            get { return isDragComplete; }
            set { isDragComplete = value; }
        }

        internal class FormDrag : Form
        {
            #region Components

            private Container components = null;
            public ImageList imageList1;
            public Label labelText;
            public PictureBox pictureBox1;

            #endregion

            #region Constructor, dispose

            public FormDrag()
            {
                InitializeComponent();
            }

            /// <summary>
            /// Clean up any resources being used.
            /// </summary>
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    if (components != null)
                    {
                        components.Dispose();
                    }
                }
                base.Dispose(disposing);
            }

            #endregion

            #region Windows Form Designer generated code

            /// <summary>
            /// Required method for Designer support - do not modify
            /// the contents of this method with the code editor.
            /// </summary>
            private void InitializeComponent()
            {
                this.components = new System.ComponentModel.Container();
                this.labelText = new System.Windows.Forms.Label();
                this.pictureBox1 = new System.Windows.Forms.PictureBox();
                this.imageList1 = new System.Windows.Forms.ImageList(this.components);
                this.SuspendLayout();
                // 
                // labelText
                // 
//				this.labelText.BackColor = System.Drawing.Color.Transparent;
                this.labelText.Location = new System.Drawing.Point(16, 2);
                this.labelText.Name = "labelText";
                this.labelText.Size = new System.Drawing.Size(100, 16);
                this.labelText.TabIndex = 0;
                // 
                // pictureBox1
                // 
                this.pictureBox1.Location = new System.Drawing.Point(0, 0);
                this.pictureBox1.Name = "pictureBox1";
                this.pictureBox1.Size = new System.Drawing.Size(16, 16);
                this.pictureBox1.TabIndex = 1;
                this.pictureBox1.TabStop = false;
                // 
                // Form2
                // 
                this.BackColor = System.Drawing.SystemColors.Control;
                this.ClientSize = new System.Drawing.Size(100, 16);
                this.Controls.Add(this.pictureBox1);
                this.Controls.Add(this.labelText);
                this.Size = new Size(300, 500);
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                this.Opacity = 0.3;
                this.ShowInTaskbar = false;
                this.ResumeLayout(false);
            }

            #endregion
        }

        #endregion
    }

    [Serializable]
    public enum DragCursorType
    {
        None,
        DragIcon,
        Custom
    }

    public delegate void DragCompleteEventHandler(object sender, DragCompleteEventArgs e);

    public delegate void DragItemEventHandler(object sender, DragItemEventArgs e);

    public class DragCompleteEventArgs : EventArgs
    {
        private TreeNode _sourceNode;
        private TreeNode _targetNode;

        /// <summary>
        /// The node that was being dragged
        /// </summary>
        public TreeNode SourceNode
        {
            get { return _sourceNode; }
            set { _sourceNode = value; }
        }

        /// <summary>
        /// The node that the source node was dragged onto.
        /// </summary>
        public TreeNode TargetNode
        {
            get { return _targetNode; }
            set { _targetNode = value; }
        }
    }

    public class DragItemEventArgs : EventArgs
    {
        private TreeNode _node;

        /// <summary>
        /// The ndoe that was being dragged
        /// </summary>
        public TreeNode Node
        {
            get { return _node; }
            set { _node = value; }
        }
    }
}