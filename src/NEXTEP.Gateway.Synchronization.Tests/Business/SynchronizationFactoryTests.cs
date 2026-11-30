using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Sync.Business;
using NEXTEP.Gateway.Synchronization.Business;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class SynchronizationFactoryTests
    {
        SynchronizationFactory synchronizationFactory = new SynchronizationFactory();

        [Fact]
        public void Get_NextepTestSync_ReturnsNextepSynchronization()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.NextepTestSync);
            True(sync.GetType() == typeof(NextepSynchronization));
        }

        [Fact]
        public void Get_SdxRetailCommerceSync_ReturnsNull()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.SdxRetailCommerceSync);
            True(sync == null);
        }

        [Fact]
        public void Get_SubwayFreshApiSync_ReturnsNull()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.SubwayFreshApiSync);
            True(sync == null);
        }

        [Fact]
        public void Get_NextepSync_ReturnsNull()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.NextepSync);
            True(sync == null);
        }

        [Fact]
        public void Get_XenialSync_ReturnsFlatFile()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.XenialXmeSync);
            True(sync.GetType() == typeof(XenialSync));
        }

        [Fact]
        public void Get_XenialFullMenuSync_ReturnsFlatFile()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.XenialXmeFullMenuSync);
            True(sync.GetType() == typeof(XenialFullMenuSync));
        }

        [Fact]
        public void Get_FlatFileSync_ReturnsFlatFile()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.FlatFileSync);
            True(sync.GetType() == typeof(FlatFileSync));
        }

        [Fact]
        public void Get_Cafe360Sync_ReturnsCafe360()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.Cafe360Sync);
            True(sync.GetType() == typeof(Cafe360Sync));
        }

        [Fact]
        public void Get_VendsysSync_ReturnsVendsys()
        {
            BaseSync sync = synchronizationFactory.Get(SynchronizationType.VendsysSync);
            True(sync.GetType() == typeof(VendsysSync));
        }
    }
}
