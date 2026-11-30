<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MenuPreviewer.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Preview.MenuPreviewer" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Menu Previewer</title>
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <link href="../../../Style/bootstrap.css" rel="stylesheet" />
    <link href="../../../Style/site2015.css?2017" rel="stylesheet" type="text/css" />
    <link href="../../../Style/previewer.css" rel="stylesheet" />
    <link href="../../../Style/telerik.css" rel="stylesheet" type="text/css" />
    <link href="../../../Style/bootstrap-toggle.min.css" rel="stylesheet" />
    <link href="../../../Style/jquery-ui-1.12.1.css" rel="stylesheet" />
    <script type="text/javascript" src="../../../Scripts/jquery-1.11.1.js"></script>
    <script type="text/javascript" src="../../../Scripts/jquery-ui-1.12.0.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/Common.js"></script>
    <script type="text/javascript" src="../../../Scripts/bootstrap-toggle.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/bootstrap.js"></script>
    <link href="../../../App_Themes/NEXTEP/sitecolor.css" rel="stylesheet" />
    <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing == NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
        { %>
    <script type="text/javascript" src="UX/js/previewer-mobile.js"></script>
    <% } 
      else 
       { %>
    <script type="text/javascript" src="UX/js/previewer.js"></script>
    <% } %>

    <script type="text/javascript" >
        function MenuReady(menuObject) {
            console.debug('updating preview id to ' + menuObject.menuId);
            var htmlContent = "Current Menu: " + menuObject.menuId + "-" + menuObject.menuName + "   Template: " + menuObject.menuTemplate + "   Button Type: " + menuObject.buttonType;
            $("#currentMenu").val(htmlContent);//"Current Menu: " + menuObject.menuId + " - " + menuObject.menuName + "   Template: " + menuObject.menuTemplate + "   ButtonType: " + menuObject.buttonType);
            $('#iframeux').contents().find('#wrap').show();
            //$('#iframeux').contents().find('#loader').show();
            // Couldn't find a clean way to hide the spinner once the last image loads...
            // Simply hide the spinner after the images are given a fair amount of time to load.
            setTimeout(function () {
                var _nex = window.frames[0].frameElement.contentWindow._nex;
                $('#iframeux').contents().find('#wrap').css({
                    'width': resolution.width + "px",
                    'height': resolution.height + "px"
                });
                $('#iframeux').contents().find('#loader').hide();
                _nex.inAdvancedMode = <%=CurrentUser.HasAdvancedUXPreviewerAccess().ToString().ToLower()%>;
                _nex.forceOffline = <%=ViewState["forceoffline"].ToString().ToLower() %>;
                if (_nex.forceOffline && _nex.goOffline) {
                _nex.goOffline();
                }
            });
        }

        function getMobileAppLocation() {
            return <%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.MobileAppLocation %>;
        }

        function removeLoader() {
            $('#iframeux').contents().find('#loader').hide();
        }

        window.document.addEventListener('MobileAppLocationData', handleEvent, false)
        function handleEvent(e) {
            if (e.detail === 'getMobileAppLocation') {
                window.frames[0].frameElement.contentWindow._iorderfast.mobileAppLocation = getMobileAppLocation();
            }
            if (e.detail === 'removeLoader') {
                removeLoader();
            }
        }

        function subToResize() {
            window.onresize = fixSizePreviewer;
        }

        function fixSizePreviewer() {

            if ('<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' == 'KioskUX' || '<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' == 'DDMDUX' || '<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' === 'MobileApp') {

                var disableScaling = <%=ViewState["disablescaling"].ToString().ToLower() %>;

                var currUXFrameWidth = $("#txtCustomWidth").val();
                var currUXFrameHeight = $("#txtCustomHeight").val();

                if (currUXFrameWidth === undefined || currUXFrameHeight === undefined) {
                    var resId = <%=GetViewportResolution() %>;
                    switch (resId) {
                        case 0:
                            if ('<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' === 'MobileApp') {
                                currUXFrameWidth = 390;
                                currUXFrameHeight = 844;
                            } else {
                                currUXFrameWidth = 1024;
                                currUXFrameHeight = 768;
                            }
                            break;
                        case 1:
                            if ('<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' === 'MobileApp') {
                                currUXFrameWidth = 375;
                                currUXFrameHeight = 812;
                            } else {
                                currUXFrameWidth = 1280;
                                currUXFrameHeight = 768;
                            }
                            break;
                        case 2:
                            if ('<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' === 'MobileApp') {
                                currUXFrameWidth = 375;
                                currUXFrameHeight = 677;
                            } else {
                                currUXFrameWidth = 1366;
                                currUXFrameHeight = 768;
                            }
                            break;
                        case 3:
                            if ('<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' === 'MobileApp') {
                                currUXFrameWidth = 360;
                                currUXFrameHeight = 740;
                            } else {
                                currUXFrameWidth = 1680;
                                currUXFrameHeight = 1050;
                            }
                            break;
                        case 4:
                            if ('<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' === 'MobileApp') {
                                currUXFrameWidth = 412;
                                currUXFrameHeight = 869;
                            } else {
                                currUXFrameWidth = 1920;
                                currUXFrameHeight = 1080;
                            }
                            break;
                        case 5:
                            currUXFrameWidth = 768;
                            currUXFrameHeight = 1280;
                            break;
                        case 6:
                            currUXFrameWidth = 1024;
                            currUXFrameHeight = 1820;
                            break;
                        case 7:
                            currUXFrameWidth = 1080;
                            currUXFrameHeight = 1920;
                            break;
                        case 8:
                            currUXFrameWidth = 1280;
                            currUXFrameHeight = 720;
                            break;
                        case 9:
                            currUXFrameWidth = 1280;
                            currUXFrameHeight = 800;
                            break;
                        case 10:
                            currUXFrameWidth = 800;
                            currUXFrameHeight = 600;
                            break;
                        case 11:
                            currUXFrameWidth = 720;
                            currUXFrameHeight = 1280;
                            break;
                        default:
                            if ('<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>' === 'MobileApp') {
                                currUXFrameWidth = 390;
                                currUXFrameHeight = 844;
                            } else {
                                currUXFrameWidth = 1024;
                                currUXFrameHeight = 768;
                            }
                            break;
                    }
                }

                if (!disableScaling) {

                    document.body.style.overflow = "hidden";

                    var zoom = 1;
                    var zoomWidth = 1;
                    var zoomHeight = 1;

                    var currentWindowWidth = window.innerWidth;
                    var currentWindowHeight = window.innerHeight;

                    var topnavElement = document.getElementById('topnav');

                    if (topnavElement.parentElement) {
                        var heightTopNav = topnavElement.parentElement.offsetHeight;
                        currentWindowHeight -= heightTopNav;
                    }

                    zoomWidth = currentWindowWidth / currUXFrameWidth;
                    zoomHeight = currentWindowHeight / currUXFrameHeight;

                    if (zoomWidth > 1) {
                        zoomWidth = 1;
                    }
                    if (zoomHeight > 1) {
                        zoomHeight = 1;
                    }

                    if (zoomWidth < zoomHeight) {
                        zoom = zoomWidth;
                    }
                    else {
                        zoom = zoomHeight;
                    }

                    var leftMargin = (currentWindowWidth / 2) - ((currUXFrameWidth * zoom) / 2);
                    if (leftMargin < 0) {
                        leftMargin = 0;
                    }

                    $('iframe#iframeux').css({
                        'width': currUXFrameWidth + "px",
                        'height': currUXFrameHeight + "px",
                        'margin-left': leftMargin + "px",
                        'transform': "scale(" + zoom + ")",
                        'transform-origin': "0 0"
                    });

                    $('iframe#iframeux').contents().find('#wrap').css({
                        'width': currUXFrameWidth + "px",
                        'height': currUXFrameHeight + "px"
                    });

                    $('iframe#iframedmdux').css({
                        'width': currUXFrameWidth + "px",
                        'height': currUXFrameHeight + "px",
                        'margin-left': leftMargin + "px",
                        'transform': "scale(" + zoom + ")",
                        'transform-origin': "0 0"
                    });

                    $('iframe#iframedmdux').contents().find('#wrap').css({
                        'width': currUXFrameWidth + "px",
                        'height': currUXFrameHeight + "px"
                    });
                }
                else {

                    document.body.style.overflow = "auto";

                    var leftMargin = ((document.body.clientWidth / 2) - (currUXFrameWidth / 2));

                    if (leftMargin < 0) {
                        leftMargin = 0;
                    }

                    $('iframe#iframeux').css({
                        'width': currUXFrameWidth + "px",
                        'height': currUXFrameHeight + "px",
                        'margin-left': leftMargin + "px",
                        'transform': "scale(1.0)"
                    });

                    $('iframe#iframedmdux').css({
                        'width': currUXFrameWidth + "px",
                        'height': currUXFrameHeight + "px",
                        'margin-left': leftMargin + "px",
                        'transform': "scale(1.0)"
                    });
                }
            }
        }

    </script>
</head>
<body onload="subToResize()" style="background-color: black;">
    
    <form id="form1" runat="server">
        <!-- LOADER CONTAINER -->
        <div id="loaderContainer">
        </div>

        <!-- SCRIPT MANAGER -->
        <asp:ScriptManager ID="scriptMan" runat="server"></asp:ScriptManager>
        <div>
            <div>
                <!-- TOPNAV -->
                <div id="topnav">
                    <table style="background-color: #E0E0E0; width: 100%; border-bottom: 2px solid black;">
                        <tr>
                            <td style="width: 100%">
                                <table style="background-color: #E0E0E0; width: 100%">
                                    <tr>
                                        <td colspan="5" style="padding-bottom: 5px">
                                            <table width="100%">
                                                <tr class="editorTitle" align="center">
                                                    <td>

                                                        <asp:Label ID="lblTitle" runat="server" Text="Previewing Menu for: {0}" CssClass="editorTitleText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; padding-left: 20px">
                                            <asp:Label ID="lbl" runat="server" Text="Date" CssClass="labelText"></asp:Label></td>
                                        <td style="width: 170px">
                                            <input id="dpDate" runat="server" class="datepicker dataText" type="text" style="width: 100px; height: 20px; text-align:center; padding: 0px 25px 0px 0px;" readonly="readonly"/>
                                        </td>
                                        <td style="text-align: left; width: 200px">
                                            <asp:Label ID="Label2" runat="server" Text="Currently Previewing" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td style="text-align: left; width: 200px">
                                            <asp:DropDownList ID="ddlPreview" Width="200px" runat="server" CssClass="dataText" onchange="ShowLoadingText();" AutoPostBack="true" OnSelectedIndexChanged="ddlPreview_Changed">
                                            </asp:DropDownList>
                                        </td>
                                        <td style="text-align: right; padding-right: 20px; width: 150px">
                                            <asp:Button ID="btnReload" Width="110px" Text="Reload Preview" runat="server" OnClick="btnReload_Click" OnClientClick="ShowLoadingText();" />
                                        </td>
                                        <td style="text-align: left; width: 150px">
                                            <asp:Button ID="btnClose" Width="110px" Text="Close" runat="server" OnClientClick="javascript:window.close();" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; padding-left: 20px">
                                            <asp:Label ID="Label1" runat="server" Text="Time of Day" CssClass="labelText"></asp:Label></td>
                                        <td style="width: 170px">
                                            <asp:DropDownList ID="ddlTime" Width="100px" Height="20" runat="server" CssClass="dataText">
                                            </asp:DropDownList>
                                        </td>

                                        <td>
                                            <asp:Label ID="lblDevice" runat="server" Text="Use as Device: " CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlDevice" Width="200px" runat="server" CssClass="dataText" Visible="false">
                                            </asp:DropDownList>
                                            <% if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing == NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                                                { %>
                                            <asp:DropDownList ID="ddlResolutionMobileApp" Width="200px" runat="server" CssClass="dataText" Visible="false" onchange="ChangeResolution()" AutoPostBack="false">
                                            </asp:DropDownList>
                                            <% } else 
                                                { %>
                                            <asp:DropDownList ID="ddlResolution" Width="200px" runat="server" CssClass="dataText" Visible="false" onchange="ShowLoadingText()" AutoPostBack="true" OnSelectedIndexChanged="ddlResolution_Changed">
                                            </asp:DropDownList>
                                            <% } %>
                                        </td>
                                    </tr>
                                    <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing != NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                                        { %>
                                    <tr>
                                        <td style="width: 100px; padding-left: 20px">
                                            <asp:Label ID="lblBarcodeType" runat="server" CssClass="labelText" Text="Barcode Type"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlBarcodeType" runat="server" CssClass="dataText" Width="100px">
                                                <asp:ListItem Value="qr" Text="QR"></asp:ListItem>
                                                <asp:ListItem Value="39" Text="Code 39"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Button ID="btnGenerateBarcode" Width="110px" Text="Generate Barcode" runat="server" Style="font-size: 0.8em" disabled="true" OnClick="btnGenerateBarcode_Click" OnClientClick="Javascript:return confirm('Are you sure you want to generate a barcode for this order?');" />
                                            <span id="ibuttonbarcode" class="glyphicon glyphicon-info-sign"></span>
                                            <asp:HiddenField ID="barcodeDataHidden" runat="server" />
                                            <asp:HiddenField ID="barcodePriceHidden" runat="server" />
                                            <asp:HiddenField ID="barcodeCaloriesHidden" runat="server" />
                                            <asp:HiddenField ID="barcodeItemsHidden" runat="server" />
                                            <asp:Label ID="lblBarcodeLengthError" runat="server" ForeColor="red" Style="display: none;">Order is too large remove items or switch to QR code.<br /></asp:Label>
                                            <asp:Label ID="lblBarcodeCharError" runat="server" ForeColor="red" Style="display: none;">Unable to make a barcode with lowercase pos-id character(s). Please switch to QR code.</asp:Label>
                                        </td>
                                    </tr>
                                    <% } %>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-left: 20px; padding-top: 5px;">
                                <asp:Label ID="scalePreviewerLabel" runat="server" Text="Scale UX Previewer" CssClass="labelText"></asp:Label>
                                <asp:ImageButton ID="scalePreviewerToggle" runat="server" ImageAlign="Top" ImageUrl="~/Images/enable.png"
                                    OnClick="scalePreviewerToggle_Click" ToolTip="Click to disable previewer scaling" />
                                <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing != NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                                    { %>
                                <asp:Label ID="Label3" runat="server" Text="Online/Offline" CssClass="labelText"></asp:Label>
                                <asp:ImageButton ID="lnkEnable" runat="server" ImageAlign="Top" ImageUrl="~/Images/enable.png"
                                    OnClick="lnkEnable_Click" ToolTip="Click to take offline" />
                                <% } %>
                            </td>
                        </tr>
                        <tr id="UsageRow" runat="server">
                            <td style="padding-left: 20px">
                                <span class="newbadge">NEW</span><asp:Label ID="lblUsage" runat="server" Text="Order Usage:" CssClass="labelText"></asp:Label>
                                <asp:Image ID="orderUsageImg" ImageUrl="~/Images/disable.png" alt="Click to Show Order Usage" runat="server" />
                                <span id="ibuttonorderusage" class="glyphicon glyphicon-info-sign"></span>
                            </td>
                        </tr>
                        <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing != NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                            { %>
                        <tr>
                            <td>
                                <input id="currentMenu" runat="server" enableviewstate="true"
                                                style="text-align: left; width: 90%; margin-left: 50px; background-color: #E0E0E0; border: 0px none #E0E0E0;" class="labelText" type="text"
                                                readonly="readonly" />
                            </td>
                        </tr>
                        <% } %>
                        <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing == NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                            { %>
                        <tr><td>&nbsp;</td></tr>
                        <% } %>
                        <tr id="trNotes" runat="server">
                            <td style="padding-left: 10px; padding-top: 10px; padding-bottom: 10px" colspan="4">
                                <asp:UpdatePanel ID="pnlNotes" runat="server" Visible="true" RenderMode="Block">
                                    <ContentTemplate>
                                        <telerik:RadGrid ID="dgNotes2" runat="server" OnItemCommand="dgNotes2_ItemCommand">
                                            <ClientSettings>
                                                <Scrolling AllowScroll="false" SaveScrollPosition="true" UseStaticHeaders="true" />
                                            </ClientSettings>
                                            <HeaderStyle ForeColor="White" />
                                            <MasterTableView NoMasterRecordsText="No Notes!" DataKeyNames="id">
                                                <Columns>
                                                    <telerik:GridBoundColumn UniqueName="NoteID" DataField="id" Visible="false"></telerik:GridBoundColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Menu Id">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="dgNoteMenu" runat="server" Text='<%# (Eval("menuid") == null) ? "" : Eval("menuid") %>' Width="80px"
                                                                MaxLength="30" OnTextChanged="dgNoteMenu_TextChanged" AutoPostBack="False"
                                                                CssClass="dataText" CausesValidation="true" />
                                                        </ItemTemplate>
                                                        <ItemStyle Width="80px" />
                                                        <HeaderStyle Width="80px" />
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Notes">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="dgNoteText" runat="server" Text='<%# Eval("note") %>' Width="400px"
                                                                MaxLength="1000" OnTextChanged="dgNoteText_TextChanged" AutoPostBack="False"
                                                                CssClass="dataText" CausesValidation="true" />
                                                        </ItemTemplate>
                                                        <ItemStyle Width="400px" />
                                                        <HeaderStyle Width="400px" />
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn Visible="true">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="dgNotelnkRemove" runat="server" CausesValidation="False" CommandName="RemoveNote"
                                                                Text='Remove Note' Visible='<%# Eval("id").ToString() != "1"%>' CommandArgument='<%# Eval("id")%>' OnClientClick="return confirm('Remove this note?');"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="lnkEnable" />
                                        <asp:PostBackTrigger ControlID="btnReload" />
                                        <asp:PostBackTrigger ControlID="btnSubmitNotes" />
                                        <asp:AsyncPostBackTrigger ControlID="btnAddNote" EventName="Click" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td style="text-align: right; padding-right: 20px; padding-top: 10px; padding-bottom: 10px; vertical-align: bottom">
                                <asp:Button ID="btnAddNote" Width="110px" Text="Add Note" runat="server" OnClick="btnAddNote_Click" /><br />
                                <asp:Button ID="btnSubmitNotes" Width="110px" Text="Submit Notes" runat="server" OnClientClick="return confirm('Submit Notes to NEXTEP?')" OnClick="btnSubmitNote_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
            <div>
                <!-- WPF PREVIEWER -->
                <asp:Panel ID="pnlWPFPreview" runat="server" Width="100%" Height="800px" HorizontalAlign="center" Wrap="true" BackColor="#E0E0E0">
                    <div id="silverlightControlHost" style="height: 100%; width: auto">
                        <center>
                              <object data="data:application/x-silverlight-2," type="application/x-silverlight-2"  width="800px" height="800px">
		                      <param name="source" value="Kiosk/POS/NEXTEP.POP.Client.SL.Previewer.xap?  <%= this.ForceOffline %>"  />
		                      <param name="onError" value="onSilverlightError" />
		                      <param name="background" value="#E0E0E0" />
		                      <param name="minRuntimeVersion" value="5.0.61118.0" />
		                      <param name="autoUpgrade" value="true" />


                                 <a href="http://go.microsoft.com/fwlink/?LinkID=149156&v=5.0.61118.0" style="text-decoration:none">
 			                      <img src="http://go.microsoft.com/fwlink/?LinkId=161376" alt="Get Microsoft Silverlight" style="border-style:none"/>
		                      </a>
	                        </object><iframe id="_sl_historyFrame" style="visibility:hidden;height:0px;width:0px;border:0px"></iframe>
                         </center>
                    </div>
                </asp:Panel>

                <!-- FLASH KIOSK PREVIEWER -->
                <asp:Panel ID="pnlPreview" runat="server" Width="100%" Height="800px" HorizontalAlign="Center" VerticalAlign="Center" Wrap="false" BackColor="#E0E0E0">
				    <h4>Flash is no longer supported in browsers. Your local software will not be affected. For Questions Contact Support. (866) 654-4848</h4>
                </asp:Panel>

                <!-- UX KIOSK AND MOBILE PREVIEWER -->
                <asp:Panel ID="pnlPreviewUX" runat="server">

                    <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing == NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.KioskUX) { %>
                    <iframe id="iframeux" src="UX/previewkiosk.html?ts=<% = DateTime.Now %>" style="width: 1366px; height: 768px;" frameborder="0"></iframe>
                    <% } %>

                    <%if ((NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing == NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp) && 
                          NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.FrontEndFrameworkVersion() != "bootstrap 5.2") { %>
                    <iframe id="iframeux" src="UX/previewmobile.html?ts=<% = DateTime.Now %>" style="width: 390px; height: 844px;" frameborder="0"></iframe>
                    <% } %>
				    
                    <%if ((NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing == NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp) && 
                          NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.FrontEndFrameworkVersion() == "bootstrap 5.2") { %>
                    <iframe id="iframeux" src="UX/previewmobile52.html?ts=<% = DateTime.Now %>" style="width: 390px; height: 844px;" frameborder="0"></iframe>
                    <% } %>

                    <asp:Panel ID="uxPreviewerDrawer" runat="server" Height="0px" CssClass="uxDrawer">
                        <input type="checkbox" class="check" id="checked">
                        <label class="menu-btn" for="checked">
                            <span class="bar top"></span>
                            <span class="bar middle"></span>
                            <span class="bar bottom"></span>
                            <span class="menu-btn__text">OPTIONS</span>
                        </label>
                        <label class="close-menu" for="checked"></label>
                        <div class="drawer-menu">
                            <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing != NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                                { %>
                            <div class="row">
                                <div class="col-lg-12">
                                    <asp:Button id="btnResetTheme" Text="Reload Theme" runat="server" OnClick="btnResetTheme_Click" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-lg-12">
                                    <h4>Select a CSS File to Use</h4>
                                </div>
                                <div class="col-lg-12">
                                    <div class="input-group">
                                        <input type="file" id="files" style="float:left;" onchange="LoadFile()" /><input style="float:right;" type="button" value="Clear" id="btnClearCSS" />
                                    </div>
                                </div>
                            </div>
                            <% } %>
                            <div style="height:50px; width:100%; display:block; margin:9px 0; overflow:hidden;"></div>
                            <div class="row">
                                <div class="col-lg-12">
                                    <h4>Select a Resolution</h4>
                                </div>
                                <div class="col-lg-6">Device Resolutions</div>
                                <div class="col-lg-6">
                                    <div class="row">
                                        <div class="col-lg-3"></div>
                                        <div class="col-lg-9">
                                            <select id="resolutionSelect" style="width:100%;">
                                                <% if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing == NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                                                { %>
                                                <option value="0">390 x 844</option>
                                                <option value="1">375 x 812</option>
                                                <option value="2">375 x 667</option>
                                                <option value="3">360 x 740</option>
                                                <option value="4">412 x 869</option>
                                                <% }
                                                else
                                                {%>
                                                <option value="-1"></option>
                                                <option value="0">1024 x 768</option>
                                                <option value="1">1280 x 768</option>
                                                <option value="2">1366 x 768</option>
                                                <option value="3">1680 x 1050</option>
                                                <option value="4">1920 x 1080</option>
                                                <option value="5">768 x 1280</option>
                                                <option value="6">1024 x 1820</option>
                                                <option value="7">1080 x 1920</option>
                                                <option value="8">1280 x 720</option>
                                                <option value="9">1280 x 800</option>
                                                <option value="10">800 x 600</option>
                                                <option value="11">720 x 1280</option>
                                                <%} %>
                                            </select>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-6">
                                    Custom Resolution
                                </div>
                                <div class="col-lg-6">
                                    <div class="row">
                                        <div class="col-lg-3">Width</div>
                                        <div class="col-lg-9"><input runat="server" id="txtCustomWidth" style="width:100%; text-align:right;" type="text" /></div>
                                        <div class="col-lg-3">Height</div>
                                        <div class="col-lg-9"><input runat="server" id="txtCustomHeight" style="width:100%; text-align:right;" type="text" /></div>
                                    </div>
                                </div>
                            </div>
                             <%if (NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing != NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentPreviewTypes.MobileApp)
                                { %>
					        <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
                            <div class="row">
						        <div class="col-lg-12">
						            <div class="row">
							            <div class="col-lg-12"><h4>Available Popups</h4></div>
						            </div>
						            <div class="row">
                                        <div class="col-lg-12">
                                            <asp:DropDownList ID="ddlAvailablePopups" runat="server"></asp:DropDownList>
                                            <input id="popupSubmit" type="button" value="Submit" class="normalButton" />
                                            <input id="popupClear" type="button" value="Clear Popups" class="normalButton" />
                                        </div>
						            </div>
					            </div>
                                <div class="col-lg-12">
						            <div class="row">
							            <div class="col-lg-12"><h4>Available Phases</h4></div>
						            </div>
						            <div class="row">
                                        <div class="col-lg-12">
                                            <asp:DropDownList ID="ddlPhases" runat="server"></asp:DropDownList>
                                            <input id="phaseSubmit" type="button" value="Submit" class="normalButton" />
                                        </div>
						            </div>
					            </div>
                                <div id="splashMovies" runat="server" class="col-lg-12" style="display:none;">
						            <div class="row">
							            <div class="col-lg-12"><h4>Splash Background</h4></div>
						            </div>
						            <div class="row">
                                        <div class="col-lg-12">
                                            <asp:DropDownList ID="ddlSplashBg" runat="server"></asp:DropDownList>
                                            <input id="splashSubmit" type="button" value="Submit" class="normalButton" />
                                        </div>
						            </div>
					            </div>
					        </div>
                            <div id="divButtonStyleSeparator" style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
                            <div class="row" id="divButtonStyleRow">
						        <div class="col-lg-12">
						            <div class="row">
							            <div class="col-lg-12"><h4>Button Types</h4></div>
						            </div>
						            <div class="row">
                                        <div class="col-lg-12">
                                            <select id="ddlbuttontype">
                                                <option>MENUBUTTON</option>
                                                <option>SELECTONE</option>
                                                <option>MULTIMENUBUTTON</option>
                                                <option>SELECTONEMODIFIER</option>
                                                <option>SELECTMANYITEM</option>
                                                <option>SELECTMANYMODIFIER</option>
                                                <option>SELECTONEQUANTITY</option>
                                                <option>SELECTOTHER</option>
                                                <option>LESSMORE</option>
                                                <option>SELECTNE</option>
                                            </select>
                                            <input id="buttonStyleSubmit" type="button" value="Submit" class="normalButton" />
                                        </div>
						            </div>
					        </div>
					        <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
					        <div class="row">
						        <div class="col-lg-12"><h4>Available Settings</h4></div>
					        </div>
					        <div class="row">
						        <div class="col-lg-3"><label>Languages</label></div>
						        <div class="col-lg-9" id="divLanguages">
                                    <select id="ddlLanguages">

                                    </select>
						        </div>
                                <div class="col-lg-12">&nbsp;</div>
                                <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
						        <div class="col-lg-12"><label>Credit Cards</label></div>
						        <div class="col-lg-12" id="divCreditCards">

						        </div>
                                <div class="col-lg-12">&nbsp;</div>
                                <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
						        <div class="col-lg-12"><label>Tenders</label></div>
						        <div class="col-lg-12" id="divTenders">

						        </div>
                                <div class="col-lg-12">&nbsp;</div>
                                <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
						        <div class="col-lg-3">
                                    <label>Previous Orders</label>
						        </div>
                                <div class="col-lg-9">
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <input data-size="normal" data-onstyle="success" data-offstyle="danger" data-control="previousOrdersEnabled" data-toggle="toggle" type="checkbox" />
                                        </div>
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-lg-4"><label>Face</label><br /><input data-size="normal" data-onstyle="success" data-offstyle="danger" data-control="previousOrders-face" data-toggle="toggle" type="checkbox" /></div>
                                                <div class="col-lg-4"><label>Phone</label><br /><input data-size="normal" data-onstyle="success" data-offstyle="danger" data-control="previousOrders-phone" data-toggle="toggle" type="checkbox" /></div>
                                                <div class="col-lg-4"><label>Card</label><br /><input data-size="normal" data-onstyle="success" data-offstyle="danger" data-control="previousOrders-card" data-toggle="toggle" type="checkbox" /></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
						        <div class="col-lg-3">
                                    <label>Pager Enabled</label>
						        </div>
                                <div class="col-lg-9">
                                    <input data-size="normal" data-onstyle="success" data-offstyle="danger" data-control="pagerEnabled" data-toggle="toggle" type="checkbox" />
                                </div>
                                <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
                                <div class="col-lg-3"><label style="white-space:normal;">Need More Time Enabled?</label></div><div class="col-lg-9"><input data-size="normal" data-onstyle="success" data-offstyle="danger" type="checkbox" data-toggle="toggle" id="needMoreTime" /></div>
					        </div>
                            <div style="height:1px; width:100%; display:block; margin:9px 0; overflow:hidden; background-color:white;"></div>
					        <div class="row">
						        <div class="col-lg-12"><label>Actions</label></div>
					        </div>
					        <div class="row">
                                <div class="col-lg-1"></div>
                                <div class="col-lg-3">Swipe</div>
                                <div class="col-lg-4"><input data-action="swipe" data-success="true" type="button" class="btn form-control btn-success" value="Success" /></div>
                                <div class="col-lg-4"><input data-action="swipe" data-success="false" type="button" class="btn form-control btn-danger" value="Fail" /></div>
                            </div>
                            <div class="row">&nbsp;</div>
                            <div class="row">
                                <div class="col-lg-1"></div>
                                <div class="col-lg-3">Scan</div>
                                <div class="col-lg-4"><input data-action="scan" data-success="true" type="button" class="btn form-control btn-success" value="Success" /></div>
                                <div class="col-lg-4"><input data-action="scan" data-success="false" type="button" class="btn form-control btn-danger" value="Fail" /></div>
                            </div>
                            <% } %>
                        </div>
                    </asp:Panel>
                </asp:Panel>

                <!-- UX DMD PREVIEWER -->
                <asp:Panel ID="pnlPreviewDMDUX" runat="server">

                    <iframe id="iframedmdux" src="UX/previewdmd.html?ts=<% = DateTime.Now %>" style="width: 1366px; height: 768px;" frameborder="0"></iframe>
                                
                    <asp:Panel ID="Panel1" runat="server" CssClass="uxDrawer">
                        <input type="checkbox" class="check" id="checked">
                        <label class="menu-btn" for="checked">
                            <span class="bar top"></span>
                            <span class="bar middle"></span>
                            <span class="bar bottom"></span>
                            <span class="menu-btn__text">OPTIONS</span>
                        </label>
                        <label class="close-menu" for="checked"></label>
                        <div class="drawer-menu">
                            <div class="row">
                                <div class="col-lg-12">
                                    <asp:Button id="Button1" Text="Reload Theme" runat="server" OnClick="btnResetTheme_Click" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-lg-12">
                                    <h4>Select a CSS File to Use</h4>
                                </div>
                                <div class="col-lg-12">
                                    <div class="input-group">
                                        <input type="file" id="files" style="float:left;" onchange="LoadFile()"/><input style="float:right;" type="button" value="Clear" id="btnClearCSS" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-lg-12">
                                    <h4>Select a Resolution</h4>
                                </div>
                                <div class="col-lg-6">Device Resolutions</div>
                                <div class="col-lg-6">
                                    <div class="row">
                                        <div class="col-lg-3"></div>
                                        <div class="col-lg-9">
                                            <select id="resolutionSelect" style="width:100%;">
                                                <option value="-1"></option>
                                                <option value="0">1024 x 768</option>
                                                <option value="1">1280 x 768</option>
                                                <option value="2">1366 x 768</option>
                                                <option value="3">1680 x 1050</option>
                                                <option value="4">1920 x 1080</option>
                                                <option value="5">768 x 1280</option>
                                                <option value="6">1024 x 1820</option>
                                                <option value="7">1080 x 1920</option>
                                                <option value="8">1280 x 720</option>
                                                <option value="9">1280 x 800</option>
                                                <option value="10">800 x 600</option>
                                                <option value="11">720 x 1280</option>
                                            </select>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-6">
                                    Custom Resolution
                                </div>
                                <div class="col-lg-6">
                                    <div class="row">
                                        <div class="col-lg-3">Width</div>
                                        <div class="col-lg-9"><input id="txtCustomWidth" style="width:100%; text-align:right;" type="text" /></div>
                                        <div class="col-lg-3">Height</div>
                                        <div class="col-lg-9"><input id="txtCustomHeight" style="width:100%; text-align:right;" type="text" /></div>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-lg-12">
						            <div class="row">
							            <div class="col-lg-12"><h4>Available Customer Displays</h4></div>
						            </div>
						            <div class="row">
                                        <div class="col-lg-12">
                                            <asp:DropDownList ID="ddlCustomerDisplays" runat="server"></asp:DropDownList>
                                            <input id="customerDisplaySubmit" type="button" value="Submit" class="normalButton" />
                                        </div>
						            </div>
					            </div>
                            </div>
                        </div>
                    </asp:Panel>
                </asp:Panel>

                <!-- ADDITIONAL JAVASCRIPT -->
                <script type="text/javascript">
                    var theme;
                    var resolution = {
                        height: 0,
                        width: 0
                    }

                    function overridePreviewerResolution(resolutionId, currentPreviewType)
                    {
                        switch (resolutionId)
                        {
                            case 0:
                                if (currentPreviewType === 'MobileApp') {
                                    resolution.width = 390;
                                    resolution.height = 844;
                                } else {
                                    resolution.width = 1024;
                                    resolution.height = 768;
                                }
                                break;
                            case 1:
                                if (currentPreviewType === 'MobileApp') {
                                    resolution.width = 375;
                                    resolution.height = 812;
                                } else {
                                    resolution.width = 1280;
                                    resolution.height = 768;
                                }
                                break;
                            case 2:
                                if (currentPreviewType === 'MobileApp') {
                                    resolution.width = 375;
                                    resolution.height = 667;
                                } else {
                                    resolution.width = 1366;
                                    resolution.height = 768;
                                }
                                break;
                            case 3:
                                if (currentPreviewType === 'MobileApp') {
                                    resolution.width = 360;
                                    resolution.height = 740;
                                } else {
                                    resolution.width = 1680;
                                    resolution.height = 1050;
                                }
                                break;
                            case 4:
                                if (currentPreviewType === 'MobileApp') {
                                    resolution.width = 412;
                                    resolution.height = 869;
                                } else {
                                    resolution.width = 1920;
                                    resolution.height = 1080;
                                }
                                break;
                            case 5:
                                resolution.width = 768;
                                resolution.height = 1280;
                                break;
                            case 6:
                                resolution.width = 1024;
                                resolution.height = 1820;
                                break;
                            case 7:
                                resolution.width = 1080;
                                resolution.height = 1920;
                                break;
                            case 8:
                                resolution.width = 1280;
                                resolution.height = 720;
                                break;
                            case 9:
                                resolution.width = 1280;
                                resolution.height = 800;
                                break;
                            case 10:
                                resolution.width = 800;
                                resolution.height = 600;
                                break;
                            case 11:
                                resolution.width = 720;
                                resolution.height = 1280;
                                break;
                            default:
                                if (currentPreviewType === 'MobileApp') {
                                    resolution.width = 390;
                                    resolution.height = 844;
                                } else {
                                    resolution.width = 1024;
                                    resolution.height = 768;
                                }
                        }

                        $('iframe#iframeux').css({
                            'width': resolution.width + "px",
                            'height': resolution.height + "px",
                            'transform': "scale(1.0)"
                        });

                        $('iframe#iframeux').contents().find('#wrap').css({
                            'width': resolution.width + "px",
                            'height': resolution.height + "px"
                        });

                        $('iframe#iframedmdux').css({
                            'width': resolution.width + "px",
                            'height': resolution.height + "px",
                            'transform': "scale(1.0)"
                        });

                        $('iframe#iframedmdux').contents().find('#wrap').css({
                            'width': resolution.width + "px",
                            'height': resolution.height + "px"
                        });

                        $("#txtCustomWidth").val(resolution.width);
                        $("#txtCustomHeight").val(resolution.height);

                        fixSizePreviewer();
                    }



                    $(document).ready(function () {

                        var resolutionToUse = <%=GetViewportResolution() %>;
                        var currentPreviewType = '<%=NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing %>';

                        $("#resolutionSelect").val(resolutionToUse);
                        if (currentPreviewType === 'DDMDUX') {
                            $("#ddlResolution").val(resolutionToUse);
                        }
                        overridePreviewerResolution(resolutionToUse, currentPreviewType); 

                        $('.datepicker').datepicker({format: "mm.dd.yyyy" });
                    });
                    function SetPreviewerResolution(width, height){
                        $('#txtCustomWidth').val(width);
                        $('#txtCustomHeight').val(height);
                        $('#iframedmdux').css({
                                    'width': width + "px",
                                    'height': height + "px"});
                    }
                </script>
            </div>
    </form>
</body>
</html>





