using System;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Reflection;

namespace NEXTEP.Gateway.Common.API
{
    public class ViewManager
    {
        public static string RenderView(string path)
        {
            return RenderView(path, null, null);
        }

        public static string RenderView(string path, object data, object data2)
        {
            Page pageHolder = new Page();
            UserControl viewControl = (UserControl)pageHolder.LoadControl(path);
            viewControl.ID = "myc";
            if (data != null)
            {
                Type viewControlType = viewControl.GetType();
                PropertyInfo prop = viewControlType.GetProperty("Data");

                if (prop != null)
                {
                    prop.SetValue(viewControl, data, null);
                }
                else
                {
                    throw new Exception("View file: " + path + " does not have a public Data property");
                }
            }

             if (data2 != null)
            {
                Type viewControlType2 = viewControl.GetType();
                PropertyInfo prop2 = viewControlType2.GetProperty("Data2");

                if (prop2 != null)
                {
                    prop2.SetValue(viewControl, data2, null);
                }
                else
                {
                    throw new Exception("View file: " + path + " does not have a public Data property");
                }
            }

            pageHolder.Controls.Add(viewControl);

            StringWriter output = new StringWriter();
            HttpContext.Current.Server.Execute(pageHolder, output, false);

            return output.ToString();
        }
    }
}