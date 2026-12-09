using DXS.PCE.DataTypes;

namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines current state ,graphical methods for all class implements.
    /// </summary>
    public interface INavigable
    {
        /// <summary>
        /// When implemented by a class, gets current state.
        /// </summary>
        GraphicalEditorState CurrentState { get; }


        /// <summary>
        /// When implemented by a class, sets the mode to insert element mode. 
        /// </summary>
        /// <param name="elementName"></param>
        void SetInsertElementMode(string elementName);

        /// <summary>
        /// When implemented by a class, sets the mode to normal mode.
        /// </summary>
        void SetNormalMode();

        /// <summary>
        /// When implemented by a class, sets the mode to scroll mode
        /// </summary>
        void SetScrollMode();

        /// <summary>
        /// When implemented by a class, sets the mode to region mode.
        /// </summary>
        void SetSelectRegionMode();

        /// <summary>
        /// When implemented by a class, selects element that is 
        /// bottom of current seleted element.
        /// </summary>
        void SelectDown();

        /// <summary>
        /// When implemented by a class, selects element that is 
        /// left side of current seleted element.
        /// </summary>
        void SelectLeft();

        /// <summary>
        /// When implemented by a class, selects element that is 
        /// right side of current seleted element.
        /// </summary>
        void SelectRight();

        /// <summary>
        /// When implemented by a class, selects element that is 
        /// upon of current seleted element.
        /// </summary>
        void SelectUp();
    }
}