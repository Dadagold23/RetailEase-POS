<%@ Page Title="Report Usage" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ReportUsage.aspx.cs" Inherits="NEXTEP.Gateway.Web.Reporting.ReportUsage" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="headContent" ContentPlaceHolderID="head" runat="server">
	<style type="text/css">
		a {
			cursor: pointer;
		}
		
		div.modal-popup {
			background-color: whitesmoke;
			border: 2px gray solid;
			height: 600px;
			width: 800px;
		}

		div.padded {
			padding: 4px;
		}
	</style>

	<script src="../../Scripts/jquery-1.11.1.min.js"></script>

	<script type="text/javascript">
		function GetRadWindow()
		{
			var oWindow = null;

			if(window.radWindow)
			{
				oWindow = window.radWindow;
			}
			else if(window.frameElement.radWindow)
			{
				oWindow = window.frameElement.radWindow;
			}

			return oWindow;
		}

		function openDialog(reportId, reportName, companyId)
		{
			var windowManager = $find("<%=rwmReportUsageDetails.ClientID%>");
			windowManager.open("ReportUsageDetails.aspx?ReportId=" + reportId + "&ReportName=" + reportName, "rwReportUsageDetails");
		}
	</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphContentTop" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphu" runat="server">
</asp:Content>
<asp:Content ID="bodyContent" ContentPlaceHolderID="cph" runat="server">
	<div class="clearfix" style="width: 100%;">
		<div>
			<asp:updateprogress runat="server" id="uprgUpdateProgress">
				<progresstemplate></progresstemplate>
			</asp:updateprogress>
		</div>
		<asp:updatepanel runat="server" id="upnlUpdatePanel">
			<contenttemplate>
				<telerik:radwindowmanager runat="server" id="rwmReportUsageDetails">
					<Windows>
						<telerik:radwindow runat="server" id="rwReportUsageDetails" behaviors="None,Close,Move" rendermode="Lightweight" modal="True" reloadonshow="True" showcontentduringload="False" visibletitlebar="True" visiblestatusbar="True" height="500px" width="680px" keepinscreenbounds="True"></telerik:radwindow>
					</Windows>
				</telerik:radwindowmanager>
				
				<div class="editorContainer" style="width: 100%;">
					<div class="editorTitle padded">
						<div style="width: 100%; padding-bottom: 5px; text-align: center;">Filter Criteria</div>
						<div id="divFilterCriteriaRow1">
							<asp:label runat="server" id="lblUsername" text="Username:" cssclass="label" width="130px"></asp:label>
							<asp:textbox runat="server" id="tbUsername" cssclass="dataText"></asp:textbox>
							<asp:label runat="server" id="lblStartDate" text="Last Executed Start Date:" cssclass="label" width="130px"></asp:label>
							<telerik:raddatepicker runat="server" id="dpStartDate" calendar-FirstDayOfWeek="Monday"></telerik:raddatepicker>
							<asp:label runat="server" id="lblEndDate" text="Last Executed End Date:" cssclass="label" width="130px"></asp:label>
							<telerik:raddatepicker runat="server" id="dpEndDate" calendar-FirstDayOfWeek="Monday"></telerik:raddatepicker>
							<asp:button runat="server" id="btnFilter" text="Apply Filter" onclick="btnFilter_Click"/>
						</div>
					</div>
					
					<asp:gridview runat="server" id="gvReportUsage" allowpaging="True" pagesize="100" onpageindexchanging="gvReportUsage_OnPageIndexChanging" allowsorting="True" onsorting="gvReportUsage_Sorting" enableviewstate="True" width="100%">
						<headerstyle verticalalign="Middle"></headerstyle>
						<columns>
							<asp:templatefield sortexpression="ReportName" itemstyle-horizontalalign="Left">
								<headertemplate>
									<div runat="server" id="divReportNameHeader" style="width: 100%; text-align: left; padding-left: 10px; vertical-align: middle;"><asp:linkbutton runat="server" id="lbReportName" commandname="Sort" commandargument="ReportName" text="Report Name" /></div>
								</headertemplate>
								<itemtemplate>
									<div style="width: 100%; text-align: left;  padding-left: 4px;"><a onclick="openDialog('<%# Eval("ReportId") %>', '<%# Eval("ReportName") %>', '<%# Eval("CompanyId") %>');" title='<%# string.Format("View {0} Details", Eval("ReportName")) %>'><%# Eval("ReportName") %></a></div>
								</itemtemplate>
							</asp:templatefield>
							<asp:templatefield sortexpression="FirstExecutionDateTime">
								<headertemplate>
									<div runat="server" id="divFirstExecutionDateTimeHeader" style="width: 100%; text-align: right; padding-right: 4px; vertical-align: middle;"><asp:linkbutton runat="server" id="lbFirstExecutionDateTime" commandname="Sort" commandargument="FirstExecutionDateTime" text="First Execution" /></div>
								</headertemplate>
								<itemtemplate>
									<div style="width: 100%; text-align: right; padding-right: 4px;"><%# Eval("FirstExecutionDateTime") %></div>
								</itemtemplate>
							</asp:templatefield>
							<asp:templatefield sortexpression="LastExecutionDateTime">
								<headertemplate>
									<div runat="server" id="divLastExecutionDateTimeHeader" style="width: 100%; text-align: right; padding-right: 4px; vertical-align: middle;"><asp:linkbutton runat="server" id="lbLastExecutionDateTime" commandname="Sort" commandargument="LastExecutionDateTime" text="Last Execution" /></div>
								</headertemplate>
								<itemtemplate>
									<div style="width: 100%; text-align: right; padding-right: 4px;"><%# Eval("LastExecutionDateTime") %></div>
								</itemtemplate>
							</asp:templatefield>
							<asp:templatefield sortexpression="NumberOfExecutions">
								<headertemplate>
									<div runat="server" id="divNumberOfExecutionsHeader" style="width: 100%; text-align: right; padding-right: 4px; vertical-align: middle;"><asp:linkbutton runat="server" id="lbNumberOfExecutions" commandname="Sort" commandargument="NumberOfExecutions" text="# of Executions" /></div>
								</headertemplate>
								<itemtemplate>
									<div style="width: 100%; text-align: right; padding-right: 4px;"><%# Eval("NumberOfExecutions") %></div>
								</itemtemplate>
							</asp:templatefield>
							<asp:templatefield sortexpression="AverageDurationInSeconds">
								<headertemplate>
									<div runat="server" id="divAverageDurationInSecondsHeader" style="width: 100%; text-align: right; padding-right: 4px; vertical-align: middle;"><asp:linkbutton runat="server" id="lbAverageDurationInSeconds" commandname="Sort" commandargument="AverageDurationInSeconds" text="Avg Duration (sec)" /></div>
								</headertemplate>
								<itemtemplate>
									<div style="width: 100%; text-align: right; padding-right: 4px;"><%# Eval("AverageDurationInSeconds", "{0:F1}") %></div>
								</itemtemplate>
							</asp:templatefield>
							<asp:templatefield sortexpression="MaxDurationInSeconds">
								<headertemplate>
									<div runat="server" id="divMaxDurationInSecondsHeader" style="width: 100%; text-align: right; padding-right: 4px; vertical-align: middle;"><asp:linkbutton runat="server" id="lbMaxDurationInSeconds" commandname="Sort" commandargument="MaxDurationInSeconds" text="Max Duration (sec)" /></div>
								</headertemplate>
								<itemtemplate>
									<div style="width: 100%; text-align: right; padding-right: 4px;"><%# Eval("MaxDurationInSeconds", "{0:F1}") %></div>
								</itemtemplate>
							</asp:templatefield>
						</columns>
					</asp:gridview>
				</div>
			</contenttemplate>
		</asp:updatepanel>
		
	</div>
</asp:Content>
<asp:content id="Content5" contentplaceholderid="afterbody" runat="server">
</asp:content>
