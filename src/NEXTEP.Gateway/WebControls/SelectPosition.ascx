<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelectPosition.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.SelectPosition" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

 <cc1:ModalPopupExtender ID="mpeMove" runat="server" PopupControlID="pnlMove"
                        BackgroundCssClass="modalBackground" OkControlID="btnOK" CancelControlID="btnCancel"
                        Drag="true"  PopupDragHandleControlID="trTitle" TargetControlID="btnFake"  ></cc1:ModalPopupExtender>
   
<div style="display:none"><asp:Button ID="btnFake" runat="server" /></div>   
<asp:Panel ID="pnlMove" runat="server" BorderStyle="Double" style="display:none" CssClass="editContainer"  BackColor="#E0E0E0">
    <table>
        <tr id="trTitle" runat="server">
            <td align="left" class="editorTitle" style="padding-top: 5px;"  >
                <asp:Label ID="lblTitle" CssClass="editorTitleText" runat="server" Width="280px" Text="Move: {0}"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="text-align:left; padding-top: 10px; padding-left:10px;" >
                <table>
                    <tr>
                       <td><asp:Label id="Label1" runat="server" Text="Move:" CssClass="labelText"></asp:Label></td>
                       <td>
                            <asp:RadioButton ID="radBefore" runat="server" Text="Before"  GroupName="default"  CssClass="dataText"/>
                            <asp:RadioButton ID="radAfter" runat="server" Text="After"  GroupName="default" Checked="true" CssClass="dataText"/>
                       </td>
                    </tr>
                    <tr>
                       <td style="padding-top: 5px" ><asp:Label id="lblOption" runat="server" Text="{0}:" CssClass="labelText"></asp:Label></td>
                       <td style="padding-top: 5px"><asp:DropDownList ID="ddlOption" runat="server" CssClass="dataText"></asp:DropDownList></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="text-align:right; padding-top: 5px;padding-bottom: 10px" >
                <asp:Button ID="btnOK" runat="server" Text="OK" UseSubmitBehavior="False" OnClick="btnOK_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" />&nbsp;
            </td>
        </tr>
    </table> 
</asp:Panel>