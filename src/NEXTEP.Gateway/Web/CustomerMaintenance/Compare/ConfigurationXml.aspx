<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ConfigurationXml.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Compare.CompareConfigurationXml" Title="Untitled Page" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="head" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript">
		$(function () {
			$('.gridCompareBtn').click(function (e) {
				e.preventDefault();
				var row = $(this).parent();
				var locationid = row.find('.locationid').text();
				var filetype = row.find('.filetype').text();
				var configid = row.find('.configid').text();
				var auditid1 = row.find('.auditid1').text();
				var auditid2 = row.find('.auditid2').text();

				var url = 'ConfigurationXmlPopup.aspx?locationid=' + locationid
					+ '&filetype=' + filetype
					+ '&configurationid=' + configid
					+ '&auditid1=' + auditid1
					+ '&auditid2=' + auditid2;

				window.radopen(url);
			});
		});
	</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
	<telerik:RadWindowManager ID="radWindow" runat="server" Modal="true" EnableShadow="true" Animation="Fade" DestroyOnClose="true" 
            VisibleStatusbar="false" Height="500px" Width="800px" 
        Behaviors="Close, Move, Resize" BackColor="#E9E9E9" IconUrl="~/favicon.ico">
	</telerik:RadWindowManager>

	<telerik:RadGrid ID="radgrid" runat="server" OnNeedDataSource="radgrid_NeedDataSource" OnItemDataBound="radgrid_ItemDataBound" >
		<MasterTableView >
			<Columns>
				<telerik:GridBoundColumn ItemStyle-CssClass="locationid" UniqueName="locationid" DataField="locationid" Display="false"></telerik:GridBoundColumn>
				<telerik:GridBoundColumn ItemStyle-CssClass="locationidentifier" UniqueName="locationidentifier" DataField="locationidentifier"></telerik:GridBoundColumn>
				<telerik:GridBoundColumn ItemStyle-CssClass="filetype" UniqueName="filetype" DataField="filetype"></telerik:GridBoundColumn>
				<telerik:GridHyperLinkColumn NavigateUrl="#" Text="Compare" ItemStyle-CssClass="gridCompareBtn" ></telerik:GridHyperLinkColumn>
				<telerik:GridBoundColumn ItemStyle-CssClass="configid" UniqueName="publishedconfigurationid" DataField="publishedconfigurationid" Display="false"></telerik:GridBoundColumn>
				<telerik:GridBoundColumn ItemStyle-CssClass="auditid1" UniqueName="auditid1" DataField="auditid1" Display="false"></telerik:GridBoundColumn>
				<telerik:GridBoundColumn ItemStyle-CssClass="auditid2" UniqueName="auditid2" DataField="auditid2" Display="false"></telerik:GridBoundColumn>
			</Columns>
		</MasterTableView>
	</telerik:RadGrid>
</asp:Content>