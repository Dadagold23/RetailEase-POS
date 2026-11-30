<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="MenuBoards.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.MenuBoards" Title="Menu Boards" EnableEventValidation="false" %>

<%@ Register Src="../../WebControls/ImagePopUpPreview.ascx" TagName="ImagePopUpPreview"
	TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/SelectPosition.ascx" TagName="SelectPosition" TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="ItemAttributesSelector.ascx" TagName="ItemAttributesSelector" TagPrefix="uc3" %>
<%@ Register Src="ItemAttribute.ascx" TagName="ItemAttribute" TagPrefix="uc2" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>


<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">

	<script type="text/javascript" src="../../Scripts/InventoryClassPrompt.js"></script>
    <script type="text/javascript">

		function SelectOne_AttributeValueFocus(txt) {
			try {
				var extName = $find('extSelectOne_Name');
				var extValue = $find('extSelectOne_Value');
				extValue.set_contextKey(extName.get_element().value);
			} catch (e) {
				window.console && console.log(e.Message);
			}
		}

		_resizeGrid = '<%= grdMenuBoards.ClientID %>';
	    _resizeGridOffset = 50;

	    _resizeGrid2 = '<%= grdMenuBoardItems.ClientID %>';
        _resizeGridOffset2 = 50;

	</script>

	<script type="text/javascript">

		function Validate(id) {

			var duration = document.getElementById(id);
			var val = duration.value;

			if (val == '') {
				duration.value = '5';
			}
			else if (Number(val) < 5) {
				duration.value = '5';
			}
			else if (Number(val) > 86400) {
				duration.value = '86400';
			}

		}
	</script>
   
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

	<asp:ObjectDataSource ID="MenusDataSource" runat="server" SelectMethod="GetMenuBoards" TypeName="NEXTEP.Gateway.Common.API.Collections.MenuBoardsXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedMenuBoardsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>
	<asp:ObjectDataSource ID="LanguageDataSource" runat="server" SelectMethod="GetLanguages" TypeName="NEXTEP.Gateway.Common.API.Collections.SystemXml" EnableViewState="True">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedSystemXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

    <asp:ObjectDataSource ID="ActiveLanguageDataSource" runat="server" SelectMethod="GetLanguages" FilterExpression="Active = 'true'" TypeName="NEXTEP.Gateway.Common.API.Collections.SystemXml" EnableViewState="True">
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
	<asp:ObjectDataSource ID="ImageDataSource" runat="server" EnableViewState="False" SelectMethod="GetMedia" TypeName="NEXTEP.Gateway.Common.API.MediaManagement">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Images" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="TemplateDataSource" runat="server" SelectMethod="GetTemplates" TypeName="NEXTEP.Gateway.Common.API.Collections.TemplatesXml" EnableViewState="True">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedMenuBoardTemplatesXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>
	<asp:ObjectDataSource ID="MenuItemsDataSource" runat="server" SelectMethod="GetMenuBoardItems" TypeName="NEXTEP.Gateway.Common.API.Collections.MenuBoardsXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="menuboardsXml" SessionField="LoadedMenuBoardsXml" Type="String" />
			<asp:SessionParameter Name="itemsXml" SessionField="LoadedItemsXml" Type="String" />
			<asp:SessionParameter Name="menuId" SessionField="menuBoardId" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>
	<asp:ObjectDataSource ID="ButtonTypesDataSource" runat="server" SelectMethod="GetButtonTypes" TypeName="NEXTEP.Gateway.Common.API.Collections.MenuBoardTemplatesXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedMenuBoardTemplatesXml" Type="String" />
			<asp:SessionParameter Name="templateName" SessionField="templateName" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<%--<asp:ObjectDataSource ID="ItemsDataSource" runat="server" SelectMethod="GetItems" TypeName="NEXTEP.Gateway.Common.API.Collections.ItemsXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedItemsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>--%>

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

	<asp:UpdatePanel ID="pnlList" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<telerik:RadGrid ID="grdMenuBoards" runat="server" AutoGenerateColumns="false" GridLines="Horizontal" OnNeedDataSource="grdMenuBoards_NeedDataSource"
				Skin="NEXTEP" EnableEmbeddedSkins="false" OnItemDataBound="grdMenuBoards_OnItemDataBound"
				OnRowDrop="grdMenuBoards_OnRowDrop">
				<ClientSettings AllowRowsDragDrop="true">
					<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView AutoGenerateColumns="False" DataKeyNames="id" TableLayout="Fixed" BorderStyle="None"
					ClientDataKeyNames="id" NoMasterRecordsText="No Menu Boards Found!">
					<Columns>
						<telerik:GridDragDropColumn HeaderStyle-Width="16px" />

						<telerik:GridBoundColumn HeaderText="" DataField="id">
							<HeaderStyle Width="24px" HorizontalAlign="Center" />
							<ItemStyle Width="24px" HorizontalAlign="Center" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn HeaderText="Title" UniqueName="title">
							<ItemTemplate>
								<asp:LinkButton ToolTip="Edit menu board items" ID="lnkMenuItems" OnClick="EditMenuBoardItems" runat="server" Text='<%# string.IsNullOrEmpty(Eval("title").ToString()) ? "Edit" : Eval("title") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>' PostBackUrl="~/web/MenuManagement/MenuBoards.aspx?"></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle HorizontalAlign="Left" />
							<ItemStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ToolTip="Preview" ID="lnkPreview" OnClick="PreviewMenuBoard" runat="server" Text="Preview" ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>' PostBackUrl="~/web/MenuManagement/MenuBoards.aspx?"></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="75px" HorizontalAlign="Center" />
							<ItemStyle Width="75px" HorizontalAlign="Center" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ToolTip="Edit menu board settings" ID="lnkEditMenu" OnClick="EditMenuBoard" runat="server" Text='Edit Board' ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>' PostBackUrl="~/web/MenuManagement/MenuBoards.aspx?"></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="75px" HorizontalAlign="Center" />
							<ItemStyle Width="75px" HorizontalAlign="Center" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ToolTip="Copy" ID="lnkCopyMenu" OnClick="CopyMenuBoard" runat="server" Text="Copy" ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>' PostBackUrl="~/web/MenuManagement/MenuBoards.aspx?"></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="75px" HorizontalAlign="Center" />
							<ItemStyle Width="75px" HorizontalAlign="Center" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:ImageButton ID="btnRemoveMenu" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="RemoveMenuBoard" ToolTip="Remove Menu" CommandArgument='<%# Eval("id")%>' PostBackUrl="~/web/MenuManagement/MenuBoards.aspx?" />
							</ItemTemplate>
							<HeaderStyle Width="75px" HorizontalAlign="Right" />
							<ItemStyle Width="75px" HorizontalAlign="Right" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>

			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnAddMenu" runat="server" Text="Add Menu Board" OnClick="btnAddMenu_Click" />
				</div>

				<div class="fr">
					<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return confirm('Save changes and return to the main menu?');" />
					&nbsp;&nbsp;
					<asp:Button ID="btnPublish" runat="server" Text="Publish" OnClick="btnPublish_Click" OnClientClick="return confirm('Save and publish changes?');" />
					&nbsp;&nbsp;
					<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" OnClientClick="return confirm('Cancel changes and return to the main menu without saving?');" />
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnAddMenu" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlItemEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			
			<div id="searchCriteria2" class="pageToolbar clearfix">
			    <div class="editorTitle menuSpacer">
				    <asp:Label ID="lblMenuInfo" runat="server" Text="Menu Info:" Font-Bold="True" />
			    </div>

            	<div class="fl">
					<asp:Label ID="lblContinueMenu" runat="server" CssClass="dataText" Text="Continue Menu:" />
					&nbsp;
					<asp:DropDownList ID="ddlContinueMenu" runat="server" CssClass="dataText"
						DataSourceID="MenusDataSource" DataValueField="id" DataTextField="name"
						OnSelectedIndexChanged="ddlContinueMenu_SelectedIndexChanged" />
				</div>

				<div class="fr">
					<asp:Button ID="btnQuickSort" runat="server" Text="Reorder by Name" OnClick="btnQuickSort_Click" />
				</div>
		       <div class="fr">
						<asp:Button ID="btnDeleteAll" runat="server" Text="Delete All"  OnClick="btnDeleteAll_Click" OnClientClick="return confirm('Are you sure you want to delete all menu items?');"/>
				</div>
              </div>

			<div class="editor">
				<telerik:RadGrid ID="grdMenuBoardItems" runat="server" AutoGenerateColumns="false" GridLines="Horizontal" OnNeedDataSource="grdMenuBoardItems_NeedDataSource"
					Skin="NEXTEP" EnableEmbeddedSkins="false" OnItemDataBound="grdMenuBoardItems_OnItemDataBound"
					OnRowDrop="grdMenuBoardItems_OnRowDrop">
					<ClientSettings AllowRowsDragDrop="true">
						<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
						<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" />
						<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
						<ClientEvents OnGridCreated="SetGridSize" />
					</ClientSettings>
					<MasterTableView AutoGenerateColumns="False" DataKeyNames="buttonnumber,enabled,buttontype,buttonposid" TableLayout="Fixed" BorderStyle="None"
						ClientDataKeyNames="buttonnumber,enabled,buttontype,buttonposid" NoMasterRecordsText="No Menu Board Items Found!">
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
								<ItemStyle HorizontalAlign="Left" Width="60px" />
								<HeaderStyle Width="60px" />
							</telerik:GridTemplateColumn>

							<telerik:GridBoundColumn DataField="buttonnumber">
								<ItemStyle HorizontalAlign="Left" Width="24px" />
								<HeaderStyle Width="24px" />
							</telerik:GridBoundColumn>

							<telerik:GridTemplateColumn HeaderText="Button Type">
								<ItemTemplate>
									<asp:DropDownList ID="ddlButtonType" CssClass="dataText" runat="server" DataTextField="buttontype" DataValueField="buttontype" DataSourceID="ButtonTypesDataSource" OnSelectedIndexChanged="ddlButtonType_SelectedIndexChanged" AutoPostBack="True" />
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Left" Width="175px" />
								<HeaderStyle HorizontalAlign="Left" Width="175px" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:LinkButton ID="lnkEditMenuItem" runat="server" CausesValidation="true" OnClick="EditMenuItem" Text='<%# string.IsNullOrEmpty(Eval("buttontext").ToString()) ? "Edit" : string.IsNullOrEmpty(Eval("buttonposid").ToString()) ? Eval("buttontext") : Eval("buttontext") + " - " + Eval("buttonposid") %>' CommandArgument='<%# Eval("buttonnumber")%>' PostBackUrl="~/web/MenuManagement/MenuBoards.aspx?"></asp:LinkButton>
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
					<asp:Button ID="btnAddMenuItem" runat="server" Text="Add Menu Board Item" OnClick="btnAddMenuItem_Click" />
				</div>

				<div class="fr">
					<asp:Button ID="btnMenuItemsOk" runat="server" Text="OK" OnClientClick="this.disabled = true;" UseSubmitBehavior="false" OnClick="btnMenuItemsOk_Click" EnableViewState="False" />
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

	<asp:UpdatePanel ID="pnlEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<div class="row">
				<div class="col-md-12 btn-group" >
					<asp:Button ID="btnDetail" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="DETAIL" OnClick="btnDetail_Click" />
					<asp:Button ID="btnAd1" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="AD 1" OnClick="btnAd1_Click" />
					<asp:Button ID="btnAd2" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="AD 2" OnClick="btnAd2_Click" />
				</div>
            </div>
            <div class="row">
				<div class="col-md-12" >
					<div class="editorContainer">
						<div class="editorTitle">
							<asp:Label ID="lblTitle" runat="server" Text="MENU BOARD DETAIL"></asp:Label>
						</div>
						<div>
							<asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text=""></asp:Label></div>

						<div class="editor">
							<table style="width: 525px">
								<colgroup>
									<col width="100px" />
									<col width="425px" />
								</colgroup>

								
                                <tr id='trMenuPosition' runat="server">
                                       <td style="width:100px" ><asp:Label id="Label6" runat="server" Text="Position:" CssClass="labelText"></asp:Label></td>
                                       <td style="width:425px"><asp:DropDownList ID='ddlPosition' runat="server"></asp:DropDownList></td>
                                 </tr>
                                
                                <tr>
									<td>
										<asp:Label ID="lblMenuTitle" runat="server" Text="Title:" CssClass="labelText"></asp:Label></td>
									<td>
										<asp:TextBox ID="txtMenuTitle" runat="server" CssClass="dataText" MaxLength="32" Columns="64"></asp:TextBox></td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblHeader" runat="server" Text="Header:" CssClass="labelText"></asp:Label></td>
									<td>
										<asp:DropDownList ID="ddlLanguage" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="Name" DataValueField="Name" AutoPostBack="True" OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged"></asp:DropDownList>
										<asp:TextBox ID="txtMenuHeader" runat="server" CssClass="dataText" Columns="64" />
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblBackground" runat="server" CssClass="labelText" Text="Background:"></asp:Label></td>
									<td>
										<asp:DropDownList ID="ddlBackGround" runat="server" CssClass="dataText" DataSourceID="OtherDataSource" DataTextField="FileName" DataValueField="FileName">
										</asp:DropDownList>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblTemplate" runat="server" CssClass="labelText" Text="Template:"></asp:Label></td>
									<td>
										<asp:DropDownList ID="ddlTemplate" runat="server" CssClass="dataText" DataSourceID="TemplateDataSource" DataTextField="Name" DataValueField="Name">
										</asp:DropDownList>
									</td>
								</tr>
								<tr>
									<td >
										<asp:Label ID="lblDayPart" runat="server" CssClass="labelText" Text="Day Part:"></asp:Label></td>
									<td >
										<asp:DropDownList ID="ddlDayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource"
											DataTextField="name" DataValueField="name">
										</asp:DropDownList>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblRssFeed" runat="server" CssClass="labelText" Text="RSS Feed:"></asp:Label></td>
									<td>
										<asp:DropDownList ID="ddlRssFeed" runat="server" CssClass="dataText"></asp:DropDownList>
									</td>
								</tr>
                                <asp:Panel ID="panSecondaryLanguage" runat="server" Visible="false">
                                    <tr>
                                        <td>
										    <asp:Label ID="Label8" runat="server" Text="Secondary Language:" CssClass="labelText"></asp:Label></td>
									    <td>
										    <asp:DropDownList ID="ddlSecondaryLanguage" runat="server" CssClass="dataText" DataSourceID="ActiveLanguageDataSource" DataTextField="Name" DataValueField="Name"></asp:DropDownList>
									    </td>
                                    </tr>
                                </asp:Panel>
							</table>
						</div>

						<div class="clearfix editorfooter">
							<div class="fl">
								<asp:Button ID="btnMenuPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnMenuPrev_Click" />
								&nbsp;
								<asp:Button ID="btnMenuNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnMenuNext_Click" />
								&nbsp;
								<asp:Label ID="lblMenuPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
							</div>
							<div class="fr">
								<asp:Button ID="btnOK" OnClientClick="this.disabled = true;" UseSubmitBehavior="false" runat="server" Text="OK" OnClick="btnOK_Click" />
								&nbsp;
								<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
							</div>
						</div>
					</div>
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnOK" />
			<asp:PostBackTrigger ControlID="btnCancelEdit" />
			<asp:PostBackTrigger ControlID="btnDetail" />
			<asp:PostBackTrigger ControlID="btnAd1" />
			<asp:PostBackTrigger ControlID="btnAd2" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlAdEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<div class="row">
				<div class="col-md-12 btn-group" >
					<asp:Button ID="btnAdDetail" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="DETAIL" OnClick="btnAdDetail_Click" />
					<asp:Button ID="btnAdAd1" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="AD 1" OnClick="btnAdAd1_Click" />
					<asp:Button ID="btnAdAd2" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="AD 2" OnClick="btnAdAd2_Click" />
				</div>
            </div>
            <div class="row">
				<div class="col-md-12">
					<div class="editorContainer">
						<div class="editorTitle">
							<asp:Label ID="lblAdTitle" runat="server" Text="MENU BOARD DETAIL"></asp:Label>
						</div>

						<div>
							<asp:Label ID="lblAdError" runat="server" CssClass="dataText Red" Text=""></asp:Label>
						</div>
						<div class="editor">
							<table style="width: 500px">
								<colgroup>
									<col width="200px" />
									<col width="100px" />
									<col width="200px" />
								</colgroup>
								<tr>
									<td>
										<asp:Label ID="lblAvailableMedia" runat="server" CssClass="labelText" Text="Available Media:"></asp:Label>
									</td>
									<td></td>
									<td>
										<asp:Label ID="lblPlayList" runat="server" CssClass="labelText" Text="Playlist:"></asp:Label>
									</td>
								</tr>
								<tr>
									<td>
										<asp:ListBox ID="AvailableMedia" runat="Server" CssClass="dataText" Height="200px" Width="200px" SelectionMode="Multiple" />
									</td>

									<td>
										<asp:Button ID="moveallright" runat="Server" Text=">>" Width="60px" OnClick="moveallright_Click" />
										<br />
										<asp:Button ID="moveoneright" runat="Server" Text=">" Width="60px" OnClick="moveoneright_Click" />
										<br />
										<asp:Button ID="moveoneleft" runat="Server" Text="<" Width="60px" OnClick="moveoneleft_Click" />
										<br />
										<asp:Button ID="moveallleft" runat="Server" Text="<<" Width="60px" OnClick="moveallleft_Click" />
									</td>

									<td>
										<asp:ListBox ID="lbPlaylist" runat="Server" CssClass="dataText" Height="200px" Width="200px" SelectionMode="Multiple" />
									</td>
								</tr>
							</table>

							<div>
								<asp:Label ID="imageDuration" runat="server" Text="Image Duration (sec):" CssClass="labelText" />
								&nbsp;
								<asp:TextBox ID="txtDuration" runat="server" Text="" MaxLength="5" CssClass="dataText" Width="60px" />
								&nbsp;
								<asp:Label ID="Label4" runat="server" Text="Transition Effect:" CssClass="labelText" />
								&nbsp;
								<asp:DropDownList ID="ddlTransition" runat="server">
									<asp:ListItem Text="None" Value="none"></asp:ListItem>
									<asp:ListItem Text="Fade" Value="fade"></asp:ListItem>
									<asp:ListItem Text="Slide Top to Bottom" Value="slidettb"></asp:ListItem>
									<asp:ListItem Text="Slide Left to Right" Value="slideltr"></asp:ListItem>
									<asp:ListItem Text="Slide Right to Left" Value="slidertl"></asp:ListItem>
									<asp:ListItem Text="Zoom Out" Value="zoomout"></asp:ListItem>
								</asp:DropDownList>
								&nbsp;
								<asp:Label ID="Label5" runat="server" Text="Track Impressions" CssClass="labelText" />
								&nbsp;
								<asp:CheckBox ID="chktrackimpressions" runat="server" Text="" CssClass="labelText" />
							</div>
						</div>

						<div class="clearfix editorfooter">
							<div class="fl">
								<asp:Button ID="btnAdPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnMenuPrev_Click" />
								&nbsp;
								<asp:Button ID="btnAdNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnMenuNext_Click" />
								&nbsp;
								<asp:Label ID="lblPageOf" runat="server" Text="X of Y" CssClass="labelPagerText" />
							</div>
							<div class="fr">
								<asp:Button ID="btnAdOK" OnClientClick="this.disabled = true;" UseSubmitBehavior="false" runat="server" Text="OK" OnClick="btnOK_Click" />
								&nbsp;
								<asp:Button ID="btnAdCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
							</div>
						</div>
					</div>
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnAdOK" />
			<asp:PostBackTrigger ControlID="btnAdCancelEdit" />
			<asp:PostBackTrigger ControlID="btnAdDetail" />
			<asp:PostBackTrigger ControlID="btnAdAd1" />
			<asp:PostBackTrigger ControlID="btnAdAd2" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlButtonEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<div class="editorContainer">
				<div class="editorTitle">
					<asp:Label ID="lblButtonEditorTitle" runat="server" Text="Edit Button - [Button type]" CssClass="editorTitleText" EnableViewState="False"></asp:Label>
				</div>

				<div>
					<asp:Label ID="lblButtonEditorError" runat="server" CssClass="dataText Red" EnableViewState="False"></asp:Label></div>

				<div class="editor">
					<asp:Panel ID="btnMENUBOARDITEM" runat="server" Visible="false">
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
									<asp:Label ID="lblSelectOne_Item" runat="server" Text="Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
                                    <uc1:ItemPrompt runat="server" id="ddlSelectOne_Item" 
                                        ShowLookupOnlyItems="false" 
                                        AutoPostBacK="true" 
                                        ShowReceiptText="true"
                                        IncludeCombos="true" 
                                        LoadEmptyRow="true" 
                                        OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" 
                                        CacheOK="true"
                                        ErrorMessage="Item is required" IsRequired="true"  />
                                    &nbsp;  &nbsp;  &nbsp;
                                    <asp:Label ID="Label9" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    &nbsp;
                                    <asp:Label ID="lblbtSelectOneButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								<%--	
									<asp:DropDownList ID="ddlSelectOne_Item" runat="server" CssClass="dataText" DataSourceID="ItemsDataSource" DataTextField="ButtonText" DataValueField="posid" Width="100%" EnableViewState="False" />
									<asp:RequiredFieldValidator ID="rfvSelectOne_Item" runat="server" ControlToValidate="ddlSelectOne_Item"
										Display="None" ErrorMessage="Item is required."></asp:RequiredFieldValidator>
									<cc1:ValidatorCalloutExtender ID="vceSelectOne_Item" runat="server" TargetControlID="rfvSelectOne_Item">
									</cc1:ValidatorCalloutExtender>--%>
								</td>
							</tr>

							<tr id="trMenuGenieSelectOne" runat="server">
								<td colspan="2">
									<uc3:ItemAttributesSelector ID="itemAttributesSelector" runat="server" Visible="false" getSortAttribute="setSortAttribute" />
								</td>
							</tr>

							<tr>
								<td>
									<asp:Label ID="lblSelectOne_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="chkSelectOne_ShowPrice" runat="server" EnableViewState="False" /></td>
							</tr>

							<tr id="trSelectOne_filter_itemclass" runat="server" visible="false">
								<td colspan="2">
									<uc1:ItemClassPrompt ID="icpSelectOne_ItemClass" runat="server" TextColWidth="110"></uc1:ItemClassPrompt>
								</td>
							</tr>

							<tr>
								<td>
									<asp:Label ID="lblPriceLevel" runat="server" Text="Price Level:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMenuBoardItem_PriceLevel" CssClass="dataText" runat="server"></asp:DropDownList></td>
							</tr>
							<tr id="trSortAttribute" runat="server" visible="false">
								<td colspan="2">
									<!--JAH HERE-->
									<uc2:ItemAttribute ID="itemSortAttribute" runat="server" />
								</td>
							</tr>
						</table>
					</asp:Panel>

					<asp:Panel ID="btnSection" runat="server" Visible="false">
						<table style="width: 100%;">
							<colgroup>
								<col width="100px" />
								<col width="500px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="lblLanguage" runat="server" CssClass="labelText" Text="Language:"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlSectionLanguage" runat="server" DataSourceID="LanguageDataSource" DataTextField="Name" DataValueField="Name" CssClass="dataText" AutoPostBack="True" OnSelectedIndexChanged="ddlSectionLanguage_SelectedIndexChanged"></asp:DropDownList>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="Label1" runat="server" Text="Section Name:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:TextBox ID="txtSectionName" runat="server" Columns="90" CssClass="dataText" Width="100%"
										MaxLength="32"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="Label2" runat="server" Text="Section Description:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:TextBox ID="txtSectionDescription" runat="server" Width="100%" Columns="70" CssClass="dataText"
										MaxLength="512" TextMode="MultiLine" Height="75px"></asp:TextBox>
								</td>
							</tr>
						</table>
					</asp:Panel>
				</div>

				<div class="clearfix editorfooter">
					<div class="fl">
						<asp:Button ID="btnButtonEditorPrevious" runat="server" Text="Prev" EnableViewState="False" OnClick="btnButtonEditorPrevious_Click" />
						&nbsp;
						<asp:Button ID="btnButtonEditorNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnButtonEditorNext_Click" />
						&nbsp;
						<asp:Label ID="lblButtonPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
					</div>

					<div class="fr">
						<asp:Button ID="btnButtonEditorOK" OnClientClick="this.disabled = true;" UseSubmitBehavior="false" runat="server" Text="OK" OnClick="btnButtonEditorOK_Click" EnableViewState="False" />
						&nbsp;
						<asp:Button ID="btnButtonEditorCancel" runat="server" Text="Cancel" OnClick="btnButtonEditorCancel_Click" OnClientClick="return confirm('Continue without saving?');" EnableViewState="False" />
					</div>
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnButtonEditorCancel" />
			<asp:PostBackTrigger ControlID="btnButtonEditorOK" />
			<asp:PostBackTrigger ControlID="chkSelectOne_Filter" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdateProgress ID="MenuProg" runat="server">
		<ProgressTemplate>
			<div style="text-align: center;">
				<img style="margin: auto;" src="../../Images/processingbar.gif" alt="" /></div>
		</ProgressTemplate>
	</asp:UpdateProgress>
</asp:Content>
