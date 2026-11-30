<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuAssignedTo.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.MenuAssignedTo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Panel ID="tabAssignedTo" OnPreRender="Page_Load" runat="server" Visible="True">
	<telerik:RadGrid ID="rgAssignedTo" runat="server">
		<ClientSettings>
			<Scrolling AllowScroll="true" ScrollHeight="100px" UseStaticHeaders="true" />
		</ClientSettings>
		<MasterTableView NoMasterRecordsText="No Records Found!">
			<Columns>
				<telerik:GridBoundColumn DataField="source" HeaderText="Source">
					<ItemStyle HorizontalAlign="Left" Width="60px" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="id" HeaderText="ID">
					<ItemStyle HorizontalAlign="Left" Width="65px" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="title" HeaderText="Name">
					<ItemStyle HorizontalAlign="Left" Width="300px" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>
			</Columns>
<%--			<FooterStyle BackColor="#1B3E91" Font-Bold="True" Font-Size="9pt"
				ForeColor="White" Height="18px" />
			<HeaderStyle BackColor="#1B3E91" Font-Bold="False" Font-Size="8pt"
				ForeColor="White" Height="16px" Wrap="True" />--%>
		</MasterTableView>
	</telerik:RadGrid>
</asp:Panel>