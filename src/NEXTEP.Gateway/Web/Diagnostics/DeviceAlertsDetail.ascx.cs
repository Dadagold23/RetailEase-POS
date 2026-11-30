using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Log;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.Diagnostics
{             
    public partial class DeviceAlertsDetail : System.Web.UI.UserControl
    {
        private object _dataItem = null;
        public string pcid = String.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (DataBinder.Eval(DataItem, "PCId") != null)
            {
                pcid = DataBinder.Eval(DataItem, "PCId").ToString();
            }
            Guid companyId = Guid.Parse(Session["CompanyId"] as string);
            Guid locationId = Guid.Parse(Session["LocationId"] as string);
            DateTime startDate = Convert.ToDateTime(Session["diagnosticsStartDate"].ToString());
            DateTime endDate = Convert.ToDateTime(Session["diagnosticsEndDate"].ToString());

            try
            {
                DataSet ds = Common.API.Diagnostics.GetDiagnosticAlertsByDevice(companyId, locationId, startDate, endDate, pcid);
                if (ds != null)
                {
                    grdDeviceDiagnostic.DataSource = ds;
                    grdDeviceDiagnostic.DataBind();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdDeviceDiagnostic_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                DataRowView rowview = (DataRowView)item.DataItem;
                string severity = rowview["Severity"].ToString();
                Image img = (Image)item["Severity"].Controls[0];
                img.ImageUrl = String.Format("./Images/{0}.jpg", severity);
            }
        }

        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }
    }
}