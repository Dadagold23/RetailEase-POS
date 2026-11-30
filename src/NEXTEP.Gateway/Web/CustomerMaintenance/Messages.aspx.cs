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

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class Messages : BaseCompanyMaintPage
    
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["EditingMessage"] = null;
                pnlList.Visible = true;
                BindGrids();

            }
        }

        protected override void DoCompanyTest()
        {
           
            //If company id is empty redirect unless they are doing a full user search, where company id is optional.
           
        }

        public void GetListOfCompanies()
        {
            messCompanyId.DataSource = Company.GetAllCompanies();
            messCompanyId.DataTextField = "Name";
            messCompanyId.DataValueField = "CompanyId";
            messCompanyId.DataBind();
            messCompanyId.Items.Insert(0, "");
         }
        
            
        public void BindGrids()
        {
            string Production = ddlFoundationDeli.SelectedValue;
                      
            if (Production == "Foundation" || Production == "Deli")
            {
                DataSet ds = Common.API.Messages.GetFoundationOrDeliMessages(Production);
                rgMessages.DataSource = ds;
            }
            else
            {
                DataSet ds = Common.API.Messages.GetMessages();
                rgMessages.DataSource = ds;
            }

                rgMessages.DataBind();
                
           if (Production == "Archived" )
           {
               DataSet ds = Common.API.Messages.GetArchivedMessages();
               rgMessages.DataSource = ds;
               rgMessages.DataBind();
           }
        
        } 

       
        public Common.API.Messages FillMessageForSave(Common.API.Messages message)
        {
            message.Subject = messSubject.Text.ToString();
            message.Description = messDescription.Text.ToString();
            message.Production = messProduction.SelectedValue;
            message.EffectiveDate = messEffectiveDate.SelectedDate.ToString();
            message.IsArchive = false;
            message.CompanyId = messCompanyId.SelectedValue == string.Empty ? null : messCompanyId.SelectedValue;
            message.CreatedBy = CurrentUser.UserId;
            message.CreatedDateAndTime = DateTime.Now;
            return message;
        }

         protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            newMessageBtn.Visible = (rights == Common.Enumerations.PermissionRights.Full);
        }


        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerMaintenance_Messages; }
        }

        protected void Message_ItemCommand(object sender, GridCommandEventArgs e)
        {
            GridDataItem item = (GridDataItem)e.Item;
            Guid id = (Guid)item.GetDataKeyValue("MessageId");
            Common.API.Messages message = Common.API.Messages.getMessage(id);
           
            if (message != null)
            {
                switch (e.CommandName)
                {
                   
                    case "Edit":
                        Session["EditingMessage"] = message;
                        pnlEdit.Visible = true;
                        pnlList.Visible = false;
                        ViewState["EditOrAdd"] = "Edit";
                        FillEditPanel();
                        e.Canceled = true;
                        break;

                    case "DeleteMessage":
                        Common.API.Messages.DelMessage(id);
                        BindGrids();
                        break;
                }
             }
        }
        
        protected void newMessageBtn_Click(object sender, EventArgs e)
        {
            Common.API.Messages message = new Common.API.Messages();
            Session["EditingMessage"] = message;
            ViewState["EditOrAdd"] = "Add";
            FillEditPanel();
            messEffectiveDate.SelectedDate = DateTime.Now;
            pnlEdit.Visible = true;
            pnlList.Visible = false;
        }

        public void FillEditPanel()
        {
            Common.API.Messages message = (Common.API.Messages)Session["EditingMessage"];
            messSubject.Text = message.Subject;
            messDescription.Text = message.Description;
            if (!string.IsNullOrEmpty(message.EffectiveDate))
            {
                messEffectiveDate.SelectedDate = DateTime.Parse(message.EffectiveDate);
            }
            else
            {
                messEffectiveDate.SelectedDate = null;
            }
                messProduction.SelectedValue = message.Production;
            if (message.Production == "Customer")
            {
                messCompanyId.Text = message.CompanyId;
                oneCmp.Visible = true;
                GetListOfCompanies();
            }
            else
            {
                oneCmp.Visible = false;
            }
        }

        protected void ddlFoundationOrDeli_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (messProduction.SelectedValue == "Customer")
            {
                oneCmp.Visible = true;
                GetListOfCompanies();
               
            }
            else
            {
                oneCmp.Visible = false;
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                Common.API.Messages message = (Common.API.Messages)Session["EditingMessage"];
                FillMessageForSave(message);
                bool save = false;
                
                if (ViewState["EditOrAdd"].ToString() == "Edit")
                {
                    save = Common.API.Messages.UpdateMessage(message);

                }
                else
                {
                    save = Common.API.Messages.SaveNewMessage(message);

                }
                if (save)
                {
                    BindGrids();
                    pnlEdit.Visible = false;
                    pnlList.Visible = true;
                   
                    Session["EditingMessage"] = null;
                }
                else
                {  
                    AddNotificationError(Resources.NotificationMessages.Error_Message);             
                }
            } 
        }

        protected void ddlFoundationDeli_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrids();
        }

        protected void Cancel_Click(object sender, EventArgs e)
        {
            BindGrids();
            pnlEdit.Visible = false;
            pnlList.Visible = true;
            Session["EditingMessage"] = null;
        }
    }
}