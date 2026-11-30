<%@ Page Title="Inventory" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="NEXTEP.Gateway.Web.InventoryManagement.Menu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">


<asp:Panel ID="pnlMain" runat="server">
 <div id="divIC" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem"  >
            <tr>
                <td class="menuImage">
                   <asp:ImageButton ID="btnInventoryClasses" runat="server" Height="34px" Width="34px"
                                    ImageUrl="~/Images/inventory-classes.jpg" OnClick="btnInventoryClasses_Click" />
                </td>
                <td class="menuTitle">
                    <asp:LinkButton ID="lnkInventoryClasses" runat="server" CssClass="menuPageText" Text="Inventory Classes"
                                                OnClick="lnkInventoryClasses_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                    
                      <asp:Label ID="lblInventoryClasses" runat="server" CssClass="menuPageText" Text="Manage Revenue Center Inventory Classes" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_InventoryClasses" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>


 <div id="div1" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem"  >
            <tr>
                <td class="menuImage">
                   <asp:ImageButton ID="btnReceiveInventory" runat="server" Height="34px" Width="34px"
                                    ImageUrl="~/Images/inventory-received.jpg" OnClick="btnReceiveInventory_Click" />
                </td>
                <td class="menuTitle">
                     <asp:LinkButton ID="lnkReceiveInventory" runat="server" CssClass="menuPageText" Text="Receive Inventory"
                                                OnClick="lnkReceiveInventory_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                    <asp:Label ID="lblReceiveInventory" runat="server" CssClass="menuPageText" Text="Manage Revenue Center Receive Inventory" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_ReceiveInventory" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>



 <div id="div2" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem"  >
            <tr>
                <td class="menuImage">
                  <asp:ImageButton ID="btnReconcileInventory" runat="server" Height="34px" Width="34px"
                                    ImageUrl="~/Images/inventory-reconcile.jpg" OnClick="btnReconcileInventory_Click" />
                </td>
                <td class="menuTitle">
 <asp:LinkButton ID="lnkReconcileInventory" runat="server" CssClass="menuPageText" Text="Reconcile Inventory"
                                                OnClick="lnkReconcileInventory_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                    <asp:Label ID="lblReconcileInventory" runat="server" CssClass="menuPageText" Text="Manage Revenue Center Reconcile Inventory" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_ReconcileInventory" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>



 <div id="div3" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem"  >
            <tr>
                <td class="menuImage">
                   <asp:ImageButton ID="btnEditInventory" runat="server" Height="34px" Width="34px"
                                    ImageUrl="~/Images/inventory-reconcile.jpg" OnClick="btnEditInventory_Click" />
                </td>
                <td class="menuTitle">
  <asp:LinkButton ID="lnkEditInventory" runat="server" CssClass="menuPageText" Text="Edit Inventory"
                                                OnClick="lnkEditInventory_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                    <asp:Label ID="Label2" runat="server" CssClass="menuPageText" Text="Edit Inventory" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_EditInventory" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>


 <div id="div4" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem"  >
            <tr>
                <td class="menuImage">
                    <asp:ImageButton ID="btnInventoryException" runat="server" Height="34px" Width="34px"
                                    ImageUrl="~/Images/inventory-reconcile.jpg" OnClick="btnInventoryException_Click" />
                </td>
                <td class="menuTitle">
                    <asp:LinkButton ID="lnkInventoryException" runat="server" CssClass="menuPageText" Text="Inventory Exception"
                                                OnClick="lnkInventoryException_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                    <asp:Label ID="Label1" runat="server" CssClass="menuPageText" Text="Manage Revenue Center Inventory Exceptions" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_InventoryException" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>

<div id="div5" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem"  >
            <tr>
                <td class="menuImage">
                    <asp:ImageButton ID="btnOrderInventory" runat="server" Height="34px" Width="34px"
                                    ImageUrl="~/Images/inventory-reconcile.jpg" OnClick="btnOrderInventory_Click" />
                </td>
                <td class="menuTitle">
                    <asp:LinkButton ID="lnkOrderInventory" runat="server" CssClass="menuPageText" Text="Order Inventory"
                                                OnClick="lnkOrderInventory_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                    <asp:Label ID="lblOrderInventory" runat="server" CssClass="menuPageText" Text="Order Inventory From myVendors" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_OrderInventory" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>

<div id="div6" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem"  >
            <tr>
                <td class="menuImage">
                    <asp:ImageButton ID="btnPurchaseOrders" runat="server" Height="34px" Width="34px"
                                    ImageUrl="~/Images/inventory-reconcile.jpg" OnClick="btnPurchaseOrders_Click" />
                </td>
                <td class="menuTitle">
                    <asp:LinkButton ID="lnkPurchaseOrders" runat="server" CssClass="menuPageText" Text="Purchase Orders"
                                                OnClick="lnkPurchaseOrders_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                    <asp:Label ID="lblPurchaseOrders" runat="server" CssClass="menuPageText" Text="Review Purchase Orders" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_PurchaseOrders" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>


</asp:Panel>
</asp:Content>
