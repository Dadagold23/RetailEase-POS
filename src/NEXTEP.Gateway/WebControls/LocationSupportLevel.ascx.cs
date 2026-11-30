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
using NEXTEP.Common.Enumerations;
using System.Globalization;

namespace NEXTEP.Gateway.WebControls
{
    public partial class LocationSupportLevel : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                this.Visible = ((BasePage)Page).CurrentUser.HasCustomerMaintenanceAccess();
            }
        }

        public string LocationId
        {
            get
            {
                if (ViewState["LocationId"] == null)
                {
                    return string.Empty;
                }
                return (string)ViewState["LocationId"];
            }
            set { ViewState["LocationId"] = value; }
        }

        public Unit Width
        {
            get
            {
                if (ViewState["Width"] == null)
                {
                    return Unit.Empty;
                }
                return (Unit)ViewState["Width"];
            }
            set { ViewState["Width"] = value; }
        }

        public bool IsGrid
        {
            get
            {
                if (ViewState["IsGrid"] == null)
                {
                    return false;
                }
                return (bool)ViewState["IsGrid"];
            }
            set { ViewState["IsGrid"] = value; }
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                //check for visibility of the notes control and load initial value on first load of page
                if (this.Visible && Width.IsEmpty == false)
                {
                    lblSupport.Width = Width;
                }

                if (this.Visible && LocationId.Length > 0)
                {
                    LoadSupportLevel();
                }
            }
            catch (Exception ex)
            {
                lblSupport.Visible = false;
                Common.API.Logger.Publish(ex);
            }
        }


        private void LoadSupportLevel()
        {
            if (LocationId.Length == 0)
            {
                lblSupport.Visible = false;
                return;
            }
            else
            {
                lblSupport.Visible = true;
            }

            Common.API.Locations loc = Common.API.Locations.GetLocation(LocationId);
            if (loc == null)
            {
                //due to a timing issue the locatoin may not have been loaded from the cache. in that case pull from the db directly
                loc = new Common.API.Locations(LocationId);
            }

            Common.API.Company company = loc.Company;

            string versionNumber = string.Empty;

            if (!IsGrid)
            {
                //Grab TM Version from DB
                versionNumber = Common.API.Configuration.GetLatestTransactionManagerVersionFromConfiguration(company.CompanyId, loc.LocationIdentifier);

                if (string.IsNullOrEmpty(versionNumber))
                {
                    versionNumber = "Unknown";
                }
            }

            string toolTip = string.Empty;

            string hardwareSoftwareText = "\nNo Hardware or Software Support";
            lblSupport.CssClass = "label label-default";
            if (loc.SupportState == Common.API.SupportStateType.Archive || company.SupportState == Common.API.SupportStateType.Archive)
            {
                hardwareSoftwareText = "Archived and Not Supported.";
                lblSupport.CssClass = "label label-default";
            }
            else if (loc.SupportState == Common.API.SupportStateType.SupportHold || company.SupportState == Common.API.SupportStateType.SupportHold)
            {
                hardwareSoftwareText = "Support HOLD";
                lblSupport.CssClass = "label label-danger";
            }
            else if (loc.SupportState == Common.API.SupportStateType.ServiceHold || company.SupportState == Common.API.SupportStateType.ServiceHold)
            {
                hardwareSoftwareText = "Service HOLD";
                lblSupport.CssClass = "label label-danger";
            }
            else
            {
                if (loc.OnHardwareSupport && loc.OnSoftwareSupport)
                {
                    hardwareSoftwareText = "\nHardware and Software Support";
                    lblSupport.CssClass = "label label-success";
                }
                else if (loc.OnHardwareSupport)
                {
                    hardwareSoftwareText = "\nHardware Support ONLY";
                    lblSupport.CssClass = "label labelSingleSupport";
                }
                else if (loc.OnSoftwareSupport)
                {
                    hardwareSoftwareText = "\nSoftware Support ONLY";
                    lblSupport.CssClass = "label labelSingleSupport";
                }
                
                bool offHours = false;
                DateTime today = DateTime.Now;
                switch (loc.SupportLevel)
                {
                    case SupportLevelEnum.Gold:
                        if (today.DayOfWeek == DayOfWeek.Saturday || today.DayOfWeek == DayOfWeek.Sunday || today < DateTime.Today.AddHours(8) || today > DateTime.Today.AddHours(20))
                        {
                            toolTip = "Currently OFF Hours. Gold Support: 8am-8pm EST Mon-Fri.";
                            offHours = true;
                        }
                        else
                        {
                            toolTip = "Gold Support: 8am-8pm EST Mon-Fri";
                        }
                        break;
                    case SupportLevelEnum.Platinum:
                        if (today < DateTime.Today.AddHours(8) || today > DateTime.Today.AddHours(20))
                        {
                            toolTip = "Currently OFF Hours. Platinum Support: 8am-8pm EST Mon-Sun";
                            offHours = true;
                        }
                        else
                        {
                            toolTip = "Platinum Support: 8am-8pm EST Mon-Sun";
                        }
                        break;
                    case SupportLevelEnum.Diamond:
                        toolTip = "Diamond Support: 24 hours/day Mon-Sun ";
                        break;
                    case SupportLevelEnum.CBORD:
                        toolTip = "Contact CBORD support";
                        lblSupport.CssClass = "label labelCbordSupport";
                        break;
                    case SupportLevelEnum.Custom:
                        DataSet ds = Common.API.Locations.GetLocationCustomSupportHours(LocationId);
                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                            DataRow dr = ds.Tables[0].Rows[0];
                            string day = DateTime.Now.DayOfWeek.ToString();
                            //day = "Sunday"; testing
                            string startColumn = day + "Start";
                            string endColumn = day + "End";

                            if ((dr[startColumn] != null && dr[startColumn].ToString() != string.Empty) && (dr[endColumn] != null && dr[endColumn].ToString() != string.Empty))
                            {
                                DateTime startTime = Convert.ToDateTime(dr[startColumn].ToString());
                                DateTime endTime = Convert.ToDateTime(dr[endColumn].ToString());
                                string startTimeText = startTime.ToString("h:mm tt", CultureInfo.CurrentCulture);
                                string endTimeText = endTime.ToString("h:mm tt", CultureInfo.CurrentCulture);

                                if (DateTime.Now >= startTime && DateTime.Now <= endTime)
                                {
                                    toolTip = "Custom Support: " + day + " " + startTimeText + "-" + endTimeText + " EST";
                                }
                                else
                                {
                                    toolTip = "Currently OFF Hours. Custom Support: " + day + " " + startTimeText + "-" + endTimeText + " EST";
                                    offHours = true;
                                }
                            }
                            else
                            {
                                toolTip = "Currently OFF Hours. Custom Support: No Support On " + day + "";
                                offHours = true;
                            }
                        }
                        break;
                }

                if (offHours == true)
                {
                    hardwareSoftwareText = "Outside Support Hours";
                    lblSupport.CssClass = "label labelOutsideSupport";
                }
            }

            if(!IsGrid)
            {
                hardwareSoftwareText = hardwareSoftwareText + "&nbsp;-&nbsp;v&nbsp;" + versionNumber;
            }

            hardwareSoftwareText += $"&nbsp;-&nbsp;{company.CompanyIdentifier}/{loc.LocationIdentifier}/{loc.Theme.ThemeName}";

            lblSupport.Text = hardwareSoftwareText;
            lblSupport.ToolTip = toolTip;
        }
    }
}