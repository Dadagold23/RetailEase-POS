using System;
using System.Data;
using System.Data.SqlClient;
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
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class Default : BaseCompanyMaintPage
    {
		protected void Page_Load(object sender, EventArgs e)
		{
            stateDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            countryDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            CompanyDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!Page.IsPostBack)
			{
				Common.API.Users.SetLastModule(User.Identity.Name, "CustomerMaintenance");
				HandlePanel(pnlList);
                //dgCompanies.Sort("Name", SortDirection.Ascending);           
                
                // Select default country and state in new form
                ddlCompanyCountry.SelectedValue = "US";
                ddlCompanyCountry.DataBind();

                ddlCompanyStateProvince.DataBind();
                ddlCompanyStateProvince.Items.Insert(0, new ListItem("Select a State or Province", "Select a State or Province"));
            }
			
			// Link the Key Press and Key up events to the java script
			txtCompanyPhoneAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
			txtCompanyPhoneAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtCompanyPhonePrefix.Attributes.Add("onKeyPress", "NumericOnly()");
			txtCompanyPhonePrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");


			// Link the Key Press and Key up events to the java script
			txtCompanyPhoneNumber.Attributes.Add("onKeyPress", "NumericOnly()");
			txtCompanyPhoneNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");

            
		}

		protected override void DoCompanyTest()
		{
			//always pass.
		}

        
		protected void HandlePanel(Panel showPanel)
		{
			pnlEdit.Visible = false;
			pnlList.Visible = false;
			showPanel.Visible = true;
		}

        //load the form in edit more. the add no longer happens here
        protected void LoadForm()
        {
            Company comp = new Company(ViewState["companyId"].ToString());
            BindPasswordPolicies(new Guid(comp.CompanyId));
            lblTitle.Text = "Edit " + comp.Name;
            txtCompanyName.Text = comp.Name;
            txtCompanyIdentifier.Text = comp.CompanyIdentifier;
            txtCompanyAddressLine1.Text = comp.AddressLine1;
            txtCompanyAddressLine2.Text = comp.AddressLine2;
            txtCompanyCity.Text = comp.City;
            ddlPasswordPolicy.DataBind();
            ddlPasswordPolicy.Enabled = CurrentUser.IsSuperUser;
            ddlPasswordPolicy.SelectedValue = comp.PasswordPolicyId.ToString();

            ddlCompanyCountry.SelectedValue = comp.Country;
            ddlCompanyCountry.DataBind();
            ddlCompanyStateProvince.DataBind();

            txtCompanyAlias.Enabled = true;
            btnAddAlias.Enabled = true;
            AliasRadGrid.Visible = true;

            PopulateCurrentAliases();
            PopulateCurrentEmailDomains();

            ListItem stateProvince = ddlCompanyStateProvince.Items.FindByValue(comp.State);
            if (stateProvince != null)
                ddlCompanyStateProvince.SelectedValue = stateProvince.Value;
            txtCompanyPostalCode.Text = comp.PostalCode;

            // Parse out the phone number parts if there is enough data
            if (comp.Phone.Length >= 3)
            {
                txtCompanyPhoneAreaCode.Text = comp.Phone.Substring(0, 3);
            }
            else
            {
                txtCompanyPhoneAreaCode.Text = string.Empty;
            }

            if (comp.Phone.Length >= 6)
            {
                txtCompanyPhonePrefix.Text = comp.Phone.Substring(3, 3);
            }
            else
            {
                txtCompanyPhonePrefix.Text = string.Empty;
            }

            if (comp.Phone.Length >= 10)
            {
                txtCompanyPhoneNumber.Text = comp.Phone.Substring(6);
            }
            else
            {
                txtCompanyPhoneNumber.Text = string.Empty;
            }

            ddlSupportState.SelectedValue = comp.SupportState.ToString();

            ViewState["SupportHold"] = (comp.SupportState != SupportStateType.Active).ToString();

            comp.Dispose();
        }

		protected void SaveCompany()
		{
			if (IsReadOnly) return;

            //check for invalid folder names
            if (txtCompanyIdentifier.Text.Trim().ToUpper() == "CON")
            {
                AddNotificationError($"'{ txtCompanyIdentifier.Text.Trim().ToUpper() }' is not a valid customer identifier. Windows doesn't allow a folder to be created with that name. Pick a new customer identifier.");
                return;
            }

            //save
            Company comp = new Company();
			comp.Name = txtCompanyName.Text;
			comp.CompanyIdentifier = txtCompanyIdentifier.Text;
			comp.AddressLine1 = txtCompanyAddressLine1.Text;
			comp.AddressLine2 = txtCompanyAddressLine2.Text;
			comp.City = txtCompanyCity.Text;
            comp.State = ddlCompanyStateProvince.SelectedValue;

            Company oldComp = new Company(ViewState["companyId"].ToString());
                
            if (CurrentUser.IsSuperUser)
            {
                comp.PasswordPolicyId = new Guid(ddlPasswordPolicy.SelectedValue);
            }
            else
            {
                //only super user can change! always use prior value if no super user permission
                comp.PasswordPolicyId = oldComp.PasswordPolicyId;
            }

            comp.ExternalId = oldComp.ExternalId;

            comp.Country = ddlCompanyCountry.SelectedValue;
            comp.PostalCode = txtCompanyPostalCode.Text;
			comp.Phone = txtCompanyPhoneAreaCode.Text + txtCompanyPhonePrefix.Text + txtCompanyPhoneNumber.Text;
			comp.SupportState = (SupportStateType)Enum.Parse(typeof(SupportStateType), ddlSupportState.SelectedValue);

            // Check to see if they selected a valid state
            if (ddlCompanyStateProvince.SelectedValue == "Select a State or Province")
            {
                lblTitle.Text = "You must select a state.";
                ddlCompanyStateProvince.Focus();
            }
            else
            {
                comp.CompanyId = ViewState["companyId"].ToString();
                switch (comp.Update())
                {
                    case 0:
                        UpdateLocationsOnSupportHold(comp);
                        dgCompanies.DataBind();
                        HandlePanel(pnlList);


                        UpdateLicenseAdmin(comp);
                        break;
                    case 1:
                        break;
                }
            }

			comp.Dispose();            
		}

        /// <summary>
        /// send archive message to license admin to update the archive state in license admin
        /// </summary>
        /// <param name="comp"></param>
        private void UpdateLicenseAdmin(Company comp)
        {
            //add the customer to licensing and create the db! call this through another program who has rights to do this sort of thing
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
            writer.WriteStartElement("UPDATECUSTOMER");
            writer.WriteAttributeString("customercode", comp.CompanyIdentifier);
            writer.WriteAttributeString("isarchived", (comp.SupportState == SupportStateType.Archive).ToString());
            writer.WriteAttributeString("useremail", CurrentUser.LoweredUserName);
            writer.WriteEndElement();
            writer.Close();

            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Calling licensing to create new company: " + txtCompanyIdentifier.Text);
            string result = string.Empty;
            try
            {
                result = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(comp.CompanyIdentifier, string.Empty, string.Empty, "UpdateCustomer", sb.ToString(), true);
            }
            catch (Exception ex2)
            {
                if (ex2.Message.Contains("operation has timed"))
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "When trying to update company: " + txtCompanyIdentifier.Text + ", licensing returned timeout. Assuming it worked");
                    result = "timeout";
                }
                else
                {
                    Logger.Publish(ex2);
                }
            }
        }

	  
		private void UpdateLocationsOnSupportHold(Company comp)
		{
			if (IsReadOnly) return;

			//if was on support hold but it now active OR is on support hold then send message to all locations
			if ((ViewState["SupportHold"] != null && bool.Parse(ViewState["SupportHold"].ToString()) && comp.SupportState == SupportStateType.Active) 
					|| comp.SupportState != SupportStateType.Active)
			{
				//support hold setting changed. update locations
				DataSet ds = Common.API.Locations.GetAllLocations(comp.CompanyId, true);

				foreach(DataRow dr in ds.Tables[0].Rows)
				{
					Common.API.Locations loc = new Common.API.Locations();
					loc.PopulateFromDataRow(dr);
                    loc.SendSaveLocationCommand(comp.CompanyIdentifier);
				}
			}
		}

		protected void btnAddCompany_Click(object sender, EventArgs e)
		{
            Response.Redirect("AddCompany.aspx");
		}

        protected void btnAddCompanyTheme_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddCompany.aspx?addtheme=true");
        }

		protected void btnCancel_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlList);
		}

		protected void btnCompanySave_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			if (Page.IsValid)
			{
				SaveCompany();
			}
            if (txtCompanyAlias.Text != String.Empty)
            {
                CompanyAlias ca = new CompanyAlias();
                string companyId = ViewState["companyId"].ToString();
                ca.AddAlias(new Guid(companyId), txtCompanyAlias.Text);
                txtCompanyAlias.Text = String.Empty;
            }
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			CompanyDataSource.FilterExpression = GetSearchFilter();
			CompanyDataSource.DataBind();
		}

		protected void CompanyDataSource_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
		{
			CompanyDataSource.FilterExpression = GetSearchFilter();
		}

		private string GetSearchFilter()
		{

			string searchFilter = txtSearch.Text.Replace("'", "''");
			string filterString = "(Name Like '%" + searchFilter + "%' OR CompanyIdentifier Like '%" + searchFilter + "%')";
            //string filterString = "(Name Like '%" + searchFilter + "%' OR CompanyIdentifier Like '%" + searchFilter + "%' OR Alias Like '%" + searchFilter + "%')";
			switch (ddlSearchFilter.SelectedIndex)
			{
				case 0:
					filterString = filterString + " AND IsApproved = 1 AND IsArchived = 0";
					break;
				case 1:
					filterString = filterString + " AND IsApproved = 1 AND IsSupportHold = 1  AND IsArchived = 0";
					break;
				case 2:
					filterString = filterString + " AND IsArchived = 1";
					break;
			}


            switch (ddlProduct.SelectedIndex)
            {
                case 0: //nothing to add
                    break;
                case 1: //foundation
                    filterString = filterString + " AND DatabaseType = '0'";
                    break;
                case 2://deli 1-2-3
                    filterString = filterString + " AND DatabaseType = '1'";
                    break;
            }

			return filterString;
		}
		protected void dgCompanies_RowCommand(object sender, GridCommandEventArgs e)
		{
			switch (e.CommandName)
			{
				case "SelectCompany":
					Session["CustomerMaintenance_CompanyId"] = e.CommandArgument.ToString();                    
					Response.Redirect("~/Web/CustomerMaintenance/Menu.aspx");
					break;
				case "EditCompany":
					this.ViewState["companyId"] = e.CommandArgument.ToString();
                    Session["CustomerMaintenance_CompanyId"] = e.CommandArgument.ToString();
                    LoadForm();
					HandlePanel(pnlEdit);
					break;
			}
		}


		/// <summary>
		/// This will convert the string phone number into a numeric value
		/// and format it correctly (###) ###-#####
		/// </summary>
		/// <param name="sender">The grid object</param>
		/// <param name="e">The event arguments</param>
		protected void OnRowDataBound(object sender, EventArgs e)
		{
			GridViewRowEventArgs ea = e as GridViewRowEventArgs;

			if (ea.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView drv = ea.Row.DataItem as DataRowView;
				
				Object ob = drv["Phone"];
			
				if (!Convert.IsDBNull(ob))
				{
					Int64 iParsedValue = 0;
					if (Int64.TryParse(ob.ToString(), out iParsedValue))
					{

						TableCell cell = ea.Row.Cells[4];
						cell.Text = String.Format(System.Globalization.CultureInfo.CurrentCulture,
						   "{0:(###) ###-####}", new object[] { iParsedValue });
					}
				}
			}

		}
        
		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
            //can only add a customer if the specific right is granted, also can only change if those rights are granted
            bool managementRight = (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_CustomerManagement) == Common.Enumerations.PermissionRights.Full);
            btnAddCompany.Visible = managementRight;
            txtCompanyName.Enabled = managementRight;
            txtCompanyIdentifier.Enabled = managementRight;
            btnAddCompanyTheme.Visible = managementRight;

			btnCompanySave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);

            bool passwordRights = (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_PasswordPolicy) != Common.Enumerations.PermissionRights.None);
            btnPasswordPolicy.Visible = passwordRights;
		}

		protected void dgCompanies_ItemDataBound(object sender, GridItemEventArgs e)
		{
            try
            {
                if (e.Item is GridDataItem)
                {
                    GridDataItem dataItem = (GridDataItem)e.Item;
                    Int64 iParsedValue = 0;
                    if (Int64.TryParse(dataItem["PHONE"].Text.ToString(), out iParsedValue))
                    {
                        dataItem["PHONE"].Text = String.Format(System.Globalization.CultureInfo.CurrentCulture,
                               "{0:(###) ###-####}", new object[] { iParsedValue });
                    }
                }
            }
            catch (Exception ex)
            {
                string x = ex.Message;
            }
		}

        protected void dgAliases_RowCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Sort":
                    case "Page":
                        PopulateCurrentAliases();
                        break;
                    case "DeleteAlias":
                        CompanyAlias ca = new CompanyAlias();
                        this.ViewState["Alias"] = e.CommandArgument.ToString();
                        ca.DeleteAlias(new Guid(this.ViewState["companyId"].ToString()), this.ViewState["Alias"].ToString());
                        PopulateCurrentAliases();
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
        protected void btnAddAlias_Click(object sender, ImageClickEventArgs e)
        {
            CompanyAlias ca = new CompanyAlias();
            string companyId = ViewState["companyId"].ToString();
            ca.AddAlias(new Guid(companyId), txtCompanyAlias.Text);
            txtCompanyAlias.Text = String.Empty;
            PopulateCurrentAliases();
        }

        protected void PopulateCurrentAliases()
        {
            CompanyAlias ca = new CompanyAlias();
            DataSet ds = new DataSet();
            ds = ca.Aliases(new Guid(ViewState["companyId"].ToString()));
            AliasRadGrid.DataSource = ds;
            AliasRadGrid.DataBind();
        }

        protected void PopulateCurrentEmailDomains()
        {
            CompanyEmailDomains ed = new CompanyEmailDomains();
            DataSet ds = new DataSet();
            ds = ed.EmailDomains(new Guid(ViewState["companyId"].ToString()));
            rgDomains.DataSource = ds;
            rgDomains.DataBind();
        }

        protected void rgDomains_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Sort":
                    case "Page":
                        PopulateCurrentEmailDomains();
                        break;
                    case "DeleteDomain":
                        CompanyEmailDomains ed = new CompanyEmailDomains();
                        this.ViewState["EmailDomain"] = e.CommandArgument.ToString();
                        ed.DeleteDomain(new Guid(this.ViewState["companyId"].ToString()), this.ViewState["EmailDomain"].ToString(), CurrentUser.UserId);
                        PopulateCurrentEmailDomains();
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void rgDomains_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }

        protected void btnAddDomain_Click(object sender, EventArgs e)
        {
            CompanyEmailDomains ed = new CompanyEmailDomains();
            string companyId = ViewState["companyId"].ToString();
            ed.AddDomain(new Guid(companyId), txtEmailDomain.Text, CurrentUser.UserId);
            txtEmailDomain.Text = String.Empty;
            PopulateCurrentEmailDomains();
        }

        private void BindPasswordPolicies(Guid companyId)
        {
            ddlPasswordPolicy.Items.Clear();
            ddlPasswordPolicy.DataSource = Company.GetPasswordPolicies(companyId, false);
            ddlPasswordPolicy.DataBind();
        }
    }    
}
