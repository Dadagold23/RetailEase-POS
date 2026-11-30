using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;


namespace NEXTEP.Gateway.Common.Commands
{
    public class ItemRemoved : BaseCommand
    {
        public override void Parse()
        {
            string xml = CommandXmlString;
            base.ResultString = Process(CompanyIdentifier, LocationIdentifier, xml);
        }

        public static string Process(string companyIdentifier, string locationIdentifier, string xml)
        {
            string retstring = "fail";
            //just skip if the companyid is bad
            Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);

            if (comp == null)
            {
                return retstring;
            }
            
            Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationIdentifier);
            if (loc == null)
            {
                return retstring;
            }

            string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnectionByIdentifier(companyIdentifier); 
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xml);



                foreach (XmlElement itemRemovedElement in doc.GetElementsByTagName("ITEM"))
                { 
                    try
                    {
                        XmlElement parentElement = (XmlElement)itemRemovedElement.ParentNode;
                        

                        //find transaction database connection string
                        SqlParameter[] prm = new SqlParameter[10];
                        
                        prm[0] = new SqlParameter("@OrderItemID", SqlDbType.UniqueIdentifier);
                        if (!String.IsNullOrEmpty(itemRemovedElement.GetAttribute("orderItemId")))
                        {
                            prm[0].Value = new Guid(itemRemovedElement.GetAttribute("orderItemId"));
                        }
                        else
                        {
                            prm[0].Value = null;
                        }

                        prm[1] = new SqlParameter("@LocationID", SqlDbType.UniqueIdentifier);
                        Guid locationGuid;
                        if (!Guid.TryParse(loc.LocationId, out locationGuid))
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "ItemRemoved LocationID: " + loc.LocationId);
                            locationGuid = Guid.NewGuid();
                        }
                        prm[1].Value = locationGuid;

                        prm[2] = new SqlParameter("@PosID", SqlDbType.VarChar, 16);
                        prm[2].Value = itemRemovedElement.GetAttribute("posid");

                        prm[3] = new SqlParameter("@ItemText", SqlDbType.VarChar, 255);
                        prm[3].Value = itemRemovedElement.GetAttribute("itemText");

                        prm[4] = new SqlParameter("@FromQuantity", SqlDbType.Int);
                        int fromQty;
                        if (!int.TryParse(itemRemovedElement.GetAttribute("fromQuantity"), out fromQty))
                        {
                            fromQty = 0;
                        }
                        prm[4].Value = fromQty;

                        prm[5] = new SqlParameter("@ToQuantity", SqlDbType.Int);
                        int toQty;
                        if (!int.TryParse(itemRemovedElement.GetAttribute("toQuantity"), out toQty))
                        {
                            toQty = 0;
                        }
                        prm[5].Value = toQty;

                        prm[6] = new SqlParameter("@CashierID", SqlDbType.UniqueIdentifier);
                        if (!String.IsNullOrEmpty(itemRemovedElement.GetAttribute("cashierID")))
                        {
                            prm[6].Value = new Guid(itemRemovedElement.GetAttribute("cashierID"));
                        }
                        else
                        {
                            prm[6].Value = Guid.NewGuid();
                        }
                        

                        prm[7] = new SqlParameter("@DateTime", SqlDbType.DateTime);
                        prm[7].Value = DateTime.Parse(itemRemovedElement.GetAttribute("dateTime"));

                        prm[8] = new SqlParameter("@Pcid", SqlDbType.VarChar, 16);
                        prm[8].Value = parentElement.GetAttribute("pcid");


                        prm[9] = new SqlParameter("@FulfillmentDate", SqlDbType.DateTime);
                        if (itemRemovedElement.GetAttribute("isfulfilled").ToLower() == "true" && itemRemovedElement.GetAttribute("fulfillmenttime").Length > 0)
                        {
                            DateTime fulfillmentDate;
                            if (DateTime.TryParse(itemRemovedElement.GetAttribute("fulfillmenttime"), out fulfillmentDate))
                            {
                                prm[9].Value = fulfillmentDate;
                            }
                            else
                            {
                                Logger.Publish(Log.LogLevel.Informational, "time did not parse! " + itemRemovedElement.GetAttribute("fulfillmenttime"));
                            }
                        }
                       

                        int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Add_RemovedItem", prm);
                        retstring = "success";

                    }
                    catch (Exception ex)
                    {
                        if (locationIdentifier == null) locationIdentifier = String.Empty;
                        if (companyIdentifier == null) companyIdentifier = String.Empty;

                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "ItemRemoved threw an exception. Passed in companyIdentifier: " + companyIdentifier + ", locationIdentifier: " + locationIdentifier);
                        Common.API.Logger.Publish(ex);
                        throw;
                    }

                }
            }
            finally
            {
                sqlConn.Close();
            }


            return retstring;
        }
    }
}
