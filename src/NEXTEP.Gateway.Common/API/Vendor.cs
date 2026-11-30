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
using System.Collections;

namespace NEXTEP.Gateway.Common.API
{
    public class Vendor
    {
        #region  Properties

        public string CompanyId { get; set; }
        
        public string Name { get; set; }
        
        public string AddressLine1 { get; set; }

        public string AddressLine2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PostalCode { get; set; }

        public string Country { get; set; }

        public string Fax { get; set; }

        public string Phone { get; set; }

		public string Email { get; set; }

        public bool MondayDelivery { get; set; }

        public bool TuesdayDelivery { get; set; }

        public bool WednesdayDelivery { get; set; }

        public bool ThursdayDelivery { get; set; }

        public bool FridayDelivery { get; set; }

        public bool SaturdayDelivery { get; set; }

        public bool SundayDelivery { get; set; }

        public DateTime LastChangedDate { get; set; }

        public string LastChangedUser { get; set; }

        public string LocationMasterId { get; set; }

        public Guid? VendorId { get; set; }

        public string DefaultVendorTermId { get; set; }

        public string InventoryClassName { get; set; }

        public string InventoryClassProductId { get; set; }

        public Guid ItemClassId { get; set; }

        public Guid ParentItemClassId { get; set; }

        public DataTable SelectedInventoryClassIds { get; set; }

        #endregion

        //#region  Constructors
        public Vendor(string companyId)
        {
            CompanyId = companyId;
        }

        public Vendor(string vendorId, string companyId)
        { 
            //Populate the properties with the selected vendor.
            CompanyId = companyId;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(vendorId);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Vendor_Get", prm);
                PopulateProperties(ds.Tables[0].Rows[0]);
                this.VendorId = new Guid(vendorId);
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

        //#endregion

        #region  Methods
        /// <summary>
        /// returns all Vendors assigned to the passed in company.
        /// </summary>
        /// <param name="includeArchived"></param>
        /// <returns></returns>
        public static DataSet GetAllVendors(string locationMasterId, string companyId, string searchCriteria)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationMasterId);
                prm[1] = new SqlParameter("@SearchCriteria", SqlDbType.VarChar, 128);
                prm[1].Value = searchCriteria != string.Empty ? searchCriteria : null;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Vendor_GetAll", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetAllVendorInventoryClasses(string companyId, string locationMasterId, string vendorId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationMasterId);
                prm[1] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                if(vendorId.Length != 0)
                {
                    prm[1].Value = new Guid(vendorId);
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "VendorInventoryClass_GetAll", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public DataSet SearchVendorInventoryClass()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[0].Value = VendorId;
                prm[1] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(LocationMasterId);
                prm[2] = new SqlParameter("@InventoryClassName", SqlDbType.VarChar, 50);
                prm[2].Value = InventoryClassName;
                prm[3] = new SqlParameter("@InventoryClassProductId", SqlDbType.VarChar, 50);
                prm[3].Value = InventoryClassProductId;
                prm[4] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                if (ItemClassId != new Guid())
                {
                    prm[4].Value = ItemClassId;
                }
                else
                {
                    prm[4].Value = null;
                }

                prm[5] = new SqlParameter("@ParentItemClassId", SqlDbType.UniqueIdentifier);
                if (ParentItemClassId != new Guid())
                {
                    prm[5].Value = ParentItemClassId;
                }
                else
                {
                    prm[5].Value = null;
                }

                prm[6] = new SqlParameter("@SelectedInventoryClassIds", SqlDbType.Structured);
                prm[6].Value = SelectedInventoryClassIds;
                prm[6].TypeName = "IDListType";
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "VendorInventoryClass_Search", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public DataSet GetAllInventoryClassesAssociatedWithVendor()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[0].Value = VendorId;
                
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "VendorInventoryClass_GetAllForVendor", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Uses the previously populated delivery day values to get the next delivery date of the available delivery days.
        /// </summary>
        /// <returns></returns>
        public DateTime GetNextDeliveryDate()
        {
            return GetNextWeekday(DeliveryDays());
        }

        //Return the next available delivery day that's not equal to today's day.
        //Meaning, if they only deliver on Tuesdays, and today is Tuesday the 17th, return the 24th, not the 17th.
        private DateTime GetNextWeekday(ArrayList availableDeliveryDays)
        {
            DateTime result = DateTime.Now.AddDays(1);
            while (!availableDeliveryDays.Contains(result.DayOfWeek))
                result = result.AddDays(1);
            return result;
        }

        public ArrayList DeliveryDays()
        {
            ArrayList deliveryDays = new ArrayList();
            if (MondayDelivery)
            {
                deliveryDays.Add(DayOfWeek.Monday);
            }
            if (TuesdayDelivery)
            {
                deliveryDays.Add(DayOfWeek.Tuesday);
            }
            if (WednesdayDelivery)
            {
                deliveryDays.Add(DayOfWeek.Wednesday);
            }
            if (ThursdayDelivery)
            {
                deliveryDays.Add(DayOfWeek.Thursday);
            }
            if (FridayDelivery)
            {
                deliveryDays.Add(DayOfWeek.Friday);
            }
            if (SaturdayDelivery)
            {
                deliveryDays.Add(DayOfWeek.Saturday);
            }
            if (SundayDelivery)
            {
                deliveryDays.Add(SundayDelivery);
            }
            return deliveryDays;
        }

        public static DataSet GetVendorsForInventoryClass(string companyId, string locationMasterId, string inventoryClassId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationMasterId);
                prm[1] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(inventoryClassId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Vendor_GetAllForInventoryClass", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void PopulateProperties(DataRow dr)
        {
            Name = dr["Name"].ToString();
            AddressLine1 = dr["Address1"].ToString();
            AddressLine2 = dr["Address2"].ToString();
            City = dr["City"].ToString();
            State = dr["State"].ToString();
            PostalCode = dr["PostalCode"].ToString();
            Country = dr["Country"].ToString();
            Phone = dr["Phone"].ToString();
            Fax = dr["Fax"].ToString();
			Email = dr["Email"].ToString();
            MondayDelivery = (bool)dr["MondayDelivery"];
            TuesdayDelivery = (bool)dr["TuesdayDelivery"];
            WednesdayDelivery = (bool)dr["WednesdayDelivery"];
            ThursdayDelivery = (bool)dr["ThursdayDelivery"];
            FridayDelivery = (bool)dr["FridayDelivery"];
            SaturdayDelivery = (bool)dr["SaturdayDelivery"];
            SundayDelivery = (bool)dr["SundayDelivery"];
            if (dr["DefaultVendorTermId"] != null)
            {
                DefaultVendorTermId = dr["DefaultVendorTermId"].ToString();    
            }
            
        }

        private SqlParameter[] GetCommonVendorParameters(int parameterCollectionSize)
        {
            SqlParameter[] prm = new SqlParameter[parameterCollectionSize]; 

            prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
            prm[0].Value = Name;
            prm[1] = new SqlParameter("@Address1", SqlDbType.VarChar, 50);
            prm[1].Value = AddressLine1;
            prm[2] = new SqlParameter("@Address2", SqlDbType.VarChar, 50);
            prm[2].Value = AddressLine2;
            prm[3] = new SqlParameter("@City", SqlDbType.VarChar, 50);
            prm[3].Value = City;
            prm[4] = new SqlParameter("@State", SqlDbType.VarChar, 2);
            prm[4].Value = State;
            prm[5] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
            prm[5].Value = PostalCode;
            prm[6] = new SqlParameter("@Phone", SqlDbType.VarChar, 20);
            prm[6].Value = Phone;
            prm[7] = new SqlParameter("@Fax", SqlDbType.VarChar, 20);
            prm[7].Value = Fax;
			prm[8] = new SqlParameter("@Email", SqlDbType.VarChar, 300);
			prm[8].Value = Email;
            prm[9] = new SqlParameter("@Country", SqlDbType.VarChar, 2);
            prm[9].Value = Country;
            prm[10] = new SqlParameter("@MondayDelivery", SqlDbType.Bit);
            prm[10].Value = MondayDelivery;
            prm[11] = new SqlParameter("@TuesdayDelivery", SqlDbType.Bit);
            prm[11].Value = TuesdayDelivery;
            prm[12] = new SqlParameter("@WednesdayDelivery", SqlDbType.Bit);
            prm[12].Value = WednesdayDelivery;
            prm[13] = new SqlParameter("@ThursdayDelivery", SqlDbType.Bit);
            prm[13].Value = ThursdayDelivery;
            prm[14] = new SqlParameter("@FridayDelivery", SqlDbType.Bit);
            prm[14].Value = FridayDelivery;
            prm[15] = new SqlParameter("@SaturdayDelivery", SqlDbType.Bit);
            prm[15].Value = SaturdayDelivery;
            prm[16] = new SqlParameter("@SundayDelivery", SqlDbType.Bit);
            prm[16].Value = SundayDelivery;
            prm[17] = new SqlParameter("@DefaultVendorTermId", SqlDbType.UniqueIdentifier);
            if (DefaultVendorTermId.Length > 0)
            {
                prm[17].Value = new Guid(DefaultVendorTermId); 
            }
            prm[18] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
            prm[18].Value = LastChangedDate;
            prm[19] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
            prm[19].Value = new Guid(LastChangedUser);
           

            return prm;
        }

        public void Create()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = GetCommonVendorParameters(23);

                prm[20] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[20].Value = new Guid(LocationMasterId);
                prm[21] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[21].Direction = ParameterDirection.Output;
                prm[22] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[22].Direction = ParameterDirection.ReturnValue;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Vendor_Add", prm);

                VendorId = new Guid(prm[21].Value.ToString());

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void Update()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = GetCommonVendorParameters(22);
                
                prm[20] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[20].Value = VendorId;
                prm[21] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[21].Direction = ParameterDirection.ReturnValue;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Vendor_Update", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void Delete()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[0].Value = VendorId;

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Vendor_Delete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void SaveVendorInventoryClasses(List<string> inventoryClassIds)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[0].Value = VendorId;
                prm[1] = new SqlParameter("@InventoryClassIds", SqlDbType.Structured);
                prm[1].Value = GetInventoryClassTable(inventoryClassIds);
                prm[1].TypeName = "IDListType";
                prm[2] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[2].Value = LastChangedDate;
                prm[3] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[3].Value = new Guid(LastChangedUser);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "VendorInventoryClass_Save", prm);
            }
            finally 
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// builds a table of inventory class ids and pass to the stored procedure
        /// </summary>
        private DataTable GetInventoryClassTable(List<string> inventoryClassIds)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(Guid));

            foreach (string inventoryClassId in inventoryClassIds)
            {
                dt.Rows.Add(new object[] { new Guid(inventoryClassId) });
            }
            return dt;
        }

        #endregion
    }
}
