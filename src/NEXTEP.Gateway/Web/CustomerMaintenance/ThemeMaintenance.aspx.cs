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
using System.Xml;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class ThemeMaintenance : BaseCompanyMaintPage
	{
	  
		private enum ScrollSelection
		{
			No=0,
			YesNoClass=1,
			Integrated=2,
			ScrollButtons=3
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (!IsPostBack)
				{
				   
					ShowPanel(pnlGrid);

					if (pnlGrid.Visible)
					{
						//get list of all themes for this company 
						BindThemes();
					}
				}

				
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}


		#region Properties

		private Common.API.Company Company
		{
			get
			{
				return Common.API.Company.GetCompany(Session["CustomerMaintenance_CompanyId"].ToString());
			}
		}

		private string TemplateXml
		{
			get
			{
				return ViewState["templatexml"].ToString();
			}
			set
			{
				ViewState["templatexml"] = value;
			}
		}

		private string CurrentTheme
		{
			get
			{
				return ViewState["CurrentTheme"].ToString();
			}
			set
			{
				ViewState["CurrentTheme"] = value;
			}
		}


		private string CurrentTemplateName
		{
			get
			{
				return ViewState["CurrentTemplateName"].ToString();
			}
			set
			{
				ViewState["CurrentTemplateName"] = value;
			}
		}

		private bool EditingMenuBoard
		{
			get
			{
				bool ret = false;
				if(bool.TryParse(ViewState["EditingMenuBoard"].ToString(), out ret))
				{
					return ret;
				}
				return false;
			}
			set
			{
				ViewState["EditingMenuBoard"] = value;
			}
		}


		private bool AddMode
		{
			get
			{
				 bool ret = false;
				if(bool.TryParse(ViewState["AddMode"].ToString(), out ret))
				{
					return ret;
				}
				return false;
			}
			set
			{
				ViewState["AddMode"] = value;
			}
		}

		private bool AddModeDuplicateName
		{
			get
			{
				bool ret = false;
				if (bool.TryParse(ViewState["AddModeDuplicateName"].ToString(), out ret))
				{
					return ret;
				}
				return false;
			}
			set
			{
				ViewState["AddModeDuplicateName"] = value;
			}
		}

		#endregion

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnAddTemplateType.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnDownload.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnOkUpload.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnUpload.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnSaveTemplate.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnOKTemplateType.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);

		}


		//bind to the available themes for this company. filter thmese on licensing.
		private void BindThemes()
		{
			Common.Licensing.SoftwareLicensing.Licensing license = new Common.Licensing.SoftwareLicensing.Licensing();
            Common.Licensing.SoftwareLicensing.ThemeApplicationType[] apps = license.CustomerApplicationTypes(NEXTEP.Gateway.Common.Utilities.LicensingUtility.LicenseKey, Common.API.Company.GetCompany(Session["CustomerMaintenance_CompanyId"].ToString()).CompanyIdentifier);

			Common.Licensing.SoftwareLicensing.ThemeApplicationType app = null;
			DataTable dt = new DataTable();
			dt.Columns.Add("ThemeName", typeof(string));            
            dt.Columns.Add("TemplatesExist", typeof(bool));
			dt.Columns.Add("MenuBoardsExist", typeof(bool));
            dt.Columns.Add("OnlineOrderingUrl", typeof(string));
            for (int i = 0; i < apps.Length && apps != null; i++)
			{
				app = apps[i];

                string urltoshow = Common.API.Themes.GetCompanyThemeSetting(Company.CompanyId, app.ThemeId, Common.API.Themes.CompanyThemeSettings.OnlineOrderingUrl);
                if (urltoshow == null || urltoshow.Length == 0)
                {
                    urltoshow = "Edit";
                }

                dt.Rows.Add(app.ThemeId, app.TemplateXmlExists, app.MenuBoardTemplateXmlExists, urltoshow);
			}
			DataView dv = dt.DefaultView;
			dv.Sort = "ThemeName ASC";
            dgThemes2.DataSource = dv;
            dgThemes2.DataBind();

        }

		private void DeleteTemplate(bool menuboard, string name)
		{
			if (IsReadOnly) return;

			if (menuboard)
			{
			   Common.API.Templates.DeleteMenuBoardTemplate(Company, name);
			}
			else
			{
			   Common.API.Templates.DeleteKioskTemplate(Company, name);
			}

			BindThemes();
		}

		private void Move(bool up, string name)
		{
			try
			{
				//load up all the controls
				XmlDocument doc = new XmlDocument();
				doc.PreserveWhitespace = true;
				doc.LoadXml(TemplateXml);

				XmlElement template = (XmlElement)doc.SelectSingleNode(string.Format("TEMPLATES/TEMPLATE[@name='{0}']", name));

				if (template == null)
				{
					return;
				}

				if (up)
				{
					XmlNode templatePrev = template.PreviousSibling;
					templatePrev.ParentNode.InsertBefore(template.ParentNode.RemoveChild(template), templatePrev);
				}
				else
				{
					XmlNode templateNext = template.NextSibling;
					templateNext.ParentNode.InsertAfter(template.ParentNode.RemoveChild(template), templateNext);
				}

				TemplateXml = doc.OuterXml;

				BindTemplate();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

	   
		private void EditTemplate(bool addMode, bool menuBoard, string themeName)
		{
			CurrentTheme = themeName;
			ShowPanel(pnlEditTemplate);

			//first get the template.xml or menuboards.xml file to edit from the server
			string name;
			EditingMenuBoard = menuBoard;
			if (EditingMenuBoard)
			{
				name = "Menu Board Template";
				TemplateXml =Common.API.Templates.GetMenuBoardTemplateXml(Company, CurrentTheme);
			}
			else
			{
				name = "Kiosk Template";
				TemplateXml = Common.API.Templates.GetKioskTemplateXml(Company, CurrentLocation, CurrentTheme);
			}


			if (!addMode)
			{
				if (TemplateXml != null) 
				{
					lblTitle.Text = string.Format("{0} - Editing {1}", CurrentTheme, name);
					BindTemplate();
				}
				else
				{
					TemplateXml = "<TEMPLATES></TEMPLATES>";
					lblTitle.Text = string.Format("{0} - {1} not found. Create or upload {1}", CurrentTheme, name);
				}
			}

			if (addMode)
			{
				TemplateXml = "<TEMPLATES></TEMPLATES>";
				lblTitle.Text = string.Format("{0} - Create or upload {1}", CurrentTheme, name);
				cofirmUpload.Enabled = false;
			}
			else
			{
				cofirmUpload.Enabled = true;
			}
			BindTemplate();

		}

	  


		private void BindTemplate()
		{
			try
			{
				if (TemplateXml.Length > ("<TEMPLATES></TEMPLATES>").Length)
				{
					System.IO.StringReader sr = new System.IO.StringReader(TemplateXml);
					XmlReader reader = XmlTextReader.Create(sr);
					DataSet ds = new DataSet();
					ds.ReadXml(reader);

					dgTemplate2.Visible = true;
					dgTemplate2.DataSource = ds;
					dgTemplate2.DataBind();
				}
				else
				{
					dgTemplate2.Visible = false;
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}


		private void ShowPanel(Panel panel)
		{

			pnlEditTemplate.Visible = false;
			pnlGrid.Visible = false;
			pnlEditTemplateType.Visible = false;
			pnlUploadTemplate.Visible = false;

			panel.Visible = true;
		}


		private void EditTemplateType(string name)
		{
			lblError.Text = ""; 
			CurrentTemplateName = name;
			ShowPanel(pnlEditTemplateType);
			AddMode = false;
			AddModeDuplicateName = false;

			ddlScrollable.Enabled = true;

			//load up all the controls
			XmlDocument doc = new XmlDocument();
			doc.PreserveWhitespace = true;
			doc.LoadXml(TemplateXml);

			XmlElement template = (XmlElement)doc.SelectSingleNode(string.Format("TEMPLATES/TEMPLATE[@name='{0}']", name));

			if (template == null)
			{
				ShowPanel(pnlEditTemplate);
				return;
			}

			txtTemplateName.Text = template.GetAttribute("name");
			txtEditTitle.Text = "Editing Template: " + txtTemplateName.Text;

			//all other values are not used for menu boards
			if (EditingMenuBoard)
			{
				EnableTemplateTypeControls(false, true, false, true);
			}
			else
			{
				EnableTemplateTypeControls(false, true, false, true);
				PopuplateTemplateTypeControlsFromElement(template);
			}

		   Common.API.Templates.TemplateType tt = null;

			if (txtClassName.Text.Length > 0)
			{
				tt = Common.API.Templates.GetTemplateType(txtClassName.Text);
			}

			if (tt == null)
			{
				tt =Common.API.Templates.GetTemplateType(txtTemplateName.Text);
				if (tt != null)
				{
					if (!tt.IsEditable)
					{
						txtClassName.Text = tt.ClassName;
					}
				}
			}

			if (tt != null)
			{
				if (!tt.IsScrollable)
				{
					ddlScrollable.Enabled = false;
				}

				if (!tt.IsEditable)
				{
					trisPopup.Visible = false;
					trMaxButtons.Visible = false;
					trSCrollable.Visible = false;
					trDisplayBack.Visible = false;
					trDisplayContinue.Visible = false;
					trDisplayDoine.Visible = false;
					trDisplayReceipt.Visible = false;
					trDisplayType.Visible = false;
				}
			}


			if (ddlScrollable.Enabled)
			{
				
			}
		}

		private void PopuplateTemplateTypeControlsFromElement(XmlElement template)
		{
			ListItem li = ddlMaxButtons.Items.FindByText(template.GetAttribute("maxbuttons"));
			if (li != null)
			{
				ddlMaxButtons.SelectedValue = li.Value;
			}
			else
			{
				ddlMaxButtons.SelectedIndex = 1;
			}

			if (template.GetAttribute("scrollable") == "true")
			{
				if (template.GetAttribute("classname").Length == 0)
				{
					ddlScrollable.SelectedIndex = (int)ScrollSelection.YesNoClass;
				}
				else if (template.GetAttribute("classname").ToLower().IndexOf("integ") > -1)
				{
					ddlScrollable.SelectedIndex = (int)ScrollSelection.Integrated;
				}
				else
				{
					ddlScrollable.SelectedIndex = (int)ScrollSelection.ScrollButtons;
				}
			}
			else
			{
				ddlScrollable.SelectedIndex = (int)ScrollSelection.No;
			}

			if (ddlScrollable.SelectedIndex <= (int)ScrollSelection.YesNoClass)
			{
				//try to guess the class name.
				if (txtTemplateName.Text.ToLower().IndexOf("many of") > -1)
				{
					txtClassName.Text = "SelectManyofN";
				}
				else if (txtTemplateName.Text.ToLower().IndexOf("select 1 of") > -1)
				{
					txtClassName.Text = "Select1OfN";
				}
				else
				{
					//can't guess what the class name might be! don't allow them to chage the scrollable.
					ddlScrollable.Enabled = false;
				}
			}
			


			chkDisplayReceipt.Checked = (template.GetAttribute("displayreceipt") == "true");
			chkDisplayBackButton.Checked = (template.GetAttribute("backbutton") == "true");
			chkDisplayDoneButton.Checked = (template.GetAttribute("donebutton") == "true");
			chkDisplayContinueMenu.Checked = (template.GetAttribute("continuemenu") == "true");
			chkIsPopup.Checked = (template.GetAttribute("popup") == "true");

			chkFilterAction.Checked = (template.GetAttribute("showfilteraction") == "true");
			chkDicoAction.Checked = (template.GetAttribute("showdicoaction") == "true");
			
			if (template.GetAttribute("descriptiontype") == "i-button")
			{
				ddlDisplayType.SelectedIndex = 1;
			}
			else
			{
				ddlDisplayType.SelectedIndex = 0;
			}

			txtClassName.Text = template.GetAttribute("classname");
			

		}


		private void EnableTemplateTypeControls(bool addMode, bool showText, bool showType, bool isEditable)
		{
			AddMode = addMode;

			if (EditingMenuBoard)
			{
				trisPopup.Visible = false;
				trMaxButtons.Visible = false;
				trSCrollable.Visible = false;
				trDisplayBack.Visible = false;
				trClassName.Visible = false;
				trDisplayContinue.Visible = false;
				trDisplayDoine.Visible = false;
				trDisplayReceipt.Visible = false;
				trDisplayType.Visible = false;
			   
				trTemplateType.Visible = false;
				trTemplateName.Visible = true;

				trMenuFiltering.Visible = false;
				trDICOFilter.Visible = false;

			}
			else
			{
				trisPopup.Visible = !addMode && isEditable;
				trMaxButtons.Visible = isEditable;
				trSCrollable.Visible = isEditable;
				trDisplayBack.Visible = !addMode && isEditable;
				trClassName.Visible = false; // !addMode;
				trDisplayContinue.Visible = !addMode && isEditable;
				trDisplayDoine.Visible = !addMode && isEditable;
				trDisplayReceipt.Visible = !addMode && isEditable;
				trDisplayType.Visible = !addMode && isEditable;

				trTemplateType.Visible = addMode && showType;
				trTemplateName.Visible = !addMode || showText;

				trMenuFiltering.Visible = isEditable;
				trDICOFilter.Visible = isEditable;
			}
		}


		private void DeleteTemplateType(string name)
		{
			XmlDocument doc = new XmlDocument();
			doc.PreserveWhitespace = true;
			doc.LoadXml(TemplateXml);
			XmlElement template = (XmlElement)doc.SelectSingleNode(string.Format("TEMPLATES/TEMPLATE[@name='{0}']", name));
			template.ParentNode.RemoveChild(template);

			//save the changes are rebind
			TemplateXml = doc.OuterXml;
			BindTemplate();
		}

		protected void btnUpload_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			if (EditingMenuBoard)
			{
				lblAddTemplateTitle.Text = string.Format("{0} - Upload a new Menu Board Template" , CurrentTheme);
			}
			else
			{
				lblAddTemplateTitle.Text =  string.Format("{0} - Upload a new Kiosk Template", CurrentTheme);
			}
			ShowPanel(pnlUploadTemplate);
		}

		protected void btnDownload_Click(object sender, EventArgs e)
		{
			try
			{
				if (IsReadOnly) return;

				//first save existing changes...
				SaveTemplate(false);

				string displayName;
				if (EditingMenuBoard)
				{
					displayName =Common.API.Templates.MENUBOARDFILE;
				}
				else
				{
					displayName =Common.API.Templates.TEMPLATEFILE;
				}

				string attachment = "attachment; filename=" + displayName;
				Response.Clear();
				Response.ClearHeaders();
				Response.ClearContent();
				Response.AddHeader("content-disposition", attachment);
				Response.ContentType = "text/xml";
				Response.AddHeader("Pragma", "public");
				Response.Write(TemplateXml);
				Response.End();

				//FileDownload.DownloadFile(this, fileName, displayName);
			}
			catch (System.Threading.ThreadAbortException)
			{
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected void btnSaveTemplate_Click(object sender, EventArgs e)
		{
			try
			{
				SaveTemplate(true);
			}
			catch (Exception ex)
			{
				ShowPanel(pnlGrid);
				Common.API.Logger.Publish(ex);
			}
		}

		private void SaveTemplate(bool goBackToGrid)
		{
			if (IsReadOnly) return;

			if (EditingMenuBoard)
			{
			   Common.API.Templates.SaveMenuBoardTemplate(Company, CurrentTheme, TemplateXml);
			}
			else
			{
			   Common.API.Templates.SaveKioskTemplate(Company, CurrentTheme, TemplateXml);
			}

			if (goBackToGrid)
			{
				ShowPanel(pnlGrid);
				BindThemes();
			}
			else
			{
				BindTemplate();
			}
		}

		protected void btnCancelTemplate_Click(object sender, EventArgs e)
		{
			ShowPanel(pnlGrid);
			BindThemes();
		}

		protected void btnAddTemplateType_Click(object sender, EventArgs e)
		{
			try
			{
				if (IsReadOnly) return;

				lblError.Text = "";
				txtEditTitle.Text = "Add Template Type";
				txtTemplateName.Text = ""; 
				AddModeDuplicateName = false;
				AddMode = true;
			
				//show add screen
				ShowPanel(pnlEditTemplateType);

				
				//bind the template types to the available ones in the database
				ddlTemplateType.DataValueField = "TemplateTypeId";
				ddlTemplateType.DataTextField = "Name";
				if (EditingMenuBoard)
				{
					ddlTemplateType.DataSource =Common.API.Templates.GetAllTemplateTypes(NEXTEP.Gateway.Common.API.Templates.Usage.MenuBoard);
				}
				else
				{
					ddlTemplateType.DataSource =Common.API.Templates.GetAllTemplateTypes(NEXTEP.Gateway.Common.API.Templates.Usage.Kiosk);
					
				}

				ddlTemplateType.DataBind();
				ddlTemplateType.SelectedIndex = 0;
				SetControlsBasedOnTemplateType();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		private void SetControlsBasedOnTemplateType()
		{
			//popuplate the controls based on the templatse selected from the dropdown.
		   Common.API.Templates.TemplateType tt =Common.API.Templates.GetTemplateType(ddlTemplateType.SelectedItem.Text);
			AddModeDuplicateName = false;

			if (tt != null)
			{
				string xml = tt.Template;
				XmlDocument doc = new XmlDocument();
				doc.PreserveWhitespace = true;
				doc.LoadXml(xml);

				PopuplateTemplateTypeControlsFromElement((XmlElement)doc.SelectSingleNode("TEMPLATE"));

				ddlScrollable.Enabled = tt.IsScrollable;

				EnableTemplateTypeControls(true, false, true, tt.IsEditable);

				//if (tt.ClassName 
			}
			else
			{
				EnableTemplateTypeControls(true, false, true, true);
			}
		}


		private void SaveTemplateTypeControlsToElement(XmlDocument doc, XmlElement template)
		{
			template.SetAttribute("maxbuttons", (ddlMaxButtons.SelectedItem.Text).ToString());
			template.SetAttribute("scrollable", (ddlScrollable.SelectedIndex > 0).ToString().ToLower());

			template.SetAttribute("displayreceipt", chkDisplayReceipt.Checked.ToString().ToLower());
			template.SetAttribute("backbutton", chkDisplayBackButton.Checked.ToString().ToLower());
			template.SetAttribute("donebutton", chkDisplayDoneButton.Checked.ToString().ToLower());
			template.SetAttribute("continuemenu", chkDisplayContinueMenu.Checked.ToString().ToLower());
			template.SetAttribute("popup", chkIsPopup.Checked.ToString().ToLower());

			template.SetAttribute("descriptiontype", ddlDisplayType.SelectedValue);

			if (IsTemplateTypeEditable(txtTemplateName.Text))
			{
				template.SetAttribute("showfilteraction", chkFilterAction.Checked.ToString().ToLower());
				template.SetAttribute("showdicoaction", chkDicoAction.Checked.ToString().ToLower());


				if (ddlScrollable.SelectedIndex > (int)ScrollSelection.YesNoClass)
				{
					string className;
					if (ddlScrollable.SelectedIndex == (int)ScrollSelection.Integrated && txtClassName.Text.IndexOf("Integrated") > -1)
					{
						//don't change it 
						className = txtClassName.Text;
					}
					else
					{
						className = txtClassName.Text.Replace("Integrated", "");
						if (className.Length > 0)
						{
							if (ddlScrollable.SelectedIndex == (int)ScrollSelection.Integrated)
							{
								className = className + "Integrated";
							}
						}
					}

					template.SetAttribute("classname", className);
				}
				else
				{
					if (txtClassName.Text == "ScanItems")
					{
						template.SetAttribute("classname", txtClassName.Text);
					}
					else
					{
						template.SetAttribute("classname", "");
					}
				}
			}


			template.SetAttribute("name", txtTemplateName.Text);
		}


		protected bool IsTemplateTypeEditable(string name)
		{
			name = name.Replace(" ", "");

			switch(name)
			{
				case "AgeVerification":
				case "DesignatedDriver":
				case "EmployeeVerification":
				case "OrderReview":
				case "Buffet":
					return false;
				default:
					return true;
			}
		}



		protected void btnOKTemplateType_Click(object sender, EventArgs e)
		{
			try
			{
				if (IsReadOnly) return;

				lblError.Text = "";
				//if the name changed then 
				XmlDocument doc = new XmlDocument();
				doc.PreserveWhitespace = true;
				doc.LoadXml(TemplateXml);
				XmlElement template = null;
				XmlDocument ttDoc = null;
				XmlElement ttTemplate = null;

			   Common.API.Templates.TemplateType tt = null;
				if (AddMode)
				{
					tt = Common.API.Templates.GetTemplateType(ddlTemplateType.SelectedItem.Text);
					//do some magic for setting class name, etc
					if (!AddModeDuplicateName)
					{
						ttDoc = new XmlDocument();
						ttDoc.PreserveWhitespace = true;
						ttDoc.LoadXml(tt.Template);
						ttTemplate = (XmlElement)ttDoc.SelectSingleNode("TEMPLATE");

						string className = ttTemplate.GetAttribute("classname");
						string xmlName = ttTemplate.GetAttribute("name");
						string nameSuffix = ddlMaxButtons.SelectedItem.Text;
						//if the class name was not set in the predefined xml then set it based on the table value and the scroll settings.
						if (className.Length == 0)
						{
							if (tt.IsScrollable && !EditingMenuBoard)
							{
								if (ddlScrollable.SelectedIndex > (int)ScrollSelection.YesNoClass)
								{
									nameSuffix = "N-" + nameSuffix;
									if (ddlScrollable.SelectedIndex == (int)ScrollSelection.Integrated)
									{
										className = tt.ClassName + "Integrated";
									}
									else
									{
										className = tt.ClassName;
									}
								}
							}
						}
						else if (ddlScrollable.SelectedIndex > (int)ScrollSelection.YesNoClass)
						{
							nameSuffix = "N-" + nameSuffix;
						}

						txtClassName.Text = className;

						if (!EditingMenuBoard)
						{
							//set the name based on the class and selected values...
							string name = string.Format(xmlName, nameSuffix);
							txtTemplateName.Text = name;
							CurrentTemplateName = name;
						}
						CurrentTemplateName = txtTemplateName.Text;

					}
					else
					{
						CurrentTemplateName = txtTemplateName.Text;
					}
				}    


				//if this if a new record or hte name changed, check to make sure it is unique.
				if (AddMode || CurrentTemplateName != txtTemplateName.Text)
				{
					template = (XmlElement)doc.SelectSingleNode(string.Format("TEMPLATES/TEMPLATE[@name='{0}']", txtTemplateName.Text));
					if (template != null)
					{
						//duplcate name found! show error message and if in add mode show name box so user can input new name
						if (AddMode)
						{
							lblError.Text = "The auto generated name for this template already exists. Enter a unque template name";
							EnableTemplateTypeControls(true, true, true, tt.IsEditable);
							AddModeDuplicateName = true;
						}
						else
						{
							lblError.Text = "This template name already exists. Enter a unque template name";
						}

						return;
					}
					else if (AddMode)
					{
						ttDoc = new XmlDocument();
						ttDoc.PreserveWhitespace = true;
						ttDoc.LoadXml(tt.Template);
						ttTemplate = (XmlElement)ttDoc.SelectSingleNode("TEMPLATE");
						ttTemplate.SetAttribute("name", txtTemplateName.Text);

						//template didn't exist with that name. go ahead and add it.
						TemplateXml = TemplateXml.Replace("</TEMPLATES>", ttTemplate.OuterXml + "</TEMPLATES>");
						doc = new XmlDocument();
						doc.PreserveWhitespace = true;
						doc.LoadXml(TemplateXml);
					}
				}
				
			
				//update the xml attributes with the setting the user selected.
				template = (XmlElement)doc.SelectSingleNode(string.Format("TEMPLATES/TEMPLATE[@name='{0}']", CurrentTemplateName));
			

				//just upate as is.
				SaveTemplateTypeControlsToElement(doc, template);

				
				TemplateXml = doc.OuterXml;
				BindTemplate();
				ShowPanel(pnlEditTemplate);
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected void btnCancelTemplateTpe_Click(object sender, EventArgs e)
		{
			BindTemplate();
			ShowPanel(pnlEditTemplate);
		}

		protected void btnOkUpload_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			if (fileUpload.HasFile)
			{
				byte[] buffer;

				buffer = new byte[(int)fileUpload.FileContent.Length];

				// Read in the file contents
				fileUpload.FileContent.Read(buffer, 0, (int)fileUpload.FileContent.Length);

				// Convert the byte array into a string
				TemplateXml = System.Text.ASCIIEncoding.ASCII.GetString(buffer);

				if (EditingMenuBoard)
				{
				   Common.API.Templates.SaveMenuBoardTemplate(Company, CurrentTheme, buffer);
				}
				else
				{
				   Common.API.Templates.SaveKioskTemplate(Company, CurrentTheme, buffer);
				}

				BindTemplate();
				ShowPanel(pnlEditTemplate);
			}
			else
			{
				BindTemplate();
				ShowPanel(pnlEditTemplate);
			}

		}

		protected void btnCancelUPlad_Click(object sender, EventArgs e)
		{
			BindTemplate();
			ShowPanel(pnlEditTemplate);
		}

		protected void ddlTemplateType_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				lblError.Text = "";
				SetControlsBasedOnTemplateType();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}

		}

		public void chkAllowEmpty_Clicked(Object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			CheckBox chkAllowEmpty = (CheckBox)sender;
			GridDataItem row = (GridDataItem)chkAllowEmpty.NamingContainer;

			string companyId = Session["CustomerMaintenance_CompanyId"].ToString();
			string themeName = row["ThemeName"].Text;

		   Common.API.Themes.UpdateCompanyThemeSetting(companyId, themeName, NEXTEP.Gateway.Common.API.Themes.CompanyThemeSettings.AllowEmptyDotSwf, chkAllowEmpty.Checked.ToString());

			BindThemes();
		}

		protected void dgThemes2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
		{
			try
			{

				switch (e.CommandName)
				{
					case "AddKiosk":
						EditTemplate(true, false, e.CommandArgument.ToString());
						break;
					case "EditKiosk":
						EditTemplate(false, false, e.CommandArgument.ToString());
						break;
					case "AddMB":
						EditTemplate(true, true, e.CommandArgument.ToString());
						break;
					case "EditMB":
						EditTemplate(false, true, e.CommandArgument.ToString());
						break;
					case "DeleteTemplateK":
						DeleteTemplate(false, e.CommandArgument.ToString());
						break;
					case "DeleteTemplateMB":
						DeleteTemplate(true, e.CommandArgument.ToString());
						break;
                    case "ThemeRefresh":
                        RefreshTheme(e.CommandArgument.ToString());
                        break;

				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				ShowPanel(pnlGrid);
			}
		}

		protected void dgThemes2_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
		{
			if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
			{
				GridDataItem row = (GridDataItem)e.Item;
				CheckBox chkAllowEmpty = (CheckBox)row.Cells[0].FindControl("chkAllowEmpty");

				string companyId = Session["CustomerMaintenance_CompanyId"].ToString();

				string val = Common.API.Themes.GetCompanyThemeSetting(companyId, row["ThemeName"].Text, NEXTEP.Gateway.Common.API.Themes.CompanyThemeSettings.AllowEmptyDotSwf);

				if (val == null || val.ToLower() != "true")
				{
					chkAllowEmpty.Checked = false;
				}
				else
				{
					chkAllowEmpty.Checked = true;
				}

                string texttoshow = row["OnlineOrderingUrlSetup"].Text;
                HyperLink editLink = (HyperLink)row["OnlineOrderingUrlSetup"].Controls[0];
                editLink.Attributes["href"] = "#";
                if (string.IsNullOrEmpty(editLink.NavigateUrl) || editLink.NavigateUrl.ToLower()=="edit")
                {
                    editLink.Text = "Edit";
                    editLink.Attributes["onclick"] = $"return OpenWindow('','{row["ThemeName"].Text}');";
                }
                else
                {
                    editLink.Text = editLink.NavigateUrl.ToLower();
                    editLink.Attributes["onclick"] = $"return OpenWindow('{editLink.Text}','{row["ThemeName"].Text}');";
                }

                
            }
		}

		protected void dgTemplate2_PreRender(object sender, EventArgs e)
		{
			bool first = true;
			ImageButton down = null;
			for (int i = 0; i < dgTemplate2.Items.Count; i++)
			{
				GridDataItem row = dgTemplate2.Items[i];
				//set move up/down buttons
				ImageButton up = (ImageButton)row.Cells[1].FindControl("btnUp");
				down = (ImageButton)row.Cells[2].FindControl("btnDown");

				up.Visible = !first;
				down.Visible = true;

				first = false;

			}

			if (down != null)
			{
				down.Visible = false;
			}
		}

		protected void dgTemplate2_ItemCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				switch (e.CommandName)
				{
					case "EditTemplateType":
						EditTemplateType(e.CommandArgument.ToString());
						break;
					case "DeleteTemplateType":
						DeleteTemplateType(e.CommandArgument.ToString());
						break;
					case "MoveUp":
						Move(true, e.CommandArgument.ToString());
						break;
					case "MoveDown":
						Move(false, e.CommandArgument.ToString());
						break;

				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				ShowPanel(pnlGrid);
			}
		}  

        protected void dgThemes2_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            
        }

        private void RefreshTheme(string sTheme)
        {
            if (!string.IsNullOrEmpty(sTheme))
            {
                string message = string.Format("<THEMEREFRESH customercode=\"{0}\" theme=\"{1}\" />", Company.CompanyIdentifier, sTheme);
                NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(Company.CompanyIdentifier, "", sTheme, "ThemeRefresh", message);
            }
        }
    }
}
