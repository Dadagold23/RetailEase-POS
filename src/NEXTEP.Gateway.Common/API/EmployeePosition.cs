using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{

    public class EmployeePosition
    {
        public EmployeePosition()
        {

        }

        public static void AddNewEmployeePosition(string locationId, string employeeId, string positionId, double hourlyRate, double overtimeRate, DateTime effectiveDate, bool isPrimary, bool useDefaultRates)
        {
            Locations loc = Locations.GetLocation(locationId);
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[9];
                prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(employeeId);
                prm[1] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(positionId);
                prm[2] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[2].Value = new Guid(locationId);
                prm[3] = new SqlParameter("@HourlyRate", SqlDbType.Money);
                prm[3].Value = hourlyRate;
                prm[4] = new SqlParameter("@OvertimeRate", SqlDbType.Money);
                prm[4].Value = overtimeRate;
                prm[5] = new SqlParameter("@EffectiveDate", SqlDbType.Date);
                prm[5].Value = effectiveDate.Date;
                prm[6] = new SqlParameter("@IsPrimary", SqlDbType.Bit);
                prm[6].Value = isPrimary;
                prm[7] = new SqlParameter("@UseDefaultRates", SqlDbType.Bit);
                prm[7].Value = useDefaultRates;
                prm[8] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[8].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeePosition_Add", prm);
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }

            finally
            {
                sqlConn.Close();
            }
        }

        public static void Delete(string companyId, int id)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@EmployeePositionId", SqlDbType.Int);
                prm[0].Value = id;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeePosition_Delete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void End(string companyId, int id)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@EmployeePositionId", SqlDbType.Int);
                prm[0].Value = id;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeePosition_End", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Retrieve EmployeePositions for company / location / employee.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="locationId"></param>
        /// <param name="employeeId"></param>
        /// <param name="returnAll">Pass returnAll=1 for all positions regardless of ThroughDate; returnAll=0 returns only currently active positions</param>
        /// <param name="alwaysGet">alwaysGet is an int EmployeePosition row to return no matter what; used for retrieving Legacy or disabled record on existing time entry edit</param>
        /// <returns></returns>
		public static DataSet GetEmployeePositions(string companyId, string locationId, Guid? employeeId, bool returnAll, int? alwaysGet = null)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                if (employeeId != null)
                {
                    prm[0].Value = employeeId.Value;
                }
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(locationId);
                prm[2] = new SqlParameter("@ReturnAll", SqlDbType.Bit);
                prm[2].Value = returnAll;
                prm[3] = new SqlParameter("@AlwaysGet", SqlDbType.Int);
                prm[3].Value = alwaysGet;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Employee_GetPositions", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetEmployeePositionRegularRates(string positionId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(positionId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeePositions_getRegularRates", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetEmployeePositionOvertimeRates(string positionId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(positionId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeePositions_getOvertimeRates", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        //Used for CrunchTime to update the regular and overtime rates which are the same for now
        public static void UpdateEmployeePositionRates(string positionId, string companyId, double newRate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(positionId);
                prm[1] = new SqlParameter("@NewRate", SqlDbType.Money);
                prm[1].Value = newRate;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeePositions_UpdateRates", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }
        public static void UpdateEmployeePositionPrimary(string positionId, string employeeId, string companyId, bool isPrimary)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@PositionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(positionId);
                prm[1] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(employeeId);
                prm[2] = new SqlParameter("@IsPrimary", SqlDbType.Bit);
                prm[2].Value = isPrimary;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeePositions_UpdatePrimary", prm);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
