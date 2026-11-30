<%@ Page Title="Whitelist" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Whitelist.aspx.cs" Inherits="NEXTEP.Gateway.Web.WhitelistManagement.Whitelist" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" language="javascript">
		_resizeGrid = '<%= dgRules.ClientID %>';
		_resizeGridOffset = 125;
	</script>
    <style type="text/css">
        .dataText {}
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

	<asp:Panel ID="pnlList" runat="server" Visible="true" DefaultButton="btnSearch" >
		<div class="pageToolbar">
			<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Name/Code:"/>&nbsp;
			<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />&nbsp;
			<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click" CausesValidation="false"/>&nbsp;
		</div>

		<div class="editor">
	
			<asp:ObjectDataSource ID="WhitelistDataSource" runat="server" SelectMethod="GetWhitelistRules"
				TypeName="NEXTEP.Gateway.Common.API.WhitelistRule" MaximumRowsParameterName="" StartRowIndexParameterName="">
				<SelectParameters>
					<asp:ControlParameter Name="searchString" ControlID="txtSearch" DbType="String" PropertyName="Text" ConvertEmptyStringToNull="true" />
                    <asp:Parameter Name="getAll" DbType="Boolean" DefaultValue="false" />
				</SelectParameters>
			</asp:ObjectDataSource>

			<telerik:RadGrid runat="server" ID="dgRules" 
				DataSourceID="WhitelistDataSource" 
				OnPreRender="dgRules_PreRender" 
				OnItemCommand="dgRules_ItemCommand" 
				OnSortCommand="dgRules_SortCommand"
                OnItemDataBound="dgRules_ItemDataBound">
				<ClientSettings>
					<Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="500px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView NoMasterRecordsText="No Whitelist Rules Found!">
					<Columns>
						<telerik:GridTemplateColumn HeaderText="Rule Url" SortExpression="RuleUrl" UniqueName="RuleUrl">
							<ItemTemplate>
								<asp:LinkButton ID="lnkSelect" runat="server" CausesValidation="false" CommandName="ShowRule" 
									Text='<%# Eval("RuleUrl") %>' CommandArgument='<%# Eval("RuleId")%>'></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Left" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="RuleIp" HeaderText="Rule IP" SortExpression="RuleIp">
							<ItemStyle HorizontalAlign="Left" Width="910px" />
							<HeaderStyle HorizontalAlign="Left" Width="910px" />
						</telerik:GridBoundColumn>

                        
						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:ImageButton ID="lnkDelete" runat="server" Visible="<%# !IsReadOnly %>" CausesValidation="false" CommandName="DeleteRule"
										OnClientClick="return confirm('Are you sure you want to remove this Whitelist Rule?');"
									AlternateText='Delete' CommandArgument='<%# Eval("RuleId")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Right" Width="75px" />
							<HeaderStyle HorizontalAlign="Right"  Width="75px" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>

		<div class="editorfooter">
			<asp:Button id="btnAddRule" runat="server"  Text="Add Whitelist Rule" OnClick="btnAddRule_Click"  CausesValidation="false"/>
            <asp:Button id="btnPublish" runat="server"  Text="Force Publish" OnClick="btnPublish_Click"  CausesValidation="false"/>
		</div>
	</asp:Panel>


	<asp:Panel ID="pnlEdit" runat="server" Visible="false" CssClass="containerArea">
		<div  class="editorContainer" style="width: 100%;" >
			<div class="editorTitle" >
				<asp:Label ID="lblTitle" runat="server" Text="Add/Edit Whitelist Rule" CssClass="editorTitleText"></asp:Label>
			</div>

			<div>
				<asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList"  CssClass="dataText Red" />
			</div>

			<div class="editor">
					<table   >
						<tr>
							<td>
								<asp:Label ID="lblRoleUrl" runat="server" Text="URL" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtRoleUrl" runat="server" CssClass="dataText" MaxLength="512" Columns="34"></asp:TextBox>
								</td>
						</tr>
						<tr>
							<td>
								IP</td>
							<td>
								<asp:TextBox ID="txtRoleIP" runat="server" CssClass="dataText" MaxLength="512" Columns="12" Width="404px"></asp:TextBox>
								</td>
						</tr>
					</table>
			</div>

			<div class="clearfix editorfooter">
				<div class="fr" id="tdEditButtons" runat="server">
					<asp:Button ID="btnSaveRule" runat="server" Text="OK"  OnClick="btnSaveRule_Click"></asp:Button>
					&nbsp;
					<asp:Button ID="btnCancelRule" runat="server" Text="Cancel" OnClick="btnCancelRule_Click" CausesValidation="False"></asp:Button>
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Content>
