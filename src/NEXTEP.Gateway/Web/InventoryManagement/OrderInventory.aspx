<%@ Page Title="Order Inventory" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="OrderInventory.aspx.cs" Inherits="NEXTEP.Gateway.Web.InventoryManagement.OrderInventory" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../../WebControls/VendorTermsPrompt.ascx" TagName="VendorTermsPrompt" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
	<script type="text/javascript">
		_resizeGrid = '<%= grdOrderInventory.ClientID %>';
		_resizeGridOffset = 175;
	</script>

	<telerik:RadGrid ID="grdOrderInventory" runat="server" >
		<ClientSettings>
			<Scrolling AllowScroll="true" ScrollHeight="450px" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>
		<MasterTableView AutoGenerateColumns="False" DataKeyNames="PurchaseOrderItemId" TableLayout="Fixed"
			NoMasterRecordsText="No Inventory Ordered">
			<Columns>
				<telerik:GridBoundColumn HeaderText="" DataField="InventoryClassId" Visible="false" />

				<telerik:GridBoundColumn DataField="VendorId" Visible="false" />

				<telerik:GridBoundColumn HeaderText="Inventory Class" DataField="InventoryClassName">
					<HeaderStyle HorizontalAlign="Left" Width="200px" />
					<ItemStyle HorizontalAlign="Left" Width="200px" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn HeaderText="Vendor" DataField="VendorName">
					<HeaderStyle HorizontalAlign="Left" Width="200px" />
					<ItemStyle HorizontalAlign="Left" Width="200px" />
				</telerik:GridBoundColumn>

				<telerik:GridTemplateColumn HeaderText="Quantity">
					<HeaderStyle HorizontalAlign="Right" />
					<ItemStyle HorizontalAlign="Right" />
					<ItemTemplate>
						<telerik:RadNumericTextBox ID="dgtxtQuantity" Enabled='<%# !IsReadOnly && AllowEdit %>'
							Text='<%# Eval("OrderQuantity") %>' runat="server" Value="0" Type="Number"
							NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
							MaxLength="8" MinValue="0" CssClass="dataTextNumber" EnableEmbeddedSkins="false"
							Skin="NEXTEP" Width="50px" OnTextChanged="dgtxtOrderQuantity_TextChanged" AutoPostBack="true" />
					</ItemTemplate>
				</telerik:GridTemplateColumn>

				<telerik:GridBoundColumn HeaderText="Units" DataField="Units" >
					<ItemStyle HorizontalAlign="Left" Width="60px" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridTemplateColumn HeaderText="Unit Cost">
					<ItemTemplate>
						<telerik:RadNumericTextBox ID="dgtxtCost" runat="server" Enabled='<%# !IsReadOnly && AllowEdit %>'
							Text='<%# Eval("Cost") %>' Width="75px" MaxLength="10" OnTextChanged="dgtxtCost_TextChanged"
							AutoPostBack="true" CausesValidation="true" EnableEmbeddedSkins="false" Skin="NEXTEP"
							Type="Currency" />
					</ItemTemplate>
					<HeaderStyle HorizontalAlign="Right" Width="100px" />
					<ItemStyle HorizontalAlign="Right" Width="100px" />
				</telerik:GridTemplateColumn>

				<telerik:GridBoundColumn DataField="CostForClassId" HeaderText="Total Cost" DataFormatString="{0:C}">
					<ItemStyle HorizontalAlign="Right" Width="75px" />
					<HeaderStyle HorizontalAlign="Right" />
				</telerik:GridBoundColumn>
			</Columns>
		</MasterTableView>
	</telerik:RadGrid>

	<table   width="100%" runat="server" id="orderInventoryRecords"
		visible="true">
		<tr>
			<td align="left" style="padding-left: 8px; padding-top: 10px">
				<table>
					<tr>
						<td>
							<label class="labelText">
								Inventory Class</label>
						</td>
						<td>
							<label class="labelText">
								Vendor</label>
						</td>
						<td align="right">
							<label class="labelText">
								Quantity</label>
						</td>
						<td align="right">
							<label class="labelText">
								Unit Cost</label>
						</td>
					</tr>
					<tr>
						<td>
							<uc1:InventoryClassPrompt ID="icp" runat="server" OnSelectedIndexChanged="icpSelectedIndexChanged">
							</uc1:InventoryClassPrompt>
						</td>
						<td>
							<asp:DropDownList ID="ddlVendors" runat="server" DataTextField="Name" DataValueField="VendorId" AutoPostBack="true">
							</asp:DropDownList>
						</td>
						<td style="padding-left: 10px">
							<telerik:RadNumericTextBox ID="txtOrderQuantity" runat="server" Value="0" Type="Number"
								NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
								MaxLength="8" MinValue="0" Enabled='<%# !IsReadOnly %>' EnableEmbeddedSkins="false"
								Skin="NEXTEP" Width="50px" />
						</td>
						<td style="padding-left: 10px">
							<telerik:RadNumericTextBox ID="txtOrderCost" MaxLength="10" runat="server" Value="0"
								Type="Currency" Enabled='<%# !IsReadOnly %>' EnableEmbeddedSkins="false" Skin="NEXTEP"
								Width="75px" />
						</td>
						<td style="padding-left: 10px">
							<asp:Button ID="btnAddOrderInventory" runat="server" CausesValidation="false" OnClick="btnAddOrderInventory_Click"
								Text="Add" />
						</td>
					</tr>
				</table>
			</td>
		</tr>
	</table>
	<table   width="100%">
		<tr>
			<td align="right" style="padding-top: 10px">
				<asp:Button ID="btnGeneratePurchaseOrders" runat="server" CausesValidation="false" Text="Generate Purchase Order(s)" OnClick="btnGeneratePurchaseOrders_Click"  ClientIDMode="Static" />&nbsp
				<asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Cancel" OnClientClick="return confirm('Cancel changes and return to the main menu without saving?');" OnClick="btnCancel_Click" />
			</td>
		</tr>
	</table>
</asp:Content>
