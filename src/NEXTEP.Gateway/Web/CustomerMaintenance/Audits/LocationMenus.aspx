<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LocationMenus.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Audits.LocationMenus" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Revenue Center Menu Restore</title>
    <link href="~/Style/site2015.css?2017" rel="stylesheet" type="text/css" /> 
    <script src="../../../Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
    <script src="../../../Scripts/common.js"></script>

    <script type="text/javascript">
        
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

            return oWindow;
        }

        function OkClicked(but) {
            //DisableButtons();

            ShowLoading("Restoring. This may take a minute.");
            but.style.display = "none";
            
            //return true;
        }

        function CancelEdit() {

            //GetRadWindow().close();
            GetRadWindow().BrowserWindow.location.reload();
        }

        function CanceledEdit() {

            GetRadWindow().close();
        }


    </script>
</head>
<body>
    <form id="form1" runat="server">

        <div id="loaderContainer" >
	    </div>

        

         <table class="editorContainer" style="width: 100%; height: 100%">
             <tr>
                 <td>
                     <asp:ValidationSummary ID="vs" runat="server" DisplayMode="List" ShowSummary="true" CssClass="dataText Red" />
                 </td>
             </tr>
            <tr id="trNo" runat="server">
                <td>
                    <asp:Label CssClass="labelText" ID="lblNoRestorePoint" runat="server" Text="Sorry, no restore could be found for this audit. Select a newer audit to restore from."></asp:Label>
                </td>
            </tr>
            <tr id="trYes" runat="server" visible="false">
                <td>
                    <table>
                        <tr>
                            <td>
                                <asp:Label CssClass="labelText" ID="lblMsg" runat="server" Text="The xml files from will be restored as the current pending changes. Any existing pending changes will be removed. Press 'OK' to retore, 'Cancel' to close."></asp:Label>
                            </td>
                        </tr>
                        <tr >
                            <td>
                                <asp:Label CssClass="labelText" ID="label3" runat="server" Text="Reason:" />
                                &nbsp;<asp:TextBox CssClass="labelText" ID="txtReason" runat="server" MaxLength="200" Columns="40" Width="230px" />
                                <asp:RequiredFieldValidator ID="rfvReason" EnableClientScript="false" runat="server" ErrorMessage="Reason is required" Text="*" ControlToValidate="txtReason"></asp:RequiredFieldValidator>
                                <asp:CustomValidator ID="cv" runat="server" ErrorMessage="Reason must be 2 words" Text="*" ControlToValidate="txtReason" OnServerValidate="cv_ServerValidate"></asp:CustomValidator>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnOk" runat="server" Text="OK" Visible="false" 
                        onclick="btnOk_Click" OnClientClick="OkClicked(this);"></asp:Button>&nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClientClick="CanceledEdit()"></asp:Button>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
