using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using System.Web.Caching;
using System.Web.SessionState;
using System.Collections.Generic;
using NEXTEP.Common.Enumerations;
using System.Xml;
using System.IO;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;
using System.Linq;

namespace NEXTEP.Gateway.Common.API
{
	public struct LocationMaster
	{
		public Guid LocationMasterId;
		public string Name;
	}


	public enum SupportStateType
	{
		Active,
        ServiceHold,
		SupportHold,
        FutureArchive,
        Archive
	}

    public enum DeliveryMethod : int
    {
        NotSet = -100,
        StartTime = -1,
        Email = 0,
        DirectFax = 1,
        DirectPrint = 2,
        DirectPOS = 3,
        SMS = 4,
        DeliveryFailure = 5
    }

	public class Locations : IDisposable
	{
	
		#region Properties

        private bool disposed = false;
        
       
		/// <summary>
		/// Gets or sets the location id as GUID string.
		/// </summary>
        public string LocationId { get; set; }
        
		/// <summary>
		/// Gets or sets the company id as GUID string.
		/// </summary>
        public string CompanyId { get; set; }
        
		private string _CompanyIdentifier;
		/// <summary>
		/// Gets the company identifier (3 character code)
		/// </summary>
		public string CompanyIdentifier
		{
			get
			{
				if (_CompanyIdentifier == null || _CompanyIdentifier.Length == 0)
				{
					Company comp = Common.API.Company.GetCompany(CompanyId);
					if (Company != null)
					{
						_CompanyIdentifier = Company.CompanyIdentifier;
					}
					else
					{
						_CompanyIdentifier = "UNKOWN";
					}
				}

				return _CompanyIdentifier;
			}
		}

		/// <summary>
		/// Helper to get the company object that this locatoin belongs too.
		/// </summary>
		public Company Company
		{
			get
			{
				if (this.CompanyId != null)
				{
					return Company.GetCompany(this.CompanyId);
				}

				return null;
			}
		}
		
        private string _LocationMasterId;
		/// <summary>
		/// Gets or sets the Location Master Id as GUID string.
		/// </summary>
        public string LocationMasterId
        {
            get
            {   // If _LocationMasterId isn't set yet, try getting it based on LocationId if that's set
                if (String.IsNullOrEmpty(_LocationMasterId) && ! (String.IsNullOrEmpty(LocationId) || String.IsNullOrEmpty(CompanyId)))
                {
                    _LocationMasterId = GetLocationMasterId(LocationId, CompanyId);
                }
                return _LocationMasterId;
            }
            set
            {
                _LocationMasterId = value;
            }
        }

        // Get LocationMasterId from transaction database for a given LocationId / CompanyId - used by LocationMasterId get or can be used on its own
        public string GetLocationMasterId(string locationId, string companyId)
        {
            string locationMasterId = null;

            if(! (String.IsNullOrEmpty(locationId) || String.IsNullOrEmpty(companyId)))
            {
			    SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(companyId);
                if (sqlConn != null)
                {
			        try
			        {
				        SqlParameter[] prm = new SqlParameter[1];
				        prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar);
				        prm[0].Value = locationId;
				        locationMasterId = (string)SqlHelper.ExecuteScalar(sqlConn, CommandType.Text, "SELECT CAST(dbo.Location_GetLocationMaster(@LocationId) AS varchar(50))", prm);
			        }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
			        finally
			        {
				        sqlConn.Close();
			        }
			    }
			}
            
            return locationMasterId;
        }

		private Themes _theme;
		public Themes Theme
		{
			get
			{
				if (_theme == null)
				{
                    _theme = new Themes(ThemeId);
				}

				return _theme;
			}
		}

		/// <summary>
		/// Gets or sets the location identifier meant as the 8 characters long unique code.
		/// </summary>
        public string LocationIdentifier { get; set; }

        public string QuickBooksId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Fax2 { get; set; }
        public SoftwareLicenseType SoftwareLicense { get; set; }
        public bool IsOrderDeliveryEnabled { get; set; }
        public bool IsFranchise { get; set; }
        public string Description { get; set; }
        public string Directions { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string ThemeId { get; set; }
        public SupportLevelEnum SupportLevel { get; set; }
        public bool IsPopulated { get; set; }
        public bool IsPreview { get; set; }
        public string Notes { get; set; }
        public int TimeZoneId { get; set; }
        public DateTime VersionExclusionStartDate { get; set; }
        public DateTime VersionExclusionEndDate { get; set; }
        public string VersionExclusionReason { get; set; }
		public string GuestInformation { get; set; }

        /// <summary>
        /// will return the time zone that this location is located in
        /// </summary>
        public TimeZone CurrentTimeZone
        {
            get
            {
                return TimeZone.GetTimeZoneById(TimeZoneId);
            }
        }

        private bool _sowsLoaded = false;
        private DataTable _statementsOfWork = null;
        public DataTable StatementsOfWork
        {
            get
            {
                if (!_sowsLoaded)
                {
                    _statementsOfWork = LoadStatementsOfWork();
                    _sowsLoaded = true;
                }

                return _statementsOfWork;
            }
            set
            {
                _sowsLoaded = true;
                _statementsOfWork = value;
            }
        }
		
		/// <summary>
		/// the number of days a location can stay online without reporting to mynextep for licensing updates
		/// </summary>
		public int GracePeriod { get; set; }

        public bool IsFutureArchiveDisabled { get; set; }

        public bool AllowMobileOrdering { get; set; }

        public SupportStateType SupportState { get; set; }

		private DataTable _DeliveryTasks;
		public DataTable DeliveryTasks
		{
			get
			{
				//changed to only load tasks when needed.
				if (_DeliveryTasks == null)
				{
					LoadDeliveryTasks();
				}

				return _DeliveryTasks;
			}
            set
            {
                _DeliveryTasks = value;
            }
		}

		private MapPoint _geoLocation = null;
		private bool _geoAttempted = false;
		public MapPoint GeoLocation
		{
			get
			{
				//if there is no geo location, but the address is set, attempt to pull the geo from the geo service and save it.
				if (_geoLocation == null && !_geoAttempted)
				{
					string address;
					if (!string.IsNullOrEmpty(this.AddressLine1))
					{
						address = this.AddressLine1 + ", " + this.City ?? string.Empty + ", " + this.State ?? string.Empty + " " + this.PostalCode ?? string.Empty;
					}
					else if (!string.IsNullOrEmpty(this.City))
					{
						address = this.City + ", " + this.State ?? string.Empty + " " + this.PostalCode ?? string.Empty;
					}
					else
					{
						address = this.State ?? string.Empty + " " + this.PostalCode ?? string.Empty;
					}

					_geoLocation = MapPoint.GetMapPointFromAddressNew(address);

					if (LocationId != null)
					{
						this.UpdateLatLon();
					}

					if (_geoLocation == null)
					{
                        if (this.Company != null)
                        {
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Locations.GeoLocation - unable to geocode company: " + this.Company.Name + ", location: " + this.Name + "/" + this.LocationIdentifier + ", address: " + address ?? string.Empty);
                        }
                        else
                        {
                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Locations.GeoLocation - unable to geocode location: " + this.Name + "/" + this.LocationIdentifier + ", address: " + address ?? string.Empty);
                        }
					}

					_geoAttempted = true;
				}

				return _geoLocation;
			}
			set { _geoLocation = value; }
		}


		private System.Collections.Generic.Dictionary<int, NutritionalInfo> _nutritionInfos;

		public System.Collections.Generic.Dictionary<int, NutritionalInfo> NutritionalInfos
		{
			get
			{
				if (_nutritionInfos == null)
				{
					_nutritionInfos = NutritionalInfo.GetAllNutritionalInfoDictionary(new Guid(LocationId));
				}

				return _nutritionInfos;
			}
		}

	   public bool OnHardwareSupport
		{
			get {
                if (StatementsOfWork.Rows.Count > 0)
                {
                    DateTime minDate = DateTime.MinValue;

                    foreach (DataRow dr in StatementsOfWork.Rows)
                    {
                        LocationStatementOfWork sow = new LocationStatementOfWork(dr);
                        if (sow.HardwareExpirationDate != null && sow.HardwareExpirationDate.Value > minDate)
                        {
                            minDate = sow.HardwareExpirationDate.Value;
                        }
                    }

                    return (minDate >= DateTime.Now);
                }

                return false;
			}
		}
		
		public bool OnSoftwareSupport
		{
			get
			{
                if (StatementsOfWork.Rows.Count > 0)
                {
                    DateTime minDate = DateTime.MinValue;

                    foreach (DataRow dr in StatementsOfWork.Rows)
                    {
                        LocationStatementOfWork sow = new LocationStatementOfWork(dr);
                        if (sow.SoftwareExpirationDate != null && sow.SoftwareExpirationDate.Value > minDate)
                        {
                            minDate = sow.SoftwareExpirationDate.Value;
                        }
                    }

                    return (minDate >= DateTime.Now);
                }

                return false;
			}
		}

        /// <summary>
        /// will reutrn true if the current time is within the location's paid for support hours
        /// will also return false of the locatin or company is on support hold
        /// </summary>
        public bool IsCurrentlyWithinSupportedHours
        {
            get
            {
                if (SupportState != SupportStateType.Active || Company.SupportState != SupportStateType.Active)
                {
                    return false;//always return false if not active or on support hold
                }

                DateTime today = DateTime.Now;
                switch (SupportLevel)
                {
                    case SupportLevelEnum.Gold:
                        if (today.DayOfWeek == DayOfWeek.Saturday || today.DayOfWeek == DayOfWeek.Sunday || today < DateTime.Today.AddHours(8) || today > DateTime.Today.AddHours(20))
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    case SupportLevelEnum.Platinum:
                        if (today < DateTime.Today.AddHours(8) || today > DateTime.Today.AddHours(20))
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    case SupportLevelEnum.Diamond:
                        return true;
					case SupportLevelEnum.CBORD:
						return false;
                }

                return false;
            }
        }

       
		#endregion

		#region Constructors
		public Locations()
		{
			SoftwareLicense = SoftwareLicenseType.Subscription;
			GracePeriod = 14;
            IsFutureArchiveDisabled = false;

            _statementsOfWork = GetNewSOWTable(); //new List<LocationStatementOfWork>(1);
		}

		public Locations(string LocationId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds = new DataSet();

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
				prm[0].Value = LocationId;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetLocationByLocationId", prm);
				DataRow dr = ds.Tables[0].Rows[0];

				PopulateFromDataRow(dr);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public Locations(string locationIdentifier, string companyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds;

			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 128);
				prm[0].Value = locationIdentifier;
				prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 128);
				prm[1].Value = companyId;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetLocationByLocationIdentifier", prm);
				if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
				{
					DataRow dr = ds.Tables[0].Rows[0];
					PopulateFromDataRow(dr);
				}
			}
			finally
			{
				sqlConn.Close();
			}
		}

        public void PopulateFromDataRow(DataRow dr)
        {
            _sowsLoaded = false;

            this.LocationId = dr["LocationId"].ToString();

            if (dr.Table.Columns.Contains("CompanyId"))
            {
                this.CompanyId = dr["CompanyId"].ToString();
            }

            this.Name = dr["Name"].ToString();

            if (dr.Table.Columns.Contains("LocationIdentifier"))
            {
                this.LocationIdentifier = dr["LocationIdentifier"].ToString();
            }
            else if (dr.Table.Columns.Contains("LocationNumber"))
            {
                this.LocationIdentifier = dr["LocationNumber"].ToString();
            }

            this.ThemeId = dr["ThemeId"].ToString();

            if (dr.Table.Columns.Contains("AddressLine1"))
            {
                this.AddressLine1 = dr["AddressLine1"].ToString();
            }
            else if (dr.Table.Columns.Contains("Address"))
            {
                this.AddressLine1 = dr["Address"].ToString();
            }

            if (dr.Table.Columns.Contains("AddressLine2"))
            {
                this.AddressLine2 = dr["AddressLine2"].ToString();
            }
            else if (dr.Table.Columns.Contains("Address2"))
            {
                this.AddressLine2 = dr["Address2"].ToString();
            }

            this.City = dr["City"].ToString();
            this.State = dr["State"].ToString();

            if (dr.Table.Columns.Contains("PostalCode"))
            {
                this.PostalCode = dr["PostalCode"].ToString();
            }
            else if (dr.Table.Columns.Contains("Zip"))
            {
                this.PostalCode = dr["Zip"].ToString();
            }

            if (dr.Table.Columns.Contains("Country"))
            {
                this.Country = dr["Country"].ToString();
            }

            this.Phone = dr["Phone"].ToString();
            this.Fax = dr["Fax"].ToString();
            this.Fax2 = dr["Fax2"].ToString();

            if (dr["TimezoneId"] != DBNull.Value)
            {
                this.TimeZoneId = Convert.ToInt32(dr["TimezoneId"].ToString());
            }

            bool approved = Convert.ToBoolean(dr["IsApproved"].ToString());
            bool serviceHold = false;
            bool supportHold = Convert.ToBoolean(dr["IsSupportHold"].ToString());
            bool futureArchive = false;

            if (dr.Table.Columns.Contains("IsServiceHold"))
            {
                serviceHold = Convert.ToBoolean(dr["IsServiceHold"].ToString());
            }

            if (dr.Table.Columns.Contains("IsFutureArchive"))
            {
                futureArchive = Convert.ToBoolean(dr["IsFutureArchive"].ToString());
            }

            if (!approved)
            {
                SupportState = SupportStateType.Archive;
            }
            else if (serviceHold)
            {
                SupportState = SupportStateType.ServiceHold;
            }
            else if (supportHold)
            {
                SupportState = SupportStateType.SupportHold;
            }
            else if (futureArchive)
            {
                SupportState = SupportStateType.FutureArchive;
            }
            else
            {
                SupportState = SupportStateType.Active;
            }


            this.IsOrderDeliveryEnabled = Convert.ToBoolean(dr["IsOrderDeliveryEnabled"].ToString());

            if (dr.Table.Columns.Contains("SupportLevel") 
                && dr["SupportLevel"] != DBNull.Value && dr["SupportLevel"] != null)
            {
                this.SupportLevel = (SupportLevelEnum)Enum.Parse(typeof(SupportLevelEnum), dr["SupportLevel"].ToString());
            }
            else
            {
                this.SupportLevel = SupportLevelEnum.Gold;
            }


            if (dr.Table.Columns.Contains("Directions")
                && dr["Directions"] != DBNull.Value && dr["Directions"] != null)
            {
                Directions = dr["Directions"].ToString();
            }
            else
            {
                Directions = String.Empty;
            }

            if (dr.Table.Columns.Contains("Description")
                && dr["Description"] != DBNull.Value && dr["Description"] != null)
            {
                Description = dr["Description"].ToString();
            }
            else
            {
                Description = String.Empty;
            }

            if (dr.Table.Columns.Contains("Email")
                && dr["Email"] != DBNull.Value && dr["Email"] != null)
            {
                Email = dr["Email"].ToString();
            }
            else
            {
                Email = String.Empty;
            }

            if (dr.Table.Columns.Contains("IsFranchise")
                && dr["IsFranchise"] != null
                && dr["IsFranchise"] != DBNull.Value )
            {
                IsFranchise = Convert.ToBoolean(dr["IsFranchise"].ToString());
            }

            //set hte map point if lat/lon are set
            if (dr["Lat"] != DBNull.Value && dr["Lon"] != DBNull.Value
                && Convert.ToDouble(dr["Lat"]) != 0 && Convert.ToDouble(dr["Lon"]) != 0)
            {
                this.GeoLocation = new MapPoint(Convert.ToDouble(dr["Lat"]), Convert.ToDouble(dr["Lon"]));
            }

            if (dr.Table.Columns.Contains("Notes")
                && dr["Notes"] != null
                && dr["Notes"] != DBNull.Value)
            {
                Notes = dr["Notes"].ToString();
            }
            else
            {
                Notes = String.Empty;
            }

            if (dr.Table.Columns.Contains("QuickBooksId")
                && dr["QuickBooksId"] != null
                && dr["QuickBooksId"] != DBNull.Value)
            {
                QuickBooksId = dr["QuickBooksId"].ToString();
            }
            else
            {
                QuickBooksId = String.Empty;
            }

            if (dr.Table.Columns.Contains("IsPreview"))
            {
                IsPreview = Convert.ToBoolean(dr["IsPreview"].ToString());
            }            

            if (dr.Table.Columns.Contains("SoftwareLicense"))
            {
                SoftwareLicense = (SoftwareLicenseType)Convert.ToInt32(dr["SoftwareLicense"]);
            }

            if (dr.Table.Columns.Contains("GracePeriod"))
            {
                GracePeriod = Convert.ToInt32(dr["GracePeriod"]);
            }

            if ( dr.Table.Columns.Contains("IsFutureArchiveDisabled"))
            {
                IsFutureArchiveDisabled = ( Convert.ToInt32(dr["IsFutureArchiveDisabled"]) == 1 ) ? true : false;
            }

            if (dr.Table.Columns.Contains("AllowMobileOrdering")
                && dr["AllowMobileOrdering"] != null
                && !string.IsNullOrEmpty(dr["AllowMobileOrdering"].ToString()))
            {
                AllowMobileOrdering = (Convert.ToInt32(dr["AllowMobileOrdering"]) == 1) ? true : false;
            }

            VersionExclusionStartDate = DateTime.MinValue;
            VersionExclusionEndDate = DateTime.MinValue;
            VersionExclusionReason = string.Empty;
            if (dr.Table.Columns.Contains("VersionExclusionStartDate") &&
                (dr["VersionExclusionStartDate"] != DBNull.Value))
            {
                VersionExclusionStartDate = (DateTime)dr["VersionExclusionStartDate"];
            }
            if (dr.Table.Columns.Contains("VersionExclusionEndDate") &&
                (dr["VersionExclusionEndDate"] != DBNull.Value))
            {
                VersionExclusionEndDate = (DateTime)dr["VersionExclusionEndDate"];
            }
            if (dr.Table.Columns.Contains("VersionExclusionReason") &&
                (dr["VersionExclusionReason"] != DBNull.Value))
            {
                VersionExclusionReason = dr["VersionExclusionReason"].ToString();
            }

			if (dr.Table.Columns.Contains("GuestInfo") 
				&& dr["GuestInfo"] != null 
				&& dr["GuestInfo"] != DBNull.Value)
			{
				GuestInformation = dr["GuestInfo"].ToString();
			}

			//LoadStatementsOfWork();
			IsPopulated = true;
		}

		#endregion

        public static bool HasDriveThru(Guid locationId, string companyId)
        {
            bool result = false;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@Result", SqlDbType.Bit);
                prm[1].Direction = ParameterDirection.Output;
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Location_HasDriveThru", prm);

                result = Convert.ToBoolean(prm[1].Value);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        private DataTable LoadStatementsOfWork()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(LocationId);
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetStatementsOfWork", prm);


                return ds.Tables[0]; // new List<LocationStatementOfWork>(ds.Tables[0].Rows.Count);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            _sowsLoaded = true;
            return GetNewSOWTable();
        }


        public static DataTable GetNewSOWTable()
        {
            //build a list of all selected locations...
            DataTable sowTable = new DataTable();
            sowTable.Columns.Add("StatementOfWork", typeof(string));
            sowTable.Columns.Add("DeliveryDate", typeof(DateTime));
            sowTable.Columns.Add("SoftwareExpirationDate", typeof(DateTime));
            sowTable.Columns.Add("HardwareExpirationDate", typeof(DateTime));
            sowTable.Columns.Add("MynextepFee", typeof(decimal));
            sowTable.Columns.Add("SoftwareSubscriptionFee", typeof(decimal));
            sowTable.Columns.Add("OnlineOrderingFee", typeof(decimal));
            sowTable.Columns.Add("SoftwareMaintenanceFee", typeof(decimal));
            sowTable.Columns.Add("HardwareMaintenanceFee", typeof(decimal));

            sowTable.Columns.Add("MynextepTerm", typeof(int));
            sowTable.Columns.Add("SoftwareSubscriptionTerm", typeof(int));
            sowTable.Columns.Add("OnlineOrderingTerm", typeof(int));
            sowTable.Columns.Add("SoftwareMaintenanceTerm", typeof(int));
            sowTable.Columns.Add("HardwareMaintenanceTerm", typeof(int));

            sowTable.Columns.Add("Notes", typeof(string));
            sowTable.Columns.Add("IsSoftwareExempt", typeof(bool));
            sowTable.Columns.Add("PaidDate", typeof(DateTime));
            
            return sowTable;
        }

		private void LoadDeliveryTasks()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			
			try
			{
				// get delivery tasks
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 256);
				prm[0].Value = CompanyIdentifier;
				prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 256);
				prm[1].Value = this.LocationIdentifier;
				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationOrderDelivery_GetTasks", prm);
				this._DeliveryTasks = ds.Tables[0];
			}
			finally
			{
				sqlConn.Close();
			}
		}


		#region Methods

		public bool GetIsApproved(Guid LocationId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlCommand cmd = new SqlCommand("Company_GetIsApproved", sqlConn);
				cmd.Parameters.Add("@CompanyId", SqlDbType.UniqueIdentifier);

				SqlParameter p = new SqlParameter("@ReturnValue", SqlDbType.Bit);
				p.Direction = ParameterDirection.ReturnValue;
				cmd.Parameters.Add(p);

				cmd.ExecuteNonQuery();

				return Convert.ToBoolean((p.Value != null) ? ((int)p.Value) : 0);
			}
			finally
			{
				sqlConn.Close();
			}
		}


		public int Create()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[33];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Direction = ParameterDirection.Output;
                
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(this.CompanyId);
				prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
				prm[2].Value = this.Name;
				prm[3] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
				prm[3].Value = this.LocationIdentifier;
				prm[4] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
				prm[4].Value = this.ThemeId;
				prm[5] = new SqlParameter("@AddressLine1", SqlDbType.VarChar, 50);
				prm[5].Value = this.AddressLine1;
				prm[6] = new SqlParameter("@AddressLine2", SqlDbType.VarChar, 50);
				prm[6].Value = this.AddressLine2;
				prm[7] = new SqlParameter("@City", SqlDbType.VarChar, 50);
				prm[7].Value = this.City;
				prm[8] = new SqlParameter("@State", SqlDbType.VarChar, 2);
				prm[8].Value = this.State;
				prm[9] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
				prm[9].Value = this.PostalCode;
				prm[10] = new SqlParameter("@Country", SqlDbType.VarChar, 50);
				prm[10].Value = this.Country;
				prm[11] = new SqlParameter("@Phone", SqlDbType.VarChar, 25);
				prm[11].Value = this.Phone;
				prm[12] = new SqlParameter("@Fax", SqlDbType.VarChar, 50);
				prm[12].Value = this.Fax;
				prm[13] = new SqlParameter("@Fax2", SqlDbType.VarChar, 50);
				prm[13].Value = this.Fax2;
				prm[14] = new SqlParameter("@TimezoneId", SqlDbType.Int);
				prm[14].Value = this.TimeZoneId;
				prm[15] = new SqlParameter("@IsApproved", SqlDbType.Bit);
				prm[15].Value = (SupportState != SupportStateType.Archive);
				prm[16] = new SqlParameter("@SupportLevel", SqlDbType.SmallInt);
				prm[16].Value = this.SupportLevel;
                prm[17] = new SqlParameter("@IsServiceHold", SqlDbType.Bit);
                prm[17].Value = (SupportState == SupportStateType.ServiceHold);
                prm[18] = new SqlParameter("@IsSupportHold", SqlDbType.Bit);
				prm[18].Value = (SupportState == SupportStateType.SupportHold);
                prm[19] = new SqlParameter("@IsFutureArchive", SqlDbType.Bit);
                prm[19].Value = (SupportState == SupportStateType.FutureArchive);
                prm[20] = new SqlParameter("@IsOrderDeliveryEnabled", SqlDbType.Bit);
				prm[20].Value = this.IsOrderDeliveryEnabled;
				prm[21] = new SqlParameter("@Description", SqlDbType.VarChar, 512);
				prm[21].Value = this.Description;
				prm[22] = new SqlParameter("@Directions", SqlDbType.VarChar, 1024);
				prm[22].Value = this.Directions;
				prm[23] = new SqlParameter("@IsFranchise", SqlDbType.Bit);
				prm[23].Value = this.IsFranchise;
				prm[24] = new SqlParameter("@Email", SqlDbType.VarChar, 256);
				prm[24].Value = this.Email;
				prm[25] = new SqlParameter("@IsPreview", SqlDbType.Bit);
				prm[25].Value = IsPreview;
				prm[26] = new SqlParameter("@SoftwareLicense", SqlDbType.Int);
				prm[26].Value = (int)SoftwareLicense;
				prm[27] = new SqlParameter("@GracePeriod", SqlDbType.Int);
				prm[27].Value = GracePeriod;
				prm[28] = new SqlParameter("@Notes", SqlDbType.VarChar ,1024);
				prm[28].Value = Notes;
                prm[29] = new SqlParameter("@QuickBooksId", SqlDbType.VarChar, 128);
                prm[29].Value = QuickBooksId;
                prm[30] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[30].Value = Users.GetCurrentLoggedInUserId();

                prm[31] = new SqlParameter("@SOWs", SqlDbType.Structured);
                prm[31].Value = StatementsOfWork;
                prm[31].TypeName = "LocationSOWType";
				

				prm[32] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
				prm[32].Direction = ParameterDirection.ReturnValue;

				//make empty parameters dbnull
				SqlHelper.NullifyEmptyParameters(prm);

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Locations_CreateLocation", prm);
				LocationId = prm[0].Value.ToString();

                ClearCache(this, false);

                SaveToTransactionDB();

				//do this for force a geo lookup on the address when locations are created...
				_geoAttempted = false;
				MapPoint mp = GeoLocation;

				UpdateLatLon();

				return 0;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return 1;
			}
			finally
			{
				sqlConn.Close();
			}
		}

        public int MyProperty { get; set; }
                                           /// <summary>
                                           /// Save the default xml file data to the locatoin. This used to be in the menu add link on the locatoin grid.
                                           /// </summary>
		public int Update()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[35];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
				prm[0].Value = this.LocationId;
				prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
				prm[1].Value = this.CompanyId;
				prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
				prm[2].Value = this.Name;
				prm[3] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
				prm[3].Value = this.LocationIdentifier;
				prm[4] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
				prm[4].Value = this.ThemeId;
				prm[5] = new SqlParameter("@AddressLine1", SqlDbType.VarChar, 50);
				prm[5].Value = this.AddressLine1;
				prm[6] = new SqlParameter("@AddressLine2", SqlDbType.VarChar, 50);
				prm[6].Value = this.AddressLine2;
				prm[7] = new SqlParameter("@City", SqlDbType.VarChar, 50);
				prm[7].Value = this.City;
				prm[8] = new SqlParameter("@State", SqlDbType.VarChar, 2);
				prm[8].Value = this.State;
				prm[9] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
				prm[9].Value = this.PostalCode;
				prm[10] = new SqlParameter("@Country", SqlDbType.VarChar, 50);
				prm[10].Value = this.Country;
				prm[11] = new SqlParameter("@Phone", SqlDbType.VarChar, 25);
				prm[11].Value = this.Phone;
				prm[12] = new SqlParameter("@Fax", SqlDbType.VarChar, 50);
				prm[12].Value = this.Fax;
				prm[13] = new SqlParameter("@Fax2", SqlDbType.VarChar, 50);
				prm[13].Value = this.Fax2;
				prm[14] = new SqlParameter("@TimezoneId", SqlDbType.Int);
				prm[14].Value = this.TimeZoneId;
				prm[15] = new SqlParameter("@IsApproved", SqlDbType.Bit);
				prm[15].Value = (SupportState != SupportStateType.Archive);
				prm[16] = new SqlParameter("@SupportLevel", SqlDbType.SmallInt);
				prm[16].Value = this.SupportLevel;
                prm[17] = new SqlParameter("@IsServiceHold", SqlDbType.Bit);
                prm[17].Value = (SupportState == SupportStateType.ServiceHold);
                prm[18] = new SqlParameter("@IsSupportHold", SqlDbType.Bit);
				prm[18].Value = (SupportState == SupportStateType.SupportHold);
                prm[19] = new SqlParameter("@IsFutureArchive", SqlDbType.Bit);
                prm[19].Value = (SupportState == SupportStateType.FutureArchive);

                prm[20] = new SqlParameter("@IsOrderDeliveryEnabled", SqlDbType.Bit);
				prm[20].Value = this.IsOrderDeliveryEnabled;

				prm[21] = new SqlParameter("@Description", SqlDbType.VarChar, 512);
				prm[21].Value = this.Description;

				prm[22] = new SqlParameter("@Directions", SqlDbType.VarChar, 1024);
				prm[22].Value = this.Directions;

				prm[23] = new SqlParameter("@IsFranchise", SqlDbType.Bit);
				prm[23].Value = this.IsFranchise;

				prm[24] = new SqlParameter("@Email", SqlDbType.VarChar, 256);
				prm[24].Value = this.Email;

				prm[25] = new SqlParameter("@IsPreview", SqlDbType.Bit);
				prm[25].Value = IsPreview;

				prm[26] = new SqlParameter("@SoftwareLicense", SqlDbType.Int);
				prm[26].Value = (int)SoftwareLicense;
              
				prm[27] = new SqlParameter("@GracePeriod", SqlDbType.Int);
				prm[27].Value = GracePeriod;

				prm[28] = new SqlParameter("@Notes", SqlDbType.VarChar, 1024);
				prm[28].Value = Notes;

                prm[29] = new SqlParameter("@QuickBooksId", SqlDbType.VarChar, 128);
                prm[29].Value = QuickBooksId;
				
				prm[30] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
				prm[30].Value = Users.GetCurrentLoggedInUserId();

                prm[31] = new SqlParameter("@SOWs", SqlDbType.Structured);
                prm[31].Value = StatementsOfWork;
                prm[31].TypeName = "LocationSOWType";

                prm[32] = new SqlParameter("@IsFutureArchiveDisabled", SqlDbType.Bit);
                prm[32].Value = IsFutureArchiveDisabled;

                prm[33] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
				prm[33].Direction = ParameterDirection.ReturnValue;
				
				prm[34] = new SqlParameter("@GuestInformation", SqlDbType.NVarChar, 250);
				prm[34].Value = GuestInformation;


				//make empty parameters dbnull
				SqlHelper.NullifyEmptyParameters(prm);

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Locations_UpdateLocation", prm);

                try
                {
                    SaveToTransactionDB();

                    UpdateLatLon();

                    // if the location is archived then block the location in licensing
                    if (SupportState == SupportStateType.Archive)
                    {
                        string message = "<BLOCKLOCATION />";
                        NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(this.CompanyIdentifier, this.LocationIdentifier, this.Theme.ThemeName, "BlockLocation", message);
                    }
                    else
                    {
                        string message = "<UNBLOCKLOCATION />";
                        NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(this.CompanyIdentifier, this.LocationIdentifier, this.Theme.ThemeName, "UnblockLocation", message);
                    }
                }
                catch (Exception e)
                {
                    Logger.Publish(e);
                }
                

                ClearCache(this, false);

                return 0;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return 1;
			}
			finally
			{
				sqlConn.Close();
			}
		}

        public int UpdateFutureArchive()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
                prm[0].Value = this.LocationId;
                prm[1] = new SqlParameter("@IsApproved", SqlDbType.Bit);
                prm[1].Value = (SupportState != SupportStateType.Archive);
                prm[2] = new SqlParameter("@IsServiceHold", SqlDbType.Bit);
                prm[2].Value = (SupportState == SupportStateType.ServiceHold);
                prm[3] = new SqlParameter("@IsSupportHold", SqlDbType.Bit);
                prm[3].Value = (SupportState == SupportStateType.SupportHold);
                prm[4] = new SqlParameter("@IsFutureArchive", SqlDbType.Bit);
                prm[4].Value = (SupportState == SupportStateType.FutureArchive);
                prm[5] = new SqlParameter("@Notes", SqlDbType.VarChar, 1024);
                prm[5].Value = Notes + " Location with Future Archive status updated on " + DateTime.Now.ToString() + ".";


                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Locations_ArchiveLocation", prm);

                // location is archived. block the location in licensing
                string message = "<BLOCKLOCATION />";
                NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(this.CompanyIdentifier, this.LocationIdentifier, this.Theme.ThemeName, "BlockLocation", message);

                return 0;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return 1;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public bool UpdateLatLon()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SaveToTransactionDBLatLon();

				if (this._geoLocation == null)
				{
					return false;
				}

				//if they were cleared out then whack this geo
				if (_geoLocation.Lat == 0 || _geoLocation.Lon == 0)
				{
					_geoLocation = null;
					_geoAttempted = false;
				}

				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
				prm[0].Value = this.LocationId;
				prm[1] = new SqlParameter("@Lat", SqlDbType.Float);
				prm[2] = new SqlParameter("@Lon", SqlDbType.Float);

				if (this._geoLocation != null)
				{
					prm[1].Value = this._geoLocation.Lat;
					prm[2].Value = this._geoLocation.Lon;
				}
				else
				{
					prm[1].Value = 0;
					prm[2].Value = 0;
				}



				// Execute stored procedure.
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Locations_SaveLatLon", prm);


			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
			return true;
		}


		private void SaveToTransactionDBLatLon()
		{
			if (this._geoLocation == null)
			{
				return;
			}


			SqlConnection conTransDb = Utilities.Database.GetTransDBSqlConnection(CompanyId);
			try
			{
				Themes theme = new Themes(this.ThemeId);

				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
				prm[0].Value = this.LocationIdentifier;
				prm[1] = new SqlParameter("@Lat", SqlDbType.Float);
				prm[2] = new SqlParameter("@Lon", SqlDbType.Float);

				if (this._geoLocation != null)
				{
					prm[1].Value = this._geoLocation.Lat;
					prm[2].Value = this._geoLocation.Lon;
				}

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(conTransDb, CommandType.StoredProcedure, "Locations_SaveLatLon", prm);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				conTransDb.Close();
			}
		}

		private void SaveToTransactionDB()
		{
			SqlConnection conTransDb = Utilities.Database.GetTransDBSqlConnection(CompanyId);

			try
			{
				SqlParameter[] prm = new SqlParameter[20];
				prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
				prm[0].Value = this.Name;
				prm[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
				prm[1].Value = this.LocationIdentifier;
				prm[2] = new SqlParameter("@ThemeId", SqlDbType.VarChar, 256);
				prm[2].Value = this.Theme.ThemeName;
				prm[3] = new SqlParameter("@AddressLine1", SqlDbType.VarChar, 50);
				prm[3].Value = this.AddressLine1;
				prm[4] = new SqlParameter("@AddressLine2", SqlDbType.VarChar, 50);
				prm[4].Value = this.AddressLine2;
				prm[5] = new SqlParameter("@City", SqlDbType.VarChar, 50);
				prm[5].Value = this.City;
				prm[6] = new SqlParameter("@State", SqlDbType.VarChar, 2);
				prm[6].Value = this.State;
				prm[7] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
				prm[7].Value = this.PostalCode;
				prm[8] = new SqlParameter("@Phone", SqlDbType.VarChar, 25);
				prm[8].Value = ScrubPhoneNumber(this.Phone);
				prm[9] = new SqlParameter("@Fax", SqlDbType.VarChar, 50);
				prm[9].Value = ScrubPhoneNumber(this.Fax);
				prm[10] = new SqlParameter("@Fax2", SqlDbType.VarChar, 50);
				prm[10].Value = ScrubPhoneNumber(this.Fax2);
				prm[11] = new SqlParameter("@GMTOffset", SqlDbType.Int);
				prm[11].Value = TimeZoneId;
				prm[12] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[12].Value = new Guid(this.LocationId);

				prm[13] = new SqlParameter("@LocationMasterIdParm", SqlDbType.UniqueIdentifier);
				if (!String.IsNullOrEmpty(this.LocationMasterId))
				{
					prm[13].Value = new Guid(this.LocationMasterId);
				}

				prm[14] = new SqlParameter("@IsApproved", SqlDbType.Bit);
				prm[14].Value = (SupportState != SupportStateType.Archive);

				prm[15] = new SqlParameter("@IsSupportHold", SqlDbType.Bit);
				prm[15].Value = (SupportState == SupportStateType.SupportHold);

				prm[16] = new SqlParameter("@IsOrderDeliveryEnabled", SqlDbType.Bit);
				prm[16].Value = IsOrderDeliveryEnabled;

				prm[17] = new SqlParameter("@TimezoneId", SqlDbType.Int);
				prm[17].Value = TimeZoneId;

				prm[18] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
				prm[18].Direction = ParameterDirection.ReturnValue;

				prm[19] = new SqlParameter("@GuestInformation", SqlDbType.NVarChar);
				prm[19].Value = GuestInformation;

				//make empty parameters dbnull
				SqlHelper.NullifyEmptyParameters(prm);

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(conTransDb, CommandType.StoredProcedure, "SaveMynextepLocation", prm);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				conTransDb.Close();
			}
		}

		public static string ScrubPhoneNumber(string number)
		{
			return number.Replace("(", "").Replace(")", "").Replace(" ", "").Replace(".", "").Replace("-", "");
		}

		public void SaveDeliveryTasks(DataTable tasks)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				// delete all existing task
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
				prm[0].Value = this.LocationId;

				//make empty parameters dbnull
				SqlHelper.NullifyEmptyParameters(prm);

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationOrderDelivery_Delete", prm);

				foreach (DataRow task in tasks.Rows)
				{
					prm = new SqlParameter[5];
					prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
					prm[0].Value = new Guid(this.LocationId);
					prm[1] = new SqlParameter("@Method", SqlDbType.Int);
					prm[1].Value = task["Method"];
					prm[2] = new SqlParameter("@TimeOffset", SqlDbType.Int);
					prm[2].Value = task["TimeOffset"];
					prm[3] = new SqlParameter("@Recipient", SqlDbType.VarChar, 1024);
					prm[3].Value = task["Recipient"];
					prm[4] = new SqlParameter("@Sequence", SqlDbType.Int);
					prm[4].Value = task["Sequence"];

					//execute stored procedure
					SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationOrderDelivery_Save", prm);
				}
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public bool Delete()
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
				prm[0].Value = this.LocationId;

				//make empty parameters dbnull
				SqlHelper.NullifyEmptyParameters(prm);

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Locations_DeleteLocation", prm);

				return true;
			}
			catch
			{
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}



		/// <summary>
		/// returns all attributes tied to this location. 
		/// </summary>
		public DataSet GetAllAttributes()
		{
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(this.CompanyId);
            try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				if (this.LocationId == null || this.LocationId.Length == 0)
				{
					this.LocationId = Guid.Empty.ToString();
				}
				prm[0].Value = new Guid(this.LocationId);

				return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Location_GetAllAttributes", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// delete the attribute with the given name
		/// </summary>
		public void DeleteAttribute(string name)
		{
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(this.CompanyId);
            try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(this.LocationId);
				prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 32);
				prm[1].Value = name;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Locations_DeleteAttribute", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}


		/// <summary>
		/// creates an attribute with the given name and value
		/// </summary>
		public void CreateAttribute(string name, string value)
		{
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(this.CompanyId);
            try
			{
				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(this.LocationId);
				prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 32);
				prm[1].Value = name;
				prm[2] = new SqlParameter("@Value", SqlDbType.VarChar, 32);
				prm[2].Value = value;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Locations_CreateAttribute", prm);
			}
			catch (Exception)
			{
				//coiuld blow up if atribute already exists... ignore for now.
			}
			finally
			{
				sqlConn.Close();
			}
		}


		public struct LocationMenuStatus
		{
			public LocationMenuStatus(bool isWaiting, DateTime? publishDate, bool menuSaveExists, bool isLocked)
			{
                IsLocked = isLocked;
				IsWaiting = isWaiting;
				PublishDate = publishDate;
				MenuSaveExists = menuSaveExists;
			   
            }

            public bool IsLocked;
            public bool IsWaiting;
            public DateTime? PublishDate;
			public bool MenuSaveExists;
        }


        public LocationMenuStatus GetLocationMenuStatus(string locationMenuId = null)
        {

            SqlConnection sqlConn = Database.GetConnectionForMyMenus(Company.CompanyId);
            if (this.LocationId == null)
            {
                return new LocationMenuStatus(false, null, false, false);
            }

            try
            {
                if (locationMenuId == null)
                {
                    locationMenuId = MenuManagement.FindActiveLocationMenuId(Company, LocationId);
                }

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@LocationMenuId", SqlDbType.VarChar, 10);
                prm[0].Value = locationMenuId;


                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(this.LocationId);

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetMenuStatus", prm);
              
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    bool isLocked = Convert.ToBoolean(dr["IsLocked"]);
                    bool isWaiting = Convert.ToBoolean(dr["IsWaiting"]);
                    DateTime ? publishDate = null;
                    if (dr["PublishDate"] != DBNull.Value)
                    {
                        publishDate = Convert.ToDateTime(dr["PublishDate"]);
                    }
                    bool menuSaveExists = Convert.ToBoolean(dr["SaveExists"]);

                    return new LocationMenuStatus(isWaiting, publishDate, menuSaveExists, isLocked);
                }

            }
            finally
            {
                sqlConn.Close();
            }

            return new LocationMenuStatus(false, null, false, false);
        }

		/// <summary>
		/// retuns a data row with all location vlaues saved in the transaction db. will return null if the location was not found in the trans db
		/// </summary>
		/// <returns></returns>
		public DataRow GetLocationValuesFromTransDB()
		{
			SqlConnection con = Database.GetTransDBSqlConnection(this.CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
				prm[0].Value = this.LocationIdentifier;

				DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Location_Get", prm);
				if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
				{
					return ds.Tables[0].Rows[0];
				}
			}
			finally
			{
				con.Close();
			}

			return null;
		}

        /// <summary>
        /// sends the SAVELOCATION command to the local servers to update the location's licensing info
        /// </summary>
        public void SendSaveLocationCommand(string companyIdentifier)
        {
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
            writer.WriteStartElement("SAVELOCATION");
            this.WriteLicensingAttrbutes(writer);
            
            //write order delivery stuff
            this.WriteOrderDelivery(writer);

            writer.WriteEndElement();
            writer.Close();

            //string cmd = string.Format(Common.Utilities.LicensingUtility.SAVELOCATION, txtLocIdentifier.Text, supportHold.ToString(), location.GracePeriod, location.SoftwareLicense, location.Name);
            Common.Utilities.LicensingUtility.SendCommand(companyIdentifier, this.LocationIdentifier, sb.ToString());
        }

        private void WriteOrderDelivery(XmlWriter writer)
        {
            writer.WriteStartElement("ORDERDELIVERY");
            try
            {
                DataRowView dr = GetTask(1);
                if (dr != null)
                {
                    if (dr["Method"] != DBNull.Value)
                    {
                        DeliveryMethod method = (DeliveryMethod)dr["Method"];
                        writer.WriteAttributeString("emaileveryorder", (method == DeliveryMethod.Email).ToString().ToLower());
                    }

                    if (dr["Recipient"] != DBNull.Value)
                    {
                        string recipient = dr["Recipient"].ToString();
                        writer.WriteAttributeString("emaileveryto", recipient);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            writer.WriteEndElement();
        }
        /// <summary>
        /// sequence 0 is default
        /// sequece 1 is the "email every order" task
        /// TODO: rewrite all this crap one day to not have that other table
        /// </summary>
        private DataRowView GetTask(int seqeunce)
        {
            DataTable tasks = DeliveryTasks;
            if (tasks != null)
            {
                DataView dv = DeliveryTasks.DefaultView;
                dv.RowFilter = string.Format("Sequence = {0}", seqeunce);
                return (dv.Count == 1) ? dv[0] : null;
            }

            return null;
        }

        /// <summary>
        /// writes out all attributes that matter for licensing to the passed in writer
        /// </summary>
        public void WriteLicensingAttrbutes(XmlWriter writer)
        {
            Company comp = this.Company;
            bool supportHold = (comp == null
                                || SupportState == SupportStateType.Archive
                                || SupportState == SupportStateType.SupportHold);


            writer.WriteAttributeString("customerid", this.CompanyIdentifier);
            writer.WriteAttributeString("locationid", this.LocationIdentifier);
            writer.WriteAttributeString("supporthold", supportHold.ToString().ToLower());
            writer.WriteAttributeString("graceperiod", this.GracePeriod.ToString());
            if (SoftwareLicense == SoftwareLicenseType.Demo)
            {
                //to the TM software Demo is the same as purchase
                writer.WriteAttributeString("licensetype", SoftwareLicenseType.Purchase.ToString());
            }
            else
            {
                writer.WriteAttributeString("licensetype", this.SoftwareLicense.ToString());
            }
            writer.WriteAttributeString("theme", this.Theme.ThemeName);
            writer.WriteAttributeString("supportlevel", this.SupportLevel.ToString());
            writer.WriteAttributeString("name", this.Name);
            
            //some contact info
            writer.WriteAttributeString("address", (this.AddressLine1 ?? string.Empty));
            writer.WriteAttributeString("address2", (this.AddressLine2 ?? string.Empty));
            writer.WriteAttributeString("city", (this.City ?? string.Empty));
            writer.WriteAttributeString("state", (this.State ?? string.Empty));
            writer.WriteAttributeString("postalcode", (this.PostalCode ?? string.Empty));
            writer.WriteAttributeString("email", (this.Email ?? string.Empty));
        }

		#endregion


		/// <summary>
		/// returns all active locations. pass true for showInactive to also inactive locations. 
		/// showing inactive (archived) locations should only be done for customer maintenance type UIs
		/// </summary>
		public static DataSet GetAllLocations(string companyId, bool includeInactive)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			DataSet ds;
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
				prm[0].Value = companyId;
				prm[1] = new SqlParameter("@ShowInactive", SqlDbType.Bit);
				prm[1].Value = includeInactive;
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetAllLocations", prm);
				return ds;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// Returns all users that are tied to the passed in locationId
		/// </summary>
		/// <param name="locationId"></param>
		/// <returns></returns>
		public static DataSet GetAllUsers(Guid locationId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			DataSet ds;
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationId;
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserLocations_GetAllUsers", prm);
				return ds;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// Returns all events that can be tied to a lcoation andthe number of alert level setup for this location for each event
		/// </summary>
		/// <param name="locationId"></param>
		/// <returns></returns>
		public static DataSet GetAllLocationEvents(Guid locationId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			DataSet ds;
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationId;
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationEventAlertLevels_GetAllEvents", prm);
				return ds;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// Returns all locations that are at a given map point (lat/lon)
		/// </summary>
		public static DataSet GetAllLocationsAtPoint(MapPoint point)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			DataSet ds;
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@Lat", SqlDbType.Float);
				prm[0].Value = point.Lat;
				prm[1] = new SqlParameter("@Lon", SqlDbType.Float);
				prm[1].Value = point.Lon;
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetAtPoint", prm);
				return ds;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public List<string> GetReconcileDates(DateTime? fromDate)
		{
			SqlConnection sqlConn = Database.GetTransDBSqlConnection(CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 16);
				prm[0].Value = LocationIdentifier;
				prm[1] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
				if (fromDate == null)
				{
					prm[1].Value = DBNull.Value;
				}
				else
				{
					prm[1].Value = fromDate;
				}

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationReconciliationDates", prm);
				if(ds.Tables[0].Rows.Count > 0)
				{
					List<string> list = new List<string>();
					foreach(DataRow row in ds.Tables[0].Rows)
					{
						list.Add(Convert.ToDateTime(row["ReconcileDate"]).ToShortDateString());
					}
					return list;
				}
				
			}
			catch(Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
			return null;
		}

		public static DataSet GetCompanyLocationGroups(Guid companyId)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			DataSet ds = new DataSet();

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = companyId;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "[GetGroupLocationsByCompany]", prm);

				return ds;

			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				return ds;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// removes the location from the location group
		/// </summary>
		public static void RemoveLocationFromLocationGroup(Guid locationId, Guid locationGroupId)
		{

			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			try
			{

				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationGroupId;
				prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[1].Value = locationId;
				prm[2] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
				prm[2].Value = Users.GetCurrentLoggedInUserId();


				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "DeleteLocationLocationGroup", prm);

			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// removes the location from the location group
		/// </summary>
		public static void AddLocationToLocationGroup(Guid locationId, Guid locationGroupId)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			try
			{

				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationGroupId;
				prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[1].Value = locationId;
				prm[2] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
				prm[2].Value = Users.GetCurrentLoggedInUserId();

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "AddLocationLocationGroup", prm);

				if (ds.Tables.Count == 0)
				{
					return;
				}

				//loop through the returned list and send an email to notify them of pending approvals that were created
				foreach (DataRow dr in ds.Tables[0].Rows)
				{
					Approval.SendApprovalEmail(dr["UserName"].ToString(), dr["FirstName"].ToString(), dr["LastName"].ToString());
				}
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static bool AddNewLocationGroup(Guid companyId, string Name, string Description)
		{
			DataSet ds = GetCompanyLocationGroups(companyId);

			if (ds.Tables.Contains("Table") == true)
			{
				
				foreach (DataRow dr in ds.Tables["Table"].Rows)
				{
					if (Name.ToLower() == dr["LocationGroupName"].ToString().ToLower())
					{
						return false;
					}
				}
			}

			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

			try
			{
				SqlParameter[] prm = new SqlParameter[5];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
				prm[0].Value = Guid.NewGuid();
				prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[1].Value = companyId;
				prm[2] = new SqlParameter("@GroupName", SqlDbType.VarChar, 50);
				prm[2].Value = Name;
				prm[3] = new SqlParameter("@GroupDescription", SqlDbType.VarChar, 300);
				prm[3].Value = Description;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AddLocationGroup", prm);
				return true;
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static void UpdateLocationGroup(Guid locationGroupId, Guid companyId, string Name, string Description)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

			try
			{
				SqlParameter[] prm = new SqlParameter[5];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationGroupId;
				prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[1].Value = companyId;
				prm[2] = new SqlParameter("@GroupName", SqlDbType.VarChar, 50);
				prm[2].Value = Name;
				prm[3] = new SqlParameter("@GroupDescription", SqlDbType.VarChar, 300);
				prm[3].Value = Description;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UpdateLocationGroup", prm);
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static bool IsLocationInLocationGroup(Guid locationGroupId, Guid LocationId)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

			DataSet ds;

			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
				prm[0].Value = locationGroupId;
				prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[1].Value = LocationId;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationLocationGroup", prm);

				if (ds.Tables.Contains("Table") == true)
				{
					// Make sure there is a least one row.
					// This row is the record.
					if (ds.Tables["Table"].Rows.Count > 0)
					{
						return true;
					}
					else
					{
						// No record found so it is not checked
						return false;
					}
				}
				else
				{
					// No dataset returned so not checked
					return false;
				}
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static void DeleteLocationGroup(Guid groupId)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

			try
			{

				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier, 256);
				prm[0].Value = groupId;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "DeleteLocationGroup", prm);

			}
			finally
			{
				sqlConn.Close();
			}
		}

        /// <summary>
        /// Insert custom hours for location
        /// </summary>
        public static void AddCustomSupportHoursForLocation(string locationId, string sundayStart, string sundayEnd, string mondayStart, string mondayEnd
            , string tuesdayStart, string tuesdayEnd, string wednesdayStart, string wednesdayEnd, string thursdayStart, string thursdayEnd, string fridayStart
            , string fridayEnd, string saturdayStart, string saturdayEnd)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[16];
                prm[0] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@sundaystart", SqlDbType.Time);
                prm[1].Value = ValidateTimeSpan(sundayStart);
                prm[2] = new SqlParameter("@sundayend", SqlDbType.Time);
                prm[2].Value = ValidateTimeSpan(sundayEnd);
                prm[3] = new SqlParameter("@mondaystart", SqlDbType.Time);
                prm[3].Value = ValidateTimeSpan(mondayStart);
                prm[4] = new SqlParameter("@mondayend", SqlDbType.Time);
                prm[4].Value = ValidateTimeSpan(mondayEnd);
                prm[5] = new SqlParameter("@tuesdaystart", SqlDbType.Time);
                prm[5].Value = ValidateTimeSpan(tuesdayStart);
                prm[6] = new SqlParameter("@tuesdayend", SqlDbType.Time);
                prm[6].Value = ValidateTimeSpan(tuesdayEnd);
                prm[7] = new SqlParameter("@wednesdaystart", SqlDbType.Time);
                prm[7].Value = ValidateTimeSpan(wednesdayStart);
                prm[8] = new SqlParameter("@wednesdayend", SqlDbType.Time);
                prm[8].Value = ValidateTimeSpan(wednesdayEnd);
                prm[9] = new SqlParameter("@thursdaystart", SqlDbType.Time);
                prm[9].Value = ValidateTimeSpan(thursdayStart);
                prm[10] = new SqlParameter("@thursdayend", SqlDbType.Time);
                prm[10].Value = ValidateTimeSpan(thursdayEnd);
                prm[11] = new SqlParameter("@fridaystart", SqlDbType.Time);
                prm[11].Value = ValidateTimeSpan(fridayStart);
                prm[12] = new SqlParameter("@fridayend", SqlDbType.Time);
                prm[12].Value = ValidateTimeSpan(fridayEnd);
                prm[13] = new SqlParameter("@saturdaystart", SqlDbType.Time);
                prm[13].Value = ValidateTimeSpan(saturdayStart);
                prm[14] = new SqlParameter("@saturdayend", SqlDbType.Time);
                prm[14].Value = ValidateTimeSpan(saturdayEnd);
                prm[15] = new SqlParameter("@lastchangeduserid", SqlDbType.UniqueIdentifier);
                prm[15].Value = Users.GetCurrentLoggedInUserId();

                if (HasCustomSupportHours(locationId))
                {
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Location_UpdateCustomSupportHours", prm);
                }
                else
                {
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Location_AddCustomSupportHours", prm);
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
        }

        private static TimeSpan? ValidateTimeSpan(string timeValue)
        {
            TimeSpan timeParsed;
            TimeSpan? timeSpan;

            if (TimeSpan.TryParse(timeValue, out timeParsed))
            {
                timeSpan = timeParsed;
            }
            else
            {
                timeSpan = null;
            }

            return timeSpan;
        }

        public void UpdateVersionExclusionDates(string locationId, DateTime? startDate, DateTime? endDate, string reason)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@Locationid", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@VersionExclusionStartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@VersionExclusionEndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;
                prm[3] = new SqlParameter("@VersionExclusionReason", SqlDbType.VarChar, 128);
                prm[3].Value = reason;
                prm[4] = new SqlParameter("@LastChangedUserid", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Location_UpdateVersionExclusionDate", prm);                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }
        
        public List<LocationReportExclusion> GetVersionExclusions(int productType)
        {
            List<LocationReportExclusion> exclusions = new List<LocationReportExclusion>();
            try
            {
                using (SqlConnection connection = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("Location_GetVersionExclusionDateByProduct", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@ProductTypeId", SqlDbType.Int)).Value = productType;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        
                        foreach (DataRow dr in dt.Rows)
                        {
                            exclusions.Add(new LocationReportExclusion(dr));
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }

            return exclusions;
        }

        public DataTable GetLocationsNotVersionExcluded(string companyId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("Location_GetNonVersionExcluded", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier)).Value = new Guid(companyId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return dt;
        }

        public static bool HasCustomSupportHours(string locationId)
        {
            if(String.IsNullOrEmpty(locationId))
            {
                return false;
            }

            bool result = false;
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@result", SqlDbType.Bit);
                prm[1].Direction = ParameterDirection.Output;
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Location_HasCustomSupportHours", prm);

                result = Convert.ToBoolean(prm[1].Value);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static DataSet GetLocationCustomSupportHours(string locationId)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Location_GetCustomSupportHours", prm);

                return ds;

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void DeleteLocationCustomSupportHours(string locationId)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Location_DeleteCustomSupportHours", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        #region  Dispose
        public void Dispose()
		{
			// dispose of the managed and unmanaged resources
			Dispose(true);

			// tell the GC that the Finalize process no longer needs
			// to be run for this object.
			GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposeManagedResources)
		{
			// process only if mananged and unmanaged resources have
			// not been disposed of.
			if (!this.disposed)
			{
				if (disposeManagedResources)
				{
					AddressLine1 = null;
					AddressLine2 = null;
					City = null;
					CompanyId = null;
					ThemeId = null;
					Country = null;
					LocationId = null;
					LocationIdentifier = null;
					Name = null;
					Phone = null;
					Fax = null;
					Fax2 = null;
					PostalCode = null;
					State = null;
				}
				// dispose unmanaged resources
				disposed = true;
			}
			else
			{
				// do nothing
			}
		}
		#endregion

		#region Caching Code

		private static object _cachLock = new object();
		private static System.Collections.Generic.Dictionary<string, Locations> _locations;
		private static System.Collections.Generic.Dictionary<string, Locations> _locationsByCompanyIDAndLocationIdentifier;
        
        /// <summary>
        /// Returns a location object from the passed in locationId. This is the fastest way to get a location since this data is cached
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>
        public static Locations GetLocation(string locationId)
		{
			System.Collections.Generic.Dictionary<string, Locations> cache = _locations;
			if (cache == null)
			{
				LocationsCacheLoadResult result = LoadLocationsCache();
				cache = result.LocationsById;
			}

            if (cache != null && cache.ContainsKey(locationId))
			{
				return cache[locationId];
			}
			else
			{
				//not found in the cache, pull from disk
				Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Locations.GetLocation() - location not found. Pulling from database. locid: " + locationId.ToString());
				return new Locations(locationId);
			}
		}

        public static Locations GetLocation(string locationId, string companyCode, bool fromTransDB)
        {
            if(fromTransDB)
            {
                List<Locations> locations = new List<Locations>();
                using (SqlConnection con = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
                {
                    SqlCommand cmd = new SqlCommand("Location_GetAllLocations", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    foreach (DataRow dr in dt.Rows)
                    {
                        Locations lLocation = new Locations();

                        lLocation.PopulateFromDataRow(dr);
                        locations.Add(lLocation);
                    }
                }

                return locations.FirstOrDefault(u => u.LocationIdentifier == locationId);
            }
            else
            {
                return GetLocation(locationId);
            }
        }


		/// <summary>
		/// Returns a location object from the passed in companyId and locationIdentifier. This is the fastest way to get a location since this data is cached
		/// </summary>
		public static Locations GetLocation(string companyId, string locationIdentifier)
		{
			System.Collections.Generic.Dictionary<string, Locations> cache = _locationsByCompanyIDAndLocationIdentifier;

			if (cache == null)
			{
				LocationsCacheLoadResult result = LoadLocationsCache();
				cache = result.LocationsByCompanyIDAndLocationIdentifier;
			}
            if (cache != null)
            {
                if (cache.ContainsKey(companyId + locationIdentifier))
                {
                    return cache[companyId + locationIdentifier];
                }
            }
			
			try
			{
                Company comp = Company.GetCompany(companyId); 
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Locations.GetLocation() - location not found. trying to pull from database. locid: " + locationIdentifier + ", for comp: " + comp.CompanyIdentifier);
                Locations ret = new Locations(locationIdentifier, companyId);
				return ret;
			}
			catch
			{
			}
			return null;
			
		}

		public static List<Locations> GetAllLocationsForCompany(Company comp)
		{
			System.Collections.Generic.Dictionary<string, Locations> cache = _locations;
			if (cache == null)
			{
				LocationsCacheLoadResult result = LoadLocationsCache();
				cache = result.LocationsById;
			}

			List<Locations> locations = new List<Locations>();
			foreach (Locations location in cache.Values)
			{
				if (location.CompanyIdentifier == comp.CompanyIdentifier && location.LocationId != null)
				{
					locations.Add(location);
				}
			}

			return locations;
		}


        public static void ClearCache(Locations changedLoc, bool fromComp)
        {
            lock (_cachLock)
            {
                _locations = null;
                _locationsByCompanyIDAndLocationIdentifier = null;
            }
            Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Locations.ClearCache() - location cache has been removed");

            if (changedLoc != null)
            {
                LicensingUtility.SendCommand(changedLoc.CompanyIdentifier, changedLoc.LocationIdentifier, $"<RESETLOCATIONCACHE supportstate='{ changedLoc.SupportState.ToString() }' number='{ changedLoc.LocationIdentifier }' customer='{ changedLoc.CompanyIdentifier }' refreshcompany='{fromComp.ToString().ToLower()}' />");
            }
        }


        private const string LOCATION_SQL =
            @"SELECT Locations.IsServiceHold,Locations.IsSupportHold,Locations.IsFutureArchive,
            Locations.LocationId,Locations.CompanyId,Locations.Name,
			Locations.LocationIdentifier,
            Locations.ThemeId,
            Locations.AddressLine1,
			Locations.AddressLine2,
            Locations.City,
            Locations.State,
            Locations.PostalCode,
			Locations.Country,Locations.Phone,Locations.Fax,Locations.Fax2,
			Locations.IsApproved,Locations.SupportLevel, 
			Locations.Lat, Locations.Lon, Locations.IsOrderDeliveryEnabled, Locations.IsOrderDeliveryEnabled,
			Locations.Description, Locations.Directions, Locations.Email,Locations.IsFranchise, 
			Locations.IsPreview,
			Locations.SoftwareLicense,
			Locations.GracePeriod,
			Locations.Notes,
			Locations.DeliveryDate,
            Locations.QuickBooksId,
            Locations.TimezoneId, 
			Locations.IsFutureArchiveDisabled,
			Locations.GuestInfo
            FROM dbo.Locations 
            JOIN Company c on c.companyid = Locations.CompanyID
            WHERE c.IsArchived = 0 AND Locations.IsApproved = 1";
                                            
                                         


		public static LocationsCacheLoadResult LoadLocationsCache()
		{
			LocationsCacheLoadResult result = new LocationsCacheLoadResult();
			result.LocationsById = _locations;
			result.LocationsByCompanyIDAndLocationIdentifier = _locationsByCompanyIDAndLocationIdentifier;

			try
			{
				lock (_cachLock)
				{
					if (_locations == null)
					{
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Locations.LoadLocationsCache() - loading location cache");

						using (SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring()))
						{
							using (SqlCommand sqlCom = new SqlCommand(LOCATION_SQL, sqlConn))
							{
                                SqlDataAdapter da = new SqlDataAdapter(sqlCom);
								DataSet ds = new DataSet();
								da.Fill(ds);

								Locations location;
								System.Collections.Generic.Dictionary<string, Locations> tmpLocations = new System.Collections.Generic.Dictionary<string, Locations>(ds.Tables[0].Rows.Count);
								System.Collections.Generic.Dictionary<string, Locations> tmpLocationsByComp = new System.Collections.Generic.Dictionary<string, Locations>(ds.Tables[0].Rows.Count);

								foreach (DataRow dr in ds.Tables[0].Rows)
								{
									location = new Locations();
									location.PopulateFromDataRow(dr);
									tmpLocations.Add(location.LocationId, location);

									if (!tmpLocationsByComp.ContainsKey(location.CompanyId + location.LocationIdentifier))
									{
										tmpLocationsByComp.Add(location.CompanyId + location.LocationIdentifier, location);
									}
								}

								_locations = tmpLocations;
								_locationsByCompanyIDAndLocationIdentifier = tmpLocationsByComp;

								result.LocationsById = tmpLocations;
								result.LocationsByCompanyIDAndLocationIdentifier = tmpLocationsByComp;

								Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Locations.LoadLocationCache - Location cache has been reloaded. Location Count: " + tmpLocations.Count);
							}
						}

                        TimeZone.RefreshCache(true);
					}
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}

			return result;
		}

		public struct LocationsCacheLoadResult
		{
			public Dictionary<string, Locations> LocationsByCompanyIDAndLocationIdentifier;
			public Dictionary<string, Locations> LocationsById;
		}

		#endregion

	}
}
