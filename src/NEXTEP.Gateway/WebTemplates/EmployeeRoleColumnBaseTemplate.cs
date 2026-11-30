using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.WebTemplates
{
    public class EmployeeRoleColumnBaseTemplate : ITemplate
    {
        private ListItemType _templateType;

        protected EmployeeRoleColumnBaseTemplate(ListItemType type)
        {
            _templateType = type;
        }

        protected ListItemType TemplateType
        {
            get { return _templateType; }
        }

        #region ITemplate Members

        /// <summary>
        /// Adds the appropriate control based on the template type that this instance was initialized with.
        /// </summary>
        /// <param name="container">The container control to add the newly created child control to.</param>
        public void InstantiateIn(Control container)
        {
            InstantiateAndAddTo(container);
        }

        #endregion

        protected virtual void InstantiateAndAddTo(Control container)
        {
        }
    }
}
