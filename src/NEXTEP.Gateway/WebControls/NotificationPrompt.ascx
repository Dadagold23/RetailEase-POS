<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="NotificationPrompt.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.NotificationPrompt" %>
<asp:Panel ID="pnlNot" runat="server" >
    <asp:Panel ID="pnlMsg" runat="server" Width="100%">
        <table class="editorContainer" style="width:100%; margin-top:20px; margin-bottom: 20px">
            <tr>
                <td class="editorTitle" id="tdTitle" runat="server" style="padding-top:8px; padding-bottom:8px;">
                    <asp:Label ID="lblTitle" runat="server" Text="" CssClass="editorTitleText"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="padding-top:8px; padding-bottom:8px;">
                    <asp:Label ID="lblMsg" runat="server" Text="" CssClass="labelText"></asp:Label>
                </td>
            </tr>
            <asp:Panel ID="pnlClaimLock" runat="server">
                <tr>
                    <td>
                        <asp:Button runat = "server" ID="btnClaimLock" Text="Claim Lock" OnClick="btnClaimLock_Click"   />
                        <asp:Button runat = "server" ID="btnUnlock" Text="Unlock" OnClientClick="return UnlockMenus('true')" />
                    </td>
                </tr>
            </asp:Panel>
        </table>
    </asp:Panel>

     <asp:Panel ID="pnlError" runat="server"  Width="100%" style="text-align:center">
        <ul>
            <asp:Literal runat="server" ID="litError"></asp:Literal>
        </ul>
    </asp:Panel>
</asp:Panel>