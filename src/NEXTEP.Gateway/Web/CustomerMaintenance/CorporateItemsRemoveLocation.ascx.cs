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
    public partial class CorporateItemsRemoveLocation : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void InitControl(Guid locationId)
        {
            ViewState["locationid"] = locationId;
        }

        public Guid LocationId
        {
            get
            {
                return new Guid(ViewState["locationid"].ToString());
            }
        }

        public OrderProcess.OrderProcess.LocationPendingStatus RemoveStatus
        {
            get
            {
                if (radDisconnect.Checked)
                {
                    return NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Remove_DisconnectAndRemoveCorporateItems;
                }
                else
                {
                    return NEXTEP.Gateway.OrderProcess.OrderProcess.LocationPendingStatus.Remove_CopyAllCorporateItemsToLocationLevel;
                }
            }
        }
    }
}