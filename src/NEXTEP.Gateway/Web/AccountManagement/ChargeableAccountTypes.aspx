<%@ Page Title="Chargeable Account Types" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ChargeableAccountTypes.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.ChargeableAccountTypes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphContentTop" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphu" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph" runat="server">

<asp:Panel ID="pnlSearch" Visible="true" runat="server" DefaultButton="btnSearch">
    <div class="editorContainer" id="searchCriteria">
        <div class="row" style="margin-bottom: 4px;">
            <div class="col-sm-3">
                <asp:Label ID="lblSearch" runat="server" CssClass="labelHeaderText" Text="Search for Chargeable Account(s)" />
            </div>
            <div class="col-sm-3">
                <asp:Label ID="lblSearchName" runat="server" CssClass="labelText" Text="Name" />
                <asp:TextBox ID="txtSearchName" Width="200px" runat="server" CssClass="toolbarText" />
            </div>
            <div class="col-sm-6">
                <asp:Label ID="lblSearchRC" runat="server" CssClass="labelText" Text="Revenue Center" />
                <asp:DropDownList ID="ddlSearchRC" Width="300px" runat="server" CssClass="ddl" DataTextField="Name" DataValueField="LocationId"></asp:DropDownList>
            </div>
        </div>
        <div class="row" style="margin-bottom: 4px;">
            <div class="col-sm-3">
                
            </div>
            <div class="col-sm-3">
                <asp:Label ID="lblSearchUsage" runat="server" CssClass="labelText" Text="Usage" />
                <asp:DropDownList ID="ddlSearchUsage" Width="150px" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlSearchUsage_SelectedIndexChanged" AutoPostBack="True">
                    <asp:ListItem Text="" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="Open" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Inclining Balance" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Declining Balance" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Rewards Only" Value="3"></asp:ListItem>
                    <asp:ListItem Text="Voucher" Value="4"></asp:ListItem>
                </asp:DropDownList>
            </div>            
            <div class="col-sm-3">
                <asp:Label ID="lblSearchPayGroup" runat="server" CssClass="labelText" Text="Payment Group" />
                <asp:DropDownList ID="ddlSearchPayGroup" Width="150px" runat="server" CssClass="ddl" DataTextField="Name" DataValueField="GuestAccountLocalTypeGroupId"></asp:DropDownList>
            </div>
            <div class="col-sm-3">
                <asp:Label ID="lblSearchIsArchived" runat="server" CssClass="labelText" Text="Is Archived?" />
                <asp:CheckBox ID="cbSearchIsArchive" runat="server" Checked="false" CssClass="toolbarText" />
            </div>
        </div>
        <div class="row">
            <div class="col-sm-4">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" Width="70px" CausesValidation="false" OnClick="btnSearch_Click" />
            </div>
        </div>
    </div>
</asp:Panel>

<telerik:RadGrid ID="grdTypes" runat="server" 
		Width="100%" AllowPaging="true" AllowSorting="false" 
		OnNeedDataSource="grdTypes_NeedDataSource"
		OnDeleteCommand="grdTypes_DeleteCommand"
		OnInsertCommand="grdTypes_InsertCommand" 
		OnUpdateCommand="grdTypes_UpdateCommand" 
		OnCancelCommand="grdTypes_CancelCommand"
		PageSize="15"
		GridLines="Horizontal" 
		EnableEmbeddedSkins="false" 
		AllowFilteringByColumn="false" 
		Skin="NEXTEP" onitemcommand="grdTypes_ItemCommand" 
        OnItemCreated="grdTypes_ItemCreated"
        OnItemDataBound="grdTypes_ItemDataBound" >
   
		<MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
			AutoGenerateColumns="false" DataKeyNames="LocalTypeId" BorderStyle="None"
			InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms" >
			<Columns>
				<telerik:GridBoundColumn DataField="LocalTypeId" ReadOnly="true" Visible="false">
				</telerik:GridBoundColumn>

                <telerik:GridTemplateColumn UniqueName="Name" DataField="Name" HeaderText="Name"
                        SortExpression="buttontext">
					<ItemTemplate>
						<asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="false" CommandName="Edit"
							Text='<%# Eval("Name")  %>' CommandArgument='<%# Eval("LocalTypeId")%>'></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Left" Width="175px" />
					<HeaderStyle HorizontalAlign="Left" Width="175px" />
				</telerik:GridTemplateColumn>

                <telerik:GridBoundColumn DataField="UsageName" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="125px" HeaderText="Usage" UniqueName="UsageName" />

				<telerik:GridBoundColumn DataField="GroupName" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
					ItemStyle-Width="125px" HeaderText="Payment Group" UniqueName="GroupName" />
									
                <telerik:GridTemplateColumn HeaderText="Using Price Levels" HeaderStyle-HorizontalAlign="Right">
					<ItemTemplate>
                        <asp:Image ID="imgPrice" runat="server" Visible='<%# Convert.ToBoolean(Eval("HasPriceLevels")) %>' ImageUrl="~/Images/Checked.png" AlternateText="OO" ToolTip="" />
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Right" />
				</telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn UniqueName="UsageAmount" DataField="UsageAmount" HeaderText="Amount">
                    <ItemTemplate>
                        <asp:Label ID="lblUsageAmount" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "UsageAmount", "{0:$##,###.##}") %>'
                            Visible='<%# Convert.ToBoolean(Eval("NoDefaultLimit"))==false %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" Width="175px" />
					<HeaderStyle HorizontalAlign="Right" Width="175px" />
                </telerik:GridTemplateColumn>
				
			</Columns>
			<CommandItemSettings AddNewRecordText="Add Chargeable Account Type" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"  />

			<EditFormSettings UserControlName="ChargeableAccountTypeEditForm.ascx" EditFormType="WebUserControl">
				<EditColumn UniqueName="LocalTypeId">
				</EditColumn>
			</EditFormSettings>
		</MasterTableView> 
	</telerik:RadGrid>
                   

</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="afterbody" runat="server">
</asp:Content>
