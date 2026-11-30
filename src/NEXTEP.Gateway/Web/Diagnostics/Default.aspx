<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.Diagnostics.Default" Title="Diagnostics" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">
<script type="text/javascript" language="javascript">
	_resizeGrid = '<%= grdDiag.ClientID %>';
	_resizeGridOffset = 80;
</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

	<div class="pageToolbar">
		<asp:Label ID="lblStartDate" runat="server" Text="Start Date:" CssClass="toolbarText" />

		<asp:TextBox ID="txtStartDate" runat="server" CssClass="dataText" Width="69px"></asp:TextBox>

		<asp:Image ID="imgStartDate" runat="server" ImageUrl="~/Images/calendar.jpg" />&nbsp;<ajaxToolkit:CalendarExtender ID="ceStartDate" runat="server" PopupButtonID="imgStartDate" TargetControlID="txtStartDate"/>
					   
			<asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtStartDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" />
						
		<asp:CompareValidator ID="validStartDate2" runat="server" ControlToValidate="txtStartDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date" />
					   
			<asp:CompareValidator ID="validStartDate3" runat="server" ControlToValidate="txtStartDate"
			Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is less then or equal to today's date."
			Operator="LessThanEqual" Type="Date" ValueToCompare="1/1/2007"/>
					   
			<ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate1" runat="server" TargetControlID="validStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						
		<ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate2" runat="server" TargetControlID="validStartDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						
		<ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate3" runat="server" TargetControlID="validStartDate3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						
		<asp:Label ID="lblEndDate" runat="server" Text="End Date:" CssClass="toolbarText" />
						
		<asp:TextBox ID="txtEndDate" runat="server" CssClass="dataText" Width="69px"></asp:TextBox>
					   
			<asp:Image ID="imgEndDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
						
		<ajaxToolkit:CalendarExtender ID="ceEndDate" runat="server" PopupButtonID="imgEndDate" TargetControlID="txtEndDate" />
						
		<asp:RequiredFieldValidator ID="validEndDate1" runat="server" ControlToValidate="txtEndDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy"></asp:RequiredFieldValidator>
					   
			<asp:CompareValidator ID="validEndDate2" runat="server" ControlToValidate="txtEndDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date"></asp:CompareValidator>
						
		<asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStartDate" ControlToValidate="txtEndDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual" Type="Date"></asp:CompareValidator>
						
		<asp:CompareValidator ID="validEndDate4" runat="server" ControlToValidate="txtEndDate"
			Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is less then or equal to today's date."
			Operator="LessThanEqual" Type="Date" ValueToCompare="1/1/2007"></asp:CompareValidator>
						
		<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate1" runat="server" TargetControlID="validEndDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						
		<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate2" runat="server" TargetControlID="validEndDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						
		<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate3" runat="server" TargetControlID="validEndDate3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						
		<ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate4" runat="server" TargetControlID="validEndDate4" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						
		<asp:Button id="btnSelect" runat="server" Text="Search" OnClick="btnSelect_Click"></asp:Button>
	</div>

	<div class="editor">
		<telerik:RadGrid ID="grdDiag" runat="server" OnNeedDataSource="grdDiag_NeedDataSource" PageSize="500" > 
			<ClientSettings AllowRowsDragDrop="false" >
				<Selecting AllowRowSelect="false" EnableDragToSelectRows="false" />
				<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
                <ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView AutoGenerateColumns="False" TableLayout="Fixed"  NoMasterRecordsText="No Event Data Found!">
					<Columns>
                        <telerik:GridBoundColumn  DataField="PCId" HeaderText="Device" SortExpression="PCId" />
                        <telerik:GridBoundColumn  DataField="TotalAlerts" HeaderText="Total Alerts" />
						<telerik:GridBoundColumn  DataField="EventDate" HeaderText="Last Occurence" SortExpression="EventDate" DataFormatString="{0:MM/dd/yyyy hh:mm tt}" HtmlEncode="False" />
                        <telerik:GridTemplateColumn  HeaderText="Show / Hide Detail">
							<ItemTemplate>
                                <asp:ImageButton runat="server" UniqueName="ShowDetail" CssClass="DiagnosticPlus"  CommandName="Edit" ImageUrl="../../Images/p.gif" ToolTip="Show Detail" />
                                <asp:ImageButton runat="server" UniqueName="HideDetail" CssClass="DiagnosticMinus" CommandName="Cancel"  ImageUrl="../../Images/m.gif" ToolTip="Hide Detail" />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
					</Columns>
					<EditFormSettings UserControlName="DeviceAlertsDetail.ascx" EditFormType="WebUserControl" />
			</MasterTableView>
		</telerik:RadGrid>
	</div>
</asp:Content>			