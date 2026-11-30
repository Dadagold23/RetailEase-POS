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

namespace NEXTEP.Gateway.WebControls
{
   
    
    public partial class SelectPosition : System.Web.UI.UserControl
    {
        public delegate void MoveRowDelegate(int startingPosition, string referenceId, bool moveBefore);

        public event MoveRowDelegate MoveRow;

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public DropDownList OptionDropdown
        {
            get
            {
                return ddlOption;
            }
        }
        
        public void InitControl(string title, string name, ObjectDataSource source, string sourceKey, string sourceName, string startingId)
        {
            mpeMove.Show();
            this.Visible = true;

            lblTitle.Text = "Move " + title + ":";
            lblOption.Text = name + ":";

            ddlOption.DataSource = source;
            ddlOption.DataTextField = sourceName;
            ddlOption.DataValueField = sourceKey;
            ddlOption.DataBind();

            ViewState["StartingId"] = startingId;
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            if (MoveRow != null)
            {
                MoveRow(int.Parse(ViewState["StartingId"].ToString()), ddlOption.SelectedValue, radBefore.Checked);
            }

            mpeMove.Hide();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            mpeMove.Hide();
        }
    }
}