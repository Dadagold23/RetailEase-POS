<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="OrderInfo.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.OrderInfo" Title="OrderInfo" %>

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
        <table style="width:700px">
            <tr>
                <td>
                   <asp:Panel ID="tabAlternates" runat="server">
                        <table class="editorContainer" width="700px">
                            <tr class="editorTitle">
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Order Info Tags" CssClass="editorTitleText"></asp:Label>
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
                                    <asp:TextBox ID="txtOrderInfoValue" runat="server" CssClass="dataText" MaxLength="100"
                                        Rows="1" Columns="25"></asp:TextBox>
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
                        <telerik:RadGrid ID="OrderInfoGrid" runat="server" OnNeedDataSource="OrderInfoGrid_NeedDataSource"
                            AllowPaging="true" AllowSorting="false" OnDeleteCommand="OrderInfoGrid_DeleteCommand"
                            OnInsertCommand="OrderInfoGrid_InsertCommand" AllowFilteringByColumn="false"
                            OnUpdateCommand="OrderInfoGrid_UpdateCommand" GridLines="Horizontal" OnCancelCommand="OrderInfoGrid_CancelCommand"
                            EnableEmbeddedSkins="false" Skin="NEXTEP">
                            <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                                AutoGenerateColumns="false" DataKeyNames="ID" BorderStyle="None"
                                InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" ReadOnly="true" Visible="false"/>
                                    
                                    <telerik:GridBoundColumn DataField="Text" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-Width="125px" HeaderText="Value" UniqueName="InventoryClassAlternateValue" />
                                    
                                    <telerik:GridEditCommandColumn ButtonType="LinkButton" ItemStyle-Width="20px" />

                                    <telerik:GridButtonColumn ItemStyle-Width="20px" ConfirmText="Delete this order info tag?"
                                        ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton"  ImageUrl="~/Images/delete.png" CommandName="Delete"
                                        Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" />
                                </Columns>
                                <EditFormSettings EditFormType="Template">
                                    <EditColumn UniqueName="InventoryClassAlternateId">
                                    </EditColumn>
                                    <FormTemplate>
                                        <table style="background-color: #E9E9E9">
                                            <tr>
                                                <td>
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 700px" align="left">
                                                    &nbsp;
                                                    <asp:Label ID="Label2" runat="server" Text="Value:" CssClass="labelText" />
                                                    &nbsp;
                                                    <asp:TextBox ID="TextBox1" runat="server" CssClass="dataText" MaxLength="100"
                                                        Rows="1" Columns="25" Text='<%# Bind( "Text") %>'></asp:TextBox>
                                                    &nbsp;
                                                    <asp:Button ID="btnUpdate" CommandName="Update" Width="90px" 
                                                        Text="Update" runat="server" />
                                                    <asp:Button ID="Button1" CommandName="Cancel" Width="90px" 
                                                        Text="Cancel" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </FormTemplate>
                                </EditFormSettings>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Button id="btnSave" runat="server"  Text="Ok" OnClick="btnSave_Click" OnClientClick="return confirm('Return to the main menu?')"/>&nbsp;&nbsp;
                    <asp:Button id="btnPublish" runat="server"  Text="Publish" OnClick="btnPublish_Click" OnClientClick="return confirm('Publish changes?');"/>
                </td>
            </tr>
        </table>
    </asp:Panel>

</asp:Content>
