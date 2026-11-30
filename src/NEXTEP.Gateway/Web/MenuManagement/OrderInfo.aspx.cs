using System;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Linq;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common;

namespace NEXTEP.Gateway.Web.MenuManagement
{    
    public partial class OrderInfo : BasePage 
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["LoadedDayPartsXml"] == null)
            {
                Response.Redirect("~/Web/MenuManagement/Default.aspx");
            }

            //add confirmations to breadcrumb
            SiteMapPath oSiteMapPath = (SiteMapPath)this.Master.FindControl("SiteMapPath");
            int i = 0;
            while (i < 6)
            {
                SiteMapNodeItem oBreadCrumb = (SiteMapNodeItem)oSiteMapPath.Controls[i];
                oBreadCrumb.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
                i += 2;
            }

            //add confirmations to menu
            System.Web.UI.WebControls.Menu oMenu = (System.Web.UI.WebControls.Menu)this.Master.FindControl("menu");
            if (oMenu != null)
            {
                oMenu.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
            }

            if (!Page.IsPostBack)
            {
                HandlePanel(pnlList);
            }

        }

        protected void HandlePanel(Panel showPanel)
        {
            pnlList.Visible = false;
            showPanel.Visible = true;
        }


        private string GetAttributeValue(XmlNode selectedNode, string selectedAttribute)
        {
            string attribute = String.Empty;
            if (selectedNode != null)
            {
                if (selectedNode.Attributes[selectedAttribute] != null)
                {
                    attribute = selectedNode.Attributes[selectedAttribute].Value;
                }
            }
            return attribute;
        }
        
        

        protected void btnSave_Click(object sender, EventArgs e)
        {       
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            NEXTEP.Gateway.Common.API.OrderInfo.PublishOrderInfo(CurrentLocation);

            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            btnSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            btnPublish.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            //insert into the table
            NEXTEP.Gateway.Common.API.OrderInfo.InsertNewOrderInfoTag(CurrentLocation.LocationId, CurrentUser.UserId, txtOrderInfoValue.Text);
            OrderInfoGrid.Rebind();
            txtOrderInfoValue.Text = string.Empty;
        }

        protected void OrderInfoGrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            //load from the table
            OrderInfoGrid.DataSource = NEXTEP.Gateway.Common.API.OrderInfo.GetOrderInfoTagByLocation(CurrentLocation.LocationId);

        }

        protected void OrderInfoGrid_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            string orderInfoId = string.Empty;
            try
            {
                orderInfoId = (e.Item as GridDataItem).GetDataKeyValue("ID").ToString();
                NEXTEP.Gateway.Common.API.OrderInfo.DeactivateOrderInfoTag(CurrentLocation.LocationId, CurrentUser.UserId, orderInfoId);
                OrderInfoGrid.Rebind();
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }

        }

        protected void OrderInfoGrid_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //try
            //{
            //    GridEditableItem item = e.Item as GridEditableItem;
            //    Hashtable values = new Hashtable();
            //    item.ExtractValues(values);
            //    if (values["Text"] != null)
            //    {
            //        //push to table
            //    }
               
            //}
            //catch (Exception ex)
            //{
            //    {
            //        e.Canceled = true;
            //        AddNotificationError(ex.ToString());
            //    }
            //}
        }

        protected void OrderInfoGrid_UpdateCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

            try
            {
                if (e.CommandName == RadGrid.UpdateCommandName)
                {
                    if (e.Item is GridEditFormItem)
                    {
                        GridEditableItem item = e.Item as GridEditableItem;

                        TextBox txtValue =
                            (TextBox)item.FindControl("TextBox1");

                        NEXTEP.Gateway.Common.API.OrderInfo.UpdateOrderInfoTag(CurrentLocation.LocationId, CurrentUser.UserId, item.GetDataKeyValue("ID").ToString(), txtValue.Text);
                    }
                }
            }

            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        protected void OrderInfoGrid_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //??
        }

    }
}
