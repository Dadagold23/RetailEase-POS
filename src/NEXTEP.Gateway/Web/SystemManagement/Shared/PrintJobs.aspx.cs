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
    public partial class PrintJobs : BasePage
    {
       private NEXTEP.Gateway.Common.API.Configuration _printJobs;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                FillPrintJobs();    
                Common.API.Users.SetLastModule(User.Identity.Name, "SystemManagement");
            }

            if (!CurrentUser.IsNEXTEPUser)
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_PrintJobs) == Common.Enumerations.PermissionRights.ReadOnly)
                {
                    btnSave.Visible = false;
                    btnAddNewPrintJob.Visible = false;
                }
            }
        }

        protected void EditPrintJob(object sender, EventArgs e)
        {
            LinkButton btnEdit = sender as LinkButton;
            GridDataItem item = btnEdit.NamingContainer as GridDataItem;
            if (Request.QueryString["mySystem"] == "true")
                Response.Redirect($"~/Web/SystemManagement/Shared/PrintJob.aspx?Id={item.GetDataKeyValue("id").ToString()}&mySystem=true");
            else
                Response.Redirect($"~/Web/SystemManagement/Shared/PrintJob.aspx?Id={item.GetDataKeyValue("id").ToString()}");
        }

        protected void PrintJobs_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            PrintJobsGrid.DataSource = GetPrintJobs();
        }

        private DataTable GetPrintJobs()
        {
            DataTable printJobs = new DataTable();
            try
            { 
                XmlNodeList printJobRecords;

                printJobs.Columns.Add("id");
                printJobs.Columns.Add("enabled");
                printJobs.Columns.Add("text");
                printJobs.Columns.Add("criteria");

                printJobRecords = ((XmlDocument)Session["PrintJobs"]).SelectNodes("//PRINTJOB");

                foreach (XmlNode printJobRecord in printJobRecords)
                {
                    GetPrintJobCriteriaText(printJobRecord);
                    if (XmlUtility.GetAttributeValue(printJobRecord, "id").Length > 0)
                    {
                        DataRow printJobRow = printJobs.NewRow();
                        printJobRow["id"] = XmlUtility.GetAttributeValue(printJobRecord, "id");
                        printJobRow["enabled"] = XmlUtility.GetAttributeValue(printJobRecord, "enabled");
                        printJobRow["text"] = GetPrintJobText(XmlUtility.GetAttributeValue(printJobRecord, "type"), XmlUtility.GetAttributeValue(printJobRecord, "time"), XmlUtility.GetAttributeValue(printJobRecord, "destination").Replace("__", ""));
                        printJobRow["criteria"] = GetPrintJobCriteriaText(printJobRecord);
                        printJobs.Rows.Add(printJobRow);
                    }
                }
            }

            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return printJobs;
        }

        protected void PrintJobsGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridDataItem)
                {
                    GridDataItem item = e.Item as GridDataItem;

                    // Populate the toggle buttons.
                    PopulateRowControls(item);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

        }

        private string GetPrintJobCriteriaText(XmlNode printJob)
        {
            string criteriaString = String.Empty;
            bool firstCriterionFlag = true;
            bool multipleCriteriaFlag = false;
            
            foreach (XmlNode criterion in printJob)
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

                    CriteriaType ctype = (CriteriaType)Enum.Parse(typeof(CriteriaType), criterion.Attributes["type"].Value);

                    switch(ctype)
                    {
                        case CriteriaType.UnfulfilledItemsOnly:
                            criteriaString += "Unfulfilled Items Only";
                            break;
                        default:
                            criteriaString += Enum.Parse(typeof(CriteriaType), criterion.Attributes["type"].Value).ToString() + " ";

                            if ((criterion.Attributes["name"].Value != null) && (criterion.Attributes["name"].Value.ToString().Length > 0))
                            {
                                criteriaString += criterion.Attributes["name"].Value.ToString() + " ";
                            }
                            criteriaString += GetOperatorByAttribute(criterion.Attributes["operator"].Value) + " ";
                            criteriaString += GetValueByAttribute(criterion.Attributes["type"].Value, criterion.Attributes["value"].Value) + " ";
                            break;
                    }

                    multipleCriteriaFlag = true;
                }
            }
            if (criteriaString.Length > 83)
            {
                criteriaString = criteriaString.Substring(0, 80) + "...";
            }
            return criteriaString;
        }

        private string GetPrintJobText(string type, string time, string destination)
        { 
            //We want to display the user friendly text for the type + 'at ' + [destination] + 'always'/'during ' + [time]
            StringBuilder printJobText = new StringBuilder();
            printJobText.Append(GetPrintTypeValue(type));
            printJobText.Append(" at ");
            printJobText.Append(destination);
            if (time.ToLower() == "always")
            {
                printJobText.Append(" always");
            }
            else
            {
                printJobText.Append(" during ");
                printJobText.Append(time);
            }
            
            return printJobText.ToString();
        }

        //Return the friendly type text from the resource file for print jobs.
        private string GetPrintTypeValue(string printTypeEnumeration)
        {
            switch (printTypeEnumeration)
            { 
                case "0":
                    return Resources.PrintJobs.Customer;
                    
                case "1":
                    return Resources.PrintJobs.Report;

                case "2":
                    return Resources.PrintJobs.Kitchen;

                case "3":
                    return Resources.PrintJobs.Coupon;

                case "4":
                    return Resources.PrintJobs.VOID;

                case "5":
                    return Resources.PrintJobs.NeedAssistance;

                case "6":
                    return Resources.PrintJobs.Gratuity;

                case "7":
                    return Resources.PrintJobs.PreAuthorization;

                case "8":
                    return Resources.PrintJobs.Label;

                case "9":
                    return Resources.PrintJobs.Ticket;

                case "10":
                    return Resources.PrintJobs.Prep;

                case "11":
                    return Resources.PrintJobs.ClockInOut;
                case "12":
                    return Resources.PrintJobs.DriverAssignment;
                case "13":
                    return Resources.PrintJobs.DriverSettlement;

                case "14":
                    return Resources.PrintJobs.Item;

                case "15":
                    return Resources.PrintJobs.CashDrop;
                case "16":
                    return Resources.PrintJobs.Payout;
                case "17":
                    return Resources.PrintJobs.AccountBalance;
                case "18":
                    return Resources.PrintJobs.LockerOpen;
				case "19":
					return Resources.PrintJobs.BarcodeOrder;
				default:
                    return string.Empty;

            }  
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

		private string GetValueByAttribute(string type, string attribute)
        {
			switch (type)
			{
				case "6":
					switch (attribute)
					{
						case "1":
							return "Kiosk ";
						case "2":
							return "DTD ";
						case "3":
							return "Web ";
						case "5":
							return "POS ";
						default:
							return attribute;
					}
				case "7":
					switch (attribute)
					{
						case "0":
							return "Print";
						case "1":
							return "Email";
						case "2":
							return "None";
						default:
							return null;
					}
				case "4":
					switch (attribute)
					{
						case "DineIn":
							return "Dine In";
						case "TakeOut":
							return "Take Out";
						default:
							return null;
					}
				default:
					return attribute;
			}
        }

        protected void PrintJobsGrid_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                Guid printJobId = new Guid((e.Item as GridDataItem).GetDataKeyValue("id").ToString());

                XmlNode printJob = ((XmlDocument)Session["PrintJobs"]).SelectSingleNode("//PRINTJOB[@id='" + printJobId.ToString() + "']");

                printJob.ParentNode.RemoveChild(printJob);

                _printJobs = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);
                _printJobs.Update((XmlDocument)Session["PrintJobs"], "Print Jobs: Deleting Job");
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
                Logger.Publish(ex);
            }
        }

        private void PopulateRowControls(GridDataItem row)
        {
            ImageButton oImageButton = (ImageButton)row["EnableCol"].FindControl("lnkEnable");
            // Show enabled by default... if it is explicitly disabled, show it disabled.
            oImageButton.ImageUrl = oImageButton.AlternateText.ToLower() == "false" ? "~/Images/Disable.png" : "~/Images/enable.png";
            oImageButton.ToolTip = oImageButton.AlternateText.ToLower() == "false" ? "Off" : "On";
            if (!CurrentUser.IsNEXTEPUser)
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_PrintJobs) == Common.Enumerations.PermissionRights.ReadOnly)
                {
                    LinkButton link2 = (LinkButton)row["EnableCol"].FindControl("PrintJobLink");
                    link2.Enabled = false;
                }
            }
        }

        private void ShowEnabled(GridDataItem row)
        {
            ImageButton oImageButton = (ImageButton)row["EnableCol"].FindControl("lnkEnable");
            oImageButton.ImageUrl = "~/Images/enable.png";
        }


        private void ShowDisabled(GridDataItem row)
        {
            ImageButton oImageButton = (ImageButton)row["EnableCol"].FindControl("lnkEnable");
            oImageButton.ImageUrl = "~/Images/Disable.png";
        }


        /// <summary>
        /// This will be triggered if the user tries to toggle an item.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        protected void PrintJobsGrid_OnItemCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EnablePrintJob")
                {
                    if (IsReadOnly)
                    {
                        e.Canceled = true;
                        return;
                    }
               
                    // Get the id of the specific print job being toggled.
                    GridDataItem gridDataItem = e.Item as GridDataItem;
                    if (gridDataItem == null) return;
                    Guid printJobId = new Guid(gridDataItem.GetDataKeyValue("id").ToString());

                    // Retrieve the print job stored in the session.
                    XmlDocument xmlDocument = (XmlDocument)Session["PrintJobs"];
                    if (xmlDocument == null) return;
                    XmlNode printJob = xmlDocument.SelectSingleNode("//PRINTJOB[@id='" + printJobId + "']");

                    // Toggle the enabled attribute to "true" or "false" for the print job XML node.
                    PrintJobSettings settings = new NEXTEP.Gateway.Common.API.PrintJobSettings(printJob);
                    bool isEnabled = settings.TogglePrintJob();

                    // Update the whole XML document stored in the session before the 'save'.
                    _printJobs = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);
                    _printJobs.Update((XmlDocument)Session["PrintJobs"], "Print Jobs: Toggling Job");

                    // Fix the toggle button.
                    if (isEnabled)
                    {
                        ShowEnabled(gridDataItem);
                    }
                    else
                    {
                        ShowDisabled(gridDataItem);
                    }
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
                Logger.Publish(ex);
            }

        } 

        protected void btnAddNewPrintJob_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["mySystem"] == "true")
            {
                Response.Redirect("~/Web/SystemManagement/Shared/PrintJob.aspx?mySystem=true");
            }
            else
            {
                Response.Redirect("~/Web/SystemManagement/Shared/PrintJob.aspx");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
				//Persist changes made to the db.
                Common.API.Configuration printJobs = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);
				printJobs.Update((XmlDocument)Session["PrintJobs"], "Saving Print Jobs");
                if (Request.QueryString["mySystem"] == "true")
                    Response.Redirect("~/Web/mySystem/Default.aspx", false);
                else
                    Response.Redirect("~/Web/SystemManagement/Shared/PrintJobs.aspx", false);

                
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
                Logger.Publish(ex);
            }
        }

        protected void btnReturnToMenu_Click(object sender, EventArgs e)
        {
            try
            {
                Session.Remove("PrintJobs");
                if (Request.QueryString["mySystem"] == "true")
                {
                    Response.Redirect("~/Web/mySystem/Default.aspx");
                }
                else
                {
                    Response.Redirect("~/Web/SystemManagement/Menu.aspx", false);
                }
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
                Logger.Publish(ex);
            }
        }

        private void FillPrintJobs()
        {
            _printJobs = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);
            Session.Add("PrintJobs", _printJobs.Get());
        }

        protected void Page_PreRender(object o, EventArgs e)
        {
            if (!CurrentUser.IsNEXTEPUser)
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_PrintJobs) == Common.Enumerations.PermissionRights.ReadOnly)
                {
                    PrintJobsGrid.MasterTableView.GetColumn("Delete").Display = false;
                    PrintJobsGrid.MasterTableView.GetColumn("EnableCol").Display = false;
                }
            }
        }

        #region BasePage methods implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get {
                    if (CurrentUser.IsNEXTEPUser)
                    {
                        return Common.Enumerations.Permissions.SystemManagement_Access;
                    }
                    else
                    {
                        return Common.Enumerations.Permissions.MySystem_PrintJobs;
                    }
            }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
        }


        #endregion
    }
}
