<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ChargeableAccountTypeEditForm.ascx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.ChargeableAccountTypeEditForm" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>
<%@ Register Src="~/Web/AccountManagement/GuestAccountLocalTypeGroupPrompt.ascx" TagPrefix="uc1" TagName="GuestAccountLocalTypeGroupPrompt" %>
<script src="../../Scripts/knockout-3.1.0.js"></script>
<script type="text/javascript">
    $(document).ready(function () {
        var guestAccountLocalTypeTab = $("[id*=GuestAccountLocalTypeTab]").val();
        $('#guestAccountLocalTypeTabs a[href="#' + guestAccountLocalTypeTab + '"]').tab('show');

        // "Refresh" the visible tab if it's nested due to how bootstrap tabs work
        $(document).on('shown.bs.tab', '#guestAccountLocalTypeTabs a[data-toggle="tab"]', function (e) {
            var galtTabName = $(e.target).attr("href").replace("#", ""); // activated tab
            $("[id*=hdnGuestAccountLocalTypeTab]").val(galtTabName);

            switch (galtTabName) {
                case "GuestAccountLocalTypeRevenueCentersTab":
                    var gatlTabName = $("[id*=gatlTabName]").val();
                    $('#settingsTabs li.active').removeClass("active");
                    $('#settingsTabs a[href="#' + gatlTabName + '"]').tab('show');
                    break;
                case "GuestAccountLocalTypeSchedulesTab":
                    var gasTabName = $("[id*=gasTabName]").val();
                    $('#guestAccountLocalTypeScheduleTabs li.active').removeClass("active");
                    $('#guestAccountLocalTypeScheduleTabs a[href="#' + gasTabName + '"]').tab('show');
                    break;
            }
        })

        var guestAccountLocalTypeUsageId = $("[id*=ddlUsage]").val();

        if (guestAccountLocalTypeUsageId != 4) {
            var galtReasonCodesTabLink = $('#guestAccountLocalTypeTabs a[href="#GuestAccountLocalTypeRewardsTab"]');
            galtReasonCodesTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeRewardsTab").css("display", "");
        }

        var guestAccountLocalTypeId = $("[id*=hdnLocalTypeId]").val();
        if (guestAccountLocalTypeId) {
            var galtReasonCodesTabLink = $('#guestAccountLocalTypeTabs a[href="#GuestAccountLocalTypeReasonCodesTab"]');
            galtReasonCodesTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeReasonCodesTab").css("display", "");

            var galtRevenueCentersTabLink = $('#guestAccountLocalTypeTabs a[href="#GuestAccountLocalTypeRevenueCentersTab"]');
            galtRevenueCentersTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeRevenueCentersTab").css("display", "");

            var galtScheduleTabLink = $('#guestAccountLocalTypeTabs a[href="#GuestAccountLocalTypeSchedulesTab"]');
            galtScheduleTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeSchedulesTab").css("display", "");
        }
    });
</script>
<link href="//netdna.bootstrapcdn.com/font-awesome/4.0.3/css/font-awesome.css" rel="stylesheet">
<div class="editorContainer">
    <asp:HiddenField id="hdnLocalTypeId" runat="server" />
    <asp:HiddenField ID="hdnGuestAccountLocalTypeTab" runat="server" />
    <ul id="guestAccountLocalTypeTabs"  class="nav nav-tabs">
			    <li><a href="#GuestAccountLocalTypeDetailsTab" data-toggle="tab">Details</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeRewardsTab" data-toggle="tab">Rewards</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeReasonCodesTab" data-toggle="tab">Reason Codes</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeRevenueCentersTab" data-toggle="tab">Revenue Centers</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeSchedulesTab" data-toggle="tab">Schedules</a></li>
	</ul>
    <div id="tabPanels" style="min-height:200px; background-color:white;border: 1px solid #ddd; border-bottom-color: transparent; border-top-color:transparent;" class="tab-content clearfix">
		<div class="tab-pane" id="GuestAccountLocalTypeDetailsTab">
            <asp:Panel ID="pnlGuestAccountLocalTypeDetails" runat="server" CssClass="col-md-6" style="width:100%;">
            <table style="width:100%;">
                <thead>
                    <tr>
                        <td style="width:150px"></td>
                        <td></td>
                    </tr>
                </thead>
                <tr>
                    <td colspan="2">
                        <asp:Label CssClass="labelHeaderText" ID="Label6" runat="server" Text="Chargeable Account Type Details:" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label CssClass="labelText" ID="lblName" runat="server" Text="Name" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtName" runat="server" CssClass="dataText" MaxLength="128" Width="180px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtName" CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Name is Required." EnableClientScript="false"></asp:RequiredFieldValidator>
						<asp:RegularExpressionValidator ID="alphanumericNameValidator" runat="server" Display="Dynamic" EnableClientScript="false"
							ControlToValidate="txtName" ValidationExpression="[\w\-\s]+"
                            CssClass="labelText" Text="Alphanumeric format required" ErrorMessage="Name must be in alphanumeric format"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label CssClass="labelText" ID="Label1" runat="server" Text="Usage" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlUsage" runat="server" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlUsage_SelectedIndexChanged">
                            <asp:ListItem Text="Open" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Inclining Balance" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Declining Balance" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Rewards Only" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Voucher" Value="4"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label CssClass="labelText" ID="Label4" runat="server" Text="Payment Group" />
                    </td>
                    <td>
                        <uc1:GuestAccountLocalTypeGroupPrompt runat="server" id="groupPrompt"  DisplayText="" ShowLabel="false" ReadOnly="false" LoadEmptyRow="true"/>
                    </td>
                </tr>
                <tbody id="tbInclining" runat="server">
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" runat="server" Text="No Default Limit"></asp:Label>
                        </td>
                        <td>
                            <asp:CheckBox ID="NoDefaultLimitCheckbox" CssClass="no-default-limit-chkbx" OnClick="ShowHideDefaultLimitControls();" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="Label2" runat="server" Text="Default Balance Limit" />
                        </td>
                        <td>
                            <asp:Label CssClass="labelText no-default-limit-label" ID="NoDefaultLimitLabel" Text="No Limit" runat="server"></asp:Label>
                            <telerik:RadNumericTextBox ID="txtIncBalanceLimit" Skin=""
                                runat="server"
                                Type="Currency"
                                NumberFormat-DecimalDigits="2"
                                NumberFormat-KeepTrailingZerosOnFocus="false"
                                MaxLength="10"
                                MinValue="0"
                                CssClass="dataTextNumber default-limit-input" EnabledStyle-CssClass="dataTextNumber"
                                Width="180px"
                                 />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtIncBalanceLimit" CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Default Balance Limit is Required." EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="lblDailyTransactionLimit" runat="server" Text="Daily Transaction Limit" />
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtDailyTransactionLimit" Skin=""
                                runat="server"
                                Type="Number"
                                NumberFormat-DecimalDigits="0"
                                NumberFormat-KeepTrailingZerosOnFocus="false"
                                MaxLength="10"
                                MinValue="0"
                                MaxValue="99"
                                CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                                Width="180px"
                                 />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="Label8" runat="server" Text="Daily Balance Limit" />
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtIncDailyBalanceLimit" Skin=""
                                runat="server"
                                Type="Currency"
                                NumberFormat-DecimalDigits="2"
                                NumberFormat-KeepTrailingZerosOnFocus="false"
                                MaxLength="10"
                                MinValue="0"
                                CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                                Width="180px"
                                 />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtIncDailyBalanceLimit" CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Daily Balance Limit is Required." EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </tbody>

                <tr id="pnlRewards" runat="server">
                    <td colspan="2">
                        <asp:Label CssClass="labelText" ID="Label5" runat="server" Text="Accounts of this type can only be used for rewards accrual and redemption. Not for payment." />
                    </td>
                </tr>
                
                <tr id="pnlDeclining" runat="server">
                    <td>
                        <asp:Label CssClass="labelText" ID="Label3" runat="server" Text="Maximum Account Balance" />
                    </td>
                    <td>
                        <telerik:RadNumericTextBox ID="txtDecliningMax" Skin=""
                            runat="server"
                            Type="Currency"
                            NumberFormat-DecimalDigits="2"
                            NumberFormat-KeepTrailingZerosOnFocus="false"
                            MaxLength="10"
                            MinValue="0"
                            CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                            Width="180px" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtDecliningMax" CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="A Maximum value is Required." EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td><asp:Label CssClass="labelText" ID="Label11" runat="server" Text="Import Format" /></td>
                    <td><asp:DropDownList ID="ddlFileTypeImport" runat="server"></asp:DropDownList></td>
                </tr>
                <tr>
                    <td><asp:Label CssClass="labelText" ID="Label12" runat="server" Text="Export Format" /></td>
                    <td><asp:DropDownList ID="ddlFileTypeExport" runat="server"></asp:DropDownList></td>
                </tr>
                <tr>
                    <td><asp:Label CssClas="labelText" ID="lblArchiveAccount" runat="server" Text="Archive" /></td>
                    <td><asp:CheckBox ID="cbArchiveAccount" runat="server"/></td>
                </tr>
                <tr id="divAutoRefund" runat="server">
                    <td><asp:Label CssClas="labelText" ID="lblAutoRefunds" runat="server" Text="Automatically refund account on closure:" /></td>
                    <td>
                        <asp:CheckBox ID="cbAutoRefund" runat="server"/>
                        <i style="padding-left:5px !important; vertical-align:0% !important; font-size: 1.5em !important;" class="fa fa-question fa-lg" data-toggle="tooltip" title="Closure means: Account is opted-out or archived at 12AM EST."></i>
                    </td>
                </tr>

                <tr id="pnlAccountPrefix" runat="server">
                    <td>
                        <asp:Label CssClass="labelText" ID="lblAccountPrefix" runat="server" Text="Account Prefix" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtAccountPrefix" runat="server" CssClass="dataText" MaxLength="6" Width="180px"></asp:TextBox>
						<asp:RegularExpressionValidator ID="revAccountPrefixNumber" runat="server" Display="Dynamic" EnableClientScript="false"
							ControlToValidate="txtAccountPrefix" ValidationExpression="^[0-9]*$"
                            CssClass="labelText" Text="Must be a number" ErrorMessage="Account Prefix must be a number"></asp:RegularExpressionValidator>
                    </td>
                </tr>         
                <tbody id="tbDayparts" runat="server">
                    <tr>
                        <td colspan="2"><asp:Label CssClass="labelHeaderText" ID="lblDaypartsTbl" runat="server" Text="Daily Active Period:"/></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label runat="server" Text="Accounts can be used:" CssClass="toolbarText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label runat="server" Text="From:" CssClass="toolbarText"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTimePicker ID="ActiveFromTime" runat="server" TimeView-StartTime="00:00" TimeView-EndTime="23:59" TimeView-Interval="00:15:00" TimeView-Columns="8" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label runat="server" Text="To:" CssClass="toolbarText"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTimePicker ID="ActiveToTime" runat="server" TimeView-StartTime="00:00" TimeView-EndTime="23:59" TimeView-Interval="00:15:00" TimeView-Columns="8" />
                        </td>
                    </tr>
                </tbody>
                <tbody id="tbLinkedAccountTypes" runat="server">
                    <tr>
                        <td colspan="2"><asp:Label CssClass="labelHeaderText" ID="Label17" runat="server" Text="Linked Secondary Account Types:" /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSecondaryAccount" runat="server" CssClass="toolbarText" Text="Secondary Account:" />
                        </td>
                        <td>
                            <uc1:GuestAccountTypePrompt runat="server" ID="atpSearch" DisplayText="Chargeable Account Type:" ShowLabel="false" ReadOnly="true" LoadEmptyRow="true"/>
                            <div>
                                <asp:Label ID="lblLinkedAcctError" CssClass="" runat="server" Width="180px" Text="can't have duplicate account types" Visible="False" ForeColor="Red"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"><asp:Button runat="server" ID="btnAddSecondaryAccount" Text="Add Secondary Account" OnClick="btnAddSecondaryAccountType_Click"/></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <telerik:RadGrid ID="rgLinkedSecondaryAccountTypes" runat="server" Width="100%" AutoGenerateColumns="True" Skin="NEXTEP" PageSize="15" GridLines="Horizontal" AllowPaging="True" 
                                OnNeedDataSource="rgLinkedSecondaryAccountTypes_NeedDataSource"
                                OnItemCommand="rgLinkedSecondaryAccountTypes_ItemCommand"
                                OnPreRender="rgLinkedSecondaryAccountTypes_PreRender">
                                <MasterTableView ShowHeadersWhenNoRecords="true" DataKeyNames="LocalTypeId">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="GuestAccountLocalTypeSecondaryId" ReadOnly="true" Visible="false" />
                                        <telerik:GridTemplateColumn UniqueName="GuestAccountLocalTypeSecondaryAccountType" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecondaryId" runat="server" Text='<%# Eval("LocalTypeId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="updateColumn">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnArchiveLinkedSecondaryType" runat="server" CommandName="ArchiveSecondaryAcctType" CommandArgument='<%# Eval("LocalTypeId")%>' CausesValidation="false" ForeColor="#1B3E91" ToolTip="Save" ImageUrl="~/Images/Delete.png" AlternateText="Save"></asp:ImageButton>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Account Name" UniqueName="secondaryNameColumn" AllowFiltering="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecondaryAccountTypeName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                    <NoRecordsTemplate>
                                        <div>No Records Found</div> 
                                    </NoRecordsTemplate>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </tbody>
                <tbody id="tbOptInOut" runat="server">
                    <tr>
                        <td>
                            <asp:Label CssClass="labelHeaderText" ID="lblOptInOut" runat="server" Text="Require Guest Opt-In:"/>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkOptInOut" runat="server"/>
                        </td>
                    </tr>
                </tbody>
            </table>   
            </asp:Panel>
        </div>
        <div class="tab-pane" id="GuestAccountLocalTypeRewardsTab" style="display:none;">            
            <asp:Panel ID="pnlGuestAccountLocalTypeRewards" runat="server" CssClass="col-md-6" style="width:100%;">
            <table id="secondTable" style="width:100%">
                <thead>
                    <tr>
                        <td style="width:150px;" ></td>
                        <td></td>
                    </tr>
                </thead>
                <tr>
                    <td>
                        <asp:Label CssClass="labelHeaderText" ID="lblRewardProgramDetails" runat="server" Text="Reward Program Details:" />
                    </td>
                    <td></td>
                </tr>
                <tr id="pnlChooseRewards" runat="server">
                    <td>
                        <asp:Label CssClass="labelText" ID="Label7" runat="server" Text="Rewards Program" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlRewardsProgram" runat="server" OnSelectedIndexChanged="ddlRewardsProgram_SelectedIndexChanged" AutoPostBack="true">

                        </asp:DropDownList>
                    </td>
                </tr>
                <tbody id="tbSignOnBonus" runat="server">
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="SignOnBonusLabel" runat="server" Text="Sign on Bonus"/>
                        </td>
                        <td>
                            <asp:TextBox type="number" min="0" oninput="this.value = Math.abs(this.value)" ID="SignOnBonusInput" runat="server" Width="180px" CssClass="bottomAlign" />
                        </td>
                    </tr>
                </tbody>
                <tbody id="tbDemo" runat="server" >
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="Label13" runat="server" Text="-Demo Settings" />
                        </td>
                        <td>
                            no settings for demo...yet
                        </td>
                    </tr>
                </tbody>

                <tbody id="tbPointsToCash" runat="server"  style="padding:5px;">
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="Label14" runat="server" Text="-Points Per Dollar Spent" />
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtPoints_PerDollar" Skin=""
                                runat="server"
                                Type="Number"
                                NumberFormat-DecimalDigits="2"
                                NumberFormat-KeepTrailingZerosOnFocus="false"
                                MaxLength="10"
                                MinValue="0"
                                MaxValue="10000"
                                CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                                Width="180px"
                                 />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="Label15" runat="server" Text="-Points to Dollars" />
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtPoints_DollarPerPoints" Skin=""
                                runat="server"
                                Type="Number"
                                NumberFormat-DecimalDigits="0"
                                NumberFormat-KeepTrailingZerosOnFocus="false"
                                MaxLength="10"
                                MinValue="0"
                                MaxValue="10000"
                                CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                                Width="180px"
                                 />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label CssClass="labelText" ID="Label16" runat="server" Text="-Minimum Redemption" />
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtPoints_MinimumRedeption" Skin=""
                                runat="server"
                                Type="Currency"
                                NumberFormat-DecimalDigits="2"
                                NumberFormat-KeepTrailingZerosOnFocus="false"
                                MaxLength="10"
                                MinValue="0"
                                CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                                Width="180px"
                                 />
                        </td>
                    </tr>
                </tbody>

                <tbody id="tbConfigurableAccrualItemRedemption" runat="server"  style="padding:5px;">
                    <tr style="display:none;">
                        <td>
                            <asp:TextBox ID="hdnConfigurableAccrualItemJson" runat="server" CssClass="hdnExxon"></asp:TextBox>
                            <asp:TextBox ID="hdnConfigurableAccrualItemLocations" runat="server" CssClass="hdnExxonLocations"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table style="width:100%;" class="table-striped table-bordered table-hover">
			                    <thead>
				                    <tr>
					                    <th></th>
					                    <th>Type</th>
					                    <th>Title</th>
					                    <th>RewardsID</th>
					                    <th>Multiplier</th>
					                    <th>Included/Excluded</th>
					                    <th>Points</th>
					                    <th></th>
				                    </tr>
			                    </thead>
			                    <tbody data-bind="foreach: settings">
				                    <tr>
					                    <td><input type="button" value="Edit" data-bind="click: $parent.selectSetting" /></td>
					                    <td><span data-bind="text: typeDisplay" ></span></td>
					                    <td><span data-bind="text: title" ></span></td>
					                    <td><span data-bind="text: id, visible: showID" ></span></td>
					                    <td><span data-bind="text: pointsMultiplier, visible: showMultiplier" ></span></td>
					                    <td><span data-bind="text: includeExcludeDisplay" ></span></td>
					                    <td><span data-bind="text: redeemPoints" ></span></td>
					                    <td><input type="button" value="Delete" data-bind="click: $parent.deleteSetting" /></td>
				                    </tr>
			                    </tbody>
			                    <tfoot>
                                    <tr>
				                        <th colspan="8">
					                        <input type="button" data-bind="click: addSetting" value="Add Setting" />
				                        </th>
                                    </tr>
			                    </tfoot>
		                    </table>
		                    <br />
		                    <div data-bind="with: selectedSetting">
			                    <table>
				                    <tr>
					                    <td style="width: 150px;">Type</td><td><select data-bind="options: settingTypes, value: type, optionsText: 'name', optionsValue:$data"></select></td>
				                    </tr>
				                    <tr data-bind="visible: showID">
					                    <td>ID</td>
                                        <td><input data-bind="value: id, enable: idEnabled" />
                                            <i class="fa fa-question fa-lg" data-toggle="tooltip" title="Allows Multiplier to be applied based on Item Attribute Name or Value" data-bind="visible: idEnabled" ></i>
                                        </td>
				                    </tr>
				                    <tr data-bind="visible: showPointsAndDollars">
					                    <td>Points</td><td><input data-bind="value: points" /></td>
				                    </tr>
				                    <tr data-bind="visible: showPointsAndDollars">
					                    <td>Dollars</td><td><input data-bind="value: dollars" /></td>
				                    </tr>
				                    <tr data-bind="visible: showMultiplier">
					                    <td>Multiplier</td><td><input data-bind="value: pointsMultiplier" /></td>
				                    </tr>
				                    <tr data-bind="visible: showRedeemPoints">
					                    <td>Redeem Points</td><td><input data-bind="value: redeemPoints" /></td>
				                    </tr>
				                    <tr>
					                    <td>Title</td><td><input data-bind="value: title" /></td>
				                    </tr>
				                    <tr data-bind="visible: showHourData">
					                    <td>Begin Hour</td><td><input data-bind="value: beginHour" /></td>
				                    </tr>
				                    <tr data-bind="visible: showHourData">
					                    <td>End Hour</td><td><input data-bind="value: endHour" /></td>
				                    </tr>
				                    <tr data-bind="visible: showLocationTypes">
					                    <td>Location Type</td>
					                    <td><select data-bind="options: locationTypes, value: locationType, optionsText: 'name', optionsValue:$data"></select></td>
				                    </tr>
				                    <tr data-bind="visible: showLocations">
					                    <td>Locations</td>
					                    <td><select multiple data-bind="options: selectableLocations, selectedOptions: locationsIncludedExcluded"></select></td>
				                    </tr>
			                    </table>
                            </div>
                            <asp:TextBox ID="txtSettingsJSON" runat="server" data-bind="value: settingsJson" style="display:none;"></asp:TextBox> 
                            <script src="js/ConfigurableAccrualItemRedemptionRewardsSettings.js"></script>
                        </td>
                    </tr>
                </tbody>
            
                <tbody id="tbConfigurableAccrualCashRedemption" runat="server"  style="padding:5px;">
                    <tr style="display:none;">
                        <td>
                            <asp:TextBox ID="hdnConfigurableAccrualCashJson" runat="server" CssClass="hdnExxon"></asp:TextBox>
                            <asp:TextBox ID="hdnConfigurableAccrualCashLocations" runat="server" CssClass="hdnExxonLocations"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table style="width:100%;" class="table-striped table-bordered table-hover">
			                    <thead>
				                    <tr>
					                    <th></th>
					                    <th>Type</th>
					                    <th>Title</th>
                                        <th>Points</th>
                                        <th>Dollars</th>
					                    <th>RewardsID</th>
					                    <th>Multiplier</th>
					                    <th>Included/Excluded</th>
					                    <th>Min Redeem Dollars</th>
					                    <th></th>
				                    </tr>
			                    </thead>
			                    <tbody data-bind="foreach: settings">
				                    <tr>
					                    <td><input type="button" value="Edit" data-bind="click: $parent.selectSetting" /></td>
					                    <td><span data-bind="text: typeDisplay" ></span></td>
					                    <td><span data-bind="text: title" ></span></td>
                                        <td><span data-bind="text: points, visible: showPointsAndDollars"></span></td>
                                        <td><span data-bind="text: dollars, visible: showPointsAndDollars"></span></td>
					                    <td><span data-bind="text: id, visible: showID" ></span></td>
					                    <td><span data-bind="text: pointsMultiplier, visible: showMultiplier" ></span></td>
					                    <td><span data-bind="text: includeExcludeDisplay" ></span></td>
					                    <td><span data-bind="text: minRedeemDollars, visible: showMinRedeemDollars" ></span></td>
					                    <td><input type="button" value="Delete" data-bind="click: $parent.deleteSetting" /></td>
				                    </tr>
			                    </tbody>
			                    <tfoot>
                                    <tr>
				                        <th colspan="10">
					                        <input type="button" data-bind="click: addSetting" value="Add Setting" />
				                        </th>
                                    </tr>
			                    </tfoot>
		                    </table>
		                    <br />
		                    <div data-bind="with: selectedSetting">
			                    <table>
				                    <tr>
					                    <td style="width: 150px;">Type</td><td><select data-bind="options: settingTypes, value: type, optionsText: 'name', optionsValue:$data"></select></td>
				                    </tr>
				                    <tr data-bind="visible: showID">
					                    <td>ID</td>
                                        <td><input data-bind="value: id, enable: idEnabled" />
                                            <i class="fa fa-question fa-lg" data-toggle="tooltip" title="Allows Multiplier to be applied based on Item Attribute Name or Value" data-bind="visible: idEnabled" ></i>
                                        </td>
				                    </tr>
				                    <tr data-bind="visible: showPointsAndDollars">
					                    <td>Points</td><td><input data-bind="value: points" /></td>
				                    </tr>
				                    <tr data-bind="visible: showPointsAndDollars">
					                    <td>Dollars</td><td><input data-bind="value: dollars" /></td>
				                    </tr>
				                    <tr data-bind="visible: showMultiplier">
					                    <td>Multiplier</td><td><input data-bind="value: pointsMultiplier" /></td>
				                    </tr>
				                    <tr data-bind="visible: showMinRedeemDollars">
					                    <td>Min Redeem Dollars</td><td><input data-bind="value: minRedeemDollars" /></td>
				                    </tr>
				                    <tr>
					                    <td>Title</td><td><input data-bind="value: title" /></td>
				                    </tr>
				                    <tr data-bind="visible: showHourData">
					                    <td>Begin Hour</td><td><input data-bind="value: beginHour" /></td>
				                    </tr>
				                    <tr data-bind="visible: showHourData">
					                    <td>End Hour</td><td><input data-bind="value: endHour" /></td>
				                    </tr>
				                    <tr data-bind="visible: showLocationTypes">
					                    <td>Location Type</td>
					                    <td><select data-bind="options: locationTypes, value: locationType, optionsText: 'name', optionsValue:$data"></select></td>
				                    </tr>
				                    <tr data-bind="visible: showLocations">
					                    <td>Locations</td>
					                    <td><select multiple data-bind="options: selectableLocations, selectedOptions: locationsIncludedExcluded"></select></td>
				                    </tr>
			                    </table>
                            </div>
                            <asp:TextBox ID="txtCashJsonSettings" runat="server" data-bind="value: settingsJson" style="display:none;"></asp:TextBox> 
                            <script src="js/ConfigurableAccrualCashRedemptionRewardsSettings.js"></script>
                        </td>
                    </tr>
                </tbody>

                <tbody id="tbSuperConfigurableRewards" runat="server"  style="padding:5px;">
                    <tr style="display:none;">
                        <td>
                            <asp:TextBox ID="hdnSuperRewardsJson" runat="server" CssClass="hdnExxon"></asp:TextBox>
                            <asp:TextBox ID="hdnSuperRewardsLocations" runat="server" CssClass="hdnExxonLocations"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table style="width:100%;" class="table-striped table-bordered table-hover">
			                    <thead>
				                    <tr>
                                        <th></th>
					                    <th>Type</th>
					                    <th>Title</th>
                                        <th>Points</th>
                                        <th>Dollars</th>
					                    <th>RewardsID</th>
					                    <th>Multiplier</th>
                                        <th>Quantity</th>
					                    <th>Included/Excluded</th>
					                    <th>Min Redeem Dollars</th>
					                    <th></th>
				                    </tr>
			                    </thead>
			                    <tbody data-bind="foreach: settings">
				                    <tr>
					                    <td><input type="button" value="Edit" data-bind="click: $parent.selectSetting" /></td>
					                    <td><span data-bind="text: typeDisplay" ></span></td>
					                    <td><span data-bind="text: title" ></span></td>
                                        <td><span data-bind="text: points, visible: showPoints"></span></td>
                                        <td><span data-bind="text: dollars, visible: showDollars"></span></td>
					                    <td><span data-bind="text: id, visible: showID" ></span></td>
					                    <td><span data-bind="text: pointsMultiplier, visible: showMultiplier" ></span></td>
                                        <td><span data-bind="text: multiPurchaseQuantity" ></span></td>
					                    <td><span data-bind="text: includeExcludeDisplay" ></span></td>
					                    <td><span data-bind="text: minRedeemDollars, visible: showMinRedeemDollars" ></span></td>
					                    <td><input type="button" value="Delete" data-bind="click: $parent.deleteSetting" /></td>
				                    </tr>
			                    </tbody>
			                    <tfoot>
                                    <tr>
				                        <th colspan="11">
					                        <input type="button" data-bind="click: addSetting" value="Add Setting" />
				                        </th>
                                    </tr>
			                    </tfoot>
		                    </table>
		                    <br />
		                    <div data-bind="with: selectedSetting">
			                    <table>
				                    <tr>
					                    <td style="width: 150px;">Type</td><td><select data-bind="options: settingTypes, value: type, optionsText: 'name', optionsValue:$data"></select></td>
				                    </tr>
				                    <tr data-bind="visible: showID">
					                    <td>ID</td>
                                        <td><input data-bind="value: id, enable: idEnabled" />
                                            <i class="fa fa-question fa-lg" data-toggle="tooltip" title="Allows Multiplier/Points to be applied based on Item Attribute Name or Value" data-bind="visible: idEnabled" ></i>
                                        </td>
				                    </tr>
				                    <tr data-bind="visible: showPoints">
					                    <td>Points</td><td><input data-bind="value: points" /></td>
				                    </tr>
				                    <tr data-bind="visible: showDollars">
					                    <td>Dollars</td><td><input data-bind="value: dollars" /></td>
				                    </tr>
				                    <tr data-bind="visible: showMultiplier">
					                    <td>Multiplier</td><td><input data-bind="value: pointsMultiplier" /></td>
				                    </tr>
				                    <tr data-bind="visible: showMinRedeemDollars">
					                    <td>Min Redeem Dollars</td><td><input data-bind="value: minRedeemDollars" /></td>
				                    </tr>
                                    <tr data-bind="visible: showRedeemPoints">
					                    <td>Redeem Points</td><td><input data-bind="value: redeemPoints" /></td>
				                    </tr>
				                    <tr>
					                    <td>Title</td><td><input data-bind="value: title" /></td>
				                    </tr>
				                    <tr data-bind="visible: showHourData">
					                    <td>Begin Hour</td><td><input data-bind="value: beginHour" /></td>
				                    </tr>
				                    <tr data-bind="visible: showHourData">
					                    <td>End Hour</td><td><input data-bind="value: endHour" /></td>
				                    </tr>
                                    <tr data-bind="visible: showMultiPurchaseQuantity">
					                    <td>Quantity</td><td><input data-bind="value: multiPurchaseQuantity" /></td>
				                    </tr>
                                    <tr data-bind="visible: showMultiPurchaseStartDate">
					                    <td>Start Date</td><td><input type="date" data-bind="value: multiPurchaseStartDate" />
                                            <i class="fa fa-question fa-lg" data-toggle="tooltip" title="Purchase quantity balances are unique by start date." data-bind="visible: showMultiPurchaseStartDate" ></i>
                                        </td>
				                    </tr>
                                    <tr data-bind="visible: showExcludeFromPoints">
					                    <td>Accumulate Points</td>
                                        <td><select data-bind="value: excludeFromPoints">
                                                <option value="0">Include</option>
                                                <option value="1">Exclude</option>
                                            </select>
                                            <i class="fa fa-question fa-lg" data-toggle="tooltip" title="Includes/Excludes specified ID from accumulating 'Points Earned' rewards points" data-bind="visible: showExcludeFromPoints" ></i>
                                        </td>
				                    </tr>
				                    <tr data-bind="visible: showLocationTypes">
					                    <td>Location Type</td>
					                    <td><select data-bind="options: locationTypes, value: locationType, optionsText: 'name', optionsValue:$data"></select></td>
				                    </tr>
				                    <tr data-bind="visible: showLocations">
					                    <td>Locations</td>
					                    <td><select multiple data-bind="options: selectableLocations, selectedOptions: locationsIncludedExcluded"></select></td>
				                    </tr>
			                    </table>
                            </div>
                            <asp:TextBox ID="txtSuperJsonSettings" runat="server" data-bind="value: settingsJson" style="display:none;"></asp:TextBox> 
                            <script src="js/ConfigurableAccrualSuperRewardsSettings.js"></script>
                        </td>
                    </tr>
                </tbody>

            </table>
            </asp:Panel>
        </div>
        <div class="tab-pane" id="GuestAccountLocalTypeReasonCodesTab" style="display:none;">
            <asp:Panel ID="pnlGuestAccountLocalTypeReasonCodes" runat="server" CssClass="col-md-6" style="width:100%;">
              <div class="row">
                <asp:ValidationSummary ID="vsAddMedia" runat="server" CssClass="labelText Red validationReasonCode" DisplayMode="SingleParagraph" ValidationGroup="reasoncode" />
              </div>
              <table id="tblReasonCode">
                <thead>
                    <tr>
                        <td style="width:80px;" ></td>
                        <td></td>
                    </tr>
                </thead>
                <tr>
                    <td colspan="2">
                            <asp:Panel runat="server" ID="pnlResults"  Visible="false" CssClass="editor">
                            <table class="editorContainer" style="width:100%; text-align:left " >
                                <tr>
                                    <td>
                                        <div>
                                            <asp:Label runat="server" ID="lblImportProgress" Text="" CssClass="labelText" />
                                        </div>
                                        <div>
                                            <asp:Label runat="server" ID="lblImportDuplicated" Text="" CssClass="labelText Red" />
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td><asp:Label runat="server" ID="lblImportErrors" Text="" CssClass="labelText Red" /></td>
                                </tr>
                                <tr>
                                    <td style="text-align:left ">
                                        <div style="OVERFLOW:auto; WIDTH:auto; HEIGHT:200px;">
                                            <asp:BulletedList ID="blImportErrors" runat="server" CssClass="labelText Red">
                                            </asp:BulletedList>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align:right "><asp:Button ID="btnContinue" runat="server" CausesValidation="false"  Text="OK" OnClick="btnContinue_Click" Width="60px" /></td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td colspan="2"><asp:Label CssClass="labelHeaderText" ID="lbReasonCode" runat="server" Text="Reason Codes:" /></td>
                </tr>
                <tbody id="tbodyReasonCode" runat="server">
                    <tr>
                    <td>
                        <asp:Label CssClass="" runat="server" Text="Code:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtRCCode" runat="server" CssClass="bottomAlign textBox" MaxLength="50"></asp:TextBox>
                        <asp:Label ID="lblRCCodeError" CssClass="" runat="server" Width="180px" Text="can't have duplicate code" Visible="False" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label CssClass="" Text="Description:" runat="server" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtTextRC" runat="server" CssClass="bottomAlign textBox" MaxLength="256"></asp:TextBox>
                    </td>
                </tr>
                   <tr style="height: 5px">
                        <td colspan="2"></td>
                    </tr>
                   <tr>
                        <td colspan="2">
                            <asp:Button runat="server" ID="btnAddReasonCode" ValidationGroup="reasoncode" Text="Add Reason Code" OnClick="btnAddGuestAccountLocalTypeReasonCode_Click"/>
                            <asp:Button runat="server" ID="btnImportReasonCode" Text="Import Reason Code" OnClick="btnImportReasonCode_Click"/>
                       </td>
                    </tr>
                </tbody>
                <tbody id="tbodyImportReasonCode"  runat="server" Visible="false">
                   <tr>
                    <td>
                        <asp:Label id="lblImportFormat" runat="server" Text="File Format: " CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlFormat" runat="server" CssClass="textBox">
                            <asp:ListItem Text="Comma Delimited" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Tab Delimited" Value="1"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    </tr>
                    <tr>
                        <td>
                         <asp:Label id="lblFileName" runat="server" Text="File to Import: " CssClass="labelText"></asp:Label>
                        </td>
				        <td>
                            <asp:FileUpload ID="fileUpload" CssClass="textBox" runat="server" EnableViewState="true" ValidationGroup="reasoncode"/> 
                            <asp:RequiredFieldValidator EnableClientScript="false" ID="rfFileUpload" runat="server" ErrorMessage="File to Import is required." ControlToValidate="fileUpload" ValidationGroup="reasoncode" Display="None" />
                            <asp:RegularExpressionValidator EnableClientScript="false" ID="revFileUpload" runat="server" ValidationGroup="reasoncode" ErrorMessage="Only file types of (.csv | .txt) are allowed. File name should not contain spaces or special characters." ControlToValidate="fileUpload" Display="None" ValidationExpression="[a-zA-Z0_9].*\b(.csv|.CSV|.txt|.TXT)\b" ></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr style="height: 5px">
                        <td colspan="2"></td>
                    </tr>
                   <tr>
                        <td colspan="2">
                        <asp:Button ID="btnOk" runat="server"  Text="OK" ValidationGroup="reasoncode" OnClick="btnImportOk_Click" Width="35px" OnClientClick="if (confirm('Are you sure you want to import this file?')){ShowLoading('Importing reason codes. Please Wait.', 100);}else{return false;}" />
                          <asp:Button ID="cancelImport" runat="server" CausesValidation="false" Text="Cancel" OnClick="btnCancel_Click" Width="60px"/>
                          <asp:Button ID="btnDownload" runat="server" CausesValidation="false" Text="Download CSV Template" OnClick="btnDownload_Click" Width="171px" />
                       </td>
                    </tr>
                </tbody>
                <tr style="height: 10px"><td colspan="2"></td></tr>
                 <tr>
                    <td>
                        <asp:Label CssClass="labelText" ID="lbSearchReasonCode" runat="server" Text="Reason Code: " />
                    </td>
                     <td>
                        <asp:TextBox ID="searchReasonCode" runat="server" Width="240px" CssClass="bottomAlign" MaxLength="256"></asp:TextBox>
                        <asp:Button ID="btnSearchReasonCode" Width="60px" runat="server" CausesValidation="false" Text="Search" OnClick="btnSearchReasonCode_Click"/>
                    </td>
                </tr>
                <tr style="height: 5px">
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid ID="rgReasonCode" runat="server" Width="100%" AutoGenerateColumns="True" Skin="NEXTEP" PageSize="15" GridLines="Horizontal" AllowPaging="True" 
                            OnNeedDataSource="rgReasonCode_NeedDataSource"
                            OnItemCommand="rgReasonCode_ItemCommand"
                            OnPreRender="rgReasonCode_PreRender">
                            <MasterTableView ShowHeadersWhenNoRecords="true" DataKeyNames="GuestAccountLocalTypeLocationReasonCodeId" NoMasterRecordsText="">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="GuestAccountLocalTypeLocationReasonCodeId" ReadOnly="true" Visible="false" />
                                    <telerik:GridTemplateColumn UniqueName="GuestAccountLocalTypeLocationReasonCode" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReasonCodeId" runat="server" Text='<%# Eval("GuestAccountLocalTypeLocationReasonCodeId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="updateColumn">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnUpdateReasonCode" runat="server" CommandName="ArchiveReasonCode" CommandArgument='<%# Eval("GuestAccountLocalTypeLocationReasonCodeId")%>' CausesValidation="false" ForeColor="#1B3E91" ToolTip="Save" ImageUrl="~/Images/Delete.png" AlternateText="Save"></asp:ImageButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Code" UniqueName="codeColumn" AllowFiltering="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRCCode" runat="server" Text='<%# Eval("Code") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Description" UniqueName="textColumn" AllowFiltering="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRCText" runat="server" Text='<%# Eval("Text") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <NoRecordsTemplate>
                                    <div>No Records Found</div> 
                                </NoRecordsTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
            </asp:Panel>
        </div>
        <div class="tab-pane" id="GuestAccountLocalTypeRevenueCentersTab" style="display:none;">        
            <asp:Panel ID="pnlGuestAccountLocalTypeRevenueCenters" runat="server" CssClass="col-md-6" style="width:100%;">
            <table width="100%" runat="server" id="tblGuestAccountLocalTypeRevenueCenters">
                <thead>
                    <tr>
                        <td style="width:150px;" ></td>
                        <td></td>
                    </tr>
                </thead>
                <tr>
                    <td colspan="2">
                        <asp:Label CssClass="labelHeaderText" ID="Label9" runat="server" Text="Chargeable Account Revenue Centers:" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label10" runat="server" Text="Select A Revenue Center:" />&nbsp;
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlChargeableAccountLocations" runat="server" Width="180px" AutoPostBack="false" DataTextField="Name" DataValueField="LocationId">
                        </asp:DropDownList>&nbsp;
                        <asp:Button runat="server" ID="btnAddChargeableAccountLocation" Text="Add Revenue Center" OnClick="btnAddChargeableAccountLocation_Click" />
                    </td>
                </tr>
<%--                <tr>
                    <td>
                        <asp:Label ID="lblLocationSearch" runat="server" Width="130px" CssClass="bottomAlign">Search: </asp:Label>&nbsp;
                        <asp:TextBox ID="txtLocationSearching" runat="server" Width="180px" CssClass="bottomAlign"></asp:TextBox>&nbsp;
                        <asp:Button CssClass="normalButton" ID="btnLocationSearch" runat="server" Text="Search" OnClick="btnLocationSearch_Click" />
                    </td>
                </tr>--%>
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid 
                            ID="locationsRadGrid" 
                            runat="server" 
                            OnNeedDataSource="locationsRadGrid_NeedDataSource" 
                            OnItemDataBound="locationsRadGrid_ItemDataBound" 
                            OnItemCreated="locationsRadGrid_ItemCreated"
                            Width="100%" 
                            AllowSorting="True" 
                            AutoGenerateColumns="False" 
                            Skin="NEXTEP"
                            PageSize="15"
		                    GridLines="Horizontal" 
                            AllowPaging="true"
                            AllowFiltering="True"
                            OnItemCommand="locationsRadGrid_ItemCommand">
                            <ClientSettings>
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight=""/>
                            </ClientSettings>
                            <MasterTableView ShowHeadersWhenNoRecords="true" EditMode="EditForms" DataKeyNames="GuestAccountLocalTypeLocationId">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="GuestAccountLocalTypeLocationId" ReadOnly="true" Visible="false">
				                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn UniqueName="deleteColumn">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnDeleteRevenueCenter" runat="server" CommandName="DeleteRevenueCenter" CommandArgument='<%# Eval("GuestAccountLocalTypeLocationId")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Revenue Center" UniqueName="revenueCenterColumn" AllowFiltering="true" >
                                        <ItemTemplate>
                                              <asp:LinkButton ID="lnkConfigure" runat="server" CommandName="Edit" Text='<%# Eval("Name")%>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowSorting="True" HeaderText="Import Schedule" UniqueName="importColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblImportScheduled" runat="server" Text='<%# Eval("ImportScheduled")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblImportConfigured" runat="server" Text='<%# Eval("ImportConfigured")%>' Visible="false"></asp:Label>
                                            <asp:Image ID="imgEditImportSchedule" runat="server"  ForeColor="#1B3E91" ImageUrl="~/Images/Checked.png" AlternateText="Import Scheduled"></asp:Image>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowSorting="True" HeaderText="Export Schedule" UniqueName="exportColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExportScheduled" runat="server" Text='<%# Eval("ExportScheduled")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblExportConfigured" runat="server" Text='<%# Eval("ExportConfigured")%>' Visible="false"></asp:Label>
                                            <asp:Image ID="imgEditExportSchedule" runat="server" ForeColor="#1B3E91" ImageUrl="~/Images/Checked.png" AlternateText="Export Scheduled"></asp:Image>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowSorting="True" HeaderText="Voucher Import Schedule" UniqueName="voucherImportColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVoucherImportScheduled" runat="server" Text='<%# Eval("VoucherImportScheduled")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblVoucherImportConfigured" runat="server" Text='<%# Eval("VoucherImportConfigured")%>' Visible="false"></asp:Label>
                                            <asp:Image ID="imgEditVoucherImportSchedule" runat="server" ForeColor="#1B3E91" ImageUrl="~/Images/Checked.png" AlternateText="Voucher Import Scheduled"></asp:Image>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <NoRecordsTemplate>
                                    <div>No Records Found</div> 
                                </NoRecordsTemplate>
                                <EditFormSettings UserControlName="ChargeableAccountTypeLocationSettingsEditForm.ascx" EditFormType="WebUserControl">
				                    <EditColumn UniqueName="GuestAccountLocalTypeLocationId">
				                    </EditColumn>
			                    </EditFormSettings>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
            </asp:Panel>
        </div>
        <div class="tab-pane" id="GuestAccountLocalTypeSchedulesTab" style="display:none;">            
            <asp:Panel ID="pnlGuestAccountLocalTypeSchedules" runat="server" CssClass="col-md-6" style="width:100%;">
            <table width="100%" id="tblGuestAccountLocalTypeSchedules" runat="server">
                <thead>
                    <tr>
                        <td style="width:150px;" ></td>
                        <td></td>
                    </tr>
                </thead>
                <tr>
                    <td colspan="2">
                        <asp:Label CssClass="labelHeaderText" ID="Label19" runat="server" Text="Import/Export Schedules:" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblFileActionType" runat="server" Text="New Schedule Type:" />&nbsp;
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlFileActionType" runat="server" Width="180px" AutoPostBack="false" DataTextField="Name" DataValueField="LocationId">
                            <asp:ListItem Text="Import" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Export" Value="2"></asp:ListItem>
                        </asp:DropDownList>&nbsp;
                        <asp:Button runat="server" ID="btnAddSchedule" Text="Add New Schedule" OnClick="btnAddSchedule_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid 
                            ID="scheduleRadGrid" 
                            runat="server" 
                            OnNeedDataSource="scheduleRadGrid_NeedDataSource" 
                            OnItemDataBound="scheduleRadGrid_ItemDataBound" 
                            OnItemCreated="scheduleRadGrid_ItemCreated"
                            Width="100%" 
                            AllowSorting="True" 
                            AutoGenerateColumns="False" 
                            Skin="NEXTEP"
                            PageSize="15"
		                    GridLines="Horizontal" 
                            AllowPaging="true"
                            AllowFiltering="True"
                            OnItemCommand="scheduleRadGrid_ItemCommand">
                            <ClientSettings>
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight=""/>
                            </ClientSettings>
                            <MasterTableView ShowHeadersWhenNoRecords="true" EditMode="EditForms" InsertItemDisplay="Top" DataKeyNames="GuestAccountLocalTypeScheduleSettingId">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="GuestAccountLocalTypeScheduleSettingId" ReadOnly="true" Visible="false">
				                    </telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn UniqueName="scheduleDeleteColumn">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnDeleteSchedule" runat="server" CommandName="DeleteSchedule" CommandArgument='<%# Eval("GuestAccountLocalTypeScheduleSettingId")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove" OnClientClick="return confirm('Are you sure you want to remove this schedule?')"></asp:ImageButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Name" UniqueName="scheduleNameColumn" AllowFiltering="true" >
                                        <ItemTemplate>
                                              <asp:LinkButton ID="lnkConfigure" runat="server" CommandName="Edit" Text='<%# Eval("ScheduleName")%>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowSorting="True" HeaderText="Schedule Type" UniqueName="scheduleTypeColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="lblScheduleType" runat="server" value='<%# Eval("ScheduleType")%>' />
                                            <asp:Label ID="lblScheduleFileActionType" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowSorting="True" HeaderText="Multi-Types" UniqueName="scheduleMultiTypesColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Image ID="imgScheduleMultiType" runat="server" visible='<%# bool.Parse(Eval("ScheduleMultiType").ToString()) == true ? true : false%>' ForeColor="#1B3E91" ImageUrl="~/Images/Checked.png" AlternateText="Scheduled"></asp:Image>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn AllowSorting="True" HeaderText="Scheduled" UniqueName="scheduleColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="lblScheduled" runat="server" value='<%# Eval("ScheduleJobId")%>' />
                                            <asp:Image ID="imgEditSchedule" runat="server" visible='<%# !string.IsNullOrEmpty(Eval("ScheduleJobId").ToString()) ? true : false%>' ForeColor="#1B3E91" ImageUrl="~/Images/Checked.png" AlternateText="Scheduled"></asp:Image>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <NoRecordsTemplate>
                                    <div>No Records Found</div> 
                                </NoRecordsTemplate>
                                <EditFormSettings UserControlName="ChargeableAccountTypeScheduleSettingsEditForm.ascx" EditFormType="WebUserControl">
				                    <EditColumn UniqueName="GuestAccountLocalTypeScheduleSettingsId">
				                    </EditColumn>
			                    </EditFormSettings>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
            </asp:Panel>
        </div>
    </div>
    <div class="row">
        <div class="col-xs-12">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="80px" Text="Save" runat="server" />
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" Text="Cancel" runat="server" />
        </div>
    </div>
</div>

<script src="js/ChargeableAccountType.js"></script>
<style type="text/css">
    .hideGrid
    {
        display: none;
    }
</style>