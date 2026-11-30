using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using NEXTEP.Gateway.Common.Utilities;
using System.Text;
using NEXTEP.Common.Enumerations;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Common.API
{
    public class OrderManagement
    {
        private string _OrderId;
        public string OrderId
        {
            get { return _OrderId; }
            set { _OrderId = value; }
        }

        private string _OrderNumber;
        public string OrderNumber
        {
            get { return _OrderNumber; }
            set { _OrderNumber = value; }
        }

        private DateTime _OrderDate;
        public DateTime OrderDate
        {
            get { return _OrderDate; }
            set { _OrderDate = value; }
        }

        private int _OrderIntId;
        public int OrderIntId
        {
            get { return _OrderIntId; }
        }

        private decimal _Total;
        public decimal Total
        {
            get { return _Total; }
            set { _Total = value; }
        }

        private string _Receipt;
        public string Receipt
        {
            get { return _Receipt; }
            set { _Receipt = value; }
        }

        private string _Status;
        public string Status
        {
            get { return _Status; }
            set { _Status = value; }
        }

        private string _PaymentType;
        public string PaymentType
        {
            get { return _PaymentType; }
            set { _PaymentType = value; }
        }


        private string _Locker;
        public string Locker
        {
            get { return _Locker; }
            set { _Locker = value; }
        }
        private bool _IsVoid;
        public bool IsVoid
        {
            get { return _IsVoid; }
            set { _IsVoid = value; }
        }
        private string _VoidOrderId;
        public string VoidOrderId
        {
            get { return _VoidOrderId; }
            set { _VoidOrderId = value; }
        }
        private OrderOriginType _Origin;
        public OrderOriginType Origin
        {
            get { return _Origin; }
            set { _Origin = value; }
        }
        private string _PaymentTypeEnum;
        public string PaymentTypeEnum
        {
            get { return _PaymentTypeEnum; }
            set { _PaymentTypeEnum = value; }
        }

        public bool IsVoidable { get; set; }
        public string LocationOrderId { get; set; }

        public OrderManagement()
        {

        }

        public OrderManagement(string companyId, string orderId)
        {
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@OrderId", SqlDbType.VarChar, 128);
                prm[0].Value = orderId;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetOrder", prm);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    throw new Exceptions.BusinessRuleException(0, "Unable to find order");
                }

                DataRow dr = ds.Tables[0].Rows[0];

                this._OrderId = dr["OrderId"].ToString();
                this._OrderNumber = dr["OrderNumber"].ToString();
                //this._OrderNumber = dr["LocationOrderId"].ToString();
                this._OrderDate = Convert.ToDateTime(dr["FulfillmentDate"].ToString());
                this._Total = Convert.ToDecimal(dr["Total"].ToString());
                this._Receipt = dr["Receipt"].ToString();
                this._Status = dr["Status"].ToString();

                this._PaymentType = dr["PaymentTypeDescription"].ToString();

                //if credit then use the card type
                if (Convert.ToInt32(dr["PaymentType"]) == 1)
                {
                    this._PaymentType = dr["CardType"].ToString();
                }

                switch (Convert.ToInt32(dr["Status"].ToString()))
                {
                    case 0:
                        this._Status = "Error";
                        break;
                    case 1:
                        this._Status = "Open";
                        break;
                    case 2:
                        this._Status = "Closed";
                        break;
                }

                this._OrderIntId = (int)dr["OrderIntId"];

                //remote void stuff
                this._Origin = (OrderOriginType)Enum.Parse(typeof(OrderOriginType), dr["Origin"].ToString());
                this._IsVoid = dr["IsVoid"].ToString() == "1" ? true:false ;
                this._PaymentTypeEnum = dr["PaymentType"].ToString();
                this._VoidOrderId = dr["VoidOrderId"].ToString();
                IsVoidable = Convert.ToBoolean(dr["IsVoidable"]);
                LocationOrderId = dr["LocationOrderId"].ToString();
                
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Input are the previous orders for a customer. this function will return the number of previous orders
        /// that match the coupon order count criteria
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="cardHash"></param>
        /// <returns>Return count of orders that contain items that have an attribute that counts to 'free item' counter.</returns>
        public static int GetSpecialOrdersCount(string companyId, string cardHash)
        {
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            int specialOrdersCount = 0;

            try
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@CardHash", SqlDbType.VarChar, 32);
                prm[0].Value = cardHash;
                prm[1] = new SqlParameter("@MatchingOrdersCount", SqlDbType.SmallInt);
                prm[1].Direction = ParameterDirection.Output;

                SqlHelper.NullifyEmptyParameters(prm);

                Log.Logger.Publish(Log.LogLevel.Debug, "about to call matching orders count");

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "OrderManagement_GetPreviousSpecialOrderCount", prm);

                Log.Logger.Publish(Log.LogLevel.Debug, "called matching orders count");

                int.TryParse(prm[1].Value.ToString(), out specialOrdersCount);

                Log.Logger.Publish(Log.LogLevel.Debug, "special orders count");
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
            return specialOrdersCount;
        }

        public static DataTable GetOrdersByCustomer(string companyIdentifier, string companyId, string locationIdentifier, Guid customerId)
        {
            /*
            Logger.Publish(Log.LogLevel.Debug, "In get orders by customer. " + System.DateTime.Now);
            DataTable ordersByCustomer = new DataTable();
            CustomerProfiles.CustomerProfiles cp = new CustomerProfiles.CustomerProfiles();
            ordersByCustomer = cp.GetOrdersByCustomer(customerId, companyIdentifier, locationIdentifier);

            Logger.Publish(Log.LogLevel.Debug, "After get orders by customer.");

            //Now we have a list of the previous order ids by customer, select the order details from the Order Table on the
            //transaction database.
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                DataTable dt = new DataTable("Orders");
                dt.Columns.Add("OrderId", Type.GetType("System.String"));
                dt.Columns.Add("Amount", Type.GetType("System.Decimal"));
                dt.Columns.Add("OrderNumber", Type.GetType("System.String"));
                dt.Columns.Add("LocationName", Type.GetType("System.String"));
                dt.Columns.Add("FulfillmentDate", Type.GetType("System.DateTime"));

                DataTable dtOrders = GetOrderDetails(companyId, ordersByCustomer, false);

                foreach (DataRow dr in dtOrders.Rows)
                {
                    string _orderId = String.Empty;
                    if (dr["OrderId"] != DBNull.Value)
                    {
                        _orderId = dr["OrderId"].ToString();
                    }
                    decimal _amount = Convert.ToDecimal(dr["Amount"].ToString());
                    string _orderNumber = dr["OrderNumber"].ToString();
                    string _locationName = dr["Name"].ToString();
                    DateTime _fulfillmentDate = Convert.ToDateTime(dr["FulfillmentDate"].ToString());

                    dt.Rows.Add(_orderId, _amount, _orderNumber, _locationName, _fulfillmentDate);
                }

                return dt;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }*/
            return null;
        }

        public static DataTable GetOrderSignatures(string companyId, string orderId)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                DataTable dt = new DataTable("Orders");
                dt.Columns.Add("OrderNumber", Type.GetType("System.String"));
                dt.Columns.Add("CardNumber", Type.GetType("System.String"));
                dt.Columns.Add("CardType", Type.GetType("System.String"));
                dt.Columns.Add("Amount", Type.GetType("System.String"));
                dt.Columns.Add("SignatureBytes", Type.GetType("System.String"));

                DataSet ds;
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@OrderId", SqlDbType.VarChar, 128);
                prm[0].Value = orderId;

                SqlHelper.NullifyEmptyParameters(prm);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetOrdersSignatures", prm);
                dt.BeginLoadData();
                try
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string _orderNumber = dr["OrderNumber"].ToString();
                        string _cardType = dr["CardType"].ToString();
                        string _amount = Convert.ToDecimal(dr["Amount"].ToString()).ToString("$#,##0.00");
                        string _creditCardMask = dr["CardNumber"].ToString();                  
                        string _signatureBytes = Convert.ToBase64String(dr["SignatureBytes"] as byte[]);

                        DataRow theRow = dt.NewRow();

                        theRow["OrderNumber"] = _orderNumber;
                        theRow["CardType"] = _cardType;
                        theRow["Amount"] = _amount;
                        theRow["CardNumber"] = _creditCardMask;
                        theRow["SignatureBytes"] = _signatureBytes;

                        lock (dt)
                        {
                            dt.Rows.Add(theRow);
                        }
                    }
                }
                finally
                {
                    dt.EndLoadData();
                }

                return dt;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetOrders(string companyId, string locationId, DateTime startDate, DateTime endDate, string searchFor, Int32 searchBy, int orderNumberLength, bool improveVoidStatus = false)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                Locations oLocation = new Locations(locationId);
                List<string> voidOrderIds = new List<string>();

                DataTable dt = new DataTable("Orders");
                dt.Columns.Add("PcId", Type.GetType("System.String"));
                dt.Columns.Add("OrderId", Type.GetType("System.String"));
                dt.Columns.Add("VoidOrderId", Type.GetType("System.String"));
                dt.Columns.Add("LocationOrderId", Type.GetType("System.String"));
                dt.Columns.Add("OrderNumber", Type.GetType("System.String"));
                dt.Columns.Add("OrderNumberFull", Type.GetType("System.String"));
                dt.Columns.Add("FulfillmentDate", Type.GetType("System.DateTime"));
				dt.Columns.Add("FulfillmentHour", Type.GetType("System.String"));
				dt.Columns.Add("Total", Type.GetType("System.Decimal"));
                dt.Columns.Add("TenderType", Type.GetType("System.String"));
                dt.Columns.Add("IsVoid", Type.GetType("System.Boolean"));
                dt.Columns.Add("Status", Type.GetType("System.String"));
                dt.Columns.Add("Origin", Type.GetType("System.String"));
                dt.Columns.Add("IsNewAddedOrder", Type.GetType("System.Boolean"));
                dt.Columns.Add("IsVoidOrder", Type.GetType("System.Boolean"));
                dt.Columns.Add("VoidOrderNumber", Type.GetType("System.String"));
                dt.Columns.Add("VoidOrderNumberFull", Type.GetType("System.String"));                
                
                DataSet ds;
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 128);
                prm[0].Value = oLocation.LocationIdentifier;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@SearchFor", SqlDbType.VarChar, 6);
                prm[2].Value = searchFor;
                prm[3] = new SqlParameter("@SearchBy", SqlDbType.Int);
                prm[3].Value = searchBy;
                prm[4] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[4].Value = endDate;

                SqlHelper.NullifyEmptyParameters(prm);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetOrders", prm);
                dt.BeginLoadData();
                try
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string _orderId = "";
                        if (dr["OrderId"] != DBNull.Value)
                        {
                            _orderId = dr["OrderId"].ToString();
                        }

                        string _pcid = dr["PcId"].ToString();
                        string _locationOrderId;
                        if (dr["LocationOrderId"].ToString().Length < 6)
                        {
                            _locationOrderId = dr["LocationOrderId"].ToString().PadLeft(6, '0');
                        }
                        else
                        {
                            _locationOrderId = dr["LocationOrderId"].ToString();
                        }

                        string _voidOderId = "";
                        if (dr["VoidOrderId"] != DBNull.Value)
                        {
                            _voidOderId = dr["VoidOrderId"].ToString();
                        }

                        bool _isNewAddedOrder = false;
                        if (dr["IsNewAddedOrder"] != DBNull.Value)
                        {
                            _isNewAddedOrder = dr["IsNewAddedOrder"].ToString().Equals("1");
                        }

                        bool _isVoidOrder = false;
                        if (dr["IsVoidOrder"] != DBNull.Value)
                        {
                            _isVoidOrder = dr["IsVoidOrder"].ToString().Equals("1");
                        }

                        bool _isVoid = false;
                        bool.TryParse(dr["IsVoid"].ToString(), out _isVoid);

                        string _orderNumber = "";
                        string _orderNumberFull = "";
                        if (dr["OrderNumber"] != DBNull.Value)
                        {
                            _orderNumber = dr["OrderNumber"].ToString();
                            _orderNumberFull = dr["OrderNumber"].ToString();
                        }
                         
                        string _voidOrderNumber = "";
                        string _voidOrderNumberFull = "";
                        if (dr["VoidOrderNumber"] != DBNull.Value)
                        {
                            _voidOrderNumber = dr["VoidOrderNumber"].ToString();
                            _voidOrderNumberFull = dr["VoidOrderNumber"].ToString();
                        }

                        //OrderNumber
                        if (_orderNumber.Length > orderNumberLength)
                        {
                            _orderNumber = _orderNumber.Substring(_orderNumber.Length - orderNumberLength);
                        }
                        else
                        {
                            _orderNumber = _orderNumber.PadLeft(orderNumberLength, '0');
                        }                      

                        //VoidOrderNumber
                        if (_voidOrderNumber.Length > orderNumberLength)
                        {
                            _voidOrderNumber = _voidOrderNumber.Substring(_voidOrderNumber.Length - orderNumberLength);
                        }
                        else
                        {
                            _voidOrderNumber = _voidOrderNumber.PadLeft(orderNumberLength, '0');
                        }

                        // Only show WEB text for deli orders.
                        if (databaseType == Modules.DataBaseType.Deli)
                        {
                            try
                            {
                                string prefix = "";
                                if (dr["Prefix"] != DBNull.Value)
                                {
                                    prefix = dr["Prefix"].ToString();
                                }
                                else
                                {
                                    string origin = dr["Origin"].ToString();
                                    if (origin == "1")
                                    {
                                        prefix = "WEB";
                                    }
                                }

                                if (prefix.Trim() == "-")
                                {
                                    prefix = string.Empty;
                                }

                                _orderNumber = prefix + _orderNumber;
                                _voidOrderNumber = prefix + _voidOrderNumber;
                            }
                            catch
                            { }
                        }

                        if (_isVoid == true)
                        {
                            _orderNumber = " ";
                        }

                        DateTime _fulfillmentDate = Convert.ToDateTime(dr["FulfillmentDate"].ToString());
                        decimal _total = Convert.ToDecimal(dr["Total"].ToString());
                        string _tenderType = dr["PaymentTypeDescription"].ToString();

                        string _status = String.Empty;
                        int statHolder = 0;
                        int.TryParse(dr["Status"].ToString(), out statHolder);
                        switch (statHolder)
                        {
                            case 0:
                                _status = "Error";
                                break;
                            case 1:
                                _status = "Open";
                                break;
                            case 2:
                                _status = "Closed";
                                break;
                        }
                        DataRow theRow = dt.NewRow();
                        theRow["PcId"] = _pcid;
                        theRow["OrderId"] = _orderId;
                        theRow["VoidOrderId"] = _voidOderId;
                        theRow["LocationOrderId"] = _locationOrderId;
                        theRow["OrderNumber"] = _orderNumber;
                        theRow["OrderNumberFull"] = _orderNumberFull;
                        theRow["FulfillmentDate"] = _fulfillmentDate;
						theRow["FulfillmentHour"] = string.Format("{0:MM/dd/yyyy hh tt}", _fulfillmentDate);
						theRow["Total"] = _total;
                        theRow["TenderType"] = _tenderType;
                        theRow["IsVoid"] = _isVoid;
                        theRow["Status"] = _status;
                        theRow["Origin"] = OrderManagementOrigin.Get(Convert.ToInt32(dr["Origin"].ToString()), _pcid);
                        theRow["VoidOrderNumber"] = _voidOrderNumber;
                        theRow["VoidOrderNumberFull"] = _voidOrderNumberFull;
                        theRow["IsNewAddedOrder"] = _isNewAddedOrder;
                        theRow["IsVoidOrder"] = _isVoidOrder;

                        if (improveVoidStatus) 
                        {
                            //void order
                            if (_isVoidOrder)
                            {
                                theRow["Status"] = "Voided";
                            }

                            //new created
                            if (_isNewAddedOrder)
                            {
                                theRow["OrderNumber"] = theRow["VoidOrderNumber"];
                                theRow["OrderNumberFull"] = theRow["VoidOrderNumberFull"];
                            }
                        }                    

                        lock (dt)
                        {
                            dt.Rows.Add(theRow);
                        }
                    }
                }
                finally
                {                                                       
                    dt.EndLoadData();
                }
                System.Runtime.Serialization.IFormatter formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                MemoryStream stream = new MemoryStream();
                formatter.Serialize(stream, dt);
                long length = stream.Length;
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetOrderReceipt(string companyId, string orderId)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                DataTable dt = new DataTable("Orders");
                dt.Columns.Add("CustomerReceipt", Type.GetType("System.String"));
                dt.Columns.Add("KitchenReceipt", Type.GetType("System.String"));
                DataSet ds;
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@OrderId", SqlDbType.VarChar, 128);
                prm[0].Value = orderId;

                SqlHelper.NullifyEmptyParameters(prm);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetOrder", prm);
                dt.BeginLoadData();
                try
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        DataRow theRow = dt.NewRow();
                        GetReceiptText(dr["Receipt"].ToString(), theRow);
                        lock (dt)
                        {
                            dt.Rows.Add(theRow);
                        }
                    }
                }
                finally
                {
                    dt.EndLoadData();
                }

                return dt;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private static void GetReceiptText(string receiptXml, DataRow drOrder)
        {
            XmlDocument doc = new XmlDocument();
            string receiptText = String.Empty;
            if ((receiptXml.StartsWith("<PRINTRECEIPT")) || (receiptXml.StartsWith("<PRINTADVANCEDORDER")))
            {
                doc.LoadXml(receiptXml);
                XmlElement xmlRootElement = doc.DocumentElement;
                if (xmlRootElement != null)
                {
                    // Customer receipt
                    if (xmlRootElement.Attributes["receipttext"] != null)
                    {
                        receiptText = NEXTEP.Common.Print.ReceiptUtility.GetRawReceiptText(
                            xmlRootElement.Attributes["receipttext"].Value, "<BR />", "&nbsp;");
                        receiptText = receiptText.Replace("$amp;", "&amp;"); //hack to fix when viewing some bad data. server code was uploading ampersands that were not escaped properly. need this here until all data is fixed.
                        drOrder["CustomerReceipt"] = receiptText;
                    }
                    // Kitchen receipt
                    if (xmlRootElement.Attributes["kitchentext"] != null)
                    {
                        receiptText = NEXTEP.Common.Print.ReceiptUtility.GetRawReceiptText(
                            xmlRootElement.Attributes["kitchentext"].Value, "<BR />", "&nbsp;");
                        receiptText = receiptText.Replace("$amp;", "&amp;"); //hack to fix when viewing some bad data. server code was uploading ampersands that were not escaped properly. need this here until all data is fixed.
                        drOrder["KitchenReceipt"] = receiptText;
                    }
                }
            }
        }

        
        public static string GetCompleteOrderXml(string companyCode,string orderId)
        {
            SqlConnection sqlConn = Common.API.GuestAccounts.GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            string result = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@OrderId", SqlDbType.VarChar, 256);
                prm[0].Value = orderId;
                SqlHelper.NullifyEmptyParameters(prm);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetCompleteOrderXml", prm);
                result = ds.Tables[0].Rows[0]["Completeorder"].ToString();
                return result;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return result;
            }
            finally
            {
                sqlConn.Close();
            }
        }




        public static Boolean ChangeOrderStatus(string companyId, string OrderID, int Status)
        {
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@OrderId", SqlDbType.VarChar, 256);
                prm[0].Value = OrderID;
                prm[1] = new SqlParameter("@DateTime", SqlDbType.DateTime);
                prm[1].Value = DateTime.Now;
                prm[2] = new SqlParameter("@Status", SqlDbType.Int);
                prm[2].Value = Status;

                SqlHelper.NullifyEmptyParameters(prm);
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ChangeOrderStatus", prm);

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


        /// <summary>
        /// Get configuration settings and returns true if Location has Epicore Interface
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="locationId"></param>
        /// <returns></returns>
        public static bool IsInterfaceEpicor(string companyId, string locationId)
        {
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            DataSet ds = null;

            try
            {

                SqlParameter[] prm = new SqlParameter[4];
                String xPath = @"/PROFILE/FILE[@name=""NEXTEP.POP.Server.Service.exe.config""]/configuration/pos-interface , /PROFILE/FILE[@name=""NEXTEP.POP.Server.Manager.exe.config"" and not(/PROFILE/FILE[@name=""NEXTEP.POP.Server.Service.exe.config""])]/configuration/pos-interface";
                prm[0] = new SqlParameter("@FileType", SqlDbType.Int);
                prm[0].Value = 4;
                prm[1] = new SqlParameter("@Xpath", SqlDbType.VarChar, 1024);
                prm[1].Value = xPath;
                prm[2] = new SqlParameter("@Attribute", SqlDbType.VarChar, 128);
                prm[2].Value = "@type";
                prm[3] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
                prm[3].Value = locationId;
                SqlHelper.NullifyEmptyParameters(prm);
				Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "executing Locations_GetSetting params:");
				foreach (SqlParameter paramtoshow in prm)
				{
					string valtoshow = "";
                    if (paramtoshow?.Value != null && paramtoshow?.Value != DBNull.Value)
					{
						valtoshow = paramtoshow?.Value.ToString();
					}
					Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"{paramtoshow?.ToString()} value:{valtoshow}");
				}
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Locations_GetSetting", prm);
                DataTable posInterface = ds.Tables[0];
                if (posInterface.Rows.Count <= 0)
                {
                    return false;
                }
                else
                {
                    return (posInterface.Rows[0]["SettingValue"].ToString() == "NEXTEP.POP.Server.POSInterface.Epicor.Epicor") ? true : false;
                }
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





        /// <summary>
        /// returns the total sales ($) for the location over a given date range
        /// </summary>
        /// <returns></returns>
        public static decimal GetTotalSales(string companyId, string locationIdentifier, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetTotal", prm);

                if (ds.Tables[0].Rows[0]["TotalSales"] == DBNull.Value)
                {
                    return 0m;
                }
                else
                {
                    return (decimal)ds.Tables[0].Rows[0]["TotalSales"];
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

		public static decimal GetAvgSalesForLastThreeDaysOfWeek(string companyId, string locationIdentifier, DateTime dateOfInquery)
		{
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
				prm[0].Value = locationIdentifier;
				prm[1] = new SqlParameter("@WeekDate", SqlDbType.DateTime);
				prm[1].Value = dateOfInquery;

				object results = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Orders_GetAvgSalesForLastThreeDaysOfWeek", prm);

				if (results == null || results.ToString().Length == 0)
				{
					return 0m;
				}
				else
				{
					return (decimal)results;
				}
			}
			finally
			{
				sqlConn.Close();
			}
		}

        /// <summary>
        /// returns all orders from a given date range
        /// </summary>
        public static DataTable GetAllOrders(string companyId, string locationIdentifier, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetOrdersForDateRange", prm);

                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetOrderData(string companyId, string orderId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@OrderId", SqlDbType.UniqueIdentifier);
                prm[0].Value = Guid.Parse(orderId);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "OrderData", prm);

                if (ds.Tables.Count >= 4)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        return ds;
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

            return null;
        }

        public static DataTable GetOrdersByOrigin(string companyId, string locationIdentifier, DateTime startDate, DateTime endDate)
		{
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			DataSet ds = new DataSet();
			try
			{
				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
				prm[0].Value = locationIdentifier;
				prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
				prm[1].Value = startDate;
				prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
				prm[2].Value = endDate;
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetOrdersForDateRange", prm);

				return ds.Tables[0];
			}
			finally
			{
				sqlConn.Close();
			}
		}

        public static string ProcessOrders(string companyIdentifier, string locationIdentifier, string orderXml, out int orderIntId)
        {
            //just skip if the companyid is bad
            Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
            orderIntId = 0;

            if (comp == null)
            {
                return null;
            }

            Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationIdentifier);
            if (loc == null)
            {
                return null;
            }

            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "OrderManager.ProcessOrders called. companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);

            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                //find transaction database connection string
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@locationIdentifier", SqlDbType.VarChar, 256);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@orderXml", SqlDbType.Xml);
                prm[1].Value = orderXml;

                prm[2] = new SqlParameter("@OrderIntId", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.Output;

                prm[3] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ProcessOrders", prm);
                int ret = (int)prm[3].Value;
                if (ret != 0)
                {
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "OrderManager.ProcessOrders didn't return 0. companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier + ", ret value: " + ret);
                    throw new Exception("Stored procedure failed with error code: " + prm[3].Value.ToString());
                }
                else
                {
                    //get the order int id for the newly created order
                    if (prm[2].Value != DBNull.Value && prm[2].Value.ToString().Length > 0)
                    {
                        orderIntId = int.Parse(prm[2].Value.ToString());
                    }

                    if (ds.Tables.Count > 0 && Modules.GetDataBaseType(comp.CompanyId) == Modules.DataBaseType.Kiosk)
                    {
                        //write out any process order results...
                        //for now this is only the inventory update for self order
                        DataTable inventory = ds.Tables[0];
                        if (inventory.Rows.Count > 0)
                        {
                            StringBuilder sb = new StringBuilder();
                            XmlWriterSettings settings = new XmlWriterSettings();
                            settings.OmitXmlDeclaration = true;
                            XmlWriter writer = XmlWriter.Create(sb, settings);

                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "OrderManager.ProcessOrders inventory count: " + inventory.Rows.Count);
                            WriteInventoryResults(writer, loc, ds.Tables[0]);

                            writer.Close();
                            return sb.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (locationIdentifier == null) locationIdentifier = String.Empty;
                if (companyIdentifier == null) companyIdentifier = String.Empty;

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "OrderManager.ProcessOrders threw an exception. Passed in companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);
                Common.API.Logger.Publish(ex);
                throw;
            }
            finally
            {
                sqlConn.Close();
            }

            return string.Empty;
        }


        private static void WriteInventoryResults(XmlWriter writer, Locations loc, DataTable inventoryTable)
        {
            try
            {
                writer.WriteStartElement("INVENTORYUPDATE");
                writer.WriteAttributeString("locationid", loc.LocationIdentifier);

                foreach (DataRow dr in inventoryTable.Rows)
                {
                    writer.WriteStartElement("INVENTORYCLASS");
                    writer.WriteAttributeString("id", dr["inventoryclassid"].ToString());
                    writer.WriteAttributeString("action", "3");
                    writer.WriteAttributeString("posid", dr["posid"].ToString());
                    writer.WriteAttributeString("quantity", dr["shrinkageqty"].ToString());
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public static DataTable GetOrderDetails(string companyId, DataTable orderIds, bool returnCompleteOrderXml)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds;
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@Orders", SqlDbType.Structured);
            prm[0].Value = orderIds;
            prm[1] = new SqlParameter("@ReturnCompleteOrder", SqlDbType.Bit);
            prm[1].Value = returnCompleteOrderXml;

            ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "CustomerManagement_GetOrderDetails", prm);
            return ds.Tables[0];
        }

        public static void WriteOrderTime(string companyIdentifier, string locationIdentifier, string orderTimeXml)
        {
            if (string.IsNullOrEmpty(companyIdentifier) || string.IsNullOrEmpty(locationIdentifier) || string.IsNullOrEmpty(orderTimeXml))
            {
                return;
            }

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnectionByIdentifier(companyIdentifier);

            try
            {

                //run stored procedure from transaction database
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@locationIdentifier", SqlDbType.VarChar, 256);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@orderTimeXml", SqlDbType.Xml);
                prm[1].Value = orderTimeXml;
                prm[2] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "SaveOrderTime", prm);
                if (((int)(prm[2].Value)) != 0)
                    throw new Exception("Stored procedure failed with error code: " + prm[2].Value.ToString());

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, "OrderManagement.WriteOrderTime - failed for company: " + companyIdentifier + ", location: " + locationIdentifier + " ordertimexml: " + orderTimeXml);
                Common.API.Logger.Publish(ex);
                throw;
            }
            finally
            {
                sqlConn.Close();
            }
        }

		public static DataTable GetCompleteOrdersByOrigin(string companyId, string locationIdentifier, int origin, DateTime startDate, DateTime endDate)
		{
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			DataSet ds = new DataSet();
			try
			{
				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
				prm[0].Value = locationIdentifier;
				prm[1] = new SqlParameter("@origin", SqlDbType.Int);
				prm[1].Value = origin;
				prm[2] = new SqlParameter("@StartDate", SqlDbType.DateTime);
				prm[2].Value = startDate;
				prm[3] = new SqlParameter("@EndDate", SqlDbType.DateTime);
				prm[3].Value = endDate;
				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetCompleteOrdersForByOrigin", prm);

				return ds.Tables[0];
			}
			finally
			{
				sqlConn.Close();
			}
		}
        /// <summary>
        /// Gets dataset for orders that are in locationfile table
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="locationId"></param>
        /// <param name="orderNumber"></param>
        /// <returns></returns>
        public static DataTable OrdersInLocationFile(string companyId, string locationId, string orderNumber)
        {
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            DataSet ds = null;

            try
            {

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
                prm[0].Value = locationId;

                prm[1] = new SqlParameter("@OrderNumber", SqlDbType.VarChar, 16);
                prm[1].Value = orderNumber;


                SqlHelper.NullifyEmptyParameters(prm);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetLocationFileOrder", prm);
                DataTable order = ds.Tables[0];
                return order;

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }



        public static string GetOrderStatus(string companyIdentifier, string orderId)
        {
            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@OrderId", SqlDbType.VarChar, 128);
                prm[0].Value = orderId;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Orders_GetOrderStatus", prm);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    throw new Exceptions.BusinessRuleException(0, "Unable to find order");
                }

                DataRow dr = ds.Tables[0].Rows[0];

                string status = dr["Status"].ToString();

                switch (Convert.ToInt32(dr["Status"].ToString()))
                {
                    case 0:
                        status = "Error";
                        break;
                    case 1:
                        status = "Open";
                        break;
                    case 2:
                        status = "Closed";
                        break;
                }

                return status;
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
                return "No Order: " + orderId;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
