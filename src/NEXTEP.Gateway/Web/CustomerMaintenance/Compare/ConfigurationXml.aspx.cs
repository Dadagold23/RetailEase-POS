using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using System.Data;
using Telerik.Web.UI;


namespace NEXTEP.Gateway.Web.CustomerMaintenance.Compare
{
	public partial class CompareConfigurationXml : BasePage
    {
        private Guid _auditHeaderId1;
		private Guid _auditHeaderId2;
		private Common.API.Audit _auditHeader1;
		private Common.API.Audit _auditHeader2;
		private DataTable _configurationTable;

        //private Common.API.Audit _auditHeader;

        protected void Page_Load(object sender, EventArgs e)
        {
			if (!IsPostBack)
			{
				if (Session["AuditCompareList"] != null)
				{
					List<Guid> auditList = (List<Guid>)Session["AuditCompareList"];

					if (auditList.Count != 2)
					{
						AddNotificationError("Audits Ids not found, Please return to Audit Page.");
					}
					else
					{
						_auditHeaderId1 = auditList[0];
						_auditHeaderId2 = auditList[1];

						_auditHeader1 = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, _auditHeaderId1);
						_auditHeader2 = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, _auditHeaderId2);

						if (DateTime.Compare(_auditHeader1.TimeStamp, _auditHeader2.TimeStamp) > 0)
						{
							Guid temp = _auditHeaderId1;
							_auditHeaderId1 = _auditHeaderId2;
							_auditHeaderId2 = temp;

							_auditHeader1 = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, _auditHeaderId1);
							_auditHeader2 = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, _auditHeaderId2);
						}

						_configurationTable = Common.API.Configuration.GetConfigurationInformationForComparison(_auditHeaderId1.ToString(), _auditHeaderId2.ToString(), CurrentCompany.CompanyId);
					}
				}
				else
				{
					AddNotificationError("Audits Ids not found, Please return to Audit Page.");
				}

				string AuditQueryString = Request.UrlReferrer.AbsoluteUri;


				SiteMapPath oSiteMapPath = (SiteMapPath)this.Master.FindControl("SiteMapPath");
				SiteMapNodeItem oBreadCrumb = (SiteMapNodeItem)oSiteMapPath.Controls[2];
				((System.Web.UI.HtmlControls.HtmlAnchor)oBreadCrumb.Controls[0]).HRef = AuditQueryString;
			}

			




        }


        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return NEXTEP.Gateway.Common.Enumerations.Permissions.CustomerMaintenance_Access; }
        }

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{

		}

		private string GetFileType(int filetypeid)
		{
			return Enum.Parse(typeof(NEXTEP.Common.Enumerations.ConfigurationFileType), filetypeid.ToString()).ToString();
		}

		protected void radgrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
		{
			radgrid.DataSource = _configurationTable;
		}

		protected void radgrid_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
		{
			try
			{
				if (e.Item is GridDataItem)
				{
					GridDataItem dataItem = (GridDataItem)e.Item;
					dataItem["filetype"].Text = GetFileType(int.Parse(dataItem["filetype"].Text));
					if (dataItem.DataItem != null)
					{
						DataRowView rowView = (DataRowView)dataItem.DataItem;

						bool config1exists = (bool)rowView.Row["configuration1exists"];
						bool config2exists = (bool)rowView.Row["configuration2exists"];

						if (!config1exists || !config2exists)
						{
							dataItem.Style.Add("background-color", "#F8C806");
							dataItem.Style.Add("color", "black");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

	}
}