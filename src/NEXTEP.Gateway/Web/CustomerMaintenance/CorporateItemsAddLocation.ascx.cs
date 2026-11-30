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

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class CorporateItemsAddLocation : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["CustomerMaintenance_CompanyId"] != null)
            {
                dsLocations.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBConnectionString(Session["CustomerMaintenance_CompanyId"].ToString());
            }
            else
            {
                dsLocations.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            }
        }


        public void InitControl()
        {
            dsLocations.DataBind();
            ddlLocation.DataBind();
        }

        public Guid LocationId
        {
            get
            {
                return new Guid(ddlLocation.SelectedValue); 
            }
        }

        public OrderProcess.OrderProcess.LocationPendingStatus AddStatus
        {
            get
            {
                if (radRemoveAll.Checked)
                {
                    return NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_RemoveAllExistingItems;
                }
                else if (radMoveAll.Checked)
                {
                    return NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_MoveAllItemsToCorporateLevel;
                }
                else // (radRmoveWherePOSID.Checked)
                {
                    return NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Add_RemoveAllItemsWherePOSIDExists;
                }
            }
        }
    }
}