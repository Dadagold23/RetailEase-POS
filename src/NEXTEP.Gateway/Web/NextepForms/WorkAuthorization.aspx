<%@ Page Title="Work Authorization" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="WorkAuthorization.aspx.cs" Inherits="NEXTEP.Gateway.Web.NextepForms.WorkAuthorization" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ContentPlaceHolderID="cphu" ID="content1" runat="server">

	<asp:Panel runat="server" ID="formpnl">
		<div id="workAuth" class="editorContainer" style="width: 100%;">
			<div class="editorTitle">
				<asp:Label ID="lblTitle" runat="server" Text="Work Authorization Form" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<div class="control-group">
					<label class="labelText">Date:</label>
					<telerik:RadDatePicker ID="waDate" runat="server" Width="250px" style="display: inline-block;" CssClass="dataText"></telerik:RadDatePicker>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="waDate" Display="Dynamic" ErrorMessage="Please enter a valid date!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server" TargetControlID="RequiredFieldValidator3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Submitted by:</label>
					<asp:TextBox ID="txtSubmitBy" runat="server" Width="250px" CssClass="dataText"></asp:TextBox>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtSubmitBy" Display="Dynamic" ErrorMessage="Please enter your name!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender4" runat="server" TargetControlID="RequiredFieldValidator4" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Customer:</label>
					<asp:DropDownList ID="ddlCustomer" Width="300px" CausesValidation="false" onselectedindexchanged="ddlCustomer_SelectedIndexChanged" AppendDataBoundItems="true" AutoPostBack="true" runat="server">
					<asp:ListItem Selected="True" Text="" Value=""></asp:ListItem>
					</asp:DropDownList>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlCustomer" Display="Dynamic" ErrorMessage="Please select a customer!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RequiredFieldValidator1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Revenue Center:</label>
					<asp:DropDownList ID="ddlLocation" Width="300px" runat="server" AppendDataBoundItems="true">
						<asp:ListItem Selected="True" Text="" Value=""></asp:ListItem>
					</asp:DropDownList>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlLocation" Display="Dynamic" ErrorMessage="Please select a revenue center!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="RequiredFieldValidator2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>
                <div class="control-group">
					<label class="labelText">RMA Number:</label>
					<asp:TextBox ID="TxtRMANum" runat="server" Width="250px" CssClass="dataText"></asp:TextBox>
				</div>
				<div class="control-group">
					<label class="labelText">Contact Person / Info:</label>
					<asp:TextBox ID="txtContactPersonInfo" runat="server" Width="250px" CssClass="dataText"></asp:TextBox>
				</div>

				<div class="control-group">
					<label class="labelText" style="vertical-align: top">Description of Work:</label>
					<asp:TextBox ID="txtDescriptionOfWork" runat="server" rows="5" Width="250px" TextMode="MultiLine" CssClass="dataText" ></asp:TextBox>
				</div>

				<div class="control-group">
					<label class="labelText" style="vertical-align: top">Hardware Needed:</label>
					<asp:TextBox ID="txtHardwareNeeded" runat="server" Width="250px" Rows="3" TextMode="MultiLine" CssClass="dataText"></asp:TextBox>
				</div>

				<div class="control-group">
					<label class="labelText">Shipping:</label>
					<asp:CheckBox  ID="chkShippingYes" runat="server"  />
				</div>

				<div class="control-group">
					<label class="labelText">Travel:</label>
					<asp:CheckBox ID="chkTravelYes" runat="server" />
				</div>

				<div class="control-group">
					<label class="labelText" style="vertical-align: top">Software Needed:</label>
					<asp:TextBox ID="txtSoftwareNeeded" runat="server" Rows="3" Width="250px" TextMode="MultiLine" CssClass="dataText"></asp:TextBox>
				</div>

				<div class="control-group">
					<label class="labelText">Services Needed:</label>
					<asp:CheckBox ID="chkServiceYes" runat="server" />
				</div>

				<div class="control-group">
					<label class="labelText">Hours:</label>
					<telerik:RadNumericTextBox ID="txtHours" runat="server"></telerik:RadNumericTextBox>
					<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtHours" Display="Dynamic" ErrorMessage="Please enter the number of hours!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender5" runat="server" TargetControlID="RequiredFieldValidator5" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Type of Service:</label>
					<asp:DropDownList ID="ddlTypeOfService" Width="250px" runat="server" >
						<asp:ListItem Text="" Value=""></asp:ListItem>
						<asp:ListItem Text="Custom Development" Value="Custom Development"></asp:ListItem>
						<asp:ListItem Text="Menu Creative" Value="Menu Creative"></asp:ListItem>
						<asp:ListItem Text="Onsite Stagging and Installation Support" Value="Onsite Stagging and Installation Support"></asp:ListItem>
						<asp:ListItem Text="Remote Staging and Installation Support" Value="Remote Staging and Installation Support"></asp:ListItem>
					</asp:DropDownList>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="ddlTypeOfService" Display="Dynamic" ErrorMessage="Please select the type of service!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender6" runat="server" TargetControlID="RequiredFieldValidator6" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Type of Work Authorization:</label>
					<asp:DropDownList ID="ddlTypeofWorkAuthorization" Width="250px" runat="server">
						<asp:ListItem></asp:ListItem>
						<asp:ListItem Text="External (customer signature required)" Value="External (customer signature required)"></asp:ListItem>
						<asp:ListItem Text="Internal (no signature required)" Value="Internal (no signature required)"></asp:ListItem>
					</asp:DropDownList>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="ddlTypeofWorkAuthorization" Display="Dynamic" ErrorMessage="Please select the type of work authorization!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender7" runat="server" TargetControlID="RequiredFieldValidator7" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText" style="vertical-align: top">Any special terms for Customer?</label>
					<asp:TextBox ID="txtSpecialTerms" runat="server" Rows="5" Width="250px" TextMode="MultiLine" CssClass="dataText"></asp:TextBox>
				</div>

				<div class="clearfix">
					<div class="fr">
						<asp:Button ID="btnSubmit" runat="server" CausesValidation="true" Text="Submit" OnClick="btnSubmit_Click" />
					</div>
				</div>

			</div>
		</div>
	</asp:Panel>

	<asp:Panel runat="server" ID="donePnl" Visible="false">
		<div style="text-align: center">
			<h3>Thank You!</h3>
			<h4>Work Authorization Form Sent!</h4>
		</div>
	</asp:Panel>

</asp:Content>