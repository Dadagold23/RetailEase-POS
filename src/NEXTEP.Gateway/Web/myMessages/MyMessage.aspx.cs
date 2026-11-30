using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.myMessages
{
    public partial class MyMessage : BasePage
    {

      
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                BindGridViewData();
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            rgMyMessage.Visible = (rights == Common.Enumerations.PermissionRights.Full);
        }


        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }

        protected void ddlMymessage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMymessage.SelectedValue == "Messages")
            {
                BindGridViewData();

            }
            else
            {
                BindGridViewDataForArchive();

            }
        }

        private void BindGridViewData()
        {
            DataSet ds = Common.API.MyMessage.GetMyMessages(CurrentUser.UserId);
            rgMyMessage.DataSource = ds;
            rgMyMessage.DataBind();
        }

        private void BindGridViewDataForArchive()
        {
            DataSet ds = Common.API.MyMessage.GetMyArchivedMessages(CurrentUser.UserId);
            rgMyMessage.DataSource = ds;
            rgMyMessage.DataBind();
        }

        protected void rgMyMessage_ItemCommand(object sender, GridCommandEventArgs e)
        {

            if (e.CommandName == "markArchivedMessage")
            {
                string userId = CurrentUser.UserId;
                string messageId = (string)e.CommandArgument;
                Common.API.MyMessage.MarkArchivedMessages(CurrentUser.UserId, messageId);
                BindGridViewData();

            }
            if (e.CommandName == "markReadMessage")
            {
                string userId = CurrentUser.UserId;
                string messageId = (string)e.CommandArgument;
                Common.API.MyMessage.MarkReadMessages(CurrentUser.UserId, messageId);
                BindGridViewData();
           }
        }

        protected void rgMyMessage_PageIndexChanged(object sender, GridPageChangedEventArgs e)
        {
            rgMyMessage.CurrentPageIndex = e.NewPageIndex;

            if (ddlMymessage.SelectedValue == "Messages")
            {
                BindGridViewData();
            }

            else
            {
                BindGridViewDataForArchive();
            }

        }

    }
}