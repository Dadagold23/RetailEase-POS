using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.WebControls
{
    /// <summary>
    /// simple base class for usercontrols that exposes the base page without having to cast.
    /// Also has some some pass through properties for easy access
    /// </summary>
    public class BaseUserControl : System.Web.UI.UserControl
    {

        public BasePage BasePage
        {
            get
            {
                return (BasePage)Page;
            }
        }


        public BaseMaster MasterPage
        {
            get
            {
                return BasePage.MasterPage;
            }
        }

        public Common.API.Company CurrentCompany
        {
            get
            {
                return BasePage.CurrentCompany;
            }
        }


        public Common.API.Locations CurrentLocation
        {
            get
            {
                return BasePage.CurrentLocation;
            }
        }

        public Common.API.Users CurrentUser
        {
            get
            {
                return BasePage.CurrentUser;
            }
        }

        public string CompanyId
        {
            get
            {
                return BasePage.CompanyId;
            }
        }

        public string LocationId
        {
            get
            {
                return BasePage.LocationId;
            }
        }
    }
}