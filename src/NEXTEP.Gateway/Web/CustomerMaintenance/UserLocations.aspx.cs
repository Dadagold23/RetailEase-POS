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
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Linq;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class UserLocations : BaseCompanyMaintPage
	{
       
        protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (GetCompanyId() == null)
				{
					Response.Redirect("~/Web/CustomerMaintenance/Default.aspx");
				}
				if (!Page.IsPostBack)
				{
					Session["UserLocations_AvailableLocations"] = null;
					Common.API.Users user = new Common.API.Users(Session["CustomerMaintenance_UserName"].ToString());
					base.MasterPage.SetCurrentSiteMapNodeTitle($"{RevenueCenterLabeltext}s for " + user.FirstName + " " + user.LastName);

                    user.Dispose();
					BindUserLocations();
                    BindCompanyDropDown();
                }                
            }
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private string GetCompanyId()
		{
			bool fullUserSearch = false;
			string companyId = string.Empty;
			if (Session["FullUserSearch"] != null)
			{
				fullUserSearch = (bool)Session["FullUserSearch"];
			}
			if (!fullUserSearch)
			{
				companyId = Session["CustomerMaintenance_CompanyId"].ToString();
			}
			else
			{
				if (Session["FullUserSearchSelectedUser"] != null)
				{
					NEXTEP.Gateway.Common.API.Users user =  (NEXTEP.Gateway.Common.API.Users)Session["FullUserSearchSelectedUser"];
					companyId = user.CompanyId;
				}
			}
			return companyId;
		}

		private DataTable AvailableLocations
		{
			get
			{
				if (Session["UserLocations_AvailableLocations"] == null)
				{
					DataSet ds = Common.API.UserLocations.GetAllAvailalbeLocationsAndGroupsForUserSecurity(new Guid(Session["CustomerMaintenance_UserId"].ToString()));
					Session["UserLocations_AvailableLocations"] = ds.Tables[0];
				}

				return (DataTable)Session["UserLocations_AvailableLocations"];
			}
		}
        private void BindUserLocations()
		{

            DataView dv = AvailableLocations.DefaultView;

			string filter = "";
			string sortInfo = "Type ASC,Name ASC";

			if (ViewState["SearchFor"] != null)
			{
				filter = "(Name Like '%" + ViewState["SearchFor"].ToString() + "%' OR LocationIdentifier Like '%" + ViewState["SearchFor"].ToString() + "%') ";
			}

			if ((ViewState["SortExpression"] != null) && (ViewState["SortDirection"] != null))
			{
				sortInfo = ViewState["SortExpression"].ToString() + " " + ViewState["SortDirection"].ToString();
				sortInfo = sortInfo.Replace("Ascending", "ASC");
				sortInfo = sortInfo.Replace("Descending", "DESC");
			}

			dv.RowFilter = filter;
			dv.Sort = sortInfo;

			dgUserLocations2.DataSource = dv;
			dgUserLocations2.DataBind();
        }

        private void BindCompanyDropDown()
        {
            ddlCompanies.DataSource = Company.GetAllCompanies();
            ddlCompanies.DataValueField = "CompanyId"; 
            ddlCompanies.DataTextField = "Name"; 
            ddlCompanies.DataBind();

            ddlCompanies.Items.Insert(0, "Select A Company");
            ddlLocations.Items.Insert(0, "Select A Company First");
        }

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			try
			{
				ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");

				BindUserLocations();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		
        protected void ddl_UpdateLocation(object sender, EventArgs e)
        {
            try
            {
                Company comp = Company.GetCompany(ddlCompanies.SelectedValue);
                ddlLocations.DataSource = Common.API.Locations.GetAllLocationsForCompany(comp).OrderBy(o=>o.Name);
                ddlLocations.DataValueField = "LocationId"; 
                ddlLocations.DataTextField = "Name"; 
                ddlLocations.DataBind();
            }
            catch
            {
                ddlLocations.Items.Clear();
                ddlLocations.Items.Insert(0, "Select A Company First");
            }

            
        }

        protected void chkUserLocation_Clicked(Object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			CheckBox oCheckBox = (CheckBox)sender;
			GridDataItem row = (GridDataItem)oCheckBox.NamingContainer;

			foreach (DataRow x in AvailableLocations.Rows)
			{
                if (x["Id"].ToString() == row.GetDataKeyValue("Id").ToString())
				{
					x["IsAuthorized"] = oCheckBox.Checked;
					break;
				}
			}
		}

		protected void dgUserLocations_RowDataBound(object sender, GridItemEventArgs e)
		{
			if (e.Item is GridDataItem)
			{
				GridDataItem dataItem = (GridDataItem)e.Item;
				WebControls.PreviewLocationGroupLocationsPopUp lnkPopup = (WebControls.PreviewLocationGroupLocationsPopUp)dataItem["Name"].FindControl("lnkPopup");
				string rowId = dataItem["Id"].Text;
				string rowType = dataItem["Type"].Text;
				if (rowType == "Group")
				{
					lnkPopup.LocationGroupId = rowId;
				}

				Int64 iParsedValue = 0;
				if (Int64.TryParse(dataItem["Phone"].Text.ToString(), out iParsedValue))
				{
					dataItem["Phone"].Text = String.Format(System.Globalization.CultureInfo.CurrentCulture,
						   "{0:(###) ###-####}", new object[] { iParsedValue });
				}
			}
		}

		protected void btnOK_Click(object sender, EventArgs e)
		{
			try
			{
				if (IsReadOnly) return;

				//build a list of all selected locations...
				DataTable selectedLocations = new DataTable();
				selectedLocations.Columns.Add("ID", typeof(string));
				selectedLocations.Columns.Add("State", typeof(string));

				DataTable locations = AvailableLocations;
				foreach (DataRow dr in locations.Rows)
				{
					if (Convert.ToBoolean(dr["IsAuthorized"]))
					{
						string id = dr["Id"].ToString();
						string rowType = (dr["Type"].ToString() == "Location") ? "0" : "1";
						selectedLocations.Rows.Add(id, rowType);
					}
				}

				//the save will return a result set of users that need to be emailed that there is a new pending approval for them
				//this result set will only be returned if rights to locations (locaion groups) have been added to the user 
				Common.API.UserLocations.SaveUserLocations(new Guid(Session["CustomerMaintenance_UserId"].ToString()), selectedLocations);

				Session["UserLocations_AvailableLocations"] = null;
				Response.Redirect("~/web/CustomerMaintenance/Users.aspx");
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ddlLocations.SelectedValue.Contains("Select"))
            {
                Common.API.Locations location = Common.API.Locations.GetLocation(ddlLocations.SelectedValue);               
                DataTable dt = (DataTable)Session["UserLocations_AvailableLocations"];
                Guid id;
                Guid.TryParse(location.LocationId, out id);
                bool exists = dt.AsEnumerable().Where(c => c.Field<Guid>("Id").Equals(id)).Count() > 0;
                if (!exists)
                {
                    DataRow dr = dt.NewRow();
                    dr["Id"] = location.LocationId;
                    dr["Name"] = location.Name;
                    dr["LocationIdentifier"] = location.LocationIdentifier;
                    dr["City"] = location.City;
                    dr["State"] = location.State;
                    dr["phone"] = location.Phone;
                    dr["type"] = location.GetType();
                    dr["CompanyId"] = location.CompanyId;
                    dr["IsAuthorized"] = true;
                    dr["AuthorizationStatus"] = "";
                    dr["Type"] = "Location";
                    dt.Rows.Add(dr);
                    Session["UserLocations_AvailableLocations"] = dt;
                    BindUserLocations();
                }
            }
        }
        
        protected void btnCancel_Click(object sender, EventArgs e)
		{
		   Session["UserLocations_AvailableLocations"] = null;
		   Response.Redirect("~/web/CustomerMaintenance/Users.aspx");
		}
		
		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnOk.Visible = (rights == Common.Enumerations.PermissionRights.Full);
		}

		protected void dgUserLocations2_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
		{

		}

		protected void dgUserLocations2_SortCommand(object sender, GridSortCommandEventArgs e)
		{
			ViewState["SortExpression"] = e.SortExpression.ToString();
			ViewState["SortDirection"] = e.NewSortOrder.ToString();

			try
			{
				BindUserLocations();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
	}
}
