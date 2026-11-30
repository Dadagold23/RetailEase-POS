using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.IO;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Provides support for querying, loading and reconciling the inventory that involve more than one table at one time.
    /// </summary>
    public class PurchaseOrder
    {
        public Guid PurchaseOrderId { get; set; }

        public int PurchaseOrderNumber { get; set; }

        public Guid VendorId { get; set; }
        
        public Guid? VendorTermsId { get; set; }

        public DateTime DeliveryDate { get; set; }

        public string CompanyId { get; set; }

        public Guid ChangedUserId { get; set; }

        public PurchaseOrderStatus Status { get; set; }

        public bool LockedForEditing { get; set; }

        public PurchaseOrder()
        { }

        public PurchaseOrder(Guid purchaseOrderId, string companyId)
        { 
            //Populate the properties with the selected vendor.
            CompanyId = companyId;
            PurchaseOrderId = purchaseOrderId;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = purchaseOrderId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PurchaseOrder_Get", prm);
                PopulateProperties(ds.Tables[0].Rows[0]);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void PopulateProperties(DataRow row)
        {
            PurchaseOrderNumber = (int)row["PurchaseOrderNumber"];
            VendorId = (Guid)row["VendorId"];

            Guid vendorTermsId;
            if(Guid.TryParse(row["VendorTermsId"].ToString(), out vendorTermsId))
            {
                VendorTermsId = vendorTermsId;    
            }
            DeliveryDate = (DateTime)row["DeliveryDate"];
            int statusValue;
            int.TryParse(row["Status"].ToString(), out statusValue);
            Status = (PurchaseOrderStatus)statusValue;

            bool locked;
            Boolean.TryParse(row["LockedForEditing"].ToString(), out locked);
            LockedForEditing = locked;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vendorId"></param>
        /// <param name="vendorTermsId"></param>
        /// <param name="deliveryDate"></param>
        /// <param name="purchaseOrderItems"></param>
        /// <param name="purchaseOrderLocation"></param>
        /// <param name="userId"></param>
        /// <returns>Guid of the created purchase order</returns>
        private Guid CreatePurchaseOrder(Guid vendorId, Guid? vendorTermsId, DateTime deliveryDate, DataTable purchaseOrderItems, Locations purchaseOrderLocation, Guid userId)
        {
            Guid purchaseOrderId = new Guid();
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(purchaseOrderLocation.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[8];
                prm[0] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[0].Value = vendorId;
                prm[1] = new SqlParameter("@VendorTermId", SqlDbType.UniqueIdentifier);
                prm[1].Value = vendorTermsId;
                prm[2] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[2].Value = new Guid( purchaseOrderLocation.LocationId);
                prm[3] = new SqlParameter("@DeliveryDate", SqlDbType.DateTime);
                prm[3].Value = deliveryDate;
                prm[4] = new SqlParameter("@PurchaseOrderItems", SqlDbType.Structured);
                prm[4].Value = purchaseOrderItems;
                prm[4].TypeName = "PurchaseOrderItems";
                prm[5] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[5].Value = System.DateTime.Now;
                prm[6] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[6].Value = userId;
                prm[7] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[7].Direction = ParameterDirection.Output;

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrder_Create", prm);

                purchaseOrderId = (Guid)prm[7].Value;

            }
            finally 
            {
                sqlConn.Close();
            }

            return purchaseOrderId;
        }

        public void Delete(Guid purchaseOrderId, Locations purchaseOrderLocation)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(purchaseOrderLocation.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = purchaseOrderId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrder_Delete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Create purchase order and purchase order items. A new purchase order will be created for each distinct vendor that was picked.
        /// </summary>
        /// <param name="purchaseOrderLocation"></param>
        /// <param name="purchaseOrders"></param>
        /// <param name="userId"></param>
        /// <returns>List of created purchase orders.</returns>
        public List<Guid> Create(Locations purchaseOrderLocation, DataTable purchaseOrders, Guid userId)
        {

            List<Guid> createdPurchaseOrders = new List<Guid>();

            //Get all distinct vendors that were used on the Order inventory screen.
            var vendors = purchaseOrders.AsEnumerable()
                    .Select(row => new
                    {
                        VendorId = row.Field<Guid>("VendorId")
                    })
                    .Distinct();

            foreach (var vendor in vendors)
            { 
                //now get all the inventory class rows for each vendorId
                IEnumerable<DataRow> inventoryItems = from row in purchaseOrders.AsEnumerable()
                                        where row.Field<Guid>("VendorId") == vendor.VendorId
                                        select row;

                //Populate the terms on the purchase order from the default term for the vendor (if it exists).
                Vendor vend = new Vendor(vendor.VendorId.ToString(), purchaseOrderLocation.CompanyId);
                Guid? defaultVendorTermId = null;
                if (vend.DefaultVendorTermId.Length > 0)
                {
                    defaultVendorTermId = new Guid(vend.DefaultVendorTermId);
                }
                createdPurchaseOrders.Add(CreatePurchaseOrder(vendor.VendorId, defaultVendorTermId, vend.GetNextDeliveryDate(), PurchaseOrderItem.GetPurchaseOrderItems(inventoryItems), purchaseOrderLocation, userId));
            }

            return createdPurchaseOrders;
        }

        public void LockForEditing()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = PurchaseOrderId;
                prm[1] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[1].Value = System.DateTime.Now;
                prm[2] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[2].Value = ChangedUserId;
                
                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrder_LockForEditing", prm);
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
                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = PurchaseOrderId;
                prm[1] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[1].Value = VendorId;
                prm[2] = new SqlParameter("@VendorTermsId", SqlDbType.UniqueIdentifier);
                prm[2].Value = VendorTermsId;
                prm[3] = new SqlParameter("@DeliveryDate", SqlDbType.DateTime);
                prm[3].Value = DeliveryDate;
                prm[4] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[4].Value = System.DateTime.Now;
                prm[5] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[5].Value = ChangedUserId;
                prm[6] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[6].Direction = ParameterDirection.ReturnValue;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrder_Update", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public DataSet GetAll(Locations location, int? purchaseOrderNumber, DateTime? startDate, DateTime? endDate, PurchaseOrderStatus? status, Guid? vendorId, Guid? inventoryClassId, string purchaseOrderIds)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[8];
                prm[0] = new SqlParameter("@PurchaseOrderNumber", SqlDbType.Int);
                prm[0].Value = purchaseOrderNumber;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                if (endDate != null)
                {
                    prm[2].Value = endDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59); //append 23:59:59 so we get everything that has this end date.
                }
                else
                {
                    prm[2].Value = endDate;
                }

                prm[3] = new SqlParameter("@Status", SqlDbType.TinyInt);
                prm[3].Value = status;
                prm[4] = new SqlParameter("@VendorId", SqlDbType.UniqueIdentifier);
                prm[4].Value = vendorId;
                prm[5] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[5].Value = inventoryClassId;
                prm[6] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[6].Value = new Guid(location.LocationId);
                prm[7] = new SqlParameter("@PurchaseOrderIds", SqlDbType.VarChar, 8000);
                if (purchaseOrderIds != null && purchaseOrderIds.Length > 0)
                {
                    prm[7].Value = purchaseOrderIds;
                }
                else
                {
                    prm[7].Value = null;
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "PurchaseOrder_GetAll", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Check for differences between PO and Received inventory. Create exception records for each difference.
        /// </summary>
        /// <param name="receivedInventoryItems"></param>
        /// <returns> Return true if exceptions were found, false otherwise.</returns>
        private Boolean ProcessItemExceptions(DataTable receivedInventoryItems)
        {
            List<InventoryItemOrder> receiveInventoryExceptions = new List<InventoryItemOrder>();

            //First get all po items for the purchase order.
            PurchaseOrderItem poItems = new PurchaseOrderItem();
            poItems.CompanyId = CompanyId;
            poItems.PurchaseOrderId = PurchaseOrderId;
            DataSet purchaseOrderItems = poItems.GetAll();

            List<InventoryItemOrder> receivedItems = receivedInventoryItems.AsEnumerable().Select(row => new InventoryItemOrder
            {
                InventoryClassId = row.Field<Guid>("InventoryClassId"),
                Cost = row.Field<Decimal>("Cost"),
                Quantity = row.Field<Decimal>("ReceiveQuantity"),
                Name = row.Field<string>("Name")
            }).ToList();

            List<InventoryItemOrder> orderedItems = purchaseOrderItems.Tables[0].AsEnumerable().Select(row => new InventoryItemOrder
            {
                InventoryClassId = row.Field<Guid>("InventoryClassId"),
                Cost = row.Field<Decimal>("Cost"),
                Quantity = row.Field<Decimal>("Quantity"),
                Name = row.Field<string>("Name")
            }).ToList();


            //Get the differences for items from the po, and get additional items received that were not on the po. 
            List<InventoryItemOrder> receivedExceptOrdered = receivedItems.Except(orderedItems).ToList();
            List<InventoryItemOrder> orderedExceptReceived = orderedItems.Except(receivedItems).ToList();
            receiveInventoryExceptions = receivedExceptOrdered.Union(orderedExceptReceived).ToList();

            List<Guid> processedInventoryIdException = new List<Guid>();
            foreach (InventoryItemOrder exception in receiveInventoryExceptions)
            {
                if (!processedInventoryIdException.Contains(exception.InventoryClassId))
                {
                    processedInventoryIdException.Add(exception.InventoryClassId);
                    CreateExceptionRecords(exception, receivedItems, orderedItems);        
                }
            }

            return receiveInventoryExceptions.Count() > 0;
        }

        /// <summary>
        /// When receiving inventory linked to a purchase order, we need to do the following:
        /// 1. See if there are any differences between what was specified on the po and what was received. Need to create an exception for
        ///    these records.
        /// 2. Update the status of the purchase order to either exception or closed depending on if there were differences.
        /// </summary>
        /// <param name="purchaseOrderId">Unique identifier for the purchase order that was specified in receive inventory</param>
        /// <param name="receivedItems">Data table of inventory items specified in Receive inventory. Depends on columns: InventoryClassId, Cost, and ReceivedQuantity.</param>
        /// <param name="companyId"></param>
        public void ReceiveInventoryFromPurchaseOrder(Guid purchaseOrderId, DataTable receivedInventoryItems, string companyId, Guid userId)
        {
            this.CompanyId = companyId;
            this.PurchaseOrderId = purchaseOrderId;
            this.ChangedUserId = userId;

            bool exceptionsFound = ProcessItemExceptions(receivedInventoryItems);
            PurchaseOrderStatus status;
            if (exceptionsFound)
            {
                status = PurchaseOrderStatus.Exception;
            }
            else
            {
                status = PurchaseOrderStatus.Closed;
            }

            UpdatePurchaseOrderStatus(status);
        }

        private void UpdatePurchaseOrderStatus(PurchaseOrderStatus status)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = PurchaseOrderId;
                prm[1] = new SqlParameter("@Status", SqlDbType.TinyInt);
                prm[1].Value = status;
                prm[2] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[2].Value = System.DateTime.Now;
                prm[3] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[3].Value = ChangedUserId;
                prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[4].Direction = ParameterDirection.ReturnValue;

                //make empty parameters dbnull
                SqlHelper.NullifyEmptyParameters(prm);

                //execute stored procedure
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrder_UpdateStatus", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void CreateExceptionRecords(InventoryItemOrder exceptionRecord, List<InventoryItemOrder> receivedItems, List<InventoryItemOrder> orderedItems)
        {
            //Need to query both received and ordered items list, to see if the differences were price/quantity, or the inventory item is on one list but not the other.
            List<InventoryItemOrder> receivedRecords = (from row in receivedItems
                                                          where row.InventoryClassId == exceptionRecord.InventoryClassId
                                                          select row).ToList();

            List<InventoryItemOrder> orderedRecords = (from row in orderedItems
                                                          where row.InventoryClassId == exceptionRecord.InventoryClassId
                                                          select row).ToList();

            
            StringBuilder sb = new StringBuilder();
            //This inventory item was both received and on the po - quantity or cost must not match.
            if (receivedRecords.Count() > 0 && orderedRecords.Count() > 0)
            {
                
                sb.Append(orderedRecords.ElementAt(0).Name);
                sb.Append(" was entered on the purchase order with a cost of ");
                sb.Append(String.Format("{0:C}", orderedRecords.ElementAt(0).Cost));
                sb.Append(" and a quantity of ");
                sb.Append(orderedRecords.ElementAt(0).Quantity);
                sb.Append(", but was received with a cost of ");
                sb.Append(String.Format("{0:C}", receivedRecords.ElementAt(0).Cost));
                sb.Append(" and a quantity of ");
                sb.Append(receivedRecords.ElementAt(0).Quantity);
                sb.Append(".");
            }
            else if(receivedRecords.Count() == 0 && orderedRecords.Count() > 0)
            {
                //This was on the P.O., but was not received.
                sb.Append(orderedRecords.ElementAt(0).Name);
                sb.Append(" was entered on the purchase order with a cost of ");
                sb.Append(String.Format("{0:C}", orderedRecords.ElementAt(0).Cost));
                sb.Append(" and a quantity of ");
                sb.Append(orderedRecords.ElementAt(0).Quantity);
                sb.Append(", but it was not received.");
            }
            else if(receivedRecords.Count() > 0 && orderedRecords.Count() == 0)
            { 
                //This was received, but was not on the P.O.
                sb.Append(receivedRecords.ElementAt(0).Name);
                sb.Append(" was received with a cost of ");
                sb.Append(string.Format("{0:C}", receivedRecords.ElementAt(0).Cost));
                sb.Append(" and a quantity of ");
                sb.Append(receivedRecords.ElementAt(0).Quantity);
                sb.Append(", but it was not on the purchase order.");
            }
            CreateExceptionRecord(this.PurchaseOrderId, sb.ToString(), this.CompanyId, this.ChangedUserId);
        }

        private void CreateExceptionRecord(Guid purchaseOrderId, string exceptionMessage, string companyId, Guid userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);
            
            SqlParameter[] prm = new SqlParameter[5];

            prm[0] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
            prm[0].Value = purchaseOrderId;
            prm[1] = new SqlParameter("@ExceptionReason", SqlDbType.VarChar, 8000);
            prm[1].Value = exceptionMessage;
            prm[2] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
            prm[2].Value = System.DateTime.Now;
            prm[3] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
            prm[3].Value = userId;
            prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
            prm[4].Direction = ParameterDirection.ReturnValue;

            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(prm);

            //execute stored procedure
            SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "PurchaseOrderException_Add", prm);
        }
    }
}
