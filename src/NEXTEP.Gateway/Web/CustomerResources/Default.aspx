<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MynextepPage.Master" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerResources.Default" Title="Resources" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <telerik:RadGrid ID="ResourcesRadGrid" OnItemDataBound="ResourcesRadGrid_ItemDataBound" OnItemCommand="ResourcesRadGrid_DownloadCommand" runat="server"  GridLines="None">
		<ClientSettings EnablePostBackOnRowClick="true">
            <Selecting AllowRowSelect="true" />
			<Scrolling AllowScroll="false" SaveScrollPosition="false" UseStaticHeaders="true" ScrollHeight="500px" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>
		<MasterTableView NoMasterRecordsText="No Resources Available" DataKeyNames="Name,Description" AllowSorting="False" AutoGenerateColumns="False">
            <Columns>
                <telerik:GridButtonColumn
                    UniqueName="Name" HeaderStyle-Width="25%" HeaderText="Name" CommandName="Download" 
                    DataTextField="Name">
                </telerik:GridButtonColumn>
                <telerik:GridBoundColumn DataField="Description" FilterControlAltText="Filter Description column" HeaderText="Description" SortExpression="Description" UniqueName="Description">
                </telerik:GridBoundColumn>
            </Columns>
            <EditFormSettings>
                <EditColumn FilterControlAltText="Filter EditCommandColumn column"></EditColumn>
            </EditFormSettings>
		</MasterTableView>
		<FilterMenu EnableImageSprites="False"></FilterMenu>
        <HeaderContextMenu CssClass="GridContextMenu GridContextMenu_Default"></HeaderContextMenu>
    </telerik:RadGrid>
</asp:Content>