<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ComboEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ComboEdit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="../../WebControls/ImagePopUpPreview.ascx" TagName="ImagePopUpPreview" TagPrefix="uc1" %>

<%@ Register Src="~/WebControls/ItemClassPrompt.ascx" TagPrefix="uc1" TagName="ItemClassPrompt" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>

<script type="text/javascript" src="../../Scripts/InventoryClassPrompt.js"></script>

<asp:ObjectDataSource ID="LanguageDataSource" runat="server" SelectMethod="GetLanguages"
    TypeName="NEXTEP.Gateway.Common.API.Collections.SystemXml" EnableViewState="True">
    <SelectParameters>
        <asp:SessionParameter Name="xml" SessionField="LoadedSystemXml" Type="String" />
    </SelectParameters>
</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="DayPartsDataSource" runat="server" SelectMethod="GetDayPartsList"
		TypeName="NEXTEP.Gateway.Common.API.Collections.DayPartsXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedDayPartsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

<script>
    $(document).ready(function () {
        $('input[id$=rnItemPrice]').bind('blur', null, function () {
            var sum = 0.00;
            $('input[id$=rnItemPrice]').each(function () {
                var value = $(this).val();
                value = value.replace("$", "");

                if (isNaN(parseFloat(value)) == false) {
                    sum = sum + parseFloat(value);
                }
            });
            $('#<%=lblFullPrice.ClientID%>').html("$" + sum.toFixed(2));
        });
    });
</script>

<div class="pageToolbar">
    <div class="editorTitle" id="trPopupTitleBar">
        <asp:Label ID="lblPopupTitle" runat="server" Text="Combo Editor" CssClass="editorTitleText"></asp:Label>
    </div>
    <style>
        td {
            padding: 3px 0px;
        }
    </style>

      <table style="width: 100%; padding: 5px 0px 0px 5px">
        <tr>
            <td>
                <asp:Label ID="lblLanguage" runat="server" Text="Language:" CssClass="labelText"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="ddlLanguage" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource"
                    DataTextField="Name" DataValueField="Name" AutoPostBack="True" OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged">
                </asp:DropDownList>
            </td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblComboName" runat="server" CssClass="labelText" Text="Combo Name:" />&nbsp;</td>
            <td style="text-align: left">
                <asp:TextBox ID="txtComboName" runat="server" MaxLength="100" Width="280px" CssClass="dataText"></asp:TextBox>
                <asp:HiddenField ID="hdnComboDefId" runat="server" />
            </td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblComboPrice" runat="server" CssClass="labelText" Text="Combo Price:" />&nbsp;</td>
            <td style="text-align: left">
                <asp:Label ID="lblFullPrice" runat="server" Width="100px" CssClass="dataText" />
            </td>
            <td></td>
        </tr>
        <tr>
			<td>
				<asp:Label ID="lblDayPart" runat="server" Text="Day Part:" CssClass="labelText"></asp:Label>
			</td>
			<td>
				<asp:DropDownList ID="ddlDayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource"
					DataTextField="name" DataValueField="name" />
			</td>
		</tr>
        <tr>
            <td>
                <asp:Label ID="lblReceiptText" runat="server" CssClass="labelText" Text="Receipt Text:" />&nbsp;</td>
            <td>
                <asp:TextBox ID="txtReceiptText" runat="server" MaxLength="100" Width="280px" CssClass="dataText"></asp:TextBox>
            </td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblImage" runat="server" Text="Image:" CssClass="labelText"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="ddlImage" runat="server" CssClass="dataText" DataTextField="FileName"
                    DataValueField="FileName" Width="348px" AutoPostBack="True" OnSelectedIndexChanged="ddlImage_SelectedIndexChanged" />
                <uc1:ImagePopUpPreview ID="ImagePopUpPreview1" runat="server" />
                &nbsp;
            </td>
        </tr>
        <tr valign="top" id="trMenuBoardImage" runat="server">
            <td>
                <asp:Label ID="Label3" runat="server" Text="Menu Board Image:" CssClass="labelText"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="ddlMenuBoardImage" runat="server" CssClass="dataText" DataTextField="FileName"
                    DataValueField="FileName" Width="348px" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuBoardImage_SelectedIndexChanged" />
                <uc1:ImagePopUpPreview ID="ImagePopUpPreview2" runat="server" />
                &nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblMenuBoardText" runat="server" CssClass="labelText" Text="Menu Board Text:" />&nbsp;</td>
            <td>
                <asp:TextBox ID="txtMenuBoardText" runat="server" MaxLength="100" Width="280px" CssClass="dataText"></asp:TextBox>
            </td>
            <td></td>
        </tr>
        <tr style="vertical-align: top;">
            <td style="width: 140px;">
                <asp:Label ID="lblMenuBoardDesc" runat="server" CssClass="labelText" Text="Menu Board Description:" />&nbsp;</td>
            <td>
                <asp:TextBox ID="txtMenuBoardDesc" runat="server" TextMode="MultiLine" MaxLength="2048" Width="280px" Height="60px" CssClass="dataText"></asp:TextBox>
            </td>
            <td></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label runat="server" CssClass="labelText" Text="Items Included in Combo" Font-Bold="true" />
                <hr style="border: solid .5px; width: 600px; text-align: left; margin: 10px 0;" />

                <asp:Repeater ID="rptrItems" OnItemDataBound="rptrItems_ItemDataBound" OnItemCommand="rptrItems_ItemCommand" runat="server">
                    <ItemTemplate>
                        <div>
                            <div style="padding-bottom: 3px;">
                                <asp:Label ID="lblFilter" Width="60" runat="server" CssClass="labelText" Text="Item Filter:" />&nbsp;
                                <asp:DropDownList Width="150" ID="ddlItemFilter" CssClass="dataText" runat="server" AutoPostBack="true" SelectedValue='<%# Eval("comboItemType") %>' OnSelectedIndexChanged="ddlItemFilter_SelectedIndexChanged">
                                    <asp:ListItem Text="POS ID" Value="1" />
                                    <asp:ListItem Text="Category / Subcategory" Value="2" />
                                    <asp:ListItem Text="Attributes" Value="3" />
                                </asp:DropDownList>
                                &nbsp;&nbsp;
                                <asp:Label ID="lblPrice" Width="30" runat="server" CssClass="labelText" onblur="setPrice" Text="Price:" />&nbsp;
                                <telerik:RadNumericTextBox Width="100px" ID="rnItemPrice" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                                    MaxValue="9999999" Type="Currency" CssClass="dataText" Text='<%# Eval("price")%>'>
                                    <NumberFormat DecimalDigits="2" />
                                </telerik:RadNumericTextBox>
                                &nbsp;&nbsp;
                                <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="false" CommandName="Delete"
                                    OnClientClick='return confirm("Are you sure you want to delete this combo item?");' Text='Delete'></asp:LinkButton>
                            </div>
                            <div id="divPOSIdControls" runat="server">
                                <asp:Label ID="lblPosId" runat="server" Width="60" CssClass="labelText" Text="POSID:" />&nbsp;
                                <uc1:ItemPrompt runat="server" ID="ddlItems" ShowLookupOnlyItems="false" AutoPostBack="true" EnableViewState="true" LoadEmptyRow="false" OnSelectedIndexChanged="ddlItems_SelectedIndexChanged" ErrorMessage="" IsRequired="false" />
                                &nbsp;
                                <asp:Label ID="lblPriceLevel" runat="server" Width="60" CssClass="labelText" Text="Price Level:" />&nbsp;
                                <asp:DropDownList Width="150" ID="ddlPriceLevel" CssClass="dataText" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPriceLevel_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div id="divCategoryControls" runat="server">
                                <asp:Label runat="server" Width="60" CssClass="labelText" Text="Category:" />
                                &nbsp;
                                <asp:DropDownList ID="ddlCategory" runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" AutoPostBack="true" Width="100px" CssClass="dataText"></asp:DropDownList>
                                &nbsp; &nbsp;
                                <asp:Label runat="server" ID="lblSubcategory" CssClass="labelText" Text="Subcategory:" />
                                &nbsp;
                                <asp:DropDownList ID="ddlSubcategory" runat="server" Width="100px" CssClass="dataText"></asp:DropDownList>
                            </div>
                            <div id="divAttributeControls" runat="server">
                                <asp:Label runat="server" Width="80" CssClass="labelText" Text="Attribute Name:" />
                                &nbsp;
                                <asp:DropDownList ID="ddlAttributeNameSearch" runat="server" OnSelectedIndexChanged="ddlAttributeNameSearch_SelectedIndexChanged" AutoPostBack="true" Width="100px" CssClass="dataText"></asp:DropDownList>
                                &nbsp; &nbsp;
                                <asp:Label runat="server" CssClass="labelText" Text="Attribute Value:" />
                                &nbsp;
                            <asp:DropDownList ID="ddlAttributeValueSearch" runat="server" Width="100px" CssClass="dataText"></asp:DropDownList>
                            </div>
                        </div>
                        <hr style="border: solid .5px; width: 600px; text-align: left; margin: 10px 0;" />
                    </ItemTemplate>
                </asp:Repeater>
                <asp:LinkButton ID="lbAddComboItem" runat="server" CssClass="labelText" OnClick="lbAddComboItem_Click">
                    <asp:Image ID="imgAdd" runat="server" ImageUrl="~/Images/Add.png" />&nbsp;Additional Item
                </asp:LinkButton>

            </td>
            <td></td>
        </tr>
        <tr>
            <td colspan="2"></td>
            <td width="130">
                <asp:Button ID="btnSave" CommandName="PerformInsert" Width="60px" Text="Save" runat="server" />
                <asp:Button ID="btnCancel" CommandName="Cancel" Width="60px" CausesValidation="false" Text="Cancel" runat="server" />
            </td>
        </tr>
    </table>
</div>
