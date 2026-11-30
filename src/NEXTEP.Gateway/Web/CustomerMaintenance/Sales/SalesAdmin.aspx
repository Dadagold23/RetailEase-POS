<%@ Page Title="Sales Admin" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SalesAdmin.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Sales.SalesAdmin" %>

<%@ Register Src="~/Web/CustomerMaintenance/LocationProjectInvoiceEdit.ascx" TagPrefix="uc1" TagName="LocationProjectInvoiceEdit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function setInvoiceCommision(sender, eventArgs) {

            var amount = $find("txtAmount");
            var percent = $find("txtCommissionPercent");
            var commission = $("#lblCommissionAmount");

            try {
                var ot = (amount.get_value() * percent.get_value() / 100.0).toLocaleString();
                commission.html("$" + ot);
            } catch (e) {
                commission.html("$0");
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="cph" runat="server">
    <br />
    <div class="row">
        <div class="col-sm-12">
            <asp:LinkButton ID="lnkInvoiceSearch" Text="Invoice Search" OnClick="lnkInvoiceSearch_Click" runat="server"></asp:LinkButton>
            /&nbsp;
            <asp:LinkButton ID="lnkReports" Text="Reports" OnClick="lnkReports_Click" runat="server"></asp:LinkButton>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-12">
            <br />
        </div>
    </div>

    <asp:Panel ID="pnlInvoiceSearch" runat="server" DefaultButton="btnInvoiceSearch">
        <div class="row">
            <div class="col-sm-12">
                <asp:Label ID="lblInvSearch" runat="server" CssClass="labelText" Text="Invoice Number" />&nbsp;
                <asp:TextBox ID="txtInvoiceNum" runat="server" MaxLength="20" Width="150px" CssClass="dataText"></asp:TextBox>&nbsp;
                <asp:Button ID="btnInvoiceSearch" Width="100px" OnClick="btnInvoiceSearch_Click" Text="Search" runat="server" />
            </div>
        </div>
        <div class="row">
            <div class="col-sm-12">
            </div>
        </div>
        <div class="row">
            <div class="col-sm-12">
                <asp:Label ID="lblInvoiceNotFound" runat="server" CssClass="labelText" Text="Invoice Not Found" />&nbsp;
                <uc1:LocationProjectInvoiceEdit runat="server" ID="invoiceControl" />
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlReports" runat="server" Visible="false" CssClass="pageToolbar">
         <div class="row">
            <div class="col-sm-12 " >
                <div class="editorTitle">
            
                <asp:Label ID="Label1" runat="server" CssClass="editorTitleText" Text="Open Invoice Report" />&nbsp;
                </div>
            </div>
        </div>
         <div class="row">
            <div class="col-sm-12">
                <asp:Label ID="Label2" runat="server" CssClass="labelText" Text="Returns all revenue center project invoices that are currently open" />&nbsp;
                <asp:Button ID="btnRunOpenInvoice" Width="100px" OnClick="btnRunOpenInvoice_Click" Text="Run Report" runat="server" />
                
            </div>
        </div>
    </asp:Panel>
</asp:Content>
