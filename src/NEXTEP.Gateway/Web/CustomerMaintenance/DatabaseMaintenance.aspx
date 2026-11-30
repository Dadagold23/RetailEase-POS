<%@ Page Title="Database Maintenance" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="DatabaseMaintenance.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.DatabaseMaintenance" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
.RadPicker{vertical-align:middle}.RadPicker{vertical-align:middle}.RadPicker{vertical-align:middle}.RadPicker{vertical-align:middle}.RadPicker{vertical-align:middle}.RadPicker{vertical-align:middle}.RadPicker{vertical-align:middle}.rdfd_{position:absolute}.rdfd_{position:absolute}.rdfd_{position:absolute}.rdfd_{position:absolute}.rdfd_{position:absolute}.rdfd_{position:absolute}.rdfd_{position:absolute}.rdfd_{position:absolute}.rdfd_{position:absolute}.RadPicker .rcTable{table-layout:auto}.RadPicker .rcTable{table-layout:auto}.RadPicker .rcTable{table-layout:auto}.RadPicker .rcTable{table-layout:auto}.RadPicker .rcTable{table-layout:auto}.RadPicker .rcTable{table-layout:auto}.RadPicker .rcTable{table-layout:auto}.RadPicker .RadInput{vertical-align:baseline}.RadPicker .RadInput{vertical-align:baseline}.RadPicker .RadInput{vertical-align:baseline}.RadPicker .RadInput{vertical-align:baseline}.RadPicker .RadInput{vertical-align:baseline}.RadPicker .RadInput{vertical-align:baseline}.RadPicker .RadInput{vertical-align:baseline}.RadInput_Default{font:12px "segoe ui",arial,sans-serif}.RadInput{vertical-align:middle}.RadInput_Default{font:12px "segoe ui",arial,sans-serif}.RadInput{vertical-align:middle}.RadInput{vertical-align:middle}.RadInput{vertical-align:middle}.RadInput_Default{font:12px "segoe ui",arial,sans-serif}.RadInput{vertical-align:middle}.RadInput_Default{font:12px "segoe ui",arial,sans-serif}.RadInput{vertical-align:middle}.RadInput_Default{font:12px "segoe ui",arial,sans-serif}.RadInput{vertical-align:middle}.RadInput_Default{font:12px "segoe ui",arial,sans-serif}.RadInput{vertical-align:middle}.RadInput_Default{font:12px "segoe ui",arial,sans-serif}.RadInput{vertical-align:middle}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadInput .riTextBox{height:17px}.RadPicker_Default .rcCalPopup{background-position:0 0}.RadPicker_Default .rcCalPopup{background-image:url('mvwres://Telerik.Web.UI, Version=2015.2.623.40, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Default.Calendar.sprite.gif')}.RadPicker .rcCalPopup{display:block;overflow:hidden;width:22px;height:22px;background-color:transparent;background-repeat:no-repeat;text-indent:-2222px;text-align:center;-webkit-box-sizing:content-box;-moz-box-sizing:content-box;box-sizing:content-box}.RadPicker_Default .rcCalPopup{background-position:0 0}.RadPicker_Default .rcCalPopup{background-image:url('mvwres://Telerik.Web.UI, Version=2015.2.623.40, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Default.Calendar.sprite.gif')}.RadPicker .rcCalPopup{display:block;overflow:hidden;width:22px;height:22px;background-color:transparent;background-repeat:no-repeat;text-indent:-2222px;text-align:center;-webkit-box-sizing:content-box;-moz-box-sizing:content-box;box-sizing:content-box}.RadPicker_Default .rcCalPopup{background-position:0 0}.RadPicker_Default .rcCalPopup{background-image:url('mvwres://Telerik.Web.UI, Version=2015.2.623.40, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Default.Calendar.sprite.gif')}.RadPicker .rcCalPopup{display:block;overflow:hidden;width:22px;height:22px;background-color:transparent;background-repeat:no-repeat;text-indent:-2222px;text-align:center;-webkit-box-sizing:content-box;-moz-box-sizing:content-box;box-sizing:content-box}.RadPicker_Default .rcCalPopup{background-position:0 0}.RadPicker_Default .rcCalPopup{background-image:url('mvwres://Telerik.Web.UI, Version=2015.2.623.40, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Default.Calendar.sprite.gif')}.RadPicker .rcCalPopup{display:block;overflow:hidden;width:22px;height:22px;background-color:transparent;background-repeat:no-repeat;text-indent:-2222px;text-align:center;-webkit-box-sizing:content-box;-moz-box-sizing:content-box;box-sizing:content-box}.RadPicker_Default .rcCalPopup{background-position:0 0}.RadPicker_Default .rcCalPopup{background-image:url('mvwres://Telerik.Web.UI, Version=2015.2.623.40, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Default.Calendar.sprite.gif')}.RadPicker .rcCalPopup{display:block;overflow:hidden;width:22px;height:22px;background-color:transparent;background-repeat:no-repeat;text-indent:-2222px;text-align:center;-webkit-box-sizing:content-box;-moz-box-sizing:content-box;box-sizing:content-box}.RadPicker_Default .rcCalPopup{background-position:0 0}.RadPicker_Default .rcCalPopup{background-image:url('mvwres://Telerik.Web.UI, Version=2015.2.623.40, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Default.Calendar.sprite.gif')}.RadPicker .rcCalPopup{display:block;overflow:hidden;width:22px;height:22px;background-color:transparent;background-repeat:no-repeat;text-indent:-2222px;text-align:center;-webkit-box-sizing:content-box;-moz-box-sizing:content-box;box-sizing:content-box}.RadPicker_Default .rcCalPopup{background-position:0 0}.RadPicker_Default .rcCalPopup{background-image:url('mvwres://Telerik.Web.UI, Version=2015.2.623.40, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Default.Calendar.sprite.gif')}.RadPicker .rcCalPopup{display:block;overflow:hidden;width:22px;height:22px;background-color:transparent;background-repeat:no-repeat;text-indent:-2222px;text-align:center;-webkit-box-sizing:content-box;-moz-box-sizing:content-box;box-sizing:content-box}
        </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server"> 
    <asp:Panel ID="pnlDatabaseMaintenance" runat="server" Visible="true">
		<div id="DBMaintenanceComplete" runat="server" class="editor" visible="false">
            <div>
                MAINTENANCE COMPLETE
            </div>
		</div>
		<div id="maintFooter" runat="server" class="editorfooter" style="max-width:801px;padding-top:40px;">
            <p>Database Maintenance is a special permission tool that
                allows you to purge old data from your foundation database that is no longer
                needed. Using the calendar to set the <b style='font-weight:300'>Base
                Date</b> field will automatically set the <b style='mso-bidi-font-weight:normal'>Cutoff
                Date</b> to 2 years prior to the <b style='mso-bidi-font-weight:normal'>Base
                Date</b>. By having the <b style='mso-bidi-font-weight:normal'>Cutoff Date </b>set
                and selecting <b style='mso-bidi-font-weight:normal'>Run Maintenance </b>any
                and all data that came in before that date will be purged from the Foundation
                database. This helps to clean up databases that are becoming too large in size,
                and helps to eliminate data that is no longer needed.
            </p>
            <p>The mynextep database can also be purged using this tool. By
                selecting the <b style='mso-bidi-font-weight:normal'>Run on MyNextep DB</b>
                checkbox before pressing the <b style='mso-bidi-font-weight:normal'>Run
                Maintenance</b> button, both the Foundation database and the mynextep database
                will be purged of all data that came in before the selected <b
                style='mso-bidi-font-weight:normal'>Cutoff Date</b>. This allows database
                maintenance to be done one time, instead of multiple times, when more than one
                database needs purging.
            </p>
            <div style="text-align:left">
		        <div style="text-align:left">
                    <asp:Label ID="lblBaseDate" runat="server" CssClass="labelText" Text="Base Date:" Width="120px" />
                    <telerik:RadDatePicker ID="dpBaseDate" runat="server" Calendar-FirstDayOfWeek="Monday" ShowRowHeaders="false" Width="100px" AutoPostBack="true" OnSelectedDateChanged="dpBaseDate_SelectedDateChanged">
                    </telerik:RadDatePicker>
                </div>
                <div style="text-align:left;padding-top:10px;">
                     <asp:Label ID="lblCutoffDate" runat="server" CssClass="labelText" Text="Cutoff Date:" Width="120px" />
                     <asp:TextBox ID="txtCutoffDate" runat="server" CssClass="dataText" ReadOnly="true" Width="74px"></asp:TextBox>
                     &nbsp;<span class="labelText">Any records prior to this date will be removed</span>
                </div>
                <div style="text-align:left;padding-top:10px;">
                    <asp:Label ID="lblMyNextep" runat="server" CssClass="labelText" Text="Run on MyNextep DB:" Width="120px" />
                    <asp:CheckBox ID="chkMyNextep" runat="server" CssClass="dataText" Checked="false" AutoPostBack="false"/>
                </div>
                <div style="text-align:left;padding-top:10px;">
		            <asp:Button ID="btnRunMaintenance" runat="server" Text="Run Maintenance" OnClick="btnRunMaintenance_Click" Height="52px" Width="260px"  />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnGenerateScript" runat="server" Text="Generate SQL scripts" OnClick="btnGenerateScript_Click" Height="52px" Width="260px" Visible="false" />
                    &nbsp;
                    <br />
                    <asp:Image ID="imgProgress" runat="server" ImageUrl="~/Images/processingbar.gif" AlternateText="" Visible="false"/>
                    <br />
                    <asp:Label ID="lblDescription" runat="server" Visible="false"></asp:Label>
                </div>
            </div>
		</div>
    </asp:Panel>
</asp:Content>