var dashboardHelper;
var alreadyBeingRedirected = false;

$(document).ajaxError(function (event, jqxhr, settings, exception) {
    if (!alreadyBeingRedirected) {
        $.ajax({
            type: "POST",
            data: '',
            url: "../../Dashboard/Dashboard/UserIsAuthenticated",
            contentType: "application/json",
            dataType: "json", // datatype of the response
            success: function (data) {
                alreadyBeingRedirected = true;
                if (data.message == "unauthenticated") {
                    console.log('Success', arguments);
                    // Prompt user if they'd like to be redirected to the login page
                    var redirect = alert("Your session has expired. You will now be redirected to the login page.");

                    // Redirect
                    window.location = '/login';//?ReturnUrl=%2fWebDashboard%2fDefaultmvc';
                }
                else {
                    //authenticated
                }
            },
            error: function () { console.log('Error', arguments); }
        });
    }
});

// Shorthand for document.ready. This contains the main entyr point of the JavaScript.
$(document).ready(function () {
    var debugEnabled = true;
    function debug() {
        if (debugEnabled) {
            console.debug("DashboardMain", arguments);
        }
    }


    var panelId = "";

    // This function is used to turn a regular div into a lobi panel.
    function bindLobiPanels(baseUrl) {

        debug("enter bindLobiPanels");

        // The blank panel was added to preserve positioning even when all the panels are in one column.
        // This is a common workaround for lobiPanel. It is hidden though, so it typically will never be seen.
        $('.blankpanel').lobiPanel({
            minWidth: 300,
            minHeight: 300,
            maxWidth: 600,
            maxHeight: 480,
            sortable: true
        });


        // TODO2: Move to ApplicationSettings.js
        var ids = ['ControlPanel', 'DeliOnTimePanel', 'DriveThruAverageQueueTimePanel', 'FullfillmentPanel', 'LaborPercentagePanel',
            'PerformancePanelDeli', 'PerformancePanelKiosk', 'TotalSalesPanel', 'TransactionCountPanel', 'UpsellPanel', 'AverageTransactionTime',
            'RecentReportsPanel', 'LossPreventionPanel', 'LogbookPanel', 'OvertimePanel', 'OrderPerformancePanel', 'TopSellersPanel', 'SalesByHourPanel', 'SalesByHoursOfOperation', 'TotalSalesByStationPanel'];

        var current = "";
        var selector = "";
        var id = "";
        for (var index2 = 0; index2 < ids.length; index2++) {
            current = ids[index2];
            selector = '[data-nexteptype="' + current + '"]';
            var url = baseUrl + "GetPanelByType?panelType=" + current;
            var urlWithLocationId = url;


            if (current === "ControlPanel") {
                $(selector).each(function (index) {
                    var id = $(this).attr('id');

                    urlWithLocationId = url;

                    var locationId = $(this).attr("data-locationid");
                    if (locationId) {
                        urlWithLocationId += '&locationId=' + locationId;
                        debug(urlWithLocationId);
                    }

                    debug('Control panel with id ' + id);

                    $(this).lobiPanel({
                        draggable: true,
                        sortable: true,
                        minimize: false,
                        expandAnimation: 1000,
                        collapseAnimation: 1000,
                        minWidth: 1000,
                        minHeight: 600,
                        maxWidth: 600,
                        maxHeight: 720,
                        editTitle: false,
                        unpin: false,
                        loadUrl: urlWithLocationId,
                        reload: {
                            icon: 'glyphicon glyphicon-refresh',
                            tooltip: 'Refresh'
                        }
                    });

                    debug("Setting load URL to " + urlWithLocationId);
                    $(this).lobiPanel("setLoadUrl", urlWithLocationId);

                    $(this).find("h4").html($(this).attr("data-nexteptitle") + " " + $(this).attr("data-locationname"));

                });
            } else {
                $(selector).each(function (index) {
                    debug('Regular panel with id ' + id);

                    urlWithLocationId = url;
                    var locationId = $(this).attr("data-locationid");
                    if (locationId) {
                        urlWithLocationId += '&locationId=' + locationId;
                        debug(urlWithLocationId);
                    }

                    urlWithLocationId += '&panelId=' + $(this).attr("data-panelid");

                    $(this).lobiPanel({
                        draggable: true,
                        sortable: true,
                        minimize: false,
                        minWidth: 1000,
                        expandAnimation: 1000,
                        collapseAnimation: 1000,
                        editTitle: false,
                        unpin: false,
                        loadUrl: urlWithLocationId,
                        reload: {
                            icon: 'glyphicon glyphicon-refresh',
                            tooltip: 'Refresh'
                        }
                    });

                    debug("Setting load URL to " + urlWithLocationId);
                    $(this).lobiPanel("setLoadUrl", urlWithLocationId);

                    if (urlWithLocationId.indexOf("RecentReportsPanel") != -1) {
                        $(this).find('*[data-toggle="dropdown"]').addClass("HideCog");
                    }

                    $(this).find("h4").html($(this).attr("data-nexteptitle") + " " + $(this).attr("data-locationname"));
                });
            }

        }

        debug("exit bindLobiPanels");
    }

    $(document).ajaxComplete(function (event, xhr, settings) {
        $('[data-toggle="popover"]').popover({
            trigger: 'hover',
            placement: 'top',
            container: 'body'
        });
    });

    // Whenever a panel is closed or deleted, remove it.
    function bindCloseClicked(dashboardService) {
        var self = this;
        self.dashboardService = dashboardService;
        $('[data-func="close"]').click(function () {
            // Give some time for the change to take effect, then save it.
            var fxn = function () {
                savePanelLocations(self.dashboardService);
            };
            window.setTimeout(fxn, 1000);
        });
    }

    // Bind the add button for adding new panels.
    function bindControlButtons(baseUrl, dashboardHelper, dashboardService) {
        debug("enter bindControlButtons");
        var self = this;
        self.baseUrl = baseUrl;
        self.dashboardService = dashboardService;
        self.dashboardHelper = dashboardHelper;

        rebindControls(baseUrl, dashboardHelper, dashboardService);

        // If they save from the add panel screen
        $("#AddPanelsButton").unbind('click');
        $("#AddPanelsButton").click(function () {
            // Go through all the checkboxes, and make a list of the panels to add
            var panelsToAdd = [];
            $('.add-options input:checkbox').each(function () {
                var checkedValue = (this.checked ? $(this).val() : "");
                var labelValue = $(this).attr("data-label");
                if (checkedValue) {
                    // Add the checkbox value and label value.
                    panelsToAdd.push({
                        "checkedvalue": checkedValue,
                        "labelvalue": labelValue
                    });
                }
            });

            debug("Panels to add: ", panelsToAdd);

            // Add those panels
            var panelsAdded = self.dashboardHelper.addPanels(panelsToAdd);

            // Update the DOM
            self.dashboardHelper.updateHTML();

            // Convert them to lobi panels.
            for (var index = 0; index < panelsAdded.length; index++) {
                var panel = panelsAdded[index];
                var panelId = panel.getPanelId();
                var panelDomId = panel.getPanelDomId();
                var panelType = panel.getPanelType();
                var url = baseUrl + "GetPanelByType?panelType=" + panelType + "&panelId=" + panelId;
                var selector = "#" + panelDomId;

                $(selector).lobiPanel({
                    draggable: true,
                    sortable: true,
                    minimize: false,
                    expandAnimation: 1000,
                    collapseAnimation: 1000,
                    editTitle: false,
                    unpin: false,
                    loadUrl: url,
                    reload: {
                        icon: 'glyphicon glyphicon-refresh',
                        tooltip: 'Refresh'
                    }
                });
                if (url.indexOf("RecentReportsPanel") != -1) {
                    $(selector).find('*[data-toggle="dropdown"]').addClass("HideCog");
                }
            }

            // Rebind the binding, settings button, and close button to the new panel.
            rebindControls(self.baseUrl, self.dashboardHelper, self.dashboardService);
            savePanelLocations(self.dashboardService);

            //needs to reload so that panel settings are refreshed
            location.reload();
        });
    }

    // Rebind controls for a single panel (drag, change settings, close).
    function rebindControls(baseUrl, dashboardHelper, dashboardService) {
        // Bind anytime you drag a lobi panel, it saves the panel positions.
        bindLobiDrag(dashboardService);

        // Anytime the gear is clicked, the settings dialogue appears.
        bindCogs();

        // Anytime the panel settings are saved.
        bindSavePanelSettings(baseUrl, dashboardHelper, dashboardService);

        // Anytime a close button is clicked.
        bindCloseClicked(dashboardService);

        bindLossPreventionClick();

        $('.add-options input:checkbox').removeAttr('checked');
    }

    // Save any settings that are changed when the user chooses to do so.
    function bindSavePanelSettings(baseUrl, dashboardHelper, dashboardService) {
        debug("bindSavePanelSettings");


        // If they chose to save their panel settings
        $("#SavePanelSettingsButton").click(function () {

            console.debug('Enter Saving panel settings');

            //don't do anything if validation fails
            if (!$("#settingsForm").valid()) {
                return;
            }

            //Save settings in settingsModal          
            var token = $('input[name="__RequestVerificationToken"]').val();
            var $settingsForm = $("#settingsForm");
            var dataToPost = $settingsForm.serialize();

            $.ajax({
                url: baseUrl + "SaveSettings",
                type: "post",
                data: dataToPost,
                headers: {
                    "__RequestVerificationToken": token
                },
                success: function (result) {
                    // console.log("save settings complete");
                    var locationId = $("#locationidselected").val();
                    var locationLabel = $("#locationlabelselected").val();
                    $("#search").val('');

                    var selector = '#' + panelId;
                    console.debug("Setting " + selector + " to value " + locationId)
                    $(selector).attr("data-locationid", locationId);
                    $(selector).attr("data-locationname", locationLabel);

                    // Hack for now to show the name has in fact updated.
                    $(selector).find("h4").html($(selector).attr("data-nexteptitle") + " " + $(selector).attr("data-locationname"));

                    // Rebind the panels so the URL refreshes with the new location.
                    bindLobiPanels(baseUrl);

                    // Refresh the panel.
                    $(selector).lobiPanel("load");

                    // Trigger a save so the new location persists for the panel.
                    savePanelLocations(dashboardService);

                    $('#settingsModal').modal("hide");

                    //refreshAllPanels();

                },
                error: function () { console.log('Error', arguments); }
            });

        });

        $("#SetDefaultLocation").click(function () {
            var selector = '#' + panelId;
            console.debug('Enter Removing panel settings');

            $(selector).find("h4").html($(selector).attr("data-nexteptitle"));
            $(selector).removeAttr("data-locationid");
            $(selector).attr("data-locationname", "");
            bindLobiPanels(baseUrl);
            $(selector).lobiPanel("load");
            savePanelLocations(dashboardService);
        });
    }

    // Save the column and position of each panel
    function savePanelLocations(dashboardService) {
        debug("savePanelLocations");

        var panelArray = [];

        var index = 0;
        var locationid = "";
        var locationname = "";
        var type = "";
        var name = "";
        var title = "";

        debug('left column');

        var panelsLeft = $('#lobipanel-multiple').find('#dashboard-column-left').find('.panel').each(function () {
            panel = this;
            panelid = panel.getAttribute("data-panelid");
            locationid = panel.getAttribute("data-locationid");
            locationname = panel.getAttribute("data-locationname");
            //index = panel.getAttribute("data-index");
            type = panel.getAttribute("data-nexteptype");
            name = panel.getAttribute("data-nextepname");
            title = panel.getAttribute("data-nexteptitle");
            panelArray.push(
                {
                    "id": panelid,
                    "type": type,
                    "name": name,
                    "title": title,
                    "column": 0,
                    "position": index,
                    "locationid": locationid,
                    "locationname": locationname
                });
            index++;
        });

        debug('right column');
        index = 0;
        var panelsRight = $('#lobipanel-multiple').find('#dashboard-column-right').find('.panel').each(function () {
            panel = this;
            panelid = panel.getAttribute("data-panelid");
            locationid = panel.getAttribute("data-locationid");
            locationname = panel.getAttribute("data-locationname");
            type = panel.getAttribute("data-nexteptype");
            name = panel.getAttribute("data-nextepname");
            title = panel.getAttribute("data-nexteptitle");
            panelArray.push(
                {
                    "id": panelid,
                    "type": type,
                    "name": name,
                    "title": title,
                    "column": 1,
                    "position": index,
                    "locationid": locationid,
                    "locationname": locationname
                });
            index++;
        });

        var data = {
            "layout": panelArray,
            "refresh": $("#cbxAutoRefresh").prop("checked")
        };

        debug(data);

        // Use the service to do the AJAX call
        dashboardService.savePanelPositions(data);
    }


    // If they drag a lobi panel
    function bindLobiDrag(dashboardService) {
        var self = this;
        self.dashboardService = dashboardService;

        debug("bindLobiDrag");
        // Bind drag behavior
        $('#lobipanel-multiple').find('.panel').off('dragged.lobiPanel');
        $('#lobipanel-multiple').find('.panel').on('dragged.lobiPanel', function (ev, lobiPanel, result, status, xhr) {
            savePanelLocations(self.dashboardService);
            return false;
        });
    }

    // If they click the settings icon, show the settings modal dialog.
    function bindCogs() {
        $(".lobipanel .glyphicon-cog").unbind('click');
        $("#customSettings").hide();
        $(".lobipanel .glyphicon-cog").click(function () {
            var panelTitle = $(this).closest('.lobipanel').attr('data-nexteptitle');
            $('#modal-settings-title').html('Settings for ' + panelTitle);
            $('#cbxAutoRefresh').attr('checked', false);
            startAsyncPanels();
            panelId = $(this).parents(".lobipanel").attr("id");

            var panelGuid = $(this).parents(".lobipanel").attr("data-panelid");
            //show any custom panel settings
            var settingId = "#setting-" + panelGuid;
            var $setting = $(settingId);
            if ($setting.length > 0) {
                $setting.show();
            }
                    
            $("#search").val('');
            $("#locationidselected").val('');
            $("#locationlabelselected").val('');

            //If panel has a locationId associated with it, re-populate the dialog's dropdown with the location
            if ($(this).parents(".lobipanel").attr("data-locationid")) {

                var locationId = $(this).parents(".lobipanel").attr("data-locationid");
                //console.log("LocationId: " + locationId);            
                var map = {};
                var data = JSON.parse($("#locationdropdownjson").val());
                $.each(data, function (i, obj) {
                    map[obj.LocationId] = obj;
                });
                
                if (map[locationId].LocationLabel != null) {
                    //console.log("Location Label for " + locationId + " is " + map[locationId].LocationLabel);
                    $("#search").val(map[locationId].LocationLabel);
                    $("#locationidselected").val(locationId);
                    $("#locationlabelselected").val(map[locationId].LocationLabel);

                } else {
                    console.log("Location ID "+locationId + " has NO associated label");
                }

            } 

            $("#openSettingsModal").click();
            //$("#settingsModal").modal("show");

        });
    }

    //enable validation on the settings form
    $('#settingsModal').on('shown.bs.modal', function () {
        jQuery.validator.unobtrusive.parse($(this));
    });

    //hide any custom settings on close
    $('#settingsModal').on('hide.bs.modal', function () {
        if ($("#settingsForm").valid()) {
            $(".customSetting").hide();
        }
    });

    $('#settingsForm').submit(function (e) {
        e.preventDefault();
    });


    // If they click the add panel button, show the add modal dialog.
    function bindAddPanelButton() {
        $("#AddPanel").unbind('click');
        $("#AddPanel").click(function () {
            $("#openAddModal").click();
        });
    }


    function bindLossPreventionClick() {
        var elements = $(".LossPreventionLink");
        if (elements.length > 0) {
            elements.unbind('click');
            $(document).on("click", ".LossPreventionLink", function () {
                var locationId = $(this).attr('data-locationid');
                ShowLossPreventionReport(locationId);
            });
        }
    }

    // When they type in the dropdown for locations, make it a type ahead
    function bindTypeahead() {
        $('#search').typeahead({
            minLength: 0,
            limit: 10,
            source: function (query, process) {
                states = [];
                map = {};

                // It pulls the list from a hidden input that has been prepopulated with the values.
                var data = JSON.parse($("#locationdropdownjson").val());

                $.each(data, function (i, obj) {
                    map[obj.LocationLabel] = obj;
                    states.push(obj.LocationLabel);
                });

                process(states);
            },
            updater: function (item) {
                selectedState = map[item].LocationId;
                $("#locationidselected").val(selectedState);
                $("#locationlabelselected").val(item);
                return item;
            },
            matcher: function (item) {
                if (item.toLowerCase().indexOf(this.query.trim().toLowerCase()) != -1) {
                    return true;
                }

            },
            sorter: function (items) {
                return items.sort();
            },
            highlighter: function (item) {
                var regex = new RegExp('(' + this.query + ')', 'gi');
                return item.replace(regex, "<strong>$1</strong>");
            }
        });
        //$( '#search' ).data( 'typeahead' ).options.minLength = 0;
        //$( "#search" ).on('focus', function () { $( "#question" ).trigger( "keyup" ); } );
    }

    // Main entry point of the JavaScript for the dashboard.
    function main() {
        var baseUrl = "../../Dashboard/DashBoard/";

        // Bind the lobi panels.
        console.debug("main method", "Calling bind lobi panels");
        bindLobiPanels(baseUrl);

        // Create the dashboard manager.
        var dashboard = new Dashboard();
        var dashboardUI = new DashboardUI("dashboard-column-left", dashboard);
        var panelFactory = new PanelFactory();
        var dashboardService = new DashboardService(baseUrl, "SavePanelPositions");
        var dashboardHelper = new DashboardHelper(dashboard, dashboardUI, panelFactory);

        // Anytime the add panel button is clicked.
        bindAddPanelButton();

        // Bind the control buttons
        console.debug("main method", "Bind the control panels");
        bindControlButtons(baseUrl, dashboardHelper, dashboardService);

        // Bind the type ahead for locations
        bindTypeahead();
    }


    function startAsyncPanels() {
        var duration = 60000;
        if ($('#cbxAutoRefresh').is(':checked')) {
            $("#loadingProgressBar").html('');
            $('a[data-func="reload"]').each(function () {
                var link = this;
                link.click();

            });

            startLoadingProgress(duration)
            setTimeout(startAsyncPanels, duration);
        }
        else {
            $("#loadingProgressBar").html('');
        }
    }

    function refreshAllPanels() {
        $("#loadingProgressBar").html('');
        $('a[data-func="reload"]').each(function () {
            var link = this;
            link.click();

        });
    }

    $('#cbxAutoRefresh').change(function () {
        startAsyncPanels();
        savePanelLocations(dashboardService);
    });

    function startLoadingProgress(time) {
        $("#loadingProgressBar").html('<div style="height:1px; width:0; margin:0; padding:0; background-color:lightgray;" id="progress"></div>');
        $("#progress").animate({ width: "100%" }, time);
    }

    if ($('#cbxAutoRefresh').is(':checked')) {
        startAsyncPanels();
    }

    $('#cbxAutoRefresh').change(function () {
        if (this.checked) {
            startAsyncPanels();
        }
        else {
            $("#loadingProgressBar").html('');
        }
    });

    // Actually kick everything off.
    console.debug("document.ready", "Calling main");
    main();
});

function ShowReport(reportName) {
    var data = {
        "reportName": reportName
    };
    console.log("Show Report");
    $.ajax({
        type: "POST",
        url: "../../Dashboard/Dashboard/ShowReport",
        data: JSON.stringify(data),
        contentType: "application/json",
        dataType: "json", // datatype of the response
        success: function (result) {
            console.log('Success', arguments);
            if (result.message == "success") {
                location = result.reportsLocation;
            }
        },
        error: function () { console.error('Error', arguments); }
    });
}

function ShowLossPreventionReport(locationId) {
    var data = {
        "reportName": "Loss Prevention",
        "locationId": locationId
    };
    console.log("Show Report");
    $.ajax({
        type: "POST",
        url: "../../Dashboard/Dashboard/ShowLossPreventionReport",
        data: JSON.stringify(data),
        contentType: "application/json",
        dataType: "json", // datatype of the response
        success: function (result) {
            console.log('Success', arguments);
            if (result.message == "success") {
                location = result.reportsLocation;
            }
        },
        error: function () { console.error('Error', arguments); }
    });
}