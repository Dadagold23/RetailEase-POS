using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NEXTEP.Gateway.Controllers;

namespace NEXTEP.Gateway.MVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            string rootPage = $"{Request.Url.Scheme}://{Request.Url.Authority}{Url.Content("~")}Login.aspx";
            return Redirect(rootPage);

        }
    }
}