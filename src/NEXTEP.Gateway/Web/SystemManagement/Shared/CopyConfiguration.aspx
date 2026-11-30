<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="CopyConfiguration.aspx.cs" Title="Copy Configuration" Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.CopyConfiguration" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cce" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>


<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
<script type="text/javascript">
	function FromConfigFileListBoxValidation(sender, args) {
		var FromConfigFileListBox = $find('<%= FromConfigFileListBox.ClientID %>');
		if (FromConfigFileListBox.get_checkedItems().length === 0) {
			args.IsValid = false;
		} else {
			args.IsValid = true;
		}
	}
</script>

<asp:Panel ID="normal" runat="server">
	<table id="copytable">
		<tr>
			<td class="box">
				<b style="display: block;">Source Revenue Center</b>
				<telerik:RadComboBox style="display: block; width: 300px;" ID="FromLocationSelect" AutoPostBack="true" OnSelectedIndexChanged="FromLocationSelect_SelectedIndexChanged" runat="server"></telerik:RadComboBox>
				<asp:RequiredFieldValidator Style="" ID="RequiredFieldValidator2" runat="server" ValidationGroup="CopyConfigs" Display="Dynamic" ControlToValidate="FromLocationSelect" ErrorMessage="Please select a source Revenue Center!"></asp:RequiredFieldValidator>
				

				<br />
				<asp:CheckBox id="chkNewTM" Checked="false" runat="server" OnCheckedChanged="chkNewTM_CheckedChanged" AutoPostBack="true" CausesValidation="false" Text="Is this a new TM?" />

			</td>
			<td class="box">
				<b style="display: block;">Destination Revenue Center</b>
				<asp:Label stly="display: block;" ID="currentLocationLbl" runat="server"></asp:Label>
			</td>
		</tr>

		<tr>
			<td class="box">
				<b style="display: block;">Source Revenue Center Configuration Files</b>	
				<asp:CustomValidator style="display: block" ID="FromConfigFileListBoxValidation" runat="server" ValidationGroup="CopyConfigs" Display="Dynamic" ErrorMessage="Select one or more configuration files!" ClientValidationFunction="FromConfigFileListBoxValidation"></asp:CustomValidator>
				<telerik:RadListBox ID="FromConfigFileListBox" runat="server" CheckBoxes="true" style="display: block; width: 100%; "></telerik:RadListBox>
                <p runat="server" visible="false" id="pDiscountsWarning">When copying Discounts, their associated roles will not be copied.  Any required roles will need to be re-established.</p>
			</td>

			<td class="box">
				<b style="display: block;">Destination Revenue Center Configuration Files</b>
				<asp:ListBox style="display: block; width: 100%; min-height: 100px;" ID="CurrentLocationConfigFilesListBox" runat="server"></asp:ListBox>
			</td>
		</tr>
	</table>
</asp:Panel>



<div class="clearfix">
	<div class="fr">
		<asp:Button id="Button1" runat="server"
				OnClientClick="if (typeof(Page_ClientValidate) == 'function') { Page_ClientValidate(); if(Page_IsValid) { return confirm('This is an irreversible change, are you sure?'); } };" 
				ValidationGroup="CopyConfigs" CausesValidation="true" OnClick="Copy_Click" Text="Copy" />

		<asp:Button id="Cancel" runat="server" CausesValidation="false" OnClick="Cancel_Click" Text="Cancel" />
	</div>
</div>

</asp:Content>