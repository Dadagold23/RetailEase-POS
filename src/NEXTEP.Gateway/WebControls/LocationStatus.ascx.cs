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

namespace NEXTEP.Gateway.WebControls
{
	public partial class LocationStatus : UserControl
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}



		public const string STATUS_ROW = @"<table cellspacing='0' cellpadding='0' border='0' class='controlPanel_map_table' style='line-height: 16px;'>
												<tr valign='top'>
													<td><img src='{0}' style='border-width:0px;' /></td>
													<td align='center' valign='top'>
														<table class='controlPanel_map_locationStatusCenterCell' cellspacing='0' cellpadding='0' border='0' style='background-image:url({1});border-collapse:collapse;'>
															<tr >
																<td style='height:16px; line-height: 16px;'><span class='controlPanel_map_locationStatus' style='font-family:""Roboto"", Arial, Sans-Serif;'>{3}</span></td>
															</tr>
														</table>
													</td>
													<td><img src='{2}' style='border-width:0px;' /></td>
												</tr>
											</table>";


        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (_data != null)
                {
                    lblTitle.Text = _data.Company.Name + " - " + _data.Name + "(" + _data.LocationIdentifier + ")";

                    hldash.NavigateUrl = "~/Web/WebDashBoard/Default.aspx?comp=" + _data.Company.CompanyIdentifier + "&loc=" + _data.LocationIdentifier;
                    hldiag.NavigateUrl = "~/Web/Diagnostics/Default.aspx?comp=" + _data.Company.CompanyIdentifier + "&loc=" + _data.LocationIdentifier;

                    Common.API.Users user = Common.API.Users.GetCurrentLoggedInUser();
                    if (user.GetRights(Common.Enumerations.Permissions.Dashboard_Access) == Common.Enumerations.PermissionRights.None)
                    {
                        hldash.Visible = false;
                    }

                    if (user.GetRights(Common.Enumerations.Permissions.Diagnostics_Access) == Common.Enumerations.PermissionRights.None)
                    {
                        hldiag.Visible = false;
                    }

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    Common.API.Dashboard dash = new Common.API.Dashboard(_data.LocationId);
                    DataTable dt = dash.DeviceStatus;
                    Common.API.Dashboard.DeviceStatusDisplay dsd;
                    sb.Append("<TABLE>");

                    if (dt.Rows.Count == 0)
                    {
                        sb.Append("<TR><TD>No Devices</TD></TR>");
                    }

                    foreach (DataRow dr in dt.Rows)
                    {
                        if (dr["statustype"].ToString() == "location")
                        {
                            continue;
                        }

                        dsd = dash.GetDeviceStatus(_data.LocationId, dr["device"].ToString(), dr["statustype"].ToString(), dr["status"].ToString(), dr["preferredstatus"].ToString(), dr["azuremynextepstatus"].ToString(), dr["azurelicensingstatus"].ToString(), dr["azurepublic1status"].ToString(), dr["azurepublic2status"].ToString());
                        if (!dsd.IsChild)
                        {

                            sb.Append("<TR>");
                            sb.AppendFormat("<TD>{0}</TD>", dr["device"].ToString());


                            string left = string.Empty;
                            string right = string.Empty;
                            string center = string.Empty;

                            switch (dsd.StatusColor.ToLower())
                            {
                                case "green":
                                    left = "../../../Images/greenstatus-left.gif";
                                    center = "../../../Images/greenstatus-middle.gif";
                                    right = "../../../Images/greenstatus-right.gif";
                                    break;
                                case "yellow":
                                    left = "../../../Images/yellowstatus-left.gif";
                                    center = "../../../Images/yellowstatus-m.gif";
                                    right = "../../../Images/yellowstatus-right.gif";
                                    break;
                                case "red":
                                    left = "../../../Images/redstatus-left.gif";
                                    center = "../../../Images/redstatus-middle.gif";
                                    right = "../../../Images/redstatus-right.gif";
                                    break;
                                case "gray":
                                    left = "../../../Images/greystatus-left.gif";
                                    center = "../../../Images/greystatus-middle.gif";
                                    right = "../../../Images/greystatus-right.gif";
                                    break;
                            }

                            sb.AppendFormat("<TD>{0}</TD>", string.Format(STATUS_ROW, left, center, right, dsd.StatusText));
                            sb.Append("</TR>");
                        }
                    }
                    sb.Append("</TABLE>");

                    lit.Text = sb.ToString();

                    if (_data2 == "-1")
                    {
                        //attempt to create the status record since one doesn't exist...
						Common.API.LocationStatus.SaveWorstLocationStatus(_data.CompanyId, _data.LocationId, null, dash, true);
                    }

                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


		private Common.API.Locations _data;

		public Common.API.Locations Data
		{
			get { return _data; }
			set {
				_data = value;
			}
		}


		private string _data2;

		public string Data2
		{
			get { return _data2; }
			set
			{
				_data2 = value;
			}
		}
	
	}
}