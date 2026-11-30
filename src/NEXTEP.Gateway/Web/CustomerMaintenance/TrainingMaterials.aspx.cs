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

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class TrainingMaterials : BaseCompanyMaintPage
	{

		protected void Page_Load(object sender, EventArgs e)
		{
            TrainingMaterialsDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            TrainingMaterialsDataSource.DataBind();

			if (!Page.IsPostBack)
			{

			}

		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			string test = Session["CustomerMaintenance_CompanyId"].ToString();
			ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
            TrainingMaterialsDataSource.FilterExpression = "Name Like '%" + ViewState["SearchFor"].ToString() + "%' OR Description Like '%" + ViewState["SearchFor"].ToString() + "%'";
			TrainingMaterialsDataSource.DataBind();
		}

		public void chkCompanyTrainingMaterials_Clicked(Object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			Company oCompany = Company.GetCompany(Session["CustomerMaintenance_CompanyId"].ToString());
			CheckBox oCheckBox = (CheckBox)sender;
			GridDataItem oRow = (GridDataItem)oCheckBox.NamingContainer;
			string companyName = oCompany.Name;
            string materialName = oRow.GetDataKeyValue("VideoGroupName").ToString();

            // We are troubleshooting an issue with the training materials not saving on single click.
            // This extra logging should help find what is going wrong.
            Log.Logger.Publish(Log.LogLevel.Informational, "TRAININGMATERIALS: " + companyName + ", " + materialName);

            CompanyTrainingMaterials oCompanyTrainingMaterials = new CompanyTrainingMaterials();
			bool materialToggled = oCompanyTrainingMaterials.ToggleCompanyTrainingMaterials(companyName, materialName);

			oCompanyTrainingMaterials.Dispose();

			if (materialToggled)
				dgCompanyTrainingMaterials2.DataBind();
		}

		protected void ReportsDataSource_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
		{
			if (ViewState["SearchFor"] != null)
                TrainingMaterialsDataSource.FilterExpression = "Name Like '%" + ViewState["SearchFor"].ToString() + "%' OR Description Like '%" + ViewState["SearchFor"].ToString() + "%'";
		}


		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			
		}

		protected void btnAllMaterial_Command(object sender, CommandEventArgs e)
		{
			if (IsReadOnly) return;

			bool AllorNone = e.CommandArgument.ToString() == "All";

			Company oCompany = Company.GetCompany(Session["CustomerMaintenance_CompanyId"].ToString());
			CompanyTrainingMaterials oCompanyTraningMaterials = new CompanyTrainingMaterials();
			bool trainingMaterialsToggled = oCompanyTraningMaterials.ToggleAllCompanyTrainingMaterials(oCompany.Name, AllorNone);
			oCompanyTraningMaterials.Dispose();
			if (trainingMaterialsToggled)
				dgCompanyTrainingMaterials2.DataBind();
		}
	}
}
