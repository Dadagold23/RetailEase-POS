<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AddNewLocationGroupPopUp.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.AddNewLocationGroupPopUp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Button ID="NewGroup" runat="server" text="New Group" 
        CausesValidation="False" OnClick="NewGroup_Click" UseSubmitBehavior="False">
</asp:Button>


<asp:Panel ID="pnlNewGroup" runat="server" Height="105px" Width="300px" BorderStyle="Double" style="display:none" CssClass="editContainer" OnPreRender="pnlNewGroup_PreRender" BackColor="#E0E0E0">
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
                &nbsp;<asp:Label ID="lblError" runat="server" ForeColor="Red" Text="Error:" Visible="False"></asp:Label>&nbsp;</td>
        </tr>
        <tr>
            <td align="right" >
                <asp:Button ID="btnOK" runat="server" Text="OK"  UseSubmitBehavior="False" OnClick="btnOK_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" UseSubmitBehavior="False" OnClick="btnCancel_Click1" />&nbsp;
            </td>
        </tr>
    </table> 
</asp:Panel>

<cc1:PopupControlExtender ID="pcePopup" runat="server" TargetControlID="NewGroup" PopupControlID="pnlNewGroup" Position="Center">
</cc1:PopupControlExtender>


