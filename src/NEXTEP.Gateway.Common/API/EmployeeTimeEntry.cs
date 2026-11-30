using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class EmployeeTimeEntry
    {

        #region Properties

        private Guid _clockInId = Guid.Empty;

        public Guid ClockInId
        {
            get { return _clockInId; }
            set { _clockInId = value; }
        }

        private Guid _clockOutId = Guid.Empty;

        public Guid ClockOutId
        {
            get { return _clockOutId; }
            set { _clockOutId = value; }
        }

        private Guid _employeeId;

        public Guid EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }


        private Guid? _managerId;

        public Guid? ManagerId
        {
            get { return _managerId; }
            set { _managerId = value; }
        }

        public Employee _manager = null;

        public Employee Manager
        {
            get
            {
                if (_managerId != null && _manager == null)
                {
                    return new Employee(_managerId.Value, _companyId);
                }

                return _manager;
            }
        }

        public Employee _employee = null;

        public Employee Employee
        {
            get {
                if (_employeeId != null && _employee == null)
                {
                    return new Employee(_employeeId, _companyId);
                }

                return _employee; 
            }
        }

        private decimal _hourlyRate;

        public decimal HourlyRate
        {
            get { return _hourlyRate; }
            set { _hourlyRate = value; }
        }

		private decimal _overtimeRate;

		public decimal OvertimeRate
		{
			get { return _overtimeRate; }
			set { _overtimeRate = value; }
		}

		private int _employeePositionId;
		public int EmployeePositionId
		{
			get { return _employeePositionId; }
			set { _employeePositionId = value; }
		}

		//private int _positionId;
		//public int PositionId
		//{
		//	get { return _positionId; }
		//	set { _positionId = value; }
		//}

        private DateTime  _clockInDateTime;

        public DateTime  ClockInDateTime
        {
            get { return _clockInDateTime; }
            set { _clockInDateTime = value; }
        }

        private DateTime  _clockOutDateTime;

        public DateTime  ClockOutDateTime
        {
            get { return _clockOutDateTime; }
            set { _clockOutDateTime = value; }
        }


        private string _pcId;

        public string PcId
        {
            get { return _pcId; }
            set { _pcId = value; }
        }


        #endregion

        private string _companyId;

        //create an empty time entry record. set all properties before saving
        public EmployeeTimeEntry(string companyId)
        {
            _companyId = companyId;
        }


        /// <summary>
        /// Add or update the clock in/out records 
        /// </summary>
        public int Save(Users updateUser)
        {
            if (_clockInId == Guid.Empty)
            {
                return CreateTimeEntry(updateUser);
            }
            else
            {
                return UpdateTimeEntry(updateUser);
            }
        }

        /// <summary>
        /// creates a new time entry (matching clock in and clock out). will return non 0 if there is an error
        /// </summary>
        private int CreateTimeEntry(Users updateUser)
        {
            try
            {
                Guid clockInId = Guid.NewGuid();
                Guid clockOutId = Guid.NewGuid();

                SqlConnection con = Utilities.Database.GetTransDBSqlConnectionByIdentifier(Company.GetCompany(_companyId).CompanyIdentifier);
                SqlParameter[] prm = new SqlParameter[8];
                prm[0] = new SqlParameter("@ClockInId", SqlDbType.UniqueIdentifier);
                prm[0].Value = clockInId;
                prm[1] = new SqlParameter("@ClockOutId", SqlDbType.UniqueIdentifier);
                prm[1].Value = clockOutId;
                prm[2] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[2].Value = EmployeeId;
                prm[3] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[3].Value = ClockInDateTime;
                prm[4] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[4].Value = ClockOutDateTime;
                prm[5] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[5].Value = new Guid(updateUser.UserId);
				prm[6] = new SqlParameter("@EmployeePositionId", SqlDbType.Int);
				prm[6].Value = EmployeePositionId;

                prm[7] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[7].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "ClockInOutLog_Create", prm);
                int ret = Convert.ToInt32(prm[7].Value);


                return ret;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return -1;
        }

        /// <summary>
        /// update time entry (matching clock in and clock out). will return non 0 if there is an error
        /// </summary>
        private int UpdateTimeEntry(Users updateUser)
        {
            try
            {
                SqlConnection con = Utilities.Database.GetTransDBSqlConnectionByIdentifier(Company.GetCompany(_companyId).CompanyIdentifier);
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@ClockInId", SqlDbType.UniqueIdentifier);
                prm[0].Value = ClockInId;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = ClockInDateTime;
                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = ClockOutDateTime;
                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = new Guid(updateUser.UserId);
				prm[4] = new SqlParameter("@EmployeePositionId", SqlDbType.Int);
				prm[4].Value = EmployeePositionId;
                prm[5] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[5].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "ClockInOutLog_Update", prm);
                int ret = Convert.ToInt32(prm[5].Value);
             

                return ret;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return -1;
        }

        public static bool Delete(Locations location, Guid clockInId, Users updateUser)
        {
            try
            {
                SqlConnection con = Utilities.Database.GetTransDBSqlConnectionByIdentifier(location.CompanyIdentifier);
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@ClockInId", SqlDbType.UniqueIdentifier);
                prm[0].Value = clockInId;
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(updateUser.UserId);

                int ret = SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "ClockInOutLog_Delete", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }

            return true;
        }

        /// <summary>
        /// search for all time entry records.
        /// a time entry record is matching pair of a clock in and clock out for a given user
        /// </summary>
        /// <returns></returns>
        public static DataTable SearchTimeEntry(Locations location, Guid? employeeId, DateTime startDate, DateTime endDate)
        {
            try
            {
                endDate = endDate.AddDays(1);
                SqlConnection con = Utilities.Database.GetTransDBSqlConnectionByIdentifier(location.CompanyIdentifier);
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = location.LocationIdentifier;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;
                prm[3] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[3].Value = employeeId;
                DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "ClockInOutLog_Search", prm);

                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return null;
        }

    }
}
