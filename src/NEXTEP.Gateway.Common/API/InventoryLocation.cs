using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class InventoryLocation
    {
 
        private decimal _orderThreshold;
        private Guid? _inventoryClassAreaId;
        private InventoryClass _inventoryClass;
        private Guid _inventoryClassId;
        private Guid _inventoryLocationId;
        private Locations _location;
        private decimal _quantity;
        private decimal _receivedUnitsQuantity;
        private decimal _reservedUnitsQuantity;
        private decimal? _subRatio;
        private decimal? _useRatio;

        /// <summary>
        /// will be true if the inventory location record has been received at least once
        /// </summary>
        public bool HasReceives { get; set; }

        /// <summary>
        /// Gets or sets the order thresold to trigger the order.
        /// </summary>
        public decimal OrderThreshold
        {
            get { return _orderThreshold; }
            set { if (value >= 0) _orderThreshold = value; }
        }


        public Guid? InventoryClassAreaId
        {
            get { return _inventoryClassAreaId; }
            set { _inventoryClassAreaId = value; }
        }


        public decimal? SubRatio
        {
            get { return _subRatio; }
            set
            {
                if (value != null)
                {
                    if (value.Value > 0)
                    {
                        _subRatio = value;
                    }
                    else
                    {
                        _subRatio = 1;
                    }
                }
                else
                {
                    _subRatio = value;
                }
            }
        }

        public decimal? UseRatio
        {
            get { return _useRatio; }
            set
            {
                if (value != null)
                {
                    if (value.Value > 0)
                    {
                        _useRatio = value;
                    }
                    else
                    {
                        _useRatio = 1;
                    }
                }
                else
                {
                    _useRatio = value;
                }
            }
        }

       
        public InventoryClass InventoryClass
        {
            get
            {
                if (_inventoryClass == null)
                {
                    _inventoryClass = new InventoryClass(_location);
                }

                return _inventoryClass;
            }
        }

        

        /// <summary>
        /// returns the quantity in the smallest unit
        /// note that this may be receiveunits, or subunits, or useunits. depending on what is setup
        /// </summary>
        public decimal Quantity
        {
            get { return _quantity; }
        }


        /// <summary>
        /// returns the qty in receive units (qty is saved in use units)
        /// </summary>
        public decimal ReceivedUnitsQuantity
        {
            get { return _receivedUnitsQuantity; }
        }
        public decimal ReservedUnitsQuantity
        {
            get { return _reservedUnitsQuantity; }
        }

        public Guid InventoryLocationId
        {
            get { return _inventoryLocationId; }
        }

        public static InventoryLocation GetInventoryDataForLocation(Guid inventoryClassId, Locations location)
        {
            InventoryLocation il = new InventoryLocation(location);


            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassId;
                prm[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[1].Value = location.LocationIdentifier;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryLocation_GetFromInventoryClass", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                il.PopulateFromDataRow(dr);
            }
            finally
            {
                sqlConn.Close();
            }

            return il;
        }

        public InventoryLocation(Locations location)
        {
            _location = location;
        }

        public InventoryLocation(Guid inventoryLocationId, Locations location)
        {
            _location = location;
            _inventoryLocationId = inventoryLocationId;
            //todo: pull from DB...
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_location.CompanyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@InventoryLocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryLocationId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryLocation_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                PopulateFromDataRow(dr);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public void PopulateFromDataRow(DataRow dr)
        {
            _inventoryLocationId = new Guid(dr["InventoryLocationId"].ToString());
            _inventoryClassId = new Guid(dr["InventoryClassId"].ToString());
               
            OrderThreshold = (decimal)dr["OrderThreshold"];
            if (dr["InventoryClassAreaId"].ToString().Length > 0)
            {
                InventoryClassAreaId = Guid.Parse(dr["InventoryClassAreaId"].ToString());
            }
            
            SubRatio = null;
            UseRatio = null;
            if (dr["SubRatio"] != DBNull.Value)
            {
                SubRatio = Convert.ToDecimal(dr["SubRatio"]);
            }
            if (dr["UseRatio"] != DBNull.Value)
            {
                UseRatio = Convert.ToDecimal(dr["UseRatio"]);
            }

            _quantity = (decimal)dr["Quantity"];
            _receivedUnitsQuantity = (decimal)dr["ReceiveUnitQuantity"];
            _reservedUnitsQuantity = 0;
            if (dr["ReservedInventory"] != null && dr["ReservedInventory"]!=DBNull.Value)
            {
                _reservedUnitsQuantity = (decimal)dr["ReservedInventory"];
            }

            HasReceives = Convert.ToBoolean(dr["Received"]);
        }

        private bool Create(Guid inventoryLocationId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_location.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[9];
                // Properties.
                prm[0] = new SqlParameter("@InventoryLocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryLocationId;
                prm[1] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[1].Value = _inventoryClassId;
                prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[2].Value = _location.LocationIdentifier;
                prm[3] = new SqlParameter("@OrderThreshold", SqlDbType.Decimal);
                prm[3].Precision = 18;
                prm[3].Scale = 4;
                prm[3].Value = _orderThreshold;
                prm[4] = new SqlParameter("@InventoryClassAreaId", SqlDbType.UniqueIdentifier);
                prm[4].Value = _inventoryClassAreaId;
                prm[5] = new SqlParameter("@SubRatio", SqlDbType.Decimal);
                prm[5].Precision = 18;
                prm[5].Scale = 4;
                prm[5].Value = SubRatio;
                prm[6] = new SqlParameter("@UseRatio", SqlDbType.Decimal);
                prm[6].Precision = 18;
                prm[6].Scale = 4;
                prm[6].Value = UseRatio;

                // Return.
                prm[7] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[7].Direction = ParameterDirection.ReturnValue;
                prm[8] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[8].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryLocation_Create", prm);
                int ret = Convert.ToInt32(prm[7].Value);
                return (ret > 0);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public bool Update()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_location.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[7];
                // Properties.
                prm[0] = new SqlParameter("@InventoryLocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _inventoryLocationId;
                prm[1] = new SqlParameter("@OrderThreshold", SqlDbType.Decimal);
                prm[1].Precision = 18;
                prm[1].Scale = 4;
                prm[1].Value = OrderThreshold;
                prm[2] = new SqlParameter("@InventoryClassAreaId", SqlDbType.UniqueIdentifier);
                prm[2].Value = InventoryClassAreaId;
                prm[3] = new SqlParameter("@SubRatio", SqlDbType.Decimal);
                prm[3].Precision = 18;
                prm[3].Scale = 4;
                prm[3].Value = SubRatio;
                prm[4] = new SqlParameter("@UseRatio", SqlDbType.Decimal);
                prm[4].Precision = 18;
                prm[4].Scale = 4;
                prm[4].Value = UseRatio;
                prm[5] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[5].Direction = ParameterDirection.ReturnValue;
                prm[6] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[6].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryLocation_Update", prm);
                int ret = Convert.ToInt32(prm[5].Value);
                return (ret > 0);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        
        /// <summary>
        /// returns all locations tied to inventory for the given user and company
        /// </summary>
        public static DataTable GetAllLocationsForUser(API.Users user, API.Company company)
        {
            DataTable userLocations = UserLocations.GetLocationsForUserAndCompany(user, company).Tables[0];
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(company.CompanyId);
            
            try
            {
                userLocations.Columns.Add("LocationMaster", typeof(string));
                userLocations.Columns.Add("LocationMasterId", typeof(string));

                //now get all locations that have a iventorm master
                SqlParameter[] prm = new SqlParameter[0];
                DataSet inventoryLocations = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMaster_GetAllLocations", prm);

                Dictionary<string, LocationMaster> locationsWithInventory = new Dictionary<string, LocationMaster>();

                //filter out the userLocations to only show ones that have an inventory master
                foreach (DataRow dr in inventoryLocations.Tables[0].Rows)
                {
                    LocationMaster im = new LocationMaster();
                    im.LocationMasterId = new Guid(dr["LocationMasterId"].ToString());
                    im.Name = dr["Name"].ToString();

                    locationsWithInventory.Add(dr["LocationNumber"].ToString(), im);
                }

                string locationNumber;
                DataRow locRow;
                for (int i = userLocations.Rows.Count-1; i > -1; i--)
                {
                    locRow = userLocations.Rows[i];
                    locationNumber = locRow["LocationIdentifier"].ToString();
                    if (locationsWithInventory.ContainsKey(locationNumber))
                    {
                        //ivnentory master found, set it.
                        locRow["LocationMaster"] = locationsWithInventory[locationNumber].Name;
                        locRow["LocationMasterId"] = locationsWithInventory[locationNumber].LocationMasterId;
                    }
                    else
                    {
                        userLocations.Rows.RemoveAt(i);//else remove the row
                    }
                }

                return userLocations;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// returns a datatable of transaction history for the given inventory location record
        /// </summary>
        public static DataTable SeachTransHistory(Locations location, Guid? itemClassId, Guid? inventoryClassId, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
                prm[0].Value = startDate;

                prm[1] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
                prm[1].Value = endDate;

                prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[2].Value = location.LocationIdentifier;

                prm[3] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                if (itemClassId != null)
                {
                    prm[3].Value = itemClassId.Value;
                }

                prm[4] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                if (inventoryClassId != null)
                {
                    prm[4].Value = inventoryClassId.Value;
                }
              
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryLocation_SearchHistory", prm);
                return ds.Tables[0];                
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
