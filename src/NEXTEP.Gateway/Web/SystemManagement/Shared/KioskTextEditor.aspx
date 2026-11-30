<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="KioskTextEditor.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.KioskTextEditor" Title="System Text Editor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cce" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">
<script type="text/javascript">

    _resizeGrid = '<%= grdLayout.ClientID %>';
    _resizeGridOffset = 100;

  </script>

</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">

    <script type="text/javascript" language="javascript">
        _resizeGrid = '<%= grdLayout.ClientID %>';
        _resizeGridOffset = 100;


    </script>

            <telerik:RadFormDecorator ID="QsfFromDecorator" runat="server" DecoratedControls="All" EnableRoundedCorners="false" />
<%--            <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
                 <AjaxSettings>
                    <telerik:AjaxSetting AjaxControlID="RadGrid1">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="RadGrid1"></telerik:AjaxUpdatedControl>
                        </UpdatedControls>
                    </telerik:AjaxSetting>
                </AjaxSettings>
            </telerik:RadAjaxManager>--%>
        <div>
            <label class="labelText" style="text-align: center">PCID:</label>
            <telerik:RadComboBox ID="raddropdownlist_pcid" runat="server" AutoPostBack="True" Sort="Ascending" ShowWhileLoading="False">
            </telerik:RadComboBox>
        </div>
            <telerik:RadGrid ID="grdLayout"  runat="server" Width="100%" ShowStatusBar="true" Skin="NEXTEP" 
                OnNeedDataSource="grdLayouts_NeedDataSource" 
                OnDetailTableDataBind="grdLayout_DetailTableDataBind"
                OnItemDataBound="grdLayout_ItemDataBound">
                <ClientSettings>
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
                    <ClientEvents OnGridCreated="SetGridSize" OnHierarchyExpanded="SetGridSize" OnHierarchyExpanding="SetGridSize" />
                </ClientSettings>
                <MasterTableView DataKeyNames="section" GroupsDefaultExpanded="true" HierarchyDefaultExpanded="true">
                    <ParentTableRelation>
                        <telerik:GridRelationFields DetailKeyField="section" MasterKeyField="section"/>
                    </ParentTableRelation>
                    <DetailTables>
                        
                        <telerik:GridTableView DataKeyNames="name" Name="Values" Width="100%"  runat="server">
                            <Columns>
                                <telerik:GridBoundColumn HeaderText="Item" DataField="name" UniqueName="name" ItemStyle-Width="15%" />
                                <telerik:GridTemplateColumn HeaderText="English" DataField="english" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="englishText" runat="server" Text='<%# String.IsNullOrEmpty(Eval("english").ToString())? "" : Eval("english") %>' OnTextChanged="Language_TextChanged" CssClass="dataText" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Spanish" DataField="spanish" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="spanishText" runat="server" Text='<%#  String.IsNullOrEmpty(Eval("spanish").ToString())? "" : Eval("spanish") %>' OnTextChanged="Language_TextChanged" CssClass="dataText" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="French" DataField="french"  >
                                    <ItemTemplate>
                                        <asp:TextBox ID="frenchText" runat="server" Text='<%#  String.IsNullOrEmpty(Eval("french").ToString())? "" : Eval("french") %>' OnTextChanged="Language_TextChanged" CssClass="dataText" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn HeaderText="Description" DataField="descriptionText" ItemStyle-Width="50%" />
                            </Columns>
                            
                        </telerik:GridTableView>
                    </DetailTables>
                    <Columns>
                        <telerik:GridBoundColumn HeaderText="System Text" DataField="section">
                            <HeaderStyle HorizontalAlign="Left" />
                            <ItemStyle HorizontalAlign="Left" />
                        </telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <table style="width:100%">
                <tr>
                    <td align="right">
                        <asp:Button id="btnRevert" runat="server"  Text="Reset to default" OnClick="btnRevert_Click" OnClientClick="return confirm('Revert local changes and return to theme default text?');"/>
                        <asp:Button id="btnCancel" runat="server"  Text="Cancel" OnClick="btnCancel_Click" OnClientClick="return confirm('Cancel changes and return to the main menu?');"/>
                        <asp:Button id="btnSave" runat="server"  Text="Save" OnClick="btnSave_Click" OnClientClick="return confirm('Save changes and return to the main menu?');"/>
                    </td>
                </tr>
            </table>
</asp:Content>
