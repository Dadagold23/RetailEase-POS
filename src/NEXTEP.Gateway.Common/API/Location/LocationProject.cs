using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.Location
{
    public class LocationProject
    {
        public int LocationProjectId { get; set; }
        public Guid LocationId { get; set; }
        public string ProjectId { get; set; }
        public int LocationProjectTypeId { get; set; }
        public string Description{ get; set; }
        public int LocationProjectVerticalId { get; set; }
        public Guid SalesRepUserId { get; set; }
        public DateTime ClosedDate { get; set; }
        public decimal OneTimeFee { get; set; }
        public decimal OneTimeDiscount { get; set; }
        public decimal AnnualFee { get; set; }
        public decimal AnnualDiscount { get; set; }
        public decimal Commission { get; set; }

        /// <summary>
        /// return all project for display in a grid
        /// </summary>
        public static DataTable GetProjects(string locationId)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;
            DataTable dt = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationProject_Search", prm);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }

        public static void Delete(int locationProjectId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("LocationProjectId", locationProjectId, DbType.Int32, ParameterDirection.Input);
            Utilities.Database.ExecuteMynextep("LocationProject_Delete", paramList);
        }

        public static LocationProject GetById(int locationProjectId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("LocationProjectId", locationProjectId, DbType.Int32, ParameterDirection.Input);
            LocationProject lp = Utilities.Database.QueryMynextep<LocationProject>("LocationProject_Get", paramList).FirstOrDefault();
            return lp;
        }

        public void Save()
        {
            bool insert = LocationProjectId <= 0;

            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            if (insert)
            {
                paramList.Add("LocationProjectId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                paramList.Add("LocationId", LocationId, DbType.Guid, ParameterDirection.Input);
            }
            else
            {
                paramList.Add("LocationProjectId", LocationProjectId, DbType.Int32, ParameterDirection.Input);
            }

            paramList.Add("ProjectId", ProjectId, DbType.AnsiString, ParameterDirection.Input, 50);
            paramList.Add("LocationProjectTypeId", LocationProjectTypeId, DbType.Int32, ParameterDirection.Input);
            paramList.Add("Description", Description, DbType.AnsiString, ParameterDirection.Input, 50);
            paramList.Add("LocationProjectVerticalId", LocationProjectVerticalId, DbType.Int32);
            paramList.Add("SalesRepUserId", SalesRepUserId, DbType.Guid, ParameterDirection.Input);
            paramList.Add("ClosedDate", ClosedDate, DbType.DateTime, ParameterDirection.Input);
            paramList.Add("OneTimeFee", OneTimeFee, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("OneTimeDiscount", OneTimeDiscount, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("AnnualFee", AnnualFee, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("AnnualDiscount", AnnualDiscount, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("Commission", Commission, DbType.Decimal, ParameterDirection.Input);
            paramList.Add("LastChangedUserId", Users.GetCurrentLoggedInUserId(), DbType.Guid, ParameterDirection.Input);

            int ret;
            if (insert)
            {
                ret = Utilities.Database.ExecuteMynextep("LocationProject_Insert", paramList);
                LocationProjectId = paramList.Get<Int32>("LocationProjectId");
            }
            else
            {
                ret = Utilities.Database.ExecuteMynextep("LocationProject_Update", paramList);
            }
        }
    }
}
