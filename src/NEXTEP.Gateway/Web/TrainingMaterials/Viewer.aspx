<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Viewer.aspx.cs" Inherits="NEXTEP.Gateway.Web.TrainingMaterials.Viewer" Title="Training Materials" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" > 
<head id="Head1" runat="server">
    <title>Training Materials</title>
    <link href="../../Style/site2015.css?2017"  rel="Stylesheet" type="text/css" />
</head>
<body style="overflow:hidden">
    <form id="form1" runat="server" visible="true" >
        <div id="viewerheader">
            <div id="viewerimage" class="viewercontainer">
                <h1 style="float:right;">Interactive Video Training</h1>
            </div>
		 </div>
        <div class="viewercontainer">
            <div class="clearfix">
                <p style="float:left; padding-top:118px; width:190px; height: 18px;">
                    <asp:Label ID="lblVideoDescription" runat="server" Font-Bold="True"></asp:Label>
                </p>
                <div style="float:right; padding-right:3px;">
                    <iframe id="trainingvideo" style="width:543px; height:300px;" runat="server" src="" frameborder="0" webkitAllowFullScreen mozallowfullscreen allowFullScreen></iframe>
                </div> 
            </div>
        </div>     
	</form>      
</body>
</html>
