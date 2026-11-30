<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.SoftwareUpdatesManagement.Default" Title="Software Updates Management" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <link href="~/../../../Areas/SoftwareUpdates/Content/SoftwareUpdates.css" rel="stylesheet" />
    
    <div id="software-updates-container" ><center><img src="../../Images/Circle-loader.gif" /></center></div>

    <script src="~/../../../Scripts/knockout-3.1.0.js"></script>
    <script src="~/../../../Scripts/knockout.cleanup.js"></script>
    <script src="~/../../../Scripts/jquery.validate.min.js"></script>
    <script src="~/../../../Scripts/jquery.validate.unobtrusive.min.js"></script>   
    <script src="~/../../../Areas/SoftwareUpdates/Scripts/SoftwareUpdatesMgmt.js" ></script>
    <script src="~/../../../Areas/SoftwareUpdates/Scripts/Deployment.js"></script>
    <script src="~/../../../Areas/SoftwareUpdates/Scripts/ReportExclusion.js"></script>
    <script src="~/../../../Areas/SoftwareUpdates/Scripts/Product.js"></script>
    <script src="~/../../../Areas/SoftwareUpdates/Scripts/Release.js"></script>
    <script src="~/../../../Areas/SoftwareUpdates/Scripts/ThreadAssignment.js"></script>
    <script src="~/../../../Areas/SoftwareUpdates/Scripts/UpdateThreads.js"></script>
    <script>
        _softwareUpdates.loadContent("Deployment", "#software-updates-container",'<div class="panel panel-danger"><div class="panel-heading"><center>Sorry, unable to load Software Updates Management.</center></div></div>');

    </script>

</asp:Content>