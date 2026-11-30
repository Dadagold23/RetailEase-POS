<%@ Page Title="Reconcile Inventory" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" 
	CodeBehind="ReconcileInventory.aspx.cs" Inherits="NEXTEP.Gateway.Web.InventoryManagement.ReconcileInventory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register src="../../WebControls/InventoryClassAreaPrompt.ascx" tagname="InventoryClassAreaPrompt" tagprefix="uc2" %>
<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">
 
<script type="text/javascript" language="javascript">
	_resizeGrid = '<%= rg.ClientID %>';
	_resizeGridOffset = 230;

	_resizeGrid2 = '<%= rgConfirm.ClientID %>';
	_resizeGridOffset2 = 250;

</script>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript" src="../../Scripts/InventoryClassPrompt.js"></script>

	<script type="text/javascript">
		$(document).ready(function () {
			setInterval(function () {
				$.ajax({
					type: "POST",
					url: "ReconcileInventory.aspx/Heartbeat",
					contentType: "application/json; charset=utf-8",
					dataType: "json"
				});
			}, 60000);
		});

		_skipDisable = true;
				
		function AttributeNameSelected(sender, ev)
		{
			try {
				var extValue = $find('extValue');
				extValue.set_contextKey(ev.get_text());
				extValue.get_element().value = '';
			} catch (e) {
				window.console && console.log(e.Message);
			}
		}

		function AttributeValueFocus(txt)
		{
			try {
				var extName = $find('extName');
				var extValue = $find('extValue');
				extValue.set_contextKey(extName.get_element().value);
			} catch (e) {
				window.console && console.log(e.Message);
			}
		}

	</script>

<asp:Panel ID="pnlHeader" runat="server" Visible="true" DefaultButton="btnSearch">
	<table style="text-align: left;width:100%"  >
		<tr>
			<td class="pageToolbar">
				<table style="width:100%">
					<tr>
						<td>
							<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Class/Product ID:" />
							
						</td>
						<td>
							<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" Width="195px" />&nbsp
						</td>
						<td style="text-align:right; width:300px" colspan="3">
							<uc2:InventoryClassAreaPrompt ID="icap" runat="server" ReadOnly="true"  TextColWidth="58" AreaComboBoxWidth="200px"  />
						</td>
					</tr>
					<tr>
						<td style=" width:100px" >
							<asp:Label ID="lblAttributeNAme" runat="server" Text="Attribute:" CssClass="labelText" />
						</td>
						<td>
							<asp:TextBox ID="txtAttributeNAme" runat="server" CssClass="dataText" MaxLength="32"
								Rows="1" Columns="25" Width="195px"></asp:TextBox>
							<cc1:AutoCompleteExtender ID="extName" runat="server" BehaviorID="extName" ServicePath="..\MenuManagement\MenuManagement.asmx"
								ServiceMethod="GetItemAttributeNames" TargetControlID="txtAttributeNAme" CompletionSetCount="100"
								MinimumPrefixLength="0" CompletionInterval="150" CompletionListCssClass="autoListContainer"
								CompletionListItemCssClass="autoList" CompletionListHighlightedItemCssClass="autoListSelected"
								FirstRowSelected="True" OnClientItemSelected="AttributeNameSelected" UseContextKey="true"
								ContextKey="false">
							</cc1:AutoCompleteExtender>
						</td>
						<td>
							<asp:Label ID="lblValue" runat="server" Text="Value:" CssClass="labelText" />&nbsp;
							
						</td>
						<td colspan="2">
							<asp:TextBox ID="txtAttributeValue" onFocus="javascript:AttributeValueFocus(this);"
								runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>
							<cc1:AutoCompleteExtender ID="extValue" runat="server" BehaviorID="extValue" ServicePath="..\MenuManagement\MenuManagement.asmx"
								ServiceMethod="GetItemAttributeValues" TargetControlID="txtAttributeValue" CompletionSetCount="100"
								MinimumPrefixLength="0" CompletionInterval="150" CompletionListCssClass="autoListContainer"
								CompletionListItemCssClass="autoList" CompletionListHighlightedItemCssClass="autoListSelected"
								FirstRowSelected="True" UseContextKey="true" ContextKey="">
							</cc1:AutoCompleteExtender>
						</td>
					</tr>
					<tr>
						<td style="text-align:left" colspan="2">
							<uc1:ItemClassPrompt ID="icpItemClass" runat="server" ReadOnly="true" 
								TextColWidth="105" />
						</td>
						<td>
							<asp:Label runat="server" ID="lblReconcileAsOf" CssClass="labelText" Text="As of:"></asp:Label>
						</td>
						<td>
							<asp:DropDownList runat="server" ID="ddlReconcileAsOf" AutoPostBack="true" OnSelectedIndexChanged="ddlReconcileAsOf_SelectedIndexChanged"></asp:DropDownList>
						</td>
						<td style="text-align:right;">
								<asp:Button ID="btnSearch" runat="server"  Text="Search"
								OnClick="btnSearch_Click" CausesValidation="false" />
						</td>
					</tr>
                    <tr id="rowEndOfDay" runat="server">
                        <td>

                        </td>
                        <td colspan="3">
                            <asp:Label ID="lblWarning" runat="server" CssClass="dataText">
							 Warning: An inventory class will not reconcile if any receives, reconciles, or exceptions have occurred for that inventory class since the previous end of day.
						    </asp:Label>
                        </td>
                    </tr>
				 </table>
			</td>
		</tr>
	</table>
</asp:Panel>

<asp:Panel ID="pnlStep1" runat="server" Visible="true" Width="100%">
	<telerik:RadGrid ID="rg" 
		OnNeedDataSource="rgInv_NeedDataSource"
		runat="server" 
		OnPreRender="rgInv_PreRender"
		OnItemCreated="rg_ItemCreated" GroupPanelPosition="Top"  >

		 <ExportSettings IgnorePaging="true" OpenInNewWindow="true" FileName="Reconcile Inventory List"  >
			<Pdf PageHeight="8.5in" PageWidth="11in" PageTitle="Reconcile Inventory List" DefaultFontFamily="'Roboto'" Title="Reconcile Inventory List"
				PageBottomMargin=".25in" PageTopMargin=".25in" PageLeftMargin=".25in" PageRightMargin=".25in"  />
		</ExportSettings>
		<GroupingSettings ShowUnGroupButton="false"  />
		<GroupPanel></GroupPanel>

		<ClientSettings>
			<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>

		<MasterTableView 
			CommandItemDisplay="None" 
			AutoGenerateColumns="false" 
			DataKeyNames="SubUnit,UseUnit,RowNumber,Received" 
			BorderStyle="None" >
							
			<GroupByExpressions>
				<telerik:GridGroupByExpression>
					<SelectFields>
						<telerik:GridGroupByField HeaderText="Area" FieldAlias="InventoryAreaName" FieldName="InventoryAreaName" 
							HeaderValueSeparator=" - "></telerik:GridGroupByField>
					</SelectFields>
					<GroupByFields >
						<telerik:GridGroupByField HeaderText="Area" HeaderValueSeparator=" - " FieldName="InventoryAreaName" SortOrder="Ascending"></telerik:GridGroupByField>
					</GroupByFields>
				</telerik:GridGroupByExpression>
			</GroupByExpressions>

			<RowIndicatorColumn Visible="False">
            </RowIndicatorColumn>
            <Columns>
                <telerik:GridBoundColumn DataField="InventoryClassId" FilterControlAltText="Filter InventoryClassId column" ReadOnly="True" UniqueName="InventoryClassId" Visible="False">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="InventoryAreaName" ReadOnly="true" Visible="false">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Name" HeaderStyle-Width="200px" HeaderText="Inventory Class" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200px" UniqueName="Name">
                    <HeaderStyle Width="200px" />
                    <ItemStyle HorizontalAlign="Left" Width="200px" />
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ProductId" HeaderStyle-Width="100px" HeaderText="ID/Barcode" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px" UniqueName="ProductId">
                    <HeaderStyle Width="100px" />
                    <ItemStyle HorizontalAlign="Left" Width="100px" />
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ReceiveQuantity" DataFormatString="{0:#,###,###.00}" EmptyDataText="________" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="50px" HeaderText="Quantity" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="50px" UniqueName="ReceiveQuantityExport" Visible="false">
                    <HeaderStyle HorizontalAlign="Right" Width="50px" />
                    <ItemStyle HorizontalAlign="Right" Width="50px" />
                </telerik:GridBoundColumn>
                <telerik:GridTemplateColumn HeaderText="Quantity" UniqueName="ReceiveQuantity">
                    <ItemTemplate>
                        <asp:TextBox ID="rq" runat="server" AutoPostBack="false" CausesValidation="false" CssClass="dataTextNumber" Enabled="<%# !IsReadOnly %>" EnableViewState="true" MaxLength="6" onkeypress="return DecimalOnly(event);" OnTextChanged="rq_TextChanged" Text='<%# Eval("ReceiveQuantity") %>' Width="40px" />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" Width="50px" />
                    <HeaderStyle HorizontalAlign="Center" Width="50px" />
                </telerik:GridTemplateColumn>
                <telerik:GridBoundColumn DataField="ReceiveUnit" HeaderText="Units" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" UniqueName="ReceiveUnit">
                    <ItemStyle HorizontalAlign="Left" Width="50px" />
                    <HeaderStyle HorizontalAlign="Left" Width="50px" />
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="AddSubUnit" HeaderStyle-Width="15px" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15px" UniqueName="AddSubUnit">
                    <HeaderStyle Width="15px" />
                    <ItemStyle HorizontalAlign="Center" Width="15px" />
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="SubQuantity" DataFormatString="{0:#,###,###.00}" EmptyDataText="________" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="50px" HeaderText="Quantity" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="50px" UniqueName="SubQuantityExport" Visible="false">
                    <HeaderStyle HorizontalAlign="Right" Width="50px" />
                    <ItemStyle HorizontalAlign="Right" Width="50px" />
                </telerik:GridBoundColumn>
                <telerik:GridTemplateColumn HeaderText="Quantity" UniqueName="SubQuantity">
                    <ItemTemplate>
                        <asp:TextBox ID="sq" runat="server" AutoPostBack="false" CausesValidation="false" CssClass="dataTextNumber" Enabled="<%# !IsReadOnly %>" EnableViewState="true" MaxLength="6" onkeypress="return DecimalOnly(event);" OnTextChanged="sq_TextChanged" Text='<%# Eval("SubQuantity") %>' Width="40px" />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" Width="50px" />
                    <HeaderStyle HorizontalAlign="Center" Width="50px" />
                </telerik:GridTemplateColumn>
                <telerik:GridBoundColumn DataField="SubUnit" HeaderStyle-Width="50px" HeaderText="Sub Unit" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" UniqueName="SubUnit">
                    <HeaderStyle Width="50px" />
                    <ItemStyle HorizontalAlign="Left" Width="50px" />
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="AddUseUnit" HeaderStyle-Width="15px" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15px" UniqueName="AddUseUnit">
                    <HeaderStyle Width="15px" />
                    <ItemStyle HorizontalAlign="Center" Width="15px" />
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="UseQuantity" DataFormatString="{0:#,###,###.00}" EmptyDataText="________" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="50px" HeaderText="Quantity" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="50px" UniqueName="UseQuantityExport" Visible="false">
                    <HeaderStyle HorizontalAlign="Right" Width="50px" />
                    <ItemStyle HorizontalAlign="Right" Width="50px" />
                </telerik:GridBoundColumn>
                <telerik:GridTemplateColumn HeaderText="Quantity" UniqueName="UseQuantity">
                    <ItemTemplate>
                        <asp:TextBox ID="uq" runat="server" AutoPostBack="false" CausesValidation="false" CssClass="dataTextNumber" Enabled="<%# !IsReadOnly %>" EnableViewState="true" MaxLength="6" onkeypress="return DecimalOnly(event);" OnTextChanged="uq_TextChanged" Text='<%# Eval("UseQuantity") %>' Width="40px" />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" Width="50px" />
                    <HeaderStyle HorizontalAlign="Center" Width="50px" />
                </telerik:GridTemplateColumn>
                <telerik:GridBoundColumn DataField="UseUnit" HeaderStyle-Width="50px" HeaderText="Use Unit" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" UniqueName="UseUnit">
                    <HeaderStyle Width="50px" />
                    <ItemStyle HorizontalAlign="Left" Width="50px" />
                </telerik:GridBoundColumn>
                <telerik:GridTemplateColumn HeaderText="Estimated Quantity" UniqueName="EstimatedQuantity">
                    <ItemTemplate>
                        <asp:Label ID="l" runat="server" CssClass="dataTextNumber" EnableViewState="true" Text='<%#  decimal.Parse(Eval("ReceiveUnitQuantity").ToString()).ToString("###,###,###.00") + " " + Eval("ReceiveUnit").ToString() %>' />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" Width="75px" Wrap="false" />
                    <HeaderStyle HorizontalAlign="Right" Width="75px" />
                </telerik:GridTemplateColumn>
                <telerik:GridBoundColumn DataField="ReservedInventory" FilterControlAltText="Filter ReservedInventory column" 
                    HeaderText="Reserved Quantity" UniqueName="ReservedInventory" DataFormatString="{0:0.00}">
                    <ItemStyle HorizontalAlign="Right" Width="70px" Wrap="false" />
                    <HeaderStyle HorizontalAlign="Right" Width="70px" />
                </telerik:GridBoundColumn>
            </Columns>
		</MasterTableView>
	</telerik:RadGrid>
	</asp:Panel>


	<asp:Panel ID="pnlStep2" runat="server" Visible="false" Width="100%">
	<table style="text-align: center;width:100%; padding: 5px 0 5px 0"  >
		<tr>
			<td class="pageToolbar" style="height: 27px" >
				<asp:Label ID="Label2" runat="server" CssClass="toolbarText" Text="Review the entered reconcile numbers below. Click 'Save' to update inventory." />
				<div style="display:inline" class="gridWarningRow">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</div>&nbsp;<asp:Label ID="lblLegend" runat="server" CssClass="toolbarText" Text="- indicates 20%+ discrepancies"></asp:Label>
			</td>
		</tr>
	</table>

	<telerik:RadGrid ID="rgConfirm" 
		OnNeedDataSource="rgConfirm_NeedDataSource"
		runat="server" 
		AllowPaging="false" 
		GroupingEnabled="true"
		AllowSorting="false"  
		AllowFilteringByColumn="false" 
		OnPreRender="rgConfirm_PreRender" 
		ShowGroupPanel="false"
		OnItemCreated="rgConfirm_ItemCreated" >
		
		<GroupingSettings ShowUnGroupButton="false"  />
		<GroupPanel></GroupPanel>

		 <ExportSettings IgnorePaging="true" OpenInNewWindow="true" FileName="Reconcile Inventory Update List"  >
			<Pdf PageHeight="8.5in" PageWidth="11in" PageTitle="Reconcile Inventory Update List" DefaultFontFamily="'Roboto'" Title="Reconcile Inventory Update List"
				PageBottomMargin=".25in" PageTopMargin=".25in" PageLeftMargin=".25in" PageRightMargin=".25in"  />            
		</ExportSettings>

		 <ClientSettings>
			<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>

		<MasterTableView 
			CommandItemDisplay="None" 
			AutoGenerateColumns="false" 
			DataKeyNames="SubUnit,UseUnit,RowNumber" 
			BorderStyle="None" >
							
			<GroupByExpressions>
				<telerik:GridGroupByExpression>
					<SelectFields>
						<telerik:GridGroupByField HeaderText="Area" FieldAlias="InventoryAreaName" FieldName="InventoryAreaName" 
							HeaderValueSeparator=" - "></telerik:GridGroupByField>
					</SelectFields>
					<GroupByFields >
						<telerik:GridGroupByField HeaderText="Area" HeaderValueSeparator=" - " FieldName="InventoryAreaName" SortOrder="Ascending"></telerik:GridGroupByField>
					</GroupByFields>
				</telerik:GridGroupByExpression>
			</GroupByExpressions>

			<Columns>
				<telerik:GridBoundColumn DataField="InventoryClassId" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="InventoryAreaName" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="Name" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="200px" HeaderStyle-Width="200px" HeaderText="Inventory Class" UniqueName="Name" />

				<telerik:GridBoundColumn DataField="ProductId" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="140px" HeaderStyle-Width="140px" HeaderText="ID/Barcode" UniqueName="ProductId" />

				<telerik:GridBoundColumn DataField="ReceiveUnitQuantity" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:#,###,###.0000}"
					ItemStyle-Width="120px" HeaderStyle-Width="120px" HeaderText="Estimated Quantity" UniqueName="ReceiveUnitQuantity" HeaderStyle-HorizontalAlign="Right" >
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="ActualReceiveQuantity" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:#,###,###.0000}"
					ItemStyle-Width="120px" HeaderStyle-Width="120px" HeaderText="Actual Quantity" UniqueName="ActualReceiveQuantity" HeaderStyle-HorizontalAlign="Right" >
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="Difference" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:#,###,###.0000}"
					ItemStyle-Width="120px" HeaderStyle-Width="120px" HeaderText="Difference" UniqueName="Difference" HeaderStyle-HorizontalAlign="Right" >
				</telerik:GridBoundColumn>
								
				<telerik:GridBoundColumn DataField="ReceiveUnit" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="50px" HeaderStyle-Width="50px"  HeaderText="Units" UniqueName="ReceiveUnit" HeaderStyle-HorizontalAlign="Left" >
				</telerik:GridBoundColumn>
			</Columns>
		</MasterTableView>
	</telerik:RadGrid>
	</asp:Panel>

	<table   style="margin-top: 10px;" width="100%">
		<tr>
			<td>
				Grayed out rows are items that have not been received you are not able to reconcile them. 
			</td>
			<td align="right">
				
				<asp:Button ID="btnBack" runat="server" CausesValidation="false" Text="Back" OnClick="btnBack_Click" style="padding-right:10px" />
				
				<asp:Button ID="btnSave" runat="server" CausesValidation="false" Text="Save" OnClick="btnSave_Click" OnClientClick="ShowLoading('Updating Inventory'); return true;" style="padding-right:10px"/>
				
				<asp:Button ID="btnSelect" runat="server" CausesValidation="false" 
					Text="Next" OnClick="btnSelect_Click" ToolTip="Click to review reconcile changes" style="padding-right:10px"/>
				
				<asp:Button ID="btnCancel" runat="server"  Text="Cancel" CausesValidation="false"
					OnClick="btnCancel_Click" OnClientClick="return confirm('Cancel changes and return to the menu without saving?');" style="padding-right:10px"/>
				
				<asp:Button ID="btnPrint" Visible="true" runat="server" Text="Print" OnClick="btnPrint_Click" CausesValidation="false"/>
			</td>
		</tr>
	</table>
</asp:Content>
