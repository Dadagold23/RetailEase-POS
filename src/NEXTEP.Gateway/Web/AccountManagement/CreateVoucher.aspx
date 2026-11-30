<%@ Page Title="Create Vouchers" Language="C#" AutoEventWireup="true" MasterPageFile="~/MynextepPage.Master" CodeBehind="CreateVoucher.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.CreateVoucher" %>

<%@ Register Src="GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>
<%@ Register Src="GuestAccountPrompt.ascx" TagName="GuestAccountPrompt" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">

    <style type="text/css">

        .existingAccountWrapper, .newAccountWrapper, .delimitedAccountWrapper{
            border: 1px solid #002454;
            border-radius: 10px;
            padding: 10px ;
            width: 75%;
            margin: 10px;
        }

        .col-md-12{
            margin-top: 5px;
        }


    </style>

    <script type="text/javascript">
        var pageIsDirty = true;

        window.onbeforeunload = confirmExit;
        function confirmExit() {

            if (pageIsDirty) {
                return "leaving page"; 
            }
                
        }

        function confirmBeforeCancelling() {
            if (confirm("Any changes you made may not be saved. Continue?")) {
                <%= Page.ClientScript.GetPostBackEventReference(btnCancel, string.Empty) %>;
            }
        }

        function checkForValidValue() {
            var voucherAmount = $("#ntbVoucherAmount").val();
            if (voucherAmount == null || voucherAmount == "") {
                return;
            }
            var dateValidation = $('#hfDatesValid').val();
            if (dateValidation == null || dateValidation == 'false')
            {
                return;
            }
            var grid = $find("<%= grdAccounts.ClientID %>");
            if (grid) {
                var len = grid.get_masterTableView().get_dataItems().length;
                if (!len || len == 0) {
                    return;
                }
            }
            else
            {
                return;
            }

            ShowLoading('Creating vouchers, Please Wait.', 100, this);
        }
         function showProcessing() {
            ShowLoading("Processing")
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

        function cmbAccountType_DropDownOpening(sender, args) {
            var grid = $find("<%= grdAccounts.ClientID %>");
            console.log(grid);
            if (grid) {
                var len = grid.get_masterTableView().get_dataItems().length;

                if (len && len > 0) {
                    if (!confirm("Changing the Account Voucher Type will clear any added guest accounts below. Continue?")) {
                        args.set_cancel(true);
                        return false;
                    }
                }
            }
        }
    </script>

    <div class="editorContainer">
        <div class="row">
            <div class="col-md-12">
                <div class="editorTitle">
                    <asp:Label ID="lblCreateNewVoucher" runat="server" Text="Create New Voucher" CssClass="editorTitleText"></asp:Label>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="150px" ID="lblVoucherDetails" Text="Voucher Details" runat="server" CssClass="labelHeaderText" />
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="150px" ID="lblVoucherAccountType" Text="Account Type: " runat="server" CssClass="labelText" />
                <uc1:GuestAccountTypePrompt runat="server" ID="ddlVoucherAccountType" DisplayText="Voucher Account Type:" ShowLabel="false" FilterBy="4" ReadOnly="true" OnOnIsLoaded="ddlVoucherAccountType_IsLoaded" OnOnSelectedIndexChanged="ddlVoucherAccountType_OnSelectedIndexChanged"/>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="150px" ID="lblVoucherAmount" Text="Voucher Amount:" runat="server" CssClass="labelText" />
                <telerik:RadNumericTextBox ClientIDMode="Static" ID="ntbVoucherAmount" runat="server" Type="Currency"
                    NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
                    MaxValue="10000.00" MinValue="0.01" CssClass="dataTextNumber" EnableEmbeddedSkins="false"
                    Skin="NEXTEP" Width="75px" />
                <asp:Label ID="lblVoucherAmountLimit" Text="($0.01 - $10,000.00)" runat="server" CssClass="labelText" />
                <asp:Label Width="75px" ID="lblVoucherAmountError" Text="* required" runat="server" CssClass="labelText Red" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ntbVoucherAmount" Display="Dynamic" ErrorMessage="Please enter a voucher amount."></asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="150px" ID="lblReasonCode" Text="Reason Code: " runat="server" CssClass="labelText" />
                <asp:DropDownList ID="ddlReasonCode" runat="server" Width="180px" CssClass="labelText" DataTextField="Code" DataValueField="GuestAccountLocalTypeLocationReasonCodeId"/>
            </div>
        </div>
        <asp:HiddenField ClientIDMode="Static" ID="hfDatesValid" runat="server" Value="true" />
        <div class="row">
            <div class="col-md-12">
			    <asp:Label Width="150px" ID="lblStartDateTime" Text="Start Date: " runat="server" CssClass="labelText" />
			    <telerik:RadDatePicker runat="server" ID="dpStartDateTime"  ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday" Width="180px" DateInput-ReadOnly="true" OnSelectedDateChanged="ValidateDates" AutoPostBack="true" AutoPostBackControl="Both">
                </telerik:RadDatePicker>
                <asp:Label Width="500px" ID="lblStartDateError" Text="" runat="server" CssClass="dataText Red" />
            </div>
		</div>

		<div class="row">
            <div class="col-md-12">
			    <asp:Label Width="150px" ID="lblExpDateTime" Text="Expiration Date: " runat="server" CssClass="labelText" />
			    <telerik:RadDatePicker runat="server" ID="dpExpDateTime"  ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday" Width="180px" DateInput-ReadOnly="true" OnSelectedDateChanged="ValidateDates" AutoPostBack="true" AutoPostBackControl="Both">
                </telerik:RadDatePicker>
                <asp:Label Width="500px" ID="lblExpDateError" Text="" runat="server" CssClass="dataText Red" />
            </div>
		</div>

        <div class="row">
            <div class="col-md-12">
			    <asp:Label Width="150px" ID="lblLimitValidTime" Text="Limit Usage Time: " runat="server" CssClass="labelText" />
                <asp:CheckBox ID="chkLimitValidTime" runat="server" AutoPostBack="true" Checked="False" CssClass="dataText"
                    OnCheckedChanged="chkLimitValidTime_Changed"/>
            </div>
		</div>

        <div id="divValidFromTime" runat="server" class="row">
            <div class="col-md-12">
			    <asp:Label Width="150px" ID="lblValidFromTime" Text="Valid From: " runat="server" CssClass="labelText" />
                    <telerik:RadTimePicker ID="tpValidFromTime" runat="server" DateInput-ReadOnly="true">
                        <TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:15:00" Columns="8"/>
                    </telerik:RadTimePicker>
                <asp:Label Width="500px" ID="lblValidFromError" Text="" runat="server" CssClass="dataText Red" />
            </div>
		</div>

		<div id="divValidToTime" runat="server" class="row">
            <div class="col-md-12">
			    <asp:Label Width="150px" ID="lblValidToTime" Text="Valid To: " runat="server" CssClass="labelText" />
                    <telerik:RadTimePicker ID="tpValidToTime" runat="server" DateInput-ReadOnly="true">
                        <TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:15:00" Columns="8"/>
                    </telerik:RadTimePicker>
                <asp:Label Width="500px" ID="lblValidToError" Text="" runat="server" CssClass="dataText Red" />
            </div>
		</div>      

        
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="150px" ID="lblUsage" Text="Usage Type: " runat="server" CssClass="labelText" />
                <asp:DropDownList ID="ddlUsage" runat="server" CssClass="labelText">
                    <asp:ListItem Selected="True" Text="Single Use" Value="0" />
                    <asp:ListItem Text="Multi Use" Value="1" />
                </asp:DropDownList>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="150px" ID="lblNotes" Text="Notes: " runat="server" CssClass="labelText" style="vertical-align: top;"/>
				<asp:TextBox ID="txtNotes" CssClass="dataText" MaxLength="300" TextMode="MultiLine" Rows="5" Width="500px" runat="server" onblur="checkTextAreaMaxLength(this,event,'300');" onkeyDown="checkTextAreaMaxLength(this,event,'300');" />
			</div>
        </div>
        
        <div class="column" id="divEmailDetails" runat="server" >
            <div class="row">
                <div class="col-md-12">
                    <div class="editorTitle">
                        <asp:Label ID="lblEmailText" runat="server" Text="Customize Email Text" CssClass="editorTitleText" />
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="lblEmailSubject" Text="Subject: " runat="server" CssClass="labelText" style="vertical-align: top;"/>
                    <asp:TextBox Width="500px" ID="txtEmailSubject" runat="server" CssClass="labelText" MaxLength="100" onblur="checkTextAreaMaxLength(this,event,'100');" onkeyDown="checkTextAreaMaxLength(this,event,'100');" />
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="lblEmailBody" Text="Body: " runat="server" CssClass="labelText" style="vertical-align: top;"/>
				    <asp:TextBox ID="txtEmailBody" CssClass="dataText" MaxLength="500" TextMode="MultiLine" Rows="5" Width="500px" runat="server" onblur="checkTextAreaMaxLength(this,event,'500');" onkeyDown="checkTextAreaMaxLength(this,event,'500');" />
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <asp:Button ID="btnPreviewEmail" runat="server" Text="Send Preview Email"  CssClass="labelText" OnClick="btnPreviewEmail_Click" OnClientClick="checkForValidValue();pageIsDirty = false;"/>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <div class="editorTitle">
                    <asp:Label ID="lblSelectAccounts" runat="server" Text="Select Accounts to Receive a Voucher" CssClass="editorTitleText" />
                </div>
            </div>
        </div>
        <div class="existingAccountWrapper">
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="lblSelectExistingAccount" Text="Select Existing Account: " runat="server" CssClass="labelText" />
                    <uc2:GuestAccountPrompt runat="server" ID="cmbGuestAccount" DisplayText="Voucher Account Type:" OnOnSelectedIndexChanged="ddlVoucherAccountType_OnSelectedIndexChanged"/>
                    <asp:Button ID="btnExistingAdd" runat="server" Text="Add"  CssClass="labelText" CausesValidation="false" OnClick="btnExistingAdd_Click"/>
                </div>
                <div class="col-md-12">
                    <asp:CheckBox ID="chkSelectExistingAccountAnonymous" runat="server" AutoPostBack="true" Checked="False" Text="Show Anonymous Accounts" CssClass="dataText"
                        OnCheckedChanged="chkSelectExistingAccountAnonymous_Changed"/>
			    </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="500px" ID="lblAddExistingError" Text="" runat="server" CssClass="labelText Red" />
			    </div>
            </div>
        </div>
        <div >
            <asp:Label Width="75%" ID="lblOr1" Text="OR" runat="server" style="text-align:center;" CssClass="labelHeaderText" />
        </div>
        <div class="newAccountWrapper">
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="500px" ID="lblGiveVoucher" Text="Give Voucher to a Guest" runat="server" CssClass="labelHeaderText" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="500px" ID="lblAccountPrefix" Text="All guest vouchers will have an account number starting with &quot;9999&quot;" runat="server" CssClass="labelText" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="lblEmail" Text="Email: " runat="server" CssClass="labelText" />
                    <asp:TextBox Width="300px" ID="txtEmail" runat="server" CssClass="labelText" MaxLength="512" />
                    <asp:Label Width="75px" ID="lblEmailRequired" Text="* required" runat="server" CssClass="labelText Red" />
                    <asp:Label Width="200px" ID="lblEmailError" Text="" runat="server" CssClass="labelText Red" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="lblFirstName" Text="First Name: " runat="server" CssClass="labelText" />
                    <asp:TextBox Width="200px" ID="txtFirstName" runat="server" CssClass="labelText" MaxLength="64"/>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="lblLastName" Text="Last Name: " runat="server" CssClass="labelText" />
                    <asp:TextBox Width="200px" ID="txtLastName" runat="server" CssClass="labelText" MaxLength="64"/>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="lblPhone" Text="Phone: " runat="server" CssClass="labelText" />
                    <telerik:RadMaskedTextBox ID="txtPhone" runat="server" Mask="(###)###-####" Width="100px" CssClass="dataText" />
                    <asp:Label Width="295px" ID="lblPhoneError" Text="" runat="server" CssClass="labelText Red" />
                    <asp:Button ID="btnNewAdd" runat="server" Text="Add"  CssClass="labelText" CausesValidation="false" OnClick="btnNewAdd_Click" OnClientClick="ShowLoadingEmails"/>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="500px" ID="lblAddNewError" Text="" runat="server" CssClass="labelText Red" />
			    </div>
            </div>
            <div id="divAddNewExistingInfo" runat="server" class="row">
                <div class="col-md-12">
                    <asp:Label Width="500px" ID="lblAddNewInfoUpdate" Text="" runat="server" CssClass="labelText" />
			    </div>
                <div class="col-md-12">
                    <asp:Button ID="btnAddNewUpdate" runat="server" Text="Update and Add"  CssClass="labelText" CausesValidation="false" OnClick="btnNewAddUpdate_Click"/>
                    <asp:Button ID="btnAddNewExisting" runat="server" Text="Add Existing"  CssClass="labelText" CausesValidation="false" OnClick="btnNewAddExisting_Click"/>
                    <asp:Button ID="btnAddNewCancel" runat="server" Text="Cancel"  CssClass="labelText" CausesValidation="false" OnClick="btnNewAddCancel_Click"/>
			    </div>
            </div>
        </div>
        <div >
            <asp:Label Width="75%" ID="lblOr2" Text="OR" runat="server" style="text-align:center;" CssClass="labelHeaderText" />
        </div>
        <div class="delimitedAccountWrapper">
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="150px" ID="Label4" Text="Delimited List of Emails: " runat="server" CssClass="labelText" />
                    <asp:TextBox Width="300px" ID="txtDelimitedEmail" runat="server" CssClass="labelText" onblur="checkTextAreaMaxLength(this,event,'3000');" onkeyDown="checkTextAreaMaxLength(this,event,'3000');" TextMode="MultiLine" Wrap="True"  />
                    <asp:Label Width="75px" ID="Label5" Text="* required" runat="server" CssClass="labelText Red" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Button ID="Button1" runat="server" Text="Add"  CssClass="labelText" CausesValidation="false" OnClick="btnDelimitedAdd_Click" OnClientClick="ShowLoadingEmails"/>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label Width="500px" ID="lblDelimitedError" Text="" runat="server" CssClass="labelText Red" />
			    </div>
            </div>
        </div>
        
        <div >
            <div >
                <telerik:RadGrid 
                    ID="grdAccounts" 
                    runat="server" 
                    Width="100%" 
                    AllowSorting="True" 
                    AutoGenerateColumns="False" 
                    Skin="NEXTEP"
		            GridLines="Horizontal" 
                    OnNeedDataSource="grdAccounts_NeedDataSource"
                    OnItemCommand="grdAccounts_ItemCommand">
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="true" SaveScrollPosition="false" ScrollHeight="" />
                        
                    </ClientSettings>
                    <MasterTableView ShowHeadersWhenNoRecords="true" DataKeyNames="Email" >
                        <SortExpressions>
                            <telerik:GridSortExpression FieldName="AccountNumber" SortOrder="Ascending" />
                        </SortExpressions>
                        <Columns>
                            <telerik:GridBoundColumn DataField="Email" ReadOnly="true" Visible="false"></telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn UniqueName="deleteColumn">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnDeleteGuestAccount" runat="server" CommandName="DeleteGuestAccount" CommandArgument='<%# Eval("Email")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn HeaderText="Account Number" DataField="AccountNumber" Visible="true"><HeaderStyle Width="32%" /> </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn HeaderText="Name" DataField="Name" Visible="true"><HeaderStyle Width="32%" /> </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn HeaderText="Email" DataField="Email" Visible="true"><HeaderStyle Width="32%" /> </telerik:GridBoundColumn>
                        </Columns>
                        <NoRecordsTemplate>
                            <div>No accounts have been added yet</div> 
                        </NoRecordsTemplate>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <asp:CheckBox ID="chkEmailOnCreation" runat="server" Checked="True" Text="&nbsp; Email On Creation" CssClass="dataText" />
                <asp:CheckBox ID="chkEmailMe" runat="server" Checked="False" Text="&nbsp; Email Me" CssClass="dataText" />
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="500px" ID="lblError" Text="" runat="server" CssClass="labelText Red" />
            </div>
        </div>
        
        <div class="row">
            <div class="col-md-12">
                <asp:Button ID="btnCreateVouchers" runat="server" Text="Create Vouchers"  CssClass="labelText" OnClick="btnCreateVouchers_Click" OnClientClick="checkForValidValue();pageIsDirty = false;" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="labelText" OnClick="btnCancel_Click" Visible="False"/>
                <asp:Button ID="btnCancelClient" runat="server" Text="Cancel" CausesValidation="false" CssClass="labelText" OnClientClick="confirmBeforeCancelling()"/>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ntbVoucherAmount" Display="Dynamic" ErrorMessage="Please enter a voucher amount."></asp:RequiredFieldValidator>
                <asp:Label Width="500px" ID="lblStartDateError2" Text="" runat="server" CssClass="dataText Red" />
                <asp:Label Width="500px" ID="lblExpDateError2" Text="" runat="server" CssClass="dataText Red" />
                <asp:Label Width="500px" ID="lblValidFromError2" Text="" runat="server" CssClass="dataText Red" />
                <asp:Label Width="500px" ID="lblValidToError2" Text="" runat="server" CssClass="dataText Red" />
                <asp:Label Width="200px" ID="lblEmailError2" Text="" runat="server" CssClass="labelText Red" />
                <asp:Label Width="295px" ID="lblPhoneError2" Text="" runat="server" CssClass="labelText Red" />
            </div>
        </div>
    </div>


</asp:Content>

