<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForceUpdateDialogue.aspx.cs" Inherits="NEXTEP.Gateway.Web.WebDashboard.ForceUpdateDialogue" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<!DOCTYPE html>

<html>
<head id="Head1" runat="server">
    <title>Force Software Update</title>
    <link href="~/Style/site2015.css?2017" rel="stylesheet" type="text/css" /> 

</head>
<body style="width: 100%; height: 100%">
    <form id="form1" runat="server">
    <script src="../../Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function CloseAndRebind(args) {
            GetRadWindow().BrowserWindow.refreshGrid(args);
            GetRadWindow().close();
        }


        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

            return oWindow;
        }

        function CloseWindow() {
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
    <asp:Panel ID="tabDetails" runat="server" Height="100%" Width="100%">
        <table class="editorContainer" style="width: 100%; height: 100%">
            <tr>
                <td>
                   <asp:Label CssClass="labelText" ID="lblUpdateWhat" runat="server" Text="What would you like to update?" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButtonList CssClass="labelText" id="updateList" runat="server">
                       <asp:ListItem selected="true" Value="SoftwareAndMediaUpdate" Text="Software & Media Update"/>
                       <asp:ListItem Value="MediaUpdate" Text="Media Update"/>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnOk" runat="server" Text="OK" CausesValidation="false" 
                        ClientIDMode="Static" UseSubmitBehavior="false" OnClick="btnOk_Click"/>
                     &nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClientClick="CloseWindow()"/>
                </td>
            </tr>
        </table>
    </asp:Panel>
    </form>
</body>
</html>
