using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using static NEXTEP.Gateway.Common.API.Modules;

namespace NEXTEP.Gateway.Common.API
{
    public class OrderUsage
    {
        public class OrderUsageButtonDataType
        {
            public int menuId;
            public int buttonId;
            public int count;
            public string clickPercent;
        }

        public static string GetOrderUsageButtonUsage(string locationId, string companyId)
        {
            string json = "";
            DataBaseType dbType = Modules.GetDataBaseType(companyId);
            if (dbType == DataBaseType.Kiosk)
            {
                try
                {
                    DataSet orderUsageDataSet;
                    SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(companyId);
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(locationId);
                    orderUsageDataSet = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "OrderUsage_GetButtonData", prm);
                    DataTable orderUsageDataTable = orderUsageDataSet.Tables[0];

                    List<OrderUsageButtonDataType> orderUsageList = new List<OrderUsageButtonDataType>();

                    foreach (DataRow orderUsageData in orderUsageDataTable.Rows)
                    {
                        OrderUsageButtonDataType usage = new OrderUsageButtonDataType();
                        usage.menuId = (int)orderUsageData["MenuId"];
                        usage.buttonId = (int)orderUsageData["ButtonId"];
                        usage.count = (int)orderUsageData["ClickCount"];
                        usage.clickPercent = (string)orderUsageData["ClickPercent"];
                        orderUsageList.Add(usage);
                    }
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    json = serializer.Serialize(orderUsageList);
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(ex);
                }
            }
            return json;
        }

        public class OrderUsageContextDataType
        {
            public int numberoforders;
            public string lastpublishdate;
            public string averageordersize;
            public int averageordertime;
        }

        public static string GetOrderUsageContext(string locationId, string companyId)
        {
            string json = "";
            DataBaseType dbType = Modules.GetDataBaseType(companyId);
            if (dbType == DataBaseType.Kiosk)
            {
                try
                {
                    DataSet orderUsageDataSet;
                    SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(companyId);
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(locationId);
                    orderUsageDataSet = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "OrderUsage_GetContextData", prm);
                    DataTable orderUsageDataTable = orderUsageDataSet.Tables[0];

                    OrderUsageContextDataType context = new OrderUsageContextDataType();

                    context.numberoforders = (int)orderUsageDataTable.Rows[0]["numberoforders"];
                    decimal avgordersize = (decimal)orderUsageDataTable.Rows[0]["averageordersize"];
                    context.averageordersize = avgordersize.ToString("C");
                    context.averageordertime = (int)orderUsageDataTable.Rows[0]["averageordertime"];
                    DateTime lastpubdate;
                    if(orderUsageDataTable.Rows[0]["lastpublishdate"] == System.DBNull.Value)
                    {
                        lastpubdate = DateTime.Now;
                    }
                    else
                    {
                        lastpubdate = (DateTime)orderUsageDataTable.Rows[0]["lastpublishdate"];
                    }
                    context.lastpublishdate = lastpubdate.ToShortDateString();



                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    json = serializer.Serialize(context);
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(ex);
                }
            }
            return json;
        }

        public class OrderUsageTime
        {
            public int menuId;
            public int avgElapseTime;
        }

        public static string GetOrderUsageTime(string locationId, string companyId)
        {
            string json = "";
            DataBaseType dbType = Modules.GetDataBaseType(companyId);
            if (dbType == DataBaseType.Kiosk)
            {
                try
                {
                    DataSet orderUsageDataSet;
                    SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(companyId);
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@locationid", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(locationId);
                    orderUsageDataSet = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "OrderUsage_GetMenuElapse", prm);
                    DataTable orderUsageDataTable = orderUsageDataSet.Tables[0];

                    List<OrderUsageTime> orderUsageList = new List<OrderUsageTime>();

                    foreach (DataRow orderUsageData in orderUsageDataTable.Rows)
                    {
                        OrderUsageTime usage = new OrderUsageTime();
                        usage.menuId = (int)orderUsageData["MenuId"];
                        usage.avgElapseTime = (int)orderUsageData["AvgElapseTime"];
                        orderUsageList.Add(usage);
                    }

                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    json = serializer.Serialize(orderUsageList);
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(ex);
                }
            }
            return json;
        }
    }
}
