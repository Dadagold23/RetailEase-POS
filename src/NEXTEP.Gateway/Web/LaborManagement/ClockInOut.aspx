<%@ Page Title="Time Entry" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ClockInOut.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.ClockInOut" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

    <script type="text/javascript">
        function OnValueChanged(sender, args) {
            var startHidden = document.getElementById("<%=timeEntryStart.ClientID %>");
            var endHidden = document.getElementById("<%=timeEntryEnd.ClientID %>");
            var startDate = document.getElementById(startHidden.value);
            var endDate = document.getElementById(endHidden.value);
        }
    </script>
    <!--endDate.set_selectedDate(startDate.value);  not working, but so close...-->

	<table class="pageToolbar" style="width:100%">
		<tr>
			<td>
				<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Employee:" />
				&nbsp;
				<asp:DropDownList ID="ddlEmployee" runat="server" AutoPostBack="true" 
					DataTextField="employeeName" DataValueField="EmployeeId" 
					onselectedindexchanged="ddlEmployee_SelectedIndexChanged" ></asp:DropDownList>
				&nbsp;
				<asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Start Date:" />
				&nbsp;
				<telerik:RadDatePicker ID="txtStart" runat="server" style="display:inline-block;"></telerik:RadDatePicker>
				<asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtStart" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
				<asp:CompareValidator ID="validStartDate2" runat="server" ControlToValidate="txtStart" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
				<ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate1" runat="server" TargetControlID="validStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				<ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate2" runat="server" TargetControlID="validStartDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				&nbsp;
				<asp:Label ID="lblEndDate" runat="server" CssClass="labelText" Text="End Date:" />
				&nbsp;
				<telerik:RadDatePicker ID="txtEnd" runat="server" style="display:inline-block;" ></telerik:RadDatePicker>
				<asp:RequiredFieldValidator ID="validEndDate1" runat="server" ControlToValidate="txtEnd" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
				<asp:CompareValidator ID="validEndDate2" runat="server" ControlToValidate="txtEnd" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
				<asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStart" ControlToValidate="txtEnd" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual" Type="Date">*</asp:CompareValidator>
				<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate1" runat="server" TargetControlID="validEndDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate2" runat="server" TargetControlID="validEndDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate3" runat="server" TargetControlID="validEndDate3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				&nbsp;
				<asp:Button id="btnSearch" runat="server"  
				Text="Search" CausesValidation="false" onclick="btnSearch_Click"/>
			</td>
		</tr>
	</table>

    <asp:HiddenField ID="timeEntryStart" runat="server" /> 
    <asp:HiddenField ID="timeEntryEnd" runat="server" /> 
    
    <telerik:RadGrid ID="grdTimeEntry" runat="server" 
		Width="100%" AllowPaging="true" AllowSorting="false" 
		OnNeedDataSource="grdTimeEntry_NeedDataSource"
		OnDeleteCommand="grdTimeEntry_DeleteCommand"
		OnInsertCommand="grdTimeEntry_InsertCommand" 
		OnUpdateCommand="grdTimeEntry_UpdateCommand" 
		OnCancelCommand="grdTimeEntry_CancelCommand"
		PageSize="15"
		GridLines="Horizontal" 
		EnableEmbeddedSkins="false" 
		AllowFilteringByColumn="false" 
		Skin="NEXTEP" onitemcommand="grdTimeEntry_ItemCommand" 
        OnItemCreated="grdTimeEntry_ItemCreated"
        >
									
		<MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
			AutoGenerateColumns="false" DataKeyNames="ClockInId" BorderStyle="None"
			InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
			<Columns>
				<telerik:GridBoundColumn DataField="ClockInId" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="EmployeeId" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="EmployeeName" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="125px" HeaderText="Employee" UniqueName="EmployeeName" />
											

				<telerik:GridBoundColumn DataField="ClockInTime" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="150px" HeaderText="Clock In" UniqueName="ClockInTime"
						DataFormatString="{0:MM/dd/yyyy hh:mm tt}"  />
																						
				<telerik:GridBoundColumn DataField="ClockOutTime" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="150px" HeaderText="Clock Out" UniqueName="ClockOutTime"
					DataFormatString="{0:MM/dd/yyyy hh:mm tt}" />
											
											
				<telerik:GridBoundColumn DataField="HoursWorked" AllowSorting="true" ItemStyle-HorizontalAlign="Right"
					ItemStyle-Width="100px" HeaderText="Hours"  UniqueName="HoursWorked"
					HeaderStyle-HorizontalAlign="Right"
					DataFormatString="{0:###,###.00}" >
												
					</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="PositionName" AllowSorting="true" ItemStyle-HorizontalAlign="Right"
					ItemStyle-Width="100px" HeaderText="Position"  UniqueName="Position"
					HeaderStyle-HorizontalAlign="Right" >
												
					</telerik:GridBoundColumn>
											
				<telerik:GridBoundColumn DataField="ClockInManagertName" AllowSorting="true" Visible="false" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="125px" HeaderText="Clocked In By" UniqueName="ClockInManagertName" />
											
				<telerik:GridBoundColumn DataField="ClockOutManagertName" AllowSorting="true" Visible="false" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="125px" HeaderText="Clocked Out By" UniqueName="ClockOutManagertName" ></telerik:GridBoundColumn>
																						
				<telerik:GridEditCommandColumn Visible='true'  ButtonType="LinkButton" ItemStyle-Width="20px" EditText="Edit" />
											
				<telerik:GridButtonColumn  ItemStyle-Width="20px" ConfirmText="Delete this Time Entry?"
					ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton"  ImageUrl="~/Images/delete.png" CommandName="Delete"
					Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" />
			</Columns>
			<CommandItemSettings AddNewRecordText="Add Time Entry" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"  />

			<EditFormSettings UserControlName="ClockInOutEditForm.ascx" EditFormType="WebUserControl">
				<EditColumn UniqueName="ClockInId">
				</EditColumn>
			</EditFormSettings>
		</MasterTableView>
	</telerik:RadGrid>
</asp:Content>
