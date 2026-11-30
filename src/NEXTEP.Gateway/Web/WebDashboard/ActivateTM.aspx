<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ActivateTM.aspx.cs" Inherits="NEXTEP.Gateway.Web.WebDashboard.ActivateTM" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<html>
<head id="Head1" runat="server">
    <title>Device Control</title>
    <link href="~/Style/site2015.css?2017" rel="stylesheet" type="text/css" /> 

</head>
<body style="width: 100%;">
    <form id="form1" runat="server">
    <script src="../../Scripts/jquery-11.1.min.js" type="text/javascript"></script>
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

        function CancelEdit() {
            GetRadWindow().close();
        }

        function HideButton() {
            try {
                btnOk.style.display = 'none'; // = true;
            }
            catch (e) { }
        }

    </script>
    <asp:Panel ID="tabDetails" runat="server" Width="100%">
        <table class="editorContainer" style="width: 100%; min-width: 200px;">
            <tr>
                <td colspan="2">
                   <asp:Label CssClass="labelText" ID="lblActiveTM" runat="server" Text="Would you like to activate the TM?"></asp:Label>
                </td>
            </tr>

			<tr>
                <td colspan="2">
                   <asp:CheckBox ID="chkActivateTM" runat="server" CssClass="labelText" Text="Activate" />
                </td>
            </tr>

            <tr>
                 <td colspan="2">
                   <asp:Label CssClass="labelText" ID="label2" runat="server" Text="Reason: " />
                 </td>
            </tr>
            <tr>
                <td colspan="2">
                   <asp:DropDownList CssClass="labelText" ID="reasonDropdown" runat="server" OnSelectedIndexChanged="reasonDropdown_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr id="otherReasonRow">
                <td>
                    <asp:Label CssClass="labelText" ID="lblReason" runat="server" Text="Other reason: " />
                </td>
                <td>
                    <asp:TextBox CssClass="labelText" ID="reasonBox" runat="server" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label CssClass="errorText" runat="server" ID="lblSTMConflictErrors" Text="Warning! The following issues were found with the STM Profile:"></asp:Label>
                    <asp:gridview runat="server" id="gvSTMConflictErrors" allowpaging="False" Width="550px">
				        <headerstyle verticalalign="Middle"></headerstyle>
				        <columns>
					        <asp:boundfield datafield="SettingsRoot" headertext="Setting" headerstyle-horizontalalign="Left" HeaderStyle-Width="125px" />
					        <asp:boundfield datafield="ErrorMessage" headertext="Error" headerstyle-horizontalalign="Left" HeaderStyle-Width="425px" />
				        </columns>
				    </asp:gridview>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnOk" runat="server" Text="OK" OnClick="btnOk_Click" OnClientClick="HideButton();" ></asp:Button>&nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClientClick="CancelEdit()"></asp:Button>
                </td>
            </tr>
        </table>
    </asp:Panel>
    </form>
</body>
</html>
