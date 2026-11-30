<%@ Page Title="Approvals" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Approvals.aspx.cs" Inherits="NEXTEP.Gateway.Web.Account.Approvals" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<script type="text/javascript" language="javascript">
	_resizeGrid = '<%= rgApproval.ClientID %>';
	_resizeGridOffset = 100;

	function ApproveAll(reason) {
		if (reason !== null && reason !== '') {
			var hiddenReason = $('#<%= reason.ClientID %>');
			var hiddenApproveAll = $('#<%= hiddenApproveAll.ClientID %>');
		    hiddenReason.val(reason);
			hiddenApproveAll.click();
		}
	}

	function DenyAll(reason) {
		if (reason !== null && reason !== '') {
			var hiddenReason = $('#<%= reason.ClientID %>');
			var hiddenDenyAll = $('#<%= hiddenDenyAll.ClientID %>');
			hiddenReason.val(reason);
			hiddenDenyAll.click();
		}
	}
</script>
<style>
    .linkButton
    {
        font-size: 12px;
    }
</style>
	
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">
	
	<telerik:RadWindowManager ID="radWM" runat="server" >
	</telerik:RadWindowManager>

	<asp:HiddenField ID="reason" runat="server"  />

	<asp:Panel ID="pnlHeader" runat="server" Visible="true" DefaultButton="btnSearch">
		<div class="pageToolbar">
			Status:
			<asp:DropDownList ID="ddlStatus" runat="server">
				<asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
				<asp:ListItem Text="Approved" Value="Approved"></asp:ListItem>
				<asp:ListItem Text="Denied" Value="Denied"></asp:ListItem>
			</asp:DropDownList>
			&nbsp;
			<asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"  CausesValidation="false" />
			&nbsp;
			<asp:Button ID="btnApproveAll" runat="server" Visible="true" Text="Approve" OnClientClick="radprompt('Comments:', ApproveAll, null, null, null, 'Comments', ''); return false;" OnClick="btnApproveAll_Click" CausesValidation="false" />
			<asp:Button ID="hiddenApproveAll"  runat="server" CausesValidation="false" OnClick="btnApproveAll_Click" style="visibility: collapse; display: none;"/>
			&nbsp;
			<asp:Button ID="btnDenyAll" runat="server" Visible="true" Text="Deny" OnClientClick="radprompt('Comments:', DenyAll, null, null, null, 'Comments', ''); return false;" OnClick="btnDenyAll_Click" CausesValidation="false" />
			<asp:Button ID="hiddenDenyAll"  runat="server" CausesValidation="false" OnClick="btnDenyAll_Click" style="visibility: collapse; display: none;"/>
		</div>

	</asp:Panel>

	<telerik:RadGrid ID="rgApproval" 
		OnNeedDataSource="rgApproval_NeedDataSource"
		runat="server"
		AllowPaging="false" 
		GroupingEnabled="true"
		AllowSorting="false"  
		AllowFilteringByColumn="false" 
		OnPreRender="rgApproval_PreRender" 
		ShowGroupPanel="false"
		OnItemCreated="rgApproval_ItemCreated"
		OnUpdateCommand="rgApproval_UpdateCommand" 
		OnCancelCommand="rgApproval_CancelCommand" 
		OnItemCommand="rgApproval_ItemCommand"
        OnItemDataBound="rgApproval_ItemDataBound"
        AllowMultiRowSelection="true"
		>
		
		<ClientSettings>
			<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
			<ClientEvents OnGridCreated="SetGridSize" />
            <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
		</ClientSettings>

		<MasterTableView 
			CommandItemDisplay="None" 
			AutoGenerateColumns="false" 
			DataKeyNames="ApprovalId,ApprovalType,Result" 
			BorderStyle="None" >
		  
		  <Columns>
				<telerik:GridBoundColumn DataField="ApprovalId" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>

				<telerik:GridClientSelectColumn HeaderStyle-Width="25px" UniqueName="ApprovalCheckBox">
                </telerik:GridClientSelectColumn>

				<telerik:GridTemplateColumn HeaderText="Approval Type">
					<ItemTemplate>
						 <asp:LinkButton ID="lnkEdit" runat="server"  Visible='<%# (Eval("ResultString").ToString() == "Pending") %>' CausesValidation="False" CommandName="Edit"
									Text='<%# Eval("ApprovalTypeString") %>' CommandArgument='' Width="135px" ></asp:LinkButton>

						 <asp:Label ID="lbl" runat="server"  Visible='<%# (Eval("ResultString").ToString() != "Pending") %>' Text='<%# Eval("ApprovalTypeString") %>' 
								Width="135px" ></asp:Label>

						
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Left" Width="135px" />
					<HeaderStyle HorizontalAlign="Left" Width="135px" />
				</telerik:GridTemplateColumn>
				

				 <telerik:GridBoundColumn DataField="ResultString" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="80px" HeaderStyle-Width="80px" HeaderText="Status" UniqueName="Name" />

				<telerik:GridBoundColumn DataField="UserFullName" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="125px" HeaderStyle-Width="125px" HeaderText="Name" UniqueName="Name" />

			   <telerik:GridBoundColumn DataField="LocationString" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="240px" HeaderStyle-Width="240px" HeaderText="Revenue Center" UniqueName="Name" />

				<telerik:GridBoundColumn DataField="CreatedDate" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="90px" HeaderStyle-Width="90px" HeaderText="Date Created" UniqueName="Name" DataFormatString="{0:MM/dd/yyyy}" />

              <telerik:GridImageColumn HeaderStyle-Width="25px" ItemStyle-Width="25px" UniqueName="imgWarning"></telerik:GridImageColumn>
											
			</Columns>

			<CommandItemSettings ShowAddNewRecordButton="false" />

			 <EditFormSettings UserControlName="ApprovalEdit.ascx" EditFormType="WebUserControl">
				<EditColumn UniqueName="ApprovalId">
				</EditColumn>
			</EditFormSettings>
		</MasterTableView>
	</telerik:RadGrid>
</asp:Content>
