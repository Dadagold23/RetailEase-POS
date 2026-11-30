<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ViewReport.aspx.cs" Inherits="NEXTEP.Gateway.Web.Reporting.ViewReport" Title="View Report" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript">
        _ph_offset = 45;
        function DownloadScript() {
            __doPostBack();
        }
    </script>
    <script>
        $(document).ready(function () {
            var iheight = $(window).height();
            var fudgefactor = 50;
            var p = $("#pnlViewExport");
            var bottom = iheight - ($("#pnlViewExport").outerHeight() + fudgefactor);
            iheight = bottom;

            $("#rpt-container").height(iheight);
        });
    </script>

    <asp:Panel Style="padding-top: 10px;" ID="pnlViewExport" runat="server" Visible="false">
        <div id="tbParams2" runat="server" class="editorContainer">
            <div class="editor">
                <div class="editorTitle">
                    <asp:Label ID="lblheader" runat="server" Text="Report Complete" Class="editorTitleText"></asp:Label>
                </div>
                <div>
                    <asp:Label ID="lblExportResults" runat="server"
                        Text="Your download should start in just moment. If download does not start click " CssClass="labelText"></asp:Label>
                    <asp:LinkButton ID="lnkDownLoad" runat="server" Text="here" OnClick="lnkDownLoad_Click" CssClass="labelText"></asp:LinkButton>
                </div>
            </div>
        </div>
    </asp:Panel>
    <div id="rptcontainer" runat="server" class="reportviewdiv">

        <rsweb:ReportViewer ID="reportViewer"
            runat="server"
            BorderColor="Black"
            BorderStyle="None"
            BorderWidth="1px"
            ShowPrintButton="False"
            ExportContentDisposition="AlwaysAttachment"
            ShowCredentialPrompts="False"
            ShowDocumentMapButton="False"
            ShowFindControls="False"
            ShowParameterPrompts="False"
            ShowRefreshButton="False"
            BackColor="#FFFFFF"
            Font-Names="Futura PT Book"
            Font-Size="8pt"
            WaitControlDisplayAfter="500"
            AsyncRendering="True"
            DocumentMapWidth="800px"
            OnReportError="reportViewer_ReportError"
            SizeToReportContent="true"
            CssClass="reportViewer">
        </rsweb:ReportViewer>
    </div>
</asp:Content>