using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Properties;


namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class SoftwareUpdateManagement : IDisposable
    {
        private const int ONE_MINUTE = 60000;
        private HttpClient _licenseAdminClient;

        public SoftwareUpdateManagement()
        {
            _licenseAdminClient = new HttpClient();
            _licenseAdminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Properties.Settings.Default.Licensing_Key);
        }

        private string FormatUrl(string uri)
        {
            return $"{Settings.Default.LicenseAdminApiUri}/softwareupdates/{uri}";
        }

        public string[] GetConfigPaths()
        {
            return (string[])Get("management/configfilepaths", typeof(string[]));
        }

        public List<Product> GetProducts()
        {
            return (List<Product>) Get("management/product", typeof(List<Product>));
        }

        public Product GetProduct(int productId)
        {
            return (Product)Get($"management/product/{productId}", typeof(Product));
        }

        public List<ProductException> GetProductExceptions(int productId)
        {
            return (List<ProductException>)Get($"management/product/{productId}/exceptions", typeof(List<ProductException>));
        }

        public int GetProductExceptionCount(int productId)
        {
            return (int)Get($"management/product/{productId}/exceptioncount", typeof(int));
        }

        public List<UpdateThread> GetUpdateThreadsByProductType(ProductType productType)
        {
            return (List<UpdateThread>)Get($"management/thread/producttype/{productType}", typeof(List<UpdateThread>));
        }

        public List<UpdateThread> GetUpdateThreadsByProductId(int productId)
        {
            return (List<UpdateThread>)Get($"management/thread/productid/{productId}", typeof(List<UpdateThread>));
        }

        public UpdateThread GetThread(int threadId)
        {
            return (UpdateThread)Get($"management/thread/{threadId}", typeof(UpdateThread));
        }

        public void AddThread(UpdateThread updateThread)
        {
            Post($"management/thread", updateThread);
        }

        public void SetAsDefault(SetAsDefault defaultThread)
        {
            Put($"management/thread/setasdefault", defaultThread);
        }

        public void SetAsPreRelease(SetAsPreRelease prerelease)
        {
            Put($"management/thread/setprerelease", prerelease);
        }

        public void SetConfigPath(SetConfigPath configPath)
        {
            Put($"management/thread/setconfigfilepath", configPath);
        }

        public void RenameThread(RenameThread rename)
        {
            Put($"management/thread/rename", rename, 10 * ONE_MINUTE);
        }

        public void DeleteThread(int threadId, bool removeFolder)
        {
            Delete($"management/thread/{threadId}/{removeFolder}");
        }

        public void SaveProduct(Product product)
        {
            Post($"management/product", product);
        }

        public void UpdateProduct(Product product)
        {
            Put($"management/product", product);
        }

        /* Thread Assginment */
        public List<CustomerTheme> GetCustomerThemesByProductType(int threadId)
        {
            return (List<CustomerTheme>)Get($"management/threadassignment/{threadId}", typeof(List<CustomerTheme>));
        }

        public List<CustomerTheme> GetCustomerThemesByCustomer(int customerId)
        {
            return (List<CustomerTheme>)Get($"management/threadassignment/customer/{customerId}", typeof(List<CustomerTheme>));
        }

        /* thread assignment */
        public void AssignThreadByTheme(AssignThread assign)
        {
            Put($"management/threadassignment/assign", assign);
        }

        public void RemoveThreadByTheme(AssignThread remove)
        {
            Put($"management/threadassignment/remove", remove);
        }

        public void AssignThreadByCustomer(AssignThread assign)
        {
            Put($"management/threadassignment/assign/customer", assign);
        }

        public void RemoveThreadByCustomer(AssignThread remove)
        {
            Put($"management/threadassignment/remove/customer", remove);
        }

        public List<LocationUpdate> GetLocationUpdate(int threadId)
        {
            return (List<LocationUpdate>)Get($"management/threadassignment/location/{threadId}", typeof(List<LocationUpdate>));
        }

        public void AddLocationUpdate(LocationUpdate locationUpdate)
        {
            Post($"management/threadassignment/locationupdate", locationUpdate);
        }

        public void RemoveLocationUpdate(int locationUpdateId)
        {   
            Delete($"management/threadassignment/locationupdate/{locationUpdateId}");
        }

        /* release */
        public List<ReleaseOverview> GetReleases(int productId)
        {
            return (List<ReleaseOverview>)Get($"management/release/product/{productId}", typeof(List<ReleaseOverview>));
        }

        public Release GetRelease(int releaseId)
        {
            return (Release)Get($"management/release/{releaseId}", typeof(Release));
        }

        public void AddRelease(Release release)
        {
            Post(@"management/release", release);
        }

        public void UpdateRelease(Release release)
        {
            Put(@"management/release", release);   
        }

        public void CopyReleaes(CopyRelease copy)
        {
            Post(@"management/release/copy", copy);
        }

        public void UpdateReleaseStatus(ReleaseStatusUpdate update)
        {
            Put(@"management/release/updatestatus", update);
        }

        public void DeployRelease(int releaseThreadId)
        {
            Get($"management/release/deploy/{releaseThreadId}", typeof(string));
        }
        
        public void CancelRelease(CancelRelease cancel)
        {
            Put($"management/release/cancel", cancel);
        }

        public void PauseRelease(PauseRelease pause)
        {
            Put($"management/release/pause", pause);
        }

        public void ResumeRelease(ResumeRelease resume)
        {
            Put($"management/release/resume", resume);
        }

        public List<ReleaseAction> GetReleaseActions(int releaseId)
        {
            return (List<ReleaseAction>)Get($"management/release/{releaseId}/actions", typeof(List<ReleaseAction>));
        }

        public List<FileUpdate> GetManifest(int releaseThreadId)
        {
            return (List<FileUpdate>)Get($"management/release/releasethreads/{releaseThreadId}/manifest", typeof(List<FileUpdate>));
        }
        
        public LocationReleaseInfo GetLocationReleaseInfo(string customerCode, string locationId, string themeName)
        {
            return (LocationReleaseInfo)Get($"management/release/locationinfo/{customerCode}/{locationId}/{themeName}", typeof(LocationReleaseInfo));
        }

        public void DeployMedia(int scheduledMediaPublishId)
        {
            Get($"media/publish/deploy/{scheduledMediaPublishId}", typeof(string));
        }

        public void PublishMediaFile(MediaFile mediaFile)
        {
            Post("media/publish", mediaFile);
        }

        /// <summary>
        /// Get requests
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="returnType"></param>
        /// <returns></returns>
        private object Get(string uri, Type returnType, int milliSecondsTimeout = -1)
        {
            Task<HttpResponseMessage> response = _licenseAdminClient.GetAsync(FormatUrl(uri));
            if (milliSecondsTimeout != -1)
            {
                response.Wait(milliSecondsTimeout);
            }
            else
            {
                response.Wait();
            }

            Task<string> getResult = response.Result.Content.ReadAsStringAsync();
            getResult.Wait();

            return new JavaScriptSerializer().Deserialize(getResult.Result, returnType);
        }

        /// <summary>
        /// POST Request - add a record
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="data"></param>
        private void Post(string uri, object data, int milliSecondsTimeout = -1)
        {
            Task<HttpResponseMessage> response = _licenseAdminClient.PostAsJsonAsync(FormatUrl(uri), data);
            if (milliSecondsTimeout != -1)
            {
                response.Wait(milliSecondsTimeout);
            }
            else
            {
                response.Wait();
            }

            CheckResponse(response);
        }

        /// <summary>
        /// PUT REQUST - update a record
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="data"></param>
        private void Put(string uri, object data, int milliSecondsTimeout = -1)
        {
            Task<HttpResponseMessage> response = _licenseAdminClient.PutAsJsonAsync(FormatUrl(uri), data);
            if (milliSecondsTimeout != -1)
            {
                response.Wait(milliSecondsTimeout);
            }
            else
            {
                response.Wait();
            }

            CheckResponse(response);
        }

        /// <summary>
        /// DELETE REQUEST - delete a record
        /// </summary>
        /// <param name="uri"></param>
        private void Delete(string uri, int milliSecondsTimeout = -1)
        {
            Task<HttpResponseMessage> response = _licenseAdminClient.DeleteAsync(FormatUrl(uri));
            if (milliSecondsTimeout != -1)
            {
                response.Wait(milliSecondsTimeout);
            }
            else
            {
                response.Wait();
            }

            CheckResponse(response);
        }

        private void CheckResponse(Task<HttpResponseMessage> response)
        {
            if ((response.Result.StatusCode != HttpStatusCode.OK) && (response.Result.StatusCode != HttpStatusCode.NoContent))
            {
                Task<string> errorMessage = response.Result.Content.ReadAsStringAsync();
                errorMessage.Wait();
                throw new Exception(errorMessage.Result);
            }
        }

        public void Dispose()
        {
            try
            {                
                _licenseAdminClient = null;
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}