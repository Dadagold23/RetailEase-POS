using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Common.Enumerations;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class CashierSummary
    {
        public string Title { get; set; }
        public double Value { get; set; }
        public string Format { get; set; }
        public int Sequence { get; set; }

        public CashierSummary()
        {
        }

        public CashierSummary(DataRow dr)
        {

            if (dr != null)
            {
                if (dr["title"] != null && !string.IsNullOrEmpty(dr["title"].ToString()))
                {
                    this.Title = dr["title"].ToString();
                }

                if (dr["format"] != null && !string.IsNullOrEmpty(dr["format"].ToString()))
                {
                    this.Format = dr["format"].ToString();
                }

                if (dr["Sequence"] != null && !string.IsNullOrEmpty(dr["Sequence"].ToString()))
                {
                    int nSequence = 0;

                    if (int.TryParse(dr["Sequence"].ToString(), out nSequence))
                    {
                        this.Sequence = nSequence;
                    }
                }

                if (dr["Value"] != null && !string.IsNullOrEmpty(dr["Value"].ToString()))
                {
                    double dValue = 0.0;

                    if (double.TryParse(dr["Value"].ToString(), out dValue))
                    {
                        this.Value = dValue;
                    }
                }
            }
        }

    }

    public class DrawerAssignmentStatus
    {
        public Guid AssignmentId { get; set; }
        public Guid DrawerLogId { get; set; }
        public Guid LocationId { get; set; }
        public bool IsBalanced { get; set; }
        public bool IsBalanceInProgress { get; set; }
        public string Cashier { get; set; }
        public string Device { get; set; }
        public DrawerAssignmentTypes.DrawerActions Action { get; set; }
        public int DrawerId { get; set; }
        public double OverUnderAmount { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public DrawerAssignmentStatus()
        {
        }

        public DrawerAssignmentStatus(DataRow dr)
        {

            if (dr != null)
            {
                if (dr["AssignmentId"] != null && !string.IsNullOrEmpty(dr["AssignmentId"].ToString()))
                {
                    this.AssignmentId = new Guid(dr["AssignmentId"].ToString());
                }

                if (dr["DrawerLogId"] != null && !string.IsNullOrEmpty(dr["DrawerLogId"].ToString()))
                {
                    this.DrawerLogId = new Guid(dr["DrawerLogId"].ToString());
                }

                if (dr["LocationID"] != null && !string.IsNullOrEmpty(dr["LocationID"].ToString()))
                {
                    this.LocationId = new Guid(dr["LocationID"].ToString());
                }

                if (dr["Cashier"] != null && !string.IsNullOrEmpty(dr["Cashier"].ToString()))
                {
                    this.Cashier = dr["Cashier"].ToString();
                }

                if (dr["Device"] != null && !string.IsNullOrEmpty(dr["Device"].ToString()))
                {
                    this.Device = dr["Device"].ToString();
                }

                if (dr["Status"] != null && !string.IsNullOrEmpty(dr["Status"].ToString()))
                {
                    int nStatus = 0;

                    if (int.TryParse(dr["Status"].ToString(), out nStatus))
                    {
                        this.Action = (DrawerAssignmentTypes.DrawerActions)nStatus;
                    }
                }

                if (dr["IsBalanced"] != null && !string.IsNullOrEmpty(dr["IsBalanced"].ToString()))
                {
                    bool bIsBalanaced = false;

                    if (bool.TryParse(dr["IsBalanced"].ToString(), out bIsBalanaced))
                    {
                        this.IsBalanced = bIsBalanaced;
                    }
                }

                if (dr["IsBalanceInProgress"] != null && !string.IsNullOrEmpty(dr["IsBalanceInProgress"].ToString()))
                {
                    bool bIsBalanceInProgress = false;

                    if (bool.TryParse(dr["IsBalanceInProgress"].ToString(), out bIsBalanceInProgress))
                    {
                        this.IsBalanceInProgress = bIsBalanceInProgress;
                    }
                }

                if (dr["DrawerId"] != null && !string.IsNullOrEmpty(dr["DrawerId"].ToString()))
                {
                    int nDrawerId = 0;

                    if (int.TryParse(dr["DrawerId"].ToString(), out nDrawerId))
                    {
                        this.DrawerId = nDrawerId;
                    }
                }

                if (dr["OverUnderAmount"] != null && !string.IsNullOrEmpty(dr["OverUnderAmount"].ToString()))
                {
                    double dOverUnder = 0.0;

                    if (double.TryParse(dr["OverUnderAmount"].ToString(), out dOverUnder))
                    {
                        this.OverUnderAmount = dOverUnder;
                    }
                }

                if (dr["StartTime"] != null && !string.IsNullOrEmpty(dr["StartTime"].ToString()))
                {
                    this.StartTime = DateTime.Parse(dr["StartTime"].ToString());
                }

                if (dr["EndTime"] != null && !string.IsNullOrEmpty(dr["EndTime"].ToString()))
                {
                    this.EndTime = DateTime.Parse(dr["EndTime"].ToString());
                }
            }
        }

    }

    public class DrawerMaintenance
    {
        public static List<DrawerAssignmentStatus> GetDrawerAssignments(string sCompanyId, string sLocationId, DateTime dtStartDate, DateTime dtEndDate)
        {
            List<DrawerAssignmentStatus> lstDrawerAssignments = new List<DrawerAssignmentStatus>();

            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(sCompanyId);

            if (!string.IsNullOrEmpty(sLocationId))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[3];

                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier, 10);
                    prm[0].Value = new Guid(sLocationId);

                    prm[1] = new SqlParameter("@StartDateTime", SqlDbType.DateTime);
                    prm[1].Value = dtStartDate;

                    prm[2] = new SqlParameter("@EndDateTime", SqlDbType.DateTime);
                    prm[2].Value = dtEndDate;

                    DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "DrawerMaintenance_GetAssignmentsByDateRange", prm);

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            DrawerAssignmentStatus das = new DrawerAssignmentStatus(dr);

                            if (das != null)
                            {
                                lstDrawerAssignments.Add(das);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Logger.Publish(Log.LogLevel.Informational, "DrawerMaintenance - GetDrawerAssignments Catch: " + ex.ToString());
                }
                finally
                {
                    sqlConn.Close();
                }
            }

            return lstDrawerAssignments;
        }

        public static void GetDrawerAssignmentTenders(string sDrawerAssignmentId )
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

            if (!string.IsNullOrEmpty(sDrawerAssignmentId))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[3];

                    prm[0] = new SqlParameter("@DrawerAssignmentId", SqlDbType.UniqueIdentifier, 10);
                    prm[0].Value = new Guid(sDrawerAssignmentId);

                    DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetMenuStatus", prm);

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                    }

                }
                catch (Exception ex)
                {
                    Logger.Publish(Log.LogLevel.Informational, "DrawerMaintenance - GetDrawerAssignments Catch: " + ex.ToString());
                }
                finally
                {
                    sqlConn.Close();
                }
            }
        }

        public static List<CashierSummary> RunDailyReportByCashierAsXML(string sCompanyId, string sLocationId, Guid drawerAssignmentLogId, DateTime dtStartDate, DateTime dtEndDate, bool bOmitBalance = false)
        {
            List<CashierSummary> lstCashierSummary = new List<CashierSummary>();

            DataSet ds = RunDailyReportByCashier(sCompanyId, sLocationId, drawerAssignmentLogId, dtStartDate, dtEndDate, bOmitBalance);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    CashierSummary cs = new CashierSummary(dr);

                    if (cs != null)
                    {
                        lstCashierSummary.Add(cs);
                    }
                }
            }

            return lstCashierSummary;
        }

        public static DataSet RunDailyReportByCashier(string sCompanyId, string sLocationId, Guid drawerAssignmentLogId, DateTime dtStartDate, DateTime dtEndDate, bool bOmitBalance = false)
        {
            DataSet ds = new DataSet();

            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(sCompanyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
                prm[0].Value = dtStartDate;
                prm[1] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
                prm[1].Value = dtEndDate;
                prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[2].Value = sLocationId;
                prm[3] = new SqlParameter("@DrawerAssignmentLogId", SqlDbType.UniqueIdentifier);
                prm[3].Value = drawerAssignmentLogId;
                prm[4] = new SqlParameter("@OmitBalance", SqlDbType.Bit);
                prm[4].Value = bOmitBalance;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reporting_LocalCashierSummary", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "DrawerMaintenance - RunDailyReportByCashier Catch: " + ex.ToString());
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }

        public static void ProcessDrawerBalance(string sCompanyId, string sLocationId, string sAssignmentId, string sUserId, double dAmount, double dTipAmount)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnectionByIdentifier(sCompanyId);

            try
            {
                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(sLocationId);

                prm[1] = new SqlParameter("@AssignmentId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(sAssignmentId);

                prm[2] = new SqlParameter("@Amount", SqlDbType.Decimal);
                prm[2].Value = dAmount;

                prm[3] = new SqlParameter("@TipAmount", SqlDbType.Decimal);
                prm[3].Value = dTipAmount;

                prm[4] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = new Guid(sUserId);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "DrawerMaintenance_BalanceDrawer", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "DrawerMaintenance - ProcessDrawerLog Catch: " + ex.ToString());
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
