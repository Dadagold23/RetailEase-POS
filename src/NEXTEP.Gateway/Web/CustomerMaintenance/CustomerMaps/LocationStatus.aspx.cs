using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Data;

namespace NEXTEP.Gateway.Web.CustomerMaintenance.CustomerMaps
{
    public class LocationStatusInfo
    {
        public Common.API.Locations loc { get; set; }
        public string status { get; set; }
    }

    public class LocationDeviceStatusDisplay
    {
        public string LocationId { get; set; }
        public string DeviceName { get; set; }
        public string StatusText { get; set; }
        public string StatusColor { get; set; }
        public bool IsChild { get; set; }
        public bool IsEnabled { get; set; }

        public string DeviceNeedsAttentionCss { get; set; }
        public string DeviceHasNotesCss { get; set; }

        public string PrimaryTm { get; set; }
    }

    public partial class LocationStatus : System.Web.UI.Page
    {
        private Common.API.Company comp = null;

        private List<LocationStatusInfo> lstLocations = new List<LocationStatusInfo>();

        protected void Page_Load(object sender, EventArgs e)
        {
            string id = "";
            string status = "";
            string locationId = "";
            string companyIdentifer = "";

            Common.API.Users user = Common.API.Users.GetCurrentLoggedInUser();

            lstLocations.Clear();

            if (user != null
                    && user.IsNEXTEPUser
                    && user.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_Access) != Common.Enumerations.PermissionRights.None
                    && !string.IsNullOrWhiteSpace(Request["id"]))
            {
                id = Request["id"];

                if (id.Length <= 13)
                {
                    companyIdentifer = id.Substring(0, 3);
                    locationId = id.Substring(3, 8);
                    status = id.Substring(11);

                    comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifer);

                    if (comp != null)
                    {
                        LocationStatusInfo lsi = new LocationStatusInfo();

                        Common.API.Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationId);

                        lsi.loc = loc;
                        lsi.status = status;

                        lstLocations.Add(lsi);
                    }
                }
                else
                {
                    //must be a multi grouped one. need to get the locations at this groups lat/lon and build box big and scrollable for all of them
                    string[] points = id.Split(' ');
                    double lat = double.Parse(points[0]);
                    double lon = double.Parse(points[1].Substring(0, points[1].Length - 3));

                    //each location at this point and build the status box
                    DataSet ds = Common.API.LocationStatus.GetAllLocationStatus(null, CustomerMap.RedChecked, CustomerMap.GreenChecked, CustomerMap.YellowChecked, CustomerMap.GrayChecked, lat, lon);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        LocationStatusInfo lsi = new LocationStatusInfo();

                        //get all the data needed
                        Common.API.Locations loc = Common.API.Locations.GetLocation(dr["LocationId"].ToString());

                        lsi.loc = loc;
                        lsi.status = dr["status"].ToString();

                        lstLocations.Add(lsi);
                    }
                }

                if (lstLocations.Count > 0)
                {
                    rptLocation.DataSource = lstLocations;
                    rptLocation.DataBind();
                }
            }
        }

        protected void rptLocation_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            Common.API.Users user = Common.API.Users.GetCurrentLoggedInUser();

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                LocationStatusInfo lci = e.Item.DataItem as LocationStatusInfo;

                if (lci != null)
                {
                    LoadInformation(user, e.Item, lci);
                }

            }
        }

        private void LoadInformation(Common.API.Users user, RepeaterItem riItem, LocationStatusInfo lci)
        {
            try
            {
                List<LocationDeviceStatusDisplay> lstDevices = new List<LocationDeviceStatusDisplay>();

                Label lblTitle2 = riItem.FindControl("lblTitle2") as Label;
                HyperLink hldash = riItem.FindControl("hldash") as HyperLink;
                Repeater rptTableBody = riItem.FindControl("rptTableBody") as Repeater;

                if (lblTitle2 != null
                    && hldash != null)
                {

                    Common.API.Dashboard dash = new Common.API.Dashboard(lci.loc.LocationId);
                    List<string> devicesNeedingAttention = Common.API.LocationDevice.SpecialAttention(new Guid(lci.loc.Company.CompanyId));

                    lblTitle2.Text = lci.loc.Company.Name + " - " + lci.loc.Name + "(" + lci.loc.LocationIdentifier + ")";
                    hldash.NavigateUrl = "~/WebDashBoard/Default.aspx?comp=" + lci.loc.Company.CompanyIdentifier + "&loc=" + lci.loc.LocationIdentifier;

                    if (user.GetRights(Common.Enumerations.Permissions.Dashboard_Access) == Common.Enumerations.PermissionRights.None)
                    {
                        hldash.Visible = false;
                    }

                    DataTable dt = dash.DeviceStatus;

                    foreach (DataRow dr in dt.Rows)
                    {
                        LocationDeviceStatusDisplay ldsd = BuildDeviceInformation(dr, lci.loc, dash, devicesNeedingAttention);

                        if (ldsd != null)
                        {
                            lstDevices.Add(ldsd);
                        }
                    }

                    rptTableBody.DataSource = lstDevices;
                    rptTableBody.DataBind();

                    if (lci.status == "-1")
                    {
                        //attempt to create the status record since one doesn't exist...
                        Common.API.LocationStatus.SaveWorstLocationStatus(lci.loc.CompanyId, lci.loc.LocationId, null, dash, true);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private LocationDeviceStatusDisplay BuildDeviceInformation(DataRow dr, Common.API.Locations loc, Common.API.Dashboard dash, List<string> devicesNeedingAttention)
        {
            bool hasNotes = false;
            bool needsAttention = false;

            Common.API.Dashboard.DeviceStatusDisplay dsd;
            LocationDeviceStatusDisplay ldsd = null;

            try
            {

                if (dr["statustype"].ToString() == "location")
                {
                    return null;
                }

                ldsd = new LocationDeviceStatusDisplay();

                ldsd.DeviceName = dr["device"].ToString();
                ldsd.PrimaryTm = dr["PrimaryTm"].ToString();

                string tmpIsActive = dr["activetm"].ToString();
                string tmpIsPrimaryTm = dr["primarytm"].ToString();

                bool isActive = !string.IsNullOrEmpty(tmpIsActive) && tmpIsActive.ToLower() == bool.TrueString.ToLower();
                bool isPrimary = !string.IsNullOrEmpty(tmpIsPrimaryTm) && tmpIsPrimaryTm.ToLower() == bool.TrueString.ToLower();
                string status = dr["status"].ToString();

                if (dr["statustype"].ToString() == "__server")
                {
                    ldsd.DeviceName = $"{ldsd.DeviceName} {(isPrimary ? "(Primary TM)" : "(Secondary TM)")}";

                    status = $"{status}-{(isPrimary ? "ptm" : "stm")}-{(isActive ? "active" : "inactive")}";
                }

                dsd = dash.GetDeviceStatus(loc.LocationId,
                                                ldsd.DeviceName,
                                                dr["statustype"].ToString(),
                                                status,
                                                (dr.IsNull("preferredstatus")) ? null : dr["preferredstatus"].ToString(),
                                                dr["azuremynextepstatus"].ToString()
                                                , dr["azurelicensingstatus"].ToString()
                                                , dr["azurepublic1status"].ToString()
                                                , dr["azurepublic2status"].ToString());

                ldsd.IsChild = dsd.IsChild;
                ldsd.IsEnabled = dsd.IsEnabled;
                ldsd.StatusColor = dsd.StatusColor;
                ldsd.StatusText = dsd.StatusText;

                hasNotes = devicesNeedingAttention.Any(n => n == $"{loc.LocationId}.{ldsd.DeviceName}");
                needsAttention = devicesNeedingAttention.Any(d => d == ldsd.DeviceName);

                ldsd.DeviceHasNotesCss = (hasNotes == true) ? "glyphicon glyphicon -tags small" : "hidden";
                ldsd.DeviceNeedsAttentionCss = (needsAttention == true) ? "glyphicon glyphicon - exclamation - sign small Red" : "hidden";
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return ldsd;
        }
    }
}