using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace NEXTEP.Gateway.Common.API.Location
{
    public class LocationProjectInvoice
    {
        public int LocationProjectInvoiceId { get; set; }
        public int LocationProjectId { get; set; }
        public string Number{ get; set; }
        public DateTime? InvoiceDate { get; set; }
        public decimal Amount{ get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? CommissionPercent { get; set; }
        public decimal? CommissionAmount { get; set; }
        public DateTime? CommissionPaidDate { get; set; }

        public Guid? LocationId{ get; set; }

        /// <summary>
        /// return all project for display in a grid
        /// </summary>
        public static DataTable GetInvoices(int locationProjectId)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = null;
            DataTable dt = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationProjectId", SqlDbType.Int);
                prm[0].Value = locationProjectId;
                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationProjectInvoice_Search", prm);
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

        public static void Delete(int locationProjectInvoiceId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("LocationProjectInvoiceId", locationProjectInvoiceId, DbType.Int32, ParameterDirection.Input);
            Utilities.Database.ExecuteMynextep("LocationProjectInvoice_Delete", paramList);
        }

        public static LocationProjectInvoice GetById(int locationProjectId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("LocationProjectInvoiceId", locationProjectId, DbType.Int32, ParameterDirection.Input);
            LocationProjectInvoice lp = Utilities.Database.QueryMynextep<LocationProjectInvoice>("LocationProjectInvoice_Get", paramList).FirstOrDefault();
            return lp;
        }

        public static LocationProjectInvoice GetByNumber(string invoiceNumber)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("Number", invoiceNumber, DbType.AnsiString, ParameterDirection.Input, 50);
            LocationProjectInvoice lp = Utilities.Database.QueryMynextep<LocationProjectInvoice>("LocationProjectInvoice_GetByNumber", paramList).FirstOrDefault();
            return lp;
        }

        public void Save()
        {
            bool insert = LocationProjectInvoiceId <= 0;

            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            if (insert)
            {
                paramList.Add("LocationProjectInvoiceId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                paramList.Add("LocationProjectId", LocationProjectId, DbType.Int32);
            }
            else
            {
                paramList.Add("LocationProjectInvoiceId", LocationProjectInvoiceId, DbType.Int32);
            }

            paramList.Add("Number", Number, DbType.AnsiString, ParameterDirection.Input, 50);
            paramList.Add("InvoiceDate", InvoiceDate, DbType.DateTime);

            paramList.Add("Amount", Amount, DbType.Decimal);
            paramList.Add("PaidDate", PaidDate, DbType.DateTime);


            paramList.Add("CommissionPercent", CommissionPercent, DbType.Decimal);
            paramList.Add("CommissionAmount", CommissionAmount, DbType.Decimal);
            paramList.Add("CommissionPaidDate", CommissionPaidDate, DbType.DateTime);
            
            paramList.Add("LastChangedUserId", Users.GetCurrentLoggedInUserId(), DbType.Guid);

            int ret;
            if (insert)
            {
                ret = Utilities.Database.ExecuteMynextep("LocationProjectInvoice_Insert", paramList);
                LocationProjectInvoiceId = paramList.Get<Int32>("LocationProjectInvoiceId");
            }
            else
            {
                ret = Utilities.Database.ExecuteMynextep("LocationProjectInvoice_Update", paramList);
            }
        }
    }
}