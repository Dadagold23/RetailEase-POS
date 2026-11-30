<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrderDetails.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerManagement.OrderDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <script type="text/javascript">
        function Close() {
            GetRadWindow().close();
        }

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

            return oWindow;
        }
    </script>
    <div>
        <table class="containerArea">
            <tr>
                <td>
                    <table class="editorContainer">
                        <tr>
                            <td align="left">
                                <table class="editor">
                                    <tr class="editorTitle">
                                        <td colspan="6">
                                            <asp:Label ID="lblTitle" runat="server" Text="Order Details" CssClass="editorTitleText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" class="emptySeperator">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <th align="left" class="labelText">
                                            <b>Order Id: </b>
                                        </th>
                                        <td align="left">
                                            <asp:Label ID="lblOrderId" runat="server" Text="" CssClass="labelText"></asp:Label>
                                        </td>
                                        <th align="left" class="labelText">
                                            <b>Order Date: </b>
                                        </th>
                                        <td align="left">
                                            <asp:Label ID="lblOrderDate" runat="server" Text="" CssClass="labelText"></asp:Label>
                                        </td>
                                        <th align="left" class="labelText">
                                            <b>Order Status: </b>
                                        </th>
                                        <td align="left">
                                            <asp:Label ID="lblOrderStatus" runat="server" Text="" CssClass="labelText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th align="left" class="labelText">
                                            <b>Payment Type: </b>
                                        </th>
                                        <td align="left">
                                            <asp:Label ID="lblPaymentType" runat="server" Text="" CssClass="labelText"></asp:Label>
                                        </td>
                                        <th id="thTotal" align="left" class="labelText">
                                            Total:
                                        </th>
                                        <td align="left">
                                            <asp:Label ID="lblTotal" runat="server" CssClass="labelText"></asp:Label>
                                        </td>
                                        <th>
                                        </th>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6">
                                            <div id="divReceiptText" runat="server" style="overflow: auto; width: 800px; height: 300px;
                                                background-color: White; border: solid 1px #000; font-family: Lucida Console;
                                                font-size: 10pt" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" class="emptySeperator">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" align="right">
                                            <asp:Button ID="btnPrint" runat="server" UseSubmitBehavior="false" Text="Print" ></asp:Button>&nbsp;
                                            <asp:Button ID="btnOK" runat="server" Text="OK" OnClientClick="Close(); return false;"  CausesValidation="False">
                                            </asp:Button>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
