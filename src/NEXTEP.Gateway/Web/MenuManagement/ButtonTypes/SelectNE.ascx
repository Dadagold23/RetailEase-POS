<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelectNE.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ButtonTypes.SelectNE" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>
<%@ Register Src="~/Web/MenuManagement/MenuFilters.ascx" TagPrefix="uc1" TagName="MenuFilters" %>

<table style="width: 100%;">
	<colgroup>
		<col width="100px" />
		<col width="500px" />
	</colgroup>

     <tr>
		<td>
			<asp:Label ID="Label9" runat="server" Text="Use Menu Genie:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
		<td>
			<asp:CheckBox ID="chkFilter" runat="server" AutoPostBack="true" OnCheckedChanged="chkFilter_CheckedChanged" />
        </td>
	</tr>
        <tr>
        <td colspan="2">
            <uc1:MenuFilters id="menuFilters" runat="server" MenuItemSessionName="menuItemNode" ShowRecepeAndSuggested="false"></uc1:MenuFilters>
        </td>
    </tr>
    <tbody id="selectItems" runat="server">
	    <tr>

		    <td>
			    <asp:Label ID="lblNoneNormalExtraNoneItem" runat="server" CssClass="labelText" EnableViewState="False"
				    Text="None Item:"></asp:Label>
		    </td>
		    <td>
                    <uc1:ItemPrompt runat="server" id="ddlNoneNormalExtra_NoneItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                    LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="None Item is required."   />
			         &nbsp;<asp:DropDownList ID="ddlNoneNormalExtra_NoneItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                    &nbsp;  &nbsp;  &nbsp;
                    <asp:Label ID="Label8" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lblNoneNormalExtra_NoneItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
		    </td>
	    </tr>
	    <tr>
		    <td>
			    <asp:Label ID="lblNoneNormalExtraNormalItem" runat="server" CssClass="labelText" EnableViewState="False"
				    Text="Normal Item:"></asp:Label>
		    </td>
		    <td>

                <uc1:ItemPrompt runat="server" id="ddlNoneNormalExtra_NormalItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                    LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Normal Item is required."   />
                    &nbsp;<asp:DropDownList ID="ddlNoneNormalExtra_NormalItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                    &nbsp;  &nbsp;  &nbsp;
                    <asp:Label ID="Label1" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lblNoneNormalExtra_NormalItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
		    </td>
	    </tr>
	    <tr>
		    <td>
			    <asp:Label ID="lblNoneNormalExtraExtraItem" runat="server" CssClass="labelText" EnableViewState="False"
				    Text="Extra Item:"></asp:Label>
		    </td>
		    <td>
                <uc1:ItemPrompt runat="server" id="ddlNoneNormalExtra_ExtraItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                    LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Extra item is required."  />
                    &nbsp;<asp:DropDownList ID="ddlNoneNormalExtra_ExtraItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                    &nbsp;  &nbsp;  &nbsp;
                    <asp:Label ID="Label2" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lblNoneNormalExtra_ExtraItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
		    </td>
	    </tr>
    </tbody>
	<tr>
		<td>
			<asp:Label ID="lblNoneNormalExtraShowPrice" runat="server" CssClass="labelText" EnableViewState="False"
				Text="Show Price:"></asp:Label></td>
		<td>
			<asp:CheckBox ID="chkNoneNormalExtraShowPrice" runat="server" />
		</td>
	</tr>
    
</table>