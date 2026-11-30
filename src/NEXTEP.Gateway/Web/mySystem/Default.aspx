<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.mySystem.Default" Title="System" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../../WebControls/MultiLocationsPromptJSAction.ascx" TagName="MultiLocationsPromptJSAction" TagPrefix="uc1" %>

<asp:Content ID="header" runat="server" ContentPlaceHolderID="head">
    <link href="../SystemManagement/NSM/css/anytime.5.0.5.css" rel="stylesheet"/>
    <!-- AnyTime is used for now for the time picker both here and system management. -->
    <link href="../SystemManagement/NSM/css/shared.css" rel="stylesheet"/>
    <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css"/>
    <style type="text/css">
        /* Tweak the CSS. There are some things that don't play nice between the sahred.css and the site2015.css?2017. */
        /* Make the checkbox labels the right width. There are competing rules in the site.css  */
        div.checkbox label {
            width: 38px !important;
            height: 20px !important;
        }

        #hoursofoperation div.inline {
            display: inline;
        }
        /* Tweaks so the checkboxes show up right. */
        .checkbox,
        .checkbox:after,
        .checkbox:before {
            top: auto; /* This was 4px in system managment, which worked; here it caused issues.*/
        }

        /* Text was appearing at the bottom rather than the top. It looks better at the top. */
        .editor .control-group label {
            vertical-align: top;
        }

        /* This label was wrapping */
        label#advancedorderslabel {
            width: 200px;
        }

        .componentWrapper {
            border: 1px solid #002454;
            border-radius: 10px;
            padding: 0px 10px 10px 10px;
            width: 99%;
            margin-top: 15px;
        }

        .notificationOverride {
            overflow-x: hidden;
        }

        .table-responsive table tbody tr:nth-child(even){
	        background:#f4f4f2;
        }

        .table-responsive table tbody tr:nth-child(even) td{
            border-top: 1px solid #f4f4f2 !important;
        }

        .table-responsive table tbody tr:nth-child(odd){
            background:#ebebeb;
        }

        .table-responsive table tbody tr:nth-child(odd) td{
            border-top: 1px solid #ebebeb !important;
        }

        .table-responsive table th {
            border-bottom: 0 !important;
            border-left: 0 !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

    <div id="mysystemmenu" style="display: none">
        <div class="menuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="#/hoursofoperation">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/scheduling.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="#/hoursofoperation">Hours of Operation</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Hours of Operation for Online, Mobile, and Future Orders.</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <div class="menuArea FoundationOnly">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="#/salestax">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/Sales-Tax.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="#/salestax">Sales Tax</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Sales Tax</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <div class="menuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="#/receipt">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/Receipt.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="#/receipt">Receipt Settings</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Receipt Settings</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <div runat="server" class="menuArea" id="NotificationMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="#/notifications">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="#/notifications">Notifications</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Notifications</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <div runat="server" class="menuArea" id="PrivacyPolicyMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="#/privacypolicy">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="#/privacypolicy">Privacy Policy Settings</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Privacy Policy Settings</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <!-- Commented out until ready for customer release.
        <div class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton  id="PageLayoutLink1" CssClass="menuPageText menulink" runat="server" OnClick="PageLayoutLink_Click" Height="34px"  Width="34px" ImageUrl="~/Images/items.jpg" ></asp:ImageButton></td>
						<td class="menuTitle">
							<asp:LinkButton  id="PageLayoutLink2" CssClass="menuPageText menulink" runat="server" OnClick="PageLayoutLink_Click">POS&nbsp;Button&nbsp;Layout</asp:LinkButton></td>
						<td class="menuDescription">
							<label class="menuPageText" >Manage Your Payment Button Layout for Point of Sale</label></td>
					</tr>
                   
				</table>
			</fieldset>
		</div>
        -->

        <div runat="server" class="menuArea" id="ExternalIdMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="#/externalids">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="#/externalids">External Ids</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Location External IDs</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <div runat="server" class="menuArea" id="PrintJobMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/PrintJobs.aspx?mySystem=true">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/PrintJobs.aspx?mySystem=true">Print Jobs</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Print Jobs</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div runat="server" class="menuArea" id="OMSOrderRoutingMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/OmsJobs.aspx?destination=OMS&mySystem=true">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/OmsJobs.aspx?destination=OMS&mySystem=true">OMS Order Routing</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your OMS Order Routing</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div runat="server" class="menuArea" id="OSMOrderRoutingMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/OmsJobs.aspx?destination=OSM&mySystem=true">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/OmsJobs.aspx?destination=OSM&mySystem=true">OSM Order Routing</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your OSM Order Routing</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div runat="server" class="menuArea" id="PosButtonLayoutMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/PaymentButton/PaymentButtonLayout.aspx?mySystem=true">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/PaymentButton/PaymentButtonLayout.aspx?mySystem=true">POS Button Layout</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your POS Button Layout</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div runat="server" class="menuArea" id="SystemTextEditorMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/KioskTextEditor.aspx?mySystem=true">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/KioskTextEditor.aspx?mySystem=true">System Text Editor</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your System Text Editor</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div runat="server" class="menuArea" id="TenderEditorMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/TenderEditor.aspx?mySystem=true">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/TenderEditor.aspx?mySystem=true">Tender Editor</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Tender Button Display Texts</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div runat="server" class="menuArea" id="OrderTypeEditorMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/OrderTypeEditor.aspx?mySystem=true">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../SystemManagement/Shared/OrderTypeEditor.aspx?mySystem=true">Order Type Editor</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Order Types</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>
        <div runat="server" class="menuArea" id="TendersMenuArea">
            <fieldset class="menuBorder">
                <table class="menuItem">
                    <tr>
                        <td class="menuImage">
                            <a class="menuPageText menulink" href="../mySystem/Tenders.aspx">
                                <asp:Image runat="server" Height="34px" Width="34px" ImageUrl="~/Images/import_utility.jpg" /></a></td>
                        <td class="menuTitle">
                            <a class="menuPageText menulink" href="../mySystem/Tenders.aspx">Tenders</a></td>
                        <td class="menuDescription">
                            <label class="menuPageText">Manage Your Tender Settings</label></td>
                    </tr>
                </table>
            </fieldset>
        </div>

        <div class="clearfix editorfooter">
            <div class="fr">
                <asp:Button ID="btnPublish" runat="server" Text="Publish" OnClick="btnPublish_Click" OnClientClick="return confirm('Publish changes?');" />
            </div>
        </div>
    </div>


    <div id="mysystempanelarea">
        <!--Hours of Operations-->
        <div id="hoursofoperation" class="NexPanel editorContainer" style="display: none">
            <div class="editorTitle"><span class="editorTitleText">Hours of Operation</span></div>

            <br />
            <div class="controls editor">
                <div id="hourserror" class="alert error" style="display: none">
                    <p>Value entered was wrong, reset to 12:00</p>
                </div>
                <div id="saveerror" class="invalidnotification alert error" style="display: none">
                    <p>Some values are invalid.  Please fix before saving.  Make sure hours are entered in the correct format and that open time is before close time.</p>
                </div>
                <!-- COPIED FROM SYSTEM MANAGEMENT -->


                <fieldset>
                    <legend>Advanced Orders</legend>

                    <div class="control-group FoundationOnly">
                        <label for="advancedorder" id="advancedorderslabel">Advanced Orders Enabled: </label>
                        <div class="checkbox" style="display: inline-block; vertical-align: top;">
                            <input id="advancedorder" type="checkbox" data-bind="checked: advancedorder"/>
                            <label for="advancedorder"></label>
                        </div>
                        <i class="fa fa-question fa-lg" data-toggle="tooltip" title="This setting will allow orders to be made up to 90 days before the expected delivery date, and can be turned on and off for self-order points."></i>
                    </div>

                    <div class="control-group FoundationOnly" data-bind="css : { 'hidden' : !advancedorder() }">
                        <label for="preptime">Prep Time: </label>
                        <input type="number" min="0" max="999" class="number digit" name="preptime" id="preptime" data-bind="value: preptime, css: { 'requried': advancedorder() }"/>
                        <i class="fa fa-question fa-lg" data-toggle="tooltip" title="This will dictate the amount of time prior to expected delivery that an advance order item will appear on the OMS. 0-100, default 15. "></i>
                    </div>

                    <div class="control-group FoundationOnly" data-bind="css : { 'hidden' : !advancedorder() }">
                        <label for="futureorderdays">Number of Days: </label>
                        <input type="number" min="0" max="999" class="number digit" name="futureorderdays" id="futureorderdays" data-bind="value: futureorderdays, css: { 'requried': advancedorder() }"/>
                        <i class="fa fa-question fa-lg" data-toggle="tooltip" title="Will dictate the number of days prior to the expected delivery date that advance orders will be allowed."></i>
                    </div>

                </fieldset>

                <fieldset>
                    <legend>Daily Hours</legend>

                    <table>
                        <thead>
                            <tr>
                                <th></th>
                                <th>Enabled</th>
                                <th>Open Time</th>
                                <th>Close Time</th>
                            </tr>
                        </thead>

                        <tbody class="daily-hours">
                            <tr class="collapse-header" data-toggle="togglerow">
                                <td>Sunday</td>
                                <td>
                                    <div class="checkbox">
                                        <input type="checkbox" id="hours0enabled" data-bind="checked: hours0enabled"/><label for="hours0enabled"></label>
                                    </div>
                                </td>
                                <td>
                                    <input id="hours0open" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours0open" /></td>
                                <td>
                                    <input id="hours0close" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours0close" /></td>
                            </tr>
                            <tr class="collapse-body close">
                                <!-- nested table -->
                                <td colspan="4">
                                    <div>
                                        <table class="orderTimes" id="ordertimes0" data-bind='visible: ordertimes0().length > 0'>
                                            <thead>
                                                <tr>
                                                    <td>Name</td>
                                                    <td>Order Start</td>
                                                    <td>Order End</td>
                                                    <td>Pickup Start</td>
                                                    <td>Pickup End</td>
                                                    <td></td>
                                                </tr>
                                            </thead>
                                            <tbody data-bind='foreach:  ViewModels.hoursofoperation.ordertimes0'>

                                                <tr>
                                                    <td>
                                                        <input type="text" data-bind="value: data.name" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes0_start_' + $index() }, value: data.start" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes0_end_' + $index() }, value: data.end" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes0_pickupstart_' + $index() }, value: data.pickupstart" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes0_pickupend_' + $index() }, value: data.pickupend" /></td>
                                                    <td><a href="#" class="removeBtn" data-bind="click: removeOrderTime.bind($data,0)">X</a></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br />
                                        <div>
                                            <a href="#" class="addBtn" data-bind="click: addOrderTime.bind($data,0)">Add Order Time</a>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr class="collapse-header" data-toggle="togglerow">
                                <td>Monday</td>
                                <td>
                                    <div class="checkbox">
                                        <input type="checkbox" id="hours1enabled" data-bind="checked: hours1enabled"/><label for="hours1enabled"></label>
                                    </div>
                                </td>
                                <td>
                                    <input id="hours1open" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours1open" /></td>
                                <td>
                                    <input id="hours1close" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours1close" /></td>
                            </tr>
                            <tr class="collapse-body close">
                                <!-- nested table -->
                                <td colspan="4">
                                    <div>
                                        <table class="orderTimes" id="ordertimes1" data-bind='visible: ordertimes1().length > 0'>
                                            <thead>
                                                <tr>
                                                    <td>Name</td>
                                                    <td>Order Start</td>
                                                    <td>Order End</td>
                                                    <td>Pickup Start</td>
                                                    <td>Pickup End</td>
                                                    <td></td>
                                                </tr>
                                            </thead>
                                            <tbody data-bind='foreach:  ViewModels.hoursofoperation.ordertimes1'>

                                                <tr>
                                                    <td>
                                                        <input type="text" data-bind="value: data.name" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes1_start_' + $index() }, value: data.start" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes1_end_' + $index() }, value: data.end" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes1_pickupstart_' + $index() }, value: data.pickupstart" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes1_pickupend_' + $index() }, value: data.pickupend" /></td>
                                                    <td><a href="#" class="removeBtn" data-bind="click: removeOrderTime.bind($data,1)">X</a></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br />
                                        <div>
                                            <a href="#" class="addBtn" data-bind="click: addOrderTime.bind($data,1)">Add Order Time</a>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr class="collapse-header" data-toggle="togglerow">
                                <td>Tuesday</td>
                                <td>
                                    <div class="checkbox">
                                        <input type="checkbox" id="hours2enabled" data-bind="checked: hours2enabled"/><label for="hours2enabled"></label>
                                    </div>
                                </td>
                                <td>
                                    <input id="hours2open" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours2open" /></td>
                                <td>
                                    <input id="hours2close" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours2close" /></td>
                            </tr>
                            <tr class="collapse-body close">
                                <!-- nested table -->
                                <td colspan="4">
                                    <div>
                                        <table class="orderTimes" id="ordertimes2" data-bind='visible: ordertimes2().length > 0'>
                                            <thead>
                                                <tr>
                                                    <td>Name</td>
                                                    <td>Order Start</td>
                                                    <td>Order End</td>
                                                    <td>Pickup Start</td>
                                                    <td>Pickup End</td>
                                                    <td></td>
                                                </tr>
                                            </thead>
                                            <tbody data-bind='foreach:  ViewModels.hoursofoperation.ordertimes2'>

                                                <tr>
                                                    <td>
                                                        <input type="text" data-bind="value: data.name" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes2_start_' + $index() }, value: data.start" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes2_end_' + $index() }, value: data.end" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes2_pickupstart_' + $index() }, value: data.pickupstart" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes2_pickupend_' + $index() }, value: data.pickupend" /></td>
                                                    <td><a href="#" class="removeBtn" data-bind="click: removeOrderTime.bind($data,2)">X</a></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br />
                                        <div>
                                            <a href="#" class="addBtn" data-bind="click: addOrderTime.bind($data,2)">Add Order Time</a>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr class="collapse-header" data-toggle="togglerow">
                                <td>Wednesday</td>
                                <td>
                                    <div class="checkbox">
                                        <input type="checkbox" id="hours3enabled" data-bind="checked: hours3enabled"/><label for="hours3enabled"></label>
                                    </div>
                                </td>
                                <td>
                                    <input id="hours3open" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours3open" /></td>
                                <td>
                                    <input id="hours3close" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours3close" /></td>
                            </tr>
                            <tr class="collapse-body close">
                                <!-- nested table -->
                                <td colspan="4">
                                    <div>
                                        <table class="orderTimes" id="ordertimes3" data-bind='visible: ordertimes3().length > 0'>
                                            <thead>
                                                <tr>
                                                    <td>Name</td>
                                                    <td>Order Start</td>
                                                    <td>Order End</td>
                                                    <td>Pickup Start</td>
                                                    <td>Pickup End</td>
                                                    <td></td>
                                                </tr>
                                            </thead>
                                            <tbody data-bind='foreach:  ViewModels.hoursofoperation.ordertimes3'>

                                                <tr>
                                                    <td>
                                                        <input type="text" data-bind="value: data.name" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes3_start_' + $index() }, value: data.start" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes3_end_' + $index() }, value: data.end" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes3_pickupstart_' + $index() }, value: data.pickupstart" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes3_pickupend_' + $index() }, value: data.pickupend" /></td>
                                                    <td><a href="#" class="removeBtn" data-bind="click: removeOrderTime.bind($data,3)">X</a></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br />
                                        <div>
                                            <a href="#" class="addBtn" data-bind="click: addOrderTime.bind($data,3)">Add Order Time</a>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr class="collapse-header" data-toggle="togglerow">
                                <td>Thursday</td>
                                <td>
                                    <div class="checkbox">
                                        <input type="checkbox" id="hours4enabled" data-bind="checked: hours4enabled"/><label for="hours4enabled"></label>
                                    </div>
                                </td>
                                <td>
                                    <input id="hours4open" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours4open" /></td>
                                <td>
                                    <input id="hours4close" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours4close" /></td>
                            </tr>
                            <tr class="collapse-body close">
                                <!-- nested table -->
                                <td colspan="4">
                                    <div>
                                        <table class="orderTimes" id="ordertimes4" data-bind='visible: ordertimes4().length > 0'>
                                            <thead>
                                                <tr>
                                                    <td>Name</td>
                                                    <td>Order Start</td>
                                                    <td>Order End</td>
                                                    <td>Pickup Start</td>
                                                    <td>Pickup End</td>
                                                    <td></td>
                                                </tr>
                                            </thead>
                                            <tbody data-bind='foreach:  ViewModels.hoursofoperation.ordertimes4'>

                                                <tr>
                                                    <td>
                                                        <input type="text" data-bind="value: data.name" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes4_start_' + $index() }, value: data.start" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes4_end_' + $index() }, value: data.end" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes4_pickupstart_' + $index() }, value: data.pickupstart" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes4_pickupend_' + $index() }, value: data.pickupend" /></td>
                                                    <td><a href="#" class="removeBtn" data-bind="click: removeOrderTime.bind($data, 4)">X</a></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br />
                                        <div>
                                            <a href="#" class="addBtn" data-bind="click: addOrderTime.bind($data,4)">Add Order Time</a>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr class="collapse-header" data-toggle="togglerow">
                                <td>Friday</td>
                                <td>
                                    <div class="checkbox">
                                        <input type="checkbox" id="hours5enabled" data-bind="checked: hours5enabled"/><label for="hours5enabled"></label>
                                    </div>
                                </td>
                                <td>
                                    <input id="hours5open" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours5open" /></td>
                                <td>
                                    <input id="hours5close" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours5close" /></td>
                            </tr>
                            <tr class="collapse-body close">
                                <!-- nested table -->
                                <td colspan="4">
                                    <div>
                                        <table class="orderTimes" id="ordertimes5" data-bind='visible: ordertimes5().length > 0'>
                                            <thead>
                                                <tr>
                                                    <td>Name</td>
                                                    <td>Order Start</td>
                                                    <td>Order End</td>
                                                    <td>Pickup Start</td>
                                                    <td>Pickup End</td>
                                                    <td></td>
                                                </tr>
                                            </thead>
                                            <tbody data-bind='foreach:  ViewModels.hoursofoperation.ordertimes5'>

                                                <tr>
                                                    <td>
                                                        <input type="text" data-bind="value: data.name" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes5_start_' + $index() }, value: data.start" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes5_end_' + $index() }, value: data.end" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes5_pickupstart_' + $index() }, value: data.pickupstart" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes5_pickupend_' + $index() }, value: data.pickupend" /></td>
                                                    <td><a href="#" class="removeBtn" data-bind="click: removeOrderTime.bind($data, 5)">X</a></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br />
                                        <div>
                                            <a href="#" class="addBtn" data-bind="click: addOrderTime.bind($data, 5)">Add Order Time</a>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr class="collapse-header" data-toggle="togglerow">
                                <td>Saturday</td>
                                <td>
                                    <div class="checkbox">
                                        <input type="checkbox" id="hours6enabled" data-bind="checked: hours6enabled"/><label for="hours6enabled"></label>
                                    </div>
                                </td>
                                <td>
                                    <input id="hours6open" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours6open" /></td>
                                <td>
                                    <input id="hours6close" type="number" class="number digit" minlength="4" maxlength="4" data-bind="value: hours6close" /></td>
                            </tr>
                            <tr class="collapse-body close">
                                <!-- nested table -->
                                <td colspan="4">
                                    <div>
                                        <table class="orderTimes" id="ordertimes6" data-bind='visible: ordertimes6().length > 0'>
                                            <thead>
                                                <tr>
                                                    <td>Name</td>
                                                    <td>Order Start</td>
                                                    <td>Order End</td>
                                                    <td>Pickup Start</td>
                                                    <td>Pickup End</td>
                                                    <td></td>
                                                </tr>
                                            </thead>
                                            <tbody data-bind='foreach:  ViewModels.hoursofoperation.ordertimes6'>

                                                <tr>
                                                    <td>
                                                        <input type="text" data-bind="value: data.name" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes6_start_' + $index() }, value: data.start" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes6_end_' + $index() }, value: data.end" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes6_pickupstart_' + $index() }, value: data.pickupstart" /></td>
                                                    <td>
                                                        <input type="text" class="time" maxlength="4" data-bind="attr: {id: 'ordertimes6_pickupend_' + $index() }, value: data.pickupend" /></td>
                                                    <td><a href="#" class="removeBtn" data-bind="click: removeOrderTime.bind($data, 6)">X</a></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br />
                                        <div>
                                            <a href="#" class="addBtn" data-bind="click: addOrderTime.bind($data, 6)">Add Order Time</a>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </fieldset>
            </div>

            <div class="clearfix editorfooter">
                <div class="fl">
                    <!--* Inputs highlighted in <span style="color: #ce3c3c">Red</span> were reset to 12:00, please enter a valid time.-->
                </div>
                <div class="fr">
                    <a href="#/save/hoursofoperation" class="save normalButton btn btn-mini">Save</a>
                    <a href="Default.aspx" class="cancel normalButton  btn btn-mini">Cancel</a>
                </div>
            </div>
        </div>
        </div>

        <!--Receipt-->
        <div id="receipt" class="NexPanel editorContainer" style="display: none">
            <div class="editorTitle"><span class="editorTitleText">Receipt</span></div>

            <div class="controls editor">

                <div class="control-group">
                    <label for="largekitchenreceipt">Large Kitchen Receipt: </label>
                    <div class="checkbox">
                        <input type="checkbox" id="largekitchenreceipt" data-bind="checked: largekitchenreceipt"/><label for="largekitchenreceipt"></label>
                    </div>
                </div>

                <div class="control-group FoundationOnly">
                    <label for="enhancedbarcodeorderprice">Include Price Details on POS BarCode Printing: </label>
                    <div class="checkbox">
                        <input type="checkbox" id="enhancedbarcodeorderprice" data-bind="checked: enhancedbarcodeorderprice" /><label for="enhancedbarcodeorderprice"></label>
                    </div>
                    <i class="fa fa-question fa-lg" data-toggle="tooltip" title="When enabled it will print the price listed when performing manual barcode printing."></i>
                </div>
                <div class="control-group FoundationOnly">
                    <label for="enhancedbarcodeordercalories">Include Calorie Details on POS BarCode Printing: </label>
                    <div class="checkbox">
                        <input type="checkbox" id="enhancedbarcodeordercalories" data-bind="checked: enhancedbarcodeordercalories" /><label for="enhancedbarcodeordercalories"></label>
                    </div>
                    <i class="fa fa-question fa-lg" data-toggle="tooltip" title="When enabled it will print the total calories (if all calories are available) when performing manual barcode printing."></i>
                </div>
                <div class="control-group FoundationOnly">
                    <label for="enhancedbarcodeorderitems">Include Item and Mod Details on POS BarCode Printing: </label>
                    <div class="checkbox">
                        <input type="checkbox" id="enhancedbarcodeorderitems" data-bind="checked: enhancedbarcodeorderitems" /><label for="enhancedbarcodeorderitems"></label>
                    </div>
                    <i class="fa fa-question fa-lg" data-toggle="tooltip" title="When enabled it will print the item name and modifiers listed when performing manual barcode printing."></i>
                </div>

                <div class="control-group">
                    <label for="receiptheaderenglish">Receipt Header English: </label>
                    <textarea id="receiptheaderenglish" data-bind="value: receiptheaderenglish" rows="5"></textarea>
                </div>

                <div class="control-group">
                    <label for="receiptfooterenglish">Receipt Footer English: </label>
                    <textarea id="receiptfooterenglish" data-bind="value: receiptfooterenglish" rows="5"></textarea>
                </div>

                <div class="control-group">
                    <label for="receiptheaderspanish">Receipt Header Spanish: </label>
                    <textarea id="receiptheaderspanish" data-bind="value: receiptheaderspanish" rows="5"></textarea>
                </div>

                <div class="control-group">
                    <label for="receiptfooterspanish">Receipt Footer Spanish: </label>
                    <textarea id="receiptfooterspanish" data-bind="value: receiptfooterspanish" rows="5"></textarea>
                </div>

            </div>

            <div class="clearfix">
                <div class="fr">
                    <a href="#/save/receipt" class="save normalButton btn btn-mini">Save</a>
                    <a href="Default.aspx" class="cancel normalButton  btn btn-mini">Cancel</a>
                </div>
            </div>
        </div>

        <!--Sales Tax-->
        <div id="salestax" class="FoundationOnly NexPanel editorContainer" style="display: none">
            <div class="editorTitle"><span class="editorTitleText">Sales tax</span></div>

            <div class="controls editor">
                <div class="control-group">
                    <label for="salestax">Sales Tax</label>
                    <input type="text" class="number digit" name="salestax" id="salestax" data-bind="value: compSalestax"/>
                    <span>no need to put the % symbol - saved as <b data-bind="text: salestax"></b></span>
                </div>

            </div>

            <div class="clearfix editorfooter">
                <div class="fr">
                    <a href="#/save/salestax" class="save normalButton btn btn-mini">Save</a>
                    <a href="Default.aspx" class="cancel normalButton  btn btn-mini">Cancel</a>
                </div>
            </div>
        </div>

        <!--notifications-->
        <div id="notifications" class="NexPanel editorContainer" style="display: none;">
            <div id="notificationTableArea">
                <div class="pageToolbar">
                    <select name="ddlFutureOrPast" onchange="javascript:ddlFutureOrPast_SelectedIndexChanged(this.options[this.options.selectedIndex].value);" id="ddlFutureOrPast" font-color="#000000" style="font-family:'Roboto',Arial,Sans-Serif;font-size:9pt;">
			            <option selected="selected" value="CurrentAndFuture">Current And Future</option>
			            <option value="Past">Past</option>
		            </select>&nbsp;&nbsp;
                    <asp:Button ID="newNotificationBtn" runat="server" Text="Create New Notification" OnClientClick="return NotificationCreateClick();" />
                </div>
                <br />
                <div class="controls editor table-responsive" style="font-size: 0.75em; overflow: auto">
                    <table class="table">
                        <thead class="editorTitle">
                            <tr class="editorTitle">
                                <th class="editorTitle">Title</th>
                                <th class="editorTitle" style="width: 150px;">Start Date</th>
                                <th class="editorTitle" style="width: 150px;">End Date</th>
                                <th class="editorTitle" style="width: 90px;">Type</th>
                                <th class="editorTitle" style="width: 72px;">Can Close</th>
                                <th class="editorTitle" style="width: 150px;"></th>
                            </tr>
                        </thead>
                        <tbody data-bind="foreach: $data" id="NotificationTable">
                            <tr>
                                <td><a data-bind="text: Title, click: GetNotificationDetails" class="notification-details-link"></a></td>
                                <td data-bind="text: Startdate"></td>
                                <td data-bind="text: EndDate"></td>
                                <td data-bind="text: NotificationTypeText"></td>
                                <td style="text-align:center;"><img data-bind="visible: Canclose" src="../../Images/Dismissible_True.png" style="border-width:0px;" /></td>
                                <td>
                                    <a name="btnCopy" data-bind="click: CopyCustomerNotification" class="notification-details-link">Copy</a>
                                    <a name="btnActivateCopy" data-bind="click: CopyCustomerNotification" class="notification-details-link" style="display:none;">Activate Copy</a>
                                    &nbsp;&nbsp;&nbsp;
                                    <a name="btnExpire" data-bind="click: ExpireCustomerNotification" class="notification-details-link">Expire</a>
                                    <span name="spanExpireEmpty">&nbsp;&nbsp;&nbsp;</span>
                                    <input type="image" src="../../Images/Delete.png" alt="Delete" data-bind="click: DeleteCustomerNotification" style="border-width:0px;vertical-align:middle;padding-bottom:1px;" />
                                    <input type="hidden" data-bind="vlaue: Index" />
                                </td>
                            </tr>
                        </tbody>
                    </table>

                    <div class="clearfix editorfooter">
                        <div class="fr">
                            <a href="Default.aspx" class="cancel normalButton  btn btn-mini">Return to System</a>
                        </div>
                    </div>
                </div>
            </div>
            <div id="notificationFormArea" style="display: none;">
                <div class="editorTitle">
                    <asp:Label ID="lblTitle" Width="425" runat="server" Text="Notification" CssClass="editorTitleText"></asp:Label>
                </div>
                <div class="editor">
                    <table id="inputWithSameSizeMoreBorderSpace">
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="lblError" runat="server" CssClass="labelText Red" Text=""></asp:Label>
                                <div id="notifications_ValidationSummary" class="labelText Red" style="color:Red;">
                                    <ul>
                                        <li id="StartDateInput_Validation" style="display:none;">Start Date is required</li>
                                        <li id="EndDateInput_Validation" style="display:none;">End Date is required</li>
                                        <li id="EndDateAndStartDate_Validation" style="display:none;">End date shall be later than start date</li>
                                        <li id="notificationTitleInput_Validation" style="display:none;">Title is required</li>
                                        <li id="notificationTextInput_Validation" style="display:none;">Text is required</li>
                                        <li id="lbSelectedLocations_Validation" style="display:none;">Revenue Center is required</li>
                                    </ul>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="fixedwidth139">
                                <span for="startdate" class="labelText">Start Date:</span>
                                <span class="redMark">*</span>
                            </td>
                            <td>
                                <telerik:RadDateTimePicker CssClass="dataTextSameSize" ID="StartDateInput" Style="display: inline-block" runat="server"></telerik:RadDateTimePicker>
                                <input type="hidden" id="NotificationIndex" />
                            </td>
                        </tr>
                        <tr class="trTopBorder4px">
                            <td>
                                <span for="enddate" class="labelText">End Date:</span>
                                <span class="redMark">*</span>
                            </td>
                            <td>
                                <telerik:RadDateTimePicker CssClass="dataTextSameSize" ID="EndDateInput" Style="display: inline-block" runat="server"></telerik:RadDateTimePicker>
                            </td>
                        </tr>
                        <tr class="trTopBorder4px">
                            <td>
                                <span for="notificationTitle" class="labelText">Title:</span>
                                <span class="redMark">*</span>
                            </td>
                            <td>
                                <input type="text" name="notificationTitle" class="dataTextSameSize" id="notificationTitleInput" maxlength="50" />
                            </td>
                        </tr>
                        <tr class="trTopBorder4px">
                            <td class="verticalAlignTop">
                                <span for="notificationText" class="labelText">Text:</span>
                                <span class="redMark">*</span>
                            </td>
                            <td>
                                <div style="display: inline-block;">
                                    <textarea rows="50" style="height:104px;width:313px;" maxlength="300" name="notificationText" class="dataTextSameSize" id="notificationTextInput"
                                        onkeyup="getTextLength(this);" onkeydown="checkTextAreaMaxLength(this,event,'300');" onblur="checkTextAreaMaxLength(this,event,'300');"></textarea>
                                    <div class="limitDescription">
                                        <asp:Label ID="limitForDesp" ClientIDMode="Static" runat="server" Text="0"></asp:Label>/<asp:Label ID="Label4" runat="server" Text="300"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr class="trTopBorder4px">
                            <td>
                                <span for="notificationType" class="labelText">Type:</span>
                                <span class="redMark">*</span>
                            </td>
                            <td>
                                <select name="notificationType" id="notificationTypeSelect" class="dataTextSameSize">
                                    <option value="info">Info</option>
                                    <option value="warning">Warning</option>
                                    <option value="error">Critical Alert</option>
                                </select>
                            </td>
                        </tr>
                        <tr class="trTopBorder4px">
                            <td>
                                <span for="notificationCanClose" class="labelText">Can Close:</span>
                            </td>
                            <td>
                                <input type="checkbox" name="notificationCanClose" class="notification-checkbox" id="notificationCanClose" />
                            </td>
                        </tr>
                        <tr class="trTopBorder4px">
                            <td class="verticalAlignTop">
                                <span for="notificationSelectRevCenter" class="labelText">Revenue Center:</span>
                                <span class="redMark">*</span>
                            </td>
                            <td>
                                <uc1:MultiLocationsPromptJSAction ID="mlpLocs" runat="server" />
                            </td>
                        </tr>
                        <tr class="trTopBorder4px" style="visibility: hidden;">
                            <td>
                                <span for="notificationBroadcastAll" class="labelText">Broadcast all Locations:</span>
                            </td>
                            <td>
                                <input type="checkbox" name="notificationBroadcastAll" id="notificationBroadcastAll" data-bind="" />
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="clearfix editorfooter">
                    <div class="fr">
                        <asp:Button ID="notificationSave" UseSubmitBehavior="False" runat="server" Text="Save" OnClientClick="return NotificationSaveClick();" />
                        &nbsp;
					        <asp:Button ID="notificationCancel" UseSubmitBehavior="False" runat="server" Text="Cancel" OnClientClick="return NotificationCancelClick();" />
                    </div>
                </div>
            </div>
        </div>

        <!--Privacy Policy-->
        <div id="privacypolicy" class="NexPanel editorContainer" style="display: none">
            <div>
                <asp:Label ID="lblDescription" Style="text-align: left" runat="server" Text="If no privacy policies are uploaded, a default privacy policy will be displayed to users. If both a Revenue Center Privacy Policy and a Company Privacy Policy are uploaded, only the Revenue Center Privacy Policy will be displayed to the user." CssClass="labelText"></asp:Label>
            </div>

            <div runat="server" class="componentWrapper" id="RCPrivacyPolicySection">
                <br />
                <div class="editorTitle"><span class="editorTitleText">Revenue Center Privacy Policy</span></div>
                <div class="controls editor">
                    <div class="control-group">
                        <table style="width: 100%; text-align: left" border="0">
                            <tr>
                                <td style="width: 30%;"><label id="RcUrlOrPdf" style="text-align: left" class="labelText">Use PDF or URL for privacy policy</label></td>
                                <td style="width: 30%;">
                                    <label for="RcPdf" class="labelText" style="width: 15%">PDF</label>
                                    <asp:RadioButton runat="server" type="radio" id="RcPdf" class="RcPdfOrUrl" value="pdf"/>
                                    <label for="RcUrl" class="labelText" style="width: 15%;">URL</label>
                                    <asp:RadioButton runat="server" type="radio" id="RcUrl" class="RcPdfOrUrl" value="url"/>
                                </td>
                                <td></td>
                            </tr>
                            <tr class="RcPrivacyPdfUpload" id="RcPrivacyPdfUpload" style="display: none;" runat="server">
                                <td style="width: 30%">
                                    <asp:Label ID="lblRC" Style="text-align: left" runat="server" Text="Upload Revenue Center PDF Privacy Policy Here: " CssClass="labelText"></asp:Label></td>
                                <td style="width: 25%">
                                    <asp:Label ID="lblRCFileName" Style="text-align: left" runat="server" Text="No file has been uploaded." CssClass="labelText"></asp:Label></td>
                                <td style="text-align: left; width: 15%">
                                    <asp:Button ID="btnRCUpload" runat="server" Text="Upload" Width="90px" UseSubmitBehavior="False" OnClientClick="return uploadPolicyClick(3);" /></td>
                                <td style="text-align: left; width: 15%">
                                    <asp:Button ID="btnRCView" runat="server" Text="View" Width="90px" Style="display: none" UseSubmitBehavior="False" OnClientClick="return viewPolicyClick(3);" /></td>
                                <td style="text-align: left; width: 15%">
                                    <asp:Button ID="btnRCDelete" runat="server" Text="Delete" Width="90px" Style="display: none" UseSubmitBehavior="False" OnClientClick="return deletePolicyClick(3);" /></td>
                            </tr>
                            <tr class="RcPrivacyUrl" id="RcPrivacyUrl" style="display: none;" runat="server">
                                <td style="width: 30%"><asp:Label runat="server" style="text-align: left" class="labelText">Revenue Center Privacy Policy Url:</asp:Label></td>
                                <td style="width: 30%"><asp:TextBox runat="server" type="text" id="RcPrivacyInputUrl" /></td>
                                <td style="width: 30%"><asp:Button ID="btnRcUrlSave" runat="server" Text="Save" Width="90px" UseSubmitBehavior="false" OnClientClick="return uploadPolicyClick(3);" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
            <br />
            <div runat="server" class="componentWrapper" id="CompanyPrivacyPolicySection">
                <br />
                <div class="editorTitle"><span class="editorTitleText">Company Privacy Policy</span></div>
                <div class="controls editor">
                    <div class="control-group">
                        <table style="width: 100%; text-align: left" border="0">
                            <tr>
                                <td style="width: 30%;"><label id="CoUrlOrPdf" style="text-align: left" class="labelText">Use PDF or URL for privacy policy</label></td>
                                <td style="width: 30%;">
                                    <label for="CoPdf" class="labelText" style="width: 15%">PDF</label>
                                    <asp:RadioButton runat="server" type="radio" id="CoPdf" class="CoUrlOrPdf" value="pdf"/>
                                    <label for="CoUrl" class="labelText" style="width: 15%;">URL</label>
                                    <asp:RadioButton runat="server" type="radio" id="CoUrl" class="CoUrlOrPdf" value="url"/>
                                </td>
                                <td></td>
                            </tr>
                            <tr class="CoPrivacyPdfUpload" id="CoPrivacyPdfUpload" style="display: none;" runat="server">
                                <td style="width: 30%">
                                    <asp:Label ID="lblCompany" Style="text-align: left" runat="server" Text="Upload Company PDF Privacy Policy Here: " CssClass="labelText"></asp:Label></td>
                                <td style="width: 25%">
                                    <asp:Label ID="lblCompanyFileName" Style="text-align: left" runat="server" Text="No file has been uploaded." CssClass="labelText"></asp:Label></td>
                                <td style="text-align: left; width: 15%">
                                    <asp:Button ID="btnCompanyUpload" runat="server" Text="Upload" Width="90px" UseSubmitBehavior="False" OnClientClick="return uploadPolicyClick(2);" /></td>
                                <td style="text-align: left; width: 15%">
                                    <asp:Button ID="btnCompanyView" runat="server" Text="View" Width="90px" Style="display: none" UseSubmitBehavior="False" OnClientClick="return viewPolicyClick(2);" /></td>
                                <td style="text-align: left; width: 15%">
                                    <asp:Button ID="btnCompanyDelete" runat="server" Text="Delete" Width="90px" Style="display: none" UseSubmitBehavior="False" OnClientClick="return deletePolicyClick(2);" /></td>
                            </tr>
                            <tr class="CoPrivacyUrl" id="CoPrivacyUrl" style="display: none;" runat="server">
                                <td style="width: 30%"><asp:Label runat="server" style="text-align: left" class="labelText">Revenue Center Privacy Policy Url:</asp:Label></td>
                                <td style="width: 30%"><asp:TextBox runat="server" type="text" id="CoPrivacyInputUrl" /></td>
                                <td style="width: 30%"><asp:Button ID="btnCoUrlSave" runat="server" Text="Save" Width="90px" UseSubmitBehavior="false" OnClientClick="return uploadPolicyClick(2);" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
            <br />
            <div class="clearfix editorfooter">
                <div class="fr">
                    <a href="Default.aspx" class="cancel normalButton  btn btn-mini">Return to System</a>
                </div>
            </div>

            <cc1:ModalPopupExtender ID="mpeUpload" runat="server" PopupControlID="pnlUpload" BehaviorID="pnlUpload"
                BackgroundCssClass="modalBackground" OkControlID="btnUploadOk" CancelControlID="btnUploadCancel"
                Drag="true" PopupDragHandleControlID="trUploadTitle" TargetControlID="btnBlankUpload">
            </cc1:ModalPopupExtender>

            <div style="display: none">
                <asp:Button ID="btnBlankUpload" runat="server" />
            </div>

            <div>
                <asp:Panel ID="pnlUpload" runat="server" Style="display: none">
                    <div class="editorContainer">
                        <div class="editorTitle" id="trUploadTitle">
                            <asp:Label ID="lblUpload" runat="server" Text="Upload Privacy Policy" CssClass="editorTitleText"></asp:Label>
                        </div>
                        <br />
                        <div>
                            <asp:Label ID="lblValidationError" Style="text-align: left" runat="server" Text="" CssClass="labelText Red"></asp:Label>
                        </div>
                        <div>
                            <asp:Label ID="Label1" Style="text-align: left" runat="server" Text="File must be a PDF and must be 20MB or less." CssClass="labelText"></asp:Label>
                        </div>
                        <div>
                            <asp:FileUpload ID="fileUpload" runat="server" Width="320px" EnableViewState="true" />
                            <asp:RequiredFieldValidator EnableClientScript="false" ID="rfFileUpload" runat="server" ErrorMessage="File to Upload is required." ControlToValidate="fileUpload" Display="None" />
                            <asp:RegularExpressionValidator EnableClientScript="false" ID="revFileUpload" runat="server" ErrorMessage="Only PDF file types are allowed. File name should not contain spaces or special characters." ControlToValidate="fileUpload" Display="None" ValidationExpression="[a-zA-Z0_9].*\b(.pdf|.PDF)\b"></asp:RegularExpressionValidator>
                        </div>
                        <br />
                        <div class="editorfooter clearfix">
                            <div class="fr">
                                <asp:Button ID="btnUploadOk" UseSubmitBehavior="False" runat="server" Text="OK" OnClientClick="return uploadPolicyOkClick();" />
                                &nbsp;
					            <asp:Button ID="btnUploadCancel" UseSubmitBehavior="False" runat="server" Text="Cancel" OnClientClick="return uploadPolicyCancelClick();" />
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <cc1:ModalPopupExtender ID="mpeUploadConfirm" runat="server" PopupControlID="pnlUploadConfirm" BehaviorID="pnlUploadConfirm"
                BackgroundCssClass="modalBackground" OkControlID="btnUploadConfirmYes" CancelControlID="btnUploadConfirmNo"
                Drag="true" PopupDragHandleControlID="trUploadConfirmTitle" TargetControlID="btnBlankUploadConfirm">
            </cc1:ModalPopupExtender>

            <div style="display: none">
                <asp:Button ID="btnBlankUploadConfirm" runat="server" />
            </div>

            <div>
                <asp:Panel ID="pnlUploadConfirm" runat="server" Style="display: none">
                    <div class="editorContainer">
                        <div class="editorTitle" id="trUploadConfirmTitle">
                            <asp:Label ID="lblUploadConfirm" runat="server" Text="Confirm" CssClass="editorTitleText"></asp:Label>
                        </div>
                        <br />
                        <div>
                            <asp:Label ID="lblUploadConfirmMessage" Style="text-align: left" runat="server" Text="Are you sure you want to upload this privacy policy? This will overwrite an existing privacy policy if one has already been uploaded." CssClass="labelText"></asp:Label>
                        </div>
                        <br />
                        <div class="editorfooter clearfix">
                            <div class="fr">
                                <asp:Button ID="btnUploadConfirmYes" UseSubmitBehavior="False" runat="server" Text="Yes" OnClientClick="return uploadConfirmPolicyYesClick()" />
                                &nbsp;
					            <asp:Button ID="btnUploadConfirmNo" UseSubmitBehavior="False" runat="server" Text="No" OnClientClick="return uploadConfirmPolicyNoClick();" />
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <cc1:ModalPopupExtender ID="mpeDeleteConfirm" runat="server" PopupControlID="pnlDeleteConfirm" BehaviorID="pnlDeleteConfirm"
                BackgroundCssClass="modalBackground" OkControlID="btnDeleteConfirmYes" CancelControlID="btnDeleteConfirmNo"
                Drag="true" PopupDragHandleControlID="trDeleteConfirmTitle" TargetControlID="btnBlankDeleteConfirm">
            </cc1:ModalPopupExtender>

            <div style="display: none">
                <asp:Button ID="btnBlankDeleteConfirm" runat="server" />
            </div>

            <div>
                <asp:Panel ID="pnlDeleteConfirm" runat="server" Style="display: none">
                    <div class="editorContainer">
                        <div class="editorTitle" id="trDeleteConfirmTitle">
                            <asp:Label ID="lblDeleteConfirm" runat="server" Text="Confirm" CssClass="editorTitleText"></asp:Label>
                        </div>
                        <br />
                        <div>
                            <asp:Label ID="lblDeleteConfirmMessage" Style="text-align: left" runat="server" Text="Are you sure you want to delete this privacy policy?" CssClass="labelText"></asp:Label>
                        </div>
                        <br />
                        <div class="editorfooter clearfix">
                            <div class="fr">
                                <asp:Button ID="btnDeleteConfirmYes" UseSubmitBehavior="False" runat="server" Text="Yes" OnClientClick="return deleteConfirmPolicyYesClick()" />
                                &nbsp;
					            <asp:Button ID="btnDeleteConfirmNo" UseSubmitBehavior="False" runat="server" Text="No" OnClientClick="return deleteConfirmPolicyNoClick();" />
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
        
        <!--External Ids-->
        <div id="externalids" class="NexPanel editorContainer" style="display: none;">
            <div id="externalidsTableArea">
                <div class="controls editor" style="font-size: 0.75em; overflow: auto">
                    <table class="table">
                        <thead class="editorTitle">
                            <tr class="editorTitle">
                                <th class="editorTitle" style="width: 40%">ExternalId</th>
                                <th class="editorTitle" style="width: 40%">Description</th>
                                <th class="editorTitle" style="width: 15%">ThirdPartyType</th>
                                <th class="editorTitle" style="width: 5%"></th>
                            </tr>
                        </thead>
                        <tbody data-bind="foreach: $data" id="ExternalIdTable">
                            <tr>
                                <td>
                                    <input type="text" style="text-align: left; width: 100%" name="externalId" id="externalIdInput" maxlength="250" data-bind="value: Vedorlocationid, valueUpdate: 'afterkeydown'" />
                                </td>
                                <td>
                                    <input type="text" style="text-align: left; width: 100%" name="externalDescription" id="externalDescriptionInput" maxlength="160" data-bind="value: Description, valueUpdate: 'afterkeydown'" />
                                </td>
                                <td>
                                    <select style="text-align: left; width: 100%" name="externalThirdPartyType" data-bind="options: ThirdPartyTypes, value:ThirdPartyTypeId, optionsText: 'name', optionsValue: 'value'"></select>
                                </td>
                                <td>
                                    <input type="image" src="../../Images/Delete.png" data-bind="click: deleteExternalId" />
                                </td>
                            </tr>
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colspan="4">
                                    <div class="fr">
                                        <a data-bind="click: addExternalId" class="cancel normalButton  btn btn-mini">Add Row</a>
                                    </div>
                                </td>
                            </tr>
                        </tfoot>
                    </table>
                        
                    <div class="clearfix editorfooter">
                        <div class="fr">
                            <a data-bind="click: submitExternalIdsPanel" class="normalButton btn btn-mini">Save Changes</a>
                            <a href="Default.aspx" class="cancel normalButton  btn btn-mini">Return to System</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <script src="../../Scripts/knockout-3.1.0.js"></script>
        <script src="../../Scripts/knockout.mapping-latest.debug.js"></script>
        <script src="../../Scripts/knockout.validation.min.js"></script>
        <script type="text/javascript" src="../SystemManagement/NSM/js/Libs/anytime.5.0.5.js"></script>
        <script type="text/javascript" src="../SystemManagement/NSM/js/Utilities.js"></script>
        <script type="text/javascript" src="../SystemManagement/NSM/js/Libs/cookies.js"></script>
        <script type="text/javascript" src="../SystemManagement/NSM/js/Libs/bootstrap-tooltip.js"></script>
        <script type="text/javascript" src="../SystemManagement/NSM/js/Libs/jquery.validate.min.js"></script>
        <script type="text/javascript" src="app.js"></script>
        <script src="../SystemManagement/NSM/js/HoursOfOperation.js"></script>
        <!-- shared between system management and mysystem -->
        <script src="https://code.jquery.com/ui/1.12.0/jquery-ui.min.js" integrity="sha256-eGE6blurk5sHj+rmkfsGYeKyZx3M4bG+ZlFyA7Kns7E=" crossorigin="anonymous"></script>
        <script type="text/javascript">
        function getTextLength(el) {
            var text = $(el).val();
            var len = text.length;
            $("#limitForDesp").text(len);
        };

        function checkTextAreaMaxLength(textBox, e, length) {
            var mLen = textBox["MaxLength"];
            if (null == mLen)
                mLen = length;

            var maxLength = parseInt(mLen);
            if (!checkSpecialKeys(e)) {
                if (textBox.value.length > maxLength - 1) {
                    $('#notificationTextInput').val(textBox.value.substring(0, maxLength));
                    $("#limitForDesp").text(maxLength);
                    if (window.event)
                        e.returnValue = false;
                    else
                        e.preventDefault();
                }
                else {
                    $("#limitForDesp").text($('#notificationTextInput').val().length);
                }
            }
        }
        function checkSpecialKeys(e) {
            if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40)
                return false;
            else
                return true;
        }
    </script>
</asp:Content>
