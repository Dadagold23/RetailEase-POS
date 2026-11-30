<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ScheduledReportMaintenanceDetails.aspx.cs" Inherits="NEXTEP.Gateway.Web.Reporting.ScheduledReportMaintenanceDetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>Scheduled Report Maintenance Details</title>

	<style type="text/css">
		a {
			cursor: pointer;
		}
	</style>
	
	<script type="text/javascript">
		function getRadWindow()
		{
			var oWindow = null;

			if(window.radWindow)	//Moz in all cases, including clasic dialog
			{
				oWindow = window.radWindow;
			}
			else if(window.frameElement.radWindow)
			{
				oWindow = window.frameElement.radWindow;	//IE (and Moz az well)
			}

			return oWindow;
		}

		function refreshParentPage()
		{
			getRadWindow().BrowserWindow.location.reload();
		}
	</script>
</head>
<body style="overflow: scroll;">
	<form id="formScheduledReportMaintenanceDetails" runat="server">
		<div class="clearfix" style="width: 480px;">
			<div class="editorContainer" style="width: 100%;">
				<asp:gridview runat="server" id="gvScheduledReportMaintenanceDetails" onrowdeleting="gvScheduledReportMaintenanceDetails_OnRowDeleting" allowpaging="False" pagesize="1000" width="100%">
					<headerstyle verticalalign="Middle"></headerstyle>
					<columns>
						<asp:boundfield datafield="Email" headertext="Recipient" headerstyle-horizontalalign="Left" />
						<%--<asp:buttonfield buttontype="Image" imageurl="../../Images/Delete.png" headertext="" commandname="Delete" itemstyle-horizontalalign="Center" />--%>
						<asp:commandfield buttontype="Image" showdeletebutton="True" deleteimageurl="../../Images/Delete.png" />
					</columns>
				</asp:gridview>
			</div>
		</div>
	</form>
</body>
</html>
