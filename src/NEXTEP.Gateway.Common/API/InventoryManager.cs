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
    public class InventoryManager
    {
        public InventoryManager()
        {
        }

        public static decimal ReconcileDifferencePercentThreshold
        {
            get
            {
                return Properties.Settings.Default.Inventory_ReconcileDifferencePercentThreshold;
            }
        }


        /// <summary>
        /// Adds a row to the receive inventory data table by copying the row at that given index from the inventory class data table, using the given quantity instead.
        /// </summary>
        /// <param name="receiveInventory">The receive inventory data table.</param>
        /// <param name="inventoryClass">The inventory class object to use.</param>
        /// <param name="receiveQuantity">The received quantity.</param>
        /// <returns>True if the selected row was added to the receive inventory table. False when a duplicate ProductId was found.</returns>
        public static bool AddReceiveInventory(DataTable receiveInventory, InventoryClass inventoryClass, decimal receiveQuantity, decimal costperItem, string purchaseOrderItemId)
        {
            if (receiveQuantity <= 0)
            {
                return false;
            }

            foreach (DataRow dr in receiveInventory.Rows)
            {
                if (dr["ProductId"].ToString() == inventoryClass.ProductId)
                {

					//product id already exists, add the qty to it.
					decimal qty = Convert.ToDecimal(dr["ReceiveQuantity"]);
					qty += receiveQuantity;

					dr["ReceiveQuantity"] = qty;
					dr["Cost"] = costperItem;
					dr["CostForClassId"] = qty * costperItem;


					if (dr["PurchaseOrderItemId"] != null && !string.IsNullOrEmpty(dr["PurchaseOrderItemId"].ToString()))
					{
						// this item IS linked to the purchase order

						decimal poq = 0;
						if (dr["PurchaseOrderQuantity"] != null)
						{
							decimal.TryParse(dr["PurchaseOrderQuantity"].ToString(), out poq);
						}

						decimal poc = 0;
						if (dr["PurchaseOrderCost"] != null)
						{
							decimal.TryParse(dr["PurchaseOrderCost"].ToString(), out poc);
						}

						dr["QuantityDifference"] =  qty - poq;
						dr["CostDifference"] = costperItem - poc;
						dr["IsChanged"] = true;
					}
					else
					{
						dr["PurchaseOrderQuantity"] = 0;
						dr["PurchaseOrderCost"] = 0;
						dr["QuantityDifference"] = 0 + receiveQuantity;
						dr["CostDifference"] = 0 + costperItem;
						dr["IsChanged"] = true;
					}
					
                    return true;
                }
            }

            //row not found, add new row
            DataRow newRow = receiveInventory.NewRow();
            newRow["InventoryClassId"] = inventoryClass.InventoryClassId;// copyRow["InventoryClassId"];
            newRow["InventoryLocationId"] = inventoryClass.InventoryLocation.InventoryLocationId;
            newRow["Name"] = inventoryClass.Name; // copyRow["Name"];
            newRow["ProductId"] = inventoryClass.ProductId;// copyRow["ProductId"];
            newRow["ReceiveQuantity"] = receiveQuantity;
			newRow["Cost"] = costperItem;
            newRow["SubRatio"] = inventoryClass.LocationSubRatio;
            newRow["UseRatio"] = inventoryClass.LocationUseRatio;

            newRow["UseUnit"] = inventoryClass.UseUnitId;
            newRow["SubUnit"] = inventoryClass.SubUnitId;
            newRow["PurchaseOrderItemId"] = purchaseOrderItemId;
            newRow["InventoryReceivedTransactionId"] = null;

            // IsChanged is used when the receive inventory is linked to purchase order. 
			// IsChanged = true when they are adding a new item and the inventory item is linked to a purchase order
            // (meaning, they are adding an inventory item that is not on the original purchase order).

            if (purchaseOrderItemId == null)
            {
				// new item that is NOT on purchase order
                newRow["PurchaseOrderQuantity"] = 0;
                newRow["PurchaseOrderCost"] = 0;
                newRow["QuantityDifference"] = receiveQuantity;
				newRow["CostDifference"] = costperItem;
                newRow["IsChanged"] = true;
            }
            else
            {
				// new item that IS ON purchase order 
                newRow["PurchaseOrderQuantity"] = receiveQuantity;
				newRow["PurchaseOrderCost"] = costperItem;
				newRow["QuantityDifference"] = 0;
				newRow["CostDifference"] = 0;
                newRow["IsChanged"] = false;
            }

            newRow["Units"] = inventoryClass.ReceiveUnitName;
			newRow["CostForClassId"] = receiveQuantity * costperItem;
            
            receiveInventory.Rows.Add(newRow);
            return true;
        }

        /// <summary>
        /// Adds a row to the order inventory data table by copying the row at that given index from the inventory class data table, using the given quantity instead.
        /// </summary>
        /// <param name="receiveInventory">The order inventory data table.</param>
        /// <param name="inventoryClass">The inventory class object to use.</param>
        /// <param name="receiveQuantity">The order quantity.</param>
        /// <returns>True if the selected row was added to the receive inventory table. False when a duplicate ProductId was found.</returns>
        public static bool AddOrderInventory(DataTable orderInventory, InventoryClass inventoryClass, Vendor vendor, decimal orderQuantity, decimal orderCost)
        {
            if (orderQuantity <= 0)
            {
                return false;
            }

            foreach (DataRow dr in orderInventory.Rows)
            {
                if (dr["ProductId"].ToString() == inventoryClass.ProductId)
                {
                    //product id already exists, add the qty to it.
                    decimal qty = Convert.ToDecimal(dr["OrderQuantity"]);
                    qty += orderQuantity;
                    dr["OrderQuantity"] = qty;
                    dr["Cost"] = orderCost;
                    dr["CostForClassId"] = qty * orderCost;
                    return true;
                }
            }

            DataRow newRow = orderInventory.NewRow();
            newRow["InventoryClassId"] = inventoryClass.InventoryClassId;// copyRow["InventoryClassId"];
            newRow["InventoryClassName"] = inventoryClass.Name; // copyRow["Name"];
            newRow["VendorId"] = vendor.VendorId;
            newRow["VendorName"] = vendor.Name;
            newRow["ProductId"] = inventoryClass.ProductId;// copyRow["ProductId"];
            newRow["OrderQuantity"] = orderQuantity;
            newRow["Cost"] = orderCost;
            newRow["Units"] = inventoryClass.ReceiveUnitName;
            newRow["CostForClassId"] = orderQuantity * orderCost;
            
            orderInventory.Rows.Add(newRow);
            return true;
        }

        private static bool IsRecordChanged(DataRow inventoryRecord)
        {
            bool isChanged = false;
            if (inventoryRecord.Table.Columns.Contains("IsChanged"))
            {
                if (inventoryRecord["IsChanged"].ToString() == "1")
                {
                    isChanged = true;
                }
            }
            return isChanged;
        }

        private static bool IsUpdateRecord(DataRow inventoryRecord)
        {
            bool isUpdate = false;
            if (inventoryRecord.Table.Columns.Contains("InventoryCostId"))
            {
                isUpdate = inventoryRecord["InventoryCostId"].ToString().Length > 0;
            }
            return isUpdate;
        }

        /// <summary>
        /// receives the inventory into the system and updates quantities and inventory costs as needed 
        /// On an update, will return a list of records that could not be saved
        /// </summary>
        public static List<InventoryClass> ReceiveInventory(Locations receiveLocation, DataTable receiveInventory, Guid userId, DateTime? receivedDateTime, String invoiceNumber,
                                                        Decimal? salesTax, string receivedInventoryId, Guid? purchaseOrderId)
        {
            List<InventoryClass> unsavedInventory = new List<InventoryClass>();

            Logger.Publish(Log.LogLevel.Informational, "InventoryManager - receiving inventory for location: " 
                                    + receiveLocation.CompanyIdentifier + "-" + receiveLocation.LocationIdentifier
                                    + ", Invoice#: " + (invoiceNumber ?? "NULL")
                                    + ", items to receive: " + receiveInventory.Rows.Count.ToString());

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(receiveLocation.CompanyId);
            try
            {
                int count = 0;
                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlWriter.Create(sb, settings);
                writer.WriteStartElement("INVENTORYUPDATE");
                writer.WriteAttributeString("locationid", receiveLocation.LocationIdentifier);

                bool saveInventoryReceivedValues = false;
                bool updateInventoryReceivedRecord = (receivedInventoryId.Length > 0);

                if (receivedInventoryId.Length == 0)
                {
                    receivedInventoryId = Guid.NewGuid().ToString();
                }

                if (receiveInventory.Rows.Count > 0)
                {
                    //Only save the parent values if they entered at least one row.
                    saveInventoryReceivedValues = SaveInventoryDetails(sqlConn, receivedInventoryId, receivedDateTime, invoiceNumber, salesTax, updateInventoryReceivedRecord, purchaseOrderId);
                }

                Logger.Publish(Log.LogLevel.Informational, "InventoryManager - receiving inventory receive inventory id: "
                                  + receivedInventoryId
                                  + ", is update:: " + updateInventoryReceivedRecord.ToString());
                
                foreach (DataRow dr in receiveInventory.Rows)
                {
                    bool updateRecord = IsUpdateRecord(dr);
                    
                    if (ProcessRecord(updateRecord, IsRecordChanged(dr)))
                    {
                        //must receive > 0 unless this is an update. then a recieve can be set down to 0
                        if ((decimal)dr["ReceiveQuantity"] > 0 || ((decimal)dr["ReceiveQuantity"] == 0 &&  updateRecord)) 
                        {
                           
                            
                            SqlParameter[] prmAddInv;
                            if (updateRecord)
                            {
                                prmAddInv = new SqlParameter[9];
                            }
                            else
                            {
                                prmAddInv = new SqlParameter[7];
                            }
                            //call the sp to receive the inventory. this will insert or update as needed and do any required costing of the inventory

                            prmAddInv[0] = new SqlParameter("@InventoryLocationId", SqlDbType.UniqueIdentifier);
                            prmAddInv[0].Value = new Guid(dr["InventoryLocationId"].ToString());
                            prmAddInv[1] = new SqlParameter("@Quantity", SqlDbType.Decimal);
                            prmAddInv[1].Precision = 18;
                            prmAddInv[1].Scale = 4;
                            decimal qty = GetReceiveQuantityOnUseUnits(dr, true);
                            prmAddInv[1].Value = qty;

                            //This is the total. Note we are using the quantity entered on the screen because we don't want to multiply
                            //the cost by use unit, rather by the unit entered on the screen to give us the total cost.
                            //The stored procedure will then determine the use cost, from the quantity passed in above - the quantity of use units,
                            //NOT units entered on the grid.
                            prmAddInv[2] = new SqlParameter("@Cost", SqlDbType.Decimal);
                            prmAddInv[2].Precision = 18;
                            prmAddInv[2].Scale = 4;
                            prmAddInv[2].Value = (decimal)dr["Cost"] * (decimal)dr["ReceiveQuantity"];

                            prmAddInv[3] = new SqlParameter("@PerUnitCost", SqlDbType.Decimal);
                            prmAddInv[3].Precision = 18;
                            prmAddInv[3].Scale = 4;
                            prmAddInv[3].Value = (decimal)dr["Cost"];

                            prmAddInv[4] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                            prmAddInv[4].Value = userId;
                            prmAddInv[5] = new SqlParameter("@InventoryReceivedId", SqlDbType.UniqueIdentifier);
                            //If the inventory parent values failed to save, still save the inventory rows, just don't link it to a
                            //inventoryreceived record.
                            if (saveInventoryReceivedValues)
                            {
                                prmAddInv[5].Value = new Guid(receivedInventoryId);
                            }

                            //If this row doesn't have an inventory cost record associated with it, it is a new record.
                            if (!updateRecord)
                            {
                                if (!updateInventoryReceivedRecord)
                                {
                                    prmAddInv[6] = new SqlParameter("@PurchaseOrderItemId", SqlDbType.UniqueIdentifier);
                                    if (dr["PurchaseOrderItemId"] != null && dr["PurchaseOrderItemId"] != DBNull.Value && dr["PurchaseOrderItemId"].ToString().Length > 0)
                                    {
                                        prmAddInv[6].Value = new Guid(dr["PurchaseOrderItemId"].ToString());
                                    }

                                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClass_Receive", prmAddInv);
                                    count++;
                                    writer.WriteStartElement("INVENTORYCLASS");
                                    writer.WriteAttributeString("id", dr["InventoryClassId"].ToString());
                                    writer.WriteAttributeString("action", "1");
                                    writer.WriteAttributeString("quantity", qty.ToString());
                                    writer.WriteAttributeString("receivequantity", ((decimal)dr["ReceiveQuantity"]).ToString());
                                    writer.WriteAttributeString("subratio", ((decimal)dr["SubRatio"]).ToString());
                                    writer.WriteAttributeString("useratio", ((decimal)dr["UseRatio"]).ToString());
                                    writer.WriteEndElement();
                                }
                                else
                                {
                                    Logger.Publish(Log.LogLevel.Informational, "InventoryManager - unable to add inventory for existing receive: "
                                                    + receivedInventoryId + ", inventoryclass: " + dr["InventoryClassId"].ToString());
                                }
                            }
                            else
                            {
                                prmAddInv[6] = new SqlParameter("@InventoryCostId", SqlDbType.UniqueIdentifier);
                                prmAddInv[6].Value = dr["InventoryCostId"];

                                prmAddInv[7] = new SqlParameter("@PurchaseOrderItemId", SqlDbType.UniqueIdentifier);
                                prmAddInv[7].Value = dr["PurchaseOrderItemId"];

                                prmAddInv[8] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                                prmAddInv[8].Direction = ParameterDirection.ReturnValue;


                                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClass_ReceiveUpdate", prmAddInv);
                                int ret = Convert.ToInt32(prmAddInv[8].Value);

                                
                                if (ret == 0)
                                {
                                    count++;
                                    writer.WriteStartElement("INVENTORYCLASS");
                                    writer.WriteAttributeString("id", dr["InventoryClassId"].ToString());
                                    writer.WriteAttributeString("action", "7");
                                    writer.WriteAttributeString("quantity", qty.ToString());
                                    writer.WriteAttributeString("receivequantity", ((decimal)dr["ReceiveQuantity"]).ToString());
                                    writer.WriteAttributeString("originalreceivequantity", ((decimal)dr["OriginalReceiveQuantity"]).ToString());
                                    writer.WriteAttributeString("subratio", ((decimal)dr["SubRatio"]).ToString());
                                    writer.WriteAttributeString("useratio", ((decimal)dr["UseRatio"]).ToString());
                                    writer.WriteEndElement();
                                }
                                else //if (ret == -2)
                                {
                                    //can't change this receive because the inventory has been used already! 
                                    InventoryClass ic = new InventoryClass(new Guid(dr["InventoryClassId"].ToString()), receiveLocation);
                                    unsavedInventory.Add(ic);
                                }
                            }
                        }
                        else
                        {
                            Logger.Publish(Log.LogLevel.Informational, "Skipping receive because this item has ReceiveQuantity of 0: " + dr["InventoryClassId"].ToString());
                        }
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, "Skipping receive because this item has not changed: " + dr["InventoryClassId"].ToString());
                    }
                }

                writer.WriteEndElement();
                writer.Close();

                Logger.Publish(Log.LogLevel.Informational, "InventoryManager - receiving inventory for location: "
                                    + receiveLocation.CompanyIdentifier + "-" + receiveLocation.LocationIdentifier
                                    + " is complete. items received: " + count.ToString());

                if (count > 0)
                {
                    //send the command down to the kiosk
                    Utilities.LicensingUtility.SendCommand(receiveLocation, "INVENTORYUPDATE", sb.ToString());
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return unsavedInventory;
        }

        /// <summary>
        /// This function will determine if we need to process this record.
        /// If the record was from updating previously received inventory, then check if it was changed.
        /// If the record was from receiving inventory, then we always process it.
        /// </summary>
        /// <param name="inventoryEntry"></param>
        /// <returns></returns>
        private static bool ProcessRecord(bool updateInventoryRecord, bool isChanged)
        {
            if (!updateInventoryRecord)
            {
                return true;
            }
            else
            {
                return isChanged;
            }
        }

        private static Boolean SaveInventoryDetails(SqlConnection sqlConn, string receivedInventoryId, DateTime? receivedDateTime, String invoiceNumber,
                                Decimal? salesTax, bool UpdateRecord, Guid? purchaseOrderId)
        {
            try
            {
                if (UpdateRecord)
                {
                    //call the sp to receive the inventory parent values. this will update 
                    SqlParameter[] prmAddInv = new SqlParameter[4];
                    prmAddInv[0] = new SqlParameter("@InventoryReceivedId", SqlDbType.UniqueIdentifier);
                    prmAddInv[0].Value = new Guid(receivedInventoryId);
                    prmAddInv[1] = new SqlParameter("@DateReceived", SqlDbType.DateTime);
                    prmAddInv[1].Value = receivedDateTime;
                    prmAddInv[2] = new SqlParameter("@InvoiceNumber", SqlDbType.VarChar);
                    prmAddInv[2].Value = invoiceNumber;
                    prmAddInv[3] = new SqlParameter("@SalesTax", SqlDbType.Money);
                    prmAddInv[3].Value = salesTax;
                    return SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryReceived_Update", prmAddInv) == -1; 
                }
                else
                {
                    //call the sp to receive the inventory parent values. this will insert
                    SqlParameter[] prmAddInv = new SqlParameter[5];
                    prmAddInv[0] = new SqlParameter("@InventoryReceivedId", SqlDbType.UniqueIdentifier);
                    prmAddInv[0].Value = new Guid(receivedInventoryId);
                    prmAddInv[1] = new SqlParameter("@DateReceived", SqlDbType.DateTime);
                    prmAddInv[1].Value = receivedDateTime;
                    prmAddInv[2] = new SqlParameter("@InvoiceNumber", SqlDbType.VarChar);
                    prmAddInv[2].Value = invoiceNumber;
                    prmAddInv[3] = new SqlParameter("@SalesTax", SqlDbType.Money);
                    prmAddInv[3].Value = salesTax;
                    prmAddInv[4] = new SqlParameter("@PurchaseOrderId", SqlDbType.UniqueIdentifier);
                    prmAddInv[4].Value = purchaseOrderId;
                    return SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryReceived_Add", prmAddInv) == -1; 
                }
                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }

        }

        private static decimal GetReceiveQuantityOnUseUnits(DataRow itemRow, Boolean multiply)
        {
            // Drive the logic with the class definition.
            // This logic is duplicated in Reporting_InventoryCostByInvoice proc so the report balances to mynextep invoice lookup (the proc always divides the ratio)
            decimal ratio = 1.0m;
            if (!(itemRow["UseUnit"] is DBNull))//6
            {
                ratio *= (decimal)itemRow["UseRatio"];//8
                if (!(itemRow["SubUnit"] is DBNull))//5
                {
                    ratio *= (decimal)itemRow["SubRatio"]; //7
                }
            }
            if (multiply)
            {
                return (decimal)itemRow["ReceiveQuantity"] * ratio; //5    
            }
            else
            {
                return (decimal)itemRow["ReceiveQuantity"] / ratio; //5
            }
        }

        /// <summary>
        /// Returns a empty DataTable instance for the receive inventory being used as data source.
        /// </summary>
        public static DataTable InitializeReceiveInventory()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("InventoryClassId", typeof(Guid));
            dt.Columns.Add("InventoryLocationId", typeof(Guid));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("ProductId", typeof(string));
            dt.Columns.Add("ReceiveQuantity", typeof(decimal));
            dt.Columns.Add("Cost", typeof(decimal));
            dt.Columns.Add("Units", typeof(string));
            dt.Columns.Add("CostForClassId", typeof(decimal));
            dt.Columns.Add("InventoryCostId", typeof(UniqueId));
            dt.Columns.Add("IsChanged", typeof(bool));
            dt.Columns.Add("PurchaseOrderCost", typeof(decimal));
            dt.Columns.Add("PurchaseOrderQuantity", typeof(decimal));
            dt.Columns.Add("CostDifference", typeof(decimal));
            dt.Columns.Add("QuantityDifference", typeof(decimal));
            dt.Columns.Add("SubRatio", typeof(decimal));
            dt.Columns.Add("UseRatio", typeof(decimal));

            dt.Columns.Add("SubUnit", typeof(int));
            dt.Columns.Add("UseUnit", typeof(int));
            dt.Columns.Add("PurchaseOrderItemId", typeof(string));
            dt.Columns.Add("InventoryReceivedTransactionId", typeof(string));
            
            return dt;
        }

        /// <summary>
        /// Returns a empty DataTable instance for the receive inventory being used as data source.
        /// </summary>
        public static DataTable InitializeOrderInventory()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PurchaseOrderItemId", typeof(Guid));
            dt.Columns.Add("InventoryClassId", typeof(Guid));
            dt.Columns.Add("VendorId", typeof(Guid));
            dt.Columns.Add("InventoryClassName", typeof(string));
            dt.Columns.Add("VendorName", typeof(string));
            dt.Columns.Add("OrderQuantity", typeof(decimal));
            dt.Columns.Add("Cost", typeof(decimal));
            dt.Columns.Add("Units", typeof(string));
            dt.Columns.Add("CostForClassId", typeof(decimal));
            dt.Columns.Add("ProductId", typeof(string));
            return dt;
        }

        public static DataTable GetReceivedInventory(string companyId, string receivedInventoryId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@InventoryReceivedId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(receivedInventoryId);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetReceivedInventory", prm);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    //We are displaying previously received inventory. When it was received, it may have been multipled by a ratio. 
                    //We need to reverse the ratio operation so the quantity looks the same as what was typed in.
                    decimal qty;
                    qty = GetReceiveQuantityOnUseUnits(dr, false);
                    dr["ReceiveQuantity"] = qty;
                    decimal cost;
                    if (Decimal.TryParse(dr["Cost"].ToString(), out cost))
                    {
                        dr["CostForClassId"] = qty * cost;
                    }
                    else
                    {
                        dr["CostForClassId"] = 0;
                    }
                    
                }
            }
            finally
            {
                sqlConn.Close();
            }
            return ds.Tables[0];
        }

        /// <summary>
        /// Provides the list of the inventory classes for a given location along with their received, sub and use quantities and units.
        /// </summary>
        /// <param name="companyId">The company id that specifies which transaction db to query.</param>
        /// <param name="locationIdentifier">The location unique code (8 characters long).</param>
        public static DataTable GetReconcileInventoryForLocation(string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetReconcileForLocation", prm);
            }
            finally
            {
                sqlConn.Close();
            }
            return ds.Tables[0];
        }

        public static DataTable GetReceivedInventories(string companyId, string locationIdentifier, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetReceivedInventories", prm);
            }
            finally
            {
                sqlConn.Close();
            }
            return ds.Tables[0];
        }

        /// <summary>
        /// Updates the inventory for the selected inventory classes.
        /// </summary>
        /// <param name="companyId">The company id (as GUID string) for querying the inventory class definitions.</param>
        /// <param name="dt">The data table containing the storage quantities.</param>
        public static List<InventoryClass> ReconcileInventory(Locations reconcileLocation, DataTable dt, Guid userId, DateTime timeStamp, bool prepopulateInventory)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(reconcileLocation.CompanyId);
            List<InventoryClass> returnList = new List<InventoryClass>();
            int count = 0;
            StringBuilder sb = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlWriter.Create(sb, settings);
            writer.WriteStartElement("INVENTORYUPDATE");
            writer.WriteAttributeString("locationid", reconcileLocation.LocationIdentifier);
            
            DataView dv = dt.DefaultView;
    

            foreach (DataRow dr in dt.Rows)
            {
                ReconcileQtyResults? newqty = GetReconcileQuantityOnUseUnits(dr);
                if (newqty != null)
                {
                 
                    count++;
                    // This is an inventory that was not found for this inventory class.
                    SqlParameter[] prmAddInv = new SqlParameter[6];
                    prmAddInv[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                    prmAddInv[0].Value = (Guid)dr["InventoryClassId"];
                    prmAddInv[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                    prmAddInv[1].Value = reconcileLocation.LocationIdentifier;
                    prmAddInv[2] = new SqlParameter("@Quantity", SqlDbType.Decimal);
                    prmAddInv[2].Precision = 18;
                    prmAddInv[2].Scale = 4;
                    prmAddInv[2].Value = newqty.Value.UseQty;
                    prmAddInv[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                    prmAddInv[3].Value = userId;
                    prmAddInv[4] = new SqlParameter("@TimeStamp", SqlDbType.DateTime);
                    prmAddInv[4].Value = timeStamp;

                    prmAddInv[5] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                    prmAddInv[5].Direction = ParameterDirection.ReturnValue;

                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClass_Reconcile", prmAddInv);
                    int ret = Convert.ToInt32(prmAddInv[5].Value);

                    if (ret != 0)
                    {

                        //failure! return a list of inventory that didn't reconcile.
                        InventoryClass ic = new InventoryClass(new Guid(dr["InventoryClassId"].ToString()), reconcileLocation);
                        if (ret == -2)
                        {
                            ic.ReconcileFailReason = InventoryClass.UnReconciledReason.RecordsExistAfterDate;
                        }
                        else if (ret == -3)
                        {
                            ic.ReconcileFailReason = InventoryClass.UnReconciledReason.ReconcileGreaterThanReceives;
                        }
                        returnList.Add(ic);
                    }
                    else
                    {
                        writer.WriteStartElement("INVENTORYCLASS");
                        writer.WriteAttributeString("id", dr["InventoryClassId"].ToString());
                        writer.WriteAttributeString("action", "2");
                        writer.WriteAttributeString("quantity", newqty.Value.UseQty.ToString());
                        writer.WriteAttributeString("receivequantity", newqty.Value.ReceiveQty.ToString());
                        writer.WriteAttributeString("useratio", newqty.Value.UseRatio.ToString());
                        writer.WriteAttributeString("subratio", newqty.Value.SubRatio.ToString());

                        writer.WriteEndElement();
                    }
                }
            }

            //send command to location server on reconcile
             writer.WriteEndElement();
             writer.Close();
             if (count > 0)
             {
                 //send the command down to the kiosk
                 Utilities.LicensingUtility.SendCommand(reconcileLocation, "INVENTORYUPDATE", sb.ToString());
             }

             return returnList;
        }

        public struct ReconcileQtyResults
        {
            public decimal ReceiveQty;
            public decimal UseQty;
            public decimal SubRatio;
            public decimal UseRatio;
        }


        public static ReconcileQtyResults? GetReconcileQuantityOnUseUnits(DataRow itemRow)
        {
            ReconcileQtyResults results = new ReconcileQtyResults();

            results.SubRatio = 1.0m;
            results.UseRatio = 1.0m;

            decimal totalQuantity = 0.0m;
            decimal receiveQuantity = 0.0m;
            decimal subQuantity = 0.0m;
            decimal useQuantity = 0.0m;
            bool atLeastOne = false;

            if (itemRow["ReceiveQuantity"] != DBNull.Value)
            {
                
                if (decimal.TryParse(itemRow["ReceiveQuantity"].ToString(), out receiveQuantity))
                {
                    atLeastOne = true;
                }
            }
            if (itemRow["SubQuantity"] != DBNull.Value)
            {
                if (decimal.TryParse(itemRow["SubQuantity"].ToString(), out subQuantity))
                {
                    atLeastOne = true;
                }
            }
            if (itemRow["UseQuantity"] != DBNull.Value)
            {
                if (decimal.TryParse(itemRow["UseQuantity"].ToString(), out useQuantity))
                {
                    atLeastOne = true;
                }
            }

            if (!atLeastOne)
            {
                return null;
            }

            // Drive the logic with the class definition.
            decimal useRatio = 1.0m;
            decimal subRatio = 1.0m;

            if (!(itemRow["UseUnit"] is DBNull))
            {
                decimal.TryParse(itemRow["UseRatio"].ToString(), out useRatio);
                useRatio = 1 * useRatio;
                results.UseRatio = useRatio;
                //useRatio *= (decimal)defRow["UseRatio"];
                if (!(itemRow["SubUnit"] is DBNull))
                {
                    decimal.TryParse(itemRow["SubRatio"].ToString(), out subRatio);
                    subRatio = 1 * subRatio;
                    results.SubRatio = subRatio;
                }
            }

            totalQuantity = totalQuantity + useQuantity;
            totalQuantity = totalQuantity + (subQuantity * useRatio);
            totalQuantity = totalQuantity + (receiveQuantity * useRatio * subRatio);
            results.UseQty = totalQuantity;
            results.ReceiveQty = totalQuantity / subRatio / useRatio;

            return results;
        }

        public static object UpdateReconcileInventoryForLocation(DataTable orgdt, string companyId, string locationIdentifier, 
            string searchString, string attributeName, string attributeValue, Guid? itemClassId, Guid? inventoryClassAreaId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataTable curdt = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@SearchString", SqlDbType.VarChar, 50);
                prm[1].Value = searchString;
                prm[2] = new SqlParameter("@AttributeName", SqlDbType.VarChar, 32);
                prm[2].Value = attributeName;
                prm[3] = new SqlParameter("@AttributeValue", SqlDbType.VarChar, 32);
                prm[3].Value = attributeValue;
                prm[4] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                if (itemClassId != null && itemClassId != Guid.Empty)
                {
                    prm[4].Value = itemClassId;
                }
                prm[5] = new SqlParameter("@InventoryClassAreaId", SqlDbType.UniqueIdentifier);
                if (inventoryClassAreaId != null && inventoryClassAreaId != Guid.Empty)
                {
                    prm[5].Value = inventoryClassAreaId;
                }

                curdt = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetReconcileForLocation", prm).Tables[0];

                foreach (DataRow previousChange in orgdt.Select("IsChanged = 1"))
                {
                    DataRow[] matchingInventoryReconcile = curdt.Select("ProductId='" + previousChange["ProductId"].ToString() + "'");
                    if (matchingInventoryReconcile.Length > 0)
                    {
                        matchingInventoryReconcile[0]["ReceiveQuantity"] = previousChange["ReceiveQuantity"];
                        matchingInventoryReconcile[0]["SubQuantity"] = previousChange["SubQuantity"];
                        matchingInventoryReconcile[0]["UseQuantity"] = previousChange["UseQuantity"];
                        matchingInventoryReconcile[0]["IsChanged"] = previousChange["IsChanged"];
                        matchingInventoryReconcile[0]["ActualReceiveQuantity"] = previousChange["ActualReceiveQuantity"];
                        matchingInventoryReconcile[0]["Difference"] = previousChange["Difference"];
                    }
                }   
            }
            finally
            {
                sqlConn.Close();
            }
            return curdt;
        }

        public static Double GetLastInventoryCost(string inventoryClassId, string companyId, string locationId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(inventoryClassId);
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(locationId);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClass_GetLatestCostByInventoryClassId", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            double cost = 0;
            if(ds.Tables[0].Rows.Count > 0)
            {
                Double.TryParse(ds.Tables[0].Rows[0][0].ToString(), out cost);
            }
            
            return cost;
            
        }

        /// <summary>
        /// This function takes the Inventory Quantities that were currently being edited, and persists any changes to the TrackChangedInventoryQuantities table.
        /// If the inventory class already exists in the ChangedInventoryQuantities table, then its value is updated.
        /// </summary>
        /// <param name="CurrentInventoryQuantities"></param>
        /// <param name="ChangedInventoryQuantites"></param>
        /// <param name="onlyPersistChangedQuantities">There is a setting in company maintenance that indicates whether to prepopulate reconcile inventory with
        /// theoretical valus. If that is set to true, we want to create reconcile records for all entries in the InventoryQuantities table. If set to false, then
        /// we only want to track changed quantities.</param>
        public static void PersistChangedInventoryValues(DataTable InventoryQuantities, DataTable TrackChangedInventoryQuantites, bool persistAllEntries)
        {
            //DataTable dt = (DataTable)Session[RECONCILE_INVENTORY_TABLE];
            DataView dv = InventoryQuantities.DefaultView;
            DataRow[] changedInventoryQuantities;
            if (persistAllEntries)
            {
                changedInventoryQuantities = InventoryQuantities.Select();
            }
            else
            {
                changedInventoryQuantities = InventoryQuantities.Select("IsChanged = 1");    
            }

            StringBuilder selectionCriteria = new StringBuilder();
            foreach (DataRow changedInventoryQuantity in changedInventoryQuantities)
            {
                //See if the row is already being tracked. If so, update. If not, add.
                DataRow[] matchingInventoryQuantities = TrackChangedInventoryQuantites.Select("InventoryLocationId = '" + changedInventoryQuantity["InventoryLocationId"].ToString() + "'");
                if (matchingInventoryQuantities.Length > 0)
                {
                    //found a match, update it.
                    matchingInventoryQuantities[0]["ReceiveQuantity"] = changedInventoryQuantity["ReceiveQuantity"];
                    matchingInventoryQuantities[0]["SubQuantity"] = changedInventoryQuantity["SubQuantity"];
                    matchingInventoryQuantities[0]["UseQuantity"] = changedInventoryQuantity["UseQuantity"];
                    matchingInventoryQuantities[0]["IsChanged"] = changedInventoryQuantity["IsChanged"];
                    matchingInventoryQuantities[0]["ActualReceiveQuantity"] = changedInventoryQuantity["ActualReceiveQuantity"];
                    matchingInventoryQuantities[0]["Difference"] = changedInventoryQuantity["Difference"];
                }
                else
                { 
                    //did not find a match. Add.
                    TrackChangedInventoryQuantites.ImportRow(changedInventoryQuantity);
                }
            }
        }

        /// <summary>
        /// creates excption inventory transactions for the given useqty and location as erported by the passed in user
        /// </summary>
        public static bool InventoryException(InventoryClass inventoryClass, Locations location, Users user, decimal? useQuantity, 
                                int inventoryReasonId, decimal? newReceiveQty, decimal? newReceiveCost)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClass.InventoryClassId;
                prm[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[1].Value = location.LocationIdentifier;
                prm[2] = new SqlParameter("@UseQuantity", SqlDbType.Decimal);
                prm[2].Precision = 18;
                prm[2].Scale = 4;
                if (useQuantity != null)
                {
                    prm[2].Value = useQuantity;
                }
                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = new Guid(user.UserId);
                prm[4] = new SqlParameter("@InventoryReasonId", SqlDbType.Int);
                prm[4].Value = inventoryReasonId;

                prm[5] = new SqlParameter("@NewReceiveQty", SqlDbType.Decimal);
                prm[5].Precision = 18;
                prm[5].Scale = 4;
                if (newReceiveQty != null)
                {
                    prm[5].Value = newReceiveQty.Value;
                }

                prm[6] = new SqlParameter("@NewReceiveCost", SqlDbType.Decimal);
                prm[6].Precision = 18;
                prm[6].Scale = 4;
                if (newReceiveCost != null)
                {
                    prm[6].Value = newReceiveCost.Value;
                }


                if (SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClass_Exception", prm) > 0)
                {
                    //save successful, send a inventoryupdate command down to the server for the exception...
                    StringBuilder sb = new StringBuilder();
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    XmlWriter writer = XmlWriter.Create(sb, settings);
                    writer.WriteStartElement("INVENTORYUPDATE");
                    writer.WriteAttributeString("locationid", location.LocationIdentifier);

                    writer.WriteStartElement("INVENTORYCLASS");
                    writer.WriteAttributeString("id", inventoryClass.InventoryClassId.ToString());
                    writer.WriteAttributeString("action", "4");
                    writer.WriteAttributeString("quantity", useQuantity.ToString());
                    writer.WriteAttributeString("receivequantity", (useQuantity / inventoryClass.LocationSubRatio / inventoryClass.LocationUseRatio).ToString());
                    writer.WriteAttributeString("useratio", inventoryClass.LocationUseRatio.ToString());
                    writer.WriteAttributeString("subratio", inventoryClass.LocationSubRatio.ToString());
                    
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                    writer.Close();

                    Utilities.LicensingUtility.SendCommand(location, "INVENTORYUPDATE", sb.ToString());

                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }

}
