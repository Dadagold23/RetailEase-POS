<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CorporateItemsAddLocation.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.CorporateItemsAddLocation" %>



 <asp:SqlDataSource ID="dsLocations" runat="server"  SelectCommandType="StoredProcedure" SelectCommand="OrderProcess_GetAvailableLocations" >
	<SelectParameters>
		   <asp:SessionParameter Name="companyId" SessionField="CustomerMaintenance_CompanyId" Type="String" />
		   <asp:ControlParameter Name="ThemeId" ControlID="ddlEditTheme" ConvertEmptyStringToNull="true" PropertyName="SelectedValue" Type="String" />
	</SelectParameters>
 </asp:SqlDataSource> 
 
 <div class="editor">
	<asp:Label ID="Label1" runat="server" Text="Select Revenue Center and rules for adding this Revenue Center:" CssClass="labelText"></asp:Label>
	<br />
	<asp:Label ID="lblEditTheme" runat="server" Text="Revenue Center:" CssClass="labelText"></asp:Label>
	&nbsp;
	<asp:DropDownList ID="ddlLocation" runat="server" CssClass="dataText" DataSourceID="dsLocations" Width="200px"
		DataTextField="Name" DataValueField="LocationId">
	</asp:DropDownList>
	<br />
	<asp:RadioButton ID="radRemoveAll" Checked="True" CssClass="labelText" runat="server" Text="Remove all existing items at this Revenue Center" GroupName="default" />
	<br />
	<asp:RadioButton ID="radRmoveWherePOSID" CssClass="labelText" runat="server" Text="Remove items where POSID exists at the corporate level" GroupName="default" />
	<br />
	<asp:RadioButton ID="radMoveAll" CssClass="labelText" runat="server" Text="Move all items to the corporate level" GroupName="default" /> 
	<br />
	<asp:Label ID="Label2" runat="server" Text="WARNING!! This option will move all of the Revenue Center's items to the corporate level. THIS WILL DELETE ALL EXISTING ITEMS FOR THIS CORPORATE PRICE LIST!" CssClass="labelText"></asp:Label>
</div> 