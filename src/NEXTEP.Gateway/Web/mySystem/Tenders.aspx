<%@ Page Title="Tenders" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Tenders.aspx.cs" Inherits="NEXTEP.Gateway.Web.mySystem.Tenders" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="header" ContentPlaceHolderID="head" runat="server">
	<meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1"/>
    <meta name="viewport" content="width=device-width"/>
    <title></title>
    <link href="../SystemManagement/NSM/css/normalize.css" rel="stylesheet"/>
    <link href="../SystemManagement/NSM/css/main.css" rel="stylesheet"/>
    <link href="../SystemManagement/NSM/css/shared.css" rel="stylesheet"/><!-- items shared between system management and mysystem -->
    <link href="../SystemManagement/NSM/css/toastr.css" rel="stylesheet"/>
    <link href="//netdna.bootstrapcdn.com/font-awesome/4.0.3/css/font-awesome.css" rel="stylesheet"/>
    <link href="../SystemManagement/NSM/css/jquery-ui-1.10.3.custom.min.css" rel="stylesheet"/>
    <link href="../SystemManagement/NSM/css/jquery.colorpicker.css" rel="stylesheet"/>
    <link href="../SystemManagement/NSM/css/anytime.5.0.5.css" rel="stylesheet"/>
	<style>       
        #main {
            overflow: hidden;
        }
    </style>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	<iframe id="tendersFrame" name="tendersFrame" style="width: 100%; height: 100%;" frameborder="0" src="Tenders.html"></iframe> 
   <asp:HiddenField runat="server" ID="pageRightHidden" />
   <asp:HiddenField runat="server" ID="isMysystemHidden" />
	<!--Scripts-->
    <script src="../SystemManagement/NSM/js/Libs/spin.min.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/jquery-1.10.2.min.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/jquery.validate.min.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/toastr.min.js"></script>
    <script src="../../Scripts/knockout-3.1.0.js"></script>
    <script src="../../Scripts/knockout.mapping-latest.debug.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/anytime.5.0.5.js"></script>
    <script src="../SystemManagement/NSM/js/Utilities.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/sammy.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/cookies.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/bootstrap-tab.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/bootstrap-tooltip.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/jquery-ui-1.10.3.custom.min.js"></script>
    <script src="../SystemManagement/NSM/js/Libs/jquery.colorpicker.js"></script>
</asp:Content>
