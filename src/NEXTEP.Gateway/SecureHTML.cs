/// Copyright 2015 NEXTEP SYSTEMS.  All rights reserved.
using System;
using System.Data;
using System.Configuration;
using System.Web;

/// <summary>
/// SecureHTML is used to force a user to login before accessing static pages
/// The following settings needs to be added to the handlers section of the web.config to active this class
/// <add name="SecureHTML" path="*.html" verb="*" type="SecureHTML, NEXTEP.Gateway" resourceType="Unspecified" preCondition="integratedMode" />
/// </summary>
public class SecureHTML : IHttpHandler
{

    public bool IsReusable
    {
        get
        {
            return true;
        }
    }

    public void ProcessRequest(HttpContext context)
    {
        if (context.User.Identity.IsAuthenticated)
        {
            context.Response.TransmitFile(context.Request.Url.AbsolutePath);
        }
        else
        {
            context.Response.Redirect("~/login.aspx");
        }
    }
}