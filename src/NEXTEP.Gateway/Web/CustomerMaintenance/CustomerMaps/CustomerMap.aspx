<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="CustomerMap.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.CustomerMaps.CustomerMap" Title="Customer Map" %>

<%@ Register Src="../../../WebControls/CompanyDropdown.ascx" TagName="CompanyDropdown" TagPrefix="uc1" %>
<asp:Content ID="c" ContentPlaceHolderID="cph" runat="server">
    <script type='text/javascript' src='https://www.bing.com/api/maps/mapcontrol'></script>
    <script src="https://code.jquery.com/ui/1.11.1/jquery-ui.min.js"></script>
    <style>
        .accordion {
            overflow-y: auto;
        }
        .accordionSection {
            background-color: #ffffff;
            padding: 10px;
            border-radius: 5px;
            margin-bottom: 15px;
        }

        .accordionContent {
            height: auto !important;
        }

        .accordionHeader {
            cursor: pointer;
        }

        .searchResults {
            position: absolute;
            top: 0px;
            left: 0px;
            width: 400px;
            /*height: 450px;*/
            height: 100%;
            background: rgba(128,128,128,0.5);
            overflow-y: auto;
        }

        .SearchResultsArrow {
            position: absolute;
            top: 0px;
            left: 400px;
            width: 20px;
            height: 20px;
            background: rgba(128,128,128,0.5);
            cursor: pointer;
        }
    </style>

    <script type="text/javascript">
        var pinid = 0;

        var map = null;
        var locLayer = null;
        var pinInfobox = null;

        var locationIds = [];

        window.onload = function GetMap() {
            map = new Microsoft.Maps.Map('#myMap', {
                credentials: _mapKey,
                center: new Microsoft.Maps.Location(40, -95),
                mapTypeId: Microsoft.Maps.MapTypeId.road,
                zoom: 4
            });

            locLayer = new Microsoft.Maps.Layer();

            LoadPins();

            map.layers.insert(locLayer);

            pinInfobox = new Microsoft.Maps.Infobox(new Microsoft.Maps.Location(0, 0), {
                visible: true,
                showCloseButton: true,
                showPointer: false
            });

            pinInfobox.setMap(map);
        }

        function pushpinClicked(e) {
            if (e.target.metadata) {
                //Set the infobox options with the metadata of the pushpin.
                var id = e.target.metadata.title.substring(1);
                var locationUrl = "LocationStatus.aspx?id={0}";

                locationUrl = locationUrl.replace("{0}", id);

                if (locationIds.indexOf(id) == -1) {

                    locationIds.push(id);

                    $.ajax({
                        url: locationUrl,
                        success: function (result) {
                            InfoBoxDataLoaded(result, id);
                        },
                        error: function (request, status, error) {

                            RemoveLocationId(id);

                            InfoBoxDataLoadError(request.responseText);
                        }
                    });
                }
            }
        }

        function InfoBoxDataLoaded(result, id) {

            result = result.replace("WebDashBoard", "Web/WebDashBoard");
            result = result.replace("Diagnostics", "Web/Diagnostics");

            var objLocation = $(result);

            var objDelete = $(objLocation).find('#accordionDelete');

            if (objDelete.length > 0) {
                $(objDelete).attr("data-LocationId", id);
            }

            $("#accordion").prepend(objLocation);

            if (!$("#searchResults").is(":visible")) {
                $("#searchResultsArrow").show();
                $("#searchResults").toggle("slide", { direction: "left" }, 1000);
                $('#searchResultsArrow').animate({ "left": '+=400' }, 1000);
                $("#searchResultsArrow").find('img').attr("src", "../../../Images/backarrow.png");
            }
        }

        function RemoveLocationId(id) {
            var index = locationIds.indexOf(id);

            if (index != -1) {
                locationIds.splice(index, 1);
            }
        }

        function InfoBoxDataLoadError(error) {
            alert("Error Occurred Loading InfoBox Data\n" + error.get_message());
        }

        function hideInfobox(e) {
            pinInfobox.setOptions({ visible: false });
        }

        function LoadPins() {
            var icon = "";
            var title = "";

            for (var i = la.length - 1; i >= 0; i--) {

                icon = "";
                title = "~" + id[i] + st[i];

                if (st[i] == "0") {
                    icon = "Green.png";
                }
                else if (st[i] == "1") {
                    icon = "Yellow.png";
                }
                else if (st[i] == "2" || st[i] == "-1") {
                    icon = "Gray.png";
                }
                else if (st[i] == "3") {
                    icon = "Red.png";
                }
                else if (st[i] == "100") {
                    icon = "GreenGroup.png";
                }
                else if (st[i] == "101") {
                    icon = "YellowGroup.png";
                }
                else if (st[i] == "102") {
                    icon = "GrayGroup.png";
                }
                else if (st[i] == "103") {
                    icon = "RedGroup.png";
                }

                var pin = new Microsoft.Maps.Pushpin(new Microsoft.Maps.Location(la[i], lo[i]), {
                    icon: icon
                });

                pin.metadata = {
                    title: title
                };

                Microsoft.Maps.Events.addHandler(pin, 'click', pushpinClicked);

                locLayer.add(pin);
            }

        }

        _ph_offset = 30;

        $(document).ready(function () {

            $("#searchResults").hide();
            $('#searchResultsArrow').css({ "left": '-=400' });
            $("#searchResultsArrow").hide();

            $("#searchResultsArrow").click(function (e) {
                e.preventDefault();

                if ($("#searchResultsArrow").css("left") == "400px") {
                    $("#searchResults").toggle("slide", { direction: "left" }, 1000);
                    $('#searchResultsArrow').animate({ "left": '-=400' }, 1000);

                    $("#searchResultsArrow").find('img').attr("src", "../../../Images/nextarrow.png");
                }
                else {
                    $("#searchResults").toggle("slide", { direction: "left" }, 1000);
                    $('#searchResultsArrow').animate({ "left": '+=400' }, 1000);
                    $("#searchResultsArrow").find('img').attr("src", "../../../Images/backarrow.png");
                }
            });

            $('#accordion').on('click', "#accordionDelete", function () {
                var id = $(this).attr("data-LocationId");

                var objParent = $(this).closest('div.accordionSection');

                if (objParent.length > 0) {
                    $(objParent).remove();
                }

                if (id) {
                    RemoveLocationId(id);
                }

                if ($("#accordion").has(".accordionSection").length == 0) {
                    $("#searchResults").toggle("slide", { direction: "left" }, 1000);
                    $('#searchResultsArrow').animate({ "left": '-=400' }, 1000);

                    $("#searchResultsArrow").find('img').attr("src", "../../../Images/nextarrow.png");
                }

                return false;
            });

            $('#accordion').on('click', "div.accordionHeader", function () {
                var objContent = $(this).next('div.accordionContent');

                if (objContent.length > 0) {
                    $(objContent).toggle();
                }
                return false;
            });
        });

    </script>
    <asp:Panel ID="pnlFilter" runat="server" Visible="true" CssClass="pageToolbar" Style="text-align: left;" DefaultButton="btnFilter">
        <asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Filter On:" />&nbsp;
			<asp:CheckBox ID="chkCompany" runat="server" CssClass="toolbarText" Text="Current Customer" Checked="false" ToolTip="If checked the customer map will only show Revenue Centers from the customer selected in the customer prompt" />&nbsp;
			<asp:CheckBox ID="chkGreen" runat="server" CssClass="toolbarText" Text="Active" Checked="true" />&nbsp;
			<asp:CheckBox ID="chkRed" runat="server" CssClass="toolbarText" Text="Error" Checked="true" />&nbsp;
			<asp:CheckBox ID="chkYellow" runat="server" CssClass="toolbarText" Text="Warning" Checked="true" />&nbsp;
			<asp:CheckBox ID="chkGray" runat="server" CssClass="toolbarText" Text="Unknown" Checked="true" />&nbsp;
			<asp:Button ID="btnFilter" runat="server" Text="Apply Filter" OnClick="btnFilter_Click" />
    </asp:Panel>

    <div style="position: relative; height: 500px;">
        <div id='myMap' style="position: relative; width: 100%; height: 100%"></div>
        <div id="container">
            <div id="searchResults" class="searchResults">
                <div id="accordion" style="padding: 10px 15px;">
                </div>
            </div>
            <div id="searchResultsArrow" class="SearchResultsArrow ">
                <img src="../../../Images/nextarrow.png" style="padding: 2px; height: 20px; width: 20px; margin-bottom: 2px;" />
            </div>
        </div>
    </div>
</asp:Content>
