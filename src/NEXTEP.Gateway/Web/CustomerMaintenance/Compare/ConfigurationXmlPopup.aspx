<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ConfigurationXmlPopup.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Compare.ConfigurationXmlPopup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>Compare Configurations</title>
    <link href="../../../Style/site2015.css?2017" rel="stylesheet" type="text/css" /> 
	<script src="../../../Scripts/jquery-1.11.1.min.js"></script>
	<script src="../../../Scripts/Silverlight.js"></script>

	<script>
		function onSilverlightError(sender, args) {
			var appSource = "";
			if (sender != null && sender != 0) {
				appSource = sender.getHost().Source;
			}

			var errorType = args.ErrorType;
			var iErrorCode = args.ErrorCode;

			if (errorType == "ImageError" || errorType == "MediaError") {
				return;
			}

			var errMsg = "Unhandled Error in Silverlight Application " + appSource + "\n";

			errMsg += "Code: " + iErrorCode + "    \n";
			errMsg += "Category: " + errorType + "       \n";
			errMsg += "Message: " + args.ErrorMessage + "     \n";

			if (errorType == "ParserError") {
				errMsg += "File: " + args.xamlFile + "     \n";
				errMsg += "Line: " + args.lineNumber + "     \n";
				errMsg += "Position: " + args.charPosition + "     \n";
			}
			else if (errorType == "RuntimeError") {
				if (args.lineNumber != 0) {
					errMsg += "Line: " + args.lineNumber + "     \n";
					errMsg += "Position: " + args.charPosition + "     \n";
				}
				errMsg += "MethodName: " + args.methodName + "     \n";
			}

			throw new Error(errMsg);
		}

		function getParameterByName(name)
		{
			name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
			var regexString = "[\\?&]" + name + "=([^&#]*)";
			var regex = new RegExp(regexString);
			var found = regex.exec(window.location.search);
			if(found == null)
				return "";
			else
				return decodeURIComponent(found[1].replace(/\+/g, " "));
		}

		$(function () {
			var locationid = getParameterByName('locationid');
			var auditid1 = getParameterByName('auditid1');
			var auditid2 = getParameterByName('auditid2');
			var filetype = getParameterByName('filetype');
			var configurationid = getParameterByName('configurationid');

			var params = 'locationid=' + locationid
						+ ',auditid1=' + auditid1
						+ ',auditid2=' + auditid2
						+ ',filetype=' + filetype
						+ ',configurationid=' + configurationid;


			Silverlight.createObject(
				'../../../ClientBin/DiffPlex.xap',
				document.getElementById('SilverlightContainer'),
				'slControl',
				{
					width: '100%',
					height: '100%',
					background: '#ffffffff',
					inplaceInstallPrompt: false,
					isWindowless: 'true',
					version: '4.0.60310.0'
				},
				{
					onError: onSilverlightError,
					onLoad: null
				},
					params,
					null
			);
		});
	</script>
</head>
<body>
    <form id="form1" runat="server">
    <div id="SilverlightContainer" style="position: fixed; top: 0; bottom: 0; left: 0; right: 0;">
		
    </div>
    </form>
</body>
</html>
