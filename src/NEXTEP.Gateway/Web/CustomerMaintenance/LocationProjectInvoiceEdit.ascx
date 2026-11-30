<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LocationProjectInvoiceEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.LocationProjectInvoiceEdit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<br />

<div class="pageToolbar" style="padding-top:10px;padding-bottom:10px">
    <div class="row">
        <div class="col-sm-12">
            <div class="editorTitle">
                <asp:ImageButton ID="lnkDelete" runat="server" Width="16px" Height="16px" CommandName="Delete" ImageUrl="~/images/Delete.png" Visible="true"
                    ToolTip="Click to remove invoice" OnClientClick="return confirm('Delete this Invoice?')" />

                &nbsp;
                <asp:Label ID="lblPopupTitle" runat="server" Text="Invoice" CssClass="editorTitleText"></asp:Label>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-sm-6">
            <table style="width: 100%">
                <tr>
                    <td style="text-align: left; width: 150px">
                        <asp:Label ID="lblSearch" runat="server" CssClass="labelText" Text="Invoice Number:" />&nbsp;
                    </td>
                    <td style="text-align: left">
                        <asp:TextBox ID="txtNumber" runat="server" MaxLength="20" Width="100px" CssClass="dataText"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Invoice Date:" />&nbsp;</td>
                    <td>
                        <telerik:RadDatePicker ID="txtInvoiceDate" DateFormat="MM/dd/yyyy" runat="server" Width="100px"
                            CssClass="dataText" SkinID="NEXTEP">
                        </telerik:RadDatePicker>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label16" runat="server" CssClass="labelText" Text="Amount:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtAmount" 
                            runat="server" MinValue="-999999" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="99999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setInvoiceCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Paid Date:" />&nbsp;</td>
                    <td>
                        <telerik:RadDatePicker ID="txtPaidDate" DateFormat="MM/dd/yyyy" runat="server" Width="100px"
                            CssClass="dataText" SkinID="NEXTEP">
                        </telerik:RadDatePicker>
                    </td>
                </tr>
            </table>
        </div>
        <div class="col-sm-6">
            <table>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" CssClass="labelText" Text="Commission %:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtCommissionPercent" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="100" Type="Percent" CssClass="dataText" ClientEvents-OnValueChanged="setInvoiceCommision">
                            <NumberFormat DecimalDigits="2" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; width: 150px">
                        <asp:Label ID="Label4" runat="server" CssClass="labelText" Text="Commission $:" />&nbsp;</td>
                    <td style="text-align: right">
                        <asp:Label ClientIDMode="Static" ID="lblCommissionAmount" runat="server" CssClass="labelHeaderText" Text="$0" />

                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label3" runat="server" CssClass="labelText" Text="Commission Paid:" />&nbsp;</td>
                    <td>
                        <telerik:RadDatePicker ID="txtCommisionPaid" DateFormat="MM/dd/yyyy" runat="server" Width="100px"
                            CssClass="dataText" SkinID="NEXTEP">
                        </telerik:RadDatePicker>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-12">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="60px"
                Text="OK" runat="server" />
            &nbsp;
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="60px"
                Text="Cancel" runat="server" />

        </div>
    </div>
</div>

