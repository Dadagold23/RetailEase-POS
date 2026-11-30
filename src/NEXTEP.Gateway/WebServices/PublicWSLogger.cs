using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.WebServices
{
    public class PublicWSLogger
    {
        private static object _locker = new object();
        private static Queue<CallLog> _logs = new Queue<CallLog>();
        private static AutoResetEvent _trigger = new AutoResetEvent(false);
        private static Thread _loggerThread;
        private static FileSystemWatcher _watcher;

        private static string _serviceNameFilter = string.Empty;
        private static string _serviceMethodFilter = string.Empty;
        private static string _companyFilter = string.Empty;
        private static string _locationFilter = string.Empty;

        static PublicWSLogger()
        {
            ReloadSettings();

            string appPath = Path.Combine(NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.AppPath, "WebServices");

            _watcher = new FileSystemWatcher(appPath, "wsloggersettings.xml");
            _watcher.Changed += _watcher_Changed;
            _watcher.Created += _watcher_Created;
            _watcher.Deleted += _watcher_Deleted;
            _watcher.EnableRaisingEvents = true;

            //start a new thread that will run until shut down to log the calls
            _loggerThread = new Thread(new ThreadStart(LogCall));
            _loggerThread.IsBackground = true;
            _loggerThread.Name = "Web Service Logger";
            _loggerThread.Start();
        }

        public static bool IsCallerAllowed(string companyIdentifier, string locationIdentifier, string serviceName, string serviceFunction)
        {
      

            bool ret = true;

            if (_companyFilter.Length > 0 && _companyFilter.IndexOf(companyIdentifier) < 0)
            {
                ret = false;
            }
            else if (_locationFilter.Length > 0 && _locationFilter.IndexOf(locationIdentifier) < 0)
            {
                ret = false;
            }
            else if (_serviceNameFilter.Length > 0 && _serviceNameFilter.IndexOf(serviceName) < 0)
            {
                ret = false;
            }
            else if (_serviceMethodFilter.Length > 0 && _serviceMethodFilter.IndexOf(serviceFunction) < 0)
            {
                ret = false;
            }

            if (!ret)
            {
                CallLog cl = new CallLog();
                cl.CallTime = DateTime.Now;
                cl.CompanyIdentifier = companyIdentifier;
                cl.LocationIdentifier = locationIdentifier;
                cl.ServiceName = serviceName;
                cl.ServiceFunction = serviceFunction;
                WriteToUnauthorizedCallLog(cl);
            }

            return ret;

        }

        static void _watcher_Deleted(object sender, FileSystemEventArgs e)
        {
            ReloadSettings();
        }

        static void _watcher_Created(object sender, FileSystemEventArgs e)
        {
            ReloadSettings();
        }

        static void _watcher_Changed(object sender, FileSystemEventArgs e)
        {
            ReloadSettings();
        }

        public static void LogWebService(string companyIdentifier, string locationIdentifier, string serviceName, string serviceFunction, bool called)
        {
            try
            {
                CallLog cl = new CallLog();
                cl.CallTime = DateTime.Now;
                cl.CompanyIdentifier = companyIdentifier;
                cl.LocationIdentifier = locationIdentifier;
                cl.ServiceName = serviceName;
                cl.ServiceFunction = serviceFunction;
                cl.Called = called;

                lock (_locker)
                {
                    _logs.Enqueue(cl);
                }

                _trigger.Set();
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        public static void LogCall()
        {
            try
            {
                while (true)
                {
                    _trigger.WaitOne();


                    while (_logs.Count != 0)
                    {
                        CallLog cl = null;

                        lock (_locker)
                        {
                            cl = _logs.Dequeue();
                        }

                        WriteToLog(cl);
                    }

                }

            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        private static void WriteToLog(CallLog cl)
        {
            try
            {
                string path = Path.Combine(NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.AppPath, "Log\\" + DateTime.Now.ToString("yyyy-MM-dd") + " wslogauth.txt");
                using (StreamWriter sw = new StreamWriter(path, true))
                {
                    sw.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}", cl.CallTime.ToString("yyyy-MM-dd HH:mm:ss.ffff"), cl.CompanyIdentifier, cl.LocationIdentifier, cl.ServiceName, cl.ServiceFunction, cl.Called.ToString());
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        private static void WriteToUnauthorizedCallLog(CallLog cl)
        {
            try
            {
                string path = Path.Combine(NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.AppPath, "Log\\" + DateTime.Now.ToString("yyyy-MM-dd") + " wslognoauth.txt");
                using (StreamWriter sw = new StreamWriter(path, true))
                {
                    sw.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}", cl.CallTime.ToString("yyyy-MM-dd HH:mm:ss.ffff"), cl.CompanyIdentifier, cl.LocationIdentifier, cl.ServiceName, cl.ServiceFunction, cl.Called.ToString());
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }

        private static void ReloadSettings()
        {
            try
            {
                string path = Path.Combine(NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.AppPath, "WebServices\\wsloggersettings.xml");
                if (File.Exists(path))
                {
                    XmlDocument settings = new XmlDocument();
                    settings.Load(path);

                    _serviceNameFilter = settings.DocumentElement.GetAttribute("servicenamefilter");
                    _serviceMethodFilter = settings.DocumentElement.GetAttribute("servicemethodfilter");
                    _companyFilter = settings.DocumentElement.GetAttribute("companyfilter");
                    _locationFilter = settings.DocumentElement.GetAttribute("locationfilter");

                    return;
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }

            _serviceMethodFilter = string.Empty;
            _serviceNameFilter = string.Empty;
            _locationFilter = string.Empty;
            _companyFilter = string.Empty;
        }

        public class CallLog
        {
            public DateTime CallTime;
            public string CompanyIdentifier;
            public string LocationIdentifier;
            public string ServiceName;
            public string ServiceFunction;
            public bool Called;
        }
    }
}