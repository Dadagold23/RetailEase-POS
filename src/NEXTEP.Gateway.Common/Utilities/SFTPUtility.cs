using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using Renci.SshNet;

namespace NEXTEP.Gateway.Common.Utilities
{
    public enum FTPType
    {
        FTP,
        FTPS,
        SFTP
    }

    public class SFTPUtility
    {

        /// <summary>
        /// validates that a sftp connection can be made to the give host/user/password
        /// </summary>
        public static bool ValidateConnection(string host, string userName, string password, string path)
        {
            try
            {
                SFTPParts parts = ParseHost(host);
                API.Logger.Publish(Log.LogLevel.Informational, $"Validating SFPT connection on host: {host}, user: {userName}. pwd length: {password.Length}");
                using (SftpClient client = new SftpClient(parts.Host, parts.Port, userName, password))
                {
                    client.Connect();
                    if (!string.IsNullOrWhiteSpace(path))
                    {
                        client.Exists(path);
                    }
                    API.Logger.Publish(Log.LogLevel.Informational, $"Validating SFPT connection on host: {host}, user: {userName}. pwd length: {password.Length} - SUCCESSFULL!");

                    return true;
                }
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }

            API.Logger.Publish(Log.LogLevel.Informational, $"Validating SFPT connection on host: {host}, user: {userName}. pwd length: {password.Length} - FAILED!");
            return false;
        }

        public static void UploadFile(string hostAndPath, string userName, string password, Stream stream, string fileName)
        {
            SFTPParts parts = ParseHost(hostAndPath);

            using (SftpClient client = new SftpClient(parts.Host, parts.Port, userName, password))
            {
                client.Connect();
                if (parts.Path.Length > 0)
                {
                    if (parts.Path.EndsWith("/"))
                    {
                        fileName = parts.Path + fileName;
                    }
                    else
                    {
                        fileName = parts.Path + "/" + fileName;
                    }
                }
                client.UploadFile(stream, fileName, true);
            }

        }

        public static byte[] DownloadFile(string hostAndPath, string userName, string password, string fileName)
        {
            SFTPParts parts = ParseHost(hostAndPath);
            byte[] data = new byte[0];

            using (SftpClient client = new SftpClient(parts.Host, parts.Port, userName, password))
            {

                using (MemoryStream ms = new MemoryStream())
                {
                    client.Connect();
                    if (parts.Path.Length > 0 && parts.Path != "/")
                    {
                        if (parts.Path.EndsWith("/"))
                        {
                            fileName = parts.Path + fileName;
                        }
                        else
                        {
                            fileName = parts.Path + "/" + fileName;
                        }
                    }
                    client.DownloadFile(fileName, ms);

                    data = ms.ToArray();
                }
            }

            return data;
        }

        public struct SFTPParts
        {
            public string Host;
            public string Path;
            public int Port;
        }

        public static SFTPParts ParseHost(string host)
        {

            SFTPParts ftpparts = new SFTPParts()
            {
                Port = 22, //default ssh port
                Path = string.Empty
            };

            try
            {

                bool containsScheme = false;
                if (host.StartsWith("sftp://"))
                {
                    containsScheme = true;
                }
                else
                {
                    host = "sftp://" + host;
                }

                Uri SFTPuri = new Uri(host);

                if (containsScheme)
                {
                    ftpparts.Host = "sftp://" + SFTPuri.Host;
                }
                else
                {
                    ftpparts.Host = SFTPuri.Host;
                }

                ftpparts.Port = SFTPuri.Port;
                ftpparts.Path = SFTPuri.PathAndQuery;

            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }

            return ftpparts;
        }
        public static SFTPParts ParseHost(string host, FTPType type)
        {
            // default ports
            int ftpTypePort = 80;
            if(type == FTPType.FTP)
            {
                ftpTypePort = 21;
            }
            else if(type == FTPType.FTPS)
            {
                ftpTypePort = 443;
            }
            else
            {
                ftpTypePort = 22;
            }
            SFTPParts ftpparts = new SFTPParts()
            {
                Port = ftpTypePort,
                Path = string.Empty
            };
            try
            {
                bool containsScheme = false;
                if(host.StartsWith("sftp://"))
                {
                    containsScheme = true;
                }
                else
                {
                    host = "sftp://" + host;
                }

                Uri SFTPuri = new Uri(host);

                if(containsScheme)
                {
                    ftpparts.Host = "sftp://" + SFTPuri.Host;
                }
                else
                {
                    ftpparts.Host = SFTPuri.Host;
                }
                ftpparts.Port = SFTPuri.Port;
                ftpparts.Path = SFTPuri.PathAndQuery;
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
            return ftpparts;
        }

        public static string ConcatHostPortPath(string host, string port, string path)
        {
            if (string.IsNullOrWhiteSpace(host))
                return string.Empty;
            else
            {
                return $"{host}:{port}{path}";
            }
        }
    }
}
