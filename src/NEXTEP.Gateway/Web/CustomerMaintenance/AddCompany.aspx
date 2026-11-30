<%@ Page Title="Add Company" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="AddCompany.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.AddCompany" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">

    <asp:Panel ID="pnlEdit" runat="server" Visible="true">
        <div>
			<asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
		</div>

		<div class="editorContainer" style="width: 100%;">
			<div class="editor" style="width: 100%">
                <asp:Panel ID="pnlComp" runat="server">
				    <table style="width: 100%">
                         <tr>
                            <td colspan="2" class="editorTitle" >
                                <asp:Label ID="lblTitle" runat="server" Text="Add New Customer" CssClass="editorTitleText"></asp:Label>
                            </td>
                        </tr>
					    <tr>
						    <td style="width:200px"><asp:Label id="lblCompanyName" runat="server" Text="Customer Name:" CssClass="labelText"></asp:Label></td>
						    <td class="auto-style1"><asp:TextBox ID="txtCompanyName" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox>
							    <asp:RequiredFieldValidator ID="rfvCompanyName" runat="server" ControlToValidate="txtCompanyName" EnableClientScript="false"
								    CssClass="labelText" Display="Dynamic" Text="*"  ErrorMessage="Customer Name is required. Please enter a unique company name."></asp:RequiredFieldValidator>
						    </td>
					    </tr>
					    <tr>
						    <td><asp:Label id="lblCompanyIdentifier" runat="server" Text="Customer Identifier:" CssClass="labelText"></asp:Label></td>
						    <td class="auto-style1"><asp:TextBox ID="txtCompanyIdentifier" runat="server" CssClass="dataText" MaxLength="3" Columns="6"></asp:TextBox>
							    <asp:RequiredFieldValidator ID="rfvCompanyIdentifier" runat="server" ControlToValidate="txtCompanyIdentifier" EnableClientScript="false"
								    CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Customer Identifier is required. Please enter a unique customer identifier."></asp:RequiredFieldValidator>
						    </td>
					    </tr>
                        <tr>
                            <td><asp:Label id="lblProd" runat="server" Text="Product" CssClass="labelText"></asp:Label></td>
                            <td>
                                 <asp:DropDownList ID="ddlProduct" runat="server">
                                     <asp:ListItem Text="" Value="" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Foundation" Value="0"  ></asp:ListItem>
                                    <asp:ListItem Text="Deli 1-2-3" Value="1" ></asp:ListItem>
                                </asp:DropDownList>
                            	    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlProduct" EnableClientScript="false"
								    CssClass="labelText" InitialValue="" Text="*" Display="Dynamic" ErrorMessage="Select a product"></asp:RequiredFieldValidator>
					        </td>
                        </tr>
                         <tr>
						    <td><asp:Label id="Label2" runat="server" Text="Password Policy:" CssClass="labelText"></asp:Label></td>
						    <td class="auto-style1">
							    <asp:DropDownList ID="ddlPasswordPolicy" runat="server" CssClass="labelText"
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
                            <td>
                                <asp:Label id="lblCompanyState" runat="server" Text="State/Province" CssClass="labelText"></asp:Label>
                            </td>
						    <td class="auto-style1">
							    <asp:DropDownList ID="ddlCompanyStateProvince" runat="server" DataSourceID="stateDataSource" CssClass="labelText" DataTextField="Description" DataValueField="Abbreviation" />
								<asp:SqlDataSource ID="stateDataSource" runat="server" SelectCommand="SELECT [Abbreviation], [Description], [Sequence], [CountryId] FROM [StateProvince] WHERE [CountryId] = @CountryIdParam ORDER BY [Sequence]">
									<SelectParameters>
										<asp:ControlParameter Name="CountryIdParam" ControlID="ddlCompanyCountry" PropertyName="SelectedValue" />
									</SelectParameters>
								</asp:SqlDataSource>
						    </td>
					    </tr>
                        <tr>
                            <asp:SqlDataSource id="countryDataSource" runat="server" SelectCommand="SELECT [CountryId], [Name] FROM [Country] ORDER BY [Name]"></asp:SqlDataSource>
                            <td>
                                <asp:Label id="lblCompanyCountry" runat="server" Text="Country:" CssClass="labelText"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList id="ddlCompanyCountry" AutoPostBack="true" runat="server" DataSourceID="countryDataSource" DataTextField="Name" DataValueField="CountryId"></asp:DropDownList>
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
                    </table>
                </asp:Panel>
                <table style="width: 100%">
                    <tr>
                        <td colspan="2" class="editorTitle" >
                            <asp:Label id="lblTheme" runat="server" CssClass="editorTitleText" Text="Initial Theme" />
                        </td>
                    </tr>
                    <tr>
						<td style="width:200px"><asp:Label id="Label1" runat="server" Text="Customer Theme Name:" CssClass="labelText"></asp:Label></td>
						<td class="auto-style1"><asp:TextBox ID="txtTheme" AutoCompleteType="None" runat="server" CssClass="dataText" MaxLength="100" Columns="40"></asp:TextBox>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTheme"
							 EnableClientScript="false"	CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Theme is required. Please enter a theme."></asp:RequiredFieldValidator>
							
                            <cc1:AutoCompleteExtender ID="extTheme" runat="server"  BehaviorID="extTheme"
												ServicePath="CustomerMaintService.asmx" ServiceMethod="GetThemes"
												TargetControlID="txtTheme"
												CompletionSetCount="100" MinimumPrefixLength="0" 
												CompletionInterval="150" 
												CompletionListCssClass="autoListContainer"
												CompletionListItemCssClass="autoList" 
												CompletionListHighlightedItemCssClass="autoListSelected"
												FirstRowSelected="True" UseContextKey="false" ContextKey="false" ></cc1:AutoCompleteExtender> 

						</td>
					</tr>
					<tr>
						<asp:SqlDataSource id="productThemeDataSource" runat="server" SelectCommand="SELECT [ThemeName], [DisplayName] FROM [ProductTheme] WHERE [IsAvailable] = 1 ORDER BY [DisplayName]"></asp:SqlDataSource>
						<td>
							 <asp:Label id="productThemeLabel" runat="server" Text="Product Theme:" CssClass="labelText"></asp:Label>
						</td>
						<td>
							<asp:DropDownList id="ddlProductTheme" runat="server" DataSourceID="productThemeDataSource" DataTextField="DisplayName" DataValueField="ThemeName"></asp:DropDownList>
						</td>
					</tr>
					<tr>
						<td colspan="2"><br /></td>
					</tr>
					<tr>
						<td colspan="2">
							<asp:Label id="productThemeInstructions1" runat="server" CssClass="dataText" Text="Selecting a product theme as the base for the customer theme allows the customer theme to inherit the look and feel of the base theme. It also ensures that all new features will work without requiring new styling."></asp:Label>
						</td>
					</tr>
					<tr>
						<td colspan="2">
							<asp:Label id="productThemeInstructions2" runat="server"  CssClass="labelText" Text="It is recommended that new themes inherit from a product theme. If you are unsure what to select consult with creative and operations leadership."></asp:Label>
						</td>
					</tr>
			   </table>
		 		<div class="clearfix editorfooter">
					<div class="fr">
						<asp:Button id="btnCompanySave"  runat="server"  Text="Save" OnClick="btnCompanySave_Click" OnClientClick="ShowLoading('Processing...', 0, this);"/>
						&nbsp;
						<asp:Button id="btnCancel" runat="server"  Text="Cancel" OnClick="btnCancel_Click" CausesValidation="False"/>
					</div>
				</div>
			</div>
		</div>
	</asp:Panel>
    <asp:Panel ID="pnlDone" runat="server" Visible="false">
        <asp:Button id="btnContinue" runat="server"  Text="Continue" OnClick="btnContinue_Click" CausesValidation="False" OnClientClick="ShowLoading('Saving Company...')"/>
    </asp:Panel>
</asp:Content>
