<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ChargeableAccountTypeScheduleSettingsEditForm.ascx.cs" Inherits="NEXTEP.Gateway.Web.Account.ChargeableAccountTypeScheduleSettingsEditForm" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register TagPrefix="uc" TagName="SchedulePicker" Src="~/WebControls/SchedulePicker.ascx" %>
<%@ Register  TagPrefix="uc1" TagName="GuestAccountTypePrompt" Src="GuestAccountTypePrompt.ascx" %>

<link href="//netdna.bootstrapcdn.com/font-awesome/4.0.3/css/font-awesome.css" rel="stylesheet">
<script type="text/javascript">
    $(document).ready(function () {
        var gasTabName = $("[id*=gasTabName]").val();
        $('#guestAccountLocalTypeScheduleTabs a[href="#' + gasTabName + '"]').tab('show');

        $("#guestAccountLocalTypeScheduleTabs.nav-tabs a").click(function () {
            $("[id*=gasTabName]").val($(this).attr("href").replace("#", ""));
        });

        var scheduleSettingsId = $("[id*=txtGuestAccountLocalTypeScheduleSettingId]").val();
        var scheduleType = $("[id*=txtGuestAccountLocalTypeScheduleSettingType]").val();

        if (scheduleSettingsId) {
            var scheduleTabLink = $('#guestAccountLocalTypeScheduleTabs a[href="#GuestAccountLocalTypeScheduleTab"]');
            scheduleTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeScheduleTab").css("display", "");

            var scheduleLogTabLink = $('#guestAccountLocalTypeScheduleTabs a[href="#GuestAccountLocalTypeScheduleHistoryTab"]');
            scheduleLogTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeScheduleHistoryTab").css("display", "");

            var scheduleLinkTabLink = $('#guestAccountLocalTypeScheduleTabs a[href="#GuestAccountLocalTypeScheduleLinkTab"]');
            scheduleLinkTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeScheduleLinkTab").css("display", "");

            var scheduleManualRunTabLink = $('#guestAccountLocalTypeScheduleTabs a[href="#GuestAccountLocalTypeScheduleManualRunTab"]');
            scheduleManualRunTabLink.parent().css("display", "");
            $("#GuestAccountLocalTypeScheduleManualRunTab").css("display", "");

            switch (scheduleType) {
                case "Export":
                    var scheduleLogTabLink = $('#guestAccountLocalTypeScheduleTabs a[href="#GuestAccountLocalTypeScheduleLocationsTab"]');
                    scheduleLogTabLink.parent().css("display", "");
                    $("#GuestAccountLocalTypeScheduleLocationsTab").css("display", "");
                    break;
            }
        }

        $("[id*=cbxScheduleEnabled").change(function () {
            CbxFlipVisibility("[id*=cbxScheduleEnabled]", "[id*=pnlScheduleSettings]");
            CbxFlipVisibility("[id*=cbxScheduleEnabled]", "[id*=pnlFrequencySettings]");
        });
        $("[id*=cbxScheduleEnabled").change();

        $("[id*=cbxFrequencyWeekly").change(function () { CbxFlipVisibility("[id*=cbxFrequencyWeekly]", ".pnlFrequencyWeekly"); });
        $("[id*=cbxFrequencyWeekly").change();
        $("[id*=cbxFrequencyBiWeekly").change(function () { CbxFlipVisibility("[id*=cbxFrequencyBiWeekly]", ".pnlFrequencyBiWeekly"); });
        $("[id*=cbxFrequencyBiWeekly").change();
        $("[id*=cbxFrequencyMonthly").change(function () { CbxFlipVisibility("[id*=cbxFrequencyMonthly]", ".pnlFrequencyMonthly"); });
        $("[id*=cbxFrequencyMonthly").change();

        $("[id*=cbxManualRunWeekly").change(function () { CbxFlipVisibility("[id*=cbxManualRunWeekly]", ".pnlManualRunWeekly"); });
        $("[id*=cbxManualRunWeekly").change();
        $("[id*=cbxManualRunBiWeekly").change(function () { CbxFlipVisibility("[id*=cbxManualRunBiWeekly]", ".pnlManualRunBiWeekly"); });
        $("[id*=cbxManualRunBiWeekly").change();
        $("[id*=cbxManualRunMonthly").change(function () { CbxFlipVisibility("[id*=cbxManualRunMonthly]", ".pnlManualRunMonthly"); });
        $("[id*=cbxManualRunMonthly").change();
    });

    function galtsManualRunCheck() {
        var runManual = true;
        switch ($("[id*=txtGuestAccountLocalTypeScheduleSettingType]").val()) {
            case "Import":
                if (runManual
                    && $("[id*=cbxManualRunArchiveExcluded]").is(':checked')) {
                    runManual = confirm('Accounts not included in the import will be archived, are you certain you wish to run this??')
                }
                break;
            case "Export":
                if (runManual
                    && $("[id*=cbxManualRunResetInclining]").is(':checked')) {
                    runManual = confirm('This will reset all the balances on related inclining accounts, are you certain you wish to run this?')
                }
                break;
        }

        return runManual;
    }

    function AddScheduleSettingReservedWord(maxLength) {
        var selectionDDL = $('select[data-name="ddlScheduleSettingReservedWords"]');
        var textToAppend = selectionDDL.val();

        var controlToAppendTextTo = $('input[data-name="txtFTPFilenameFormat"]')
        var currentText = controlToAppendTextTo.val();

        controlToAppendTextTo.val((currentText + textToAppend).substring(0, maxLength));
    }

    function CbxFlipVisibility(cbxName, visibilityName) {
        var cbxChecked = $(cbxName).is(':checked');
        var visibilityTarget = $(visibilityName);

        if (cbxChecked == true) {
            visibilityTarget.show();
        }
        else {
            visibilityTarget.hide();
        }
    }

    function isNumberKey(evt) {
        var charCode = (evt.which) ? evt.which : evt.keyCode;
        if (charCode > 31 && (charCode < 48 || charCode > 57)) {
            return false;
        }
        return true;
    }

    function checkTextAreaMaxLength(textBox, e, length) {

        var mLen = textBox["MaxLength"];
        if (null == mLen) {
            mLen = length;
        }

        var maxLength = parseInt(mLen);
        if (!checkSpecialKeys(e)) {
            if (textBox.value.length > maxLength - 1) {
                if (window.event) { //IE
                    e.returnValue = false;
                }
                else { //Firefox
                    e.preventDefault();
                }
            }
        }

        textBox.value = textBox.value.substring(0, length);
    }

    function checkSpecialKeys(e) {
        if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40) {
            return false;
        }
        else {
            return true;
        }
    }
</script>
<asp:HiddenField ID="gasTabName" runat="server" />
<div class="editorContainer">

            <ul id="guestAccountLocalTypeScheduleTabs"  class="nav nav-tabs">
			    <li><a href="#GuestAccountLocalTypeScheduleSettingsTab" data-toggle="tab">Settings</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeScheduleTab" data-toggle="tab">Schedule</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeScheduleLinkTab" data-toggle="tab">Chargeable Account Types</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeScheduleLocationsTab" data-toggle="tab">Revenue Centers</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeScheduleManualRunTab" data-toggle="tab">Manual Run</a></li>
                <li style="display:none;"><a href="#GuestAccountLocalTypeScheduleHistoryTab" data-toggle="tab">History</a></li>
		    </ul>
            <div id="tabPanels" style="min-height:200px; background-color:white;border: 1px solid #ddd; border-bottom-color: transparent; border-top-color:transparent;" class="tab-content clearfix">
			    <div class="tab-pane" id="GuestAccountLocalTypeScheduleSettingsTab">
                    <div class="col-lg-12">
                        <asp:HiddenField ID="txtGuestAccountLocalTypeScheduleSettingId" runat="server" />
                        <asp:HiddenField ID="txtGuestAccountLocalTypeScheduleSettingType" runat="server" />
                        
                        <asp:BulletedList ID="blScheduleErrors" runat="server" CssClass="labelText Red">
                        </asp:BulletedList>
                        <table style="width:100%">
                            <thead>
                                <tr>
                                    <td style="width:150px;"></td>
                                    <td style="width:150px;"></td>
                                    <td style="width:150px;"></td>
                                    <td></td>
                                </tr>
                            </thead>
                            <tr >
                                <td>Name</td>
                                <td><asp:TextBox ID="txtScheduleName" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox></td>
                            </tr>
                            <tr >
                                <td>Schedule Type</td>
                                <td colspan="3">
                                    <asp:Label ID="lblScheduleType" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr >
                                <td>FTP Type</td>
                                <td>
                                    <asp:DropDownList ID="ddlFtpType" runat="server">
                                        <asp:ListItem Text="FTP"  Value="0"></asp:ListItem>
                                        <asp:ListItem Text="FTPS"  Value="1"></asp:ListItem>
                                        <asp:ListItem Text="SFTP (Secure Shell)"  Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>Port</td>
                                <td><asp:TextBox ID="txtFTPPort" onkeypress="return isNumberKey(event);" runat="server" Width="50" ></asp:TextBox><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Generally Port 21 is used for FTP, Port 990 for FTPS, and Port 22 for SFTP but they may vary."></i></td>

                            </tr>
                            <tr>
                                <td>FTP Server</td>
                                <td colspan="3"><asp:TextBox ID="txtFTPServer" runat="server" Width="100%" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>File Path</td>
                                <td colspan="3"><asp:TextBox ID="txtFilePath" runat="server" Width="100%" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>FTP Username</td>
                                <td colspan="3"><asp:TextBox ID="textFTPUsername" runat="server" Width="100%" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>FTP Password</td>
                                <td colspan="3"><asp:TextBox ID="textFTPPassword" runat="server" Width="100%" TextMode="Password" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>Filename Format</td>
                                <td colspan ="3">
                                    <asp:TextBox ID="txtFTPFilenameFormat" runat="server" OnTextChanged="txtFTPFilenameFormat_TextChanged" data-name="txtFTPFilenameFormat" Width="100%" onblur="checkTextAreaMaxLength(this,event,'100');" onkeyDown="checkTextAreaMaxLength(this,event,'100');"></asp:TextBox><br />
                                    <asp:DropDownList ID="ddlScheduleSettingReservedWords" runat="server" data-name="ddlScheduleSettingReservedWords"></asp:DropDownList>
                                    <asp:Button ID="btnAddScheduleSettingReservedWord" runat="server" OnClientClick="AddScheduleSettingReservedWord(); return false;" Text="Insert" />
                                </td>
                            </tr>
                            <tr>
                                <td>File Format</td>
                                <td colspan="3">
                                    <asp:DropDownList ID="ddlFileFormat" runat="server"></asp:DropDownList>
                                    <asp:Label ID="lblFileType" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>Sample Filename</td>
                                <td colspan="3"><asp:Label ID="lblSampleFilename" runat="server"></asp:Label></td>
                            </tr>
                        <tbody id="tbThirdPartySupport" runat="server">
                            <tr>
                                <td>
                                    <asp:Label ID="lblNotifySupport" runat="server" Text="Notify Support"></asp:Label>
                                </td>
                                <td>
                                    <asp:CheckBox ID="NotifySupportCheckBox" runat="server" ToolTip="This should be used when imports/exports that fail need support to investigate and potentially rerun"/>
                                     <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="This should be used when imports/exports that fail need support to investigate and potentially rerun."></i></span>
                                </td>
                            </tr>
                            
                                <tr>
                                    <td>
                                        <asp:Label ID="lblthirdPartySupport" runat="server" Text="3rd Party Support Email"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="ThirdPartySupportInput" runat="server" MaxLength="100"></asp:TextBox>
                                    </td>
                                    <td colspan="2">
                                        <asp:RegularExpressionValidator id="EmailValidator" ControlToValidate="ThirdPartySupportInput" Text="Please Enter a Valid Email Address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Runat="server" />
                                    </td>
                                </tr>
                            </tbody>
                            <%--Import Fields--%>
                            <tbody id="tbImportFields" runat="server">
                                <tr id="trEnableEncryptedImport" runat="server">
                                    <td>Enable Encrypted Import</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxEnableEncryptedImport" runat="server" Checked="false"  />
                                        <asp:Label ID="enableEncryptedImportToolTip" runat="server"><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Checking this box will allow the submission of an encrypted import file."></i></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trArchiveExcluded" runat="server">
                                    <td>Archive Excluded</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxArchiveExcluded" runat="server" Checked="false"  />
                                        <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Archives accounts which aren't included in the import for associated account types."></i></span>
                                    </td>
                                </tr>
                                
                            </tbody>
                            <%--Export Fields--%>
                            <tbody id="tbExportFields" runat="server">
                                <tr id="trResetInclining" runat="server">
                                    <td>Reset Inclining Balance</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxResetInclining" runat="server" Checked="false"  />
                                        <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Selecting will reset the Inclining Balance each time the export is performed."></i></span>
                                    </td>
                                </tr>
                                <tr id="trSummarize" runat="server">
                                    <td>Summarize Results</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxExportSummarize" runat="server" Checked="false"  />
                                        <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Groups records by guest into a single output."></i></span>
                                    </td>
                                </tr>
                            </tbody>
                            <tr>
                                <td colspan="4"><br />
                                    <asp:Label CssClass="warning" ID="lblFTPValidationError" runat="server"></asp:Label></td>
                            </tr>
                        </table>
                    </div>
                </div>
			    <div class="tab-pane" id="GuestAccountLocalTypeScheduleTab" style="display:none;">
                    <asp:Panel ID="pnlSchedule" runat="server" Visible="false">
                        <div class="col-lg-6">
                            <table>
                                <tr>
                                    <td colspan="4">
                                        <asp:Label CssClass="labelHeaderText" ID="Label1" runat="server" Text="Schedule Settings:" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtScheduleJobId" runat="server" Visible="false"></asp:TextBox>
                                        <asp:CheckBox ID="cbxScheduleEnabled" runat="server" Text="Schedule Enabled" /><br />
                                        <asp:Panel ID="pnlScheduleSettings" runat="server">
                                            <asp:Label ID="lblScheduleStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="100px" />
                                            <asp:DropDownList ID="ddlScheduleStartTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                            <uc:SchedulePicker ID="scheduleSchedulePicker" runat="server" AlwaysDisplayAdvanced="true"/>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                </table>
                        </div>
                        <div class="col-lg-6" ID="pnlFrequencySettings">
                            <table>
                                <tbody id="tbFrequency" runat="server">
                                    <tr>
                                        <td colspan="4">
                                            <asp:Label CssClass="labelHeaderText" ID="Label12" runat="server" Text="Custom Frequency Settings:" />
                                            <span><i class="fa fa-question fa-lg" data-toggle="tooltip" data-placement="bottom" title="Outputs specific accounts based on dynamic and date ranges. Guest Accounts need to be configured with a Frequency attribute"></i></span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="cbxFrequencyWeekly" runat="server" Text="Weekly:" />
                                        </td>
                                        <td class="pnlFrequencyWeekly">
                                            <asp:TextBox ID="txtFrequencyWeekly" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                        </td>
                                        <td class="pnlFrequencyWeekly">
                                            <asp:Label ID="lblFrequencyWeekly" runat="server" CssClass="labelText" Text="Date:" />
                                            <telerik:RadDatePicker runat="server" ID="dpFrequencyWeekly" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="cbxFrequencyBiWeekly" runat="server" Text="BiWeekly:" />
                                        </td>
                                        <td class="pnlFrequencyBiWeekly">
                                            <asp:TextBox ID="txtFrequencyBiWeekly" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                        </td>
                                        <td class="pnlFrequencyBiWeekly">
                                            <asp:Label ID="lblFrequencyBiWeekly" runat="server" CssClass="labelText" Text="Date:" />
                                            <telerik:RadDatePicker runat="server" ID="dpFrequencyBiWeekly" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="cbxFrequencyMonthly" runat="server" Text="Monthly:" />
                                        </td>
                                        <td class="pnlFrequencyMonthly">
                                            <asp:TextBox ID="txtFrequencyMonthly" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                        </td>
                                        <td class="pnlFrequencyMonthly">
                                            <asp:Label ID="lblFrequencyMonthly" runat="server" CssClass="labelText" Text="Date:" />
                                            <telerik:RadDatePicker runat="server" ID="dpFrequencyMonthly" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </asp:Panel>
                </div>
                <div class="tab-pane" id="GuestAccountLocalTypeScheduleLinkTab" style="display:none;">
                    <asp:Panel ID="pnlGuestAccountLocalTypeLinks" runat="server" CssClass="col-md-6" style="width:100%;" Visible="false">
                    <table width="100%" runat="server" id="Table1">
                        <thead>
                            <tr>
                                <td style="width:150px;" ></td>
                                <td></td>
                            </tr>
                        </thead>
                        <tr>
                            <td colspan="2">
                                <asp:Label CssClass="labelHeaderText" ID="Label3" runat="server" Text="Chargeable Account Types:" />
                                <span><i class="fa fa-question fa-lg" data-toggle="tooltip" data-placement="bottom" title="Chargeable Account Types the schedule will use, schedule will be available on all linked types."></i></span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Chargeable Account Type:" />&nbsp;
                            </td>
                            <td>
                                <uc1:GuestAccountTypePrompt runat="server" ID="ddlGaltsLinkGalt" DisplayText="" ShowLabel="false"  AutoPostBack="false" LoadEmptyRow="true" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label5" runat="server" Text="Display Value:" />&nbsp;
                            </td>
                            <td>
                                <asp:TextBox ID="txtGaltsLinkValue" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                <span><i class="fa fa-question fa-lg" data-toggle="tooltip" data-placement="bottom" title="The corresponding value that will be used when outputting to the file, this field is optional."></i></span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Button runat="server" ID="Button1" Text="Add Chargeable Account Type" OnClick="btnAddGaltsLink_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <telerik:RadGrid 
                                    ID="galtsLinksRadGrid" 
                                    runat="server" 
                                    OnNeedDataSource="galtsLinksRadGrid_NeedDataSource" 
                                    OnItemDataBound="galtsLinksRadGrid_ItemDataBound" 
                                    OnItemCreated="galtsLinksRadGrid_ItemCreated"
                                    Width="100%" 
                                    AllowSorting="True" 
                                    AutoGenerateColumns="False" 
                                    Skin="NEXTEP"
                                    PageSize="15"
		                            GridLines="Horizontal" 
                                    AllowPaging="true"
                                    AllowFiltering="True"
                                    OnItemCommand="galtsLinksRadGrid_ItemCommand">
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight=""/>
                                    </ClientSettings>
                                    <MasterTableView EditMode="EditForms" DataKeyNames="GuestAccountLocalTypeScheduleLinkId">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="GuestAccountLocalTypeScheduleLinkId" ReadOnly="true" Visible="false">
				                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn UniqueName="deleteColumn">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdnGaltsLinkId" runat="server" Value='<%# Eval("GuestAccountLocalTypeScheduleLinkId")%>' />
                                                    <asp:HiddenField ID="hdnGaltsTypeId" runat="server" Value='<%# Eval("GuestAccountLocalTypeId")%>' />
                                                    <asp:ImageButton ID="btnDeleteLink" runat="server" CommandName="DeleteLocation" CommandArgument='<%# Eval("GuestAccountLocalTypeScheduleLinkId")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Chargeable Account Type" UniqueName="revenueCenterColumn" AllowFiltering="true" >
                                                <ItemTemplate>
                                                      <asp:LinkButton ID="lnkConfigure" runat="server" CommandName="Edit" Text='<%# Eval("LocalTypeName")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Display Value" UniqueName="displayColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblGaltsLinkValue" runat="server" Text='<%# Eval("ComputedValue")%>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                        <EditFormSettings EditFormType="Template">
                                              <FormTemplate>
                                                  <div class="col-lg-12">
                                                      <table width="100%">
                                                        <tr>
                                                            <td style="width:150px;">
                                                                <asp:Label ID="Label10" runat="server" Text="Account Type:" />&nbsp;
                                                            </td>
                                                            <td>
                                                                <asp:HiddenField ID="hdnGaltsLinkId" runat="server" Value='<%# Eval("GuestAccountLocalTypeScheduleLinkId")%>' />
                                                                <asp:HiddenField ID="hdnGaltsTypeId" runat="server" Value='<%# Eval("GuestAccountLocalTypeId")%>' />
                                                                <asp:Label ID="txtGaltsLinkName" runat="server" Text='<%# Eval("LocalTypeName")%>'/>
                                                            </td>
                                                            <td style="width:150px;">
                                                                <asp:Label ID="Label2" runat="server" Text="Display Value:" />&nbsp;
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtGaltsLinkValue" runat="server" Text='<%# Eval("ComputedValue")%>' onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                          <tr>
                                                              <td colspan="4">
                                                                <asp:Button ID="btnUpdateLink" CssClass="normalButton" runat="server" Text="Save" Width="80" CommandName="Update"  />
                                                                <asp:Button ID="btnCancelLink" CssClass="normalButton" runat="server" Text="Cancel" Width="80" CommandName="SaveAll"  />
                                                              </td>
                                                          </tr>
                                                    </table>
                                                </div>
                                              </FormTemplate>
			                            </EditFormSettings>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                    </asp:Panel>
                </div>
                <div class="tab-pane" id="GuestAccountLocalTypeScheduleManualRunTab" style="display:none;">
                    <div class="col-lg-12">
                        <table style="width:100%">
                            <thead>
                                <tr>
                                    <td style="width:150px;"></td>
                                    <td style="width:150px;"></td>
                                    <td style="width:150px;"></td>
                                    <td></td>
                                </tr>
                            </thead>
                            <%--Import Fields--%>
                            <tbody id="tbManualRunImportFields" runat="server">
                                <tr id="tr1" runat="server">
                                    <td>Enable Encrypted Import</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxManualRunEncryptedFile" runat="server" Checked="false"  />
                                        <asp:Label ID="Label13" runat="server"><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Checking this box will allow the submission of an encrypted import file."></i></asp:Label>
                                    </td>
                                </tr>
                                <tr id="tr2" runat="server">
                                    <td>Archive Excluded</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxManualRunArchiveExcluded" runat="server" Checked="false"  />
                                        <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Archives accounts which aren't included in the import for associated account types."></i></span>
                                    </td>
                                </tr>
                                
                            </tbody>
                            <%--Export Fields--%>
                            <tbody id="tbManualRunExportFields" runat="server">
                                <tr id="tr3" runat="server">
                                    <td>Reset Inclining Balance</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxManualRunResetInclining" runat="server" Checked="false"  />
                                        <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Selecting will reset the Inclining Balance each time the export is performed."></i></span>
                                    </td>
                                </tr>
                                <tr id="tr4" runat="server">
                                    <td>Summarize Results</td>
                                    <td colspan="3">
                                        <asp:CheckBox ID="cbxManualRunSummarizeResults" runat="server" Checked="false"  />
                                        <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Groups records by guest into a single output."></i></span>
                                    </td>
                                </tr>
                            </tbody>
                            <tbody id="tbManualRunDateRange" runat="server">
                                <tr>
                                    <td colspan="4">
                                        <asp:Label ID="lblScheduleDateTitle" runat="server" Text="Select Start/End Dates For Manual Run:"></asp:Label>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblManualRunStartDate" runat="server" Text="Start Date:"></asp:Label>
                                                    <telerik:RadDatePicker runat="server" ID="txtManualRunStartDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblManualRunEndDate" runat="server" Text="End Date:"></asp:Label>
                                                    <telerik:RadDatePicker runat="server" ID="txtManualRunEndDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblManualRunStartTime" runat="server" Text="Start Time:"></asp:Label>
                                                    <asp:DropDownList ID="ddlManualRunStartTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblManualRunEndTime" runat="server" Text="End Time:"></asp:Label>
                                                    <asp:DropDownList ID="ddlManualRunEndTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                            <tbody id="tbManualRunFrequency" runat="server">
                                <tr>
                                    <td colspan="4">
                                        <asp:Label ID="Label6" runat="server" Text="Custom frequency:"></asp:Label>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="cbxManualRunWeekly" runat="server" Checked="false" Text="Weekly:"  />
                                                </td>
                                                <td class="pnlManualRunWeekly">
                                                    <asp:TextBox ID="txtManualRunWeekly" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                                </td>
                                                <td class="pnlManualRunWeekly">
                                                    <asp:Label ID="lblManualRunWeekly" runat="server" CssClass="labelText" Text="Date:" />
                                                    <telerik:RadDatePicker runat="server" ID="dpManualRunWeekly" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="cbxManualRunBiWeekly" runat="server" Checked="false" Text="BiWeekly:"  />
                                                </td>
                                                <td class="pnlManualRunBiWeekly">
                                                    <asp:TextBox ID="txtManualRunBiWeekly" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                                </td>
                                                <td class="pnlManualRunBiWeekly">
                                                    <asp:Label ID="lblManualRunBiWeekly" runat="server" CssClass="labelText" Text="Date:" />
                                                    <telerik:RadDatePicker runat="server" ID="dpManualRunBiWeekly" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="cbxManualRunMonthly" runat="server" Checked="false" Text="Monthly"  />
                                                </td>
                                                <td class="pnlManualRunMonthly">
                                                    <asp:TextBox ID="txtManualRunMonthly" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                                </td>
                                                <td class="pnlManualRunMonthly">
                                                    <asp:Label ID="lblManualRunMonthly" runat="server" CssClass="labelText" Text="Date:" />
                                                    <telerik:RadDatePicker runat="server" ID="dpManualRunMonthly" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                            <tbody id="tbManualRun" runat="server">
                                <tr>
                                    <td colspan="4">
                                        <br />
                                        <asp:Button ID="btnManualRun" runat="server" Text="Run Schedule Now" OnClick="btnManualRun_Click" OnClientClick="return galtsManualRunCheck()" />
                                        &nbsp;<asp:Label ID="lblManualRunSuccess" runat="server" Text="Success" Visible="false" CssClass="success"></asp:Label>
                                    </td>
                                </tr>
                            </tbody>
                            <tr>
                                <td colspan="4"><br />
                                    <asp:Label CssClass="warning" ID="Label20" runat="server"></asp:Label></td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="tab-pane" id="GuestAccountLocalTypeScheduleLocationsTab" style="display:none;">
                    <asp:Panel ID="pnlGuestAccountLocalTypeRevenueCenters" runat="server" CssClass="col-md-6" style="width:100%;" Visible="false">
                    <table width="100%" runat="server" id="tblGuestAccountLocalTypeRevenueCenters">
                        <thead>
                            <tr>
                                <td style="width:150px;" ></td>
                                <td></td>
                            </tr>
                        </thead>
                        <tr>
                            <td colspan="2">
                                <asp:Label CssClass="labelHeaderText" ID="Label9" runat="server" Text="Revenue Centers:" />
                                <span><i class="fa fa-question fa-lg" data-toggle="tooltip" data-placement="bottom" title="Revenue Centers the schedule will use, available locations tied to chargeable account type"></i></span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label10" runat="server" Text="Revenue Center:" />&nbsp;
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlGaltsLocations" runat="server" Width="180px" AutoPostBack="false" DataTextField="Name" DataValueField="LocationId">
                                </asp:DropDownList>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Display Value:" />&nbsp;
                            </td>
                            <td>
                                <asp:TextBox ID="txtGaltsLocationValue" runat="server" onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                <span><i class="fa fa-question fa-lg" data-toggle="tooltip" data-placement="bottom" title="The corresponding value that will be used when outputting to the file, this field is optional."></i></span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Button runat="server" ID="btnAddGaltsLocation" Text="Add Revenue Center" OnClick="btnAddGaltsLocation_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <telerik:RadGrid 
                                    ID="galtsLocationsRadGrid" 
                                    runat="server" 
                                    OnNeedDataSource="galtsLocationsRadGrid_NeedDataSource" 
                                    OnItemDataBound="galtsLocationsRadGrid_ItemDataBound" 
                                    OnItemCreated="galtsLocationsRadGrid_ItemCreated"
                                    Width="100%" 
                                    AllowSorting="True" 
                                    AutoGenerateColumns="False" 
                                    Skin="NEXTEP"
                                    PageSize="15"
		                            GridLines="Horizontal" 
                                    AllowPaging="true"
                                    AllowFiltering="True"
                                    OnItemCommand="galtsLocationsRadGrid_ItemCommand">
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight=""/>
                                    </ClientSettings>
                                    <MasterTableView ShowHeadersWhenNoRecords="true" EditMode="EditForms" DataKeyNames="GuestAccountLocalTypeScheduleLocationId">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="GuestAccountLocalTypeScheduleLocationId" ReadOnly="true" Visible="false">
				                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn UniqueName="deleteColumn">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="btnDeleteLocation" runat="server" CommandName="DeleteLocation" CommandArgument='<%# Eval("GuestAccountLocalTypeScheduleLocationId")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Revenue Center" UniqueName="revenueCenterColumn" AllowFiltering="true" >
                                                <ItemTemplate>
                                                      <asp:LinkButton ID="lnkConfigure" runat="server" CommandName="Edit" Text='<%# Eval("LocationName")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Display Value" UniqueName="displayColumn" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblGaltsLocationValue" runat="server" Text='<%# Eval("ComputedValue")%>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                        <NoRecordsTemplate>
                                            <div>No Revenue Centers Found</div> 
                                        </NoRecordsTemplate>
                                        <EditFormSettings EditFormType="Template">
                                              <FormTemplate>
                                                  <div class="col-lg-12">
                                                      <table width="100%">
                                                        <tr>
                                                            <td style="width:150px;">
                                                                <asp:Label ID="Label10" runat="server" Text="Revenue Center:" />&nbsp;
                                                            </td>
                                                            <td>
                                                                <asp:HiddenField ID="hdnGaltsScheduleLocationId" runat="server" Value='<%# Eval("GuestAccountLocalTypeScheduleLocationId")%>' />
                                                                <asp:Label ID="txtGaltsLocationName" runat="server" Text='<%# Eval("LocationName")%>'/>
                                                            </td>
                                                            <td style="width:150px;">
                                                                <asp:Label ID="Label2" runat="server" Text="Display Value:" />&nbsp;
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtGaltsLocationValue" runat="server" Text='<%# Eval("ComputedValue")%>' onblur="checkTextAreaMaxLength(this,event,'128');" onkeyDown="checkTextAreaMaxLength(this,event,'128');"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                          <tr>
                                                              <td colspan="4">
                                                                <asp:Button ID="btnUpdateLocation" CssClass="normalButton" runat="server" Text="Save" Width="80" CommandName="Update"  />
                                                                <asp:Button ID="btnCancelLocation" CssClass="normalButton" runat="server" Text="Cancel" Width="80" CommandName="SaveAll"  />
                                                              </td>
                                                          </tr>
                                                    </table>
                                                </div>
                                              </FormTemplate>
			                            </EditFormSettings>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                    </asp:Panel>
                </div>
                <div class="tab-pane" id="GuestAccountLocalTypeScheduleHistoryTab" style="overflow-y:scroll; max-height: 190px;" style="display:none;">
                    <h5 style="margin-left:15px;">Last 5</h5>
                    <telerik:RadGrid ID="rgScheduleLog_Old" runat="server" AutoGenerateColumns="false" GridLines="Horizontal" Skin="NEXTEP" EnableEmbeddedSkins="false"
                        AllowPaging="false" AllowSorting="false" AllowFilteringByColumn="false"> 
                        <MasterTableView DataKeyNames="EndDate, Result, ErrorMessage">
                            <Columns>
                                <telerik:GridBoundColumn DataField="EndDate" ReadOnly="true" Visible="true" HeaderText="Run Date"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Result" ReadOnly="true" Visible="true" HeaderText="Result"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ErrorMessage" ReadOnly="true" Visible="true" HeaderText="Job Info"></telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                    <h5 style="margin-left:15px;">Next 3</h5>
                    <telerik:RadGrid ID="rgScheduleLog_New" runat="server" AutoGenerateColumns="false" GridLines="Horizontal" Skin="NEXTEP" EnableEmbeddedSkins="false"
                        AllowPaging="false" AllowSorting="false" AllowFilteringByColumn="false">
                        <MasterTableView DataKeyNames="EndDate, Result, ErrorMessage">
                            <Columns>
                                <telerik:GridBoundColumn DataField="EndDate" ReadOnly="true" Visible="true" HeaderText="Run Date"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Result" ReadOnly="true" Visible="true" HeaderText="Result"></telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ErrorMessage" ReadOnly="true" Visible="true" HeaderText="Job Info"></telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </div>
            </div>
            <div>
                <asp:Button ID="btnSaveAll" CssClass="normalButton" runat="server" Text="Save" Width="80" CommandName="SaveAll" OnClick="btnSaveAll_Click" />
                <asp:Button ID="btnCancel" CssClass="normalButton" runat="server" Text="Cancel" Width="80" CommandName="Cancel" CausesValidation="false"></asp:Button>
            </div>
            

</div>

<script>
    $(document).ready(function () {
        $('[data-toggle="tooltip"]').tooltip();
    });
</script>