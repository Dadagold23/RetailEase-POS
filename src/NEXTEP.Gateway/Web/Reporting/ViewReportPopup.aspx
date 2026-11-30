<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewReportPopup.aspx.cs"
    Inherits="NEXTEP.Gateway.Web.Reporting.ViewReportPopup" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Report</title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager runat="server" ID="manager">
    </asp:ScriptManager>
    <asp:Panel runat="server" ID="panMain" Height="700px">
        <rsweb:ReportViewer ID="ReportViewer" runat="server" BorderColor="Black" BorderStyle="None"
            Height="700px" Width="100%" SizeToReportContent="false" ShowPrintButton="False"
            ExportContentDisposition="AlwaysAttachment" ShowCredentialPrompts="False" ShowDocumentMapButton="False"
            ShowFindControls="False" ShowParameterPrompts="False" ShowRefreshButton="False"
            BackColor="#FFFFFF" Font-Size="9pt" WaitControlDisplayAfter="500">
        </rsweb:ReportViewer>
    </asp:Panel>
    </form>
</body>
</html>
