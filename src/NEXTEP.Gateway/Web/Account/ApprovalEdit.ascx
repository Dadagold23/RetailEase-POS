<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ApprovalEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.Account.ApprovalEdit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<div class="editGridTable" style="width:100%">
 <table>
    <tr>
        <td style="text-align:left"  >
            <asp:Label ID="lbltype" runat="server" CssClass="labelText"  Text="Approval Request:"/>&nbsp;
        </td>
        <td style="text-align:left">
            <asp:Label ID="lblApprovalType" runat="server" CssClass="labelText" Text="Revenue Center Access" />
        </td>          
    </tr>
    <tr>
        <td style="text-align:left; vertical-align:text-top"  >
            <asp:Label ID="Label1" runat="server" CssClass="labelText"  Text="User Requesting Access:"/>&nbsp;
        </td>
        <td style="text-align:left; vertical-align:text-top">
            <asp:Label ID="lblUser" runat="server" CssClass="labelText" Text="" />
            <asp:Image ID="imgWarning" runat="server" ImageUrl="~/Images/Warning.png" Visible="false" />
        </td>          
    </tr>
    
      <tr id="trCustomer" runat="server">
        <td style="text-align:left; vertical-align:text-top"  >
            <asp:Label ID="Label5" runat="server" CssClass="labelText"  Text="Requested Customer:"/>&nbsp;
        </td>
        <td style="text-align:left; vertical-align:text-top">
            <asp:Label ID="lblCustomer" runat="server" CssClass="labelText" Text="" />
        </td>          
    </tr>
     <tr>
        <td style="text-align:left; vertical-align:text-top"  >
            <asp:Label ID="Label2" runat="server" CssClass="labelText"  Text="Requested Revenue Center:"/>&nbsp;
        </td>
        <td style="text-align:left; vertical-align:text-top">
            <asp:Label ID="lblLocation" runat="server" CssClass="labelText" Text="" />
        </td>          
    </tr>
    <tr id="trInitiated" runat="server">
        <td style="text-align:left; vertical-align:text-top"  >
            <asp:Label ID="Label6" runat="server" CssClass="labelText"  Text="Request Initiated By:"/>&nbsp;
        </td>
        <td style="text-align:left; vertical-align:text-top">
            <asp:Label ID="lblInitiatedBy" runat="server" CssClass="labelText" Text="" />
        </td>          
    </tr>
    <tr>
        <td style="text-align:left; vertical-align:text-top"   >
            <asp:Label ID="Label3" runat="server" CssClass="labelText"  Text="Comments:"/>&nbsp;
        </td>
        <td style="text-align:left">
            <asp:TextBox ID="txtReason" runat="server" CssClass="labelText" Text="" Width="200px" MaxLength="256" TextMode="MultiLine" Rows="3" />
        </td>          
    </tr>
     <tr>
        <td style="text-align:left;padding:10px 0px 10px 0px"   colspan="2">
            <asp:Label ID="Label4" runat="server" CssClass="labelText" Text="Click 'Approve' to approve this request and grant the user access.<br/>Click 'Deny' to not allow this user access." />
        </td>          
    </tr>
    <tr>
        <td colspan="2" style="text-align:center">

            <asp:Button ID="btnApprove" CommandName="Update" CommandArgument="Approve" Width="80px" 
                    Text="Approve" runat="server" />&nbsp;&nbsp;
            <asp:Button ID="btnDeny" CommandName="Update" CommandArgument="Deny" Width="80px" 
                    Text="Deny" runat="server" /> &nbsp;&nbsp;
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" 
                   Text="Cancel" Visible="false" runat="server" />
        </td>
    </tr>
</table>
</div>