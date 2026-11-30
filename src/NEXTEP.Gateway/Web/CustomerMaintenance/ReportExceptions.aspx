<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ReportExceptions.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.ReportExceptions" Title="ReportExceptions"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
<asp:ObjectDataSource ID="DayPartsDataSource" runat="server" SelectMethod="GetDayPartsList"
                        TypeName="NEXTEP.Gateway.Common.API.Collections.DayPartsXml">
                        <SelectParameters>
                            <asp:SessionParameter Name="xml" SessionField="LoadedDayPartsXml" Type="String" />
                        </SelectParameters>
                    </asp:ObjectDataSource>

    <asp:Panel ID="pnlList" runat="server" Visible="true">
        <table style="width:100%">
            <tr>
                <td>
                   <asp:Panel ID="tabAlternates" runat="server">
                        <table class="editorContainer" width="700px">
                            <tr class="editorTitle">
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Exempt Reports" CssClass="editorTitleText"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style1">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 700px" align="left">
                                    &nbsp;
                                    <asp:Label ID="Label7" runat="server" Text="Value:" CssClass="labelText" />
                                    &nbsp;
                                    <asp:DropDownList ID="txtExemptReportValue" runat="server" CssClass="dataText" MaxLength="100" Rows="1" Columns="25" />
<%--                                    <asp:TextBox ID="txtExemptReportValue" runat="server" CssClass="dataText" MaxLength="100"
                                        Rows="1" Columns="25"></asp:TextBox>--%>
                                    &nbsp;
                                    <asp:Button ID="btnAdd" Width="90px"  Text="Add"
                                        runat="server" OnClick="btnAdd_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                        <telerik:RadGrid ID="ExemptReportGrid" runat="server" OnNeedDataSource="ExemptReportGrid_NeedDataSource"
                            AllowPaging="true" AllowSorting="false" OnDeleteCommand="ExemptReportGrid_DeleteCommand"
                            OnInsertCommand="ExemptReportGrid_InsertCommand" AllowFilteringByColumn="false"
                             GridLines="Horizontal" OnCancelCommand="ExemptReportGrid_CancelCommand"
                            EnableEmbeddedSkins="false" Skin="NEXTEP">
                            <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                                AutoGenerateColumns="false" DataKeyNames="ID,ReportId" BorderStyle="None"
                                InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" ReadOnly="true" Visible="false"/>
                                    
                                    <telerik:GridBoundColumn DataField="Text" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-Width="125px" HeaderText="Report" UniqueName="InventoryClassAlternateValue" />
                                    <telerik:GridBoundColumn DataField="ReportId" ReadOnly="true" Visible="false"/>

                                    <telerik:GridButtonColumn ItemStyle-Width="20px" ConfirmText="Delete this report exemption?"
                                        ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton"  ImageUrl="~/Images/delete.png" CommandName="Delete"
                                        Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </asp:Panel>

</asp:Content>
