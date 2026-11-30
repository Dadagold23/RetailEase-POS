<%@ Page Title="Drawer Management" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="DrawerManagement.aspx.cs" Inherits="NEXTEP.Gateway.Web.LocationMaintenance.DrawerManagement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript">
        function printReport() {
            var mywindow = window.open('', 'PRINT', 'height=400,width=600');

            var objElm = $("#reportPrint");

            mywindow.document.write('<html><head><title>' + document.title + '</title>');
            mywindow.document.write('</head><body >');
            mywindow.document.write($('<div/>').append(objElm.clone()).html());
            mywindow.document.write('</body></html>');

            mywindow.document.close(); // necessary for IE >= 10
            mywindow.focus(); // necessary for IE >= 10*/

            mywindow.print();
            mywindow.close();

            return true;
        }
    </script>
    <div class="container" style="width: 100%; margin-top: 10px">
        <div class="row">
            <div class="col-md-4 text-right">
                <asp:Button runat="server" ID="btnPreviousDay" Text="Previous Day" OnClick="btnPreviousDay_Click" />
            </div>
            <div class="col-md-4 text-center">
                <telerik:RadDatePicker ID="rdpDay" runat="server" Style="display: inline-block;" AutoPostBack="true" OnSelectedDateChanged="rdpDay_SelectedDateChanged" />
            </div>
            <div class="col-md-4">
                <asp:Button runat="server" ID="btnNextDay" Text="Next Day" OnClick="btnNextDay_Click" />
            </div>
        </div>
        <div class="row" style="margin-top: 20px;">
            <div class="RadGrid RadGrid_NEXTEP">
                <asp:Repeater runat="server" ID="rptDrawerAssignments" OnItemDataBound="rptDrawerAssignments_ItemDataBound">
                    <HeaderTemplate>
                        <div class="rgMasterTable">
                            <div class="col-md-2 rgHeader">
                                <strong>Cashier</strong>
                            </div>
                            <div class="col-md-2 rgHeader">
                                <strong>Device</strong>
                            </div>
                            <div class="col-md-2 rgHeader">
                                <strong>Drawer Id</strong>
                            </div>
                            <div class="col-md-2 rgHeader">
                                <strong>Status</strong>
                            </div>
                            <div class="col-md-2 rgHeader">
                                <strong>Over/Under</strong>
                            </div>
                            <div class="col-md-2 rgHeader">
                                &nbsp;
                            </div>
                        </div>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <div style="clear:both;">
                            <div class="col-md-2">
                                <%# Eval("Cashier") %>
                            </div>
                            <div class="col-md-2">
                                <%# Eval("Device") %>
                            </div>
                            <div class="col-md-2">
                                <%# Eval("DrawerId") %>
                            </div>
                            <div class="col-md-2">
                                <%# Eval("Action") %>
                            </div>
                            <div class="col-md-2">
                                $<%# Eval("OverUnderAmount") %>
                            </div>
                            <div class="col-md-2">
                                <asp:Button ID="btnBalanaced" runat="server" Text="Balance" CommandName="Balance" OnClick="btnBalanaced_Click" style="margin: 1px;"/>
                                <asp:Button ID="btnGenerateReport" runat="server" Text="Display Report" CommandArgument='<%#Eval("DrawerLogId")%>' CommandName="GenerateReport" OnClick="btnBalanaced_Click" />
                                <asp:Label ID="lblBalanced" runat="server" Text="Balanced" />
                                <asp:Label ID="lblWaitBalanced" runat="server" Text="Balancing In Progress" />
                            </div>
                        </div>
                    </ItemTemplate>
                    <FooterTemplate>
                        <div class="row">
                            <div class="col-md-12">
                                <asp:Label runat="server" ID="lblNoRecords" Text="No records to display." />
                            </div>
                        </div>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
        <asp:HiddenField runat="server" ID="hdfAssignmentId" />
        <asp:HiddenField runat="server" ID="hdfDeviceId" />
        <asp:Panel runat="server" ID="pnlBalanaceDrawer" Visible="false">
            <div class="row" style="margin-top: 20px;">
                <div>
                    <div class="col-md-2 text-right">
                        Amount:
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox runat="server" ID="txtAmount" />
                    </div>
                </div>
            </div>
            <div class="row" style="margin-top: 05px;">
                <div>
                    <asp:Panel runat="server" ID="pnlDrawerTipAmount" Visible="false">
                        <div class="col-md-2 text-right">
                            Tip Amount:
                        </div>
                        <div class="col-md-2">
                            <asp:TextBox runat="server" ID="txtTipAmount" />
                        </div>
                    </asp:Panel>
                    <div class="col-md-2">
                        <asp:Button ID="btnBalanacedDrawer" runat="server" Text="Balance" OnClick="btnBalanceDrawer_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlDrawerReport" Visible="false">
            <div style="margin-top: 20px">
                <asp:Button runat="server" id="reportPrintButton" Text="Print Report" OnClientClick="printReport(); return false;" />
                <div class="RadGrid RadGrid_NEXTEP" style="border: 0px;">
                    <div id="reportPrint">
                        <asp:Repeater runat="server" ID="rptDrawerReport" OnItemDataBound="rptDrawerReport_ItemDataBound">
                            <HeaderTemplate>
                                <div class="rgMasterTable">
                                    <div class="col-md-2 rgHeader col-md-offset-4" style="display:inline-block">
                                        <strong>Title</strong>
                                    </div>
                                    <div class="col-md-2 rgHeader" style="display:inline-block">
                                        <strong>Value</strong>
                                    </div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div style="clear:both;">
                                    <div class="col-md-2 col-md-offset-4" style="display:inline-block">
                                        <%# Eval("Title") %>
                                    </div>
                                    <div class="col-md-2" style="display:inline-block">
                                        <%# Eval("Value") %>
                                    </div>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                                <div class="row">
                                    <div class="col-md-12">
                                        <asp:Label runat="server" ID="lblDrawerReportNoRecords" Text="No records to display." />
                                    </div>
                                </div>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
