function HoursOfOperation() {
    var self = this;

    // Check for a non-empty, non-whitespace string.
    self.isValidString = function (value) {
        var result = true;
        if (!value) {
            result = false;
        }
        if (typeof value === "string") {
            value = value.trim();
            if (value === "") {
                result = false;
            }
        }
        return result;
    };

    // Check a single day for hours of operation.
    self.isValidDay = function (day, dayName, orderStart, orderEnd) {
        var valid = true;
        var message = "Hours of operation is not valid, unable to save for " + dayName + "! ";

        for (var index = 0; index < day.length; index++) {
            var name = day[index].data.name();
            var startString = day[index].data.start();
            var endString = day[index].data.end();
            var pickupstartString = day[index].data.pickupstart();
            var pickupendString = day[index].data.pickupend();

            // Check nothing is empty.
            if (!self.isValidString(name)) {
                valid = false;
                toastr.warning(message + 'Name is required for on row ' + index);
            }
            if (!self.isValidString(startString)) {
                valid = false;
                toastr.warning(message + 'Start cannot be empty on row ' + name);
            }
            if (!self.isValidString(endString)) {
                valid = false;
                toastr.warning(message + 'End cannot be empty on row ' + name);
            }
            if (!self.isValidString(pickupstartString)) {
                valid = false;
                toastr.warning(message + 'Pickup start cannot be empty on row ' + name);
            }
            if (!self.isValidString(pickupendString)) {
                valid = false;
                toastr.warning(message + 'Pickup end cannot be empty on row ' + name);
            }

            // Check the times make sense with respect to one another.
            var startInt = parseInt(startString);
            var endInt = parseInt(endString);
            var pickupstartInt = parseInt(pickupstartString);
            var pickupendInt = parseInt(pickupendString);

            if (endInt < startInt) {
                valid = false;
                toastr.warning(message + 'End cannot be less than start on row ' + name);
            }
            if (pickupendInt < pickupstartInt) {
                valid = false;
                toastr.warning(message + 'Pickup end cannot be less than start on row ' + name);
            }

            // Check the times are between open and close.
            if (startInt < orderStart) {
                valid = false;
                toastr.warning(message + 'Start cannot be less than open on row ' + name);
            }
            if (startInt > orderEnd) {
                valid = false;
                toastr.warning(message + 'End cannot be greater than close on row ' + name);
            }
            if (endInt < orderStart) {
                valid = false;
                toastr.warning(message + 'Start cannot be less than open on row ' + name);
            }
            if (endInt > orderEnd) {
                valid = false;
                toastr.warning(message + 'End cannot be greater than close on row ' + name);
            }
            if (pickupstartInt < parseInt(orderStart)) {
                valid = false;
                toastr.warning(message + 'Start cannot be less than open on row ' + name);
            }
            if (pickupstartInt > parseInt(orderEnd)) {
                valid = false;
                toastr.warning(message + 'End cannot be greater than close on row ' + name);
            }
            if (pickupendInt < parseInt(orderStart)) {
                valid = false;
                toastr.warning(message + 'Start cannot be less than open on row ' + name);
            }
            if (pickupendInt > parseInt(orderEnd)) {
                valid = false;
                toastr.warning(message + 'End cannot be greater than close on row ' + name);
            }
        }
        return valid;
    };

    self.getDayName = function (dayInt) {
        var result = "Sunday";
        switch (dayInt) {
            case 0: result = "Sunday"; break;
            case 1: result = "Monday"; break;
            case 2: result = "Tuesday"; break;
            case 3: result = "Wednesday"; break;
            case 4: result = "Thursday"; break;
            case 5: result = "Friday"; break;
            case 6: result = "Saturday"; break;
        }
        return result;
    };

    // Check all the order times in hours of operation.
    self.checkHoursOfOperation = function (hoursofoperation) {
        var valid = true;
        var LAST_DAY = 6;
        for (var index = 0; index <= LAST_DAY; index++) {
            var day = hoursofoperation["ordertimes" + index]();
            var dayName = self.getDayName(index);
            var orderStart = hoursofoperation["hours" + index + "open"]();
            var orderEnd = hoursofoperation["hours" + index + "close"]();
            valid = self.isValidDay(day, dayName, orderStart, orderEnd);
            if (!valid) {
                break;
            }
        }
        return valid;
    };
}

// Order times
var oOrderTime = function () {
    return {
        index: ko.observable('_new'),
        data: {
            name: ko.observable(''),
            start: ko.observable(''),
            end: ko.observable(''),
            pickupstart: ko.observable(''),
            pickupend: ko.observable('')
        }
    };
};

var addOrderTime = function (day) {
    var ordertimes = "ordertimes" + day;
    ViewModels.hoursofoperation[ordertimes].push(oOrderTime());

    
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();

    refreshOrderTimeBindings(day);
};

var removeOrderTime = function (day, orderTime) {
    // Anytime a time entry is removed, the AnyTime bindings associated with that input must be removed as well.
    removeOrderTimeBindings(day);

    // Remove the item.
    var object = ViewModels.hoursofoperation["ordertimes" + day];
    if (orderTime.index() === '_new') {
        object.remove(orderTime);
    } else {
        object.destroy(orderTime);
    }

    // Add the AnyTime bindings.
    refreshOrderTimeBindings(day);
};

var weekDaysViewModel = {
    availableWeekDays: ko.observableArray([
        new Weekday("Sunday", "0"),
        new Weekday("Monday", "1"),
        new Weekday("Tuesday", "2"),
        new Weekday("Wednesday", "3"),
        new Weekday("Thursday", "4"),
        new Weekday("Friday", "5"),
        new Weekday("Saturday", "6")
    ])
};

// Constructor. Setup a WeekDay object for dropdowns.
function Weekday(optionName, optionValue) {
    var self = this;
    self.optionName = optionName;
    self.optionValue = optionValue;
};

var removeOrderTimeBindings = function (day) {

    var selector = "input.time";
    if (day >= 0) {
        selector = "#ordertimes" + day + " " + selector;
    }

    var orderTimes = $(selector);

    orderTimes.each(function (index, orderTime) {
        var orderTimeObject = $(orderTime);
        var id = orderTimeObject.attr("id");
        AnyTime.noPicker(id);
    });
};

var addPicker = function (elementId) {
    AnyTime.noPicker(elementId);

    var orderTimeObject = $(elementId);

    // Add a time picker if there isn't one already.
    // Use "hastimepicker" as a marker to record which ones have it.
    if (!orderTimeObject.hasClass("hastimepicker")) {
        try {
            AnyTime.picker(elementId, { format: "%H%i" });
        } catch (exception) {
            // This happens if for some reason a picker is already added...
            // This shouldn't happen... but if it does,
            // log the error, but don't stop processing.
            console.log("AnyTime picker already attached.");
            console.error(exception);
        }
    }
    orderTimeObject.addClass("hastimepicker");
};

// This is called for the open/close time bindings.
var refreshOpenTimeBindings = function () {

    // Add the new ones.
    addPicker("hours0open", { format: "%H%i" });
    addPicker("hours1open", { format: "%H%i" });
    addPicker("hours2open", { format: "%H%i" });
    addPicker("hours3open", { format: "%H%i" });
    addPicker("hours4open", { format: "%H%i" });
    addPicker("hours5open", { format: "%H%i" });
    addPicker("hours6open", { format: "%H%i" });

    addPicker("hours0close", { format: "%H%i" });
    addPicker("hours1close", { format: "%H%i" });
    addPicker("hours2close", { format: "%H%i" });
    addPicker("hours3close", { format: "%H%i" });
    addPicker("hours4close", { format: "%H%i" });
    addPicker("hours5close", { format: "%H%i" });
    addPicker("hours6close", { format: "%H%i" });
};

// This is called for the ordering/pickup time bindings.
var refreshOrderTimeBindings = function (day) {

    var selector = "input.time";
    if (day >= 0) {
        selector = "#ordertimes" + day + " " + selector;
    }

    var orderTimes = $(selector);

    orderTimes.each(function (index, orderTime) {
        var orderTimeObject = $(orderTime);
        var id = orderTimeObject.attr("id");
        addPicker(id);
    });

};

// Returns true if the hours of operation pane is valid.
var checkHoursPanelIsValid = function () {
    var hours = new HoursOfOperation();
    var isValid = hours.checkHoursOfOperation(ViewModels.hoursofoperation);
    return isValid;
};