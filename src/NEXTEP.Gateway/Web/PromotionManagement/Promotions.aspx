<%@ Page Title="Promotions" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" EnableEventValidation="false" EnableViewStateMac="false" ValidateRequest="false"  CodeBehind="Promotions.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.Promotions" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
     <script type="text/javascript">
         _resizeGrid = '<%= promotionsGrid.ClientID %>';
         _resizeGridOffset = 100;

         </script>
      

    <telerik:RadGrid ID="promotionsGrid" runat="server" GridLines="Horizontal" OnInsertCommand="promotionsGrid_InsertCommand" OnCancelCommand="promotionsGrid_CancelCommand" OnItemCommand="promotionsGrid_ItemCommand" OnDeleteCommand="promotionsGrid_DeleteCommand" EnableEmbeddedSkins="false" Skin="NEXTEP">
        
        <ClientSettings>
		    <Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="400px" />
		    <ClientEvents OnGridCreated="SetGridSize" />
	    </ClientSettings>
        <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                                AutoGenerateColumns="false" DataKeyNames="ID" BorderStyle="None"
                                InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" ReadOnly="true" Visible="false"/>
                                    
                                   <%-- <telerik:GridButtonColumn Visible='true' ItemStyle-Width="20px"  ConfirmDialogType="Classic"  ButtonType="LinkButton" CommandName="EditDiscounts" Text='<%# Bind( "Text") %>' CommandArgument='<%# Eval("ID") %>' />

      --%>                              
							<telerik:GridTemplateColumn HeaderText="Title" UniqueName="title">
								<ItemTemplate>
									<asp:LinkButton ToolTip="Edit promotions" ID="lnkEditPromotions" OnClick="EditPromotions" runat="server" Text='<%# string.IsNullOrEmpty(Eval("Text").ToString()) ? "Edit" : Eval("Text") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("ID")%>'></asp:LinkButton>
								</ItemTemplate>
								<HeaderStyle HorizontalAlign="Left" />
								<ItemStyle HorizontalAlign="Left" />
							</telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn DataField="Availability" ReadOnly="true" Visible="True" HeaderText="Availability"/>
                                                             <telerik:GridTemplateColumn HeaderText="Active">
							<ItemTemplate>
                                <asp:Image ID="imgAvailable" runat="server" Visible='<%# Eval("Available") %>' ImageUrl="~/Images/Checked.png" AlternateText="Available" ToolTip="Promotion availability makes it currently available." />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" />
                            <ItemStyle Width="60px" />
							<HeaderStyle Width="60px" />
						</telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn DataField="Pricing" ReadOnly="true" Visible="True" HeaderText="Pricing Type"/>
                            <telerik:GridBoundColumn DataField="Amount" ReadOnly="true" Visible="True" HeaderText="Amount"/>

  							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:ImageButton ID="btnRemove" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="RemovePromotion" ToolTip="Remove Promotion" CommandArgument='<%# Eval("ID")%>' />
								</ItemTemplate>
								<HeaderStyle Width="75px" HorizontalAlign="Right" />
								<ItemStyle Width="75px" HorizontalAlign="Right" />
							</telerik:GridTemplateColumn>
                                </Columns>
            <CommandItemSettings AddNewRecordText="Add Promotion" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"  />
            </MasterTableView>
    </telerik:RadGrid>
    <asp:Button ID="addNew" runat="server" Text="Add new promotion" OnClick="addNew_Click" />
    <asp:Button ID="save" runat="server" Text="Save Promotions" OnClick="save_Click" />
    <asp:Button ID="publish" runat="server" Text="Publish Promotions" OnClick="publish_Click" />
    <asp:Button ID="advancedPublish" runat="server" Text="Advanced Publish" OnClick="advancedPublish_Click" />
</asp:Content>