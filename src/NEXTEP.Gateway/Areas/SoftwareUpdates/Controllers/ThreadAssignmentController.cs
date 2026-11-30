using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NEXTEP.Log;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Areas.SoftwareUpdates.Models;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Controllers
{
    /// <summary>
    /// MVC API controller for a assign customer/themes and locations to a specific release thread
    /// This is a front end to the License Admin API, all calls are to the API go through NEXTEP.Gateway.Common.SoftwareUpdateManagement
    /// </summary>
    [RoutePrefix("softwareupdates/threadassignment")]
    public class ThreadAssignmentController : BaseController
    {
        private const string THREADASSIGNMENT_VIEW = "~/Areas/SoftwareUpdates/Views/ThreadAssignment/ThreadAssignment.cshtml";

        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.Software_Updates_Release_Management;
            }
        }

        /// <summary>
        /// Displayed the page threadassignment.cshtml
        /// </summary>
        /// <param name="threadId">Id of the Release Thread</param>
        // GET: SoftwareUpdates/ThreadAssignment
        [Route("{threadId}")]
        public ActionResult Index(int threadId)
        {
            Log.Logger.Publish(LogLevel.Informational, $"ThreadAssigment.cshtml accessed by {CurrentUser.UserName}");
            using (SoftwareUpdateManagement sum = new SoftwareUpdateManagement())
            {
                UpdateThread thread = sum.GetThread(threadId);
                IEnumerable<CustomerTheme> orderedThemes = sum.GetCustomerThemesByProductType(threadId).OrderBy(ct => ct.CustomerCode);
                IEnumerable<LocationUpdate> locationUpdates = sum.GetLocationUpdate(threadId);
                List<CustomerSummary> summary = new List<CustomerSummary>();

                int customerCount = 0;
                CustomerSummary currentCustomer = null;
                foreach (CustomerTheme customerTheme in orderedThemes)
                {
                    if ((currentCustomer == null) || (currentCustomer.CustomerCode != customerTheme.CustomerCode))
                    {
                        if((currentCustomer != null) && (currentCustomer.ThreadCount > 0))
                        {
                            customerCount++;
                        }

                        currentCustomer = new CustomerSummary()
                        {
                            CustomerId = customerTheme.CustomerId,
                            CustomerCode = customerTheme.CustomerCode,
                            CustomerName = customerTheme.CustomerName,
                            ThreadCount = 0,
                            Themes = new List<Theme>()
                        };

                        summary.Add(currentCustomer);
                    }

                    if (threadId == customerTheme.ThreadId)
                    {
                        currentCustomer.ThreadCount++;
                    }

                    currentCustomer.Themes.Add(new Theme()
                    {
                        CustomerThemeId = customerTheme.CustomerThemeId,
                        Name = customerTheme.Theme,
                        ThreadId = customerTheme.ThreadId
                    });
                }

                // besure to count the last customer
                if ((currentCustomer != null) && (currentCustomer.ThreadCount > 0))
                {
                    customerCount++;
                }


                ThreadAssignmentModel assignmentModel = new ThreadAssignmentModel()
                {
                    ThreadId = threadId,
                    ThreadName = (thread != null) ? thread.Name : string.Empty,
                    CustomerCount = customerCount,
                    CustomerThemes = orderedThemes,
                    LocationUpdates = locationUpdates,
                    Summary = summary
                };

                return View(THREADASSIGNMENT_VIEW, assignmentModel);
            }
        }

        /// <summary>
        /// Gets all themes for a customer and the release thread the theme is assigned to
        /// </summary>
        /// <param name="customerId">Id of the customer in the License DB</param>
        [Route("customer/{customerId}")]
        public ActionResult ThreadAssignmentByCustomer(int customerId)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Getting the themes for customer {customerId} by {CurrentUser.UserName}");
            using (SoftwareUpdateManagement sum = new SoftwareUpdateManagement())
            {
                IEnumerable<CustomerTheme> orderedThemes = sum.GetCustomerThemesByCustomer(customerId).OrderBy(ct => ct.Theme);

                JsonResult resp = new JsonResult();
                resp.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
                resp.Data = orderedThemes;
                return resp;
            }
        }
        
        /// <summary>
        /// Assign a customer theme to a specific thread
        /// </summary>
        /// <param name="threadId">Id of the thread</param>
        /// <param name="customerThemeId">Id of the customer theme</param>
        [Route("assign/theme/{threadId}/{customerThemeId}")]
        public ActionResult AssignThreadByTheme(int threadId, int customerThemeId)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Assign customer theme {customerThemeId} to thread {threadId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel assignModel = new BaseSoftwareUpdatesModel();
            try
            {
                new SoftwareUpdateManagement().AssignThreadByTheme(new Common.API.SoftwareUpdates.AssignThread()
                {
                    ThreadId = threadId,
                    CustomerThemeId = customerThemeId,
                    LastChangeUserEmail = this.CurrentUser.LoweredUserName
                });
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                assignModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = assignModel;
            return resp;
        }

        /// <summary>
        /// Remove a customer theme from a thread
        /// </summary>
        /// <param name="threadId">Id of the thread</param>
        /// <param name="customerThemeId">Id of the customer theme</param>
        [Route("remove/theme/{threadId}/{customerThemeId}")]
        public ActionResult RemoveThreadByTheme(int threadId, int customerThemeId)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Removing customer theme {customerThemeId} from thread {threadId} accessed by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel removeModel = new BaseSoftwareUpdatesModel();
            try
            {
                new SoftwareUpdateManagement().RemoveThreadByTheme(new Common.API.SoftwareUpdates.AssignThread()
                {
                    ThreadId = threadId,
                    CustomerThemeId = customerThemeId,
                    LastChangeUserEmail = this.CurrentUser.LoweredUserName
                });
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                removeModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = removeModel;
            return resp;
        }

        /// <summary>
        /// Assign all themes for a customer to a specific thread
        /// </summary>
        /// <param name="threadId">Id of thread to assign</param>
        /// <param name="customerId">Id of customer in license DB</param>
        /// <returns></returns>
        [Route("assign/customer/{threadId}/{customerId}")]
        public ActionResult AssignThreadByCustomer(int threadId, int customerId)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Assigning all themes for customer {customerId} to thread {threadId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel assignModel = new BaseSoftwareUpdatesModel();
            try
            {
                new SoftwareUpdateManagement().AssignThreadByCustomer(new Common.API.SoftwareUpdates.AssignThread()
                {
                    ThreadId = threadId,
                    CustomerId = customerId,
                    LastChangeUserEmail = this.CurrentUser.LoweredUserName
                });
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                assignModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = assignModel;
            return resp;
        }

        /// <summary>
        /// Remove all themes from a specific thread
        /// </summary>
        /// <param name="threadId">Id of thread</param>
        /// <param name="customerId">Id of customer in license DB</param>
        [Route("remove/customer/{threadId}/{customerId}")]
        public ActionResult RemoveThreadByCustomer(int threadId, int customerId)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Removing all themes for customer {customerId} from thread {threadId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel removeModel = new BaseSoftwareUpdatesModel();
            try
            {
                new SoftwareUpdateManagement().RemoveThreadByCustomer(new Common.API.SoftwareUpdates.AssignThread()
                {
                    ThreadId = threadId,
                    CustomerId = customerId,
                    LastChangeUserEmail = this.CurrentUser.LoweredUserName
                });
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                removeModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = removeModel;
            return resp;
        }

        /// <summary>
        /// Gets the list of revenue centers for a specific customer from the myNEXTEP Db
        /// </summary>
        /// <param name="customerCode">3 character customer code</param>
        [Route("locationlist/{customerCode}")]
        public ActionResult GetLocationList(string customerCode)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Getting list of revenue centers for customer {customerCode} by {CurrentUser.UserName}");
            Company comp = Company.GetCompanyFromCompanyIdentifier(customerCode);
            DataSet locations = NEXTEP.Gateway.Common.API.Locations.GetAllLocations(comp.CompanyId, false);

            List<LocationModel> locationList = new List<LocationModel>();
            foreach(DataRow dr in locations.Tables[0].Rows)
            {
                NEXTEP.Gateway.Common.API.Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(dr["LocationId"].ToString());
                locationList.Add(new LocationModel() {
                    LocationId = loc.LocationId,
                    LocationNumber = loc.LocationIdentifier,
                    LocationName = $"{loc.Name} ({loc.LocationIdentifier})"
                });
            }

            JsonResult resp = new JsonResult();
            resp.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            resp.Data = locationList;
            return resp;
        }

        /// <summary>
        /// Add a location update to a specific release thread
        /// </summary>
        /// <param name="locationUpdate">Location to add</param>
        [Route("locationupdate/add")]
        public ActionResult AddLocationUpdate(LocationUpdate locationUpdate)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Addiing location {locationUpdate.CustomerCode}/{locationUpdate.LocationId} to thread {locationUpdate.ThreadId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel addModel = new BaseSoftwareUpdatesModel();
            try
            {
                locationUpdate.LastChangeUserEmail = this.CurrentUser.LoweredUserName;
                new SoftwareUpdateManagement().AddLocationUpdate(locationUpdate);
            }
            catch (Exception ex)
            {
                addModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = addModel;
            return resp;
        }

        /// <summary>
        /// Remove a location from a specific release thread
        /// </summary>
        /// <param name="locationUpdateId">Id of the location update</param>
        [Route("locationupdate/remove/{locationUpdateId}")]
        public ActionResult RemoveLocationUpdate(int locationUpdateId)
        {
            Log.Logger.Publish(LogLevel.Informational, $"Removing location update id {locationUpdateId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel removeModel = new BaseSoftwareUpdatesModel();
            try
            {
                new SoftwareUpdateManagement().RemoveLocationUpdate(locationUpdateId);
            }
            catch (Exception ex)
            {
                removeModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = removeModel;
            return resp;
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            // TODO - need to implement
        }
    }
}