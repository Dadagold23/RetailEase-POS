using NEXTEP.Gateway.OrderProcess.Item;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model
{
    /// <summary>
    /// Helper class to store synchronization image input.
    /// </summary>
    public class SynchronizationImageInput
    {
        /// <summary>
        /// List of images to synchronize.
        /// </summary>
        public List<SynchronizationImage> SynchronizationImages { get; set; }
        /// <summary>
        /// The order process parent.
        /// </summary>
        public OrderProcess.OrderProcess OrderProcess { get; set; }
        /// <summary>
        /// The item for the image. This can be null if this is not an image associated with an item.
        /// </summary>
        public Item Item { get; set; }
    }
}