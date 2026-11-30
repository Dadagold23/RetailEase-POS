<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ItemsByAttribute.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ItemsByAttribute" %>
<div id="Div1" style="OVERFLOW:auto; WIDTH:100%; HEIGHT:200px;" >
    <asp:GridView PageSize="1000000" ID="dgItems" runat="server" AutoGenerateColumns="False" CellPadding="2"
    DataKeyNames="POSID"
    EmptyDataText="No Items Found!" BorderStyle="None" Width="100%" EnableViewState="False">
        <Columns>
            <asp:BoundField DataField="Enabled" HeaderText="Enabled">
                <ItemStyle HorizontalAlign="Left" Width="20px" />
                <HeaderStyle HorizontalAlign="Left" />
            </asp:BoundField>
            <asp:BoundField DataField="POSID" HeaderText="Item">
                <ItemStyle HorizontalAlign="Left" Width="60px" />
                <HeaderStyle HorizontalAlign="Left" />
            </asp:BoundField>
            <asp:BoundField DataField="ButtonText" HeaderText="Button Text">
                <ItemStyle HorizontalAlign="Left" Width="250px" />
                <HeaderStyle HorizontalAlign="Left" />
            </asp:BoundField>
            <asp:BoundField DataField="Price" HeaderText="Price">
                <ItemStyle HorizontalAlign="Right" Width="60px" />
                <HeaderStyle HorizontalAlign="Right" />
            </asp:BoundField>
        </Columns>
    </asp:GridView>
</div>