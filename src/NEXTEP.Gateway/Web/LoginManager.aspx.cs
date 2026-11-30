using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.Web
{
	public partial class LoginManager : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			uplader.TargetFolder = "~/Images/Login/";
			try
			{
				if (Session["logincss"] == null)
				{
					Session["logincss"] = File.ReadAllText(Server.MapPath("~/Style/login.css"));
				}

				if (string.IsNullOrEmpty(LoginSiteEditor.Text))
				{
					LoginSiteEditor.Text = Session["logincss"].ToString();
				}

				ImageList.Items.Clear();
				foreach (string x in Directory.GetFiles(Server.MapPath("~/Images/Login")))
				{
					ImageList.Items.Add(Path.GetFileName(x));
				}
				
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}

			try
			{
				if (!IsPostBack)
				{
					XmlDocument title = new XmlDocument();
					title.Load(Server.MapPath("~/tooltip.xml"));
					tooltipText.Text = title.SelectSingleNode("tooltip").InnerText;
				}
			}
			catch (Exception)
			{

			}
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.SystemManagement_Access; }
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{

		}

		protected void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				XmlDocument title = new XmlDocument();
				title.Load(Server.MapPath("~/tooltip.xml"));
				title.SelectSingleNode("tooltip").InnerText = tooltipText.Text;
				title.Save(Server.MapPath("~/tooltip.xml"));
			}
			catch (Exception)
			{

			}

			try
			{
				File.WriteAllText(Server.MapPath("~/Style/login.css"), LoginSiteEditor.Text);
				Session["logincss"] = null;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnRestoreOriginal_Click(object sender, EventArgs e)
		{
			try
			{
				Session["logincss"] = File.ReadAllText(Server.MapPath("~/Style/login.original.css"));
				LoginSiteEditor.Text = Session["logincss"].ToString();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnUndoChanges_Click(object sender, EventArgs e)
		{
			try
			{
				Session["logincss"] = File.ReadAllText(Server.MapPath("~/Style/login.css"));
				LoginSiteEditor.Text = Session["logincss"].ToString();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void uploadOk_Click(object sender, EventArgs e)
		{

		}

	}
}