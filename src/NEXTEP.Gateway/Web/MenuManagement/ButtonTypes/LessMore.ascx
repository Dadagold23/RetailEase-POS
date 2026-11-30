<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LessMore.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ButtonTypes.LessMore" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>
<%@ Register Src="~/Web/MenuManagement/MenuFilters.ascx" TagPrefix="uc1" TagName="MenuFilters" %>


<table style="width: 100%">
	<colgroup>
		<col width="100px" />
		<col width="500px" />
	</colgroup>
    <tr>
		<td>
			<asp:Label ID="Label9" runat="server" Text="Use Menu Genie:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
		<td>
			<asp:CheckBox ID="chkLessMore_Filter" runat="server" AutoPostBack="true" OnCheckedChanged="chkLessMore_Filter_CheckedChanged" />
        </td>
	</tr>
        <tr>
        <td colspan="2">
            <uc1:MenuFilters id="lessMoreFilters" runat="server" MenuItemSessionName="menuItemNode" ShowRecepeAndSuggested="false" ></uc1:MenuFilters>
        </td>
    </tr>
    <tbody id="lessMore_selectItems" runat="server">
		<tr>
			<td>
				<asp:Label ID="lblLessMore_LessItem" runat="server" Text="Less Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
			<td>
                    <uc1:ItemPrompt runat="server" id="ddlLessMore_LessItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                    LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Less Item is required."   />
                    &nbsp;<asp:DropDownList ID="ddlLessMore_LessItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                    &nbsp;  &nbsp;  &nbsp;
                    <asp:Label ID="Label8" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lblLessMore_LessItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
			</td>
		</tr>
		<tr>
			<td>
				<asp:Label ID="lblLessMore_NormalItem" runat="server" Text="Normal Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
			<td>
                <uc1:ItemPrompt runat="server" id="ddlLessMore_NormalItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                    LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Normal Item is required."   />
				&nbsp;<asp:DropDownList ID="ddlLessMore_NormalItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                    <asp:Label ID="Label1" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lblLessMore_NormalItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
			</td>
		</tr>
		<tr>
			<td>
				<asp:Label ID="lblLessMore_MoreItem" runat="server" Text="More Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
			<td>
                <uc1:ItemPrompt runat="server" id="ddlLessMore_MoreItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                    LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="More Item is required."   />
				&nbsp;<asp:DropDownList ID="ddlLessMore_MoreItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                    <asp:Label ID="Label3" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lblLessMore_MoreItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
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
		<td>
			<asp:Label ID="lblLessMore_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
		<td>
			<asp:CheckBox ID="chkLessMore_ShowPrice" runat="server" />
		</td>
	</tr>
</table>