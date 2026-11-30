<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SoftwareLicensing.aspx.cs" Inherits="NEXTEP.Gateway.Web.Account.SoftwareLicensing" Title="Software Maintenance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

    <table width="100%">
        <tr>
            <td align="left" >
                <table class="editorContainer"  width="100%">
                        <tr>
                            <td align="left">
                                <table class="editor" width="100%">
                                    <tr class="editorTitle">
                                        <td >
                                            <asp:Label ID="Label2" runat="server" Text="Software Maintenance" CssClass="editorTitleText"></asp:Label>
                                        </td>
                                   </tr>
                                   <tr >
                                        <td >
                                            <asp:Label ID="lblWarning" runat="server" Text="Software maintenance will soon expire or has expired for the location(s) below. Please contact NEXTEP for more information" CssClass="toolbarText"></asp:Label>
                                            <asp:Label ID="lblGood" runat="server" Text="Software maintenance is up to date for all listed locations." CssClass="toolbarText"></asp:Label>
                                        </td>
                                   </tr>
                                    <tr>
                                        <td class="emptySeperator">
                                        </td>
                                    </tr>
                             </table>
                          </td>
                    </tr>
               </table>
            
            </td>
       </tr>
        <tr>
            <td>
                <div id="grdWithScroll" style="OVERFLOW:auto; WIDTH:100%; HEIGHT:100%" >
                    <asp:GridView AllowPaging="false" PageIndex="2" PageSize="10000" ID="dgLocations" runat="server" DataKeyNames="LocationId" EmptyDataText="No Locations Found!"
                        width="600px" OnPageIndexChanged="dgLocations_PageIndexChanged" OnPageIndexChanging="dgLocations_PageIndexChanging"  >
                        <Columns>
                            <asp:BoundField DataField="Name" HeaderText="Revenue Center" SortExpression="Name">
                                <ItemStyle HorizontalAlign="Left" Width="200px" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="LocationIdentifier" HeaderText="Revenue Center Id" SortExpression="LocationIdentifier">
                                <ItemStyle HorizontalAlign="Left" Width="100px" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="City" HeaderText="City" SortExpression="City">
                                <ItemStyle HorizontalAlign="Left" Width="75px" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="State" HeaderText="State" SortExpression="State">
                                <ItemStyle HorizontalAlign="Center" Width="50px" />
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Expires On" >
                                <ItemTemplate>
                                      <asp:Label runat="server" CssClass='<%# GetExipirationCss(Eval("SupportExpiration")) %>' Text='<%# GetExipirationDate(Eval("SupportExpiration")) %>'  ></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="140px" />
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </td>
        </tr>
    </table>
    
    <br />
</asp:Content>
