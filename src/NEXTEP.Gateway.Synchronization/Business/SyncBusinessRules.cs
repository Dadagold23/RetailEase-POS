using NEXTEP.Gateway.Synchronization.Model;
using System;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to check business rules for input parameters.
    /// </summary>
    public class SyncBusinessRules
    {
        /// <summary>
        /// Validate input parameters for required/valid values.
        /// </summary>
        /// <param name="synchronizationInput"></param>
        /// <returns>Error text if applicable.</returns>
        public string ValidateInputParameters(SynchronizationInput synchronizationInput)
        {
            if (string.IsNullOrEmpty(synchronizationInput.CompanyId) || !Guid.TryParse(synchronizationInput.CompanyId, out _))
            {
                return SyncBusinessRuleDescriptions.InvalidCompanyId;
            }

            if (string.IsNullOrEmpty(synchronizationInput.LocationId) || !Guid.TryParse(synchronizationInput.LocationId, out _))
            {
                return SyncBusinessRuleDescriptions.InvalidLocationId;
            }

            //User Id is not required, but if supplied it must be a Guid.
            if (!string.IsNullOrEmpty(synchronizationInput.UserId) && !Guid.TryParse(synchronizationInput.UserId, out _))
            {
                return SyncBusinessRuleDescriptions.InvalidUserId;
            }

            if (string.IsNullOrEmpty(synchronizationInput.Source))
            {
                return SyncBusinessRuleDescriptions.InvalidSyncSource;
            }

            return string.Empty;
        }

        
    }
}