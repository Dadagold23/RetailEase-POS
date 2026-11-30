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
using System.Collections.Generic;
using NEXTEP.Gateway.Common.Provider;

namespace NEXTEP.Gateway.Common.API
{
	public class Company : IDisposable
	{
		#region Fields

		private bool disposed = false;
		
		private string _CompanyId;
		private string _Name;
		private string _CompanyIdentifier;
		private string _AddressLine1;
		private string _AddressLine2;
		private string _City;
		private string _State;
		private string _PostalCode;
		private string _Country;
		private string _Phone;
		private string _websiteTheme = string.Empty;
		private Guid _passwordPolicyId;

		#endregion

		#region  Properties

		/// <summary>
		/// id for this company in an external password system. 
		/// this is used currently when interfacing with DUO
		/// </summary>
		public string ExternalId { get; set; }

		/// <summary>
		/// Gets or sets the company id as GUID.
		/// </summary>
		public string CompanyId
		{
			get { return _CompanyId; }
			set { _CompanyId = value; }
		}

		/// <summary>
		/// Gets or sets the company name.
		/// </summary>
		public string Name
		{
			get { return _Name; }
			set { _Name = value; }
		}

		/// <summary>
		/// Gets or sets the company id as 3 characters string code.
		/// </summary>
		public string CompanyIdentifier
		{
			get { return _CompanyIdentifier; }
			set { if (value.Length == 3) _CompanyIdentifier = value.ToUpper(); }
		}

		public string AddressLine1
		{
			get { return _AddressLine1; }
			set { _AddressLine1 = value; }
		}

		public string AddressLine2
		{
			get { return _AddressLine2; }
			set { _AddressLine2 = value; }
		}

		public string City
		{
			get { return _City; }
			set { _City = value; }
		}

		public string State
		{
			get { return _State; }
			set { _State = value; }
		}

		public string PostalCode
		{
			get { return _PostalCode; }
			set { _PostalCode = value; }
		}

		public string Country
		{
			get { return _Country; }
			set { _Country = value; }
		}

		public string Phone
		{
			get { return _Phone; }
			set { _Phone = value; }
		}


		public string WebsiteTheme
		{
			get { return _websiteTheme; }
			set { _websiteTheme = value; }
		}

		public SupportStateType SupportState { get; set; }

		private PasswordPolicy _companyPasswordPolicy = null;

		public PasswordPolicy CompanyPasswordPolicy
		{
			get
			{
				if (_companyPasswordPolicy == null)
				{
					_companyPasswordPolicy = new PasswordPolicy(_passwordPolicyId);
				}

				return _companyPasswordPolicy;
			}
		}

		public Guid PasswordPolicyId
		{
			get
			{
				return _passwordPolicyId;
			}
			set
			{
				_passwordPolicyId = value;
				_companyPasswordPolicy = new PasswordPolicy(_passwordPolicyId);
			}
		}

		#endregion

		public string RevenueCenterLabeltextPlural
		{
			get
			{
				return RevenueCenterLabeltext + "s";
			}
		}

		public string RevenueCenterLabeltext
		{
			get
			{
				try
				{
					switch (Modules.GetDataBaseTypeByCompanyIdentifier(this.CompanyIdentifier))
					{
						case Modules.DataBaseType.Deli:
							return "Location";
						case Modules.DataBaseType.Kiosk:
							return "Revenue Center";
						default:
							return "Revenue Center";
					}
				}
				catch
				{ }
				return "Revenue Center";//in case we hit an error....
			}
		}

		#region  Constructors
		public Company()
		{
		}

		public Company(string companyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds;

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
				prm[0].Value = companyId;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetCompanyByCompanyId", prm);
				DataRow dr = ds.Tables[0].Rows[0];

				PopulateFromDataRow(dr);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public Company(string companyIdentifier, bool doNothing)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds;

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 256);
				prm[0].Value = companyIdentifier;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetCompanyByCompanyIdentifier", prm);
				DataRow dr = ds.Tables[0].Rows[0];

				PopulateFromDataRow(dr);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		private void PopulateFromDataRow(DataRow dr)
		{
			this._CompanyId = dr["CompanyId"].ToString();
			this._Name = dr["Name"].ToString();
			this._CompanyIdentifier = dr["CompanyIdentifier"].ToString();
			this._AddressLine1 = dr["AddressLine1"].ToString();
			this._AddressLine2 = dr["AddressLine2"].ToString();
			this._City = dr["City"].ToString();
			this._State = dr["State"].ToString();
			this._PostalCode = dr["PostalCode"].ToString();
			this._Country = dr["Country"].ToString();
			this._Phone = dr["Phone"].ToString();
			if (dr["WebsiteTheme"] != DBNull.Value)
			{
				_websiteTheme = dr["WebsiteTheme"].ToString();
			}
			bool approved = Convert.ToBoolean(dr["IsApproved"].ToString());
			bool archived = Convert.ToBoolean(dr["IsArchived"].ToString());
			bool supportHold = Convert.ToBoolean(dr["IsSupportHold"].ToString());

			if (archived)
			{
				SupportState = SupportStateType.Archive;
			}
			else if (supportHold)
			{
				SupportState = SupportStateType.SupportHold;
			}
			else if (approved)
			{
				SupportState = SupportStateType.Active;
			}
			else
			{
				//kind of an odd state, none of the flags are set so assume archive
				SupportState = SupportStateType.Archive;
			}

			_passwordPolicyId = new Guid(dr["PasswordPolicyId"].ToString());

			if (dr["ExternalId"] != DBNull.Value)
			{
				ExternalId = dr["ExternalId"].ToString();
			}
		}

		#endregion

		#region  Methods


		public string GetCompanySetting(string settingName, string defaultValue)
		{
			return Modules.GetSettingByCompanyId(this.CompanyId, settingName, defaultValue);
		}


		public bool GetIsApproved(Guid CompanyId)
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

		/// <summary>
		/// returns all companies and optionally companies that are archived.
		/// </summary>
		/// <param name="includeArchived"></param>
		/// <returns></returns>
		public static DataSet GetAllCompanies(bool includeArchived)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds;
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@IncludeArchived", SqlDbType.Bit);
				prm[0].Value = includeArchived;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetAllCompanies", prm);
				return ds;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// returns all companies that are not archived
		/// </summary>
		/// <returns></returns>
		public static DataSet GetAllCompanies()
		{
			return GetAllCompanies(false);
		}

		public bool Create(string initialTheme)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[17];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
				prm[0].Direction = ParameterDirection.InputOutput;
				prm[0].Value = this._CompanyId;
				prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
				prm[1].Value = this._Name;
				prm[2] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
				prm[2].Value = this._CompanyIdentifier;
				prm[3] = new SqlParameter("@AddressLine1", SqlDbType.VarChar, 50);
				prm[3].Value = this._AddressLine1;
				prm[4] = new SqlParameter("@AddressLine2", SqlDbType.VarChar, 50);
				prm[4].Value = this._AddressLine2;
				prm[5] = new SqlParameter("@City", SqlDbType.VarChar, 50);
				prm[5].Value = this._City;
				prm[6] = new SqlParameter("@State", SqlDbType.VarChar, 2);
				prm[6].Value = this._State;
				prm[7] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
				prm[7].Value = this._PostalCode;
				prm[8] = new SqlParameter("@Country", SqlDbType.VarChar, 50);
				prm[8].Value = this._Country;
				prm[9] = new SqlParameter("@Phone", SqlDbType.VarChar, 25);
				prm[9].Value = this._Phone;
				prm[10] = new SqlParameter("@IsApproved", SqlDbType.Bit);
				prm[10].Value = (SupportState != SupportStateType.Archive);
				prm[11] = new SqlParameter("@IsSupportHold", SqlDbType.Bit);
				prm[11].Value = (SupportState != SupportStateType.Active);
				prm[12] = new SqlParameter("@ThemeName", SqlDbType.VarChar, 50);
				prm[12].Value = initialTheme;

				prm[13] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
				prm[13].Value = PasswordPolicyId;

				prm[14] = new SqlParameter("@ExternalId", SqlDbType.VarChar, 128);
				prm[14].Value = ExternalId;


				prm[15] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
				prm[15].Direction = ParameterDirection.ReturnValue;

                prm[16] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[16].Value = Users.GetCurrentLoggedInUserId();

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_CreateCompany", prm);

				if (prm[15].Value.ToString() == "1")
				{
					_CompanyId = prm[0].Value.ToString();

                    ClearCache(true);

					if (!DoesDefaultLocationExist(CompanyId))
					{
						AddDefaultLocationGroup(CompanyId);
					}

					SyncWithDuo();

					return true;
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

			return false;
		}

		public int Update(bool doDouCheck = true)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[17];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
				prm[0].Value = this._CompanyId;
				prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
				prm[1].Value = this._Name;
				prm[2] = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 10);
				prm[2].Value = this._CompanyIdentifier;
				prm[3] = new SqlParameter("@AddressLine1", SqlDbType.VarChar, 50);
				prm[3].Value = this._AddressLine1;
				prm[4] = new SqlParameter("@AddressLine2", SqlDbType.VarChar, 50);
				prm[4].Value = this._AddressLine2;
				prm[5] = new SqlParameter("@City", SqlDbType.VarChar, 50);
				prm[5].Value = this._City;
				prm[6] = new SqlParameter("@State", SqlDbType.VarChar, 2);
				prm[6].Value = this._State;
				prm[7] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
				prm[7].Value = this._PostalCode;
				prm[8] = new SqlParameter("@Country", SqlDbType.VarChar, 50);
				prm[8].Value = this._Country;
				prm[9] = new SqlParameter("@Phone", SqlDbType.VarChar, 25);
				prm[9].Value = this._Phone;
				prm[10] = new SqlParameter("@IsApproved", SqlDbType.Bit);
				prm[10].Value = (SupportState != SupportStateType.Archive);
				prm[11] = new SqlParameter("@IsArchived", SqlDbType.Bit);
				prm[11].Value = (SupportState == SupportStateType.Archive);
				prm[12] = new SqlParameter("@IsSupportHold", SqlDbType.Bit);
				prm[12].Value = (SupportState != SupportStateType.Active);
				prm[13] = new SqlParameter("@PasswordPolicyId", SqlDbType.UniqueIdentifier);
				prm[13].Value = PasswordPolicyId;

				prm[14] = new SqlParameter("@ExternalId", SqlDbType.VarChar, 128);
				prm[14].Value = ExternalId;				

				prm[15] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
				prm[15].Direction = ParameterDirection.ReturnValue;

                prm[16] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[16].Value = Users.GetCurrentLoggedInUserId();

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

				//execute stored procedure
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_UpdateCompany", prm);

                ClearCache(true);

                if (doDouCheck)
				{
					SyncWithDuo();
				}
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

		/// <summary>
		/// syncs this company with Duo. The company will be created as a group in duo and the duo group id will be tagged on the company as the External ID
		/// </summary>
		public void SyncWithDuo(PasswordPolicy passwordPolicy = null, bool updateUsers = true)
		{
			try
			{
                if(passwordPolicy == null)
                {
                    passwordPolicy = this.CompanyPasswordPolicy;
                }

				if (passwordPolicy.PasswordProvider.Authentication == Enumerations.AuthenticationType.FormsPlusDuo)
				{
					Common.Provider.Duo.IDuoProvider duoProvider = (Common.Provider.Duo.IDuoProvider)passwordPolicy.PasswordProvider;
					Common.Provider.Duo.DuoApi duoApi = new Common.Provider.Duo.DuoApi(duoProvider.DuoAdminAPISettings.DuoIntegrationKey,
																					   duoProvider.DuoAdminAPISettings.DuoSecretKey,
																					   duoProvider.DuoAdminAPISettings.DuoAPIHostName);

					System.Collections.Generic.Dictionary<string, string> duoParams = new System.Collections.Generic.Dictionary<string, string>();
					Common.Provider.Duo.DuoResponse duoResponse = null;
					string duoGroupId = ExternalId;

					//get all groups to try and find the one for this company record
					duoResponse = duoApi.JSONApiCall("GET", "/admin/v1/groups", duoParams);
					if (!duoResponse.Success)
					{
						Logger.Publish(Log.LogLevel.Informational, "Groups could not be pulled from DUO...");
					}
					else
					{
						System.Collections.ArrayList groupsArray = (System.Collections.ArrayList)duoResponse.JsonResponse["response"];
						duoGroupId = string.Empty;//wipe it out and realign the customer with the duo group they belong to
						foreach (Dictionary<string, object> groupDict in groupsArray)
						{
							string groupName = groupDict["name"].ToString();
							if (groupName == this.CompanyIdentifier)
							{
								//found! break out
								duoGroupId = groupDict["group_id"].ToString();
								break;
							}
						}
					}

					if (!string.IsNullOrEmpty(duoGroupId))
					{
						Logger.Publish(Log.LogLevel.Informational, "Group for company " + this.CompanyIdentifier + " was found in DUO: " + duoGroupId);
						Company c = new Company(this.CompanyId);
						if ((c.ExternalId ?? string.Empty) != duoGroupId)
						{
							c.ExternalId = duoGroupId;
							this.ExternalId = duoGroupId;
							c.Update(false);
						}
					}
					else
					{
						Logger.Publish(Log.LogLevel.Informational, "Group for company " + this.CompanyIdentifier + " was not found in DUO. Make a new group");

						duoParams.Clear();
						duoParams.Add("name", this.CompanyIdentifier);
						duoParams.Add("desc", this.Name);
						duoResponse = duoApi.JSONApiCall("POST", "/admin/v1/groups", duoParams);
						if (!duoResponse.Success)
						{
							Logger.Publish(Log.LogLevel.Informational, "Group could not be created in DUO");
						}
						else
						{
							duoGroupId = duoResponse.ReponseDictionary["group_id"].ToString();
							Logger.Publish(Log.LogLevel.Informational, "Group for company " + this.CompanyIdentifier + " was created in DUO: " + duoGroupId);
							Company c = new Company(this.CompanyId);
							c.ExternalId = duoGroupId;
							this.ExternalId = duoGroupId;
							c.Update(false);
						}
					}


                    if (updateUsers)
                    {
                        //ensure that all user already exist in duo
                        DataSet dsUsers = Users.GetAllUsers(new Guid(this.CompanyId), string.Empty, null, null, null);

                        foreach (DataRow dr in dsUsers.Tables[0].Rows)
                        {
                            Users user = new Users(new Guid(dr["UserId"].ToString()));
                            user.SyncUserToDuo(duoGroupId);//isn't yet sync'd so sync it and save
                            user.Save();
                        }
                    }
                }
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

        private static void AddDefaultLocationGroup(string companyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			
			try
			{
				Company company = Company.GetCompany(companyId);
				SqlParameter[] prm = new SqlParameter[5];
				prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
				prm[0].Value = Guid.NewGuid();
				prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
				prm[1].Value = companyId;
				prm[2] = new SqlParameter("@GroupName", SqlDbType.VarChar, 50);


				prm[2].Value = "All " + company.RevenueCenterLabeltextPlural;
				prm[3] = new SqlParameter("@GroupDescription", SqlDbType.VarChar, 300);
				prm[3].Value = $"Default { company.RevenueCenterLabeltextPlural } groups";
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AddLocationGroup", prm);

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

		private static Boolean DoesDefaultLocationExist(string companyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds;

			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
				prm[0].Value = companyId;


				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetDefaultLocationGroup", prm);

				if (ds.Tables.Contains("Table") == true)
				{
					if (ds.Tables["Table"].Rows.Count > 0)
					{
						return true;
					}
					else
					{
						return false;
					}
				}
				else
				{
					return false;
				}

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
		}



		/// <summary>
		/// returns all attributes names tied to the passed in location
		/// </summary>
		public static List<string> GetAllAvailableAttributeNames(Guid companyId, string nameMatch)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds;
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = companyId;
				prm[1] = new SqlParameter("@NameMatch", SqlDbType.VarChar, 32);
				prm[1].Value = nameMatch;


				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetAllAvailableAttributeNames", prm);
				return ReturnListForColumn(ds.Tables[0], "Name", true);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		/// <summary>
		/// returns all attributes values that the given attirbute name had available for this location
		/// </summary>
		public static List<string> GetAllAvailableAttributeValues(Guid companyId, string attributeName, string valueMatch)
		{
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
			DataSet ds;
			try
			{
				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = companyId;
				prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 32);
				prm[1].Value = attributeName;
				prm[2] = new SqlParameter("@ValueMatch", SqlDbType.VarChar, 32);
				prm[2].Value = valueMatch;

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetAllAvailableAttributeValues", prm);
				return ReturnListForColumn(ds.Tables[0], "Value", true);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		private static List<string> ReturnListForColumn(DataTable dt, string column, bool sort)
		{
			List<string> retList = new List<string>();

			foreach (DataRow dr in dt.Rows)
			{
				if (dr[column] == DBNull.Value)
				{
					retList.Add(string.Empty);
				}
				else
				{
					retList.Add(dr[column].ToString());
				}
			}

			if (sort)
			{
				retList.Sort();
			}

			return retList;
		}

        public static DataTable GetCompanyForUser(Guid userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds;
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = userId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetAllForUser", prm);
                return (DataTable) ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }            
        }

        /// <summary>
        /// Returns Password Policies. Optionally This will be filtered by the user level. 
        /// </summary>
        /// <param name="companyId">Will Accept Empty Guid</param>
        /// <param name="filterByUser">Will Filter By Users Password Policies if company guid passed in.</param>
        /// <returns></returns>
        public static DataTable GetPasswordPolicies(Guid companyId, bool filterByUser)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@FilterByUser", SqlDbType.Bit);
                prm[1].Value = filterByUser;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetPasswordPolicies", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }


        #endregion

        #region Dispose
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
					// dispose managed resources
					_AddressLine1 = null;
					_AddressLine2 = null;
					_City = null;
					_CompanyId = null;
					_CompanyIdentifier = null;
					_Country = null;
					_Name = null;
					_Phone = null;
					_PostalCode = null;
					_State = null;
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
		private static Dictionary<string, Company> _companies;
		private static Dictionary<string, Company> _companiesByIdentifier;
        private static DataTable _cacheTable;
        
        /// <summary>
        /// Returns a company object from the passed in companyId (GUID). This is the fastest way to get a company since this data is cached
        /// </summary>
        /// <param name="companyId">The company id (GUID).</param>
        /// <returns>The company object.</returns>
        public static Company GetCompany(string companyId)
		{
			Dictionary<string, Company> comps = _companies;
			if (_companies == null)
			{
				CompanyCacheLoadResult result = LoadCompanyCache();
				comps = result.CompaniesById;
			}

			if (comps.ContainsKey(companyId))
			{
				return comps[companyId];
			}
			else
			{
				Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Company.GetCompany - Company could not be found in cache: " + companyId);
                try
                {
                    Company c = new Company(companyId);
                    return c;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
				return null;
			}
		}

		/// <summary>
		/// Returns the company for the passed in companyIdentifier (3 characters string). This is the fastest way to get a company since this data is cached.
		/// </summary>
		/// <param name="companyIdentifier">The 3 characters identifier of the company</param>
		/// <returns></returns>
		public static Company GetCompanyFromCompanyIdentifier(string companyIdentifier)
		{
			Dictionary<string, Company> comps = _companiesByIdentifier;
			if (_companiesByIdentifier == null)
			{
				CompanyCacheLoadResult result = LoadCompanyCache();
				comps = result.CompaniesByIdentifier;
			}

			if (comps.ContainsKey(companyIdentifier))
			{
				return comps[companyIdentifier];
			}
			else
			{
				Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Company.GetCompanyFromCompanyIdentifier - Company could not be found in cache: " + companyIdentifier);
                try
                {
                    Company c = new Company(companyIdentifier, true);
                    return c;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                return null;
            }
		}

		public static Company GetCompanyByName(string name)
		{
			Dictionary<string, Company> comps = _companiesByIdentifier;
			if (_companiesByIdentifier == null)
			{
				CompanyCacheLoadResult result = LoadCompanyCache();
				comps = result.CompaniesByIdentifier;
			}

			foreach (Company c in comps.Values)
			{
				if (c.Name == name)
				{
					return c;
				}
			}

			Logger.Publish(NEXTEP.Log.LogLevel.Debug, "Company.GetCompanyByName - Company could not be found in cache: " + name);
			return null;
		}

        public static void ClearCache(bool sendCmd)
        {
            try
            {
                lock (_cachLock)
                {
                    _companies = null;
                    _companiesByIdentifier = null;
                }
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Company.ClearCache() - company cache has been removed");

                if (sendCmd)
                {
                    Locations loc = Locations.GetAllLocationsForCompany(Company.GetCompanyFromCompanyIdentifier("NEX"))[0];
                    Locations.ClearCache(loc, true);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        /// <summary>
        /// loads up the cache with all active (non archived) companies.
        /// </summary>
        public static CompanyCacheLoadResult LoadCompanyCache()
		{
			CompanyCacheLoadResult result = new CompanyCacheLoadResult();
			result.CompaniesById = _companies;
			result.CompaniesByIdentifier = _companiesByIdentifier;
            result.CompanyDataTable = _cacheTable;

            try
			{
				lock (_cachLock)
				{
                    if (_companies == null)
					{
                        using (SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring()))
						{
							using (SqlCommand sqlCom = new SqlCommand(@"SELECT Company.IsSupportHold, Company.CompanyId,Company.Name,Company.CompanyIdentifier,
																				Company.AddressLine1,Company.AddressLine2,
																				Company.City,Company.State,Company.PostalCode,Company.Country,
																				Company.Phone,Company.IsApproved,
																				Company.IsArchived, Company.WebsiteTheme,
																				Company.PasswordPolicyId,
																				Company.ExternalId 
																		FROM dbo.Company 
																		WHERE IsArchived = 0", sqlConn))
							{
								SqlDataAdapter da = new SqlDataAdapter(sqlCom);
								DataSet ds = new DataSet();
								da.Fill(ds);

								Company company;
								System.Collections.Generic.Dictionary<string, Company> tmpComp = new System.Collections.Generic.Dictionary<string, Company>(ds.Tables[0].Rows.Count);
								System.Collections.Generic.Dictionary<string, Company> tmpCompById = new System.Collections.Generic.Dictionary<string, Company>(ds.Tables[0].Rows.Count);

								DataTable newCompTable = new DataTable();
								newCompTable.Columns.Add("CompanyId", typeof(string));
								newCompTable.Columns.Add("CompanyIdentifier", typeof(string));
								newCompTable.Columns.Add("Name", typeof(string));
								newCompTable.Columns.Add("Alias", typeof(string));

								DataRow lastCompRow = null;
								foreach (DataRow dr in ds.Tables[0].Rows)
								{
									company = new Company();
									company.PopulateFromDataRow(dr);
									string potentialAlias = String.Empty;
									CompanyAlias ca = new CompanyAlias();
									potentialAlias = ca.AliasesConcatenated(new Guid(company.CompanyId));

									lastCompRow = newCompTable.Rows.Add(company.CompanyId, company.CompanyIdentifier, company.Name, potentialAlias);
									tmpComp.Add(company.CompanyId, company);
									tmpCompById.Add(company.CompanyIdentifier, company);
								}

								result.CompaniesByIdentifier = tmpCompById;
								result.CompaniesById = tmpComp;
								result.CompanyDataTable = newCompTable;

								_companiesByIdentifier = tmpCompById;
								_companies = tmpComp;
                                _cacheTable = newCompTable;

                                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Company.LoadCompanyCache - Company cache has been reloaded. Company Count: " + tmpComp.Count);
							}
						}
					}
					else
					{
						result.CompanyDataTable = _cacheTable;
					}

					//clear out all modules too
					Modules.ClearCache();
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}

			return result;
		}

		public static void ForceCacheRefresh()
		{
            lock (_cachLock)
            {
                _companies = null;
                _companiesByIdentifier = null;
            }
            Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Company.ForceCacheRefresh() called");
        }

		public static DataTable GetCompaniesDataSet()
		{
            DataTable dt = _cacheTable;
			if (dt == null || _companiesByIdentifier == null)
			{
				CompanyCacheLoadResult result = LoadCompanyCache();
				dt = result.CompanyDataTable;
			}

			return dt;
		}


		public static System.Collections.Generic.Dictionary<string, Company> GetAllCompaniesAsObjects()
		{
			if (_companies == null)
			{
				LoadCompanyCache();
			}

			return _companies;
		}

		public struct CompanyCacheLoadResult
		{
			public Dictionary<string, Company> CompaniesByIdentifier;
			public Dictionary<string, Company> CompaniesById;
			public DataTable CompanyDataTable;
		}

		#endregion
	}
}