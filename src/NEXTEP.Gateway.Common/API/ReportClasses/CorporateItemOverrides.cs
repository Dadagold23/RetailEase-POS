using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.OrderProcess.Item;

namespace NEXTEP.Gateway.Common.API.ReportClasses
{
    public class CorporateItemOverrides : ReportClass
    {
        private DataSet _diffsDataSet;

        public override ReportResults Init(SqlConnection sqlConnection, string[] prms)
        {
            string locationNumber = prms[0];
            string companyId = prms[1];

            _diffsDataSet = new DataSet();
            DataTable diffDataTable = new DataTable("CorporateItemOverrides");
            diffDataTable.Columns.Add("POSID");
            diffDataTable.Columns.Add("ButtonText");
            diffDataTable.Columns.Add("TabName");
            diffDataTable.Columns.Add("FieldName");
            diffDataTable.Columns.Add("OriginalValue");
            diffDataTable.Columns.Add("OverrideValue");
            _diffsDataSet.Tables.Add(diffDataTable);



            //Find differences between child an parent items within a menu
            FindDifferences(companyId, locationNumber);            

            ReportResults rs = new ReportResults
            {
                DataSetName = "OtherReports_CorporateItemOverrides",
                DataResults = _diffsDataSet
            };

            return rs;
        }

        private void FindDifferences(string companyId, string locationId)
        {
            Company comp = Company.GetCompanyFromCompanyIdentifier(companyId);
            Locations location = Locations.GetLocation(comp.CompanyId, locationId);
            string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(comp, location.LocationId);
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess(comp, new Guid(location.LocationId), locationMenuId, true, true);
            List<Item> items = orderProcess.GetItemsAsList(false);         
            foreach (Item item in items)
            {
                //build dataset from matching child\parent differences
                if (item.DifferencesExist())
                {
                    BuildDataset(item);
                }
            }
        }

        private void BuildDataset(Item item)
        {
            string buttonText = string.Empty;
            if(item.Texts.ContainsKey(Text.TextType.ButtonText) && item.Texts[Text.TextType.ButtonText].ContainsKey("English"))
            {
                buttonText = item.Texts[Text.TextType.ButtonText]["English"].ItemText;
            }

            List<Item.ThisVsParentDifferences> corporateItemDiffs = item.ParentDifferences();
            corporateItemDiffs.ForEach(x =>
            {
            _diffsDataSet.Tables["CorporateItemOverrides"].Rows.Add(
                item.POSId
                    , buttonText
                    , x.TabName
                    , x.FieldFriendlyName
                    , x.ParentValue
                    , x.ThisValue);
            });
        }
    }
}
