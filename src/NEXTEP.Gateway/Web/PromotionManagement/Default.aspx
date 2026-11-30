<%@ Page Title="Promotions" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.Menu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

     <div id="div2" runat="server" class="menuArea">
        <fieldset class="menuBorder">
            <table class="menuItem"  >
                <tr>
                    <td class="menuImage">
                          <asp:ImageButton ID="btnDiscounts" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/Receipt.jpg"
                                        OnClick="btnDiscounts_Click" />
                    </td>
                    <td class="menuTitle">
                      <asp:LinkButton ID="lnkDiscounts" runat="server" CssClass="menuPageText" Text="Discounts"
                                                    OnClick="lnkDiscounts_Click"></asp:LinkButton>
          
                    </td>
                    <td class="menuDescription">
                       <asp:Label ID="lblDiscounts" runat="server" CssClass="menuPageText" Text="Manage Discounts" />
                    </td>
                </tr>                                                    
            </table>
        </fieldset>
    </div>

    <div id="div1" runat="server" class="menuArea">
        <fieldset class="menuBorder">
            <table class="menuItem"  >
                <tr>
                    <td class="menuImage">
                        <asp:ImageButton ID="btnPromotions" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/Receipt.jpg" OnClick="btnPromotions_Click" />
                    </td>
                    <td class="menuTitle">
                      <asp:LinkButton ID="lnkPromotions" runat="server" CssClass="menuPageText" Text="Promotions"
                                                    OnClick="lnkPromotions_Click"></asp:LinkButton>
          
                    </td>
                    <td class="menuDescription">
                       <asp:Label ID="lblPromotions" runat="server" CssClass="menuPageText" 
                                                    Text="Manage Promotions" />
                    </td>
                </tr>                                                    
            </table>
        </fieldset>
    </div>

    <div id="divCouponLink" runat="server" class="menuArea">
        <fieldset class="menuBorder">
            <table class="menuItem"  >
                <tr>
                    <td class="menuImage">
                        <asp:ImageButton ID="btnCoupons" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/Receipt.jpg" OnClick="btnCoupons_Click" />
                    </td>
                    <td class="menuTitle">
                      <asp:LinkButton ID="lnkCoupons" runat="server" CssClass="menuPageText" Text="Coupons"
                                                    OnClick="lnkCoupons_Click"></asp:LinkButton>
          
                    </td>
                    <td class="menuDescription">
                       <asp:Label ID="lblCoupons" runat="server" CssClass="menuPageText" 
                                                    Text="Generate Coupons" />
                    </td>
                </tr>                                                    
            </table>
        </fieldset>
    </div>

</asp:Content>
