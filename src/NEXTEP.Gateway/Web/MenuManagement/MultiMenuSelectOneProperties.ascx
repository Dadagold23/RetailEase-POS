<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MultiMenuSelectOneProperties.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.MultiMenuSelectOneProperties" %>
<%@ Register Src="~/Web/MenuManagement/MenuPrompt.ascx" TagPrefix="uc1" TagName="MenuPrompt" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>


<style type="text/css">
    .auto-style1 {
        width: 1282px;
    }
    .auto-style2 {
        height: 27px;
        width: 130px;
    }
    .auto-style3 {
        width: 130px;
    }
</style>
<table class="pageToolbar" style="width: 100%">
	<tr>
		<td align="left" class="auto-style2">
			<asp:Label ID="lblType" runat="server" CssClass="labelText" Text="Item:" />&nbsp;
		</td>
		<td style="text-align: left" class="auto-style1">
            <uc1:ItemPrompt runat="server" ID="ddlItem" AutoPostBack="true" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged" IsRequired="true" ErrorMessage="Item is required" />
		</td>
	</tr>
    <tr id="pricelevelrow" runat="server" visible="false">
        <td align="left" class="auto-style2">
            <asp:Label ID="lblPriceLevel" runat="server" CssClass="labelText" Text="Price Level:"></asp:Label>&nbsp;
        </td>
        <td style="text-align: left" class="auto-style1">
            <asp:DropDownList ID="ddlPriceLevel" runat="server" Width="135px"></asp:DropDownList>
        </td>
    </tr>
	<tr id="NameRow">
		<td class="auto-style3">
			<asp:Label ID="lblShowPrice" runat="server" CssClass="labelText" Text="Show Price:" />&nbsp;
		</td>
		<td class="auto-style1">
			<asp:CheckBox runat="server" ID="chkShowPrice"></asp:CheckBox>
			
		</td>
	</tr>
	<tr runat="server" id="modMenuRow">
		<td class="auto-style3">
			<asp:Label ID="lblModMenu" runat="server" CssClass="labelText" Text="Modifier Menu:" />
		</td>
		<td class="auto-style1">
            <uc1:MenuPrompt runat="server" ID="ddlModMenu" LoadEmptyRow="true" IsRequired="false" />
		</td>
	</tr>
	<tr>
		<td class="auto-style3">
			<asp:Label ID="lblNextMenu" runat="server" CssClass="labelText" Text="Next Menu:" />
		</td>
		<td class="auto-style1">
            <uc1:MenuPrompt runat="server" ID="ddlNextMenu" IsRequired="true" />
		</td>
	</tr>
	<tr>
		<td colspan="2">
			<asp:Button ID="btnSave" Width="80px"
				Text="Save" CommandName="PerformInsert" runat="server" />
			<asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" 
				Text="Cancel" runat="server" />
		</td>
	</tr>
</table>
