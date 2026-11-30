using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class ControlUtilities
    {

        /// <summary>
        /// causes all buttons on the page with the same validation group to be disabled when posting back
        /// </summary>
        /// <param name="page"></param>
        /// <param name="button"></param>
        public static void ForceSingleButtonClick(Page page, Button button)
        {
            ForceSingleButtonClick(page, button, false);
        }

        public static void ForceSingleButtonClick(Page page, Button button, bool attachPostbackBehavior)
        {
            if (attachPostbackBehavior)
            {
                button.UseSubmitBehavior = false;
                PostBackOptions options = new PostBackOptions(button);
                button.OnClientClick += "; DisableButtons(); "  + page.ClientScript.GetPostBackEventReference(options);
            }
            else
            {
                button.UseSubmitBehavior = false;
                button.OnClientClick += "; DisableButtons(); "; 
            }
        }

        /// <summary>
        /// This function can be used when you have three phone number controls, that need to be populated with a phone number text.
        /// </summary>
        /// <param name="phoneValue">The phone number that needs to be split among the controls</param>
        /// <param name="areaCode">control for the first three digits of phone number</param>
        /// <param name="prefix">control for the second three digits of phone number</param>
        /// <param name="number">control for the last four digits</param>
        public static void PopulatePhoneFields(string phoneValue, TextBox areaCode, TextBox prefix, TextBox number)
        {
            // Parse out the phone number parts if there is enough data
            if (phoneValue.Length >= 3)
            {
                areaCode.Text = phoneValue.Substring(0, 3);
            }
            else
            {
                areaCode.Text = string.Empty;
            }

            if (phoneValue.Length >= 6)
            {
                prefix.Text = phoneValue.Substring(3, 3);
            }
            else
            {
                prefix.Text = string.Empty;
            }

            if (phoneValue.Length >= 10)
            {
                number.Text = phoneValue.Substring(6);
            }
            else
            {
                number.Text = string.Empty;
            }
        }
    }
}
