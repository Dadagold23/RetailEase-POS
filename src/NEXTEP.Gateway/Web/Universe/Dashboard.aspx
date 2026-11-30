<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NEXTEP.Gateway.Web.Universe.Dashboard" Title="Universal Dashboard" EnableEventValidation ="false" MaintainScrollPositionOnPostback ="true" ClientIDMode="Static" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="cphHead" ContentPlaceHolderID="head" runat="server">
	<link href="css/jquery-ui.css" rel="stylesheet" />
	<link href="css/chosen.css" rel="stylesheet" />
	<link href="css/universe.css" rel="stylesheet" />
    <script src="./js/Libs/jquery-2.2.2.min.js"></script>
    <script src="./js/Libs/jquery-ui.min.js"></script>
    <script src="./js/Libs/chosen.jquery.min.js"></script>
    <script src="./js/UniverseDashboard.js"></script>
</asp:Content>

<asp:Content ID="cphContentu" ContentPlaceHolderID="cphContentTop" runat="server">

    <div id="divFilter" hidden="hidden">
        <h3 id="filterText" style="font-size: 14px; font-family: 'Roboto', Arial, Sans-Serif; padding-top:3px; padding-bottom:4px;">Filter: <asp:Label runat="server" ID="SearchFilter" Text="Show All" /></h3>
        <div style="padding-top:2px;padding-bottom:2px; overflow:visible;">
            <div id="FilterControls" runat="server" >
                <div id="tabFilter">
                    <ul>
                        <li><a href="#uc">Customer</a></li>
                        <li><a href="#ul">Revenue Center</a></li>
                        <li><a href="#ud">Device</a></li>
                    </ul>
                    <asp:Button id="btnShowAll" runat="server" Text="Show All" OnClick="btnShowAll_Click" CssClass="btnSearch" Style="position:absolute; top:7px; left:633px; height:28px; width:110px;"></asp:Button>
                    <asp:Button id="btnSave" Enabled="false" runat="server" Text="Save Search" OnClick="btnSave_Click" CssClass="btnSearch" Style="position:absolute; top:7px; left:749px; height:28px; width:110px;"></asp:Button>
                    <asp:Button id="btnExport" runat="server" Text="Export" OnClientClick="btnExport_Click(); return false;" CssClass="btnSearch dropdown-toggle" Style="position:absolute; top:7px; left:865px; height:28px; width:110px;"></asp:Button>
                    <div id="divExportMenu" class="dropdown-menu" style="display:none; width:240px;">
                        <a href="#" runat="server" class="dropdown-item" onserverclick="btnExport_Click" onclick="$('#exportType').val('Company');">Customer</a>
                        <br /><a href="#" runat="server" class="dropdown-item" onserverclick="btnExport_Click" onclick="$('#exportType').val('Location')">Revenue Center</a>
                        <br /><a href="#" runat="server" class="dropdown-item" onserverclick="btnExport_Click" onclick="$('#exportType').val('Device')">Device</a>
                        <br /><a href="#" runat="server" class="dropdown-item" onserverclick="btnExport_Click" onclick="$('#exportType').val('CL')">Customer and Revenue Center</a>
                        <br /><a href="#" runat="server" class="dropdown-item" onserverclick="btnExport_Click" onclick="$('#exportType').val('LD')">Revenue Center and Device</a>
                        <br /><a href="#" runat="server" class="dropdown-item" onserverclick="btnExport_Click" onclick="$('#exportType').val('CLD')">Customer, Revenue Center and Device</a>
                    </div>
                    <asp:Button id="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btnSearch" Style="position:absolute; top:7px; left:980px; height:28px; width:110px;"></asp:Button>
                    <input id="exportType" runat="server" type="hidden" />
                    <input id="scrollPosition" runat="server" type="hidden" />
                    <input id="filterAccordionOpen" runat="server" type="hidden" />
                    <div runat="server" id="uc" style="width:100%; padding-left:0px; padding-right:0px; padding-top:2px; padding-bottom:0px;">
                        <table border="0" class="tdCompany">
                            <tr class="emptyThinRow"><td style="width:92px !important;" class="emptyThinRow"></td><td style="width:55px !important;" class="emptyThinRow"></td><td style="width:100px;" class="emptyThinRow"></td><td style="width:92px;" class="emptyThinRow"></td><td style="width:150px!important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                            <tr class="trFilterRow"><td>Customer ID</td><td colspan="5"><asp:ListBox runat="server" SelectionMode="Multiple" ID="CompanyIdentifier" CssClass="multiWithSearch chosen-choices" DataTextField="DisplayValue" DataValueField="ColumnValue" Visible="true" Width="100%" /></td></tr>
                            <tr class="trFilterRow"><td>Database Type</td><td colspan="2"><asp:DropDownList runat="server" ID="DatabaseType" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="90" /></td></tr>
                            <tr>
                                <td>POS Count</td>
                                <td>
                                    <asp:DropDownList runat="server" ID="CompanyEosCountOp" CssClass="singleOperator chosen-single">
                                        <asp:ListItem Text="=" Value="=" />
                                        <asp:ListItem Text="<" Value="<" />
                                        <asp:ListItem Text="<=" Value="<=" />
                                        <asp:ListItem Text=">" Value=">" />
                                        <asp:ListItem Text=">=" Value=">=" />
                                    </asp:DropDownList>
                                </td>
                                <td style="vertical-align:middle; padding-bottom:0px;">
                                    <asp:TextBox runat="server" ID="CompanyEosCount" type="number" CssClass="intInput" />
                                </td>
                            </tr>
                            <tr>
                                <td>Kiosk Count</td>
                                <td>
                                    <asp:DropDownList runat="server" ID="CompanyKioskCountOp" CssClass="singleOperator chosen-single">
                                        <asp:ListItem Text="=" Value="=" />
                                        <asp:ListItem Text="<" Value="<" />
                                        <asp:ListItem Text="<=" Value="<=" />
                                        <asp:ListItem Text=">" Value=">" />
                                        <asp:ListItem Text=">=" Value=">=" />
                                    </asp:DropDownList>
                                </td>
                                <td style="vertical-align:middle; padding-bottom:0px;">
                                    <asp:TextBox runat="server" ID="CompanyKioskCount" type="number" CssClass="intInput" />
                                </td>
                            </tr>
                            <tr>
                                <td>OMS Count</td>
                                <td>
                                    <asp:DropDownList runat="server" ID="CompanyOmsCountOp" CssClass="singleOperator chosen-single">
                                        <asp:ListItem Text="=" Value="=" />
                                        <asp:ListItem Text="<" Value="<" />
                                        <asp:ListItem Text="<=" Value="<=" />
                                        <asp:ListItem Text=">" Value=">" />
                                        <asp:ListItem Text=">=" Value=">=" />
                                    </asp:DropDownList>
                                </td>
                                <td style="vertical-align:middle; padding-bottom:0px;">
                                    <asp:TextBox runat="server" ID="CompanyOmsCount" type="number" CssClass="intInput" />
                                </td>
                            </tr>
                            <tr class="trFilterRow">
                                <td>First Order Date</td>
                                <td>
                                    <asp:DropDownList runat="server" ID="CompanyFirstOrderDateOp" CssClass="singleOperator chosen-single">
                                        <asp:ListItem Text="=" Value="=" />
                                        <asp:ListItem Text="<" Value="<" />
                                        <asp:ListItem Text="<=" Value="<=" />
                                        <asp:ListItem Text=">" Value=">" />
                                        <asp:ListItem Text=">=" Value=">=" />
                                    </asp:DropDownList>
                                </td>
                                <td style="vertical-align:middle; padding-bottom:0px;">
                                    <asp:TextBox runat="server" id="CompanyFirstOrderDate" CssClass="jQueryDate" />
                                </td>
                            </tr>
                            <tr class="trFilterRow">
                                <td>Last Order Date</td>
                                <td>
                                    <asp:DropDownList runat="server" ID="CompanyLastOrderDateOp" CssClass="singleOperator chosen-single">
                                        <asp:ListItem Text="=" Value="=" />
                                        <asp:ListItem Text="<" Value="<" />
                                        <asp:ListItem Text="<=" Value="<=" />
                                        <asp:ListItem Text=">" Value=">" />
                                        <asp:ListItem Text=">=" Value=">=" />
                                    </asp:DropDownList>
                                </td>
                                <td style="vertical-align:middle; padding-bottom:0px;">
                                    <asp:TextBox runat="server" id="CompanyLastOrderDate" CssClass="jQueryDate" />
                                </td>
                            </tr>
                            <tr class="trFilterRow">
                                <td>Order Count</td>
                                <td>
                                    <asp:DropDownList runat="server" ID="CompanyNumberOfOrdersOp" CssClass="singleOperator chosen-single">
                                        <asp:ListItem Text="=" Value="=" />
                                        <asp:ListItem Text="<" Value="<" />
                                        <asp:ListItem Text="<=" Value="<=" />
                                        <asp:ListItem Text=">" Value=">" />
                                        <asp:ListItem Text=">=" Value=">=" />
                                    </asp:DropDownList>
                                </td>
                                <td style="vertical-align:middle; padding-bottom:0px;">
                                    <asp:TextBox runat="server" ID="CompanyNumberOfOrders" type="number" CssClass="intInput" />
                                </td>
                            </tr>
                        </table>
                    </div>

                    <div runat="server" id="ul" style="width:100%; padding-left:0px; padding-right:0px; padding-top:2px; padding-bottom:0px;">
                        <table border="0" class="searchTable"><tr>
                            <td style="width:22%;" rowspan="2">
                                <table border="0" class="tdFilter">
                                    <tr class="emptyThinRow"><td style="width:92px !important;" class="emptyThinRow"></td><td style="width:55px !important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                                    <tr><td>Revenue Center Status</td><td colspan="2"><asp:DropDownList runat="server" ID="LocationStatus" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                    <tr>
                                        <td>Install Date</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="InstallDateOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" id="InstallDate" CssClass="jQueryDate" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>First Order Date</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="FirstOrderDateOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" id="FirstOrderDate" CssClass="jQueryDate" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Last Order Date</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="LastOrderDateOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" id="LastOrderDate" CssClass="jQueryDate" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>POS Count</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="EOScountOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" ID="EOScount" type="number" CssClass="intInput" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Kiosk Count</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="KioskCountOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" ID="KioskCount" type="number" CssClass="intInput" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>OMS Count</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="OMScountOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" ID="OMScount" type="number" CssClass="intInput" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Order Count</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="NumberOfOrdersOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" ID="NumberOfOrders" type="number" CssClass="intInput" />
                                        </td>
                                    </tr>
                                </table>
                            </td>

                            <td style="width:28%;">
                                <table border="0" class="tdFilter">
                                    <tr class="emptyThinRow"><td style="width:115px !important;" class="emptyThinRow"></td><td style="width:55px !important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                                    <tr><td>Software License</td><td colspan="2"><asp:DropDownList runat="server" ID="SoftwareLicenseText" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                    <tr>
                                        <td>Software Version</td>
                                        <td style="vertical-align:middle; padding-bottom:0px;" colspan="2">
                                            <asp:TextBox runat="server" id="LocationSoftwareVersion" CssClass="textInput" Enabled="false" BackColor="DarkGray" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Software Expiration</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="SoftwareExpirationDateOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" id="SoftwareExpirationDate" CssClass="jQueryDate" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Hardware Expiration</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="HardwareExpirationDateOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px;">
                                            <asp:TextBox runat="server" id="HardwareExpirationDate" CssClass="jQueryDate" />
                                        </td>
                                    </tr>
                                    <tr><td>Support Status</td><td colspan="2"><asp:DropDownList runat="server" ID="SupportStatusText" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                    <tr><td>Support Level</td><td colspan="2"><asp:DropDownList runat="server" ID="SupportLevelText" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                    <tr><td>State</td><td colspan="2"><asp:DropDownList runat="server" ID="State" CssClass="singleWithSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                </table>
                            </td>

                            <td style="width:30%; padding-left:10px;">
                                <table border="0" class="tdFilter">
                                    <tr class="emptyThinRow"><td style="width:105px !important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                                    <tr><td style="width:108px;">Theme</td><td><asp:DropDownList runat="server" ID="ThemeName" CssClass="singleWithSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" /></td></tr>
                                    <tr><td>POS Interface</td><td><asp:DropDownList runat="server" ID="POSinterface" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" /></td></tr>
                                    <tr><td>Payment Interface</td><td><asp:DropDownList runat="server" ID="PaymentInterface" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" /></td></tr>
                                    <tr><td>Payment Processor</td><td><asp:DropDownList runat="server" ID="PaymentProcessor" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" /></td></tr>
                                    <tr><td>Loyalty Interface</td><td><asp:DropDownList runat="server" ID="LoyaltyInterface" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" /></td></tr>
                                    <tr><td>Real Time Mode</td><td><asp:DropDownList runat="server" ID="RealTimeMode" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" /></td></tr>
                                </table>
                            </td>

                            <td style="width:20%; padding-left:10px;">
                                <table border="0" class="tdFilter">
                                    <tr class="emptyThinRow"><td style="width:118px !important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                                    <tr><td>Previous Orders</td><td><asp:DropDownList runat="server" ID="HasPreviousOrders" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td></tr>
                                    <tr><td>NEXTEP Mobile</td><td><asp:DropDownList runat="server" ID="HasNextepMobile" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td></tr>
                                    <tr><td>Generic Tenders</td><td><asp:DropDownList runat="server" ID="HasGenericTenders" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td></tr>
                                    <tr><td>Green Receipt (Kiosk)</td><td><asp:DropDownList runat="server" ID="HasGreenReceiptKiosk" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td></tr>
                                    <tr><td>Green Receipt (POS)</td><td><asp:DropDownList runat="server" ID="HasGreenReceiptPOS" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td></tr>
                                    <tr><td>Temperature Monitor</td><td><asp:DropDownList runat="server" ID="HasTemperatureMonitor" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td></tr>
                                    <tr><td>TM Redundancy</td><td><asp:DropDownList runat="server" ID="TMredundancy" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td></tr>
                                </table>
                            </td>

                        </tr>

                        <tr>
                            <td colspan="3">
                                <table border="0" class="tdFilter">
                                    <tr><td style="width:115px !important; padding-bottom:0px!important; padding-top:0px!important;">Revenue Center Number</td><td style="width:100%;"><asp:ListBox runat="server" SelectionMode="Multiple" ID="LocationNumber" CssClass="multiWithSearch chosen-choices" DataTextField="DisplayValue" DataValueField="ColumnValue" Visible="true" Width="100%" /></td></tr>
                                </table>
                            </td>
                        </tr>

                        </table>
                    </div>

                    <div runat="server" id="ud" style="width:100%; padding-left:0px; padding-right:0px; padding-top:2px; padding-bottom:0px;">
                        <table border="0" class="searchTable"><tr>
                            <td style="width:21%;">
                                <table border="0" class="tdFilter">
                                    <tr class="emptyThinRow"><td style="width:95px !important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                                    <tr><td>Device Type</td><td><asp:DropDownList runat="server" ID="DeviceType" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                    <tr><td>Device Status</td><td><asp:DropDownList runat="server" ID="DeviceStatus" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                    <tr><td>Domain</td><td><asp:TextBox runat="server" ID="ComputerDomain" CssClass="textInput" /></td></tr>
                                    <tr><td>User</td><td><asp:TextBox runat="server" ID="ComputerUserName" CssClass="textInput" /></td></tr>
                                    <tr><td>Operating System</td><td><asp:TextBox runat="server" ID="OperatingSystem" CssClass="textInput" /></td></tr>
                                    <tr><td>OS Type</td><td><asp:DropDownList runat="server" Enabled="false" ID="OStype" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr
                                    <tr><td>OS Version</td><td><asp:TextBox runat="server" ID="OSversion" CssClass="textInput" /></td></tr>
                                    <tr><td>OS Serial</td><td><asp:TextBox runat="server" ID="OSserial" CssClass="textInput" /></td></tr>
                                </table>
                            </td>
                            <td style="width:38%; padding-left:5px;">
                                <table border="0" class="tdFilterSpan2">
                                    <tr class="emptyThinRow"><td style="width:95px!important;" class="emptyThinRow"></td><td style="width:55px!important;" class="emptyThinRow"></td><td style="width:100px!important;" class="emptyThinRow"></td><td style="width:88px!important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                                    <tr><td>Manufacturer</td><td colspan="4"><asp:DropDownList runat="server" ID="ComputerManufacturer" CssClass="singleWithSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" /></td></tr>
                                    <tr>
                                        <td>Computer Name</td><td colspan="2"><asp:TextBox runat="server" ID="ComputerName" CssClass="textInput" /></td>
                                        <td>Internal IP</td><td><asp:TextBox runat="server" ID="InternalIpAddress" CssClass="textInput" /></td>
                                    </tr>
                                    <tr>
                                        <td>Model</td><td colspan="2"><asp:TextBox runat="server" ID="ComputerModel" CssClass="textInput" /></td>
                                        <td>IP Address Type</td><td><asp:DropDownList runat="server" ID="CustomSearchIpType" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="Internal" Text="Internal" /><asp:ListItem Value="External" Text="External" /></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td>Processor</td><td colspan="2"><asp:TextBox runat="server" ID="ProcessorName" CssClass="textInput" /></td>
                                        <td>Subnet</td><td><asp:TextBox runat="server" ID="Subnet" CssClass="textInput" Enabled="false" BackColor="DarkGray" /></td>
                                    </tr>
                                    <tr>
                                        <td>Processor Speed</td><td colspan="2"><asp:TextBox runat="server" ID="ProcessorSpeed" CssClass="textInput" /></td>
                                        <td>DNS</td><td><asp:TextBox runat="server" ID="DNS" CssClass="textInput" Enabled="false" BackColor="DarkGray" /></td>
                                    </tr>
                                    <tr>
                                        <td>Processor Cores</td><td colspan="2"><asp:TextBox runat="server" ID="ProcessorCores" CssClass="textInput" /></td>
                                        <td>MAC Address</td><td><asp:TextBox runat="server" ID="MACaddress" CssClass="textInput" /></td>
                                    </tr>
                                    <tr><td>Memory</td><td colspan="2"><asp:TextBox runat="server" ID="ComputerMemory" CssClass="textInput" /></td></tr>                                    
                                    <tr><td>Last Boot</td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="LastBootTimeOp" CssClass="singleOperator chosen-single">
                                                <asp:ListItem Text="=" Value="=" />
                                                <asp:ListItem Text="<" Value="<" />
                                                <asp:ListItem Text="<=" Value="<=" />
                                                <asp:ListItem Text=">" Value=">" />
                                                <asp:ListItem Text=">=" Value=">=" />
                                            </asp:DropDownList>
                                        </td>
                                        <td style="vertical-align:middle; padding-bottom:0px; border:0px;" class="content">
                                            <asp:TextBox runat="server" id="LastBootTime" CssClass="jQueryDate" />
                                        </td>
                                    </tr>

                                </table>
                            </td>
                            <td style="width:41%; padding-left:5px;">
                                <table border="0" class="tdFilterSpan2">
                                    <tr class="emptyThinRow"><td style="width:115px!important;" class="emptyThinRow"></td><td style="width:155px!important;" class="emptyThinRow"></td><td style="width:100px!important;" class="emptyThinRow"></td><td class="emptyThinRow" style="width:100%;"></td></tr>
                                    <tr><td>Payment Profile</td><td colspan="3"><asp:DropDownList runat="server" ID="PaymentProfile" CssClass="singleWithSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td></tr>
                                    <tr>
                                        <td>Scale Interface</td><td><asp:DropDownList runat="server" ID="ScaleInterface" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td>
                                        <td>Pager</td><td><asp:DropDownList runat="server" ID="HasPager" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td>MagReader Interface </td><td><asp:DropDownList runat="server" ID="MagReaderInterface" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td>
                                        <td>Video Feed</td><td><asp:DropDownList runat="server" ID="HasVideoFeed" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td>BarCode Interface</td><td><asp:DropDownList runat="server" ID="BarCodeInterface" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td>
                                        <td>Video Display</td><td><asp:DropDownList runat="server" ID="HasVideoDisplay" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td>Print Driver</td><td><asp:TextBox runat="server" ID="PrinterDriver" CssClass="textInput" /></td>
                                        <td>Customer Display</td><td><asp:DropDownList runat="server" ID="HasCustomerDisplay" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td>Network Adapter</td><td><asp:TextBox runat="server" ID="NetworkAdapterName" CssClass="textInput" /></td>
                                        <td>Cash Machine</td><td><asp:DropDownList runat="server" ID="HasCashMachine" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td>NEXTEP License Key</td><td><asp:TextBox runat="server" ID="LicenseKey" CssClass="textInput" /></td>
                                        <td>Multi Cash Drawer</td><td><asp:DropDownList runat="server" ID="HasMultiCashDrawer" CssClass="singleNoSearch trueFalseSelect chosen-single-with-deselect"><asp:ListItem Value="" Text="" /><asp:ListItem Value="1" Text="True" /><asp:ListItem Value="0" Text="False" /></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td>Software Version</td><td><asp:TextBox runat="server" ID="SoftwareVersion" CssClass="textInput" Enabled="false" BackColor="DarkGray" /></td>
                                        <td>Bump Bar</td><td><asp:DropDownList runat="server" ID="BumpBar" CssClass="singleNoSearch chosen-single-with-deselect" DataTextField="DisplayValue" DataValueField="ColumnValue" Width="100%" /></td>
                                    </tr>
                                    <tr>
                                        <td>Payment Device Ver</td><td><asp:TextBox runat="server" ID="PaymentDeviceVersion" CssClass="textInput" /></td>                                        
                                    </tr>
                                </table>
                            </td>
                        </tr></table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="cphContent" ContentPlaceHolderID="cphu" runat="server" Visible="false">

    <asp:UpdatePanel runat="server" UpdateMode="Always">
    <ContentTemplate>

    <div id="divGrids" hidden="hidden">
    <telerik:RadGrid RenderMode="Lightweight" ID="CompanyGrid" runat="server" AutoGenerateColumns="False" AllowSorting="False" AllowMultiRowSelection="False" GridLines="None" ShowGroupPanel="false" EnableLinqExpressions="false" 
        OnItemCommand="RadGridCompany_ItemCommand" Style="position:static; top:0px; left:0px;">
        <PagerStyle Mode="NumericPages" PageSizeControlType="RadComboBox" NextPageText="Next Page" PrevPageText="Previous Page" FirstPageText="First Page" LastPageText="Last Page" PageSizeLabelText="Page Size" Visible="true" ></PagerStyle>
        <MasterTableView DataKeyNames="CompanyId" AllowSorting="false" AllowCustomSorting="false" AllowNaturalSort="false" AllowFilteringByColumn="false" AllowMultiColumnSorting="False" GroupLoadMode="Server">
            <NestedViewTemplate>
                <asp:Panel runat="server" ID="CompanyPanel" CssClass="viewWrap" Visible="false">

                    <telerik:RadGrid RenderMode="Lightweight" runat="server" ID="LocationGrid" ShowFooter="false" EnableLinqExpressions="false" AllowSorting="False" AllowMultiRowSelection="False" GridLines="None" ShowGroupPanel="false" OnItemCommand="LocationGrid_ItemCommand" >
                        <MasterTableView ShowHeader="true" AutoGenerateColumns="False" AllowPaging="false" DataKeyNames="LocationId"  HierarchyLoadMode="Conditional"
                            AllowSorting="false" AllowCustomSorting="false" AllowNaturalSort="false" AllowFilteringByColumn="false" AllowMultiColumnSorting="False" >
                            <NestedViewTemplate>
                                <asp:Panel runat="server" ID="LocationPanel" CssClass="viewWrap" Visible="false">

                                    <asp:FormView ID="FormViewLocation" runat="server" AutoGenerateRows="false" >
                                        <ItemTemplate>
                                            <div>
                                                <table border="1" class="itemDetailOuter"><tr>
                                                    <td>
                                                        <table border="1" class="tdDetail">
                                                            <tr>
                                                                <td class="rgHeader" style="vertical-align: top; padding-top: 0px;">Address</td>
                                                                <td>
                                                                    <%# Eval("AddressLine1") %>
                                                                    <br /><%# String.IsNullOrEmpty(Eval("AddressLine2").ToString()) ? Eval("CityState") + " " + Eval("PostalCode") : Eval("AddressLine2")  %>
                                                                    <%# String.IsNullOrEmpty(Eval("AddressLine2").ToString()) ? "" : "<br />" + Eval("CityState") + " " + Eval("PostalCode") %>
                                                                    <%# String.IsNullOrEmpty(Eval("Country").ToString()) || Eval("Country").ToString() == "USA" ? "" : "<br />" + Eval("Country") %>
                                                                </td>
                                                            </tr>
                                                            <tr><td>Latitude</td><td><%# Eval("Latitude") %></td></tr>
                                                            <tr><td>Longitude</td><td><%# Eval("Longitude") %></td></tr>
                                                            <tr><td>GMT Offset</td><td><%# Eval("GMTOffset") %></td></tr>
                                                            <tr><td>Phone</td><td><%# Eval("Phone") %></td></tr>
                                                            <tr><td>Email</td><td><%# Eval("LocationEmail") %></td></tr>
                                                            <tr><td>Last Changed</td><td><%# Eval("LastChangedDate", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>Last Change User</td><td><%# Eval("LastChangedUser") %></td></tr>
                                                            <tr><td>Last User Email</td><td><%# Eval("LastChangedUserEmail") %></td></tr>
                                                        </table>
                                                    </td>
                                                    <td style="padding-left:8px; vertical-align:top;">
                                                        <table border="1" class="tdDetail">
                                                            <tr><td>Install Date</td><td><%# Eval("InstallDate", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>First Order Date</td><td ><%# Eval("FirstOrderDate", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>Last Order Date</td><td><%# Eval("LastOrderDate", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>Order Count</td><td><%# Eval("NumberOfOrders", "{0:#,##0}") %></td></tr>
                                                            <tr><td>Software License</td><td><%# Eval("SoftwareLicenseText") %></td></tr>
                                                            <tr><td>Software Version</td><td><%# Eval("SoftwareVersion") %></td></tr>
                                                            <tr><td>Software Modified Date</td><td><%# Eval("SoftwareVersionDate", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>Software Expiration</td><td class="tdDetail"><%# Eval("SoftwareExpirationDate", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>Hardware Expiration</td><td><%# Eval("HardwareExpirationDate", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>Support Status</td><td><%# Eval("SupportStatusText") %></td></tr>
                                                            <tr><td>Support Level</td><td><%# Eval("SupportLevelText") %></td></tr>
                                                        </table>
                                                    </td>
                                                    <td style="padding-left:8px; vertical-align:top;">
                                                        <table border="1" class="tdDetail">
                                                            <tr><td>Revenue Center Status</td><td><%# Eval("LocationStatus") %></td></tr>
                                                            <tr><td>Last TM Contact</td><td><%# Eval("LastTMcontact", "{0:M/d/yyyy}") %></td></tr>
                                                            <tr><td>Theme</td><td><%# Eval("ThemeName") %></td></tr>
                                                            <tr><td>POS Interface</td><td><%# Eval("POSinterface") %></td></tr>
                                                            <tr><td>Payment Interface</td><td><%# Eval("PaymentInterface") %></td></tr>
                                                            <tr><td>Payment Processor</td><td><%# Eval("PaymentProcessor") %></td></tr>
                                                            <tr><td>Loyalty Interface</td><td><%# Eval("LoyaltyInterface") %></td></tr>
                                                            <tr><td>Delivery Driver Fee</td><td><%# Eval("DeliveryDriverFee", "{0:$#,##0.00}") %></td></tr>
                                                            <tr><td>Delivery Store Fee</td><td><%# Eval("DeliveryStoreFee", "{0:$#,##0.00}") %></td></tr>
                                                        </table>
                                                    </td>
                                                    <td style="padding-left:8px; vertical-align:top;">
                                                        <table border="1" class="tdDetail">
                                                            <tr><td>Franchise</td><td><%# Eval("IsFranchise") %></td></tr>
                                                            <tr><td>Previous Orders</td><td><%# Eval("HasPreviousOrders") %></td></tr>
                                                            <tr><td>NEXTEP Mobile</td><td><%# Eval("HasNextepMobile") %></td></tr>
                                                            <tr><td>Generic Tenders</td><td><%# Eval("HasGenericTenders") %></td></tr>
                                                            <tr><td>Green Receipt (Kiosk)</td><td><%# Eval("HasGreenReceiptKiosk") %></td></tr>
                                                            <tr><td>Green Receipt (POS)</td><td><%# Eval("HasGreenReceiptPOS") %></td></tr>
                                                            <tr><td>Temperature Monitor</td><td><%# Eval("HasTemperatureMonitor") %></td></tr>
                                                            <tr><td>TM Redundancy</td><td><%# Eval("TMredundancy") %></td></tr>
                                                            <tr><td>Real Time Mode</td><td><%# Eval("RealTimeMode") %></td></tr>
                                                            <tr><td>Notes</td><td><%# Eval("LocationNotes") %></td></tr>
                                                        </table>
                                                    </td>
                                                    <td style="padding-left:8px; vertical-align:top;">
                                                        <table border="1" class="tdDetail">
                                                            <tr><td>Disk Size (GB)</td><td><%# Eval("ServerDiskSize") %></td></tr>
                                                            <tr><td>Free Space (GB)</td><td><%# Eval("ServerDiskFreeSpace") %></td></tr>
                                                        </table>
                                                    </td>
                                                </tr></table>
                                            </div>
                                        </ItemTemplate>
                                    </asp:FormView>

                                    <telerik:RadGrid RenderMode="Lightweight" runat="server" ID="ClientGrid" ShowFooter="false" EnableLinqExpressions="false" OnItemCommand="ClientGrid_ItemCommand" 
                                        AllowSorting="False" AllowMultiRowSelection="False" GridLines="None" ShowGroupPanel="false">
                                        <MasterTableView ShowHeader="true" AutoGenerateColumns="False" AllowPaging="false" DataKeyNames="DeviceId"  HierarchyLoadMode="Conditional"
                                            AllowSorting="false" AllowCustomSorting="false" AllowNaturalSort="false" AllowFilteringByColumn="false" AllowMultiColumnSorting="False" >
                                            <NestedViewTemplate>

                                                <asp:Panel runat="server" ID="ClientPanel" CssClass="viewWrap" Visible="false">

                                                    <asp:FormView ID="FormViewDevice" runat="server" AutoGenerateRows="false" >
                                                        <ItemTemplate>
                                                            <div>
                                                                <table border="1" class="itemDetailOuter"><tr>
                                                                    <td>
                                                                        <table border="1" class="tdDetail">
                                                                            <tr><td>Computer Name</td><td><%# Eval("ComputerName") %></td></tr>
                                                                            <tr><td>Device Type</td><td><%# Eval("DeviceType") %></td></tr>
                                                                            <tr><td>Status</td><td><%# Eval("DeviceStatus") %></td></tr>
                                                                            <tr><td>IP Address</td><td><%# Eval("InternalIpAddress") %></td></tr>
                                                                            <tr><td>MAC Address</td><td><%# Eval("MACaddress") %></td></tr>
                                                                            <tr><td>Domain</td><td><%# Eval("ComputerDomain") %></td></tr>
                                                                            <tr><td>User</td><td><%# Eval("ComputerUserName") %></td></tr>
                                                                            <tr><td>Last Boot</td><td><%# Eval("LastBootTime", "{0:M/d/yyyy}") %></td></tr>
                                                                        </table>
                                                                    </td>
                                                                    <td style="padding-left:8px;">
                                                                        <table border="1" class="tdDetail">
                                                                            <tr><td>Manufacturer</td><td><%# Eval("ComputerManufacturer") %></td></tr>
                                                                            <tr><td>Model</td><td><%# Eval("ComputerModel") %></td></tr>
                                                                            <tr><td>Cash Machine</td><td><%# Eval("HasCashMachine") %></td></tr>
                                                                            <tr><td>Multi Cash Drawer</td><td><%# Eval("HasMultiCashDrawer") %></td></tr>
                                                                            <tr><td>Pager</td><td><%# Eval("HasPager") %></td></tr>
                                                                            <tr><td>Video Feed</td><td><%# Eval("HasVideoFeed") %></td></tr>
                                                                            <tr><td>Video Display</td><td><%# Eval("HasVideoDisplay") %></td></tr>
                                                                            <tr><td>Customer Display</td><td><%# Eval("HasCustomerDisplay") %></td></tr>
                                                                        </table>
                                                                    </td>
                                                                    <td style="padding-left:8px;">
                                                                        <table border="1" class="tdDetail">
                                                                            <tr><td>Processor Speed</td><td><%# Eval("ProcessorSpeed") %></td></tr>
                                                                            <tr><td>Processor Cores</td><td><%# Eval("ProcessorCores") %></td></tr>
                                                                            <tr><td>Memory</td><td><%# Eval("ComputerMemory") %></td></tr>
                                                                            <tr><td>Payment Profile</td><td><%# Eval("PaymentProfile") %></td></tr>
                                                                            <tr><td>Scale Interface</td><td><%# Eval("ScaleInterface") %></td></tr>
                                                                            <tr><td>MagReader Interface</td><td><%# Eval("MagReaderInterface") %></td></tr>
                                                                            <tr><td>BarCode Interface</td><td><%# Eval("BarCodeInterface") %></td></tr>
                                                                            <tr><td>Bump Bar</td><td><%# Eval("BumpBar") %></td></tr>
                                                                        </table>
                                                                    </td>
                                                                    <td style="padding-left:8px;">
                                                                        <table border="1" class="tdDetail">
                                                                            <tr><td>Processor</td><td><%# Eval("ProcessorName") %></td></tr>
                                                                            <tr><td>Operating System</td><td><%# Eval("OperatingSystem") %></td></tr>
                                                                            <tr><td>OS Version</td><td><%# Eval("OSversion") %></td></tr>
                                                                            <tr><td>OS Serial</td><td><%# Eval("OSserial") %></td></tr>

                                                                            <tr><td>NEXTEP LicenseKey</td><td><%# Eval("LicenseKey", "{0:}") %></td></tr>
                                                                            <%--<tr><td>NEXTEP LicenseKey</td><td><%# Regex.Replace(Eval("LicenseKey").ToString(), @"/\A[A-Z0-9]{8}-[A-Z0-9]{8}-[A-Z0-9]{8}-[A-Z0-9]{8}-[A-Z0-9]{8}\z/", "-") %></td></tr>--%>

                                                                            <tr><td>Software Version</td><td><%# Eval("SoftwareVersion") %></td></tr>
                                                                            <tr><td>Software Modified Date</td><td><%# Eval("SoftwareVersionDate", "{0:M/d/yyyy}") %></td></tr>
                                                                            <tr><td>Network Adapter</td><td><%# Eval("NetworkAdapterName") %></td></tr>
                                                                            <tr><td>Print Driver</td><td><%# Eval("PrinterDriver") %></td></tr>
                                                                            <tr><td>Payment Device Version</td><td><%# Eval("PaymentDeviceVersion") %></td></tr>
                                                                        </table>
                                                                    </td>
                                                                    <td style="padding-left:8px; vertical-align:top;">
                                                                        <table border="1" class="tdDetail">
                                                                            <tr><td>Disk Size (GB)</td><td><%# Eval("ClientDiskSize") %></td></tr>
                                                                            <tr><td>Free Space (GB)</td><td><%# Eval("ClientDiskFreeSpace") %></td></tr>
                                                                        </table>
                                                                    </td>
                                                                </tr></table>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:FormView>

                                                </asp:Panel>
                                            </NestedViewTemplate>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="LocationId" UniqueName="LocationId" Display="false"></telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="DeviceId" HeaderText="Device ID" HeaderButtonType="TextButton" DataField="DeviceId" UniqueName="DeviceId"></telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="DeviceType" HeaderText="Type" HeaderButtonType="TextButton" DataField="DeviceType" UniqueName="DeviceType"></telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="DeviceStatus" HeaderText="Status" DataField="DeviceStatus" UniqueName="DeviceStatus"></telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn SortExpression="InternalIpAddress" HeaderText="Internal IP Address" DataField="InternalIpAddress" UniqueName="InternalIpAddress"></telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                        <ClientSettings AllowDragToGroup="false" AllowRowsDragDrop="false" AllowAutoScrollOnDragDrop="false" AllowColumnsReorder="false" AllowColumnHide="false" AllowRowHide="false" ReorderColumnsOnClient="false">
                                            <Scrolling AllowScroll="false" SaveScrollPosition="true" UseStaticHeaders="false" />
                                            <Animation AllowColumnReorderAnimation="false" AllowColumnRevertAnimation="false" />
                                            <Resizing AllowColumnResize="false" AllowResizeToFit="false" AllowRowResize="false" EnableRealTimeResize="false" ResizeGridOnColumnResize="false"  ShowRowIndicatorColumn="false" />
                                            <Selecting AllowRowSelect="false" CellSelectionMode="None" EnableDragToSelectRows="false" UseClientSelectColumnOnly="false" />
                                            <Virtualization EnableCurrentPageScrollOnly="false" EnableVirtualization="false" />
                                        </ClientSettings>
                                    </telerik:RadGrid>

                                </asp:Panel>
                            </NestedViewTemplate>
                            <Columns>
                                <telerik:GridBoundColumn DataField="CompanyId" UniqueName="CompanyId" Display="false"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LocationId" UniqueName="LocationId" Display="false"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="LocationNumber" HeaderText="Revenue Center #" HeaderButtonType="TextButton" DataField="LocationNumber" UniqueName="LocationNumber"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="LocationName" HeaderText="Revenue Center Name" HeaderButtonType="TextButton" DataField="LocationName" UniqueName="LocationName"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="CityState" HeaderText="City, State" HeaderButtonType="TextButton" DataField="CityState" UniqueName="CityState"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="LocationStatus" HeaderText="Status" DataField="LocationStatus" UniqueName="LocationStatus"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="EosCount" HeaderText="POS" DataField="EosCount" UniqueName="EosCount" DataFormatString="{0:#,##0}"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="KioskCount" HeaderText="Kiosk" DataField="KioskCount" UniqueName="KioskCount" DataFormatString="{0:#,##0}"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn SortExpression="OmsCount" HeaderText="OMS" DataField="OmsCount" UniqueName="OmsCount" DataFormatString="{0:#,##0}"></telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                        <ClientSettings AllowDragToGroup="false" AllowRowsDragDrop="false" AllowAutoScrollOnDragDrop="false" AllowColumnsReorder="false" AllowColumnHide="false" AllowRowHide="false" ReorderColumnsOnClient="false">
                            <Scrolling AllowScroll="false" SaveScrollPosition="true" UseStaticHeaders="false" />
                            <Animation AllowColumnReorderAnimation="false" AllowColumnRevertAnimation="false" />
                            <Resizing AllowColumnResize="false" AllowResizeToFit="false" AllowRowResize="false" EnableRealTimeResize="false" ResizeGridOnColumnResize="false"  ShowRowIndicatorColumn="false" />
                            <Selecting AllowRowSelect="false" CellSelectionMode="None" EnableDragToSelectRows="false" UseClientSelectColumnOnly="false" />
                            <Virtualization EnableCurrentPageScrollOnly="false" EnableVirtualization="false" />
                        </ClientSettings>
                    </telerik:RadGrid>

                </asp:Panel>
            </NestedViewTemplate>
            <Columns>
                <telerik:GridBoundColumn DataField="CompanyId" UniqueName="CompanyId" Display="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="CompanyName" HeaderText="Customer Name" HeaderButtonType="TextButton" DataField="CompanyName" UniqueName="CompanyName"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="CompanyIdentifier" HeaderText="ID" HeaderButtonType="TextButton" DataField="CompanyIdentifier" UniqueName="CompanyIdentifier"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="DatabaseType" HeaderText="Type" HeaderButtonType="TextButton" DataField="DatabaseType" UniqueName="DatabaseType"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="City" HeaderText="City" HeaderButtonType="TextButton" DataField="City" UniqueName="City"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="State" HeaderText="State" HeaderButtonType="TextButton" DataField="State" UniqueName="State"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="LocationCount" HeaderText="Revenue Centers" DataField="LocationCount" UniqueName="LocationCount" DataFormatString="{0:#,##0}"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="EosCount" HeaderText="POS" DataField="EosCount" UniqueName="EosCount" DataFormatString="{0:#,##0}"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="KioskCount" HeaderText="Kiosk" DataField="KioskCount" UniqueName="KioskCount" DataFormatString="{0:#,##0}"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="OmsCount" HeaderText="OMS" DataField="OmsCount" UniqueName="OmsCount" DataFormatString="{0:#,##0}"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="FirstOrderDate" DataFormatString="{0:M/d/yyyy}" HeaderText="First Order" HeaderButtonType="TextButton" DataField="FirstOrderDate" UniqueName="FirstOrderDate"
                    Aggregate="Min" FooterAggregateFormatString="First: {0}"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn SortExpression="LastOrderDate" DataFormatString="{0:M/d/yyyy}" HeaderText="Last Order" HeaderButtonType="TextButton" DataField="LastOrderDate" UniqueName="LastOrderDate"
                    Aggregate="Max" FooterAggregateFormatString="Latest: {0}"></telerik:GridBoundColumn>
                <telerik:GridNumericColumn SortExpression="NumberOfOrders" DataFormatString="{0:#,##0}" HeaderText="Orders" HeaderButtonType="TextButton" DataField="NumberOfOrders" 
                    Aggregate="Sum" FooterAggregateFormatString="Total: {0}"></telerik:GridNumericColumn>
            </Columns>
        </MasterTableView>
        <ClientSettings AllowDragToGroup="false" AllowRowsDragDrop="false" AllowAutoScrollOnDragDrop="false" AllowColumnsReorder="false" AllowColumnHide="false" AllowRowHide="false" ReorderColumnsOnClient="false">
            <ClientEvents OnGridCreated="OnGridCreated" OnCommand="RadGrid_OnCommand" />
            <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" />
            <Animation AllowColumnReorderAnimation="false" AllowColumnRevertAnimation="false" />
            <Resizing AllowColumnResize="false" AllowResizeToFit="false" AllowRowResize="false" EnableRealTimeResize="false" ResizeGridOnColumnResize="false"  ShowRowIndicatorColumn="false" />
            <Selecting AllowRowSelect="false" CellSelectionMode="None" EnableDragToSelectRows="false" UseClientSelectColumnOnly="false" />
            <Virtualization EnableCurrentPageScrollOnly="false" EnableVirtualization="false" />
        </ClientSettings>
    </telerik:RadGrid>
    </div>

    <input id="CompanyGridId" type="hidden" value="<%=CompanyGrid.ClientID%>" />
    <telerik:RadAjaxLoadingPanel ID="LoadingPanel1" runat="server" Skin="Windows7"></telerik:RadAjaxLoadingPanel>
    </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
