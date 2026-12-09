using System.Drawing;
using DXS.PCE.FFB.FBD.Control;
using System.Collections.Generic;

namespace DXS.PCE.FFB.FBD
{
    public interface IGoFBDNodeElement : IGoFBDVisualElement
    {
        float Left { get; set; }
        float Top { get; set; }
        float Width { get; set; }
        float Height { get; set; }
        PointF Position { get; set; }
        PointF Location { get; set; }
        FbdElement FbdElement { get; set; }
        List<GoFbdLink> ConnectedLinks { get; }

        void Initialize(bool suspendLayout);
        void Clear();
        void Refresh();
        void InitComponents();
        void AddComponents();
        void CalculatePositions();
        void CreateFrame();

        void InitFrame();
        bool CanDelete();
        void Remove();
        void UpdateAppearance();
    }
}