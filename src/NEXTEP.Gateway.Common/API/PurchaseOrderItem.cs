using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.IO;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Provides support for querying, loading and reconciling the inventory that involve more than one table at one time.
    /// </summary>
    public class PurchaseOrderItem
    {
        public Guid PurchaseOrderId { get; set; }

        public Guid PurchaseOrderItemId { get; set; }

        public string CompanyId { get; set; }

        public Guid ChangedUserId { get; set; }

        public decimal Quantity {get; set;}

        public decimal Cost {get; set;}

        public Guid InventoryClassId { get; set; }

        public Guid LocationId { get; set; }

        /// <summary>
        /// Get all purchase order detail records for the passed in purchase order id
        /// </summary>
        /// <param name="companyId">Used to query the correct customer database</param>
        /// <param name="purchaseOrderId">Used to select purchase order details</param>
        /// <returns></returns>
        public DataSet GetAll()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = PurchaseOrderId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PurchaseOrderItem_GetAll", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// builds a table of purchase order items from a list of inventory items. This is called for each distinct vendor.
        /// </summary>
        public static DataTable GetPurchaseOrderItems(IEnumerable<DataRow> inventoryItems)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("InventoryClassId", typeof(Guid));
            dt.Columns.Add("Quantity", typeof(decimal));
            dt.Columns.Add("Cost", typeof(decimal));

            foreach (DataRow row in inventoryItems)
            {
                DataRow purchaseOrderItem = dt.NewRow();
                purchaseOrderItem["InventoryClassId"] = row["InventoryClassId"];
                purchaseOrderItem["Quantity"] = row["OrderQuantity"];
                purchaseOrderItem["Cost"] = row["Cost"];
                dt.Rows.Add(purchaseOrderItem);
            }

            return dt;
        }

        public void Add()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = PurchaseOrderId;
                prm[1] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[1].Value = InventoryClassId;
                prm[2] = new SqlParameter("@Quantity", SqlDbType.Decimal);
                prm[2].Precision = 18;
                prm[2].Scale = 4;
                prm[2].Value = Quantity;
                prm[3] = new SqlParameter("@Cost", SqlDbType.Decimal);
                prm[3].Precision = 18;
                prm[3].Scale = 4;
                prm[3].Value = Cost;
                prm[4] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[4].Value = System.DateTime.Now;
                prm[5] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[5].Value = ChangedUserId;
                prm[6] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[6].Direction = ParameterDirection.ReturnValue;

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrderItem_Add", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void Delete(Guid purchaseOrderItemId, Locations purchaseOrderLocation)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(purchaseOrderLocation.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@PurchaseOrderItemId", SqlDbType.UniqueIdentifier);
                prm[0].Value = purchaseOrderItemId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrderItem_Delete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Get the most recent quantity specified for the inventory class item, for the location.
        /// </summary>
        /// <returns></returns>
        public Double GetMostRecentQuantity()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            DataSet ds = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = LocationId;
                prm[1] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[1].Value = InventoryClassId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PurchaseOrderItem_GetMostRecentQuantity", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            double quantity = 1;
            if (ds.Tables[0].Rows.Count > 0)
            {
                Double.TryParse(ds.Tables[0].Rows[0][0].ToString(), out quantity);
            }

            return quantity;
        }

        public void Update()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@PurchaseOrderItemId", SqlDbType.UniqueIdentifier);
                prm[0].Value = PurchaseOrderItemId;
                prm[1] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[1].Value = InventoryClassId;
                prm[2] = new SqlParameter("@Quantity", SqlDbType.Decimal);
                prm[2].Precision = 18;
                prm[2].Scale = 4;
                prm[2].Value = Quantity;
                prm[3] = new SqlParameter("@Cost", SqlDbType.Decimal);
                prm[3].Precision = 18;
                prm[3].Scale = 4;
                prm[3].Value = Cost;
                prm[4] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[4].Value = System.DateTime.Now;
                prm[5] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[5].Value = ChangedUserId;
                prm[6] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[6].Direction = ParameterDirection.ReturnValue;

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrderItem_Update", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
