using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class Account
    {
        public int AccountId { get; private set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public int AccountTypeId { get; set; }
        public string Email { get; set; }
        public string Pin { get; set; }
        public string Notes { get; set; }
        public AccountStatusType Status { get; set; }
        
        /// <summary>
        /// if the account has an online profile this will be the matching customer profile id of that first profile.
        /// </summary>
        public Guid? CustomerProfileId { get; set; }
        public bool CustomerProfileActive { get; set; } 

        public List<string> LocationIds { get; private set; }

        public Account()
        {
            LocationIds = new List<string>();
            AccountId = -1;
            Status = AccountStatusType.Active;
            CustomerProfileActive = true;
        }


        public bool Save(string companyId, bool publishOnSave)
        {
            bool result = false;
            if (AccountId > 0)
            {
                result = Update(companyId);
            }
            else
            {
                result = Insert(companyId);
            }

            if (result && publishOnSave)
            {
                PublishAccounts(companyId, null, this.AccountId);
            }

            return result;
        }

        private bool Insert(string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            bool success = false;
            try
            {
                SqlParameter[] prm = new SqlParameter[10];
                prm[0] = new SqlParameter("@AccountId", SqlDbType.Int);
                prm[0].Direction = ParameterDirection.Output;
                prm[1] = new SqlParameter("@Number", SqlDbType.VarChar, 50);
                prm[1].Value = this.Number;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                prm[2].Value = this.Name;

                prm[3] = new SqlParameter("@Type", SqlDbType.Int);
                prm[3].Value = this.AccountTypeId;
                prm[4] = new SqlParameter("@Email", SqlDbType.VarChar, 256);
                prm[4].Value = this.Email;
                prm[5] = new SqlParameter("@Pin", SqlDbType.VarChar, 50);
                prm[5].Value = this.Pin;
                prm[6] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[6].Value = this.Notes;
                prm[7] = new SqlParameter("@Status", SqlDbType.Int);
                prm[7].Value = (int)this.Status;
                prm[8] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[8].Value = Users.GetCurrentLoggedInUserId();

                prm[9] = new SqlParameter("@LocationIds", SqlDbType.Structured);
                prm[9].TypeName = "IDListType";
                prm[9].Value = GetLocationTable();

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Account_Create", prm);

                this.AccountId = (int)prm[0].Value;

                success = true;
            }
            catch (SqlException ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return success;
        }

        private bool Update(string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            bool success = false;
            try
            {
                SqlParameter[] prm = new SqlParameter[10];
                prm[0] = new SqlParameter("@AccountId", SqlDbType.Int);
                prm[0].Value = this.AccountId;

                prm[1] = new SqlParameter("@Number", SqlDbType.VarChar, 50);
                prm[1].Value = this.Number;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                prm[2].Value = this.Name;

                prm[3] = new SqlParameter("@Type", SqlDbType.Int);
                prm[3].Value = this.AccountTypeId;
                prm[4] = new SqlParameter("@Email", SqlDbType.VarChar, 256);
                prm[4].Value = this.Email;
                prm[5] = new SqlParameter("@Pin", SqlDbType.VarChar, 50);
                prm[5].Value = this.Pin;
                prm[6] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[6].Value = this.Notes;
                prm[7] = new SqlParameter("@Status", SqlDbType.Int);
                prm[7].Value = (int)this.Status;
                prm[8] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[8].Value = Users.GetCurrentLoggedInUserId();

                prm[9] = new SqlParameter("@LocationIds", SqlDbType.Structured);
                prm[9].TypeName = "IDListType";
                prm[9].Value = GetLocationTable();

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Account_Update", prm);

                this.AccountId = (int)prm[0].Value;

                success = true;
            }
            catch (SqlException ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return success;
        }

        private DataTable GetLocationTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(Guid));
                   
            if (this.LocationIds != null)
            {
                foreach(string locationId in LocationIds)
                {
                    DataRow dr = dt.NewRow();
                    dr["ID"] = locationId;
                    dt.Rows.InsertAt(dr, 0);
                }
            }

            return dt;
        }

        private static DataSet GetAccountData(int? accountId, string number, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@AccountId", SqlDbType.Int);
                if (accountId != null)
                {
                    prm[0].Value = accountId.Value;
                }
                prm[1] = new SqlParameter("@Number", SqlDbType.VarChar, 50);
                if (number != null)
                {
                    prm[1].Value = number;
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Account_Get", prm);

                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static Account Get(int? accountId, string number, string companyId)
        {
            Account account = null;
            DataSet ds = GetAccountData(accountId,number, companyId);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                
                account = new Account();
                account.AccountId = Convert.ToInt32(dr["AccountId"]);
                account.Number = Convert.ToString(dr["Number"]);
                account.Name = Convert.ToString(dr["Name"]);
                account.AccountTypeId = Convert.ToInt32(dr["Type"]);
                if (dr["Email"] != DBNull.Value)
                {
                    account.Email = Convert.ToString(dr["Email"]);
                }
                if (dr["Pin"] != DBNull.Value)
                {
                    account.Pin = Convert.ToString(dr["Pin"]);
                }
                if (dr["Notes"] != DBNull.Value)
                {
                    account.Notes = Convert.ToString(dr["Notes"]);
                }
                account.Status = (AccountStatusType)Convert.ToInt32(dr["Status"]);
                if (dr["CustomerProfileId"] != DBNull.Value)
                {
                    account.CustomerProfileId = new Guid(Convert.ToString(dr["CustomerProfileId"]));
                }

                if (dr["CustomerProfileActive"] != DBNull.Value)
                {
                    account.CustomerProfileActive = Convert.ToBoolean(dr["CustomerProfileActive"]);
                }
                else
                {
                    account.CustomerProfileActive = false;
                }

                if (ds.Tables.Count > 1)
                {
                    foreach (DataRow locRow in ds.Tables[1].Rows)
                    {
                        account.LocationIds.Add(locRow["LocationId"].ToString());
                    }
                }
            }

            return account;
        }

        public static DataSet Search(string companyId, string name, int? accountTypeId, AccountStatusType? status, string locationId, bool? hasOnlineProfile)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    prm[0].Value = name;
                }
                prm[1] = new SqlParameter("@Type", SqlDbType.Int);
                if (accountTypeId != null)
                {
                    prm[1].Value = accountTypeId.Value;
                }
                prm[2] = new SqlParameter("@Status", SqlDbType.Int);
                if (status != null)
                {
                    prm[2].Value = (int)status.Value;
                }
                prm[3] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    prm[3].Value = new Guid(locationId);
                }
                prm[4] = new SqlParameter("@HasOnlineProfile", SqlDbType.Bit);
                if (hasOnlineProfile != null)
                {
                    prm[4].Value = hasOnlineProfile.Value;
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Account_Search", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static DataSet SearchOrders(string companyId, int accountId, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                endDate = endDate.AddDays(1).AddSeconds(-1);
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@AccountId", SqlDbType.Int);
                prm[0].Value = accountId;

                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;

                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;
                
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Account_SearchOrders", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static bool CustomerProfileSync(string companyId, int accountId, Guid customerProfileId, bool add)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            bool success = false;
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@AccountId", SqlDbType.Int);
                prm[0].Value = accountId;

                prm[1] = new SqlParameter("@CustomerProfileId", SqlDbType.UniqueIdentifier);
                prm[1].Value = customerProfileId;

                prm[2] = new SqlParameter("@Add", SqlDbType.Bit);
                prm[2].Value = add;

                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Account_CustomerProfileSync", prm);

                success = true;
            }
            catch (SqlException ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return success;

        }
      
        public static void PublishAccounts(string companyId, string locationId, int? accountId)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(sb, settings);

                List<String> locationsToUpdate = new List<string>();

                writer.WriteStartElement("SAVEACCOUNTS");
                WriteAccountsXml(writer, companyId, accountId, locationId, locationsToUpdate);
                writer.WriteEndElement();
                writer.Close();

                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(sb.ToString());

                foreach (string locId in locationsToUpdate)
                {
                    //send to the TM for each location affected. 
                    Locations loc = Locations.GetLocation(locId);
                    doc.DocumentElement.SetAttribute("locationid", loc.LocationIdentifier);
                    NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(loc.CompanyIdentifier, loc.LocationIdentifier, doc.DocumentElement);
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public static void WriteAccountsXml(XmlWriter writer, string companyId, int? accountId, string locationId, List<string> locationsToUpdate)
        {
            try
            {
                writer.WriteStartElement("ACCOUNTS");

                if (accountId == null)
                {
                    //no account id, thus only one location, but including ALL accounts tied to the location. 
                    if (locationsToUpdate != null)
                    {
                        locationsToUpdate.Add(locationId);
                        writer.WriteAttributeString("updateall", "true");

                        DataSet ds = Search(companyId, null, null, AccountStatusType.Active, locationId, null);
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            WriteAccountXml(writer, dr);
                        }

                        ds = Search(companyId, null, null, AccountStatusType.Locked, locationId, null);
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            WriteAccountXml(writer, dr);
                        }
                    }
                }
                else
                {
                    writer.WriteAttributeString("updateall", "false");
                    DataSet ds = GetAccountData(accountId.Value, null, companyId);
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        WriteAccountXml(writer, ds.Tables[0].Rows[0]);
                    }

                    //build list of locations to publish this account to 
                    if (ds.Tables.Count > 1)
                    {
                        foreach (DataRow locRow in ds.Tables[1].Rows)
                        {
                            locationsToUpdate.Add(locRow["LocationId"].ToString());
                        }
                    }

                }
                writer.WriteEndElement();

            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }


        }  
        private static void WriteAccountXml(XmlWriter writer, DataRow accountRow)
        {
           //<A id="1" name="John Doe" num="12345" pin="12323" email="212343242@123123.com" notes="" s="0"/>
	       
            writer.WriteStartElement("A");

            writer.WriteAttributeString("id", accountRow["AccountId"].ToString());
            writer.WriteAttributeString("name", accountRow["Name"].ToString());
            writer.WriteAttributeString("num", accountRow["Number"].ToString());
            writer.WriteAttributeString("type", accountRow["Type"].ToString());

            if (accountRow["Pin"] != DBNull.Value && accountRow["Pin"].ToString().Length > 0)
            {
                writer.WriteAttributeString("pin", accountRow["Pin"].ToString());
            }

            if (accountRow["Notes"] != DBNull.Value && accountRow["Notes"].ToString().Length > 0)
            {
                writer.WriteAttributeString("notes", accountRow["Notes"].ToString());
            }

            if (accountRow["Email"] != DBNull.Value && accountRow["Email"].ToString().Length > 0)
            {
                writer.WriteAttributeString("email", accountRow["Email"].ToString());
            }

            writer.WriteAttributeString("status", accountRow["Status"].ToString());

            if (accountRow["CustomerProfileId"] != DBNull.Value)
            {
                if (accountRow["CustomerProfileActive"] != DBNull.Value)
                {
                    if (Convert.ToBoolean(accountRow["CustomerProfileActive"]))
                    {
                        writer.WriteAttributeString("cid", accountRow["CustomerProfileId"].ToString());
                    }
                }
            }

            writer.WriteEndElement();

        }
    }
}
