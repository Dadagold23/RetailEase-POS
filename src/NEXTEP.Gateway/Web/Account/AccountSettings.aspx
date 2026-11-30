<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="AccountSettings.aspx.cs" Inherits="NEXTEP.Gateway.Web.Account.AccountSettings" Title="Account Settings" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

	<div id="standardNav" runat="server" class="row">
		<div class="col-sm-12 btn-group" >
			<asp:Button ID="btnSettings" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="SETTINGS" OnClick="btnSettings_Click" />
			<asp:Button ID="btnMFA" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="MULTIFACTOR" OnClick="btnMFA_Click" />
		</div>
	</div>
	<div class="editorContainer" style="width: 100%;">
		<div class="editorTitle">
			<asp:Label ID="lblTitle" Width="100%" runat="server" Text="Edit Your Account Settings" CssClass="editorTitleText"></asp:Label></div>
		<div>
			<asp:Label ID="lblError" runat="server" CssClass="labelText Red" Text=""></asp:Label>
			<asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="labelText Red" />
		</div>
		<div class="editor">
			<table id="tblSettings" runat="server">
				<tr>
					<td>
						<asp:Label ID="lblUserFirstName" runat="server" Text="First Name:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserFirstName" runat="server" CssClass="dataText" MaxLength="10" Columns="25" Font-Size="10pt"></asp:TextBox>
						<asp:RequiredFieldValidator ID="rfvUserFirstName" runat="server" ControlToValidate="txtUserFirstName"
							CssClass="labelText" ErrorMessage="First name is required. Please enter your first name.">*</asp:RequiredFieldValidator>
					</td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserLastName" runat="server" Text="Last Name:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserLastName" runat="server" CssClass="dataText" MaxLength="10" Columns="25" Font-Size="10pt"></asp:TextBox>
						<asp:RequiredFieldValidator ID="rfvUserLastName" runat="server" ControlToValidate="txtUserLastName"
							CssClass="labelText" ErrorMessage="Last name is required. Please enter your last name.">*</asp:RequiredFieldValidator>
					</td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserAddressLine1" runat="server" Text="Address Line 1:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserAddressLine1" runat="server" CssClass="dataText" MaxLength="50" Columns="50"></asp:TextBox>
						<%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtUserAddressLine1"
							CssClass="labelText" ErrorMessage="Address Line 1 is required.">*</asp:RequiredFieldValidator>--%>

					</td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserAddressLine2" runat="server" Text="Address Line 2:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserAddressLine2" runat="server" CssClass="dataText" MaxLength="50" Columns="50"></asp:TextBox></td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserCity" runat="server" Text="City:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserCity" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox>
						<%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtUserCity"
							CssClass="labelText" ErrorMessage="City is required.">*</asp:RequiredFieldValidator>--%>
					</td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserState" runat="server" Text="State:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:DropDownList ID="ddlUserStateProvince" runat="server" DataSourceID="StateProvinceDataSource" CssClass="labelText"
							DataTextField="Description" DataValueField="Abbreviation" Font-Size="10pt">
						</asp:DropDownList><asp:SqlDataSource ID="StateProvinceDataSource" runat="server"
							SelectCommand="SELECT [Abbreviation], [Description], [Sequence] FROM [StateProvince] ORDER BY [Sequence]"></asp:SqlDataSource>
					</td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserPostalCode" runat="server" Text="Postal Code:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserPostalCode" runat="server" CssClass="dataText" MaxLength="10" Columns="10"></asp:TextBox>
		<%--				<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtUserPostalCode"
							CssClass="labelText" ErrorMessage="Postal Code is required.">*</asp:RequiredFieldValidator>--%>
					</td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserCountry" runat="server" Text="Country:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserCountry" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox></td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserPhone" runat="server" Text="Phone:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserPhoneAreaCode" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 3, event);" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="30px"></asp:TextBox>
						<asp:TextBox ID="txtUserPhonePrefix" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 3, event);" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
						<asp:TextBox ID="txtUserPhoneNumber" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 4, event);" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox></td>
				</tr>
				<tr>
					<td>
						<asp:Label ID="lblUserSMS" runat="server" Text="SMS:" CssClass="labelText"></asp:Label></td>
					<td>
						<asp:TextBox ID="txtUserSMSAreaCode" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 3, event);" runat="server" CssClass="dataText" MaxLength="3" Columns="35" Width="30px"></asp:TextBox>
						<asp:TextBox ID="txtUserSMSPrefix" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 3, event);" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
						<asp:TextBox ID="txtUserSMSNumber" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 4, event);" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>&nbsp;
					</td>
				</tr>

			</table>


			<table id="tblMFA" runat="server">	
				<tr>
					<td style="padding:5px">
						<asp:Label runat="server" Font-Bold="true" CssClass="labelText" ID="Label2">Delivery Method</asp:Label>
					</td>
					<td style="width:145px;">
						<asp:Label runat="server" Font-Bold="true"  ID="Label1" CssClass="labelText">Current Status</asp:Label>
					</td>
					<td>
						<asp:Label runat="server" Font-Bold="true"  ID="Label3" CssClass="labelText">Change Status</asp:Label>
					</td>
				</tr>
				<tr>
					<td style="padding:5px">
						<asp:Label runat="server" CssClass="labelText">Email Delivery</asp:Label>
					</td>
					<td>
						<asp:Label runat="server" Font-Bold="true" ForeColor="red" ID="EmailFactorStatus" CssClass="labelText">INACTIVE</asp:Label>
					</td>
					<td>
						<asp:Button ID="ResetEmailFactorBtn" runat="server" Text="Disable" Visible="false" CssClass="labelText" OnClientClick="return confirm('Are you sure you want to disable this delivery option?')" OnClick="ResetSingleFactorForUser"/>
						<asp:Button ID="EnrollEmailFactorBtn" runat="server" Text="Activate" CssClass="labelText" OnClick="EnrollFactorForUser"/>
					</td>
				</tr>
				<tr>
					<td style="padding:5px">
						<asp:Label runat="server" CssClass="labelText">SMS Delivery</asp:Label>
					</td>
					<td>
						<asp:Label runat="server" Font-Bold="true" ForeColor="red" ID="SmsFactorStatus" CssClass="labelText">INACTIVE</asp:Label>
					</td>
					<td>
						<asp:Button ID="ResetSmsFactorBtn" runat="server" Visible="false" Text="Disable" CssClass="labelText" OnClientClick="return confirm('Are you sure you want to disable this delivery option?')" OnClick="ResetSingleFactorForUser"/>
						<asp:Button ID="EnrollSmsFactorBtn" runat="server" Text="Activate" CssClass="labelText" OnClick="EnrollFactorForUser"/>
					</td>
				</tr>
				<tr>
					<td style="padding:5px">
						<asp:Button ID="ResetAllFactorsBtn" CssClass="labelText" Text="Disable All Delivery Options" runat="server" Width="210px" OnClientClick="return confirm('Reseting all factors will log you out of this system. You will need to re-enroll on next login.')" OnClick="ResetAllFactors_Click"/>
					</td>
				</tr>
				<tr>
					<td style="padding:5px">
						<asp:Label ID="SmsEnrollError" runat="server" Text="Please add and save a valid SMS number to your account, before activating the SMS delivery option." ForeColor="red" Visible="false"></asp:Label>
					</td>
				</tr>
			</table>

			<table id="tblActivate" runat="server" visible="false">	
				<tr>
					<td style="padding:5px">
						<asp:Label runat="server" Font-Bold="true" CssClass="labelText" ID="lblActivate"></asp:Label>
					</td>
				</tr>
				<tr>
					<td style="padding:5px">
						<asp:TextBox ID ="OktaActivateInput" runat="server" PlaceHolder="Enter Code" Width="100%" style="margin-bottom: 15px;"></asp:TextBox>
					</td>
					<td>						
						<asp:Button ID="OktaActivate" runat="server" Text="Submit Code" OnClientClick="ShowLoading('Activating Factor...', 500, this);" OnClick="OktaActivateFactor" Width="100%" style="margin-bottom: 15px;"/> <br />
						<asp:Button ID="oktaActivateResendbtn" runat="server"  Text="Resend Code" OnClientClick="ShowLoading('Resending Code...', 500, this);" OnClick="OktaRequestResendActivation" Width="100%" style="margin-bottom: 15px;"/>
						<asp:Label ID="OktaActivateErrorLabel" runat="server"  Visible="false" ForeColor="red" Width="100%">Invalid code please reenter your code</asp:Label>
					</td>
				</tr>
			</table>	
		</div>
		<div class="clearfix editorfooter">
			<div class="fr">
				<asp:Button ID="btnChangePassword" runat="server" Text="Change Password" CausesValidation="False" OnClick="btnChangePassword_Click" />
				&nbsp;
				<asp:Button ID="btnUserSave" runat="server" Text="Save" OnClick="btnUserSave_Click" />
			</div>
		</div>
	</div>

</asp:Content>
