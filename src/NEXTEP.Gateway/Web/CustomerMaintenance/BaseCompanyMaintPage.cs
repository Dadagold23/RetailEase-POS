using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public abstract class BaseCompanyMaintPage : BasePage
    {
        public override bool IsPageTracked
        {
            get
            {
                return false;
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return false;
            }
        }

        public override bool AllowLocationChange
        {
            get
            {
                return false;
            }
        }


        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }


        public override bool ShowCompanyChange
        {
            get
            {
                return false;
            }
        }


        /// <summary>
        /// The selected company that comp maintence is working with
        /// </summary>
        public Guid SelectedCompanyId
        {
            get
            {
                if (Session["CustomerMaintenance_CompanyId"] == null)
                {
                    return Guid.Empty;
                }
                return new Guid(Session["CustomerMaintenance_CompanyId"].ToString());
            }
            set
            {
                Session["CustomerMaintenance_CompanyId"] = value;
            }
        }

        public string SelectedCompanyIdentifier
        {
            get
            {
                if (Session["CustomerMaintenance_CompanyId"] != null)
                {
                    return SelectedCompany.CompanyIdentifier;
                }
                return null;
            }
        }

        public Common.API.Company SelectedCompany
        {
            get
            {
                if (Session["CustomerMaintenance_CompanyId"] != null)
                {
                    return Common.API.Company.GetCompany(Session["CustomerMaintenance_CompanyId"].ToString());
                }
                return null;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Session["menuname"] = null;
            DoCompanyTest();
        }

        internal override void ValidateRoleForView()
        {
            base.ValidateRoleForView();

            if (!CurrentUser.IsNEXTEPUser)
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, "This use is not a NEXTEP user and is not authorized to access customer maintenance");
                Response.Redirect("~/NotAuthorized.aspx?permission=" + RequiredPermissionForView);
            }
        }

        protected virtual void DoCompanyTest()
        {
            //If company id is empty redirect unless they are doing a full user search, where company id is optional.
            if (SelectedCompanyId == Guid.Empty && !FullUserSearch)
            {
                Response.Redirect("~/Web/CustomerMaintenance/Default.aspx");
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerMaintenance_Access; }
        }

        protected bool FullUserSearch
        {
            get
            {
                if (Session["FullUserSearch"] != null)
                {
                    return (bool)Session["FullUserSearch"];
                }
                else
                {
                    return false;
                }
            }
            set
            {
                Session["FullUserSearch"] = value;
            }
        }
    }
}