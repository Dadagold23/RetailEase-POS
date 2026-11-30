using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.Location
{
    public class LocationProjectVertical
    {
        public static void BindDropdown(System.Web.UI.WebControls.DropDownList dropdown)
        {
            try
            {
                dropdown.Items.Clear();
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(Utilities.Database.GetMyNextepConnectionSring(), "LocationProjectVertical_Search");
                dropdown.DataTextField = "Name";
                dropdown.DataValueField = "LocationProjectVerticalId";
                dropdown.DataSource = ds.Tables[0];
                dropdown.DataBind();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
