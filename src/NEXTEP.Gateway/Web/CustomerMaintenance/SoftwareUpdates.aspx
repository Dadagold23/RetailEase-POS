<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SoftwareUpdates.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.SoftwareUpdates" Title="Software Updates" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <asp:Panel ID="pnlSoftwareUpdates" runat="server">
        <table class="containerArea">
            <tr>
                <td>
                    <table class="editorContainer"  style="width:100%">
                        <tr>
                            <td align="left">
                                <table class="editor" style="width:100%">
                                    <tr class="editorTitle"><td colspan="2"><asp:Label ID="lblTitle" runat="server" Text="Software Update" CssClass="editorTitleText"></asp:Label></td></tr>
                                    <tr>
                                        <td style="text-align:left"><asp:Button runat="server" ID="btnFullSoftwareUpdate" OnClick="btnFullSoftwareUpdate_Click" Text="Software and Media Update" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align:left"><asp:Button runat="server" ID="btnMediaSoftwareUpdate" Text="Media Update" OnClick="btnMediaSoftwareUpdate_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
