<%@ Page Title="Sales Dashboard" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SalesDashboard.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Sales.SalesDashboard" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph" runat="server">
    <br />

    <div class="row">
        <div class="col-sm-4 col-sm-offset-4" style="text-align:center">
            <asp:LinkButton ID="lnkMonth"  Text="Month" OnClick="lnkMonth_Click" runat="server"></asp:LinkButton>
            /&nbsp;<asp:LinkButton ID="lnkQuarter" Text="Quarter" OnClick="lnkQuarter_Click" runat="server"></asp:LinkButton>
            /&nbsp;<asp:LinkButton ID="lnkYear" Text="Year" OnClick="lnkYear_Click" runat="server"></asp:LinkButton>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-6 col-sm-offset-3" style="text-align:center">
            <asp:ImageButton ID="lnkBack" ImageUrl="~\Images\backarrow.png" OnClick="lnkBack_Click" runat="server"></asp:ImageButton>
            &nbsp;<asp:Label ID="lblStatus" Width="180px" runat="server" CssClass="headerText" Text="September (52%)" />&nbsp;
            <asp:ImageButton ID="lnkNext" ImageUrl="~\Images\nextarrow.png" OnClick="lnkNext_Click" runat="server"></asp:ImageButton>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-8 col-sm-offset-2" >
                <telerik:RadGrid ID="grdSales" runat="server" Width="100%" AllowPaging="true" AllowSorting="false"
                OnNeedDataSource="grdSales_NeedDataSource"
                OnDetailTableDataBind="grdSales_DetailTableDataBind"
                PageSize="100" 
                GridLines="Horizontal" 
                EnableEmbeddedSkins="false" 
                AllowFilteringByColumn="false" Skin="NEXTEP"
                ShowFooter="true" AllowMultiRowEdit="false">

                <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                    AutoGenerateColumns="false" DataKeyNames="UserId" BorderStyle="None"
                    InsertItemPageIndexAction="ShowItemOnLastPage" >

                    <DetailTables>
                        <telerik:GridTableView DataKeyNames="LocationProjectId"  ShowFooter="false"
                            NoDetailRecordsText="No Projects Found" RetainExpandStateOnRebind="false" AllowSorting="true"  >
                            <Columns>
                                <telerik:GridBoundColumn HeaderText="Customer" DataField="CompanyIdentifier">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Revenue Center" DataField="Location">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Project Id" DataField="ProjectId" >
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Close Date" DataField="ClosedDate" DataFormatString="{0:MM/dd/yyyy}">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Actual" DataField="Actual" DataFormatString="${0:#,###,###}">
                                    <HeaderStyle HorizontalAlign="Right" />
                                    <ItemStyle HorizontalAlign="Right" />
                                </telerik:GridBoundColumn>
                            </Columns>
                        </telerik:GridTableView>
                    </DetailTables>

                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Sales Rep" SortExpression="SalesRep" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lblName" Width="100px" runat="server" Text='<%# Eval("SalesRep") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                Total
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn DataField="Quota" HeaderText="Quota"
                            SortExpression="Quota" UniqueName="Quota"
                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right" Aggregate="Sum" FooterAggregateFormatString="${0:###,###,###,###}"> 
                            <ItemTemplate>
                                <asp:Label ID="lblQuota" Width="85px" runat="server" Text='<%# "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "Quota").ToString()).ToString("##,###,###") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                         <telerik:GridTemplateColumn DataField="Actual" HeaderText="Actual"
                            SortExpression="Actual" UniqueName="Actual"
                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right" Aggregate="Sum" FooterAggregateFormatString="${0:###,###,###,###}">
                            <ItemTemplate>
                                <asp:Label ID="lblActual" Width="85px" runat="server" Text='<%# "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "Actual").ToString()).ToString("##,###,###") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                          <telerik:GridTemplateColumn DataField="Percent" HeaderText="%"
                            SortExpression="Percent" UniqueName="Percent"
                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right" ItemStyle-Width="70px" HeaderStyle-Width="70px" >
                            <ItemTemplate>
                                <asp:Label ID="lblPercent" Width="100%" runat="server" Text='<%# (decimal.Parse(DataBinder.Eval(Container.DataItem, "Percent").ToString()) * 100.0m).ToString("##,###,###.0") + "%" %>'
                                    CssClass='<%# GetLabelColor(decimal.Parse(DataBinder.Eval(Container.DataItem, "PercentCompleted").ToString())  
                                                        , decimal.Parse(DataBinder.Eval(Container.DataItem, "PercentOfRange").ToString())) %>' 
                                    ></asp:Label>
                            </ItemTemplate>
                              <FooterTemplate>
                                  <asp:Label ID="lblFooterPercent" Width="100%" runat="server" Text='<%# (GetFooterPercent() * 100.0m).ToString("#,###,###.0") + "%" %>'
                                    CssClass='<%# GetFooterColor() %>' 
                                    ></asp:Label>
                              </FooterTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
        </div>
       <div class="row">
        <div class="col-sm-10 col-sm-offset-1" >
            <telerik:RadGrid ID="rgVerts" runat="server" Width="100%" AllowPaging="false" AllowSorting="false"
                OnNeedDataSource="rgVerts_NeedDataSource"
                OnDetailTableDataBind="rgVerts_DetailTableDataBind"
                
                PageSize="100" 
                GridLines="Horizontal" 
                EnableEmbeddedSkins="false" 
                AllowFilteringByColumn="false" Skin="NEXTEP"
                ShowFooter="true" AllowMultiRowEdit="false">

                <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                    AutoGenerateColumns="false" DataKeyNames="Vertical" BorderStyle="None"
                    InsertItemPageIndexAction="ShowItemOnLastPage" >

                    <DetailTables>
                        <telerik:GridTableView DataKeyNames="LocationProjectId"  ShowFooter="false"
                            NoDetailRecordsText="No Projects" RetainExpandStateOnRebind="false" AllowSorting="true"  >
                            <Columns>
                                <telerik:GridBoundColumn HeaderText="Customer" DataField="CompanyIdentifier">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Revenue Center" DataField="Location">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Sales Rep" DataField="SalesRep">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Project Id" DataField="ProjectId" >
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Close Date" DataField="ClosedDate" DataFormatString="{0:MM/dd/yyyy}">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn HeaderText="Actual" DataField="Actual" DataFormatString="${0:#,###,###}">
                                    <HeaderStyle HorizontalAlign="Right" />
                                    <ItemStyle HorizontalAlign="Right" />
                                </telerik:GridBoundColumn>
                            </Columns>
                        </telerik:GridTableView>
                    </DetailTables>
                 
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Vertical Market" SortExpression="Vertical"
                             ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblName" Width="100px" runat="server" Text='<%# Eval("Vertical") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                Total
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>

                </MasterTableView>
            </telerik:RadGrid>
        </div>
    </div>
</asp:Content>
