using DXS.PCE.FFB.FBD;

namespace DXS.PCE.FFB.FBD
{
    public interface IGoFBDVisualElement
    {
        GoFbdEditorBase GoFbdEditor { get; set; }
        Control.FBDElementBase FbdElementBase { get; set; }
        void PreDispose();
    }
}