using System;
using Telerik.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Web;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class Grid
    {
        private static bool ItemDisabled(string posid)
        {
            if (posid != String.Empty)
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(HttpContext.Current.Session["LoadedItemsXml"].ToString());
                XmlElement root = doc.DocumentElement;
                XmlElement node = (XmlElement)root.SelectSingleNode("//ITEMS/ITEM[@posid='" + posid + "']");
                if (node != null)
                {
                    return (node.GetAttribute("enabled").ToLower() != "true");
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public static void SetButtonTypeProperties(GridDataItem dataItem, Func<string> GetDefaultButtonType, bool canEditButtonType)
        {
            DropDownList ddlButtonType = (DropDownList)dataItem.FindControl("ddlButtonType");
            string buttonTypeKey = dataItem.GetDataKeyValue("buttontype").ToString();
            if (ddlButtonType.Items.FindByValue(buttonTypeKey) != null)
            {
                ddlButtonType.SelectedValue = buttonTypeKey;
            }
            else
            {
                ddlButtonType.SelectedValue = GetDefaultButtonType();
            }
            ddlButtonType.Attributes.Add("OnChange", "if(!Confirmation(this.id, this.value, '" + buttonTypeKey + "')) return false;");
            
            if (!canEditButtonType)
            {
                ddlButtonType.Enabled = false;
                ddlButtonType.BackColor = System.Drawing.Color.LightGray;
            }
        }

        public static void SetEnableButtonProperties(GridDataItem dataItem, bool enableDisableItem)
        {
            ImageButton enable = (ImageButton)dataItem.FindControl("lnkEnable");
            switch (dataItem.GetDataKeyValue("enabled").ToString())
            {
                case "true":
                    enable.ToolTip = "On";
                    if (!enableDisableItem)
                    {
                        enable.ImageUrl = "~/Images/EnableDisabled.png";
                    }
                    else
                    {
                        enable.ImageUrl = "~/Images/enable.png";
                        enable.Enabled = true;
                    }
                    break;
                case "false":
                    enable.ToolTip = "Off";
                    if (!enableDisableItem)
                    {
                        enable.ImageUrl = "~/Images/DisableDisabled.png";
                    }
                    else
                    {
                        enable.ImageUrl = "~/Images/disable.png";
                        enable.Enabled = true;
                    }
                    break;
                default:
                    enable.ImageUrl = "~/Images/unavailable.png";
                    enable.Enabled = false;
                    break;
            }

            //set enabled button
            if (ItemDisabled(dataItem.GetDataKeyValue("buttonposid").ToString()))
            {
                enable.ImageUrl = "~/Images/unavailable.png";
                enable.Enabled = false;
            }

            if (!enableDisableItem && enable.Enabled)
            {
                enable.Style.Add("cursor", "default");
                enable.Enabled = false;
            }
        }


        public static void SetEditButtonProperties(GridDataItem dataItem, bool editButtonItem)
        {
            //disable edit for blank
            LinkButton oEditLink = (LinkButton)dataItem.Cells[6].FindControl("lnkEditMenuItem");

            DropDownList buttonType = (DropDownList)dataItem.FindControl("ddlButtonType");

            if (buttonType.SelectedValue == "BLANK")
            {
                oEditLink.Enabled = false;
            }
            else
            {
                oEditLink.Enabled = editButtonItem;
            }
        }
        
        /// <summary>
        /// Move the menu id passed in to the new position.
        /// </summary>
        /// <param name="menuId">This is the identifier for the menu, used by the movemenuup and movemenudown delegates</param>
        /// <param name="newPosition">Where the new menu is supposed to be.</param>
        /// <param name="moveBefore">Should the menu be before the new position?</param>
        /// <param name="MoveUp">Delegate which handles the specific menu type being moved up.</param>
        /// <param name="MoveDown">Delete which handles the specific menu type being moved down.</param>
        public static void MoveMenuToPosition(int menuId, int newPosition, bool moveBefore, Action<string> MoveUp, Action<string> MoveDown)
        {
            //get the difference and move in that direction that many times

            int diff = newPosition - menuId;
            if (diff < 0)
            {
                if (moveBefore)
                {
                    for (int i = menuId; i > newPosition; i--)
                    {
                        MoveUp(i.ToString());
                    }
                }
                else
                {
                    for (int i = menuId; i > newPosition + 1; i--)
                    {
                        MoveUp(i.ToString());
                    }
                }
            }
            else
            {
                if (moveBefore)
                {
                    for (int i = menuId; i < newPosition - 1; i++)
                    {
                        MoveDown(i.ToString());
                    }
                }
                else
                {
                    for (int i = menuId; i < newPosition; i++)
                    {
                        MoveDown(i.ToString());
                    }
                }
            }
        }
    }
}
