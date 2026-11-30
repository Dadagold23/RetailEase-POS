<%@ Page Title="Password Policies" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="PasswordPolicies.aspx.cs" 
    Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.PasswordPolicies" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
     <script type="text/javascript">

         _resizeGrid = '<%= grd.ClientID %>';
         _resizeGridOffset = 100;
         
         </script>
 
<telerik:RadGrid ID="grd" runat="server" 
		AllowPaging="false" AllowSorting="true" 
		OnNeedDataSource="grd_NeedDataSource"
		OnDeleteCommand="grd_DeleteCommand"
		OnInsertCommand="grd_InsertCommand" 
		OnUpdateCommand="grd_UpdateCommand" 
		OnCancelCommand="grd_CancelCommand"
		OnItemCommand="grd_ItemCommand"
	   
		AllowFilteringByColumn="false"
		>

        <ClientSettings>
		    <Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
		    <ClientEvents OnGridCreated="SetGridSize" />
	    </ClientSettings>
		
		<MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
			AutoGenerateColumns="false" DataKeyNames="PasswordPolicyId" BorderStyle="None"
			InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms" 
		   >
			<Columns>
				<telerik:GridBoundColumn DataField="PasswordPolicyId" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>

				
				<telerik:GridTemplateColumn DataField="Name" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="150px" HeaderText="Password Policy" UniqueName="Name">
					<ItemTemplate>
						<asp:LinkButton runat="server" ID="Editlkbtn" CommandName="Edit" CommandArgument='<%# Eval("PasswordPolicyId") %>' Text='<%# Eval("Name") %>'></asp:LinkButton>
					</ItemTemplate>
				</telerik:GridTemplateColumn>

                 <telerik:GridBoundColumn DataField="Count" ReadOnly="true" HeaderText="Usage Count" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"  HeaderStyle-Width="150px">
				</telerik:GridBoundColumn>
				
                <telerik:GridBoundColumn DataField="ProviderName" ReadOnly="true" HeaderText="Password Provider" HeaderStyle-HorizontalAlign="Left" >
				</telerik:GridBoundColumn>
               
                
				<telerik:GridButtonColumn Visible='true' ItemStyle-Width="20px"  ConfirmDialogType="Classic"  
					ButtonType="LinkButton" CommandName="CopyPolicy" Text="Copy" CommandArgument="PasswordPolicyId" />

                
				<telerik:GridButtonColumn Visible='true' ItemStyle-HorizontalAlign="Right" ItemStyle-Width="20px" ConfirmText="Delete this Password Policy? This policy will not be deleted if it is in use."
					ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" ImageUrl="~/Images/delete.png" CommandName="Delete"
					Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" CommandArgument="PasswordPolicyId" />
				   
				
			</Columns>
			<CommandItemSettings AddNewRecordText="Add Password Policy" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"  />

			<EditFormSettings UserControlName="PasswordPolicyEdit.ascx" EditFormType="WebUserControl">
				<EditColumn UniqueName="PasswordPolicyId">
				</EditColumn>
			</EditFormSettings>
		</MasterTableView>
	</telerik:RadGrid>
</asp:Content>
