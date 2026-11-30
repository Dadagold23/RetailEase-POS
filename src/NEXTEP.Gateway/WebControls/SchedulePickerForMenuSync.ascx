<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SchedulePickerForMenuSync.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.SchedulePickerForMenuSync" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<table style="width:100%; " > 
    <tr>
        <td style="width:88px">
            <asp:Label ID="Label2" runat="server" CssClass="labelText" Text="Frequency:" />
        </td>
        <td>
            <asp:DropDownList ID="ddlSchedule" runat="server" AutoPostBack="true" CssClass="dataText" OnTextChanged="ddlSchedule_SelectedIndexChanged">
                <asp:ListItem Value="0" Text="Daily" Selected="true"></asp:ListItem>
                <asp:ListItem Value="1" Text="Weekly"></asp:ListItem>
                <asp:ListItem Value="2" Text="Monthly"></asp:ListItem>
            </asp:DropDownList>
            <asp:Label ID="lblScheduleText" runat="server" CssClass="labelText" Text="will run daily Monday-Sunday" />
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:LinkButton ID="lnkShowAdvanced" CssClass="labelText" runat="server" Text="Show Advanced" OnClick="lnkShowAdvanced_Click" CausesValidation="false"></asp:LinkButton>
        </td>
    </tr>
    <tbody id="tbSubFreqOptions" runat="server">
        <tr>
            <td>
                <asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Every" />
            </td>
            <td>
                <%--<asp:TextBox ID="txtSubFreq" runat="server"></asp:TextBox>--%>

                <telerik:RadNumericTextBox ID="txtSubFreq" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
                    NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="1" MaxValue="64"
                    EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="2" Width="60px" />

                <asp:Label ID="lblSubFreqText" runat="server" CssClass="labelText" Text="Day(s)" />
            </td>
        </tr>
    </tbody>
    <tbody id="tbWeekOptions" runat="server">
        <tr>
            <td>
                
            </td>
            <td>
                <asp:CheckBox ID="chkSun" runat="server" CssClass="labelText" Text="Sunday" />&nbsp;&nbsp;
                <asp:CheckBox ID="chkMon" runat="server" CssClass="labelText" Text="Monday" />&nbsp;&nbsp;
                <asp:CheckBox ID="chkTues" runat="server" CssClass="labelText" Text="Tuesday" />&nbsp;&nbsp;
                <asp:CheckBox ID="chkWed" runat="server" CssClass="labelText" Text="Wednesday" />&nbsp;&nbsp;
                <asp:CheckBox ID="chkThurs" runat="server" CssClass="labelText" Text="Thursday" />&nbsp;&nbsp;
                <asp:CheckBox ID="chkFri" runat="server" CssClass="labelText" Text="Friday" />&nbsp;&nbsp;
                <asp:CheckBox ID="chkSat" runat="server" CssClass="labelText" Text="Saturday" />
            </td>
        </tr>
    </tbody>
    <tbody id="tbMonthOptions" runat="server">
        <tr>
            <td>
                <asp:Label ID="Label4" runat="server" CssClass="labelText" Text="Of Every" />
            </td>
            <td>
                 <telerik:RadNumericTextBox ID="txtMonthFreq" runat="server" Type="Number" 
                     NumberFormat-DecimalDigits="0"
                    NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="1" MaxValue="6"
                    EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="2" Width="60px" />
                <asp:Label ID="Label5" runat="server" CssClass="labelText" Text="Month(s)" />
                
            </td>
        </tr>
    </tbody>
    <tbody id="tbHourOptions" runat="server">
        <tr>
            <td>
                <asp:Label ID="Label6" runat="server" CssClass="labelText" Text="Time of Day" />
            </td>
            <td>
                <asp:DropDownList ID="ddlHour" runat="server" CssClass="dataText">
                    <asp:ListItem Text="Midnight" Value="0"></asp:ListItem>
                    <asp:ListItem Text="1 AM" Value="1"></asp:ListItem>
                    <asp:ListItem Text="2 AM" Value="2"></asp:ListItem>
                    <asp:ListItem Text="3 AM" Value="3"></asp:ListItem>
                    <asp:ListItem Text="4 AM" Value="4"></asp:ListItem>
                    <asp:ListItem Text="5 AM" Value="5"></asp:ListItem>
                    <asp:ListItem Text="6 AM" Value="6"></asp:ListItem>
                    <asp:ListItem Text="7 AM" Value="7"></asp:ListItem>
                    <asp:ListItem Text="8 AM" Value="8"></asp:ListItem>
                    <asp:ListItem Text="9 AM" Value="9"></asp:ListItem>
                    <asp:ListItem Text="10 AM" Value="10"></asp:ListItem>
                    <asp:ListItem Text="11 AM" Value="11"></asp:ListItem>
                    <asp:ListItem Text="Noon" Value="12"></asp:ListItem>
                    <asp:ListItem Text="1 PM" Value="13"></asp:ListItem>
                    <asp:ListItem Text="2 PM" Value="14"></asp:ListItem>
                    <asp:ListItem Text="3 PM" Value="15"></asp:ListItem>
                    <asp:ListItem Text="4 PM" Value="16"></asp:ListItem>
                    <asp:ListItem Text="5 PM" Value="17"></asp:ListItem>
                    <asp:ListItem Text="6 PM" Value="18"></asp:ListItem>
                    <asp:ListItem Text="7 PM" Value="19"></asp:ListItem>
                    <asp:ListItem Text="8 PM" Value="20"></asp:ListItem>
                    <asp:ListItem Text="9 PM" Value="21"></asp:ListItem>
                    <asp:ListItem Text="10 PM" Value="22"></asp:ListItem>
                    <asp:ListItem Text="11 PM" Value="23"></asp:ListItem>
                </asp:DropDownList>
                &nbsp;
                 <asp:DropDownList ID="ddlTimeZone" runat="server" CssClass="dataText"></asp:DropDownList>
            </td>
        </tr>
    </tbody>
    <tbody id="tbDateOptions" runat="server">
        <tr>
            <td>
                <asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Width="100px" Text="Schedule Start:" />
            </td>
            <td>
                <telerik:RadDatePicker runat="server" ID="txtStartDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="Label7" runat="server" CssClass="labelText" Width="100px" Text="Schedule End:" />
            </td>
            <td>
                <telerik:RadDatePicker runat="server" ID="txtEndDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
            </td>
        </tr>
    </tbody>
    <tr>
        <td colspan="2"><asp:LinkButton ID="lnkHideAdvanced" runat="server" Text="Hide Advanced" OnClick="lnkHideAdvanced_Click" CausesValidation="false"></asp:LinkButton></td>
    </tr>
</table>
