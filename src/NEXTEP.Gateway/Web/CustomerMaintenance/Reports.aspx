<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Reports" Title="Reports" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<script type="text/javascript">
		_ph_offset = 60;
		_ph_SetMainContent = true;

		_resizeGrid = '<%= dgCompanyReports2.ClientID %>';
		_resizeGridOffset = 125;

		function ToggleReport(checkbox, report) {
			try {

				var reportname = $(checkbox).closest("span").attr("title");

				$.ajax({
					url: "Reports.aspx/ToggleCompanyReport",
					data: "{'reportName':'" + reportname + "'}",
					type: "POST",
					contentType: "application/json", // posting JSON content
					dataType: "json",  // type of data is JSON
					timeout: 10000,
					error: function (xhr, status) {
						//alert(status + " - " + xhr.responseText);
						window.console && console.log(status + " - " + xhr.responseText);
					}
				});

			} catch(e) {
				alert(e);
			}
		}
	</script>

	<div class="pageToolbar">
		<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>
		&nbsp;
		<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
		&nbsp;
		<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click"/>
		<input id="HiddenBox" type="text" style="visibility:hidden; width: 1px" />
		&nbsp;
		<asp:Button ID="btnAllReports" runat="server" Visible="<%# !IsReadOnly %>" OnCommand="btnAllReports_Command" CommandName="Reports" CommandArgument="All" Text="All Reports" />
		&nbsp;
		<asp:Button ID="btnNoReports" runat="server" Visible="<%# !IsReadOnly %>" OnCommand="btnAllReports_Command" CommandName="Reports" CommandArgument="None" Text="No Reports" />
	</div>

	<div class="editor">
		<telerik:RadGrid ID="dgCompanyReports2" runat="server" AllowPaging="false" Width="100%">
			<ClientSettings>
				<Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView NoMasterRecordsText="No Report Groups Found!" DataKeyNames="ReportGroupId">
				<Columns>
					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:CheckBox ID="chkCompanyReports" runat="server" Checked='<%# Eval("Checked") %>' onClick='ToggleReport(this)' ToolTip='<%# Eval("ReportGroupName") %>' />
						</ItemTemplate>
						<ItemStyle Width="15px" />
					</telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn UniqueName="Name" DataField="ReportGroupName" HeaderText="" SortExpression="" Visible="false">
						<ItemStyle HorizontalAlign="Left"  />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn UniqueName="DisplayName" DataField="ReportGroupDisplayName" HeaderText="Name" SortExpression="Name" >
						<ItemStyle HorizontalAlign="Left"  />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="ReporgGroupDescription" HeaderText="Report Group Description" SortExpression="Description" >
						<ItemStyle HorizontalAlign="Left" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>
	</div>
</asp:Content>