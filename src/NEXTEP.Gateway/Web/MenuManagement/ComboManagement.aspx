<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ComboManagement.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ComboManagement" Title="Combo Management" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript">
        _resizeGrid = '<%= rgComboDefs.ClientID %>';
        _resizeGridOffset = 100;

    </script>

    <style>
        #main{
            overflow-x: hidden !important;
        }
    </style>

    <asp:Panel ID="pnlList" runat="server" Visible="false">
    <telerik:RadGrid ID="rgComboDefs" runat="server" OnItemCommand="rgComboDefs_ItemCommand" OnInsertCommand="rgComboDefs_InsertCommand" OnUpdateCommand="rgComboDefs_UpdateCommand"
                     GridLines="Horizontal" EnableEmbeddedSkins="false" PageSize="100" AllowFilteringByColumn="false" Skin="NEXTEP"
                     AllowMultiRowEdit="false" OnCancelCommand="rgComboDefs_CancelCommand" OnNeedDataSource="rgComboDefs_NeedDataSource" 
                     OnPreRender="rgComboDefs_PreRender" OnRowDrop="rgComboDefs_RowDrop" OnDeleteCommand="rgComboDefs_DeleteCommand">

				<ClientSettings AllowRowsDragDrop="true">
					<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="400px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
        <MasterTableView DataKeyNames="ComboDefId" NoMasterRecordsText="No combos for this revenue center" AllowSorting="true"
            CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true" AutoGenerateColumns="false"
            BorderStyle="None" InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
            <Columns>
                <telerik:GridDragDropColumn HeaderStyle-Width="16px" />

                <telerik:GridBoundColumn DataField="ComboDefId" ReadOnly="true" Visible="false" />

                <telerik:GridTemplateColumn UniqueName="EnableCol" HeaderText="Off/On">
				    <ItemTemplate>
					    <asp:ImageButton ID="lnkEnable" runat="server" CausesValidation="false" CommandName="Enable" Text="Off/On" CommandArgument='<%# Eval("ComboDefId")%>' AlternateText='<%# Eval("IsEnabled") %>'></asp:ImageButton>
				    </ItemTemplate>
				    <ItemStyle HorizontalAlign="Center" Width="60px" />
				    <HeaderStyle HorizontalAlign="Center" Width="60px" />
			    </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Combo Name" UniqueName="ComboNameCol">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkComboName" runat="server" CausesValidation="false" CommandName="Edit" CommandArgument='<%# Eval("ComboDefId") %>'
                            Text='<%# Eval("ComboName")%>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Left" Width="275px" />
                    <HeaderStyle HorizontalAlign="Left" Width="275px" />
                </telerik:GridTemplateColumn>

                <telerik:GridBoundColumn DataField="ComboPrice" DataFormatString="{0:F2}" HeaderText="Price" Resizable="true" SortExpression="Price">
                </telerik:GridBoundColumn>

                <telerik:GridTemplateColumn UniqueName="CopyCol">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkCopy" runat="server" CausesValidation="false" CommandName="Copy"
                            Text='Copy'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" Width="75px" />
                    <HeaderStyle HorizontalAlign="Right" Width="75px" />
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn UniqueName="DeleteCol">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="false" CommandName="Delete"
                            OnClientClick='return confirm("Are you sure you want to delete this combo?");'
                            Text='Delete'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" Width="75px" />
                    <HeaderStyle HorizontalAlign="Right" Width="75px" />
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn UniqueName="CorpCol" HeaderText="Is Corp">
				    <ItemTemplate>
					    <asp:Image ID="corpImage" runat="server" CausesValidation="false"></asp:Image>
				    </ItemTemplate>
				    <ItemStyle HorizontalAlign="Center" Width="60px" />
				    <HeaderStyle HorizontalAlign="Center" Width="60px" />
			    </telerik:GridTemplateColumn>

            </Columns>

            <CommandItemSettings AddNewRecordText="Add Combo" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />

            <EditFormSettings UserControlName="ComboEdit.ascx" EditFormType="WebUserControl" InsertCaption="New Combo" EditColumn-UpdateText="Edit Combo">
                <EditColumn UniqueName="ComboDefId"></EditColumn>
            </EditFormSettings>
        </MasterTableView>
    </telerik:RadGrid>
    <asp:Button runat="server" ID="btnPublishCorpCombo" Text="Publish Combos" OnClick="btnPublishCorpCombos_Click" />
    </asp:Panel>
</asp:Content>


