<%@ Page Title="Discounts" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" EnableEventValidation="false" EnableViewStateMac="false" ValidateRequest="false" CodeBehind="Discounts.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.Discounts" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript">

        _resizeGrid = '<%= discountsGrid.ClientID %>';
        _resizeGridOffset = 100;

    </script>

    <telerik:RadGrid ID="discountsGrid" runat="server" GridLines="Horizontal" 
        OnInsertCommand="discountsGrid_InsertCommand" OnCancelCommand="discountsGrid_CancelCommand" 
        OnItemCommand="discountsGrid_ItemCommand" OnDeleteCommand="discountsGrid_DeleteCommand" 
        EnableEmbeddedSkins="false" OnPreRender="discountsGrid_PreRender" OnItemDataBound="discountsGrid_ItemDataBound"
        Skin="NEXTEP">

        <ClientSettings >
            <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="500px" />
            <ClientEvents OnGridCreated="SetGridSize" />
        </ClientSettings>
        <MasterTableView  CommandItemDisplay="None"  CommandItemSettings-ShowAddNewRecordButton="false"
            AutoGenerateColumns="false" DataKeyNames="ID" BorderStyle="None"
            InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms" >
            <SortExpressions>
                <telerik:GridSortExpression FieldName="Text" SortOrder="Ascending" />
            </SortExpressions>
            <Columns >
                <telerik:GridBoundColumn DataField="ID" ReadOnly="true" Visible="false" UniqueName="ID" />
                <telerik:GridTemplateColumn UniqueName="Enable" HeaderText="Off/On">
					<ItemTemplate>
						<asp:ImageButton ID="lnkEnable" runat="server" CausesValidation="false" CommandName="Enable" AlternateText='<%# Eval("enabled") %>'
							CommandArgument='<%# Eval("ID")%>'></asp:ImageButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Center" />
					<HeaderStyle HorizontalAlign="Center" Width="60px" />
				</telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Title" UniqueName="title">
                    <ItemTemplate>
                        <asp:LinkButton ToolTip="Edit menu items" ID="lnkEditDiscount" OnClick="EditDiscounts" runat="server" Text='<%# string.IsNullOrEmpty(Eval("Text").ToString()) ? "Edit" : Eval("Text") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("ID")%>'></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" Width="600px" />
                    <ItemStyle HorizontalAlign="Left" Width="600px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Promo Code" UniqueName="promocode" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%# Eval("PromoCode") %>' ToolTip="Promo codes can be added on each discount." ></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="80px" />
                    <ItemStyle HorizontalAlign="Center" Width="80px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Auto Discount" UniqueName="autodiscount" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:Image runat="server" ImageUrl="~/Images/Checked.png" Visible='<%# Eval("AutoDiscount") %>' ToolTip="This discount is configured to be auto applied during payment and can't be deleted." ></asp:Image>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="80px" />
                    <ItemStyle HorizontalAlign="Center" Width="80px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Menu Discount" UniqueName="menudiscount" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:Image runat="server" ImageUrl="~/Images/Checked.png" Visible='<%# Eval("MenuDiscount") %>' ToolTip="This discount is configured to be applied on specific menu paths and can't be deleted." ></asp:Image>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="80px" />
                    <ItemStyle HorizontalAlign="Center" Width="80px" />
                </telerik:GridTemplateColumn>


                <%--                                    <telerik:GridButtonColumn ItemStyle-Width="20px" ConfirmText="Delete this order info tag?"
                                        ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton"  ImageUrl="~/Images/delete.png" CommandName="Delete" CommandArgument='<%# Eval("ID") %>'
                                        Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" />--%>

                <telerik:GridButtonColumn HeaderStyle-Width="30px" ItemStyle-Width="30px" ConfirmText="Remove this discount?" UniqueName="deleteColumn"
                    ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" ImageUrl="~/Images/delete.png" CommandName="Delete"
                    Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" CommandArgument='<%Eval("ID") %>' />
             
            </Columns>
            <CommandItemSettings AddNewRecordText="Add Discount" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />
        </MasterTableView>
    </telerik:RadGrid>
    <asp:Button ID="addNew" runat="server" Text="Add new discount" OnClick="addNew_Click" />
    <asp:Button ID="save" runat="server" Text="Save Discounts" OnClick="save_Click" />
    <asp:Button ID="publish" runat="server" Text="Publish Discounts" OnClick="publish_Click" />
    <asp:Button ID="advancedPublish" runat="server" Text="Advanced Publish" OnClick="advancedPublish_Click" />
</asp:Content>
