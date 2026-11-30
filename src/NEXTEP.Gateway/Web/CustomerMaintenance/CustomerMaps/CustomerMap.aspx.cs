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
using System.Text;
using System.Web.Services;

namespace NEXTEP.Gateway.Web.CustomerMaintenance.CustomerMaps
{
	public partial class CustomerMap :  BasePage
	{
        public override bool IsPageTracked
        {
            get
            {
                return false;
            }
        }

		protected void Page_Load(object sender, EventArgs e)
		{
			//cdCompanies.CompanySelected += new NEXTEP.Gateway.WebControls.CompanySelectedEvent(cdCompanies_CompanySelected);
		 
			if (!IsPostBack)
			{
				//restore from session...
				chkRed.Checked = RedChecked;
				chkGray.Checked = GrayChecked;
				chkGreen.Checked = GreenChecked;
				chkYellow.Checked = YellowChecked;
                chkCompany.Checked = CompanyChecked;
				LoadLocationPoints();
			}
		}

        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }

        public override bool ShowCompanyChange
        {
            get
            {
                return true;
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

		protected void Page_PreRender(object sender, EventArgs e)
		{
			ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "MapKey", "var _mapKey = '" +  NEXTEP.Gateway.Properties.Settings.Default.Maps_API_Key + "';", true);
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.CustomerMaintenance_Access; }
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
		}

        public override void CompanyChanged()
        {
            LoadLocationPoints();
        }

        private void LoadLocationPoints()
        {
            try
            {
                RedChecked = chkRed.Checked;
                GrayChecked = chkGray.Checked;
                GreenChecked = chkGreen.Checked;
                YellowChecked = chkYellow.Checked;
                CompanyChecked = chkCompany.Checked;

                string companyId = null;
                if (chkCompany.Checked)
                {
                    companyId = CurrentCompany.CompanyId;
                }

                DataSet ds = Common.API.LocationStatus.GetAllLocationStatus(companyId, RedChecked, GreenChecked, YellowChecked, GrayChecked, null, null);

                Common.API.Company comp;
                Common.API.Locations loc;
                Common.API.MapPoint point;
                StringBuilder sb = new StringBuilder("var la = new Array(); var lo = new Array(); var st = new Array(); var id = new Array();");
                sb.AppendLine();

                System.Collections.Generic.Dictionary<string, LocationGEO> locGeos = new System.Collections.Generic.Dictionary<string, LocationGEO>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    //get all the data needed
                    comp = Common.API.Company.GetCompany(dr["CompanyId"].ToString());
                    loc = Common.API.Locations.GetLocation(dr["LocationId"].ToString());
                    point = loc.GeoLocation;
                    int status = Convert.ToInt32(dr["status"]);
                    LocationGEO currentLocGeo;
                    if (point != null)
                    {

                        if (locGeos.ContainsKey(point.ToString()))
                        {
                            if (status == -1)
                                status = 2;

                            //multiple locations found at this piont, save only the worst status
                            currentLocGeo = locGeos[point.ToString()];

                            if (currentLocGeo.Status == -1)
                                currentLocGeo.Status = 2;

                            if (currentLocGeo.Status < 100)
                            {
                                currentLocGeo.Status = currentLocGeo.Status + 100;
                            }

                            if (status + 100 > currentLocGeo.Status) //do +100 because the group statuses are 100 more than the single status. See the enum
                            {
                                //set the status to a group status and clear out the comp/loc...
                                currentLocGeo.Status = status + 100;
                            }

                            currentLocGeo.CompanyId = point.ToString();
                            currentLocGeo.LocationId = string.Empty;
                        }
                        else
                        {
                            currentLocGeo = new LocationGEO();
                            currentLocGeo.CompanyId = comp.CompanyIdentifier;
                            currentLocGeo.LocationId = loc.LocationIdentifier;
                            currentLocGeo.Status = status;
                            currentLocGeo.Lat = point.Lat;
                            currentLocGeo.Lon = point.Lon;
                            locGeos.Add(point.ToString(), currentLocGeo);
                        }
                    }
                }

                int i = 0;
                foreach (LocationGEO locGeo in locGeos.Values)
                {
                    //build data to plot on the map...
                    sb.AppendFormat("la[{0}]={1};lo[{0}]={2};st[{0}]={3};id[{0}]='{4}';", i, locGeo.Lat, locGeo.Lon, locGeo.Status, locGeo.CompanyId + locGeo.LocationId);
                    i++;
                }

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "PointArrays", sb.ToString(), true);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

		private class LocationGEO
		{
			public string CompanyId;
			public string LocationId;
			public int Status;
			public double Lat;
			public double Lon;
		}

		public static bool RedChecked
		{
			get {
				bool ret = true;
				if (HttpContext.Current.Session["customermap_red"] != null)
					bool.TryParse(HttpContext.Current.Session["customermap_red"].ToString(), out ret);
				return ret; 
			}
			set {
				HttpContext.Current.Session["customermap_red"] = value; 
			}
		}

		public static bool GreenChecked
		{
			get
			{
				bool ret = true;
				if (HttpContext.Current.Session["customermap_green"] != null)
					bool.TryParse(HttpContext.Current.Session["customermap_green"].ToString(), out ret);
				return ret;
			}
			set
			{
				HttpContext.Current.Session["customermap_green"] = value;
			}
		}

		public static bool YellowChecked
		{
			get
			{
				bool ret = true;
				if (HttpContext.Current.Session["customermap_yellow"] != null)
					bool.TryParse(HttpContext.Current.Session["customermap_yellow"].ToString(), out ret);
				return ret;
			}
			set
			{
				HttpContext.Current.Session["customermap_yellow"] = value;
			}
		}

		public static bool GrayChecked
		{
			get
			{
				bool ret = true;
				if (HttpContext.Current.Session["customermap_gray"] != null)
					bool.TryParse(HttpContext.Current.Session["customermap_gray"].ToString(), out ret);
				return ret;
			}
			set
			{
				HttpContext.Current.Session["customermap_gray"] = value;
			}
		}

        public static bool CompanyChecked
        {
            get
            {
                bool ret = true;
                if (HttpContext.Current.Session["customermap_company"] != null)
                    bool.TryParse(HttpContext.Current.Session["customermap_company"].ToString(), out ret);
                return ret;
            }
            set
            {
                HttpContext.Current.Session["customermap_company"] = value;
            }
        }

		protected void btnFilter_Click(object sender, EventArgs e)
		{
			LoadLocationPoints();
		}
	}
}
