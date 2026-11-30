using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Xml;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Web.TrainingMaterials
{
    public partial class Viewer : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["fileName"] != null)
            {
                trainingvideo.Attributes.Add("src", String.Format(NEXTEP.Gateway.Properties.Settings.Default.VIMEO_URL, Request.QueryString["fileName"].ToString()));
                lblVideoDescription.Text = Request.QueryString["Description"].ToString();
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.TrainingMaterials_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }
    }
}
