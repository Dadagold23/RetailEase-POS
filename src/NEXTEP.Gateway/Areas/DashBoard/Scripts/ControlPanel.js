function resizeIframe(obj) {
    window.setTimeout(function() {
        var height = obj.contentWindow.document.body.scrollHeight * 1.01;
        $('#deviceIframe').height(height);
    }, 100); // fix for this trying to resize too quickly in Firefox, and resizing to just 10 pixels tall... So the user just sees a spinner, rather than the content over the spinner.

}

// This is called by certain iframes to close this dialog.
function closeModal() {
    console.debug("Closing deviceControlModal");
    $('#deviceControlModal').modal('hide');
};

function buildControlPanel( container )
{
    function getBaseUrl() {
        var fullPath = window.location.pathname;
        var partialPath = fullPath.substring(0, fullPath.lastIndexOf('/')); //url.substring(0, url.lastIndexOf('/'))
        var result = partialPath.replace("/Web/WebDashboard", "/DashBoard/ControlPanel/");
        return result;
    }
    var baseUrl = ".." + getBaseUrl();
    console.debug(baseUrl);
    var locationId = "";
    var deviceId = "";
    $(document).ready(function () {
        resetToggleButtons(container);
        $('[data-toggle="tooltip"]').tooltip();

        //make sure all the panels have loaded before enabling control panel
        var controlPanels = [];
        var numberOfLobiPanels = $(".lobipanel").map(function () { return $(this).data("nexteptype"); }).length;
        var panelsLoaded = 0;
        $(".lobipanel").on("loaded.lobiPanel", function (ev, lobiPanel) {

            //only do this on initial load of all the panels
            if (window.hasOwnProperty("allPanelsLoaded") && window.allPanelsLoaded === true) return;

            panelsLoaded++;
            if ($(this).data("nextepname").toLowerCase() === "controlpanel") {
                controlPanels.push(lobiPanel);
                lobiPanel.startLoading();
            }
            if (panelsLoaded === numberOfLobiPanels && controlPanels.length > 0) {
                controlPanels.forEach(function (lobiPanel) { lobiPanel.stopLoading() });
            }
        });
        window.allPanelsLoaded = true;
    });

    function resetToggleButtons() {
        $(container).find('#toggleMasterEvent').bootstrapToggle();
        $( container ).find('#toggleAlcoholEvent' ).bootstrapToggle();
        var deviceCount = $(container).next('#deviceCount').val();
        for (var i = 0; i < deviceCount; i++) {
            var $elements = $(container).find('#toggle-' + i);
            if ($elements.length > 0) {
                if ($elements.bootstrapToggle) {
                    $(container).find('#toggle-' + i).bootstrapToggle();
                } else {
                    console.error("error: Missing bootstrapToggle method!");
                }
            }
        }
    }

    //alcohol toggle selected
    $( function ()
    {
        $( container ).find( '#toggleAlcoholEvent' ).change( function ()
        {
            $( '#cbxAutoRefresh' ).attr( 'checked', false );
            
            locationId = $( this ).closest( "div[data-nexteptitle='Control Panel'" ).attr( "data-locationid" );
            sendAjaxJsonRequest("PUT", deviceStatusSuccess, baseUrl + "AlcoholChange?locationId=" + locationId, null);
            $(container).find('#console-event').html('Toggle: ' + $(this).prop('checked'));
        });

        $('.toggleDeviceEvent').change(function () {
            $('#cbxAutoRefresh').attr('checked', false);
            locationId = $(this).attr('data-devicelocationid');
            var deviceStatusModel = new DeviceStatusModel(this);
            sendAjaxJsonRequest("PUT", deviceStatusSuccess, baseUrl + "deviceStatus?locationId=" + locationId, deviceStatusModel);
            $(container).find('#console-event').html('Toggle: ' + $(this).prop('checked'));
        });
    });

    function deviceStatusSuccess(data) {
        //$( '#ControlPanelBeastieContainer' ).html( data );
        $( container ).html( data );
        resetToggleButtons();
    }

    //device modal
    $( '.deviceBtn' ).unbind( 'click' );
    $( '.deviceBtn' ).click( function ( event )
    {
        $( '#cbxAutoRefresh' ).attr( 'checked', false );
        event.stopPropagation();
        var deviceControlModel = new DeviceControlModel($(container).find('#' + event.currentTarget.id));
        locationId = $( this ).closest( "div[data-nexteptitle='Control Panel'" ).attr( "data-locationid" );
        deviceId = $( this ).attr( "data-device" );
        deviceControlModel.Action = "restart";
        deviceControlModel.Device = deviceId;

        sendAjaxJsonRequest("POST", showDeviceControlModal, baseUrl + "showDeviceControlModal?locationId=" + locationId, deviceControlModel);
    });

    //notes modal
    $( '.device' ).unbind( 'click' );
    $( '.device' ).click( function ( event )
    {
        $( '#cbxAutoRefresh' ).attr( 'checked', false );
        
        event.stopPropagation();
        locationId = $( this ).closest( "div[data-nexteptitle='Control Panel'" ).attr( "data-locationid" );
        var deviceControlModel = new DeviceControlModel($(container).find('#' + event.currentTarget.id));
        //can't do anything without a device
        if (!deviceControlModel.Device) return;
        //Removing this until we can get around to enhancing the code to pull the correct URL and not the one linked to theme. It will now just prompt for a device note. 
        /*  if (deviceControlModel.StatusType === "onlineordering" || deviceControlModel.StatusType === "mobileapp") {
            window.open(deviceControlModel.OnlineOrderUrl, '_blank');
            return;
        }; */
        deviceControlModel.Action = "notes";

        sendAjaxJsonRequest("POST", showDeviceControlModal, baseUrl + "showDeviceControlModal?locationId=" + locationId, deviceControlModel);
    });


    //location notes modal
    $('.locationnotes').unbind('click');
    $('.locationnotes').click(function (event) {
        $('#cbxAutoRefresh').attr('checked', false);

        event.stopPropagation();
        locationId = locationId = $(this).attr('data-locationid');
        var deviceControlModel = new DeviceControlModel($(container).find('#' + event.currentTarget.id));
        deviceControlModel.Action = "locationnotes";

        sendAjaxJsonRequest("POST", showDeviceControlModal, baseUrl + "showDeviceControlModal?locationId=" + locationId, deviceControlModel);
    });

    //location device modal
    $( '.locationBtn' ).unbind( 'click' );
    $( '.locationBtn' ).click( function ( event )
    {
        $( '#cbxAutoRefresh' ).attr( 'checked', false );
        
        event.stopPropagation();
        locationId = $( this ).closest( "div[data-nexteptitle='Control Panel']" ).attr( "data-locationidentifier" );
        deviceId = $( this ).attr( "data-device" );

        var deviceControlModel = new DeviceControlModel($(container).find('#' + event.currentTarget.id));

        deviceControlModel.Action = "location";
        deviceControlModel.Location = locationId;
        deviceControlModel.Device = deviceId;
        sendAjaxJsonRequest("POST", showDeviceControlModal, baseUrl + "showDeviceControlModal?locationId=" + locationId, deviceControlModel);
    });

    function showDeviceControlModal(data) {

        if (!data) return;
        var modal = $( container ).siblings( '.modalContainer' );
        $(modal).html(data);

        //clear modal after it is closed
        $(modal).find("#deviceControlModal").on("hidden.bs.modal", function () {
            //$(container).next('.modal-backdrop').remove();
            $( modal ).find( "#deviceControlModal" ).remove();
        });
        
        // Before showing the modal... it is good to setup the handler.
        $('#deviceControlModal').on('shown.bs.modal', function () {
            $(modal).find('#deviceIframe').load(function () {
                $(this).contents().find('#form1').submit(function () {
                    $(modal).modal('hide');
                    $('#deviceControlModal').modal('hide');
                });
            });
        });

        // Show the modal.
        $(modal).find("#deviceControlModal").modal('show');

    }


    function sendAjaxJsonRequest(httpMethod, callback, url, reqData) {
        var token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax("/dashboard" + (url ? "/" + url : ""), {
            type: httpMethod,
            success: callback,
            headers: {
                "__RequestVerificationToken": token
            },
            data: JSON.stringify(reqData),
            contentType: "application/json"
        });
    }

    function sendAjaxJsonGetRequest(url, reqData, successCallback) {
        $.getJSON(url, reqData, {
            cache: false,
            success: successCallback
        });
    }

    function DeviceStatusModel( deviceStatus )
    {
        var self = this;
        self.Device = $(deviceStatus).data("device");
        self.StatusType = $(deviceStatus).data("statustype");
        self.State = $(deviceStatus).prop('checked');
    }

    function DeviceControlModel($deviceControl) {
        var self = this;
        self.Device = $($deviceControl).data('device');
        self.Location = $($deviceControl).data('location');
        self.StatusType = $($deviceControl).data('statusType');
        self.DeviceStatusColor = $($deviceControl).data('statusColor');
        self.OnlineOrderUrl = $($deviceControl).data('onlineorderurl');
        self.Action = "";
    }
}