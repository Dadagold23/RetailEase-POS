using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Web.Hosting;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class WebFilePathUtility
    {

        private static string _appPath;

        public static void SetAppPath(string appPath)
        {
            _appPath = appPath;
        
            if (!Directory.Exists(MediaTempPath))
            {
                Directory.CreateDirectory(MediaTempPath);
            }
        }

        public static string AppPath
        {
            get
            {
                return _appPath;
            }
        }

        /// <summary>
        /// return the full absolute path of the passed in file in the webfolder
        /// </summary>
        public static string GetFilePath(string webFolder, string fileName)
        {
            if (webFolder.Length > 0)
            {
                return Path.Combine(_appPath, Path.Combine(webFolder, fileName));
            }
            else
            {
                return Path.Combine(_appPath, fileName);
            }
        }

        /// <summary>
        /// returns the contents of the passed in folder/file as a string.
        /// will return null if the file doesn't exist
        /// </summary>
        public static string GetFileContents(string webFolder, string fileName)
        {
            string filePath = GetFilePath(webFolder, fileName);
            if (File.Exists(filePath))
            {
                return File.ReadAllText(filePath);
            }

            return null;
        }


        public static string MediaTempPath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Properties.Settings.Default.MediaTempPath))
                {
                    return Properties.Settings.Default.MediaTempPath;
                }
                else
                {
                    return Path.Combine(_appPath, "tmpFiles");
                }
            }
        }

        /// <summary>
        /// returns a temp path that is unique to this session and file name. A file can be safely saved to the returned path for use later
        /// </summary>
        public static string GetTempFileName(string sessionId, string fileName, bool useGuid)
        {
            return Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(sessionId, fileName, useGuid);
        }


    }
}
