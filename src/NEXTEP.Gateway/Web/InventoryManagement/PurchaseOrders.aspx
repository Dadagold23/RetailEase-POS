<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" CodeBehind="PurchaseOrders.aspx.cs" 
	Inherits="NEXTEP.Gateway.Web.InventoryManagement.PurchaseOrders" Title="Purchase Orders" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/VendorTermsPrompt.ascx" TagName="VendorTermsPrompt" TagPrefix="uc1" %>

<asp:Content ID="PurchaseOrders" ContentPlaceHolderID="cph" runat="server">
	<asp:Panel ID="panGrid" Visible="true" runat="server" DefaultButton="btnSearch">

		<telerik:RadWindowManager ID="radWindowManager" runat="server"></telerik:RadWindowManager>

		<table class="pageToolbar" style="width: 100%">
			<tr>
				<td>
					<asp:Label ID="lblPurchaseOrderNumber" runat="server" CssClass="labelText" Text="Purchase Order Number:" />
				</td>
				<td>
					<asp:TextBox runat="server" ID="txtPurchaseOrder" Width="80px" CssClass="dataText"></asp:TextBox>
					<ajaxToolkit:MaskedEditExtender ID="medPurchaseOrder" runat="server" TargetControlID="txtPurchaseOrder"
						Mask="999999999" MessageValidatorTip="false" MaskType="Number" InputDirection="RightToLeft"
						AcceptNegative="None" DisplayMoney="None" ErrorTooltipEnabled="false" />
				</td>
				<td>
					<asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Start Date:" />&nbsp;
				</td>
				<td>
					<telerik:RadDatePicker ID="txtStart" runat="server">
					</telerik:RadDatePicker>
					<asp:CompareValidator ID="validStartDate2" runat="server" ControlToValidate="txtStart"
						Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy"
						Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate2" runat="server" TargetControlID="validStartDate2"
						CloseImageUrl="~/Images/close.gif" WarningIconImageUrl="~/Images/warning.gif" />
				</td>
				<td>
					<asp:Label ID="lblEndDate" runat="server" CssClass="labelText" Text="End Date:" />
				</td>
				<td colspan="2">
					<telerik:RadDatePicker ID="txtEnd" runat="server">
					</telerik:RadDatePicker>
					<asp:CompareValidator ID="validEndDate2" runat="server" ControlToValidate="txtEnd"
						Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy"
						Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
					<asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStart"
						ControlToValidate="txtEnd" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date."
						Operator="GreaterThanEqual" Type="Date">*</asp:CompareValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate2" runat="server" TargetControlID="validEndDate2"
						CloseImageUrl="~/Images/close.gif" WarningIconImageUrl="~/Images/warning.gif" />
					<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate3" runat="server" TargetControlID="validEndDate3"
						CloseImageUrl="~/Images/close.gif" WarningIconImageUrl="~/Images/warning.gif" />
				</td>
			</tr>
			<tr>
				<td>
					<asp:Label ID="lblStatus" runat="server" CssClass="labelText" Text="Status:" />&nbsp;
				</td>
				<td>
					<asp:DropDownList ID="ddlStatus" runat="server" Width="100px">
					</asp:DropDownList>
				</td>
				<td>
					<asp:Label ID="lblVendor" runat="server" CssClass="labelText" Text="Vendor:" />&nbsp;
				</td>
				<td>
					<asp:DropDownList ID="ddlVendors" runat="server" DataTextField="Name" DataValueField="VendorId"
						Width="150px">
					</asp:DropDownList>
				</td>
				<td>
					<asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Inventory Class:" />&nbsp;
				</td>
				<td>
					<uc1:InventoryClassPrompt ID="icp" runat="server" />
				</td>
			</tr>
			<tr>
				<td>
					<asp:Button ID="btnSearch" runat="server" Text="Search" CausesValidation="false"
						OnClick="btnSearch_Click" />
				</td>
			</tr>
		</table>

		<telerik:RadGrid ID="grdPurchaseOrders" runat="server" OnNeedDataSource="grdPurchaseOrders_NeedDataSource"
			OnItemDataBound="grdPurchaseOrders_ItemDataBound" Skin="NEXTEP"
			EnableEmbeddedSkins="false">
			<ClientSettings>
				<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView AutoGenerateColumns="False" DataKeyNames="PurchaseOrderId,Status"
				TableLayout="Fixed" NoMasterRecordsText="No Purchase Orders Found!">
						
				<Columns>
					<telerik:GridBoundColumn HeaderText="" DataField="PurchaseOrderId" Visible="false">
					</telerik:GridBoundColumn>

					<telerik:GridTemplateColumn HeaderText="Purchase Order" UniqueName="title">
						<ItemTemplate>
							<asp:LinkButton ToolTip="Edit purchase order" ID="lnkPurchaseOrder" runat="server"
								Text='<%# Eval("PurchaseOrderNumber") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("PurchaseOrderId")%>'
								OnCommand="EditPurchaseOrder"></asp:LinkButton>
						</ItemTemplate>
						<HeaderStyle Width="50px" HorizontalAlign="Left" />
						<ItemStyle Width="50px" HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>

					<telerik:GridBoundColumn DataField="DeliveryDate" HeaderText="Delivery Date" DataFormatString="{0:MM-dd-yyyy}">
						<HeaderStyle Width="50px" HorizontalAlign="Left" />
						<ItemStyle Width="50px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Status" HeaderText="Status">
						<HeaderStyle Width="50px" HorizontalAlign="Left" />
						<ItemStyle Width="50px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Name" HeaderText="Vendor">
						<HeaderStyle Width="125px" HorizontalAlign="Left" />
						<ItemStyle Width="125px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="PurchaseOrderAmount" HeaderText="Amount" DataFormatString="{0:$#,###,###.00}">
						<HeaderStyle Width="75px" HorizontalAlign="Left" />
						<ItemStyle Width="75px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:LinkButton ToolTip="Print exception report for purchase order" ID="lnkPrintPurchaseOrderException"
								runat="server" Text='Exceptions' ForeColor="#1b3e91" CommandArgument='<%# Eval("PurchaseOrderId")%>'
								OnCommand="PrintPurchaseOrderException"></asp:LinkButton>
						</ItemTemplate>
						<HeaderStyle Width="50px" HorizontalAlign="Left" />
						<ItemStyle Width="50px" HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:LinkButton ToolTip="Print purchase order" ID="lnkPrintPurchaseOrder" runat="server"
								Text='Print' ForeColor="#1b3e91" CommandArgument='<%# Eval("PurchaseOrderId")%>'
								OnCommand="PrintPurchaseOrder"></asp:LinkButton>
						</ItemTemplate>
						<HeaderStyle Width="30px" HorizontalAlign="Left" />
						<ItemStyle Width="30px" HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:LinkButton ToolTip="Fax purchase order" ID="lnkFaxPurchaseOrder" runat="server"
								Text='Fax' ForeColor="#1b3e91" CommandArgument='<%# Eval("PurchaseOrderId")%>'
								OnCommand="PrintPurchaseOrder" Enabled="false"></asp:LinkButton>
						</ItemTemplate>
						<HeaderStyle Width="25px" HorizontalAlign="Left" />
						<ItemStyle Width="25px" HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:LinkButton ToolTip="Email purchase order" ID="lnkEmailPurchaseOrder" runat="server"
								Text='Email' ForeColor="#1b3e91" CommandArgument='<%# Eval("PurchaseOrderId")%>'
								OnCommand="EmailPurchaseOrder" Enabled="<%# EmailIsEnabled  %>"></asp:LinkButton>
						</ItemTemplate>
						<HeaderStyle Width="25px" HorizontalAlign="Left" />
						<ItemStyle Width="25px" HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:ImageButton ID="btnRemovePurchaseOrder" runat="server" ImageUrl="~/Images/delete.png"
								Height="16px" Width="16px" OnCommand="DeletePurchaseOrder" ToolTip="Delete Purchase Order"
								CommandArgument='<%# Eval("PurchaseOrderId")%>' OnClientClick="return confirm('Are you sure you want to delete this purchase order?');" />
						</ItemTemplate>
						<HeaderStyle Width="25px" HorizontalAlign="Center" />
						<ItemStyle Width="25px" HorizontalAlign="Center" />
					</telerik:GridTemplateColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>

		<div class="editorfooter clearfix">
			<div class="fr">
				<asp:Button ID="btnDone" runat="server" Text="Done" OnClick="btnDone_Click" />
			</div>
		</div>
	</asp:Panel>

	<asp:Panel runat="server" ID="panEdit">
		<table class="editorContainer" width="100%">
			<tr class="editorTitle">
				<td colspan="5">
					<asp:Label ID="lblTitle" runat="server" Text="Edit Purchase Order" CssClass="editorTitleText"></asp:Label>
				</td>
			</tr>
			<tr>
				<td class="emptySeperator" colspan="5">
					<asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
					<asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
				</td>
			</tr>
			<tr>
				<td>
					<asp:Label ID="lblDeliveryDate" Text="Delivery Date:" runat="server" CssClass="labelText"></asp:Label>
				</td>
				<td>
					<telerik:RadDatePicker ID="dteDeliveryDate" runat="server">
					</telerik:RadDatePicker>
				</td>
				<td>
					<asp:Label ID="lblEditVendor" Text="Vendor:" runat="server" CssClass="labelText"></asp:Label>
				</td>
				<td>
					<asp:DropDownList ID="ddlVendorEntry" runat="server" DataTextField="Name" DataValueField="VendorId"
						CssClass="dataText" Width="200px">
					</asp:DropDownList>
				</td>
				<td>
					<uc1:VendorTermsPrompt runat="server" ID="vtpVendorTerms" DisplayText="Terms:" TextColWidth="40" />
				</td>
			</tr>
			<tr>
				<td colspan="5">
					<telerik:RadGrid ID="grdPurchaseOrderItems" runat="server" AllowPaging="true"
						AllowSorting="false" OnNeedDataSource="grdPurchaseOrderItems_NeedDataSource"
						OnDeleteCommand="grdPurchaseOrderItems_DeleteCommand" OnInsertCommand="grdPurchaseOrderItems_InsertCommand"
						OnUpdateCommand="grdPurchaseOrderItems_UpdateCommand" OnCancelCommand="grdPurchaseOrderItems_CancelCommand"
						GridLines="Horizontal" EnableEmbeddedSkins="false" AllowFilteringByColumn="false"
						Skin="NEXTEP" OnItemCommand="grdPurchaseOrderItems_ItemCommand" OnItemDataBound="grdPurchaseOrderItems_ItemDataBound">
						<MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
							AutoGenerateColumns="false" DataKeyNames="PurchaseOrderItemId,PurchaseOrderId"
							BorderStyle="None" InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
							<Columns>
								<telerik:GridBoundColumn DataField="PurchaseOrderId" ReadOnly="true" Visible="false">
								</telerik:GridBoundColumn>

								<telerik:GridBoundColumn DataField="PurchaseOrderItemId" ReadOnly="true" Visible="false">
								</telerik:GridBoundColumn>

								<telerik:GridBoundColumn DataField="InventoryClassId" ReadOnly="true" Visible="false">
								</telerik:GridBoundColumn>

								<telerik:GridBoundColumn DataField="Name" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
									ItemStyle-Width="125px" HeaderText="Inventory Class" UniqueName="Name" />

								<telerik:GridBoundColumn DataField="Quantity" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125px"
									HeaderText="Quantity" DataFormatString="{0:#,###,###.00}" />

								<telerik:GridBoundColumn DataField="Cost" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125px"
									HeaderText="Cost" DataFormatString="{0:$#,###,###.00}" />

								<telerik:GridEditCommandColumn Visible='true' ButtonType="LinkButton" ItemStyle-Width="20px"
									EditText="Edit" />

								<telerik:GridButtonColumn ItemStyle-Width="20px" ConfirmText="Delete this Purchase Order Item?"
									ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton"  ImageUrl="~/Images/delete.png" CommandName="Delete"
									Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" UniqueName="DeletePurchaseOrderItem" />
							</Columns>
							<CommandItemSettings AddNewRecordText="Add Purchase Order Item" ShowAddNewRecordButton="true"
								ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />
							<EditFormSettings UserControlName="PurchaseOrderItemEditForm.ascx" EditFormType="WebUserControl">
								<EditColumn UniqueName="PurchaseOrderItemId">
								</EditColumn>
							</EditFormSettings>
						</MasterTableView>
					</telerik:RadGrid>
				</td>
			</tr>
		</table>
		<div class="editorfooter">
			<div class="fr">
				<asp:Button ID="btnSavePurchaseOrder" runat="server" Text="OK" OnClick="btnSavePurchaseOrder_Click" />
				&nbsp;
			<asp:Button ID="btnCancelPurchaseOrder" runat="server" Text="Cancel" OnClick="btnCancelPurchaseOrder_Click"
				CausesValidation="False" />
			</div>
		</div>
	</asp:Panel>

	<script type="text/javascript">
		_resizeGridOffset = 200;
		_resizeGrid = '<%= grdPurchaseOrders.ClientID %>';
		
	</script>
</asp:Content>
