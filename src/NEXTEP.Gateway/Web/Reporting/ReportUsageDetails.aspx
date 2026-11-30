<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportUsageDetails.aspx.cs" Inherits="NEXTEP.Gateway.Web.Reporting.ReportUsageDetails" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>Report Usage Details</title>
	<link href="../../Style/site2015.css?2017" rel="stylesheet" />
	<style type="text/css">
		a {
			cursor: pointer;
		}

		div.padded {
			padding: 4px;
		}

		.centered {
			text-align: center;
			width: 100%;
		}

		.title {
			font-size: 18pt;
			font-weight: bold;
		}
	</style>
</head>
<body style="overflow: scroll;">
	<form id="frmReportUsageDetails" runat="server">
		<telerik:RadScriptManager ID="rsmScriptManager" runat="server" EnablePageMethods="true">
		</telerik:RadScriptManager>
		<div class="clearfix" style="width: 660px;">
			<div class="editorContainer" style="width: 100%;">
				<asp:label runat="server" id="lblReportName" cssclass="title centered" width="100%"></asp:label>
				<div class="editorTitle padded">
					<div style="width: 100%; padding-bottom: 5px; text-align: center;">Filter Criteria</div>
					<div id="divFilterCriteriaRow1" class="padded">
						<asp:label runat="server" id="lblUsername" text="Username:" cssclass="label" width="125px"></asp:label>
						<asp:textbox runat="server" id="tbUsername" cssclass="dataText" width="125px"></asp:textbox>
					</div>
					<div id="divFilterCriteriaRow2" class="padded">
						<asp:label runat="server" id="lblStartDate" text="Execute Start Date:" cssclass="label" width="125px"></asp:label>
						<telerik:raddatepicker runat="server" id="dpStartDate" calendar-FirstDayOfWeek="Monday"></telerik:raddatepicker>
						<asp:label runat="server" id="lblEndDate" text="Execute End Date:" cssclass="label" width="125px"></asp:label>
						<telerik:raddatepicker runat="server" id="dpEndDate" calendar-FirstDayOfWeek="Monday"></telerik:raddatepicker>
					</div>
					<div id="divFilterCriteriaRow3" class="padded">
						<asp:button runat="server" id="btnFilter" text="Apply" onclick="btnFilter_Click"/>
					</div>
				</div>

				<asp:gridview runat="server" id="gvReportUsageDetails" allowpaging="True" pagesize="100" onpageindexchanging="gvReportUsageDetails_OnPageIndexChanging" allowsorting="True" onsorting="gvReportUsageDetails_Sorting" width="100%">
					<headerstyle verticalalign="Middle"></headerstyle>
					<columns>
						<asp:boundfield datafield="Username" sortexpression="Username" headertext="Username" headerstyle-horizontalalign="Left" />
						<asp:boundfield datafield="ExecuteDateTime" sortexpression="ExecuteDateTime" dataformatstring="{0:G}" headertext="Execute Date" itemstyle-horizontalalign="Right" headerstyle-horizontalalign="Right" />
						<asp:boundfield datafield="DurationInSeconds" sortexpression="DurationInSeconds" dataformatstring="{0:F2}" headertext="Duration (sec)" itemstyle-horizontalalign="Right" headerstyle-horizontalalign="Right" />
					</columns>
				</asp:gridview>
			</div>
		</div>
	</form>
</body>
</html>
