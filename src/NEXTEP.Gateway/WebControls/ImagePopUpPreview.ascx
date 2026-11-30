<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ImagePopUpPreview.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.ImagePopUpPreview" %>
<%@ Register Assembly="FlashControl" Namespace="Bewise.Web.UI.WebControls" TagPrefix="Bewise" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<cc1:HoverMenuExtender ID="HoverMenuExtender1" runat="server" 
    TargetControlID="lblPreview" 
    PopupControlID="Panel1"     
    PopupPosition="Center" 
    OffsetX = "-165"
    OffsetY = "25"
    PopDelay="20" EnableViewState="true">    
</cc1:HoverMenuExtender>

<asp:Panel ID="Panel1" runat="server" style="display:none;" Height="245" Width="325px"  Wrap="False" BorderStyle="Solid" BackColor="#E0E0E0" HorizontalAlign="Center">
    <Bewise:FlashControl ID="FlashControl1" runat="server" Height="240px" Width="320px" MovieUrl="~/WebControls/image-viewer.swf" UseExpressInstall="True" UseJavaScriptMethod="False" WMode="Transparent" XHTMLcompliant="True" >
    </Bewise:FlashControl>
    <img id="imgSVG" src="" runat="server" />
    <video id="videoPreviewer" width="320" height="240" controls runat="server">
        <source src="" type="">
        Your browser does not support the video tag.
    </video>
    <img id="imgRaster" src="" runat="server" style="max-height: 100%; max-width: 100%;" />
</asp:Panel>

<asp:Label ID="lblPreview" runat="server" Text="Preview" CssClass="toolbarText"></asp:Label>