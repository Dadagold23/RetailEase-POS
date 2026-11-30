using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class AddCompany : BaseCompanyMaintPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BindPasswordPolicies(Guid.Empty);
            stateDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            countryDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            productThemeDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!Page.IsPostBack)
            {
                // Select default country, state, and product theme in blank new Company form
                ddlCompanyCountry.SelectedValue = "US";
                ddlCompanyCountry.DataBind();

                ddlCompanyStateProvince.DataBind();
                ddlCompanyStateProvince.Items.Insert(0, new ListItem("Select a State or Province", "Select a State or Province"));
                ddlCompanyStateProvince.SelectedIndex = 0;

                ddlProductTheme.DataBind();
                ddlProductTheme.Items.Insert(0, new ListItem(""));
                ddlProductTheme.SelectedIndex = 0;
            }

            if (Request.QueryString["addtheme"] != null)
            {
                pnlComp.Visible = false;
            }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            if (rights != Common.Enumerations.PermissionRights.Full)
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                return Common.Enumerations.Permissions.CustomerMaintenance_CustomerManagement;
            }
        }

        protected override void DoCompanyTest()
        {
            
        }

        protected void btnCompanySave_Click(object sender, EventArgs e)
        {
            try
            {
                if (pnlComp.Visible)
                {
                    //check for invalid folder names
                    if (txtCompanyIdentifier.Text.Trim().ToUpper() == "CON")
                    {
                        AddNotificationError($"'{ txtCompanyIdentifier.Text.Trim().ToUpper() }' is not a valid customer identifier. Windows doesn't allow a folder to be created with that name. Pick a new customer identifier.");
                        return;
                    }


                    txtCompanyName.Text = txtCompanyName.Text.Trim();
                    txtCompanyIdentifier.Text = txtCompanyIdentifier.Text.Trim();
                    txtTheme.Text = txtTheme.Text.Trim();

                    if (Page.IsValid)
                    {
                        //create the company in mynextep
                        if (SaveCompany())
                        {
                            ShowSuccess("Company Was Created Successfully");
                        }
                    }
                }
                else
                {
                    if (SaveTheme())
                    {
                        ShowSuccess("Theme Was Created Successfully");
                    }
                }
            }
            catch (Exception ex)
            {
                AddNotificationError("unknown error returned from licensing. Please contact development");
                Common.API.Logger.Publish(ex);
            }
        }

        private void ShowSuccess(string msg)
        {
            AddNotificationMsg("Complete", msg);
            pnlEdit.Visible = false;
            pnlDone.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        protected bool SaveTheme()
        {
            if (txtTheme.Text.Length == 0)
            {
                return false;
            }

            string prodThemeName = ddlProductTheme.SelectedValue;

            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Attempting to create new theme: " + txtTheme.Text + ", for company: " + SelectedCompany.CompanyIdentifier);

            NEXTEP.Gateway.Common.API.Themes.AddThemeToCompany(SelectedCompany.CompanyId, txtTheme.Text, prodThemeName);

            //add the customer to licensing and create the db! call this through another program who has rights to do this sort of thing
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
            writer.WriteStartElement("CREATETHEME");
            writer.WriteAttributeString("product", ((int)Modules.GetDataBaseType(SelectedCompany.CompanyId)).ToString());
            writer.WriteAttributeString("useremail", CurrentUser.LoweredUserName);
            writer.WriteAttributeString("producttheme", prodThemeName);
            writer.WriteEndElement();
            writer.Close();

            if (string.IsNullOrEmpty(NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(SelectedCompany.CompanyIdentifier, string.Empty, txtTheme.Text, "CreateTheme", sb.ToString())))
            {
                AddNotificationError("Theme created in mynextep, but not in licensing. Please contact development");
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Theme created in mynextep but failed in licensing: " + txtTheme.Text);
                return false;
            }
            else
            {
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Created new theme: " + txtTheme.Text + ", for company: " + SelectedCompany.CompanyIdentifier);
                return true;
            }
        }

        protected bool SaveCompany()
        {
            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Attempting to create new company: " + txtCompanyIdentifier.Text);
            //save
            Company comp = new Company();
            comp.Name = txtCompanyName.Text.Trim();
            comp.CompanyIdentifier = txtCompanyIdentifier.Text;
            comp.AddressLine1 = txtCompanyAddressLine1.Text;
            comp.AddressLine2 = txtCompanyAddressLine2.Text;
            comp.City = txtCompanyCity.Text;
            comp.State = ddlCompanyStateProvince.SelectedValue;
            comp.PasswordPolicyId = new Guid(ddlPasswordPolicy.SelectedValue);
            comp.Country = ddlCompanyCountry.SelectedValue;
            comp.PostalCode = txtCompanyPostalCode.Text;
            comp.Phone = txtCompanyPhoneAreaCode.Text + txtCompanyPhonePrefix.Text + txtCompanyPhoneNumber.Text;
            comp.SupportState = SupportStateType.Active;

            // Check to see if they selected a valid state
            if (ddlCompanyStateProvince.SelectedValue == "Select a State or Province")
            {
                AddNotificationError("You must select a state");
                ddlCompanyStateProvince.Focus();
            }
            else
            {
                txtTheme.Text = txtTheme.Text.Replace(" ", "");

                if (comp.Create(txtTheme.Text))
                {
                    //add a couple required modules
                    Common.API.Modules mod = new Common.API.Modules();
                    mod.CompanyId = comp.CompanyId;
                    mod.Name = "DatabaseType";
                    mod.Setting = ddlProduct.SelectedValue;
                    mod.CompanyId = comp.CompanyId;
                    mod.Create();

                    // show the setting for new customers for reporting on tender start date
                    mod = new Common.API.Modules();
                    mod.CompanyId = comp.CompanyId;
                    mod.Name = "ReportingOnTenderDateStart";
                    mod.Setting = "2010-01-01";
                    mod.CompanyId = comp.CompanyId;
                    mod.Create();

                    mod = new Common.API.Modules();
                    mod.CompanyId = comp.CompanyId;
                    mod.Name = "TransactionDatabase";
                    mod.Setting = "Server=tcp:nextepsystems-prod-sql01.database.windows.net,1433;Initial Catalog=" + txtCompanyIdentifier.Text.ToLower() + "orders;Persist Security Info=False;User ID={Username};Password={Password};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                    mod.CompanyId = comp.CompanyId;
                    mod.Create();


                    //add the customer to licensing and create the db! call this through another program who has rights to do this sort of thing
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
                    writer.WriteStartElement("CREATECUSTOMER");
                    writer.WriteAttributeString("product", ddlProduct.SelectedValue);
                    writer.WriteAttributeString("customername", txtCompanyName.Text.Trim());
                    writer.WriteAttributeString("useremail", CurrentUser.LoweredUserName);
                    writer.WriteAttributeString("producttheme", ddlProductTheme.SelectedValue);
                    writer.WriteEndElement();
                    writer.Close();

                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Calling licensing to create new company: " + txtCompanyIdentifier.Text);
                    string result = string.Empty;
                    try
                    {
                        result = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(comp.CompanyIdentifier, string.Empty, txtTheme.Text, "CreateCustomer", sb.ToString());
                    }
                    catch (Exception ex2)
                    {
                        if (ex2.Message.Contains("operation has timed"))
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "When trying to create company: " + txtCompanyIdentifier.Text + ", licensing returned timeout. Assuming it worked");
                            result = "timeout";
                        }
                        else
                        {
                            Logger.Publish(ex2);
                        }
                    }

                    if (result != null)
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "When trying to create company: " + txtCompanyIdentifier.Text + ", licensing return result: " + result);
                    }

                    if (string.IsNullOrEmpty(result))
                    {
                        AddNotificationError("The new customer was created in mynextep but there was an error in licensing. Please contact development");
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Company created in mynextep but failed in licensing: " + txtCompanyIdentifier.Text);
                    }
                    else
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Company created: " + txtCompanyIdentifier.Text);
                        AddNotificationMsg(null, "Customer Created in mynextep");
                    }

                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "AddCompany.SaveCompany: Calling UniverseData.UpdateCompanyData for new Company " + txtCompanyIdentifier.Text + "[" + comp.CompanyId + "]");
                    System.Threading.Tasks.Task.Factory.StartNew(new Action(() =>
                    {
                        bool success = NEXTEP.Gateway.Common.API.Universe.UniverseData.UpdateCompanyData(comp.CompanyId, false, false);
                        if (success)
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "AddCompany.SaveCompany: Universal Dashboard data initialized for new Company: " + txtCompanyIdentifier.Text);
                        }
                        else
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "AddCompany.SaveCompany: An error occured while attempting to initialize Universal Dashboard data for new Company: " + txtCompanyIdentifier.Text);
                        }
                    }));

                    return true;
                }
                else
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Failed to create company: " + txtCompanyIdentifier.Text);
                    AddNotificationError("Unable to save customer, contact development if problem continues");
                }
            }
                
            return false;
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("default.aspx");
        }


        private void SendNewCustomerEmail(object state)
        {
            string email = NEXTEP.Gateway.Properties.Settings.Default.NEW_CUSTOMER_CREATED_TO;
            string subject = NEXTEP.Gateway.Properties.Settings.Default.NEW_CUSTOMER_CREATED_SUBJECT;
            string emailBody = (string)state;

            try
            {
                if (state != null)
                {
                    emailBody = (string)state;

                    Common.Utilities.Email.SendEmail(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail, email, subject, emailBody);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "SendNewCustomerEmail Failed");
                Logger.Publish(ex);
            }
        }

        private void BindPasswordPolicies(Guid companyId)
        {
            ddlPasswordPolicy.Items.Clear();
            ddlPasswordPolicy.DataSource = Company.GetPasswordPolicies(companyId, false);
            ddlPasswordPolicy.DataBind();
        }

    }
}