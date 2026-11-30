using System;
using System.Data;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Log;
using System.Web.UI;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public class GuestAccountAndLocal
    {
        public string AccountNumber { get; set; }
        public string GuestAccountLocalId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public partial class GuestAccountPrompt : WebControls.BaseUserControl
    {
        public event RadComboBoxSelectedIndexChangedEventHandler SelectedIndexChanged;

        public int LocalTypeId
        {
            get
            {
                if (ViewState["LocalTypeId"] == null)
                {
                    ViewState["LocalTypeId"] = 0;
                }

                return (int)ViewState["LocalTypeId"];
            }
            set
            {
                ViewState["LocalTypeId"] = value;
            }
        }

        public bool ShowAnonymousAccounts
        {
            get
            {
                if (ViewState["ShowAnonymousAccounts"] == null)
                {
                    ViewState["ShowAnonymousAccounts"] = false;
                }

                return (bool)ViewState["ShowAnonymousAccounts"];
            }
            set
            {
                ViewState["ShowAnonymousAccounts"] = value;
            }
        }

        public bool AutoPostBack
        {
            get
            {
                return cmbGuestAccount.AutoPostBack;
            }
            set
            {
                cmbGuestAccount.AutoPostBack = value;
            }
        }

        public GuestAccountAndLocal SelectedItem
        {
            get
            {
                if (string.IsNullOrWhiteSpace(cmbGuestAccount.SelectedValue))
                {
                    return null;
                }

                GuestAccountAndLocal account = new GuestAccountAndLocal
                {
                    AccountNumber = hdnAccountNumber.Value,
                    GuestAccountLocalId = hdnGuestAccountLocalId.Value,
                    Email = hdnEmail.Value,
                    Name = hdnName.Value,
                    FirstName = hdnFirstName.Value,
                    LastName = hdnLastName.Value
                };

                return account;
            }
        }

        public void ClearSelection()
        {
            cmbGuestAccount.ClearSelection();
            cmbGuestAccount.Text = string.Empty;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            cmbGuestAccount.SelectedIndexChanged += cmbGuestAccount_SelectedIndexChanged;
        }

        private void cmbGuestAccount_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            SelectedIndexChanged?.Invoke(this, e);
        }

        protected void cmbGuestAccount_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            try
            {
                DataTable data = GuestAccount.GetGuestAccountsByLocalTypeId(CurrentCompany.CompanyIdentifier, LocalTypeId, e.Text, ShowAnonymousAccounts);

                foreach (DataRow dataRow in data.Rows)
                {
                    RadComboBoxItem item = new RadComboBoxItem();
                    item.Text = dataRow["Name"].ToString() + "     " + dataRow["Email"].ToString() + "     " + dataRow["AccountNumber"].ToString();
                    item.Value = dataRow["AccountNumber"].ToString();
                    item.Attributes.Add("Name", dataRow["Name"].ToString());
                    item.Attributes.Add("FirstName", dataRow["FirstName"].ToString());
                    item.Attributes.Add("LastName", dataRow["LastName"].ToString());
                    item.Attributes.Add("AccountNumber", dataRow["AccountNumber"].ToString());
                    item.Attributes.Add("Email", dataRow["Email"].ToString());
                    item.Attributes.Add("GuestAccountLocalId", dataRow["GuestAccountLocalId"].ToString());

                    item.Attributes["Name"] = dataRow["Name"].ToString();

                    cmbGuestAccount.Items.Add(item);
                    item.DataBind();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}