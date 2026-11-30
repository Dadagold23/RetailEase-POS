using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Collections;

namespace NEXTEP.Gateway.Web.CustomerManagement
{
    public partial class Merge : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles cp = new NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles();

            Guid mergeFromCustomerId = new Guid(Request.QueryString["customerId1"].ToString());
            Guid mergeToCustomerId = new Guid(Request.QueryString["customerId2"].ToString());

            Common.OldCustomerProfiles.Customer customerMergeFrom = cp.GetCustomer(mergeFromCustomerId);
            Common.OldCustomerProfiles.Customer customerMergeTo = cp.GetCustomer(mergeToCustomerId);

            SetRadioButtonValues(uxFromLastName, uxToLastName, customerMergeFrom.LastName, customerMergeTo.LastName);
            SetRadioButtonValues(uxFromFirstName, uxToFirstName, customerMergeFrom.FirstName, customerMergeTo.FirstName);
            SetRadioButtonValues(uxFromAddressLine1, uxToAddressLine1, customerMergeFrom.Address1, customerMergeTo.Address1);
            SetRadioButtonValues(uxFromAddressLine2, uxToAddressLine2, customerMergeFrom.Address2, customerMergeTo.Address2);
            SetRadioButtonValues(uxFromCity, uxToCity, customerMergeFrom.City, customerMergeTo.City);
            SetRadioButtonValues(uxFromState, uxToState, customerMergeFrom.State, customerMergeTo.State);
            SetRadioButtonValues(uxFromZip, uxToZip, customerMergeFrom.PostalCode, customerMergeTo.PostalCode);
            SetPhoneValues(customerMergeFrom.Phone, customerMergeTo.Phone);

            Session.Add("MergeFromCustomer", customerMergeFrom);
            Session.Add("MergeToCustomer", customerMergeTo);

        }

        private void SetPhoneValues(String fromPhone, String toPhone)
        { 
            Int64 fromPhoneNumber;
            Int64 toPhoneNumber;
            if(Int64.TryParse(fromPhone, out fromPhoneNumber))
            {
                fromPhone = String.Format("{0:(###) ###-####}", fromPhoneNumber);
            }
            if (Int64.TryParse(toPhone, out toPhoneNumber))
            {
                toPhone = String.Format("{0:(###) ###-####}", toPhoneNumber);
            }
            
            SetRadioButtonValues(uxFromPhone, uxToPhone, fromPhone, toPhone);    
        }

        private void SetRadioButtonValues(RadioButton fromControl, RadioButton toControl, String fromValue, String toValue)
        {
            String fromValueDisplay = String.Empty;
            String toValueDisplay = String.Empty;
            
            if (string.IsNullOrEmpty(fromValue))
            {
                fromValue = fromValueDisplay;
            }

            if (string.IsNullOrEmpty(toValue))
            {
                toValue = toValueDisplay;
            }

            fromControl.Text = fromValue;
            toControl.Text = toValue;

            if (string.Equals(fromValue, toValue))
            { 
                //if they're equal, disable both and set the right checked.
                toControl.Checked = true;
                toControl.Enabled = false;
                fromControl.Enabled = false;
            }
            else if (fromValue.Length > 0 && toValue.Length > 0)
            {
                //If they both have a value, enable both and set to checked by default.
                fromControl.Enabled = true;
                toControl.Enabled = true;
                toControl.Checked = true;
            }
            else if (fromValue.Length == 0 && toValue.Length == 0)
            {
                //If neither have a value, disable both and set to checked by default.
                fromControl.Enabled = false;
                toControl.Enabled = false;
                toControl.Checked = true;
            }
            else if (fromValue.Length > 0 && toValue.Length == 0)
            {
                //If from has a value and to doesnt, disable both and set from checked by default.
                fromControl.Enabled = false;
                toControl.Enabled = false;
                fromControl.Checked = true;
            }
            else if (toValue.Length > 0 && fromValue.Length == 0)
            {
                //If to has a value and from doesn't, disable both and set to checked by default.
                fromControl.Enabled = false;
                toControl.Enabled = false;
                toControl.Checked = true;
            }
        }

        [WebMethod]
        public static void MergeRecords(String selectedValues)                                
        {
            
            Common.OldCustomerProfiles.Customer mergeFromCustomer = (Common.OldCustomerProfiles.Customer)HttpContext.Current.Session["MergeFromCustomer"];
            Common.OldCustomerProfiles.Customer mergeToCustomer = (Common.OldCustomerProfiles.Customer)HttpContext.Current.Session["MergeToCustomer"];

            String[] selectedValuesArray = selectedValues.Split('|');

            NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles cp = new NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles();
            ArrayList mergeCustomerValues = new ArrayList();
            mergeCustomerValues.Add(mergeFromCustomer.CustomerId);
            mergeCustomerValues.Add(mergeToCustomer.CustomerId);
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[0], mergeFromCustomer.FirstName, mergeToCustomer.FirstName));
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[1], mergeFromCustomer.LastName, mergeToCustomer.LastName));
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[2], mergeFromCustomer.Address1, mergeToCustomer.Address1));
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[3], mergeFromCustomer.Address2, mergeToCustomer.Address2));
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[4], mergeFromCustomer.City, mergeToCustomer.City));
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[5], mergeFromCustomer.State, mergeToCustomer.State));
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[6], mergeFromCustomer.PostalCode, mergeToCustomer.PostalCode));
            mergeCustomerValues.Add(GetCustomerValue(selectedValuesArray[7], mergeFromCustomer.Phone, mergeToCustomer.Phone));

            cp.MergeCustomers(mergeCustomerValues.ToArray());

            HttpContext.Current.Session.Remove("MergeFromCustomer");
            HttpContext.Current.Session.Remove("MergeToCustomer");
        }

        private static String GetCustomerValue(string fromControlValue, string fromCustomerValue, string toCustomerValue)
        {
            if (fromControlValue == Boolean.TrueString.ToLower())
            {
                return fromCustomerValue;
            }
            else
            {
                return toCustomerValue;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnOk.Enabled = false;
            }

        }
    }
}