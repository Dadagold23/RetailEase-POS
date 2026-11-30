using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class PromotionItems
    {
        public PromotionItems()
        {
        }

        /// <summary>
        /// Collect the promotions for the location from the transaction table ConfigurationXml and add them a PromotionItem List
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public static List<PromotionItem> GetPromotionItems(string locationId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            List<PromotionItem> PromotionItemList = new List<PromotionItem>();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Configuration_GetPromotions", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    // add each promotion row to the list
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        PromotionItem promo = new PromotionItem();

                        promo.PromotionItemsXml = dr["Items"].ToString();
                        promo.PromotionName = dr["PromotionName"].ToString();
                        promo.PromotionFromDate = Convert.ToDateTime(dr["FromDate"]);
                        promo.PromotionToDate = Convert.ToDateTime(dr["ToDate"]);

                        PromotionItemList.Add(promo);
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return PromotionItemList;
        }
    }
}
