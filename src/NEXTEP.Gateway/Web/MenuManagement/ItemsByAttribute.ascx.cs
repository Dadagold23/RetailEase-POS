using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ItemsByAttribute : System.Web.UI.UserControl
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Binds the grid to all items in the current order process that match the passed in attributes element
        /// </summary>
        /// <param name="attributesNode"></param>
        public void ShowItemsForAttributes(XmlNodeList attributesList, string priceLevel, string itemtype, string sortAttribute = "", string itemClassId = "")
        {
            try
            {
                IList<string> itemClassIds = new List<string>();
                if (!string.IsNullOrWhiteSpace(itemClassId))
                {
                    itemClassIds.Add(itemClassId); 
                }
                DataTable dt = MenuGenie.RunMenuGenie(attributesList, priceLevel, sortAttribute, itemClassIds);

                DataView dv = dt.DefaultView;
                if (sortAttribute == "")
                {
                    dv.Sort = "ButtonText ASC";
                }
                else
                {
                    dv.Sort = "SortAttribute ASC";
                }


                dgItems.DataSource = dv;
                dgItems.DataBind();
            }

            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

    }
}