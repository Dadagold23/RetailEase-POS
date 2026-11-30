<%@ Page Title="3rd Party Menu Sync Details" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" 
    CodeBehind="ThirdPartyMenuSyncDetails.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ThirdPartyMenuSyncDetails" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
    <asp:Panel ID="pnlSyncHistoryDetails" runat="server" style="display: inline">

        <table style="width: 100%">
        <tr class="editorTitle">
            <td>
                <asp:Label ID="lblSyncHIstoryTitle" Width="400" runat="server" Text="Details" CssClass="editorTitleText" />
            </td>
        </tr>
    </table>
    <div class="pageToolbar">
    <table width="100%">
        <tr>
            <td width="5%">
                <asp:Label ID="Label1" runat="server" Text="Date:" CssClass="toolbarText" />
            </td>
            <td>
				<asp:Label ID="labelStartDate" runat="server" CssClass="toolbarText" />
            </td>
        </tr>
        <tr>
            <td width="5%">
                <asp:Label ID="Label2" runat="server" Text="Source:" CssClass="toolbarText" />
            </td>
            <td>
                <asp:Label ID="labelSource" runat="server" CssClass="toolbarText"></asp:Label>
            </td>
        </tr>
    </table>
    <asp:Label ID="itemsChanged" runat="server" Text="Label">Items Changed:</asp:Label>
    </div>
        <telerik:RadGrid ID="auditDetailsGrid" runat="server" OnNeedDataSource="grdSyncHistoryDetails_NeedDataSource" AllowFilteringByColumn="True">

                <ClientSettings AllowRowsDragDrop="false" Selecting-AllowRowSelect="false">
                    <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="290px" />
                    <Selecting AllowRowSelect="false" EnableDragToSelectRows="false" />
                    <ClientEvents OnGridCreated="SetGridSize" />
                </ClientSettings>
                <GroupingSettings CaseSensitive="false"></GroupingSettings>
                 <MasterTableView AutoGenerateColumns="False" TableLayout="Fixed" NoMasterRecordsText="No Details Found!" AllowSorting="true" AllowFilteringByColumn="True">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="posId" HeaderText="POS ID" UniqueName="posId" CurrentFilterFunction="Contains" 
                                        AutoPostBackOnFilter="false" ShowFilterIcon="false" FilterDelay="1000">
                                        <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                        <ItemStyle HorizontalAlign="Left" Width="10%"/>
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="item" HeaderText="Item" UniqueName="item" CurrentFilterFunction="Contains" 
                                        AutoPostBackOnFilter="false" ShowFilterIcon="false" FilterDelay="1000">
                                        <HeaderStyle HorizontalAlign="Left" Width="15%" />
                                        <ItemStyle HorizontalAlign="Left" Width="15%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="fieldType" HeaderText="Field" UniqueName="fieldType">
                                        <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                        <ItemStyle HorizontalAlign="Left" Width="10%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn AllowFiltering="false" DataField="originalValue" HeaderText="Original Value" UniqueName="originalValue">
                                        <HeaderStyle HorizontalAlign="Left" Width="25%" />
                                        <ItemStyle HorizontalAlign="Left" Width="25%" />
                                    </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn AllowFiltering="false" DataField="newValue" HeaderText="New Value" UniqueName="newValue">
                                        <HeaderStyle HorizontalAlign="Left" Width="25%" />
                                        <ItemStyle HorizontalAlign="Left" Width="25%" />
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
            </telerik:RadGrid>
        </asp:Panel>  
    <div class="col-md-12">
        <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
    </div>
</asp:Content>

