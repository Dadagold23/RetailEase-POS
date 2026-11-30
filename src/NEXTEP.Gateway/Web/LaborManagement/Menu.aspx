<%@ Page Title="Employees" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.Menu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

 <div id="employees_menuArea" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem" cellspacing="2" >
            <tr>
                <td class="menuImage">
                    <asp:ImageButton ID="btnEmployees" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/employees.jpg"
                                    OnClick="btnEmployees_Click" />
                </td>
                <td class="menuTitle">
                  <asp:LinkButton ID="lnkEmployees" runat="server" CssClass="menuPageText" Text="Employees"
                                                OnClick="lnkEmployees_Click"></asp:LinkButton>
          
                </td>
                <td class="menuDescription">
                   <asp:Label ID="lblEmployees" runat="server" CssClass="menuPageText" 
                                                Text="Manage Location Employees" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_Employees" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>

 <div id="security_menuArea" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem" cellspacing="2" >
            <tr>
                <td class="menuImage">
                      <asp:ImageButton ID="btnEmployeeSecurity" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/security.jpg"
                                    OnClick="btnEmployeeSecurity_Click" />
                </td>
                <td class="menuTitle">
                  <asp:LinkButton ID="lnkEmployeeSecurity" runat="server" CssClass="menuPageText" Text="Security"
                                                OnClick="lnkEmployeeSecurity_Click"></asp:LinkButton>
          
                </td>
                <td class="menuDescription">
                   <asp:Label ID="lblEmployeeSecurity" runat="server" CssClass="menuPageText" Text="Manage Employee Roles and Capabilities" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_EmployeeSecurity" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>


 <div id="positions_menuArea" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem" cellspacing="2" >
            <tr>
                <td class="menuImage">
                       <asp:ImageButton ID="btnPositions" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/positions.jpg"
                                    OnClick="btnPositions_Click" />
                </td>
                <td class="menuTitle">
                 <asp:LinkButton ID="lnkPositions" runat="server" CssClass="menuPageText" Text="Positions"
                                                OnClick="lnkPositions_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                   <asp:Label ID="lblPositions" runat="server" CssClass="menuPageText" 
                                                Text="Manage Location Positions" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_Positions" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>


 <div id="scheduling_menuArea" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem" cellspacing="2" >
            <tr>
                <td class="menuImage">
                        <asp:ImageButton ID="btnScheduling" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/scheduling.jpg"
                                    OnClick="btnScheduling_Click" />
                </td>
                <td class="menuTitle">
                 <asp:LinkButton ID="lnkScheduling" runat="server" CssClass="menuPageText" Text="Scheduling"
                                                OnClick="lnkScheduling_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                   <asp:Label ID="lblScheduling" runat="server" CssClass="menuPageText" 
                                                Text="Manage Employee Schedules" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_EmployeeSchedule" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>


 <div id="timeEntry_menuArea" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem" cellspacing="2" >
            <tr>
                <td class="menuImage">
                       <asp:ImageButton ID="btnTimeEntry" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/scheduling.jpg"
                                    OnClick="btnTimeEntry_Click" />
                </td>
                <td class="menuTitle">
                 <asp:LinkButton ID="lnkTimeEntry" runat="server" CssClass="menuPageText" Text="Time Entry"
                                                OnClick="lnkTimeEntry_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                  <asp:Label ID="Label1" runat="server" CssClass="menuPageText" 
                                                Text="Manage and Review Employee Time Entry Records" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_ClockInOut" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>

<div id="overTime_menuArea" runat="server" class="menuArea">
    <fieldset class="menuBorder">
        <table class="menuItem" cellspacing="2" >
            <tr>
                <td class="menuImage">
                       <asp:ImageButton ID="btnOvertime" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/scheduling.jpg"
                                    OnClick="btnOvertime_Click" />
                </td>
                <td class="menuTitle">
                 <asp:LinkButton ID="lnkOvertime" runat="server" CssClass="menuPageText" Text="Overtime Rules"
                                                OnClick="lnkOvertime_Click"></asp:LinkButton>
                </td>
                <td class="menuDescription">
                  <asp:Label ID="Label2" runat="server" CssClass="menuPageText" 
                                                Text="Manage Rules for Overtime Pay" />
                </td>
				<td style="width: 20px;"><a href="#" name="MenuCounter_Overtime" class="MenuCount"></a></td>
            </tr>                                                    
        </table>
    </fieldset>
</div>
</asp:Content>
