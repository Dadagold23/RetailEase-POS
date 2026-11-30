using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.IO;

namespace NEXTEP.Gateway.Common.Process
{
    public class TempFileCleanUp
    {
        private static TempFileCleanUp _cleanUp;
        private volatile static bool _processingEvents = false;
        private static string _appPath;

        private System.Threading.Timer _eventCheck;

        /// <summary>
        /// returns the single instance of the TempFileCleanUp class.
        /// </summary>
        /// <returns></returns>
        public static TempFileCleanUp GetProcess()
        {
            if (_cleanUp == null)
            {
                _cleanUp = new TempFileCleanUp();
            }

            return _cleanUp;
        }

        /// <summary>
        /// Starts execution of the process
        /// </summary>
        public void Start(string appPath)
        {
            //timer fire every X seconds to process/age events
            _appPath = appPath;
            _eventCheck = new System.Threading.Timer(new TimerCallback(DeleteFiles));
            _eventCheck.Change(0, 1000 * 60 * 10); //delete files every 10 minutes

            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The TempFileCleanUp process is now running. Path: " + _appPath);

            //remove all temp files when the server starts back up...
            DeleteAllTempFiles();
        }

        /// <summary>
        /// Stops the process from executing
        /// </summary>
        public void Stop()
        {
            _eventCheck.Change(Timeout.Infinite, Timeout.Infinite);
            _eventCheck.Dispose();
            _eventCheck = null;

           Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The TempFileCleanUp process had stopped");
        }


        /// <summary>
        /// This method is called on a timer to process any alerts that are waiting to fire
        /// </summary>
        private void DeleteFiles(object state)
        {
            //check just in case timers start overlapping!
            if (_processingEvents)
            {
               Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "TempFileCleanUp events are overlapping! Need to increase the delay or change processing");
                return;
            }

            try
            {
                _processingEvents = true;

                foreach (string fileName in Directory.GetFiles(Common.Utilities.WebFilePathUtility.MediaTempPath))
                {
                    if (File.GetLastAccessTime(fileName).AddMinutes(30) <= DateTime.Now)
                    {
                        try
                        {
                            File.Delete(fileName);
                        }
                        catch (Exception ex) //could throw exception if file is locked, etc
                        {
                            Common.API.Logger.Publish(ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                _processingEvents = false;
            }
        }

        public void DeleteAllTempFiles()
        {
            try
            {
                string tempPath = Common.Utilities.WebFilePathUtility.MediaTempPath;
                foreach (string fileName in Directory.GetFiles(tempPath))
                {
                    File.Delete(fileName);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public void DeleteTempFilesForSession(string sessionId)
        {
            try
            {
                string tempPath = Common.Utilities.WebFilePathUtility.MediaTempPath;
                foreach (string fileName in Directory.GetFiles(tempPath))
                {
                    if (fileName.Contains(sessionId))
                    {
                        File.Delete(fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// creates a random temp file path for the session (does not actually create the file but gives a name of a file you could create without worrying about a conflict)
        /// </summary>
        public string CreateTempFileForSession(string sessionId, string fileName)
        {
            return CreateTempFileForSession(sessionId, fileName, true);
        }

        public string CreateTempFileForSession(string sessionId, string fileName, bool useGuid)
        {
            string tempPath = Common.Utilities.WebFilePathUtility.MediaTempPath;
            string path = string.Empty;

            if (useGuid)
            {
                path = Path.Combine(tempPath, sessionId + Guid.NewGuid().ToString() + fileName);
            }
            else
            {
                path = Path.Combine(tempPath, sessionId + fileName);
            }

            return path;
        }

        public string CreateTempFileForMenuImages(string locationIdentifier, string fileName)
        {
            string tempPath = Common.Utilities.WebFilePathUtility.MediaTempPath;
            return Path.Combine(tempPath, locationIdentifier + "_" + fileName);
        }

        public string GetTempFolderPath()
        {
            return Common.Utilities.WebFilePathUtility.MediaTempPath;
        }

    }
}
