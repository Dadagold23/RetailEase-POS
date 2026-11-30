<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Menu" Title="Menu" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">

<div id="div1" runat="server" class="menuArea">
	<fieldset class="menuBorder">
		<table class="menuItem" >
			<tr>
				<td class="menuImage"><asp:ImageButton ID="btnCompanyLocations" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/locations.jpg" OnClick="btnCompanyLocations_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkCompanyLocations" runat="server" CssClass="menuPageText" Text="Revenue Centers" OnClick="lnkCompanyLocations_Click"></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="lblCompanyLocations" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Revenue Centers" /></td>
			</tr>
		</table>
	</fieldset>
</div>  
<div id="div2" runat="server" class="menuArea">
	<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnCompanyUsers" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/users.jpg" OnClick="btnCompanyUsers_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkCompanyUsers"  runat="server" CssClass="menuPageText" Text="Users" OnClick="lnkCompanyUsers_Click"></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="lblCompanyUsers" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Users" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="div3" runat="server" class="menuArea">
		<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnCompanyReports" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/reports.jpg" OnClick="btnCompanyReports_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkCompanyReports" runat="server" CssClass="menuPageText" Text="Reports" OnClick="lnkCompanyReports_Click"></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="lblCompanyReports" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Reports" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="div4" runat="server" class="menuArea">
	<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnCompanySettings" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/modules.jpg" OnClick="btnCompanySettings_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkCompanySettings" runat="server" CssClass="menuPageText" Text="Settings" OnClick="lnkCompanySettings_Click"></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="lblCompanyModules" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Settings" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="div5" runat="server" class="menuArea">
		<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="ImageButton1" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/training-icon.jpg" OnClick="ImageButton1_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="LinkButton1" runat="server" CssClass="menuPageText" Text="Training Materials" OnClick="LinkButton1_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label1" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Training Materials" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="div6" runat="server" class="menuArea">
		<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="ImageButton2" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="ImageButton2_Click"  /></td>
				<td class="menuTitle"><asp:LinkButton ID="LinkButton2" runat="server" CssClass="menuPageText" Text="Corporate Items" OnClick="LinkButton2_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label2" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Corporate Item Lists" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="div7" runat="server" class="menuArea">
		<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnThemeMaint" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/templateditor.jpg" OnClick="btnThemeMaint_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkThemeMaintenance" runat="server" CssClass="menuPageText" Text="Theme Maintenance" OnClick="lnkThemeMaintenance_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label3" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Theme Templates" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="div8" runat="server" class="menuArea">
		<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnSecurityprofiles" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/users.jpg" OnClick="btnSecurityprofiles_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkSecurityprofiles" runat="server" CssClass="menuPageText" Text="Security Profiles" OnClick="lnkSecurityprofiles_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label4" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Security Profiles" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="div9" runat="server" class="menuArea" visible="false">
		<fieldset class="menuBorder">
		<table class="menuItem"  >
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="ImageButton3" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/users.jpg" OnClick="btnSoftwareUpdates_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="LinkButton3" runat="server" CssClass="menuPageText" Text="Software Updates" OnClick="lnkSoftwareUpdates_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label5" runat="server" CssClass="menuPageText" Text="Manual Software Updates" /></td>
			</tr>
		</table>
	</fieldset>
</div>
<div id="generateLicenseKeyMenuItem" runat="server" class="menuArea" visible="false">
	<fieldset class="menuBorder">
		<table class="menuItem">
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnGenerateLicenseKeys" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/security.jpg" OnClick="btnGenerateLicenseKeys_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkGenerateLicenseKeys" runat="server" CssClass="menuPageText" Text="Generate License Keys" OnClick="lnkGenerateLicenseKeys_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label6" runat="server" CssClass="menuPageText" Text="Generate new Client and Transaction Manager Keys" /></td>
			</tr>
		</table>
	</fieldset>
</div>

<div id="licenseKeyMaintenanceMenuItem" runat="server" class="menuArea" visible="false">
	<fieldset class="menuBorder">
		<table class="menuItem">
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnLicenseKeyMaintenance" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/security.jpg" OnClick="btnLicenseKeyMaintenance_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkLicenseKeyMaintenance" runat="server" CssClass="menuPageText" Text="License Key Maintenance" OnClick="lnkLicenseKeyMaintenance_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label7" runat="server" CssClass="menuPageText" Text="Search, Reset, and Delete existing keys" /></td>
			</tr>
		</table>
	</fieldset>
</div>

<div id="mobileAppsMenuItem" runat="server" class="menuArea" visible="false">
	<fieldset class="menuBorder">
		<table class="menuItem">
			<tr>
				<td align="left" class="menuImage"><asp:ImageButton ID="btnMobileApps" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/Online-Ordering.jpg" OnClick="btnMobileApps_Click" /></td>
				<td class="menuTitle"><asp:LinkButton ID="lnkMobileApps" runat="server" CssClass="menuPageText" Text="Mobile Apps Management" OnClick="btnMobileApps_Click" ></asp:LinkButton></td>
				<td class="menuDescription"><asp:Label ID="Label9" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Mobile Apps" /></td>
			</tr>
		</table>
	</fieldset>
</div>

</asp:Content>