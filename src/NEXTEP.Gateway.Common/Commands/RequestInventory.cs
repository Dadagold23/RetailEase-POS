using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Data;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// pulls inventory data from mynextep and returns it as XML...
    /// </summary>
    class RequestInventory : BaseCommand
    {
        public override void Parse()
        {

            XmlElement filterXml = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./FILTER");
            XmlElement itemClassXml = null;
            XmlElement attributeXml = null;
            XmlElement inventoryClassXml = null;
            string[] category = null;
            string attributeName = null;
            string attributeValue = null;
            DateTime? averageUsageStart = null; 
            DateTime? averageUsageEnd = null; 
            DateTime date =  DateTime.Now;
            Guid? itemClassId = null;
            bool includeItemPOSIds = false;
            bool includeInactive = false;
            Guid? inventoryClassId = null;
            
            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("includeitemposids"), out includeItemPOSIds))
            {
                includeItemPOSIds = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("includeinactive"), out includeInactive))
            {
                includeInactive = false;
            }

            if (DateTime.TryParse(CommandXml.DocumentElement.GetAttribute("averageusagestart"), out date))
            {
                averageUsageStart = date;
            }

            if (DateTime.TryParse(CommandXml.DocumentElement.GetAttribute("averageusageend"), out date))
            {
                averageUsageEnd = date;
            }

            if (filterXml != null)
            {
                itemClassXml = (XmlElement)filterXml.SelectSingleNode("./CATEGORY");
                attributeXml = (XmlElement)filterXml.SelectSingleNode("./ATTRIBUTE");
                inventoryClassXml = (XmlElement)filterXml.SelectSingleNode("./INVENTORYCLASS");

                if (itemClassXml != null)
                {
                    category = itemClassXml.GetAttribute("name").Split('|');
                    API.ItemClass ic = API.ItemClass.GetItemClassFromStrings(Company.CompanyId, LocationIdentifier, category);
                    if (ic != null)
                    {
                        itemClassId = ic.ItemClassId;
                    }
                }
                if (attributeXml != null)
                {
                    attributeName = attributeXml.GetAttribute("name");
                    attributeValue = attributeXml.GetAttribute("value");
                }
                if (inventoryClassXml != null)
                {
                    Guid tmp = Guid.Empty;
                    if (Guid.TryParse(inventoryClassXml.GetAttribute("inventoryclassid"), out tmp))
                    {
                        inventoryClassId = tmp;
                    }
                }
            }


            base.ResultsWriter.WriteStartElement("INVENTORY");

            //pull inventory data based on the optional filters...
            DataSet dsInventory = API.InventoryClass.SearchInventory(Company.CompanyId, LocationIdentifier, itemClassId,
                                                    attributeName, attributeName, averageUsageStart, averageUsageEnd,
                                                    includeItemPOSIds, includeInactive, inventoryClassId);

            DataView dvPosids;
            DataTable dtInventory = dsInventory.Tables[0];

			if (dtInventory.Rows.Count == 0)
			{
				Log.Logger.Publish(Log.LogLevel.Informational, "RequestInventory - No Results found. {0}", this.CommandXml.OuterXml);
			}

            foreach (DataRow dr in dtInventory.Rows)
            {
                ResultsWriter.WriteStartElement("INVENTORYCLASS");

                ResultsWriter.WriteAttributeString("id", dr["InventoryClassId"].ToString());
                ResultsWriter.WriteAttributeString("name", dr["Name"].ToString());
                ResultsWriter.WriteAttributeString("quantity", dr["Quantity"].ToString());
                ResultsWriter.WriteAttributeString("receiveunit", dr["ReceiveUnit"].ToString());
                ResultsWriter.WriteAttributeString("subratio", dr["SubRatio"].ToString());
                ResultsWriter.WriteAttributeString("subunit", dr["SubUnit"].ToString());
                ResultsWriter.WriteAttributeString("useratio", dr["UseRatio"].ToString());
                ResultsWriter.WriteAttributeString("useunit", dr["UseUnit"].ToString());
                ResultsWriter.WriteAttributeString("averageusage", dr["AverageUsage"].ToString());
                ResultsWriter.WriteAttributeString("productid", dr["ProductId"].ToString());

                if (includeItemPOSIds)
                {
                    dvPosids = dsInventory.Tables[1].DefaultView;
                    dvPosids.RowFilter = "InventoryClassId = '" + dr["InventoryClassId"].ToString() + "'";
                    foreach (DataRowView drv in dvPosids)
                    {
                        ResultsWriter.WriteStartElement("ITEM");
                        ResultsWriter.WriteAttributeString("posid", drv["POSID"].ToString());
                        ResultsWriter.WriteEndElement(); 
                    }
                }

                ResultsWriter.WriteEndElement(); 
            }

            ResultsWriter.WriteEndElement(); //end INVENTORY element
            ResultsWriter.Close();
        }
    }
}
