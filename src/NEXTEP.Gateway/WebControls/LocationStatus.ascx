<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LocationStatus.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.LocationStatus" %>
<table style="width:100%;height:100%;background-color:#E0E0E0;"  >
        <tr style="height:30px">
            <td align="left" class="editorTitle" >
             <asp:Label ID="lblTitle" CssClass="editorTitleText" runat="server" Width="100%" Text=""></asp:Label>
            </td>
        </tr>
        <tr>    
            <td align="left" style="vertical-align:top;width:100%" >
               <asp:Literal ID="lit" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td>
            <br />
            <br />
            <asp:HyperLink id="hldash" runat="server" Text="View Dashboard"></asp:HyperLink>
            <br />
            <br />
            <asp:HyperLink id="hldiag" runat="server" Text="View Diagnostics"></asp:HyperLink>
            </td>
        </tr>
</table> 



