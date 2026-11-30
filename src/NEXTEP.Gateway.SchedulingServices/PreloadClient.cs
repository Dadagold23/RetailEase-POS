using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Log;
using System.Configuration;
using NEXTEP.Gateway.Common.Process;

namespace NEXTEP.Gateway.SchedulingServices
{
    public class PreloadClient : System.Web.Hosting.IProcessHostPreloadClient
    {
        public void Preload(string[] parameters)
        {
            try
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Scheduler preload initiated");
                Load();
                IsLoaded = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        public static void Load()
        {
            string rootPath = AppDomain.CurrentDomain.BaseDirectory;
            
            Logger.Publish(LogLevel.Informational, "Scheduling Services Preload. Root directory: " + rootPath);

            NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.SetAppPath(rootPath);
            TempFileCleanUp.GetProcess().Start(rootPath);

            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Loading Caches");
            Common.API.Locations.LoadLocationsCache();
            Common.API.Company.LoadCompanyCache();
            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Caches Loaded");

            //fire up the scheduling...
            NEXTEP.Gateway.Common.API.Scheduling.GlobalScheduler.ResetAllSchedulers();
        }

        public static bool IsLoaded { get; set; }
    }
}