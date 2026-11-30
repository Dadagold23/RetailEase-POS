<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="UserRoles.aspx.cs" 
    Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.UserRoles" Title="Security Profile Permissions" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">

	<style>
		/*This fixes a display issue with sliders where sometimes the last item would wrap to the next line and be nearly hidden.
		  This was reproducible by using the browser zoom set to 110% but may have also been affected by the default windows zoom.*/
		.rslItem {
			float:none !important;
			display:inline-block !important;
		}
		.rslItemsWrapper {
			white-space:nowrap;
		}
	</style>

	<telerik:RadWindowManager ID="radWindowManager" runat="server"></telerik:RadWindowManager>
	<div class="pageToolbar">
        <asp:Label ID= "lblinfo" Text="Changing permissions for this Security Profile will affect all users who are tied to this profile"  CssClass="toolbarText"  runat="server" ></asp:Label>
        <br />
		<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:"/>
		&nbsp;
		<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
		&nbsp;
		<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click"/>
		<input id="HiddenBox" type="text" style="visibility:hidden; display: none;" />
		&nbsp;
		<asp:Button id="btnGrantAll" runat="server"  Text="Grant All" OnClick="btnGrantAll_Click"/>
		&nbsp;
		<asp:Button id="btnDenyAll" runat="server"  Text="Deny All" OnClick="btnDenyAll_Click"/>
	</div>
	
	<div class="editor">
		<asp:SqlDataSource ID="RolesDataSource" runat="server" SelectCommand="SELECT [RoleId], [RoleName],[DisplayName], '' as Description FROM [Roles] WHERE IsActive = 1 ORDER BY DisplayName ASC" OnSelecting="RolesDataSource_Selecting">                                                
		</asp:SqlDataSource>

		<telerik:RadGrid ID="dgRoles" runat="server" DataSourceID="RolesDataSource" OnDetailTableDataBind="dgRoles_DetailTableDataBind">
			<ClientSettings>
				<Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />	
			</ClientSettings>
			<MasterTableView DataKeyNames="RoleId" OnPreRender="dgRoles_PreRender" HierarchyDefaultExpanded="true" NoMasterRecordsText="No Roles Found!">
                <ParentTableRelation>
                        <telerik:GridRelationFields DetailKeyField="RoleId" MasterKeyField="RoleId"/>
                </ParentTableRelation>
                <DetailTables>
                      <telerik:GridTableView OnPreRender="Permissions_PreRender" DataKeyNames="PermissionId,RoleId,AvailableRights" Name="Values" Width="100%"  ShowHeader="false" ShowHeadersWhenNoRecords="false" >
                            <Columns>
                               <telerik:GridTemplateColumn UniqueName="permission">
						            <ItemTemplate>
										<telerik:RadSlider Width="240px" Height="50px" data-permission='<%# Eval("PermissionId") %>' OnClientValueChanged="changeRolePermission" ID="sliderPermissions" runat="server" ItemType="Item" Enabled='<%# CanGrantPermissionString(Eval("PermissionId").ToString()) %>' ShowDecreaseHandle="false" ShowIncreaseHandle="false" >
											<Items>
												<telerik:RadSliderItem Value="None" Text="None" ForeColor="#2E486D" />
												
											</Items>
										</telerik:RadSlider>
						            </ItemTemplate>
						            <ItemStyle Width="275px" />
						            <HeaderStyle Width="275px" />
					            </telerik:GridTemplateColumn>

					            

                                <telerik:GridBoundColumn UniqueName="DisplayName" DataField="DisplayName" HeaderText="Permission" SortExpression="DisplayName" Visible="True" >
                                     <ItemStyle Width="150px" />
						            <HeaderStyle Width="150px" />
					            </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn DataField="Description" HeaderText="Description" SortExpression="Description" >
					            </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="PermissionId" DataField="PermissionId" HeaderText="Permission" SortExpression="PermissionId" Visible="False" >
					            </telerik:GridBoundColumn>

								<telerik:GridBoundColumn UniqueName="AvailableRights" DataField="AvailableRights" HeaderText="AvailableRights" SortExpression="AvailableRights" Visible="False" >
					            </telerik:GridBoundColumn>

                            </Columns>
                        </telerik:GridTableView>

                </DetailTables>

				<Columns>
					
					<telerik:GridBoundColumn UniqueName="RoleName" DataField="RoleName" HeaderText="Name" SortExpression="RoleName" Visible="False" >
						<HeaderStyle Width="500px"  />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="DisplayName" HeaderText="Permission" SortExpression="DisplayName">
						<ItemStyle Width="100%" />
						<HeaderStyle Width="100%" HorizontalAlign="Center"  />
					</telerik:GridBoundColumn>

					
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>
	</div>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  <script type="text/javascript">
	_resizeGrid = '<%= dgRoles.ClientID %>';
  	_resizeGridOffset = 100;

  	$.ajaxSetup({ async: false });

  	function changeRolePermission(sender, args) {
  	    try {
  	        
  	    	var permissionId = $(sender.get_element()).attr('data-permission');

  			$.ajax({
  				url: "UserRoles.aspx/ChangeRole",
  				data: "{'permissionId':'" + permissionId + "','rightsString':'" + sender.get_selectedValue() + "'}",
  				type: "POST",
  				contentType: "application/json", // posting JSON content      
  				dataType: "json",  // type of data is JSON
  				timeout: 10000,
  				error: function (xhr, status) {
  					//alert(status + " - " + xhr.responseText);
  					window.console && console.log(status + " - " + xhr.responseText);
  				}
  			});

  		} catch (e) {
  			//alert(e);
  			window.console && console.log(e.Message);
  		}
  	}
  </script>  
</asp:Content>