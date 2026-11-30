<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ClockInOutEditForm.ascx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.ClockInOutEditForm" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<table class="pageToolbar" style="width:100%">
    <tr>
        <td align="left"  style="height: 27px">
            <asp:Label ID="lblSearch" runat="server" CssClass="labelText"  Text="Employee:"/>&nbsp;
        </td>
        <td style="text-align:left">
            <asp:DropDownList ID="ddlEmployee"  runat="server" DataTextField="employeeName" AutoPostBack="true" DataValueField="EmployeeId" OnSelectedIndexChanged="ddlEmployee_SelectedIndexChanged" ></asp:DropDownList>
            <asp:Label ID="lblEmployeeName" runat="server" CssClass="labelText" Text="" />
        </td>          
    </tr>

        <tr>
        <td style="width:100px" ><asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Clock In Date/Time:" />&nbsp;</td>
        <td>
            <telerik:RadDateTimePicker ID="txtEntryStart" runat="server" OnSelectedDateChanged="txtEntryStart_SelectedDateChanged" AutoPostBack="true" AutoPostBackControl="Both">
                <ClientEvents OnDateSelected="OnValueChanged" />
            </telerik:RadDateTimePicker>
            <asp:RequiredFieldValidator ID="reqStart" ControlToValidate="txtEntryStart" ErrorMessage="Clock in Date/Time is required" Text="*" runat="server"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td style="width:100px"><asp:Label ID="lblEndDate" runat="server" CssClass="labelText" Text="Clock Out Date/Time:" /></td>
        <td>
            <telerik:RadDateTimePicker ID="txtEntryEnd" runat="server" ></telerik:RadDateTimePicker>
            <asp:RequiredFieldValidator ID="reqEnd"  ControlToValidate="txtEntryEnd" ErrorMessage="Clock Out Date/Time is required" Text="*" runat="server"></asp:RequiredFieldValidator>
        </td>
    </tr>
	 <tr>
        <td style="width:100px"><asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Position:" /></td>
        <td>
            <asp:DropDownList ID="ddposition" runat="server" AppendDataBoundItems="false" >
				<asp:ListItem Text="" Value=""></asp:ListItem>
            </asp:DropDownList>
            <asp:Label ID="lblNoPositions" Visible="false" runat="server" Text="" CssClass="labelPagerText" Style="padding-left:20px;">* Employee has no Position for this Clock In date</asp:Label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1"  ControlToValidate="ddposition" ErrorMessage="Position is required" Text="*" runat="server"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="80px" Text="Save" runat="server" />
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" Text="Cancel" runat="server" />
        </td>
    </tr>
</table>
