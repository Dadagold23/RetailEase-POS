using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Web.SystemManagement;

namespace NEXTEP.Gateway.WebControls
{
    public delegate void LocationSelectedEvent(string locationId);

    public partial class LocationDropdown : BaseUserControl
    {
        public event LocationSelectedEvent LocationSelected;

        protected void Page_Load(object sender, EventArgs e)
        {
            lblL.Text = BasePage.RevenueCenterLabeltext + ":";
        }

        public void ReloadLocations()
        {
            try
            {
                DataTable locs = BasePage.GetLocationsForPage(true);

                DataTable resultTable = new DataTable("Locs");
                resultTable.Columns.Add("LocationId", Type.GetType("System.String"));
                resultTable.Columns.Add("Name", Type.GetType("System.String"));
                bool valuefound = false;
                for (int i = 0; i < locs.Rows.Count; i++)
                {
                    string locId = null;
                    string locString = string.Empty;
                    locId = locs.Rows[i]["LocationId"].ToString();
                    if (locId == BasePage.LocationId)
                    {
                        valuefound = true;
                    }

                    locString = FormatLocation(Locations.GetLocation(locId));

                    resultTable.Rows.Add(locId, locString);
                }

                cmbL.DataSource = resultTable;
                cmbL.DataBind();

                if (BasePage.CurrentLocation.Company == null || BasePage.CurrentLocation.Company.CompanyId != CurrentCompany.CompanyId)
                {
                    //if the current location's company doesn't match then reset the current location to the first location in the list
                    cmbL.SelectedIndex = 0;
                    SetBasePageLocationID();
                }
                if (BasePage.LocationId != null && BasePage.LocationId.Length > 0 && valuefound)
                {
                    //the curent location does match so jsut select that location in the list, if it doesn't exist in the list then set to the first location
                    cmbL.SelectedValue = BasePage.LocationId;
                }
                else
                {
                    cmbL.SelectedIndex = 0;
                    SetBasePageLocationID();
                }
                CustomerNotificationDatabind(cmbL.SelectedValue, CurrentCompany.CompanyId);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void CustomerNotificationDatabind(string locationId, string companyId)
        {
            Repeater notificationRepeater = (Repeater)Page.Controls[0].FindControl("CustomerNotificationRepeater");
            notificationRepeater.DataSource = CustomerNotification.GetActiveNotificationsForRevenueCenter(locationId, companyId);
            notificationRepeater.DataBind();
        }

        private string FormatLocation(Locations loc)
        {
            string name = loc.Name;
            string city = loc.City + ", " + loc.State;
            name = name + " (" + city + ")";
            return name;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            //auto select the current location
            try
            {
                cmbL.Enabled = BasePage.AllowLocationChange;
                this.Visible = BasePage.ShowLocationChange;

                //if the company changed then reload! 
                if (cmbL.Items.Count == 0 || BasePage.CurrentLocation == null || BasePage.CurrentLocation.Company == null || BasePage.CurrentLocation.Company.CompanyId != CurrentCompany.CompanyId || cmbL.Items.FindItemByValue(BasePage.LocationId) == null)
                {
                    if (cmbL.Enabled || BasePage.CurrentLocation.Company == null || BasePage.CurrentLocation == null || BasePage.CurrentLocation.Company.CompanyId != CurrentCompany.CompanyId || cmbL.Items.FindItemByValue(BasePage.LocationId) == null)
                    {
                        ReloadLocations();
                    }
                    else
                    {
                        //when not enabled just add the current location so time isn't wasted calling the sp and binding...
                        cmbL.Items.Clear();
                        cmbL.Items.Add(new RadComboBoxItem(FormatLocation(CurrentLocation), CurrentLocation.LocationId));
                    }
                }

                //lsl.LocationId = BasePage.LocationId;

                cmbL.Text = FormatLocation(CurrentLocation);
				cmbLtt.Text = CurrentLocation.LocationIdentifier + 
                        " - " + 
                        CurrentLocation.Name + ", Phone: " + 
                        string.Format("{0:(###)-###-####}", CurrentLocation.Phone ?? string.Empty) + 
                        ", Support Level: " + CurrentLocation.SupportLevel.ToString(); 
            }
            catch (Exception ex)
            {
                BasePage.HandleException(ex);
            }
        }


        private void SetBasePageLocationID()
        {
            if (cmbL.SelectedValue != null && cmbL.SelectedValue.Length > 10)
            {
                BasePage.LocationId = cmbL.SelectedValue;
                BasePage.CurrentUser.SetLastLocationId(BasePage.LocationId);

                //notify that the base location was updated
                if (LocationSelected != null)
                {
                    LocationSelected(BasePage.LocationId);
                }
            }
            else
            {
                //Common.API.Logger.Publish(Log.LogLevel.Informational, "LocationDropdown.SetBasePageLocationId() - location is: " + cmbL.SelectedValue ?? "NULL");
            }
        }

        protected void cmbL_DataBound(object sender, EventArgs e)
        {

        }

        protected void cmbL_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            int rows = e.NumberOfItems + 20;

            DataTable locations = BasePage.GetLocationsForPage(true);
            DataView dv = locations.DefaultView;

            //just return all...
            string search = e.Text.Replace("'", "''");
            dv.RowFilter = string.Format("Name like '%{0}%' OR LocationIdentifier like '%{0}%'", search);
            dv.Sort = "Name ASC";

            int itemOffset = e.NumberOfItems;
            int endOffset = Math.Min(itemOffset + 20, dv.Count);
            e.EndOfItems = rows > dv.Count; //no more when the number of rows returned is less than the numbe requested

            cmbL.Items.Clear();

            DataTable dt = new DataTable("Locs");
            dt.Columns.Add("LocationId", Type.GetType("System.String"));
            dt.Columns.Add("Name", Type.GetType("System.String"));
           
            for (int i = e.NumberOfItems; i < endOffset; i++)
            {
                string name = dv[i]["Name"].ToString();
                string city = dv[i]["City"].ToString();
                if (city.Length > 0)
                {
                    city += ", " + dv[i]["State"].ToString();
                }
                else
                {
                    city = dv[i]["State"].ToString();
                }
                name = name + " (" + city + ")";

                dt.Rows.Add(dv[i]["LocationId"].ToString(), name);
            }

            cmbL.DataSource = dt;
            cmbL.DataBind();
            
        }
       
        protected void cmbL_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            try
            {                
                SetBasePageLocationID();
                CustomerNotificationDatabind(e.Value, CurrentCompany.CompanyId);
                //Repeater notificationRepeater = (Repeater)Page.Controls[0].FindControl("CustomerNotificationRepeater");
                //notificationRepeater.DataSource = CustomerNotification.GetNotificationsForRevenueCenter(e.Value, CurrentCompany.CompanyId);
                //notificationRepeater.DataBind();
            }
            catch (Exception ex)
            {
                BasePage.HandleException(ex);
            }
        }


        protected void cmbL_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
        }
        
        protected void cmbL_PreRender(object sender, EventArgs e)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "Master_Showload", $"SetRevCenterText('{BasePage.RevenueCenterLabeltext}');", true);
        }
    }
}