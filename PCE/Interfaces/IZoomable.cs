namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines zoom methods for all class implements.
    /// </summary>
    public interface IZoomable
    {
        /// <summary>
        /// When implemented by a class, gets zoom scale of current instance.
        /// </summary>
        float ZoomScale { get; }


        /// <summary>
        /// When implemented by a class, determines whether current instance can be zoomed in more.
        /// </summary>
        bool CanZoomIn { get; }

        /// <summary>
        /// When implemented by a class, determines whether current instance can be zoomed out more.
        /// </summary>
        bool CanZoomOut { get; }

        /// <summary>
        /// When implemented by a class, zooms by zoom scale and 
        /// returns current zoom scale.
        /// </summary>
        /// <param name="zoomScale"></param>
        /// <returns></returns>
        float Zoom(float zoomScale);
    }
}