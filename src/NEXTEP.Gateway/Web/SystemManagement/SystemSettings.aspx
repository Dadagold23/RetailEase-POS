<%@ Page Title="System Settings" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SystemSettings.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.SystemSettings" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">

<style type="text/css">
    #divImages {
        background-color: rgb(224, 224, 224); 
        border-style: solid; 
        height: 245px; 
        width: 325px; 
        text-align: center; 
        white-space: nowrap; 
        position: absolute; 
        left: 50%; 
        top: 40%; 
        z-index: 1000; 
    }

    #imgRaster {
        max-height: 100%; 
        max-width: 100%;
    }
</style>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">
    <div id="divImages" style="display:none;">
        <img id="imgRaster" src="../../Images/preview-unavailable.jpg" />
    </div>

	<iframe runat="server" id="nsmframe" src="NSM/Server.html" class="NSMFrame" frameborder="0"></iframe>
	<div runat="server" id="IEWarning" visible ="false">
        System Settings Does Not Support Internet Explor Please Choose A Different Browser. 
    </div>
</asp:Content>