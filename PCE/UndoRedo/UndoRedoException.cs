using System;

namespace DXS.PCE.UndoRedo
{
    public class UndoRedoException : Exception
    {
        public UndoRedoException(string message) : base(message)
        {
        }

        public UndoRedoException()
        {
        }
    }
}