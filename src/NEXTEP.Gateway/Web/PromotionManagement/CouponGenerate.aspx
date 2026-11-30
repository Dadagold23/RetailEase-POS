<%@ Page Title="Coupon Generate" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="CouponGenerate.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.CouponGenerate" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
	<div class="containerArea">
		<div class="editorContainer">
			<div class="editorTitle"><asp:Label ID="lblTitle" runat="server" Text="Generate Coupons" CssClass="editorTitleText"></asp:Label></div>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
			<div class="editor">
				<table>
					<tr>
						<td><asp:Label id="lblName" runat="server" Text="Name" CssClass="labelText"></asp:Label></td>
						<td><asp:TextBox ID="txtName" runat="server" MaxLength="100" Columns="50" CssClass="dataText"></asp:TextBox>
							<asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
								CssClass="labelText" Display="None" ErrorMessage="Please enter a name for the coupon definition">*</asp:RequiredFieldValidator>
							<cc1:ValidatorCalloutExtender ID="vceName1" runat="server" TargetControlID="rfvName">
							</cc1:ValidatorCalloutExtender>
						</td>
					</tr>
                    <tr>
					    <td><asp:Label id="lblType" runat="server" Text="Type:" CssClass="labelText"></asp:Label></td>
						<td>
							<asp:DropDownList ID="ddlType" runat="server" CssClass="labelText" AutoPostBack="true" OnSelectedIndexChanged="ddlType_SelectedIndexChanged"></asp:DropDownList>
						</td>
					</tr>
                    <tr>
						<td><asp:Label id="lblAmount" runat="server" Text="Amount:" CssClass="labelText"></asp:Label></td>
						<td>
						    <telerik:RadNumericTextBox ID="txtAmount" runat="server" EmptyMessage="Enter dollar amount" Type="Currency" NumberFormat-DecimalDigits="2"
							NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="0.01" MaxValue="9999"
							EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="8" Width="115px" Height="20px" />
                            <asp:RequiredFieldValidator ID="rfvAmount" runat="server" ControlToValidate="txtAmount"
								CssClass="labelText" ErrorMessage="Amount is required. Please enter the value of the coupons.">*</asp:RequiredFieldValidator>
							<cc1:ValidatorCalloutExtender ID="vceAmount" runat="server" TargetControlID="rfvAmount">
							</cc1:ValidatorCalloutExtender>
                        </td>
					</tr>
					<tr>
						<td><asp:Label id="lblExpirationDate" runat="server" Text="Expiration Date:" CssClass="labelText"></asp:Label></td>
						<td><telerik:RadDatePicker style="display: inline-block;" Width="120px" ID="txtExpirationDate" runat="server" MinDate="1/1/1900"></telerik:RadDatePicker>
							<asp:RequiredFieldValidator ID="rfvExpirationDate" runat="server" ControlToValidate="txtExpirationDate"
								CssClass="labelText" ErrorMessage="Expiration Date is required. Please enter the coupon's expiration date.">*</asp:RequiredFieldValidator>
							<cc1:ValidatorCalloutExtender ID="vceUserExpirationDate" runat="server" TargetControlID="rfvExpirationDate">
							</cc1:ValidatorCalloutExtender>
                                
						</td>
					</tr>
					<tr>
						<td><asp:Label id="lblCount" runat="server" Text="Count:" CssClass="labelText"></asp:Label></td>
						<td><telerik:RadNumericTextBox ID="txtCouponCount" runat="server" Type="Number" NumberFormat-DecimalDigits="0" NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="1" MaxValue="10000"
													   Width="100px" ShowSpinButtons="true" IncrementSettings-InterceptArrowKeys="true" IncrementSettings-InterceptMouseWheel="true" ></telerik:RadNumericTextBox>
							<asp:RequiredFieldValidator ID="rfvCouponCount" runat="server" ControlToValidate="txtCouponCount"
								CssClass="labelText" ErrorMessage="Count is required. Please enter the amount of coupons to be generated.">*</asp:RequiredFieldValidator>
							<cc1:ValidatorCalloutExtender ID="vceCouponCount" runat="server" TargetControlID="rfvCouponCount">
							</cc1:ValidatorCalloutExtender>
						</td>
					</tr>
				</table>
			</div>
                </ContentTemplate>

                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="ddlType" />
                </Triggers>
            </asp:UpdatePanel>
			<div class="clearfix editorfooter">
				<div class="fr">
					<asp:Button id="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
					&nbsp;
					<asp:Button id="btnCancel" runat="server" Text="Cancel"  OnClick="btnCancel_Click" CausesValidation="False"/>
				</div>
			</div>
		</div>
	</div>

</asp:Content>
