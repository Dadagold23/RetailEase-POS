<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuImagePopUpPreview.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.MenuImagePopUpPreview" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<cc1:ModalPopupExtender ID="MPE" runat="server"
    TargetControlID="lblPreview"
    PopupControlID="Panel1"
    BackgroundCssClass="modalBackground"
    Drag="true"
    DropShadow="false"
    CancelControlID="btnClose"
    PopupDragHandleControlID="Panel">
</cc1:ModalPopupExtender>

<asp:Panel ID="Panel1" runat="server" Style="display: none; height: 75%; width: 50%;"
    Wrap="False" BackColor="#FFFFFF" BorderWidth="1" HorizontalAlign="Center" BorderStyle="Solid">
    <div>
        <div style="display: inline-block; text-align: center; padding-top:8px; width: 5%;">
            <asp:ImageButton ID="btnClose" runat="server" ImageUrl="~/Images/Delete.png" ToolTip="Close" OnClientClick="return false;" />
        </div>
        <div style="display: inline-block; text-align: center; width: 95%; font-size: 14px; color: #000;">
            <asp:Label ID="lblImageName" runat="server"></asp:Label>
        </div>
    </div>
    <div style="width: 100%; height: 94%; display:flex; overflow: auto;">
        <div onmousewheel="scaleDom(this)" style="margin:auto auto;">
            <img id="imgRaster" src="" runat="server" style="max-height: 600px; max-width: 400px;"  />
        </div>
    </div>
</asp:Panel>
<asp:LinkButton ID="lblPreview" runat="server" CssClass="toolbarText" OnClientClick="return false;" />