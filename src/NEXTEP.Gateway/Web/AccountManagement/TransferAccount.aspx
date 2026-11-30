<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransferAccount.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.TransferAccount" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Transfer Account</title>
    <link href="~/Style/site2015.css?2017" rel="stylesheet" type="text/css" /> 
    <script src="../../Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
</head>
<body style="width: 100%; height: 100%">
    <form id="form1" runat="server">

    <script type="text/javascript">
        function CloseAndRebind(args) {
         //   GetRadWindow().BrowserWindow.refreshGrid(args);
            GetRadWindow().close();
        }
        
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

            return oWindow;
        }

        function CloseWindow() {

            window.parent.reloadAccountGrid();

            var radWindow = GetRadWindow();
            if (radWindow) {
                radWindow.Close();
            }

            if (window.parent.hasOwnProperty("closeModal")) {
                console.debug("Closing parent modal.");
                window.parent.closeModal();
            }

        }


    </script>
    <div>
    <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
    <asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
    
     <asp:Panel ID="pnlStep1" runat="server" Height="100%" Width="100%">
        <table class="editorContainer" style="width: 100%; height: 100%">
            <tr>
                <td>
                   <asp:Label CssClass="labelText" ID="Label2" runat="server" Text="Enter the email address of the guest you wish to transfer this account to." />
                </td>
            </tr>
            <tr>
                <td style="padding-top:10px">
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="dataText" Width="300px"></asp:TextBox>
                    <asp:RegularExpressionValidator EnableClientScript="false"
                        ValidationExpression="[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?"
                        ControlToValidate="txtEmail" ID="emailval" Display="Dynamic" CssClass="labelText" ErrorMessage="Email Not in a Valid Format" runat="server"></asp:RegularExpressionValidator>
                    <asp:RequiredFieldValidator ID="emailReq" EnableClientScript="true" runat="server"
                        ControlToValidate="txtEmail" CssClass="labelText" Display="Dynamic" ErrorMessage="Email is required"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="padding-top:20px; height:100%">
                    <asp:Button ID="btnNext" runat="server" Text="Find Guest" CausesValidation="true" 
                        ClientIDMode="Static" UseSubmitBehavior="false" OnClick="btnNext_Click"/>
                     &nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClientClick="CloseWindow()"/>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlStep2" runat="server" Height="100%" Width="100%" Visible="false">
            <table class="editorContainer" style="width: 100%; height: 100%">
            <tr>
                <td colspan="2">
                   <asp:Label CssClass="labelText" ID="Label1" runat="server" Text="Guest found! Review the information and select 'Transfer Now' to move the account." />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label CssClass="labelText" ID="Label3" runat="server" Text="The following account(s):" />
                    <br />
                    <asp:Label CssClass="headerText" ID="lblAccountDetails" runat="server" Text="" />
                    <br />
                    <br />
                    <asp:Label CssClass="labelText" ID="Label4" runat="server" Text="Will be transfered from guest:" />
                    <br />
                    <asp:Label CssClass="headerText" ID="lblSourceGuest" runat="server" Text="" />
                    <br />
                    <br />
                    <asp:Label CssClass="labelText" ID="Label5" runat="server" Text="To guest:" />
                    <br />
                    <asp:Label CssClass="headerText" ID="lblDestGuest" runat="server" Text="" />
                    <br />
                </td>
            </tr>
            <tr id="trBalance" runat="server">
                <td>
                    <asp:Label CssClass="labelText" ID="lblBalanceLabel" runat="server" Text="Current Balance On Account:" />
                    <br />
                    <asp:Label CssClass="headerText" ID="lblBalance" runat="server" Text="" />
                    <br />
                    <br />
                    <asp:CheckBox ID="chkClearBalance" runat="server" Text="Clear Balance?" />
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnBack" runat="server" Text="Back" CausesValidation="false" 
                        ClientIDMode="Static" UseSubmitBehavior="false" OnClick="btnBack_Click"/>
                     &nbsp;
                    <asp:Button ID="btnTransfer" runat="server" Text="Transfer Now" CausesValidation="false" 
                        ClientIDMode="Static" UseSubmitBehavior="true" OnClick="btnTransfer_Click" OnClientClick="return confirm('Are you sure you want to transfer the account to this guest? Press OK to transfer now');"/>
                     &nbsp;
                    <asp:Button ID="btnCancel2" runat="server" Text="Cancel" CausesValidation="False" OnClientClick="CloseWindow()"/>
                </td>
            </tr>
        </table>
        </asp:Panel>
        </div>
    </form>
</body>
</html>
