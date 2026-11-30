if ($.connection) {

    // Just incase we add other SignalR hubs later on.
    if ($.connection.importHub) {
        // Declare a proxy to reference the hub.
        var importHub = $.connection.importHub;
        var importTotalSteps = 0;
        var lastStep = 0;
        importHub.client.importProgressInit = function (steps) {
            importTotalSteps = steps;
        };
        importHub.client.importProgressUpdate = function (step, message) {
            if (step !== -1) {
                laststep = step;
            } else if (step > importTotalSteps) {
                step = importTotalSteps;
            }
            
            $("#importSteps").empty();
            if (lastStep !== -1) {
                $("#importSteps").append("Step <b>" + step + "</b> of <b>" + importTotalSteps + "</b>");
            }
            $("#importStatusMessage").empty();
            $("#importStatusMessage").append(message);
        };
    }
}

function btnOKClicked() {
    if ($("#ctl00_cph_ddImportType").val() == "changeposids") {
        $('#popupImportProgress').modal('show');
    } else {
        CheckForMyMenusWait('ImportUtility.aspx', 'Items.aspx'); $('#popupImportProgress').modal('show');
    }
}