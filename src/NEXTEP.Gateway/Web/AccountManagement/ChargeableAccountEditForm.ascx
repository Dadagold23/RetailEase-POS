<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ChargeableAccountEditForm.ascx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.ChargeableAccountEditForm" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<script type="text/javascript">
    function AttributeNameSelected(sender, ev) {

        try {
            var typeID = $('#TypeID').val();
            var extValue = $find('extValue');
            extValue.set_contextKey(ev.get_text() + '::' + typeID);
            extValue.get_element().value = '';
        } catch (e) {
            window.console && console.log(e.Message);
        }
    }

    function AttributeValueFocus(txt) {
        try {
            var typeID = $('#TypeID').val();
            var extName = $find('extName');
            var extValue = $find('extValue');
            extValue.set_contextKey(extName.get_element().value + '::' + typeID);
        } catch (e) {
            window.console && console.log(e.Message);
        }
    }

    function transferAccount() {
        var url = 'TransferAccount.aspx?galid=' + <%=this.GuestAccountLocalId%>
            + '&gaid=' + <%=this.GuestAccountId %>;

        window.radopen(url);
    }

    function editVoucher(grid, args) {
        var voucherID = args._dataKeyValues.VoucherId;
        var url = 'EditVouchers.aspx?id=' + voucherID;
        window.location = url;
        //window.radopen(url);
    }

</script>

	<telerik:RadWindowManager ID="radWindow" runat="server" Modal="true" EnableShadow="true" Animation="Fade" DestroyOnClose="true" 
            VisibleStatusbar="false" Height="420px" Width="450px" 
        Behaviors="Close, Move, Resize" BackColor="#E9E9E9" IconUrl="~/favicon.ico">
	</telerik:RadWindowManager>


<div class="row">
    <div class="col-md-6">
        <table style="text-align: left">
            <tr>
                <td colspan="2">
                    <asp:Label ID="Label9" runat="server" Text="Chargeable Account Details:" CssClass="labelHeaderText"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblNum" runat="server" Text="Account #:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtNumber" runat="server" CssClass="dataText" MaxLength="50" Width="220px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNumber" CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Account # is Required." EnableClientScript="false"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblType" runat="server" Text="Type:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                    <uc1:GuestAccountTypePrompt runat="server" ID="atpType" DisplayText="Account Type:" ShowLabel="false" OnOnSelectedIndexChanged="atpType_OnSelectedIndexChanged" />
                </td>
            </tr>
            <tr>
                <td style="width: 150px">
                    <asp:Label ID="lblPin" runat="server" Text="PIN:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtPin" runat="server" CssClass="dataText" MaxLength="32" Width="220px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Status:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlStatus" runat="server">
                        <asp:ListItem Value="0" Text="Active"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Locked"></asp:ListItem>
                        <asp:ListItem Value="2" Text="Archived"></asp:ListItem>
                        <asp:ListItem Value="3" Text="Pending"></asp:ListItem>
                        <asp:ListItem Value="4" Text="Deactivated"></asp:ListItem>
                        <asp:ListItem Value="5" Text="Pending Account Activation"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
             <tr>
                <td style="width: 150px">
                    <asp:Label ID="lblExpirationDate" runat="server" Text="Expiration Date:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                     <telerik:RadDatePicker runat="server" ID="txtExpirationDate"  ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday" Width="180px" MinDate="<%# DateTime.Today.Date %>" />
                </td>
            </tr>
        </table>
    </div>
    <div class="col-md-6">
        <asp:Panel ID="tabAttributes" runat="server" Visible="true" >
		    <div class="editorTitle">
			    <asp:Label ID="Label14" runat="server" Text="Attributes" CssClass="editorTitleText"></asp:Label>
		    </div>
            <div id="divEditorFooter" runat="server" class="editorfooter">
                <input type="hidden" id ="TypeID" value="<%# LocalTypeId %>" />
                <div class="text-left">
                <asp:Label ID="lblErrorText" runat="server" Visible="false" CssClass="dataText Red" /></div>
			    <asp:Label ID="Label16" runat="server" Text="Name:" CssClass="labelText" />&nbsp;
			    <asp:TextBox ID="txtAttributeName" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>&nbsp;
			    <asp:Label ID="Label18" runat="server" Text="Value:" CssClass="labelText" />&nbsp;
			    <asp:TextBox ID="txtAttributeValue" onFocus="javascript:AttributeValueFocus(this);" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>&nbsp;
			    <asp:Button ID="btnAddAttribute" runat="server"  Text="Add Attribute" Width="100px" OnClick="btnAddAttribute_Click" />
			    <cc1:AutoCompleteExtender
                    ServicePath="GuestAccountMaintService.asmx"
                    ServiceMethod="GetCompanyAttributeNamesContext"
                    MinimumPrefixLength="2"
                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                    UseContextKey ="true" ContextKey="<%# LocalTypeId %>"
                    TargetControlID="txtAttributeName"
                    ID="extName" BehaviorID="extName" runat="server" FirstRowSelected = "false"
                    OnClientItemSelected="AttributeNameSelected" >
                </cc1:AutoCompleteExtender>
                <cc1:AutoCompleteExtender 
                    ServicePath="GuestAccountMaintService.asmx"
                    ServiceMethod="GetCompanyAttributeValuesContext"
                    MinimumPrefixLength="2"
                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                    UseContextKey ="true" ContextKey=""
                    TargetControlID="txtAttributeValue"
                    ID="extValue" BehaviorID="extValue" runat="server" FirstRowSelected = "false">
                </cc1:AutoCompleteExtender>
		    </div>
			<telerik:RadGrid ID="dgAttributes" runat="server" OnItemCommand="dgAttributes_ItemCommand" OnNeedDataSource="dgAttributes_NeedDataSource" >
				<MasterTableView DataKeyNames="GuestAccountLocalAttributeId" ShowHeadersWhenNoRecords="true" AutoGenerateColumns="False" EditMode="InPlace">
					<Columns>
                        <telerik:GridEditCommandColumn ItemStyle-Width="150" ButtonType="PushButton"></telerik:GridEditCommandColumn>
                        <telerik:GridBoundColumn UniqueName="GuestAccountLocalAttributeId" DataField="GuestAccountLocalAttributeId" Visible="false" HeaderText="GuestAccountLocalAttributeId"></telerik:GridBoundColumn>
						<telerik:GridBoundColumn ItemStyle-HorizontalAlign="Left" UniqueName="Name" DataField="Name" HeaderText="Name" ReadOnly="true">
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn ItemStyle-HorizontalAlign="Left" UniqueName="Value" DataField="Value" HeaderText="Value">
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
                                <asp:LinkButton ID="btnAttributeDelete" runat="server" CausesValidation="False" CommandName="DeleteAttribute" Text='Delete' CommandArgument='<%# Eval("GuestAccountLocalAttributeId")%>' ForeColor="#1B3E91" AlternateText="Remove" >
                                    <img src="../../Images/Delete.png" alt="delete" />
                                </asp:LinkButton>

								<%--<asp:ImageButton ID="btnAttributeDelete" runat="server" CommandName="DeleteAttribute" CommandArgument='<%# Eval("GuestAccountLocalAttributeId")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>--%>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Right" Width="50px" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
			<telerik:RadGrid ID="dgSecondaryAttributes" runat="server" OnNeedDataSource="dgSecondaryAttributes_NeedDataSource" >
				<MasterTableView DataKeyNames="GuestAccountLocalAttributeId" ShowHeadersWhenNoRecords="true" AutoGenerateColumns="False" EditMode="InPlace">
					<Columns>
                        <telerik:GridBoundColumn UniqueName="GuestAccountLocalAttributeId" DataField="GuestAccountLocalAttributeId" Visible="false" HeaderText="GuestAccountLocalAttributeId"></telerik:GridBoundColumn>
						<telerik:GridBoundColumn ItemStyle-HorizontalAlign="Left" UniqueName="Name" DataField="Name" HeaderText="Name" ReadOnly="true">
						</telerik:GridBoundColumn>
						<telerik:GridBoundColumn ItemStyle-HorizontalAlign="Left" UniqueName="Value" DataField="Value" HeaderText="Value">
						</telerik:GridBoundColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>

	    </asp:Panel>
    </div>
</div>
<div class="row">
    <div class="col-md-12">
        <asp:Panel ID="pnlInclining" runat="server">
            <br />
            <table style="text-align: left">
                <tr>
                    <td colspan="2">
                        <asp:Label ID="Label6" runat="server" Text="Inclining Balance Details:" CssClass="labelHeaderText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Default Balance Limit:" CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblIncLImit" runat="server" Text="" CssClass="labelHeaderText default-limit-label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 150px">
                        <asp:Label ID="Label3" runat="server" Text="Override Balance Limit:" CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblNoLimitOverride" CssClass="override-default-limit-label" runat="server">No Limit</asp:Label>
                        <telerik:RadNumericTextBox ID="txtIncBalanceLimit" Skin=""
                            runat="server"
                            Type="Currency"
                            NumberFormat-DecimalDigits="2"
                            NumberFormat-KeepTrailingZerosOnFocus="false"
                            MaxLength="10"
                            MinValue="0"
                            CssClass="dataTextNumber inclining-balance-override-default-limit-input" EnabledStyle-CssClass="dataTextNumber"
                            Width="150px" />
                    </td>
                </tr>

            </table>
            <asp:Panel ID="pnlIncliningCredit" runat="server">
                <br />
                <table style="text-align: left">
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="Label5" runat="server" Text="Credit this Account:" CssClass="labelHeaderText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="Label7" runat="server" Text="Adding credit to an inclining balance account will decrease the current outstanding balance." CssClass="labelText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 150px">
                            <asp:Label ID="Label4" runat="server" Text="Current Balance:" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblIncCUrrentBalance" runat="server" Text="" CssClass="labelHeaderText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 150px">
                            <asp:Label ID="Label8" runat="server" Text="Credit Amount:" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtInclCreditAmount" Skin=""
                                runat="server"
                                Type="Currency"
                                NumberFormat-DecimalDigits="2"
                                NumberFormat-KeepTrailingZerosOnFocus="false"
                                MaxLength="10"
                                MinValue="0"
                                CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                                Width="150px" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 150px">
                            <asp:Label ID="Label10" runat="server" Text="Note:" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtInclNotes" runat="server" CssClass="dataText" MaxLength="128" Width="220px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Button ID="btnCreditAccount" Width="120px" Text="Credit Account" OnClientClick="if (confirm('This will add credit to the account and decrease the current outstanding balance. Continue?')) {ShowLoading('Processing, Please Wait.', 100, this); return true;} else { return false;}" runat="server" OnClick="btrIncCreditAccount_Click" />
                        </td>
                    </tr>
                </table>
                <br />
            </asp:Panel>
        </asp:Panel>
    </div>
</div>
<div class="row">
<div class="col-md-12">
    <asp:Panel ID="pnlDeclining_new" runat="server">
        <br />
        <table style="text-align: left; width: 100%">
            <tr>
                <td colspan="2">
                    <asp:Label ID="Label11" runat="server" Text="Declining Balance Details:" CssClass="labelHeaderText"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 150px">
                    <asp:Label ID="Label15" runat="server" Text="Max Account Balance:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblDecliningLimit" runat="server" Text="" CssClass="labelHeaderText"></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>
</div>
</div>
<div class="row">
<div class="col-md-12">
    <asp:Panel ID="pnlDeclining_edit" runat="server">
    <br />
    <table style="text-align: left">
        <tr>
            <td colspan="2">
                <asp:Label ID="Label13" runat="server" Text="Declining Balance Details:" CssClass="labelHeaderText"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 150px">
                <asp:Label ID="lblDecliningLimitLabel" runat="server" Text="Max Account Balance:" CssClass="labelText"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblDecliningLimit2" runat="server" Text="" CssClass="labelHeaderText"></asp:Label>
            </td>
        </tr>
                <tr>
            <td style="width: 150px">
                <asp:Label ID="lblUsageAmount2" runat="server" Text="Override Max Account Balance:" CssClass="labelText"></asp:Label>
            </td>
            <td>
                <telerik:RadNumericTextBox ID="txtUsageAmount" Skin=""
                    runat="server"
                    Type="Currency"
                    NumberFormat-DecimalDigits="2"
                    NumberFormat-KeepTrailingZerosOnFocus="false"
                    MaxLength="10"
                    MinValue="0"
                    CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                    Width="150px" />
            </td>
        </tr>
        <tr>
            <td style="width: 150px">
                <asp:Label ID="Label17" runat="server" Text="Current Balance:" CssClass="labelText"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblDecliningCurrentBalance" runat="server" Text="" CssClass="labelHeaderText"></asp:Label>
            </td>
        </tr>
        <tbody id="tbDecliningAdjust" runat="server">
            <tr>
                <td style="width: 150px">
                    <asp:Label ID="Label19" runat="server" Text="Reset Balance To:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="txtDecliningNewBalance" Skin=""
                        runat="server"
                        Type="Currency"
                        NumberFormat-DecimalDigits="2"
                        NumberFormat-KeepTrailingZerosOnFocus="false"
                        MaxLength="10"
                        MinValue="0"
                        CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber"
                        Width="150px" />
                </td>
            </tr>
            <tr>
                <td style="width: 150px">
                    <asp:Label ID="Label20" runat="server" Text="Note:" CssClass="labelText"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtDecliningNewBalanceNotes" runat="server" CssClass="dataText" MaxLength="128" Width="220px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnDecliningNewBalance" Width="120px" Text="Set Balance" OnClientClick="if (confirm('The balance on this account will be adjusted to match the amount entered. Continue?')) {ShowLoading('Processing, Please Wait.', 100, this); return true;} else { return false;}" runat="server" OnClick="btnDecliningNewBalance_Click" />
                </td>
            </tr>
        </tbody>
    </table>
    <br />
</asp:Panel>
</div>
</div>
<div class="row">
    <div class="col-md-12">
        <asp:Panel ID="pnlDeclining_AutoFund" runat="server">
            <br />
            <table style="text-align: left">
                <tr>
                    <td colspan="2">
                        <asp:Label ID="Label21" runat="server" Text="Declining Balance Auto-Funding:" CssClass="labelHeaderText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 150px"><asp:Label ID="Label22" runat="server" Text="Threshold:" CssClass="labelText"></asp:Label></td>
                    <td><asp:Label ID="lblAutoFundThreshold" runat="server" Text="" CssClass="labelHeaderText"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 150px"><asp:Label ID="Label23" runat="server" Text="Amount:" CssClass="labelText"></asp:Label></td>
                    <td><asp:Label ID="lblAutoFundAmount" runat="server" Text="" CssClass="labelHeaderText"></asp:Label></td>
                </tr>
                <tr>
                    <td style="width: 150px"><asp:Label ID="Label24" runat="server" Text="Enabled:" CssClass="labelText"></asp:Label></td>
                    <td><asp:CheckBox ID="chkAutoFundEnabled" runat="server" /></td>
                </tr>
            </table>
        </asp:Panel>
    </div>
</div>
<div class="row">
    <div class="col-md-6">
        <asp:Panel ID="RewardOffers" runat="server">
            <asp:Repeater ID="rptRewardOffers" runat="server">
                <HeaderTemplate>
                    <table style="text-align: left; width:100%;">
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="Label27" runat="server" Text="Current Reward Offers:" CssClass="labelHeaderText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 215px;">
                                <asp:Label ID="Label26" runat="server" Text="Offer Name" CssClass="labelText"></asp:Label>
                            </td>
                            <td style="width: 115px; text-align:right;">
                                <asp:Label ID="Label25" runat="server" Text="Offer Value" CssClass="labelText"></asp:Label>
                            </td>
                            <td style="width: 115px; text-align:right;">
                                <asp:Label ID="Label29" runat="server" Text="Offer Points" CssClass="labelText"></asp:Label>
                            </td>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td style="width:215px;">
                            <asp:Label ID="lblOfferName" runat="server" CssClass="labelText" Text='<%#((System.Xml.XmlNode)Container.DataItem).Attributes["name"].Value %>' />
                        </td>
                        <td style="width:115px; text-align:right;">
                            <asp:Label ID="Label28" runat="server" Text="$" CssClass="labelText"></asp:Label><asp:Label ID="lblOfferValue" runat="server" CssClass="labelText" Text='<%#((System.Xml.XmlNode)Container.DataItem).Attributes["value"] != null? ((System.Xml.XmlNode)Container.DataItem).Attributes["value"].Value : "null" %>' />
                        </td>
                        <td style="width:115px; text-align:right;">
                            <asp:Label ID="lblOfferPoint" runat="server" CssClass="labelText" Text='<%#((System.Xml.XmlNode)Container.DataItem).Attributes["points"] != null ? ((System.Xml.XmlNode)Container.DataItem).Attributes["points"].Value : "null" %>' />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
            <table style="text-align: left">
                <tr>
                    <td style="width:150px;" >
                        <asp:Label ID="lblPointsLabel" runat="server" Text="Current Points:" CssClass="labelHeaderText"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblCurrentPoints" runat="server" Text="Current Points:" CssClass="labelText"></asp:Label>
                    </td>                
            </table >
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlPointAdjustment" Visible="false">
            <table style="text-align: left">
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblPointsAdjustHeader" runat="server" Text="Rewards Point Adjustment:" CssClass="labelHeaderText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 150px"><asp:Label ID="lblPointAdjustmentPoints" runat="server" Text="Point Adjustment:" CssClass="labelText"></asp:Label></td>
                    <td><asp:TextBox ID="txtPointsToAdjust" runat="server" Text="" CssClass="labelHeaderText"></asp:TextBox></td>
                </tr>
                <tr>
                    <td style="width: 150px"><asp:Label ID="lblPointAdjustmentNotes" runat="server" Text="Notes:" CssClass="labelText"></asp:Label></td>
                    <td><asp:TextBox runat="server" ID="txtPointsAdjustmentNotes"></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="btnAdjustPoints" Width="120px" Text="Adjust Points" OnClientClick="if (confirm('This will adjust the Reward Points for this account. Continue?')) {ShowLoading('Processing, Please Wait.', 100, this); return true;} else { return false;}" runat="server" OnClick="btnAdjustPoints_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
    </div>
</div>
<div class="row">
    <asp:Panel ID="pnlVoucher" runat="server">
        <div class="col-md-12" style="text-align: left">
            <asp:Label ID="lblVouchers" runat="server" Text="Vouchers:" CssClass="labelHeaderText"></asp:Label>
        </div>
        <br />
        <div class="col-md-4">
            <div style="text-align: left">
                <asp:Label ID="lblVoucherStatus" runat="server" CssClass="toolbarText" Text="Status:" />
                <asp:DropDownList ID="ddlVoucherStatus" Width="180px" runat="server" CssClass="labelText" OnSelectedIndexChanged="dgVouchers_FilterChange" AutoPostBack="true">
                    <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Inactive" Value="1"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        <div class="col-md-4">
            <div style="text-align: left">
                <asp:Label ID="lblStartDate" runat="server" Text="Start Date:" CssClass="toolbarText"></asp:Label>
                <telerik:RadDateTimePicker runat="server" ID="txtStartDate"  ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday" Width="180px" DateInput-ReadOnly="true" OnSelectedDateChanged="dgVouchers_FilterChange" AutoPostBack="true" AutoPostBackControl="Both">
                    <TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:30:00" Columns="4"/>
                </telerik:RadDateTimePicker>
            </div>
        </div>
        <div class="col-md-4">
            <div style="text-align: left">
                <asp:Label ID="lblEndDate" runat="server" Text="Expiration Date:" CssClass="toolbarText"></asp:Label>
                <telerik:RadDateTimePicker runat="server" ID="txtEndDate" ShowRowHeaders="false" Width="180px" Calendar-FirstDayOfWeek="Monday" DateInput-ReadOnly="true" OnSelectedDateChanged="dgVouchers_FilterChange" AutoPostBack="true" AutoPostBackControl="Both">
                    <TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:30:00" Columns="4"/>
                </telerik:RadDateTimePicker>
            </div>
        </div>
        <div class="col-md-12">
            <telerik:RadGrid ID="dgVouchers" runat="server" Skin="NEXTEP" OnNeedDataSource="dgVouchers_NeedDataSource" PageSize="10" style="height : 250px !important ;">
                    <ClientSettings EnableRowHoverStyle="true">
                        <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="False"
                            ScrollHeight="250px" />
                                <Selecting AllowRowSelect="True" />
                                <ClientEvents OnRowClick="editVoucher" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataKeyNames="VoucherId" TableLayout="Fixed"
                        ClientDataKeyNames="VoucherId" NoMasterRecordsText="No vouchers found">
                        <Columns>
                            <telerik:GridBoundColumn HeaderText="" DataField="VoucherId" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StartDate" HeaderText="Start">
                                <HeaderStyle Width="150px" HorizontalAlign="Left" />
                                <ItemStyle Width="150px" HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>                            
                            <telerik:GridBoundColumn DataField="ExpirationDate" HeaderText="Expiration">
                                <HeaderStyle Width="150px" HorizontalAlign="Left" />
                                <ItemStyle Width="150px" HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>                            
                            <telerik:GridBoundColumn DataField="Value" HeaderText="Value" DataFormatString="{0:C}">
                                <HeaderStyle Width="150px" HorizontalAlign="Left" />
                                <ItemStyle Width="150px" HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TypeCode" HeaderText="Reason Code">
                                <HeaderStyle Width="150px" HorizontalAlign="Left" />
                                <ItemStyle Width="150px" HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Status" HeaderText="Status">
                                <HeaderStyle Width="150px" HorizontalAlign="Left" />
                                <ItemStyle Width="150px" HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
        </div>
    </asp:Panel>
</div>
<div class="row">
<div class="col-md-12">
    <table>
        <tr>
            <td colspan="2">
                <asp:Button ID="btnSave" CommandName="PerformInsert" Width="80px" Text="Save" runat="server" />
                <asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" Text="Cancel" runat="server" />
                <asp:Button ID="btnMigrate" CommandName="Migrate" Width="80px" Text="Transfer..."
                    OnClientClick="transferAccount(); return false;"
                     ToolTip="Start the transfer process to assign this chargeable account to a different guest" runat="server" />
            </td>
        </tr>
    </table>
</div>
</div>
<script src="js/ChargeableAccount.js"></script>