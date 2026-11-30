<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ChargeableAccountTypeLocationSettingsEditForm.ascx.cs" Inherits="NEXTEP.Gateway.Web.Account.ChargeableAccountTypeLocationSettingsEditForm" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register TagPrefix="uc" TagName="SchedulePicker" Src="~/WebControls/SchedulePicker.ascx" %>

<link href="//netdna.bootstrapcdn.com/font-awesome/4.0.3/css/font-awesome.css" rel="stylesheet">
<script type="text/javascript">
    $(document).ready(function () {
        var gatlTabName = $("[id*=gatlTabName]").val();
        $('#settingsTabs a[href="#' + gatlTabName + '"]').tab('show');

        $("#settingsTabs.nav-tabs a").click(function () {
            $("[id*=gatlTabName]").val($(this).attr("href").replace("#", ""));
        });

        var importSettingsId = $("[id*=txtGuestAccountLocalTypeImportSettingsId]").val();
        var exportSettingsId = $("[id*=txtGuestAccountLocalTypeExportSettingsId]").val();
        var voucherImportSettingsId = $("[id*=txtGuestAccountLocalTypeVoucherImportSettingsId]").val();
        if (importSettingsId == "") {
            var importTabLink = $('#settingsTabs a[href="#ImportTab"]');
            importTabLink.parent().css("display", "none");
            $("#ImportTab").css("display", "none");
        }
        if (exportSettingsId == "") {
            var exportTabLink = $('#settingsTabs a[href="#ExportTab"]');
            exportTabLink.parent().css("display", "none");
            $("#ExportTab").css("display", "none");
        }
        if (importSettingsId == "" && exportSettingsId == "" && voucherImportSettingsId == "") {
            var scheduleTabLink = $('#settingsTabs a[href="#ScheduleTab"]');
            scheduleTabLink.parent().css("display", "none");
            $("#ScheduleTab").css("display", "none");

            var scheduleLogTabLink = $('#settingsTabs a[href="#LogTab"]');
            scheduleLogTabLink.parent().css("display", "none");
            $("#LogTab").css("display", "none");
  
        }

        var importCheck = $("[id*=cbxImport]").is(':checked');
        var importSettingsDiv = $("[id*=importScheduleSettings]");

        if (importCheck == true) {
            importSettingsDiv.show();
        }
        else {
            importSettingsDiv.hide();
        }

        var exportCheck = $("[id*=cbxExport]").is(':checked');
        var exportSettingsDiv = $("[id*=exportScheduleSettings]");

        if (exportCheck == true) {
            exportSettingsDiv.show();
        }
        else {
            exportSettingsDiv.hide();
        }

        var voucherImportCheck = $("[id*=cbxVoucherImport]").is(':checked');
        var voucherImportSettingsDiv = $("[id*=voucherImportScheduleSettings]");

        if (voucherImportCheck == true) {
            voucherImportSettingsDiv.show();
        }
        else {
            voucherImportSettingsDiv.hide();
        }

        $("[id*=cbxImport]").change(function () {
            var importCheck = $("[id*=cbxImport]").is(':checked');
            var importSettingsDiv = $("[id*=importScheduleSettings]");

            if (importCheck == true) {
                importSettingsDiv.show();
            }
            else {
                importSettingsDiv.hide();
            }
        });

        $("[id*=cbxExport").change(function () {
            var exportCheck = $("[id*=cbxExport]").is(':checked');
            var exportSettingsDiv = $("[id*=exportScheduleSettings]");

            if (exportCheck == true) {
                exportSettingsDiv.show();
            }
            else {
                exportSettingsDiv.hide();
            }
        });

        $("[id*=cbxVoucherImport").change(function () {
            var voucherImportCheck = $("[id*=cbxVoucherImport]").is(':checked');
            var voucherImportSettingsDiv = $("[id*=voucherImportScheduleSettings]");

            if (voucherImportCheck == true) {
                voucherImportSettingsDiv.show();
            }
            else {
                voucherImportSettingsDiv.hide();
            }
        });

        $("#<%= ddlDiscounts.ClientID%>").on("change", function () {
            $('#<%= ddlPriceLevelNames.ClientID%>').val("");
        });

        $("#<%= ddlPriceLevelNames.ClientID%>").on("change", function () {
            $('#<%= ddlDiscounts.ClientID%>').val("");
        });
    });

    function AddExporttWord(maxLength) {
        var exportDDL = $('select[data-name="ddlExport"]');
        var textToAppend = exportDDL.val();

        var controlToAppendTextTo = $('input[data-name="txtExport"]')
        var currentText = controlToAppendTextTo.val();

        controlToAppendTextTo.val((currentText + textToAppend).substring(0, maxLength));
    }

    function AddImportWord(maxLength) {
        var importDDL = $('select[data-name="ddlImport"]');
        var textToAppend = importDDL.val();

        var controlToAppendTextTo = $('input[data-name="txtImport"]')
        var currentText = controlToAppendTextTo.val();

        controlToAppendTextTo.val((currentText + textToAppend).substring(0, maxLength));
    }

    function AddVoucherImportWord(maxLength) {
        var importDDL = $('select[data-name="ddlVoucherImport"]');
        var textToAppend = importDDL.val();

        var controlToAppendTextTo = $('input[data-name="txtVoucherImport"]')
        var currentText = controlToAppendTextTo.val();

        controlToAppendTextTo.val((currentText + textToAppend).substring(0, maxLength));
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
<asp:HiddenField ID="gatlTabName" runat="server" />
<div class="editorContainer">
            <ul id="settingsTabs"  class="nav nav-tabs">
			    <li><a href="#PriceLevelTab" data-toggle="tab">Price Level</a></li>
			    <li id="DailyLimitTabLink" runat="server"><a href="#DailyLimitTab" data-toggle="tab">Daily Limit</a></li>
			    <li><a href="#ImportTab" data-toggle="tab">Import</a></li>
			    <li><a href="#ExportTab" data-toggle="tab">Export</a></li>
			    <li id="VoucherImportTabLink" runat="server"><a href="#VoucherImportTab" data-toggle="tab">Voucher Import</a></li>
                <li><a href="#ScheduleTab" data-toggle="tab">Schedule</a></li>
                <li><a href="#LogTab" data-toggle="tab">Schedule Log</a></li>
		    </ul>
            <div id="tabPanels" style="min-height:200px; background-color:white;border: 1px solid #ddd; border-bottom-color: transparent; border-top-color:transparent;" class="tab-content clearfix">
                <div class="tab-pane" id="PriceLevelTab">
                    <div class="col-lg-12">
                        
                        <table>
                            <tr>
                                <td>Select A Price Level</td>
                                <td><asp:DropDownList ID="ddlPriceLevelNames" runat="server" CssClass="dataText" Width="100px" Visible="true"></asp:DropDownList></td>
                            </tr>
                        </table>
                        <br />
                        <asp:Label CssClass="labelHeaderText" ID="Label5" runat="server" Text="Item pricing by revenue center. All order item pricing for the revenue center listed will be adjusted to use the selected price level if it is available." />
                    </div>
                    <div class="col-lg-12"  id="divDiscounts" runat="server">
                        <br />
                        <table>
                            <tr>
                                <td>Select A Discount</td>
                                <td><asp:DropDownList ID="ddlDiscounts" runat="server" CssClass="dataText" Width="150px" Visible="true"></asp:DropDownList></td>
                            </tr>
                        </table>
                        <br />
                        <asp:Label CssClass="labelHeaderText" ID="Label2" runat="server" Text="Item discount pricing by revenue center. All order item pricing for the revenue center listed will be adjusted to use the selected discount if it is available." />
                    </div>
                </div>                
                <div class="tab-pane" id="DailyLimitTab">
                    <div class="col-lg-12">
                        <table>
                            <tr>
                                <td>Inclining Daily Balance Override</td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtIncDailyBalanceOverride" Skin=""
                                        runat="server"
                                        Type="Currency"
                                        NumberFormat-DecimalDigits="2"
                                        NumberFormat-KeepTrailingZerosOnFocus="false"
                                        MaxLength="7"
                                        MaxValue="9999"
                                        MinValue="0"
                                        CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                                        Width="180px"
                                         />
                                </td>
                            </tr>
                        </table>
                        <br />
                        <asp:Label CssClass="labelHeaderText" ID="Label6" runat="server" Text="Override the daily balance for this revenue center for this account type." />
                    </div>
                </div>
			    <div class="tab-pane" id="ImportTab">
                    <div class="col-lg-12">
                        <asp:HiddenField ID="txtGuestAccountLocalTypeImportSettingsId" runat="server" />
                        <asp:BulletedList ID="blImportErrors" runat="server" CssClass="labelText Red">
                        </asp:BulletedList>
                        <asp:Table runat="server" style="width:100%">
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Type</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:DropDownList ID="ddlImportFtpType" runat="server">
                                        <asp:ListItem Text="FTP"  Value="0"></asp:ListItem>
                                        <asp:ListItem Text="FTPS"  Value="1"></asp:ListItem>
                                        <asp:ListItem Text="SFTP (Secure Shell)"  Value="2"></asp:ListItem>
                                </asp:DropDownList>
                                    </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Server</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:TextBox ID="txtImportFTPServer" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell runat="server">Port</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="txtImportFTPPort" onkeypress="return isNumberKey(event);" runat="server" Width="50"></asp:TextBox><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Generally Port 21 is used for FTP, Port 990 for FTPS, and Port 22 for SFTP but they may vary."></i></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">File Path</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="txtImportFilePath" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Username</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="textImportFTPUsername" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Password</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="textImportFTPPassword" runat="server" TextMode="Password" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">Filename Format</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:TextBox ID="txtImportFilenameFormat" runat="server" OnTextChanged="txtImportFilenameFormat_TextChanged" data-name="txtImport" Width="100%" onblur="checkTextAreaMaxLength(this,event,'100');" onkeyDown="checkTextAreaMaxLength(this,event,'100');"></asp:TextBox><br />
                                    <asp:DropDownList ID="ddlImportReservedWords" runat="server" data-name="ddlImport"></asp:DropDownList>
                                    <asp:Button ID="btnImportAddReservedWord" runat="server" OnClientClick="AddImportWord(100); return false;" Text="Insert" />
                                </asp:TableCell>
                            </asp:TableRow>

                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">File Format Override</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:DropDownList ID="ddlImportOverrideFileType" runat="server"></asp:DropDownList>
                                    <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Selecting a value will override to the Account Type's default import format."></i></span>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">Sample Filename</asp:TableCell>
                                <asp:TableCell runat="server"><asp:Label ID="lblImportSampleFilename" runat="server"></asp:Label></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow ID="EnableEncryptedImportRow" runat="server">
                                <asp:TableCell runat="server">Enable Encrypted Import</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:Label ID="lblEnableEncryptedImport" runat="server"></asp:Label>
                                    <asp:CheckBox ID="chkBoxEnableEncryptedImport" runat="server" />
                                    <asp:Label ID="enableEncryptedImportToolTip" runat="server"><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Checking this box will allow the submission of an encrypted import file."></i></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server"><br /><asp:Button ID="btnRunImportNow" runat="server" Text="Run Import Now" OnClick="btnRunImportNow_Click" />&nbsp;<asp:Label ID="lblImportSuccess" runat="server" Text="Success" Visible="false" CssClass="success"></asp:Label><br /></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" colspan="2"><asp:Label CssClass="warning" ID="lblFTPImportValidationError" runat="server"></asp:Label></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </div>
                </div>
			    <div class="tab-pane" id="ExportTab">
                    <div class="col-lg-12">
                        <asp:HiddenField ID="txtGuestAccountLocalTypeExportSettingsId" runat="server" />
                        <asp:Panel ID="pnlResetInclining" runat="server">
                            <asp:Label ID="resetIncliningBlance" runat="server">Reset Inclining Balance?</asp:Label>  
                            <asp:CheckBox ID="cbxResetInclining" runat="server" Checked="false"  />
                            <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Selecting will reset the Inclining Balance each time the export is performed (both scheduled and run Manually)."></i></span>
                        </asp:Panel>
                        <table style="width:100%">
                            <tr >
                                <td>FTP Type</td>
                                <td><asp:DropDownList ID="ddlExportFtpType" runat="server">
                                        <asp:ListItem Text="FTP"  Value="0"></asp:ListItem>
                                        <asp:ListItem Text="FTPS"  Value="1"></asp:ListItem>
                                        <asp:ListItem Text="SFTP (Secure Shell)"  Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </tr>
                            <tr>
                                <td>FTP Server</td>
                                <td><asp:TextBox ID="txtExportFTPServer" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox></td>
                                <td>Port</td>
                                <td><asp:TextBox ID="txtExportFTPPort" onkeypress="return isNumberKey(event);" runat="server" Width="50" ></asp:TextBox><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Generally Port 21 is used for FTP, Port 990 for FTPS, and Port 22 for SFTP but they may vary."></i></td>
                            </tr>
                            <tr>
                                <td>File Path</td>
                                <td><asp:TextBox ID="txtExportFilePath" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>FTP Username</td>
                                <td><asp:TextBox ID="textExportFTPUsername" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>FTP Password</td>
                                <td><asp:TextBox ID="textExportFTPPassword" runat="server" TextMode="Password" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>Filename Format</td>
                                <td>
                                    <asp:TextBox ID="txtExportFilenameFormat" runat="server" OnTextChanged="txtExportFilenameFormat_TextChanged" data-name="txtExport" Width="100%" onblur="checkTextAreaMaxLength(this,event,'100');" onkeyDown="checkTextAreaMaxLength(this,event,'100');"></asp:TextBox><br />
                                    <asp:DropDownList ID="ddlExportReservedWords" runat="server" data-name="ddlExport"></asp:DropDownList>
                                    <asp:Button ID="btnExportAddReservedWord" runat="server" OnClientClick="AddExporttWord(); return false;" Text="Insert" />
                                </td>
                            </tr>
                            <tr>
                                <td>File Format Override</td>
                                <td>
                                    <asp:DropDownList ID="ddlExportOverrideFileType" runat="server"></asp:DropDownList>
                                    <span><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Selecting a value will override to the Account Type's default export format."></i></span>
                                </td>
                            </tr>
                            <tr>
                                <td>Sample Filename</td>
                                <td><asp:Label ID="lblExportSampleFilename" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <br />
                                    <asp:Button ID="btnRunExportNow" runat="server" Text="Run Export Now" OnClick="btnRunExportNow_Click" />
                                    &nbsp;<asp:Label ID="lblExportSuccess" runat="server" Text="Success" Visible="false" CssClass="success"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblExportDateTitle" runat="server" Text="Select Start/End Dates For Manual Run:"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text="Start Date:"></asp:Label>
                                    <telerik:RadDatePicker runat="server" ID="txtExportStartDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="End Date:"></asp:Label>
                                    <telerik:RadDatePicker runat="server" ID="txtExportEndDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="exportRunNowStartTimeLabel" runat="server" Text="Start Time:"></asp:Label>
                                    <asp:DropDownList ID="ddlExportRunNowStartTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                </td>
                                <td>
                                    <asp:Label ID="exportRunNowEndTimeLabel" runat="server" Text="End Time:"></asp:Label>
                                    <asp:DropDownList ID="ddlExportRunNowEndTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2"><br />
                                    <asp:Label CssClass="warning" ID="lblFTPExportValidationError" runat="server"></asp:Label></td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="tab-pane" id="VoucherImportTab">
                    <div class="col-lg-12">
                        <asp:HiddenField ID="txtGuestAccountLocalTypeVoucherImportSettingsId" runat="server" />
                        <asp:BulletedList ID="blVoucherImportErrors" runat="server" CssClass="labelText Red">
                        </asp:BulletedList>
                        <asp:Table runat="server" style="width:100%">
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Type</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:DropDownList ID="ddlVoucherImportFtpType" runat="server">
                                        <asp:ListItem Text="FTP"  Value="0"></asp:ListItem>
                                        <asp:ListItem Text="FTPS"  Value="1"></asp:ListItem>
                                        <asp:ListItem Text="SFTP (Secure Shell)"  Value="2"></asp:ListItem>
                                </asp:DropDownList>
                                    </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Server</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:TextBox ID="txtVoucherImportFTPServer" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell runat="server">Port</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="txtVoucherImportFTPPort" onkeypress="return isNumberKey(event);" runat="server" Width="50"></asp:TextBox><i class="fa fa-question fa-lg" data-toggle="tooltip" title="Generally Port 21 is used for FTP, Port 990 for FTPS, and Port 22 for SFTP but they may vary."></i></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">File Path</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="txtVoucherImportFilePath" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');"></asp:TextBox></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Username</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="textVoucherImportFTPUsername" runat="server" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">FTP Password</asp:TableCell>
                                <asp:TableCell runat="server"><asp:TextBox ID="textVoucherImportFTPPassword" runat="server" TextMode="Password" onblur="checkTextAreaMaxLength(this,event,'256');" onkeyDown="checkTextAreaMaxLength(this,event,'256');" autocomplete="new-password"></asp:TextBox></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">Filename Format</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:TextBox ID="txtVoucherImportFilenameFormat" runat="server" OnTextChanged="txtVoucherImportFilenameFormat_TextChanged" data-name="txtVoucherImport" Width="100%" onblur="checkTextAreaMaxLength(this,event,'100');" onkeyDown="checkTextAreaMaxLength(this,event,'100');"></asp:TextBox><br />
                                    <asp:DropDownList ID="ddlVoucherImportReservedWords" runat="server" data-name="ddlVoucherImport"></asp:DropDownList>
                                    <asp:Button ID="btnVoucherImportAddReservedWord" runat="server" OnClientClick="AddVoucherImportWord(100); return false;" Text="Insert" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">File Type</asp:TableCell>
                                <asp:TableCell runat="server">
                                    <asp:DropDownList ID="ddlVoucherImportFileType" runat="server">
                                        <asp:ListItem Text="Comma Delimited (.csv)"  Value="csv"></asp:ListItem>
                                        <asp:ListItem Text="Tab Delimited (.txt)"  Value="txt"></asp:ListItem>
                                </asp:DropDownList>
                                    </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server">Sample Filename</asp:TableCell>
                                <asp:TableCell runat="server"><asp:Label ID="lblVoucherImportSampleFilename" runat="server"></asp:Label></asp:TableCell>
                            </asp:TableRow>              
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server"><br /><asp:Button ID="btnRunVoucherImportNow" runat="server" Text="Run Voucher Import Now" OnClick="btnRunVoucherImportNow_Click" />&nbsp;<br /><asp:Label ID="lblVoucherImportSuccess" runat="server" Text="Success" Visible="false" CssClass="success"></asp:Label><br /></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" colspan="2"><asp:Label CssClass="warning" ID="lblFTPVoucherImportValidationError" runat="server"></asp:Label></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </div>
                </div>
			    <div class="tab-pane" id="ScheduleTab">
                    <div class="col-lg-12">
                        <asp:Panel ID="pnlImportSchedule" runat="server" Visible="false">
                            <table>
                                <tr>
                                    <td><asp:Label CssClass="labelHeaderText" ID="lblImportSettings" runat="server" Text="Import Settings:" /></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtImportScheduleJobId" runat="server" Visible="false"></asp:TextBox>
                                        <asp:CheckBox ID="cbxImport" runat="server" Text="Schedule Import?" /><br />
                                        <asp:Panel ID="importScheduleSettings" runat="server">
                                            <asp:Label ID="lblImportStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="100px" />
                                            <asp:DropDownList ID="ddlImportStartTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                            <uc:SchedulePicker ID="importSchedulePicker" runat="server" AlwaysDisplayAdvanced="true" />
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlExportSchedule" runat="server" Visible="false">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label CssClass="labelHeaderText" ID="Label1" runat="server" Text="Export Settings:" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtExportScheduleJobId" runat="server" Visible="false"></asp:TextBox>
                                        <asp:CheckBox ID="cbxExport" runat="server" Text="Schedule Export?" /><br />
                                        <asp:Panel ID="exportScheduleSettings" runat="server">
                                            <asp:Label ID="lblExportStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="100px" />
                                            <asp:DropDownList ID="ddlExportStartTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                            <uc:SchedulePicker ID="exportSchedulePicker" runat="server" AlwaysDisplayAdvanced="true"/>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlVoucherImportSchedule" runat="server" Visible="false">
                            <table>
                                <tr>
                                    <td><asp:Label CssClass="labelHeaderText" ID="lblVoucherImportSettings" runat="server" Text="Voucher Import Settings:" /></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtVoucherImportScheduleJobId" runat="server" Visible="false"></asp:TextBox>
                                        <asp:CheckBox ID="cbxVoucherImport" runat="server" Text="Schedule Voucher Import?" /><br />
                                        <asp:Panel ID="voucherImportScheduleSettings" runat="server">
                                            <asp:Label ID="lblVoucherImportStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="100px" />
                                            <asp:DropDownList ID="ddlVoucherImportStartTime" runat="server" CssClass="dataText"></asp:DropDownList>
                                            <uc:SchedulePicker ID="voucherImportSchedulePicker" runat="server" AlwaysDisplayAdvanced="true" />
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </div>
                </div>
                <div class="tab-pane" id="LogTab" style="overflow-y:scroll; max-height: 190px;">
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