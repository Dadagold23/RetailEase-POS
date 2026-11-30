// Helper methods for finding the precise location of an element...
// Takes into account scrollbars.
// These are used if we want to position the window differently than the Telerik
// radgrid default.
function getOffset(elem) {
    if (elem.getBoundingClientRect) {
        return getOffsetRect(elem);
    } else { // old browser
        return getOffsetSum(elem);
    }
}
function getOffsetSum(elem) {
    var top = 0, left = 0;
    while (elem) {
        top = top + parseInt(elem.offsetTop);
        left = left + parseInt(elem.offsetLeft);
        elem = elem.offsetParent;
    }

    return { top: top, left: left }
}
function getOffsetRect(elem) {
    var box = elem.getBoundingClientRect();

    var body = document.body;
    var docElem = document.documentElement;

    var scrollTop = window.pageYOffset || docElem.scrollTop || body.scrollTop;
    var scrollLeft = window.pageXOffset || docElem.scrollLeft || body.scrollLeft;

    var clientTop = docElem.clientTop || body.clientTop || 0;
    var clientLeft = docElem.clientLeft || body.clientLeft || 0;

    var top = box.top + scrollTop - clientTop;
    var left = box.left + scrollLeft - clientLeft;

    // Fix for things off the screen.
    if (!top) {
        top = 0;
    }
    if (!left) {
        left = 0;
    }
    return { top: Math.round(top), left: Math.round(left) }
}

function TriggerLocationDialogue(element) {
    $(element).find("[onclick^=ShowLocationDialogue]").trigger("click");
    $(element).find("[onclick^=HTTP]").trigger("click");
}
function TriggerDeviceDialogue(element) {
    $(element).find("[onclick^=ShowLocationDeviceDialogue]").trigger("click");
    $(element).find("[onclick^=HTTP]").trigger("click");
}

// After all the elements are loaded on the page ...
$(document).ready(function () {

    // Bind the click handlers. This kind of click binding is used because it works
    // even if the page changes, which the mynextep dashboard does often with auto-refresh
    // and changing to all locations.

    $('body').on('click', 'table.dgDevices tr td.controlPanel_locationGroup', function () {
        console.debug("received click at the location level");
        TriggerLocationDialogue(this);
    });

    $('body').on('click', 'table.dgDevices tr td.controlPanel_location1', function () {
        console.debug("received click at the device level");
        TriggerDeviceDialogue(this);
    });

});

// Show a dialogue for entering notes at the location level.
function ShowLocationDialogue(element, evt, locationID) {
    if (!locationID) {
        return;
    }

    // Stop propogation of the event since this method is handling the event,
    // and we don't want the event to be executed by any other methods.
    evt.stopPropagation();

    // Stop the timer. It'll be started again when they close the popup.
    StopTimer();

    // Close all current radgrid windows.
    var oManager = GetRadWindowManager();
    oManager.closeAll();

    // Set which URL to load and open the window right over the performance metrics div as requested.
    var performanceDiv = document.getElementById('performanceMetricsDiv');
    var rectObject = getOffset(performanceDiv);
    var p = {};
    p.url = "LocationDialogue.aspx?locationid=" + locationID;
    p.windowName = "LocationDialogue";
    p.width = performanceDiv.offsetWidth;
    p.height = performanceDiv.offsetHeight;
    p.positionX = rectObject.left;
    p.positionY = rectObject.top;
    var oWnd = window.radopen(p.url, null, p.width, p.height, p.positionX, p.positionY);

    // Set the window to show. It won't show exactly at this moment, but when the JavaScript event queue
    // is ready it will show it.
    oWnd.show();

    //// Set the window title.
    if (locationID && locationID.toUpperCase()) {
        oWnd.set_title(locationID.toUpperCase());
    }

    // Set the icon.
    oWnd.set_iconUrl("../../Images/notification-small.png");

    // Set the method to call on close. This will start the timer again as well.
    oWnd.add_close(OnClientClose);
}

// Show a dialogue for entering notes for the location device.
function ShowLocationDeviceDialogue(element, evt, locationID, deviceID, statusType) {
    if (!locationID) {
        return;
    }
    if (!deviceID) {
        return;
    }
    // Stop propogation of the event since this method is handling the event,
    // and we don't want the event to be executed by any other methods.
    evt.stopPropagation();

    // Stop the timer. It'll be started again when they close the popup.
    StopTimer();

    // Close all current radgrid windows.
    var oManager = GetRadWindowManager();
    oManager.closeAll();

    // Set which URL to load and open the window right over the performance metrics div as requested.
    var performanceElement = document.getElementById('performanceMetricsDiv');
    var rectObject = getOffset(performanceElement);
    var p = {};
    p.url = "LocationDeviceDialogue.aspx?locationid=" + locationID + "&device=" + deviceID + "&statusType=" + statusType;
    p.windowName = "LocationDeviceDialogue";
    p.width = performanceElement.offsetWidth;
    p.height = performanceElement.offsetHeight;
    p.positionX = rectObject.left;
    p.positionY = rectObject.top;
    var oWnd = window.radopen(p.url, null, p.width, p.height, p.positionX, p.positionY);

    // Set the window to show. It won't show exactly at this moment, but when the JavaScript event queue
    // is ready it will show it.
    oWnd.show();

    // Set the window title.
    if (deviceID && deviceID.toUpperCase()) {
        oWnd.set_title(deviceID.toUpperCase());
    }

    // Set the icon.
    oWnd.set_iconUrl("../../Images/notification-small.png"); // this has a known bug for Telerik... So this is the workaround.

    // Set the method to call on close. This will start the timer again as well.
    oWnd.add_close(OnClientClose);
}