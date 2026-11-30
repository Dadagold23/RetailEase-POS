using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

namespace NEXTEP.Gateway
{
	public abstract class BaseMaster : System.Web.UI.MasterPage
	{

		public abstract ScriptManager MasterScriptManager { get; }
		public abstract WebControls.NotificationPrompt NotificationPrompt { get; }
		protected abstract Literal DefaultScriptAndStyles { get; }
		public abstract WebControls.SiteMapPath GetSiteMapPath();

		public BasePage BasePage
		{
			get
			{
				return (BasePage)base.Page;
			}
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			if (!Page.IsPostBack)
			{
				if (DefaultScriptAndStyles != null)
				{
					// Make jquery and default styles available on all pages - set up default scripts & styles
                    ScriptAndStyles.DefaultScriptAndStyles(this.DefaultScriptAndStyles);
				}
			}
		}
	   

		/// <summary>
		/// Sets the title of the current node in the breadcrumb.
		/// </summary>
		/// <param name="title"></param>
		public void SetCurrentSiteMapNodeTitle(string title)
		{
			this.GetSiteMapPath().SetCurrentNodeTitle(title);
		}

		protected void LogOut()
		{
			// The user logged out so that all session and viewstate info should be cleared out.
			//
			Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "User Logged out: " + Context.User.Identity.Name);
			FormsAuthentication.SignOut();
			Session.Clear();
			Session.Abandon();
			FormsAuthentication.RedirectToLoginPage();
		}


        public virtual void LoadMenu()
        {

        }

        public virtual void ShowPendingChanges(string clientPage)
        {

        }
    }
}