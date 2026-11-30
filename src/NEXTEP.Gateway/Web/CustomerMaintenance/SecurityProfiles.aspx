<%@ Page Title="Security Profiles" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SecurityProfiles.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.SecurityProfiles" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
     <script type="text/javascript">

         _resizeGrid = '<%= grdSP.ClientID %>';
         _resizeGridOffset = 100;
         
         </script>
 
<telerik:RadGrid ID="grdSP" runat="server" 
		AllowPaging="false" AllowSorting="true" 
		OnNeedDataSource="grdSP_NeedDataSource"
		OnDeleteCommand="grdSP_DeleteCommand"
		OnInsertCommand="grdSP_InsertCommand" 
		OnUpdateCommand="grdSP_UpdateCommand" 
		OnCancelCommand="grdSP_CancelCommand"
		OnItemCommand="grdSP_ItemCommand"
	   
		AllowFilteringByColumn="false"
		>

        <ClientSettings>
		    <Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="500px" />
		    <ClientEvents OnGridCreated="SetGridSize" />
	    </ClientSettings>
		
		<MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
			AutoGenerateColumns="false" DataKeyNames="SecurityProfileId" BorderStyle="None"
			InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms" 
           
		   >
			<Columns>
				<telerik:GridBoundColumn DataField="SecurityProfileId" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>

				
				<telerik:GridTemplateColumn DataField="Name" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="150px" HeaderText="Security Profile" UniqueName="Name">
					<ItemTemplate>
						<asp:LinkButton runat="server" ID="Editlkbtn" CommandName="Edit" CommandArgument='<%# Eval("SecurityProfileId") %>' Text='<%# Eval("Name") %>'></asp:LinkButton>
					</ItemTemplate>
				</telerik:GridTemplateColumn>
				
				<telerik:GridButtonColumn Visible='true' ItemStyle-Width="20px"  ConfirmDialogType="Classic"  
				ButtonType="LinkButton" CommandName="EditRoles" Text="Roles and Permissions" CommandArgument="SecurityProfileId" />

				<telerik:GridButtonColumn Visible='true' ItemStyle-Width="20px"  ConfirmDialogType="Classic"  
					ButtonType="LinkButton" CommandName="CopyProfile" Text="Copy" CommandArgument="SecurityProfileId" />

                <telerik:GridButtonColumn Visible='true' ItemStyle-Width="160px"  ConfirmDialogType="Classic"  
					ButtonType="LinkButton" CommandName="ReportExemptions" Text="Manage Reports" CommandArgument="SecurityProfileId" />
			  
				<telerik:GridButtonColumn Visible='true' ItemStyle-HorizontalAlign="Right" ItemStyle-Width="20px" ConfirmText="Delete this Security Profile? This profile will not be deleted if there are users tied to it."
					ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" ImageUrl="~/Images/delete.png" CommandName="Delete"
					Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" CommandArgument="SecurityProfileId" />

				   
				
			</Columns>
			<CommandItemSettings AddNewRecordText="Add Security Profile" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"  />

			<EditFormSettings UserControlName="SecurityProfileEdit.ascx" EditFormType="WebUserControl">
				<EditColumn UniqueName="SecurityProfileId">
				</EditColumn>
			</EditFormSettings>
		</MasterTableView>
	</telerik:RadGrid>
</asp:Content>
