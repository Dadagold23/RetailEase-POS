using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.WebTemplates
{
    public class EmployeeRoleColumnHeaderTemplate : EmployeeRoleColumnBaseTemplate
    {
        private string _columnTitle;

        public EmployeeRoleColumnHeaderTemplate(ListItemType type, string coltitle)
            : base(type)
        {
            _columnTitle = coltitle;
        }

        protected override void InstantiateAndAddTo(Control container)
        {
            switch (TemplateType)
            {
                case ListItemType.Header:
                    Label lblTitle = new Label();
                    lblTitle.EnableViewState = true;
                    lblTitle.Text = _columnTitle;
                    container.Controls.Add(lblTitle);
                    break;
                default:
                    // Any other case won't be handled.
                    break;
            }
        }
    }
}
