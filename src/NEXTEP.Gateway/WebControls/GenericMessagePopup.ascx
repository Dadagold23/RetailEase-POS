<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GenericMessagePopup.ascx.cs"
    Inherits="NEXTEP.Gateway.WebControls.GenericMessagePopup" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<script type="text/javascript" language="javascript">

</script>
<asp:Panel ID="pnlPopups" runat="server">
    <asp:Button ID="hiddenButton" CssClass="hidden" style="display:none" SkinID="" runat="server" Text="never show this button, it's a dummy"/>
    <cc1:ModalPopupExtender ID="mpePopup" runat="server" PopupControlID="pnlPopupMenu"
        BackgroundCssClass="modalBackground" CancelControlID="btnPopupCancel"
        Drag="true" PopupDragHandleControlID="trPopupTitleBar" TargetControlID="hiddenButton" >
    </cc1:ModalPopupExtender>
    <asp:Panel ID="pnlPopupMenu" runat="server" Style="display: none" Width="365px" BorderStyle="Double"
        CssClass="editContainer" BackColor="#E0E0E0">
        <div>
            <table style="width:100%">
                <tr class="editorTitle" id="trPopupItemTestTitleBar">
                    <td colspan="2">
                        <asp:Label ID="Label9" runat="server" Text="Add a message" CssClass="editorTitleText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="emptySeperator" colspan="2">
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" Text="Message:" runat="server" CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox Width="85%" ID="txtMessage" runat="server" CssClass="dataText" Height="150px" Wrap="true" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
        <div style="float: right">
            <asp:Button ID="btnPopupOk" runat="server" Text="OK" OnClick="btnPopupOk_Click" CssClass="toolbarButton" />
            &nbsp;
            <asp:Button ID="btnPopupCancel" runat="server" Text="Cancel" CausesValidation="False" OnClick="btnPopupCancel_Click" CssClass="toolbarButton" />
        </div>
    </asp:Panel>
</asp:Panel>
