/// Copyright © 2006 NEXTEP SYSTEMS.  All rights reserved.
using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;

/// <summary>
/// Summary description for PageSecurity
/// </summary>
public class PageSecurity : IHttpModule    
{
    public PageSecurity() 
    {
    }

    #region IHttpModule Members

    public void Dispose()
    {
    }

    public void Init(HttpApplication context)
    {
        context.BeginRequest += (new EventHandler(this.Application_BeginRequest));
    }

    private void Application_BeginRequest(Object source, EventArgs e)
    {
        // Cast the source as an HttpApplication instance.
        HttpApplication Application = (HttpApplication)source;

        string redirectUrl = Application.Request.Url.AbsoluteUri.Replace("http://", "https://").ToLower();

        // Check to see if the www is in the url
        if (redirectUrl.Contains("www") == false)
        {
            // Add the www to the url as well as the https.
            redirectUrl = redirectUrl.Replace("https://", "https://www.");

        }

        redirectUrl = redirectUrl.Replace(".com", ".net");

        if (!Application.Request.IsSecureConnection)
        {
            System.Diagnostics.Debug.WriteLine(Application.Request.Url.AbsoluteUri);

            if ((!HttpContext.Current.IsDebuggingEnabled) && (redirectUrl.Contains("webservices") == false))
            {

                HttpContext.Current.Response.Redirect(redirectUrl, true);
            }

        }
    }
    #endregion
}
