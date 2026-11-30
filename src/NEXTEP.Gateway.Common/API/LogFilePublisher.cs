using System;
using System.Web;
using System.Threading;
using NEXTEP.Log;
using System.IO;

namespace NEXTEP.Gateway.Common.API
{
    #region Class: LogFilePublisher
    /// <summary>
    /// Summary description for LogFile.
    /// </summary>
    public class LogFilePublisher : IPublisher
    {
        private volatile string _fileName;
        private System.Threading.Timer _logTimer;
        private const string ARCHIVE_FOLDER_NAME = @"Archive";

        public LogFilePublisher()
        {
            CreateLogFileName(null);
        }

        private void CreateLogFileName(object s)
        {
            try
            {
                string logPath = HttpContext.Current.Server.MapPath("~/Log");
                if (!Directory.Exists(logPath))
                {
                    Directory.CreateDirectory(logPath);
                }

                _fileName = string.Format(@"{0}\{1}.log",
                    logPath,
                    DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss"));

                try
                {
                    // Check for logs that need to be archived.
                    LogUtility.ArchiveLogs(logPath, ARCHIVE_FOLDER_NAME, 1);

                    // Check for archived logs older than a year and delete them.
                    LogUtility.DeleteOldArchives(logPath, ARCHIVE_FOLDER_NAME);
                }
                catch (Exception e)
                {
                    Console.WriteLine("An error occurred while archiving and deleting old log files.");
                    Console.WriteLine(e.Message);
                }

                // When s is null that means that this function was called by another function and not by a timer.
                if (s == null)
                {
                    DateTime midnight = DateTime.Now.AddDays(1).Date;
                    TimeSpan dif = midnight.Subtract(DateTime.Now);
                    _logTimer = new Timer(new TimerCallback(CreateLogFileName), DateTime.Now, dif, new TimeSpan(0));
                }
                else
                {
                    _logTimer = new Timer(new TimerCallback(CreateLogFileName), DateTime.Now, new TimeSpan(0, 24, 0, 0), new TimeSpan(0));
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }
        }

        #region IPublisher Members

        public void Publish(LogMessage message)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(_fileName, true))
                {
                    sw.WriteLine("{0}\t{1}", message.TimeStamp.ToString("yyyy-MM-dd HH:mm:ss.ffff"), message.Message);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }
        }

        void NEXTEP.Log.IPublisher.Publish(Exception ex)
        {
            try
            {
                LogException(ex);

                while (ex.InnerException != null)
                {
                    ex = ex.InnerException;
                    LogException(ex);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }
        }

        private void LogException(Exception ex)
        {
            using (StreamWriter sw = new StreamWriter(_fileName, true))
            {
                sw.WriteLine("{0}\tException:\t{1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffff"), ex.Message);
                sw.WriteLine(Environment.NewLine);
                sw.WriteLine("{0}", ex.StackTrace);
                sw.WriteLine(Environment.NewLine);
            }
        }

        #endregion

        public void Setup(object obj)
        {

        }

        public System.Collections.Generic.List<LogFileDetails> RetrieveLogs(DateTime startDate, DateTime endDate)
        {
            return null;
        }
    }
    #endregion
}
