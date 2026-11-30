<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Legacy.aspx.cs" Inherits="NEXTEP.Gateway.Web.WebDashboard.Default" Title="Dashboard" EnableEventValidation ="false" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="../../WebControls/LocationSupportLevel.ascx" TagName="LocationSupportLevel" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <link href="css/dashboard.css" rel="stylesheet" />
    <script src="js/dashboard.js"></script>
	<script type="text/javascript">

	    function StopTimer() {
            var timer = $find('<%= tmrAutoRefresh.ClientID %>');
	        timer._stopTimer();
	    }

	    function ShowRestartPrompt(element, evt, locationID, deviceID, statusType) {
	        evt.stopPropagation();
	        var timer = $find('<%= tmrAutoRefresh.ClientID %>');
			timer._stopTimer();
			var oWnd = window.radopen("RestartDialogue.aspx?locationid=" + locationID + "&device=" + deviceID + "&statusType=" + statusType, "RestartDialogue");
			oWnd.show();
			oWnd.add_close(OnClientClose);
	    }

		function ShowPrintQueueResetPrompt(locationID, deviceID, statusType) {
			var timer = $find('<%= tmrAutoRefresh.ClientID %>');
			timer._stopTimer();
			var oWnd = window.radopen("RestartDialogue.aspx?locationid=" + locationID + "&device=" + deviceID + "&statusType=" + statusType, "RestartDialogue");
			oWnd.show();
			oWnd.add_close(OnClientClose);
		}

		function ShowForceSoftwareUpdatePrompt(locationID, statusType) {
			var timer = $find('<%= tmrAutoRefresh.ClientID %>');
			timer._stopTimer();
			var oWnd = window.radopen("ForceUpdateDialogue.aspx?locationid=" + locationID  + "&statusType=" + statusType, "RestartDialogue");
			oWnd.show();
			oWnd.add_close(OnClientClose);
		}

	    function ShowActivateTMPrompt(locationID, deviceID, statusType, deviceStatus) {
	        var timer = $find('<%= tmrAutoRefresh.ClientID %>');
	        timer._stopTimer();
	        var oWnd = window.radopen("ActivateTM.aspx?locationid=" + locationID + "&tmid=" + deviceID + "&statusType=" + statusType + "&deviceStatus=" + deviceStatus, "RestartDialogue");
	        oWnd.show();
	        oWnd.add_close(OnClientClose);
	    }

		function OnClientClose() {
			var timer = $find('<%= tmrAutoRefresh.ClientID %>');
			var refreshState = $('#<%= ddlAutoRefresh.ClientID %>');
			if (refreshState.val() === 'On') {
				timer._startTimer();
			}
		}

		function OnChange()
		{
			try
			{
				document.getElementById("ctl00_cph_UpdateProgress1").style.display="block";
			}
			catch(e) {}
		}

		Sys.WebForms.PageRequestManager.getInstance().add_endRequest(onEndRequest);
		Sys.WebForms.PageRequestManager.getInstance().add_initializeRequest(SetDivPosition);
    
		function onEndRequest (sender, args)
		{
			 try{
				document.getElementById('ctl00_cph_btnRefresh').disabled = false;
				RestoreScrollPosition();
			}catch(e)
			{}
		}

		function SetDivPosition()
		{
			try{
				var intY = document.getElementById('Div1').scrollTop;
				document.cookie = 'yPos=!~' + intY + '~!';
			}catch(e)
			{}
		}

		function ReSetDivPosition()
		{
			try{
				if(document.getElementById('Div1') != null)
				{
					document.getElementById('Div1').scrollTop = 0;
				}
			}catch(e)
			{}
		}

		window.onload = function RestoreScrollPosition()
		{
			try{
				var strCook = document.cookie;
				if(strCook.indexOf('!~')!=0){
					var intS = strCook.indexOf('!~');
					var intE = strCook.indexOf('~!');
					var strPos = strCook.substring(intS+2,intE);
					if(document.getElementById('Div1') != null)
					{
						document.getElementById('Div1').scrollTop = strPos;
					}
           
        
				} 
			}catch(e)
			{}   		    
		}

    </script>
    <div class="row">
        <div class="col-sm-12">
            <asp:Panel ID="pnlOptions" runat="server" Width="100%" CssClass="pageToolbar" Visible="true">
                <asp:Label ID="lblLocationSelector" runat="server" Text="Location Group:" CssClass="toolbarText" />&nbsp;
               <asp:DropDownList ID="ddlLocationGroups" onchange="javascript:OnChange();" runat="server" CssClass="toolbarText" AutoPostBack="True" OnSelectedIndexChanged="ddlLocationGroups_SelectedIndexChanged" Width="175px" />
            &nbsp;<asp:Label ID="lblAutoRefresh" runat="server" Text="Auto Refresh:" CssClass="toolbarText" />&nbsp;
                <asp:DropDownList ID="ddlAutoRefresh" runat="server" CssClass="toolbarText" AutoPostBack="True" onchange="javascript:OnChange();" OnSelectedIndexChanged="ddlAutoFresh_SelectedIndexChanged" >
                <asp:ListItem>Off</asp:ListItem>
                <asp:ListItem>On</asp:ListItem>
                </asp:DropDownList>&nbsp;<asp:Button id="btnRefresh" OnClientClick="javascript:OnChange();" runat="server" Text="Refresh" CssClass="toolbarText"  OnClick="btnRefresh_Click"></asp:Button>
                <asp:HyperLink runat="server" CssClass="normalButton" Style="text-decoration: none; padding: 1px 8px;" ID="getLogsLink" NavigateUrl="~/Web/WebDashboard/RetrieveLogs.aspx">Get Logs</asp:HyperLink>
            </asp:Panel>  
      </div>
    </div>
                                
    <asp:UpdatePanel ID="updatePanel" runat="server" RenderMode="Block" >
    <ContentTemplate>
        <asp:Timer ID="tmrAutoRefresh" runat="server" Enabled="False" OnTick="tmrAutoRefresh_Tick" Interval="15000" >
        </asp:Timer> 

        
          <asp:Panel ID="pnlReport" runat="server" Visible="true">
            <div class="row">
                <!-- Control Panel -->
                <div class="col-sm-6">
                    <div class="dashBoardBox dashboardBoxTall">
                        <asp:Label ID="lblDeviceStatusTitle" Text="CONTROL PANEL" runat="server" Font-Bold="True"  Font-Size="12pt" /><br />
					    <asp:Table ID="table" runat="server" Width="100%"   Height="50px" HorizontalAlign="left" >
						    <%-- Master row --%>
                            <asp:TableRow ID="trMaster"  runat="server" HorizontalAlign="Left" VerticalAlign="Top">
							    <asp:TableCell ID="TableCell1" runat="server" HorizontalAlign="Left" VerticalAlign="Top" Height="25px" Width="51px">
									 <%-- The master button to enable/disable all. --%>
                                    <asp:ImageButton ID="lnkEnableDisableAll" runat="server" CommandArgument='<%# Eval("device") %>' CommandName="Enable" ForeColor="#1B3E91" OnClick="lnkEnableDisableAll_Click"   />
                                </asp:TableCell>
							    <asp:TableCell HorizontalAlign="Left"  VerticalAlign="Top" >
								    <asp:Label ID="lblOnOffAll" runat="server" CssClass="toolbarText" Text=" MASTER"></asp:Label>
							    </asp:TableCell>
						    </asp:TableRow>
                            <%-- Alcohol row --%>
						    <asp:TableRow ID="trAlcolhol"  runat="server" HorizontalAlign="Left" VerticalAlign="Top" Height="25px" >
							    <asp:TableCell ID="TableCell2" runat="server" HorizontalAlign="Left" VerticalAlign="Top" Width="51px" >
								    <asp:ImageButton ID="lnkAlcoholFlag" runat="server"  ForeColor="#1B3E91" OnClick="lnkAlcoholFlag_Click"   />
							    </asp:TableCell>
							    <asp:TableCell HorizontalAlign="Left"  VerticalAlign="Top" >
								    <asp:Label ID="lblAlcoholFlag" runat="server" CssClass="toolbarText" Text=" Alcohol"></asp:Label>         
							    </asp:TableCell>
						    </asp:TableRow> 
					    </asp:Table>

                        <!-- Device and Status grid view -->
                        <div id="ControlPanelDiv" runat="server" onscroll="SetDivPosition()" style="OVERFLOW:auto; WIDTH:100%; HEIGHT:170px;" >
					        
                            <asp:GridView PageSize="1000000" SkinId="gridHeaderOnly" ID="dgDevices" runat="server" 
						        AutoGenerateColumns="False" 
						        CaptionAlign="Top" 
						        EmptyDataText="No devices found."
						        EnableViewState="False"  Font-Overline="False"
						        GridLines="None"
						        Width="100%"
                                CssClass="dgDevices"
						        DataKeyNames="device,status,statustype,LocationId,preferredstatus,activetm,primarytm"
						        OnRowCommand="dgDevices_RowCommand"  
						        HorizontalAlign="Left" >
                                
						        <Columns>
                                    <%--Enable/Disable column--%>
							        <asp:TemplateField>
								        <ItemTemplate>
									        <asp:ImageButton ID="lnkEnable" runat="server"
										        CommandName="Enable" ForeColor="Transparent" ImageUrl="~/Images/enable.png"   />
								        </ItemTemplate>
								        <ItemStyle Width="45px" VerticalAlign="Top" HorizontalAlign="Left"  />
							        </asp:TemplateField>
                                    <%--Device column--%>
							        <asp:TemplateField HeaderText="Device">
                                        <ItemTemplate>
                                            <asp:label ID="lblDeviceName" runat="server" Text="" />
                                            <%--Device Dialogue--%>
                                            <asp:ImageButton ID="lnkDeviceDialogue" CssClass="lnkDeviceDialogue" runat="server"
										        ForeColor="Transparent" ImageUrl="~/Images/notification.png" />
								        </ItemTemplate>
								        <HeaderStyle HorizontalAlign="Left" CssClass="controlPanel_Header" />
								        <ItemStyle HorizontalAlign="Left" Wrap="False" VerticalAlign="Top" />
							        </asp:TemplateField>
                                    <%--Status column --%>
							        <asp:TemplateField HeaderText="Status">
								        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" Text="Unknown"  ></asp:Label>
                                           <%--Location Dialogue. This status column is shown, and the device column is hidden, for location rows. --%>
                                            <asp:ImageButton ID="lnkLocationDialogue" CssClass="lnkLocationDialogue" runat="server"
										        ForeColor="Transparent" ImageUrl="~/Images/notification.png" />
								        </ItemTemplate>
								        <ItemStyle Wrap="False" VerticalAlign="Top" />
								        <HeaderStyle HorizontalAlign="Center" />
							        </asp:TemplateField>
                                    <%-- Restart column --%>
								    <asp:TemplateField>
								        <ItemTemplate>
									        <asp:ImageButton ID="lnkRestart" runat="server"
										        ForeColor="Transparent" ImageUrl="~/Images/Reset Btn.png" />
								        </ItemTemplate>
								        <ItemStyle Width="20px" VerticalAlign="Top" HorizontalAlign="Left"  />
							        </asp:TemplateField>
						        </Columns>
                                                                                    
					        </asp:GridView>
		                </div> 
	                    

                        <asp:Label ID="lblDeviceStatusError" runat="server" Text="" CssClass="labelText" Visible="false"/>
                        </div><!-- /dashBoardBox -->
                </div>
              <!-- Performance Metrics -->
                <div class="col-sm-6" >
                    <div id="performanceMetricsDiv" class="dashBoardBox  dashboardBoxTall">
                    
                        <asp:Label ID="lblPerformanceMetricsTitle" Width="100%" Text="PERFORMANCE METRICS" runat="server" Font-Bold="True"  Font-Size="12pt" />
					    <asp:Panel ID="pnlMetrics" runat="server" Height="220px" Width="100%">
						    <asp:Table ID="Table1" runat="server" Height="100px" Width="100%"  >
							    <asp:TableRow runat="server">
								    <asp:TableCell ID="MetricCell1" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption1" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="MetricCell2" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue1" runat="server" CssClass="labelText" Width="100" />
								    </asp:TableCell></asp:TableRow><asp:TableRow runat="server">
								    <asp:TableCell ID="MetricCell3" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption2" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="MetricCell4" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue2" runat="server" CssClass="labelText" Width="100" />
								    </asp:TableCell></asp:TableRow><asp:TableRow runat="server">
								    <asp:TableCell ID="MetricCell5" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption3" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="MetricCell6" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue3" runat="server" CssClass="labelText" Width="100" />
								    </asp:TableCell></asp:TableRow><asp:TableRow runat="server">
								    <asp:TableCell ID="MetricCell7" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption4" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="MetricCell8" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue4" runat="server" CssClass="labelText" Width="100" />
								    </asp:TableCell></asp:TableRow><asp:TableRow runat="server">
								    <asp:TableCell ID="MetricCell9" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption5" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="MetricCell10" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue5" runat="server" CssClass="labelText" Width="100"/>
									    <br />
								    </asp:TableCell></asp:TableRow><asp:TableRow runat="server">
								    <asp:TableCell ID="MetricCell11" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption6" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="MetricCell12" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue6" runat="server" CssClass="labelText" Width = "100"/>
								    </asp:TableCell></asp:TableRow><asp:TableRow ID="TableRow1" runat="server">
								    <asp:TableCell ID="TableCell3" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption7" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="TableCell4" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue7" runat="server" CssClass="labelText" Width="100" />
								    </asp:TableCell></asp:TableRow><asp:TableRow ID="TableRow2" runat="server">
								    <asp:TableCell ID="TableCell5" runat="server" HorizontalAlign="Left" VerticalAlign="Middle" BorderWidth="0px">
									    <asp:Label ID="lblCaption8" runat="server" CssClass="labelText" />
								    </asp:TableCell><asp:TableCell ID="TableCell6" runat="server" HorizontalAlign="Right" VerticalAlign="Middle" BorderWidth="0px" Width = "100">
									    <asp:Label ID="lblValue8" runat="server" CssClass="labelText" Width="100" />
								    </asp:TableCell></asp:TableRow><asp:TableRow runat="server">
							    </asp:TableRow>
						    </asp:Table>
					    </asp:Panel>
					    <div style="height:0; overflow:auto">
						    &nbsp;<asp:Label ID="lblPerformanceMetricsError" runat="server" Text="" CssClass="labelText" Visible="false"/>
					    </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <!-- System Load -->
                <div class="col-sm-6">
                    <div class="dashBoardBox">
                        <asp:Label ID="lblSystemLoadTitle" Width="100%" Text="SYSTEM LOAD" runat="server" Font-Bold="True"  Font-Size="12pt" />
                        <asp:Image ID="imgSystemLoad" CssClass="dashboardImage" ImageUrl="~/Web/WebDashboard/Images/SystemLoad/1.jpg" runat="server" />
                     </div>
                </div>
                <!-- Upsell Performance -->
                <div class="col-sm-6">
                    <div class="dashBoardBox">
                        <asp:Label ID="lblUpsellPerformanceTitle" Width="100%" Text="UPSELL PERFORMANCE" runat="server" Font-Bold="True"  Font-Size="12pt" />
					    <asp:Image ID="imgUpsellPerformance" CssClass="dashboardImage" ImageUrl="~/Web/WebDashboard/Images/UpsellPerformance/1.jpg" runat="server" />
					    <asp:Label ID="lblUpsellPerformanceError" runat="server" Text="" CssClass="labelText" Visible="false"/>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12" style="text-align:center">
                    <asp:Label ID="lblLastActivityDate" runat="server" Text="Last Activity Date: " CssClass="pageLabel Black Medium"></asp:Label></div></div></asp:Panel><!--JAH Reset Window 11/28--><telerik:RadWindowManager ID="RadWindowManager" runat="server" EnableShadow="true"
        VisibleStatusbar="False" AutoSizeBehaviors="Default" MinWidth="300px"
			Behaviors="Resize, Close, Move" BackColor="#E9E9E9" IconUrl="~/Images/PFM.png" AutoSize="True"><windows>
				<telerik:RadWindow ID="RestartDialog" runat="server" Title="RestartDialog" NavigateUrl="~/Web/WebDashboard/RestartDialogue.aspx"
					 Behaviors="Move, Close" Modal="true" VisibleStatusbar="false" AutoSize="true" AutoSizeBehaviors="Default" MinWidth="300px"
					BackColor="#E9E9E9"  />
			</windows>
		</telerik:RadWindowManager>

        </ContentTemplate> 
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="dgDevices" EventName="RowCommand" />
            <asp:AsyncPostBackTrigger ControlID="tmrAutoRefresh" EventName="Tick" />
            <asp:AsyncPostBackTrigger ControlID="ddlAutoRefresh" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="ddlLocationGroups" EventName="SelectedIndexChanged" />
        </Triggers>
    </asp:UpdatePanel>  
    <asp:UpdateProgress ID="UpdateProgress1" runat ="server" AssociatedUpdatePanelID="updatePanel" DisplayAfter="0" >
        <ProgressTemplate>
            <div style="text-align: center;"><img alt="" src="../../Images/processingbar.gif" /></div>
        </ProgressTemplate>                       
    </asp:UpdateProgress>                                          
</asp:Content>
