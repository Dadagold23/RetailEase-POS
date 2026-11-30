<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="NEXTEP.Gateway.ChangePassword" Theme="NEXTEP" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Change Password</title>
	<meta http-equiv="X-UA-Compatible" content="IE=9,chrome=1" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
	<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <script src="Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
</head>
<body>
    <form id="frmPasswordRecovery" runat="server">

    <div id="loaderContainer"></div>

    <section id="loginsec">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <div id="LoginLogo" clientidmode="Static" runat="server" ></div>
                     <div class="center-block"  >
                        <h3 style="text-align:center">Change Your Password</h3>
                            <asp:Label ID="CurrentPasswordLabel" runat="server" CssClass="labelText" AssociatedControlID="CurrentPassword"
                                >Password:</asp:Label>
                            <asp:TextBox ID="CurrentPassword" CssClass="dataText form-control" runat="server"  
                                TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CurrentPasswordRequired" runat="server" ControlToValidate="CurrentPassword"
                                ErrorMessage="Password is required." ToolTip="Password is required." Display="Dynamic" ValidationGroup="ChangeUserPassword">Password is required.</asp:RequiredFieldValidator>
                        
                            
                            <asp:Label  ID="NewPasswordLabel" runat="server" CssClass="labelText" AssociatedControlID="NewPassword">New Password:</asp:Label>
                            <asp:TextBox ID="NewPassword" runat="server" CssClass="dataText form-control"
                                TextMode="Password"></asp:TextBox> 
                            <asp:RequiredFieldValidator ID="NewPasswordRequired" Display="Dynamic" runat="server" ControlToValidate="NewPassword"
                                ErrorMessage="New Password is required." ToolTip="New Password is required."
                                ValidationGroup="ChangeUserPassword">New Password is required</asp:RequiredFieldValidator>
                        
                            <asp:Label  CssClass="labelText" ID="ConfirmNewPasswordLabel" runat="server" AssociatedControlID="ConfirmNewPassword">Confirm New Password:</asp:Label>
                            <asp:TextBox ID="ConfirmNewPassword" runat="server"  CssClass="dataText form-control" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="ConfirmNewPasswordRequired" runat="server" ControlToValidate="ConfirmNewPassword"
                                ErrorMessage="Confirm New Password is required." Display="Dynamic" ToolTip="Confirm New Password is required."
                                ValidationGroup="ChangeUserPassword">Confirm New Password is required.</asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="NewPasswordCompare" runat="server" ControlToCompare="NewPassword"
                                ControlToValidate="ConfirmNewPassword" Display="Dynamic" ErrorMessage="The Confirm New Password must match the New Password entry."
                                ValidationGroup="ChangeUserPassword" Font-Size="13px" ></asp:CompareValidator>

                             <br />
                            <asp:Label ID="InfoText" runat="server" EnableViewState="True" CssClass="labelText" Text="Per the password policy your password must be changed every {0} days. Your new password must not match your last {1} passwords" Visible="False"></asp:Label>
                      
                            <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>
                
                            <asp:Button ID="ChangePasswordPushButton" runat="server" CommandName="ChangePassword"  Height="40px"
                                Text="Change Password"  Width="100%"
                                ValidationGroup="ChangeUserPassword" onclick="ChangePasswordPushButton_Click" />
                            <br />
                            <asp:Button ID="CancelPushButton" runat="server" CausesValidation="False" CommandName="Cancel" Height="40px"
                                Text="Cancel" OnLoad="CancelPushButton_Load" onclick="CancelPushButton_Click"  Width="100%" />
                            <br />
                            <asp:LoginView ID="LoginView1" runat="server" OnLoad="LoginView1_Load">
                                <LoggedInTemplate>
                                    <asp:Label ID="lblcurrentlogin" runat="server" EnableViewState="false" OnLoad="lblcurrentlogin_Load">You are currently logged in as: </asp:Label>&nbsp;
                                    <asp:LoginStatus ID="LoginStatus1" runat="server" OnLoggingOut="LoginStatus1_LoggingOut" OnLoggedOut="LoginStatus1_LoggedOut" />
                                </LoggedInTemplate>
                            </asp:LoginView>
                         </div>
                </div>
            </div> 
            
        </div>   

        <div class="container">
        </div>
     </section>


    <div id="footer">
		<div class="container"">
			<span class="privacy-text copyrightText"><a style="color:white; margin-right: 15px;" href="https://www.nextepsystems.com/privacy" target="_blank">Privacy Policy</a></span>
			<span class="copyrightText">Copyright 2007 - 2022. <a style="color:white" href="http://www.nextepsystems.com" target="_blank">NEXTEP SYSTEMS - A Global Payments Company</a>. All rights reserved.</span>
			<span class="fr copyrightText"><a href="~/Licenses.html" target="_blank" runat="server"><span class="headerTextColor">Licenses</span></a></span>
		</div>
	</div>
     
    </form>

	<script type="text/javascript" src="Scripts/bootstrap-tooltip.js"></script>
	<script type="text/javascript"> $(function () { $('#LoginLogo').tooltip(); });</script>
</body>
</html>
