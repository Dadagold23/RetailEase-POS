using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NEXTEP.Log;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Areas.SoftwareUpdates.Models;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Controllers
{
    /// <summary>
    /// MVC API controller for a release
    /// This is a front end to the License Admin API, all calls are to the API go through NEXTEP.Gateway.Common.SoftwareUpdateManagement
    /// </summary>
    [RoutePrefix("softwareupdates/release")]
    public class ReleaseController : BaseController
    {
        private const string RELEASE_VIEW = "~/Areas/SoftwareUpdates/Views/Release/Release.cshtml";

        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.Software_Updates_Release_Management;
            }
        }

        /// <summary>
        /// Create a new release
        /// </summary>
        /// <param name="productId">Id of the product the release is for</param>        
        // GET: SoftwareUpdates/Release
        [Route("create/{productId}")]
        public ActionResult Create(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"Creating a release for product {productId} by {CurrentUser.UserName}");
            using (SoftwareUpdateManagement sum = new SoftwareUpdateManagement())
            {
                List<UpdateThread> availableThreads = sum.GetUpdateThreadsByProductId(productId);
                Product product = sum.GetProduct(productId);
                Release release = new Release()
                {
                    ProductId = productId,
                    ProductName = product.Name,
                    StartDate = BaseSoftwareUpdatesModel.FindNextWednesday(),
                    ReleaseThreads = new List<ReleaseThread>()
                };

                // create the list of release threads using the available threads for the product
                int threadCount = 0;
                int defaultOffset = CalcDefaultOffset(release.StartDate, 0);
                foreach(UpdateThread updateThread in availableThreads.Where(ut => !ut.PreReleaseThread).OrderBy(ut => ut.Name))
                {
                    release.ReleaseThreads.Add(new ReleaseThread() {
                        ReleaseThreadId = threadCount++, // this is a temp value until the release is saved to the DB
                        ThreadId = updateThread.ThreadId,
                        ThreadName = updateThread.Name,
                        ReleaseId = -1, // this a new release; this value will be assigned when the release is saved
                        DeploymentOffset = defaultOffset,
                        DeploymentDate = release.StartDate.AddDays(defaultOffset).ToShortDateString()
                    });
                    defaultOffset++;
                    defaultOffset = CalcDefaultOffset(release.StartDate, defaultOffset);
                }
                
                ReleaseModel releaseModel = new ReleaseModel()
                {
                    Release = release,
                    AvailableThreads = availableThreads,
                    Mode = BaseSoftwareUpdatesModel.EditMode.Create
                };

                return View(RELEASE_VIEW, releaseModel);
            }
        }

        /// <summary>
        /// Get an existing release
        /// </summary>
        /// <param name="releaseId">Id of the Release</param>
        /// <returns></returns>
        [Route("load/{releaseid}")]
        public ActionResult LoadRelease(int releaseId)
        {
            Logger.Publish(LogLevel.Informational, $"Get the release {releaseId} by {CurrentUser.UserName}");
            using (SoftwareUpdateManagement sum = new SoftwareUpdateManagement())
            {
                Release release = sum.GetRelease(releaseId);
                List<UpdateThread> availableThreads = sum.GetUpdateThreadsByProductId(release.ProductId);

                // set deploymentdate for each release thread
                foreach(ReleaseThread rt in release.ReleaseThreads)
                {
                    rt.DeploymentDate = release.StartDate.AddDays(rt.DeploymentOffset).ToShortDateString();
                }

                ReleaseModel releaseModel = new ReleaseModel()
                {
                    Release = release,
                    AvailableThreads = availableThreads,
                    Mode = BaseSoftwareUpdatesModel.EditMode.Update
                };
                
                return View(RELEASE_VIEW, releaseModel);
            }
        }

        /// <summary>
        /// Update a deployment offset; ensure it doesn't fail on a Friday or a weekend by default; the user can choose to deploy software on those days
        /// </summary>
        /// <param name="startDate">Release start date</param>
        /// <param name="offset">Number of days after the start date to deploy a release</param>
        private int CalcDefaultOffset(DateTime startDate, int offset)
        {
            // default deployment dates are limit to Monday, Tuesday, Wednesday, Thursday
            DateTime offsetDate = startDate.AddDays(offset);
            while((offsetDate.DayOfWeek == DayOfWeek.Friday) ||
                   (offsetDate.DayOfWeek == DayOfWeek.Saturday) ||
                   (offsetDate.DayOfWeek == DayOfWeek.Sunday))
            {
                offset++;
                offsetDate = startDate.AddDays(offset);
            }

            return offset;
        }

        /// <summary>
        /// Creates a new release
        /// </summary>
        /// <param name="release">Release to create</param>
        [Route("add")]
        public ActionResult AddRelease(Release release)
        {
            Logger.Publish(LogLevel.Informational, $"Creating release {release.Version} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel result = new BaseSoftwareUpdatesModel();

            release.LastChangeUserEmail = this.CurrentUser.LoweredUserName;

            try
            {
                new SoftwareUpdateManagement().AddRelease(release);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = result;
            return resp;
        }

        /// <summary>
        /// Update a release
        /// </summary>
        /// <param name="release">Release to update</param>
        [Route("update")]
        public ActionResult UpdateRelease(Release release)
        {
            Logger.Publish(LogLevel.Informational, $"Updating release {release.Version} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel result = new BaseSoftwareUpdatesModel();

            release.LastChangeUserEmail = this.CurrentUser.LoweredUserName;

            try
            {
                new SoftwareUpdateManagement().UpdateRelease(release);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = result;
            return resp;
        }

        /// <summary>
        /// Copy a release based on an existing release
        /// </summary>
        /// <param name="copy">Data to create the copy</param>
        /// <returns></returns>
        [Route("copy")]
        public ActionResult CopyRelease(CopyRelease copy)
        {
            Logger.Publish(LogLevel.Informational, $"Create release {copy.Version} based on release {copy.PreviousReleaseId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel result = new BaseSoftwareUpdatesModel();

            copy.LastChangeUserEmail = this.CurrentUser.LoweredUserName;

            try
            {
                new SoftwareUpdateManagement().CopyReleaes(copy);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = result;
            return resp;
        }

        /// <summary>
        /// Update the status of the release; this called from _release.cshtml when the user touches the action button
        /// </summary>
        /// <param name="update"></param>
        [Route("status")]
        public ActionResult UpdateReleaseStatus(ReleaseStatusUpdate update)
        {
            Logger.Publish(LogLevel.Informational, $"Updating the status of release {update.ReleaseId} to {update.Status} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel result = new BaseSoftwareUpdatesModel();

            update.UserEmail = this.CurrentUser.LoweredUserName;
            
            try
            {
                new SoftwareUpdateManagement().UpdateReleaseStatus(update);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = result;
            return resp;
        }

        /// <summary>
        /// Cancel a release
        /// </summary>
        /// <param name="cancel">Release to Cancel</param>
        [Route("cancel")]
        public ActionResult CancelRelease(CancelRelease cancel)
        {
            Logger.Publish(LogLevel.Informational, $"Canceling release {cancel.ReleaseId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel result = new BaseSoftwareUpdatesModel();

            cancel.LastChangeUserEmail = this.CurrentUser.LoweredUserName;

            try
            {
                new SoftwareUpdateManagement().CancelRelease(cancel);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = result;
            return resp;
        }

        /// <summary>
        /// Pausing a release
        /// </summary>
        /// <param name="pause">Release to Pause</param>
        [Route("pause")]
        public ActionResult PauseRelease(PauseRelease pause)
        {
            Logger.Publish(LogLevel.Informational, $"Pausing release {pause.ReleaseId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel result = new BaseSoftwareUpdatesModel();

            pause.LastChangeUserEmail = this.CurrentUser.LoweredUserName;

            try
            {
                new SoftwareUpdateManagement().PauseRelease(pause);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = result;
            return resp;
        }

        /// <summary>
        /// Resume the deployment of a release
        /// </summary>
        /// <param name="resume">Release to resume</param>
        [Route("resume")]
        public ActionResult ResumeRelease(ResumeRelease resume)
        {
            Logger.Publish(LogLevel.Informational, $"Resume the deployment of release {resume.ReleaseId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel result = new BaseSoftwareUpdatesModel();

            resume.LastChangeUserEmail = this.CurrentUser.LoweredUserName;

            try
            {
                new SoftwareUpdateManagement().ResumeRelease(resume);
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = result;
            return resp;
        }

        /// <summary>
        /// Gets the list of actions that have occured for a release; this called by the History button
        /// </summary>
        /// <param name="releaseId"></param>
        /// <returns></returns>
        [Route("{releaseId}/actions")]
        public ActionResult GetReleaseActions(int releaseId)
        {
            Logger.Publish(LogLevel.Informational, $"Getting the actions for release {releaseId} by {CurrentUser.UserName}");
            ReleaseActionsModel model = new ReleaseActionsModel();
            try
            {
                model.Actions = new SoftwareUpdateManagement().GetReleaseActions(releaseId);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            JsonResult resp = new JsonResult();
            resp.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            resp.Data = model;
            return resp;
        }

        /// <summary>
        /// Gets the manifest for release; the manifest is the list of files deployed to a specific release thread
        /// </summary>
        /// <param name="releaseThreadId">Id of the release thread</param>
        [Route("releasethreads/{releaseThreadId}/manifest")]
        public ActionResult GetManifest(int releaseThreadId)
        {
            Logger.Publish(LogLevel.Informational, $"Gettings the manifest for release {releaseThreadId} by {CurrentUser.UserName}");
            ManifestModels manifest = new ManifestModels();

            try
            {
                manifest.FilesUpdated = new SoftwareUpdateManagement().GetManifest(releaseThreadId);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            JsonResult resp = new JsonResult();
            resp.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            resp.Data = manifest;
            return resp;
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
        }
    }
}