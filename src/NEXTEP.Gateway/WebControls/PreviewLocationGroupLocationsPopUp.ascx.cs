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
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.WebControls
{
    public partial class PreviewLocationGroupLocationsPopUp : System.Web.UI.UserControl
    {

        private string _locationGroupId = null;
        private string _locationGroupName = string.Empty;

        public string LocationGroupId
        {
            set
            {
                _locationGroupId = value;
            }
        }

        public string LocationGroupName
        {
            set
            {
                _locationGroupName = value;
                lnkShowLocations.Text = _locationGroupName;
                lnkShowLocations.Font.Underline = true;                
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void pnlGroupLocations_PreRender(object sender, EventArgs e)
        {
            ShowLocations();
        }


        private void ShowLocations()
        {
            lnkShowLocations.Font.Underline = false;
            pnlGroupLocations.Visible = false;

            if (_locationGroupId != null)
            {
                SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
                DataSet ds;

                try
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.VarChar, 256);
                    prm[0].Value = _locationGroupId;

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationGroupLocations", prm);

                    lbLocations.DataSource = ds.Tables["Table"].DefaultView;
                    lbLocations.DataTextField = "Name";
                    lbLocations.DataBind();

                    if (lbLocations.Items.Count <= 0)
                    {
                        lnkShowLocations.Font.Underline = false;
                        pnlGroupLocations.Visible = false;
                    }
                    else
                    {
                        lnkShowLocations.Font.Underline = true;
                        pnlGroupLocations.Visible = true;
                    }

                }
                catch (Exception ex)
                {
                    Common.API.Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }
            }
        }


    }
}