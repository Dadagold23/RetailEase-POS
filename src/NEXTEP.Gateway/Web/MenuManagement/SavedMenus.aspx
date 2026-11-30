<%@ Page Title="Saved Menus" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SavedMenus.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.SavedMenus" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>


<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
   <script src="../../Scripts/common.js" type="text/javascript"></script>
    <script>
        _resizeGrid = '<%= rgSavedMenus.ClientID %>';
        _resizeGridOffset = 50;

        function getNewMenuName() {
            var MenuName = prompt("Enter new menu Name","");
            if (MenuName != null) {

                document.getElementById('<%=newMenuName.ClientID %>').value = MenuName;
                return true;
            }
            else {
                return false;
            }
        }


     </script>

    <asp:HiddenField ID="newMenuName" runat="server" />
    <telerik:RadGrid ID="rgSavedMenus" runat="server" OnItemCommand="rgSavedMenus_ItemCommand" Width="100%" Height="316px">
        <ClientSettings>
            <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="200px" />
            <%--<ClientEvents OnGridCreated="SetGridSize" />--%>
            <Resizing AllowResizeToFit="True" AllowColumnResize="true" ResizeGridOnColumnResize="true" AllowRowResize="true"  />
        </ClientSettings>
        <MasterTableView DataKeyNames="locationMenuId" NoMasterRecordsText="No menus found" AllowSorting="false">
            <Columns>

                <telerik:GridButtonColumn CommandName="Edit" DataTextField="MenuName" HeaderText="Menu Name" ButtonType="LinkButton" HeaderTooltip="Load this menu"  >
                </telerik:GridButtonColumn>

                <telerik:GridBoundColumn DataField="LastSaved" HeaderText="Last Saved" Resizable="true">
                </telerik:GridBoundColumn>

                <telerik:GridBoundColumn DataField="LastPublished" HeaderText="Last Published" Resizable="true" >
                 
                </telerik:GridBoundColumn>


                <telerik:GridImageColumn UniqueName="ActiveMenu" DataImageUrlFormatString="~/Images/Dismissible_{0}.png" DataImageUrlFields="IsActive" HeaderText="Active Menu">
                    <HeaderStyle Width="120px" HorizontalAlign="Center" />
                    <ItemStyle Width="120px" HorizontalAlign="Center" />
                </telerik:GridImageColumn>

                <telerik:GridTemplateColumn HeaderText="Load and Preview">
                    <HeaderStyle Width="120px" HorizontalAlign="Center" />
                    <ItemStyle Width="120px" HorizontalAlign="Center" />
                    <ItemTemplate>
                        <asp:ImageButton ID="lnkMenuPreview" runat="server" CausesValidation="false" CommandName="PreviewMenu" ImageUrl="~/Images/copy.png" CommandArgument='<%# Eval("locationMenuId")%>' AlternateText='Load and Preview' ToolTip="Load and Preview"></asp:ImageButton>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Pending Changes">
                    <HeaderStyle Width="120px" HorizontalAlign="Center" />
                    <ItemStyle Width="120px" HorizontalAlign="Center" />
                    <ItemTemplate>
                        <asp:Image ID="lnkMenuPending" runat="server" Visible='<%# Convert.ToBoolean(Eval("SaveExists")) %>' AlternateText='Pending Changes' ImageUrl="~/Images/Pending.png" ToolTip="Menu is saved but not published"></asp:Image>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Rename">
                    <ItemTemplate>
                        <asp:ImageButton ID="lnkMenuRename" runat="server" CausesValidation="false" CommandName="RenameMenu" CommandArgument='<%# Eval("locationMenuId")%>'
                            OnClientClick="return getNewMenuName()" ImageUrl="~/Images/edit-file.png" ToolTip="Rename this menu"
                            AlternateText='Rename'></asp:ImageButton>
                    </ItemTemplate>

                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn>
                    <ItemTemplate>
                        <asp:ImageButton ID="lnkMenuDelete" runat="server" CausesValidation="false" CommandName="DeleteMenu"  Visible='<%#!(bool) Eval("IsActive") %>'  CommandArgument='<%# Eval("locationMenuId")%>'
                            OnClientClick="javascript:if(!confirm('Are you sure you want to delete this menu?')){return false;}"
                            AlternateText='Remove' ImageUrl="~/Images/Delete.png" ToolTip="Delete this menu"></asp:ImageButton>
                    </ItemTemplate>

                </telerik:GridTemplateColumn>
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    <div class="fr" style="padding-top: 8px">
        <asp:Button runat="server" ID="btnDone" Text="Done" OnClick="btnDone_Click" />
    </div>
</asp:Content>
