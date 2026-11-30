using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Configuration;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class Employee
    {
        public enum Genders
        {
            Male = 0,
            Female = 1
        }

        public enum Salutations
        {
            None = 0,
            Mr = 1,
            Ms = 2,
            Mrs = 3
        }

        public enum SQLResults
        {
            Success = 0,
            SaveFail_DuplicateEmployeeNumber = -100,
            DeleteFail_EmployeeTiedToOrders = -101,
            Fail_Other = -1,
            SaveFail_PositionInUser = -102,
            SaveFail_DuplicateEmployeePIN = -103
        }

        #region Fields

        private Guid _employeeId = Guid.Empty;
        private string _firstName;
        private string _lastName;
        private string _ssn;
        private Genders _gender;
        private DateTime _dateOfBirth = DateTime.MaxValue;
        private string _address1;
        private string _address2 = string.Empty;
        private string _city;
        private string _state;
        private string _zip;
        private string _phone = string.Empty;
        private string _mobilePhone = string.Empty;
        private string _email = string.Empty;
        private string _employeeNumber;
        private string _employeePIN;
        private DateTime _hireDate = DateTime.MaxValue;
        private DateTime _releaseDate = DateTime.MaxValue;
        private bool _active;
        private bool _biometrics;
        private bool _card;
        private Salutations _salutation;
        private Guid _roleId;
        //
        private string _companyId;
        private string _locationIdentifier;
        private Guid _userId = Guid.Empty;
        private string _crunchTimeDisplayName = string.Empty;

        #endregion

        #region Constructors

        /// <summary>
        /// Empty employee record. Set all properties prior to save.
        /// </summary>
        public Employee(string companyId, string locationIdentifier, Guid userId)
        {
            _companyId = companyId;
            _locationIdentifier = locationIdentifier;
            _userId = userId;
        }

        /// <summary>
        /// Initializes an employee object with data from the db.
        /// </summary>
        public Employee(Guid employeeId, string companyId)
        {
            _companyId = companyId;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[0].Value = employeeId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Employee_GetEmployee", prm);

                _employeeId = employeeId;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];

                    _locationIdentifier = dr["LocationNumber"].ToString();

                    FirstName = dr["FirstName"].ToString();
                    LastName = dr["LastName"].ToString();

                    SSN = (dr["SSN"] != DBNull.Value) ? dr["SSN"].ToString() : null;

                    if (dr["Gender"] != DBNull.Value)
                    {
                        Gender = (Genders)dr["Gender"];
                    }

                    if (dr["DOB"] != DBNull.Value)
                    {
                        DateOfBirth = Convert.ToDateTime(dr["DOB"]);
                    }

                    if (dr["Address1"] != DBNull.Value)
                    {
                        Address1 = dr["Address1"].ToString();
                    }

                    if (dr["Address2"] != DBNull.Value)
                    {
                        Address2 = dr["Address2"].ToString();
                    }

                    if (dr["City"] != DBNull.Value)
                    {
                        City = dr["City"].ToString();
                    }
                    if (dr["State"] != DBNull.Value)
                    {
                        State = dr["State"].ToString();
                    }
                    if (dr["Zip"] != DBNull.Value)
                    {
                        Zip = dr["Zip"].ToString();
                    }

                    if (dr["Phone"] != DBNull.Value)
                    {
                        Phone = dr["Phone"].ToString();
                    }

                    if (dr["MobilePhone"] != DBNull.Value)
                    {
                        MobilePhone = dr["MobilePhone"].ToString();
                    }

                    if (dr["Email"] != DBNull.Value)
                    {
                        Email = dr["Email"].ToString();
                    }

                    if (dr["EmployeeNumber"] != DBNull.Value)
                    {
                        EmployeeNumber = dr["EmployeeNumber"].ToString();
                    }

                    if (dr.Table.Columns.Contains("EmployeePIN") && dr["EmployeePIN"].ToString().Length != 0)
                    {
                        EmployeePIN = dr["EmployeePIN"].ToString();
                    }

                    if (dr["HireDate"] != DBNull.Value)
                    {
                        HireDate = Convert.ToDateTime(dr["HireDate"]);
                    }

                    if (dr["ReleaseDate"] != DBNull.Value)
                    {
                        ReleaseDate = Convert.ToDateTime(dr["ReleaseDate"]);
                    }

                    if (dr["RoleId"] != DBNull.Value)
                    {
                        // This is soley to handle legacy data.
                        RoleId = (Guid)dr["RoleId"];
                    }

                    Active = Convert.ToBoolean(dr["Active"]);

                    if (dr["UseCardAuthentication"] is DBNull)
                    {
                        Card = false;
                    }
                    else
                    {
                        Card = Convert.ToBoolean(dr["UseCardAuthentication"]);
                    }


                    if (dr["UseBiometric"] is DBNull)
                    {
                        Biometrics = false;
                    }
                    else
                    {
                        Biometrics = Convert.ToBoolean(dr["UseBiometric"]);
                    }

                    Salutation = (Salutations)dr["Salutation"];
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
        public static Guid getEmployeeId(string crunchTimeEmployeeNumber, string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;
            Guid employeeId;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@EmployeeNumber", SqlDbType.VarChar, 32);
                prm[0].Value = crunchTimeEmployeeNumber;

                prm[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 16);
                prm[1].Value = locationIdentifier;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Employee_GetCrunchTimeEmployee", prm);

                DataRow dr;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    dr = ds.Tables[0].Rows[0];
                    employeeId = new Guid(dr["EmployeeId"].ToString());
                }
                else
                {
                    employeeId = Guid.Empty;
                }
            }
            finally
            {
                sqlConn.Close();
            }
            return employeeId;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the employee id (GUID).
        /// </summary>
        public Guid EmployeeId
        {
            get { return _employeeId; }
        }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public string CrunchTimeDisplayName
        {
            get { return _crunchTimeDisplayName; }
            set { _crunchTimeDisplayName = value; }
        }

        /// <summary>
        /// Gets or sets the Social Security Number.
        /// </summary>
        public string SSN
        {
            get { return _ssn; }
            set { _ssn = value; }
        }

        /// <summary>
        /// Gets or sets the gender.
        /// </summary>
        public Genders Gender
        {
            get { return _gender; }
            set { _gender = value; }
        }

        /// <summary>
        /// Gets or sets the date of birth.
        /// </summary>
        public DateTime DateOfBirth
        {
            get { return _dateOfBirth; }
            set { _dateOfBirth = value; }
        }

        /// <summary>
        /// Gets or sets the first line of the address.
        /// </summary>
        public string Address1
        {
            get { return _address1; }
            set { _address1 = value; }
        }

        /// <summary>
        /// Gets or sets the second line of the address.
        /// </summary>
        public string Address2
        {
            get { return _address2; }
            set { _address2 = value; }
        }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        public string State
        {
            get { return _state; }
            set { _state = value; }
        }

        /// <summary>
        /// Gets or sets the postal code (zip).
        /// </summary>
        public string Zip
        {
            get { return _zip; }
            set { _zip = value; }
        }

        /// <summary>
        /// Gets or sets the land phone number.
        /// </summary>
        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        /// <summary>
        /// Gets or sets the mobile phone number.
        /// </summary>
        public string MobilePhone
        {
            get { return _mobilePhone; }
            set { _mobilePhone = value; }
        }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        /// <summary>
        /// Gets or sets the employee number.
        /// </summary>
        public string EmployeeNumber
        {
            get { return _employeeNumber; }
            set { _employeeNumber = value; }
        }

        /// <summary>
        /// Gets or sets the employee PIN.
        /// </summary>
        public string EmployeePIN
        {
            get { return _employeePIN; }
            set { _employeePIN = value; }
        }

        /// <summary>
        /// Gets or sets the employee's hire date.
        /// </summary>
        public DateTime HireDate
        {
            get { return _hireDate; }
            set { _hireDate = value; }
        }

        /// <summary>
        /// Gets or sets the employee's release date.
        /// </summary>
        public DateTime ReleaseDate
        {
            get { return _releaseDate; }
            set { _releaseDate = value; }
        }

        /// <summary>
        /// Gets or sets whether the employee is active.
        /// </summary>
        public bool Active
        {
            get { return _active; }
            set { _active = value; }
        }

        /// <summary>
        /// Gets or sets whether the employee uses biometrics.
        /// </summary>
        public bool Biometrics
        {
            get { return _biometrics; }
            set { _biometrics = value; }
        }

        /// <summary>
        /// Gets or sets whether the employee uses card authentication.
        /// </summary>
        public bool Card
        {
            get { return _card; }
            set { _card = value; }
        }

        /// <summary>
        /// Gets or sets the employee salutation.
        /// </summary>
        public Salutations Salutation
        {
            get { return _salutation; }
            set { _salutation = value; }
        }

        /// <summary>
        /// Gets or sets the employee's role id (GUID).
        /// </summary>
        public Guid RoleId
        {
            get { return _roleId; }
            set { _roleId = value; }
        }

        /// <summary>
        /// Gets the location identifier as the 8 characters long unique code.
        /// </summary>
        public string LocationIdentifier
        {
            get { return _locationIdentifier; }
            set { _locationIdentifier = value; }
        }


        /// <summary>
        /// Gets the Location object this employee is bound with.
        /// </summary>
        public Locations Location
        {
            get
            {
                return API.Locations.GetLocation(_companyId, _locationIdentifier);
            }
        }

        #endregion

        /// <summary>
        /// Will insert or update the record...
        /// </summary>
        public SQLResults Save(API.Users updatUser)
        {
            try
            {
                SQLResults result = SQLResults.Success;
                if (_employeeId == Guid.Empty)
                {
                    //insert...
                    result = CreateEmployee(Guid.NewGuid(), updatUser);
                }
                else
                {
                    //udpate...
                    result = UpdateEmployee(updatUser);
                }

                if (result == SQLResults.Success)
                {
                    LaborChangeTracking.TrackLaborChange(_companyId, _locationIdentifier, LaborChangeTracking.LaborCategory.Employee, true, false);
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return SQLResults.Fail_Other;
            }
        }

        private SQLResults CreateEmployee(Guid employeeId, Users updateUser)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[28];
                prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[0].Value = employeeId;

                prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[1].Value = _locationIdentifier;

                prm[2] = new SqlParameter("@FirstName", SqlDbType.VarChar, 50);
                prm[2].Value = FirstName;

                prm[3] = new SqlParameter("@LastName", SqlDbType.VarChar, 50);
                prm[3].Value = LastName;

                prm[4] = new SqlParameter("@SSN", SqlDbType.VarChar, 10);
                prm[4].Value = (SSN != null && SSN.Length > 0) ? SSN : null;

                prm[5] = new SqlParameter("@Gender", SqlDbType.Int);
                prm[5].Value = (int)Gender;

                prm[6] = new SqlParameter("@DOB", SqlDbType.DateTime);
                if (_dateOfBirth != null && _dateOfBirth != DateTime.MaxValue)
                {
                    prm[6].Value = _dateOfBirth;
                }

                prm[7] = new SqlParameter("@Address1", SqlDbType.VarChar, 128);
                prm[7].Value = Address1;

                prm[8] = new SqlParameter("@Address2", SqlDbType.VarChar, 128);
                prm[8].Value = (Address2.Length > 0) ? Address2 : null;

                prm[9] = new SqlParameter("@City", SqlDbType.VarChar, 50);
                prm[9].Value = City;

                prm[10] = new SqlParameter("@State", SqlDbType.VarChar, 2);
                prm[10].Value = State;

                prm[11] = new SqlParameter("@Zip", SqlDbType.VarChar, 10);
                prm[11].Value = Zip;

                prm[12] = new SqlParameter("@Phone", SqlDbType.VarChar, 20);
                prm[12].Value = (Phone.Length > 0) ? Phone : null;

                prm[13] = new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20);
                prm[13].Value = (MobilePhone.Length > 0) ? MobilePhone : null;

                prm[14] = new SqlParameter("@Email", SqlDbType.VarChar, 128);
                prm[14].Value = (Email.Length > 0) ? Email : null;

                prm[15] = new SqlParameter("@EmployeeNumber", SqlDbType.VarChar, 50);
                prm[15].Value = EmployeeNumber;

                prm[16] = new SqlParameter("@EmployeePIN", SqlDbType.VarChar, 50);
                prm[16].Value = EmployeePIN;

                prm[17] = new SqlParameter("@HireDate", SqlDbType.DateTime);
                if (HireDate != null && HireDate != DateTime.MaxValue)
                {
                    prm[17].Value = HireDate;
                }

                prm[18] = new SqlParameter("@ReleaseDate", SqlDbType.DateTime);
                if (ReleaseDate != null && ReleaseDate != DateTime.MaxValue)
                {
                    prm[18].Value = ReleaseDate;
                }

                prm[19] = new SqlParameter("@Active", SqlDbType.Bit);
                prm[19].Value = Active;

                prm[20] = new SqlParameter("@Salutation", SqlDbType.Int);
                prm[20].Value = (int)Salutation;

                prm[21] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[21].Value = _roleId;

                prm[22] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[22].Value = new Guid(updateUser.UserId);

                prm[23] = new SqlParameter("@Biometrics", SqlDbType.Int);
                prm[23].Value = (Biometrics ? 1 : 0);

                prm[24] = new SqlParameter("@Card", SqlDbType.Int);
                prm[24].Value = (Card ? 1 : 0);

                prm[25] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[25].Direction = ParameterDirection.ReturnValue;

                prm[26] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                if (_userId != Guid.Empty)
                {
                    prm[26].Value = _userId;
                }
                else
                {
                    prm[26].Value = Users.GetCurrentLoggedInUserId();
                }

                prm[27] = new SqlParameter("@CrunchTimeDisplayName", SqlDbType.VarChar, 150);
                prm[27].Value = _crunchTimeDisplayName;

                try
                {
                    // Commit changes to the db.
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Employee_CreateEmployee", prm);
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(ex);
                }

                int ret = Convert.ToInt32(prm[25].Value);
                if (ret == 0)
                {
                    _employeeId = employeeId;
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateEmployeeNumber;
                    }
                    else if (ret == -102)
                    {
                        return SQLResults.SaveFail_PositionInUser;
                    }
                    else if (ret == -103)
                    {
                        return SQLResults.SaveFail_DuplicateEmployeePIN;
                    }
                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private SQLResults UpdateEmployee(Users updateUser)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[27];
                prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _employeeId;

                prm[1] = new SqlParameter("@FirstName", SqlDbType.VarChar, 50);
                prm[1].Value = FirstName;

                prm[2] = new SqlParameter("@LastName", SqlDbType.VarChar, 50);
                prm[2].Value = LastName;

                prm[3] = new SqlParameter("@SSN", SqlDbType.VarChar, 10);
                prm[3].Value = (SSN != null) ? SSN : null;

                prm[4] = new SqlParameter("@Gender", SqlDbType.Int);
                prm[4].Value = (int)Gender;

                prm[5] = new SqlParameter("@DOB", SqlDbType.DateTime);
                if (_dateOfBirth != null && _dateOfBirth != DateTime.MaxValue)
                {
                    prm[5].Value = _dateOfBirth;
                }

                prm[6] = new SqlParameter("@Address1", SqlDbType.VarChar, 128);
                prm[6].Value = Address1;

                prm[7] = new SqlParameter("@Address2", SqlDbType.VarChar, 128);
                prm[7].Value = (Address2.Length > 0) ? Address2 : null;

                prm[8] = new SqlParameter("@City", SqlDbType.VarChar, 50);
                prm[8].Value = City;

                prm[9] = new SqlParameter("@State", SqlDbType.VarChar, 2);
                prm[9].Value = State;

                prm[10] = new SqlParameter("@Zip", SqlDbType.VarChar, 10);
                prm[10].Value = Zip;

                prm[11] = new SqlParameter("@Phone", SqlDbType.VarChar, 20);
                prm[11].Value = (Phone.Length > 0) ? Phone : null; ;

                prm[12] = new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20);
                prm[12].Value = (MobilePhone.Length > 0) ? MobilePhone : null; ;

                prm[13] = new SqlParameter("@Email", SqlDbType.VarChar, 128);
                prm[13].Value = (Email.Length > 0) ? Email : null; ;

                prm[14] = new SqlParameter("@EmployeeNumber", SqlDbType.VarChar, 50);
                prm[14].Value = EmployeeNumber;

                prm[15] = new SqlParameter("@EmployeePIN", SqlDbType.VarChar, 50);
                prm[15].Value = EmployeePIN;

                prm[16] = new SqlParameter("@HireDate", SqlDbType.DateTime);
                if (HireDate != null && HireDate != DateTime.MaxValue)
                {
                    prm[16].Value = HireDate;
                }

                prm[17] = new SqlParameter("@ReleaseDate", SqlDbType.DateTime);
                if (ReleaseDate != null && ReleaseDate != DateTime.MaxValue)
                {
                    prm[17].Value = ReleaseDate;
                }

                prm[18] = new SqlParameter("@Active", SqlDbType.Bit);
                prm[18].Value = Active;

                prm[19] = new SqlParameter("@Salutation", SqlDbType.Int);
                prm[19].Value = (int)Salutation;

                prm[20] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[20].Value = _roleId;


                prm[21] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[21].Value = new Guid(updateUser.UserId);


                prm[22] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[22].Direction = ParameterDirection.ReturnValue;

                prm[23] = new SqlParameter("@Biometrics", SqlDbType.Int);
                prm[23].Value = (Biometrics ? 1 : 0);

                prm[24] = new SqlParameter("@Card", SqlDbType.Int);
                prm[24].Value = (Card ? 1 : 0);

                prm[25] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[25].Value = Users.GetCurrentLoggedInUserId();

                prm[26] = new SqlParameter("@CrunchTimeDisplayName", SqlDbType.VarChar, 150);
                prm[26].Value = _crunchTimeDisplayName;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Employee_UpdateEmployee", prm);
                int ret = Convert.ToInt32(prm[22].Value);

                if (ret == 0)
                {
                    // TODO: move the schedule stuff to employee positions
                    //Modules.DataBaseType dbType = Modules.GetDataBaseTypeByCompanyIdentifier(Company.GetCompany(_companyId).CompanyIdentifier);

                    //if (dbType != Modules.DataBaseType.Deli)
                    //{
                    //	//if the hourly rate change then a new employee schedule should be sent down.
                    //	bool updateSchedule = false;
                    //	if (_oldHourlyRate == null && _hourlyRate != null)
                    //	{
                    //		updateSchedule = true;
                    //	}
                    //	else if (_oldHourlyRate != null && _hourlyRate == null)
                    //	{
                    //		updateSchedule = true;
                    //	}
                    //	else if (_oldHourlyRate != null && _hourlyRate != null && _oldHourlyRate.Value != _hourlyRate.Value)
                    //	{
                    //		updateSchedule = true;
                    //	}

                    //	if (updateSchedule)
                    //	{
                    //		EmployeeSchedule.Publish(_companyId, _locationIdentifier);
                    //	}
                    //}

                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateEmployeeNumber;
                    }
                    else if (ret == -102)
                    {
                        return SQLResults.SaveFail_PositionInUser;
                    }
                    else if (ret == -103)
                    {
                        return SQLResults.SaveFail_DuplicateEmployeePIN;
                    }
                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static DataSet GetEmployeesForLocation(string companyId, string locationIdentifier, bool includeInActive, string searchString)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@IncludeInActive", SqlDbType.Bit);
                prm[1].Value = includeInActive;
                prm[2] = new SqlParameter("@SearchString", SqlDbType.VarChar, 50);
                prm[2].Value = searchString;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Employee_GetEmployeesForLocation", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }



        public static SQLResults Delete(Guid employeeId, string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                prm[0].Value = employeeId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Employee_DeleteEmployee", prm);
                int ret = Convert.ToInt32(prm[1].Value);

                if (ret == 0)
                {
                    LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.Employee, true, false);
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -101)
                    {
                        return SQLResults.DeleteFail_EmployeeTiedToOrders;
                    }

                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Writes out the employee.xml file given the companyid and locationidentifier passed in.
        /// 
        /// sample xml that will be written out: 
        ///<EMPLOYEES>
        /// <EMPLOYEE guid="" pin="1234" firstname="" lastname="" />
        ///</EMPLOYEES>
        ///
        /// </summary>
        public static bool WriteXml(XmlWriter writer, string companyId, string locationIdentifier)
        {
            try
            {
                Modules.DataBaseType dbType = Modules.GetDataBaseTypeByCompanyIdentifier(Company.GetCompany(companyId).CompanyIdentifier);
                Locations loc = Locations.GetLocation(companyId, locationIdentifier);
                DataSet ds = GetEmployeesForLocation(companyId, locationIdentifier, false, string.Empty);
                writer.WriteStartElement("EMPLOYEES");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    writer.WriteStartElement("EMPLOYEE");
                    writer.WriteAttributeString("guid", dr["EmployeeId"].ToString());
                    writer.WriteAttributeString("number", dr["EmployeeNumber"].ToString());
                    writer.WriteAttributeString("pin", dr["EmployeePIN"].ToString());
                    writer.WriteAttributeString("firstname", (dr["FirstName"] != DBNull.Value) ? dr["FirstName"].ToString() : string.Empty);
                    writer.WriteAttributeString("lastname", (dr["LastName"] != DBNull.Value) ? dr["LastName"].ToString() : string.Empty);
                    writer.WriteAttributeString("role", (dr["RoleId"] != DBNull.Value) ? dr["RoleId"].ToString() : string.Empty);

                    writer.WriteAttributeString("usecard", (dr["UseCardAuthentication"] != DBNull.Value) ? (dr["UseCardAuthentication"].ToString() == "1" ? "true" : "false") : "false");

                    if (dbType != Modules.DataBaseType.Deli)
                    {

                        writer.WriteAttributeString("usebiometrics", (dr["UseBiometric"] != DBNull.Value) ? (dr["UseBiometric"].ToString() == "1" ? "true" : "false") : "false");

                        //open up the positions and check if any are driver. if so send them along.
                        DataSet positions = EmployeePosition.GetEmployeePositions(companyId, loc.LocationId, new Guid(dr["EmployeeId"].ToString()), false);
                        if (positions.Tables.Count > 0 && positions.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow posRow in positions.Tables[0].Rows)
                            {
                                if (Convert.ToBoolean(posRow["Enabled"]))
                                {
                                    writer.WriteStartElement("POSITION");
                                    writer.WriteAttributeString("employeepositionid", posRow["EmployeePositionId"].ToString());
                                    writer.WriteAttributeString("id", posRow["PositionId"].ToString());
                                    writer.WriteAttributeString("name", posRow["PositionName"].ToString());
                                    writer.WriteAttributeString("code", posRow["PositionCode"].ToString());
                                    writer.WriteAttributeString("istimeoff", Convert.ToBoolean(posRow["IsTimeOff"]).ToString().ToLower());
                                    writer.WriteAttributeString("isdriver", Convert.ToBoolean(posRow["IsDriver"]).ToString().ToLower());
                                    writer.WriteAttributeString("hourlyrate", (posRow["HourlyRate"] != DBNull.Value) ? Convert.ToDecimal(posRow["HourlyRate"]).ToString("0.00") : "0.00");
                                    writer.WriteAttributeString("overtimerate", (posRow["OvertimeRate"] != DBNull.Value) ? Convert.ToDecimal(posRow["OvertimeRate"]).ToString("0.00") : "0.00");
                                    writer.WriteAttributeString("isprimary", posRow["IsPrimary"].ToString());
                                    writer.WriteAttributeString("effectivedate", posRow["EffectiveDate"].ToString());
                                    writer.WriteAttributeString("throughdate", (posRow["ThroughDate"] == DBNull.Value) ? "" : posRow["ThroughDate"].ToString());
                                    writer.WriteEndElement();
                                }
                            }
                        }
                    }

                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
        }


        public static bool PublishEmployees(string companyId, string locationIdentifier)
        {
            bool success = true;
            try
            {

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                XmlWriter writer = XmlTextWriter.Create(sb);
                writer.WriteStartElement("SAVEEMPLOYEES");
                writer.WriteAttributeString("locationid", locationIdentifier);
                success = WriteXml(writer, companyId, locationIdentifier);
                writer.WriteEndElement();
                writer.Close();

                if (success)
                {
                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.LoadXml(sb.ToString());

                    Company publishCompany = Company.GetCompany(companyId);
                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(publishCompany.CompanyIdentifier, locationIdentifier, doc.DocumentElement);

                    // Track that the publish happened.
                    LaborChangeTracking.TrackLaborChange(companyId, locationIdentifier, LaborChangeTracking.LaborCategory.Employee, true, true);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                success = false;
            }

            return success;
        }
    }
}
