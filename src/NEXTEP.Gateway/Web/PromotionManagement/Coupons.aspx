<%@ Page Title="Coupons" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" EnableEventValidation="false" EnableViewStateMac="false" ValidateRequest="false" CodeBehind="Coupons.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.Coupons" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
         <script type="text/javascript">
         _resizeGrid = '<%= rgCouponDefs.ClientID %>';
         _resizeGridOffset = 100;

         </script>

    <telerik:RadGrid ID="rgCouponDefs" runat="server" OnItemCommand="rgCouponDefs_ItemCommand" GridLines="Horizontal" EnableEmbeddedSkins="false" Skin="NEXTEP">
        
        <ClientSettings>
            <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="200px" />
            <Resizing AllowResizeToFit="True" AllowColumnResize="true" ResizeGridOnColumnResize="true" AllowRowResize="true"  />
	    </ClientSettings>
        <MasterTableView DataKeyNames="CouponDefId" NoMasterRecordsText="No coupons for this revenue center" AllowSorting="true">
            <Columns>
                <telerik:GridBoundColumn DataField="CouponDefId" ReadOnly="true" Visible="false"/>
                       
				<telerik:GridBoundColumn DataField="Name" HeaderText="Name" Resizable="true" SortExpression="Name">
                </telerik:GridBoundColumn>

                <telerik:GridBoundColumn DataField="Type" HeaderText="Type" Resizable="true" SortExpression="Type">
                </telerik:GridBoundColumn>

                <telerik:GridBoundColumn DataField="Amount" HeaderText="Amount" Resizable="true" SortExpression="Amount">
                </telerik:GridBoundColumn>

                <telerik:GridBoundColumn DataField="ExpirationDate" HeaderText="ExpirationDate" DataFormatString="{0:MM/dd/yyyy}" Resizable="true" SortExpression="ExpirationDate">
                </telerik:GridBoundColumn>

                <telerik:GridTemplateColumn UniqueName="ExportCol">
					<ItemTemplate>
						<asp:LinkButton ID="lnkExport" runat="server" CausesValidation="false" CommandName="Export"
							Text='Export' CommandArgument='<%# Eval("CouponDefId")%>'></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Right" Width="75px" />
					<HeaderStyle HorizontalAlign="Right" Width="75px" />
				</telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn UniqueName="CopyCol">
					<ItemTemplate>
						<asp:LinkButton ID="lnkCopy" runat="server" CausesValidation="false" CommandName="Copy"
							Text='Copy' CommandArgument='<%# Eval("CouponDefId")%>'></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Right" Width="75px" />
					<HeaderStyle HorizontalAlign="Right" Width="75px" />
				</telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn UniqueName="HistoryCol">
					<ItemTemplate>
						<asp:LinkButton ID="lnkHistory" runat="server" CausesValidation="false" CommandName="History"
							Text='History' CommandArgument='<%# Eval("CouponDefId")%>'></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Right" Width="75px" />
					<HeaderStyle HorizontalAlign="Right" Width="75px" />
				</telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn UniqueName="VoidCol">
					<ItemTemplate>
						<asp:LinkButton ID="lnkVoid" runat="server" CausesValidation="false" CommandName="Void"
                            OnClientClick='return confirm("Are you sure you want to void all coupons for this definition?");'
							Text='Void' CommandArgument='<%# Eval("CouponDefId")%>'></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Right" Width="75px" />
					<HeaderStyle HorizontalAlign="Right" Width="75px" />
				</telerik:GridTemplateColumn>

            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    <asp:Button ID="btnGenerate" runat="server" Text="Generate" OnClick="btnGenerate_Click" />
</asp:Content>
