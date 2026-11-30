<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Menu" Title="Menus" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

    <script>
        function UnlockMenus(isSuperUserUnlock) {
			if (isSuperUserUnlock != 'true' && document.getElementById('<%=btnLockOut.ClientID %>').value == 'Lock Out') {
                return true;
			}

            var locationId = "<%= ViewState["CurrentLocationId"] != null? ViewState["CurrentLocationId"]: null%>";
            var companyId = "<%= ViewState["CurrentCompanyId"] != null? ViewState["CurrentCompanyId"]: null%>";
			var currentUser = "<%= ViewState["CurrentUserName"] != null? ViewState["CurrentUserName"]: null%>";
            $.ajax({
                type: "POST",
                url: "Menu.aspx/UnlockMenus",
                contentType: "application/json",
                data: JSON.stringify({ locationId: locationId, currentUser: currentUser, companyId: companyId }),
                dataType: "json",
				success: function (result) {
                    if (result != null && result.d != '') {
                        alert(result.d);
                    }
				},
				error: function (result) {
					alert('error:' + result);
				}
			});
            return false;
		}

        function getMenuName() {
            var MenuName = prompt("Enter Menu Name", "");

            if (MenuName != null) {
                ShowLoading("Creating " + MenuName.toString());
                document.getElementById('<%=menuName.ClientID %>').value = MenuName;
                return true;
            }
            else {
                return false;
            }
        }
    </script>
     <asp:Panel ID="pnlBtnMenu" runat="server" >

          <div style="text-align:left;display:inline;">
            <asp:Label runat="server" Text="Menu being edited:" />
            <asp:Label runat="server" ID ="currentMenuName"  />
         </div>

        <div style="text-align:center;display:inline;margin-left:25%">
            <asp:Button runat = "server" ID="btnLockOut" Visible="false" Text="Lock Out" OnClientClick="return UnlockMenus('false')" OnClick="btnLockMenu_Click"   />
            <asp:Button runat = "server" ID="btnLoadMenu" Text="Load Menu" OnClick="btnLoadMenu_Click"   />
            <asp:Button runat = "server"  Text="Save As"  ID = "saveAs" OnClientClick="return getMenuName()" OnClick="saveAs_Click" />
            <asp:Button runat = "server" ID ="btnPublish" Text="Publish" OnClientClick="return confirm('Save and publish changes?');" OnClick="btnPublish_Click"  />
            <asp:HiddenField ID="menuName" runat="server" />
       </div>

     </asp:Panel>

      <asp:Panel ID="pnlMenu" runat="server">
         <div id="divItems" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnItems" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="NavigationButton_Click" CommandArgument="1" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkItems" runat="server" CssClass="menuPageText" Text="Items" OnClick="NavigationButton_Click" CommandArgument="1"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblItems" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Items" /></td>
                        <td style="width: 20px;"><a href="#" name="MenuCounter_Items" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

        <div id="divComboManagement" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnComboManagement" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="NavigationButton_Click" CommandArgument="12" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkComboManagement" runat="server" CssClass="menuPageText" Text="Combo Management" OnClick="NavigationButton_Click" CommandArgument="12"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblComboManagement" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Item Combos" /></td>
                        <td style="width: 20px;"><a href="#" name="MenuCounter_ComboManagement" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divPriceMan" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnPriceMan" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="NavigationButton_Click" CommandArgument="9" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnPriceMan" runat="server" CssClass="menuPageText" Text="Price Management" OnClick="NavigationButton_Click" CommandArgument="9"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="Label4" runat="server" CssClass="menuPageText" Text="Enable and disable items and change prices without full publishing" /></td>
						<td style="width: 20px;"><a href="#" name="MenuCounter_PriceItems" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divEOS" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnEOSMenus" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/menus.jpg" OnClick="NavigationButton_Click" CommandArgument="6"/></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkEOSMenus" runat="server" CssClass="menuPageText" Text="POS Menus" OnClick="NavigationButton_Click" CommandArgument="6"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblEOSMenus" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete POS terminal Menus" /></td>
						<td style="width: 20px;"><a href="#" name="MenuCounter_EOSMenus" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divKiosk" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnMenus" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/menus.jpg" OnClick="NavigationButton_Click" CommandArgument="0" />
						</td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkMenus" runat="server" CssClass="menuPageText" Text="Kiosk Menus" OnClick="NavigationButton_Click" CommandArgument="0"></asp:LinkButton>
						</td>
						<td class="menuDescription">
							<asp:Label ID="lblMenus" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Kiosk, Online, and Smart Phone Menus" />
						</td>
						<td style="width: 20px;"><a href="#" name="MenuCounter_Menus" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divThirdPartyMenuSync" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnThirdPartyMenuSync" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/menus.jpg" OnClick="NavigationButton_Click" CommandArgument="20"/></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkThirdPartyMenuSync" runat="server" CssClass="menuPageText" Text="Menu Integration" OnClick="NavigationButton_Click" CommandArgument="20"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblThirdPartyMenuSync" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Third Party Menu Sync / Integration Settings" /></td>
						<td style="width: 20px;"><a href="#" name="MenuCounter_ThirdPartySyncMenus" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divMenuBoard" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnMenuBoard" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/dmb-icon.JPG" OnClick="NavigationButton_Click" CommandArgument="4" /></td>

						<td class="menuTitle">
							<asp:LinkButton ID="lnkMenuBoard" runat="server" CssClass="menuPageText" Text="Menu Boards" OnClick="NavigationButton_Click" CommandArgument="4"></asp:LinkButton></td>

						<td class="menuDescription">
							<asp:Label ID="lblMenuBoard" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Menu Boards" /></td>

						<td style="width: 20px;"><a href="#" name="MenuCounter_MenuBoards" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>
		<div id="divDDMD" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnDDMD" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/dmb-icon.JPG" OnClick="NavigationButton_Click" CommandArgument="5" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkDDMD" runat="server" CssClass="menuPageText" Text="DMD" OnClick="NavigationButton_Click" CommandArgument="5"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblDDMD" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete DMDs" /></td>
						<td style="width: 20px;"><a href="#" name="MenuCounter_DMD" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		  <div id="divSplash" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnSplash" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/dmb-icon.JPG" OnClick="NavigationButton_Click" CommandArgument="15" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkSplash" runat="server" CssClass="menuPageText" Text="Splash Screens" OnClick="NavigationButton_Click" CommandArgument="15" ></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="LabelSplash" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Splash Screens" /></td>
						<td style="width: 20px;"><a href="#" name="MenuCounter_Splash" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divDayparts" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnDayParts" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/dayparting.jpg" OnClick="NavigationButton_Click" CommandArgument="2" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkDayParts" runat="server" CssClass="menuPageText" Text="Day Parts" OnClick="NavigationButton_Click" CommandArgument="2"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="Label3" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Day Parts" /></td>
						<td style="width: 20px;"><a href="#" name="MenuCounter_DayParts" class="MenuCount"></a></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divPreview" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="ibPreview" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/templateditor.jpg" OnClick="btnPreview_Click" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkPreview" runat="server" CssClass="menuPageText" Text="Preview" OnClick="lnkPreview_Click"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="Label2" runat="server" CssClass="menuPageText" Text="Preview the Kiosk Menu or a Menu Board." /></td>

					</tr>
				</table>
			</fieldset>
		</div>
<%--          <div id="divPreviewDownload" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="ibPreviewerDownLoad" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/templateditor.jpg" OnClick="NavigationButton_Click" CommandArgument="14" /></td>
						<td class="menuTitle">
                            <asp:LinkButton ID="lnkPreviewerDownLoad" runat="server" CssClass="menuPageText" Text="Download\Launch Previewer" OnClick="NavigationButton_Click" CommandArgument="14"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="Label5" runat="server" CssClass="menuPageText" Text="Download\Launch Desktop Previewer Application." /></td>
					</tr>
				</table>
			</fieldset>
		</div>--%>

		<div id="divImport" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnImport" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" OnClick="NavigationButton_Click" CommandArgument="3"/></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkImport" runat="server" CssClass="menuPageText" Text="Import Utility" OnClick="NavigationButton_Click" CommandArgument="3"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblImport" runat="server" CssClass="menuPageText" Text="Import items from flat files" /></td>
					</tr>
				</table>
			</fieldset>
		</div>

          <div id="divLanguage" runat="server" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnLanguage" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" OnClick="NavigationButton_Click" CommandArgument="11" /></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkLanguage" runat="server" CssClass="menuPageText" Text="Language Import/Export" OnClick="NavigationButton_Click" CommandArgument="11"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblLanguage" runat="server" CssClass="menuPageText" Text="Export and Import Menu Text for Language Translation" /></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divAudit" runat="server" class="menuArea" visible="false">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnAudit" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" OnClick="NavigationButton_Click" CommandArgument="7"/></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkAudit" runat="server" CssClass="menuPageText" Text="Audit History" OnClick="NavigationButton_Click" CommandArgument="7"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="Label1" runat="server" CssClass="menuPageText" Text="View Save and Publish History" /></td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divOrderInfo" runat="server" class="menuArea" visible="true" style="display: none">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnOrderInfo" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" OnClick="NavigationButton_Click" CommandArgument="8"/></td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkOrderInfo" runat="server" CssClass="menuPageText" Text="Order Info" OnClick="NavigationButton_Click" CommandArgument="8"></asp:LinkButton></td>
						<td class="menuDescription">
							<asp:Label ID="lblOrderInfo" runat="server" CssClass="menuPageText" Text="Edit, Save and Delete Order Info flags" /></td>
					</tr>
				</table>
			</fieldset>
		</div>
      </asp:Panel>
</asp:Content>
