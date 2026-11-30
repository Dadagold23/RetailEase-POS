using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class LaborChangeTracking
    {

        public enum LaborCategory
        {
            Employee = 0,
            EmployeeSchedule = 0
        }


        private bool _pendingChange;

        public bool PendingChange
        {
            get { return _pendingChange; }
            set { _pendingChange = value; }
        }

        private DateTime _publishDate;

        public DateTime PublishDate
        {
            get { return _publishDate; }
            set { _publishDate = value; }
        }
        


        public static void TrackLaborChange(string companyId, string locationIdentifier, LaborCategory category, bool pendingChange, bool updatePublishDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@LaborCategory", SqlDbType.Int);
                prm[1].Value = (int)category;
                prm[2] = new SqlParameter("@PendingChange", SqlDbType.Bit);
                prm[2].Value = pendingChange;
                prm[3] = new SqlParameter("@LastPublish", SqlDbType.DateTime);
                if (updatePublishDate)
                {
                    prm[3].Value = DateTime.Now;
                }
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LaborChangeTracking_Save", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static LaborChangeTracking GetChangeTracking(string companyId, string locationIdentifier, LaborCategory category)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@LaborCategory", SqlDbType.Int);
                prm[1].Value = (int)category;
                
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LaborChangeTracking_Get", prm);
                LaborChangeTracking lct= new LaborChangeTracking();
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    lct.PendingChange = Convert.ToBoolean(ds.Tables[0].Rows[0]["PendingChange"]);
                    if (ds.Tables[0].Rows[0]["LastPublish"] != DBNull.Value)
                    {
                        lct.PublishDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["LastPublish"]);
                    }
                }

                return lct;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
