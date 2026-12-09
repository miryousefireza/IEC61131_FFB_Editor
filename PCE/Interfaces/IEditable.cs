namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines editable methods for all class implements.
    /// </summary>
    public interface IEditable
    {
        /// <summary>
        /// When implemented by a class, cuts seletced element 
        /// and move it on clipboard.
        /// </summary>
        void Cut();

        /// <summary>
        /// When implemented by a class, copies seletced element 
        /// and move it on clipboard.
        /// </summary>
        void Copy();

        /// <summary>
        /// When implemented by a class, pastes clipboard .
        /// </summary>
        void Paste();

        /// <summary>
        /// When implemented by a class, deletes seleted element.
        /// </summary>
        void Delete();
    }
}