using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
    public partial class LocationAction : BasePage
    {
        protected override void OnPreInit(EventArgs e)
        {
            base.OnPreInit(e);

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    //get the action to load
                    Guid actionId = Guid.Empty;

                    if (!Guid.TryParse(Request.QueryString["id"], out actionId))
                    {
                        AddNotificationMsg(Resources.NotificationMessages.LocationAction_NoActionHeader, Resources.NotificationMessages.LocationAction_NoActionDescription);
                    }
                    else
                    {
                        //look up the action and complete it
                        string actionMessage = string.Empty;
                        NEXTEP.Gateway.Common.API.LocationAction action = new Common.API.LocationAction(actionId);

                        //set the selected company and location based on the action
                        base.CompanyId = Common.API.Locations.GetLocation(action.LocationId.ToString()).CompanyId;
                        base.LocationId = action.LocationId.ToString();

                        if (action.CompleteAction())
                        {
                            AddNotificationMsg(Resources.NotificationMessages.LocationAction_CompleteHeader, action.GetCompleteMessage());
                        }
                        else
                        {
                            AddNotificationMsg(Resources.NotificationMessages.LocationAction_ActionFailedHeader, action.GetFailureMessage());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(ex);
                AddNotificationMsg(Resources.NotificationMessages.LocationAction_NoActionHeader, Resources.NotificationMessages.LocationAction_NoActionDescription);
            }
        }

        protected override bool RedirectBackOnLogin()
        {
            return (Request.QueryString["id"] != null);
        }
        
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {

        }
    }
}