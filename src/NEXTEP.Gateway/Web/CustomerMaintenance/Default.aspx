<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Default" Title="Customer Maintenance" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>


<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
        <script type="text/javascript">

			_resizeGrid = '<%= dgCompanies.ClientID %>';
			_resizeGridOffset = 50;
	  

			function alertDuplicate()
			{
			    alert("This alias already exists!");
			}

		</script>
 
	<asp:Panel ID="pnlList" runat="server" Visible="false" DefaultButton="btnSearch">

		<div class="pageToolbar" id="searchCriteria">
			<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>
			&nbsp;
			<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
			&nbsp;
			<asp:Label ID="Label26" runat="server" CssClass="toolbarText" Text="Filter:" />
			&nbsp;
				<asp:DropDownList ID="ddlSearchFilter" runat="server">
					<asp:ListItem Text="All Available"></asp:ListItem>
					<asp:ListItem Text="Support Hold Only"></asp:ListItem>
					<asp:ListItem Text="Archived Only"></asp:ListItem>
				</asp:DropDownList>
			&nbsp;
            <asp:Label ID="Label1" runat="server" CssClass="toolbarText" Text="Product:" />
			&nbsp;
				<asp:DropDownList ID="ddlProduct" runat="server">
					<asp:ListItem Text="All"></asp:ListItem>
					<asp:ListItem Text="Foundation"></asp:ListItem>
					<asp:ListItem Text="Deli 1-2-3"></asp:ListItem>
                </asp:DropDownList>
			&nbsp;
			<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click"/>
			<input id="HiddenBox" type="text" style="visibility:hidden; width: 1px" />
		</div>

		<asp:SqlDataSource ID="CompanyDataSource" runat="server" SelectCommand="SELECT DISTINCT c.CompanyId, c.Name, [CompanyIdentifier], [City], [State], [Phone], [IsArchived], 
                        IsSupportHold, IsApproved, ISNULL(m.Setting, '0') as 'DatabaseType'
                        FROM [Company] c
                        LEFT JOIN Modules m on m.CompanyId = c.CompanyId AND m.Name = 'DatabaseType'
                          ORDER BY [Name]"
                        OnSelecting="CompanyDataSource_Selecting"></asp:SqlDataSource>
		

		<telerik:RadGrid ID="dgCompanies" runat="server" DataSourceID="CompanyDataSource" OnItemCommand="dgCompanies_RowCommand"
             OnItemDataBound="dgCompanies_ItemDataBound">
			<ClientSettings>
				<Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView DataKeyNames="CompanyId" NoMasterRecordsText="" AllowSorting="true">
				<Columns>
					<telerik:GridTemplateColumn HeaderText="Name (Click to Select)" SortExpression="Name">
						<ItemTemplate>
							<asp:LinkButton ID="lnkCompanySelect" runat="server" CausesValidation="false" CommandName="SelectCompany" ForeColor="#1B3E91"
								Text='<%# Eval("Name") %>' CommandArgument='<%# Eval("CompanyId")%>'></asp:LinkButton>
						</ItemTemplate>
						<ItemStyle Width="240px" />
						<HeaderStyle Width="240px" />
					</telerik:GridTemplateColumn>

					<telerik:GridBoundColumn DataField="CompanyIdentifier" HeaderText="Customer Id" SortExpression="CompanyIdentifier" >
						<ItemStyle HorizontalAlign="Center" Width="75px" />
						<HeaderStyle HorizontalAlign="Center" Width="75px"/>
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="City" HeaderText="City" SortExpression="City" >
						<ItemStyle Width="120px" />
						<HeaderStyle Width="120px"/>
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="State" HeaderText="State" SortExpression="State" >
						<ItemStyle HorizontalAlign="Center" Width="75px" />
						<HeaderStyle HorizontalAlign="Center" Width="75px"/>
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Phone" HeaderText="Phone" SortExpression="Phone" UniqueName="PHONE">
						<ItemStyle HorizontalAlign="Center" Width="100px" />
						<HeaderStyle HorizontalAlign="Center" Width="100px"/>
					</telerik:GridBoundColumn>

					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:LinkButton ID="lnkCompanyEdit" runat="server" CausesValidation="false" CommandName="EditCompany" ForeColor="#1B3E91"
								Text="Edit" CommandArgument='<%# Eval("CompanyId")%>'></asp:LinkButton>
						</ItemTemplate>
						<ItemStyle HorizontalAlign="Right" />
					</telerik:GridTemplateColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>

		<div class="editorfooter">
			<asp:Button id="btnAddCompany" ClientIDMode="Static" runat="server" Text="Add New Customer" OnClientClick="window.location.href = 'AddCompany.aspx'; return false;"/>
            <asp:Button id="btnPasswordPolicy" ClientIDMode="Static" runat="server" Text="Password Policies" OnClientClick="window.location.href = 'PasswordPolicies.aspx'; return false;"/>
        </div>
	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" Visible="false">
		<div class="editorContainer" style="width: 100%;">
			<div class="editorTitle">
                <asp:Label ID="lblTitle" runat="server" Text="Add New Customer" CssClass="editorTitleText"></asp:Label>
			</div>

			<div>
				<asp:Label ID="lblError" runat="server" CssClass="labelText" Text="&nbsp;"></asp:Label>
			</div>

			<div class="editor">
				<table style="width: 100%">
					<tr>
						<td style="width: 168px"><asp:Label id="lblCompanyName" runat="server" Text="Customer Name:" CssClass="labelText"></asp:Label></td>
						<td style="width: 300px" class="auto-style1"><asp:TextBox ID="txtCompanyName" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox>
							<asp:RequiredFieldValidator ID="rfvCompanyName" runat="server" ControlToValidate="txtCompanyName"
								CssClass="labelText" Display="None" ErrorMessage="Customer Name is required. Please enter a unique company name."></asp:RequiredFieldValidator>
							<cc1:validatorcalloutextender id="vceCompanyName" runat="server" targetcontrolid="rfvCompanyName"></cc1:validatorcalloutextender>
						</td>
                        <td rowspan="12" class="domain-pnl">
                            <div class="domain-layout">
                            <div>
                                <asp:Label ID="lblDomain" runat="server" Text="Email Domain:" CssClass="labelText"></asp:Label>
                                <asp:TextBox ID="txtEmailDomain" runat="server" MaxLength="50" CssClass="dataText"></asp:TextBox>
                                <asp:Button ID="btnAddDomain" runat="server" Text="Add" OnClick="btnAddDomain_Click" />
                            </div>
                            <div>
                                <asp:Label ID="lblKnownDomains" runat="server" Text="Known Email Domains" CssClass="labelText"></asp:Label>
                            </div>
                            <div class="scroll">
                                 <telerik:RadGrid ID="rgDomains" runat="server" OnItemCommand="rgDomains_ItemCommand" OnItemDataBound="rgDomains_ItemDataBound" GridLines="None">
			                        <ClientSettings>
				                        <Scrolling AllowScroll="false" SaveScrollPosition="false" UseStaticHeaders="true" ScrollHeight="500px" />
				                        <ClientEvents OnGridCreated="SetGridSize" />
			                        </ClientSettings>
			                        <MasterTableView NoMasterRecordsText="" AllowSorting="true" AutoGenerateColumns="False">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="EmailDomain" FilterControlAltText="Filter Domain column" HeaderText="Email Domain" SortExpression="Domain" UniqueName="Domain">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn>
							                    <ItemTemplate>
								                    <asp:ImageButton Visible="<%# !IsReadOnly %>" ID="lnkDomainDelete" runat="server" CausesValidation="false" CommandName="DeleteDomain"
								    	                AlternateText="Delete" OnClientClick='return confirm("Are you sure you want to archive this domain?");'
								    	                CommandArgument='<%# Eval("EmailDomain") %>'  ImageUrl="~/Images/delete.png"></asp:ImageButton>
							                    </ItemTemplate>
							                    <ItemStyle HorizontalAlign="Right" />
						                    </telerik:GridTemplateColumn>
                                        </Columns>
                                        <EditFormSettings>
                                            <EditColumn FilterControlAltText="Filter EditCommandColumn column"></EditColumn>
                                        </EditFormSettings>
			                        </MasterTableView>
		                            <FilterMenu EnableImageSprites="False"></FilterMenu>
                                    <HeaderContextMenu CssClass="GridContextMenu GridContextMenu_Default"></HeaderContextMenu>
		                        </telerik:RadGrid>
                            </div>
                                </div>
                        </td>
					</tr>
					<tr>
						<td><asp:Label id="lblCompanyIdentifier" runat="server" Text="Customer Identifier:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1"><asp:TextBox ID="txtCompanyIdentifier" runat="server" CssClass="dataText" MaxLength="10" Columns="6"></asp:TextBox>
							<asp:RequiredFieldValidator ID="rfvCompanyIdentifier" runat="server" ControlToValidate="txtCompanyIdentifier"
								CssClass="labelText" Display="None" ErrorMessage="Customer Identifier is required. Please enter a unique customer identifier."></asp:RequiredFieldValidator>
							<cc1:validatorcalloutextender id="vceCompanyIdentifier" runat="server" targetcontrolid="rfvCompanyIdentifier"></cc1:validatorcalloutextender>
						</td>
					</tr>
                    <tr>
						<td><asp:Label id="Label2" runat="server" Text="Password Policy:" CssClass="labelText"></asp:Label></td>

						<td class="auto-style1">
							<asp:DropDownList ID="ddlPasswordPolicy" runat="server"  CssClass="labelText"
								DataTextField="Name" DataValueField="PasswordPolicyId" Enabled="false" />
						</td>

					</tr>
					<tr>
						<td><asp:Label id="lblCompanyAddressLine1" runat="server" Text="Address Line 1:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1"><asp:TextBox ID="txtCompanyAddressLine1" runat="server" CssClass="dataText" MaxLength="50" Columns="50"></asp:TextBox></td>
					</tr>
					<tr>
						<td><asp:Label id="lblCompanyAddressLine2" runat="server" Text="Address Line 2:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1"><asp:TextBox ID="txtCompanyAddressLine2" runat="server" CssClass="dataText" MaxLength="50" Columns="50"></asp:TextBox></td>
					</tr>
					<tr>
						<td><asp:Label id="lblCompanyCity" runat="server" Text="City:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1"><asp:TextBox ID="txtCompanyCity" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox></td>
					</tr>
					<tr>
						<td><asp:Label id="lblCompanyState" runat="server" Text="State/Province:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1">
							<asp:DropDownList ID="ddlCompanyStateProvince" runat="server" DataSourceID="stateDataSource" CssClass="labelText"
								DataTextField="Description" DataValueField="Abbreviation" />
							<asp:SqlDataSource ID="stateDataSource" runat="server" SelectCommand="SELECT [Abbreviation], [Description], [Sequence], [CountryId] FROM [StateProvince] WHERE [CountryId] = @CountryIdParam ORDER BY [Sequence]">
                            <SelectParameters>
                                <asp:ControlParameter Name="CountryIdParam" ControlID="ddlCompanyCountry" PropertyName="SelectedValue" />
                            </SelectParameters>
                        </asp:SqlDataSource>
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblCompanyCountry" runat="server" Text="Country:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1">
							<asp:DropDownList ID="ddlCompanyCountry" AutoPostBack="true" runat="server" DataSourceID="countryDataSource" DataTextField="Name" DataValueField="CountryId"></asp:DropDownList>
							<asp:SqlDataSource ID="countryDataSource" runat="server" SelectCommand="SELECT [CountryId], [Name] FROM [Country] ORDER BY [Name]"></asp:SqlDataSource>
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblCompanyPostalCode" runat="server" Text="Postal Code:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1"><asp:TextBox ID="txtCompanyPostalCode" runat="server" CssClass="dataText" MaxLength="10" Columns="10"></asp:TextBox></td>
					</tr>
					<tr>
						<td><asp:Label ID="lblCompanyPhone" runat="server" Text="Phone:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1"><asp:TextBox ID="txtCompanyPhoneAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="30px"></asp:TextBox>
							<asp:TextBox ID="txtCompanyPhonePrefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
							<asp:TextBox ID="txtCompanyPhoneNumber" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox></td>
					</tr>
					<tr>
						<td>
							<asp:Label id="Label13" runat="server" Text="Support Status" CssClass="labelText" ></asp:Label>
						</td>
						<td class="auto-style1">
							<asp:DropDownList ID="ddlSupportState" runat="server"  Width="100px">
								<asp:ListItem Text="Active" Value="Active"></asp:ListItem>
								<asp:ListItem Text="Support Hold" Value="SupportHold"></asp:ListItem>
								<asp:ListItem Text="Archive" Value="Archive"></asp:ListItem>
							</asp:DropDownList>
						</td>
					</tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCompanyAlias" runat="server" Text="Add an alias:" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:Panel ID="pnlAddAlias" runat="server" DefaultButton="btnAddAlias">
                                <asp:TextBox ID="txtCompanyAlias" runat="server" CssClass="dataText" MaxLength="50" Columns="50" Width="283px" ></asp:TextBox>
                                <asp:ImageButton ID="btnAddAlias" runat="server" ImageUrl="~/Images/Add.png" OnClick="btnAddAlias_Click" />
                            </asp:Panel>
                        </td>
                    </tr>
				</table>
		 
                <telerik:RadGrid ID="AliasRadGrid" runat="server" OnItemCommand="dgAliases_RowCommand" OnItemDataBound="dgCompanies_ItemDataBound"  GridLines="None">
			        <ClientSettings>
				        <Scrolling AllowScroll="false" SaveScrollPosition="false" UseStaticHeaders="true" ScrollHeight="500px" />
				        <ClientEvents OnGridCreated="SetGridSize" />
			        </ClientSettings>
			        <MasterTableView NoMasterRecordsText="" AllowSorting="true" AutoGenerateColumns="False">
                        <Columns>
                            <telerik:GridBoundColumn DataField="Alias" FilterControlAltText="Filter Alias column" HeaderText="Alias" SortExpression="Alias" UniqueName="Alias">
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn>
							    <ItemTemplate>
								    <asp:ImageButton Visible="<%# !IsReadOnly %>" ID="lnkAliasDelete" runat="server" CausesValidation="false" CommandName="DeleteAlias"
								    	AlternateText="Delete" OnClientClick='return confirm("Are you sure you want to delete this alias?");'
								    	CommandArgument='<%# Eval("Alias") %>'  ImageUrl="~/Images/delete.png"></asp:ImageButton>
							    </ItemTemplate>
							    <ItemStyle HorizontalAlign="Right" />
						    </telerik:GridTemplateColumn>
                        </Columns>
                        <EditFormSettings>
                            <EditColumn FilterControlAltText="Filter EditCommandColumn column"></EditColumn>
                        </EditFormSettings>
			        </MasterTableView>
		            <FilterMenu EnableImageSprites="False"></FilterMenu>
                    <HeaderContextMenu CssClass="GridContextMenu GridContextMenu_Default"></HeaderContextMenu>
		        </telerik:RadGrid>
                <div class="editor">
				<div class="clearfix editorfooter">
					<div class="fr">
                        <asp:Button id="btnAddCompanyTheme" runat="server" Text="Add New Theme" OnClick="btnAddCompanyTheme_Click"/>
						&nbsp;
						<asp:Button id="btnCompanySave"  runat="server"  Text="Save" OnClick="btnCompanySave_Click" OnClientClick="ShowLoading('Saving Company...')"/>
						&nbsp;
						<asp:Button id="btnCancel" runat="server"  Text="Cancel" OnClick="btnCancel_Click" CausesValidation="False"/>
					</div>
				</div>
			</div>
		</div>
        </div>
	</asp:Panel>
</asp:Content>
<asp:Content ID="Content1" runat="server" contentplaceholderid="head">
    <style type="text/css">
        .auto-style1 {
            width: 308px;
        }
        .auto-style2 {
            width: 121px;
        }
        .dataText {}
        .domain-pnl{
            vertical-align: top;
        }
        .domain-layout{
            float: right;
        }
        .scroll{
            max-height: 335px;
            overflow-y: auto;
        }
    </style>
</asp:Content>

