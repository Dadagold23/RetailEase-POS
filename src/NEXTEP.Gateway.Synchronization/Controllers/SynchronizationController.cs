using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Sync.Business;
using NEXTEP.Gateway.Synchronization.Attributes;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Log;
using System;
using System.Threading;
using System.Web.Http;

namespace NEXTEP.Gateway.Sync.Controllers
{
    /// <summary>
    /// Controller to process synchronization requests
    /// </summary>
    [RequireHttps]
    public class SynchronizationController : ApiController
    {
        /// <summary>
        /// Execute a sync request.
        /// </summary>
        public IHttpActionResult Sync([FromBody]Synchronization.Model.SynchronizationInput synchronizationInput)
        {
            try
            {
                int thirdPartyMenuSyncRunId;
                
                SyncBusinessRules checkSyncBusinessRules = new SyncBusinessRules();
                string result = checkSyncBusinessRules.ValidateInputParameters(synchronizationInput);
                if (!string.IsNullOrEmpty(result))
                {
                    return BadRequest(result);
                }

                ThirdPartyMenuSyncSettings settings = new ThirdPartyMenuSyncSettings(synchronizationInput.CompanyId, synchronizationInput.LocationId);
                if (!settings.ThirdPartyMenuSyncSettingsId.HasValue)
                {
                    return BadRequest("Third party menu sync settings must be saved before running the synchronization.");
                }

                SynchronizationSource? synchronizationSource = GetSource(synchronizationInput.Source);
                ThirdPartyMenuSyncRun thirdPartyMenuSyncRun = new ThirdPartyMenuSyncRun(synchronizationInput.CompanyId);
                if (thirdPartyMenuSyncRun.Add(settings.ThirdPartyMenuSyncSettingsId.Value, (int)synchronizationSource.Value, DateTime.Now, synchronizationInput.UserId))
                {
                    thirdPartyMenuSyncRunId = thirdPartyMenuSyncRun.ThirdPartyMenuSyncRunId;
                }
                else
                {
                    return InternalServerError();
                }

                //Check if there is already a run taking place
                if (thirdPartyMenuSyncRun.IsRunning(new Guid(synchronizationInput.LocationId), thirdPartyMenuSyncRunId))
                {
                    thirdPartyMenuSyncRun.SaveResult(thirdPartyMenuSyncRunId, (int)SynchronizationResult.SynchronizationAlreadyInProgressForLocation);
                    return Content(System.Net.HttpStatusCode.Conflict, "Synchronization completed without processing, as one is already running for this location.");
                }

                BaseSync syncr = GetSync(settings);
                if (syncr == null)
                {
                    return BadRequest("Invalid synchronization type.");
                }

                Log.Logger.Publish(LogLevel.Informational, $"SynchronizationController.Sync - {settings.SyncType} Sync Request Received {synchronizationInput.CompanyId} {synchronizationInput.LocationId}");

                Company company = new Company(synchronizationInput.CompanyId);
                Locations location = new Locations(synchronizationInput.LocationId);

                // stash 3rd party settings into synchronizer
                syncr.SyncSettings = settings;
                syncr.Company = company;  
                syncr.Location = location;
                syncr.ThirdPartyMenuSyncRunId = thirdPartyMenuSyncRunId;
                syncr.UserId = synchronizationInput.UserId;
                syncr.OptionalData = synchronizationInput.OptionalData;

                MenuManagement.UpdateWaitingFlag(synchronizationInput.LocationId, synchronizationInput.CompanyId, true, MenuManagement.WaitingFlagSetReasons.Synchronization, DateTime.Now);

                //initially process on separate thread. Eventually use Hangfire or similar mechanism.
                ThreadPool.QueueUserWorkItem(o => _ = syncr.SynchronizeAsync());

                return Ok(thirdPartyMenuSyncRunId);
                
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                MenuManagement.UpdateWaitingFlag(synchronizationInput.LocationId, synchronizationInput.CompanyId, false, MenuManagement.WaitingFlagSetReasons.Synchronization, DateTime.Now);
                return InternalServerError();
            }
        }

        private BaseSync GetSync(ThirdPartyMenuSyncSettings settings)
        {
            SynchronizationFactory synchronizationFactory = new SynchronizationFactory();
            BaseSync syncr = synchronizationFactory.Get(settings.SyncType);
            return syncr;
        }

        private SynchronizationSource? GetSource(string source)
        {
            if (Enum.TryParse(source, out SynchronizationSource synchronizationSource))
            {
                return synchronizationSource;
            }
            else
            {
                return null;
            }
        }
    }
}