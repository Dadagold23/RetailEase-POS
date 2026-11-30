using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class InventoryClass
    {
        public enum SQLResults
        {
            Success = 0,
            SaveFail_DuplicateProductNumber = -100,
            DeleteFail_InventoryClassTiedToInventory = -101,
            Fail_Other = -1
        }

        public enum TableResults
        {
            Success = 0,
            AddFail_DuplicateProductNumber = -100,
            Fail_Other = -1
        }
        
        public enum UnReconciledReason
        {
            None = 0,
            RecordsExistAfterDate = -2,
            ReconcileGreaterThanReceives = -3
        }

        #region Fields

        private Guid _inventoryClassId = Guid.Empty;
        private string _productId;
        private string _name;
        private int _receiveUnitId;
        private int _subUnitId;
        private int _useUnitId;
        private decimal _subRatio;
        private decimal _useRatio;
        private decimal _shrinkageFactor;
        private bool _isActive;

        private Locations _location;
        
        private string _receiveUnitName;
        private string _useUnitName;
        private string _subUnitName;
        private InventoryLocation _inventoryLocation;

        public UnReconciledReason ReconcileFailReason { get; set; }
        #endregion

        #region Constructors

        /// <summary>
        /// Empty inventory class record. All the properties need to be set prior to save. 
        /// </summary>
        public InventoryClass(Locations location)
        {
            _location = location;
            _isActive = true;
        }

        /// <summary>
        /// Retrieves the record with the given inventory class id and initialize this instance with.
        /// </summary>
        public InventoryClass(Guid inventoryClassId, Locations location)
        {
            _location = location;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(Location.CompanyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                _inventoryClassId = inventoryClassId;
             
                ProductId = dr["ProductId"].ToString();
                Name = dr["Name"].ToString();
                ReceiveUnitId = int.Parse(dr["ReceiveUnit"].ToString());
                SubUnitId = (dr["SubUnit"] != DBNull.Value) ? (int)dr["SubUnit"] : 0;
                UseUnitId = (dr["UseUnit"] != DBNull.Value) ? (int)dr["UseUnit"] : 0;
                ClassSubRatio = (decimal)dr["SubRatio"];
                ClassUseRatio = (decimal)dr["UseRatio"];
                ShrinkageFactor = (decimal)dr["ShrinkageFactor"];

                HasReceives = Convert.ToBoolean(dr["Received"]);
                _receiveUnitName = (dr["ReceiveUnitName"] != DBNull.Value) ? dr["ReceiveUnitName"].ToString() : string.Empty;
                _subUnitName = (dr["SubUnitName"] != DBNull.Value) ? dr["SubUnitName"].ToString() : string.Empty;
                _useUnitName = (dr["UseUnitName"] != DBNull.Value) ? dr["UseUnitName"].ToString() : string.Empty;
             
                IsActive = Convert.ToBoolean(dr["IsActive"]);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        #endregion

        #region Properties

        public InventoryLocation InventoryLocation
        {
            get
            {
                if (_inventoryLocation == null)
                {
                    _inventoryLocation = InventoryLocation.GetInventoryDataForLocation(this.InventoryClassId, Location);
                }
                return _inventoryLocation;
            }
        }

     
        /// <summary>
        /// Gets the inventory class id (GUID).
        /// </summary>
        public Guid InventoryClassId
        {
            get { return _inventoryClassId; }
        }

        /// <summary>
        /// Gets or sets the product identifier.
        /// </summary>
        public string ProductId
        {
            get { return _productId; }
            set { _productId = value; }
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// Gets or sets the unit the inventory class is being purchased with.
        /// </summary>
        public int ReceiveUnitId
        {
            get { return _receiveUnitId; }
            set { if (value > 0) _receiveUnitId = value; }
        }

        /// <summary>
        /// (Optional) Gets or sets an intermediate unit of measure.
        /// </summary>
        public int SubUnitId
        {
            get { return _subUnitId; }
            set { if (value >= 0) _subUnitId = value; }
        }

        /// <summary>
        /// (Optional) Gets or sets the unit the inventory class is being sold/consumed with.
        /// </summary>
        public int UseUnitId
        {
            get { return _useUnitId; }
            set { if (value >= 0) _useUnitId = value; }
        }

        public decimal ClassSubRatio
        {
            get { return _subRatio; }
            set
            {
                if (value > 0)
                {
                    _subRatio = value;
                }
                else
                {
                    _subRatio = 1;
                }
            }
        }

        public decimal ClassUseRatio
        {
            get { return _useRatio; }
            set
            {
                if (value > 0)
                {
                    _useRatio = value;
                }
                else
                {
                    _useRatio = 1;
                }
            }
        }


        public decimal LocationSubRatio
        {
            get {
                InventoryLocation il = InventoryLocation;
                if (il != null && il.SubRatio != null)
                {
                    return il.SubRatio.Value;
                }
                return _subRatio; 
            }
            set
            {
                if (value > 0)
                {
                    _subRatio = value;
                }
                else
                {
                    _subRatio = 1;
                }
            }
        }

        public decimal LocationUseRatio
        {
            get
            {
                InventoryLocation il = InventoryLocation;
                if (il != null && il.UseRatio != null)
                {
                    return il.UseRatio.Value;
                }
                return _useRatio;
            }
            set
            {
                if (value > 0)
                {
                    _useRatio = value;
                }
                else
                {
                    _useRatio = 1;
                }
            }
        }

        /// <summary>
        /// Gets or sets the ratio between the amount of merchandise bought and the one actually sold.
        /// </summary>
        public decimal ShrinkageFactor
        {
            get { return _shrinkageFactor; }
            set { if (value >= 0) _shrinkageFactor = value; }
        }


        /// <summary>
        /// Gets or sets whether the inventory class is active.
        /// </summary>
        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        /// <summary>
        /// Gets the Location object this inventory class is bound with.
        /// </summary>
        public Locations Location
        {
            get { return _location; }
        }

        public string ReceiveUnitName
        {
            get { return _receiveUnitName; }
        }

        public string SubUnitName
        {
            get { return _subUnitName; }
        }

        public string UseUnitName
        {
            get { return _useUnitName; }
        }

        public bool HasReceives { get; set; }

        #endregion

        /// <summary>
        /// Either insert or update the record...
        /// </summary>
        public SQLResults Save(Guid locationMasterId)
        {
            try
            {
                SQLResults result = SQLResults.Success;
                if (_inventoryClassId == Guid.Empty)
                {
                    // Insert...
                    result = Create(Guid.NewGuid(), locationMasterId);
                }
                else
                {
                    // Udpate...
                    result = Update();
                }
                return result;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return SQLResults.Fail_Other;
            }
        }

        private SQLResults Create(Guid inventoryClassId, Guid locationMasterId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(Location.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[13];
                // Properties.
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassId;
                prm[1] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationMasterId;
                prm[2] = new SqlParameter("@ProductId", SqlDbType.VarChar, 50);
                prm[2].Value = ProductId;
                prm[3] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[3].Value = Name;
                prm[4] = new SqlParameter("@ReceiveUnit", SqlDbType.Int);
                prm[4].Value = ReceiveUnitId;
                prm[5] = new SqlParameter("@SubUnit", SqlDbType.Int);
                if (SubUnitId > 0) prm[5].Value = SubUnitId;
                prm[6] = new SqlParameter("@UseUnit", SqlDbType.Int);
                if (UseUnitId > 0) prm[6].Value = UseUnitId;
                prm[7] = new SqlParameter("@SubRatio", SqlDbType.Decimal);
                prm[7].Precision = 18;
                prm[7].Scale = 4;
                prm[7].Value = ClassSubRatio;
                prm[8] = new SqlParameter("@UseRatio", SqlDbType.Decimal);
                prm[8].Precision = 18;
                prm[8].Scale = 4;
                prm[8].Value = ClassUseRatio;
                prm[9] = new SqlParameter("@ShrinkageFactor", SqlDbType.Decimal);
                prm[9].Precision = 18;
                prm[9].Scale = 4;
                prm[9].Value = ShrinkageFactor;
                prm[10] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[10].Value = IsActive ? 1 : 0;
                // Return.
                prm[11] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[11].Direction = ParameterDirection.ReturnValue;
                prm[12] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[12].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClass_Create", prm);
                int ret = Convert.ToInt32(prm[11].Value);
                if (ret == 0)
                {
                    _inventoryClassId = inventoryClassId;
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateProductNumber;
                    }
                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private SQLResults Update()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(Location.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[12];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = InventoryClassId;
                prm[1] = new SqlParameter("@ProductId", SqlDbType.VarChar, 50);
                prm[1].Value = ProductId;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = Name;
                prm[3] = new SqlParameter("@ReceiveUnit", SqlDbType.Int);
                prm[3].Value = ReceiveUnitId;
                prm[4] = new SqlParameter("@SubUnit", SqlDbType.Int);
                if (SubUnitId > 0) prm[4].Value = SubUnitId;
                prm[5] = new SqlParameter("@UseUnit", SqlDbType.Int);
                if (UseUnitId > 0) prm[5].Value = UseUnitId;
                prm[6] = new SqlParameter("@SubRatio", SqlDbType.Decimal);
                prm[6].Precision = 18;
                prm[6].Scale = 4;
                prm[6].Value = ClassSubRatio;
                prm[7] = new SqlParameter("@UseRatio", SqlDbType.Decimal);
                prm[7].Precision = 18;
                prm[7].Scale = 4;
                prm[7].Value = ClassUseRatio;
                prm[8] = new SqlParameter("@ShrinkageFactor", SqlDbType.Decimal);
                prm[8].Precision = 18;
                prm[8].Scale = 4;
                prm[8].Value = ShrinkageFactor;
                prm[9] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[9].Value = IsActive ? 1 : 0;
                
                // Return.
                prm[10] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[10].Direction = ParameterDirection.ReturnValue;
                prm[11] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[11].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClass_Update", prm);
                int ret = Convert.ToInt32(prm[10].Value);
                if (ret == 0)
                {
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateProductNumber;
                    }
                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
        
        public static DataTable GetAllInventoryClasses(string companyId, string locationIdentifier, bool includeInActive, string searchString)
        {
            return GetAllInventoryClasses(companyId, locationIdentifier, includeInActive, searchString, 1000, null);
        }

        public static DataTable GetAllInventoryClasses(string companyId, string locationIdentifier, bool includeInActive, string searchString, int maxRows, DataTable allowedInventoryClasses)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                if (maxRows <= 0)
                {
                    maxRows = 1;
                }

                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@IncludeInActive", SqlDbType.Bit);
                prm[1].Value = includeInActive;
                prm[2] = new SqlParameter("@SearchString", SqlDbType.VarChar, 50);
                prm[2].Value = searchString;
                prm[3] = new SqlParameter("@MaxRows", SqlDbType.Int);
                prm[3].Value = maxRows;
                prm[4] = new SqlParameter("@AllowedInventoryClasses", SqlDbType.Structured);
                prm[4].TypeName = "IDListType";
                if (allowedInventoryClasses == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("ID", typeof(Guid));
                    //Can't pass a nullable idlisttype, so it has to be a new empty datatable. 
                    allowedInventoryClasses = dt;
                }
                prm[4].Value = allowedInventoryClasses;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetAll", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Provides [InventoryClassId, Name, ReceiveUnitName] formatted table in the dataset being returned. Meant to be used in MenuManagement.
        /// </summary>
        /// <param name="companyId">The company id as guid string.</param>
        /// <param name="locationIdentifier">The eight-charachters long, globally-unique code (identifier).</param>
        /// <returns>A DataSet instance containing one table with format [Name, InventoryClassId, ReceiveUnitName] to populate the drop down list in the Items page.</returns>
        public static DataSet GetActiveForLocation(string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetActiveForLocation", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static SQLResults Delete(Guid inventoryClassId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClass_Delete", prm);
                int ret = Convert.ToInt32(prm[1].Value);
                if (ret == 0)
                {
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -101)
                    {
                        return SQLResults.DeleteFail_InventoryClassTiedToInventory;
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
        /// Quick and dirty way to get the product id piece of info without making an instance of this class populated with data
        /// from the db (see second constructor).  Be aware that if the given id is not found, null will be returned.
        /// </summary>
        /// <param name="inventoryClassId">The inventory class id</param>
        /// <param name="companyId">The product id. Null if not found.</param>
        /// <returns></returns>
        public static string GetProductId(Guid inventoryClassId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassId;
                return SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetProductId", prm).ToString();
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// searching inventory. will return two datatables if includeItemPODIds is true
        /// </summary>
        public static DataSet SearchInventory(string companyId, string locationIdentifier, 
                                        Guid? itemClassId,
                                        string attributeName, string attributeValue,
                                        DateTime? averageUsageStart, DateTime? averageUsageEnd,
                                        bool includeItemPOSIds, bool includeInactive,
                                        Guid? inventoryClassId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[9];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                prm[1].Value = itemClassId;
                prm[2] = new SqlParameter("@AttributeName", SqlDbType.VarChar, 32);
                prm[2].Value = attributeName;
                prm[3] = new SqlParameter("@AttributeValue", SqlDbType.VarChar, 32);
                prm[3].Value = attributeValue;
                prm[4] = new SqlParameter("@AverageUsageStart", SqlDbType.DateTime);
                prm[4].Value = averageUsageStart;
                prm[5] = new SqlParameter("@AverageUsageEnd", SqlDbType.DateTime);
                prm[5].Value = averageUsageEnd;
                prm[6] = new SqlParameter("@IncludeItemPOSIds", SqlDbType.Bit);
                prm[6].Value = includeItemPOSIds;
                prm[7] = new SqlParameter("@IncludeInactive", SqlDbType.Bit);
                prm[7].Value = includeInactive;
                prm[8] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[8].Value = inventoryClassId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_Search", prm);

                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
