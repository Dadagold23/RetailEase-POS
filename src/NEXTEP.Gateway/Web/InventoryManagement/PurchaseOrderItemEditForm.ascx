<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PurchaseOrderItemEditForm.ascx.cs"
    Inherits="NEXTEP.Gateway.Web.InventoryManagement.PurchaseOrderItemEditForm" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt"
    TagPrefix="uc1" %>
<table class="pageToolbar" style="width: 100%">
    <tr>
        <td align="left" style="height: 27px">
            <asp:Label ID="lblInventoryClass" runat="server" CssClass="labelText" Text="Inventory Class:" />
        </td>
        <td style="text-align: left">
            <uc1:InventoryClassPrompt ID="icpInventory" runat="server" OnSelectedIndexChanged="icpSelectedIndexChanged" />
        </td>
        <td align="left" style="height: 27px">
            <asp:Label ID="lblQuantity" runat="server" CssClass="labelText" Text="Quantity:" />
        </td>
        <td style="text-align: left">
             <telerik:RadNumericTextBox ID="txtOrderQuantity" runat="server" Value="0" Type="Number"
                                                NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
                                                MaxLength="8" MinValue="0" EnableEmbeddedSkins="false"
                                                Skin="NEXTEP" Width="50px" />
        </td>
        <td align="left" style="height: 27px">
            <asp:Label ID="lblCost" runat="server" CssClass="labelText" Text="Cost:" />
        </td>
        <td style="text-align: left">
             <telerik:RadNumericTextBox ID="txtCost" MaxLength="10" runat="server" Value="0"
                                                Type="Currency" EnableEmbeddedSkins="false" Skin="NEXTEP"
                                                Width="75px" />
        </td>
    </tr>
    <tr>
        <td colspan="6">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="80px" Text="Save" runat="server" />
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" Text="Cancel" runat="server" />
        </td>
    </tr>
</table>
