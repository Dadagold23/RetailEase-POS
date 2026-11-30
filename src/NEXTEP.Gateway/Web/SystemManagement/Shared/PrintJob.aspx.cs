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
	public partial class PrintJob : BasePage
	{
        //Kitchen, Label, Ticket, Prep, Item are all applicable for Route Unpaid Orders
        private string[] _validRouteUnpaidOrderTypes = { "2", "8", "9", "10", "14" };

        protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (!IsPostBack)
				{
					InitializeControls();
					if (Request.QueryString["Id"] != null)
					{
						PrintJobId = Request.QueryString["Id"].ToString();
						
						PopulateControls(PrintJobId);
						ddlType.Enabled = false;
					}
					else
					{
						PrintJobId = string.Empty;
					}
					
					ddlType.Focus();
				}
				Session["SelectedPrintJobType"] = ddlType.SelectedValue;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError(ex.ToString());
			}
		}

		private void InitializeControls()
		{
			try
			{
				PrintJobTimePrompt.PrintJobs = (XmlDocument)Session["PrintJobs"];
				
				PopulateType();
				PopulatePrintQueues();

				ddlType.Attributes.Add("onChange", "return OnSelectedIndexChanged();");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError(ex.ToString());
			}
		}

		private void PopulatePrintQueues()
		{
			try
			{
                Locations currentLocation = Locations.GetLocation(Session["LocationId"].ToString());
                Common.API.Configuration config = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.TMProfile, currentLocation);

				DataTable printQueues = new DataTable();
				printQueues = config.GetPrintQueues();
				DataRow sourceRow = printQueues.NewRow();
				sourceRow["Name"] = "SOURCE";

				printQueues.Rows.Add(sourceRow);

				ddlDestination.DataSource = printQueues;
				ddlDestination.DataBind();
			}
			catch (Exception ex)
			{
				AddNotificationError(ex.ToString());
				Logger.Publish(ex);
			}
		}

		private void PopulateType()
		{
			try
			{
				ddlType.Items.Add(new ListItem("", ""));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Customer, "0"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Report, "1"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Kitchen, "2"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Coupon, "3"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.VOID, "4"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.NeedAssistance, "5"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Gratuity, "6"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.PreAuthorization, "7"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Label, "8"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Ticket, "9"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.Prep, "10"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.ClockInOut, "11"));
                ddlType.Items.Add(new ListItem(Resources.PrintJobs.DriverAssignment, "12"));
                ddlType.Items.Add(new ListItem(Resources.PrintJobs.DriverSettlement, "13"));

                ddlType.Items.Add(new ListItem(Resources.PrintJobs.Item, "14"));
                ddlType.Items.Add(new ListItem(Resources.PrintJobs.CashDrop, "15"));
                ddlType.Items.Add(new ListItem(Resources.PrintJobs.Payout, "16"));
                ddlType.Items.Add(new ListItem(Resources.PrintJobs.AccountBalance, "17"));
                ddlType.Items.Add(new ListItem(Resources.PrintJobs.LockerOpen, "18"));
				ddlType.Items.Add(new ListItem(Resources.PrintJobs.BarcodeOrder, "19"));
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError(ex.ToString());    
			}
		}

		private void PopulateControls(string printJobId)
		{
			try
			{
				if (Session["PrintJobs"] != null)
				{
					XmlNode printJob = GetPrintJob(printJobId);

					PrintJobTimePrompt.PrintJobTime = XmlUtility.GetAttributeValue(printJob, "time");

					if (PrintJobTimePrompt.PrintJobTime.ToLower() != "always")
					{
						chkDuring.Checked = true;
					}

                    ListItem selectedItem = ddlType.Items.FindByValue(XmlUtility.GetAttributeValue(printJob, "type"));
                    selectedItem.Selected = true;

                    try
                    {
                        //We prepend two underscores in the xml for the destination printer. When displaying, remove the values.
                        ListItem selectedPrintQueue = ddlDestination.Items.FindByValue(XmlUtility.GetAttributeValue(printJob, "destination").Replace("__", ""));
                        selectedPrintQueue.Selected = true;
                    }
                    catch (Exception e)
                    {
                        Logger.Publish(e);
                        AddNotificationError("Unable to match the Print Job destination to a valid Print Queue.  Please try again.  Contact support if this error persists.");
                    }

                    if (printJob.Attributes["enabled"] == null)
                    {
                        XmlElement printJobElement = (XmlElement)printJob;
                        printJobElement.SetAttribute("enabled", "true");
                        chkIsEnabled.Checked = true;
                    }
                    else
                    {
                        if (printJob.Attributes["enabled"].Value.ToString().ToLower() == "true")
                        {
                            chkIsEnabled.Checked = true;
                        }
                        else if (printJob.Attributes["enabled"].Value.ToString().ToLower() == "false")
                        {
                            chkIsEnabled.Checked = false;
                        }
                        else
                        {
                            XmlElement printJobElement = (XmlElement)printJob;
                            printJobElement.SetAttribute("enabled", "true");
                            chkIsEnabled.Checked = true;
                        }
                    }

                    if (printJob.Attributes["routeunpaidorders"] == null)
                    {
                        XmlElement printJobElement = (XmlElement)printJob;
                        printJobElement.SetAttribute("routeunpaidorders", "true");
                        chkRouteUnpaidOrders.Checked = true;
                    }
                    else
                    {
                        if (printJob.Attributes["routeunpaidorders"].Value.ToString().ToLower() == "true")
                        {
                            chkRouteUnpaidOrders.Checked = true;
                        }
                        else if (printJob.Attributes["routeunpaidorders"].Value.ToString().ToLower() == "false")
                        {
                            chkRouteUnpaidOrders.Checked = false;
                        }
                        else
                        {
                            XmlElement printJobElement = (XmlElement)printJob;
                            printJobElement.SetAttribute("routeunpaidorders", "true");
                            chkRouteUnpaidOrders.Checked = true;
                        }
                    }

                }
            }
			catch (Exception ex)
			{
				Logger.Publish(ex);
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
					return Common.Enumerations.Permissions.MySystem_PrintJobs;
				}
			}
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
		}

		protected void btnOK_Click(object sender, EventArgs e)
		{
			if (SavePrintJob())
			{
				//Persist changes made to the db.
				NEXTEP.Gateway.Common.API.Configuration printJobs = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.PrintJobs, this.CurrentLocation);
				printJobs.Update((XmlDocument)Session["PrintJobs"], "Saving Print Jobs");
				if(Request.QueryString["mySystem"] == "true")
					Response.Redirect("~/Web/SystemManagement/Shared/PrintJobs.aspx?mySystem=true", false);
				else
					Response.Redirect("~/Web/SystemManagement/Shared/PrintJobs.aspx", false);
			}
		}

		private bool CheckBusinessRules()
		{
			if (PrintJobTimePrompt.PrintJobTime.Length == 0 && chkDuring.Checked)
			{
				MasterPage.NotificationPrompt.AddNotificationError("If during option is checked, Time is required.");
				return false;
			}

			if (ddlType.SelectedItem.Text.Length == 0)
			{
				AddNotificationError("Type is required.");
				return false;
			}

			if (ddlDestination.Items.Count == 0 || ddlDestination.SelectedItem.Text.Length == 0)
			{
				AddNotificationError("Destination is required.");
				return false;
			}

			return true;
		}
        
        private bool IsRouteUnpaidOrderType(string printJobType)
        {
            return _validRouteUnpaidOrderTypes.Contains(printJobType.Trim());
        }

		private bool SavePrintJob()
		{
			try
			{
				if (CheckBusinessRules())
				{
					string timeValue = string.Empty;

					if (chkDuring.Checked)
					{
						timeValue = PrintJobTimePrompt.PrintJobTime;
					}
					else
					{
						//if during is not checked, use the Always record that is automatically added to the time prompt.
						timeValue = "Always";
					}

					if (PrintJobId.Length > 0)
					{
						//We're editing an existing print job.
						XmlNode printJob = GetPrintJob(PrintJobId);

						printJob.Attributes["type"].Value = ddlType.SelectedItem.Value;
						printJob.Attributes["destination"].Value = "__" + ddlDestination.SelectedItem.Value;
						printJob.Attributes["time"].Value = timeValue;
                        if (printJob.Attributes["enabled"] == null)
                        {
                            XmlElement printJobElement = (XmlElement)printJob;
                            printJobElement.SetAttribute("enabled", chkIsEnabled.Checked.ToString().ToLower());
                        }
                        else
                        {
                            printJob.Attributes["enabled"].Value = chkIsEnabled.Checked.ToString().ToLower();
                        }

                        if (IsRouteUnpaidOrderType(ddlType.SelectedItem.Value))
                        {
                            if (printJob.Attributes["routeunpaidorders"] == null)
                            {
                                XmlElement printJobElement = (XmlElement)printJob;
                                printJobElement.SetAttribute("routeunpaidorders", chkRouteUnpaidOrders.Checked.ToString().ToLower());
                            }
                            else
                            {
                                printJob.Attributes["routeunpaidorders"].Value = chkRouteUnpaidOrders.Checked.ToString().ToLower();
                            }
                        }
                        else
                        {
                            printJob.Attributes.RemoveNamedItem("routeunpaidorders");
                        }

                    }
                    else
					{
						//add

						XmlDocument configuration = (XmlDocument)Session["PrintJobs"];
						XmlElement printJob = configuration.CreateElement("PRINTJOB");

						XmlNode printRules = configuration.SelectSingleNode("//PRINTRULES");

						if (printRules == null)
						{
							//Construct the print jobs xml needed for this save. 

							XmlElement el = (XmlElement)configuration.AppendChild(configuration.CreateElement("PRINTRULES"));

							XmlElement printJobs = configuration.CreateElement("PRINTJOBS");

							el.AppendChild(printJobs);

							AddAttributesToPrintJob(configuration, printJob);

							printJob.Attributes["id"].Value = System.Guid.NewGuid().ToString();

						}
						else
						{
							if (configuration.SelectSingleNode("//PRINTJOBS") == null)
							{
								XmlElement printJobs = configuration.CreateElement("PRINTJOBS");
								printRules.AppendChild(printJobs);
							}

							if (printJob.Attributes.Count == 0)
							{
								AddAttributesToPrintJob(configuration, printJob);
							}

							printJob.Attributes["id"].Value = System.Guid.NewGuid().ToString();
						}

						printJob.Attributes["time"].Value = timeValue;
						printJob.Attributes["type"].Value = ddlType.SelectedItem.Value;
						printJob.Attributes["destination"].Value = "__" + ddlDestination.SelectedItem.Value;
                        if (printJob.Attributes["enabled"] == null)
                        {
                            XmlElement printJobElement = (XmlElement)printJob;
                            printJobElement.SetAttribute("enabled", chkIsEnabled.Checked.ToString().ToLower());
                        }
                        else
                        {
                            printJob.Attributes["enabled"].Value = chkIsEnabled.Checked.ToString().ToLower();
                        }

                        if (IsRouteUnpaidOrderType(ddlType.SelectedItem.Value))
                        {
                            if (printJob.Attributes["routeunpaidorders"] == null)
                            {
                                XmlElement printJobElement = (XmlElement)printJob;
                                printJobElement.SetAttribute("routeunpaidorders", chkRouteUnpaidOrders.Checked.ToString().ToLower());
                            }
                            else
                            {
                                printJob.Attributes["routeunpaidorders"].Value = chkRouteUnpaidOrders.Checked.ToString().ToLower();
                            }
                        }
                        else
                        {
                            printJob.RemoveAttribute("routeunpaidorders");
                        }

                        XmlNode printJobNode = configuration.SelectSingleNode("//PRINTJOBS");
						printJobNode.AppendChild(printJob);
						PrintJobId = printJob.Attributes["id"].Value;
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
				Logger.Publish(ex);
				AddNotificationError(ex.ToString());
				return false;
			}
		}

		private void AddAttributesToPrintJob(XmlDocument configuration, XmlElement printJob)
		{
			XmlAttribute printJobId = configuration.CreateAttribute("id");
			XmlAttribute printJobTime = configuration.CreateAttribute("time");
			XmlAttribute printJobType = configuration.CreateAttribute("type");
			XmlAttribute printJobDestination = configuration.CreateAttribute("destination");

			printJob.Attributes.Append(printJobId);
			printJob.Attributes.Append(printJobTime);
			printJob.Attributes.Append(printJobType);
			printJob.Attributes.Append(printJobDestination);

		}

		protected void btnCancelEdit_Click(object sender, EventArgs e)
		{
			if (Request.QueryString["mySystem"] == "true")
				Response.Redirect("~/Web/SystemManagement/Shared/PrintJobs.aspx?mySystem=true", false);
			else
				Response.Redirect("~/Web/SystemManagement/Shared/PrintJobs.aspx", false);
		}

		protected void PrintJobCriteriaGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			PrintJobCriteriaGrid.DataSource = GetPrintJobsCriteria(PrintJobId);
		}

		private DataTable GetPrintJobsCriteria(string printJobId)
		{
			DataTable printJobCriteria = new DataTable();
			try
			{
				
				if (printJobId.Length > 0)
				{
					printJobCriteria.Columns.Add("id");
					printJobCriteria.Columns.Add("type");
					printJobCriteria.Columns.Add("name");
					printJobCriteria.Columns.Add("operator");
					printJobCriteria.Columns.Add("value");

					if (Session["PrintJobs"] != null)
					{
						XmlNode printJob = GetPrintJob(printJobId);
						if (printJob.ChildNodes.Count > 0)
						{
							foreach (XmlNode criteria in printJob.ChildNodes)
							{
								if (XmlUtility.GetAttributeValue(criteria, "id").Length > 0)
								{
									DataRow printJobCriteriaRow = printJobCriteria.NewRow();
									printJobCriteriaRow["id"] = XmlUtility.GetAttributeValue(criteria, "id");
									printJobCriteriaRow["type"] = XmlUtility.GetAttributeValue(criteria, "type");
									printJobCriteriaRow["name"] = XmlUtility.GetAttributeValue(criteria, "name");
									printJobCriteriaRow["operator"] = XmlUtility.GetAttributeValue(criteria, "operator");
									printJobCriteriaRow["value"] = XmlUtility.GetAttributeValue(criteria, "value");
									printJobCriteria.Rows.Add(printJobCriteriaRow);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError(ex.ToString());
			}

			return printJobCriteria;
			
		}

		private string PrintJobId
		{
			get 
			{
				if (Session["PrintJobId"] != null)
				{
					return Session["PrintJobId"].ToString();
				}
				else
				{
					return string.Empty;
				}
				
			}
			set 
			{ 
				Session["PrintJobId"] = value; 
			}
		}

		private XmlNode GetPrintJob(string printJobId)
		{
			XmlNode printJob = null;
			try
			{
				//Get the node from the temp copy of the print jobs session value.
				XmlDocument printJobs = (XmlDocument)Session["PrintJobs"];
				printJob = printJobs.SelectSingleNode("//PRINTJOB[@id='" + printJobId + "']");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError(ex.ToString());
			}
			return printJob;
			
		}

		private XmlNode GetPrintJobCriteria(string printJobCriteriaId)
		{
			XmlNode printJob = null;
			try
			{
				//Get the node from the temp copy of the print jobs session.
				XmlDocument printJobs = (XmlDocument)Session["PrintJobs"];
				printJob = printJobs.SelectSingleNode("//CRITERIA[@id='" + printJobCriteriaId + "']");
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError(ex.ToString());
			}
			return printJob;

		}

		protected void PrintJobCriteriaGrid_UpdateCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				PrintJobCriteriaEditForm userControl = (PrintJobCriteriaEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

				if (this.IsReadOnly || !ValuesAreValid(userControl))
				{
					e.Canceled = true;
					return;
				}

				XmlNode printJobCriteria = GetPrintJobCriteria(userControl.Id);

				printJobCriteria.Attributes["value"].Value = userControl.Value;
				printJobCriteria.Attributes["name"].Value = userControl.Name;
				printJobCriteria.Attributes["type"].Value = userControl.Type;
				printJobCriteria.Attributes["operator"].Value = userControl.Operator;
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				AddNotificationError(ex.ToString());
				Logger.Publish(ex);
			}
		}

		protected void PrintJobCriteriaGrid_DeleteCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}

				Guid printJobCriteriaId = new Guid((e.Item as GridDataItem).GetDataKeyValue("id").ToString());
				
				XmlNode printJobCriteria = GetPrintJobCriteria(printJobCriteriaId.ToString());

				printJobCriteria.ParentNode.RemoveChild(printJobCriteria);

			}
			catch (Exception ex)
			{
				e.Canceled = true;
				AddNotificationError(ex.ToString());
				Logger.Publish(ex);
			}
		}

		protected void PrintJobCriteriaGrid_InsertCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				PrintJobCriteriaEditForm userControl = (PrintJobCriteriaEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

				if (this.IsReadOnly || !ValuesAreValid(userControl))
				{
					e.Canceled = true;
					return;
				}
				
				//need to update the xml here, 
				XmlDocument configuration = (XmlDocument)Session["PrintJobs"];
				XmlElement ele = configuration.CreateElement("CRITERIA");

				ele.SetAttribute("name", userControl.Name);
				ele.SetAttribute("type", userControl.Type);
				ele.SetAttribute("operator", userControl.Operator);
				ele.SetAttribute("value", userControl.Value);
				ele.SetAttribute("id", System.Guid.NewGuid().ToString());

				XmlNode printJob = configuration.SelectSingleNode("//PRINTJOB[@id='" + PrintJobId + "']");

				printJob.AppendChild(ele);

			}
			catch (Exception ex)
			{
				e.Canceled = true;
				AddNotificationError(ex.ToString());
				Logger.Publish(ex);
			}
		}

		private bool ValuesAreValid(PrintJobCriteriaEditForm enteredValues)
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
			string operatorValue = (String)sender;

			switch (operatorValue)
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
			string operatorValue = (String)sender;

			switch (operatorValue)
			{
				case "0":
					return "Attribute";

				case "1":
					return "Device Type";

				case "2":
					return "Category";

				case "3":
					return "Event";

				case "4":
					return "Order Type";

				case "5":
					return "Device Name";

				case "6":
					return "Origin";

                case "7":
                    return "Receipt Delivery";

                case "8":
                    return "Unfulfilled Items Only";

                default:
					return string.Empty;
			}
		}

		public string GetValueDisplayValue(object type, object value)
		{
			string val = (string)value;
			string typeValue = (String)type;

			if (typeValue == "6")
			{
				switch (val)
				{
					case "1":
						return "Kiosk";
					case "2":
						return "DTD";
					case "3":
						return "Web";
					case "5":
						return "POS";
					default:
						return val;
				}
			}
			else if (typeValue == "7")
			{
				switch (val)
				{
					case "0":
						return "Print";
					case "1":
						return "Email";
					case "2":
						return "None";
					default:
						return val;
				}
			}
			else
			{
				switch (val)
				{
					case "DineIn":
						return "Dine In";
					case "TakeOut":
						return "Take Out";
					default:
						return val;
				}
			}
		}

	   
		protected void PrintJobCriteriaGrid_CancelCommand(object sender, GridCommandEventArgs e)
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
		//print job itself. Meaning, they are adding a print job and print job criteria at the same time.
		protected void PrintJobCriteriaGrid_ItemCommand(object source, GridCommandEventArgs e)
		{
			if (e.CommandName == "InitInsert")
			{
				if (!SavePrintJob())
				{
					e.Canceled = true;
				}
				else
				{
					ddlType.Enabled = false;
				}
			}
		} 

		#endregion
	}
}
