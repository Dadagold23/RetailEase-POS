<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.Reporting.Default" Title="Reports" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../AccountManagement/GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>
<%@ Register Src="~/WebControls/SchedulePicker.ascx" TagPrefix="uc1" TagName="SchedulePicker" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <style type="text/css">
        .RadComboBox_Metro .rcbInputCell .rcbInput, .RadComboBoxDropDown_Metro {
            font: 14px 'Roboto', Arial, Sans-Serif !important;
        }
    </style>
    <script type="text/javascript">
        function expandbaritem(sender, eventArgs) {
            var reportsearch = $find("<%=reportFinder.ClientID%>");
            var panelBar = $find("<%=pbar.ClientID%>");
            var selecteditemtext = reportsearch._text;
            var res = selecteditemtext.replace(";", "").toUpperCase();
            var items = panelBar.get_allItems();
            for (var i = 0; i < items.length; i++) {
                var textread = items[i].get_text();
                textread = textread.replace(";", "").toUpperCase();
                if (textread === res) {
                    var parentofitem = items[i].get_parent();
                    if (parentofitem) {
                        parentofitem.expand();
                        items[i].set_selected(true);
                        items[i]._click();
                    }
                    else {
                        items[i].expand();
                    }

                    break;
                }
            }

        }
    </script>
    <script>
        function HandleKeyPress(sender, eventArgs) {
            if (eventArgs.get_domEvent().keyCode == 13) {
                sender.raise_selectedIndexChanged();
            }
        }
    </script>
    <script type="text/javascript">
        document.onkeydown = function (e) {
            var active;
            if (document.activeElement !== $('#ctl00_cph_reportFinder_Input')[0]) {
                if (document.activeElement === null) {
                    active = document.getElementsByClassName('rpSelected')[0];
                    active.focus();
                } else {
                    active = document.activeElement;
                }

                var activeinupanel = document.getElementById('<%=upanel.ClientID%>').contains(active) === true;
                var isrpSelected = active.className.indexOf('rpSelected') > -1;
                var isrpLink = active.className.indexOf('rpLink') > -1;
                var isrpExpandable = active.className.indexOf('rpExpandable') > -1;
                var isrpExpanded = active.className.indexOf('rpExpanded') > -1;

                if (e.which === 13) {
                    if (isrpSelected || !activeinupanel) {
                        document.getElementById('<%=btnRunReport.ClientID%>').click();
                    } else if (isrpLink && activeinupanel) {
                        active.click();
                    }
                } else if (e.which === 38 || e.which === 40) {
                    if (!activeinupanel) {
                        e.preventDefault();
                        document.getElementsByClassName('rpSelected')[0].focus();
                    } else {
                        if (!isrpLink) {
                            document.getElementsByClassName('rpSelected')[0].focus();
                        }
                        else if (isrpExpandable && !isrpExpanded) {
                            active.click();
                        }
                    }
                }
            }
        };
    </script>

    <script type="text/javascript">
        function InIEvent() {

            var jsLbAvailableLocationsVal = $("#hdnAvailableLocationScrollPos").val();
            var jsLbSelectedLocationsVal = $("#hdnSelectedLocationScrollPos").val();
            var jsLbAvailableFieldsVal = $("#hdnAvailableFieldsScrollPos").val();
            var jsLbSelectedFieldsVal = $("#hdnSelectedFieldsScrollPos").val();

            var jsLbAvailableLocationsElem = document.getElementById('ctl00_cph_lbAvailableLocations');
            var jsLbSelectedLocationsElem = document.getElementById('ctl00_cph_lbSelectedLocations');
            var jsLbAvailableFieldsElem = document.getElementById('ctl00_cph_lbAvailableItemFields');
            var jsLbSelectedFieldsElem = document.getElementById('ctl00_cph_lbSelectedItemFields');

            if (jsLbAvailableLocationsElem != undefined && jsLbAvailableLocationsVal != undefined) { jsLbAvailableLocationsElem.scrollTop = jsLbAvailableLocationsVal };
            if (jsLbSelectedLocationsElem != undefined && jsLbSelectedLocationsVal != undefined) { jsLbSelectedLocationsElem.scrollTop = jsLbSelectedLocationsVal };
            if (jsLbAvailableFieldsElem != undefined && jsLbAvailableFieldsVal != undefined) { jsLbAvailableFieldsElem.scrollTop = jsLbAvailableFieldsVal };
            if (jsLbSelectedFieldsElem != undefined && jsLbSelectedFieldsVal != undefined) { jsLbSelectedFieldsElem.scrollTop = jsLbSelectedFieldsVal };
        }

        $(document).ready(InIEvent);
    </script>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
    </script>
    <script type="text/javascript">
        function checkRange(source, args) {
            var rangeBegin = document.getElementById("ctl00_cph_txtTransactionBegin");
            var rangeEnd = document.getElementById("ctl00_cph_txtTransactionEnd");

            if ((rangeBegin.value != "" && rangeEnd.value == "") || (rangeBegin.value == "" && rangeEnd.value != "")) {
                args.IsValid = false;
            }
            else {
                args.IsValid = true;
            }
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            captureScrollHeights = function () {
                var jsLbAvailableLocations = document.getElementById("ctl00_cph_lbAvailableLocations");
                if (jsLbAvailableLocations != undefined) { $("#hdnAvailableLocationScrollPos").val(jsLbAvailableLocations.scrollTop); }
                var jsLbSelectedLocations = document.getElementById("ctl00_cph_lbSelectedLocations");
                if (jsLbSelectedLocations != undefined) { $("#hdnSelectedLocationScrollPos").val(jsLbSelectedLocations.scrollTop); }
                var jsLbAvailableFields = document.getElementById("ctl00_cph_lbAvailableItemFields");
                if (jsLbAvailableFields != undefined) { $("#hdnAvailableFieldsScrollPos").val(jsLbAvailableFields.scrollTop); }
                var jsLbSelectedFields = document.getElementById("ctl00_cph_lbSelectedItemFields");
                if (jsLbSelectedFields != undefined) { $("#hdnSelectedFieldsScrollPos").val(jsLbSelectedFields.scrollTop); }
            }
        });

    </script>

    <script type="text/javascript" src="../../Scripts/InventoryClassPrompt.js"></script>

    <div class="clearfix" style="width: 100%">
        <div class="fl" style="width: 50%;">
            <asp:UpdatePanel runat="server" ID="upanel" UpdateMode="Always">
                <ContentTemplate>
                    <div>
                        <telerik:RadComboBox ID="reportFinder"
                            CssClass="dataText"
                            Skin="Metro"
                            runat="server"
                            Filter="Contains"
                            MarkFirstMatch="True"
                            OnClientSelectedIndexChanged="expandbaritem"
                            Width="100%"
                            Text="Quick Search"
                            Sort="Ascending"
                            OnClientKeyPressing="HandleKeyPress"
                            Font-Names="'Roboto', Arial, Sans-Serif">
                            <DefaultItem Text="Report Quick Search" Value="-1" />
                        </telerik:RadComboBox>
                    </div>
                    <telerik:RadPanelBar ID="pbar" Width="100%" CausesValidation="false" runat="server" ExpandMode="SingleExpandedItem"
                        OnItemClick="pbar_ItemClick" AllowCollapseAllItems="true" OnItemDataBound="pbar_ItemDataBound">
                    </telerik:RadPanelBar>
                </ContentTemplate>
            </asp:UpdatePanel>

            <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="upanel">
                <ProgressTemplate>
                    <div style="text-align: center;">
                        <img src="../../Images/processingbar.gif" alt="" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
        </div>
        <input type="hidden" id="hdnAvailableLocationScrollPos" />
        <input type="hidden" id="hdnSelectedLocationScrollPos" />
        <input type="hidden" id="hdnAvailableFieldsScrollPos" />
        <input type="hidden" id="hdnSelectedFieldsScrollPos" />
        <div class="fr" style="width: 50%;">
            <asp:UpdatePanel runat="server" ID="upnlReportParamaters" UpdateMode="Always">
                <ContentTemplate>

                    <asp:Panel ID="noReportPnl" runat="server" Visible="false">
                        <div class="editorContainer" style="padding: 0;">
                            <div class="editor">
                                <div class="editorTitle">
                                    <asp:Label ID="Label8" runat="server" Text="No Report Selected" CssClass="editorTitleText"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlReportParameters" runat="server" Visible="false">

                        <asp:Panel ID="pnlError" runat="server" Visible="false">
                            <asp:Label ID="lblError" runat="server" CssClass="pageLabel Red Medium" Text="An error has occurred." />
                        </asp:Panel>

                        <%--<asp:ValidationSummary ID="validationSummary" runat="server"  />--%>
                        <asp:Panel ID="pnlTabs" runat="server" Visible="false">
                            <asp:Button ID="btnParameters" runat="server" SkinID="tabButtonSkin" Width="125px"
                                CausesValidation="false" Text="Parameters" onmouseover="this.style.backgroundColor='DarkGray'; this.style.color='#FFFFFF'"
                                onmouseout="this.style.backgroundColor='#EDEDED'; this.style.color='#404040'" OnClick="btnParameters_Click" />

                            <asp:Button ID="btnScheduled" runat="server" SkinID="tabButtonSkin" Width="125px"
                                CausesValidation="false" Text="Scheduled" onmouseover="this.style.backgroundColor='DarkGray'; this.style.color='#FFFFFF'"
                                onmouseout="this.style.backgroundColor='#EDEDED'; this.style.color='#404040'" OnClick="btnScheduled_Click" />
                        </asp:Panel>

                        <asp:ObjectDataSource ID="EmployeeDataSource" runat="server" SelectMethod="GetEmployeesForLocation"
                            TypeName="NEXTEP.Gateway.Common.API.Employee" MaximumRowsParameterName="" StartRowIndexParameterName="">
                            <SelectParameters>
                                <asp:SessionParameter DbType="String" Name="companyId" SessionField="CompanyId" />
                                <asp:Parameter DbType="String" Name="locationIdentifier" />
                                <asp:Parameter DbType="Boolean" Name="includeInactive" DefaultValue="True" />
                                <asp:Parameter DbType="String" Name="searchString" />
                            </SelectParameters>
                        </asp:ObjectDataSource>

                        <div id="tbParams" runat="server" class="editorContainer">
                            <div class="editor">
                                <div class="editorTitle">
                                    <asp:Label ID="lblReportParameters" runat="server" Text="Report Parameters" CssClass="editorTitleText"></asp:Label>
                                </div>

                                <div class="editorbody">
                                    <table>
                                        <tr>
                                            <td>
                                    <div id="rowDateDefaults" runat="server" visible="false">
                                        <asp:Label ID="Label7" runat="server" CssClass="labelText" Text="Date Range:" Width="100px" />
                                        <asp:DropDownList ID="ddlDateRanges" runat="server" AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlDateRanges_SelectedIndexChanged">
                                            <asp:ListItem Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Today" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Yesterday" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="This Week" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Last Week" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="This Month" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="Last Month" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="This Quarter" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="Last Quarter" Value="7"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                            </td>
                                            <td>
                                                <div id="advancedDateSelector" runat="server">
                                                    <asp:Label ID="Label13" runat="server" CssClass="labelText" Text="Advanced Date Selection:" />
                                                    <asp:CheckBox ID="chkadvancedDates" runat="server" CssClass="labelText" OnCheckedChanged="chkadvancedDates_CheckedChanged" AutoPostBack="True" />
                                                </div>
                                            </td>
                                        </tr>
                                    </table>


                                    <div id="rowStartDate" runat="server">
                                        <asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Width="100px" Text="Start Date:" />
                                        <telerik:RadDatePicker runat="server" ID="txtStartDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>

                                        <asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtStartDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate1" runat="server" TargetControlID="validStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    </div>


                                    <div id="rowStartTime" runat="server">
                                        <asp:Label ID="lblStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="100px" />
                                        <asp:DropDownList ID="ddlStartTime" runat="server" CssClass="dataText" Height="24px" Width="115px">
                                        </asp:DropDownList>
                                    </div>

                                    <div id="rowStartMonth" runat="server">
                                        <asp:Label ID="lblStartMonth" runat="server" CssClass="labelText" Text="Start Month:" Width="100px" />
                                        <telerik:RadMonthYearPicker ID="rmypStartMonth" runat="server" Width="115px"></telerik:RadMonthYearPicker>
                                        <asp:RequiredFieldValidator ID="rmypStartMonthValidator1" runat="server" ControlToValidate="rmypStartMonth" Display="Dynamic" ErrorMessage="Please select a start month and year">*</asp:RequiredFieldValidator>
                                        <ajaxToolkit:ValidatorCalloutExtender ID="rmypStartMonthValidatorCalloutExtender1" runat="server" TargetControlID="rmypStartMonthValidator1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    </div>

                                    <div id="rowEndDate" runat="server">
                                        <asp:Label ID="lblEndDate" runat="server" CssClass="labelText" Text="End Date:" Width="100px" />
                                        <telerik:RadDatePicker runat="server" ID="txtEndDate" Width="115px" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>

                                        <asp:RequiredFieldValidator ID="validEndDate1" runat="server" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate1" runat="server" TargetControlID="validEndDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    </div>

                                    <div id="rowEndTime" runat="server">
                                        <asp:Label ID="lblEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="100px" />
                                        <asp:DropDownList ID="ddlEndTime" runat="server" CssClass="dataText"
                                            Height="24px" Width="115px">
                                        </asp:DropDownList>
                                        <asp:CustomValidator ID="cvdEndTime" runat="server" ErrorMessage="End Time should be later than Start Time."
                                            OnServerValidate="cvdEndTime_ServerValidate"></asp:CustomValidator>
                                    </div>

                                    <div id="rowEndMonth" runat="server">
                                        <asp:Label ID="lblEndMonth" runat="server" CssClass="labelText" Text="End Month:" Width="100px" />
                                        <telerik:RadMonthYearPicker ID="rmypEndMonth" runat="server" Width="115px"></telerik:RadMonthYearPicker>

                                        <asp:RequiredFieldValidator ID="rmypEndMonthValidator1" runat="server" ControlToValidate="rmypEndMonth" Display="Dynamic" ErrorMessage="Please select an end month and year">*</asp:RequiredFieldValidator>
                                        <ajaxToolkit:ValidatorCalloutExtender ID="rmypEndMonthValidatorCalloutExtender1" runat="server" TargetControlID="rmypEndMonthValidator1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    </div>

                                    <div id="rowPLUStart" runat="server">
                                        <asp:Label ID="lblStartPLU" runat="server" CssClass="labelText" Text="Start POSID:" Width="100px" />
                                        <asp:TextBox ID="txtStartPLU" runat="server" CssClass="dataText"></asp:TextBox>
                                    </div>

                                    <div id="rowPLUEnd" runat="server">
                                        <asp:Label ID="lblEndPLU" runat="server" CssClass="labelText" Text="End POSID:" Width="100px" />
                                        <asp:TextBox ID="txtEndPLU" runat="server" CssClass="dataText"></asp:TextBox>
                                    </div>

                                    <div id="rowCompany" runat="server">
                                        <asp:Label ID="lblCompany" runat="server" CssClass="labelText" Text="Company:" Width="100px" />
                                        <asp:DropDownList ID="ddlCompany" runat="server" CssClass="dataText" AutoPostBack="true" CausesValidation="false" />
                                    </div>

                                    <div id="rowLocation" runat="server">
                                        <asp:Label ID="lblLocation" runat="server" CssClass="labelText" Text="Location:" Width="100px" />

                                        <asp:DropDownList ID="ddlLocation" runat="server" CssClass="dataText" AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged" CausesValidation="false" />
                                    </div>

                                    <div id="rowCompare" runat="server">
                                        <asp:Label ID="lblCompare" runat="server" CssClass="labelText" Text="Comparison Range:" Width="100px" />
                                        <asp:DropDownList ID="ddlCmpDateRanges" runat="server" CssClass="dataText" AutoPostBack="true" OnSelectedIndexChanged="ddlCmpDateRanges_SelectedIndexChanged">
                                            <asp:ListItem Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Today" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Yesterday" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="This Week" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Last Week" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="This Month" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="Last Month" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="This Quarter" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="Last Quarter" Value="7"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div id="rowMinuteSelection" runat="server">
                                        <asp:Label ID="lblMinutestoShow" runat="server" CssClass="labelText" Text="Time Interval:" Width="100px" />
                                        <asp:DropDownList ID="ddlMinutestoShow" runat="server" CssClass="dataText" AutoPostBack="true" OnSelectedIndexChanged="ddlMinutestoShow_SelectedIndexChanged">
                                            <asp:ListItem runat="server" Text="15 Minutes" Value="15" />
                                            <asp:ListItem runat="server" Text="30 Minutes" Value="30" />
                                            <asp:ListItem runat="server" Text="60 Minutes" Value="60" Selected="True" />
                                        </asp:DropDownList>
                                    </div>
                                    <div id="rowCmpStartDate" runat="server">
                                        <asp:Label ID="lblCmpStartDate" runat="server" CssClass="labelText" Width="100px" Text="Start Date:" />
                                        <telerik:RadDatePicker runat="server" ID="txtCmpStartDate" Width="115px"></telerik:RadDatePicker>

                                        <asp:RequiredFieldValidator ID="validCmpStartDate1" runat="server" ControlToValidate="txtCmpStartDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCmpStartDate1" runat="server" TargetControlID="validCmpStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    </div>

                                    <div id="rowCmpEndDate" runat="server">
                                        <asp:Label ID="lblCmpEndDate" runat="server" CssClass="labelText" Text="End Date:" Width="100px" />
                                        <telerik:RadDatePicker runat="server" ID="txtCmpEndDate" Width="115px"></telerik:RadDatePicker>

                                        <asp:RequiredFieldValidator ID="validCmpEndDate1" runat="server" ControlToValidate="txtCmpEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCmpEndDate1" runat="server" TargetControlID="validCmpEndDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                        <br />
                                    </div>
                                    <div id="DateLooseSelection" runat="server" visible="false">
                                        <telerik:RadCalendar runat="server" AutoPostBack="true" ID="caladvancedDates" ShowColumnHeaders="true" ShowRowHeaders="true" EnableWeekends="True" EnableMonthYearFastNavigation="true" RangeSelectionMode="OnKeyHold" EnableViewSelector="True" FastNavigationSettings-EnableTodayButtonSelection="True" Skin="Windows7" Font-Names="'Roboto', Arial, Sans-Serif" MultiViewColumns="2" MultiViewRows="2" EnableRepeatableDaysOnClient="False"></telerik:RadCalendar>
                                        <br />
                                        <asp:Button runat="server" ID="btnclearLoose" OnClick="btnclearLoose_Click" Text="Clear" />
                                    </div>

                                    <div>
                                        <asp:Label ID="lblReconcileDates" runat="server" CssClass="labelText" Text="Reconcile Dates" Width="200px" />
                                    </div>
                                    <div id="divFromReconcileDate" runat="server">
                                        <asp:Label ID="lblFromReconcileDate" runat="server" CssClass="labelText" Text="From Date:" Width="100px" />
                                        <asp:DropDownList ID="ddlFromReconcileDate" runat="server" CssClass="dataText" AutoPostBack="true" OnSelectedIndexChanged="ddlFromReconcileDate_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div id="divToReconcileDate" runat="server">
                                        <asp:Label ID="lblToReconcileDate" runat="server" CssClass="labelText" Text="To Date:" Width="100px" />
                                        <asp:DropDownList ID="ddlToReconcileDate" runat="server" CssClass="dataText" AutoPostBack="true" OnSelectedIndexChanged="ddlToReconcileDate_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>

                                    <%--Locations control--%>
                                    <div id="rowLocations" runat="server" valign="top" class="clearfix rowLocations">
                                        <div class="fl">
                                            <asp:UpdatePanel ID="exportLocationsPanel" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Label ID="lblAvailableLocations" runat="server" Text="Available Locations" CssClass="labelText block"></asp:Label>
                                                    <asp:ListBox ID="lbAvailableLocations" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>

                                        <div class="fl buttonholder">
                                            <asp:Button ID="btnAddAll" runat="server" Text=">>" CssClass="block"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt"
                                                ForeColor="#284775" BackColor="#FFFBFF" BorderColor="#CCCCCC" Width="45px" OnClick="btnAddAll_Click" OnClientClick="captureScrollHeights();" />
                                            <asp:Button ID="btnAdd" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" Text=">" Width="45px" OnClick="btnAdd_Click" OnClientClick="captureScrollHeights();" />
                                            <asp:Button ID="btnRemove" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                                                BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" CssClass="block"
                                                Text="<" Width="45px" OnClick="btnRemove_Click" OnClientClick="captureScrollHeights();" />
                                            <asp:Button ID="btnRemoveAll" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" OnClick="btnRemoveAll_Click" Text="<<" Width="45px" OnClientClick="captureScrollHeights():" />
                                        </div>

                                        <div class="fl">
                                            <asp:Label ID="lblSelectedLocations" runat="server" CssClass="labelText block" Text="Selected Locations(Max 15)"></asp:Label>
                                            <asp:ListBox ID="lbSelectedLocations" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                        </div>
                                    </div>
                                    <%-- Multiple Guest Account Local Type Selection --%>
                                    <div id="rowMultiChargeableAccountTypes" runat="server" valign="top" class="clearfix rowLocations">
                                        <div class="fl">
                                            <asp:Label ID="lblAvailableAccounts" runat="server" Text="Available Accounts" CssClass="labelText block"></asp:Label>
                                            <asp:ListBox ID="listAvailableAccounts" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                        </div>

                                        <div class="fl buttonholder">
                                            <asp:Button ID="btnAddAllGALTypes" runat="server" Text=">>" CssClass="block"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt"
                                                ForeColor="#284775" BackColor="#FFFBFF" BorderColor="#CCCCCC" Width="45px" OnClick="btnAddAllGALType_Click" />
                                            <asp:Button ID="btnAddGALType" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" Text=">" Width="45px" OnClick="btnAddGALType_Click" />
                                            <asp:Button ID="btnRemoveGALType" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                                                BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" CssClass="block"
                                                Text="<" Width="45px" OnClick="btnRemoveGALType_Click" />
                                            <asp:Button ID="btnRemoveAllGALType" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" Text="<<" Width="45px" OnClick="btnRemoveAllGALType_Click" />
                                        </div>

                                        <div class="fl">
                                            <asp:Label ID="lblSelectedAccounts" runat="server" CssClass="labelText block" Text="Selected Accounts"></asp:Label>
                                            <asp:ListBox ID="listSelectedAccounts" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                        </div>
                                    </div>
                                    <%-- Item Export Fields --%>
                                    <div id="itemFields" runat="server" valign="top" class="clearfix rowLocations">
                                        <div class="fl">
                                            <asp:UpdatePanel ID="exportFieldsPanel" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Label ID="lblAvailableItemFields" runat="server" Text="Available Fields" CssClass="labelText block"></asp:Label>
                                                    <asp:ListBox ID="lbAvailableItemFields" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>

                                        <div class="fl buttonholder">
                                            <asp:Button ID="btnAddAllItemFields" runat="server" Text=">>" CssClass="block"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt"
                                                ForeColor="#284775" BackColor="#FFFBFF" BorderColor="#CCCCCC" Width="45px" OnClick="btnAddAllItemFields_Click" OnClientClick="captureScrollHeights();" />
                                            <asp:Button ID="btnAddItemFields" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" Text=">" Width="45px" OnClick="btnAddItemFields_Click" OnClientClick="captureScrollHeights();" />
                                            <asp:Button ID="btnRemoveItemFields" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                                                BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" CssClass="block"
                                                Text="<" Width="45px" OnClick="btnRemoveItemFields_Click" OnClientClick="captureScrollHeights();" />
                                            <asp:Button ID="btnRemoveAllItemFields" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" OnClick="btnRemoveAllItemFields_Click" Text="<<" Width="45px" OnClientClick="captureScrollHeights();" />
                                        </div>

                                        <div class="fl">
                                            <asp:Label ID="lblSelectedItemFields" runat="server" CssClass="labelText block" Text="Selected Fields"></asp:Label>
                                            <asp:ListBox ID="lbSelectedItemFields" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                        </div>
                                    </div>
                                    <%--Cattegory control--%>
                                    <div id="rowCategories" runat="server" valign="top" class="clearfix rowLocations">
                                        <div class="fl">
                                            <asp:Label ID="lblAvailableCategories" runat="server" Text="Available Categories" CssClass="labelText block"></asp:Label>
                                            <asp:ListBox ID="lbAvailableCategories" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                        </div>

                                        <div class="fl buttonholder">
                                            <asp:Button ID="btnAddAllC" runat="server" Text=">>" CssClass="block"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt"
                                                ForeColor="#284775" BackColor="#FFFBFF" BorderColor="#CCCCCC" Width="45px" OnClick="btnAddAllC_Click" />
                                            <asp:Button ID="btnAddC" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" Text=">" Width="45px" OnClick="btnAddC_Click" />
                                            <asp:Button ID="btnRemoveC" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                                                BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" CssClass="block"
                                                Text="<" Width="45px" OnClick="btnRemoveC_Click" />
                                            <asp:Button ID="btnRemoveAllC" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                ForeColor="#284775" Text="<<" Width="45px" OnClick="btnRemoveAllC_Click" />
                                        </div>

                                        <div class="fl">
                                            <asp:Label ID="lblSelectedCategories" runat="server" CssClass="labelText block" Text="Selected Categories"></asp:Label>
                                            <asp:ListBox ID="lbSelectedCategories" runat="server" Width="165px" Height="150px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                        </div>
                                    </div>
                                    <%--Cattegory control--%>
                                    <div id="rowEmployee" runat="server">
                                        <asp:Label ID="Label9" runat="server" CssClass="labelText" Text="Employee:" Width="120px" />
                                        <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="dataText" AutoPostBack="true" />

                                    </div>
                                    <div id="rowUnits" runat="server">
                                        <asp:Label ID="Label6" runat="server" CssClass="labelText" Text="Units:" Width="120px" />
                                        <asp:DropDownList ID="ddlUnits" runat="server" CssClass="dataText" Width="115px">
                                            <asp:ListItem Text="Sales ($)" Value="0" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Pounds" Value="1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div id="rowItemClass" runat="server">
                                        <uc1:ItemClassPrompt ID="icpItemClass" runat="server" TextColWidth="83"></uc1:ItemClassPrompt>
                                    </div>

                                    <div id="rowInventoryClass" runat="server">
                                        <asp:Label ID="Label10" runat="server" CssClass="labelText" Text="Inventory:" Width="120px" />
                                        <uc1:InventoryClassPrompt ID="icpInv" runat="server" TextColWidth="98"></uc1:InventoryClassPrompt>
                                    </div>

                                    <div id="rowFormat" runat="server">
                                        <asp:Label ID="lblFormats" runat="server" CssClass="labelText" Text="Format:" Width="120px" />
                                        <asp:DropDownList ID="ddlFormats" runat="server" CssClass="dataText" onchange="DisableDataLabels();" Width="115px" ViewStateMode="Enabled" />
                                    </div>

                                    <div id="rowDataLabels" runat="server">
                                        <asp:Label ID="lblDataLabels" runat="server" CssClass="labelText" Text="Data Labels:" Width="120px" />
                                        <asp:CheckBox ID="chkDataLabels" runat="server" CssClass="dataText" AutoPostBack="true" />
                                    </div>
                                    <div id="rowUseOptionalDateLabels" runat="server">
                                        <asp:Label ID="lblUseOptionalDateLabels" runat="server" CssClass="labelText" Text="Enable Date Filters:" Width="120px" />
                                        <asp:CheckBox ID="chkUseOptionalDate" runat="server" CssClass="dataText" AutoPostBack="true" OnCheckedChanged="chkUseOptionalDate_CheckedChanged" />
                                    </div>
                                    <div id="rowDetails" runat="server">
                                        <asp:Label ID="lblDetails" runat="server" CssClass="labelText" Text="Details:" Width="120px" />
                                        <asp:CheckBox ID="chkDetails" runat="server" CssClass="dataText" Checked="false" AutoPostBack="true" OnCheckedChanged="chkDetails_CheckedChanged" />
                                    </div>
                                     <div id="rowDetails3" runat="server">
                                        <asp:Label ID="lblDetails3" runat="server" CssClass="labelText" Text="Details:" Width="120px" />
                                        <asp:CheckBox ID="chkDetails3" runat="server" CssClass="dataText" Checked="false"  />
                                    </div>
                                    <div id="rowIncludeCancelledOrders" runat="server">
                                        <asp:Label ID="lblIncludeCancelledOrders" runat="server" CssClass="labelText" Text="Include Canceled Orders:" Width="120px" />
                                        <asp:CheckBox ID="chkIncludeCancelledOrders" runat="server" CssClass="dataText" Checked="false" AutoPostBack="true" />
                                    </div>

                                    <div id="rowOrderAmount" runat="server" visible="false">
                                        <asp:Label ID="lblOrderAmount" runat="server" CssClass="labelText" Text="Order Amount($):" Width="120px" />
                                        <asp:TextBox ID="txtOrderAmount" runat="server" CssClass="dataText" Width="115px" />

                                    </div>

                                    <div id="rowAccountType" runat="server">
                                        <asp:Label ID="Label4" runat="server" CssClass="labelText" Text="Account Type" Width="100px" />
                                        <uc1:GuestAccountTypePrompt runat="server" ID="atpSearch" DisplayText="" ShowLabel="false" ReadOnly="true" LoadEmptyRow="true" OnOnSelectedIndexChanged="atpSearch_OnSelectedIndexChanged" />
                                    </div>

                                    <div id="rowReasonCode" runat="server">
                                        <asp:Label ID="lblReasonCode" runat="server" CssClass="labelText" Text="Reason Code" Width="100px" />
                                        <asp:DropDownList ID="ddlReasonCode" runat="server" Width="180px" CssClass="dataText" 
                                            DataTextField="Code" DataValueField="GuestAccountLocalTypeLocationReasonCodeId" CausesValidation="false"/>
                                    </div>

                                    <div id="rowDetails2" runat="server">
                                        <asp:Label ID="lblDetails2" runat="server" CssClass="labelText" Text="Details:" Width="100px" />
                                        <asp:CheckBox ID="chkDetails2" runat="server" CssClass="labelText" />
                                    </div>

                                    <div id="rowSortBy" runat="server">
                                        <asp:Label ID="Label11" runat="server" CssClass="labelText" Text="Sort By:" Width="100px" />
                                        <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="dataText" onchange="DisableDataLabels();" Width="115px" OnSelectedIndexChanged="ddlSortBy_SelectedIndexChanged" />
                                    </div>

                                    <div id="rowOrigin" runat="server">
                                        <asp:Label CssClass="labelText" ID="lblDeviceDropDown" Text="Device" Width="100px" runat="server" />
                                        <asp:DropDownList runat="server" ID="DeviceDropDown" AppendDataBoundItems="false" CssClass="dataText">
                                        </asp:DropDownList>
                                    </div>

                                    <div id="rowPopulation" runat="server">
                                        <asp:Label ID="lblPopulation" runat="server" CssClass="labelText" Text="Population:" Width="100px" />
                                        <asp:TextBox ID="txtPopulation" runat="server" CssClass="dataText" Width="115px" />
                                        <asp:CustomValidator ID="cvPopulation" runat="server" OnServerValidate="cvPopulation_ServerValidate" ControlToValidate="txtPopulation" ErrorMessage="Population must be entered to run this report, and must be greater than 0."></asp:CustomValidator>
                                    </div>

                                    <div id="rowRegisterNumber" runat="server">
                                        <asp:Label ID="lblRegisterNumber" runat="server" CssClass="labelText" Text="Reg #:" Width="120px" />
                                        <asp:TextBox ID="txtRegisterNumber" runat="server" CssClass="dataText" Width="60px" MaxLength="3" />
                                        <asp:Label ID="lblRegisterNumberRules" runat="server" CssClass="labelText" Text="Numeric Only: 3 Character Limit" />
                                        <asp:RegularExpressionValidator ID="revRegisterNumber" ControlToValidate="txtRegisterNumber" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                    </div>

                                    <div id="rowTransactionRange" runat="server">
                                        <asp:Label ID="lblTransactionBegin" runat="server" CssClass="labelText" Text="Trans #:" Width="120px" />
                                        <asp:TextBox ID="txtTransactionBegin" runat="server" CssClass="dataText" Width="60px" />
                                        <asp:Label ID="lblTransactionEnd" runat="server" CssClass="labelText" Text="To" Style="min-width: 14px" />
                                        <asp:TextBox ID="txtTransactionEnd" runat="server" CssClass="dataText" Width="60px" />
                                        <asp:Label ID="lblTransactionRangeRules" runat="server" CssClass="labelText" Text="Numeric Only" />
                                        <asp:RegularExpressionValidator ID="revTransactionBegin" ControlToValidate="txtTransactionBegin" runat="server" ErrorMessage="Only Numbers are allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                        <asp:RegularExpressionValidator ID="revTransactionEnd" ControlToValidate="txtTransactionEnd" runat="server" ErrorMessage="Only Numbers are allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                        <asp:CustomValidator ID="cvTransactionRange" runat="server" ErrorMessage="Both range values must be entered"
                                            Display="Dynamic" ClientValidationFunction="checkRange" />
                                    </div>

                                    <div id="trRunReportButtonRow" runat="server">
                                        <asp:Button ID="btnRunReport" runat="server" CausesValidation="true" Text="Run Once" OnClick="btnRunReport_Click"></asp:Button>
                                        &nbsp;
										<asp:Button ID="btnShowSchedule" runat="server" Text="Schedule" OnClick="btnShowSchedule_Click"></asp:Button>
                                        &nbsp;
										<asp:Button ID="btnShowEmail" runat="server" Text="Email" OnClick="btnShowEmail_Click" />
                                    </div>

                                    <div id="tbSchedulingEmailAndFtp" runat="server">


                                        <div class="editorContainer" style="width: 100%">
                                            <div class="editorTitle">
                                                <asp:Label ID="Label2" runat="server" Text="Scheduling and Delivery Options" CssClass="editorTitleText" EnableViewState="False"></asp:Label>
                                            </div>


                                            <div id="trScheduleName" runat="server">
                                                <div>
                                                    <asp:Label ID="Label5" runat="server" Text="Report Schedule Name and Frequency:" CssClass="labelHeaderText"></asp:Label>
                                                </div>

                                                <asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Name:" />
                                                <asp:TextBox ID="txtName" runat="server" CssClass="dataText" MaxLength="128" Width="250px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="validname" runat="server" ControlToValidate="txtName" Display="Dynamic" ErrorMessage="Please enter a unique name for the schedule">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceValidName" TargetControlID="validName" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <asp:Label ID="lblUniqueError" runat="server" CssClass="labelText Red Medium" Text="Schedule name must be unique" Visible="false"/>
                                            </div>

                                            <div id="trScheduleFequency" runat="server">
                                                <uc1:SchedulePicker runat="server" ID="schedulePicker"
                                                    HideAdvanced="false"
                                                    AllowHoursEdit="true"
                                                    DefaultHourToRun="4" />

                                                <div>
                                                    <asp:Label ID="Label12" runat="server" Text="Report File Format and Delivery:" CssClass="labelHeaderText"></asp:Label>
                                                </div>
                                            </div>

                                            <div id="trFileType" runat="server">
                                                <asp:Label ID="lblFileType" runat="server" CssClass="labelText" Text="File Type:" />
                                                <asp:RadioButtonList ID="rblFileTypes" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Selected="True" Text='<img title="PDF" src="../../Images/file_pdf.png" alt="PDF" Height="25px" Width="25px"' Value="0"></asp:ListItem>
                                                    <asp:ListItem Text='<img title="Excel" src="../../Images/excel.png" alt="Excel" Height="25px" Width="25px"' Value="1"></asp:ListItem>
                                                    <asp:ListItem Text='<img title="Word" src="../../Images/word.png" alt="Word" Height="25px" Width="25px"' Value="3"></asp:ListItem>
                                                    <asp:ListItem Text='<img title="Tab" src="../../Images/txt.png" alt="Tab" Height="25px" Width="25px"' Value="5"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div id="trDeliveryMethod" runat="server">

                                                <asp:Label runat="server" ID="lblDeliveryMethod" CssClass="labelText" Text="Delivery Method:"></asp:Label>
                                                <asp:DropDownList runat="server" ID="ddlDeliveryMethod" AutoPostBack="True" repeatdirection="Horizontal" OnSelectedIndexChanged="ddlDeliveryMethod_SelectedIndexChanged">
                                                    <asp:ListItem Text="Email" Value="0" Selected="True"></asp:ListItem>
                                                    <asp:ListItem Text="FTP" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="SFTP" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div id="trEmails" runat="server">
                                                <asp:Label ID="Label3" runat="server" CssClass="labelText" Text="Email(s) - separate multiple emails with a comma:" />
                                                <asp:TextBox ID="txtEmails" MaxLength="1000" runat="server" CssClass="dataText" Width="380px" TextMode="MultiLine" Height="75px"></asp:TextBox>
                                                <asp:RegularExpressionValidator runat="server" ID="revEmails" ControlToValidate="txtEmails" Display="Dynamic" ValidationExpression="(([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)(\s*,\s*|\s*$))*" ErrorMessage="Please enter only valid emails separated by a comma">*</asp:RegularExpressionValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceRevEmails" TargetControlID="revEmails" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <asp:RequiredFieldValidator ID="reqEmails" runat="server" ControlToValidate="txtEmails" Display="Dynamic" ErrorMessage="Please enter one or more valid emails separated by a comma">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceReqEmails" TargetControlID="reqEmails" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                            </div>
                                            <div id="trFtp" runat="server">
                                                <asp:Label runat="server" ID="lblFtpAddress" CssClass="labelText" Text="FTP Address:"></asp:Label>
                                                <asp:TextBox runat="server" ID="tbFtpAddress" autocomplete="new-password" CssClass="dataText" Width="250px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="reqFtpAddress" runat="server" ControlToValidate="tbFtpAddress" Display="Dynamic" Enabled="False" ErrorMessage="Please enter a FTP Address">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceReqFtpAddress" TargetControlID="reqFtpAddress" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <br />
                                                <asp:Label runat="server" ID="lblFtpUsername" CssClass="labelText" Text="FTP Username:"></asp:Label>
                                                <asp:TextBox runat="server" ID="tbFtpUsername" CssClass="dataText" Width="250px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="reqFtpUsername" runat="server" ControlToValidate="tbFtpUsername" Display="Dynamic" Enabled="False" ErrorMessage="Please enter a FTP Username">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceReqFtpUsername" TargetControlID="reqFtpUsername" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <br />
                                                <asp:Label runat="server" ID="lblFtpPassword" CssClass="labelText" Text="FTP Password:"></asp:Label>
                                                <asp:TextBox runat="server" ID="tbFtpPassword" autocomplete="new-password" CssClass="dataText" Width="250px" TextMode="Password"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="reqFtpPassword" runat="server" ControlToValidate="tbFtpPassword" Display="Dynamic" Enabled="False" ErrorMessage="Please enter a FTP Password">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceReqFtpPassword" TargetControlID="reqFtpPassword" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <br />
                                                <asp:Label runat="server" ID="lblFtpProtocol" CssClass="labelText" Text="Is Secure?"></asp:Label>
                                                <asp:CheckBox runat="server" ID="cbIsSecureFtp" />
                                            </div>
                                            <div id="trSftp" runat="server">
                                                <asp:Label runat="server" ID="lblSftpAddress" CssClass="labelText" Text="SFTP Address:"></asp:Label>
                                                <asp:TextBox runat="server" ID="tbSftpAddress" autocomplete="new-password" CssClass="dataText" Width="250px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="reqSftpAddress" runat="server" ControlToValidate="tbSftpAddress" Display="Dynamic" Enabled="False" ErrorMessage="Please enter a SFTP Address">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceReqSftpAddress" TargetControlID="reqSftpAddress" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <br />
                                                <asp:Label runat="server" ID="lblSftpUsername" CssClass="labelText" Text="SFTP Username:"></asp:Label>
                                                <asp:TextBox runat="server" ID="tbSftpUsername" CssClass="dataText" Width="250px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="reqSftpUsername" runat="server" ControlToValidate="tbSftpUsername" Display="Dynamic" Enabled="False" ErrorMessage="Please enter a SFTP Username">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceReqSftpUsername" TargetControlID="reqSftpUsername" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <br />
                                                <asp:Label runat="server" ID="lblSftpPassword" CssClass="labelText" Text="SFTP Password:"></asp:Label>
                                                <asp:TextBox runat="server" ID="tbSftpPassword" autocomplete="new-password" CssClass="dataText" Width="250px" TextMode="Password"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="reqSftpPassword" runat="server" ControlToValidate="tbSftpPassword" Display="Dynamic" Enabled="False" ErrorMessage="Please enter a SFTP Password">*</asp:RequiredFieldValidator>
                                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceReqSftpPassword" TargetControlID="reqSftpPassword" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                                <br />
                                           </div>
                                        </div>
                                        <div>
                                            <asp:Button ID="btnScheduleReport" runat="server" Text="Schedule Report" OnClick="btnScheduleReport_Click"></asp:Button>
                                            &nbsp;
											<asp:Button ID="btnEmailReport" runat="server" Text="Email Report" OnClick="btnEmailReport_Click" OnClientClick="ShowLoading('Executing and Emailing Report...');" />
                                            <%--&nbsp;
											<asp:button runat="server" id="btnFtpReport" text="FTP" onclick="btnFtpReport_Click"/>--%>
											&nbsp;
											<asp:Button ID="btnCancelSchedule" runat="server" Text="Cancel" CausesValidation="False" OnClick="btnCancelSchedule_Click"></asp:Button>
                                        </div>
                                    </div>
                                </div>

                                <div class="reportDescr">
                                    <asp:Label ID="reportDescription" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div id="tbScheduled" runat="server" class="editorContainer">
                            <div class="editorTitle">
                                <asp:Label ID="lblScheduledTitle" runat="server" Text="Scheduled Reports" CssClass="editorTitleText"></asp:Label>
                            </div>

                            <asp:GridView AllowPaging="false" ID="dgScheduled" Width="100%" runat="server" EnableViewState="true" PageSize="1000" OnRowCommand="dgScheduled_RowCommand" OnRowDeleting="dgScheduled_RowDelete">
                                <RowStyle HorizontalAlign="Left" />
                                <AlternatingRowStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="left" />
                                <Columns>

                                    <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" CommandArgument='<%# Eval("Name").ToString() %>' runat="server" Text='<%# Eval("Name").ToString() %>' CommandName="EditReport"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="FrequencyText" HeaderText="Frequency" ItemStyle-Width="125" HeaderStyle-HorizontalAlign="Left" />

                                    <asp:TemplateField HeaderText="Delete" ItemStyle-Width="50" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="lnkDelete" CommandArgument='<%# Eval("Name").ToString() %>' OnClientClick="return confirm('Are you sure you want to delete this scheduled report?');" runat="server" ImageUrl="~/Images/delete.png" AlternateText="Delete" CommandName="Delete"></asp:ImageButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="dgScheduled" />
                </Triggers>
            </asp:UpdatePanel>

            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnlReportParamaters">
                <ProgressTemplate>
                    <div style="text-align: center;">
                        <img src="../../Images/processingbar.gif" alt="" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>

        </div>
    </div>
</asp:Content>
