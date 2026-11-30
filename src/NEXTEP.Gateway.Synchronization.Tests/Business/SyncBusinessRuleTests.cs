using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class SyncBusinessRuleTests
    {
        private readonly SyncBusinessRules _syncBusinessRules = new SyncBusinessRules();
        
        [Fact]
        public void ValidateInputParameters_CompanyIdNotSupplied_ReturnsInvalidCompanyId()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput {
                CompanyId = string.Empty,
                LocationId = "96108C14-4ED8-4782-B2C2-9499FDB14FFA",
                UserId = "215DFAFF-3BD3-4AF0-B8A2-5CBFD0A13CD2",
                Source = "1"
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == SyncBusinessRuleDescriptions.InvalidCompanyId);
        }

        [Fact]
        public void ValidateInputParameters_CompanyIdNotGuid_ReturnsInvalidCompanyId()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput
            {
                CompanyId = "Not a guid",
                LocationId = "96108C14-4ED8-4782-B2C2-9499FDB14FFA",
                UserId = "215DFAFF-3BD3-4AF0-B8A2-5CBFD0A13CD2",
                Source = "1"
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == SyncBusinessRuleDescriptions.InvalidCompanyId);
        }

        [Fact]
        public void ValidateInputParameters_LocationIdNotSupplied_ReturnsInvalidLocationId()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput
            {
                CompanyId = "1F10C9DE-86EC-432D-B6F2-5C76C3428B57",
                LocationId = string.Empty,
                UserId = "215DFAFF-3BD3-4AF0-B8A2-5CBFD0A13CD2",
                Source = "1"
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == SyncBusinessRuleDescriptions.InvalidLocationId);
        }

        [Fact]
        public void ValidateInputParameters_LocationIdNotGuid_ReturnsInvalidLocationId()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput
            {
                CompanyId = "1F10C9DE-86EC-432D-B6F2-5C76C3428B57",
                LocationId = "Not a guid",
                UserId = "215DFAFF-3BD3-4AF0-B8A2-5CBFD0A13CD2",
                Source = "1"
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == SyncBusinessRuleDescriptions.InvalidLocationId);
        }

        [Fact]
        public void ValidateInputParameters_UserIdNotGuid_ReturnsInvalidUserId()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput
            {
                CompanyId = "1F10C9DE-86EC-432D-B6F2-5C76C3428B57",
                LocationId = "96108C14-4ED8-4782-B2C2-9499FDB14FFA",
                UserId = "not a Guid",
                Source = "1"
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == SyncBusinessRuleDescriptions.InvalidUserId);
        }

        [Fact]
        public void ValidateInputParameters_SourceNotSupplied_ReturnsInvalidSync()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput
            {
                CompanyId = "1F10C9DE-86EC-432D-B6F2-5C76C3428B57",
                LocationId = "96108C14-4ED8-4782-B2C2-9499FDB14FFA",
                UserId = "215DFAFF-3BD3-4AF0-B8A2-5CBFD0A13CD2",
                Source = string.Empty
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == SyncBusinessRuleDescriptions.InvalidSyncSource);
        }

        [Fact]
        public void ValidateInputParameters_UserIdNotSupplied_ReturnsNoError()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput
            {
                CompanyId = "1F10C9DE-86EC-432D-B6F2-5C76C3428B57",
                LocationId = "96108C14-4ED8-4782-B2C2-9499FDB14FFA",
                UserId = string.Empty,
                Source = "1"
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == string.Empty);
        }

        [Fact]
        public void ValidateInputParameters_ValidValues_ReturnsNoError()
        {
            SynchronizationInput synchronizationInput = new SynchronizationInput
            {
                CompanyId = "1F10C9DE-86EC-432D-B6F2-5C76C3428B57",
                LocationId = "96108C14-4ED8-4782-B2C2-9499FDB14FFA",
                UserId = "215DFAFF-3BD3-4AF0-B8A2-5CBFD0A13CD2",
                Source = "1"
            };
            string result = _syncBusinessRules.ValidateInputParameters(synchronizationInput);
            True(result == string.Empty);
        }
    }
}
