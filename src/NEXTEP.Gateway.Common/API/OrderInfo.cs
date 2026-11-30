using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class OrderInfo
    {
        public struct OrderInfoNode
        {
            public Guid ID { get; set; }
            public String Text { get; set; }
        };

        public static void InsertNewOrderInfoTag(string locationId, string userId, string orderInfoText)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(Locations.GetLocation(locationId).CompanyId);
            try
            {

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@location", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(locationId);

                param[1] = new SqlParameter("@text", SqlDbType.VarChar);
                param[1].Value = orderInfoText;

                param[2] = new SqlParameter("@userID", SqlDbType.UniqueIdentifier);
                param[2].Value = new Guid(userId);

                Utilities.SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "OrderInfo_CreateOrderInfo", param);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void DeactivateOrderInfoTag(string locationId, string userId, string orderInfoId)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(Locations.GetLocation(locationId).CompanyId);
            try
            {

                SqlParameter[] param = new SqlParameter[2];

                param[0] = new SqlParameter("@ID", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(orderInfoId);

                param[1] = new SqlParameter("@userID", SqlDbType.UniqueIdentifier);
                param[1].Value = new Guid(userId);

                Utilities.SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "OrderInfo_DeleteOrderInfo", param);
               
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static List<OrderInfoNode> GetOrderInfoTagByLocation(string locationId)
        {
            List<OrderInfoNode> returnList = new List<OrderInfoNode>();
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(Locations.GetLocation(locationId).CompanyId);
            try
            {
                
                SqlParameter[] param  = new SqlParameter[1];
                param[0] = new SqlParameter("@location", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(locationId);
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "OrderInfo_ReadOrderInfo", param); //modify the SP used
                if (ds.Tables.Count != 0)
                {
                    OrderInfoNode tempNode;
                    DataTable dt = ds.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        tempNode = new OrderInfoNode();
                        tempNode.ID = new Guid(row[1].ToString());
                        tempNode.Text = row[2].ToString();
                        returnList.Add(tempNode);
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }
            return returnList;
        }

        public static void UpdateOrderInfoTag(string locationId, string userId, string orderInfoId, string newValue)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(Locations.GetLocation(locationId).CompanyId);
            try
            {

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@ID", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(orderInfoId);

                param[1] = new SqlParameter("@text", SqlDbType.VarChar);
                param[1].Value = newValue;

                param[2] = new SqlParameter("@userID", SqlDbType.UniqueIdentifier);
                param[2].Value = new Guid(userId);

                Utilities.SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "OrderInfo_UpdateOrderInfo", param);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void PublishOrderInfo(Locations location)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);
            writer.WriteStartElement("SAVEORDERINFO");
            writer.WriteStartElement("ORDERINFO");
            writer.WriteAttributeString("locationid", location.LocationIdentifier);

            string rawOrderInfoXML = string.Empty;

            foreach (NEXTEP.Gateway.Common.API.OrderInfo.OrderInfoNode node in NEXTEP.Gateway.Common.API.OrderInfo.GetOrderInfoTagByLocation(location.LocationId))
            {
                writer.WriteStartElement("INFO");
                writer.WriteAttributeString("id", node.ID.ToString());
                writer.WriteAttributeString("name", node.Text);
                writer.WriteEndElement();
            }

            writer.WriteRaw(rawOrderInfoXML);
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.Close();
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());

            //send via command processor
            Common.Utilities.LicensingUtility.SendCommand(location, "SAVEORDERINFO", sb.ToString());
        }
    }
}
