using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Xml;
using Telerik.Web.UI;


namespace NEXTEP.Gateway.Web.MenuManagement
{
    /// <summary>
    /// class to replace all the item dropdown lists in the product
    /// nice and simple telerik combo for typing in and looking up items when building menus
    /// </summary>
    public partial class ItemPrompt : NEXTEP.Gateway.WebControls.BaseUserControl
    {
        public event Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventHandler SelectedIndexChanged;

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

        public bool CacheOK
        {
            get
            {
                if (ViewState["CacheOK"] == null)
                {
                    ViewState["CacheOK"] = false;
                }

                return (bool)ViewState["CacheOK"];
            }
            set
            {
                ViewState["CacheOK"] = value;
            }
        }

        public bool DisbleDropDown
        {
            get
            {
                if (ViewState["DisbleDropDown"] == null)
                {
                    ViewState["DisbleDropDown"] = false;
                }

                return (bool)ViewState["DisbleDropDown"];
            }
            set
            {
                ViewState["DisbleDropDown"] = value;
            }
        }

        public bool LoadEmptyRow
        {
            get
            {
                if (ViewState["LoadEmptyRow"] == null)
                {
                    ViewState["LoadEmptyRow"] = false;
                }

                return (bool)ViewState["LoadEmptyRow"];
            }
            set
            {
                ViewState["LoadEmptyRow"] = value;
            }
        }

        public bool AutoPostBack
        {
            get
            {
                return cmbItem.AutoPostBack;
            }
            set
            {
                cmbItem.AutoPostBack = value;
            }

        }
        /// <summary>
        /// set to filter the prompt to only show items or modifiers. set (or leave) as NULL for include both types of items
        /// </summary>
        public OrderProcess.Item.Item.ItemType? FilterOnItemType
        {
            get
            {
                if (ViewState["FilterOnItemType"] == null)
                {
                    return null;
                }

                return (OrderProcess.Item.Item.ItemType)ViewState["FilterOnItemType"];
            }
            set
            {
                ViewState["FilterOnItemType"] = value;
            }
        }

        /// <summary>
        /// by default, lookup only items are not available to be chose. Set this to true to include these items in the results
        /// </summary>
        public bool ShowLookupOnlyItems
        {
            get
            {
                if (ViewState["ShowLookupOnlyItems"] == null)
                {
                    ViewState["ShowLookupOnlyItems"] = false;
                }

                return (bool)ViewState["ShowLookupOnlyItems"];
            }
            set
            {
                ViewState["ShowLookupOnlyItems"] = value;
            }
        }

        public bool IncludeCombos
        {
            get
            {
                if (ViewState["IncludeCombos"] == null)
                {
                    ViewState["IncludeCombos"] = false;
                }

                return (bool)ViewState["IncludeCombos"];
            }
            set
            {
                ViewState["IncludeCombos"] = value;
            }
        }

        public bool ShowReceiptText
        {
            get
            {
                if (ViewState["ShowReceiptText"] == null)
                {
                    ViewState["ShowReceiptText"] = false;
                }

                return (bool)ViewState["ShowReceiptText"];
            }
            set
            {
                ViewState["ShowReceiptText"] = value;
            }
        }


        public bool IsLoaded
        {
            get
            {
                if (ViewState["IsLoaded"] == null)
                {
                    return false;

                }
                return (bool)ViewState["IsLoaded"];

            }
            set { ViewState["IsLoaded"] = value; }
        }

        public bool IsRequired
        {
            get
            {
                if (ViewState["IsRequired"] == null)
                {
                    return true;

                }
                return (bool)ViewState["IsRequired"];

            }
            set { ViewState["IsRequired"] = value; }
        }

        public string ErrorMessage
        {
            get
            {
                if (ViewState["ErrorMessage"] == null)
                {
                    ViewState["ErrorMessage"] = "Item is required";
                }

                return ViewState["ErrorMessage"].ToString();
            }
            set
            {
                ViewState["ErrorMessage"] = value;
            }
        }

        /// <summary>
        /// set or get the selected POSID
        /// </summary>
        /// <summary>
        /// get/set the selected POSID. will be null/empty if none is selected
        /// </summary>
        public string SelectedPOSID
        {
            get
            {
                return (cmbItem.SelectedValue ?? string.Empty);
            }
            set
            {
                
                if (!string.IsNullOrEmpty(value))
                {
                    //only load the item we need
                    LoadItems(value);
                }
                else
                {
                    //clear it
                    cmbItem.Items.Clear();
                    cmbItem.ClearSelection();
                    cmbItem.Text = string.Empty;
                }

                //if resetting to empty/null then hide sub and clear cat
                cmbItem.SelectedIndex = 0;
                if (value != null)
                {
                    RadComboBoxItem item;
                    cmbItem.ClearSelection();
                    cmbItem.Text = string.Empty;
                    item = cmbItem.FindItemByValue(value);
                    if (item != null)
                    {
                        item.Selected = true;
						SetItemTypeWarning(cmbItem, item.Value);
					}
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            cmbItem.SelectedIndexChanged += CmbItem_SelectedIndexChanged;

			if (Page.IsPostBack)
            {
                if (Request.Form["__EVENTARGUMENT"] != null &&
                    Request.Form["__EVENTARGUMENT"] == "refresh")
                {
                    IsLoaded = false;
				}
            }
			else
			{
				warningImage.Style.Value = "visibility:hidden";
			}
        }

        private void CmbItem_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (SelectedIndexChanged != null)
            {
                SelectedIndexChanged(this, e);
				SetItemTypeWarning(this, e.Value);
            }
        }

		public void SetItemTypeWarning(Control ddlItem, string posId)
		{
			warningImage.Style.Value = "visibility:hidden";

			if (posId.Equals(string.Empty))
			{
				return;
			}

			string warnForType = "item";
			string toolTipTxt = "Warning: An Item is assigned to a Modifier button.  Please assign a Modifier instead.";

			try
			{
				DataTable dtItems = CurrentMenuValues.GetItemsList(null, null, false, true);
				DataRow row = dtItems.Select(string.Format("POSID='{0}'", posId)).First();
				string itemType = (string)row["ItemOrModifier"];
				string buttonType = (string)Session["buttonType"];

				if (buttonType != null)
				{
					switch (buttonType)
					{
						case "SELECTONE":
						case "SELECTMANYITEM":
						case "MULTIMENUBUTTON":
							warnForType = "modifier";
							toolTipTxt = "Warning: A Modifier is assigned to an Item button.  Please assign an Item instead.";
							break;
						case "MENUBOARDITEM":
							return;
						case "SELECTONEQUANTITY":

							//templates.xml's itemtype attribute for the given template name will determine which type to 
							//warn for.  If not found or node is null then prevent the warning by setting itemType to empty string.

							XmlNode menuNode = (XmlNode)Session["menuNode"]; 
							string templateName = menuNode?.Attributes["template"]?.Value;
                            if (!string.IsNullOrEmpty(templateName))
                            {
                                XmlDocument doc = new XmlDocument();
                                doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
                                XmlNode templateNode = doc.SelectSingleNode(string.Format("/TEMPLATES/TEMPLATE[@name='{0}']", templateName));
                                if (templateNode == null)//we'll see if this template node exists on the POS/EOS template
                                {
                                    doc.LoadXml(Session["LoadedEOSTemplatesXml"].ToString());
                                    templateNode = doc.SelectSingleNode(string.Format("/TEMPLATES/TEMPLATE[@name='{0}']", templateName));
                                }
                                if (templateNode != null)
                                {
                                    if (templateNode.Attributes["itemtype"] != null)
                                    {
                                        string templateItemType = (string)templateNode.Attributes["itemtype"].Value;
                                        if (templateItemType.ToLower().Equals("item"))
                                        {
                                            warnForType = "modifier";
                                            toolTipTxt = "Warning: A Modifier is assigned to an Item button.  Please assign an Item instead.";

                                        } //else warnForType is already set to "item"
                                    }
                                    else
                                    {
                                        itemType = string.Empty; //force warning invisible
                                    }
                                }
                                else //no template node matches the template name in use or no template xml.
                                {
                                    itemType = string.Empty; //force warning invisible
                                }
                            }
                            break;

					}

					if (!itemType.Equals(String.Empty))
					{
						warningImage.Style.Value = itemType.ToLower().Equals(warnForType) ? "visibility:visible" : "visibility:hidden";
						warningImage.ToolTip = toolTipTxt;
					}

				} 

			}
			catch (Exception ex)
			{
				Log.Logger.Publish(ex);
			}
			
		}

		protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                cmbItem.Enabled = !DisbleDropDown;

                rfItem.Enabled = IsRequired;
                rfItem.ErrorMessage = ErrorMessage;
            }
            catch (Exception ex)
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(ex);
            }
        }

        protected void cmbItem_DataBound(object sender, EventArgs e)
        {

        }

        protected void cmbItem_ItemDataBound(object sender, Telerik.Web.UI.RadComboBoxItemEventArgs e)
        {

        }

        protected void cmbItem_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            try
            {
                DataTable dt = GetItems(e.Text, e.NumberOfItems, CacheOK);
                cmbItem.DataSource = dt;
                e.EndOfItems = (dt.Rows.Count == 0); //all done when no more items are returned
                cmbItem.DataBind();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        protected void cmbItem_PreRender(object sender, EventArgs e)
        {

        }

        protected void LoadItems(string searchString)
        {
            IsLoaded = true;
            DataTable dt = GetItems(searchString, -1, CacheOK);
            cmbItem.DataSource = dt;
            cmbItem.DataBind();
        }


        private DataTable GetItems(string searchString, int maxCount, bool cacheOK)
        {
            try
            {
                DataTable dtItems = CurrentMenuValues.GetItemsList(null, null, false, cacheOK);
                int rows = maxCount + 100;
                DataView dv = dtItems.DefaultView;

                //just return all...
                string search = searchString.Replace("'", "''").ToLower();
                if (searchString.Contains(" - "))
                {
                    string posidSearch = string.Empty; 
                    int index = searchString.LastIndexOf(" - ");
                    if (index > 0)
                    {
                        posidSearch = searchString.Substring(index + 3);
                    }
                    dv.RowFilter = string.Format("POSID like '%{1}%' OR POSID like '%{0}%' OR SearchText like '%{0}%'", 
                            search, posidSearch);
                }
                else
                {
                    dv.RowFilter = string.Format("POSID like '%{0}%' OR SearchText like '%{0}%'", search);
                }

                dv.Sort = "ButtonText ASC";
                
                int itemOffset = Math.Max(maxCount, 0);
                int endOffset = Math.Min(itemOffset + 100, dv.Count);
                
                if (maxCount < 0)
                {
                    endOffset = dv.Count;
                }

                cmbItem.Items.Clear();

                DataTable dt = new DataTable("Items");
                dt.Columns.Add("POSID", Type.GetType("System.String"));
                dt.Columns.Add("Name", Type.GetType("System.String"));

                for (int i = itemOffset; i < endOffset && i < dv.Count ; i++)
                {
                    string posid = dv[i]["POSID"].ToString();
                    string buttonText = dv[i]["ButtonText"].ToString();
                    string lookupOnly = dv[i]["IsLookupOnly"].ToString();
                    string itemOrMod = dv[i]["ItemOrModifier"].ToString();
                    string receiptText = dv[i]["ReceiptText"].ToString();

                    if (!ShowLookupOnlyItems && lookupOnly.ToLower() == "true")
                    {
                        endOffset++;
                        continue;
                    }

                    if (FilterOnItemType != null && FilterOnItemType.Value.ToString() != itemOrMod)
                    {
                        endOffset++;
                        continue;
                    }

                    if (ShowReceiptText)
                    {
                        dt.Rows.Add(posid, receiptText + " - " + posid);
                    }
                    else
                    {
                        dt.Rows.Add(posid, buttonText + " - " + posid);
                    }
                }

                if (IncludeCombos && itemOffset == 0)
                {
                    if (CurrentMenuValues.CurrentOrderProcess.CombosXml != null && CurrentMenuValues.CurrentOrderProcess.CombosXml != string.Empty)
                    {
                        // add combo names
                        XmlDocument comboXml = new XmlDocument();
                        comboXml.LoadXml(CurrentMenuValues.CurrentOrderProcess.CombosXml);
                        foreach (XmlElement comboElement in comboXml.DocumentElement.SelectNodes("COMBO"))
                        {
                            System.Data.DataRow dr = dt.NewRow();
                            dr["POSID"] = comboElement.GetAttribute("id");
                            dr["Name"] = "Combo - " + comboElement.GetAttribute("name");
                            dt.Rows.Add(dr);
                        }
                    }
                }

                if (dt.Rows.Count == 0 || LoadEmptyRow)
                {
                    System.Data.DataRow dr = dt.NewRow();
                    dr["POSID"] = string.Empty;
                    dr["Name"] = string.Empty;
                    dt.Rows.InsertAt(dr, 0);
                }

                return dt;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return null;
        }
    }
}