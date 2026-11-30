<%@ Page Title="Security" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="EmployeeSecurity.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.EmployeeSecurity" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
	<asp:Panel ID="pnlList" runat="server" Visible="true" DefaultButton="btnSave" CssClass="row">
			<script type="text/javascript">
                _resizeGrid = '<%= dlgCapabilitiesToRoles2.ClientID %>';
			    _resizeGridOffset = 50;
			</script>
            <div id="divCheckAlls" class="col-md-12" runat="server" style="float:right; width: 100%;">
            </div>
            <div class="col-md-12" id="divCapaGrid">
			    <telerik:RadGrid ID="dlgCapabilitiesToRoles2" runat="server" Width="100%" AutoGenerateColumns="false" OnItemDataBound="rgDlgCapabilitiesToRoles2_ItemDataBound">
				    <ClientSettings>
					    <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="500px" />
					    <ClientEvents OnGridCreated="SetGridSize" />
				    </ClientSettings>
				    <MasterTableView DataKeyNames="EmployeeCapability_Id" NoMasterRecordsText="No Capabilities have been provided yet!" AutoGenerateColumns="false" >
					    <Columns>
						    <telerik:GridBoundColumn DataField="EmployeeCapability_Name" HeaderText="Capability">
							    <ItemStyle HorizontalAlign="Left" Width="150px" />
							    <HeaderStyle HorizontalAlign="Left" />                                                                
						    </telerik:GridBoundColumn>
					    </Columns>
				    </MasterTableView>
			    </telerik:RadGrid>
			    <div class="clearfix">
				    <div class="fr">
						    <asp:Button ID="btnEditRoles" runat="server" Text="Edit Roles" OnClick="btnEditRoles_Click" CausesValidation="false" />
						    &nbsp;&nbsp;
						    <asp:Button ID="btnSave" runat="server" CausesValidation="false" Text="Save" OnClick="btnSave_Click" />
				    </div>
			    </div>
           </div>
	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" CssClass="row" DefaultButton="btnAddRole" Visible="false">
		<div class="col-md-12">
			<div class="editorTitle">
					<asp:Label ID="lblTitle" runat="server" Text="Roles" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="pageToolbar">
				<div>
					<asp:TextBox ID="txtRoleName" runat="server" CssClass="dataText" Width="200px"></asp:TextBox>

					<asp:Button ID="btnAddRole" runat="server" Text="Add Role" OnClick="btnAddRole_Click" />

					<asp:RequiredFieldValidator ID="rfvRoleName" runat="server" ControlToValidate="txtRoleName"
						Text="*" ErrorMessage="Role Name is required." Display="Dynamic"></asp:RequiredFieldValidator>
				</div>

				<div>
					<asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
				</div>
			</div>

			<div class="editor">
				<telerik:RadGrid ID="dlgRoles2" runat="server" Width="100%" OnItemCommand="dlgRoles2_ItemCommand">
					<MasterTableView>
						<Columns>
							<telerik:GridBoundColumn DataField="Name" HeaderText="Name">
								<ItemStyle HorizontalAlign="Left" Width="200px" />
								<HeaderStyle HorizontalAlign="Left" />
							</telerik:GridBoundColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:ImageButton ID="lnkRemove" runat="server" CausesValidation="false" CommandName="Remove"
										OnClientClick="return confirm('Are you sure you want to remove this role?');"
											AlternateText="Remove" CommandArgument='<%# Eval("RoleId")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Right" Width="60px" />
								<HeaderStyle HorizontalAlign="Right" />
							</telerik:GridTemplateColumn>
						</Columns>
					</MasterTableView>
				</telerik:RadGrid>
			</div>

			<div class="clearfix editorfooter">
				<div class="fr">
					<asp:Button ID="btnBack" runat="server" Text="OK" OnClick="btnBack_Click" CausesValidation="False" Width="60px" />
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Content>
