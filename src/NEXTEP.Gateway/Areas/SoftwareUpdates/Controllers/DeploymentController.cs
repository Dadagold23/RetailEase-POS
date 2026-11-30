using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
    /// MVC API Controller for the Deployment Dashboard
    /// This is a front end to the License Admin API, all calls are to the API go through NEXTEP.Gateway.Common.SoftwareUpdateManagement
    /// </summary>
    [RoutePrefix("softwareupdates/deployment")]
    public class DeploymentController : BaseController
    {
        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.Software_Updates_Access;
            }
        }

        /// <summary>
        /// Index is the entry point into software updates management. index.cshtml is the first page loaded
        /// </summary>
        // GET: SoftwareUpdates/Deployment
        public ActionResult Index()
        {
            Logger.Publish(LogLevel.Informational, $"index.cshtml accessed by {CurrentUser.UserName}");
            return View("~/Areas/SoftwareUpdates/Views/Deployment/index.cshtml", new SoftwareUpdatesIndexModel()
            {
                Products = new SoftwareUpdateManagement().GetProducts(),
                AccessRights = CurrentUser.GetRights(Permissions.Software_Updates_Access),
                ManagementRights = CurrentUser.GetRights(Permissions.Software_Updates_Release_Management)
            });
        }
        
        /// <summary>
        /// _releases.cshtml is the release dashboard for a specific product
        /// </summary>
        /// <param name="productId">Id of the product</param>
        // GET: SoftwareUpdates/Deployment/Releases
        [Route("releases/{productId}")]
        public ActionResult Releases(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"_Releases.cshtml accessed by {CurrentUser.UserName}");
            List<ReleaseOverview> releases = new SoftwareUpdateManagement().GetReleases(productId);
            return View("~/Areas/SoftwareUpdates/Views/Deployment/_Releases.cshtml", new DeploymentModel() {
                ProductId = productId,
                Releases = releases,
                AccessRights = CurrentUser.GetRights(Permissions.Software_Updates_Access),
                ManagementRights = CurrentUser.GetRights(Permissions.Software_Updates_Release_Management),
                NextWednesday = BaseSoftwareUpdatesModel.FindNextWednesday()
            });
        }

        /// <summary>
        /// _threads.cshtml is the list threads available for a specific product
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        [Route("updatethreads/{productid}")]
        public ActionResult UpdateThreads(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"_threads.cshtml accessed by {CurrentUser.UserName}");
            using (SoftwareUpdateManagement sum = new SoftwareUpdateManagement())
            {
                Product selectedProduct = sum.GetProduct(productId);
                List<UpdateThread> threads = sum.GetUpdateThreadsByProductId(productId);
                string[] configPaths = sum.GetConfigPaths();
                return View("~/Areas/SoftwareUpdates/Views/Deployment/_Threads.cshtml", new UpdateThreadsModel()
                {
                    ProductId = productId,
                    ProductType = selectedProduct.ProductType,
                    UpdateThreads = threads,
                    ConfigPaths = configPaths
                });
            }
        }

        /// <summary>
        /// _exceptions.cshtml shows all exceptions that exist for a specific product
        /// </summary>
        /// <param name="productId"></param>
        [Route("exceptions/{productId}")]
        public ActionResult Exceptions(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"_exceptions.cshtml accessed by {CurrentUser.UserName}");
            using (SoftwareUpdateManagement sum = new SoftwareUpdateManagement())
            {
                List<ProductException> exceptions = sum.GetProductExceptions(productId);
                return View("~/Areas/SoftwareUpdates/Views/Deployment/_Exceptions.cshtml", new ProductExceptionModel()
                {
                    Exceptions = exceptions
                });
            }
        }

        /// <summary>
        /// _ReportExclusions.cshtml shows all locations that have been excluded from the software version status report
        /// </summary>
        /// <param name="productId"></param>
        [Route("exclusions/{productId}")]
        public ActionResult Exclusions(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"_ReportExclusions.cshtml accessed by {CurrentUser.UserName}");

            ReportExclusionModel rem = new ReportExclusionModel()
            {
                Customers = new List<CustomerModel>(),
                Exclusions = GetExclusions(productId)
            };

            DataSet ds = NEXTEP.Gateway.Common.API.Company.GetAllCompanies();
            foreach(DataRow dr in ds.Tables[0].Rows)
            {
                rem.Customers.Add(new CustomerModel()
                {
                    CustomerId = ((Guid) dr["CompanyId"]).ToString(),
                    CustomerName = (string) dr["Name"]
                });
            }

            return View("~/Areas/SoftwareUpdates/Views/Deployment/_ReportExclusions.cshtml", rem);
        }

        [Route("exclusioncount/{productId}")]
        public ActionResult GetExclusionCount(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"Get exclusion count for product {productId} by {CurrentUser.UserName}");
            ExclusionCountModel exclusionCountModel = new ExclusionCountModel();
            try
            {
                exclusionCountModel.ExclusionCount = GetExclusions(productId).Count;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            JsonResult resp = new JsonResult();
            resp.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            resp.Data = exclusionCountModel;
            return resp;
        }

        private List<LocationReportExclusion> GetExclusions(int productId)
        {
            List<LocationReportExclusion> exclusions = new List<LocationReportExclusion>();
            // get exclusions
            using (SoftwareUpdateManagement sum = new SoftwareUpdateManagement())
            {
                Product selectedProduct = sum.GetProduct(productId);
                exclusions = Locations.GetVersionExclusions((int)selectedProduct.ProductType);
            }
            return exclusions;
        }

        [Route("removeexclusions")]
        public ActionResult RemoveReportExclusion(RemoveReportExclusionModel removeExclusions)
        {
            Logger.Publish(LogLevel.Informational, $"remove report exclusions by {CurrentUser.UserName}");
            
            BaseSoftwareUpdatesModel respData = new BaseSoftwareUpdatesModel()
            {
                ErrorMessage = string.Empty
            };

            try
            {
                // remove the report exclusion for each location
                foreach(string locationId in removeExclusions.Locations)
                {
                    Locations.UpdateVersionExclusionDates(locationId, null, null, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                respData.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = respData;
            return resp;
        }

        [Route("exclusions/locationlist/{companyid}")]
        public ActionResult GetLocationList(string companyId)
        {
            DataTable dt = Locations.GetLocationsNotVersionExcluded(companyId);
            List<LocationModel> locations = new List<LocationModel>();
            foreach(DataRow dr in dt.Rows)
            {
                locations.Add(new LocationModel()
                {
                    LocationId = ((Guid)dr["LocationId"]).ToString(),
                    LocationName = (string)dr["LocationName"],
                    LocationNumber = (string)dr["LocationIdentifier"]
                });
            }

            JsonResult resp = new JsonResult();
            resp.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            resp.Data = locations;
            return resp;
        }

        [Route("excludelocations")]
        public ActionResult ExcludeLocations(ExcludeLocationsModel excludeLocations)
        {
            Logger.Publish(LogLevel.Informational, $"add report exclusions by {CurrentUser.UserName}");

            BaseSoftwareUpdatesModel respData = new BaseSoftwareUpdatesModel()
            {
                ErrorMessage = string.Empty
            };

            try
            {
                // remove the report exclusion for each location
                foreach (string locationId in excludeLocations.LocationIds)
                {
                    Locations.UpdateVersionExclusionDates(locationId, DateTime.Parse(excludeLocations.StartDate), DateTime.Parse(excludeLocations.EndDate), excludeLocations.Reason);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                respData.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = respData;
            return resp;
        }

        /// <summary>
        /// Adds a new thread to a product
        /// </summary>
        /// <param name="updateThread"></param>
        [Route("updatethreads/add")]
        public ActionResult AddUpdateThread(UpdateThread updateThread)
        {
            Logger.Publish(LogLevel.Informational, $"thread {updateThread.Name} added by {CurrentUser.UserName}");
            AddUpdateThreadModel addThread = new AddUpdateThreadModel()
            {
                UpdateThread = updateThread,                
            };

            try
            {
                addThread.UpdateThread.LastChangeUserEmail = this.CurrentUser.LoweredUserName;
                new SoftwareUpdateManagement().AddThread(addThread.UpdateThread);
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
                addThread.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = addThread;
            return resp;
        }

        /// <summary>
        /// Sets a thread as a default thread for a product
        /// </summary>
        /// <param name="productId">Id of the product</param>
        /// <param name="threadId">Id of the thread to be the default thrad</param>
        /// <param name="productTypeId">Product Type Id</param>
        [Route("updatethreads/setasdefault/{productId}/{threadId}/{productTypeId}")]
        public ActionResult SetAsDefault(int productId, int threadId, ProductType productTypeId)
        {
            Logger.Publish(LogLevel.Informational, $"Set thread {threadId} as default by {CurrentUser.UserName}");
            new SoftwareUpdateManagement().SetAsDefault(new SetAsDefault()
            {
                ThreadId = threadId,
                ProductTypeId = productTypeId,
                LastChangeUserEmail = this.CurrentUser.LoweredUserName
            });

            JsonResult resp = new JsonResult();
            resp.Data = new BaseSoftwareUpdatesModel()
            {
                Mode = BaseSoftwareUpdatesModel.EditMode.Update
            };
            return resp;
        }

        /// <summary>
        /// Sets a thread as a pre-product thread
        /// </summary>
        /// <param name="productId">Id of the product</param>
        /// <param name="threadId">Id of the thread to be updated</param>
        /// <param name="prerelease">true/false - enable or disable a thread as pre-release</param>
        [Route("updatethreads/setasprerelease/{productId}/{threadId}/{prerelease}")]
        public ActionResult SetAsPreRelease(int productId, int threadId, bool prerelease)
        {
            Logger.Publish(LogLevel.Informational, $"Set thread {threadId} as pre-release {prerelease} by {CurrentUser.UserName}");
            new SoftwareUpdateManagement().SetAsPreRelease(new SetAsPreRelease()
            {
                ThreadId = threadId,
                PreReleaseThread = prerelease,
                LastChangeUserEmail = this.CurrentUser.LoweredUserName
            });
            JsonResult resp = new JsonResult();
            resp.Data = new BaseSoftwareUpdatesModel()
            {
                Mode = BaseSoftwareUpdatesModel.EditMode.Update
            };
            return resp;
        }

        /// <summary>
        /// Renames a thread 
        /// </summary>
        /// <param name="rename">Data to rename a thread</param>        
        [Route("updatethreads/rename")]
        public ActionResult Rename(RenameThread rename)
        {
            Logger.Publish(LogLevel.Informational, $"Renaming thread from {rename.PreviousName} to {rename.NewName} by {CurrentUser.UserName}");
            RenameThreadModel renameModel = new RenameThreadModel()
            {
                RenameThread = rename
            };

            try
            {
                new SoftwareUpdateManagement().RenameThread(new RenameThread()
                {
                    ThreadId = rename.ThreadId,
                    NewName = rename.NewName,
                    PreviousName = rename.PreviousName,
                    LastChangeUserEmail = this.CurrentUser.LoweredUserName
                });
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                renameModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = renameModel;
            return resp;
        }
        
        /// <summary>
        /// Sets the config path for an update thread
        /// </summary>
        /// <param name="configPath">Data for setting the configpath</param>
        [Route("updatethreads/setconfigpath")]
        public ActionResult SetConfigPath(ConfigPath configPath)
        {
            Logger.Publish(LogLevel.Informational, $"Set config path for thread {configPath.ThreadId} to {configPath.ConfigFilePath} by {CurrentUser.UserName}");
            SetConfigPathModel setconfigModel = new SetConfigPathModel()
            {
                ConfigPath = new Common.API.SoftwareUpdates.SetConfigPath()
                {
                    ThreadId = configPath.ThreadId,
                    ConfigFilePath = configPath.ConfigFilePath,
                    LastChangeUserEmail = this.CurrentUser.LoweredUserName
                }
            };

            try
            {
                new SoftwareUpdateManagement().SetConfigPath(setconfigModel.ConfigPath);
            }
            catch (Exception ex)
            {
                setconfigModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = setconfigModel;
            return resp;
        }

        /// <summary>
        /// Deletes an update thread
        /// </summary>
        /// <param name="threadId">Id of the thread to delete</param>
        /// <param name="deleteFolder">true/false - determines if the folder on disk should be deleted</param>
        [Route("updatethreads/delete/{threadId}/{deleteFolder}")]
        public ActionResult DeleteUpdateThread(int threadId, bool deleteFolder)
        {
            Logger.Publish(LogLevel.Informational, $"Deleted thread {threadId} by {CurrentUser.UserName}");
            BaseSoftwareUpdatesModel deleteModel = new BaseSoftwareUpdatesModel();
            try
            {
                new SoftwareUpdateManagement().DeleteThread(threadId, deleteFolder);
            }
            catch(Exception ex)
            {   
                deleteModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = deleteModel;
            return resp;
        }

        /// <summary>
        /// Returns the number of exceptions that exist for a product
        /// </summary>
        /// <param name="productId">Id of the product</param>
        [Route("exceptioncount/{productId}")]
        public ActionResult GetExceptionCount(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"Get exception count for product {productId} by {CurrentUser.UserName}");
            ExceptionCountModel exceptionCountModel = new ExceptionCountModel();
            try
            {
                exceptionCountModel.ExceptionCount = new SoftwareUpdateManagement().GetProductExceptionCount(productId);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            JsonResult resp = new JsonResult();
            resp.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            resp.Data = exceptionCountModel;
            return resp;
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"rights: {rights}");
        }
    }

    public class ConfigPath
    {
        public int ThreadId { get; set; }
        public string ConfigFilePath { get; set; }
    }
}