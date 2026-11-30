using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.CustomerMaintenance.Compare
{
	public partial class ConfigurationXmlPopup : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.CustomerMaintenance_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			
		}
	}
}