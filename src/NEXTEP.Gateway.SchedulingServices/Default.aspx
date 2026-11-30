<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.SchedulingServices.Default" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="style/bootstrap.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">

        <telerik:RadScriptManager ID="scriptMan" runat="server"></telerik:RadScriptManager>

        <div class="container" style="padding-bottom: 50px">
            <div class="row">
                <div class="col-sm-12 text-center">
                    <h1>mynextep.net schedulers</h1>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12 text-center">
                    <h4>
                        <asp:Label ID="txtInfo" runat="server"></asp:Label></h4>
                </div>
            </div>
            <div class="row" style="padding-top: 15px">
                <div class="col-sm-12 text-center">
                    <b>'Run Now' Options:
                    </b>
                </div>
            </div>
            <div class="row" style="padding-top: 15px">
                <div class="col-sm-12 text-center">
                    <b>Hour:</b>
                    <asp:DropDownList ID="ddlRunHour" runat="server" Font-Bold="true">
                        <asp:ListItem Value="0" Text="Midnight"></asp:ListItem>
                        <asp:ListItem Value="1" Text="1 AM"></asp:ListItem>
                        <asp:ListItem Value="2" Text="2 AM"></asp:ListItem>
                        <asp:ListItem Value="3" Text="3 AM"></asp:ListItem>
                        <asp:ListItem Value="4" Text="4 AM"></asp:ListItem>
                        <asp:ListItem Value="5" Text="5 AM"></asp:ListItem>
                        <asp:ListItem Value="6" Text="6 AM"></asp:ListItem>
                        <asp:ListItem Value="7" Text="7 AM"></asp:ListItem>
                        <asp:ListItem Value="8" Text="8 AM"></asp:ListItem>
                        <asp:ListItem Value="9" Text="9 AM"></asp:ListItem>
                        <asp:ListItem Value="10" Text="10 AM"></asp:ListItem>
                        <asp:ListItem Value="11" Text="11 AM"></asp:ListItem>
                        <asp:ListItem Value="12" Text="Noon"></asp:ListItem>
                        <asp:ListItem Value="13" Text="1 PM"></asp:ListItem>
                        <asp:ListItem Value="14" Text="2 PM"></asp:ListItem>
                        <asp:ListItem Value="15" Text="3 PM"></asp:ListItem>
                        <asp:ListItem Value="16" Text="4 PM"></asp:ListItem>
                        <asp:ListItem Value="17" Text="5 PM"></asp:ListItem>
                        <asp:ListItem Value="18" Text="6 PM"></asp:ListItem>
                        <asp:ListItem Value="19" Text="7 PM"></asp:ListItem>
                        <asp:ListItem Value="20" Text="8 PM"></asp:ListItem>
                        <asp:ListItem Value="21" Text="9 PM"></asp:ListItem>
                        <asp:ListItem Value="22" Text="10 PM"></asp:ListItem>
                        <asp:ListItem Value="23" Text="11 PM"></asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;
                    <b >Day: </b>
                    <telerik:RadDatePicker DateInput-Font-Bold="true" Font-Bold="true" runat="server" ID="txtDay" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday"></telerik:RadDatePicker>
                </div>
            </div>
        </div>
        <div class="container">
            <asp:Repeater ID="rpSchedules" runat="server">
                <HeaderTemplate>
                    <div class="row glyphicon-bold" style="padding-bottom: 15px;">
                        <div class="col-sm-1"></div>
                        <div class="col-sm-1 text-center">
                            <b>Company</b>
                        </div>
                        <div class="col-sm-2 text-center">
                            <b>Job Type</b>
                        </div>
                        <div class="col-sm-3 text-center">
                            <b>Last Start / End / # Jobs</b>
                        </div>
                        <div class="col-sm-4 text-center">
                            <b>Manual Run Options</b>
                        </div>
                        <div class="col-sm-1"></div>
                    </div>
                </HeaderTemplate>
                <ItemTemplate>
                    <div class="row" style="padding-bottom: 5px">
                        <div class="col-sm-1 text-left"></div>
                        <div class="col-sm-1 text-center">
                            <%# ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).CompanyCode.ToString() %>
                        </div>
                        <div class="col-sm-2 text-center">
                            <%# ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).JobsType.ToString() %>
                        </div>
                        <div class="col-sm-3 text-center">
                            <%# ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).LastRunStart == null ? "Never" : ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).LastRunStart.Value.ToShortTimeString() %>
                            /<%# ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).LastRunEnd == null ? "Never" :((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).LastRunEnd.Value.ToShortTimeString() %>
                            /<%# ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).LastRunJobCount.ToString() %>
                        </div>
                        <div class="col-sm-4 text-center">
                            <asp:Button ID="btnForceRun" runat="server" Text="Run Now" CommandArgument="<%# ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).SchedulerId.ToString() %>" OnClick="btnForceRun_Click" OnClientClick="return confirm('Force this scheduler to run now?');" />
                            <asp:Button ID="btnRunOrphaned" runat="server" Text="Pending" CommandArgument="<%# ((NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler)Container.DataItem).SchedulerId.ToString() %>" OnClick="btnRunOrphaned_Click" OnClientClick="return confirm('Force this scheduler to run any pending (not finished) jobs?');" />
                        </div>
                        <div class="col-sm-1"></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <div class="row" style="padding-top: 50px">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="Button1" runat="server" Text="Refresh" OnClick="btnRefresh_Click" Width="150px" />
                </div>
            </div>
            <div class="row" style="padding-top: 15px">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnReset" runat="server" Text="Start Schedulers" OnClick="btnReset_Click" OnClientClick="return confirm('Force Start all schedulers?');" Width="150px" />
                </div>
            </div>
            <div class="row" style="padding-top: 15px">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnStopAll" runat="server" Text="Stop Schedulers" OnClick="btnStopAll_Click" OnClientClick="return confirm('Force Stop all schedulers?');" Width="150px" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>

