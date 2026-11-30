<%@ Page Title="Coupon History" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="CouponHistory.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.CouponHistory" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
         <script type="text/javascript">
         _resizeGrid = '<%= rgCouponHistory.ClientID %>';
         _resizeGridOffset = 100;

         </script>

    <div>
        <asp:Label ID="lblName" runat="server" CssClass="labelText"></asp:Label><br />
        <asp:Label ID="lblAmount" runat="server" CssClass="labelText"></asp:Label><br />
        <asp:Label ID="lblExpiration" runat="server" CssClass="labelText"></asp:Label>
    </div>
    <br />
    <telerik:RadGrid ID="rgCouponHistory" runat="server" GridLines="Horizontal" EnableEmbeddedSkins="false" Skin="NEXTEP">
        
        <ClientSettings>
            <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="200px" />
            <Resizing AllowResizeToFit="True" AllowColumnResize="true" ResizeGridOnColumnResize="true" AllowRowResize="true"  />
	    </ClientSettings>
        <MasterTableView NoMasterRecordsText="No history was found for this coupon definition" AllowSorting="false">
            <Columns>
                <telerik:GridBoundColumn DataField="CouponNumber" HeaderText="Coupon Number" Resizable="true">
                </telerik:GridBoundColumn>

                <telerik:GridBoundColumn DataField="Redeemed" HeaderText="Redeemed" Resizable="true">
                </telerik:GridBoundColumn>

                <telerik:GridBoundColumn DataField="RedeemedDate" HeaderText="Date Redeemed" DataFormatString="{0:MM/dd/yyyy}" Resizable="true">
                </telerik:GridBoundColumn>

                <telerik:GridBoundColumn DataField="VoidDate" HeaderText="Date Voided" DataFormatString="{0:MM/dd/yyyy}" Resizable="true">
                </telerik:GridBoundColumn>

            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
</asp:Content>
