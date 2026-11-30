using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Dapper;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{


    public class ItemRank
    {
        public void SaveItemRank()
        {
            IEnumerable<LocationsThatUsePopularity> locationsThatUsePopularity;

            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepSqlConnection().ConnectionString))
            {
                locationsThatUsePopularity = GetLocationsThatUsePopularity(myNextepDbConnection);
            }

            //build the item rank xml for each location
            locationsThatUsePopularity.ToList().ForEach(location =>
            {
                using (IDbConnection ordersDbConnection = new SqlConnection(Database.GetTransDBConnectionString(location.CompanyId.ToString())))
                {
                    IEnumerable<RankUpsellItemsByItemQty> rankedRankUpsellItemsByItemQty = RankUpsellItemsByItemQty(location.LocationId, ordersDbConnection);
                    if (rankedRankUpsellItemsByItemQty.Any())
                    {
                        XDocument itemRankXml = BuildXml(rankedRankUpsellItemsByItemQty, new XDocument(new XElement("ITEMRANK")));
                        SendSaveItemRankCommand(itemRankXml, location.CompanyIdentifier, location.LocationIdentifier);
                    }
                }
            });

        }

        private void SendSaveItemRankCommand(XDocument itemRankXml, string companyIdentifier, string locationIdentifier)
        {
            StringBuilder sb = new StringBuilder();
            using (XmlWriter writer = XmlWriter.Create(sb))
            {
                writer.WriteStartElement("SAVEITEMRANK");
                writer.WriteAttributeString("locationid", locationIdentifier);
                writer.WriteRaw(itemRankXml.ToString());
                writer.WriteEndElement();
            }
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(sb.ToString());
            LicensingUtility.SendCommand(companyIdentifier, locationIdentifier, doc.DocumentElement);
        }

        private XDocument BuildXml(IEnumerable<RankUpsellItemsByItemQty> rankedRankUpsellItemsByItemQty, XDocument xDocument)
        {
            string lastMenuTag = string.Empty;
            int rank = 1;

            rankedRankUpsellItemsByItemQty.ToList().ForEach(item =>
            {
                //menu ranks are grouped by tag
                if (lastMenuTag != item.MenuTag)
                {
                    rank = 1;
                    xDocument.Root.Add(new XElement("MENURANK"), new XAttribute("tag", item.MenuTag ?? ""));
                }

                xDocument.Root.Element("MENURANK").Add(new XElement("ITEM", new XAttribute("posid", item.ItemPOS), new XAttribute("rank", rank++)));
                lastMenuTag = item.MenuTag;
            });

            return xDocument;
        }

        private IEnumerable<LocationsThatUsePopularity> GetLocationsThatUsePopularity(IDbConnection myNextepDbConnection)
        {
            return myNextepDbConnection.Query<LocationsThatUsePopularity>("Location_GetLocationsThatUsePopularity");
        }

        private IEnumerable<RankUpsellItemsByItemQty> RankUpsellItemsByItemQty(Guid locationId, IDbConnection db)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@LocationId", locationId);
            return db.Query<RankUpsellItemsByItemQty>("Orders_RankUpsellItemsByItemQty", param, commandType: CommandType.StoredProcedure);
        }
    }

    internal class LocationsThatUsePopularity
    {
        public Guid LocationId { get; set; }
        public string LocationIdentifier { get; set; }
        public string Name { get; set; }
        public Guid CompanyId { get; set; }
        public string CompanyIdentifier { get; set; }
    }

    internal class RankUpsellItemsByItemQty
    {
        public string LocationNumber { get; set; }
        public string ItemPOS { get; set; }
        public int? TotalItemQuantity { get; set; }
        public string MenuTag { get; set; }
    }
}
