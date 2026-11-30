<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Users" Title="Users" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/WebControls/CompanyDropdown.ascx" TagName="CompanyDropdown" TagPrefix="uc1" %>
<%@ Register Src="~/WebControls/LocationDropdown.ascx" TagName="LocationDropdown" TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
    <script type="text/javascript">

        _resizeGrid = '<%= dgUsers2.ClientID %>';
        _resizeGridOffset = 50;


        function setYearCommision(sender, eventArgs) {

            var jan = $find("txtJan");
            var feb = $find("txtFeb");
            var mar = $find("txtMar");
            var apr = $find("txtApr");
            var may = $find("txtMay");
            var jun = $find("txtJun");
            var jul = $find("txtJuly");
            var aug = $find("txtAug");
            var sep = $find("txtSept");
            var oct = $find("txtOct");
            var nov = $find("txtNov");
            var dec = $find("txtDec");
            var total = $("#lblTotalQuota");

            try {
                var ot = (jan.get_value()
                    + feb.get_value()
                    + mar.get_value()
                    + apr.get_value()
                    + may.get_value()
                    + jun.get_value()
                    + jul.get_value()
                    + aug.get_value()
                    + sep.get_value()
                    + oct.get_value()
                    + nov.get_value()
                    + dec.get_value()
                ).toLocaleString();
                total.html("$" + ot);
            } catch (e) {
                total.html("$0");
            }
        }
    </script>

	<asp:Panel ID="pnlList" runat="server" Visible="false" DefaultButton="btnSearch">

		<div class="pageToolbar" id="searchCriteria">
			<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>
			&nbsp;
			<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
			&nbsp;
			<asp:Label ID="Label4" runat="server" CssClass="toolbarText" Text="Filter:"/>
			&nbsp;
			<asp:DropDownList ID="dlFilter" runat="server">
				<asp:ListItem Text="Active" Value="0"></asp:ListItem>
				<asp:ListItem Text="Locked Out" Value="1"></asp:ListItem>
				<asp:ListItem Text="Inactive" Value="2"></asp:ListItem>
				<asp:ListItem Text="All Users" Value="3"></asp:ListItem>
			</asp:DropDownList>
			&nbsp;
            <asp:Label ID="Label7" runat="server" CssClass="toolbarText" Text="Sales Reps Only:"/>
			&nbsp;
            <asp:CheckBox ID="chkSearchSalesReps" runat="server" ToolTip="" Text="" />
            &nbsp;
            
			<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click"/>

			<input id="HiddenBox" type="text" style="visibility:hidden; display: none;" />
		</div>

		<div class="editor">
			<telerik:RadGrid ID="dgUsers2" runat="server" AllowSorting="true" AllowPaging="false" OnItemCommand="dgUsers_RowCommand" OnPreRender="dgUsers_PreRender">
				<ClientSettings>
					<Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
                
				<MasterTableView DataKeyNames="UserID, CompanyId" AllowSorting="true" >
					<Columns>
						<telerik:GridTemplateColumn HeaderText="Name" SortExpression="LastName" >
							<ItemTemplate>
								<asp:LinkButton ID="lnkUserEdit" runat="server" CausesValidation="false" CommandName="EditUser" Text='<%# Eval("LastName") + ", " + Eval("FirstName") %>' CommandArgument='<%# Eval("UserId") + "," + Eval("UserName")%>'></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle Width="170px" />
							<HeaderStyle Width="170px" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="UserName" HeaderText="User Name / Email" SortExpression="UserName" >
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="Company" HeaderText="Company" SortExpression="Company" >
							<ItemStyle Width="100px" />
							<HeaderStyle Width="100px" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn HeaderText="Security Profile" SortExpression="SecurityProfileName" UniqueName="SecurityProfile">
							<ItemTemplate>
								<asp:LinkButton ID="lnkSecurityProfiles" runat="server" CausesValidation="false" CommandName="SecurityProfiles"
									Text='<%# Eval("SecurityProfileName") %>' CommandArgument='<%# Eval("SecurityProfileId") %>' Visible='true' ></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle Width="12px" />
							<HeaderStyle Width="120px" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ID="lnkUserLocations" runat="server" CausesValidation="false" CommandName="UserLocations"
									Text="Revenue Centers" CommandArgument='<%# Eval("UserId") + "," + Eval("UserName")%>'></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle Width="75px" />
							<HeaderStyle Width="75px" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:LinkButton ID="lnkUserCopy" runat="server" CausesValidation="false" CommandName="CopyUser"
									Text="Copy" CommandArgument='<%# Eval("UserId") + "," + Eval("UserName")%>'></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle Width="50px" />
							<HeaderStyle Width="50px" />
						</telerik:GridTemplateColumn>

                         <telerik:GridTemplateColumn HeaderText="Approver">
							<ItemTemplate>
                                <asp:Image ID="imgApprovalUser" runat="server" Visible='<%# Eval("IsApprovalUser") %>' ImageUrl="~/Images/Checked.png" AlternateText="Approving" ToolTip="User received revenue center approval requests for all revenue centers they are approved for." />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" />
                            <ItemStyle Width="60px" />
							<HeaderStyle Width="60px" />
						</telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Locked">
							<ItemTemplate>
                                <asp:Image ID="imgLockedOUt" runat="server" Visible='<%# Eval("IsLockedOut") %>' ImageUrl="~/Images/Checked.png" AlternateText="Locked Out" ToolTip="User is locked out of mynextep." />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" />
                            <ItemStyle Width="50px" />
							<HeaderStyle Width="50px" />
						</telerik:GridTemplateColumn>

                         <telerik:GridTemplateColumn HeaderText="Is Sales">
							<ItemTemplate>
                                <asp:Image ID="imgSalesRep" runat="server" Visible='<%# ((bool)Eval("IsSalesRep"))  && HasSalesPermission() %>' ImageUrl="~/Images/Checked.png" AlternateText="Sales Rep" ToolTip="NEXTEP Sales Rep" />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" />
                            <ItemStyle Width="50px" />
							<HeaderStyle Width="50px" />
						</telerik:GridTemplateColumn>


						<telerik:GridBoundColumn DataField="CompanyId" Visible="false" ></telerik:GridBoundColumn>

					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>

		<div class="editorfooter">
			<asp:Button id="btnAddUser" runat="server" Text="Add New User" OnClick="btnAddUser_Click"/>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" Visible="false">

         <asp:Panel CssClass="row" ID="divTabs" runat="server">
            <div class="col-md-12 btn-group">
                <asp:Button ID="btnUserTab" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="USER"
                    OnClick="btnUserTab_Click" />

                <asp:Button ID="btnSalesTab" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="SALES"
                    OnClick="btnSalesTab_Click" />
            </div>
        </asp:Panel>
		<div class="row">
			&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label id="lblMfaNotification" runat="server" Text="" CssClass="labelHeaderText" Visible="false" ></asp:Label>
		</div>
         <div class="row">

            <div class="col-md-12">
			    <div class="editorContainer">
				    <div class="editorTitle"><asp:Label ID="lblTitle" runat="server" Text="" CssClass="editorTitleText"></asp:Label></div>
				    <div class="editor">
                        <asp:Panel ID="tabEdit" runat="server">
                            <table>
						    <tr>
							    <td><asp:Label id="lblUserName" runat="server" Text="User Name/Email" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserName" runat="server" MaxLength="100" Columns="50" CssClass="dataText"></asp:TextBox>
								    <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName"
									    CssClass="labelText" Display="None" ErrorMessage="User name is required and must be an email address. Please enter a valid User name.">*</asp:RequiredFieldValidator>
							    <asp:RegularExpressionValidator ID="revUserName" runat="server" ControlToValidate="txtUserName" CssClass="labelText" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="User name must be a valid email address." Text=" " Display="None"></asp:RegularExpressionValidator>
								    <cc1:ValidatorCalloutExtender ID="vceUserName1" runat="server" TargetControlID="rfvUserName">
								    </cc1:ValidatorCalloutExtender>
								    <cc1:ValidatorCalloutExtender ID="vceUserName2" runat="server" TargetControlID="revUserName">
								    </cc1:ValidatorCalloutExtender>
							    </td>
						    </tr>
                            <tr id="trDomainUser" runat="server">
							    <td><asp:Label id="Label5" runat="server" Text="Domain User Name:" CssClass="labelText"></asp:Label></td>
							    <td>
                                    <asp:TextBox ID="txtDomainUserName" runat="server" MaxLength="100" Columns="50" CssClass="dataText" ToolTip="Optional, if not set then the first part of the email (before the @) is used as the user name when authenticating against a domain"></asp:TextBox>
							    </td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserFirstName" runat="server" Text="First Name:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserFirstName" runat="server" CssClass="dataText" MaxLength="30" Columns="25" too></asp:TextBox>
								    <asp:RequiredFieldValidator ID="rfvUserFirstName" runat="server" ControlToValidate="txtUserFirstName"
									    CssClass="labelText" ErrorMessage="First name is required. Please enter the user's first name.">*</asp:RequiredFieldValidator>
								    <cc1:ValidatorCalloutExtender ID="vceUserFirstName" runat="server" TargetControlID="rfvUserFirstName">
								    </cc1:ValidatorCalloutExtender>
                                
							    </td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserLastName" runat="server" Text="Last Name:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserLastName" runat="server" CssClass="dataText" MaxLength="30" Columns="25"></asp:TextBox>
								    <asp:RequiredFieldValidator ID="rfvUserLastName" runat="server" ControlToValidate="txtUserLastName"
									    CssClass="labelText" ErrorMessage="Last name is required. Please enter the user's last name.">*</asp:RequiredFieldValidator>
								    <cc1:ValidatorCalloutExtender ID="vceUserLastName" runat="server" TargetControlID="rfvUserLastName">
								    </cc1:ValidatorCalloutExtender>
							    </td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserAddressLine1" runat="server" Text="Address Line 1:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserAddressLine1" runat="server" CssClass="dataText" MaxLength="50" Columns="50"></asp:TextBox></td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserAddressLine2" runat="server" Text="Address Line 2:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserAddressLine2" runat="server" CssClass="dataText" MaxLength="50" Columns="50"></asp:TextBox></td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserCity" runat="server" Text="City:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserCity" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox></td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserState" runat="server" Text="State:" CssClass="labelText"></asp:Label></td>
							    <td>
								    <asp:DropDownList ID="ddlUserStateProvince" runat="server" DataSourceID="StateProvinceDataSource" CssClass="labelText"
									    DataTextField="Description" DataValueField="Abbreviation" >
								    </asp:DropDownList><asp:SqlDataSource ID="StateProvinceDataSource" runat="server"
									    SelectCommand="SELECT [Abbreviation], [Description], [Sequence] FROM [StateProvince] ORDER BY [Sequence]">
								    </asp:SqlDataSource>
							    </td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserPostalCode" runat="server" Text="Postal Code:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserPostalCode" runat="server" CssClass="dataText" MaxLength="10" Columns="10"></asp:TextBox></td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserCountry" runat="server" Text="Country:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserCountry" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox></td>
						    </tr>
						    <tr>
							    <td><asp:Label ID="lblUserPhone" runat="server" Text="Phone:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserPhoneAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="30px" ></asp:TextBox>
								    <asp:TextBox ID="txtUserPhonePrefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
								    <asp:TextBox ID="txtUserPhoneNumber" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox></td>
						    </tr>
						    <tr>
							    <td><asp:Label ID="lblUserSMS" runat="server" Text="SMS:" CssClass="labelText"></asp:Label></td>
							    <td><asp:TextBox ID="txtUserSMSAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="35" Width="30px"></asp:TextBox>
								    <asp:TextBox ID="txtUserSMSPrefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
								    <asp:TextBox ID="txtUserSMSNumber" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>&nbsp;
								    <asp:Button ID="lnkUserSMS" runat="server"  Text="Send Test" OnClick="lnkUserSMS_Click" CausesValidation="False" />
							    </td>
						    </tr>
						    <tr>
							    <td><asp:Label id="Label2" runat="server" Text="Security Profile:" CssClass="labelText"></asp:Label></td>
							    <td>
								    <asp:DropDownList ID="ddlSecurityProfile" runat="server" CssClass="labelText"
									    DataTextField="Name" DataValueField="SecurityProfileId" AppendDataBoundItems="true" >
								    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlSecurityProfile"
									    CssClass="labelText" InitialValue="-1" ErrorMessage="Security Profile is required.">*</asp:RequiredFieldValidator>
								
							    </td>
						    </tr>

                            <tr>
						        <td><asp:Label id="Label8" runat="server" Text="Password Policy:" CssClass="labelText"></asp:Label></td>
						        <td class="auto-style1">
							        <asp:DropDownList ID="ddlPasswordPolicy" runat="server" CssClass="labelText"
								        DataTextField="Name" DataValueField="PasswordPolicyId" Enabled="false" />							        
						        </td>
					        </tr>

						    <tr>
							    <td><asp:Label id="Label3" runat="server" Text="Approving User:" CssClass="labelText"></asp:Label></td>
							    <td><asp:CheckBox ID="chkIsApprover" runat="server" ToolTip="Check to allow this user to approve revenue center access requests for other users of this company. This user will receive emails and be able to approve/deny pending revenue center access rights." /></td>
						    </tr>
													
						    <tr>
							    <td><asp:Label id="lblUserActive" runat="server" Text="Active:" CssClass="labelText"></asp:Label></td>
							    <td><asp:CheckBox ID="chkUserActive" runat="server" /></td>
						    </tr>
						    <tr>
							    <td><asp:Label id="lblUserLockedOut" runat="server" Text="Locked Out:" CssClass="labelText"></asp:Label></td>
							    <td><asp:CheckBox ID="chkUserLockedOut" runat="server" /></td>
						    </tr>
						    <tr>
							    <td><asp:Label id="Label1" runat="server" Text="Report Subscriptions:" CssClass="labelText"></asp:Label></td>
							    <td><asp:CheckBox ID="chkWeeklySummaryByOrigin" runat="server" CssClass="labelText" Text="Weekly Summary Report By Origin" /></td>
						    </tr>
                            <tbody id="tbSales" runat="server">
                                <tr>
							        <td><asp:Label id="Label6" runat="server" Text="Sales Rep:" CssClass="labelText"></asp:Label></td>
							        <td><asp:CheckBox ID="chkSalesRep" runat="server" ToolTip="" AutoPostBack="true" OnCheckedChanged="chkSalesRep_CheckedChanged" /></td>
						        </tr>

                                <tr id="trCommission" runat="server">
                                    <td>
                                        <asp:Label ID="Label16" runat="server" CssClass="labelText" Text="Commission:" />&nbsp;</td>
                                    <td>
                                        <telerik:RadNumericTextBox Width="100px" ID="txtCommission" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                                            MaxValue="100" Type="Percent" CssClass="dataText">
                                            <NumberFormat DecimalDigits="2" />
                                        </telerik:RadNumericTextBox>
                                    </td>
                                </tr>
                            </tbody>
					    </table>
                        </asp:Panel>
                        <asp:Panel ID="tabSales" runat="server">
                            <!-- shove sales data into here -->
                            <telerik:RadGrid ID="grdSales" runat="server"
                                Width="100%" AllowPaging="true" AllowSorting="false"
                                OnNeedDataSource="grdSales_NeedDataSource"
                                OnDeleteCommand="grdSales_DeleteCommand"
                                OnInsertCommand="grdSales_InsertCommand"
                                OnUpdateCommand="grdSales_UpdateCommand"
                                PageSize="100"
                                GridLines="Horizontal"
                                EnableEmbeddedSkins="false"
                                AllowFilteringByColumn="false"
                                Skin="NEXTEP"
                                OnItemCommand="grdSales_ItemCommand"
                                ShowFooter="false"
                                AllowMultiRowEdit="false">

                                <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
                                    AutoGenerateColumns="false" DataKeyNames="UserSalesQuotaId" BorderStyle="None"
                                    InsertItemPageIndexAction="ShowItemOnLastPage" EditMode="EditForms"
                                    InsertItemDisplay="Bottom"
                                    Enabled="<%# (CurrentUser.GetRights(NEXTEP.Gateway.Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) != NEXTEP.Gateway.Common.Enumerations.PermissionRights.None) %>">
                                    <Columns>

                                        <telerik:GridTemplateColumn HeaderText="Year" SortExpression="Year" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit" CommandName="Edit" CausesValidation="False" CommandArgument='<%# Eval("UserSalesQuotaId") %>' Width="120px" runat="server" Text='<%# Eval("Year") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn DataField="TotalQuota" HeaderText="Yearly Quota"
                                            SortExpression="TotalQuota" UniqueName="TotalQuota"
                                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                                            FooterStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%# "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "TotalQuota").ToString()).ToString("##,###,###") %>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                    <CommandItemSettings AddNewRecordText="Add Year" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />

                                    <EditFormSettings UserControlName="SalesRepQuotaEdit.ascx" 
                                        EditFormType="WebUserControl" 
                                        InsertCaption="Add Year"
                                        EditColumn-UpdateText="Edit">
                                    </EditFormSettings>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </asp:Panel>
				    </div>
				    <div class="clearfix editorfooter">
					    <div class="fr">
						    <asp:Button ID="btnCreateDuoByPass" runat="server"  Text="Email Duo Bypass Code" OnClientClick='return confirm("Email a Duo bypass code for this user? They can use this code to log in for 24 hours.")' OnClick="btnCreateDuoByPass_Click" CausesValidation="False" />
						    &nbsp;
                            <asp:Button ID="btnUserResetPassword" runat="server"  Text="Reset Password" OnClientClick='return confirm("Are you sure you want to reset the password for this user?")' OnClick="btnUserResetPassword_Click" CausesValidation="False" />
						    &nbsp;
							<asp:Button ID="btnUserResetAllFactors" runat="server" Text="Reset MFA Factors" OnClientClick='return confirm("Are you sure you want to reset the password for this user?")' OnClick="btnUserResetAllFactors_Click" CausesValidation="False" />
							&nbsp;
							<asp:Button ID="btnUserUnlockOkta" runat="server" Text="Unlock MFA Account" OnClientClick='return confirm("Are you sure you want to unlock the okta account for this user?")' OnClick="btnUserUnlockOkta_Click" CausesValidation="False" />
							&nbsp;						    
						    <asp:Button ID="btnSendWelcome" runat="server"  Text="Save and Send Welcome" OnClientClick='return confirm("Send this user the auto generated welcome email? If the password authentication for this company is not Duo or Active Directory, then the user will also receive a new password. nextepsupport@globalpay.com will be copied on the email.")' OnClick="btnSendWelcome_Click" CausesValidation="False" />
						    &nbsp;
						    <asp:Button id="btnUserSave" runat="server" Text="Save"  OnClick="btnUserSave_Click"/>
						    &nbsp;
						    <asp:Button id="btnUserCancel" runat="server" Text="Cancel"  OnClick="btnUserCancel_Click" CausesValidation="False"/>
					    </div>
				    </div>
			    </div>
             </div>
        </div>
	</asp:Panel>
</asp:Content>