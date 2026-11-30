<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PreviewLocationGroupLocationsPopUp.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.PreviewLocationGroupLocationsPopUp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:HyperLink ID="lnkShowLocations" runat="server">Unknown</asp:HyperLink>&nbsp;&nbsp;&nbsp;

<cc1:HoverMenuExtender ID="hmePopup" runat="server" TargetControlID="lnkShowLocations" PopupControlID="pnlGroupLocations" PopupPosition="center" PopDelay="5" OffsetX ="10" OffsetY="-10"  >
</cc1:HoverMenuExtender>

<asp:Panel ID="pnlGroupLocations" runat="server" CssClass="editContainer" Height="100px" Width="190px" OnPreRender="pnlGroupLocations_PreRender" style="display:none">
    <table>
        <tr>
            <td>
                <asp:ListBox ID="lbLocations" runat="server" Height="147px" Width="183px" CssClass="toolbarText"></asp:ListBox></td>
        </tr>
    </table>    
</asp:Panel>
&nbsp;
