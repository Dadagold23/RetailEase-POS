<%@ Page Title="Previews" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="PreviewLocations.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Preview.PreviewLocations" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript">
		_resizeGrid = '<%= dgLocations2.ClientID %>';
		_resizeGridOffset = 100;
		</script>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

	 <asp:Panel ID="pnlSearch" runat="server" Visible="true" DefaultButton="btnSearch">
		<table width="100%" style="text-align: left"  >
			<tr>
				<td align="left" class="pageToolbar" style="height: 27px">
					<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Location:" />&nbsp;
					<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />&nbsp;
					<asp:Button ID="btnSearch" runat="server"  Text="Search"
						OnClick="btnSearch_Click" />
				</td>
			</tr>
		</table>
	</asp:Panel>
	<asp:Panel ID="pnlList" runat="server" Visible="true" DefaultButton="btnSearch" Style="display: inline">
		<asp:ObjectDataSource ID="LocationsDataSourceUser" runat="server" OnSelecting="LocationsDataSourceUser_Selecting"
			SelectMethod="GetAllLocationsWithMenusByUserId" TypeName="NEXTEP.Gateway.Common.API.MenuManagement">
			<SelectParameters>
				<asp:SessionParameter Name="userId" SessionField="UserId" Type="String" />
				<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
				<asp:Parameter Name="isPreview" Type="Boolean" DefaultValue="true" />
			</SelectParameters>
		</asp:ObjectDataSource>

		<telerik:RadGrid ID="dgLocations2" runat="server" OnItemCommand="dgLocations2_ItemCommand">
			<ClientSettings>
				<Scrolling AllowScroll="true" ScrollHeight="500px" UseStaticHeaders="true" SaveScrollPosition="true" />
                <ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView NoMasterRecordsText="" DataKeyNames="LocationId">
				<Columns>
					<telerik:GridTemplateColumn HeaderText="Revenue Center" SortExpression="Name">
						<ItemTemplate>
							<asp:LinkButton ID="lnkLocationSelect" runat="server" CausesValidation="false" 
							CommandName="SelectLocation"
								 Text='<%# Eval("ItemArray[2]") %>' ToolTip="Click to preview" 
								CommandArgument='<%# Eval("ItemArray[0]")%>'></asp:LinkButton>
						</ItemTemplate>
						<ItemStyle HorizontalAlign="Left" Width="220px" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>

					<telerik:GridBoundColumn DataField="LocationIdentifier" HeaderText="Revenue Center Id" SortExpression="LocationIdentifier">
						<ItemStyle HorizontalAlign="Left" Width="100px" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="City" HeaderText="City" SortExpression="City">
						<ItemStyle HorizontalAlign="Left" Width="95px" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="State" HeaderText="State" SortExpression="State">
						<ItemStyle HorizontalAlign="Center" Width="50px" />
						<HeaderStyle HorizontalAlign="Center" />
					</telerik:GridBoundColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>
	</asp:Panel>
</asp:Content>
