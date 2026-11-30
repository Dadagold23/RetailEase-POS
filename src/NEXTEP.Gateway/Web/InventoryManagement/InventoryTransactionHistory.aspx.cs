using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using NEXTEP.Gateway.Common.API;
using System.Data.SqlClient;
using System.Text;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Provider;
namespace NEXTEP.Gateway.Web.InventoryManagement
{
    public partial class InventoryTransactionHistory : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            InitializeControls();
        }

        private void InitializeControls()
        {
            if (Session["StartInventoryTransactionHistoryDate"] != null)
            {
                txtStart.SelectedDate = (DateTime)Session["StartInventoryTransactionHistoryDate"];
            }

            if (Session["EndInventoryTransactionHistoryDate"] != null)
            {
                txtEnd.SelectedDate = (DateTime)Session["EndInventoryTransactionHistoryDate"];
            }
        }

        protected void grdInventoryTransactions_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                //PurchaseOrderItem poiManager = new PurchaseOrderItem();
                //poiManager.PurchaseOrderId = PurchaseOrderId;
                //poiManager.CompanyId = this.CompanyId;
                //grdInventoryTransactions.DataSource = poiManager.GetAll();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        /// <summary>
        /// Gets whether this page is read-only.
        /// </summary>
        public override bool IsReadOnly
        {
            get
            {
                return true;
            }
        }

        protected override string RequiredRoleForView
        {
            get { return "InventoryManagement"; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Provider.NextepRoleProvider.UserRoleRights rights)
        {
            grdInventoryTransactions.AllowAutomaticInserts = false;
        }
    }
}