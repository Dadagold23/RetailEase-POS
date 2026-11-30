<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CorporateItemsRemoveLocation.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.CorporateItemsRemoveLocation" %>
<div class="editor">
	<asp:Label ID="Label1" runat="server" Text="Select how this Revenue Center will be removed:" CssClass="labelText"></asp:Label>
	<br />
	<asp:RadioButton ID="radDisconnect" Checked="True" CssClass="labelText" runat="server" Text="Disconnect and remove all corporate items" GroupName="default" />
	<br />
	<asp:RadioButton ID="radCopyAll" CssClass="labelText" runat="server" Text="Copy all corporate items to Revenue Center level" GroupName="default" /> 
</div>