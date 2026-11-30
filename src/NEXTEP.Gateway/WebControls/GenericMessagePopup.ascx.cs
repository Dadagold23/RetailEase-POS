using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebControls
{
    public partial class GenericMessagePopup : BaseUserControl
    {
        public delegate void MessageComplete(string message);
        public event MessageComplete OnMessageComplete;

        protected void Page_Load(object sender, EventArgs e)
        {
        }


        public void ShowPopup()
        {
            txtMessage.Text = string.Empty;
            mpePopup.Show();
        }
        
        
        protected void btnPopupOk_Click(object sender, EventArgs e)
        {
            OnMessageComplete(txtMessage.Text);
            mpePopup.Hide();
        }

        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            mpePopup.Hide();
            OnMessageComplete(string.Empty);
        }
    }
}