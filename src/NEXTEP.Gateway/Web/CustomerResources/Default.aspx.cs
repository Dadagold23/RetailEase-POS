using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.CustomerResources
{
    public partial class Default : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PopulateResources();
        }

        protected void PopulateResources()
        {
            ResourceManagement rm = new ResourceManagement();
            DataSet ds = new DataSet();
            ds = rm.Resources(new Guid(CurrentCompany.CompanyId));
            ResourcesRadGrid.DataSource = ds;
            ResourcesRadGrid.DataBind();
        }

        protected void ResourcesRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                (item["Name"].Controls[0] as LinkButton).Text = ((e.Item as GridDataItem).GetDataKeyValue("Name").ToString());
            }
        } 

        protected void ResourcesRadGrid_DownloadCommand(object sender, GridCommandEventArgs e)
        {
            ResourceManagement rm = new ResourceManagement();
            GridDataItem item = (GridDataItem)e.Item;
            string name = ((e.Item as GridDataItem).GetDataKeyValue("Name").ToString());
            string fileName = rm.GetResourceFileName(name);
            string path = Properties.Settings.Default.Resources_ResourceDepository;

            Response.Clear();
            Response.ClearHeaders();
            Response.ClearContent();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.ContentType = URLHelper.GetContentType(fileName);
            try
            {
                Response.TransmitFile(path + "\\" + fileName);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, ex.ToString());
            }
            finally
            {
                Response.End();
            }
        }    

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Resources_Access; }
        }
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }
    }
}