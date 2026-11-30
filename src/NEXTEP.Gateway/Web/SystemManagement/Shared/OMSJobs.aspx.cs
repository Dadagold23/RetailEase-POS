using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;
using System.Text;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
    public partial class OMSJobs : BasePage
    {

        private DestinationType Destination
        {
            get
            {
                if ((Request.QueryString["destination"] != null) && (Request.QueryString["destination"] == "OSM"))
                {
                    return NEXTEP.Common.Enumerations.DestinationType.OSM;
                }
                else
                {
                    return NEXTEP.Common.Enumerations.DestinationType.OMS;
                }
            }
        }

        private XmlDocument JobsDoc
        {
            get
            {
                return (XmlDocument)Session["PrintJobs"];
            }
        }

        private string JobsNodeName
        {
            get
            {
                return Destination.ToString() + "JOBS";
            }
        }

        private string JobNodeName
        {
            get
            {
                return Destination.ToString() + "JOB";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (Destination == DestinationType.OSM)
            {
                Title = "OSM Order Routing";
            }
            else
            {
                Title = "OMS Order Routing";
            }

            if (!Page.IsPostBack)
            {
                FillJobs();
                Common.API.Users.SetLastModule(User.Identity.Name, "SystemManagement");
                if(Request.QueryString["mySystem"] == "true")
                    btnReturnToMenu.Text = "Return to mySystem";
            }
            if ((Request.QueryString["destination"] != null) && (Request.QueryString["destination"] == "OSM"))
            {
                if (!CurrentUser.IsNEXTEPUser)
                {
                    if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_OsmOrderRouting) == Common.Enumerations.PermissionRights.ReadOnly)
                    {
                        btnAddNewJob.Visible = false;
                    }
                }
            }
            else
            {
                if (!CurrentUser.IsNEXTEPUser)
                {
                    if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_OmsOrderRouting) == Common.Enumerations.PermissionRights.ReadOnly)
                    {
                        btnAddNewJob.Visible = false;
                    }
                }
            }
        }

        protected void EditJob(object sender, EventArgs e)
        {
            LinkButton btnEdit = sender as LinkButton;
            GridDataItem item = btnEdit.NamingContainer as GridDataItem;
            if (Request.QueryString["mySystem"] == "true")
                Response.Redirect($"~/Web/SystemManagement/Shared/OMSJob.aspx?destination={Destination.ToString()}&Id={item.GetDataKeyValue("id").ToString()}&mySystem=true");
            else
                Response.Redirect($"~/Web/SystemManagement/Shared/OMSJob.aspx?destination={Destination.ToString()}&Id={item.GetDataKeyValue("id").ToString()}");
        }

        protected void Jobs_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            jobsGrid.DataSource = GetJobs();
        }

        private DataTable GetJobs()
        {


            DataTable jobsTable = new DataTable();
            try
            {
                jobsTable.Columns.Add("id");
                jobsTable.Columns.Add("text");
                jobsTable.Columns.Add("criteria");

                XmlNodeList jobList = JobsDoc.DocumentElement.SelectNodes("./" + JobsNodeName + "/" + JobNodeName) ;

                foreach (XmlElement jobXml in jobList)
                {
                    if (jobXml.GetAttribute("id").Length > 0)
                    {
                        DataRow jobRow = jobsTable.NewRow();

                        Guid id;
                        string testForIsGuid = jobXml.GetAttribute("id");
                        if (!Guid.TryParse(testForIsGuid, out id))
                        {
                            //Fail gracefully
                        }
                        else
                        {
                            jobRow["id"] = jobXml.GetAttribute("id");
                            jobRow["text"] = GetJobText(jobXml.GetAttribute("type"), jobXml.GetAttribute("time"), jobXml.GetAttribute("destination").Replace("__", ""));
                            jobRow["criteria"] = GetJobCriteriaText(jobXml);

                            jobsTable.Rows.Add(jobRow);
                        }

                       
                    }
                }
            }

            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return jobsTable;
        }

        protected void JobsGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridDataItem)
                {
                    GridDataItem item = e.Item as GridDataItem;
                    PopulateRowControls(item);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

        }
        private void PopulateRowControls(GridDataItem row)
        {
            if (!CurrentUser.IsNEXTEPUser)
            {
                if ((Request.QueryString["destination"] != null) && (Request.QueryString["destination"] == "OSM"))
                {
                    if (!CurrentUser.IsNEXTEPUser)
                    {
                        if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_OsmOrderRouting) == Common.Enumerations.PermissionRights.ReadOnly)
                        {
                            LinkButton link3 = (LinkButton)row["job"].FindControl("jobLink");
                            link3.Enabled = false;
                        }
                    }
                }
                else
                {
                    if (!CurrentUser.IsNEXTEPUser)
                    {
                        if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_OmsOrderRouting) == Common.Enumerations.PermissionRights.ReadOnly)
                        {
                            LinkButton link3 = (LinkButton)row["job"].FindControl("jobLink");
                            link3.Enabled = false;
                        }
                    }
                }
            }
        }

        private string GetJobText(string type, string time, string destination)
        {
            //We want to display the user friendly text for the type + 'at ' + [destination] + 'always'/'during ' + [time]
            StringBuilder jobText = new StringBuilder();
            jobText.Append("Route order to ");
            jobText.Append(destination);
            if (time.ToLower() != "always")
            {
                jobText.Append(" during ");
                jobText.Append(time);
            }

            return jobText.ToString();
        }

        private string GetJobCriteriaText(XmlNode Job)
        {
            string criteriaString = String.Empty;
            bool firstCriterionFlag = true;
            bool multipleCriteriaFlag = false;

            foreach (XmlNode criterion in Job)
            {
                if (criterion.Name == "CRITERIA")
                {
                    if (multipleCriteriaFlag)
                    {
                        criteriaString += "AND ";
                    }
                    if (firstCriterionFlag)
                    {
                        criteriaString = "When: ";
                        firstCriterionFlag = false;
                    }

                    criteriaString += Enum.Parse(typeof(CriteriaType), criterion.Attributes["type"].Value).ToString() + " ";

                    if (criterion.Attributes["name"].Value.ToString().Length > 0)
                    {
                        criteriaString += criterion.Attributes["name"].Value.ToString() + " ";
                    }
                    criteriaString += GetOperatorByAttribute(criterion.Attributes["operator"].Value) + " ";
                    criteriaString += GetValueByAttribute(criterion.Attributes["value"].Value) + " ";
                    multipleCriteriaFlag = true;
                }
            }
            if (criteriaString.Length > 83)
            {
                criteriaString = criteriaString.Substring(0, 80) + "...";
            }
            return criteriaString;
        }

        private string GetOperatorByAttribute(string attribute)
        {
            switch (attribute)
            {
                case "0":
                    return "IS =";
                case "1":
                    return "IS NOT =";
                case "2":
                    return "If Exists ";
                default:
                    return null;
            }
        }

        private string GetValueByAttribute(string attribute)
        {
            switch (attribute)
            {
                case "0":
                    return "Kiosk ";
                case "1":
                    return "DTD ";
                case "2":
                    return "Web ";
                case "3":
                    return "POS ";
                default:
                    return attribute;
            }
        }

        protected void JobsGrid_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                Guid jobId = new Guid((e.Item as GridDataItem).GetDataKeyValue("id").ToString());
                XmlNode jobXml = JobsDoc.SelectSingleNode("//" + JobNodeName + "[@id='" + jobId.ToString() + "']");
                
                jobXml.ParentNode.RemoveChild(jobXml);

                NEXTEP.Gateway.Common.API.Configuration configFile = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);
                configFile.Update(JobsDoc, "OMSJobs - Deleting Job");  
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        protected void btnAddNewJob_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["mySystem"] == "true")
                Response.Redirect($"~/Web/SystemManagement/Shared/OMSJob.aspx?destination={Destination.ToString()}&mySystem=true");
            else
                Response.Redirect($"~/Web/SystemManagement/Shared/OMSJob.aspx?destination={Destination.ToString()}");
        }

        protected void btnReturnToMenu_Click(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["mySystem"] == "true")
                    Response.Redirect("~/Web/mySystem/Default.aspx");
                else
                    Response.Redirect("~/Web/SystemManagement/Menu.aspx", false);
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
                Logger.Publish(ex);
            }

        }

        private void FillJobs()
        {
            NEXTEP.Gateway.Common.API.Configuration configFile = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);

            XmlDocument printJobs = configFile.Get();

            if (printJobs == null)
            {
                Logger.Publish(Log.LogLevel.Informational, "PrintJobs.xml could not be loaded for this location: " + this.CurrentLocation.LocationIdentifier);
            }
            else
            {
                if (printJobs.DocumentElement == null)
                {
                    printJobs = new XmlDocument();
                    printJobs.LoadXml("<PRINTRULES />");
                }

                //check that the jobs node exists and add if it doesn't
                if (printJobs.DocumentElement.SelectSingleNode(JobsNodeName) == null)
                {
                    printJobs.DocumentElement.AppendChild(printJobs.CreateElement(JobsNodeName));
                }
            }

            Session.Add("PrintJobs", printJobs);
        }

        #region BasePage methods implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get 
            {
                if (CurrentUser.IsNEXTEPUser)
                {
                    return Common.Enumerations.Permissions.SystemManagement_Access;
                }
                else
                {
                    if ((Request.QueryString["destination"] != null) && (Request.QueryString["destination"] == "OSM"))
                    {
                        return Common.Enumerations.Permissions.MySystem_OsmOrderRouting;
                    }
                    else
                    {
                        return Common.Enumerations.Permissions.MySystem_OmsOrderRouting;
                    }                    
                }
            }
        }

        protected void Page_PreRender(object o, EventArgs e)
        {
            if ((Request.QueryString["destination"] != null) && (Request.QueryString["destination"] == "OSM"))
            {
                if (!CurrentUser.IsNEXTEPUser)
                {
                    if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_OsmOrderRouting) == Common.Enumerations.PermissionRights.ReadOnly)
                    {
                        jobsGrid.MasterTableView.GetColumn("Delete").Display = false;
                    }
                }
            }
            else
            {
                if (!CurrentUser.IsNEXTEPUser)
                {
                    if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_OmsOrderRouting) == Common.Enumerations.PermissionRights.ReadOnly)
                    {
                        jobsGrid.MasterTableView.GetColumn("Delete").Display = false;
                    }
                }
            }
        }


        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
           
        }

        #endregion
    }
}