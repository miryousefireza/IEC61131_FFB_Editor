using DXS.PCE.DataTypes;

namespace DXS.PCE.Interfaces
{
    public enum ClipboardElementType
    {
        Copied,
        Cut,
        None
    }

    internal interface IGraphicalEditor : IEditor
    {
        float DivScale { get; }
        string Hint { get; set; }
        System.Windows.Forms.ScrollBar HorzScrollBar { get; set; }
        float MulScale { get; }
        TNotifyEvent OnChange { get; set; }
        void ScrollMode();
        void ScrollTo(int X, int Y);
        void SetDrawMode(TDrawMode drawMode);
        void UpdateScrollBars();
        void SelectRegionMode();
        void VerticalScrollHandler(object sender, System.Windows.Forms.ScrollEventArgs e);
        System.Windows.Forms.ScrollBar VertScrollBar { get; set; }
        void Zoom(float pMS, float pDS);
        void Zoom(float zoomScale);
        float ZoomScale { get; set; }
        GraphicalEditorState State
        {
            get;
            set;
        }

        ClipboardElementType ClipboardElementType
        {
            get;
            set;
        }
    }
}