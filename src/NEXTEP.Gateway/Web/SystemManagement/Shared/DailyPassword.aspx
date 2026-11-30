<%@ Page Title="Daily Password" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="DailyPassword.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.DailyPassword" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">
    <asp:Label ID="lblDescription" runat="server" Text="Today's password is:"></asp:Label>
<asp:Label ID="lblPassword" runat="server"></asp:Label>
    </asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">
    </asp:Content>
