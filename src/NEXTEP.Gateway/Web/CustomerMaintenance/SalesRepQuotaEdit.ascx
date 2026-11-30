<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SalesRepQuotaEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.SalesRepQuotaEdit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<br />
<script type="text/javascript">
</script>

<div class="pageToolbar" style="padding-top: 10px; padding-bottom: 10px">
    <div class="row">
        <div class="col-sm-12">
            <div class="editorTitle">
                <asp:ImageButton ID="lnkDelete" runat="server" Width="16px" Height="16px" CommandName="Delete" ImageUrl="~/images/Delete.png" Visible="true"
                    ToolTip="Click to remove year" OnClientClick="return confirm('Delete this year?')" />

                &nbsp;
                <asp:Label ID="lblPopupTitle" runat="server" Text="Monthly Sales Quotas" CssClass="editorTitleText"></asp:Label>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-sm-6">
            <table style="width: 100%">
                <tr>
                    <td style="width:100px">
                        <asp:Label ID="Label3" runat="server" CssClass="labelText" Text="Year:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox Width="100px" ID="radYear" runat="server" MinValue="2010" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="2040" Type="Number" NumberFormat-GroupSeparator="" CssClass="dataText">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
            </table>
        </div><div class="col-sm-6">
            <table style="width: 100%">
                <tr>
                    <td style="width:100px">
                        <asp:Label ID="Label13" runat="server" CssClass="labelText" Text="Total Quota:" />&nbsp;</td>
                    <td>
                        <asp:Label ClientIDMode="Static" ID="lblTotalQuota" runat="server" CssClass="labelHeaderText" Text="$0.00" />
                    </td>
                </tr>
            </table>
        </div>
    </div>


    <div class="row">
        <div class="col-sm-6">
            <table style="width: 100%">
                <tr>
                    <td style="width:100px">
                        <asp:Label ID="Label16" runat="server" CssClass="labelText" Text="January:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtJan" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" CssClass="labelText" Text="February:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtFeb" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" CssClass="labelText" Text="March:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtMar" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label6" runat="server" CssClass="labelText" Text="April:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtApr" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label7" runat="server" CssClass="labelText" Text="May:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtMay" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label8" runat="server" CssClass="labelText" Text="June:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtJun" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
            </table>
        </div>
        <div class="col-sm-6">
            <table>
                   <tr>
                    <td style="width:100px">
                        <asp:Label ID="Label4" runat="server" CssClass="labelText" Text="July:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtJuly" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label5" runat="server" CssClass="labelText" Text="August:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtAug" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label9" runat="server" CssClass="labelText" Text="September:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtSept" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label10" runat="server" CssClass="labelText" Text="October:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtOct" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label11" runat="server" CssClass="labelText" Text="November:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtNov" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label12" runat="server" CssClass="labelText" Text="December:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtDec" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setYearCommision">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
            
            </table>
        </div>
    </div>
    <div class="row" style="padding-top: 20px">
        <div class="col-sm-12">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="60px"
                Text="OK" runat="server" />
            &nbsp;
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="60px"
                Text="Cancel" runat="server" />
        </div>
    </div>
</div>
