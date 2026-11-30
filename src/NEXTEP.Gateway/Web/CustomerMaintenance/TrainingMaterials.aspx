<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="TrainingMaterials.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.TrainingMaterials" Title="Training Materials" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript">
		
		_resizeGrid = '<%= dgCompanyTrainingMaterials2.ClientID %>';
		_resizeGridOffset = 100;

		</script>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<div style="text-align: left">
		<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>
		&nbsp;
		<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
		&nbsp;
		<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click"/>
		<input id="HiddenBox" type="text" style="visibility:hidden; width: 1px" />
		&nbsp;
		<asp:Button ID="btnAllMaterial" runat="server" Visible="<%# !IsReadOnly %>" OnCommand="btnAllMaterial_Command" CommandName="Material" CommandArgument="All" Text="All Material" />
		&nbsp;
		<asp:Button ID="btnNoMaterial" runat="server" Visible="<%# !IsReadOnly %>" OnCommand="btnAllMaterial_Command" CommandName="Material" CommandArgument="None" Text="No Material" />
	</div>

	<asp:SqlDataSource ID="TrainingMaterialsDataSource" runat="server" SelectCommand="SELECT VG.[VideoGroupId], VG.[VideoGroupName], VG.[VideoGroupDisplayName], VG.[VideoGroupDescription], CAST((case when CVG.CompanyId IS NULL THEN 0 ELSE 1 END) as bit) Checked FROM VideoGroups VG left outer join CompanyVideoGroups CVG on CVG.[VideoGroupId] = VG.[VideoGroupId] and CVG.[CompanyId] = @CompanyId ORDER BY VG.[VideoGroupName]" OnSelecting="ReportsDataSource_Selecting" >
		<SelectParameters>
			<asp:SessionParameter SessionField="CustomerMaintenance_CompanyId" DbType="String" Name="CompanyId" DefaultValue="" />
		</SelectParameters>
	</asp:SqlDataSource>

	<telerik:RadGrid ID="dgCompanyTrainingMaterials2" AllowSorting="true" runat="server" DataSourceID="TrainingMaterialsDataSource">
		<ClientSettings>
			<Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>
		<MasterTableView DataKeyNames="VideoGroupId,VideoGroupName" NoMasterRecordsText="No Reports Found!">
			<Columns>
				<telerik:GridTemplateColumn>
					<ItemStyle Width="25px" HorizontalAlign="Left" />
					<ItemTemplate>
						<asp:CheckBox ID="chkCompanyTrainingMaterials"  Checked='<%# Eval("Checked") %>' runat="server" AutoPostBack="true" OnCheckedChanged="chkCompanyTrainingMaterials_Clicked" />
					</ItemTemplate>
				</telerik:GridTemplateColumn>
												 
				<telerik:GridBoundColumn UniqueName="Name" DataField="VideoGroupName" HeaderText="Name" SortExpression="VideoGroupName" Visible="false" >
					<HeaderStyle HorizontalAlign="Left" />
					<ItemStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

                				<telerik:GridBoundColumn UniqueName="DisplayName" DataField="VideoGroupDisplayName" HeaderText="Name" SortExpression="VideoGroupName" >
					<HeaderStyle HorizontalAlign="Left" />
					<ItemStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn UniqueName="Description" DataField="VideoGroupDescription" HeaderText="Description" SortExpression="VideoGroupDescription" >
					<HeaderStyle HorizontalAlign="Left" />
					<ItemStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

<%--				<telerik:GridBoundColumn UniqueName="FileName" DataField="FileName" HeaderText="FileName" SortExpression="FileName" >
					<HeaderStyle HorizontalAlign="Left" />
					<ItemStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>--%>
			</Columns>
		</MasterTableView>
	</telerik:RadGrid>

</asp:Content>
