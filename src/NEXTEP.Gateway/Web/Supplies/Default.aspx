<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.Supplies.Default" Title="Supplies" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
	<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

	 <asp:SqlDataSource ID="StateProvinceDataSource" runat="server" SelectCommand="SELECT [Abbreviation], [Description], [Sequence] FROM [StateProvince] ORDER BY [Sequence]" >
	</asp:SqlDataSource>

	<asp:Panel ID="pnlEditor" runat="server" Visible="true">

		<div class="editorContainer">
			<div class="editorTitle">
				<asp:Label ID="lblTitle" Width="425" runat="server" Text="Paper Supplies" CssClass="editorTitleText"></asp:Label>

			</div>
			<div>
				<asp:Label ID="lblError" runat="server" CssClass="labelText Red" Text=""></asp:Label>
				<asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="labelText Red" />
			</div>
			<div class="editor">
				<table style="width:100%">
					<tr>
						<td colspan="2">
							<asp:Label ID="Label12" runat="server" Text="Shipping and Order Information" Font-Underline="true" CssClass="labelText"></asp:Label>
						</td>
					</tr>
					<tr>
						<td ><asp:Label id="lblLocation" runat="server" Text="Location:" CssClass="labelText"></asp:Label></td>
						<td><asp:DropDownList ID="ddlLocation" runat="server" Width="250px" AutoPostBack="true" CssClass="dataText" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged"></asp:DropDownList>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlLocation"
								ErrorMessage="Revenue Center is required" InitialValue="-1" Display="Dynamic">*</asp:RequiredFieldValidator>
						</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="lblSeverity" runat="server" CssClass="labelText" Text="Cases (8 Rolls):"></asp:Label></td>
						<td >
							<asp:DropDownList ID="ddlCases" runat="server" CssClass="dataText" ></asp:DropDownList>
							&nbsp;&nbsp;
							<asp:Label ID="Label2" runat="server" CssClass="labelText" Text="at $112 Per Case plus actual shipping charges"></asp:Label>
						</td>
					</tr>
					<tr>
						<td style="width:110px"><asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Overnight Shipping:"></asp:Label></td>
						<td><asp:CheckBox ID="chkExpressShipping" runat="server" CssClass="dataText" />
						&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
							<asp:Label ID="Label3" runat="server" CssClass="labelText" Text="Please note that overnight shipping charges will be applied to customer invoice."></asp:Label>
							</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="lblLocationAddressLine1" runat="server" Text="Address Line 1:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtLocationAddressLine1" runat="server" CssClass="dataText" MaxLength="50"
								Columns="50"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtLocationAddressLine1"
								ErrorMessage="Address Line 1 is required" Display="Dynamic">*</asp:RequiredFieldValidator></td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="lblLocationAddressLine2" runat="server" Text="Address Line 2:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtLocationAddressLine2" runat="server" CssClass="dataText" MaxLength="50"
								Columns="50"></asp:TextBox></td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="lblLocationCity" runat="server" Text="City:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtLocationCity" runat="server" CssClass="dataText" MaxLength="50"
								Columns="32"></asp:TextBox>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtLocationCity"
								ErrorMessage="City is required" Display="Dynamic">*</asp:RequiredFieldValidator></td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="lblLocationState" runat="server" Text="State:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:DropDownList ID="ddlLocationStateProvince" runat="server" DataSourceID="StateProvinceDataSource"
								CssClass="labelText" DataTextField="Description" DataValueField="Abbreviation" Width="175px" >
							</asp:DropDownList>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlLocationStateProvince"
								ErrorMessage="State is required" InitialValue="-1" Display="Dynamic">*</asp:RequiredFieldValidator>
												   
						</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="lblLocationPostalCode" runat="server" Text="Postal Code:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtLocationPostalCode" runat="server" CssClass="dataText" MaxLength="10"
								Columns="10"></asp:TextBox>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtLocationPostalCode"
								ErrorMessage="Postal Code is required">*</asp:RequiredFieldValidator></td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="Label4" runat="server" Text="PO #:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtPO" runat="server" CssClass="dataText" MaxLength="32"
								Columns="32"></asp:TextBox>
						</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="Label5" runat="server" Text="Comments:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtComments" runat="server" Height="40px" CssClass="dataText" Rows="4" MaxLength="256"
								Columns="50"></asp:TextBox>
							</td>

					</tr>
                    					<tr>
						<td colspan="2">
							<asp:Label ID="Label10" runat="server" Text="Contact Information" Font-Underline="true" CssClass="labelText"></asp:Label>
						</td>
					</tr>
                   <tr>
						<td>
							<asp:Label ID="Label6" runat="server" Text="First Name:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtFirstName" runat="server" CssClass="dataText" MaxLength="50"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtFirstName"
								ErrorMessage="First Name is required"  Display="Dynamic">*</asp:RequiredFieldValidator>
						</td>
					</tr>
                                        					<tr>
						<td>
							<asp:Label ID="Label11" runat="server" Text="Last Name:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtLastName" runat="server" CssClass="dataText" MaxLength="50"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtLastName"
								ErrorMessage="Last Name is required"  Display="Dynamic">*</asp:RequiredFieldValidator>
						</td>
					</tr>
                   	<tr>

					<td>
							<asp:Label ID="Label7" runat="server" Text="Phone Number:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="dataText" MaxLength="32"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtPhoneNumber"
								ErrorMessage="Phone Number is required" Display="Dynamic">*</asp:RequiredFieldValidator>
						</td>
					</tr>
                    <tr>
						<td>
							<asp:Label ID="Label9" runat="server" Text="Email:" CssClass="labelText"></asp:Label>
							</td>
						<td>
							<asp:TextBox ID="txtEmail" runat="server" CssClass="dataText" MaxLength="50"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtEmail"
								ErrorMessage="Email is required" Display="Dynamic">*</asp:RequiredFieldValidator>
						</td>
					</tr>
                    <tr>
                        <td>

                  </td>
                            <td>
                            <asp:Label ID="Label13" Columns="50" runat="server" CssClass="labelTextUnderLine" Text="Notice: Change in order & billing policy"></asp:Label><br />
							<asp:Label ID="Label8" Columns="50" runat="server" CssClass="labelText">Xenial will process the order once submitted and ship as requested. You can then expect an invoice from Xenial for the processed order. Any questions regarding your invoice, please contact <a href = "mailto: ar@sicom.com">ar@sicom.com</a>.</asp:Label>
							</td>
					</tr>
				</table>
			</div>

			<div class="clearfix editorfooter">
				<div class="fr">
					<asp:Button ID="btnBack" Visible="false" CausesValidation="false"  runat="server"  Text="Back" OnClick="btnBack_Click" />
					&nbsp;
					<asp:Button ID="btnOK" runat="server"  Text="Submit" OnClick="btnOK_Click" />
				</div>
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlSuccess" runat="server" Visible="false">
			<div class="editorContainer" style="width:100%">
				<div class="pageToolbar">
					<div class="editorTitle">
						<asp:Label ID="lblSuccessTitle" runat="server" Text="Paper Supplies Order Confirmation" CssClass="editorTitleText"></asp:Label>
					</div>
				</div>
				<div class="editor">
					<asp:Label id="lblMessage" runat="server" Text="Your order for paper supplies is complete." CssClass="labelText"></asp:Label>
				</div>
				<div class="clearfix editorfooter">
					<asp:Button ID="btnContinue" runat="server" CssClass="fr"  Text="Continue" OnClick="btnContinue_Click" />
				</div>
			</div>
	</asp:Panel>
</asp:Content>
