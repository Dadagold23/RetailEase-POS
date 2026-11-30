<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="LockMenu.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.LockMenu" Title="Lock Menu" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <asp:Panel ID="pnlLockMenu" runat="server">
        <div class="editorContainer">
            <div class="row">
                <div class="col-md-12">
                    <div class="editorTitle">
                        Lock Menus for <asp:Label ID="lbllockModalRevenueCenterName" runat="server" />
                    </div>
                </div>
            </div>
            <div class="row" style="margin: 0% 2%">
                <div class="col-md-12">
                    <div class="row" style="margin-top: 2%">
                        <div class="col-md-12" style="font-weight: bold">
                            The following users are in menus for revenue center &quot;<asp:label ID="lbllockModalRevenueCenterCode" runat="server" />&quot; and will be disconnected.
                        </div>
                    </div>
                    <div class="row">
                        <asp:Repeater ID="rptAffectedUsers" runat="server">
                            <ItemTemplate>
                                <div class="col-md-12">
                                    <div class="col-md-2 col-md-offset-2">
                                        <%# Eval("Company") %>
                                    </div>
                                    <div class="col-md-2">
                                        <%# Eval("UserName") %>
                                    </div>
                                    <div class="col-md-2">
                                        <%# Eval("UserEmail") %>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                    <div class="row" style="margin-top: 2%">
                        <div class="col-md-4">
                            <div class="inlblk">Number of minutes to wait until users have left:</div>
                        </div>
                        <div class="col-md-8 text-left">
                            <asp:DropDownList ID="ddlLockingDelay" runat="server"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="row" style="margin-top: 2%">
                        <div class="col-md-12">
                            On "OK" the above users will be notified to exit Menus and the menu will be locked exclusively for 
                            <asp:Label ID="lbllockModalUserName" runat="server" /> 
                            until it is unlocked.
                        </div>
                    </div>
                    <div class="row" style="margin-bottom: 2%; margin-top: 2%;">
                        <div class="col-md-6 col-md-offset-5">
                            <asp:Button runat="server" ID="btnLockOk" Text="Ok" OnClick="btnLockModalOk_Click" OnClientClick="ShowLoading('Start the Lock Process, Please Wait.');"  />
                            &nbsp;
                            <asp:Button runat="server" ID="btnLockCancel" Text="Cancel" OnClick="btnLockModalCancel_Click"   />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
