<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Default" Title="CorporateItems" EnableEventValidation="false" %>

<%@ Register Src="../../WebControls/LocationSupportLevel.ascx" TagName="LocationSupportLevel" TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
    <input type="hidden" id="hdnLoadSave" runat="server" />
    <script type="text/javascript">
        _ph_offset = 90;

    </script>
    <asp:Panel ID="pnlSearch" runat="server" Visible="true">
        <table style="width: 100%; text-align: left">
            <tr>
                <td align="left" class="pageToolbar" style="height: 27px">
                    <asp:Label Visible="false" ID="lblTheme" runat="server" CssClass="toolbarText" Text="Theme:" />&nbsp;
                    <asp:DropDownList Visible="false" ID="ddlThemes" Width="200px" CssClass="dataText" runat="server"
                        AutoPostBack="true" OnDataBound="ddlThemes_OnDataBound" DataSourceID="dsThemes"
                        DataValueField="ThemeId" DataTextField="ThemeName" OnSelectedIndexChanged="ddlThemes_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
    </asp:Panel>

    <asp:Panel ID="pnlCorporateList" runat="server" Visible="true">
        <table style="width: 100%; text-align: left">
            <tr>
                <td>
                    <%--<asp:SqlDataSource ID="dsCorporateItems" runat="server" SelectCommandType="StoredProcedure" SelectCommand="OrderProcess_GetAllOrderProcessByCompanyId">
                        <SelectParameters>
                            <asp:SessionParameter Name="CompanyId" SessionField="CompanyId" Type="String" />
                            <asp:ControlParameter Name="ThemeId" ControlID="ddlThemes" ConvertEmptyStringToNull="true"
                                PropertyName="SelectedValue" Type="String" />
                        </SelectParameters>
                    </asp:SqlDataSource>--%>
                    <asp:SqlDataSource ID="dsThemes" runat="server" SelectCommandType="StoredProcedure" SelectCommand="Themes_GetThemesByCompanyId">
                        <SelectParameters>
                            <asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
                        </SelectParameters>
                    </asp:SqlDataSource>

                    <telerik:RadGrid ID="dgCorporateItemLists" runat="server" OnItemCommand="dgCorporateItemLists_ItemCommand" AllowPaging="true" PageSize="50" OnPageIndexChanged="dgCorporateItemLists_PageIndexChanged" OnPageSizeChanged="dgCorporateItemLists_PageSizeChanged">
                        <ClientSettings>
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="500px" UseStaticHeaders="true" />
                            <ClientEvents OnGridCreated="SetGridSize" />
                        </ClientSettings>
                        <PagerStyle AlwaysVisible="true" /> 
                        <MasterTableView DataKeyNames="OrderProcessId" NoMasterRecordsText="No Corporate Item Lists Found!" AllowSorting="true">
                            <Columns>
                                <telerik:GridTemplateColumn>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="lnkPending" runat="server" CausesValidation="false" ToolTip="There are pending changes for this revenue center. Click here to remove the pending changes or click the revenue center name link to edit and publish."
                                            OnClientClick="return confirm('All changes will be lost!\n\nAre you sure you want to revert pending changes?\n\nClick OK to revert the pending changes now.');"
                                            CommandName="DeleteSavedCopy" ImageUrl="~/Images/Pending.gif" CommandArgument='<%# Eval("SavedOrderProcessId")%>'
                                            Visible='<%# (Eval("SavedOrderProcessId") != DBNull.Value) %>' />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="75px" />
                                    <HeaderStyle HorizontalAlign="Left" />
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Name (Click to Edit)" SortExpression="Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkSavedCopy" runat="server" CausesValidation="false" CommandName="SavedCopy"
                                            Text='<%# Eval("Name") %>' CommandArgument='<%# Eval("SavedOrderProcessId")%>'
                                            Visible='<%# (Eval("SavedOrderProcessId") != DBNull.Value) %>' ToolTip="Click to edit pending changes"></asp:LinkButton>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="SelectCorp"
                                            Text='<%# Eval("Name") %>' CommandArgument='<%# Eval("OrderProcessId") %>' Width="150px"
                                            Visible='<%# (Eval("SavedOrderProcessId") == DBNull.Value) %>'></asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" Width="150px" />
                                    <HeaderStyle HorizontalAlign="Left" />
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="Parent" DataField="Parent" HeaderText="Parent">
                                    <ItemStyle HorizontalAlign="Left" Width="150px" Wrap="false" />
                                    <HeaderStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="ThemeName" DataField="ThemeName" HeaderText="Theme" Display="false">
                                    <ItemStyle HorizontalAlign="Left" Width="75px" />
                                    <HeaderStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="LocationCount" DataField="LocationCount" HeaderText="Revenue Center">
                                    <ItemStyle HorizontalAlign="Left" Width="150px" Wrap="false" />
                                    <HeaderStyle HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </td>
            </tr>
        </table>
    </asp:Panel>

</asp:Content>
