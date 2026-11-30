<%@ Page Language="C#" MasterPageFile="~/mynexteppage.Master" AutoEventWireup="true" CodeBehind="DDMD.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.DDMD" Title="DDMD" EnableEventValidation="false" %>
<%@ Register Src="../../WebControls/ImagePopUpPreview.ascx" TagName="ImagePopUpPreview" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="script" ContentPlaceHolderID="head" runat="server">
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

		function CheckOrderCount(id) {

			var duration = document.getElementById(id);
			var val = duration.value;

			if (val == '') {
				duration.value = '20';
			}


		}

		function Confirmation(dropdownlist, currentValue, previousValue) {

			var ddl = document.getElementById(dropdownlist);
			var answer = true;
			switch (currentValue) {
				case '[CLEAR MENU ITEM]':
					answer = confirm('Are you sure you want to clear this section?');
					break;
				case '[DELETE MENU ITEM]':
					answer = confirm('Are you sure you want to delete this section?');
					break;
				default:
					break;
			}

			if (answer == false) {
				ddl.value = previousValue;
				return false;
			}
			return true;
		}

		_resizeGrid = '<%= grdLayouts.ClientID %>';
		_resizeGridOffset = 125;

		_resizeGrid2 = '<%= grdSections.ClientID %>';
		_resizeGridOffset2 = 125;
	</script>

</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">

	<asp:ObjectDataSource ID="DayPartsDataSource" runat="server" SelectMethod="GetDayPartsList"
		TypeName="NEXTEP.Gateway.Common.API.Collections.DayPartsXml" EnableViewState="True">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedDayPartsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:Panel ID="pnlList" runat="server" Visible="False">
		<telerik:RadGrid ID="grdLayouts" runat="server" ShowStatusBar="true"
			AutoGenerateColumns="False" AllowSorting="False" AllowMultiRowSelection="False"
			OnDetailTableDataBind="grdLayouts_DetailTableDataBind"
			OnNeedDataSource="grdLayouts_NeedDataSource" EnableEmbeddedSkins="false" Skin="NEXTEP" OnItemCommand="grdLayouts_ItemCommand"
			OnDataBound="grdLayouts_DataBound"
			OnRowDrop="grdLayouts_OnRowDrop">

			<ClientSettings AllowRowsDragDrop="true">
				<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
				<Scrolling AllowScroll="True" UseStaticHeaders="False" SaveScrollPosition="True" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>

			<MasterTableView DataKeyNames="pcid" GroupsDefaultExpanded="true" HierarchyDefaultExpanded="true">
				<DetailTables>
					<telerik:GridTableView DataKeyNames="Index" Name="Layouts" Width="100%">
						<Columns>
							<telerik:GridDragDropColumn HeaderStyle-Width="16px" />

							<telerik:GridBoundColumn HeaderText="Content" DataField="id">
							</telerik:GridBoundColumn>

							<telerik:GridBoundColumn HeaderText="Daypart" DataField="daypart">
							</telerik:GridBoundColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:LinkButton ID="lnkEditLayout" runat="server" Text='Edit Content' CommandName="EditLayout" PostBackUrl="~/web/MenuManagement/DDMD.aspx?" CausesValidation="false" CommandArgument='<%# Eval("Index")%>' ForeColor="#1b3e91" />
								</ItemTemplate>
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:LinkButton ID="lnkLayoutSectionEdit" runat="server" CausesValidation="false" Text='Edit Sections' PostBackUrl="~/web/MenuManagement/DDMD.aspx?" CommandName="EditSections" CommandArgument='<%# Eval("Index")%>' ForeColor="#1b3e91" />
								</ItemTemplate>
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:ImageButton ID="btnRemoveLayout" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" CommandName="RemoveLayout" CommandArgument='<%# Eval("Index")%>' ToolTip="Remove Layout" OnClientClick="return confirm('Are you sure you want to delete this menu?');" />
								</ItemTemplate>
							</telerik:GridTemplateColumn>
						</Columns>
					</telerik:GridTableView>
				</DetailTables>
				<Columns>
					<telerik:GridBoundColumn HeaderText="Screen"
						DataField="pcid">
						<HeaderStyle HorizontalAlign="Left" />
						<ItemStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:LinkButton ID="lnkPreview" runat="server" CausesValidation="false" Text='Preview' CommandName="PreviewDDMD" PostBackUrl="~/web/MenuManagement/DDMD.aspx?" CommandArgument='<%# Eval("pcid")%>' ForeColor="#1b3e91" />
						</ItemTemplate>
						<ItemStyle HorizontalAlign="Right" />
					</telerik:GridTemplateColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>

		<div class="editorfooter clearfix">
			<div class="fl">
				<asp:Button ID="btnAddLayout" runat="server" Text="Add Content" OnClick="btnAddLayout_Click" />
			</div>

			<div class="fr">
					<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return confirm('Save changes and return to the main menu?');" />
					&nbsp;
					<asp:Button ID="btnPublish" runat="server" Text="Publish" OnClick="btnPublish_Click" OnClientClick="return confirm('Save and publish changes?');" />
					&nbsp;
					<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" OnClientClick="return confirm('Cancel changes and return to the main menu without saving?');" />
			</div>
		</div>

	</asp:Panel>

	<asp:Panel ID="pnlSectionList" runat="server" Visible="False">
		<div class="editorTitle">
			<asp:Label ID="lblSectionListHeader" runat="server" Text="" CssClass="editorTitleText"></asp:Label>
		</div>

		<div class="editor">
			<telerik:RadGrid ID="grdSections" runat="server" ShowStatusBar="true"
				AutoGenerateColumns="False" AllowSorting="False" AllowMultiRowSelection="False"
				OnNeedDataSource="grdSections_NeedDataSource"
				EnableEmbeddedSkins="false" Skin="NEXTEP" OnItemCommand="grdSections_ItemCommand"
				OnDataBound="grdSections_DataBound"
				OnRowDrop="grdSections_OnRowDrop" OnPreRender="grdSections_PreRender">

				<ClientSettings AllowRowsDragDrop="true">
					<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					<Scrolling AllowScroll="True" UseStaticHeaders="False" SaveScrollPosition="True" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>

				<MasterTableView DataKeyNames="id">
					<Columns>
						<telerik:GridDragDropColumn HeaderStyle-Width="16px" />

						<telerik:GridBoundColumn HeaderText="Section"
							DataField="id">
							<ItemStyle HorizontalAlign="Center" Width="75px" />
							<HeaderStyle HorizontalAlign="Center" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn HeaderText="Section Type">
							<ItemTemplate>
								<asp:DropDownList Width="150" ID="ddlSectionType" CssClass="dataText" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSectionType_SelectedIndexChanged">
									<asp:ListItem Text="" Value="" />
									<asp:ListItem Text="MENU" Value="MENUBOARD" />
									<asp:ListItem Text="OSM" Value="OSM" />
									<asp:ListItem Text="PLAYLIST" Value="PLAYLIST" />
								</asp:DropDownList>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Left" Width="150px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>
						<telerik:GridTemplateColumn HeaderText="">
							<ItemTemplate>
								<asp:Label runat="server" ID="lblText" CssClass="dataText"></asp:Label>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Left" Width="250px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>
						<telerik:GridTemplateColumn HeaderText="">
							<ItemTemplate>
								<asp:LinkButton ID="lnkSectionEdit" runat="server" CausesValidation="False"
									CommandName="EditSection"
									Text='Edit Section' CommandArgument='<%# Eval("id")%>'></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" Width="100px" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>
		<div class="editorfooter clearfix">
			<div class="fl">
				<asp:Button ID="btnSectionPrevious" runat="server" Text="Prev" EnableViewState="False" OnClick="btnMenuPrev_Click" />
				&nbsp;
				<asp:Button ID="btnSectionNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnMenuNext_Click" />
				&nbsp;
				<asp:Label ID="lblPlaylistSectionPage" runat="server" Text="X of Y" CssClass="labelPagerText" />
			</div>

			<div class="fr">
				<asp:Button ID="btnSectionOK" runat="server" Text="OK" OnClick="btnSectionOK_Click" />
				&nbsp;
				<asp:Button ID="btnSectionCancel" runat="server" Text="Cancel" OnClick="btnSectionCancel_Click" />
			</div>
		</div>

	</asp:Panel>

	<asp:Panel ID="pnlOSMEditor" runat="server" Visible="False">
		<div class="editorContainer" style="width: 600px">

			<div class="editorTitle">
				<asp:Label ID="Label2" runat="server" Text="OSM DETAIL" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<div>
					<asp:Label ID="Label7" runat="server" Text="Template:" CssClass="labelText"></asp:Label>
					&nbsp;
					<asp:DropDownList ID="ddlOSMTemplate" runat="server" CssClass="dataText" Columns="64" />
				</div>

				<div>
					<asp:Label ID="Label9" runat="server" Text="Order Count:" CssClass="labelText"></asp:Label>
					&nbsp;
					<asp:TextBox ID="txtOrderCount" runat="server" CssClass="dataText" Columns="64" Width="50" />
				</div>
			</div>


			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnOSMSectionPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnSectionPrev_Click" />
					&nbsp;
					<asp:Button ID="btnOSMSectionNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnSectionNext_Click" />
					&nbsp;
					<asp:Label ID="lblOSMSectionPageInfo" runat="server" Text="X of Y" CssClass="labelPagerText" />
				</div>

				<div class="fr">
					<asp:Button ID="btnOSMSectionOK" runat="server" Text="OK" OnClick="btnOK_Click" />
					&nbsp;
					<asp:Button ID="btnOSMSectionCancel" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
				</div>
			</div>

		</div>
	</asp:Panel>

	<asp:Panel ID="pnlMenuBoardEditor" runat="server" Visible="False">

		<div class="editorContainer" style="width: 600px;">
			<div class="editorTitle">
				<asp:Label ID="lblTitle" runat="server" Text="MENU BOARD DETAIL" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<asp:Label ID="lblHeader" runat="server" Text="Menu:" CssClass="labelText"></asp:Label>
				&nbsp;
				<asp:DropDownList Width="250" ID="ddlStartMenu" CssClass="dataText" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStartMenu_SelectedIndexChanged" />
			</div>
	
			<div class="clearfix editor">
				<div class="fl">
					<asp:Button ID="btnMenuboardSectionPrev" runat="server" Text="Prev" Width="60px" EnableViewState="False" OnClick="btnSectionPrev_Click" />
					&nbsp;
					<asp:Button ID="btnMenuboardSectionNext" runat="server" Text="Next" Width="60px" EnableViewState="False" OnClick="btnSectionNext_Click" />
					&nbsp;
					<asp:Label ID="lblMenuboardSectionPageInfo" runat="server" Text="X of Y" CssClass="labelPagerText" />
				</div>

				<div class="fr">
					<asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" Width="60px" />
					&nbsp;
					<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" Width="60px" OnClientClick="return confirm('Continue without saving?');" />
				</div>
			</div>

		</div>

	</asp:Panel>

	<asp:Panel ID="pnlAdEditor" runat="server" Visible="False">
		<div class="editorContainer" style="text-align: left">
			<div class="editorTitle">
				<asp:Label ID="lblAdTitle" runat="server" CssClass="editorTitleText" Text="PLAYLIST DETAIL"></asp:Label>
			</div>

			<div class="editor">
				<table>
					<tr>
						<td style="width: 80px" align="left" valign="top">
							<asp:Label ID="lblAvailableMedia" runat="server" CssClass="labelText" Text="Available Media:"></asp:Label>
						</td>
						<td style="width: 42px" align="left" valign="top"></td>
						<td style="width: 100px" align="left" valign="top">
							<asp:Label ID="lblPlayList" runat="server" CssClass="labelText" Text="Playlist:"></asp:Label>
						</td>

					</tr>
					<tr>
						<td style="width: 104px" align="left" valign="top">
							<asp:ListBox ID="AvailableMedia" runat="Server" CssClass="dataText" Height="200px" Width="200px" SelectionMode="Multiple" />
						</td>
						<td style="width: 42px" align="center" valign="middle">
							<table id="Buttons" runat="Server" width="100">
								<tr>
									<td align="center" valign="top">
										<asp:Button ID="moveallright" runat="Server" Text=">>" Width="60px" OnClick="moveallright_Click" />
									</td>
								</tr>
								<tr>
									<td align="center" valign="top">
										<asp:Button ID="moveoneright" runat="Server" Text=">" Width="60px" OnClick="moveoneright_Click" />
									</td>
								</tr>
								<tr>
									<td align="center" valign="top">
										<asp:Button ID="moveoneleft" runat="Server" Text=" <" Width="60px" OnClick="moveoneleft_Click" />
									</td>
								</tr>
								<tr>
									<td align="center" valign="top">
										<asp:Button ID="moveallleft" runat="Server" Text=" <<" Width="60px" OnClick="moveallleft_Click" />
									</td>
								</tr>
							</table>
						</td>
						<td style="width: 100px" align="left" valign="top">
							<asp:ListBox ID="lbPlaylist" runat="Server" CssClass="dataText" Height="200px" Width="200px" AutoPostBack="true" OnSelectedIndexChanged="lbPlayList_SelectedIndexChanged" SelectionMode="Single" />
						</td>
					</tr>
					<tr>
						<td colspan="3" style="padding-top: 10px; padding-bottom: 10px">
							<table cellpadding="0" cellspacing="0">
								<tr>
									<td style="text-align: left" valign="top">
										<asp:Label ID="imageDuration" runat="server" Text="Image Duration (sec):" CssClass="labelText" />
									</td>
									<td style="text-align: left">
										<asp:TextBox ID="txtDuration" runat="server" Text="" MaxLength="5" CssClass="dataText" Width="60px" />
									</td>
								</tr>
								<tr>
									<td style="text-align: left">
										<asp:Label ID="Label4" runat="server" Text="Transition Effect:" CssClass="labelText" />
									</td>
									<td style="text-align: left">
										<asp:DropDownList ID="ddlTransition" runat="server">
											<asp:ListItem Text="None" Value="none"></asp:ListItem>
											<asp:ListItem Text="Fade" Value="fade"></asp:ListItem>
											<asp:ListItem Text="Slide Top to Bottom" Value="slidettb"></asp:ListItem>
											<asp:ListItem Text="Slide Left to Right" Value="slideltr"></asp:ListItem>
											<asp:ListItem Text="Slide Right to Left" Value="slidertl"></asp:ListItem>
											<asp:ListItem Text="Zoom Out" Value="zoomout"></asp:ListItem>
										</asp:DropDownList>
									</td>
								</tr>
								<tr>
									<td style="text-align: left">
										<asp:Label ID="Label1" runat="server" Text="Background:" CssClass="labelText" />
									</td>
									<td style="text-align: left">
										<asp:DropDownList ID="ddlPlaylistBackground" runat="server">
										</asp:DropDownList>
									</td>
								</tr>
								<tr>
									<td style="text-align: left">
										<asp:Label ID="Label5" runat="server" Text="Track Impressions:" CssClass="labelText" />
									</td>
									<td style="text-align: left; width: 200px">
										<asp:CheckBox ID="chktrackimpressions" runat="server" Text="" CssClass="labelText" />
									</td>
								</tr>
								<tr>
									<td style="text-align: left" valign="center">
										<asp:Label ID="lblFeed" runat="server" Text="Feed:" CssClass="labelText" Visible="false" />
									</td>
									<td style="text-align: left; width: 300px">
										<asp:TextBox ID="txtFeedValue" runat="server" Text="" MaxLength="50" CssClass="dataText" Width="160px" Visible="false" />
										<asp:Label ID="lblFeedExample" runat="server" Text="Example:" CssClass="labelText" Visible="false" valign="center" />
									</td>
								</tr>
							</table>
						</td>
					</tr>
				</table>
			</div>

			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnPlaylistSectionPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnSectionPrev_Click" />
					&nbsp;
					<asp:Button ID="btnPlaylistSectionNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnSectionNext_Click" />
					&nbsp;
					<asp:Label ID="lblAdSectionPageInfo" runat="server" Text="X of Y" CssClass="labelPagerText" />
				</div>

				<div class="fr">
					<asp:Button ID="btnAdOK" runat="server" Text="OK" OnClick="btnOK_Click" />
					&nbsp;
					<asp:Button ID="btnAdCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
				</div>
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlCustomerPayment" runat="server" Visible="False">
		<div class="editorContainer" style="width: 600px">
			<div class="editorTitle">
				<asp:Label ID="Label14" runat="server" Text="CUSTOMER PAYMENT" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<asp:Label ID="Label16" runat="server" Text="Payment Asset:" CssClass="labelText"></asp:Label>
				&nbsp;
				<asp:DropDownList ID="ddlCustomerPaymentAsset" runat="server" CssClass="dataText" Columns="64" />
			</div>

			<div class="editorfooter clearfix">
				<div class="fl">
					<asp:Button ID="btnCustomerPaymentSectionPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnSectionPrev_Click" />
					&nbsp;
					<asp:Button ID="btnCustomerPaymentSectionNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnSectionNext_Click" />
					&nbsp;
					<asp:Label ID="lblCustomerPaymentSectionPageInfo" runat="server" Text="X of Y" CssClass="labelPagerText" />
				</div>

				<div class="fr">
					<asp:Button ID="btnCustomerPaymentOK" runat="server" Text="OK" OnClick="btnOK_Click" />
					&nbsp;
					<asp:Button ID="btnCustomerPaymentCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
				</div>
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlCustomerReceipt" runat="server" Visible="False">

		<div class="editorContainer" style="width: 600px">
			<div class="editorTitle">
				<asp:Label ID="Label6" runat="server" Text="CUSTOMER RECEIPT" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<asp:Label ID="Label8" runat="server" Text="Receipt Asset:" CssClass="labelText"></asp:Label>
				&nbsp;
				<asp:DropDownList ID="ddlCustomerReceiptAsset" runat="server" CssClass="dataText" Columns="64" />
			</div>

			<div class="editorfooter clearfix">
				<div class="fl">
					<asp:Button ID="btnCustomerReceiptSectionPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnSectionPrev_Click" />
					&nbsp;
					<asp:Button ID="btnCustomerReceiptSectionNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnSectionNext_Click" />
					&nbsp;
					<asp:Label ID="lblCustomerReceiptSectionPageInfo" runat="server" Text="X of Y" CssClass="labelPagerText" />
				</div>
				<div class="fr">
					<asp:Button ID="btnCustomerReceiptOK" runat="server" Text="OK" OnClick="btnOK_Click" />
					&nbsp;
					<asp:Button ID="btnCustomerReceiptCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
				</div>
			</div>
		</div>

	</asp:Panel>

	<asp:Panel ID="pnlLayoutEditor" runat="server" Visible="False">

		<div class="editorContainer" style="width: 600px;">
			<div class="editorTitle">
				<asp:Label ID="Label3" runat="server" Text="DMD Details" CssClass="editorTitleText"></asp:Label>
			</div>
			<div class="editor">
				<table style="width: 525px">
					<colgroup>
						<col style="width: 100px;" />
						<col style="width: 425px;" />
					</colgroup>
					<tr>
						<td>
							<asp:Label ID="Label12" runat="server" Text="Screen:" CssClass="labelText"></asp:Label>
						</td>
						<td>
							<asp:DropDownList Width="250" ID="ddlPCId" CssClass="dataText" runat="server" AutoPostBack="true" />
						</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="Label10" runat="server" Text="Name:" CssClass="labelText"></asp:Label>
						</td>
						<td>
							<asp:TextBox ID="txtDisplayName" runat="server" CssClass="dataText" Columns="64" Width="150" />
							<asp:RequiredFieldValidator ID="reqName" runat="server" ControlToValidate="txtDisplayName" Text="*" ErrorMessage="Name is required"></asp:RequiredFieldValidator>
						</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="Label11" runat="server" Text="Layout:" CssClass="labelText"></asp:Label>
						</td>
						<td>
							<asp:DropDownList Width="250" ID="ddlLayoutName" CssClass="dataText" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlLayoutName_SelectedIndexChanged" />
						</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="Label13" runat="server" Text="Daypart:" CssClass="labelText"></asp:Label>
						</td>
						<td>
							<asp:DropDownList ID="ddlLayoutDaypart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource"
								DataTextField="name" DataValueField="name" />
						</td>
					</tr>
				</table>
			</div>
			<div class="editorfooter clearfix">
				<div class="fl">
					<asp:Button ID="btnLayoutPrev" runat="server" Text="Prev" Width="60px" EnableViewState="False" OnClick="btnLayoutPrev_Click" />
					&nbsp;
					<asp:Button ID="btnLayoutNext" runat="server" Text="Next" Width="60px" EnableViewState="False" OnClick="btnLayoutNext_Click" />
					&nbsp;
					<asp:Label ID="lblLayoutPageInfo" runat="server" Text="X of Y" CssClass="labelPagerText" />
				</div>

				<div class="fr">
					<asp:Button ID="btnLayoutOK" runat="server" Text="OK" OnClick="btnLayoutOK_Click" />
					&nbsp;
					<asp:Button ID="btnLayoutCancel" runat="server" Text="Cancel" OnClick="btnLayoutCancel_Click" OnClientClick="return confirm('Continue without saving?');" />
				</div>
			</div>
		</div>

	</asp:Panel>

</asp:Content>
