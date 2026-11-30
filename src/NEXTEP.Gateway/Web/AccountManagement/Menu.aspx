<%@ Page Title="Accounts" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs"
    Inherits="NEXTEP.Gateway.Web.AccountManagement.Menu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <asp:Panel ID="pnlMain" runat="server">
        <div id="divIC" runat="server" class="menuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <asp:ImageButton ID="btnGuestAccounts" runat="server" Height="34px" Width="34px"
                                ImageUrl="~/Images/inventory-classes.jpg" OnClick="btnGuestAccounts_Click" />
                        </td>
                        <td class="menuTitle">
                            <asp:LinkButton ID="lnkGuestAccounts" runat="server" CssClass="menuPageText" Text="Guests and Accounts"
                                OnClick="lnkGuestAccounts_Click"></asp:LinkButton>
                        </td>
                        <td class="menuDescription">
                            <asp:Label ID="lblGA" runat="server" CssClass="menuPageText" Text="Manage Guests and Chargeable Accounts" />
                        </td>
                        <td style="width: 20px;"><a href="#" name="MenuCounter_InventoryClasses" class="MenuCount"></a></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div id="importDiv" runat="server" class="menuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <asp:ImageButton ID="btnImport" runat="server" Height="34px" Width="34px"
                                ImageUrl="~/Images/inventory-received.jpg" OnClick="btnImport_Click" />
                        </td>
                        <td class="menuTitle">
                            <asp:LinkButton ID="lnkImport" runat="server" CssClass="menuPageText" Text="Import Utility"
                                OnClick="lnkImport_Click"></asp:LinkButton>
                        </td>
                        <td class="menuDescription">
                            <asp:Label ID="lblImport" runat="server" CssClass="menuPageText" Text="Import Guests and Chargeable Accounts" />
                        </td>
                        <td style="width: 20px;"><a href="#" name="MenuCounter_ReceiveInventory" class="MenuCount"></a></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div id="chargeDiv" runat="server" class="menuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <asp:ImageButton ID="btnChargeable" runat="server" Height="34px" Width="34px"
                                ImageUrl="~/Images/inventory-reconcile.jpg" OnClick="btnChargeable_Click" />
                        </td>
                        <td class="menuTitle">
                            <asp:LinkButton ID="lnkCharge" runat="server" CssClass="menuPageText" Text="Chargeable Account Types"
                                OnClick="lnkCharge_Click"></asp:LinkButton>
                        </td>
                        <td class="menuDescription">
                            <asp:Label ID="lblCharge" runat="server" CssClass="menuPageText" Text="Manage Chargeable Account Types" />
                        </td>
                        <td style="width: 20px;"><a href="#" name="MenuCounter_ReconcileInventory" class="MenuCount"></a></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div id="voucherDiv" runat="server" class="menuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <asp:ImageButton ID="btnVoucher" runat="server" Height="34px" Width="34px"
                                ImageUrl="~/Images/Tenders.jpg" OnClick="btnVoucher_Click" />
                        </td>
                        <td class="menuTitle">
                            <asp:LinkButton ID="lnkVoucher" runat="server" CssClass="menuPageText" Text="View Vouchers"
                                OnClick="lnkVoucher_Click"></asp:LinkButton>
                        </td>
                        <td class="menuDescription">
                            <asp:Label ID="lblVoucher" runat="server" CssClass="menuPageText" Text="Manage Guest Meal Vouchers" />
                        </td>
                        <td style="width: 20px;"><a href="#" name="MenuCounter_ReconcileInventory" class="MenuCount"></a></td>
                    </tr>
                </table>
            </fieldset>
        </div>
    </asp:Panel>
</asp:Content>