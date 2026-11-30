<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SecurityProfileEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.SecurityProfileEdit" %>
 <table class="pageToolbar" style="width:100%">
    <tr>
         <td style="text-align:center">
            <table style="width:300px; padding: 10px 0px 10px 0px">
                <tr>
                    <td align="left"  style="height: 27px">
                        <asp:Label ID="lblSearch" runat="server" CssClass="labelText"  Text="Name:"/>&nbsp;
                    </td>
                    <td style="text-align:left">
                        <asp:TextBox ID="txtName" runat="server"  CssClass="dataText" ></asp:TextBox>
                    </td>          
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="btnSave" CommandName="PerformInsert" Width="70px" 
                                Text="Save" runat="server" />
                        <asp:Button ID="btnCancel" CommandName="Cancel" Width="70px" 
                               Text="Cancel" runat="server" />
                    </td>
                </tr>
            </table>
          </td>
    </tr>
</table>

