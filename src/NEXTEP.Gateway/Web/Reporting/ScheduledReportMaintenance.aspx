<%@ Page Title="Scheduled Report Maintenance" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ScheduledReportMaintenance.aspx.cs" Inherits="NEXTEP.Gateway.Web.Reporting.ScheduledReportMaintenance" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="headContent" ContentPlaceHolderID="head" runat="server">

    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
        <link href="../../Style/telerik.css" rel="stylesheet" />
        <link href="../../Style/site2015.css?2017" rel="stylesheet" />
        <style>
            #up {
                height: 100% !important;
		}

            .RadGrid_NEXTEP {
                border: none;
                height: 90% !important;
            }
       
            .rgDataDiv {
                height: 80% !important;
		}
		
            .RadGrid_NEXTEP .rgFooter td.rgGroupCol {
                background-color: #284775;
		}
	</style>
        <script>
            function confirmDelete() {
                if (confirm("Are you sure you want to delete the selected report(s)?"))
                    return true;
                return false;
            }
        </script>
    </telerik:RadCodeBlock>
</asp:Content>
<asp:Content ID="bodyContent4" ContentPlaceHolderID="cphu" runat="server">
    <table style="width: 100%; height: auto; vertical-align: top">
        <tr>
            <th colspan="2">
                <h4 class="panel-title titleBar">Delete all scheduled reports<br />
                </h4>
            </th>

        </tr>
        <tr style="width: 50%; height: auto; vertical-align: top">
            <td style="padding: 5px;">
		<div>
                    <h4 class="panel-title" style="display: inline-block">By Email:<br />
                    </h4>
                    <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxEmail" runat="server" Width="400" Height="400px"
                        EmptyMessage="Select an E-mail" CssClass="dataText">
                    </telerik:RadComboBox>
                    <div style="display: inline-block; vertical-align: top; padding-top: 2px">
                        <asp:ImageButton runat="server" ID="bRemoveAllScheduledReportsRecipientsByEmail" ImageUrl="~/Images/delete.png" Text="Delete" OnClientClick="return confirmDelete()" OnClick="bRemoveAllScheduledReportsRecipientsByEmail_Click"></asp:ImageButton>
		</div>
					</div>
            </td>
            <td style="padding: 5px;">
                <div>
                    <h4 class="panel-title" style="display: inline-block">By User:<br />
                    </h4>
                    <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxUserID" runat="server" Width="400" Height="400px"
                        EmptyMessage="Select a User" CssClass="dataText" AutoPostBack="false">
                    </telerik:RadComboBox>
                    <div style="display: inline-block; vertical-align: top; padding-top: 2px">
                        <asp:ImageButton runat="server" ID="bDeleteAllScheduledReportsForUser" Text="Delete" OnClientClick="return confirmDelete()" OnClick="bDeleteAllScheduledReportsForUser_Click" ImageUrl="~/Images/delete.png"></asp:ImageButton>
					</div>
					</div>
            </td>
        </tr>
        <tr style="width: 100%; vertical-align: top">
            <td colspan="2">
                <h4 class="panel-title titleBar">All Scheduled reports for selected company<br />
                </h4>
                <telerik:RadGrid ID="grid_ScheduledReports" runat="server" AllowSorting="False" OnItemDataBound="grid_ScheduledReports_ItemDataBound" GroupPanelPosition="Top" AllowFilteringByColumn="True" ShowStatusBar="True" ShowFooter="True" Skin="NEXTEP" Width="100%" Height="100%" OnNeedDataSource="grid_ScheduledReports_NeedDataSource" EnableEmbeddedSkins="False" EnableTheming="False" ViewStateMode="Enabled" OnItemCommand="grid_ScheduledReports_ItemCommand" AllowMultiRowSelection="True" RenderMode="Auto" EnableLinqExpressions="False" AutoGenerateColumns="False">

                    <GroupingSettings ShowUnGroupButton="True" CaseSensitive="False"></GroupingSettings>


                    <ExportSettings IgnorePaging="true" OpenInNewWindow="true" FileName="ReportsList">
                        <Pdf PageHeight="8.5in" PageWidth="11in" PageTitle="Orders List" DefaultFontFamily="Futura PT Book" Title="Orders List"
                            PageBottomMargin=".25in" PageTopMargin=".25in" PageLeftMargin=".25in" PageRightMargin=".25in" />
                    </ExportSettings>

                    <ClientSettings AllowRowsDragDrop="true" AllowDragToGroup="True">
                        <Selecting AllowRowSelect="True"></Selecting>
                        <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                    </ClientSettings>
                    <SortingSettings EnableSkinSortStyles="true" />
                    <GroupPanel Height="60" BackColor="GradientActiveCaption">
                        <PanelStyle Font-Bold="true" Font-Size="Larger" CssClass="EditorrTitle loaderText" />
                        <PanelItemsStyle CssClass="floatleft" />
                    </GroupPanel>

                    <MasterTableView GroupLoadMode="Server"
                        NoMasterRecordsText="No Scheduled Reports Found" AllowMultiColumnSorting="True" CommandItemDisplay="Bottom">

                        <Columns>
                            <telerik:GridTemplateColumn UniqueName="selectOrder" AllowFiltering="false" AllowSorting="false" Groupable="false">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                                <ItemTemplate>
                                    <asp:CheckBox ID="selectChkbox" runat="server" OnCheckedChanged="selectChkbox_CheckedChanged"
                                        AutoPostBack="True" />
                                </ItemTemplate>
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="headerChkbox_CheckedChanged" AutoPostBack="True" />
                                                Select All
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn DataField="ScheduleJobId" HeaderText="" ReadOnly="True" Display="False">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="UserId" HeaderText="" ReadOnly="True" Display="False">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Settings" HeaderText="" ReadOnly="True" Display="False">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Name" HeaderText="Schedule Name" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="ReportName" HeaderText="Report Name" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="DeliveryMethod" UniqueName="DeliveryMethod" HeaderText="Delivery Method">
                                <HeaderStyle HorizontalAlign="Left" Width="110px" />

                                <ItemStyle HorizontalAlign="Left" />
                                <FilterTemplate>
                                    <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxDeliveryMethod"
                                        DataValueField="DeliveryMethod" SelectedValue='<%#((GridItem)Container).OwnerTableView.GetColumn("DeliveryMethod").CurrentFilterValue %>'
                                        runat="server" OnClientSelectedIndexChanged="DeliveryMethodIndexChanged" Width="100%">
                                        <Items>
                                            <telerik:RadComboBoxItem Text='All' Value='' />
                                            <telerik:RadComboBoxItem Text="Email" Value='Email' />
                                            <telerik:RadComboBoxItem Text="FTP" Value='FTP' />
                                        </Items>
                                    </telerik:RadComboBox>
                                    <telerik:RadScriptBlock ID="RadScriptBlockDeliveryMethod" runat="server">
                                        <script type="text/javascript">
                                            function DeliveryMethodIndexChanged(sender, args) {
                                                var masterTable = $find("<%= grid_ScheduledReports.ClientID %>").get_masterTableView();
											    masterTable.filter("DeliveryMethod", args.get_item().get_text(), "EqualTo", true);
											}
                                        </script>
                                    </telerik:RadScriptBlock>
                                </FilterTemplate>
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Frequency" HeaderText="Frequency">
                                <HeaderStyle HorizontalAlign="Left" Width="130px" />
                                <ItemStyle HorizontalAlign="Left" />
                                <FilterTemplate>
                                    <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxFrequency"
                                        DataValueField="Frequency" SelectedValue='<%#((GridItem)Container).OwnerTableView.GetColumn("Frequency").CurrentFilterValue %>'
                                        runat="server" OnClientSelectedIndexChanged="FrequencyIndexChanged" Width="100%">
                                        <Items>
                                            <telerik:RadComboBoxItem Text="All" Value='' />
                                            <telerik:RadComboBoxItem Text="Daily" Value='Daily' />
                                            <telerik:RadComboBoxItem Text="Weekly" Value='Weekly' />
                                            <telerik:RadComboBoxItem Text="Monthly" Value='Monthly' />
                                        </Items>
                                    </telerik:RadComboBox>
                                    <telerik:RadScriptBlock ID="RadScriptBlockFrequency" runat="server">
                                        <script type="text/javascript">
                                            function FrequencyIndexChanged(sender, args) {
                                                var masterTable = $find("<%= grid_ScheduledReports.ClientID %>").get_masterTableView();
											    masterTable.filter("Frequency", args.get_item().get_text(), "EqualTo", true);
											}
                                        </script>
                                    </telerik:RadScriptBlock>
                                </FilterTemplate>
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Format" HeaderText="Format" FilterListOptions="VaryByDataTypeAllowCustom">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                                <FilterTemplate>
                                    <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxFormat"
                                        DataValueField="Format" SelectedValue='<%#((GridItem)Container).OwnerTableView.GetColumn("Format").CurrentFilterValue %>'
                                        runat="server" OnClientSelectedIndexChanged="FormatIndexChanged" Width="100%">
                                        <Items>
                                            <telerik:RadComboBoxItem Text='All' Value='' />
                                            <telerik:RadComboBoxItem Text="PDF" Value='PDF' />
                                            <telerik:RadComboBoxItem Text="Excel" Value='Excel' />
                                            <telerik:RadComboBoxItem Text="Image" Value='Image' />
                                            <telerik:RadComboBoxItem Text="Word" Value='Word' />
                                        </Items>
                                    </telerik:RadComboBox>
                                    <telerik:RadScriptBlock ID="RadScriptBlockFormat" runat="server">
                                        <script type="text/javascript">
                                            function FormatIndexChanged(sender, args) {
                                                var masterTable = $find("<%= grid_ScheduledReports.ClientID %>").get_masterTableView();
											    masterTable.filter("Format", args.get_item().get_text(), "EqualTo", true);
											}
                                        </script>
                                    </telerik:RadScriptBlock>
                                </FilterTemplate>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="UserName" HeaderText="User Name">
                                <HeaderStyle HorizontalAlign="Left" Width="230px" />
                                <ItemStyle HorizontalAlign="Left" />
                                <FilterTemplate>
                                    <telerik:RadComboBox RenderMode="Lightweight" ID="RadComboBoxUserName" AppendDataBoundItems="true"
                                        DataValueField="UserName"
                                        runat="server" OnClientSelectedIndexChanged="UserNameIndexChanged" Width="100%">
								<Items>
                                            <telerik:RadComboBoxItem Text="All" Value='' />
								</Items>
                                    </telerik:RadComboBox>
                                    <telerik:RadScriptBlock ID="RadScriptBlockUserName" runat="server">
                                        <script type="text/javascript">
                                            function UserNameIndexChanged(sender, args) {
                                                var masterTable = $find("<%= grid_ScheduledReports.ClientID %>").get_masterTableView();
											    masterTable.filter("UserName", args.get_item().get_text(), "EqualTo", true);
											}
                                        </script>
                                    </telerik:RadScriptBlock>
                                </FilterTemplate>
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Emails" HeaderText="Destination Emails" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>
                        </Columns>

                        <AlternatingItemStyle />

                        <CommandItemSettings ShowAddNewRecordButton="False" ShowExportToPdfButton="True" AddNewRecordImageUrl="~/images/AddRecord.gif" ExportToCsvImageUrl="~/images/ExportToCsv.gif" ExportToExcelImageUrl="~/images/ExportToExcel.gif" ExportToPdfImageUrl="~/images/ExportToPdf.gif" ExportToWordImageUrl="~/images/ExportToWord.gif" RefreshImageUrl="~/images/Refresh.gif" ShowExportToCsvButton="True" ShowExportToExcelButton="True" ShowExportToWordButton="True"></CommandItemSettings>


                        <GroupByExpressions>
                            <telerik:GridGroupByExpression>
                                <SelectFields>
                                    <telerik:GridGroupByField FieldName="Frequency" HeaderText="Frequency" SortOrder="Ascending" />

                                </SelectFields>
                                <GroupByFields>
                                    <telerik:GridGroupByField FieldName="Frequency" HeaderText="Frequency"></telerik:GridGroupByField>
                                </GroupByFields>
                            </telerik:GridGroupByExpression>
                        </GroupByExpressions>

                        <RowIndicatorColumn FilterImageUrl="~/images/Filter.gif" SortAscImageUrl="~/images/SortAsc.gif" SortDescImageUrl="~/images/SortDesc.gif">
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn CollapseImageUrl="~/images/SingleMinus.gif" ExpandImageUrl="~/images/SinglePlus.gif" FilterImageUrl="~/images/Filter.gif" SortAscImageUrl="~/images/SortAsc.gif" SortDescImageUrl="~/images/SortDesc.gif">
                        </ExpandCollapseColumn>

                        <EditFormSettings>
                            <EditColumn CancelImageUrl="Cancel.gif" InsertImageUrl="Update.gif" UpdateImageUrl="Update.gif" FilterImageUrl="~/images/Filter.gif" SortAscImageUrl="~/images/SortAsc.gif" SortDescImageUrl="~/images/SortDesc.gif">
                            </EditColumn>
                        </EditFormSettings>

                        <PagerStyle Visible="False"></PagerStyle>
                        <HeaderStyle Wrap="True" />
                    </MasterTableView>
                    <FilterItemStyle BorderStyle="None"></FilterItemStyle>

                    <PagerStyle Visible="False" FirstPageImageUrl="~/images/PagingFirst.gif" LastPageImageUrl="~/images/PagingLast.gif" NextPageImageUrl="~/images/PagingNext.gif" PrevPageImageUrl="~/images/PagingPrev.gif" />

                    <FilterMenu EnableEmbeddedSkins="False"></FilterMenu>

                    <HeaderContextMenu EnableEmbeddedSkins="False" RenderMode="Lightweight" />
                </telerik:RadGrid>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblError" CssClass="loginError" Visible="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-top: 10px;">Start Date
				<telerik:RadDatePicker ID="timepickStartDate" runat="server"></telerik:RadDatePicker>
                <asp:Button ID="runAllSelectedReports" runat="server" Text="Run Selected" OnClick="runAllSelectedReports_Click" />
            </td>
            <td style="padding-top: 10px;">
                <asp:Button ID="buttonDeleteAllSelected" runat="server" CssClass="menuPageText" Text="Delete Selected" OnClientClick="return confirmDelete()" OnClick="buttonDeleteAllSelected_Click" ImageUrl="~/Images/delete.png"></asp:Button>
            </td>
        </tr>
    </table>



</asp:Content>
