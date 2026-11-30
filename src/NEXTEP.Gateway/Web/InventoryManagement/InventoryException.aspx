<%@ Page Title="Inventory Exception" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="InventoryException.aspx.cs" Inherits="NEXTEP.Gateway.Web.InventoryManagement.InventoryException" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
<asp:UpdatePanel runat="server" ID="pnlMain">
	<ContentTemplate>
	  <asp:ValidationSummary ID="valSum" runat="server" />
	  <table class="editorContainer" style="width: 100%">
		<tr class="editorTitle">
			<td colspan="2">
				<asp:Label ID="lblTitle" runat="server" Text="Inventory Exception" CssClass="editorTitleText"></asp:Label>
			</td>
		</tr>
		<tr>
			<td style="text-align:left">
				<table class="editor"  >
			   <tr>
					<td>
						<asp:Label ID="lblInventoryClass" runat="server" Text="Inventory Class" CssClass="labelText"></asp:Label>
					</td>
					<td>
						<uc1:InventoryClassPrompt ID="icp" runat="server" ></uc1:InventoryClassPrompt>
						<asp:CustomValidator ID="cvInventoryClass" runat="server" 
							 ErrorMessage="Inventory Class is required" 
							onservervalidate="cvInventoryClass_ServerValidate" >*</asp:CustomValidator>
					</td>

				</tr>
				<tr>
					 <td>
						<asp:Label ID="Label1" runat="server" Text="Reason" CssClass="labelText"></asp:Label>
					</td>
					<td style="padding-left: 10px">
						<asp:DropDownList ID="ddlReason" runat="server" DataTextField="Description"  AutoPostBack="true"
                                 DataValueField="InventoryReasonId" OnSelectedIndexChanged="ddlReason_SelectedIndexChanged"
                                CausesValidation="false">
						</asp:DropDownList>
					</td>
				</tr>
				<tr>
					 <td style="width:120px">
						<asp:Label ID="lblAmount" runat="server" Text="Exception Amount" CssClass="labelText"></asp:Label>
						<asp:Label ID="lblNewAmount" runat="server" Text="New Inventory Quantity" CssClass="labelText"></asp:Label>
					</td>
					<td style="padding-left: 10px; white-space:nowrap">
						<telerik:RadNumericTextBox ID="txtAmount" runat="server" Value="0"
							Type="Number" NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
							MaxLength="8" MinValue="0" Enabled='<%# !IsReadOnly %>' EnableEmbeddedSkins="false" Skin="NEXTEP" Width="50px" />
							&nbsp;
						<asp:DropDownList ID="ddlUnit" runat="server"></asp:DropDownList>
						<asp:RequiredFieldValidator ID="rfvAmount" runat="server" Text="*" 
							ControlToValidate="txtAmount" ErrorMessage="Amount is required"></asp:RequiredFieldValidator>
					</td>
				</tr> 
                 <tr id="rowNewCost" runat="server">
					 <td>
						<asp:Label ID="Label3" runat="server" Text="New Total Cost" CssClass="labelText"></asp:Label>
					</td>
					<td style="padding-left: 10px;">
						<telerik:RadNumericTextBox ID="txtTotalCost" runat="server" Value="0"
							Type="Currency" NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
							MaxLength="8" MinValue="0" Enabled='<%# !IsReadOnly %>' EnableEmbeddedSkins="false" Skin="NEXTEP" Width="50px" />
							&nbsp;
						<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Text="*" 
							ControlToValidate="txtTotalCost" ErrorMessage="New Total Cost is required"></asp:RequiredFieldValidator>
                         <asp:Label ID="Label2" runat="server" Text="Enter the total cost, not the per unit cost" CssClass="labelText"></asp:Label>
					</td>
				</tr> 
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="lblResetWarning" runat="server" Text="WARNING: this action will reset the inventory balance for this inventory class.<br /> Any current inventory and all current cost records will be zeroed out. A reconcile for zero quantity will be created and a new receive will be created using the “New Inventory Quantity” and “New Total Cost” values. " CssClass="labelText"></asp:Label>
                        </td>

                    </tr>


				</table>
			</td>
		</tr>
		<tr>
			<td align="right" colspan="2">
				<asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" OnClientClick="ShowLoading('Creating inventory exception...', 500, this);">
				</asp:Button>
				&nbsp;
				<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"
					CausesValidation="False"></asp:Button>
			</td>
		</tr>
	</table>  
	</ContentTemplate>
</asp:UpdatePanel>

									
</asp:Content>
