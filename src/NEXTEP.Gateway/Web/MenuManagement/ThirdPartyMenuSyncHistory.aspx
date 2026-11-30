<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ThirdPartyMenuSyncHistory.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ThirdPartyMenuSyncHistory"  Title="3rd Party Menu Sync History"  %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">

    <asp:UpdatePanel ID="updatepnlSyncHistory" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlSyncHistory" runat="server" Style="display: inline">
                <table style="width: 100%">
                    <tr class="editorTitle">
                        <td>
                            <asp:Label ID="lblSyncHIstoryTitle" Width="400" runat="server" Text="History" CssClass="editorTitleText" />
                        </td>
                    </tr>
                </table>
                <table width="100%" class="pageToolbar">
                    <tr>
                        <td style="height: 36px">
                            <asp:Label ID="lblHistoryLookup" runat="server" Text="Search:" CssClass="toolbarText" />&nbsp;
							<asp:Label ID="lblStartDate" runat="server" Text="Start Date:" CssClass="toolbarText" />&nbsp;
							<asp:TextBox ID="txtStartDate" runat="server" CssClass="dataText" Width="70px"></asp:TextBox>
                            <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
                            <ajaxToolkit:CalendarExtender ID="ceStartDate" runat="server" PopupButtonID="imgStartDate" TargetControlID="txtStartDate" />
                            <asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtStartDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" />
                            <asp:CompareValidator ID="validStartDate2" runat="server" ControlToValidate="txtStartDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate1" runat="server" TargetControlID="validStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate2" runat="server" TargetControlID="validStartDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                            <asp:Label ID="lblEndDate" runat="server" Text="End Date:" CssClass="toolbarText" />&nbsp;

							<asp:TextBox ID="txtEndDate" runat="server" CssClass="dataText" Width="70px"></asp:TextBox>
                            <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
                            <ajaxToolkit:CalendarExtender ID="ceEndDate" runat="server" PopupButtonID="imgEndDate" TargetControlID="txtEndDate" />
                            <asp:RequiredFieldValidator ID="validEndDate1" runat="server" ControlToValidate="txtEndDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" />
                            <asp:CompareValidator ID="validEndDate2" runat="server" ControlToValidate="txtEndDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date" />
                            <asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStartDate" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual" Type="Date">*</asp:CompareValidator>

                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate1" runat="server" TargetControlID="validEndDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate2" runat="server" TargetControlID="validEndDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate3" runat="server" TargetControlID="validEndDate3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />

                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"></asp:Button>

                            <asp:UpdateProgress ID="ThirdPartySyncProg" runat="server" AssociatedUpdatePanelID="updatepnlSyncHistory" class="progress">
                                <ProgressTemplate>
                                    <div style="text-align: center;">
                                        <img style="margin: auto;" src="../../Images/processingbar.gif" alt="" />
                                    </div>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </td>
                    </tr>
                </table>

                <telerik:RadGrid ID="grdSyncHistory" runat="server" OnNeedDataSource="grdSyncHistory_NeedDataSource" OnItemCommand="grdSyncHistory_ItemCommand" OnItemDataBound="grdSyncHistory_ItemDataBound"
                    PageSize="10" AllowMultiRowSelection="false" AllowPaging="true" AllowCustomPaging="false" VirtualItemCount="500"
                    PagerStyle-ShowPagerText="false">

                    <ClientSettings AllowRowsDragDrop="false" Selecting-AllowRowSelect="false">
                        <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="290px" />
                        <Selecting AllowRowSelect="false" EnableDragToSelectRows="false" />
                        <ClientEvents OnGridCreated="SetGridSize" />
                    </ClientSettings>

                    <ExportSettings IgnorePaging="true" OpenInNewWindow="true" FileName="Sync History">
                        <Pdf PageHeight="8.5in" PageWidth="11in" PageTitle="Sync History" DefaultFontFamily="'Roboto'" Title="Sync History"
                            PageBottomMargin=".25in" PageTopMargin=".25in" PageLeftMargin=".25in" PageRightMargin=".25in" />
                    </ExportSettings>

                    <MasterTableView AutoGenerateColumns="False" DataKeyNames="startDate" TableLayout="Fixed" ClientDataKeyNames="startDate"
                        NoMasterRecordsText="No History Found!" AllowSorting="true">
                        <Columns>

                            <telerik:GridHyperLinkColumn DataTextField="startDate" DataNavigateUrlFields="runId, startDate, source, userName" DataNavigateUrlFormatString="ThirdPartyMenuSyncDetails.aspx?runId={0}&startDate={1}&source={2}&userId={3}" HeaderText="Start" UniqueName="startDate">
                                <ItemStyle HorizontalAlign="Left" Width="15%"/>
                                <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            </telerik:GridHyperLinkColumn>

                            <telerik:GridBoundColumn DataField="runId" Display="false"></telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="finishDate" HeaderText="Finish" UniqueName="finishDate">
                                <HeaderStyle HorizontalAlign="Left" Width="15%" />
                                <ItemStyle HorizontalAlign="Left" Width="15%" />
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="source" HeaderText="Source" UniqueName="source">
                                <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="userName" HeaderText="User" UniqueName="userId">
                                <HeaderStyle HorizontalAlign="Left" Width="25%" />
                                <ItemStyle HorizontalAlign="Left" Width="25%" />
                            </telerik:GridBoundColumn>

                           <telerik:GridBoundColumn DataField="updateCount" HeaderText="Updates" UniqueName="updateCount">
                                <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="status" HeaderText="Status" UniqueName="status">
                                <HeaderStyle HorizontalAlign="Left" Width="25%" />
                                <ItemStyle HorizontalAlign="Left" Width="25%" />
                            </telerik:GridBoundColumn>

                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div class="col-md-12">
        <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" Width="80px" />
    </div>

</asp:Content>
