// Print Job Time Prompt - used to select, add, update, and delete print job time entries. 
// 1/5/2012 - N. Luft
// 
// To use this control, set the PrintJobs property with the XmlDocument containing
// the print jobs that have been defined. 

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
    public partial class PrintJobTimePrompt : BaseUserControl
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

        protected void Page_Load(object sender, EventArgs e)
        {
            cmbPrintJobTime.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPrintJobTime_SelectedIndexChanged);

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
            else
            {
                PrintJobTimeId = string.Empty;
            }
        }

        private XmlNode GetPrintJobTime(string printJobTimeId)
        {
            XmlNode printJobTime = null;
            try
            {
                //Get the node from the temp copy of the print jobs session value.
                printJobTime = PrintJobs.SelectSingleNode("//TIME[@id='" + printJobTimeId + "']");
            }
            catch (Exception ex)
            {
                MasterPage.NotificationPrompt.AddNotificationError(ex.ToString());
            }
            return printJobTime;

        }

        private void Edit(string printJobTimeId)
        {
            if (ReadOnly)
                return;
            try
            {
                XmlNode printJobTime = GetPrintJobTime(printJobTimeId);
                
                txtTimeAlias.Text = XmlUtility.GetAttributeValue(printJobTime, "name");
                string startTime = XmlUtility.GetAttributeValue(printJobTime, "start");
                if (startTime.Length > 0)
                {
                    radStartTime.SelectedDate = Convert.ToDateTime(startTime);
                }

                string endTime = XmlUtility.GetAttributeValue(printJobTime, "end");
                if (endTime.Length > 0)
                {
                    radEndTime.SelectedDate = Convert.ToDateTime(endTime);
                }

                hdnPrintJobTimeId.Value = XmlUtility.GetAttributeValue(printJobTime, "id");
                mpePopup.Show();
                
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void Delete(string printJobTimeId)
        {
            if (ReadOnly)
                return;
            try
            {
                if (CheckBusinessRulesDelete(printJobTimeId))
                {
                    XmlNode printJobTime = GetPrintJobTime(printJobTimeId);
                    printJobTime.ParentNode.RemoveChild(printJobTime);
                    
                    LoadItems();
                    if (cmbPrintJobTime.SelectedValue == printJobTimeId)
                    {
                        cmbPrintJobTime.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        void cmbPrintJobTime_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                ibNewPrintJobTime.Visible = !ReadOnly;
                cmbPrintJobTime.Enabled = Enabled;
                ibNewPrintJobTime.Enabled = Enabled;
            }

            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private DataTable GetPrintJobTimes()
        {
            DataTable printJobTimes = new DataTable();
            printJobTimes.Columns.Add("Name");
            printJobTimes.Columns.Add("Id");

            DataRow printJobTimeBlank = printJobTimes.NewRow();
            printJobTimeBlank["Name"] = string.Empty;
            printJobTimeBlank["Id"] = string.Empty;

            printJobTimes.Rows.Add(printJobTimeBlank);
    
            XmlNodeList printJobTimeEntries = PrintJobs.SelectNodes("//TIME");
            if (printJobTimeEntries.Count > 0)
            {
                foreach(XmlNode printJobTimeEntry in printJobTimeEntries)
                {
                    DataRow printJobTime = printJobTimes.NewRow();
                    printJobTime["Name"] = printJobTimeEntry.Attributes["name"].Value;
                    printJobTime["Id"] = printJobTimeEntry.Attributes["id"].Value;
                    printJobTimes.Rows.Add(printJobTime);
                }
            }
            

            return printJobTimes;
        }

        /// <summary>
        /// reload the item classes and set none as selected
        /// </summary>
        private void LoadItems()
        {
            cmbPrintJobTime.DataSource = GetPrintJobTimes();
            cmbPrintJobTime.DataBind();
        }


        /// <summary>
        /// get/set the selectd print job time
        /// </summary>
        public string PrintJobTime
        {
            get
            {
                if (cmbPrintJobTime.SelectedItem != null && cmbPrintJobTime.SelectedItem.Text.Length > 0 )
                {
                    return cmbPrintJobTime.SelectedItem.Text;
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
                    cmbPrintJobTime.SelectedIndex = 0;
                }
                else
                {
                    RadComboBoxItem cmbItem;

                    cmbPrintJobTime.ClearSelection();
                    cmbItem = cmbPrintJobTime.FindItemByText(value);
                    if (cmbItem != null)
                    {
                        cmbItem.Selected = true;
                    }
                }
            }
        }

        private Boolean CheckBusinessRulesDelete(string printJobTimeId)
        {
            
            XmlNode printJobTime = GetPrintJobTime(printJobTimeId);
            XmlNodeList printJobTimeEntries = PrintJobs.SelectNodes("//PRINTJOB[@time='" + XmlUtility.GetAttributeValue(printJobTime, "name") + "']");
            if (printJobTime.Attributes["name"].Value.ToLower() == "always")
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("The 'Always' time record is reserved and may not be deleted.");
                return false;
            }
            
            if (printJobTimeEntries.Count > 0)
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("Unable to delete, this print job time entry is in use by a print job.");
                return false;
            }

            return true;
        }

        private Boolean CheckBusinessRules(string printJobTimeId)
        {
            if (txtTimeAlias.Text.Length == 0)
            {
                this.MasterPage.NotificationPrompt.AddNotificationError("Time name is required.");
                return false;
            }

            XmlNodeList printJobTimeEntries = PrintJobs.SelectNodes("//TIME[@name='" + txtTimeAlias.Text + "']");
            if (printJobTimeEntries.Count > 0)
            { 
                //Check if there are any entries with the same name.
                if(printJobTimeId.Length == 0)
                {
                    //We're adding a new record, and found an existing record using this name
                    this.MasterPage.NotificationPrompt.AddNotificationError("Unable to add print job time entry. This time name is already in use.");
                    return false;
                }
                else
                {
                    //We're updating the record. Look for a record that is not this print job time record with the same name. 
                    foreach (XmlNode printJobTimeEntry in printJobTimeEntries)
                    {
                        if (XmlUtility.GetAttributeValue(printJobTimeEntry, "id") != printJobTimeId)
                        {
                            this.MasterPage.NotificationPrompt.AddNotificationError("Unable to update print job time entry. This time name is already in use.");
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

        protected void cmbPrintJobTime_ItemDataBound(object sender, RadComboBoxItemEventArgs e)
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

        protected void cmbPrintJobTime_DataBound(object sender, EventArgs e)
        {
        }

        protected void cmbPrintJobTime_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
        }

        protected void cmbPrintJobTime_PreRender(object sender, EventArgs e)
        {
        }

        private string PrintJobTimeId
        {
            get 
            {
                if (Session["PrintJobTimeId"] != null)
                {
                    return Session["PrintJobTimeId"].ToString();
                }
                else
                {
                    return string.Empty;
                }
                
            }
            set 
            { 
                Session["PrintJobTimeId"] = value; 
            }
        }

        //This property must be set before using this control.
        public XmlDocument PrintJobs
        {
            get
            {
                if (Session["PrintJobTimePromptPrintJobs"] != null)
                {
                    return (XmlDocument)Session["PrintJobTimePromptPrintJobs"];
                }
                else
                {
                    return new XmlDocument();
                }
            }
            set
            {
                Session["PrintJobTimePromptPrintJobs"] = value;
                AddAlwaysTimeRecord();
                LoadItems();
            }
        }

        private void AddAlwaysTimeRecord()
        {
            bool alwaysEntryFound = false;
            XmlNodeList printJobTimeEntries = PrintJobs.SelectNodes("//TIME");
               
            foreach (XmlNode printJobTimeEntry in printJobTimeEntries)
            {
                if (printJobTimeEntry.Attributes["name"] != null && printJobTimeEntry.Attributes["name"].Value.ToLower() == "always")
                {
                    alwaysEntryFound = true;
                }
            }
            if (!alwaysEntryFound)
            {
                //adding a new 'Always' print job time.
                XmlElement printJobTime = PrintJobs.CreateElement("TIME");
                
                if (PrintJobs.DocumentElement != null && !PrintJobs.DocumentElement.HasChildNodes)
                {
                    //Control for PrintRules documents already existing without properly formed 'always' element
                    PrintJobs.DocumentElement.AppendChild(printJobTime);
                    AddAttributesToPrintJobTime(PrintJobs, printJobTime);
                }
                if (PrintJobs.SelectSingleNode("//PRINTRULES") == null)
                {
                    //Construct the print job time xml needed for this save. 

                    XmlElement el = (XmlElement)PrintJobs.AppendChild(PrintJobs.CreateElement("PRINTRULES"));

                    el.AppendChild(printJobTime);

                    AddAttributesToPrintJobTime(PrintJobs, printJobTime);
                }

                printJobTime.Attributes["id"].Value = System.Guid.NewGuid().ToString();
                printJobTime.Attributes["name"].Value = "Always";
                printJobTime.Attributes["start"].Value = "00:00";
                printJobTime.Attributes["end"].Value = "23:59";

                XmlNode printRules = PrintJobs.SelectSingleNode("//PRINTRULES");
                printRules.AppendChild(printJobTime);
            }
        }

        protected void btnPopupOk_Click(object sender, EventArgs e)
        {
            if (CheckBusinessRules(hdnPrintJobTimeId.Value))
            {
                if (hdnPrintJobTimeId.Value.Length > 0)
                {
                    //We're editing an existing print job time record.
                    XmlNode printJobTime = GetPrintJobTime(hdnPrintJobTimeId.Value);

                    printJobTime.Attributes["name"].Value = txtTimeAlias.Text;
                    printJobTime.Attributes["start"].Value = radStartTime.SelectedDate.Value.ToString("HH:mm"); //stored in military format
                    printJobTime.Attributes["end"].Value = radEndTime.SelectedDate.Value.ToString("HH:mm"); //stored in military format
                }
                else
                {
                    //adding a new print job time.
                    XmlElement printJobTime = PrintJobs.CreateElement("TIME");
                    
                    if (PrintJobs.SelectSingleNode("//PRINTRULES") == null)
                    {
                        //Construct the print job time xml needed for this save. 

                        XmlElement el = (XmlElement)PrintJobs.AppendChild(PrintJobs.CreateElement("PRINTRULES"));

                        el.AppendChild(printJobTime);

                        AddAttributesToPrintJobTime(PrintJobs, printJobTime);
                    }

                    if (printJobTime.Attributes.Count == 0)
                    {
                        AddAttributesToPrintJobTime(PrintJobs, printJobTime);
                    }

                    printJobTime.Attributes["id"].Value = System.Guid.NewGuid().ToString();
                    printJobTime.Attributes["name"].Value = txtTimeAlias.Text;
                    printJobTime.Attributes["start"].Value = radStartTime.SelectedDate.Value.ToString("HH:mm");
                    printJobTime.Attributes["end"].Value = radEndTime.SelectedDate.Value.ToString("HH:mm");

                    XmlNode printRules = PrintJobs.SelectSingleNode("//PRINTRULES");
                    printRules.AppendChild(printJobTime);
                    hdnPrintJobTimeId.Value = printJobTime.Attributes["id"].Value;
                    
                }
                LoadItems();
                SetSelectedValue(hdnPrintJobTimeId.Value);
            }
            txtTimeAlias.Text = "";
            radStartTime.Clear();
            radEndTime.Clear();
            hdnPrintJobTimeId.Value = string.Empty;
        }

        private void SetSelectedValue(string printJobTimeId)
        {
            RadComboBoxItem item = cmbPrintJobTime.FindItemByValue(printJobTimeId);
            cmbPrintJobTime.ClearSelection();
            if (item != null)
            {
                item.Selected = true;
            }
        }

        private void AddAttributesToPrintJobTime(XmlDocument configuration, XmlElement printJobTime)
        {
            XmlAttribute printJobTimeId = configuration.CreateAttribute("id");
            XmlAttribute printJobTimeName = configuration.CreateAttribute("name");
            XmlAttribute printJobTimeStart = configuration.CreateAttribute("start");
            XmlAttribute printJobTimeEnd = configuration.CreateAttribute("end");

            printJobTime.Attributes.Append(printJobTimeId);
            printJobTime.Attributes.Append(printJobTimeName);
            printJobTime.Attributes.Append(printJobTimeStart);
            printJobTime.Attributes.Append(printJobTimeEnd);

        }

        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {

        }
    }
}