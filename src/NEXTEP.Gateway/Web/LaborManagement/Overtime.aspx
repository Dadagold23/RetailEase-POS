<%@ Page Title="Overtime Rules" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Overtime.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.Overtime" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">
	<script>
	    function validateDailyThreshold(sender, args) {
	        args.IsValid = true;
			var dailyEnabled = $get('<%= cbDailyOvertime.ClientID %>');
	        var dailyHours = $get('<%= txtDailyThreshold.ClientID %>');
	        var dailyValidator = $get('<%= vldDaily.ClientID %>');
	        if (dailyEnabled.checked) {
	            args.IsValid = isWholeNumber(dailyHours.value);
		        dailyValidator.innerHTML = "Please make sure this is a whole number!<br />";
		    }
		    else {
		        if (dailyHours.value) {
		            args.IsValid = false;
		            dailyValidator.innerHTML = "To enable Daily Overtime, check the 'Daily Overtime Enabled' box and enter a Daily Threshold.<br />";
                }
		    }
		    return;
		}

	    function validateWeeklyThreshold(sender, args) {
	        args.IsValid = true;
	        var weeklyEnabled = $get('<%= cbWeeklyOvertime.ClientID %>');
	        var weeklyHours = $get('<%= txtWeeklyThreshold.ClientID %>');
	        var weeklyValidator = $get('<%= vldWeekly.ClientID %>');
	        if (weeklyEnabled.checked) {
	            args.IsValid = isWholeNumber(weeklyHours.value);
	            weeklyValidator.innerHTML = "Please make sure this is a whole number!<br />";
            }
	        else {
	            if (weeklyHours.value) {
	                args.IsValid = false;
	                weeklyValidator.innerHTML = "To enable Weekly Overtime, check the 'Weekly Overtime Enabled' box and enter a Weekly Threshold.<br />";
	            }
	        }
	        return;
	    }

		function overtimeEnabledValidate() {

		}

		function validateisNumber(sender, args) {
		    args.IsValid = isWholeNumber(args.Value);
		}

		function isWholeNumber(obj) {
		    return !isNaN(obj - 0) && obj !== null && obj !== "" && obj !== false && obj % 1 == 0;
		}
	</script>


	<div class="editorContainer">
		<div class="editorTitle" style="text-align:center;">
			<asp:Label ID="lblTitle" runat="server" Text="Overtime Rules" CssClass="editorTitleText"></asp:Label>
		</div>

        <asp:Label ID="lblPendingRule" runat="server" Text="There is a pending Overtime rule that has not gone into effect yet." CssClass="labelPagerText" Visible="false"></asp:Label>
        <p />
        <asp:Label ID="lblPendingRule2" runat="server" Text="If you would like to make a new Overtime rule, you must first delete the pending rule." CssClass="labelPagerText" Visible="false"></asp:Label>

		<asp:Panel ID="newRulePnl" runat="server">

			<table border="0">
				<tbody>
					<tr>
						<td style="white-space:nowrap">
							<asp:CheckBox ID="cbDailyOvertime" CssClass="dataText" runat="server" OnCheckedChanged="cbDailyOvertime_CheckedChanged" Text="Daily Overtime Enabled" ValidationGroup="otv" CausesValidation="true" />
						</td>

                        <td style="white-space:nowrap">
                            <div style="text-align:right; margin-right:10px;">
							    <label class="dataText otlbl">Daily Threshold</label>
                            </div>
						</td>

                        <td>
							<asp:TextBox ID="txtDailyThreshold"  runat="server" CausesValidation="true" Width="40px" ValidationGroup="otv" />
						</td>

                        <td>
                            <div style="margin-left:10px;">
							    <asp:CustomValidator ID="vldDaily" runat="server" EnableClientScript="true" ClientValidationFunction="validateDailyThreshold" ErrorMessage="test" Display="Dynamic" CssClass="labelText" ValidationGroup="otv" ></asp:CustomValidator>
                                <label class="labelPagerText">&#8226;&nbsp; Hours worked exceeding Daily Threshold for each employee, each day, will be counted as Overtime.</label>
                            </div>
						</td>
					</tr>
					<tr>
						<td style="white-space:nowrap">
							<asp:CheckBox ID="cbWeeklyOvertime" CssClass="dataText" runat="server" OnCheckChanged="cbWeeklyOvertime_CheckedChanged" Text="Weekly Overtime Enabled" />
						</td>

                        <td style="white-space:nowrap">
                            <div style="text-align:right; margin-right:10px;">
							    <label class="dataText otlbl">Weekly Threshold</label>
                            </div>
						</td>

                        <td>
							<asp:TextBox ID="txtWeeklyThreshold" runat="server" CausesValidation="true" Width="40px" ValidationGroup="otv" />
						</td>

                        <td>
                            <div style="margin-left:10px;">
							    <asp:CustomValidator ID="vldWeekly" runat="server" EnableClientScript="true" ClientValidationFunction="validateWeeklyThreshold" ErrorMessage="" Display="Dynamic" CssClass="labelText" ValidationGroup="otv"></asp:CustomValidator>
                                <label class="labelPagerText">&#8226;&nbsp; Hours worked exceeding Weekly Threshold for each employee, each week, will be counted as Overtime.</label>
                            </div>
						</td>
					</tr>

					<tr>
                        <td />
						<td style="vertical-align:top;">
                            <div style="text-align:right; margin-right:10px;">
							    <label class="dataText otlbl">Week Start Day</label>
                            </div>
						</td>

                        <td>
							<asp:DropDownList ID="ddWeekStartDay" runat="server">
								<asp:ListItem Text="Sunday" Value="1"></asp:ListItem>
								<asp:ListItem Text="Monday" Value="2"></asp:ListItem>
								<asp:ListItem Text="Tuesday" Value="3"></asp:ListItem>
								<asp:ListItem Text="Wednesday" Value="4"></asp:ListItem>
								<asp:ListItem Text="Thursday" Value="5"></asp:ListItem>
								<asp:ListItem Text="Friday" Value="6"></asp:ListItem>
								<asp:ListItem Text="Saturday" Value="7"></asp:ListItem>
							</asp:DropDownList>
						</td>

                        <td>
                            <div style="margin-left:10px;">
                                <label class="labelPagerText">&#8226;&nbsp; Accrual for Weekly Overtime hours begins on this day of the week.</label>
                            </div>
						</td>
                    </tr>

                    <tr>
                        <td></td>

						<td style="vertical-align:top;">
                            <div style="text-align:right; margin-right:10px;">
                    			<label class="dataText">Overtime Rule<br />Effective Date</label>
                            </div>
                        </td>

                        <td>
			                <asp:RequiredFieldValidator ID="vldEffectiveDate" runat="server" ControlToValidate="dpEffectiveDate" ErrorMessage="Required!<br />" Display="Dynamic" CssClass="labelText" ValidationGroup="otv" ></asp:RequiredFieldValidator>
			                <telerik:RadDatePicker ID="dpEffectiveDate" runat="server" style="display: inline-block; vertical-align:top;" ValidationGroup="otv">
				                <DateInput ID="dpiEffectiveDate" runat="server" CausesValidation="true" ValidationGroup="otv"></DateInput>
			                </telerik:RadDatePicker>
						</td>

                        <td>
                            <div style="margin-left:10px;">
                                <label class="labelPagerText">&#8226;&nbsp; New Overtime Rule will go into effect on this date and stay active until a new rule is defined.<br />&#8226;&nbsp; Past Overtime Rules are used for historical purposes.</label>
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td></td>

                        <td></td>

                        <td colspan="2">
					        <asp:Button ID="addNewBtn" runat="server" OnClick="addNewBtn_Click" Text="Create New Overtime Rule" CausesValidation="true" ValidationGroup="otv"  />
                        </td>

                    </tr>

				</tbody>
			</table>

            <br />

			
		</asp:Panel>

		<div>
			<telerik:RadGrid ID="rgRules" runat="server" OnNeedDataSource="rgRules_NeedDataSource">
				<ClientSettings>
					<Scrolling ScrollHeight="500px" UseStaticHeaders="true" />
				</ClientSettings>
				<MasterTableView AutoGenerateColumns="false">
					<Columns>
						<telerik:GridBoundColumn DataField="OvertimeRuleDescription" HeaderText="Overtime Rule Description"></telerik:GridBoundColumn>
					
						<telerik:GridBoundColumn DataField="EffectiveDate" DataType="System.DateTime" HeaderText="Effective Date"></telerik:GridBoundColumn>
						<telerik:GridBoundColumn DataField="ThroughDate" DataType="System.DateTime" HeaderText="Through Date"></telerik:GridBoundColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:Button ID="rgDeleteRule" runat="server" CommandArgument='<%# Eval("OvertimeRuleId").ToString() %>' OnClick="rgDeleteRule_Click" Visible='<%# !bool.Parse(Eval("OvertimeRuleIsUsed").ToString()) %>' Text="Delete" />
							</ItemTemplate>
						</telerik:GridTemplateColumn>

					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>

		<div class="clearfix editorfooter" id="tdEditButtons" runat="server">
			<div class="fr">
				<asp:Button ID="BtnBack" runat="server" Text="Back"  OnClick="btnBack_Click" CausesValidation="False">
				</asp:Button>
			</div>
		</div>
	</div>
</asp:Content>
