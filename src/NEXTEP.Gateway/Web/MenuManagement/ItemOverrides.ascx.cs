using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Web.MenuManagement
{
	public partial class ItemOverrides : WebControls.BaseUserControl
	{
		protected void Page_Load(object sender, EventArgs e)
		{

           

        }

		protected void Page_PreRender(object sender, EventArgs e)
		{
            try
            {
                rgOverrides.MasterTableView.Columns[0].HeaderText = BasePage.RevenueCenterLabeltext;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            if (ItemIdentifier.Length > 0)
			{
				OrderProcess.OrderProcess op = CurrentMenuValues.CurrentOrderProcess;
				rgOverrides.DataSource = op.GetLocalOverridesForItem(ItemIdentifier);
				rgOverrides.DataBind();
			}
		}

		public string ItemIdentifier
		{
			get
			{
				if (ViewState["ItemIdentifier"] == null)
				{
					ViewState["ItemIdentifier"] = "";
				}

				return ViewState["ItemIdentifier"].ToString();
			}
			set
			{
				ViewState["ItemIdentifier"] = value;
			}
		}

		protected void rgOverrides_PreRender(object sender, EventArgs e)
		{

		}

		protected void rgOverrides_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
		{
			if (e.CommandName == "Revert")
			{


				//revert this local change
			}
		}
	}
}