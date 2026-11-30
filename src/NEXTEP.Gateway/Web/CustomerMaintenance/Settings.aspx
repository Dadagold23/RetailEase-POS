<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Settings" Title="Settings" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	 <script type="text/javascript">
	 	_resizeGrid = '<%= dgsettings2.ClientID %>';
	 	_resizeGridOffset = 50;
	</script>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<asp:Panel ID="pnlList" runat="server" Visible="false">
		<div class="pageToolbar" id="searchCriteria">
			<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>&nbsp;
			<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />&nbsp;
			<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click"/>
			<input id="HiddenBox" type="text" style="visibility:hidden; width: 1px" />
		</div>

		<asp:SqlDataSource ID="SettingsDataSource" runat="server" SelectCommand="SELECT [ModuleId], [CompanyId], [Name], [Setting], CAST(ISNULL([CanBeDeleted],1) as int) [CanBeDeleted] FROM [Modules] ORDER BY [Name]" OnSelecting="SettingsDataSource_Selecting">
		</asp:SqlDataSource>

		<telerik:RadGrid ID="dgsettings2" runat="server" DataSourceID="SettingsDataSource" OnItemCommand="dgsettings2_ItemCommand">
			<ClientSettings>
				<Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />
		    </ClientSettings>
			<MasterTableView DataKeyNames="ModuleId" NoMasterRecordsText="No Settings Found!">
				<Columns>
					<telerik:GridTemplateColumn DataField="Name" HeaderText="Name" SortExpression="Name" >
						<ItemTemplate>
							<asp:LinkButton ID="lnkModuleEdit" runat="server" CausesValidation="false" CommandName="EditSetting"
								Text='<%# Eval("Name") %>' CommandArgument='<%# Eval("ModuleId") %>'></asp:LinkButton>
						</ItemTemplate>
						<ItemStyle HorizontalAlign="Left" Width="130px" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>

					<telerik:GridTemplateColumn  HeaderText="Setting" >
						<ItemStyle HorizontalAlign="Left" Width="400px" />
						<HeaderStyle HorizontalAlign="Left" />
						<ItemTemplate>
							<%# GetModuleDescription(Eval("Name"), Eval("Setting"))%>
						</ItemTemplate>
					</telerik:GridTemplateColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:ImageButton ID="lnkModuleDelete" Visible='<%# DeleteButtonVisible(Eval("CanBeDeleted")) && !IsReadOnly %>' runat="server" CausesValidation="false" CommandName="DeleteSetting"
								AlternateText="Delete" OnClientClick='return confirm("Are you sure you want to delete this module?");' CommandArgument='<%# Eval("ModuleId") %>'  ImageUrl="~/Images/delete.png"></asp:ImageButton>
						</ItemTemplate>
						<ItemStyle HorizontalAlign="Right" Width="40px" />
					</telerik:GridTemplateColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>

		<div class="editorfooter">
			<asp:Button id="btnAddSetting" runat="server" Text="Add New Setting" OnClick="btnAddSetting_Click"/>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" Visible="false">
		<div class="containerArea">
			<div class="editorContainer" style="width:100%">
				<div class="editorTitle"><asp:Label ID="lblTitle" runat="server" Text="Add New Setting" CssClass="editorTitleText"></asp:Label></div>

				<div>
					<asp:Label ID="lblError" runat="server" CssClass="labelText" Text="&nbsp;"></asp:Label>
				</div>

				<div class="editor">
					<div>
						<asp:Label id="lblName" runat="server" Text="Name:" CssClass="labelText"></asp:Label>
						&nbsp;
						<asp:DropDownList ID="ddlModule" runat="server" AutoPostBack="true" CausesValidation="false" OnSelectedIndexChanged="ddlModule_SelectedIndexChanged">
							<asp:ListItem Text="" Value=""></asp:ListItem>
							<asp:ListItem Text="DatabaseType" Value="DatabaseType"></asp:ListItem>
                            <asp:ListItem Text="Required Attributes" Value="RequiredAttributes"></asp:ListItem>
							<asp:ListItem Text="TransactionDatabase" Value="TransactionDatabase"></asp:ListItem>
							<asp:ListItem Text="ThresholdMSRFailRate" Value="ThresholdMSRFailRate"></asp:ListItem>
							<asp:ListItem Text="ThresholdMSRSwipes" Value="ThresholdMSRSwipes"></asp:ListItem>
							<asp:ListItem Text="PricePrecision" Value="PricePrecision"></asp:ListItem>
							<asp:ListItem Text="ReportTime" Value="ReportTime"></asp:ListItem>
							<asp:ListItem Text="PrepopulateReconcileInventory" Value="PrepopulateReconcileInventory"></asp:ListItem>
							<asp:ListItem Text="ReportDatabase" Value="ReportDatabase"></asp:ListItem>
							<asp:ListItem Text="ReportingOnTenderDateStart" Value="ReportingOnTenderDateStart"></asp:ListItem>
							<asp:ListItem Text="AllowLocationItemAdds (true/false)" Value="AllowLocationItemAdds"></asp:ListItem>
                            <asp:ListItem Text="MaintenanceExempt (true/false)" Value="MaintenanceExempt"></asp:ListItem>
                            <%--<asp:ListItem Text="FacialRecognition (true/false)" Value="FacialRecognition"></asp:ListItem>--%>
                            <asp:ListItem Text="Is myMenus Migrated to Customer DB?(true/false)" Value="IsMyMenusMigrated"></asp:ListItem>
                            <asp:ListItem Text="CtuitCompanyID" Value="CtuitCompanyID"></asp:ListItem>
                            <asp:ListItem Text="Enforce Numeric POSIDs?(true/false)" Value="NumericPosid"></asp:ListItem>
                            <asp:ListItem Text="Fixed Employee Number Length" Value="EmployeeNumberLength"></asp:ListItem>
                            <asp:ListItem Text="Future Archive Email Override (true/false)" Value="FutureArchiveEmailOverride"></asp:ListItem>
						</asp:DropDownList>
						&nbsp;
						<asp:RequiredFieldValidator ID="rfModule" runat="server" ControlToValidate="ddlModule" InitialValue="" ValidationGroup="grpModule">*</asp:RequiredFieldValidator>
					</div>
					<div>
						<asp:Label id="lblSetting" runat="server" Text="Setting:" CssClass="labelText"></asp:Label>
						&nbsp;
						<asp:DropDownList Visible="false" ID="ddlDatabaseType" runat="server">
							<asp:ListItem Text="Self Order" Value="0"></asp:ListItem>
							<asp:ListItem Text="Deli 1-2-3" Value="1"></asp:ListItem>
						</asp:DropDownList>
						<asp:TextBox ID="txtSetting" runat="server" CssClass="dataText" Columns="75"></asp:TextBox>

                        <asp:TextBox ID="txtReportingCutoffDate" runat="server" CssClass="dataText"></asp:TextBox>&nbsp;
                        <asp:Image ID="imgCalendar" visible="true" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/calendar.jpg" />
                        <ajaxToolkit:CalendarExtender ID="ceReportingCutoffDate" enabled="false" runat="server" PopupButtonID="imgCalendar" TargetControlID="txtReportingCutoffDate" Format="yyyy-MM-dd" />
                        <asp:Label id="CutoffDateEditWarning" visible="false" runat="server" Text="&nbsp;&nbsp;&nbsp;* Save may take a while to run due to date reindexing." CssClass="errorText"></asp:Label>

						<asp:RequiredFieldValidator ID="requiredCutoffDate" enabled="false" runat="server" ControlToValidate="txtReportingCutoffDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  yyyy-mm-dd">*</asp:RequiredFieldValidator>
						<asp:CompareValidator ID="validCutoffDate" enabled="false" runat="server" ControlToValidate="txtReportingCutoffDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  yyyy-mm-dd" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCutoffDate" enabled="false" runat="server" TargetControlID="validCutoffDate" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
					</div>
				</div>

				<div class="editorfooter clearfix">
					<div class="fr">
						<asp:Button id="btnSave" runat="server" Text="Save" OnClick="btnSave_Click"></asp:Button>
						&nbsp;
						<asp:Button id="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CausesValidation="False"></asp:Button>
					</div>
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Content>
