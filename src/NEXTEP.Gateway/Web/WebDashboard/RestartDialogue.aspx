<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RestartDialogue.aspx.cs" Inherits="NEXTEP.Gateway.Web.WebDashboard.RestartDialogue" %>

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
                var radWindow = GetRadWindow();
                if (radWindow) {
                    radWindow.Close();
                }

                if ( window.parent.hasOwnProperty( "closeModal" ) )
                {
                    window.parent.closeModal();
                    console.debug("Closing parent modal.");
                    
                }
            }


    </script>
    <asp:Panel ID="tabDetails" runat="server" Width="100%">
        <table class="editorContainer" style="width: 100%; min-width: 200px;">
            <tr>
                <td colspan="2">
                   <asp:Label CssClass="labelText" ID="Label1" runat="server" Text="Would you like to restart the device?"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:RadioButtonList CssClass="labelText" id="restartList" runat="server" OnSelectedIndexChanged="restartList_SelectedIndexChanged" AutoPostBack="true">
						<asp:ListItem Value="UserInterface" Text="User Interface Only"/>
                       <asp:ListItem Value="Client" Text="Client and User Interface"/>
                       <asp:ListItem Value="Device" Text="Device"/>
                       <asp:ListItem Value="PrintQueue" Text="Print Queue"/>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label CssClass="labelText" ID="lblPrintQueueSelect" runat="server" Text="Restart which Print Queue?" Visible="false" />
                    <asp:Label CssClass="labelText" ID="lblResetPrintQueue" runat="server" Text="" Visible="false" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:DropDownList ID="ddlPrintQueuesSelect" runat="server" Visible="False"
                        DataTextField ="Name" DataValueField="Name">
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:CheckBox ID="chkDeletePrintQueues" runat="server" Visible="false" CssClass="labelText" Text="Delete pending print jobs on this queue" />
                </td>
            </tr>

			<tr id="remoteSupportRow" runat="server">
                <td colspan="2">
                   <asp:CheckBox ID="remoteSessionCB" runat="server" CssClass="labelText" Text="Would you like to start a remote support session?" OnCheckedChanged="remoteSessionCB_CheckedChanged" AutoPostBack="true" />
                </td>
            </tr>
			<tr id="remoteDeviceListRow" runat="server">
                <td colspan="2">
					<label class="labelText">Target Device: </label>
					 <asp:DropDownList ID="deviceList" runat="server" DataTextField="pcid" DataValueField="pcid" >
                   </asp:DropDownList>
                </td>
            </tr>
			<tr>
                <td colspan="2">&nbsp;</td>
            </tr>
			<tr>
                <td colspan="2">
                   <asp:Label CssClass="labelText" ID="licenseKeyResetLbl" runat="server" Text="Would you like to reset the License Key?"></asp:Label>
                </td>
            </tr>

			<tr>
                <td colspan="2">
                   <asp:CheckBox ID="licenseKeyReset" runat="server" CssClass="labelText" Text="No License Key Found!" OnCheckedChanged="licenseKeyReset_CheckedChanged" AutoPostBack="true" />
                </td>
            </tr>

            <tr>
                <td colspan="2">
                   <asp:Label CssClass="labelText" ID="Label4" runat="server" Text="Would you like to lock or unlock the device?"></asp:Label>
                </td>
            </tr>

			<tr>
                <td colspan="2">
                    <div style="text-align: center">
                        <asp:Button ID="deviceLock" runat="server" Text="Lock" UseSubmitBehavior="false" onclick="btnDeviceLock_Click" target="RestartDialogue"></asp:Button>&nbsp;
                        <asp:Button ID="deviceUnlock" runat="server" Text="Unlock" UseSubmitBehavior="false" onclick="btnDeviceUnlock_Click" target="RestartDialogue"></asp:Button>
                    </div>
                   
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
                    <asp:Label CssClass="labelText" ID="label3" runat="server" Text="Other reason: " />
                </td>
                <td>
                    <asp:TextBox CssClass="labelText" ID="reasonBox" runat="server" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnOk" runat="server" Text="OK" UseSubmitBehavior="false" onclick="btnOk_Click" target="RestartDialogue"></asp:Button>&nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClientClick="CancelEdit()"></asp:Button>
                </td>
            </tr>
        </table>
    </asp:Panel>
    </form>
</body>
</html>
