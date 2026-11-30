<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PasswordRecovery.aspx.cs" Inherits="NEXTEP.Gateway.PasswordRecovery"  Theme="NEXTEP" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Password Recovery</title>
    <meta http-equiv="X-UA-Compatible" content="IE=9,chrome=1" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
	<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <script src="Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
</head>
<body>
	<form id="frmPasswordRecovery" runat="server">
    <section id="loginsec">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <div id="LoginLogo" clientidmode="Static" runat="server" ></div>
                    <div class="center-block"  >
                        <h3 style="text-align:center">Forgot Your Password?</h3>
                        <br />
                        <label class="labelText" style="text-align:center">Enter your User Name to receive your password</label>
                        <br />
                        <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName" CssClass="labelText" >User Name / Email:</asp:Label>
						
                        <asp:TextBox ID="UserName" runat="server" CssClass="dataText form-control" Width="100%" MaxLength="200"></asp:TextBox>
							<asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="UserName"
								ErrorMessage="User Name is required." ToolTip="User Name is required." Display="Dynamic" ValidationGroup="pnlPasswordRecovery">User Name / Email is required</asp:RequiredFieldValidator>
                        <br />
                        <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>

                        <br />
                        <asp:Button ID="SubmitButton" runat="server"   Width="100%"  Height="40px"
								Text="Submit" ValidationGroup="pnlPasswordRecovery" 
								onclick="SubmitButton_Click" />
                    </div>
                </div>
            </div> 
            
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
