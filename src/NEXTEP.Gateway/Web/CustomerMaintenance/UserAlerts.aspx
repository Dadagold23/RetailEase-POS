<%@ Page Language="C#" MasterPageFile="~/Gateway.Master" AutoEventWireup="true" CodeBehind="UserAlerts.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.UserAlerts" Title="User Alerts" %>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
                    <table width="100%">
                        <tr>
                            <td align="left" class="pageToolbar">
                                <asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>&nbsp;
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />&nbsp;
                                <asp:Button id="btnSearch" runat="server" CssClass="toolbarButton" Text="Search" OnClick="btnSearch_Click"/>
                                <input id="HiddenBox" type="text" style="visibility:hidden; width: 1px" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:SqlDataSource ID="AlertsDataSource" runat="server" ConnectionString="<%$ ConnectionStrings:nexgateway %>" 
                                    SelectCommand="SELECT [AlertId], [AlertName], [Description] FROM [Alerts] ORDER BY [AlertId]" OnSelecting="AlertsDataSource_Selecting">                                                
                                </asp:SqlDataSource>
                                <asp:GridView ID="dgAlerts" runat="server" AllowPaging="False" AutoGenerateColumns="False" CellPadding="2" Font-Names="Trebuchet MS" Font-Overline="False" Font-Size="9pt" ForeColor="#333333" GridLines="Horizontal" AllowSorting="True" CaptionAlign="Top" DataSourceID="AlertsDataSource" DataKeyNames="AlertId" EmptyDataText="No Alerts Found!" BorderStyle="None" Width="100%" OnPreRender="dgAlerts_PreRender">
                                    <FooterStyle BackColor="#1B3E91" Font-Bold="True" Font-Names="Trebuchet MS" Font-Size="9pt" ForeColor="White" Height="18px" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemStyle HorizontalAlign="Center" Width="25px" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkUserAlert" runat="server" AutoPostBack="true" OnCheckedChanged="chkUserAlert_Clicked" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="Description" >
                                            <ItemStyle HorizontalAlign="Left" Width="575px" />
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:BoundField>
                                    </Columns>
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <EditRowStyle BackColor="#999999" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <PagerStyle BackColor="White" ForeColor="#1B3E91" HorizontalAlign="Left" Font-Names="Trebuchet MS" Font-Size="9pt" Height="24px" />
                                    <HeaderStyle BackColor="#1B3E91" Font-Bold="False" Font-Names="Trebuchet MS" Font-Size="8pt"
                                        ForeColor="White" Height="16px" Wrap="True" />
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <EmptyDataRowStyle BackColor="White" BorderColor="White" BorderStyle="None" BorderWidth="0px"
                                        Font-Bold="True" Font-Names="Trebuchet MS" Font-Size="9pt" Height="18px" Width="475px" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>

</asp:Content>
