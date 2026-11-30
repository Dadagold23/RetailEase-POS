<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" 
    CodeBehind="OMSJobs.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.OMSJobs" Title="Order Routing" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<asp:UpdatePanel ID="upnlContainer" runat="server">
		<ContentTemplate>
			<telerik:RadGrid OnNeedDataSource="Jobs_NeedDataSource" OnDeleteCommand="JobsGrid_DeleteCommand"
				ID="jobsGrid"  runat="server" AllowAutomaticDeletes="True" OnItemDataBound="JobsGrid_ItemDataBound">
				<MasterTableView AutoGenerateColumns="False" DataKeyNames="id" TableLayout="Fixed"
					NoMasterRecordsText="No Order Routing for Revenue Center" ClientDataKeyNames="text">
					<SortExpressions>
						<telerik:GridSortExpression FieldName="text" SortOrder="Ascending" />
					</SortExpressions>
					<Columns>
						<telerik:GridTemplateColumn HeaderText="Order Route" UniqueName="job">
							<ItemTemplate>
								<asp:LinkButton ID="jobLink" OnClick="EditJob" runat="server" Text='<%# Eval("text") %>'
									ForeColor="#1b3e91"></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="35%" HorizontalAlign="Left" />
							<ItemStyle Width="35%" HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>
						<telerik:GridTemplateColumn HeaderText="Criteria" UniqueName="Criteria">
							<ItemTemplate>
                                <asp:Label ID="jobCriteria" runat="server" Text='<%# Eval("criteria") %>' ></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
						<telerik:GridButtonColumn ItemStyle-Width="4%" ConfirmText="Delete this Order Route?"
							ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton"
							CommandName="Delete" ImageUrl="~/Images/delete.png" ConfirmDialogHeight="100px"
							ConfirmDialogWidth="220px" UniqueName="Delete">
							<ItemStyle ForeColor="#1b3e91" />
						</telerik:GridButtonColumn>
					</Columns>
				</MasterTableView>
				<ClientSettings>
					<Selecting AllowRowSelect="true" />
					<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
			   
			</telerik:RadGrid>
			<div class="editorfooter clearfix">
				<div class="fl">
					<asp:Button ID="btnAddNewJob" runat="server" Text="Add New Order Route"
						OnClick="btnAddNewJob_Click" />
				</div>
				<div class="fr">
					<asp:Button ID="btnReturnToMenu" runat="server" Text="Return to System Management"
						OnClick="btnReturnToMenu_Click" />
				</div>
			</di>
		</ContentTemplate>
	</asp:UpdatePanel>
	<script type="text/javascript" language="javascript">
	    _resizeGrid = '<%= jobsGrid.ClientID %>';
	    _resizeGridOffset = 80;
	</script>
</asp:Content>

