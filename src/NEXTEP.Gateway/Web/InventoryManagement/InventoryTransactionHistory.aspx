<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" CodeBehind="InventoryTransactionHistory.aspx.cs"
    Inherits="NEXTEP.Gateway.Web.InventoryManagement.InventoryTransactionHistory"
    Title="Inventory Transaction History" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt"
    TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <asp:Panel ID="tabGrid" Visible="true" runat="server">
        <asp:Panel ID="pnlSearch" runat="server" Visible="true" DefaultButton="btnSearch">
            <table class="pageToolbar" style="width: 100%">
                <tr>
                    <td>
                        <asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Start Date:" />&nbsp;
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="txtStart" runat="server">
                        </telerik:RadDatePicker>
                        <asp:CompareValidator ID="validStartDate2" runat="server" ControlToValidate="txtStart"
                            Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy"
                            Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate2" runat="server" TargetControlID="validStartDate2"
                            CloseImageUrl="~/Images/close.gif" WarningIconImageUrl="~/Images/warning.gif" />
                    </td>
                    <td>
                        <asp:Label ID="lblEndDate" runat="server" CssClass="labelText" Text="End Date:" />
                    </td>
                    <td colspan="2">
                        <telerik:RadDatePicker ID="txtEnd" runat="server">
                        </telerik:RadDatePicker>
                        <asp:CompareValidator ID="validEndDate2" runat="server" ControlToValidate="txtEnd"
                            Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy"
                            Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                        <asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStart"
                            ControlToValidate="txtEnd" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date."
                            Operator="GreaterThanEqual" Type="Date">*</asp:CompareValidator>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate2" runat="server" TargetControlID="validEndDate2"
                            CloseImageUrl="~/Images/close.gif" WarningIconImageUrl="~/Images/warning.gif" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate3" runat="server" TargetControlID="validEndDate3"
                            CloseImageUrl="~/Images/close.gif" WarningIconImageUrl="~/Images/warning.gif" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Inventory Class:" />&nbsp;
                    </td>
                    <td>
                        <uc1:InventoryClassPrompt ID="icp" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblAction" runat="server" CssClass="labelText" Text="Action:" />&nbsp;
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAction" runat="server">
                            <asp:ListItem Text="" Value=""></asp:ListItem>
                            <asp:ListItem Text="Receive Inventory" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Reconcile Inventory" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Usage" Value="3"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CausesValidation="false"
                            OnClick="btnSearch_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <telerik:RadGrid ID="grdInventoryTransactions" runat="server" OnNeedDataSource="grdInventoryTransactions_NeedDataSource"
            Width="800px" Skin="NEXTEP" EnableEmbeddedSkins="false" OnItemDataBound="grdInventoryTransactions_OnItemDataBound">
            <ClientSettings>
                <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="False"
                    ScrollHeight="500px" />
                <ClientEvents OnGridCreated="SetGridSize" />
            </ClientSettings>
            <MasterTableView AutoGenerateColumns="False" DataKeyNames="InventoryTransactionId"
                TableLayout="Fixed" ClientDataKeyNames="InventoryTransactionId" NoMasterRecordsText="No Inventory Transactions Found!">
                <SortExpressions>
                    <telerik:GridSortExpression FieldName="Name" SortOrder="Ascending" />
                </SortExpressions>
                <Columns>
                    <telerik:GridBoundColumn HeaderText="" DataField="InventoryTransactionId" Visible="false">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="LogDateTime" HeaderText="Date">
                        <HeaderStyle Width="100px" HorizontalAlign="Left" />
                        <ItemStyle Width="100px" HorizontalAlign="Left" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Action" HeaderText="Action">
                        <HeaderStyle Width="75px" HorizontalAlign="Left" />
                        <ItemStyle Width="75px" HorizontalAlign="Left" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="InventoryClassName" HeaderText="Inventory Class">
                        <HeaderStyle Width="50px" HorizontalAlign="Left" />
                        <ItemStyle Width="50px" HorizontalAlign="Left" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Quantity" HeaderText="Quantity">
                        <HeaderStyle Width="50px" HorizontalAlign="Left" />
                        <ItemStyle Width="50px" HorizontalAlign="Left" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="SubRatio" HeaderText="Sub Ratio">
                        <HeaderStyle Width="50px" HorizontalAlign="Left" />
                        <ItemStyle Width="50px" HorizontalAlign="Left" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="UseRatio" HeaderText="Use Ratio">
                        <HeaderStyle Width="50px" HorizontalAlign="Left" />
                        <ItemStyle Width="50px" HorizontalAlign="Left" />
                    </telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </asp:Panel>
    <script type="text/javascript">
        _resizeGrid = '<%= grdInventoryTransactions.ClientID %>';
        _resizeGridOffset = 80;
    </script>
</asp:Content>
