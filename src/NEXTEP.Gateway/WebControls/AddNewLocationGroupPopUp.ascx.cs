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
    public partial class AddNewLocationGroupPopUp : System.Web.UI.UserControl
    {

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
                prm[0] = new SqlParameter("@LocationGroupId", SqlDbType.UniqueIdentifier);
                prm[0].Value = Guid.NewGuid();
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[1].Value = companyId;
                prm[2] = new SqlParameter("@GroupName", SqlDbType.VarChar, 50);
                prm[2].Value = txtGroupName.Text;
                prm[3] = new SqlParameter("@GroupDescription", SqlDbType.VarChar, 300);
                prm[3].Value = txtGroupDescription.Text;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AddLocationGroup", prm);

                pcePopup.Cancel();

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                ShowError(ex.Message);
            }
            finally
            {
                sqlConn.Close();
            }
            
        }

        protected void pnlNewGroup_PreRender(object sender, EventArgs e)
        {
            ClearControls(); 
        }

        private void ClearControls()
        {
            txtGroupName.Text = "";
            txtGroupDescription.Text = "";
            txtGroupName.Focus(); 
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

                DataSet ds = GetCompanyLocationGroups();

                if (ds.Tables.Contains("Table") == true)
                {
                    Boolean alreadyExists = false;

                    foreach (DataRow dr in ds.Tables["Table"].Rows)
                    {
                        if (txtGroupName.Text.ToUpper() == dr["LocationGroupName"].ToString().ToUpper())
                        {
                            alreadyExists = true;
                            break;
                        }
                    }

                    if (alreadyExists == true)
                    {
                        lblError.Visible = true;
                        lblError.Text = "Error: The group name must be unique.";
                    }
                    else
                    {
                        SaveLocationGroup();
                    }

                }
                else
                {
                    SaveLocationGroup();
                }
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

        protected void btnCancel_Click1(object sender, EventArgs e)
        {
            pcePopup.Cancel();
        }


        private void ShowError(string error)
        {
            lblError.Visible = true;
            lblError.Text = error;
        }

        private DataSet GetCompanyLocationGroups()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            string companyId = Session["CustomerMaintenance_CompanyId"].ToString();
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[0].Value = companyId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "[GetGroupLocationsByCompany]", prm);

                return ds;

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                ShowError(ex.Message);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

    }
}