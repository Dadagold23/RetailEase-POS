using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class PasswordPolicyEdit : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new EventHandler(PasswordPolicyEdit_DataBinding);
            base.OnInit(e);
        }

        private void PasswordPolicyEdit_DataBinding(object sender, EventArgs e)
        {
            ddlPasswordProvider.Items.Clear();
            ddlPasswordProvider.DataTextField = "Name";
            ddlPasswordProvider.DataValueField = "PasswordProviderId";
            DataTable dt = Common.Provider.PasswordPolicy.GetAllPasswordProviders();
            ddlPasswordProvider.DataSource = dt;
            ddlPasswordProvider.DataBind();

            foreach(DataRow dr in dt.Rows)
            {
                if (dr["Type"].ToString() == "0")
                {
                    ViewState[dr["PasswordProviderId"].ToString()] = "true";
                }
            }

            object passwordPolicyId = DataBinder.Eval(DataItem, "PasswordPolicyId");
            object name = DataBinder.Eval(DataItem, "Name");
            object minLength = DataBinder.Eval(DataItem, "MinLength");
            object uniqueHistory = DataBinder.Eval(DataItem, "UniqueHistory");
            object expiration = DataBinder.Eval(DataItem, "Expiration");
            object regex = DataBinder.Eval(DataItem, "Regex");
            object sessionTimeOut = DataBinder.Eval(DataItem, "SessionTimeOut");
            object maxAttempts = DataBinder.Eval(DataItem, "MaxAttempts");
            object lockOutDuration = DataBinder.Eval(DataItem, "LockOutDuration");
            object regexMessage = DataBinder.Eval(DataItem, "RegexMessage");
            object isDefault = DataBinder.Eval(DataItem, "IsDefault");
            object passwordProviderId = DataBinder.Eval(DataItem, "PasswordProviderId");

            if (name != DBNull.Value)
            {
                txtName.Text= name.ToString();
            }

            if (minLength != DBNull.Value)
            {
                txtMinLength.Text = minLength.ToString();
            }
            else
            {
                txtMinLength.Text = "7";
            }

            if (uniqueHistory != DBNull.Value)
            {
                txtUniqueHistory.Text = uniqueHistory.ToString();
            }
            else
            {
                txtUniqueHistory.Text = "0";
            }
            
            if (expiration != DBNull.Value)
            {
                txtExpiration.Text = expiration.ToString();
            }
            else
            {
                txtExpiration.Text = "10000";
            }
            
            if (regex != DBNull.Value)
            {
                txtRegex.Text = regex.ToString();
            }
            if (sessionTimeOut != DBNull.Value)
            {
                txtSessionTimeout.Text = sessionTimeOut.ToString();
            }
            else
            {
                txtSessionTimeout.Text = "20";
            }

            if (maxAttempts != DBNull.Value)
            {
                txtMaxAttempts.Text = maxAttempts.ToString();
            }
            else
            {
                txtMaxAttempts.Text = "3";
            }

            if (lockOutDuration != DBNull.Value)
            {
                txtLockOutDuration.Text = lockOutDuration.ToString();
            }
            else
            {
                txtLockOutDuration.Text = "10";
            }

            if (regexMessage != DBNull.Value)
            {
                txtRegexMessage.Text = regexMessage.ToString();
            }

            if (isDefault != DBNull.Value)
            {
                ViewState["isdefault"] = isDefault.ToString().ToLower();
            }
            else
            {
                ViewState["isdefault"] = "false";
            }


            if (passwordProviderId != DBNull.Value)
            {
                ddlPasswordProvider.SelectedValue = passwordProviderId.ToString();
            }

            if (passwordPolicyId != DBNull.Value)
            {
                ViewState["PasswordPolicyId"] = Guid.Parse(passwordPolicyId.ToString());
                btnSave.CommandName = "Update";
            }
            else
            {
                btnSave.CommandName = "PerformInsert";
            }

            ShowHidePasswordSettings();

            btnSave.Visible = (Common.API.Users.GetCurrentLoggedInUser().GetRights(Common.Enumerations.Permissions.CustomerMaintenance_PasswordPolicy) == Common.Enumerations.PermissionRights.Full);
        }

        public Guid PasswordPolicyId
        {
            get
            {
                return Guid.Parse(ViewState["PasswordPolicyId"].ToString());
            }
        }

        private object _dataItem = null;
        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }

        public string Name
        {
            get
            {
                return txtName.Text;
            }
        }

        public int PasswordProviderId
        {
            get
            {
                return int.Parse(ddlPasswordProvider.SelectedValue);
            }
        }

        public int MinLength
        {
            get
            {
                if (txtMinLength.Value != null)
                {
                    return (int)txtMinLength.Value.Value;
                }
                return 7;
            }
        }

        public int UniqueHistory
        {
            get
            {
                if (txtUniqueHistory.Value != null)
                {
                    return (int)txtUniqueHistory.Value.Value;
                }
                return 0;
            }
        }

        public int Expiration
        {
            get
            {
                if (txtExpiration.Value != null)
                {
                    return (int)txtExpiration.Value.Value;
                }
                return 100000;
            }
        }

        public string Regex
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(txtRegex.Text))
                {
                    return txtRegex.Text;
                }

                return null;
            }
        }

        public int SessionTimeOut
        {
            get
            {
                if (txtSessionTimeout.Value != null)
                {
                    return (int)txtSessionTimeout.Value.Value;
                }
                return 20;
            }
        }

        public int MaxAttempts
        {
            get
            {
                if (txtMaxAttempts.Value != null)
                {
                    return (int)txtMaxAttempts.Value.Value;
                }
                return 3;
            }
        }

        public int LockOutDuration
        {
            get
            {
                if (txtLockOutDuration.Value != null)
                {
                    return (int)txtLockOutDuration.Value.Value;
                }
                return 10;
            }
        }


        public string RegexMessage
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(txtRegexMessage.Text))
                {
                    return txtRegexMessage.Text;
                }

                return null;
            }
        }

        public bool IsDefault { get { return ViewState["isdefault"].ToString() == "true"; } }

        /// <summary>
        /// returns non empty if there is a validation error with the entry controls
        /// </summary>
        public string GetValidationError()
        {
            if (Page.IsValid)
            {
                //TODO: any validation here?
            }
            else
            {
                return "invalid";
            }


            return string.Empty;
        }

        protected void ddlPasswordProvider_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowHidePasswordSettings();
        }

        private void ShowHidePasswordSettings()
        {
            string id = ddlPasswordProvider.SelectedValue;

            if (ViewState[id] != null && ViewState[id].ToString() == "true")
            {
                passwordSettings.Visible = true;
            }
            else
            {
                passwordSettings.Visible = false;
            }
        }

    }
}