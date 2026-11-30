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
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.TrainingMaterials
{
	public partial class TrainingMaterials : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!Page.IsPostBack)
			{
			   Common.API.Users.SetLastModule(User.Identity.Name, "TrainingMaterials");
			   InitControls();
			}
		}

		public override bool AllowCompanyChange
		{
			get
			{
				return true;
			}
		}

		public override bool AllowLocationChange
		{
			get
			{
				return false;
			}
		}

		public override void CompanyChanged()
		{
			InitControls();
		}

		void InitControls()
		{
			DataTable dt;
			dt = Common.API.CompanyTrainingMaterials.GetTrainingMaterials(new Guid(base.CompanyId), null, false);
			rgMaterials.DataSource = dt;
			rgMaterials.DataBind();

		}

		protected void Grid_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.TrainingMaterials_Access; }
		}

		protected void btnBack_Click(object sender, EventArgs e)
		{
			Response.Redirect("../Support/Default.aspx?seq=" + (ViewState["seq"] ?? "").ToString() + "&cat=" + (ViewState["cat"] ?? "0").ToString());
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			
		}

		protected void rg_ItemDataBound(object sender, GridItemEventArgs e)
		{
			if (e.Item.ItemType == GridItemType.AlternatingItem || e.Item.ItemType == GridItemType.Item)
			{
				LinkButton lbViewItem = (LinkButton)e.Item.FindControl("lbViewItem");

				if (lbViewItem != null)
				{
					DataRowView drv = e.Item.DataItem as DataRowView;

					string movieDescription = drv["Description"].ToString();
					string movieFileName = drv["FileName"].ToString();

					lbViewItem.OnClientClick = "javascript:ShowTraining('" + movieFileName + "','" + movieDescription + "');return false;";
				}
			}
		}
	}
}
