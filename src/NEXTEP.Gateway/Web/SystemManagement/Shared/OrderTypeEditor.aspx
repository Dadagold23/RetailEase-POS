<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="OrderTypeEditor.aspx.cs"
    Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.OrderTypeEditor" Title="Order Type Editor" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

    <div class="editorContainer" id="searchCriteria">
        <div class="row ">
            <div class="col-sm-8">
                <table style="text-align: left; width: 100%">
                    <tr>
                        <td>
                            <asp:Label ID="Label30" runat="server" CssClass="labelHeaderText">Custom Order Type Definitions: </asp:Label>
                        </td>
                    </tr>
                    <tr id="criteriaGrid">
                        <td>
                            <telerik:RadGrid OnNeedDataSource="OrderTypeEditorGrid_NeedDataSource" OnItemDataBound="OrderTypeEditorGrid_ItemDataBound"
                                GridLines="None" ID="OrderTypeEditorGrid" Style="border: 0" runat="server" AllowPaging="false" AllowSorting="false"
                                AllowAutomaticUpdates="True" EnableLinqExpressions="false" EnableEmbeddedSkins="false" Skin="NEXTEP" Height="346px">
                                <MasterTableView AutoGenerateColumns="False" DataKeyNames="OrderTypeId" TableLayout="Fixed"
                                    NoMasterRecordsText="No Tender buttons defined for this location" ClientDataKeyNames="OrderTypeId"
                                    BorderStyle="None" EditMode="InPlace">
                                    <BatchEditingSettings EditType="Cell" />
                                    <Columns>
                                        <telerik:GridBoundColumn UniqueName="OrderTypeId" DataField="OrderTypeId" HeaderText="Order Type" Display="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn UniqueName="txtLocationDescription" HeaderText="Custom Description">
                                            <ItemTemplate>
                                                <asp:TextBox Width="160px" ID="txtLocationDescription" AutoPostBack="false" runat="server" Text='<%# Bind("LocationDescription") %>' MaxLength="32"></asp:TextBox>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>

                                <ClientSettings>
                                    <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                                    <Selecting AllowRowSelect="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
            <div class="col-sm-4">
                <table style="text-align: left; width: 100%">
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" CssClass="labelHeaderText">POS Order Type Button Mappings: </asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                                <asp:Label ID="lblPOSButton1" runat="server" Text="POS Button 1" CssClass="labelText"></asp:Label>
                                <asp:DropDownList ID="ddlPOSButton1" runat="server" ClientIDMode="Static"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                                <asp:Label ID="lblPOSButton3" runat="server" Text="POS Button 3" CssClass="labelText"></asp:Label>
                                <asp:DropDownList ID="ddlPOSButton3" runat="server" ClientIDMode="Static"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                                <asp:Label ID="lblPOSButton2" runat="server" Text="POS Button 2" CssClass="labelText"></asp:Label>
                                <asp:DropDownList ID="ddlPOSButton2" runat="server" ClientIDMode="Static"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                                <asp:Label ID="lblPOSButton4" runat="server" Text="POS Button 4" CssClass="labelText"></asp:Label>
                                <asp:DropDownList ID="ddlPOSButton4" runat="server" ClientIDMode="Static"></asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="row ">
            <div class="col-sm-12">
                <div style="float: right">
                    &nbsp;<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" Width="60px" />
                    &nbsp;<asp:Button ID="btnResetXML" runat="server" Text="Reset" OnClick="btnResetXML_Click" Width="60px" />
                    &nbsp;<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel"
                        OnClick="btnCancelEdit_Click" Width="60px" OnClientClick="return confirm('Continue without saving?');" />
                </div>
            </div>
        </div>
    </div>



</asp:Content>
