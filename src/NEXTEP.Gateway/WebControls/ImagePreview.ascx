<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ImagePreview.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.ImagePreview" %>
<%@ Register Assembly="FlashControl" Namespace="Bewise.Web.UI.WebControls" TagPrefix="Bewise" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Panel ID="Panel1" runat="server" Height="265px" Width="330px" Wrap="False" BorderStyle="Solid" BackColor="#E0E0E0"  >
    <table width="330px">
        <tr>
            <td align="center" >
                <asp:Label ID="lblImageName" runat="server" CssClass="toolbarText"></asp:Label>
                <Bewise:FlashControl ID="FlashControl1" Scale="ShowAll" runat="server" Height="240px" Width="320px" MovieUrl="~/WebControls/image-viewer.swf" Align="Right" Visible="true" XHTMLcompliant="True" >
                </Bewise:FlashControl>                               
            </td>
        </tr>
    </table>
</asp:Panel>


