<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditOnlineOrderingURL.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.EditOnlineOrderingURL" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Style/bootstrap.css" rel="stylesheet" />
    <link href="~/Style/site2015.css?2017" rel="stylesheet" type="text/css" />
    <title></title>
    <script>
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow)
                oWindow = window.radWindow;
            else if (window.frameElement.radWindow)
                oWindow = window.frameElement.radWindow;
            return oWindow;
        }
        function pageLoad() {
            txtInput = document.getElementById('txtUserInput');
            var currentWindow = GetRadWindow();
            var res = currentWindow.argument.split("||");
            txtInput.value = res[0];
            var hiddenValuetouse = document.getElementById('HiddenValue');
            hiddenValuetouse.value = res[1];
        }
        //return no argument and close the RadWindow
        function cancelAndClose() {
            var oWindow = GetRadWindow();
            oWindow.close(null);
        }
        //Close the dialog and return the argument to the OnClientClose event handler
        function returnArg() {
            var oWnd = GetRadWindow();
            var hiddenValuetouse = document.getElementById('HiddenValue');
            oWnd.close(txtUserInput.value + "||" + hiddenValuetouse.value);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="radwindowpopupdialog">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            Online Ordering URL:<asp:TextBox ID="txtUserInput" runat="server" Width="95%" ></asp:TextBox>

            <div id="errordiv" runat="server" visible="false" class="alert warning" aria-multiline="True">
                <asp:Label ID="errorpanel" runat="server"></asp:Label>
                <br />
            </div>
            <asp:HiddenField ID="HiddenValue" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="HiddenValue_Done" runat="server" Value=""></asp:HiddenField>
            <div>
                <asp:Button ID="Button1" runat="server" Text="Save" OnCommand="Button1_Command" UseSubmitBehavior="False" />
                <asp:Button ID="Button2" runat="server" Text="Cancel" OnClientClick="cancelAndClose(); return false;" />
            </div>
        </div>
    </form>
</body>
</html>
