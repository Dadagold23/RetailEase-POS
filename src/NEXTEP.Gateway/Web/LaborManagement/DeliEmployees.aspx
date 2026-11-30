<%@ Page Title="Deli Employees" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="DeliEmployees.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.DeliEmployees" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript">

		_resizeGrid = '<%= dgEmployees2.ClientID %>';
		_resizeGridOffset = 125;

		_ph_offset = 40;
		_ph_SetMainContent = true;
		</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server" >

	<asp:Panel ID="pnlList" runat="server" Visible="true" DefaultButton="btnSearch" >

		<div class="pageToolbar">
			<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>
			&nbsp;
			<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
			&nbsp;
			<asp:CheckBox ID="chkIncludeInactive" runat="server" CssClass="toolbarText" Text="Include Inactive" />
			&nbsp;
			<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click" CausesValidation="false"/>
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

		<telerik:RadGrid ID="dgEmployees2" runat="server" OnItemCommand="dgEmployees2_ItemCommand" DataSourceID="EmployeeeDataSource">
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


					<telerik:GridBoundColumn DataField="RoleName" HeaderText="Role" >
						<ItemStyle HorizontalAlign="Left" Width="105px" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:ImageButton ID="lnkDelete" Visible="<%# !IsReadOnly %>" runat="server" CausesValidation="false" CommandName="DeleteEmployee"
									OnClientClick="return confirm('Are you sure you want to remove this employee?');" ImageUrl="~/Images/Delete.png"
								AlternateText='Delete' CommandArgument='<%# Eval("EmployeeId")%>'></asp:ImageButton>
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
				<asp:Button id="btnAddEmployee" runat="server"  Text="Add Employee" OnClick="btnAddEmployee_Click"  CausesValidation="false"/>
			</div>

			<div class="fr">
				<asp:Button id="btnPublishChanges" runat="server"  Text="Publish" OnClick="btnPublish_Click"  CausesValidation="false"/>
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" Visible="false" CssClass="containerArea" >
		<div class="editorContainer">
			<div class="editorTitle" >
					<asp:Label ID="lblTitle" runat="server" Text="Add/Edit Employee" CssClass="editorTitleText"></asp:Label>
			</div>

			<div>
				<asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList"  CssClass="dataText Red" />
			</div>

			<div class="clearfix">
				<div class="fl" style="width: 400px">
					<table style="width: 400px;" class="editor" >
						<tr>
							<td>
								<asp:Label ID="lblSalutation" runat="server" Text="Salutation" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:DropDownList ID="ddlSalutation" runat="server" CssClass="dataText" >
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
							</td>
							<td>
								<asp:TextBox ID="txtFirstName" runat="server" CssClass="dataText" MaxLength="50" Width="170px"></asp:TextBox>
								<asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName"
									CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="First Name is Required."></asp:RequiredFieldValidator>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblLastName" runat="server" Text="Last Name" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtLastName" runat="server" CssClass="dataText" MaxLength="50" Width="170px"></asp:TextBox>
								<asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName"
									CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Last Name is Required."></asp:RequiredFieldValidator>
							</td>
						</tr>
						
					</table>
				</div>
				
				<div class="fr" style="width:300px">
					<table style="width: 300px"    class="editor">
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
										<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlRole"
									CssClass="labelText" Display="Dynamic" Text="*" InitialValue="-1" ErrorMessage="Role is Required."></asp:RequiredFieldValidator>
									   
							</td>
						</tr>
						
						<tr>
							<td>
								<asp:Label ID="lblPIN" runat="server" Text="PIN" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtPIN" runat="server" CssClass="dataText" MaxLength="20" Columns="20"></asp:TextBox>
								<asp:RequiredFieldValidator ID="rfvPIN" runat="server" ControlToValidate="txtPIN"
									CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="PIN is Required."></asp:RequiredFieldValidator>
							</td>
						</tr>

                        <tr id="trCard">
                            <td>
                                <asp:Label ID="lblCard" runat="server" Text="Card" CssClass="labelText" />
                            </td>
                            <td>
                                <asp:CheckBox ID="cbCard" runat="server" Checked="false" OnCheckedChanged="cbCard_CheckedChanged" AutoPostBack="true"/>
                            </td>
                            <td>
                                <asp:Button ID="btnCardReset" runat="server" Text="Reset" OnClick="btnCardReset_Click" CssClass="labelText" Visible="false"/>
                            </td>
                        </tr>
						
					</table>
				</div>
			</div>

			<div class="clearfix editorfooter" id="tdEditButtons" runat="server">
				<div class="fr">
					<asp:Button ID="btnSaveEmployee" runat="server" Text="OK" OnClick="btnSaveEmployee_Click"></asp:Button>&nbsp;
					<asp:Button ID="btnCancelEmployee" runat="server" Text="Cancel"  OnClick="btnCancelEmployee_Click" CausesValidation="False">
					</asp:Button>
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Content>
