<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ItemOverrides.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ItemOverrides" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<telerik:RadGrid ID="rgOverrides" runat="server" OnPreRender="rgOverrides_PreRender" OnItemCommand="rgOverrides_ItemCommand" EnableViewState="false">
	<ClientSettings>
		<Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="300px" UseStaticHeaders="true" />
	</ClientSettings>
	<MasterTableView DataKeyNames="Name" >
		<Columns>
			<telerik:GridBoundColumn DataField="Name" HeaderText="Location">
				<ItemStyle HorizontalAlign="Left" Width="200px" />
				<HeaderStyle HorizontalAlign="Left" />
			</telerik:GridBoundColumn>

			<telerik:GridTemplateColumn Visible="false">
				<ItemTemplate>
					<asp:LinkButton ID="lnkRevertChange" runat="server" CausesValidation="False" CommandName="Revert" 
						Text='Revert Local Change' CommandArgument='<%# Eval("LocationIdentifier")%>'></asp:LinkButton>
				</ItemTemplate>
				<ItemStyle HorizontalAlign="Center" Width="60px" />
			</telerik:GridTemplateColumn>
		</Columns>
	</MasterTableView>
</telerik:RadGrid>