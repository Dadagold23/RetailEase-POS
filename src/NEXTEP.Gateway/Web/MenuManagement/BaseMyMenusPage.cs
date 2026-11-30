using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public abstract class BaseItemsPage : BasePage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            if (CurrentMenuValues.CurrentOrderProcess == null 
                || (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit && (Request.QueryString["corp"] ?? string.Empty) == "true")
                || (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit && (Request.QueryString["corp"] ?? string.Empty) != "true"))
            {
                Logger.Publish(Log.LogLevel.Informational, "User entered myMenus page with mismatch corp and local values. Redirecting out of this and clearing all loaded menus");
                CurrentMenuValues.ItemEditMode = CurrentMenuValues.ItemEditModeEnum.LocalItemEdit;
                CurrentMenuValues.ClearCurrentMenus();
                Response.Redirect("Menu.aspx");
            }
        }

        public override bool ShowLocationChange
        {
            get
            {
                return (CurrentMenuValues.CurrentOrderProcess != null && !CurrentMenuValues.CurrentOrderProcess.IsAbstract);
            }
        }
    }
}