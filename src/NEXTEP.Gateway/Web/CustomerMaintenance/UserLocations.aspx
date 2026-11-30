<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="UserLocations.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.UserLocations" Title="User Locations" %>
<%@ Register Src="../../WebControls/PreviewLocationGroupLocationsPopUp.ascx" TagName="PreviewLocationGroupLocationsPopUp"  TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">
	<script language="javascript" type="text/javascript">
		_resizeGrid = '<%= dgUserLocations2.ClientID %>';
		_resizeGridOffset = 100;
	</script>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<div class="pageToolbar">
		<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>
		&nbsp;
		<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
		&nbsp;
		<asp:Button id="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"/>
		<input id="HiddenBox" type="text" style="visibility:hidden; width: 1px" />
        &nbsp; &nbsp; &nbsp;
        <asp:Label ID="lblTitle" runat="server" CssClass="toolbarText" Text="Add Revenue Center -"/>&nbsp;
        <asp:Label ID="lblCompany" runat="server" CssClass="toolbarText" Text="Company:"/>&nbsp;
        <asp:DropDownList ID="ddlCompanies" runat="server" Width="200px" CssClass="ddl" AutoPostBack="True" onselectedindexchanged="ddl_UpdateLocation"></asp:DropDownList>
        &nbsp; &nbsp; 
        <asp:Label ID="LblRevenueCenter" runat="server" CssClass="toolbarText" Text="Revenue Center:"/>&nbsp;
        <asp:DropDownList ID="ddlLocations" Width="200px" runat="server" CssClass="ddl" ></asp:DropDownList>
        &nbsp;
        <asp:Button id="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click"/>
	</div>

	<div class="editor">
		<telerik:RadGrid ID="dgUserLocations2" runat="server" AllowSorting="true" OnSortCommand="dgUserLocations2_SortCommand" OnItemDataBound="dgUserLocations_RowDataBound">
			<ClientSettings>
				<Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />	
			</ClientSettings> 
			<MasterTableView AllowNaturalSort="false" DataKeyNames="Id" >
               <GroupByExpressions>  
                    <telerik:GridGroupByExpression>          
                         <GroupByFields>  
                              <telerik:GridGroupByField FieldName="CompanyName" HeaderText=" " HeaderValueSeparator="" />  
                         </GroupByFields>  
                         <SelectFields>  
                              <telerik:GridGroupByField FieldName="CompanyName" HeaderText=" " HeaderValueSeparator="" />   
                         </SelectFields>  
                     </telerik:GridGroupByExpression>  
               </GroupByExpressions> 
				<Columns> 
					<telerik:GridTemplateColumn>
						<ItemStyle Width="25px" />
						<ItemTemplate>
							<asp:CheckBox ID="chkUserLocation" runat="server" Enabled="<%# !IsReadOnly %>" Checked='<%# Eval("IsAuthorized") %>' AutoPostBack="true" OnCheckedChanged="chkUserLocation_Clicked" />
						</ItemTemplate>
					</telerik:GridTemplateColumn>

					<telerik:GridTemplateColumn UniqueName="Name" HeaderText="Name" SortExpression="Name">
						<ItemTemplate>
							<uc1:PreviewLocationGroupLocationsPopUp ID="lnkPopup" runat="server" LocationGroupName='<%# Eval("Name") %>' />
						</ItemTemplate>
						<HeaderStyle HorizontalAlign="Left" />
						<ItemStyle HorizontalAlign="Left" Width="200px"/>
					</telerik:GridTemplateColumn>

					<telerik:GridBoundColumn UniqueName="ID" DataField="Id" Visible="false"></telerik:GridBoundColumn>
					<telerik:GridBoundColumn UniqueName="Type" DataField="Type" Visible="false"></telerik:GridBoundColumn>

					<telerik:GridBoundColumn UniqueName="LocationIdentifier" DataField="LocationIdentifier" HeaderText="Revenue Center Id" SortExpression="LocationIdentifier" >
						<ItemStyle HorizontalAlign="Left" Width="75px" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="City" HeaderText="City" SortExpression="City" >
						<ItemStyle HorizontalAlign="Left" Width="75px" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="State" HeaderText="State" SortExpression="State" >
						<ItemStyle HorizontalAlign="Center" Width="40px" />
						<HeaderStyle HorizontalAlign="Center" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn UniqueName="Phone" DataField="Phone" HeaderText="Phone" SortExpression="Phone" >
						<ItemStyle HorizontalAlign="Center" Width="90px" />
						<HeaderStyle HorizontalAlign="Center" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="AuthorizationStatus" HeaderText="Authorization Status" SortExpression="Phone" >
						<ItemStyle HorizontalAlign="Center" Width="125px" />
						<HeaderStyle HorizontalAlign="Center" />
					</telerik:GridBoundColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>
	</div>
	<div class="clearfix editorfooter">
		<div class="fr">
			<asp:Button id="btnOk" runat="server"  Text="OK" OnClick="btnOK_Click"/>
			<asp:Button id="btnCancel" runat="server"  Text="Cancel" OnClick="btnCancel_Click"/>
		</div>
	</div>
</asp:Content>

