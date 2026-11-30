using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
	public partial class EditInventory : BasePage
	{
		private const string RECEIVE_INVENTORY_TABLE = "ReceiveInventoryTable";
	 
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
                txtEnd.SelectedDate = DateTime.Now.Date;
                txtStart.SelectedDate = DateTime.Now.Date.AddDays(-14);
			}
		}

		protected void btnReceiveInventory_Click(object sender, EventArgs e)
		{
			Response.Redirect("~/Web/InventoryManagement/ReceiveInventory.aspx");
		}


		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.InventoryManagement_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			if (rights == Common.Enumerations.PermissionRights.ReadOnly)
			{
				dgReceivedInventory2.Enabled = false;
			}
		}

		public new bool ShowCompanyTheme
		{
			get
			{
				if (Session["ShowCompanyTheme"] == null)
				{
					return false;
				}
				else
				{
					return (bool)(Session["ShowCompanyTheme"]);
				}
			}
			set
			{
				Session["ShowCompanyTheme"] = value;
			}
		}
		
		protected void dgReceivedInventory_ItemCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				switch (e.CommandName)
				{
					case "Edit":
						string[] vals = e.CommandArgument.ToString().Split('|');
						Response.Redirect("~/Web/InventoryManagement/ReceiveInventory.aspx?ReceivedInventoryId=" + vals[0] + "&AllowEdit=" + vals[1]);
						break;
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected void dgReceivedInventory2_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
            if (txtStart.SelectedDate != null && txtEnd.SelectedDate != null)
            {
                dgReceivedInventory2.DataSource = InventoryManager.GetReceivedInventories(CompanyId, base.CurrentLocation.LocationIdentifier, txtStart.SelectedDate.Value, txtEnd.SelectedDate.Value.Date.AddDays(1));
            }
		}

        protected void btnSearchHistory_Click(object sender, EventArgs e)
        {
            dgReceivedInventory2.Rebind();
        }
	}
}
