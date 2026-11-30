<%@ Page Title="Edit Inventory" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="EditInventory.aspx.cs" Inherits="NEXTEP.Gateway.Web.InventoryManagement.EditInventory" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
	<script type="text/javascript">
		_resizeGrid = '<%= dgReceivedInventory2.ClientID %>';
		_resizeGridOffset = 125;
	</script>
    <div>
     <asp:Label ID="Label3" runat="server" Text="Start Date" CssClass="toolbarText"></asp:Label>
        <telerik:RadDatePicker  style="display: inline-block;" Width="120px" ID="txtStart" runat="server"></telerik:RadDatePicker>
        &nbsp;
        <asp:Label ID="Label5" runat="server" Text="End Date" CssClass="toolbarText"></asp:Label>
        <telerik:RadDatePicker style="display: inline-block;" Width="120px" ID="txtEnd" runat="server"></telerik:RadDatePicker>
        &nbsp;
        <asp:Button id="btnSearchHistory" runat="server" Text="Search" 	OnClick="btnSearchHistory_Click"></asp:Button>
    </div>
	<telerik:RadGrid ID="dgReceivedInventory2" runat="server" OnItemCommand="dgReceivedInventory_ItemCommand"  OnNeedDataSource="dgReceivedInventory2_NeedDataSource"
		AllowPaging="true" >
		<ClientSettings>
			<Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="500px" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>
		<MasterTableView AllowPaging="true" PageSize="50" NoMasterRecordsText="No Received Inventory Records Found" DataKeyNames="InventoryReceivedId">
			<Columns>
				<telerik:GridTemplateColumn HeaderText="Date Received">
					<ItemTemplate>
						<asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="false" CommandName="Edit"
							CssClass="gridLink" Text='<%# Eval("DateReceivedNoTime") %>' CommandArgument='<%# Eval("InventoryReceivedId").ToString() + "|" + Eval("AllowEdit").ToString() %>'></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Left" Width="150px" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridTemplateColumn>

				<telerik:GridBoundColumn DataField="InvoiceNumber" HeaderText="Invoice Number">
					<ItemStyle HorizontalAlign="Left" Width="120px" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="SalesTax" HeaderText="Sales Tax" DataFormatString="{0:C}">
					<ItemStyle HorizontalAlign="Right" Width="120px"   />
					<HeaderStyle HorizontalAlign="Right" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="InventoryReceivedId" Visible="false">
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="AllowEdit" Visible="false">
				</telerik:GridBoundColumn>
			</Columns>
		</MasterTableView>
		<PagerStyle FirstPageImageUrl="~/Images/doublebackarrow.gif" LastPageImageUrl="~/Images/doublenextarrow.gif" 
			Mode="NextPrev" NextPageImageUrl="~/Images/nextarrow.gif" PrevPageImageUrl="~/Images/backarrow.gif" />
	</telerik:RadGrid>

	<div class="editorfooter clearfix">
		<div class="fr">
			<asp:Button ID="btnReceiveInventory" runat="server" CausesValidation="false" 
				Text="Receive Inventory" OnClick="btnReceiveInventory_Click" />
		</div>
	</div>
</asp:Content>
