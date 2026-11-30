namespace NEXTEP.Gateway.Synchronization.Model
{
    /// <summary>
    /// Holds information about image to be synchronized
    /// </summary>
    public class SynchronizationImage
    {
        /// <summary>
        /// The url of the image
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// The filename of the image.
        /// </summary>
        public string Filename { get; set; }
    }
}