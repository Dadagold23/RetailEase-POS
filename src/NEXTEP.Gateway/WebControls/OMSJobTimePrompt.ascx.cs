// OMS Job Time Prompt - used to select, add, update, and delete OMS job time entries. 
// 7/18/2013 - S. Merollis implementing N. Luft
// 
// To use this control, set the OMSJobs property with the XmlDocument containing
// the OMS jobs that have been defined. 

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebControls
{
    public partial class OMSJobTimePrompt : BaseUserControl
    {
        public bool ReadOnly
        {
            get
            {
                if (ViewState["ReadOnly"] == null)
                {
                    ViewState["ReadOnly"] = false;
                }

                return (bool)ViewState["ReadOnly"];
            }
            set
            {
                ViewState["ReadOnly"] = value;
            }
        }

        public int TextColWidth
        {
            get
            {
                if (ViewState["TextColWidth"] == null)
                {
                    ViewState["TextColWidth"] = 100;
                }

                return (int)ViewState["TextColWidth"];
            }
            set
            {
                ViewState["TextColWidth"] = value;
            }
        }

        public bool Enabled
        {
            get
            {
                if (ViewState["Enabled"] == null)
                {
                    ViewState["Enabled"] = true;
                }

                return (bool)ViewState["Enabled"];
            }
            set
            {
                ViewState["Enabled"] = value;
            }
        }

        private NEXTEP.Common.Enumerations.DestinationType Destination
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
            cmbOMSJobTime.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbOMSJobTime_SelectedIndexChanged);

            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveDelete);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveEdit);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSaveNew);

            if (Page.IsPostBack)
            {
                //check the postback args for the savedelete or saveedit
                if (Request.Form["__EVENTTARGET"] != null)
                {
                    if (Request.Form["__EVENTTARGET"] == btnSaveEdit.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Edit(arg);
                    }
                    else if (Request.Form["__EVENTTARGET"] == btnSaveDelete.ClientID)
                    {
                        string arg = Request.Form["__EVENTARGUMENT"];
                        Delete(arg);
                    }
                }
            }
        }

        private XmlElement GetJobTime(string jobTimeId)
        {
            XmlElement jobTimeXml = null;
            try
            {
                //Get the node from the temp copy of the jobs session value.
                jobTimeXml = (XmlElement)JobsDoc.SelectSingleNode("//TIME[@id='" + jobTimeId + "']");
            }
            catch (Exception ex)
            {
                MasterPage.NotificationPrompt.AddNotificationError(ex.ToString());
            }
            return jobTimeXml;

        }

        private void Edit(string jobTimeId)
        {
            if (ReadOnly)
                return;
            try
            {
                XmlElement jobTime = GetJobTime(jobTimeId);

                txtTimeAlias.Text = jobTime.GetAttribute("name");
                string startTime = jobTime.GetAttribute("start");
                if (startTime.Length > 0)
                {
                    radStartTime.SelectedDate = Convert.ToDateTime(startTime);
                }

                string endTime = jobTime.GetAttribute("end");
                if (endTime.Length > 0)
                {
                    radEndTime.SelectedDate = Convert.ToDateTime(endTime);
                }

                hdnOMSJobTimeId.Value = jobTime.GetAttribute("id");
                mpePopup.Show();

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void Delete(string jobTimeId)
        {
            if (ReadOnly)
                return;
            try
            {
                if (CheckBusinessRulesDelete(jobTimeId))
                {
                    XmlNode jobTime = GetJobTime(jobTimeId);
                    jobTime.ParentNode.RemoveChild(jobTime);

                    LoadItems();
                    if (cmbOMSJobTime.SelectedValue == jobTimeId)
                    {
                        cmbOMSJobTime.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        void cmbOMSJobTime_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                ibNewOMSJobTime.Visible = !ReadOnly;
                cmbOMSJobTime.Enabled = Enabled;
                ibNewOMSJobTime.Enabled = Enabled;
            }

            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private DataTable GetJobTimes()
        {
            DataTable jobTimesTable = new DataTable();
            jobTimesTable.Columns.Add("Name");
            jobTimesTable.Columns.Add("Id");

            DataRow jobTimeRow = jobTimesTable.NewRow();
            jobTimeRow["Name"] = string.Empty;
            jobTimeRow["Id"] = string.Empty;

            jobTimesTable.Rows.Add(jobTimeRow);

            XmlNodeList jobTimeEntries = JobsDoc.SelectNodes("//TIME");
            if (jobTimeEntries.Count > 0)
            {
                foreach (XmlNode jobTimeEntry in jobTimeEntries)
                {
                    jobTimeRow = jobTimesTable.NewRow();
                    jobTimeRow["Name"] = jobTimeEntry.Attributes["name"].Value;
                    jobTimeRow["Id"] = jobTimeEntry.Attributes["id"].Value;
                    jobTimesTable.Rows.Add(jobTimeRow);
                }
            }


            return jobTimesTable;
        }

        /// <summary>
        /// reload the item classes and set none as selected
        /// </summary>
        private void LoadItems()
        {
            cmbOMSJobTime.DataSource = GetJobTimes();
            cmbOMSJobTime.DataBind();
        }


        /// <summary>
        /// get/set the selected job time
        /// </summary>
        public string JobTime
        {
            get
            {
                if (cmbOMSJobTime.SelectedItem != null && cmbOMSJobTime.SelectedItem.Text.Length > 0)
                {
                    return cmbOMSJobTime.SelectedItem.Text;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if (value == String.Empty)
                {
                    cmbOMSJobTime.SelectedIndex = 0;
                }
                else
                {
                    RadComboBoxItem cmbItem;

                    cmbOMSJobTime.ClearSelection();
                    cmbItem = cmbOMSJobTime.FindItemByText(value);
                    if (cmbItem != null)
                    {
                        cmbItem.Selected = true;
                    }
                }
            }
        }

        private Boolean CheckBusinessRulesDelete(string jobTimeId)
        {

            XmlElement jobTime = GetJobTime(jobTimeId);
            XmlNodeList jobTimeEntries = JobsDoc.SelectNodes("//" + Destination.ToString() + "JOB[@time='" + XmlUtility.GetAttributeValue(jobTime, "name") + "']");
            if (jobTime.Attributes["name"].Value.ToLower() == "always")
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("The 'Always' time record is reserved and may not be deleted.");
                return false;
            }

            if (jobTimeEntries.Count > 0)
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("Unable to delete, this " + Destination.ToString() + " job time entry is in use by another job.");
                return false;
            }

            return true;
        }

        private Boolean CheckBusinessRules(string jobTimeId)
        {
            if (txtTimeAlias.Text.Length == 0)
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("Time name is required.");
                return false;
            }

            XmlNodeList jobTimeEntries = JobsDoc.SelectNodes("//TIME[@name='" + txtTimeAlias.Text + "']");
            if (jobTimeEntries.Count > 0)
            {
                //Check if there are any entries with the same name.
                if (jobTimeId.Length == 0)
                {
                    //We're adding a new record, and found an existing record using this name
                    this.MasterPage.NotificationPrompt.AddNotificationError("Unable to add job time entry. This time name is already in use.");
                    return false;
                }
                else
                {
                    //We're updating the record. Look for a record that is not this job time record with the same name. 
                    foreach (XmlElement  jobTimeEntry in jobTimeEntries)
                    {
                        if (jobTimeEntry.GetAttribute("id") != jobTimeId)
                        {
                            this.MasterPage.NotificationPrompt.AddNotificationError("Unable to update job time entry. This time name is already in use.");
                            return false;
                        }
                    }
                }
            }

            if (radStartTime.SelectedDate == null)
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("Start time is required.");
                return false;
            }

            if (radEndTime.SelectedDate == null)
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("End time is required.");
                return false;
            }

            return true;
        }

        protected void cmbOMSJobTime_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
        {
            try
            {
                ImageButton ibDelete = (ImageButton)e.Item.FindControl("ibDelete");
                ImageButton ibEdit = (ImageButton)e.Item.FindControl("ibEdit");

                if (!ReadOnly)
                {
                    string id = ((System.Data.DataRowView)e.Item.DataItem)["id"].ToString();
                    if (id == string.Empty)
                    {
                        ibDelete.Visible = false;
                        ibEdit.Visible = false;
                    }
                    else
                    {
                        ibDelete.OnClientClick = "return Delete('" + id + "');";
                        ibEdit.OnClientClick = "return Edit('" + id + "');";
                    }
                }
                else
                {
                    ibDelete.Visible = false;
                    ibEdit.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void cmbOMSJobTime_DataBound(object sender, EventArgs e)
        {
        }

        protected void cmbOMSJobTime_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
        }

        protected void cmbOMSJobTime_PreRender(object sender, EventArgs e)
        {
        }

        private XmlDocument JobsDoc
        {
            get
            {
                return (XmlDocument)Session["PrintJobs"];
            }
        }

        public void Initialize()
        {
            AddAlwaysTimeRecord();
            LoadItems();
        }

        private void AddAlwaysTimeRecord()
        {
            bool alwaysEntryFound = false;
            XmlNodeList jobTimeEntries = JobsDoc.SelectNodes("//TIME");

            foreach (XmlNode jobTimeEntry in jobTimeEntries)
            {
                if (jobTimeEntry.Attributes["name"] != null && jobTimeEntry.Attributes["name"].Value.ToLower() == "always")
                {
                    alwaysEntryFound = true;
                }
            }
            if (!alwaysEntryFound)
            {
                //adding a new 'Always' job time.
                XmlElement jobTime = JobsDoc.CreateElement("TIME");
                
                jobTime.SetAttribute("id", System.Guid.NewGuid().ToString());
                jobTime.SetAttribute("name", "Always");
                jobTime.SetAttribute("start", "00:00");
                jobTime.SetAttribute("end","23:59");

                XmlNode rules = JobsDoc.SelectSingleNode("//PRINTRULES");
                rules.AppendChild(jobTime);
            }
        }

        protected void btnPopupOk_Click(object sender, EventArgs e)
        {
            if (CheckBusinessRules(hdnOMSJobTimeId.Value))
            {
                if (hdnOMSJobTimeId.Value.Length > 0)
                {
                    //We're editing an existing job time record.
                    XmlElement jobTime = GetJobTime(hdnOMSJobTimeId.Value);

                    jobTime.Attributes["name"].Value = txtTimeAlias.Text;
                    jobTime.Attributes["start"].Value = radStartTime.SelectedDate.Value.ToString("HH:mm"); //stored in military format
                    jobTime.Attributes["end"].Value = radEndTime.SelectedDate.Value.ToString("HH:mm"); //stored in military format
                }
                else
                {
                    //adding a new job time.
                    XmlElement jobTime = JobsDoc.CreateElement("TIME");

                    jobTime.SetAttribute("id",System.Guid.NewGuid().ToString());
                    jobTime.SetAttribute("name", txtTimeAlias.Text);
                    jobTime.SetAttribute("start", radStartTime.SelectedDate.Value.ToString("HH:mm"));
                    jobTime.SetAttribute("end",radEndTime.SelectedDate.Value.ToString("HH:mm"));

                    XmlNode rules = JobsDoc.SelectSingleNode("//PRINTRULES");
                    rules.AppendChild(jobTime);
                    hdnOMSJobTimeId.Value = jobTime.Attributes["id"].Value;

                }
                LoadItems();
                SetSelectedValue(hdnOMSJobTimeId.Value);
            }
            txtTimeAlias.Text = "";
            radStartTime.Clear();
            radEndTime.Clear();
            hdnOMSJobTimeId.Value = string.Empty;
        }

        private void SetSelectedValue(string jobTimeId)
        {
            RadComboBoxItem item = cmbOMSJobTime.FindItemByValue(jobTimeId);
            cmbOMSJobTime.ClearSelection();
            if (item != null)
            {
                item.Selected = true;
            }
        }

        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {

        }
    }
}