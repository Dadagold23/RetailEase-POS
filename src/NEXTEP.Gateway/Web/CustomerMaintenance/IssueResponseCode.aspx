<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="IssueResponseCode.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.IssueResponseCode" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Issue Response Code</title>
</head>
<body>
    <form style="font-family:'Roboto', Arial, Sans-Serif;" id="form1" runat="server">
        <div>
            <script type="text/javascript">
                function CancelEdit()
                {
                    GetRadWindow().close();
                }
            </script>
            <asp:ScriptManager ID="ScriptManager2" runat="server" />
            <table width="100%">
                <tr><td><asp:Label ID="Label1" runat="server" Text="Version"></asp:Label></td><td><asp:TextBox ID="txtVersion" runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtVersion" runat="server" ErrorMessage="* Required Field"></asp:RequiredFieldValidator></td></tr>
                <tr><td><asp:Label ID="Label2" runat="server" Text="Computer Name"></asp:Label></td><td><asp:TextBox ID="txtComputerName" runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtComputerName" runat="server" ErrorMessage="* Required Field"></asp:RequiredFieldValidator></td></tr>
                <tr><td><asp:Label ID="Label3" runat="server" Text="MAC Address"></asp:Label></td><td><asp:TextBox ID="txtMACAddress" runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtMACAddress" runat="server" ErrorMessage="* Required Field"></asp:RequiredFieldValidator></td></tr>
                <tr><td><asp:Label ID="Label4" runat="server" Text="Key"></asp:Label></td><td><asp:Label style="font-weight: bold; font-family:Courier New, Courier, monospace; font-size:12px;" ID="lblKey" runat="server"></asp:Label></td></tr>
            </table>

            <asp:Button ID="btnIssueResponseCode" runat="server" Text="Submit" OnClick="btnIssueResponseCode_Click" />
            <br />
            <asp:Label ID="lblGeneratedKey" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
