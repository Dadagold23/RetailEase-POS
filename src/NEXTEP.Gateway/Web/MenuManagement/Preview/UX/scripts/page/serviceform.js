// set masks 
console.log("service form - set masks");
if ($("#phone") !== null) {
    $("#phone").mask('(999) 999-9999');
}

//Add Databinding to add in fee's and update totals for delivery customers.

console.debug("UPDATE TOTALS");
if (!ko.bindingHandlers.hasOwnProperty("updateTotals")) {
    ko.bindingHandlers.updateTotals = {
        init: function (element, valueAccessor, allBindingsAccessor, viewModel, bindingContext) {
            _lastServiceType = ko.utils.unwrapObservable(valueAccessor());
        },
        update: function (element, valueAccessor) {
            var value = ko.utils.unwrapObservable(valueAccessor());  //unwrap to get subscription
            if (value !== _lastServiceType) {
                _lastServiceType = value;
                _iorderfast.ordering.updateService(value, function (timesUpdate) {
                    if (timesUpdate) {
                        _iorderfast.checkoutService.loadAvailableDates();
                    }
                });
            }
        }
    };
}

// set payment form validation
console.debug("Service Form: " + _iorderfast.checkoutService.serviceForm);
if (_iorderfast.checkoutService.serviceForm === null)
{
    _iorderfast.checkoutService.serviceForm = $("#checkout-service-form");
}

//Look for update totals binding. If it does not exsist. Add the Div with it. 
if ($('[data-bind="updateTotals: serviceType"]').length === 0)
{
    $("#checkout-service-form").append('<div data-bind="updateTotals: serviceType"></div>');    
}

//Rebinds to account for the Div if added. It also handles a situation where the div was added to a customer but the ko-bindings.js was not done correctly.
_iorderfast.checkoutService.ResetKOBindings();

_iorderfast.checkoutService.serviceForm.validate({
    rules: {
        email: {
            required: true,
            email: true
        }
    },
    messages: {
        firstName: "Enter your first name",
        lastName: "Enter your last name",
        email: {
            required: "Please enter a valid email address",
            minlength: "Please enter a valid email address"
        }
    },
    highlight: function (element) {
        $(element).closest('.form-group').addClass('has-error');
    },
    unhighlight: function (element) {
        $(element).closest('.form-group').removeClass('has-error');
    },
    errorElement: 'span',
    errorClass: 'help-block',
    errorPlacement: function (error, element) {
        if (element.parent('.input-group').length) {
            error.attr("data-inputgroup", "true");
            error.insertAfter(element.parent());
        } else {
            error.attr("data-inputgroup", "false");
            error.insertAfter(element);
        }
    }
});

// used for debugging in Chrome
//# sourceURL=serviceForm.js