<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelectMany.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ButtonTypes.SelectMany" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>
<%@ Register Src="~/Web/MenuManagement/MenuFilters.ascx" TagPrefix="uc1" TagName="MenuFilters" %>

<table style="width: 100%;">
    <colgroup>
        <col width="100px" />
        <col width="500px" />
    </colgroup>
    <tr>
        <td>
            <asp:Label ID="Label8" runat="server" Text="Use Menu Genie:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
        <td>
            <asp:CheckBox ID="chkSelectManyFilter" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectMany_Filter_CheckedChanged" />
        </td>
    </tr>
    <tbody id="selectItems" runat="server">
        <tr>
            <td>
                <asp:Label ID="lblSelectMany_Item" runat="server" Text="Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
            <td>

                <uc1:ItemPrompt runat="server" ID="ddlSelectMany_Item" ShowLookupOnlyItems="false" AutoPostBack="true" ShowReceiptText="true"
                    LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" />
                &nbsp;
		        <asp:DropDownList ID="ddlSelectMany_Item_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                &nbsp;  &nbsp;  &nbsp;
                <asp:Label ID="Label1" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                &nbsp;
                <asp:Label ID="lblSelectMany_Item_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr id="trNoItem" runat="server">
            <td>
                <asp:Label ID="lblNoItemLabel" runat="server" Text="No Item:" CssClass="labelText" EnableViewState="False"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblNoItem" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
            </td>
        </tr>
    </tbody>
    <tr>
        <td colspan="2">
            <uc1:MenuFilters ID="selectManyFilter" runat="server" ShowRecepeAndSuggested="true"></uc1:MenuFilters>
        </td>
    </tr>
    <tr>
        <td>
            <asp:Label ID="lblSelectMany_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
        <td>
            <asp:CheckBox ID="chkSelectMany_ShowPrice" runat="server" EnableViewState="False" /></td>
    </tr>
</table>
