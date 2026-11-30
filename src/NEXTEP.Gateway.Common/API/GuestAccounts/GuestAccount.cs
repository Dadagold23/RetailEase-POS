using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.Text.RegularExpressions;
using NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public delegate void SendFaceFindDelegate(string companyCode, int guestAccountId, string email);
    [Serializable]
     public class GuestAccount
    {
        public virtual int GuestAccountId { get; set; }
        public string Company { get; set; }
        public string CompanyEmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string OriginatingLocationId { get; set; }
        public string Email { get; set; }
        public StatusType Status { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public GenderType Gender { get; set; }

        public string Notes { get; set; }
        public string DefaultLocation { get; set; }
        public SourceType Source { get; set; }
        public string ThirdPartyAccount { get; set; }
        public Guid LastChangedEmployeeId { get; set; }
        /// <summary>
        /// optional list of locations the GuestAccount it tied to.
        /// Chargeable accounts are only usable on the locations tied to the guest
        /// </summary>
        public List<string> LocationIds { get; private set; }
        public bool RememberMfaDate { get; set; }

        public DateTime LastMfaDate { get; set; }
        public struct LocationIdAndName
        {
            public string LocationId { get; set; }
            public string LocationName { get; set; }
        }

        public List<LocationIdAndName> LocationIdAndNames { get; private set; }

        /// <summary>
        /// a list of chargeable accounts. having at least one of these will cause the account to be sent
        /// to all TMs that are tied to the selected locations
        /// </summary>
        public List<GuestAccountLocal> ChargeableLocalAccounts { get; set; }


        /// <summary>
        /// a list of alternate identifiers that can be used on the POS/kiosk to look up the account
        /// </summary>
        //public List<GuestAccountAlternateIdentifier> AlternateIdentifiers{ get; set; }

        public GuestAccountLogin LoginAccount { get; set; }

        public List<GuestAccountHash> Hashes { get; set; }
        public List<GuestAccountPhone> PhoneNumbers { get; set; }
        public List<GuestAccountAddress> Addresses { get; set; }

        public virtual List<GuestAccountPreviousOrder> PreviousOrders { get; set; }

        public virtual string CompanyCode { get; set; }
        public virtual string CurrentLocationId { get; private set; }

        public List<GuestAccountPhone> ChangedPhoneNumbers { get; private set; }
        public List<GuestAccountAddress> ChangedAddresses { get; set; }

        public string FaceThumbnail { get; set; }

        private static IGuestAccountController _guestAccountController = null;
        public static IGuestAccountController GuestAccountController
        {
            get
            {
                if (_guestAccountController == null)
                {
                    _guestAccountController = new MynextepGuestAccountController();
                }

                return _guestAccountController;
            }
            set
            {
                _guestAccountController = value;
            }
        }

        public virtual string CurrentDevice { get; set; }
        public virtual List<LocationPublishedItem> LocationPublishedItems { get; set; }
        public virtual List<string> CurrentMenuDayParts { get; set; }
        public virtual int PreviousOrdersDisplayCount { get; set; }

        public GuestAccount(string companyCode, string locationId = "")
        {
            LocationIds = new List<string>();
            LocationIdAndNames = new List<LocationIdAndName>();

            PhoneNumbers = new List<GuestAccountPhone>(1);
            PreviousOrders = new List<GuestAccountPreviousOrder>();
            Addresses = new List<GuestAccountAddress>(1);
            Hashes = new List<GuestAccountHash>(1);
            //AlternateIdentifiers = new List<GuestAccountAlternateIdentifier>(0);

            CompanyCode = companyCode;
            CurrentLocationId = locationId;

            Gender = GenderType.Unknown;
            Status = StatusType.Active;

            FaceThumbnail = string.Empty;
        }

        public GuestAccount() { }

        public void ModifyAddress(GuestAccountAddress address)
        {
            if (ChangedAddresses == null)
            {
                ChangedAddresses = new List<GuestAccountAddress>(1);
            }
            if (!ChangedAddresses.Contains(address))
            {
                ChangedAddresses.Add(address);
            }
        }

        public void ModifyPhone(GuestAccountPhone phone)
        {
            if (ChangedPhoneNumbers == null)
            {
                ChangedPhoneNumbers = new List<GuestAccountPhone>(1);
            }

            if (!ChangedPhoneNumbers.Contains(phone))
            {
                ChangedPhoneNumbers.Add(phone);
            }
        }


        public void AddHash(GuestAccountHash hash)
        {
            Hashes.Add(hash);
        }


        #region save   - insert/update
        public void Save(string initialLocationId, bool publishOnSave, bool publishAllVouchers = true)
        {
            if (GuestAccountId <= 0)
            {
                Insert(initialLocationId);
            }
            else
            {
                Update();
            }

            if (ChangedAddresses != null)
            {
                foreach (GuestAccountAddress address in ChangedAddresses)
                {
                    address.Save(this.GuestAccountId, this.CompanyCode);
                }
            }

            if (ChangedPhoneNumbers != null)
            {
                foreach (GuestAccountPhone phone in ChangedPhoneNumbers)
                {
                    if (string.IsNullOrWhiteSpace(phone.PhoneNumber))
                    {
                        // if blank entry, set GuestAccountPhone to original(stored in PhoneNumberId) to delete the phone number
                        phone.PhoneNumber = phone.PhoneNumberId;
                        RemovePhoneAndCommit(phone);
                    }
                    else
                    {
                        AddPhoneAndCommit(phone);
                    }
                }
            }

            //check if this is a local account. if it is then publish down the local account changes to the TM
            if (publishOnSave && this.ChargeableLocalAccounts != null && this.ChargeableLocalAccounts.Count > 0)
            {
                GuestAccountLocal.PublishAccount(this, null, this.CompanyCode, publishAllVouchers);
            }
        }

       /* private static void SendFaceFind(string companyCode, int guestAccountId, string email)
        {
            try
            {
                //any new guest's need to get passed async to the facial rec engine
                FacialRecognition.FacialRecognitionClient client = new FacialRecognition.FacialRecognitionClient();
                client.FindFaceByEmail(companyCode, guestAccountId, email);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private static void SendFaceFindComplete(IAsyncResult ar)
        {
        }*/

        private void Insert(string originatingLocationId)
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(this.CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[17];

                prm[0] = new SqlParameter("@Company", SqlDbType.VarChar, 128);
                if (!string.IsNullOrWhiteSpace(Company))
                {
                    prm[0].Value = Company;
                }

                prm[1] = new SqlParameter("@FirstName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(FirstName))
                {
                    prm[1].Value = FirstName;
                }

                prm[2] = new SqlParameter("@LastName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(LastName))
                {
                    prm[2].Value = LastName;
                }

                prm[3] = new SqlParameter("@OriginatingLocationId", SqlDbType.UniqueIdentifier);
                if (!string.IsNullOrWhiteSpace(originatingLocationId))
                {
                    prm[3].Value = new Guid(originatingLocationId);
                }

                prm[4] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(Email))
                {
                    prm[4].Value = Email;
                }

                prm[5] = new SqlParameter("@DateOfBirth", SqlDbType.DateTime);
                if (DateOfBirth != null)
                {
                    prm[5].Value = DateOfBirth.Value;
                }

                prm[6] = new SqlParameter("@Gender", SqlDbType.Int);
                prm[6].Value = Gender;


                prm[7] = new SqlParameter("@Notes", SqlDbType.VarChar, 4000);
                if (!string.IsNullOrWhiteSpace(Notes))
                {
                    prm[7].Value = Notes;
                }

                prm[8] = new SqlParameter("@Status", SqlDbType.TinyInt);
                prm[8].Value = (int)this.Status;


                prm[9] = new SqlParameter("@Source", SqlDbType.TinyInt);
                prm[9].Value = (int)this.Source;

                prm[10] = new SqlParameter("@LocationIds", SqlDbType.Structured);
                prm[10].TypeName = "IDListType";

                if (this.LocationIds != null && this.LocationIds.Count > 0)
                {
                    prm[10].Value = this.GetLocationTable();
                }
                else
                {
                    prm[10].Value = GuestAccount.GetEmptyLocationTable();
                }

                prm[11] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[12] = new SqlParameter("@Password", SqlDbType.NVarChar, 256);

                if (this.LoginAccount != null && !string.IsNullOrWhiteSpace(LoginAccount.UserName))
                {
                    prm[11].Value = LoginAccount.UserName;
                    prm[12].Value = LoginAccount.Password;
                }

                prm[13] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[13].Value = Users.GetCurrentLoggedInUserId();

                prm[14] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[14].Direction = ParameterDirection.Output;

                prm[15] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[15].Direction = ParameterDirection.ReturnValue;

                prm[16] = new SqlParameter("@CompanyEmployeeId", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(CompanyEmployeeId))
                {
                    prm[16].Value = CompanyEmployeeId;
                }

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_Create", prm);

                if (prm[14].Value != DBNull.Value && prm[14].Value != null)
                {
                    //create any extra hashes beyond the default single one for this GA
                    this.GuestAccountId = Convert.ToInt32(prm[14].Value);
                }
                else
                {
                    TestSaveReturnValue(Convert.ToInt32(prm[15].Value));
                }
            }
            catch (Exceptions.BusinessRuleException)
            {
                throw;//let these bubble up
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw new Exceptions.BusinessRuleException(-1, "Unable to save. Error: " + ex.Message);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void Update()
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(CompanyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[15];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = GuestAccountId;

                prm[1] = new SqlParameter("@Company", SqlDbType.VarChar, 128);
                if (!string.IsNullOrWhiteSpace(Company))
                {
                    prm[1].Value = Company;
                }

                prm[2] = new SqlParameter("@FirstName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(FirstName))
                {
                    prm[2].Value = FirstName;
                }

                prm[3] = new SqlParameter("@LastName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(LastName))
                {
                    prm[3].Value = LastName;
                }

                prm[4] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(Email))
                {
                    prm[4].Value = Email;
                }

                prm[5] = new SqlParameter("@DateOfBirth", SqlDbType.DateTime);
                if (DateOfBirth != null)
                {
                    prm[5].Value = DateOfBirth.Value;
                }

                prm[6] = new SqlParameter("@Gender", SqlDbType.Int);
                prm[6].Value = Gender;


                prm[7] = new SqlParameter("@Notes", SqlDbType.VarChar, 4000);
                if (Notes != null)
                {
                    prm[7].Value = Notes;
                }

                prm[8] = new SqlParameter("@Status", SqlDbType.TinyInt);
                prm[8].Value = (int)this.Status;


                prm[9] = new SqlParameter("@LocationIds", SqlDbType.Structured);
                prm[9].TypeName = "IDListType";
                prm[9].Value = this.GetLocationTable();

                prm[10] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[11] = new SqlParameter("@Password", SqlDbType.NVarChar, 256);

                if (this.LoginAccount != null && !string.IsNullOrWhiteSpace(LoginAccount.UserName))
                {
                    prm[10].Value = LoginAccount.UserName;
                    prm[11].Value = LoginAccount.Password;
                }

                prm[12] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[12].Value = Users.GetCurrentLoggedInUserId();

                prm[13] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[13].Direction = ParameterDirection.ReturnValue;

                prm[14] = new SqlParameter("@CompanyEmployeeId", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(CompanyEmployeeId))
                {
                    prm[14].Value = CompanyEmployeeId;
                }

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_Update", prm);

                if (prm[13].Value != DBNull.Value && prm[13].Value != null)
                {
                    TestSaveReturnValue(Convert.ToInt32(prm[13].Value));

                }
            }
            catch (Exceptions.BusinessRuleException)
            {
                throw;//let these bubble up
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw new Exceptions.BusinessRuleException(-1, "Unable to save. Error: " + ex.Message);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void TestSaveReturnValue(int retVal)
        {
            switch (retVal)
            {
                case 0:
                    //good to go!
                    break;
                case -1:
                default://anything not zero or listed assume failure!!
                    throw new Exceptions.BusinessRuleException(-1, "Unable to save. Unknown error.");
                case -2:
                    throw new Exceptions.BusinessRuleException(-1, "Unable to save. The user name is already in use.");
                case -3:
                    throw new Exceptions.BusinessRuleException(-1, "Unable to save. The email address is already in use.");
                case -4:
                    throw new Exceptions.BusinessRuleException(-1, "Unable to save. The account number is already in use.");
            }
        }

        #endregion

        public void AddPhoneAndCommit(GuestAccountPhone phone)
        {
            if (string.IsNullOrWhiteSpace(phone.PhoneNumber))
            {
                Logger.Publish(Log.LogLevel.Informational, "GuestAccount.AddPhoneAndCommand - phone number is being set to blank for guest: " + this.GuestAccountId.ToString());
            }

            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(this.CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = this.GuestAccountId;

                prm[1] = new SqlParameter("@PhoneNumber", SqlDbType.VarChar, 12);
                string cleanedPhoneNumber = Regex.Replace(phone.PhoneNumber, @"[^\d]", "");
                prm[1].Value = cleanedPhoneNumber;

                prm[2] = new SqlParameter("@PhoneType", SqlDbType.Int);
                prm[2].Value = phone.Type;

                prm[3] = new SqlParameter("@Extension", SqlDbType.VarChar, 10);
                if (!string.IsNullOrWhiteSpace(phone.Extension))
                {
                    prm[3].Value = phone.Extension;
                }

                prm[4] = new SqlParameter("@PhoneNumberId", SqlDbType.VarChar, 12);
                prm[4].Value = phone.PhoneNumberId;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_AddPhone", prm);

                if (!string.IsNullOrWhiteSpace(phone.PhoneNumberId) && phone.PhoneNumberId != phone.PhoneNumber)
                {
                    //if the phone has changed remove the original hash
                    string oldHashString = NEXTEP.Common.Cryptography.Security.CalculateHash(phone.PhoneNumberId);
                    GuestAccount.RemoveHash(this.CompanyCode, this.GuestAccountId, oldHashString);
                }

                phone.PhoneNumberId = phone.PhoneNumber;
                if (!string.IsNullOrWhiteSpace(phone.PhoneNumber))
                {
                    //always add the phone number hash to the guest
                    string hashString = NEXTEP.Common.Cryptography.Security.CalculateHash(phone.PhoneNumber);
                    GuestAccountHash hash = new GuestAccountHash(hashString, HashType.Phone);
                    GuestAccount.CreateHash(this.CompanyCode, this.GuestAccountId, hash);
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

        public void RemovePhoneAndCommit(GuestAccountPhone phone)
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(this.CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = this.GuestAccountId;

                prm[1] = new SqlParameter("@PhoneNumber", SqlDbType.VarChar, 12);
                prm[1].Value = phone.PhoneNumber;

                prm[2] = new SqlParameter("@PhoneHash", SqlDbType.VarChar, 50);
                prm[2].Value = phone.PhoneNumberHash;


                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_DeletePhone", prm);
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

        public void ResetMfa()
        {
            //Remove MFA saved date so guest will have to re-register
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(this.CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = this.GuestAccountId;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_ResetMfa", prm);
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

        public void CreateWithOrder(int orderIntId, string locationId)
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(this.CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[18];

                prm[0] = new SqlParameter("@Company", SqlDbType.VarChar, 128);
                if (!string.IsNullOrWhiteSpace(Company))
                {
                    prm[0].Value = Company;
                }

                prm[1] = new SqlParameter("@FirstName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(FirstName))
                {
                    prm[1].Value = FirstName;
                }

                prm[2] = new SqlParameter("@LastName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(LastName))
                {
                    prm[2].Value = LastName;
                }

                prm[3] = new SqlParameter("@OriginatingLocationId", SqlDbType.UniqueIdentifier);
                prm[3].Value = new Guid(locationId);

                prm[4] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(Email))
                {
                    prm[4].Value = Email;
                }

                prm[5] = new SqlParameter("@DateOfBirth", SqlDbType.DateTime);
                if (DateOfBirth != null)
                {
                    prm[5].Value = DateOfBirth.Value;
                }

                prm[6] = new SqlParameter("@Gender", SqlDbType.Int);
                prm[6].Value = Gender;


                prm[7] = new SqlParameter("@Notes", SqlDbType.VarChar, 4000);
                if (!string.IsNullOrWhiteSpace(Notes))
                {
                    prm[7].Value = Notes;
                }

                prm[8] = new SqlParameter("@OrderIntId", SqlDbType.Int);
                prm[8].Value = orderIntId;

                prm[9] = new SqlParameter("@PhoneNumber", SqlDbType.VarChar, 128);
                if (PhoneNumbers.Count > 0)
                {
                    prm[9].Value = PhoneNumbers[0].PhoneNumber;
                }

                prm[10] = new SqlParameter("@Hash", SqlDbType.VarChar, 50);
                prm[11] = new SqlParameter("@HashType", SqlDbType.Int);

                if (Hashes.Count > 0)
                {
                    prm[10].Value = Hashes[0].Hash;
                    prm[11].Value = (int)Hashes[0].Type;
                }

                prm[12] = new SqlParameter("@Address", SqlDbType.VarChar, 128);
                prm[13] = new SqlParameter("@Address2", SqlDbType.VarChar, 128);
                prm[14] = new SqlParameter("@City", SqlDbType.VarChar, 50);
                prm[15] = new SqlParameter("@State", SqlDbType.VarChar, 2);
                prm[16] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);

                if (this.Addresses.Count > 0)
                {
                    GuestAccountAddress address = this.Addresses[0];
                    if (!string.IsNullOrWhiteSpace(address.Address1))
                    {
                        prm[12].Value = address.Address1;
                    }
                    if (!string.IsNullOrWhiteSpace(address.Address2))
                    {
                        prm[13].Value = address.Address2;
                    }
                    if (!string.IsNullOrWhiteSpace(address.City))
                    {
                        prm[14].Value = address.City;
                    }
                    if (!string.IsNullOrWhiteSpace(address.State))
                    {
                        prm[15].Value = address.State;
                    }
                    if (!string.IsNullOrWhiteSpace(address.PostalCode))
                    {
                        prm[16].Value = address.PostalCode;
                    }
                }

                prm[17] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[17].Direction = ParameterDirection.Output;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_CreateWithOrder", prm);

                if (prm[17].Value != DBNull.Value && prm[17].Value != null)
                {
                    //create any extra hashes beyond the default single one for this GA
                    this.GuestAccountId = Convert.ToInt32(prm[17].Value);

                    if (Hashes.Count > 1)
                    {
                        for (int i = 1; i < Hashes.Count; i++)
                        {
                            CreateHash(CompanyCode, GuestAccountId, Hashes[i]);
                        }
                    }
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

        public static void CreateHash(string companyCode, int guestAccountId, GuestAccountHash hash)
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                prm[1] = new SqlParameter("@Hash", SqlDbType.VarChar, 50);
                prm[1].Value = hash.Hash;
                prm[2] = new SqlParameter("@HashType", SqlDbType.Int);
                prm[2].Value = (int)hash.Type;


                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountHash_Create", prm);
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

        public static void RemoveHash(string companyCode, int guestAccountId, string hash)
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                prm[1] = new SqlParameter("@Hash", SqlDbType.VarChar, 50);
                prm[1].Value = hash;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountHash_Delete", prm);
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

        /// <summary>
        /// Updates fields on the guest account and insert a previous order record
        /// </summary>
        public void UpdateWithOrder(int orderIntId)
        {
            //update the basic fields and also update any address/phone fields as needed
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[18];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = GuestAccountId;


                prm[1] = new SqlParameter("@OrderIntId", SqlDbType.Int);
                prm[1].Value = orderIntId;


                prm[2] = new SqlParameter("@FirstName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(FirstName))
                {
                    prm[2].Value = FirstName;
                }

                prm[3] = new SqlParameter("@LastName", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(LastName))
                {
                    prm[3].Value = LastName;
                }

                prm[4] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(Email))
                {
                    prm[4].Value = Email;
                }

                prm[5] = new SqlParameter("@Gender", SqlDbType.Int);
                prm[5].Value = Gender;


                prm[6] = new SqlParameter("@Notes", SqlDbType.VarChar, 4000);
                if (!string.IsNullOrWhiteSpace(Notes))
                {
                    prm[6].Value = Notes;
                }

                prm[7] = new SqlParameter("@PhoneNumberId", SqlDbType.VarChar, 12);
                prm[8] = new SqlParameter("@PhoneNumber", SqlDbType.VarChar, 12);


                if (ChangedPhoneNumbers != null && ChangedPhoneNumbers.Count > 0)
                {
                    prm[7].Value = ChangedPhoneNumbers[0].PhoneNumberId;
                    prm[8].Value = ChangedPhoneNumbers[0].PhoneNumber;
                }

                prm[9] = new SqlParameter("@Hash", SqlDbType.VarChar, 50);
                prm[10] = new SqlParameter("@HashType", SqlDbType.Int);

                if (Hashes.Count > 0)
                {
                    prm[9].Value = Hashes[0].Hash;
                    prm[10].Value = (int)Hashes[0].Type;
                }

                prm[11] = new SqlParameter("@GuestAccountAddressId", SqlDbType.Int);
                prm[12] = new SqlParameter("@Address", SqlDbType.VarChar, 128);
                prm[13] = new SqlParameter("@Address2", SqlDbType.VarChar, 128);
                prm[14] = new SqlParameter("@City", SqlDbType.VarChar, 50);
                prm[15] = new SqlParameter("@State", SqlDbType.VarChar, 2);
                prm[16] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
                prm[17] = new SqlParameter("@LastChangedEmployeeId", SqlDbType.UniqueIdentifier);
                if (ChangedAddresses != null && ChangedAddresses.Count > 0)
                {
                    GuestAccountAddress address = this.Addresses[0];
                    if (address.GuestAccountAddressId > 0)
                    {
                        prm[11].Value = address.GuestAccountAddressId;
                    }
                    if (!string.IsNullOrWhiteSpace(address.Address1))
                    {
                        prm[12].Value = address.Address1;
                    }
                    if (!string.IsNullOrWhiteSpace(address.Address2))
                    {
                        prm[13].Value = address.Address2;
                    }
                    if (!string.IsNullOrWhiteSpace(address.City))
                    {
                        prm[14].Value = address.City;
                    }
                    if (!string.IsNullOrWhiteSpace(address.State))
                    {
                        prm[15].Value = address.State;
                    }
                    if (!string.IsNullOrWhiteSpace(address.PostalCode))
                    {
                        prm[16].Value = address.PostalCode;
                    }
                    if (LastChangedEmployeeId != Guid.Empty)
                    {
                        prm[17].Value = LastChangedEmployeeId;
                    }
                }


                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_UpdateWithOrder", prm);

                if (Hashes.Count > 1)
                {
                    //create any extra hashes beyond the default single one for this GA... the first one is added/updated in the main proc
                    for (int i = 1; i < Hashes.Count; i++)
                    {
                        prm = new SqlParameter[3];

                        prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                        prm[0].Value = GuestAccountId;
                        prm[1] = new SqlParameter("@Hash", SqlDbType.VarChar, 50);
                        prm[1].Value = Hashes[i].Hash;
                        prm[2] = new SqlParameter("@HashType", SqlDbType.Int);
                        prm[2].Value = (int)Hashes[i].Type;

                        result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountHash_Create", prm);
                    }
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

        /// <summary>
        /// adds a previous orders to this guest account. The guest account record must already be loaded for this method to work properly
        /// don't use this on a new guest account that hasn't been saved
        /// </summary>
        public void AddPreviousOrder(int orderIntId)
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(CompanyCode);

            System.Diagnostics.Debug.Assert(GuestAccountId > 0); //sanity, make sure the record is already loaded

            try
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = this.GuestAccountId;

                prm[1] = new SqlParameter("@OrderIntId", SqlDbType.Int);
                prm[1].Value = orderIntId;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_AddPreviousOrder", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                Logger.Publish(Log.LogLevel.Informational, $"Previous Order with orderIntId: {orderIntId}, has been saved");
                sqlConn.Close();
            }
        }

        public void LoadFromDataRow(DataRow gaRow, bool returnFace)
        {
            GuestAccountId = Convert.ToInt32(gaRow["GuestAccountId"]);

            if (gaRow["Company"] != DBNull.Value)
            {
                Company = gaRow["Company"].ToString();
            }

            if (gaRow["CompanyEmployeeId"] != DBNull.Value)
            {
                CompanyEmployeeId = gaRow["CompanyEmployeeId"].ToString();
            }

            if (gaRow["FirstName"] != DBNull.Value)
            {
                FirstName = gaRow["FirstName"].ToString();
            }
            else
            {
                FirstName = string.Empty;
            }

            if (gaRow["LastName"] != DBNull.Value)
            {
                LastName = gaRow["LastName"].ToString();
            }
            else
            {
                LastName = string.Empty;
            }

            if (gaRow["OriginatingLocationId"] != DBNull.Value)
            {
                OriginatingLocationId = gaRow["OriginatingLocationId"].ToString();
            }
            if (gaRow["Email"] != DBNull.Value)
            {
                Email = gaRow["Email"].ToString();
            }
            if (gaRow["Status"] != DBNull.Value)
            {
                Status = (StatusType)Convert.ToInt32(gaRow["Status"]);
            }
            if (gaRow["DateOfBirth"] != DBNull.Value)
            {
                DateOfBirth = Convert.ToDateTime(gaRow["DateOfBirth"]);
            }
            if (gaRow["Gender"] != DBNull.Value)
            {
                Gender = (GenderType)Convert.ToInt32(gaRow["Gender"]);
            }

            if (gaRow["Notes"] != DBNull.Value)
            {
                Notes = gaRow["Notes"].ToString();
            }

            if (gaRow["UserName"] != DBNull.Value)
            {
                this.LoginAccount = new GuestAccountLogin(gaRow);
            }

            if (returnFace && gaRow["Picture"] != DBNull.Value)
            {
                byte[] faceDate = (byte[])gaRow["Picture"];
                this.FaceThumbnail = Utilities.ImageUtility.MakeThumbnail(faceDate);
            }

            if (gaRow.Table.Columns.Contains("DefaultLocation")
                && gaRow["DefaultLocation"] != DBNull.Value)
            {
                this.DefaultLocation = gaRow["DefaultLocation"].ToString();
            }
            if (gaRow.Table.Columns.Contains("RememberMfaDate") && gaRow["RememberMfaDate"] != DBNull.Value)
            {
                this.RememberMfaDate = (bool)gaRow["RememberMfaDate"];
            }
            if (gaRow.Table.Columns.Contains("LastMfaDate") && gaRow["LastMfaDate"] != DBNull.Value)
            {
                this.LastMfaDate = Convert.ToDateTime(gaRow["LastMfaDate"]);
            }
        }

        public List<string> GetRelatedLocations()
        {
            List<string> result = new List<string>();

            if (GuestAccountId == 0)
            {
                return result;
            }

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(CompanyCode);

            System.Diagnostics.Debug.Assert(GuestAccountId > 0); //sanity, make sure the record is already loaded

            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = this.GuestAccountId;

                DataTable dt = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_GetRelatedLocations", prm).Tables[0];
                result = dt.Rows.OfType<DataRow>().Select(dr => dr.Field<Guid>("LocationId").ToString()).ToList();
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

        public void LoadAddressFromTable(DataTable dt)
        {
            this.Addresses.Clear();

            foreach (DataRow dr in dt.Rows)
            {
                if (this.GuestAccountId.ToString() == dr["GuestAccountId"].ToString())
                {
                    GuestAccountAddress address = new GuestAccountAddress(dr);
                    this.Addresses.Add(address);
                }
            }
        }

        public void LoadPhoneNumbersFromTable(DataTable dt)
        {
            this.PhoneNumbers.Clear();

            foreach (DataRow dr in dt.Rows)
            {
                if (this.GuestAccountId.ToString() == dr["GuestAccountId"].ToString())
                {
                    GuestAccountPhone phone = new GuestAccountPhone(dr);
                    this.PhoneNumbers.Add(phone);
                }
            }
        }

        public void LoadPreviousOrdersFromTable(DataTable dt, string locationId)
        {
            try
            {
                PreviousOrders.Clear();
                LocationPublishedItems = null;

                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    LocationPublishedItems = GetLocationPublishedItems(locationId);
                }

                if (LocationPublishedItems == null)
                {
                    GetUnfilteredPreviousOrders(dt);
                }
                else
                {
                    LoopThroughPreviousOrderBatches(dt, locationId);
                }
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        public virtual void LoopThroughPreviousOrderBatches(DataTable dt, string locationId)
        {
            bool canCallSPROC = true;
            
            for(int loopCount = 0; loopCount < Properties.Settings.Default.PreviousOrderLoopCount; loopCount++)
            {
                if(dt != null)
                    FilterSavedPreviousOrders(dt);

                if (PreviousOrders.Count < PreviousOrdersDisplayCount && canCallSPROC)
                {
                    dt = GetNextBatchOfPreviousOrders(GetNextMaxOrderIntId(dt), locationId, GuestAccountId);
                    if (SprocCallIsStillValid(dt))
                        canCallSPROC = false;
                }
                else
                {
                    break;
                }
            }
        }
        private bool SprocCallIsStillValid(DataTable dt)
        {
            int batchSize = 10; // this is a default batch size. A static value matches in the SPROC.
            return dt == null || dt.Rows.Count < batchSize;
        }
        public int GetNextMaxOrderIntId(DataTable dt)
        {
            int nextId = 0;
            foreach(DataRow row in dt.Rows)
            {
                int temp = 0;
                if(int.TryParse(row["OrderIntId"].ToString(), out temp))
                {
                    if (temp < nextId || nextId == 0)
                        nextId = temp;
                }
            }
            return nextId;
        }
        private DataTable GetNextBatchOfPreviousOrders(int nextMaxOrderIntId, string locationId, int guestAccountId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(CompanyCode);

            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;
                prm[1] = new SqlParameter("@MaxOrderIntId", SqlDbType.Int);
                prm[1].Value = nextMaxOrderIntId;
                prm[2] = new SqlParameter("@LocationId", SqlDbType.VarChar, 36);
                prm[2].Value = locationId;                

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountPreviousOrders_GetNextBatch", prm);
                
                if (ds.Tables.Count == 1 && ds.Tables[0].Rows.Count > 0)
                {
                    return ds.Tables[0];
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

            return null;
        }
        public virtual void GetUnfilteredPreviousOrders(DataTable dt)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (this.GuestAccountId.ToString() == dr["GuestAccountId"].ToString())
                {
                    GuestAccountPreviousOrder po = new GuestAccountPreviousOrder(dr);
                    this.PreviousOrders.Add(po);
                }
            }
        }
        public void FilterSavedPreviousOrders(DataTable dt)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if(PreviousOrders.Count < PreviousOrdersDisplayCount)
                {
                    AddPerviousOrderToList(dr);
                }
            }
            // We can work on the My Favorites here
            GetUniqueOrders();
        }
        public void AddPerviousOrderToList(DataRow dr)
        {
            if (GuestAccountId.ToString() == dr["GuestAccountId"].ToString())
            {
                GuestAccountPreviousOrder po = new GuestAccountPreviousOrder(dr);
                po.GetFilteredPreviousOrder(LocationPublishedItems, CurrentDevice, CurrentMenuDayParts);
                if(po.GuestAccountPreviousOrderItems.Count > 0)
                    PreviousOrders.Add(po);
            }
        }
        public void GetUniqueOrders()
        {
            List<GuestAccountPreviousOrder> uniqueList = new List<GuestAccountPreviousOrder>();
            if (PreviousOrders.Count != 0)
            {
                for (int index = 0; index < PreviousOrders.Count; index++)
                {
                    if (!IsDuplicateOrder(index))
                        uniqueList.Add(PreviousOrders[index]);
                }
            }
            AssignPreviousOrders(uniqueList);
        }
        private bool IsDuplicateOrder(int index)
        {
            bool duplicate = false;
            for (int dupIndex = 0; dupIndex < index; dupIndex++)
            {
                // if we have the exact same order, we have a duplicate
                if (PreviousOrders[dupIndex].Equals(PreviousOrders[index]))
                {
                    duplicate = true;
                    break;
                }

                // if we have different orders with the same items, we have a duplicate!
                if (PreviousOrders[dupIndex].GuestAccountPreviousOrderItems.Count == PreviousOrders[index].GuestAccountPreviousOrderItems.Count)
                {
                    int countOfMatches = ComparePreviousOrderItems(index, dupIndex);
                    if (countOfMatches == PreviousOrders[index].GuestAccountPreviousOrderItems.Count)
                    {
                        duplicate = true;
                        break;
                    }
                }
            }

            return duplicate;
        }

        private int ComparePreviousOrderItems(int index, int dupIndex)
        {
            int countOfMatches = 0;
            for (int itemIndex = 0; itemIndex < PreviousOrders[index].GuestAccountPreviousOrderItems.Count; itemIndex++)
            {
                bool sameThing = PreviousOrders[dupIndex].GuestAccountPreviousOrderItems
                                    .Where(i => i.Equals(PreviousOrders[index].GuestAccountPreviousOrderItems[itemIndex]))
                                    .ToList().Count > 0;
                if (sameThing)
                {
                    countOfMatches++;
                }
            }

            return countOfMatches;
        }

        private void AssignPreviousOrders(List<GuestAccountPreviousOrder> newList)
        {
            PreviousOrders.Clear();
            foreach (GuestAccountPreviousOrder order in newList)
                PreviousOrders.Add(order);
        }
        public virtual List<LocationPublishedItem> GetLocationPublishedItems(string locationId)
        {
            List<LocationPublishedItem> list = null;

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(CompanyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.NVarChar, 36);
                prm[0].Value = locationId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMenuPublishedItems_Get", prm);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Error retrieving published items for Company: {CompanyCode}, Location: {locationId}. Exception Message: {ex.Message.ToString()}");
                return new List<LocationPublishedItem>();
            }

            if(ds.Tables[0].Rows.Count > 0)
            {
                list = new List<LocationPublishedItem>();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    LocationPublishedItem item = CreatePublishedItemFromDataRow(row);
                    if(item != null)
                        list.Add(item);
                }
            }

            return list;
        }
        private LocationPublishedItem CreatePublishedItemFromDataRow(DataRow row)
        {
            LocationPublishedItem publishedItem = new LocationPublishedItem();
            int id = 0;
            if (int.TryParse(row["LocationMenuId"].ToString(), out id))
            {
                publishedItem.LocationMenuId = id;
            }
            
            publishedItem.POSId = row["POSId"].ToString();

            if(!string.IsNullOrWhiteSpace(row["DayPart"].ToString()))
            {
                string[] dayparts = row["DayPart"].ToString().Split('|');
                if(dayparts != null)
                {
                    publishedItem.DayParts = new List<string>(dayparts);
                }
            }
            if (!string.IsNullOrWhiteSpace(row["Devices"].ToString()))
            {
                string[] devices = row["Devices"].ToString().Split('|');

                if (devices != null)
                {
                    publishedItem.Devices = new List<string>(devices);
                }
            }

            if (KeepPublishedItemForFiltering(publishedItem))
            {
                return publishedItem;
            }
            else
            {
                return null;
            }
        }
        private bool KeepPublishedItemForFiltering(LocationPublishedItem publishedItem)
        {
            bool passedDeviceCheck = false;
            if (publishedItem.Devices == null || publishedItem.Devices.Count == 0)
            {
                passedDeviceCheck = true;
            }
            else
            {
                passedDeviceCheck = publishedItem.Devices.Contains(CurrentDevice);
            }

            bool passedDayPartCheck = false;
            if (CurrentMenuDayParts == null || CurrentMenuDayParts.Count == 0)
            {
                passedDayPartCheck = true;
            }
            else if(publishedItem.DayParts.Contains("Always"))
            {
                passedDayPartCheck = true;
            }
            else if (publishedItem.DayParts != null && publishedItem.DayParts.Count > 0 && CurrentMenuDayParts.Count > 0)
            {
                passedDayPartCheck = publishedItem.DayParts.Except(CurrentMenuDayParts).ToList().Count == 0;
            }
            
            return passedDeviceCheck && passedDayPartCheck;
        }

        public void LoadLocationFromTable(DataTable dt)
        {
            this.LocationIds.Clear();
            this.LocationIdAndNames.Clear();
            LocationIdAndName locationInfo = new LocationIdAndName();

            foreach (DataRow dr in dt.Rows)
            {
                if (this.GuestAccountId.ToString() == dr["GuestAccountId"].ToString())
                {
                    string locationId = dr["LocationId"].ToString();
                    string locationName = dr["Name"].ToString();
                    if (GuestAccount.GuestAccountController.IsLocationValid(locationId))
                    {
                        this.LocationIds.Add(locationId.ToUpper());


                        locationInfo.LocationId = locationId.ToUpper();
                        locationInfo.LocationName = locationName;
                        this.LocationIdAndNames.Add(locationInfo);
                    }
                }
            }
        }

        /// <summary>
        /// returns a list of price level names that are tied to the passed in location
        /// </summary>
        public static List<string> GetLocationPriceLevels(string companyIdentifier, string locationId, bool savedCopy)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyIdentifier);
            List<string> priceLevels = new List<string>();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                prm[1] = new SqlParameter("@SavedCopy", SqlDbType.Bit);
                prm[1].Value = savedCopy;

                string result = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "LocationMenus_GetPriceLevels", prm) as string;
                if (!string.IsNullOrEmpty(result))
                {
                    XmlDocument priceLevelXml = new XmlDocument();
                    priceLevelXml.LoadXml(result);

                    foreach (XmlElement element in priceLevelXml.DocumentElement)
                    {
                        priceLevels.Add(element.GetAttribute("name"));
                    }
                }

                return priceLevels;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return priceLevels;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static List<KeyValuePair<string, string>> GetLocationDiscounts(string locationId, bool savedCopy)
        {
            List<KeyValuePair<string, string>> discounts = new List<KeyValuePair<string, string>>();
            Locations currentLocation = Locations.GetLocation(locationId);
            Configuration config = new Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, currentLocation);
            XmlDocument configXml = config.Get();
            if (String.IsNullOrEmpty(configXml.OuterXml))
            {
                configXml.LoadXml("<DISCOUNTS />");
            }

            XmlNodeList nodeListDiscounts = configXml.DocumentElement.SelectNodes("/DISCOUNTS/DISCOUNT");

            if (nodeListDiscounts.Count > 0)
            {
                foreach (XmlNode oDiscount in nodeListDiscounts)
                {
                    discounts.Add(new KeyValuePair<string, string>(oDiscount.Attributes["ID"].Value, oDiscount.Attributes["name"].Value));
                }
            }
            return discounts;
        }

        public void LoadChargeableLocalAccountsFromTable(DataTable dt, DateTime? locationTime = null)
        {

            this.ChargeableLocalAccounts = new List<GuestAccountLocal>(dt.Rows.Count);
            //chargeable local accounts...
            foreach (DataRow dr in dt.Rows)
            {
                if (this.GuestAccountId.ToString() == dr["GuestAccountId"].ToString())
                {
                    GuestAccountLocal gal = new GuestAccountLocal(dr);

                    //load most recent voucher data
                    if (gal.UsageType == GuestAccountLocalUsageType.Voucher)
                    {
                        LoadVouchers(gal, locationTime);
                    }
                    this.ChargeableLocalAccounts.Add(gal);
                }
            }
        }

        public void LoadVouchers(GuestAccountLocal gal, DateTime? locationTime = null)
        {
            int maxVouchers = 1;
            GuestAccountLocalVoucherRepo vr = new GuestAccountLocalVoucherRepo();
            gal.Vouchers = vr.GetGuestAccountLocalVouchersByGuestAccountLocal(gal, locationTime, null, CompanyCode).Take(maxVouchers).ToList();
        }

        /// <summary>
        /// updates the last login date for this guest account
        /// </summary>
        public void TrackLogin()
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(this.CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = GuestAccountId;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_TrackLogin", prm);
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

        /// <summary>
        /// updates the last login date for this guest account
        /// </summary>
        public static void TrackFailedLogin(string companyCode, string userName)
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_TrackFailedLogin", prm);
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

        /// <summary>
        /// updates the Change Password On Next Login this guest account
        /// </summary>
        public void ExpirePassword()
        {
            //add the guest account to the db and store this previous order with it
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(this.CompanyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = GuestAccountId;

                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_ForceChangePassword", prm);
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

        public virtual GuestAccount CallGetById(string companyCode, string id, int previousOrdersCount, bool returnFace, bool returnLocalAccounts,
            bool returnLocations, string emailOrUserName, string locationId, string currentDevice = null, List<string> dayparts = null)
        {
            return GetById(companyCode, id, previousOrdersCount, returnFace, returnLocalAccounts, returnLocations, emailOrUserName, locationId, currentDevice, dayparts);
        }

        /// <summary>
        /// pull the GuestAccount record by it's ID.
        /// optionally also pull previous order data and load
        /// </summary>
        public static GuestAccount GetById(string companyCode, string id, int previousOrdersCount, bool returnFace, bool returnLocalAccounts,
            bool returnLocations, string emailOrUserName, string locationId, string currentDevice = null, List<string> dayparts = null)

        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = id;
                prm[1] = new SqlParameter("@PreviousOrderCount", SqlDbType.Int);
                prm[1].Value = previousOrdersCount;
                prm[2] = new SqlParameter("@ReturnFace", SqlDbType.Bit);
                prm[2].Value = returnFace;
                prm[3] = new SqlParameter("@ReturnLocalAccounts", SqlDbType.Bit);
                prm[3].Value = returnLocalAccounts;
                prm[4] = new SqlParameter("@ReturnLocations", SqlDbType.Bit);
                prm[4].Value = returnLocations;

                prm[5] = new SqlParameter("@EmailOrUserName", SqlDbType.VarChar, 256);
                if (string.IsNullOrWhiteSpace(id))
                {
                    prm[5].Value = emailOrUserName;
                }

                prm[6] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    Company company = NEXTEP.Gateway.Common.API.Company.GetCompanyFromCompanyIdentifier(companyCode);
                    Guid locationGuid = new Guid();
                    if(!Guid.TryParse(locationId, out locationGuid))
                    {
                        
                        Locations loc = Locations.GetLocation(company.CompanyId, locationId);
                        prm[6].Value = new Guid(loc.LocationId.ToString());
                    }
                    else
                    {
                        prm[6].Value = new Guid(locationId);
                    }                    
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_Get", prm);

                //load up the GA object from the result set!
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    GuestAccount ga = new GuestAccount(companyCode, locationId);
                    LoadUpFromDataSet(ga, ds, returnFace, true, currentDevice, dayparts, locationId, previousOrdersCount);
                    return ga;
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

            return null;
        }

        /// <summary>
        ///  Checks if the location exist in guestlocationLocl table,if exists, returns true.
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="id"></param>
        /// <param name="locationId"></param>
        /// <returns></returns>
        public bool DoesLocationExist(string companyCode, string id, string locationId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            bool doesExist = false;
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = id;
                prm[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
                prm[1].Value = locationId;
                prm[2] = new SqlParameter("@DoesExist", SqlDbType.Bit);
                prm[2].Direction = ParameterDirection.Output;
                prm[2].Value = doesExist;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_CheckForLocation", prm);
                doesExist = (bool)prm[2].Value;
                return doesExist;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return doesExist;
        }


        public DataTable GetLocationTable()
        {
            DataTable dt = GuestAccount.GetEmptyLocationTable();

            if (this.LocationIds != null)
            {
                foreach (string locationId in LocationIds)
                {
                    DataRow dr = dt.NewRow();
                    dr["ID"] = locationId.ToUpper();
                    dt.Rows.InsertAt(dr, 0);
                }
            }

            return dt;
        }


        #region static methods


        /// <summary>
        /// will return 0 to many guest accounts that match the values provided.
        /// </summary>
        public static List<GuestAccount> GetByValue(string companyCode, string hash, string phone, string email, 
            int previousOrdersCount, bool returnFace, bool returnLocations, bool returnLocalAccounts, string locationId = null, 
            string firstName = null, string lastName =null, string themeId = null, string currentDevice = null, List<string> dayparts = null,
            DateTime? locationTime = null, bool includeAllAccountStatuses = false)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            List<GuestAccount> gaList = new List<GuestAccount>();
            try
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("GA - lookup by value. hash: {0}, phone {1}, email {2}", hash, phone, email));

                DataSet ds = new DataSet();
                SqlParameter[] prm = new SqlParameter[12];

                prm[0] = new SqlParameter("@Hash", SqlDbType.VarChar, 50);
                if (!string.IsNullOrWhiteSpace(hash))
                {
                    prm[0].Value = hash;
                }
                prm[1] = new SqlParameter("@Phone", SqlDbType.VarChar, 12);
                if (!string.IsNullOrWhiteSpace(phone))
                {
                    prm[1].Value = phone;
                }
                prm[2] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(email))
                {
                    prm[2].Value = email;
                }

                prm[3] = new SqlParameter("@PreviousOrderCount", SqlDbType.Int);
                prm[3].Value = previousOrdersCount;

                prm[4] = new SqlParameter("@ReturnFace", SqlDbType.Bit);
                prm[4].Value = returnFace;

                prm[5] = new SqlParameter("@ReturnLocalAccounts", SqlDbType.Bit);
                prm[5].Value = returnLocalAccounts;

                prm[6] = new SqlParameter("@ReturnLocations", SqlDbType.Bit);
                prm[6].Value = returnLocations;

                prm[7] = new SqlParameter("@LocationId", SqlDbType.VarChar, 36);
                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    prm[7].Value = locationId;
                }

                prm[8] = new SqlParameter("@FirstName", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(firstName))
                {
                    prm[8].Value = firstName;
                }

                prm[9] = new SqlParameter("@LastName", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(lastName))
                {
                    prm[9].Value = lastName;
                }

                prm[10] = new SqlParameter("@themeId", SqlDbType.VarChar, 50);
                if (!string.IsNullOrWhiteSpace(themeId))
                {
                    prm[10].Value = themeId;
                }

                prm[11] = new SqlParameter("@IncludeAllAccountStatuses", SqlDbType.Bit);
                prm[11].Value = includeAllAccountStatuses;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_GetByValue", prm);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow gaRow in ds.Tables[0].Rows)
                    {
                        GuestAccount ga = new GuestAccount(companyCode);
                        ga.LoadFromDataRow(gaRow, returnFace);
                        gaList.Add(ga);
                    }

                    if (ds.Tables.Count > 1)
                    {
                        foreach (GuestAccount ga in gaList)
                        {
                            ga.CompanyCode = companyCode;
                            LoadUpFromDataSet(ga, ds, false, false, currentDevice, dayparts, locationId, previousOrdersCount, locationTime);
                        }
                    }
                }
                else
                {
                    //no GA found!
                    Logger.Publish(Log.LogLevel.Informational, "GA - not found by value. This is a new guest");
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

            return gaList;
        }

        /// <summary>
        /// will return 0 to many guest accounts that match the values provided.
        /// </summary>
        public static List<GuestAccount> GetByEmail(string companyCode, string hash, string phone, string email,
            int previousOrdersCount, bool returnFace, bool returnLocations, bool returnLocalAccounts, string locationId = null,
            string firstName = null, string lastName = null, string themeId = null, string currentDevice = null, List<string> dayparts = null,
            DateTime? locationTime = null, bool includeAllAccountStatuses = false)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            List<GuestAccount> gaList = new List<GuestAccount>();
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(email))
                {
                    prm[0].Value = email;
                }

                //change this here to ashok's new stored procedure
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_GetByEmail", prm);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow gaRow in ds.Tables[0].Rows)
                    {
                        GuestAccount ga = new GuestAccount(companyCode);
                        ga.LoadFromDataRow(gaRow, returnFace);
                        gaList.Add(ga);
                    }

                    if (ds.Tables.Count > 1)
                    {
                        foreach (GuestAccount ga in gaList)
                        {
                            ga.CompanyCode = companyCode;
                            LoadUpFromDataSet(ga, ds, false, false, currentDevice, dayparts, locationId, previousOrdersCount, locationTime);
                        }
                    }
                }
                else
                {
                    //no GA found!
                    Logger.Publish(Log.LogLevel.Informational, "GA - not found by value. This is a new guest");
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

            return gaList;
        }

        public static List<GuestAccount> GetByGuestAccountId(string companyCode, string hash, string phone, string id,
            int previousOrdersCount, bool returnFace, bool returnLocations, bool returnLocalAccounts, string locationId = null,
            string firstName = null, string lastName = null, string themeId = null, string currentDevice = null, List<string> dayparts = null,
            DateTime? locationTime = null, bool includeAllAccountStatuses = false)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            List<GuestAccount> gaList = new List<GuestAccount>();
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@GuestAccountID", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(id))
                {
                    prm[0].Value = id;
                }

                prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar, 36);
                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    prm[1].Value = locationId;
                }

                prm[2] = new SqlParameter("@PreviousOrderCount", SqlDbType.Int);
                prm[2].Value = previousOrdersCount;

                prm[3] = new SqlParameter("@ReturnLocalAccounts", SqlDbType.Bit);
                prm[3].Value = returnLocalAccounts;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_GetById", prm);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow gaRow in ds.Tables[0].Rows)
                    {
                        GuestAccount ga = new GuestAccount(companyCode);
                        ga.LoadFromDataRow(gaRow, returnFace);
                        gaList.Add(ga);
                    }

                    if (ds.Tables.Count > 1)
                    {
                        foreach (GuestAccount ga in gaList)
                        {
                            ga.CompanyCode = companyCode;
                            LoadUpFromDataSet(ga, ds, false, false, currentDevice, dayparts, locationId, previousOrdersCount, locationTime);
                        }
                    }
                }
                else
                {
                    //no GA found!
                    Logger.Publish(Log.LogLevel.Informational, "GA - not found by value. This is a new guest");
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

            return gaList;
        }

        /// <summary>
        /// searches and returns a list of guest accounts. has a max number of rows it will return
        /// </summary>
        public static DataSet Search(string companyCode,
                                    int? accountTypeId,
                                    NEXTEP.Common.Enumerations.AccountStatusType? accountStatusType,
                                    string locationId,
                                    string nameSearchString,
                                    string emailSearchString,
                                    string accountNumberSearchString,
                                    string accountTypeSearch,
                                    Users user)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            Modules.DataBaseType dbType = Modules.GetDataBaseTypeByCompanyIdentifier(companyCode);
            try
            {
                SqlParameter[] prm;
                if (dbType == Modules.DataBaseType.Deli)
                {
                    prm = new SqlParameter[7];
                }
                else
                {
                    prm = new SqlParameter[8];
                }

                prm[0] = new SqlParameter("@NameSearchString", SqlDbType.VarChar, 64);
                if (!string.IsNullOrWhiteSpace(nameSearchString))
                {
                    prm[0].Value = nameSearchString;
                }
                prm[1] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                if (accountTypeId != null)
                {
                    prm[1].Value = accountTypeId.Value;
                }
                prm[2] = new SqlParameter("@AccountStatusType", SqlDbType.Int);
                if (accountStatusType != null)
                {
                    prm[2].Value = (int)accountStatusType.Value;
                }
                prm[3] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    prm[3].Value = new Guid(locationId);
                }
                prm[4] = new SqlParameter("@EmailSearchString", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(emailSearchString))
                {
                    prm[4].Value = emailSearchString;
                }
                prm[5] = new SqlParameter("@AccountNumberSearchString", SqlDbType.VarChar, 50);
                if (!string.IsNullOrWhiteSpace(accountNumberSearchString))
                {
                    prm[5].Value = accountNumberSearchString;
                }
                prm[6] = new SqlParameter("@AccountType", SqlDbType.TinyInt);
                if (!string.IsNullOrWhiteSpace(accountTypeSearch))
                {
                    prm[6].Value = Convert.ToInt16(accountTypeSearch);
                }

                if (dbType != Modules.DataBaseType.Deli)
                {
                    //if the user id is passed in, then send to the query a list of locations that this user is authorized to view
                    prm[7] = new SqlParameter("@LocationIds", SqlDbType.Structured);
                    if (user != null)
                    {
                        Company comp = API.Company.GetCompanyFromCompanyIdentifier(companyCode);
                        UserLocations.LoadSQLLocationsParam(prm[7], user, comp);
                    }
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_Search", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// searches for related orders to the guest account
        /// </summary>
        public static DataSet SearchOrders(string companyCode, int guestAccountId,
                                                DateTime startDate, DateTime endDate,
                                                Guid? locationId, int? guestAccountLocalId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                endDate = endDate.AddDays(1).AddSeconds(-1);
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;

                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;

                prm[3] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                if (locationId != null)
                {
                    prm[3].Value = locationId;
                }
                prm[4] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                if (guestAccountLocalId != null)
                {
                    prm[4].Value = guestAccountLocalId;
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_SearchOrders", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns all available payment method for this guest account
        /// </summary>
        public List<PaymentMethod> GetAvailablePaymentMethods(string licenseKey, string locationCode)
        {
            List<PaymentMethod> paymentMethods = new List<PaymentMethod>();

            //call the new Payment service and build a list of all available payment methods
            try
            {
                string commandString = string.Format("<GETPAYMENTMETHODS guestaccountid='{0}' />", this.GuestAccountId);
                string response = PaymentMethod.SendMessageToPaymentService(this.CompanyCode, locationCode, licenseKey, "GETPAYMENTMETHODS", commandString);

                //parse out the return payment methods
                if (!string.IsNullOrWhiteSpace(response))
                {
                    XmlDocument paymentDoc = new XmlDocument();
                    paymentDoc.LoadXml(response);

                    XmlNodeList paymentMethodList = paymentDoc.DocumentElement.SelectNodes("./PAYMENTMETHOD");
                    foreach (XmlElement paymentMethodXml in paymentMethodList)
                    {
                        try
                        {
                            PaymentMethod pm = new PaymentMethod(this.GuestAccountId, paymentMethodXml);
                            paymentMethods.Add(pm);
                        }
                        catch (Exception exp)
                        {
                            Logger.Publish(new Exception("Unable to parse payment method for guest: " + this.GuestAccountId + " - " + (this.Email ?? ""), exp));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return paymentMethods;
        }

        private int CancelAutoFundingByPaymentId(string paymentMethodId, string customerId)
        {
            int count = 0;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(customerId);
            try
            {
                Logger.Publish(Log.LogLevel.Debug, $"Attempting to cancel autofunding.");
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PaymentId", SqlDbType.Int);
                prm[0].Value = int.Parse(paymentMethodId);

                DataSet ds = new DataSet();
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_CancelAutoFundingByPaymentId", prm);
                Logger.Publish(Log.LogLevel.Debug, $"Successfully cancelled any pending autofunding with paymentid {paymentMethodId}.");

                foreach(DataRow row in ds.Tables[0].Rows)
                {
                    count = Convert.ToInt32(row["RecordCount"].ToString());
                }
                
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Debug, $"Unable to cancel autofunding.");
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return count;
        }

        public bool RemovePaymentMethod(string licenseKey, string locationCode, string paymentMethodId, string customerId)
        {
            //call the new Payment service and build a list of all available payment methods
            try
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "RemovePaymentMethod called for GuestAccountId: {0}, CustomerId: {1}, PaymentMethodId {2}, Location: {3}",
                       GuestAccountId, this.CompanyCode, paymentMethodId, locationCode);

                string commandString = string.Format("<REMOVEPAYMENTMETHOD guestaccountid='{0}' paymentmethodid='{1}' />", this.GuestAccountId, paymentMethodId);
                string response = PaymentMethod.SendMessageToPaymentService(this.CompanyCode, locationCode, licenseKey, "REMOVEPAYMENTMETHOD", commandString);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Removing paymentid: {paymentMethodId}");
                    //Need to cancel any pending autofunding activities as well as any configured auto funding with this payment id.
                    int recordCount = 0;
                    Log.Logger.Publish(Log.LogLevel.Debug, $"Cancelling pending autofunding activities and configuration with paymentid {paymentMethodId}");
                    recordCount = CancelAutoFundingByPaymentId(paymentMethodId, customerId);
                    if (recordCount > 0)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return false;
        }

        /// <summary>
        /// resets the login password for this account. The new password will be returned in clear text
        /// </summary>
        public static string ResetPassword(string companyCode, int guestAccountId)
        {
            string passwordClear = Security.GenerateNewPassword(8, false);
            string passwordLocked = Security.LockPassword(passwordClear, true);
            SaveNewPassword(companyCode, guestAccountId, passwordLocked, true);
            return passwordClear;
        }


        public static bool UpdatePassword(string companyCode, string userName, string oldPassword, string newPassword)
        {
            string oldLocked = Security.LockPassword(oldPassword, true);
            string newLocked = Security.LockPassword(newPassword, true);

            //first validate the existing password then save the new one
            GuestAccount ga = GuestAccount.GetById(companyCode, null, 0, false, false, false, userName, null);
            if (ga != null && ga.LoginAccount != null)
            {
                if (Security.CompareClearToHashed(oldPassword, ga.LoginAccount.Password, true))
                {
                    SaveNewPassword(companyCode, ga.GuestAccountId, newLocked, false);
                    return true;
                }
                else if (Security.CompareClearToHashed(oldPassword, ga.LoginAccount.Password, false))
                {
                    SaveNewPassword(companyCode, ga.GuestAccountId, newLocked, false);
                    return true;
                }
            }

            return false;
        }

        public static void InsertGuestAccountImage(int guestAccountId, byte[] image, string companyCode)
        {
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                try
                {

                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                    prm[0].Value = guestAccountId;

                    prm[1] = new SqlParameter("@Image", SqlDbType.VarBinary);
                    prm[1].Value = image;

                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountImage_Create", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(new Exception(string.Format("Insert failed for image for guest: {0} CustomerId: {1}", guestAccountId, companyCode), ex));
                }
            }
        }

        public static IEnumerable<GuestAccountLoginPasswordHistory> GetGuestAccountLoginPasswordHistory(string companyCode, string username, int passwordsBetweenReuse)
        {
            GuestAccount ga = GetById(companyCode, null, 0, false, false, false, username, null);
            return (ga != null)
                ? GetGuestAccountLoginPasswordHistory(companyCode, ga.GuestAccountId, passwordsBetweenReuse)
                : new List<GuestAccountLoginPasswordHistory>();
        }

        public static IEnumerable<GuestAccountLoginPasswordHistory> GetGuestAccountLoginPasswordHistory(string companyCode, int guestAccountId, int passwordsBetweenReuse)
        {
            DataSet ds = new DataSet();
            List<GuestAccountLoginPasswordHistory> loginPasswordHistory = new List<GuestAccountLoginPasswordHistory>();

            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                    prm[0].Value = guestAccountId;

                    prm[1] = new SqlParameter("@NumRows", SqlDbType.Int);
                    prm[1].Value = passwordsBetweenReuse;

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLoginPasswordHistory_GetHistory", prm);

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow lphRow in ds.Tables[0].Rows)
                        {
                            GuestAccountLoginPasswordHistory lph = new GuestAccountLoginPasswordHistory(lphRow);
                            loginPasswordHistory.Add(lph);
                        }
                    }
                    else
                    {
                        //no Login Password History found!
                        Logger.Publish(Log.LogLevel.Informational, "GA - There was no login password history found.");
                    }
                    return loginPasswordHistory;
                }
                catch (Exception ex)
                {
                    Logger.Publish(new Exception(string.Format("Get failed for password history for guest: {0} CustomerId: {1}", guestAccountId, companyCode), ex));
                    return loginPasswordHistory;
                }
            }
        }

        public static Stream GetGuestAccountImage(int guestAccountId, string companyCode)
        {
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                    prm[0].Value = guestAccountId;
                    object image = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountImage_Get", prm);

                    if (image == null)
                    {
                        return null;
                    }

                    Stream imageStream = new MemoryStream((byte[])image);
                    return imageStream;
                }
                catch (Exception ex)
                {
                    Logger.Publish(new Exception(string.Format("Get failed for image for guest: {0} CustomerId: {1}", guestAccountId, companyCode), ex));
                    return null;
                }
            }
        }

        private static void SaveNewPassword(string companyCode, int guestAccountId, string newPassword, bool forceChangePassword = true)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, "SaveNewPassword called for GuestAccountId: {0}, CustomerId: {1}",
                                   guestAccountId, companyCode);

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                prm[1] = new SqlParameter("@Password", SqlDbType.NVarChar, 256);
                prm[1].Value = newPassword;

                prm[2] = new SqlParameter("@ChangePasswordOnNextLogin", SqlDbType.Bit);
                prm[2].Value = (forceChangePassword) ? 1 : 0;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccount_ChangePassword", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetEmptyLocationTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(Guid));
            return dt;
        }


        public static void LoadUpFromDataSet(GuestAccount ga, DataSet ds, bool returnFace, bool loadGAFromFirstRow, string currentDevice = null, List<string> dayparts = null, string locationId = null, int previousOrdersCount = 5, DateTime? locationTime = null)
        {

            if (loadGAFromFirstRow)
            {
                DataRow gaRow = ds.Tables[0].Rows[0];
                ga.LoadFromDataRow(gaRow, returnFace);
            }

            if (ds.Tables.Count > 1)
            {
                ga.LoadAddressFromTable(ds.Tables[1]);
            }

            if (ds.Tables.Count > 2)
            {
                ga.LoadPhoneNumbersFromTable(ds.Tables[2]);
            }

            if (ds.Tables.Count > 3 && ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0)
            {
                ga.CurrentDevice = currentDevice;
                ga.CurrentMenuDayParts = dayparts;
                ga.PreviousOrdersDisplayCount = previousOrdersCount;
                ga.LoadPreviousOrdersFromTable(ds.Tables[3], locationId);
            }

            if (ds.Tables.Count > 4)
            {
                ga.LoadLocationFromTable(ds.Tables[4]); //Gets data from GuestAccountLocation
            }

            if (ds.Tables.Count > 5)
            {
                ga.LoadChargeableLocalAccountsFromTable(ds.Tables[5], locationTime);
            }
        }


        public static GuestAccount GetForImport(string companyCode, string email, string accountNumber, int? localTypeId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                if (!string.IsNullOrWhiteSpace(email))
                {
                    prm[0].Value = email;
                }

                prm[1] = new SqlParameter("@AccountNumber", SqlDbType.VarChar, 50);
                if (!string.IsNullOrWhiteSpace(accountNumber))
                {
                    prm[1].Value = accountNumber;
                }

                prm[2] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                if (localTypeId != null)
                {
                    prm[2].Value = localTypeId.Value;
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_GetForImport", prm);

                //load up the GA object from the result set!
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    GuestAccount ga = new GuestAccount(companyCode);
                    LoadUpFromDataSet(ga, ds, false, true, null);
                    return ga;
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

            return null;
        }

        public static GuestAccount GetForImport(string companyCode, DataRow AccountUpdateRow)
        {
            GuestAccount ga = new GuestAccount(companyCode);
            DataTable dt = new DataTable();
            dt.Columns.Add("GuestAccountId");
            dt.Columns.Add("AccountNumber ");
            dt.Columns.Add("GuestAccountLocalId");
            dt.Columns.Add("Company");
            dt.Columns.Add("FirstName");
            dt.Columns.Add("LastName");
            dt.Columns.Add("OriginatingLocationId");
            dt.Columns.Add("Email");
            dt.Columns.Add("Status");
            dt.Columns.Add("DateOfBirth");
            dt.Columns.Add("Gender");
            dt.Columns.Add("Notes");
            dt.Columns.Add("Source");
            dt.Columns.Add("InsertDate");
            dt.Columns.Add("UserName");
            dt.Columns.Add("Password"); 
            dt.Columns.Add("IsLockedOut");
            dt.Columns.Add("LastLoginDate");
            dt.Columns.Add("LastLockoutDate");
            dt.Columns.Add("FailedPasswordAttemptCount");
            dt.Columns.Add("PasswordQuestion");
            dt.Columns.Add("PasswordAnswer");
            dt.Columns.Add("FailedPasswordAnswerAttemptCount");
            dt.Columns.Add("ChangePasswordOnNextLogin");
            dt.Columns.Add("IsDemoMode");
            dt.Columns.Add("IsGuest");
            //dt.Rows.Add(AccountUpdateRow);
            dt.LoadDataRow(AccountUpdateRow.ItemArray, true);
            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            LoadUpFromDataSet(ga, ds, false, true, null);
            return ga;
        }

        public static DataSet GetAccountsForUpdate(DataTable accountUpdateDt, string companyCode)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                SqlCommand c = new SqlCommand("GuestAccount_GetForImport2", conn);
                c.Parameters.AddWithValue("@ImportAccounts", accountUpdateDt);
                c.Parameters[0].SqlDbType = SqlDbType.Structured;
                c.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = c;
                da.SelectCommand.CommandTimeout = 1200;
                Log.Logger.Publish(Log.LogLevel.Informational, $"{companyCode} - Begin querying records for GetAccountsForUpdate. rows: {accountUpdateDt.Rows.Count}");
                da.Fill(ds);
                Log.Logger.Publish(Log.LogLevel.Informational, $"{companyCode} - Completed querying records for GetAccountsForUpdate. found: {ds.Tables[0].Rows.Count}");
                return ds;
            }
        }

        public static Tuple<int, int, bool, string> CreateAccount(string email, string firstName, string lastName, string phone, int localTypeId, string companyCode, string accountNumber)
        {
            SqlConnection sqlConn = GuestAccountController.GetDBConnection(companyCode);
            int guestAccountLocalId = -1;
            int guestAccountId = -1;
            bool guestAccountLocalCreated = false;

            try
            {
                SqlParameter[] prm = new SqlParameter[11];
                prm[0] = new SqlParameter("@Email", SqlDbType.VarChar, 512);
                prm[0].Value = email;
                prm[1] = new SqlParameter("@FirstName", SqlDbType.VarChar, 64);
                prm[1].Value = firstName;
                prm[2] = new SqlParameter("@LastName", SqlDbType.VarChar, 64);
                prm[2].Value = lastName;
                prm[3] = new SqlParameter("@PhoneNumber", SqlDbType.VarChar, 12);
                prm[3].Value = phone;
                prm[4] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[4].Value = localTypeId;
                prm[5] = new SqlParameter("@AccountNumber", SqlDbType.VarChar, 50);
                prm[5].Value = accountNumber;
                prm[6] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[6].Value = Users.GetCurrentLoggedInUserId();
                prm[7] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[7].Direction = ParameterDirection.Output;
                prm[8] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[8].Direction = ParameterDirection.Output;
                prm[9] = new SqlParameter("@GuestAccountLocalCreated", SqlDbType.Bit);
                prm[9].Direction = ParameterDirection.Output;
                prm[10] = new SqlParameter("@ReturnAccountNumber", SqlDbType.VarChar, 50);
                prm[10].Direction = ParameterDirection.Output;
                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccount_GuestAccountLocal_Create", prm);
                guestAccountLocalId = (int)prm[7].Value;
                guestAccountId = (int)prm[8].Value;
                guestAccountLocalCreated = (bool)prm[9].Value;
                accountNumber = (string)prm[10].Value;
            }
            catch (SqlException ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return new Tuple<int, int, bool, string>(guestAccountId, guestAccountLocalId, guestAccountLocalCreated, accountNumber);
        }

        public static DataTable GetGuestAccountsByLocalTypeId(string companyIdentifier, int localTypeId, string searchText, bool showAnonymous)
        {
            searchText = searchText.Replace("%", "[%]");

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyIdentifier);
            DataTable data = null;
            try
            {
                SqlParameter[] prm;
                prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 130);
                prm[1].Value = searchText;
                prm[2] = new SqlParameter("@ShowAnonymous", SqlDbType.Bit);
                prm[2].Value = showAnonymous;

                data = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccount_SearchByLocalTypeId", prm).Tables[0];
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return data;
        }
        #endregion
    }
}
