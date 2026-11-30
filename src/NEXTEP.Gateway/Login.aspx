<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="NEXTEP.Gateway.Login" Theme="NEXTEP" %>
<!DOCTYPE html>
<html>
<head runat="server">
	<title>Login</title>
	<meta http-equiv="X-UA-Compatible" content="IE=9,chrome=1" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
	<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
	<script src="Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>    

	
	<link href="/Images/Icons/apple-touch-icon-120x120.png" rel="apple-touch-icon" />
	<link href="/Images/Icons/apple-touch-icon-152x152.png" rel="apple-touch-icon" sizes="152x152" />
	<link href="/Images/Icons/apple-touch-icon-167x167.png" rel="apple-touch-icon" sizes="167x167" />
	<link href="/Images/Icons/apple-touch-icon-180x180.png" rel="apple-touch-icon" sizes="180x180" />
	<link href="/Images/Icons/icon-hires.png" rel="icon" sizes="192x192" />
	<link href="/Images/Icons/icon-normal.png" rel="icon" sizes="128x128" />	

</head> 
<body>
	<form id="frmLogin" runat="server">
		<div id="loaderContainer"></div>
		
		<section id="loginsec">
			 <div class="container">
				  
				 <div class="row">
					 <div class="col-md-12">
						 <div id="LoginLogo" clientidmode="Static" runat="server" data-toggle="tooltip" data-placement="auto"></div>
					 </div>
				 </div> 
			 </div>   

			<div class="container">
			 
				<asp:Login ID="pnlLogin" runat="server"
					PasswordRecoveryText="I forgot my password." PasswordRecoveryUrl="~/PasswordRecovery.aspx"
					RememberMeSet="False" UserNameLabelText="User Name / Email:" TitleText="" OnLoggedIn="pnlLogin_LoggedIn"
					OnLoggingIn="pnlLogin_LoggingIn" OnLoad="pnlLogin_Load" OnLoginError="pnlLogin_LoginError"
					OnPreRender="pnlLogin_PreRender" RenderOuterTable="false" DestinationPageUrl="~/Default.aspx">
					<TitleTextStyle />
					<InstructionTextStyle />
					<TextBoxStyle />
					<LayoutTemplate>
							<div class="row" id="LoginPanel">
								<div class="center-block" >
									<asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName" >User Name / Email:</asp:Label>
									<asp:TextBox ID="UserName" runat="server" Width="100%" CssClass="dataText form-control" placeholder="Email" ></asp:TextBox>
									<asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="UserName"
									Text="User Name is required." ToolTip="User Name is required." Display="Dynamic" EnableClientScript="false"  ValidationGroup="pnlLogin"></asp:RequiredFieldValidator>
									<br />
									
										<asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password"  >Password:</asp:Label>
										<asp:TextBox ID="Password" CssClass="dataText form-control" placeholder="Password" runat="server" TextMode="Password" Width="100%" 
											Font-Names="Trebuchet MS" Font-Size="9pt" ></asp:TextBox>
										<asp:RequiredFieldValidator ID="PasswordRequired" EnableClientScript="false" runat="server" ControlToValidate="Password"
										Text="Password is required." ToolTip="Password is required." Display="Dynamic"   ValidationGroup="pnlLogin"></asp:RequiredFieldValidator>
								
									<br />
									<asp:CheckBox ID="chkRememberMe" runat="server" Checked="False" Text="&nbsp; Remember Me" CssClass="dataText" />
									
									<p class="loginError">
										<asp:Label ID="lblLockout" Font-Names="'Roboto', Arial, Sans-Serif" Visible="false" runat="server" EnableViewState="False"
											Text="Too many failed log in attempts. Your account has been locked{0}"></asp:Label>
										<asp:Label ID="lblError" Font-Names="'Roboto', Arial, Sans-Serif" Visible="false" runat="server" EnableViewState="False" Text=""></asp:Label>

										<asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>
									</p>

									<asp:Button ID="LoginButton" runat="server" Text="Log In" CommandName="Login" Width="100%" Height="40px" Font-Bold="true"
										ValidationGroup="pnlLogin"  CausesValidation="true" OnClientClick="ShowLoading('Logging in...', 500, this);" />
								</div>
							</div>
							<div class="row">
								<div class="center-block">
									<div style="display:inline-block">
										<br />
										<asp:HyperLink ID="PasswordRecoveryLink" TabIndex="4" runat="server" NavigateUrl="~/PasswordRecovery.aspx" Font-Size="12px" Font-Bold="true">I forgot my password</asp:HyperLink>
										
										<br />
										<a href="#" id="supportlink" style="font-size: 12px; font-weight:bold; padding-bottom:40px">Support</a>
									</div>
								</div>
							</div>
					</LayoutTemplate>
				</asp:Login>

				<asp:Panel ID="pnlDuo" runat="server" CssClass="row" Visible="false" >				  
					<div class="center-block" style="min-width:100px; max-width:500px">
					   <iframe id="duo_iframe" width="100%" height="330" frameborder="0"></iframe>
					</div>
					<style>
					  #duo_iframe {
						width: 100%;
						min-width: 304px;
						max-width: 620px;
						height: 330px;
					  }
					</style>
					<script src="Scripts/Duo-Web-v1.min.js"></script>
					<script>
                        Duo.init({
                            'host': '<%= GetDuoHost() %>',
                            'sig_request': '<%= GetDuoSigRequest() %>',
                            'post_action': '<%= GetDuoPostAction() %>'
                        });
                    </script>
				</asp:Panel>
				<%--Activate Account Panel--%>

			 <asp:Panel ID="pnlOktaEnrollmentStart" runat="server" CssClass="row" Visible="false">
				 <div class="center-block" >
						<asp:Label ID="EnrollmentStartHeader" runat="server" >Secure Your Account</asp:Label>
						<br />
						<p >Use of this site requires two factor authentication to be configured. Would you like to proceed?</p>		
					</div>
					<div class="row">
						<div class="center-block">							
							<asp:Button ID="btnOktaStartEnrollment" runat="server" Text="Proceed" OnClick="OktaStartEnrollment" Width="100%" style="margin-bottom: 15px;"/>
							<asp:Button ID="btnOktaCancelEnrollment" runat="server"  Text="Cancel" OnClick="OktaCancelEnrollment" Width="100%" style="margin-bottom: 15px;"/>
							<br />
							<a href="#" id="supportlinkEnroll"  style="font-size: 12px; font-weight:bold; padding-bottom:40px">Support</a>
						</div>
					</div>
				</asp:Panel>

			<asp:Panel ID="pnlOktaEnrollmentType" runat="server" CssClass="row" Visible="false">
				 <div class="center-block" >
						<asp:Label ID="hdrEnrollmentType" runat="server">Secure Your Account</asp:Label>
						<br />
						<br />
						<p id="EnrollmentTypeText">Please select a method to confirm your account for now and in the future. You will be able to set up an addtional factor in your account settings.</p>		
					</div>
					<div class="row">
						<div class="center-block">							
							<asp:Button ID="btnEnrollmentEmail" runat="server" Text="Email Me A Code" OnClick="OktaRegisterEmail" Width="100%" style="margin-bottom: 15px;" />
							<asp:Button ID="bthEnrollmentSms" runat="server"  Text="Text Me A Code" OnClick="OktaRegisterSms" Width="100%" style="margin-bottom: 15px;" />
							<br />
							<a href="#" id="supportlinkEnrollType"  style="font-size: 12px; font-weight:bold; padding-bottom:40px">Support</a>
						</div>
					</div>
				</asp:Panel>

				<asp:Panel ID="pnlOktaActivate" runat="server" CssClass="row" Visible="false">
					<div class="center-block" >
						<asp:Label ID="ActivateMessageHeader" runat="server" >Authenticate your account</asp:Label>
						<br />
						<p runat="server" id="ActivateMessageText">For a secure experience, we've enrolled you into two factor Authentication. Please enter the code sent to your chosen delivery method confirm.</p>		
					</div>
					<div class="row">
						<div class="center-block">
							<asp:TextBox ID ="OktaActivateInput" runat="server" PlaceHolder="Enter Code" Width="100%" style="margin-bottom: 15px;"></asp:TextBox>
							<asp:Button ID="OktaActivate" runat="server" Text="Submit Code" OnClientClick="ShowLoading('Activating Factor...', 500, this);" OnClick="OktaActivateFactor" Width="100%" style="margin-bottom: 15px;"/>
							<asp:Button ID="oktaActivateResendbtn" runat="server"  Text="Resend Code" OnClientClick="ShowLoading('Resending Code...', 500, this);" OnClick="OktaRequestResendActivation" Width="100%" style="margin-bottom: 15px;"/>
							<asp:Label ID="OktaActivateErrorLabel" runat="server"  Visible="false" ForeColor="red" Width="100%">Invalid code please reenter your code</asp:Label>
							<br />
							<a href="#" id="supportlinkAct"  style="font-size: 12px; font-weight:bold; padding-bottom:40px">Support</a>
						</div>
					</div>
				</asp:Panel>


				<%--This is if you have both factors active and need to pick which sends--%>
				<asp:Panel ID="pnlOktaPhoneAdd" runat="server" CssClass="row" Visible="false">
					<div class="center-block" >
						<asp:Label ID="hdrOktaPhoneAdd" runat="server">Authenticate your account.</asp:Label>
						<br />
						<br />
						<p id="textOktaPhoneAdd">We noticed your account doesn't have a cell phone number on file. Please enter the cell phone number that you would like to enroll in two factor authentication. You will need to have this device near you to complete the process.</p>		
						<br />
						<asp:Label ID="lblUserPhone" runat="server" Text="Phone:" CssClass="labelText"></asp:Label>&nbsp; &nbsp; &nbsp;
						<asp:TextBox ID="txtUserPhoneAreaCode" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 3, event);" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="30px"></asp:TextBox>
						<asp:TextBox ID="txtUserPhonePrefix" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 3, event);" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
						<asp:TextBox ID="txtUserPhoneNumber" onKeyPress="javascript:NumericOnly();" onKeyUp="javascript:return autoTab(this, 4, event);" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="37px"></asp:TextBox>
						<asp:Label ID="txtUserPhoneError" runat="server"  Visible="false" ForeColor="red" Width="100%">Invalid phone number please enter a new one.</asp:Label>
						<br />
					</div>
					<div class="row">
						<div class="center-block">
							<asp:Button ID="btnAddPhone"  runat="server" Text="Save Phone" Width="100%" OnClick="OktaSavePhone" style="margin-bottom: 15px;"/>
							<asp:Button ID="btnCancel"  runat="server" Text="Cancel" Width="100%" OnClick="OktaCancelEnrollment" style="margin-bottom: 15px;" />
						</div>
					</div>
				</asp:Panel>


				<%--This is if you have both factors active and need to pick which sends--%>
				<asp:Panel ID="pnlOktaRequestChallenge" runat="server" CssClass="row" Visible="false">
					<div class="center-block" >
						<asp:Label ID="ChallengeRequestHeader" runat="server" >Authenticate your account.</asp:Label>
						<br />
						<p runat="server" id="ChallengeRequestText">Please select the method you would like to use to authenticate your account.</p>		
					</div>
					<div class="row">
						<div class="center-block">
							<asp:Button ID="reqestEmailChallenge"  runat="server" Text="Email Me A Code" Width="100%" CommandArgument="email" OnClientClick="ShowLoading('Sending Code...', 500, this);" OnClick="OktaRequestChallenge" style="display: none; margin-bottom: 15px;"/>
							<asp:Button ID="reqestSmsChallenge"  runat="server" Text="Text Me A Code" CommandArgument="sms" OnClientClick="ShowLoading('Sending Code...', 500, this);" OnClick="OktaRequestChallenge" style="display: none;" Width="100%"/>
						</div>
					</div>
				</asp:Panel>

				<%--This will verify the challenge from the above screen--%>
				<asp:Panel ID="pnlOktaVerifyChallenge" runat="server" CssClass="row" Visible="false">
					<div class="center-block">
						<asp:Label ID="ChallengeHeader" runat="server" >Authenticate Your Account</asp:Label>
						<br />
						<p runat="server" id="ChallengeText">Please complete autentication by entering the Code that sent to selected authentication method.</p>
					</div>
					<div class="row">
						<div class="center-block">
							<asp:TextBox ID="OktaVerifyInput" runat="server" PlaceHolder="Enter Code" style="margin-bottom: 5px;" Width="100%"></asp:TextBox>
						</div>
					</div>
					<div class="row">
						<div class="center-block">
							<asp:Button ID="OktaVerifyBtn"  style="margin-bottom: 5px;" runat="server" Text="Submit Code" OnClientClick="ShowLoading('Logging in...', 500, this);"			OnClick="OktaVerifyChallenge" Width="100%"/>
							<br />
							<asp:Button ID="oktaResendChallengeBtn"  runat="server" Text="Resend Code" OnClientClick="ShowLoading('Resending Code...', 500, this);" OnClick="OktaRequestChallenge" Width="100%"/>
							<br />
							<br />
							<a href="#" id="supportlinkval"  style="font-size: 12px; font-weight:bold; padding-bottom:40px">Support</a>
						</div>
					</div>
					<div class="row">
						<div class="center-block">
							<asp:Label ID="OktaVerifyErrorLabel" runat="server" Visible ="false" style="color: red;" Width="100%">Invalid Code: Please reenter your code or request a new one.</asp:Label>
						</div>
					</div>
				</asp:Panel>
			</div>
		</section>

		<div id="mobileappPromoContainer">
			<img src="Images/NextepPortal_Login_QRC.png" />
			<asp:LinkButton ID="pdfDownload" runat="server" OnClick="pdfDownload_onClick">Download the quick start guide</asp:LinkButton>
		</div>

		<div id="footer">
			<div class="container"">
                <span class="privacy-text copyrightText"><a style="color:white; margin-right: 15px;" href="https://www.nextepsystems.com/privacy" target="_blank">Privacy Policy</a></span>
				<span class="copyrightText">Copyright 2007 - 2022. <a style="color:white" href="http://www.nextepsystems.com" target="_blank">NEXTEP SYSTEMS - A Global Payments Company</a>. All rights reserved.</span>
				<span class="fr copyrightText"><a href="~/Licenses.html" target="_blank" runat="server"><span class="headerTextColor">Licenses</span></a></span>
			</div>
		</div>
	
	</form>

	<script type="text/javascript" src="Scripts/bootstrap-tooltip.js"></script>
</body>
</html>
