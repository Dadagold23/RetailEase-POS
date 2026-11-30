<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="LogBook.aspx.cs" Inherits="NEXTEP.Gateway.Web.LocationMaintenance.Default" Title="Log Book" %>

<asp:Content ID="header" runat="server" ContentPlaceHolderID="head">
	<link href="../SystemManagement/NSM/css/anytime.5.0.5.css" rel="stylesheet">
	<!-- AnyTime is used for now for the time picker both here and system management. -->
	<link href="../SystemManagement/NSM/css/shared.css" rel="stylesheet">
	<link href="../../Style/telerik.css" rel="stylesheet" />
	<link href="../../Style/site2015.css?2017" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	<telerik:RadGrid ID="logbookGrid" runat="server" OnItemDataBound="logbookGrid_ItemDataBound" OnNeedDataSource="logbookGrid_NeedDataSource" OnItemCommand="logbookGrid_ItemCommand" 
            AllowSorting="True" AutoGenerateColumns="False" GroupPanelPosition="Top" EnableEmbeddedSkins="False" Culture="en-US" ImagesPath="~/images" 
            RenderMode="Lightweight" ViewStateMode="Enabled" Skin="NEXTEP" GridLines="Horizontal"
            OnDeleteCommand="logbookGrid_DeleteCommand" OnInsertCommand="logbookGrid_InsertCommand"
            OnUpdateCommand="logbookGrid_UpdateCommand" OnCancelCommand="logbookGrid_CancelCommand">
		<ClientSettings>
			<Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" />
			<ClientEvents OnGridCreated="SetGridSize" />
			<Resizing AllowColumnResize="True" />
		</ClientSettings>
		<GroupPanel Height="60"></GroupPanel>
		<CommandItemStyle CssClass="rgCommandRow" />
		<MasterTableView CommandItemDisplay="Bottom" EditMode="EditForms">
            <EditFormSettings UserControlName="LogBookEditForm.ascx" EditFormType="WebUserControl">
				<EditColumn UniqueName="LogbookEntryID">
				</EditColumn>
			</EditFormSettings>
			<Columns>
				<telerik:GridBoundColumn DataField="LogbookEntryID" ReadOnly="true" HeaderText="LogbookEntryID" SortExpression="LogbookEntryID" Display="False" DataType="System.Int32">
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="LogbookTransactionID" ReadOnly="true" HeaderText="LogbookTransactionID" SortExpression="LogbookTransactionID" Display="False" DataType="System.String">
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="LogbookEntryEmployeeID" ReadOnly="true" HeaderText="Logbook Entry EmployeeID" SortExpression="LogbookEntryEmployeeID" Display="False" DataType="System.String">
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="LogbookEntryNote" HeaderStyle-Width="250px" HeaderText="Note" SortExpression="LogbookEntryNote">
					<ItemStyle HorizontalAlign="Left" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="LastName" ReadOnly="true" HeaderStyle-Width="110px" HeaderText="Last Name" SortExpression="LastName">
					<ItemStyle HorizontalAlign="Left" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="FirstName" ReadOnly="true" HeaderStyle-Width="110px" HeaderText="First Name" SortExpression="FirstName">
					<ItemStyle HorizontalAlign="Left" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="CreatedDate" ReadOnly="true" HeaderStyle-Width="140px" HeaderText="Create Date" SortExpression="CreatedDate" DataType="System.DateTime" DataFormatString="{0:MM/dd/yyyy hh:mm tt}">
					<ItemStyle HorizontalAlign="Left" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="LastUpdated" ReadOnly="true" HeaderStyle-Width="140px" HeaderText="Last Updated" SortExpression="LastUpdated" DataType="System.DateTime" DataFormatString="{0:MM/dd/yyyy hh:mm tt}">
					<ItemStyle HorizontalAlign="Left" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>
				<telerik:GridBoundColumn DataField="Source" ReadOnly="true" HeaderStyle-Width="60px" HeaderText="Source" SortExpression="Source" DataType="System.String">
					<ItemStyle HorizontalAlign="Left" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>
				<telerik:GridTemplateColumn DataField="LogbookSupportNeeded" HeaderStyle-Width="60px" HeaderText="Sent to Support" UniqueName="LogbookSupportNeeded" DataType="System.Boolean" ForceExtractValue="Always">
					<ItemStyle HorizontalAlign="Left" />
					<HeaderStyle HorizontalAlign="Left" />
					<ItemTemplate>
						<asp:CheckBox runat="server" ID="CheckBoxSupportNeeded" Checked='<%# ConvertFlagValtoBool(Eval("LogbookSupportNeeded")) %>' Enabled="false" />
					</ItemTemplate>
					<EditItemTemplate>
						<asp:CheckBox runat="server" ID="CheckBoxSupportNeeded_Editor" Checked='<%# ConvertFlagValtoBool(Eval("LogbookSupportNeeded"))%>' Enabled="true" />
					</EditItemTemplate>
				</telerik:GridTemplateColumn>
                <telerik:GridEditCommandColumn Visible='true'  ButtonType="LinkButton" HeaderStyle-Width="60px" EditText="Edit" />
				<telerik:GridButtonColumn ButtonType="ImageButton" ImageUrl="../../Images/Delete.png" Text="Delete" CommandName="Delete" Display="false" HeaderStyle-Width="70px" />
			</Columns>
            <CommandItemSettings AddNewRecordText="Add New Record" ShowAddNewRecordButton="true" ShowRefreshButton="true" AddNewRecordImageUrl="~/Images/Add.png"  />
		</MasterTableView>

	</telerik:RadGrid>

</asp:Content>
