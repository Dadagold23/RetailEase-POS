<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UpdateLocationGroupPopUp.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.UpdateLocationGroupPopUp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<script runat="server">


    
</script>

<asp:UpdatePanel ID="upnlEditGroup" runat="server" UpdateMode="Conditional">
<ContentTemplate>

<asp:Label ID="lnkEdit" runat="server" Font-Underline="True" Text="Edit"></asp:Label>
    <cc1:HoverMenuExtender ID="hoverPopup" runat="server" TargetControlID="lnkEdit" PopupControlID="pnlEditGroup" PopupPosition="Center" >
    </cc1:HoverMenuExtender>

<asp:Panel ID="pnlEditGroup" runat="server" Height="105px" Width="300px" BorderStyle="Double" style="display:none" CssClass="editContainer" OnPreRender="pnlNewGroup_PreRender" BackColor="#E0E0E0">
    <table id="NewGroupTable" runat="server"  >
        <tr>
            <td align="left" >
                <table>
                    <tr>
                        <td valign="middle">
                            <asp:Label ID="lblGroupName" runat="server" Text="Name" CssClass="toolbarText"></asp:Label>
                            <asp:Label ID="lblGroupDescription" runat="server" Text="Description" CssClass="toolbarText"></asp:Label>
                        </td>
                        <td valign="middle">
                            <asp:TextBox ID="txtGroupName" runat="server" CssClass="toolbarText" OnTextChanged="txtGroupName_TextChanged"></asp:TextBox>
                            <asp:TextBox ID="txtGroupDescription" runat="server" CssClass="toolbarText"></asp:TextBox><br />
                        </td>
                    </tr>
                </table>
                &nbsp;<asp:Label ID="lblError" runat="server" ForeColor="Red" Text="Error:" Visible="False"></asp:Label>&nbsp;<asp:TextBox
                    ID="txtGroupId" runat="server" Visible="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td align="right" >
                <asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" UseSubmitBehavior="False" />
                <asp:Button ID="btnCancel" runat="server"  Text="Cancel" UseSubmitBehavior="False" OnClick="btnCancel_Click" />&nbsp;
            </td>
        </tr>
    </table>     
</asp:Panel>
</ContentTemplate>
</asp:UpdatePanel>






