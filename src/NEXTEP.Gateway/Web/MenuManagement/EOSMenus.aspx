<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="EOSMenus.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.EOSMenus" Title="POS Menus" EnableEventValidation="false" EnableViewStateMac="false" ValidateRequest="false" %>

<%@ Register Src="../../WebControls/ImagePopUpPreview.ascx" TagName="ImagePopUpPreview" TagPrefix="uc1" %>
<%@ Register Src="MenuDetails.ascx" TagName="MenuDetails" TagPrefix="uc1" %>
<%@ Register Src="MenuAssignedTo.ascx" TagName="MenuAssignedTo" TagPrefix="uc1" %>
<%@ Register Src="ItemsByAttribute.ascx" TagName="ItemsByAttribute" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/SelectPosition.ascx" TagName="SelectPosition" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="ItemAttribute.ascx" TagName="ItemAttribute" TagPrefix="uc2" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="ButtonActions.ascx" TagName="ButtonActions" TagPrefix="uc1" %>
<%@ Register Src="MultiMenuSelectOneProperties.ascx" TagName="MultiMenuSelectOneProperties" TagPrefix="uc6" %>
<%@ Register Src="MenuFilters.ascx" TagName="MenuFilters" TagPrefix="uc1" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>
<%@ Register Src="~/Web/MenuManagement/MenuPrompt.ascx" TagPrefix="uc1" TagName="MenuPrompt" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/LessMore.ascx" TagPrefix="uc1" TagName="LessMore" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/SelectNE.ascx" TagPrefix="uc1" TagName="SelectNE" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/SelectMany.ascx" TagPrefix="uc1" TagName="SelectMany" %>




<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">

	<script src="../../Scripts/InventoryClassPrompt.js" type="text/javascript"></script>

	<script type="text/javascript" language="javascript">

		function SelectOne_AttributeValueFocus(txt) {
			try {
				var extName = $find('extSelectOne_Name');
				var extValue = $find('extSelectOne_Value');
				extValue.set_contextKey(extName.get_element().value);
			} catch (e) {
				window.console && console.log(e.Message);
			}
		}

		_resizeGrid = '<%= grdMenus.ClientID %>';
		_resizeGridOffset = 50;

		_resizeGrid2 = '<%= grdMenuItems.ClientID %>';
		_resizeGridOffset2 = 100;

	</script>

    

    <style type="text/css">
        .dataText {}
    </style>

    

</asp:Content>


<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

	<asp:ObjectDataSource ID="LanguageDataSource" runat="server" SelectMethod="GetLanguages" TypeName="NEXTEP.Gateway.Common.API.Collections.SystemXml" EnableViewState="True">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedSystemXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="VoiceoverDataSource" runat="server" SelectMethod="GetMedia" TypeName="NEXTEP.Gateway.Common.API.MediaManagement" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Sounds" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="AdDataSource" runat="server" SelectMethod="GetMedia" TypeName="NEXTEP.Gateway.Common.API.MediaManagement" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Banners" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="TemplateDataSource" runat="server" SelectMethod="GetTemplates" TypeName="NEXTEP.Gateway.Common.API.Collections.TemplatesXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedEOSTemplatesXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>
	
	<asp:ObjectDataSource ID="ButtonTypesDataSource" runat="server" SelectMethod="GetButtonTypes" TypeName="NEXTEP.Gateway.Common.API.Collections.TemplatesXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedEOSTemplatesXml" Type="String" />
			<asp:SessionParameter Name="templateName" SessionField="templateName" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>
	
	<asp:ObjectDataSource ID="DayPartsDataSource" runat="server" SelectMethod="GetDayPartsList" TypeName="NEXTEP.Gateway.Common.API.Collections.DayPartsXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedDayPartsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="OtherDataSource" runat="server" EnableViewState="False" SelectMethod="GetMedia" TypeName="NEXTEP.Gateway.Common.API.MediaManagement">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Other" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:UpdatePanel ID="pnlList" runat="server" Visible="False" UpdateMode="Always">
		<ContentTemplate>

			<asp:Panel ID="pnlAlcoholFlag" runat="server">
				<asp:ImageButton ID="lnkEnableAlcohol" runat="server" CausesValidation="false" ImageUrl="~/Images/enable.png" OnClick="lnkEnableAlcohol_Click"></asp:ImageButton>
				<b>Sale of Alcohol</b>
			</asp:Panel>
			<div class="editor">
			<telerik:RadGrid ID="grdMenus" runat="server" AutoGenerateColumns="false" GridLines="Horizontal" OnNeedDataSource="grdMenus_NeedDataSource"
				Skin="NEXTEP" EnableEmbeddedSkins="false" OnItemDataBound="grdMenus_OnItemDataBound"
				OnRowDrop="grdMenus_OnRowDrop">
				<ClientSettings AllowRowsDragDrop="true">
					<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="400px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView DataKeyNames="id" BorderStyle="None"
					ClientDataKeyNames="id" NoMasterRecordsText="No Menus Found!">
					<Columns>
						<telerik:GridDragDropColumn HeaderStyle-Width="16px" />

						<telerik:GridBoundColumn HeaderText="" DataField="id">
							<HeaderStyle Width="30px" HorizontalAlign="Center" />
							<ItemStyle Width="30px" HorizontalAlign="Center" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn HeaderText="Title" UniqueName="title">
							<ItemTemplate>
								<asp:LinkButton ToolTip="Edit menu items" ID="lnkMenuItems" OnClick="EditMenuItems" runat="server" Text='<%# string.IsNullOrEmpty(Eval("title").ToString()) ? "Edit" : Eval("title") %>'
									ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>'></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle HorizontalAlign="Left" />
							<ItemStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn HeaderText="Tag" DataField="tag">
							<HeaderStyle  HorizontalAlign="Left" />
							<ItemStyle  HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn HeaderText="Template" DataField="template">
							<HeaderStyle  HorizontalAlign="Left" />
							<ItemStyle  HorizontalAlign="Left" />
						</telerik:GridBoundColumn>


						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ToolTip="Edit menu settings" ID="lnkEditMenu" OnClick="EditMenu" runat="server" Text='Edit Menu' ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>'></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="100px" HorizontalAlign="Center" />
							<ItemStyle Width="100px" HorizontalAlign="Center" />
						</telerik:GridTemplateColumn>


						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ToolTip="Copy" ID="lnkCopyMenu" OnClick="CopyMenu" runat="server" Text="Copy" ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>' PostBackUrl="~/web/MenuManagement/EOSMenus.aspx?"></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="75px" HorizontalAlign="Center" />
							<ItemStyle Width="75px" HorizontalAlign="Center" />
						</telerik:GridTemplateColumn>
						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:ImageButton ID="btnRemoveMenu" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="RemoveMenu" ToolTip="Remove Menu" CommandArgument='<%# Eval("id")%>' PostBackUrl="~/web/MenuManagement/EOSMenus.aspx?" OnClientClick="return confirm('Are you sure you want to delete this menu?');" />
							</ItemTemplate>
							<HeaderStyle Width="75px" HorizontalAlign="Right" />
							<ItemStyle Width="75px" HorizontalAlign="Right" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
			</div>

			<div class="editorfooter">
				<asp:Button ID="btnAddMenu" runat="server" Text="Add Menu" OnClick="btnAddMenu_Click" />
				&nbsp;&nbsp;
				<asp:Button ID="btnPreview" runat="server" Text="Preview" OnClick="btnPreview_Click" />
				&nbsp;&nbsp;
				<asp:Button ID="btnPublish" runat="server" Text="Publish" OnClick="btnPublish_Click" OnClientClick="return confirm('Save and publish changes?');" />
				&nbsp;&nbsp;
				<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return confirm('Save changes and return to the main menu?');" />
				&nbsp;&nbsp;
				<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" OnClientClick="return confirm('Cancel changes and return to the main menu without saving?');" />
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnAddMenu" />
			<asp:PostBackTrigger ControlID="grdMenus" />
		</Triggers>
	</asp:UpdatePanel>


	<asp:UpdatePanel ID="pnlEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<div class="editorContainer">
				<div class="editorTitle">
					<asp:Label ID="lblTitle" runat="server" Text="MENU DETAIL" CssClass="editorTitleText"></asp:Label></div>

				<div>
					<asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text=""></asp:Label></div>

				<div class="editor">
                    <asp:Panel ID="pnlmdMenuDetailsMain" runat="server">
					    <uc1:MenuDetails ID="mdMenuDetailsMain" runat="server" Visible="true" />
                    </asp:Panel>
				</div>

				<div class="editorfooter clearfix">
					<div class="fl">
						<asp:Button ID="btnMenuPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnMenuPrev_Click" />
						&nbsp;
						<asp:Button ID="btnMenuNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnMenuNext_Click" />
						&nbsp;
						<asp:Label ID="lblMenuPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
					</div>

					<div class="fr">
						<asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" />
						&nbsp;
						<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
					</div>
                    <div />

                    <div class="editor">
                        &nbsp;
                        <div />
                        <asp:Label ID="assignedtosectionlabel" Text="Assigned to:" runat="server" CssClass="dataText"/>
                        <uc1:MenuAssignedTo ID="menuAssignedTo" runat="server" Visible="true" />
                    </div>
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnOK" />
			<asp:PostBackTrigger ControlID="btnCancelEdit" />
			<asp:PostBackTrigger ControlID="btnPreview" />

			<asp:AsyncPostBackTrigger ControlID="btnMenuPrev" EventName="click" />
			<asp:AsyncPostBackTrigger ControlID="btnMenuNext" EventName="click" />
		</Triggers>
	</asp:UpdatePanel>


	<asp:UpdatePanel ID="pnlItemEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<div class="pageToolbar">
				<div class="editorTitle menuSpacer">
					<asp:Label ID="lblMenuInfo" runat="server" Text="Continue Menu:" />
				</div>

				<div class="clearfix">
					<div class="fl">
						<div id="ContinueMenuControls" runat="server">
							<asp:Label ID="lblContinueMenu" runat="server" CssClass="dataText" Text="Continue Menu:" />
							&nbsp;
                            <uc1:MenuPrompt runat="server" id="ddlContinueMenu" ShowGoToNext="false" ShowAdd="false" />
							<%--<asp:DropDownList ID="ddlContinueMenu" runat="server" CssClass="dataText" OnSelectedIndexChanged="ddlContinueMenu_SelectedIndexChanged" />--%>
						</div>

						<div id="EditMinMaxControls" runat="server">
							<asp:Label ID="lblMinQuantity" runat="server" CssClass="dataText" Text="Included Quantity:" />
							&nbsp;
											<asp:TextBox ID="txtMinQuantity" runat="server" CssClass="dataText" MaxLength="2" Width="37px" OnTextChanged="txtMinQuantity_TextChanged"></asp:TextBox>
							&nbsp;
							<asp:Label ID="lblMaxQuantity" runat="server" CssClass="dataText" Text="Maximum Quantity:" />
							&nbsp;
											<asp:TextBox ID="txtMaxQuantity" runat="server" CssClass="dataText" MaxLength="3" Width="37px" OnTextChanged="txtMaxQuantity_TextChanged"></asp:TextBox>
						</div>
					</div>
                      <div class="fr">
						<asp:Button ID="btnQuickSort" runat="server" Text="Reorder by Name" OnClick="btnQuickSort_Click" />
					</div>
				     <div class="fr">
						<asp:Button ID="btnDeleteAll" runat="server" Text="Delete All" OnClick="btnDeleteAll_Click" OnClientClick="return confirm('Are you sure you want to delete all menu items?');"/>
					</div>
                
                </div>

			</div>

			<div class="editr">
			<telerik:RadGrid ID="grdMenuItems" runat="server" AutoGenerateColumns="false" GridLines="Horizontal"
				OnNeedDataSource="grdMenuItems_NeedDataSource"
				Skin="NEXTEP" EnableEmbeddedSkins="false" OnItemDataBound="grdMenuItems_OnItemDataBound"
				OnRowDrop="grdMenuItems_OnRowDrop">
				<ClientSettings AllowRowsDragDrop="true">
					<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="400px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView AutoGenerateColumns="False" DataKeyNames="buttonnumber,enabled,buttontype,buttonposid" TableLayout="Fixed" BorderStyle="None"
					ClientDataKeyNames="buttonnumber,enabled,buttontype,buttonposid" NoMasterRecordsText="No Menu Items Found!">
					<SortExpressions>
						<telerik:GridSortExpression FieldName="buttonnumber" SortOrder="Ascending" />
					</SortExpressions>
					<Columns>
						<telerik:GridDragDropColumn HeaderStyle-Width="16px" />

						<telerik:GridTemplateColumn HeaderText="Off/On">
							<ItemTemplate>
								<asp:ImageButton ID="lnkEnable" runat="server" ImageUrl="~/Images/enable.png" OnClick="EnableMenuItems" CommandArgument='<%# Eval("buttonnumber")%>' CausesValidation="False"
									AlternateText='<%# Eval("enabled") %>' />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" Width="60px" />
							<HeaderStyle HorizontalAlign="Center" Width="60px" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="buttonnumber">
							<ItemStyle HorizontalAlign="Left" Width="30px" />
							<HeaderStyle Width="30px" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn HeaderText="Button Type">
							<ItemTemplate>
								<asp:DropDownList ID="ddlButtonType" CssClass="dataText" runat="server" DataTextField="buttontype" DataValueField="buttontype" DataSourceID="ButtonTypesDataSource" OnSelectedIndexChanged="ddlButtonType_SelectedIndexChanged" AutoPostBack="True" />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Left" Width="150px" />
							<HeaderStyle HorizontalAlign="Left" Width="150px" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ID="lnkEditMenuItem" runat="server" CausesValidation="true" OnClick="EditMenuItem" Text='<%# string.IsNullOrEmpty(Eval("buttontext").ToString()) ? "Edit" : Eval("buttontext") %>' CommandArgument='<%# Eval("buttonnumber")%>' PostBackUrl="~/web/MenuManagement/EOSMenus.aspx?"></asp:LinkButton>
							</ItemTemplate>
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
			</div>
			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnMenuItemsPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnMenuItemsPrev_Click" />
					&nbsp;
					<asp:Button ID="btnMenuItemsNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnMenuItemsNext_Click" />
					&nbsp;
				<asp:Label ID="lblMenuItemsPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
					&nbsp;&nbsp;
					<asp:Button ID="btnAddMenuItem" runat="server" Text="Add Menu Item" OnClick="btnAddMenuItem_Click" />
				</div>

				<div class="fr">
					<asp:Button ID="btnMenuItemsOk" runat="server" Text="OK" OnClick="btnMenuItemsOk_Click" EnableViewState="False" />
					&nbsp;
					<asp:Button ID="btnMenuItemsCancel" runat="server" Text="Cancel" OnClick="btnMenuItemsCancel_Click" OnClientClick="return confirm('Continue without saving?');" EnableViewState="False" />
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnMenuItemsOk" />
			<asp:PostBackTrigger ControlID="btnMenuItemsCancel" />
			<asp:PostBackTrigger ControlID="btnQuickSort" />
		</Triggers>
	</asp:UpdatePanel>


	<asp:UpdatePanel ID="pnlButtonEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>

            <div style="display:none"><asp:Button ID="btnAddMenuPopup" runat="server" /></div>
			<asp:Panel ID="pnlPopupMenuContainer" runat="server" Visible="false">
				<cc1:ModalPopupExtender ID="mpeAddMenuPopup" runat="server" PopupControlID="pnlPopupMenu"
					BackgroundCssClass="modalBackground" OkControlID="btnPopMenuOK" CancelControlID="btnPopupMenuCancel"
					Drag="true" PopupDragHandleControlID="trMenuPopupTitleBar" TargetControlID="btnAddMenuPopup">
				</cc1:ModalPopupExtender>

				<asp:Panel ID="pnlPopupMenu" runat="server" Style="display: none">
					<div class="editorContainer" style="width: 600px;">
						<div class="editorTitle" id="trMenuPopupTitleBar">
							<asp:Label ID="Label6" runat="server" Text="ADD MENU" CssClass="editorTitleText"></asp:Label>
						</div>

						<div class="editor" style="padding-left: 10px">
							<uc1:MenuDetails ID="mdMenuDetailsPopup" runat="server" Visible="true" />
						</div>

						<div class="clearfix editorfooter">
							<div class="fr">
								<asp:Button ID="btnPopMenuOK" UseSubmitBehavior="False" runat="server" Text="OK" OnClick="btnPopMenuOK_Click" />
								&nbsp;
								<asp:Button ID="btnPopupMenuCancel" runat="server" Text="Cancel" />
							</div>
						</div>
					</div>
				</asp:Panel>
			</asp:Panel>


			    <div class="editorContainer" style="width: 100%;">
				<div class="editorTitle">
					<asp:Label ID="lblButtonEditorTitle" runat="server" Text="Edit Button - [Button type]" CssClass="editorTitleText" EnableViewState="True"></asp:Label>
				</div>

				<div>
					<asp:Label ID="lblButtonEditorError" runat="server" CssClass="dataText Red" EnableViewState="False"></asp:Label></div>

				<div class="editor">

					<asp:Panel ID="btCheckOut" runat="server">
						
					</asp:Panel>
<%-- SELECT LESS MORE PANEL --%>
					<asp:Panel ID="btLessMore" runat="server">
                        <uc1:LessMore runat="server" id="btnLessMore" />
					</asp:Panel>
<%-- SELECT NLN PANEL --%>
					<asp:Panel ID="btSelectNLN" runat="server">
						<table style="width: 100%;">
							<colgroup>
								<col width="100px" />
								<col width="500px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="lblSelectNLN_NoneItem" runat="server" Text="None Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                     <uc1:ItemPrompt runat="server" id="ddlSelectNLN_NoneItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="None Item is required." CacheOK="true" />
									&nbsp;
									<asp:DropDownList ID="ddlSelectNLN_NoneItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label9" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lblSelectNLN_NoneItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectNLN_LessItem" runat="server" Text="Less Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:ItemPrompt runat="server" id="ddlSelectNLN_LessItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged"  ErrorMessage="Less Item is required." CacheOK="true" />
									&nbsp;
									<asp:DropDownList ID="ddlSelectNLN_LessItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label10" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lblSelectNLN_LessItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectNLN_NormalItem" runat="server" Text="Normal Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:ItemPrompt runat="server" id="ddlSelectNLN_NormalItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged"  ErrorMessage="Normal Item is required." CacheOK="true" />
									&nbsp;
									<asp:DropDownList ID="ddlSelectNLN_NormalItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label11" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lblSelectNLN_NormalItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectNLN_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkSelectNLN_ShowPrice" runat="server" />
								</td>
							</tr>
						</table>
					</asp:Panel>
<%-- SELECT NND PANEL --%>
					<asp:Panel ID="btSelectNND" runat="server">
						<table style="width: 100%; text-align: left">
							<colgroup>
								<col width="100px" />
								<col width="500px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="Label1" runat="server" Text="None Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:ItemPrompt runat="server" id="ddSelectNND_NoneItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="None Item is required." CacheOK="true" />
									&nbsp;<asp:DropDownList ID="ddSelectNND_NoneItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label12" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lbl_NND_NoneItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="Label2" runat="server" Text="Normal Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:ItemPrompt runat="server" id="ddSelectNND_NormalItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Normal Item is required." CacheOK="true" />
									&nbsp;
									<asp:DropDownList ID="ddSelectNND_NormalItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label13" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lbl_NND_NormalItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="Label3" runat="server" Text="Double Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:ItemPrompt runat="server" id="ddSelectNND_DoubleItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Double Item is required." CacheOK="true" />
                                    &nbsp;
									<asp:DropDownList ID="ddSelectNND_DoubleItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label14" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lbl_NND_DoubleItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="Label4" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkSelectNND_ShowPrice" runat="server" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="Label5" runat="server" Text="Portion:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddSelectNND_Portion" runat="server">
										<asp:ListItem>Whole</asp:ListItem>
										<asp:ListItem>Left</asp:ListItem>
										<asp:ListItem>Right</asp:ListItem>
									</asp:DropDownList>
								</td>
							</tr>
						</table>
					</asp:Panel>
<%-- SELECT ONE PANEL --%>
					<asp:Panel ID="btSelectOne" runat="server">
						<table style="width: 100%;">
							<colgroup>
								<col width="100px" />
								<col width="500px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="Label7" runat="server" Text="Use Menu Genie:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkSelectOne_Filter" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectOne_Filter_CheckedChanged" /></td>
							</tr>
							<tr id="trSelectOne_SelectItem" runat="server">
								<td>
									<asp:Label ID="lblSelectOne_Item" runat="server" Text="Item:" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
								<td>
                                    <uc1:ItemPrompt runat="server" id="ddlSelectOne_Item" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged"  ErrorMessage="Item is required." CacheOK="true" />
									&nbsp;
									<asp:DropDownList ID="ddlSelectOne_Item_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label8" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lblbtSelectOneButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								</td>
							</tr>
							 <tr>
                                <td colspan="2">
                                    <uc1:MenuFilters id="selectOneFilters" runat="server" ShowRecepeAndSuggested="true" ></uc1:MenuFilters>
                                </td>
                            </tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectOne_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkSelectOne_ShowPrice" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr id="trSelectOne_ModifyMenu" runat="server">
								<td>
									<asp:Label ID="lblSelectOne_ModifyMenu" runat="server" Text="Modify Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:MenuPrompt runat="server" id="ddlSelectOne_ModifyMenu" ShowGoToNext="false" ShowAdd="false" LoadEmptyRow="true" IsRequired="false" />
								</td>
							</tr>
							<tr id="trSelectOne_NextMenu" runat="server">
								<td>
									<asp:Label ID="lblSelectOne_NextMenu" runat="server" Text="Next Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:MenuPrompt runat="server" id="ddlSelectOne_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								</td>
							</tr>
						</table>
					</asp:Panel>
<%-- SELECT NE PANEL --%>
					<asp:Panel ID="pnlSelectNE" runat="server">
                        <uc1:SelectNE runat="server" id="btnSelectNE" />
					</asp:Panel>
<%-- MENU BUTTON PANEL --%>
					<asp:Panel ID="btMenuButton" runat="server">
						<table style="width: 100%;">
							<colgroup>
								<col width="100px" />
								<col width="500px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_ButtonText" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMenuButton_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuButton_Language_SelectedIndexChanged" EnableViewState="False" CausesValidation="True" />&nbsp;
												<asp:TextBox ID="txtMenuButton_ButtonText" runat="server" CssClass="dataText" Columns="64" MaxLength="50" EnableViewState="False" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMenuButton_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuButton_Image_SelectedIndexChanged" CausesValidation="True" />&nbsp;&nbsp;
												<uc1:ImagePopUpPreview ID="ImagePopUpPreview1" runat="server" Visible="true" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_ShowPrice1" runat="server" Text="Show Price 1:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMenuButton_ShowPrice1" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_ShowPrice2" runat="server" Text="Show Price 2:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMenuButton_ShowPrice2" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_ShowPrice3" runat="server" Text="Show Price 3:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMenuButton_ShowPrice3" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_ShowDescription" runat="server" Text="Show Description:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMenuButton_ShowDescription" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_DayPart" runat="server" Text="Day Part:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMenuButton_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_NextMenu" runat="server" Text="Next Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:MenuPrompt runat="server" id="ddlMenuButton_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuButton_MenuVisibility" runat="server" Text="Menu Visibility:" CssClass="labelText"></asp:Label><br />
									<asp:Label ID="lblMenuButton_MenuVisibilityNote" runat="server" Text="Uncheck all to have this button show up on all POS devices" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<div class="KioskDevices" runat="server" id="tdKioskDevices">
										<asp:CheckBoxList ID="chblKioskDevices" runat="server" ></asp:CheckBoxList>
									</div>
								</td>
							</tr>
                            <tr>
								<td colspan="2">
									<uc1:ButtonActions ID="mbButtonActions" runat="server"></uc1:ButtonActions>
								</td>
							</tr>
						</table>
					</asp:Panel>
<%-- SELECT OTHER PANEL --%>
					<asp:Panel ID="btSelectOther" runat="server" Visible="false">
						<div style="padding: 5px 0;">
							<asp:Label ID="lblSelectOther_ButtonText" runat="server" CssClass="labelText" EnableViewState="False" Text="Button Text:"></asp:Label>
							<asp:DropDownList ID="ddlSelectOther_Language" runat="server" AutoPostBack="True" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" OnSelectedIndexChanged="ddlSelectOther_Language_SelectedIndexChanged" Width="100px" />
							&nbsp;
							<asp:TextBox ID="txtSelectOther_ButtonText" runat="server" Columns="64" CssClass="dataText" EnableViewState="False" MaxLength="32" />
						</div>
						<div style="padding: 5px 0;">
							<span class="labelText">Quick Pick Type:</span>
							<asp:RadioButton ID="soQPnone" runat="server" CssClass="labelText" GroupName="QuickPick" AutoPostBack="true" CausesValidation="false" Text="None" OnCheckedChanged="soQuickPick_CheckedChanged" /> 
							&nbsp;
							<asp:RadioButton ID="soQPplain" runat="server" CssClass="labelText" GroupName="QuickPick" AutoPostBack="true" CausesValidation="false" Text="Plain" OnCheckedChanged="soQuickPick_CheckedChanged" /> 
							&nbsp;
							<asp:RadioButton ID="soQPextra" runat="server" CssClass="labelText" GroupName="QuickPick" AutoPostBack="true" CausesValidation="false" Text="Extra" OnCheckedChanged="soQuickPick_CheckedChanged" /> 
							&nbsp;
							<asp:RadioButton ID="soQPlite" runat="server" CssClass="labelText" GroupName="QuickPick" AutoPostBack="true" CausesValidation="false" Text="Lite" OnCheckedChanged="soQuickPick_CheckedChanged" /> 
						</div>
						<div style="padding: 5px 0;" runat="server" id="soAddItemPnl">
							<asp:Label ID="lblSelectOther_AddItem" runat="server" CssClass="labelText" EnableViewState="False" Text="Item2:"></asp:Label>

                            <uc1:ItemPrompt runat="server" id="ddlSelectOther_AddItem" ShowLookupOnlyItems="false" AutoPostBacK="true"  
                                        LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" CacheOK="true" />

							&nbsp;
							<asp:DropDownList ID="ddlSelectOther_AddItem_PriceLevel" runat="server" CssClass="dataText" Visible="false">
							</asp:DropDownList>
							&nbsp;
							<asp:Button ID="btnSelectOther_AddItem" runat="server" EnableViewState="False" OnClick="btnSelectOther_AddItem_Click" Text="Add Item" />
						</div>
						<div style="padding: 5px 0; text-align: center;">
							<asp:Label ID="SelectOtherIntoLabel" runat="server" Text="" CssClass="labelText"></asp:Label>
						</div>
						<div runat="server" id="soItemPnl">
							<telerik:RadGrid ID="rgSelectOther_Items" runat="server" OnItemCommand="rgSelectOther_Items_ItemCommand" ShowHeader="false">
								<ClientSettings>
									<Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="200px" />
								</ClientSettings>
								<MasterTableView DataKeyNames="posid" NoMasterRecordsText="No Items Found!">
									<Columns>
										<telerik:GridBoundColumn DataField="posid" HeaderText="POSID">
											<ItemStyle HorizontalAlign="Left" Width="125px" />
											<HeaderStyle HorizontalAlign="Left"  />
										</telerik:GridBoundColumn>

										<telerik:GridBoundColumn DataField="name" HeaderText="Name">
											<ItemStyle HorizontalAlign="Left" Width="325px" />
											<HeaderStyle HorizontalAlign="Left" />
										</telerik:GridBoundColumn>

										<telerik:GridTemplateColumn>
											<ItemTemplate>
												<asp:ImageButton ID="lnkSelectOther_ItemDelete" runat="server" CausesValidation="false" CommandArgument='<%# Eval("posid")%>' CommandName="DeleteItem" AlternateText="Remove" ImageUrl="~/Images/Delete.png"></asp:ImageButton>
											</ItemTemplate>
											<ItemStyle HorizontalAlign="Right" Width="50px" />
										</telerik:GridTemplateColumn>
									</Columns>
								</MasterTableView>
							</telerik:RadGrid>
						</div>
					</asp:Panel>
<%-- MULTI MENU PANEL --%>
					<asp:Panel ID="btnMultiMenuButton" runat="server">
						<table style="width: 100%; text-align: left">
							<colgroup>
								<col width="150px" />
								<col width="550px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_ButtonText" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMultiMenuButton_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlMultiMenuButton_Language_SelectedIndexChanged" EnableViewState="False" CausesValidation="True" /><br />
									<asp:TextBox ID="txtMultiMenuButton_ButtonText" runat="server" CssClass="dataText" Columns="64" MaxLength="50" EnableViewState="False" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMultiMenuButton_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlMultiMenuButton_Image_SelectedIndexChanged" CausesValidation="True" />&nbsp;&nbsp;
												<uc1:ImagePopUpPreview ID="ImagePopUpPreview4" runat="server" Visible="true" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_ShowPrice1" runat="server" Text="Show Price 1:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMultiMenuButton_ShowPrice1" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_ShowPrice2" runat="server" Text="Show Price 2:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMultiMenuButton_ShowPrice2" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_ShowPrice3" runat="server" Text="Show Price 3:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMultiMenuButton_ShowPrice3" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_ShowDescription" runat="server" Text="Show Description:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkMultiMenuButton_ShowDescription" runat="server" EnableViewState="False" /></td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_DayPart" runat="server" Text="Day Part:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMultiMenuButton_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMultiMenuButton_NextMenu" runat="server" Text="Next Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:MenuPrompt runat="server" id="ddlMultiMenuButton_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								</td>
							</tr>
                            <tr>
                                <td colspan="2" visible="true" class="editor">
                                <telerik:RadGrid  ID="MultiMenuSelectOneGrid" OnNeedDataSource="MultiMenuSelectOneGrid_NeedDataSource" OnDeleteCommand="MultiMenuSelectOneGrid_DeleteCommand"
								OnInsertCommand="MultiMenuSelectOneGrid_InsertCommand" OnUpdateCommand="MultiMenuSelectOneGrid_UpdateCommand"
								OnCancelCommand="MultiMenuSelectOneGrid_CancelCommand" OnItemCommand="MultiMenuSelectOneGrid_ItemCommand" 
                                OnRowDrop="MultiMenuSelectOneGrid_RowDrop" EnableViewState="true" GridLines="None" 
								Style="border: 0" runat="server" AllowPaging="false" AllowSorting="false"
								AllowAutomaticDeletes="True" EnableLinqExpressions="false" EnableEmbeddedSkins="false"
								Skin="NEXTEP">
                                <ClientSettings AllowRowsDragDrop="true">
						            <Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					            </ClientSettings>
								<MasterTableView AutoGenerateColumns="False" DataKeyNames="buttonnumber,posid,pricelevel,showpriceflag,nextmenu, modifymenu" TableLayout="Auto"
									NoMasterRecordsText="No SelectOne buttons here" ClientDataKeyNames="posid,pricelevel,showpriceflag,nextmenu, modifymenu" CommandItemDisplay="Bottom"
									CommandItemSettings-ShowAddNewRecordButton="true" BorderStyle="None" InsertItemPageIndexAction="ShowItemOnCurrentPage"
									EditMode="EditForms">
									<Columns>
                                        <telerik:GridDragDropColumn HeaderStyle-Width="2%" />
                                        <telerik:GridTemplateColumn DataField="buttonnumber" UniqueName="buttonnumber"
											HeaderStyle-Width="3%">
											<ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											<ItemTemplate>
												<%# GetButtonNumberValue(Eval("buttonnumber"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridTemplateColumn DataField="posid" HeaderText="Item" UniqueName="item"
											HeaderStyle-Width="25%">
											<ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											<ItemTemplate>
												<%# GetPosIdValue(Eval("posid"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn DataField="pricelevel" HeaderText="Price Level" UniqueName="pricelevel"
											HeaderStyle-Width="17%">
											<ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											<ItemTemplate>
												<%# GetPriceLevelValue(Eval("pricelevel"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridTemplateColumn DataField="showpriceflag" HeaderText="Show Price" UniqueName="showprice" HeaderStyle-Width="14%">
											<ItemTemplate>
                                                <%#GetShowPriceValue(Eval("showpriceflag"))%>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridTemplateColumn DataField="nextmenu" HeaderText="Next Menu" UniqueName="nextmenu"
											HeaderStyle-Width="25%">
											<ItemTemplate>
												<%# GetNextMenuValue(Eval("nextmenu"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridTemplateColumn DataField="modifymenu" HeaderText="Modify Menu" UniqueName="modifymenu"
											HeaderStyle-Width="25%">
											<ItemTemplate>
												<%# GetModifyMenuValue(Eval("modifymenu"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
                                        <telerik:GridEditCommandColumn Visible='true' ButtonType="LinkButton" ItemStyle-Width="8%" EditText="Edit">
                                            <ItemStyle ForeColor="#1b3e91" />
                                        </telerik:GridEditCommandColumn>
										<telerik:GridButtonColumn ItemStyle-Width="15%" ConfirmText="Delete this Select One Button?"
											ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" CommandName="Delete"
											ImageUrl="~/Images/delete.png">
										</telerik:GridButtonColumn>
									</Columns>
									<CommandItemSettings AddNewRecordText="Add SelectOne button" ShowAddNewRecordButton="true"
										ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"    />
									<EditFormSettings UserControlName="MultiMenuSelectOneProperties.ascx"  EditFormType="WebUserControl" >
										<EditColumn UniqueName="id">
										</EditColumn>
									</EditFormSettings>
								</MasterTableView>
							</telerik:RadGrid>
                                    </td>
                            </tr>
							
							<tr>
								<td colspan="2">
									<uc1:ButtonActions ID="mmbButtonActions" runat="server"></uc1:ButtonActions>
								</td>
							</tr>
						</table>
					</asp:Panel>
<%-- Select Modifier Panel --%>
					<asp:Panel ID="btSelectModifierPopup" runat="server">
						<table style="width: 100%;">
							<colgroup>
								<col width="100px" />
								<col width="500px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="lblSelectModifierPopup_ButtonText" runat="server" CssClass="labelText" EnableViewState="False" Text="Button Text:"></asp:Label>
								</td>
								<td>
									<asp:DropDownList ID="ddlSelectModifierPopup_Language" runat="server" AutoPostBack="True" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" OnSelectedIndexChanged="ddlSelectModifierPopup_Language_SelectedIndexChanged" Width="100px" />
									&nbsp;
									<asp:TextBox ID="txtSelectModifierPopup_ButtonText" runat="server" Columns="64" CssClass="dataText" EnableViewState="False" MaxLength="32" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectModifierPopup_Image" runat="server" CssClass="labelText" EnableViewState="False" Text="Image:"></asp:Label>
								</td>
								<td>
									<asp:DropDownList ID="ddlSelectModifierPopup_Image" runat="server" AutoPostBack="True" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" OnSelectedIndexChanged="ddlSelectModifierPopup_Image_SelectedIndexChanged" />
									&nbsp;&nbsp;
												<uc1:ImagePopUpPreview ID="ImagePopUpPreview3" runat="server" Visible="true" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectModifierPopup_ShowPrice" runat="server" CssClass="labelText" EnableViewState="False" Text="Show Price:"></asp:Label>
								</td>
								<td>
									<asp:CheckBox ID="chkSelectModifierPopup_ShowPrice" runat="server" EnableViewState="False" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectModifierPopup_DayPart" runat="server" CssClass="labelText" EnableViewState="False" Text="Day Part:"></asp:Label>
								</td>
								<td>
									<asp:DropDownList ID="ddlSelectModifierPopup_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSelectModifierPopup_NextMenu" runat="server" CssClass="labelText" EnableViewState="False" Text="Next Menu:"></asp:Label>
								</td>
								<td>
                                    <uc1:MenuPrompt runat="server" id="ddlSelectModifierPopup_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								</td>
							</tr>
						</table>
					</asp:Panel>
<%-- SELECT MANY PANEL --%>
					<asp:Panel ID="btSelectMany" runat="server">
                        <uc1:SelectMany runat="server" id="btnSelectMany" />
					</asp:Panel>
				</div>

				<div class="editorfooter clearfix">
					<div class="fl">
						<asp:Button ID="btnButtonEditorPrevious" runat="server" Text="Prev" EnableViewState="False" OnClick="btnButtonEditorPrevious_Click" />
						&nbsp;
						<asp:Button ID="btnButtonEditorNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnButtonEditorNext_Click" />
						&nbsp;
										<asp:Label ID="lblButtonPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
					</div>

					<div class="fr">
						<asp:Button ID="btnButtonEditorOK" runat="server" Text="OK" OnClick="btnButtonEditorOK_Click" EnableViewState="False" />
						&nbsp;
						<asp:Button ID="btnButtonEditorCancel" runat="server" Text="Cancel" OnClick="btnButtonEditorCancel_Click" OnClientClick="return confirm('Continue without saving?');" EnableViewState="False" />
					</div>
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="chkSelectOne_Filter" />
			<asp:PostBackTrigger ControlID="btnButtonEditorPrevious" />
			<asp:PostBackTrigger ControlID="btnButtonEditorNext" />
			<asp:PostBackTrigger ControlID="btnButtonEditorOK" />
			<asp:PostBackTrigger ControlID="btnSelectOther_AddItem" />
			<asp:AsyncPostBackTrigger ControlID="btnPopMenuOK" />
			<asp:PostBackTrigger ControlID="btnButtonEditorCancel" />
		</Triggers>
	</asp:UpdatePanel>


	<asp:UpdateProgress ID="MenuProg" runat="server">
		<ProgressTemplate>
			<div style="text-align: center;">
				<img style="margin: auto;" src="../../Images/processingbar.gif" alt="" /></div>
		</ProgressTemplate>
	</asp:UpdateProgress>

</asp:Content>
