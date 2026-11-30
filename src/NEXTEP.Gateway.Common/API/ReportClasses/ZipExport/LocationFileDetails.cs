using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.IO;
using NEXTEP.Utility.Compress;

namespace NEXTEP.Gateway.Common.API.ReportClasses.ZipExport
{
    public class LocationFileDetails : ZipReport
    {

        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[6];
            prm[0] = new SqlParameter("@FromDateTime", SqlDbType.VarChar, 256);
            prm[0].Value = prms[0];
            prm[1] = new SqlParameter("@ToDateTime", SqlDbType.VarChar, 256);
            prm[1].Value = prms[1];
            prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
            prm[2].Value = prms[2];
            prm[3] = new SqlParameter("@RegisterNumber", SqlDbType.VarChar, 3);
            prm[3].Value = prms[3];
            prm[4] = new SqlParameter("@TransBegin", SqlDbType.Int);
            prm[4].Value = prms[4];
            prm[5] = new SqlParameter("@TransEnd", SqlDbType.Int);
            prm[5].Value = prms[5];


            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(prm);
            //ReportResults rs = new Common.API.ReportClasses.ZipExport.ZipResults();
            ZipResults rs = new Common.API.ReportClasses.ZipExport.ZipResults();
            rs.FileName = "EpicorSAFileExport.Zip";
            rs.DataSetName = "Reporting_LocationFileDetails";
            rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_LocationFileDetails", prm);
            return rs;
        }

        protected override string GetFileName()
        {
            return "LocationFileDetails.Zip";
        }

        public static string GenerateZipFiles(Dictionary<string, string> ListOfSAFiles, string tempFilePath, string locationIdentifier)
        {

            if (System.IO.Directory.Exists(tempFilePath))
            {
                System.IO.Directory.Delete(tempFilePath);
            }

            System.IO.Directory.CreateDirectory(tempFilePath);
            List<string> filesToZip = new List<string>();

            // Add all files in the the list to pass to compress utility
            foreach (KeyValuePair<string, string> file in ListOfSAFiles)
            {
                string newFileName = file.Key;
                string newFileContent = file.Value;
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Writing file {0} to disk to generate a zip file" + newFileName + "for location:{1} " + locationIdentifier);
                System.IO.File.WriteAllText(tempFilePath + newFileName, newFileContent);
                filesToZip.Add(Path.Combine(tempFilePath, newFileName));
            }

            string zipFileName = Path.Combine(tempFilePath, "SelectedOrders.zip");
            Compress compressor = new Compress();
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Generating all uploaded files to zip for location:{1} " + locationIdentifier);
            Compress.COMPRESSION_DECOMRESSION_RESULTS result = compressor.CompressIt("", filesToZip.ToArray(), zipFileName, "*.*", false);
            if (result == Compress.COMPRESSION_DECOMRESSION_RESULTS.CDR_SUCCESS)
            {
                // Delete all files with the same date
                foreach (string deleteFileName in filesToZip)
                {
                    if (System.IO.File.Exists(deleteFileName))
                    {
                        System.IO.File.Delete(deleteFileName);
                    }
                }
            }

            return zipFileName;
        }

    }


}

