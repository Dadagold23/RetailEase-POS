<%@ Page Title="Employees" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Employees.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.Employees" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript">

		_resizeGrid = '<%= dgEmployees2.ClientID %>';
		_resizeGridOffset = 125;

		_ph_offset = 40;
		_ph_SetMainContent = true;

		function NewEmployeePositionCheck(sender, args) {
			var availablePositions = document.getElementById("<%=ddAvailablePositions.ClientID %>");
			var hourlyRate = document.getElementById("<%=rcHourlyRate.ClientID %>");
			var overtimeRate = document.getElementById("<%=rcOvertimeRate.ClientID %>");

			if (availablePositions.selectedIndex || hourlyRate.value || overtimeRate.value) {
				if (! Page_ClientValidate()) {
					return false;
				}
			}
			return true;
		}
	</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

	<asp:Panel ID="pnlList" runat="server" Visible="true" DefaultButton="btnSearch">

		<div class="pageToolbar">
			<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:" />
			&nbsp;
			<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
			&nbsp;
			<asp:CheckBox ID="chkIncludeInactive" runat="server" CssClass="toolbarText" Text="Include Inactive" />
			&nbsp;
			<asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CausesValidation="false" />
		</div>

		<div class="editor">

			<asp:ObjectDataSource ID="EmployeeeDataSource" runat="server" SelectMethod="GetEmployeesForLocation"
				TypeName="NEXTEP.Gateway.Common.API.Employee" MaximumRowsParameterName="" StartRowIndexParameterName="">
				<SelectParameters>
					<asp:SessionParameter DbType="String" Name="companyId" SessionField="CompanyId" />
					<asp:Parameter DbType="String" Name="locationIdentifier" />
					<asp:ControlParameter Name="includeInActive" ControlID="chkIncludeInactive" DbType="Boolean" PropertyName="Checked" />
					<asp:ControlParameter Name="searchString" ControlID="txtSearch" DbType="String" PropertyName="Text" ConvertEmptyStringToNull="true" />
				</SelectParameters>
			</asp:ObjectDataSource>

			<telerik:RadGrid ID="dgEmployees2" runat="server" OnItemCommand="dgEmployees2_ItemCommand" DataSourceID="EmployeeeDataSource" OnItemDataBound="dgEmployees2_ItemDataBound">
				<ClientSettings>
					<Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="500px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView>
					<Columns>
						<telerik:GridTemplateColumn HeaderText="Employee" SortExpression="LastName">
							<ItemTemplate>
								<asp:LinkButton ID="lnkSelect" runat="server" CausesValidation="false" CommandName="ShowEmployee"
									Text='<%# Eval("FirstName") + " " + Eval("LastName") %>' CommandArgument='<%# Eval("EmployeeId")%>'></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Left" Width="220px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="EmployeeNumber" HeaderText="Employee #" SortExpression="EmployeeNumber">
							<ItemStyle HorizontalAlign="Left" Width="95px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="PositionName" HeaderText="Primary Position" EmptyDataText="No Primary Position!">
							<ItemStyle HorizontalAlign="Left" Width="105px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="RoleName" HeaderText="Role">
							<ItemStyle HorizontalAlign="Left" Width="105px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="City" HeaderText="City" SortExpression="City">
							<ItemStyle HorizontalAlign="Left" Width="95px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="State" HeaderText="State" SortExpression="State">
							<ItemStyle HorizontalAlign="Center" Width="50px" />
							<HeaderStyle HorizontalAlign="Center" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:ImageButton ID="lnkDelete" Visible="<%# !IsReadOnly %>" runat="server" CausesValidation="false" CommandName="DeleteEmployee"
									OnClientClick="return confirm('Are you sure you want to remove this employee?');" ImageUrl="~/Images/Delete.png"
									AlternateText='<%# Eval("MyNextepActionText") %>' CommandArgument='<%# Eval("EmployeeId") %>'></asp:ImageButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Right" />
							<HeaderStyle HorizontalAlign="Right" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>

		<div class="clearfix editorfooter">
			<div class="fl">
				<asp:Button ID="btnAddEmployee" runat="server" Text="Add Employee" OnClick="btnAddEmployee_Click" CausesValidation="false" />
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" Visible="false" CssClass="containerArea">
		<div class="row">
			<div class="col-md-12 btn-group" >
				<asp:Button ID="btnEmployeeInfo" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="Info" OnClick="btnInfo_click" />
				<asp:Button ID="btnEmployeePositions" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="Position" OnClick="btnPositions_click" />
			</div>
	   </div>
		<div class="editorContainer">
			<div class="row">
				<div class="col-md-12" >
					<div class="editorTitle" style="text-align:center;">
						<asp:Label ID="lblTitle" runat="server" Text="Add/Edit Employee" CssClass="editorTitleText"></asp:Label>
					</div>
				</div>
			</div>
			<div class="row">
				<div class="col-md-12" >
					<asp:ValidationSummary ID="valSumEmployeeInfo" runat="server" DisplayMode="BulletList" CssClass="dataText Red" ValidationGroup="EmployeeInfo" />
				</div>
				<div class="col-md-12" >
					<asp:ValidationSummary ID="valSumPosValGroup" runat="server" DisplayMode="BulletList" CssClass="dataText Red" ValidationGroup="PosValGroup" />
				</div>
			</div>

			<asp:Panel ID="EmployeeInfoPnl" runat="server" CssClass="row">
				<div id="divEmployeeInfoPnl" >
					<div class="col-md-6" >
						<table style="width: 100%;" class="editor">
							<tr>
								<td style="width:100px">
									<asp:Label ID="lblSalutation" runat="server" Text="Salutation" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:DropDownList ID="ddlSalutation" runat="server" CssClass="dataText">
										<asp:ListItem Text="None" Value="0"></asp:ListItem>
										<asp:ListItem Text="Mr" Value="1"></asp:ListItem>
										<asp:ListItem Text="Mrs" Value="2"></asp:ListItem>
										<asp:ListItem Text="Ms" Value="3"></asp:ListItem>
									</asp:DropDownList>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblFirstName" runat="server" Text="First Name" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtFirstName" runat="server" CssClass="dataText" MaxLength="50" Width="170px"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="First Name is Required."></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblLastName" runat="server" Text="Last Name" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtLastName" runat="server" CssClass="dataText" MaxLength="50" Width="170px"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Last Name is Required."></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblSSN" runat="server" Text="SSN #" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtSSN" runat="server" CssClass="dataText" MaxLength="9" Width="170px" onKeyPress="NumericOnly()"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblGender" runat="server" Text="Gender" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:DropDownList ID="ddlGender" runat="server" CssClass="dataText" Width="170px">
										<asp:ListItem Text="Male" Value="0"></asp:ListItem>
										<asp:ListItem Text="Female" Value="1"></asp:ListItem>
									</asp:DropDownList>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblDateOfBirth" runat="server" Text="Date of Birth" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtDOB" runat="server" CssClass="dataText" Width="70px"></asp:TextBox>&nbsp;
									<asp:Image ID="imgDOB" runat="server" ImageUrl="~/Images/calendar.jpg" />
									<cc1:CalendarExtender ID="ceDOB" runat="server" PopupButtonID="imgDOB" TargetControlID="txtDOB" />
								</td>
							</tr>
							<tr>
								<td style="white-space: nowrap">
									<asp:Label ID="lblAddressLine1" runat="server" Text="Address Line 1" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtAddressLine1" runat="server" CssClass="dataText" MaxLength="100" Width="90%"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvAddress1" runat="server" ControlToValidate="txtAddressLine1" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Address Line 1 is Required."></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblAddressLine2" runat="server" Text="Address Line 2" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtAddressLine2" runat="server" CssClass="dataText" MaxLength="100" Width="90%"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblCity" runat="server" Text="City" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtCity" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="txtCity" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="City is Required."></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblState" runat="server" Text="State" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:DropDownList ID="ddlState" runat="server" DataSourceID="StateProvinceDataSource" Width="120px"
										CssClass="labelText" DataTextField="Description" DataValueField="Abbreviation">
									</asp:DropDownList>
									<asp:SqlDataSource ID="StateProvinceDataSource" runat="server"
										SelectCommand="SELECT [Abbreviation], [Description], [Sequence] FROM [StateProvince] ORDER BY [Sequence]"></asp:SqlDataSource>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblZip" runat="server" Text="Zip" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtZip" runat="server" CssClass="dataText" MaxLength="10" Columns="10"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvZip" runat="server" ControlToValidate="txtZip" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Zip is Required."></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblPhone" runat="server" Text="Phone" CssClass="labelText"></asp:Label>
								</td>
								<td style="white-space: nowrap">
									<asp:TextBox ID="txtPhone1" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
									<asp:TextBox ID="txtPhone2" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
									<asp:TextBox ID="txtPhone3" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 4, event)"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMobilePhone" runat="server" Text="Mobile Phone" CssClass="labelText"></asp:Label>
								</td>
								<td style="white-space: nowrap">
									<asp:TextBox ID="txtMobilePhone1" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
									<asp:TextBox ID="txtMobilePhone2" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
									<asp:TextBox ID="txtMobilePhone3" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 4, event)"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblEmail" runat="server" Text="Email" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtEmail" runat="server" CssClass="dataText" MaxLength="128" Columns="50" Width="90%"></asp:TextBox>
								</td>
							</tr>
									
						</table>
					</div>

					<div class="col-md-6">
						<table style="width: 100%;"  class="editor">
							<tr>
								<td style="width:100px">
									<asp:Label ID="lblHireDate" runat="server" Text="Hire Date" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtHireDate" runat="server" CssClass="dataText" Width="70px"></asp:TextBox>&nbsp;
									<asp:Image ID="imgHireDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
									<cc1:CalendarExtender ID="ceHireDate" runat="server" PopupButtonID="imgHireDate" TargetControlID="txtHireDate" />
									<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtHireDate" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Hire Date is Required."></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblReleaseDate" runat="server" Text="Release Date" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtReleaseDate" runat="server" CssClass="dataText" Width="70px"></asp:TextBox>&nbsp;
									<asp:Image ID="imgReleaseDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
									<cc1:CalendarExtender ID="ceReleaseDate" runat="server" PopupButtonID="imgReleaseDate" TargetControlID="txtReleaseDate" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblActive" runat="server" Text="Active" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:CheckBox ID="chkActive" runat="server" Checked="false" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblRole" runat="server" Text="Role" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:DropDownList ID="ddlRole" runat="server" DataSourceID="EmployeeRolesDataSource" Width="120px"
										CssClass="labelText" DataTextField="Name" DataValueField="RoleId" AppendDataBoundItems="true">
										<asp:ListItem Text="" Value="-1"></asp:ListItem>
									</asp:DropDownList>
									<asp:ObjectDataSource ID="EmployeeRolesDataSource" runat="server" SelectMethod="GetRolesForLocation"
										TypeName="NEXTEP.Gateway.Common.API.EmployeeRole">
										<SelectParameters>
											<asp:SessionParameter Name="companyId" DbType="String" SessionField="CompanyId" />
											<asp:Parameter Name="locationIdentifier" DbType="String" />
										</SelectParameters>
									</asp:ObjectDataSource>
									<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlRole" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" InitialValue="-1" ErrorMessage="Role is Required."></asp:RequiredFieldValidator>

								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblEmployeeNumber" runat="server" Text="Employee #" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtEmployeeNumber" runat="server" CssClass="dataText" MaxLength="20" Columns="20"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvEmployeeNum" runat="server" ControlToValidate="txtEmployeeNumber" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Employee # is Required."></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator 
                                                ID="lengthValidator" 
                                                runat="server" 
											    ControlToValidate="txtEmployeeNumber" 
                                                CssClass="labelText" 
                                                ValidationGroup="EmployeeInfo" 
                                                Display="Dynamic"
                                                Text="*">
                                    </asp:RegularExpressionValidator>
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblPIN" runat="server" Text="PIN" CssClass="labelText"></asp:Label>
									<span class="labelText" style="color:Red ">*</span>
								</td>
								<td>
									<asp:TextBox ID="txtPIN" runat="server" CssClass="dataText" MaxLength="20" Columns="20"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvPIN" runat="server" ControlToValidate="txtPIN" ValidationGroup="EmployeeInfo" 
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="PIN is Required."></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr id="trBiometrics">
								<td>
									<asp:Label ID="lblBio" runat="server" Text="Bio-Metric" CssClass="labelText" />
								</td>
								<td>
									<asp:CheckBox ID="cbBio" runat="server" Checked="false" OnCheckedChanged="cbBio_CheckedChanged" AutoPostBack="true" />
								</td>
								<td>
									<asp:Button ID="btnBioReset" runat="server" Text="Reset" OnClick="btnBioReset_Click" CssClass="labelText" Visible="false" />
								</td>
							</tr>
							<tr id="trCard">
								<td>
									<asp:Label ID="lblCard" runat="server" Text="Card" CssClass="labelText" />
								</td>
								<td>
									<asp:CheckBox ID="cbCard" runat="server" Checked="false" OnCheckedChanged="cbCard_CheckedChanged" AutoPostBack="true" />
								</td>
								<td>
									<asp:Button ID="btnCardReset" runat="server" Text="Reset" OnClick="btnCardReset_Click" CssClass="labelText" Visible="false" />
								</td>
							</tr>
						</table>
					</div>
				</div>
			</asp:Panel>

			<asp:Panel ID="EmployeePositionsPnl" runat="server">
				<div id="divEmployeePositionsPnl" >
						<div style="width: 100%">
							<div>
								<div>
									<label class="labelText" style="display: inline-block; width: 75px;">Position</label>
									<asp:DropDownList ID="ddAvailablePositions" runat="server" AppendDataBoundItems="true" DataTextField="PositionName" DataValueField="PositionId" Width="80" ValidationGroup="PosValGroup" OnSelectedIndexChanged="ddAvailablePositions_SelectedIndexChanged" OnTextChanged="ddAvailablePositions_TextChanged" AutoPostBack="true">
										<asp:ListItem Text="" Value="blank"></asp:ListItem>
									</asp:DropDownList>
									<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" ControlToValidate="ddAvailablePositions" Display="Dynamic" ValidationGroup="PosValGroup" Text="Required" InitialValue="blank"></asp:RequiredFieldValidator>
								</div>
								<div>
									<asp:CheckBox class="labelText" ID="cbIsPrimary" runat="server" Text="Is Primary" Checked="true" />
									&nbsp;&nbsp;&nbsp <asp:CheckBox class="labelText" ID="cbIsDefaultRate"  runat="server" Text=" Use Default Rates" Checked="true" AutoPostBack="true" OnCheckedChanged="cbIsDefaultRate_CheckedChanged" /> 
								</div>
								<div>
									<label class="labelText" style="display: inline-block; width: 75px;">Hourly Rate</label>
									<telerik:RadComboBox ID="rcHourlyRate" runat="server" ValidationGroup="PosValGroup" DataTextFormatString="{0:C}"
										AllowCustomText="true" EmptyMessage="Choose or Type Rate" DataTextField="HourlyRate" DataValueField="HourlyRate">
									</telerik:RadComboBox>

									<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" ControlToValidate="rcHourlyRate" Display="Dynamic" ValidationGroup="PosValGroup" Text="Required"></asp:RequiredFieldValidator>
								</div>
								<div>
									<label class="labelText" style="display: inline-block; width: 75px;">Overtime Rate</label>
									<telerik:RadComboBox ID="rcOvertimeRate" runat="server" ValidationGroup="PosValGroup" DataTextFormatString="{0:C}"
										AllowCustomText="true" EmptyMessage="Choose or Type Rate" DataTextField="OvertimeRate" DataValueField="OvertimeRate">
									</telerik:RadComboBox>
									<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" ControlToValidate="rcOvertimeRate" Display="Dynamic" ValidationGroup="PosValGroup" Text="Required"></asp:RequiredFieldValidator>
								</div>
								<div>
									<label class="labelText" style="display: inline-block; width: 75px;">Effective Date</label>
									<telerik:RadDatePicker ID="rdEffectiveDate" runat="server" ValidationGroup="PosValGroup" Style="display: inline-block; margin-top: 3px;">
										<DateInput runat="server" Width="80px"></DateInput>
									</telerik:RadDatePicker>
									<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" ControlToValidate="rdEffectiveDate" Display="Dynamic" ValidationGroup="PosValGroup" Text="Required"></asp:RequiredFieldValidator>
								</div>
							</div>
							<div class="clearfix" style="padding-top:10px; padding-bottom:10px; padding-left:10px;">
								<div class="fl">
									<asp:Button ID="addNewPositionBtn" runat="server" OnClick="addNewPositionBtn_Click" Text="Add New Position" CausesValidation="true" ValidationGroup="PosValGroup" />
								</div>
							</div>
						</div>
						<div>
							<telerik:RadGrid ID="rgPositions" runat="server" OnNeedDataSource="gridPositions_NeedDataSource" Width="100%">
								<ClientSettings>
									<Scrolling AllowScroll="true" ScrollHeight="175px" />
								</ClientSettings>
								<MasterTableView>
									<Columns>
										<telerik:GridBoundColumn DataField="PositionName" HeaderText="Position"></telerik:GridBoundColumn>
										<telerik:GridBoundColumn DataField="HourlyRate" HeaderText="Rate" DataFormatString="{0:C}"></telerik:GridBoundColumn>
										<telerik:GridBoundColumn DataField="OvertimeRate" HeaderText="Overtime" DataFormatString="{0:C}"></telerik:GridBoundColumn>
										<telerik:GridBoundColumn DataField="IsPrimary" HeaderText="Primary" DataType="System.Boolean"></telerik:GridBoundColumn>
										<telerik:GridBoundColumn DataField="EffectiveDate" HeaderText="Effective Date" DataType="System.DateTime" DataFormatString="{0:d}"></telerik:GridBoundColumn>
										 <telerik:GridImageColumn UniqueName="UseDefault" DataImageUrlFormatString="~/Images/Dismissible_{0}.png" DataImageUrlFields="UseDefaultRates" HeaderText=" Default Rates">
										 <HeaderStyle Width="40px" HorizontalAlign="Center" />
										 <ItemStyle Width="120px" HorizontalAlign="Center" />
										</telerik:GridImageColumn>
										
										<telerik:GridTemplateColumn HeaderText="Delete / End / Through Date">
											<ItemTemplate>
												<asp:Button ID="rgDeletePosition" runat="server" Visible='<%# Eval("ThroughDate").ToString().Length == 0 && !bool.Parse(Eval("HasRecords").ToString()) %>' CommandArgument='<%# Eval("EmployeePositionId").ToString() %>' OnClick="rgDeletePosition_Click" Text="Delete" />
												<asp:Label ID="LabelDeletePosition" runat="server" Visible='<%# Eval("ThroughDate").ToString().Length == 0 && !bool.Parse(Eval("HasRecords").ToString()) %>' Text="&nbsp; * Delete allowed because no Clock-In yet" />
												<asp:Button ID="rgEndPosition" runat="server" CommandArgument='<%# Eval("EmployeePositionId").ToString() %>' OnClick="rgEndPosition_Click" Visible='<%# (bool.Parse(Eval("HasRecords").ToString()) && Eval("ThroughDate").ToString().Length == 0) %>' Text="End Position" />
												<asp:Label ID="rgThroughDate" runat="server" Visible='<%# Eval("ThroughDate").ToString().Length != 0 %>' Text='<%#  ((Eval("ThroughDate").ToString().Length != 0) ? DateTime.Parse(Eval("ThroughDate").ToString()).ToShortDateString() : "") %>'></asp:Label>
											</ItemTemplate>
										</telerik:GridTemplateColumn>

									</Columns>
								</MasterTableView>
							</telerik:RadGrid>
						</div>
					</div>
				</asp:Panel>


			<div class="row editorfooter" id="tdEditButtons" runat="server">
				<div class="col-md-12" style="text-align:right">
					<asp:Button ID="btnSaveEmployee" runat="server" Text="OK" OnClick="btnSaveEmployee_Click" OnClientClick="return NewEmployeePositionCheck();" ></asp:Button>&nbsp;
					<asp:Button ID="btnCancelEmployee" runat="server" Text="Cancel" OnClick="btnCancelEmployee_Click" CausesValidation="false"></asp:Button>
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Content>
