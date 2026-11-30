<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="AdvancedPublish.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.AdvancedPublish" Title="Advanced Publish" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	<asp:Panel ID="pnlEditor" runat="server" Visible="false">
		<div class="editorContainer">
			<div class="editorTitle">
				<asp:Label ID="lblTitle" runat="server" Text="Publish" CssClass="editorTitleText"></asp:Label>
			</div>
			<div class="editor">
				<asp:Panel ID="pnlAdvanced" runat="server" Visible="true">
					<div>
						<asp:Label ID="Label1" runat="server" Text="Contact NEXTEP Support if you need help with advanced publishing options."
							CssClass="labelText"></asp:Label>&nbsp;
					</div>

					<div>
						<asp:Label ID="lblLocations" runat="server" Text="Locations:" CssClass="labelText"></asp:Label>
						<asp:CheckBox ID="chkSelectAll" runat="server" CssClass="dataText" AutoPostBack="True" Text="Select All" OnCheckedChanged="chkSelectAll_CheckedChanged" />
						<asp:CheckBox ID="chkShowAll" runat="server" AutoPostBack="True" CssClass="dataText" Text="Show All" OnCheckedChanged="chkShowAll_CheckedChanged" />
					</div>

					<telerik:RadGrid ID="rgLocationGroups" runat="server"
						OnSortCommand="rgLocationGroups_SortCommand"
						OnItemDataBound="rgLocationGroups_ItemDataBound"
						OnPageIndexChanged="rgLocationGroups_PageIndexChanged"
						AllowPaging="true" PageSize="100">
						<ClientSettings>
							<Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="300px" />
						</ClientSettings>
						<MasterTableView>
							<Columns>
								<telerik:GridTemplateColumn>
									<ItemTemplate>
										<asp:CheckBox ID="chkSelected" runat="server" CausesValidation="True" />
									</ItemTemplate>
								</telerik:GridTemplateColumn>

								<telerik:GridBoundColumn DataField="Name" HeaderText="Name">
								</telerik:GridBoundColumn>
							</Columns>
						</MasterTableView>
					</telerik:RadGrid>
				</asp:Panel>

			</div>
			<div class="clearfix editorfooter">
				<div class="fr">
					<asp:Button ID="btnOK" runat="server" Text="Ok" OnClick="btnOK_Click" OnClientClick="ShowLoading('Publishing, Please Wait.', 0, this);" />
					&nbsp;
					<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" />
				</div>
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlSuccess" runat="server" Visible="false">
		<div class="editorContainer" style="width: 100%;">
			<div class="editorTitle">
				<asp:Label Width="400" ID="lblSuccessTitle" runat="server" Text="Publish Overview" CssClass="editorTitleText"></asp:Label>
			</div>
			<div class="editor">
				<asp:Label ID="lblMessage" runat="server" Text="The changes you have made will be available:" CssClass="labelText"></asp:Label>
			</div>
			<div class="clearfix editorfooter" style="width: 400px">
				<asp:Button ID="btnContinue" CssClass="fr" runat="server" Text="Continue" OnClick="btnContinue_Click" />
			</div>
		</div>
	</asp:Panel>
</asp:Content>
