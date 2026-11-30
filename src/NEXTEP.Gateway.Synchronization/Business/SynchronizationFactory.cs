using NEXTEP.Gateway.Sync.Business;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Class using the factory pattern to return the correct synchronization implementation.
    /// </summary>
    public class SynchronizationFactory
    {
        /// <summary>
        /// Retrieve synchronization implementation based on the type.
        /// </summary>
        /// <param name="synchronizationType"></param>
        /// <returns></returns>
        public BaseSync Get(SynchronizationType synchronizationType)
        {
            switch (synchronizationType)
            {
                case SynchronizationType.NextepTestSync:
                    return new NextepSynchronization();
                case SynchronizationType.XenialXmeSync:
                    return new XenialSync();
                case SynchronizationType.XenialXmeFullMenuSync:
                    return new XenialFullMenuSync();
                case SynchronizationType.FlatFileSync:
                    return new FlatFileSync();
                case SynchronizationType.Cafe360Sync:
                    return new Cafe360Sync();
                case SynchronizationType.VendsysSync:
                    return new VendsysSync();
                default:
                    return null;
            }
        }
    }
}