<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.Menu" Title="System Management" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

		<%-- Foundation --%>
        <asp:Panel ID="pnlSelforderMenuSettings" runat="server" BorderWidth="0" class="FoundationMenu" >

			<%-- System Settings --%>
			<div id="selfss" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton2" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="NSM_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton2" runat="server" CssClass="menuPageText" Text="System Settings" OnClick="NSM_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label4" runat="server" CssClass="menuPageText" Text="System Settings" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

			<%-- Multi Location System Setting --%>
			<div id="SSmulti" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButtonSSmulti" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="SSmulti_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButtonSSmulti" runat="server" CssClass="menuPageText" Text="Multi-Revenue Center Setting" OnClick="SSmulti_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="LabelSSmulti" runat="server" CssClass="menuPageText" Text="Modify a Single System Setting for Multiple Revenue Centers" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

			<%-- Print Jobs --%>
            <div id="div12" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem" >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="btnPrintJobs" runat="server"  ImageUrl="~/Images/print_routing.png" OnClick="PrintJobs_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="lnkPrintJobs" runat="server" CssClass="menuPageText" Text="Print Jobs" OnClick="PrintJobs_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="lblPrintJobs" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Print Jobs" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

			<%-- Order Routing --%>
            <div id="div21" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem" >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="btnOMSRouting" runat="server"  ImageUrl="~/Images/OMS_routing.png" OnClick="OMSJobs_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="lnkOMSRouting" runat="server" CssClass="menuPageText" Text="OMS Order Routing" OnClick="OMSJobs_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="lblOMSRouting" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Order Routings to Order Management Systems (OMS)"/></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

            <%-- Order Routing --%>
            <div id="div4" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem" >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="btnOSMRouting" runat="server"  ImageUrl="~/Images/OMS_routing.png" OnClick="OSMJobs_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="lnkOSMRouting" runat="server" CssClass="menuPageText" Text="OSM Order Routing" OnClick="OSMJobs_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="lblOSMRouting" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Order Routings to Order Status Monitors (OSM)"/></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

            <%-- Payment Button Layout --%>
            <div id="paymentButtonLayout" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton8" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="ButtonLayout_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton8" runat="server" CssClass="menuPageText" Text="POS Button Layout" OnClick="ButtonLayout_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label11" runat="server" CssClass="menuPageText" Text="Modify Payment Button Layout and Colors for Point of Sale (POS)" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

            <%-- Tender Editor --%>
            <div id="tenderEditor" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="btnTenderEditor" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="TenderEditor_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="lnkTenderEditor" runat="server" CssClass="menuPageText" Text="Tender Editor" OnClick="TenderEditor_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="lblTenderEditor" runat="server" CssClass="menuPageText" Text="Edit All Tender Buttons Display Text" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

            <%-- Order Type Editor --%>
            <div id="ordertypeEditor" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton11" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="OrderTypeEditor_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton12" runat="server" CssClass="menuPageText" Text="Order Type Editor" OnClick="OrderTypeEditor_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label15" runat="server" CssClass="menuPageText" Text="Edit All Order Types Display Text" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

			<%-- System Text Editor --%>
            <div id="div20" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="btnKioskTextEditor" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="KioskTextEditor_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="lnkKioskTextEditor" runat="server" CssClass="menuPageText" Text="System Text Editor" OnClick="KioskTextEditor_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label2" runat="server" CssClass="menuPageText" Text="System Text Editor" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

			<%-- Copy Configuration --%>
			<div id="div1" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton3" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="CopyConfig_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton3" runat="server" CssClass="menuPageText" Text="Copy Config" OnClick="CopyConfig_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label5" runat="server" CssClass="menuPageText" Text="Copy Configuration Files From Another Revenue Center To The Current Revenue Center" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>
            <%-- Daily Password--%>
			<div id="DivMgt" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton6" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="DailyPassword_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton6" runat="server" CssClass="menuPageText" Text="Daily Password" OnClick="DailyPassword_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label8" runat="server" CssClass="menuPageText" Text="Daily Password for Management's eyes only" /></td>
                        </tr>
                    </table>
                </fieldset>
                </div>

			<div id="selfAudit" runat="server" class="menuArea">
				<fieldset class="menuBorder">
					<table class="menuItem" >
						<tr>
							<td class="menuImage">
								<asp:ImageButton ID="btnAudit" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" OnClick="Audit_Click" /></td>
							<td class="menuTitle">
								<asp:LinkButton ID="lnkAudit" runat="server" CssClass="menuPageText" Text="Audit History" OnClick="Audit_Click"></asp:LinkButton></td>
							<td class="menuDescription">
								<asp:Label ID="Label9" runat="server" CssClass="menuPageText" Text="View Save and Publish History" /></td>
						</tr>
					</table>
				</fieldset>
			</div>

        </asp:Panel>

		<%-- Deli --%>
        <asp:Panel ID="pnlDeliMenuSettings" runat="server" BorderWidth="0" class="DeliMenu">

			<%-- System Settings --%>
			<div id="deliss" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton1" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="NSM_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton1" runat="server" CssClass="menuPageText" Text="System Settings" OnClick="NSM_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label3" runat="server" CssClass="menuPageText" Text="System Settings" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

			<%-- Multi Location System Setting --%>
			<div id="Div5" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton9" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="SSmulti_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton9" runat="server" CssClass="menuPageText" Text="Multi-Revenue Center Setting" OnClick="SSmulti_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label12" runat="server" CssClass="menuPageText" Text="Modify a Single System Setting for Multiple Revenue Centers" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

			<%-- Print JObs --%>
            <div id="div18" runat="server" class="menuArea">
				<fieldset class="menuBorder">
					<table class="menuItem" >
						<tr>
							<td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="btnPrintJobsDeli" runat="server"  ImageUrl="~/Images/cardtrainusers-72X72.jpg" OnClick="PrintJobs_Click" /></td>
							<td class="menuTitle"><asp:LinkButton ID="lnkPrintJobsDeli" runat="server" CssClass="menuPageText" Text="Print Jobs" OnClick="PrintJobs_Click"></asp:LinkButton></td>
							<td class="menuDescription"><asp:Label ID="lblPrintJobsDeli" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Print Jobs" /></td>
						</tr>
					</table>
				</fieldset>
			</div>

			<%-- Order Routing --%>
            <div id="div3" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem" >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton5" runat="server"  ImageUrl="~/Images/OMS_routing.png" OnClick="OMSJobs_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton5" runat="server" CssClass="menuPageText" Text="OMS Order Routing" OnClick="OMSJobs_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label7" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Order Routings to Order Management Systems (OMS)"/></td>
                        </tr>
                    </table>
                </fieldset>
            </div>

            <%-- Order Routing --%>
            <div id="div6" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem" >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton10" runat="server"  ImageUrl="~/Images/OMS_routing.png" OnClick="OSMJobs_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="LinkButton10" runat="server" CssClass="menuPageText" Text="OSM Order Routing" OnClick="OSMJobs_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label13" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Order Routings to Order Status Monitors (OSM)"/></td>
                        </tr>
                    </table>
                </fieldset>
            </div>
            
            <%-- Kiosk Text Editor --%>
            <div id="div19" runat="server" class="menuArea">
                <fieldset class="menuBorder">
                    <table class="menuItem"  >
                        <tr>
                            <td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="btnKioskTextEditorDeli" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="KioskTextEditor_Click" /></td>
                            <td class="menuTitle"><asp:LinkButton ID="lnkKioskTextEditorDeli" runat="server" CssClass="menuPageText" Text="Kiosk Text Editor" OnClick="KioskTextEditor_Click"></asp:LinkButton></td>
                            <td class="menuDescription"><asp:Label ID="Label1" runat="server" CssClass="menuPageText" Text="Kiosk Text Editor" /></td>
                        </tr>
                    </table>
                </fieldset>
            </div>
						
			<%-- Copy Configuration --%>
			<div id="div2" runat="server" class="menuArea">
				<fieldset class="menuBorder">
					<table class="menuItem"  >
						<tr>
							<td  class="menuImage"><asp:ImageButton Height="34px" Width="34px" ID="ImageButton4" runat="server"  ImageUrl="~/Images/User-Interface.jpg" OnClick="CopyConfig_Click" /></td>
							<td class="menuTitle"><asp:LinkButton ID="LinkButton4" runat="server" CssClass="menuPageText" Text="Copy Configuration Files" OnClick="CopyConfig_Click"></asp:LinkButton></td>
							<td class="menuDescription"><asp:Label ID="Label6" runat="server" CssClass="menuPageText" Text="Copy Configuration Files" /></td>
						</tr>
					</table>
				</fieldset>
			</div>
					
            <div id="deliAudit" runat="server" class="menuArea">
				<fieldset class="menuBorder">
					<table class="menuItem" >
						<tr>
							<td class="menuImage">
								<asp:ImageButton ID="ImageButton7" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" OnClick="Audit_Click" /></td>
							<td class="menuTitle">
								<asp:LinkButton ID="LinkButton7" runat="server" CssClass="menuPageText" Text="Audit History" OnClick="Audit_Click"></asp:LinkButton></td>
							<td class="menuDescription">
								<asp:Label ID="Label10" runat="server" CssClass="menuPageText" Text="View Save and Publish History" /></td>
						</tr>
					</table>
				</fieldset>
			</div>
        </asp:Panel>

	<div class="clearfix editorfooter">
        <div class="fr"><asp:Button id="btnPublish" runat="server"  Text="Publish" OnClick="btnPublish_Click" OnClientClick="return confirm('All configuration files will be published. Continue?');"/></div>
    </div>

</asp:Content>
