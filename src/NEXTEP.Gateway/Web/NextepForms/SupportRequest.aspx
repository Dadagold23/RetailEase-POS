<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SupportRequest.aspx.cs" Inherits="NEXTEP.Gateway.Web.NextepForms.SupportRequest" Title="Support" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
	<asp:Panel ID="pnlEditor" runat="server" Visible="true">

		<div class="editorContainer">
			<div class="editorTitle">
				<asp:Label ID="lblTitle" Width="425" runat="server" Text="Support Request Form" CssClass="editorTitleText"></asp:Label>
			</div>
			<div>
				<asp:Label ID="lblError" runat="server" CssClass="labelText Red" Text=""></asp:Label>
				<asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="labelText Red" />
			</div>
			<div class="editor">
				<table id="inputWithSameSize">
					<tr>
						<td colspan="2">
							<asp:Label ID="Label12" runat="server" Text="Support Details" Font-Underline="true" CssClass="sectionHeaderText"></asp:Label>
						</td>
					</tr>
					<tr>
						<td class="fixedwidth139">
							<asp:Label id="lblLocation" runat="server" Text="Revenue Center" CssClass="labelText"></asp:Label>
							<span class="redMark">*</span>
						</td>
						<td><asp:DropDownList ID="ddlLocation" runat="server" CssClass="dataTextSameSize"></asp:DropDownList>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlLocation"
								ErrorMessage="Revenue Center is required" InitialValue="-1" Display="None">*</asp:RequiredFieldValidator>
						</td>
					</tr>
					<tr>
						<td>
							<asp:Label ID="lblProductType" runat="server" CssClass="labelText" Text="Product Type:"></asp:Label>
							<span class="redMark">*</span>
						</td>
						<td >
							<asp:DropDownList ID="ddlProductType" runat="server" CssClass="dataTextSameSize" ></asp:DropDownList>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlProductType"
								ErrorMessage="Product Type is required" InitialValue="-1" Display="None">*</asp:RequiredFieldValidator>
						</td>
					</tr>
					<tr>
						<td class="verticalAlignTop">
							<asp:Label ID="Label5" runat="server" Text="Description:" CssClass="labelText"></asp:Label>
							<span class="redMark">*</span>
						</td>
						<td>
							<div style="display:inline-block;">
								<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtDescription"
									ErrorMessage="Description is required" Display="None">*</asp:RequiredFieldValidator>
								<asp:TextBox ID="txtDescription" runat="server" ClientIDMode="Static" TextMode="MultiLine" Height="104px" Width="313px" CssClass="dataTextSameSize" Rows="4" MaxLength="500"
									Columns="50" onkeyup="getTextLength(this);" onkeydown="checkTextAreaMaxLength(this,event,'500');" onblur="checkTextAreaMaxLength(this,event,'500');"></asp:TextBox>
								<div class="limitDescription"><asp:Label ID="limitForDesp" ClientIDMode="Static" runat="server" Text="0"></asp:Label>/<asp:Label ID="Label3" runat="server" Text="500"></asp:Label></div>
							</div>
						</td>
					</tr>
                    <tr>
						<td colspan="2">
							<asp:Label ID="Label1" runat="server" Text="Contact Information" Font-Underline="true" CssClass="sectionHeaderText"></asp:Label>
						</td>
					</tr>
                   <tr>
						<td>
							<asp:Label ID="Label6" runat="server" Text="First Name:" CssClass="labelText"></asp:Label>
							<span class="redMark">*</span>
						</td>
						<td>
							<asp:TextBox ID="txtFirstName" runat="server" CssClass="dataTextSameSize" MaxLength="50"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtFirstName"
								ErrorMessage="First Name is required"  Display="None">*</asp:RequiredFieldValidator>
						</td>
					</tr>
                    <tr>
						<td>
							<asp:Label ID="Label11" runat="server" Text="Last Name:" CssClass="labelText"></asp:Label>
							<span class="redMark">*</span>
						</td>
						<td>
							<asp:TextBox ID="txtLastName" runat="server" CssClass="dataTextSameSize" MaxLength="50"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtLastName"
								ErrorMessage="Last Name is required"  Display="None">*</asp:RequiredFieldValidator>
						</td>
					</tr>
                   	<tr>
						<td>
							<asp:Label ID="Label7" runat="server" Text="Phone Number:" CssClass="labelText"></asp:Label>
							<span class="redMark">*</span>
						</td>
						<td>
							<asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="dataTextSameSize" MaxLength="32"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtPhoneNumber"
								ErrorMessage="Phone Number is required" Display="None">*</asp:RequiredFieldValidator>
						</td>
					</tr>
                    <tr>
						<td>
							<asp:Label ID="Label9" runat="server" Text="Email:" CssClass="labelText"></asp:Label>
							<span class="redMark">*</span>
						</td>
						<td>
							<asp:TextBox ID="txtEmail" runat="server" CssClass="dataTextSameSize" MaxLength="50"
								Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtEmail"
								ErrorMessage="Email is required" Display="None">*</asp:RequiredFieldValidator>
						</td>
					</tr>
				</table>
			</div>
			<div class="clearfix editorfooter">
				<div class="fr">
					<asp:Button ID="btnOK" runat="server"  Text="Submit" OnClick="btnOK_Click" />
				</div>
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlSuccess" runat="server" Visible="false">
			<div class="editorContainer" style="width:100%">
				<div class="editorTitle">
					<asp:Label ID="lblSuccessTitle" runat="server" Text="Support Request Confirmation" CssClass="editorTitleText"></asp:Label>
				</div>
				<div class="editor">
					<asp:Label id="lblMessage" runat="server" Text="Thank you for contacting NEXTEP Support.<br />A new case has been created to track and resolve your issue.<br>" CssClass="confirmationMessage"></asp:Label>
				</div>
				<div class="clearfix editorfooter">
					<asp:Button ID="btnContinue" runat="server" CssClass="fr"  Text="Continue" OnClick="btnContinue_Click" />
				</div>
			</div>
	</asp:Panel>
	<script>
        function getTextLength(el) {
			var text = $(el).val();
			var len = text.length;
            $("#limitForDesp").text(len);
		};

        function checkTextAreaMaxLength(textBox, e, length) {
            var mLen = textBox["MaxLength"];
            if (null == mLen)
                mLen = length;

            var maxLength = parseInt(mLen);
			if (!checkSpecialKeys(e)) {
				if (textBox.value.length > maxLength - 1) {
					$('#txtDescription').val(textBox.value.substring(0, maxLength));
					$("#limitForDesp").text(maxLength);
					if (window.event)
						e.returnValue = false;
					else
						e.preventDefault();
				}
				else {
					$("#limitForDesp").text($('#txtDescription').val().length);
                }
            }
        }
        function checkSpecialKeys(e) {
            if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40)
                return false;
            else
                return true;
        }
    </script>
</asp:Content>
