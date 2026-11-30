<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.WebDashboard.DefaultMVC" Title="Dashboard" EnableEventValidation ="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
<script src="../../Scripts/jquery.validate.min.js"></script>
<script src="../../Scripts/jquery.validate.unobtrusive.min.js"></script>

    <div id="dashboard-container"><center><img src="../../Images/Circle-loader.gif" /></center></div>
    <script>
        $.ajax({
            url: '../../Dashboard/DashBoard',
            type: 'GET',
            cache: false,
            success: function (data) {
                $("#dashboard-container").html(data);
            },
            error: function (jqXHR, textStatus, errorThrown) {
                var error = '<div class="panel panel-danger"><div class="panel-heading"><center>Sorry, no dashboard data at this time.</center></div></div>';
                $("#dashboard-container").html(error);
                console.log(jqXHR, textStatus, errorThrown);
            }
        });

    </script>

</asp:Content>