<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" 
	CodeBehind="DayParts.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.DayParts" Title="Day Parts" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript" language="javascript">
		_resizeGrid = '<%= dgDayparts2.ClientID %>';
		_resizeGridOffset = 50;
	</script>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<asp:ObjectDataSource ID="DayPartsDataSource" runat="server" SelectMethod="GetDayPartsList"
		TypeName="NEXTEP.Gateway.Common.API.Collections.DayPartsXml">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedDayPartsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:Panel ID="pnlList" runat="server" Visible="false">
			<telerik:RadGrid ID="dgDayparts2" runat="server" DataSourceID="DayPartsDataSource" OnItemCommand="dgDayparts2_ItemCommand" OnPreRender="dgDayparts2_PreRender">
				<ClientSettings>
					<Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="500px" UseStaticHeaders="true" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView DataKeyNames="name" NoMasterRecordsText="No Day Parts Found!">
					<Columns>
						<telerik:GridTemplateColumn DataField="name" HeaderText="Day Part">
							<ItemTemplate>
								<asp:LinkButton ID="lnkDayPartEdit" runat="server" CausesValidation="false" CommandName="EditDayPart" 
									Text='<%# Eval("name")%>' CommandArgument='<%# Eval("name")%>'></asp:LinkButton>
							</ItemTemplate>
						</telerik:GridTemplateColumn>
						<telerik:GridTemplateColumn DataField="start" HeaderText="Start Date">
							<ItemTemplate>
								<asp:Label runat="server" Text='<%# Eval("start")%>'></asp:Label>
							</ItemTemplate>
						</telerik:GridTemplateColumn>
						<telerik:GridTemplateColumn DataField="end" HeaderText="End Date">
							<ItemTemplate>
								<asp:Label runat="server" Text='<%# Eval("end")%>'></asp:Label>
							</ItemTemplate>
						</telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn DataField="id" Visible="false">
                        </telerik:GridTemplateColumn>
						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:ImageButton ID="lnkDayPartDelete" runat="server" CausesValidation="false" CommandName="DeleteDayPart" 
									AlternateText='Remove' CommandArgument='<%# Eval("name")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Right" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
			
			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button id="btnAddDayPart" runat="server"  Text="Add Day Part" OnClick="btnAddDayPart_Click"/>
				</div>

				<div class="fr">
					<asp:Button id="btnPreview" runat="server"  Text="Preview" OnClick="btnPreview_Click"  />
					&nbsp;&nbsp;
					<asp:Button id="btnPublish" runat="server"  Text="Publish" OnClick="btnPublish_Click" OnClientClick="return confirm('Save and publish changes?');"/>
					&nbsp;&nbsp;
					<asp:Button id="btnSave" runat="server"  Text="Save" OnClick="btnSave_Click" OnClientClick="return confirm('Save changes and return to the main menu?')"/>
					&nbsp;&nbsp;
					<asp:Button id="btnCancel" runat="server"  Text="Cancel" OnClick="btnCancel_Click" OnClientClick="return confirm('Cancel changes and return to the main menu without saving?');"/>
				</div>
			</div>
	</asp:Panel>

	<asp:Panel ID="pnlEditor" runat="server" Visible="false" CssClass="containerArea">
		<div class="editorContainer">
			
			<div class="editorTitle">
					<asp:Label ID="lblTitle" runat="server" Text="EDIT DAY PART" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<table>
					<colgroup>
						<col width="125px" />
						<col width="475px" />
					</colgroup>
					<tr>
						<td class="emptySeperator" colspan="2">
							<asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text=""></asp:Label>
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblDayPartName" runat="server" Text="Day Part:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:TextBox ID="txtDayPartName" runat="Server" CssClass="dataText" MaxLength="32" Columns="64"></asp:TextBox>
							<asp:RequiredFieldValidator ID="rfvDayPartName" runat="Server" ControlToValidate="txtDayPartName" Display="None" ErrorMessage="Day Part Name is required." />
							<cc1:ValidatorCalloutExtender ID="vceDayPartName" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="rfvDayPartName" />
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblDayPartStart" runat="server" Text="Start Date:" CssClass="labelText"></asp:Label></td>
						<td>
							<telerik:RadDateTimePicker runat="server" ID="dtpDayPartStart" ShowRowHeaders="false" Width="180px" Calendar-FirstDayOfWeek="Monday" AutoPostBack="false">
								<TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:30:00" Columns="4"/>
							</telerik:RadDateTimePicker>
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblDayPartEnd" runat="server" Text="End Date:" CssClass="labelText"></asp:Label></td>
						<td>
							<telerik:RadDateTimePicker runat="server" ID="dtpDayPartEnd" ShowRowHeaders="false" Width="180px" Calendar-FirstDayOfWeek="Monday" AutoPostBack="false">
								<TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:30:00" Columns="4"/>
							</telerik:RadDateTimePicker>
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblMonday" runat="server" Text="Monday:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:Label id="lblMondayStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtMondayStart" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlMondayStartAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>&nbsp;&nbsp;&nbsp;
							<asp:RegularExpressionValidator ID="revMondayStart" runat="server" ControlToValidate="txtMondayStart" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceMondayStart" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revMondayStart" />
							<asp:Label id="lblEndTime" runat="server" Text="End Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtMondayEnd" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlMondayEndAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>
							<asp:RegularExpressionValidator ID="revMondayEnd" runat="server" ControlToValidate="txtMondayEnd" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceMondayEnd" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revMondayEnd" />
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblTuesday" runat="server" Text="Tuesday:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:Label id="lblTuesdayStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtTuesdayStart" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlTuesdayStartAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>&nbsp;&nbsp;&nbsp
							<asp:RegularExpressionValidator ID="revTuesdayStart" runat="server" ControlToValidate="txtTuesdayStart" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceTuesdayStart" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revTuesdayStart" />
							<asp:Label id="lblTuesdayEnd" runat="server" Text="End Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtTuesdayEnd" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlTuesdayEndAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>
							<asp:RegularExpressionValidator ID="revTuesdayEnd" runat="server" ControlToValidate="txtTuesdayEnd" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceTuesdayEnd" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revTuesdayEnd" />
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblWednesday" runat="server" Text="Wednesday:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:Label id="lblWednesdayStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtWednesdayStart" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlWednesdayStartAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>&nbsp;&nbsp;&nbsp
							<asp:RegularExpressionValidator ID="revWednesdayStart" runat="server" ControlToValidate="txtWednesdayStart" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceWednesdayStart" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revWednesdayStart" />
							<asp:Label id="lblWednesdayEnd" runat="server" Text="End Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtWednesdayEnd" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp
							<asp:DropDownList ID="ddlWednesdayEndAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>
							<asp:RegularExpressionValidator ID="revWednesdayEnd" runat="server" ControlToValidate="txtWednesdayEnd" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceWednesdayEnd" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revWednesdayEnd" />                                                            
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblThursday" runat="server" Text="Thursday:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:Label id="lblThursdayStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtThursdayStart" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlThursdayStartAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>&nbsp;&nbsp;&nbsp
							<asp:RegularExpressionValidator ID="revThursdayStart" runat="server" ControlToValidate="txtThursdayStart" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceThursdayStart" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revThursdayStart" />
							<asp:Label id="lblThursdayEnd" runat="server" Text="End Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtThursdayEnd" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlThursdayEndAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>
							<asp:RegularExpressionValidator ID="revThursdayEnd" runat="server" ControlToValidate="txtThursdayEnd" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceThursdayEnd" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revThursdayEnd" />                                                            
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblFriday" runat="server" Text="Friday:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:Label id="lblFridayStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtFridayStart" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlFridayStartAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>&nbsp;&nbsp;&nbsp
							<asp:RegularExpressionValidator ID="revFridayStart" runat="server" ControlToValidate="txtFridayStart" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceFridayStart" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revFridayStart" />
							<asp:Label id="lblFridayEnd" runat="server" Text="End Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtFridayEnd" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlFridayEndAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>
							<asp:RegularExpressionValidator ID="revFridayEnd" runat="server" ControlToValidate="txtFridayEnd" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceFridayEnd" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revFridayEnd" />                                                            
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblSaturday" runat="server" Text="Saturday:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:Label id="lblSaturdayStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtSaturdayStart" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlSaturdayStartAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>&nbsp;&nbsp;&nbsp
							<asp:RegularExpressionValidator ID="revSaturdayStart" runat="server" ControlToValidate="txtSaturdayStart" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceSaturdayStart" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revSaturdayStart" />
							<asp:Label id="lblSaturdayEnd" runat="server" Text="End Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtSaturdayEnd" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlSaturdayEndAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>
							<asp:RegularExpressionValidator ID="revSaturdayEnd" runat="server" ControlToValidate="txtSaturdayEnd" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceSaturdayEnd" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revSaturdayEnd" />                                                            
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblSunday" runat="server" Text="Sunday:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:Label id="lblSundayStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtSundayStart" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlSundayStartAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>&nbsp;&nbsp;&nbsp
							<asp:RegularExpressionValidator ID="revSundayStart" runat="server" ControlToValidate="txtSundayStart" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceSundayStart" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revSundayStart" />
							<asp:Label id="lblSundayEnd" runat="server" Text="End Time:" CssClass="labelText"></asp:Label>&nbsp;
							<asp:TextBox ID="txtSundayEnd" runat="server" CssClass="dataText" MaxLength="5" Columns="10"></asp:TextBox>&nbsp;
							<asp:DropDownList ID="ddlSundayEndAmPm" runat="server" CssClass="dataText">
								<asp:ListItem Text="AM" Value="AM" />
								<asp:ListItem Text="PM" Value="PM" />
							</asp:DropDownList>
							<asp:RegularExpressionValidator ID="revSundayEnd" runat="server" ControlToValidate="txtSundayEnd" Display="None" ErrorMessage="Enter a valid time in HH:MM format." ValidationExpression="^([0][1-9]|[1-9]|[1][0-2]):([0-5][0-9])$" />
							<cc1:ValidatorCalloutExtender ID="vceSundayEnd" runat="server" CloseImageUrl="../../Images/close.gif" WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="revSundayEnd" />                                                            
						</td>
					</tr>
				</table>
			</div>

			<div class="editorfooter clearfix">
					<div class="fl">
								<asp:Button ID="btnDayPartPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnDayPartPrev_Click"  />
								&nbsp;
								<asp:Button ID="btnDayPartNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnDayPartNext_Click"  />
								&nbsp;
								<asp:Label ID="lblDayPartPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
							</div>
						
                <div class="fr">
					<asp:Button ID="btnOK" runat="server"  Text="OK" OnClick="btnOK_Click" />
					&nbsp;
					<asp:Button ID="btnCancelEdit" runat="server"  CausesValidation="false" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
				</div>
			</div>
		</div>
	</asp:Panel>

</asp:Content>
