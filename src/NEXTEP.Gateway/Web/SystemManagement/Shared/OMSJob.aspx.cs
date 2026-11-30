using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
    public partial class OMSJob : BasePage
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

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Destination == DestinationType.OSM)
                {
                    Title = "OSM Order Routing";
                }
                else
                {
                    Title = "OMS Order Routing";
                }

                if (!IsPostBack)
                {
                    JobId = string.Empty;
                    InitializeControls();
                    if (ddlDestination.Items.Count == 0)
                    {
                        btnOK.Enabled = false;
                        jobCriteriaGrid.Enabled = false;
                    }
                    if (Request.QueryString["Id"] != null)
                    {
                        JobId = Request.QueryString["Id"].ToString();
                        PopulateControls();
                    }
                    else
                    {
                        lblUnchangableDestination.Text = String.Empty;
                        lblUnchangableDestination.Visible = false;
                        ddlDestination.Visible = true;
                    }

                    lblTitle.Text = Destination.ToString() + " Order Route";
                }
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
            }
        }

        private string JobId
        {
            get
            {
                return ViewState["JobId"].ToString();
            }
            set
            {
                ViewState["JobId"] = value;
            }
        }

        private XmlDocument JobsDoc
        {
            get
            {
                return (XmlDocument)Session["PrintJobs"];
            }
        }

        private string JobNodeName
        {
            get
            {
                return Destination.ToString() + "JOB";
            }
        }

        private string JobsNodeName
        {
            get
            {
                return Destination.ToString() + "JOBS";
            }
        }

        private void InitializeControls()
        {
            try
            {
                JobTimePrompt.Initialize();
                PopulateDevices();
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
            }
        }

        private void PopulateDevices()
        {
            Common.API.Configuration config = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.TMProfile, this.CurrentLocation);

            DataTable queues = new DataTable();
            queues = config.GetOMSOrOSMDevices(Destination);
            DataRow sourceRow = queues.NewRow();

            ddlDestination.DataSource = queues;
            ddlDestination.DataBind(); 
        }

        private void PopulateControls()
        {
            try
            {
                if (JobsDoc != null)
                {
                    XmlElement jobXml = GetJob(JobId);

                    JobTimePrompt.JobTime = jobXml.GetAttribute("time");

                    if (JobTimePrompt.JobTime.ToLower() != "always")
                    {
                        chkDuring.Checked = true;
                    }

                    lblUnchangableDestination.Text = jobXml.GetAttribute("destination");
                    lblUnchangableDestination.Visible = true;
                    ddlDestination.Visible = false;

                    if (jobXml.Attributes["enabled"] == null)
                    {
                        jobXml.SetAttribute("enabled", "true");
                        chkIsEnabled.Checked = true;
                    }
                    else
                    {
                        if (jobXml.Attributes["enabled"].Value.ToString().ToLower() == "true")
                        {
                            chkIsEnabled.Checked = true;
                        }
                        else if (jobXml.Attributes["enabled"].Value.ToString().ToLower() == "false")
                        {
                            chkIsEnabled.Checked = false;
                        }
                        else
                        {
                            jobXml.SetAttribute("enabled", "true");
                            chkIsEnabled.Checked = true;
                        }
                    }

                    if (jobXml.Attributes["routeunpaidorders"] == null)
                    {
                        jobXml.SetAttribute("routeunpaidorders", "true");
                        chkRouteUnpaidOrders.Checked = true;
                    }
                    else
                    {
                        if (jobXml.Attributes["routeunpaidorders"].Value.ToString().ToLower() == "true")
                        {
                            chkRouteUnpaidOrders.Checked = true;
                        }
                        else if (jobXml.Attributes["routeunpaidorders"].Value.ToString().ToLower() == "false")
                        {
                            chkRouteUnpaidOrders.Checked = false;
                        }
                        else
                        {
                            jobXml.SetAttribute("routeunpaidorders", "true");
                            chkRouteUnpaidOrders.Checked = true;
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
            }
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

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            if (SaveJob())
            {
                //Persist changes made to the db.
                NEXTEP.Gateway.Common.API.Configuration config = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);
                config.Update(JobsDoc, "Saving OMS Jobs");
                if (Request.QueryString["mySystem"] == "true")
                    Response.Redirect($"~/Web/SystemManagement/Shared/OMSJobs.aspx?destination={Destination.ToString()}&mySystem=true", false);
                else
                    Response.Redirect($"~/Web/SystemManagement/Shared/OMSJobs.aspx?destination={Destination.ToString()}", false);
            }
        }

        private bool CheckBusinessRules()
        {
            if (JobTimePrompt.JobTime.Length == 0 && chkDuring.Checked)
            {
                MasterPage.NotificationPrompt.AddNotificationError("If during option is checked, Time is required.");
                return false;
            }

            return true;
        }

        private bool SaveJob()
        {
            try
            {
                if (CheckBusinessRules())
                {
                    string timeValue = string.Empty;

                    if (chkDuring.Checked)
                    {
                        timeValue = JobTimePrompt.JobTime;
                    }
                    else
                    {
                        //if during is not checked, use the Always record that is automatically added to the time prompt.
                        timeValue = "Always";
                    }

                    if (JobId.Length > 0)
                    {
                        XmlElement jobXml = GetJob(JobId);
                        if (lblUnchangableDestination.Visible)
                        {
                            jobXml.SetAttribute("destination", lblUnchangableDestination.Text);
                        }
                        else
                        {
                            jobXml.SetAttribute("destination", ddlDestination.SelectedItem.Value);
                        }

                        jobXml.SetAttribute("time", timeValue);
                        jobXml.SetAttribute("enabled", chkIsEnabled.Checked.ToString().ToLower());
                        jobXml.SetAttribute("routeunpaidorders", chkRouteUnpaidOrders.Checked.ToString().ToLower());
                    }
                    else
                    {
                        XmlElement jobsXml = (XmlElement)JobsDoc.SelectSingleNode("//" + JobsNodeName);
                        if (jobsXml == null)
                        {
                            //add the jobs xml if it doesn't already exist
                            jobsXml = JobsDoc.CreateElement(JobsNodeName);
                            JobsDoc.DocumentElement.AppendChild(jobsXml);
                        }

                        XmlElement jobXml = JobsDoc.CreateElement(JobNodeName);
                        jobXml.SetAttribute("time", timeValue);
                        jobXml.SetAttribute("type", string.Empty);
                        jobXml.SetAttribute("destination", ddlDestination.SelectedItem.Value);
                        jobXml.SetAttribute("id", System.Guid.NewGuid().ToString());
                        jobXml.SetAttribute("enabled", chkIsEnabled.Checked.ToString().ToLower());
                        jobXml.SetAttribute("routeunpaidorders", chkRouteUnpaidOrders.Checked.ToString().ToLower());

                        jobsXml.AppendChild(jobXml);

                        JobId = jobXml.GetAttribute("id");
                    }
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
                return false;
            }
        }


        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["mySystem"] == "true")
                Response.Redirect($"~/Web/SystemManagement/Shared/OMSJobs.aspx?destination={Destination.ToString()}&mySystem=true" , false);
            else
                Response.Redirect($"~/Web/SystemManagement/Shared/OMSJobs.aspx?destination={Destination.ToString()}", false);
        }

        protected void JobCriteriaGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            jobCriteriaGrid.DataSource = GetJobsCriteria(JobId);
        }

        private DataTable GetJobsCriteria(string jobId)
        {
            DataTable jobCriteriaTable = new DataTable();
            try
            {

                if (jobId.Length > 0)
                {
                    jobCriteriaTable.Columns.Add("id");
                    jobCriteriaTable.Columns.Add("type");
                    jobCriteriaTable.Columns.Add("name");
                    jobCriteriaTable.Columns.Add("operator");
                    jobCriteriaTable.Columns.Add("value");

                    if (JobsDoc != null)
                    {
                        XmlNode jobXml = GetJob(JobId);
                        if (jobXml.ChildNodes.Count > 0)
                        {
                            foreach (XmlElement criteriaXml in jobXml.ChildNodes)
                            {
                                if (criteriaXml.GetAttribute("id").Length > 0)
                                {
                                    DataRow criteriaRow = jobCriteriaTable.NewRow();
                                    criteriaRow["id"] = criteriaXml.GetAttribute("id");
                                    criteriaRow["type"] = criteriaXml.GetAttribute("type");
                                    criteriaRow["name"] = criteriaXml.GetAttribute("name");
                                    criteriaRow["operator"] = criteriaXml.GetAttribute("operator");
                                    criteriaRow["value"] = criteriaXml.GetAttribute("value");
                                    jobCriteriaTable.Rows.Add(criteriaRow);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
            }

            return jobCriteriaTable;

        }

        private XmlElement GetJob(string jobId)
        {
            return (XmlElement)JobsDoc.SelectSingleNode("//" + JobNodeName + "[@id='" + jobId + "']");
        }

        private XmlElement GetJobCriteria(string jobCriteriaId)
        {
            return (XmlElement)JobsDoc.SelectSingleNode("//CRITERIA[@id='" + jobCriteriaId + "']");
        }

        protected void JobCriteriaGrid_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                OMSJobCriteriaEditForm userControl = (OMSJobCriteriaEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                if (this.IsReadOnly || !ValuesAreValid(userControl))
                {
                    e.Canceled = true;
                    return;
                }

                XmlElement jobCriteria = GetJobCriteria(userControl.Id);
                jobCriteria.SetAttribute("value", userControl.Value);
                jobCriteria.SetAttribute("name", userControl.Name);
                jobCriteria.SetAttribute("type", userControl.Type);
                jobCriteria.SetAttribute("operator", userControl.Operator);

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        protected void JobCriteriaGrid_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                Guid jobCriteriaId = new Guid((e.Item as GridDataItem).GetDataKeyValue("id").ToString());

                XmlNode jobCriteria = GetJobCriteria(jobCriteriaId.ToString());

                jobCriteria.ParentNode.RemoveChild(jobCriteria);

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        protected void JobCriteriaGrid_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                OMSJobCriteriaEditForm userControl = (OMSJobCriteriaEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                if (this.IsReadOnly || !ValuesAreValid(userControl))
                {
                    e.Canceled = true;
                    return;
                }

                //need to update the xml here, 
                XmlElement ele = JobsDoc.CreateElement("CRITERIA");

                ele.SetAttribute("name", userControl.Name);
                ele.SetAttribute("type", userControl.Type);
                ele.SetAttribute("operator", userControl.Operator);
                ele.SetAttribute("value", userControl.Value);
                ele.SetAttribute("id", System.Guid.NewGuid().ToString());

                XmlNode jobXml = JobsDoc.SelectSingleNode("//" + JobNodeName + "[@id='" + JobId + "']");

                jobXml.AppendChild(ele);

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        private bool ValuesAreValid(OMSJobCriteriaEditForm enteredValues)
        {
            string error = enteredValues.GetValidationError();
            if (error.Length > 0)
            {
                AddNotificationError(error);
                return false;
            }
            return true;
        }

        public string GetOperatorDisplayValue(object sender)
        {
            switch ((String)sender)
            {
                case "0":
                    return "=";

                case "1":
                    return "!=";

                case "2":
                    return "If Exists";

                default:
                    return string.Empty;
            }
        }

        public string GetTypeDisplayValue(object sender)
        {
            return Enum.Parse(typeof(CriteriaType), (String)sender).ToString();
        }

        public string GetValueDisplayValue(object sender)
        {
            switch ((string)sender)
            {
                case "DineIn":
                    return "Dine In";
                case "TakeOut":
                    return "Take Out";
                default:
                    return (string)sender;
            }
        }


        protected void JobCriteriaGrid_CancelCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                Logger.Publish(ex);
            }
        }

        //This will be fired if the user clicked add new criteria before they click ok for the
        // job itself. Meaning, they are adding a  job and  job criteria at the same time.
        protected void JobCriteriaGrid_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "InitInsert")
            {
                if (!SaveJob())
                {
                    e.Canceled = true;
                }
            }
        }

        #endregion
    }
}
