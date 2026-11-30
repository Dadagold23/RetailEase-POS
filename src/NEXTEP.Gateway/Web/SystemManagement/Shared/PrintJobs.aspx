<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true"
	CodeBehind="PrintJobs.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.PrintJobs"
	Title="Print Jobs" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<asp:UpdatePanel ID="upnlContainer" runat="server">
		<ContentTemplate>
			<telerik:RadGrid OnNeedDataSource="PrintJobs_NeedDataSource" OnDeleteCommand="PrintJobsGrid_DeleteCommand"
				ID="PrintJobsGrid"  runat="server" AllowAutomaticDeletes="True" OnItemDataBound="PrintJobsGrid_ItemDataBound"
                OnItemCommand="PrintJobsGrid_OnItemCommand">
				<MasterTableView AutoGenerateColumns="False" DataKeyNames="id" TableLayout="Fixed"
					NoMasterRecordsText="No Print Jobs for Revenue Center" ClientDataKeyNames="text">
					<SortExpressions>
						<telerik:GridSortExpression FieldName="text" SortOrder="Ascending" />
					</SortExpressions>
					<Columns>
                        <telerik:GridTemplateColumn UniqueName="EnableCol" HeaderText="Off/On">
							<ItemTemplate>
								<asp:ImageButton ID="lnkEnable" runat="server" CausesValidation="false" CommandName="EnablePrintJob" AlternateText='<%# Eval("enabled") %>'
									CommandArgument='<%# Eval("id")%>'></asp:ImageButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" Width="60px" />
							<HeaderStyle HorizontalAlign="Center" Width="60px" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn HeaderText="Print Job" UniqueName="printjob">
							<ItemTemplate>
								<asp:LinkButton ID="PrintJobLink" OnClick="EditPrintJob" runat="server" Text='<%# Eval("text") %>'
									ForeColor="#1b3e91"></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="35%" HorizontalAlign="Left" />
							<ItemStyle Width="35%" HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>
						
						<telerik:GridTemplateColumn HeaderText="Criteria" UniqueName="Criteria">
							<ItemTemplate>
                                <asp:Label ID="PrintJobCriteria" runat="server" Text='<%# Eval("criteria") %>' ></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
						
						<telerik:GridButtonColumn ItemStyle-Width="4%" ConfirmText="Delete this Print Job?"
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
					<asp:Button ID="btnAddNewPrintJob" runat="server" Text="Add New Print Job"
						OnClick="btnAddNewPrintJob_Click" />
				</div>
				<div class="fr">
                    <asp:Button ID="btnSave" runat="server" Text="Save"
						OnClick="btnSave_Click" />
					<asp:Button ID="btnReturnToMenu" runat="server" Text="Cancel"
						OnClick="btnReturnToMenu_Click" />
				</div>
			</div>
		</ContentTemplate>
	</asp:UpdatePanel>
	<script type="text/javascript" language="javascript">
		_resizeGrid = '<%= PrintJobsGrid.ClientID %>';
		_resizeGridOffset = 80;
	</script>
</asp:Content>
