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
    public partial class PromotionAvailabilityPrompt : BaseUserControl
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

            //timeRow.Visible = chkTimeAvailable.Checked;
            //timeRowSeperator.Visible = chkTimeAvailable.Checked;
            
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
                AvailabilityId = string.Empty;
            }
            //LoadItems();
        }

        private XmlNode GetAvailability(string availabilityId)
        {
            XmlNode availabilityNode = null;
            try
            {
                //Get the node from the temp copy of the print jobs session value.
                availabilityNode = PromotionsDoc.SelectSingleNode("//AVAILABILITY[@id='" + availabilityId + "']");
            }
            catch (Exception ex)
            {
                MasterPage.NotificationPrompt.AddNotificationError(ex.ToString());
            }
            return availabilityNode;

        }

        private void Edit(string availabilityId)
        {
            if (ReadOnly)
                return;
            try
            {
                AvailabilityId = availabilityId;
                XmlNode availabilityNode = GetAvailability(availabilityId);
                
                txtTimeAlias.Text = XmlUtility.GetAttributeValue(availabilityNode, "name");
                string startTime = XmlUtility.GetAttributeValue(availabilityNode, "from");
                if (startTime.Length > 0)
                {
                    txtStartDate.SelectedDate = Convert.ToDateTime(startTime);
                }

                string endTime = XmlUtility.GetAttributeValue(availabilityNode, "to");
                if (endTime.Length > 0)
                {
                    txtEndDate.SelectedDate = Convert.ToDateTime(endTime);
                }

                XmlElement availabilityElement = (XmlElement)availabilityNode;


                chkTimeAvailable.Checked = (availabilityElement.GetAttribute("usetimeofday").ToLower() == "true");
                if (chkTimeAvailable.Checked)
                {
                    pickerFromTime.SelectedDate = DateTime.Parse(availabilityElement.GetAttribute("timeofdayfrom"));
                    pickerToTime.SelectedDate = DateTime.Parse(availabilityElement.GetAttribute("timeofdayto"));
                }

                chkMonday.Checked = (availabilityElement.GetAttribute("monday").ToLower() == "true");
                chkTuesday.Checked = (availabilityElement.GetAttribute("tuesday").ToLower() == "true");
                chkWednesday.Checked = (availabilityElement.GetAttribute("wednesday").ToLower() == "true");
                chkThursday.Checked = (availabilityElement.GetAttribute("thursday").ToLower() == "true");
                chkFriday.Checked = (availabilityElement.GetAttribute("friday").ToLower() == "true");
                chkSaturday.Checked = (availabilityElement.GetAttribute("saturday").ToLower() == "true");
                chkSunday.Checked = (availabilityElement.GetAttribute("sunday").ToLower() == "true");

                //hdnPrintJobTimeId.Value = XmlUtility.GetAttributeValue(printJobTime, "id");
                mpePopup.Show();
                
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void Delete(string availabilityId)
        {
            if (ReadOnly)
                return;
            try
            {
                XmlElement printJobTime = (XmlElement)GetAvailability(availabilityId);

                XmlDocument promotionsDoc = null;
                promotionsDoc = PromotionsDoc;
                List<AvailabilityGridStruct> dataSource = new List<AvailabilityGridStruct>();
                foreach (XmlElement availabilityElement in promotionsDoc.DocumentElement.SelectNodes("AVAILABILITY"))
                {
                    if (Guid.Parse(availabilityElement.GetAttribute("id")) == Guid.Parse(printJobTime.GetAttribute("id")))
                    {
                        promotionsDoc.DocumentElement.RemoveChild(availabilityElement);
                        continue;
                    }
                    else
                    {
                        AvailabilityGridStruct availabilityItem = new AvailabilityGridStruct();
                        string guidString = availabilityElement.GetAttribute("id");
                        availabilityItem.ID = new Guid(guidString);
                        availabilityItem.Text = availabilityElement.GetAttribute("name");
                        availabilityItem.From = DateTime.Parse(availabilityElement.GetAttribute("from"));
                        availabilityItem.To = DateTime.Parse(availabilityElement.GetAttribute("to"));

                        availabilityItem.UseTimeOfDay = (availabilityElement.GetAttribute("usetimeofday").ToLower() == "true");
                        if (availabilityItem.UseTimeOfDay)
                        {
                            availabilityItem.TimeofDayFrom = DateTime.Parse(availabilityElement.GetAttribute("timeofdayfrom"));
                            availabilityItem.TimeofDayTo = DateTime.Parse(availabilityElement.GetAttribute("timeofdayto"));
                        }

                        availabilityItem.Weekdays = new bool[7];
                        availabilityItem.Weekdays[0] = (availabilityElement.GetAttribute("monday").ToLower() == "true");
                        availabilityItem.Weekdays[1] = (availabilityElement.GetAttribute("tuesday").ToLower() == "true");
                        availabilityItem.Weekdays[2] = (availabilityElement.GetAttribute("wednesday").ToLower() == "true");
                        availabilityItem.Weekdays[3] = (availabilityElement.GetAttribute("thursday").ToLower() == "true");
                        availabilityItem.Weekdays[4] = (availabilityElement.GetAttribute("friday").ToLower() == "true");
                        availabilityItem.Weekdays[5] = (availabilityElement.GetAttribute("saturday").ToLower() == "true");
                        availabilityItem.Weekdays[6] = (availabilityElement.GetAttribute("sunday").ToLower() == "true");

                        dataSource.Add(availabilityItem);
                    }
                }

                PromotionsDoc = promotionsDoc;
                LoadItems();
                if (cmbPrintJobTime.SelectedValue == availabilityId)
                {
                    cmbPrintJobTime.ClearSelection();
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

        private DataTable GetAvailabilities()
        {
            DataTable availabilityTable = new DataTable();
            availabilityTable.Columns.Add("Name");
            availabilityTable.Columns.Add("Id");

            DataRow printJobTimeBlank = availabilityTable.NewRow();
            printJobTimeBlank["Name"] = string.Empty;
            printJobTimeBlank["Id"] = string.Empty;

            availabilityTable.Rows.Add(printJobTimeBlank);
    
            XmlNodeList availabilities = PromotionsDoc.SelectNodes("//AVAILABILITY");
            if (availabilities.Count > 0)
            {
                foreach (XmlNode availability in availabilities)
                {
                    DataRow availabilityRow = availabilityTable.NewRow();
                    availabilityRow["Name"] = availability.Attributes["name"].Value;
                    availabilityRow["Id"] = availability.Attributes["id"].Value;
                    availabilityTable.Rows.Add(availabilityRow);
                }
            }


            return availabilityTable;
        }

        /// <summary>
        /// reload the item classes and set none as selected
        /// </summary>
        private void LoadItems()
        {
            cmbPrintJobTime.DataSource = GetAvailabilities();
            cmbPrintJobTime.DataBind();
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

        private string AvailabilityId
        {
            get 
            {
                if (Session["AvailabilityId"] != null)
                {
                    return Session["AvailabilityId"].ToString();
                }
                else
                {
                    return string.Empty;
                }
                
            }
            set 
            { 
                Session["AvailabilityId"] = value; 
            }
        }

        public string SelectedAvailabilityName
        {
            get
            {
                string item = cmbPrintJobTime.Text;
                return item;
            }
        }

        //This property must be set before using this control.
        public XmlDocument PromotionsDoc
        {
            get
            {
                XmlDocument promotionsDoc = null;
                if (Session["promotionsXml"] == null)
                {
                    //Load the file
                    NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, CurrentLocation);

                    promotionsDoc = config.Get();

                    Session["promotionsXML"] = promotionsDoc;
                }
                else
                {
                    promotionsDoc = (XmlDocument)Session["promotionsXML"];
                }
                return promotionsDoc;
            }
            set
            {
                Session["promotionsXML"] = value;
            }
        }

        //private void AddAlwaysTimeRecord()
        //{
        //    bool alwaysEntryFound = false;
        //    XmlNodeList printJobTimeEntries = PromotionsDoc.SelectNodes("//TIME");
               
        //    foreach (XmlNode printJobTimeEntry in printJobTimeEntries)
        //    {
        //        if (printJobTimeEntry.Attributes["name"] != null && printJobTimeEntry.Attributes["name"].Value.ToLower() == "always")
        //        {
        //            alwaysEntryFound = true;
        //        }
        //    }
        //    if (!alwaysEntryFound)
        //    {
        //        //adding a new 'Always' print job time.
        //        XmlElement printJobTime = PromotionsDoc.CreateElement("TIME");

        //        if (PromotionsDoc.SelectSingleNode("//PRINTRULES") == null)
        //        {
        //            //Construct the print job time xml needed for this save. 

        //            XmlElement el = (XmlElement)PromotionsDoc.AppendChild(PromotionsDoc.CreateElement("PRINTRULES"));

        //            el.AppendChild(printJobTime);

        //            AddAttributesToPrintJobTime(PromotionsDoc, printJobTime);
        //        }

        //        printJobTime.Attributes["id"].Value = System.Guid.NewGuid().ToString();
        //        printJobTime.Attributes["name"].Value = "Always";
        //        printJobTime.Attributes["start"].Value = "00:00";
        //        printJobTime.Attributes["end"].Value = "23:59";

        //        XmlNode printRules = PromotionsDoc.SelectSingleNode("//PRINTRULES");
        //        printRules.AppendChild(printJobTime);
        //    }
        //}

        public struct AvailabilityGridStruct
        {
            public Guid ID
            { get; set; }
            public String Text
            { get; set; }
            public DateTime From
            { get; set; }
            public DateTime To
            { get; set; }
            public Boolean UseTimeOfDay
            { get; set; }
            public DateTime TimeofDayFrom
            { get; set; }
            public DateTime TimeofDayTo
            { get; set; }
            public bool[] Weekdays
            { get; set; }
        }

        protected void TextValidate(object source, ServerValidateEventArgs args)
        {
            bool valid = true;
            lblError.Visible = false;
            string newName = args.Value;
            XmlDocument promotionsDoc = PromotionsDoc;

            foreach (XmlElement availabilityElement in promotionsDoc.DocumentElement.SelectNodes("AVAILABILITY"))
            {
                if (availabilityElement.GetAttribute("name") == newName && AvailabilityId != availabilityElement.GetAttribute("id"))
                {
                    lblError.Visible = true;
                    valid = false;
                }
            }
            args.IsValid = valid;
        }

        protected void btnPopupOk_Click(object sender, EventArgs e)
        {
            if (lblError.Visible == false)
            {
                //lblError.Visible = false;
                AvailabilityGridStruct newAvailability = new AvailabilityGridStruct();
                if (AvailabilityId != string.Empty)
                {
                    newAvailability.ID = new Guid(AvailabilityId);
                }
                else
                {
                    newAvailability.ID = Guid.NewGuid();
                }
                newAvailability.Text = txtTimeAlias.Text.Replace(@"'",@"");
                string from = string.Empty;
                from = txtStartDate.SelectedDate.ToString();//.Text + " 00:00:00";
                newAvailability.From = DateTime.Parse(from);
                string to = string.Empty;
                to = txtEndDate.SelectedDate.ToString();//.Text + " 00:00:00";
                newAvailability.To = DateTime.Parse(to);
                bool useTimeRange = chkTimeAvailable.Checked;
                newAvailability.UseTimeOfDay = useTimeRange;
                if(useTimeRange && pickerFromTime.SelectedDate is DateTime && pickerToTime.SelectedDate is DateTime)
                {
                    
                    DateTime timeOfDayFrom = (DateTime)pickerFromTime.SelectedDate;
                    DateTime timeOfDayTo = (DateTime)pickerToTime.SelectedDate;
                    newAvailability.TimeofDayFrom = timeOfDayFrom;
                    newAvailability.TimeofDayTo = timeOfDayTo;
                }
                newAvailability.Weekdays = new bool[7];

                newAvailability.Weekdays[0] = chkMonday.Checked;
                newAvailability.Weekdays[1] = chkTuesday.Checked;
                newAvailability.Weekdays[2] = chkWednesday.Checked;
                newAvailability.Weekdays[3] = chkThursday.Checked;
                newAvailability.Weekdays[4] = chkFriday.Checked;
                newAvailability.Weekdays[5] = chkSaturday.Checked;
                newAvailability.Weekdays[6] = chkSunday.Checked;

                XmlDocument promotionsDoc = PromotionsDoc;
                List<AvailabilityGridStruct> dataSource = new List<AvailabilityGridStruct>();
                dataSource.Add(newAvailability);
                foreach (XmlElement availabilityElement in promotionsDoc.DocumentElement.SelectNodes("AVAILABILITY"))
                {
                    AvailabilityGridStruct availabilityItem = new AvailabilityGridStruct();
                    string guidString = availabilityElement.GetAttribute("id");
                    if (AvailabilityId != string.Empty && AvailabilityId == guidString)
                    {
                        continue; //We just added this as newAvailability, don't add a duplicate record
                    }
                    availabilityItem.ID = new Guid(guidString);
                    availabilityItem.Text = availabilityElement.GetAttribute("name");
                    availabilityItem.From = DateTime.Parse(availabilityElement.GetAttribute("from"));
                    availabilityItem.To = DateTime.Parse(availabilityElement.GetAttribute("to"));

                    availabilityItem.UseTimeOfDay = (availabilityElement.GetAttribute("usetimeofday").ToLower() == "true");
                    if(availabilityItem.UseTimeOfDay)
                    {
                        availabilityItem.TimeofDayFrom = DateTime.Parse(availabilityElement.GetAttribute("timeofdayfrom"));
                        availabilityItem.TimeofDayTo = DateTime.Parse(availabilityElement.GetAttribute("timeofdayto"));
                    }

                    availabilityItem.Weekdays = new bool[7];
                    availabilityItem.Weekdays[0] = (availabilityElement.GetAttribute("monday").ToLower() == "true");
                    availabilityItem.Weekdays[1] = (availabilityElement.GetAttribute("tuesday").ToLower() == "true");
                    availabilityItem.Weekdays[2] = (availabilityElement.GetAttribute("wednesday").ToLower() == "true");
                    availabilityItem.Weekdays[3] = (availabilityElement.GetAttribute("thursday").ToLower() == "true");
                    availabilityItem.Weekdays[4] = (availabilityElement.GetAttribute("friday").ToLower() == "true");
                    availabilityItem.Weekdays[5] = (availabilityElement.GetAttribute("saturday").ToLower() == "true");
                    availabilityItem.Weekdays[6] = (availabilityElement.GetAttribute("sunday").ToLower() == "true");

                    dataSource.Add(availabilityItem);
                    //if (availabilityItem.Text == newAvailability.Text)
                    //{
                    //    lblError.Visible = true;
                    //}
                }

                XmlElement newAvailabilityElement = promotionsDoc.CreateElement("AVAILABILITY");
                newAvailabilityElement.SetAttribute("id", newAvailability.ID.ToString());
                newAvailabilityElement.SetAttribute("name", newAvailability.Text);
                newAvailabilityElement.SetAttribute("from", newAvailability.From.ToString());
                newAvailabilityElement.SetAttribute("to", newAvailability.To.ToString());

                newAvailabilityElement.SetAttribute("usetimeofday", newAvailability.UseTimeOfDay.ToString().ToLower());
                if(newAvailability.UseTimeOfDay)
                {
                    newAvailabilityElement.SetAttribute("timeofdayfrom", newAvailability.TimeofDayFrom.ToString());
                    newAvailabilityElement.SetAttribute("timeofdayto", newAvailability.TimeofDayTo.ToString());
                }

                newAvailabilityElement.SetAttribute("monday", newAvailability.Weekdays[0].ToString().ToLower());
                newAvailabilityElement.SetAttribute("tuesday", newAvailability.Weekdays[1].ToString().ToLower());
                newAvailabilityElement.SetAttribute("wednesday", newAvailability.Weekdays[2].ToString().ToLower());
                newAvailabilityElement.SetAttribute("thursday", newAvailability.Weekdays[3].ToString().ToLower());
                newAvailabilityElement.SetAttribute("friday", newAvailability.Weekdays[4].ToString().ToLower());
                newAvailabilityElement.SetAttribute("saturday", newAvailability.Weekdays[5].ToString().ToLower());
                newAvailabilityElement.SetAttribute("sunday", newAvailability.Weekdays[6].ToString().ToLower());


                if (AvailabilityId != string.Empty)
                {
                    //we need to replace an element rather than keep adding it.
                    foreach (XmlElement availabilityElement in promotionsDoc.DocumentElement.SelectNodes("AVAILABILITY"))
                    {
                        if (availabilityElement.GetAttribute("id") == AvailabilityId)
                        {
                            promotionsDoc.DocumentElement.RemoveChild(availabilityElement);
                            break;
                        }
                    }
                    promotionsDoc.DocumentElement.AppendChild(newAvailabilityElement);
                }
                else
                {
                    promotionsDoc.DocumentElement.AppendChild(newAvailabilityElement);
                }

                PromotionsDoc = promotionsDoc;
                LoadItems();
                SetSelectedValue(newAvailability.ID.ToString());
            }
            else
            {
                mpePopup.Show();
            }
            AvailabilityId = string.Empty;
        }

        public void SetSelectedValue(string availabilityId)
        {
            LoadItems();
            RadComboBoxItem item = cmbPrintJobTime.FindItemByValue(availabilityId);
            //cmbPrintJobTime.ClearSelection();
            if (item != null && !String.IsNullOrEmpty(item.Text))
            {
                item.Selected = true;
                cmbPrintJobTime.SelectedIndex = item.Index;
            }
        }

        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            AvailabilityId = string.Empty;
        }

        protected void chkTimeAvailable_CheckedChanged(object sender, EventArgs e)
        {
            timeRow.Visible = ((CheckBox)sender).Checked;
            timeRowSeperator.Visible = ((CheckBox)sender).Checked;
        }
    }
}