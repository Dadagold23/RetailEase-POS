using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class SecurityProfileEdit : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new EventHandler(SecurityProfileEdit_DataBinding);
            base.OnInit(e);
        }

        void SecurityProfileEdit_DataBinding(object sender, EventArgs e)
        {
            object securityProfileId = DataBinder.Eval(DataItem, "SecurityProfileId");
            object name = DataBinder.Eval(DataItem, "Name");

            if (name != DBNull.Value)
            {
                txtName.Text= name.ToString();
            }

            if (securityProfileId != DBNull.Value)
            {
                ViewState["SecurityProfileId"] = Guid.Parse(securityProfileId.ToString());
                btnSave.CommandName = "Update";
            }
            else
            {
                btnSave.CommandName = "PerformInsert";
            }
        }

        public Guid SecurityProfileId
        {
            get
            {
                return Guid.Parse(ViewState["SecurityProfileId"].ToString());
            }
        }

        private object _dataItem = null;
        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }

        public string Name
        {
            get
            {
                return txtName.Text;
            }
        }

        /// <summary>
        /// returns non empty if there is a validation error with the entry controls
        /// </summary>
        public string GetValidationError()
        {
            if (Page.IsValid)
            {
                //TODO: any validation here?
            }
            else
            {
                return "invalid";
            }


            return string.Empty;
        }
    }
}