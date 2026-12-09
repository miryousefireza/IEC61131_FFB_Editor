namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines redo and undo methods for all class implements..
    /// </summary>
    public interface IRedoUndo
    {
        /// <summary>
        /// When implemented by a class, gets collection of redo actions whether can be done.
        /// </summary>
        object[] RedoCollection { get; }

        /// <summary>
        /// When implemented by a class, gets collection of undo actions whether can be done.
        /// </summary>
        object[] UndoCollection { get; }


        /// <summary>
        /// When implemented by a class, determines whether can current
        /// instance  be do redo action.
        /// </summary>
        bool CanRedo { get; }

        /// <summary>
        /// When implemented by a class, determines whether can current
        /// instance be do undo action.
        /// </summary>
        bool CanUndo { get; }

        /// <summary>
        /// When implemented by a class, redoes current instance.
        /// </summary>
        void Redo();

        /// <summary>
        /// Overloads DoBiRedoClicked method.
        /// </summary>
        /// <param name="stepCount"></param>
        void Redo(int stepCount);

        /// <summary>
        /// When implemented by a class, undoes current instace.
        /// </summary>
        void Undo();

        /// <summary>
        /// Overloads DoBiUndoClick method.
        /// </summary>
        /// <param name="stepCount"></param>
        void Undo(int stepCount);
    }
}