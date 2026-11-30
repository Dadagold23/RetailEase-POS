<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Merge.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerManagement.Merge" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<html>
<head id="Head1" runat="server">
    <title>Merge</title>
</head>
<body>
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

            function CancelEdit() {
                GetRadWindow().close();
            }


        function MergeSuccess()
        {
            
        }

        function Merge() 
        {
            //need to get the checked value for each of the pieces.

            var dataValue = $('[id$=uxFromLastName]').attr('checked') + "|" +
                            $('[id$=uxFromFirstName]').attr('checked') + "|" +
                            $('[id$=uxFromAddressLine1]').attr('checked') + "|" +
                            $('[id$=uxFromAddressLine2]').attr('checked') + "|" +
                            $('[id$=uxFromCity]').attr('checked') + "|" +
                            $('[id$=uxFromZip]').attr('checked') + "|" +
                            $('[id$=uxFromPhone]').attr('checked') + "|";

            $.ajax({
                type: "POST",
                url: "Merge.aspx/MergeRecords",
                data: "{'selectedValues': '" + dataValue + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: CloseAndRebind,
                error: function (xhr, status) {
                	//alert(status + " - " + xhr.responseText);
                	window.console && console.log(status + " - " + xhr.responseText);
                }
            });
        }

    </script>
    <asp:Panel ID="tabDetails" runat="server">
        <table class="editorContainer" style="width: 100%; height: 100%">
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromLastName" GroupName="LastName" CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToLastName" GroupName="LastName" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromFirstName" GroupName="FirstName" CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToFirstName" GroupName="FirstName" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromAddressLine1" GroupName="AddressLine1"
                        CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToAddressLine1" GroupName="AddressLine1" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromAddressLine2" GroupName="AddressLine2"
                        CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToAddressLine2" GroupName="AddressLine2" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromCity" GroupName="City" CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToCity" GroupName="City" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromState" GroupName="State" CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToState" GroupName="State" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromZip" GroupName="Zip" CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToZip" GroupName="Zip" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton runat="server" ID="uxFromPhone" GroupName="Phone" CssClass="labelText" />
                </td>
                <td>
                    <asp:RadioButton runat="server" ID="uxToPhone" GroupName="Phone" CssClass="labelText" />
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td align="right">
                    <asp:Button ID="btnOk" runat="server" Text="OK" OnClientClick="Merge(); return false;"></asp:Button>&nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClientClick="CancelEdit()"></asp:Button>
                </td>
            </tr>
        </table>
    </asp:Panel>
    </form>
</body>
</html>
