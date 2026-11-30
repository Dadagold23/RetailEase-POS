using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.Web.Script.Services;

using System.Collections.Generic;
using Telerik.Web.UI;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for AutoComplete
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    [ScriptService]
    public class AutoComplete : System.Web.Services.WebService
    {
        [System.Web.Services.WebMethod(true)]
        [System.Web.Script.Services.ScriptMethod]
        public string[] GetCompanies(string prefixText, int count)
        {
            if (HttpContext.Current.Session["CompanyId"] == null)
            {
                string[] none = new string[1];
                none[0] = "Disconnected";
                return none;
            }

            DataView dv = Common.API.Company.GetCompaniesDataSet().DefaultView;

            dv.RowFilter = "CompanyIdentifier = '" + prefixText.Replace("'", "''") + "'";
            dv.Sort = "Name ASC";

            if (dv.Count == 0)
            {
                dv.RowFilter = "Name like '%" + prefixText.Replace("'", "''") + "%' OR CompanyIdentifier like '" + prefixText.Replace("'", "''") + "%' OR Alias like '%" + prefixText.Replace("'", "''") + "%'";
                dv.Sort = "Name ASC";
            }
            else
            {
                //three digit code was exactly matched. keep this company only
            }

            int trueCount = count;
            if (dv.Count < count)
            {
                trueCount = dv.Count;
            }

            string[] results = new string[trueCount];
            for (int i = 0; i < trueCount; i++)
            {
                DataRowView dr = dv[i];
                results[i] = dr["Name"].ToString();
            }

            return results;

        }


        [WebMethod(true)]
        [System.Web.Script.Services.ScriptMethod]
        public RadComboBoxData GetInventoryClasses(RadComboBoxContext context)
        {
            string locationId = HttpContext.Current.Session["LocationId"].ToString();
            string companyId = HttpContext.Current.Session["CompanyId"].ToString();


            Locations loc = Locations.GetLocation(locationId);
            //string search = "%" + context
            int rows = context.NumberOfItems + 10;
            DataTable dt = InventoryClass.GetAllInventoryClasses(companyId, loc.LocationIdentifier, false, context.Text, rows, null);


            RadComboBoxData comboData = new RadComboBoxData();
            int itemOffset = context.NumberOfItems;
            int endOffset = Math.Min(itemOffset + 10, dt.Rows.Count);
            comboData.EndOfItems = rows > dt.Rows.Count; //no more when the number of rows returned is less than the numbe requested

            List<RadComboBoxItemData> result = new List<RadComboBoxItemData>(endOffset - itemOffset);

            for (int i = itemOffset; i < endOffset; i++)
            {
                RadComboBoxItemData itemData = new RadComboBoxItemData();
                itemData.Text = dt.Rows[i]["Name"].ToString();
                itemData.Value = dt.Rows[i]["InventoryClassId"].ToString();
                itemData.Attributes.Add("ProductId", dt.Rows[i]["ProductId"].ToString());
                result.Add(itemData);
            }

            comboData.Message = GetStatusMessage(endOffset, dt.Rows.Count);

            comboData.Items = result.ToArray();
            return comboData;
        }

        private static string GetStatusMessage(int offset, int total)
        {
            if (total <= 0)
                return "No matches";

            return "Inventory Classes";
            //return String.Format("Inventory Classes <b>1</b>-<b>{0}</b> out of <b>{1}</b>", offset, total);
        }
    }
}