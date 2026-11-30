using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Common.Utilities;
using NEXTEP.Gateway.Common.API;
using XmlUtility = NEXTEP.Gateway.Common.Utilities.XmlUtility;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared.PaymentButton
{
	public partial class PaymentButtonLayout : BasePage
	{
		#region Constants

		private const string _XML_DEFAULT_BUTTON_LAYOUT = "xml/paymentbuttons.xml";
		private const string _XML_META_FILEPATH = "xml/paymentbuttons-metadata.xml";
		private const string _EXCEPTION_SAVE = "There was an unexpected exception saving the button layout.";

		#endregion

		#region BasePage Methods Implementation

		/// <summary>
		/// Only users with SystemManagement access can use this screen.
		/// </summary>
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
					return Common.Enumerations.Permissions.MySystem_PosButtonLayout;
				};
			}
		}

		/// <summary>
		/// Empty method.
		/// </summary>
		/// <param name="rights"></param>
		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{

		}

		#endregion

		private string _XmlString
		{
			get
			{
				return ViewState["PaymentButtonXml"].ToString();
			}
			set
			{
				ViewState["PaymentButtonXml"] = value;
			}
		}

		#region Page_load

		/// <summary>
		/// Standard Page_load.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (!Page.IsPostBack)
				{
					// Set the last module being used.
					if (Request.QueryString["mySystem"] == "true")
						Users.SetLastModule(User.Identity.Name, "mySystem");
					else
						Users.SetLastModule(User.Identity.Name, "SystemManagement");

					// Get the location from the base page (which gets it from the sesson).
					Locations location = new Locations(this.LocationId);

					// Read the meta file XML.
					string metaXmlPath = Server.MapPath(_XML_META_FILEPATH);
					string metaXml = ReadFileToEnd(metaXmlPath);

					// Read the default XML path to use for the layout if the XML is not found in the database.
					string defaultXmlPath = Server.MapPath(_XML_DEFAULT_BUTTON_LAYOUT);
					string defaultXml = ReadFileToEnd(defaultXmlPath);

					// Load the JSON from the XML in the database (or the default XML if there is none).
					PaymentButtonConfig paymentButtonConfig = new PaymentButtonConfig(location.CompanyIdentifier, location.LocationId, location.Theme.ThemeName, metaXml, defaultXml);
					string jsonButtonLayout = paymentButtonConfig.Load();

					// Update a hidden text input with the JSON for the button layout.
					txtInput.Text = jsonButtonLayout;

					// Update another hidden input with the JSON for all the buttons.
					string availableButtonsJson = paymentButtonConfig.GetFilteredButtonsAsJson();
					txtInputEnum.Text = availableButtonsJson;

                    string availableDiscountsJson = paymentButtonConfig.GetDiscountsAsJson();
                    txtDiscountChoices.Text = availableDiscountsJson;

					// Setup the dropdown for the default button in the POS layout.
					LoadButtonDropdown(selectDefaultButton, paymentButtonConfig);

					PaymentButtonType defaultButton;

					// Try and parse what the default button should be.
					string defaultButtonId = paymentButtonConfig.GetDefaultButton();
					const bool caseInsensitive = true;

					// If it fails to parse...
					if(!Enum.TryParse(defaultButtonId, caseInsensitive, out defaultButton))
					{
						// Default to tender credit.
						defaultButton = PaymentButtonType.TenderCredit;
					}

					// Set it in the dropdown.
					selectDefaultButton.SelectedValue = Enum.GetName(typeof(PaymentButtonType), defaultButton);

					//load the speed pay button group...
					_XmlString = paymentButtonConfig.PaymentButtonConfigXml.OuterXml;
					LoadSpeedPayButtonGroup();

					LoadButtonDropdown(ddlSpeedPay, paymentButtonConfig);

					if(Request["Error"] != null)
					{
						lblError.Text = Request["Error"];
						lblError.Visible = true;
					}
                    SetupCashButtonChoices(DropDownCashChoices1);
                    SetupCashButtonChoices(DropDownCashChoices2);
                    SetupCashButtonChoices(DropDownCashChoices3);

                    XmlDocument xml = new XmlDocument();
                    xml.LoadXml(_XmlString);

                    XmlElement cashdenomNode = (XmlElement)xml.SelectSingleNode("/PAYMENTBUTTONS/CASHDENOM");
                    if (cashdenomNode != null)
                    {

                        string denom1 = cashdenomNode.GetAttribute("button1");
                        string denom2 = cashdenomNode.GetAttribute("button2");
                        string denom3 = cashdenomNode.GetAttribute("button3");
						string autoApply = cashdenomNode.GetAttribute("autoapply");
						if (!string.IsNullOrEmpty(denom1))
                        {
                            DropDownCashChoices1.Text = denom1;
                        }
                        else
                        {
                            DropDownCashChoices1.SelectedIndex = 1;
                        }
                        if (!string.IsNullOrEmpty(denom2))
                        {
                            DropDownCashChoices2.Text = denom2;
                        }
                        else
                        {
                            DropDownCashChoices2.SelectedIndex = 2;
                        }
                        if (!string.IsNullOrEmpty(denom3))
                        {
                            DropDownCashChoices3.Text = denom3;
                        }
                        else
                        {
                            DropDownCashChoices3.SelectedIndex = 3;
                        }
						if (!string.IsNullOrEmpty(autoApply))
						{
							CheckBoxAutoApply.Checked = autoApply.ToLower().Equals("true");
						}
						else
						{
							CheckBoxAutoApply.Checked = false;
						}
					}
                    else
                    {
                        DropDownCashChoices1.SelectedIndex = 1;
                        DropDownCashChoices2.SelectedIndex = 2;
                        DropDownCashChoices3.SelectedIndex = 3;
						CheckBoxAutoApply.Checked = false;
                    }
					if (Request.QueryString["mySystem"] == "true")
						btnReturnToSystemManagment.Text = "Return to mySystem";
					else
						btnReturnToSystemManagment.Text = "Return to System Management";

                    if (!CurrentUser.IsNEXTEPUser)
                    {
						if (CurrentUser.GetRights(Common.Enumerations.Permissions.MySystem_PosButtonLayout) == Common.Enumerations.PermissionRights.ReadOnly)
                        {
							btnSave.Visible = false;
						}						
                    }
				}
			}
			catch (Exception ex)
			{
				base.HandleError(ex);
			}
		}
        private void SetupCashButtonChoices(DropDownList dropdowntopopulate)
        {
            try
            {
                dropdowntopopulate.Items.Clear();
                dropdowntopopulate.Items.Add("$1");
                dropdowntopopulate.Items.Add("$5");
                dropdowntopopulate.Items.Add("$10");
                dropdowntopopulate.Items.Add("$20");
                dropdowntopopulate.Items.Add("$50");
                dropdowntopopulate.Items.Add("$100");
            }
            catch (Exception ex)
            {
                base.HandleError(ex);
            }
        }
		private void LoadSpeedPayButtonGroup()
		{
			XmlDataSource data = new XmlDataSource
			{
				EnableCaching = false,
				Data = _XmlString,
				XPath = "/PAYMENTBUTTONS/SPEEDPAY/BUTTON"
			};

			rptSpeedPay.DataMember = "BUTTON";
			rptSpeedPay.DataSource = data;
			rptSpeedPay.DataBind();

			btnAddSpeedPay.Enabled = rptSpeedPay.Items.Count != 2;
		}

		/// <summary>
		/// Helper method for populating a dropdown for the default button in the POS layout.
		/// </summary>
		/// <param name="control"></param>
		/// <param name="paymentButtonConfig"></param>
		private void LoadButtonDropdown(DropDownList control, PaymentButtonConfig paymentButtonConfig)
		{
			// Load a dropdown for the default.
			control.DataSource = paymentButtonConfig.GetDictionaryButtons();
			control.DataTextField = "Value";
			control.DataValueField = "Key";
			control.DataBind();
		}

		#endregion

		#region Button responses

		/// <summary>
		/// User hits the 'Save' button.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				// Get the JSON from the output textbox.
				string jsonString = txtOutput.Text == string.Empty ? txtInput.Text : txtOutput.Text;

				// Get the location id from the BasePage (which gets it from the session).
				string locationId = this.LocationId;

				// Save the XML.
				if(!string.IsNullOrEmpty(jsonString))
				{

                    //XmlDocument xml = Common.Utilities.JsonUtility.JsonToXmlDoc(jsonString);
                    XmlDocument xml = new XmlDocument();
                    xml.LoadXml(_XmlString);
                    XmlNode speedPayNode = xml.SelectSingleNode("/PAYMENTBUTTONS/SPEEDPAY");
                    XmlElement cashdenomNode = (XmlElement)xml.SelectSingleNode("/PAYMENTBUTTONS/CASHDENOM");

                    if (cashdenomNode == null)
                    {
                        cashdenomNode = xml.CreateElement("CASHDENOM");
                        xml.DocumentElement?.AppendChild(cashdenomNode);
                    }
                    cashdenomNode.SetAttribute("button1", DropDownCashChoices1.Text);
                    cashdenomNode.SetAttribute("button2", DropDownCashChoices2.Text);
                    cashdenomNode.SetAttribute("button3", DropDownCashChoices3.Text);
					cashdenomNode.SetAttribute("autoapply", CheckBoxAutoApply.Checked.ToString().ToLower());
					_XmlString = xml.OuterXml.ToString();
                    PaymentButtonConfig paymentButtonConfig = new PaymentButtonConfig(locationId);
					paymentButtonConfig.Save(jsonString, speedPayNode, (XmlNode)cashdenomNode);
				}
				else
				{
					throw new Exception(_EXCEPTION_SAVE);
				}

				// Redirect them back to the same page (otherwise all list groups are empty with ASP.NET partial postback)
				if(Request.QueryString["mySystem"] == "true")
					Response.Redirect("PaymentButtonLayout.aspx?mySystem=true", false);
				else
					Response.Redirect("PaymentButtonLayout.aspx", false);
				Context.ApplicationInstance.CompleteRequest();
			}
			catch (Exception ex)
			{
				// Let the user know something went wrong and the results cannot be saved.
				AddNotificationError(ex.ToString());
				base.HandleError(ex);
			}
		}

		/// <summary>
		/// User hits the 'Cancel' button or 'Return to system management' button.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			try
			{
				if (Request.QueryString["mySystem"] == "true")
					Response.Redirect("~/Web/mySystem/Default.aspx", false);
				else
					Response.Redirect("~/Web/SystemManagement/Menu.aspx");
			}
			catch (Exception ex)
			{
				base.HandleError(ex);
			}

		}

		protected void btnAddSpeedPay_Click(object sender, EventArgs e)
		{
			XmlDocument xml = new XmlDocument();
			xml.LoadXml(_XmlString);

			XmlNode node = xml.SelectSingleNode("/PAYMENTBUTTONS/SPEEDPAY");

			if(node == null)
			{
				XmlElement speedPayElement = xml.CreateElement("SPEEDPAY");
				xml.DocumentElement?.AppendChild(speedPayElement);
			}

			node = xml.SelectSingleNode("/PAYMENTBUTTONS/SPEEDPAY");

			if(node != null)
			{
				if(node.ChildNodes.Count == 2)
				{
					if(Request.QueryString["mySystem"] == "true")
						Response.Redirect("PaymentButtonLayout.aspx?Error=There can be a maximum of 2 Speed Pay buttons. Please remove one of the existing buttons to add another.&mySystem=true");
					else
						Response.Redirect("PaymentButtonLayout.aspx?Error=There can be a maximum of 2 Speed Pay buttons. Please remove one of the existing buttons to add another.");

					return;
				}

				if(node.ChildNodes.Cast<XmlElement>().Any(element => element.GetAttribute("id") == ddlSpeedPay.SelectedValue))
				{
					Response.Redirect("PaymentButtonLayout.aspx?Error=A Speed Pay button with this id already exists. Remove the existing button to add it again.");

					return;
				}

				XmlElement newElement = xml.CreateElement("BUTTON");

				newElement.SetAttribute("id", ddlSpeedPay.SelectedValue);
				newElement.SetAttribute("title", ddlSpeedPay.SelectedItem.Text);
				newElement.SetAttribute("color", hfSpeedPayColor.Value.Replace("#", string.Empty));

				node.AppendChild(newElement);

				_XmlString = xml.OuterXml;

				btnSave_Click(sender, e);
			}
		}

		protected void rptSpeedPay_ItemCommand(object sender, RepeaterCommandEventArgs e)
		{
			if(e.CommandName == "Delete")
			{
				HiddenField idField = (HiddenField)e.Item.FindControl("hfSpeedPay");

				XmlDocument xml = new XmlDocument();
				xml.LoadXml(_XmlString);

				XmlNode node = xml.SelectSingleNode("/PAYMENTBUTTONS/SPEEDPAY/BUTTON[@id=\"" + idField.Value + "\"]");

				if(node != null)
				{
					xml.SelectSingleNode("/PAYMENTBUTTONS/SPEEDPAY")?.RemoveChild(node);

					_XmlString = xml.OuterXml;
				}

				btnSave_Click(sender, e);
			}
		}
		#endregion

		#region Private methods

		/// <summary>
		/// Read a file to the end.
		/// </summary>
		/// <param name="filepath"></param>
		/// <returns></returns>
		private static string ReadFileToEnd(string filepath)
		{
			string result;
			using (StreamReader sr = new StreamReader(filepath))
			{
				result = sr.ReadToEnd();
			}
			return result;
		}


        #endregion

        protected void rptSpeedPay_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            LinkButton my_btn = (LinkButton)e.Item.FindControl("lbDelete");
            if (my_btn != null) my_btn.CssClass = "removeBtn";
        }
    }
}