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
using System.Data.SqlClient; 
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebControls
{
    public partial class UpdateLocationGroupPopUp : System.Web.UI.UserControl
    {

        private string _groupId;
        private string _groupName;
        private string _groupDesription;


        public string GroupId
        {
            set
            {
                _groupId = value;
                if(value != txtGroupId.Text)
                {
                    txtGroupId.Text = value; 
                }
            }
        }

        public string GroupName
        {
            set
            {
                _groupName = value;
                if (value != txtGroupName.Text)
                {
                    txtGroupName.Text = value;
                }
            }
        }

        public string GroupDescription
        {
            set
            {
                _groupDesription = value;
                if (value != txtGroupDescription.Text)
                {
                    txtGroupDescription.Text = value;
                }
            }
        }

        protected void NewGroup_Click(object sender, EventArgs e)
        {
            
        }

        protected void SaveLocationGroup()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            string companyId = Session["CustomerMaintenance_CompanyId"].ToString();

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.VarChar, 256);
                prm[0].Value = txtGroupId.Text;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[1].Value = companyId;
                prm[2] = new SqlParameter("@GroupName", SqlDbType.VarChar, 50);
                prm[2].Value = txtGroupName.Text;
                prm[3] = new SqlParameter("@GroupDescription", SqlDbType.VarChar, 300);
                prm[3].Value = txtGroupDescription.Text;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UpdateLocationGroup", prm);


            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                sqlConn.Close();
            }
            
        }

        protected void pnlNewGroup_PreRender(object sender, EventArgs e)
        {
            txtGroupDescription.Text = _groupDesription;
            txtGroupName.Text = _groupName;            
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            if (txtGroupName.Text.Length <= 0)
            {
                lblError.Visible = true;
                lblError.Text = "Group name is required.";
            }
            else
            {
                lblError.Visible = false;
                lblError.Text = "Error:";

                SaveLocationGroup();
            }
        }

        protected void txtGroupName_TextChanged(object sender, EventArgs e)
        {
            if (txtGroupName.Text.Length > 0)
            {
                btnOK.Enabled = true;
            }
            else
            {
                btnOK.Enabled = false;
            }
        }

        private void ShowError(string error)
        {
            lblError.Visible = true;
            lblError.Text = error;
        }

    }
}