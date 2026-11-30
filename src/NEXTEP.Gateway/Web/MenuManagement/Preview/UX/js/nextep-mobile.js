// Copyright 2014-2015 NEXTEP SYSTEMS, Inc. All rights reserved.
// This code is property of NEXTEP SYSTEMS and cannot be duplicated
if (typeof jQuery === "undefined") { throw new Error("NEXTEP Mobile requires jQuery"); }

var _isWebKitMobileApp = false;
var _pullFilesLocally = false;

/** @namespace */
var _iorderfast = {
    "authToken": '',
    "isMobileApp": false,
    "robotDelivery": false,
    "robotDeliverOrderType": -1,
    "orderTypeWasChosenByMenuPath": false,
    "assets": {
        "buttons": {},
        "soundManager": {
            "playButtonHit": function () {

            }
        }
    }
};

/** @namespace */
var _nex = {
    context: typeof isReactNativeApp !== 'undefined' && isReactNativeApp ? "mobileApp" : "mobileWeb",
    // Reference to _iorderfast objects where they aren't converted yet.
    get assets() {
        return _iorderfast.assets;
    },
    commands: {},
    get ordering() {
        // Make up a mock track client for now
        if (!_iorderfast.ordering.hasOwnProperty('trackClick')) {
            _iorderfast.ordering.trackClick = function () {

            };
        }
        return _iorderfast.ordering;
    },
    orderManager: {
        // Any references to current order use the order object on _iorderfast.ordering.order
        get currentOrder() {
            return _iorderfast.ordering.order;
        }
    },
    utility: {
        buttonTracking: {
            track: function () {
                // We don't have button tracking yet for NEXTEP Mobile.
                // For now, at least, just write some debugging information to help troubleshooting issues.
                console.debug("Track click", arguments);
            }
        }
    }
};

$(document).ready(function () {
    if (!_nex.labelManager) {
        loadInitialSetup();
    }
});

function loadInitialSetup() {
    _nex.log.initializeLogger();

    if (inPreviewer()) {
        var event = new CustomEvent('MobileAppLocationData', { detail: 'getMobileAppLocation' });
        window.parent.document.dispatchEvent(event);

        var mobileAppLocation = _iorderfast.mobileAppLocation[0];
        _iorderfast.loc.id = mobileAppLocation.LocationId;
        _iorderfast.authToken = {
            code: mobileAppLocation.AccessCode, debug: "true", uri: mobileAppLocation.ServiceUri
        };
        _iorderfast.mobileAppThemeId = mobileAppLocation.ThemeId;
        _iorderfast.mobileAppBaseThemeFolder = mobileAppLocation.BaseThemeFolder;
        _iorderfast.mobileAppRootBaseThemeFolderUri = mobileAppLocation.ThemeMediaPath + 'MobileThemes/' + _iorderfast.mobileAppBaseThemeFolder + '/';
    }

    if (typeof Nextep !== 'undefined' || _nex.context === 'mobileApp') {
        _iorderfast.isMobileApp = true;
    }


    if (_iorderfast.isMobileApp === false || _nex.context === 'mobileApp') {
        _iorderfast.assets.theme = new Theme();

        // initialize the previous orders phase
        _iorderfast.previousOrders = new PreviousOrders();

        _iorderfast.ordering = new OrderingMobile(
            {
                "theme": _iorderfast.assets.theme,
                "orderManager": _nex.orderManager
            }
        );

        _iorderfast.data.init(_iorderfast.statesloaded);
    }
    else {
        if (window.webkitRequestFileSystem) {
            _isWebKitMobileApp = true;
        }

        _iorderfast.assets.theme = new Theme();

        // initialize the previous orders phase
        _iorderfast.previousOrders = new PreviousOrders();

    }
   
    // These will be used to help with accessibility on the pages.
    _nex.labelManager = new LabelManager();
    _nex.tabManager = new TabManager();
    _nex.domFocus = new DomFocus();
    _nex.keyHandler = new KeyHandler();
    _nex.keyHandler.initialize();
    _nex.mviFormValidation = new MVIFormValidation();
    _nex.mviReader = new MVIReader();
    _nex.mviReader.addSemanticRoles();
}

_iorderfast.statesloaded = function () {
    if (_iorderfast.nav.pages === null) {
        _iorderfast.nav.init(function (success) {
            if (success) {

                // check the status of the location 
                if (_iorderfast.loc.id !== '') {
                    // set the location id as a class name of the body element
                    $('body').addClass(_iorderfast.loc.id.toUpperCase());
                    $('body').addClass("mobile_" + _iorderfast.loc.id.toUpperCase());
                    // request the status of the location
                    _iorderfast.loc.checkLocationStatus(function () {
                        if (_iorderfast.loc.status === "0") {
                            if (!inPreviewer()) {
                                _iorderfast.loadInitialContent();
                            } else {
                                _iorderfast.loginForPreviewer();
                            }
                        }
                        else {
                            $('#content').empty();
                            $('#content').append(_iorderfast.nav.formatError("", _iorderfast.loc.statusMessage));
                        }
                    });
                }
                else {
                    // redirect to the customer site if available
                    // TODO : When built as an app and no location id exists
                    // load the location selection page
                    if ((_iorderfast.nav.pages.customersite !== undefined) &&
                        (_iorderfast.nav.pages.customersite !== "")) {
                        window.location.replace(_iorderfast.nav.pages.customersite);
                    }
                    else {
                        nav.loadContent("error", function (success) {
                            if (!success) {
                                // unable to redirect or load error page
                                $('#content').empty();
                                $('#content').append(nav.formatError('Initialization Error', 'No store information passed and no customer website'));
                            }
                        });
                    }
                }
            }
            else {
                $('#content').empty();
                $('#content').append(nav.formatError('Initialization Error', 'Data required to load site is not available'));
            }
        });
    }
};

_iorderfast.loadInitialContent = function () {
    
    _iorderfast.nav.loadContent(_iorderfast.nav.initialpage, function (success) {
        _iorderfast.nav.loadHeader();
        _iorderfast.nav.loadFooter();
    });
};

_iorderfast.loginForPreviewer = function () {
    _iorderfast.customer.login(function () {
        _iorderfast.assets.theme.load(function () {
            _iorderfast.ordering.start();

            var event = new CustomEvent('MobileAppLocationData', { detail: 'removeLoader' });
            window.parent.document.dispatchEvent(event);

            var http = new XMLHttpRequest();
            var coreMobileLink;
            http.open('HEAD', _iorderfast.mobileAppRootBaseThemeFolderUri + 'MobileApp.css', false);
            http.send();
            if (http.status === 200) {
                coreMobileLink = $("<link />", {
                    rel: "stylesheet",
                    type: "text/css",
                    href: _iorderfast.mobileAppRootBaseThemeFolderUri + 'MobileApp.css'
                });
            } else {
                coreMobileLink = $("<link />", {
                    rel: "stylesheet",
                    type: "text/css",
                    href: _iorderfast.assets.theme.mediaRootUri + 'themes/' + _iorderfast.assets.theme.id + '/media/html/css/kiosk.css'
                });
            }
            $('head').append(coreMobileLink);

            var themeMobileAppLink = $("<link />", {
                rel: "stylesheet",
                type: "text/css",
                href: _iorderfast.assets.theme.mediaRootUri + 'themes/' + _iorderfast.assets.theme.id + '/media/html/css/MobileApp.css'
            });
            $('head').append(themeMobileAppLink);

            var baseOverrideMobileLink = $("<link />", {
                rel: "stylesheet",
                type: "text/css",
                href: _iorderfast.mobileAppRootBaseThemeFolderUri + 'cssoverrides/MobileAppOverride_' + _iorderfast.loc.id.toUpperCase() + '.css'
            });
            $('head').append(baseOverrideMobileLink);

            var overrideMobileLink = $("<link />", {
                rel: "stylesheet",
                type: "text/css",
                href: _iorderfast.assets.theme.mediaRootUri + 'themes/' + _iorderfast.assets.theme.id + '/media/html/css/override/MobileAppOverride_' + _iorderfast.loc.id.toUpperCase() + '.css'
            });
            $('head').append(overrideMobileLink);

            $('body').addClass("MobileApp");
            $('body').addClass("MobileApp_" + _iorderfast.loc.id.toUpperCase());
        });
    });
};
/*
 * checkout-service.js
 */
_iorderfast.noOrderTypesHavePickUpTimes = false;
var checkoutService = function () {
    var self = this;

    self.alternateFulfillmentTimes = null;

    self.serviceTypes = ko.observableArray();
    self.serviceTypesVisible = ko.observable(false);
    self.serviceType = ko.observable("");
    self.openpickuptimeupfront = ko.observable(false);
    self.fulfillmentDates = ko.observableArray();
    self.fulfillmentDate = ko.observable("");
    self.fulfillmentTimes = ko.observableArray();
    self.fulfillmentTime = ko.observable("");
    self.selectedDate = ko.computed({
        read: function () {
            return self.fulfillmentDate();
        },
        write: function (value) {
            if (value !== undefined) {
                self.fulfillmentDate(value);
                self.fulfillmentTime("");
                self.fulfillmentTimes.removeAll();

                // populate fulfillments time based on the selected date
                var availableTimes = _iorderfast.assets.theme.times;
                for (var i = 0; i < availableTimes.length; i++) {
                    if (availableTimes[i].date === self.fulfillmentDate()) {
                        var displayText = (availableTimes[i].isasap.toLowerCase() === "true") ? "ASAP" : availableTimes[i].time;
                        self.fulfillmentTimes.push({ display: displayText, value: availableTimes[i].time });
                    }
                }
            } else {
                self.fulfillmentDate("");
                self.fulfillmentTime("");
                self.fulfillmentTimes.removeAll();
            }
        },
        owner: this
    });

    self.selectedTime = ko.computed({
        read: function () {
            return self.fulfillmentTime();
        },
        write: function (value) {
            if (value !== undefined) {
                self.fulfillmentTime(value);
            }
        },
        owner: this
    });

    self.updateTotals = false;
    self.serviceForm = null;
    self.serviceModel = {};
    self.unload = function () { }; // to be used by javascript for a specific page

    // methods
    self.start = function () {
        if (_nex.context === 'mobileApp') {
            if (!inPreviewer()) {
                window.ReactNativeWebView.postMessage(JSON.stringify({ command: "HIDE_HAMBURGER_BUTTON" }));
                window.ReactNativeWebView.postMessage(JSON.stringify({ command: "WEBVIEW_LOADED" }));
            } else {
                _iorderfast.ordering.resetOrder(function () {
                    _iorderfast.ordering.start();
                });
            }
        }

        // hide mobile app scan button if applicable after order review
        if (_iorderfast.DTOScanTemplate) {
            _iorderfast.DTOScanTemplate.UpdateScanItemsPopupVisibility(false);
        }


        if (_iorderfast.assets.phaseManager.currentPhase !== "checkout-tender") {
            // reset the tenders on the stack
            _iorderfast.checkoutTender.reset();
            self.updateTotals = true;

            self.loadPhase();

        } else {

            self.updateTotals = false;
            self.loadPhase();
        }
    };

    self.loadPhase = function () {
        _iorderfast.assets.phaseManager.phaseLoaded = self.phaseLoaded;
        _iorderfast.assets.phaseManager.changePhase("checkout-service");
        _iorderfast.assets.phaseManager.phaseUnloaded = self.phaseUnloaded;
    };

    self.reset = function () {
        self.fulfillmentDate("");
        self.fulfillmentTime("");
        self.serviceTypes.removeAll();
        self.serviceType("");
        _iorderfast.customer.specialInstructions("");
    };

    self.loadAvailableDates = function () {
        //  available fulfillment date/times
        self.fulfillmentDates.removeAll();
        if (_iorderfast.assets.theme.times && _iorderfast.assets.theme.times.length > 0) {
            var lastDate = "";
            for (var i = 0; i < _iorderfast.assets.theme.times.length; i++) {
                if (_iorderfast.assets.theme.times[i].date !== lastDate) {
                    lastDate = _iorderfast.assets.theme.times[i].date;
                    self.fulfillmentDates.push(lastDate);
                }
            }
        }
    };

    self.setFirstAvailable = function () {
        var availableTimes = _iorderfast.assets.theme.times;
        if (_iorderfast.assets.theme.times && availableTimes && availableTimes[0].date) {
            self.fulfillmentDate(availableTimes[0].date);
            self.fulfillmentTime(availableTimes[0].time);
        }
    };

    self.updateBinding = function () {
        ko.unapplyBindings(self.serviceForm, true);
        ko.applyBindings(self.serviceModel, document.getElementById('checkout-service-form'));
    };

    self.phaseLoaded = function () {

        // load service types
        var filtertimeslots = (_iorderfast.assets.theme.system.hasOwnProperty('filtertimeslots') &&
            (_iorderfast.assets.theme.system.filtertimeslots.toLowerCase() === 'true'));

        // If mobile app, always show pick up times up front
        self.openpickuptimeupfront(
            (_iorderfast.assets.theme.system.hasOwnProperty('openpickuptimeupfront') &&
                _iorderfast.assets.theme.system.openpickuptimeupfront.toLowerCase() === 'true') || _nex.context === 'mobileApp');

        if (_iorderfast.robotDelivery === true) {
            filtertimeslots = true;
        }

        if ((!filtertimeslots || !self.openpickuptimeupfront()) && _nex.context !== 'mobileApp') {
            self.loadServiceTypes(filtertimeslots, true, function () {

                if (filtertimeslots) {
                    self.loadAvailableDates();

                    if (_iorderfast.checkoutService.fulfillmentDates().length === 0 || (_iorderfast.noOrderTypesHavePickUpTimes && filtertimeslots)) {
                        self.showNoAvailablePickupTimes();
                    } else {
                        self.setFirstAvailable();
                    }
                }
            });

        }
        else {
            _iorderfast.ordering.updateService(self.serviceType());
        }

        self.loadCheckoutService();
    };

    self.loadCheckoutService = function () {
        if (_nex.context !== 'mobileApp') {
            self.loadAvailableDates();
        }

        // if visibilty has been set for this revenue center, pull the specific setting and hide if it's marked to be hidden. we want to default to visible, and system.xsl also reflects this.
        if (_iorderfast.assets.theme.system.hasOwnProperty('oovisibilityspecialinstructions') &&
            (_iorderfast.assets.theme.system.oovisibilityspecialinstructions.toLowerCase() === 'false')) {
            $('#specialInstructions').hide();
        }
        if (_iorderfast.assets.theme.system.hasOwnProperty('oovisibilityaddress1') &&
            (_iorderfast.assets.theme.system.oovisibilityaddress1.toLowerCase() === 'false')) {
            $('#address1').hide();
        }
        if (_iorderfast.assets.theme.system.hasOwnProperty('oovisibilityaddress2') &&
            (_iorderfast.assets.theme.system.oovisibilityaddress2.toLowerCase() === 'false')) {
            $('#address2').hide();
        }
        if (_iorderfast.assets.theme.system.hasOwnProperty('oovisibilitycity') &&
            (_iorderfast.assets.theme.system.oovisibilitycity.toLowerCase() === 'false')) {
            $('#city').hide();
        }
        if (_iorderfast.assets.theme.system.hasOwnProperty('oovisibilitystate') &&
            (_iorderfast.assets.theme.system.oovisibilitystate.toLowerCase() === 'false')) {
            $('#state').hide();
        }
        if (_iorderfast.assets.theme.system.hasOwnProperty('oovisibilityzip') &&
            (_iorderfast.assets.theme.system.oovisibilityzip.toLowerCase() === 'false')) {
            $('#zip').hide();
        }
        if (_iorderfast.assets.theme.system.hasOwnProperty('oovisibilityphone') &&
            (_iorderfast.assets.theme.system.oovisibilityphone.toLowerCase() === 'false')) {
            $('#phone').hide();
        }
        if ((_iorderfast.assets.theme.system.hasOwnProperty('oovisibilitymobile') &&
            (_iorderfast.assets.theme.system.oovisibilitymobile.toLowerCase() === 'false')) ||
                _iorderfast.customer.smsnotification()) {
            $('#mobile').hide();
        }

        // bind the HTML to the
        var locInfo = {};
        locInfo.locationInfo = _iorderfast.loc;
        self.serviceModel = $.extend(true, {}, _iorderfast.customer, _iorderfast.ordering.totals, locInfo, self);
        console.log("address1: " + self.serviceModel.locationInfo.address1());
        if (_nex.context === 'mobileApp') {
            self.ResetKOBindings(); //ko.applyBindings(self.serviceModel, document.getElementById('checkout-service-form'));
            // setting fulfillmentDate needs to be done twice to get set properly  ¯\_(ツ)_/¯
            self.fulfillmentDate(_iorderfast.mobileAppFulfillmentDate);
            self.fulfillmentDate(_iorderfast.mobileAppFulfillmentDate);
            self.fulfillmentTime(_iorderfast.mobileAppFulfillmentTime);
            self.serviceType(_iorderfast.mobileAppServiceType);
        }
        if (_iorderfast.assets.theme.paymentProfile.hasOwnProperty("roundupcharityenabled") && _iorderfast.assets.theme.paymentProfile.roundupcharityenabled.toLowerCase() === "true") {
            var popup = $.extend(true, {}, _nex.assets.popupManager.yesNoPopup);
            var roundUpPrompt = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "roundupcharityprompt", "RoundUp for Charity?");
            popup.message = roundUpPrompt;
            popup.buttons[0].clickEvent = "_iorderfast.checkoutService.roundupcharity(true);";
            popup.buttons[1].clickEvent = "_iorderfast.checkoutService.roundupcharity(false);";
            _nex.assets.popupManager.showPopup(popup);
        }
        else {
            _iorderfast.checkoutService.roundupcharity(false);
        }
    };

    self.roundupcharity = function (roundup) {
        _nex.ordering.roundupcharityselected = roundup;
        // update amount due
        if (self.updateTotals) {
            $('#ctrl-submit').addClass("disabled");
            _iorderfast.assets.theme.setControlButtonText("ctrl-submit", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "loading...", "LOADING..."));
            _iorderfast.ordering.calculateTotal(function (success, timesUpdated) {
                $('#ctrl-submit').removeClass("disabled");
                _iorderfast.assets.theme.setControlButtonText("ctrl-submit", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "next", "NEXT"));
                if (success) {
                    //  available fulfillment date/times - the times could have changed based on what was ordered
                    if (timesUpdated) {
                        self.loadAvailableDates();
                    }
                } else {
                    // display an error and return to ordering
                    var errorProp = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
                    errorProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "calculatetotalerror", "Error processing order.");
                    _iorderfast.assets.popupManager.showPopup(errorProp, function () {
                        _iorderfast.ordering.start();
                    });
                }
            });
        }

        self.serviceForm = $("#checkout-service-form");

        // set control button text
        _iorderfast.assets.theme.setControlButtonText("ctrl-back", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "back", "BACK"));
        _iorderfast.assets.theme.setControlButtonText("ctrl-cancel", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "cancel", "CANCEL"));

    };

    if (!Array.prototype.findIndex) {
        Object.defineProperty(Array.prototype, 'findIndex', {
            value: function (predicate) {
                if (this === null) {
                    throw new TypeError('"this" is null or not defined');
                }

                var o = Object(this);

                var len = o.length >>> 0;

                if (typeof predicate !== 'function') {
                    throw new TypeError('predicate must be a function');
                }

                var thisArg = arguments[1];

                var k = 0;

                while (k < len) {
                    var kValue = o[k];
                    if (predicate.call(thisArg, kValue, k, o)) {
                        return k;
                    }
                    k++;
                }

                return -1;
            },
            configurable: true,
            writable: true
        });
    }

    self.loadServiceTypes = function (filterTimeSlots, showPopUp, callback) {
        if (_iorderfast.orderTypeWasChosenByMenuPath === false) {
            _iorderfast.checkoutService.serviceType("");
        }    
        self.serviceTypes.removeAll();
        if (filterTimeSlots) {
            _iorderfast.command.send(new loadAvailableOrderTypesCmd(), function (data) {
                var result = JSON.parse(data);
                if (result.success === "true") {
                    var availableOrderTypes = objectToArray(result.ORDERTYPES.ORDERTYPE);
                    if (availableOrderTypes.length > 0) {
                        //Build service type list using availOrderTypes
                        self.AddDineInOrderType(availableOrderTypes);
                        self.AddPickupOrderType(availableOrderTypes);
                        self.AddDriveThruOrderType(availableOrderTypes);
                        self.AddDeliveryOrderType(availableOrderTypes);
                        self.AddCustomOrderTypes(availableOrderTypes);
                        self.ApplyOrderTypeFilters();

                        //after we apply filters make sure there are still service types. This handles pick up front but no service types cause things are filtered. 
                        var numServiceTypes = _iorderfast.checkoutService.serviceTypes().reduce(function (n, serviceType) {
                            return n + (serviceType.visible != 'false');
                        }, 0);
                        // check before we show / build the pop up. if nothing is aviable then don't do the pop up close the store. 
                        if (numServiceTypes > 0) {

                            self.BuildDicoPopup(filterTimeSlots, showPopUp);
                            $('#popup-dico').on('hidden.bs.modal', function (e) {
                                self.filterTimesAndCallback(filterTimeSlots, callback);
                            });

                        } else {
                            _iorderfast.noOrderTypesHavePickUpTimes = true;
                        }

                    }
                    else {
                        _iorderfast.noOrderTypesHavePickUpTimes = true;
                    }
                }
                else {
                    _iorderfast.noOrderTypesHavePickUpTimes = true;
                }

                if (callback) {
                    callback();
                }
            });
        } else {
            self.AddDineInOrderType();
            self.AddPickupOrderType();
            self.AddDriveThruOrderType();
            self.AddDeliveryOrderType();
            self.AddCustomOrderTypes();
            self.ApplyOrderTypeFilters();
            self.BuildDicoPopup(filterTimeSlots, showPopUp);
            if (_iorderfast.robotDelivery === false) {
                $('#popup-dico').on('hidden.bs.modal', function (e) {
                    self.filterTimesAndCallback(filterTimeSlots, callback);
                });
            }
            else {
                self.filterTimesAndCallback(true, callback);
            }
        }
    };

    self.AddDineInOrderType = function (availableOrderTypes) {
        if (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("dineinflag") && _iorderfast.assets.theme.paymentProfile.ORDERTYPE.dineinflag.toLowerCase() === "true" && (!availableOrderTypes || (availableOrderTypes && self.OrderTypeIsAvilable("dinein", availableOrderTypes)))) {
            self.serviceTypes().push({
                'name': _iorderfast.assets.theme.getTextAttribute("ORDER", "dinein", "Dine In"),
                'type': 'dinein'
            });
        }
        else {
            self.serviceTypes().push({ 'name': 'Dine In', 'type': 'dinein', 'visible': 'false' });
        }
    };

    self.AddPickupOrderType = function (availableOrderTypes) {
        if (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("takeoutflag") && (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.takeoutflag.toLowerCase() === "true") && (!availableOrderTypes || (availableOrderTypes && (self.OrderTypeIsAvilable("takeout", availableOrderTypes) || self.OrderTypeIsAvilable("pickup", availableOrderTypes))))) {
            self.serviceTypes().push({
                'name': _iorderfast.assets.theme.getTextAttribute("ORDER", "pickup", "Restaurant Pickup"),
                'type': 'pickup'
            });
        }
        else {
            self.serviceTypes().push({ 'name': 'Restaurant Pickup', 'type': 'pickup', 'visible': 'false' });
        }
    };

    self.AddDriveThruOrderType = function (availableOrderTypes) {
        if (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("drivethruflag") && _iorderfast.assets.theme.paymentProfile.ORDERTYPE.drivethruflag.toLowerCase() === "true" && (!availableOrderTypes || (availableOrderTypes && self.OrderTypeIsAvilable("drivethru", availableOrderTypes)))) {
            self.serviceTypes().push({
                'name': _iorderfast.assets.theme.getTextAttribute("ORDER", "drivethru", "Drive-Thru Pickup"),
                'type': 'drivethru'
            });
        }
        else if (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("drivethruflag") && _iorderfast.assets.theme.paymentProfile.ORDERTYPE.drivethruflag.toLowerCase() === "true" && (!availableOrderTypes || (availableOrderTypes && self.OrderTypeIsAvilable("drivethru", availableOrderTypes)))) {
            self.serviceTypes().push({
                'name': _iorderfast.assets.theme.getTextAttribute("ORDER", "drivethru", "Drive-Thru Pickup"),
                'type': 'drivethru'
            });
        }
        else if (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("takeoutflag") && _iorderfast.assets.theme.paymentProfile.ORDERTYPE.takeoutflag.toLowerCase() === "false" && _iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("drivethruflag") && _iorderfast.assets.theme.paymentProfile.ORDERTYPE.drivethruflag.toLowerCase() === "true" && (!availableOrderTypes || (availableOrderTypes && self.OrderTypeIsAvilable("drivethru", availableOrderTypes)))) {
            self.serviceTypes().push({
                'name': _iorderfast.assets.theme.getTextAttribute("ORDER", "drivethru", "Drive-Thru Pickup"),
                'type': 'drivethru'
            });
        }
        else {
            self.serviceTypes().push({ 'name': 'Drive-Thru Pickup', 'type': 'drivethru', 'visible': 'false' });
        }
    };

    self.AddDeliveryOrderType = function (availableOrderTypes) {
        if (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("deliveryflag") && (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.deliveryflag.toLowerCase() === "true") && (!availableOrderTypes || (availableOrderTypes && self.OrderTypeIsAvilable("delivery", availableOrderTypes))) && (Number(_iorderfast.ordering.totals.subtotal().replace(/[^0-9\.]+/g, "")) >= (_nex.assets.theme.system.deliveryactivationthreshold || 0))) {
            self.serviceTypes().push({
                'name': _iorderfast.assets.theme.getTextAttribute("ORDER", "delivery", "Delivery"),
                'type': 'delivery'
            });
        }
        else {
            self.serviceTypes().push({ 'name': 'Delivery', 'type': 'delivery', 'visible': 'false' });
        }
    };

    self.AddCustomOrderTypes = function (availableOrderTypes) {
        if (_iorderfast.assets.theme.paymentProfile.hasOwnProperty("CUSTOM")) {
            for (var customTypes = 0; customTypes < _iorderfast.assets.theme.paymentProfile.CUSTOM.length; customTypes++) {
                self.ValidateCustomOrderType(customTypes, availableOrderTypes);
            }
        }
    };
    
    self.ValidateCustomOrderType = function (customTypes, availableOrderTypes) {
        var customType = _iorderfast.assets.theme.paymentProfile.CUSTOM[customTypes];
        if (customType.enabled === "true" && (!availableOrderTypes || (availableOrderTypes && self.OrderTypeIsAvilable(customType.ordertype, availableOrderTypes)))) {
            self.serviceTypes().push({ 'name': customType.name, 'type': customType.ordertype });
        }
        else {
            self.serviceTypes().push({ 'name': customType.name, 'type': customType.ordertype, 'visible': 'false' });
        }
    };

    self.OrderTypeIsAvilable = function (orderType, availableOrderTypes) {

        for (var i = 0; i < availableOrderTypes.length; i++) {
            if (availableOrderTypes[i].name === orderType) {
                return true;
            }
        }
        return false;
    };

    self.ApplyOrderTypeFilters = function () {
        try {
            var enabled = _iorderfast.assets.theme.paymentProfile.ordertypefilterenabled;
            if (enabled !== undefined && enabled === 'true') {
                var ordertypefilters = _iorderfast.assets.theme.paymentProfile.ORDERTYPEFILTERS;
                var localaccounts = _iorderfast.customer.localAccount();
                //list of possible ordertypes to remove
                var orderTypesToFilter = [];
                //list of all the types to not be filtered. 
                var foundOrdertypesToNotFilter = [];
                for (var j = 0; j < ordertypefilters.length; j++) {
                    //add each account type to remove
                    if (!orderTypesToFilter.includes(ordertypefilters[j].ordertypeid)) {
                        orderTypesToFilter.push(ordertypefilters[j].ordertypeid);
                    }

                    for (var t = 0; t < localaccounts.length; t++) {
                        if (ordertypefilters[j].guestaccountlocaltypeid === localaccounts[t].localtypeid) {
                            //add each account type not to remove 
                            if (!foundOrdertypesToNotFilter.includes(ordertypefilters[j].ordertypeid)) {
                                foundOrdertypesToNotFilter.push(ordertypefilters[j].ordertypeid);
                            }
                            break;
                        }
                    }
                }
                //remove all account types not found. 
                for (var o = 0; o < orderTypesToFilter.length; o++) {
                    if (!foundOrdertypesToNotFilter.includes(orderTypesToFilter[o])) {
                        self.RemoveOrderType(orderTypesToFilter[o]);
                    }
                }
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
        }
    };

    self.RemoveOrderType = function (ordertypeid) {
        var ordertype = '';
        switch (ordertypeid) {
            case '0':
                ordertype = 'dinein';
                break;
            case '1':
                ordertype = 'pickup';
                break;
            case '2':
                ordertype = 'drivethru';
                break;
            case '3':
                ordertype = 'delivery';
                break;
            default:
                var tid = parseInt(ordertypeid);
                ctNumber = tid - 100;
                ordertype = 'customtype'+(parseInt(ordertypeid)-100);
                break;
        } 
        for (var q = 0; q < self.serviceTypes().length; q++) {
            if (self.serviceTypes()[q].type === ordertype) {
                self.serviceTypes()[q].visible = 'false';
            }
        }
    };

    self.BuildDicoPopup = function (filterTimeSlots, showPopUp) {
        var numServiceTypes = self.serviceTypes().reduce(function (n, serviceType) {
            return n + (serviceType.visible != 'false');
        }, 0);

        if (numServiceTypes > 1 || filterTimeSlots) {
            self.serviceTypesVisible(true);
            var popup = $.extend(true, {}, _nex.assets.popupManager.dicoPopup);
            var orderTypePrompt = _iorderfast.assets.theme.getTextAttribute("ORDERREVIEW", "dicomessage", "");
            popup.message = orderTypePrompt;
            $.each(self.serviceTypes(), function (k, thisServiceType) {
                if (k < popup.buttons.length) {
                    switch (thisServiceType.type) {
                        case 'dinein':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('dinein');_iorderfast.ordering.togo = false;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'pickup':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('pickup');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'drivethru':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('drivethru');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'delivery':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('delivery');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype1':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype1');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype2':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype2');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype3':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype3');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype4':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype4');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype5':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype5');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype6':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype6');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype7':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype7');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype8':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype8');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype9':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype9');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                        case 'customtype10':
                            if (self.serviceTypes()[k].visible != 'false') {
                                popup.buttons[k].clickEvent = "_iorderfast.checkoutService.serviceType('customtype10');_iorderfast.ordering.togo = true;";
                            }
                            else {
                                popup.buttons[k].hidden = 'true';
                            }
                            break;
                    }
                }
            });


            //we some times need to build this but not show it. 
            if (showPopUp && _iorderfast.orderTypeWasChosenByMenuPath === false) {
                _iorderfast.assets.popupManager.showPopup(popup);
            }

        }
        else if (numServiceTypes == 1) {
            var indexToUse = self.serviceTypes().findIndex(function (serviceTypeToUse) {
                return serviceTypeToUse.visible != 'false';
            });
            self.serviceType(self.serviceTypes()[indexToUse].type);
        }

        var serviceTypesTempArray = self.serviceTypes().filter(function (obj) {
            return obj.visible !== 'false';
        });

        self.serviceTypes.removeAll();

        self.serviceTypes().push.apply(self.serviceTypes(), serviceTypesTempArray);
    };

    self.filterTimesAndCallback = function (filterTimeSlots, callback) {

        //if the service type isn't selected. Just prompt again. 
        if (_iorderfast.checkoutService.serviceType() === undefined || _iorderfast.checkoutService.serviceType() === "") {
            self.loadServiceTypes(filterTimeSlots, true, callback);
        }
        else {

            if (_iorderfast.robotDelivery === true && _iorderfast.checkoutService.serviceType() === _iorderfast.robotDeliverOrderType) {
                self.GetRobotDeliveryTimes(callback);
                
            }
            else if (filterTimeSlots) {
                self.FilterTimeSlotsForServiceType(callback);
            }
            else {
                if (callback) {
                    callback(_iorderfast.checkoutService.serviceType());
                }
            }
        }
    };

    self.GetRobotDeliveryTimes = function (callback) {
        _iorderfast.command.send(new GetRobotDeliveryTimeSlotsCmd(), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                if (result.TIMES && result.TIMES.TIME && result.TIMES.TIME.length > 0) {
                    _iorderfast.assets.theme.times = objectToArray(result.TIMES.TIME);
                    self.loadAvailableDates();
                }
                else {
                    _iorderfast.futureOrder.showNoAvailablePickupTimesCustomTypes();
                }
            }
            else {
                _iorderfast.futureOrder.showNoAvailablePickupTimesCustomTypes();
            }
            if (callback) {
                callback(_iorderfast.checkoutService.serviceType());
            }

        });
    };

    self.FilterTimeSlotsForServiceType = function (callback) {
        _iorderfast.command.send(new loadTimeSlotsCmd(_iorderfast.checkoutService.serviceType()), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                _iorderfast.assets.theme.times = objectToArray(result.TIMES.TIME);
            }
            if (callback) {
                callback(_iorderfast.checkoutService.serviceType());
            }
        });
    };

    self.validate = function () {
        if (self.serviceForm.valid()) {
            if (_iorderfast.robotDelivery === true && _iorderfast.checkoutService.serviceType() === _iorderfast.robotDeliverOrderType) { // and is the correct ordertype
                _iorderfast.futureOrder.LockTimeSlotForRobot(false);
            }
            else {
                _iorderfast.checkoutTender.start();
            }
            
        }
    };

    self.toObject = function () {
        if (self.serviceType() === undefined) {
            self.serviceType("pickup");
        }
                
        var orderinstore = typeof isOrderInStore !== 'undefined' && isOrderInStore === true;

        if (orderinstore && (self.serviceType() === undefined || self.serviceType() === "")) {
            self.serviceType("pickup");
        }


        return {
            "type": self.serviceType(),
            "street1": (self.serviceType().toLowerCase() === "delivery") ? _iorderfast.customer.address1() : "",
            "street2": (self.serviceType().toLowerCase() === "delivery") ? _iorderfast.customer.address2() : "",
            "city": (self.serviceType().toLowerCase() === "delivery") ? _iorderfast.customer.city() : "",
            "state": (self.serviceType().toLowerCase() === "delivery") ? _iorderfast.customer.state() : "",
            "zip": (self.serviceType().toLowerCase() === "delivery") ? _iorderfast.customer.zip() : ""
        };
    };

    self.showNoAvailablePickupTimes = function () {
        console.debug("Showing no available pickup times Custom Types.");
        var msg = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "noavailablepickuptimescustomtypes", "The Order Type You Selected Has No Timeslots Available. Please Select a Different Order Type.");
        var btn = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "noavailablepickuptimescustomtypesbutton", "Okay");
        // show error message
        var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.dismissibleMessagePopup);
        messageProp.message = msg;
        messageProp.buttons[0].text = btn;
        _iorderfast.assets.popupManager.showPopup(messageProp, function () {
            self.phaseLoaded();
        });
    };

    self.ResetKOBindings = function () {
        try {
            if ((self.serviceForm) || (self.serviceForm !== null)) {
                ko.unapplyBindings(self.serviceForm, true);
            }
            ko.applyBindings(self.serviceModel, document.getElementById('checkout-service-form'));
        }
        catch (e) {
            // handle timing issue gracefully
            console.log("resetkobindings - ignore binding error");
        }
    };

    self.phaseUnloaded = function () {
        try {
            ko.unapplyBindings(self.serviceForm, true);
            self.unload();
        }
        catch (e) {
            // fail gracefully to ensure the phase is unloaded
        }
    };
};

_iorderfast.checkoutService = new checkoutService();
/*
/*
 * checkout-tender.js
 */
var checkoutTender = function () {
    var self = this;

    self.currentTender = null;
    self.nonPaymentTender = null;
    self.tenderStack = [];
    self.failedTenders = [];
    self.temporarilyUnavailableTenders = [];
    self.autosubmitzerodollarorders = false;
    self.orderAmount = null;

    self._availableTenders = null;
    self._guestAccountTenderIndex = 0;
    self._selectedAvailableTenders = [];

    self.tenderTypesVisible = ko.observable(false);
    self.availableTenders = ko.observableArray();
    self.tenderReceipt = ko.observableArray();
    self.currentTenderType = ko.observable("");
    self.showBalance = ko.observable(false);
    self.balancedue = ko.observable("$0.00");

    // sales tax text
    self.salesTax1Text = ko.observable("");
    self.salesTax2Text = ko.observable("");
    self.salesTax3Text = ko.observable("");
    self.salesTax4Text = ko.observable("");

    // sales tax visibility
    self.showSalesTax1 = ko.observable(false);
    self.showSalesTax2 = ko.observable(false);
    self.showSalesTax3 = ko.observable(false);
    self.showSalesTax4 = ko.observable(false);

    // offers
    self.availableOffers = ko.observableArray();
    self.offerApplied = false;
    self.offerPrompted = false;
    self.offerAvailablePopup = null;

    // loyalty
    self.loyaltyRewardsAvailable = ko.observable(false);
    self.loyaltyValid = ko.observable(false);
    self.loyaltyCardNumber = ko.observable("");
    self.loyaltyCardBalance = ko.observable(0.0);
    self.loyaltyAppliedToOrder = ko.observable(false);

    self.loyaltyRewardsThreshold = ko.observable(0.0);

    self.loyaltyMeetsThreshold = ko.computed(function () {
        return Number(self.loyaltyCardBalance()) >= Number(self.loyaltyRewardsThreshold());
    }, this);

    self.selectedTender = ko.computed({
        read: function () {
            return self.currentTenderType();
        },
        write: function (value) {

            self.unloadCurrentTender();

            // load the selected tender
            if (value !== undefined) {
                self.currentTenderType(value);
                var realTenderValue = value.split('-');
                self.currentTender = _iorderfast.tenderFactory.createTender(realTenderValue[0]);
                // certain 3rd party tenders require values to set when loaded, like FreedomPay
                _iorderfast.tenderBehaviors.setTenderValues(self.currentTender);

                if (value == "paypal") {
                    $("#ctrl-submit").addClass('disabled').addClass('gray-out');
                }
                else {
                    $("#ctrl-submit").removeClass('disabled').removeClass('gray-out');
                }
            }
            else {
                $("#ctrl-submit").removeClass('disabled').removeClass('gray-out');
            }

            self.loadTenderMedia();
        },
        owner: this
    });

    self.updateTaxExempt = function () {
        return true;
    };

    // The unloadTenderMedia function is to be overridden by the tender media JavaScript
    // to be notified when tender HTML is being unloaded
    self.unloadTenderMedia = function () { };

    self.tenderForm = null;
    self.tendersModel = {};
    self.unload = function () { };

    // methods
    self.start = function () {
        if (_nex.context === 'mobileApp' && !inPreviewer()) {
            window.ReactNativeWebView.postMessage(JSON.stringify({ command: "WEBVIEW_LOADED" }));
        }

        self._guestAccountTenderIndex = 0;
       
            self.salesTax1Text = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "salestax1display", "Sales Tax");
            self.salesTax2Text = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "salestax2display", "Sales Tax 2");
            self.salesTax3Text = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "salestax3display", "Sales Tax 3");
            self.salesTax4Text = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "salestax4display", "Sales Tax 4");
            self.showSalesTax1 = (Number(_iorderfast.ordering.totals.salestax().replace(/[^0-9\.]+/g, "")) !== 0);
            self.showSalesTax2 = (Number(_iorderfast.ordering.totals.salestax2().replace(/[^0-9\.]+/g, "")) !== 0);
            self.showSalesTax3 = (Number(_iorderfast.ordering.totals.salestax3().replace(/[^0-9\.]+/g, "")) !== 0);
            self.showSalesTax4 = (Number(_iorderfast.ordering.totals.salestax4().replace(/[^0-9\.]+/g, "")) !== 0);
            orderAmount = parseInt(_iorderfast.ordering.totals.subtotal().replace('$', ''));
        if (_iorderfast.assets.theme.system.autosubmitzerodollarorders && _iorderfast.assets.theme.system.autosubmitzerodollarorders == "true" && orderAmount == 0) {
                self.processOrder();
            }

            else {
            self.loadAvailableTenders();
            //if there are no tenders prompt a error message to let the customer correct the order. 
            if (self.availableTenders().length === 0) {
                var errorProp = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
                var message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "processingerror", "No Payment Options Available.") + " <br />";
                message = message + "Your Current Subtotal is " + _iorderfast.ordering.totals.subtotal() + ". <br />";
                if (self.failedTenders.includes("credit")) {
                    var creditMin = Number((_nex.assets.theme.system.ooccreditcardminimum || 0));
                    var formattedCreditMin = '$ ' + creditMin.toFixed(2).replace(/(\d)(?=(\d\d\d)+(?!\d))/g, "$1,");
                    message = message + _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "credittext", "Credit Card") + " Minimum of " + formattedCreditMin + " Has Not Been Met. <br />";
                }

                if (self.failedTenders.includes("counter")) {
                    var counterMax = Number((_nex.assets.theme.system.oocountertendermaximum || 0));
                    var formattedCounterMax = '$ ' + counterMax.toFixed(2).replace(/(\d)(?=(\d\d\d)+(?!\d))/g, "$1,");
                    message = message + _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "countertext", "In Store") + " Maximum of " + formattedCounterMax + " Exceeded. <br />";
                }

                message = message + "Please Revise Your Order. <br />";

                errorProp.message = message;
                _iorderfast.assets.popupManager.showPopup(errorProp);
            }

            // when only one tender is available then set that as the current tender
            if (self.currentTender === null) {
                if ((self.availableTenders().length === 1 && _iorderfast.customer.localAccount().length === 0) &&
                    (self.availableTenders()[0].type.toLowerCase() === "counter")) {
                    self.currentTender = _iorderfast.tenderFactory.createTender(self.availableTenders()[0].type);
                    self.currentTenderType(self.currentTender.tenderType);
                    self.processOrder();
                } else {
                    _iorderfast.assets.phaseManager.phaseLoaded = self.phaseLoaded;
                    _iorderfast.assets.phaseManager.changePhase("checkout-tender");
                    _iorderfast.assets.phaseManager.phaseUnloaded = self.phaseUnloaded;
                }
            }

            if (_iorderfast.assets.theme.paymentProfile.rewardsloyalty.length !== 0 && self.isTenderTypeAvailable('loyalty')) {
                if (_iorderfast.assets.theme.paymentProfile.rewardsloyaltythreshold.length !== 0) {
                    self.loyaltyRewardsThreshold(_iorderfast.assets.theme.paymentProfile.rewardsloyaltythreshold);
                }

                self.loyaltyRewardsAvailable(true);
            }

            //Check for auto discounts
            if ((_iorderfast.assets.theme.paymentProfile.DISCOUNTS &&
                _iorderfast.assets.theme.paymentProfile.DISCOUNTS.auto &&
                _iorderfast.assets.theme.paymentProfile.DISCOUNTS.auto.toLowerCase() === "true") ||
                (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.DISCOUNTS &&
                    _iorderfast.assets.theme.paymentProfile.ORDERTYPE.DISCOUNTS.auto &&
                    _iorderfast.assets.theme.paymentProfile.ORDERTYPE.DISCOUNTS.auto.toLowerCase() === "true")) {

                console.log("Auto Discounts payment-profile enabled=" + _iorderfast.assets.theme.paymentProfile.DISCOUNTS.auto);
                console.log("Auto Discounts order-type enabled=" + _iorderfast.assets.theme.paymentProfile.ORDERTYPE.DISCOUNTS.auto);
                _iorderfast.ordering.calculateTotal(function () {
                    _iorderfast.command.send(new processDiscountsCmd(_iorderfast.customer.customerProfileId, 0), function (data) {

                        var result = JSON.parse(data);
                        if (result.success.toLowerCase() === "true") {

                            _iorderfast.checkoutTender.tenderStack = [];
                            _iorderfast.checkoutTender.tenderReceipt.removeAll();
                            _iorderfast.ordering.totals.exempttaxamount(currency.formatAsDollars(0), true);
                            self.currentTender = null;
                            var appliedCount = 0;
                            var discountValue = 0;

                            for (var i = 0; i < result.TENDER.length; i++) {
                                if (result.hasOwnProperty("TENDER") && result.TENDER[i].hasOwnProperty("DISCOUNT")) {
                                    appliedCount++;
                                    var totalDiscountTax = Number(result.TENDER[i].DISCOUNT.taxamount);
                                    var totalDiscountTax2 = Number(result.TENDER[i].DISCOUNT.taxamount2);
                                    var totalDiscountTax3 = Number(result.TENDER[i].DISCOUNT.taxamount3);
                                    var totalDiscountTax4 = Number(result.TENDER[i].DISCOUNT.taxamount4);
                                    var isTaxExempt = result.istaxexempt === "true" || result.TENDER[i].DISCOUNT.istaxexempt === "true";
                                    var makeOrderTaxExempt = result.makeordertaxexempt === "true" || result.TENDER[i].DISCOUNT.makeordertaxexempt === "true";
                                    var discount = _iorderfast.tenderFactory.createTender("discount");
                                    discount.id = result.TENDER[i].tenderid;
                                    discount.isTaxExempt = result.TENDER[i].DISCOUNT.istaxexempt;
                                    discount.model.istaxexempt(result.TENDER[i].DISCOUNT.istaxexempt);
                                    discount.makeOrderTaxExempt = result.TENDER[i].DISCOUNT.makeordertaxexempt;
                                    discount.model.makeordertaxexempt(result.TENDER[i].DISCOUNT.makeordertaxexempt);
                                    discount.model.taxamount(result.TENDER[i].DISCOUNT.taxamount);
                                    discount.model.taxamount2(result.TENDER[i].DISCOUNT.taxamount2);
                                    discount.model.taxamount3(result.TENDER[i].DISCOUNT.taxamount3);
                                    discount.model.taxamount4(result.TENDER[i].DISCOUNT.taxamount4);
                                    discount.model.amount(result.TENDER[i].DISCOUNT.totalamount);
                                    discount.model.value(result.TENDER[i].DISCOUNT.value);
                                    console.log("Discount value: " + result.TENDER[i].DISCOUNT.value);
                                    discount.model.type(result.TENDER[i].DISCOUNT.type);
                                    discount.model.name(result.TENDER[i].DISCOUNT.name);
                                    if (result.TENDER[i].DISCOUNT.hasOwnProperty("RECEIPTTEXT")) {
                                        discount.model.receiptText(result.TENDER[i].DISCOUNT.RECEIPTTEXT.text);
                                        discount.model.receiptTextLanguage(result.TENDER[i].DISCOUNT.RECEIPTTEXT.languageid);
                                    }
                                    discount.relatedTenderId = result.TENDER[i].tenderid;
                                    _iorderfast.checkoutTender.tenderStack.push(discount);
                                    discountValue += Number(result.TENDER[i].DISCOUNT.value);

                                    _iorderfast.checkoutTender.tenderReceipt.push({
                                        "name": _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", discount.tenderType + "text", discount.model.name()),
                                        "value": currency.formatAsDollars(result.TENDER[i].DISCOUNT.value, true),
                                        "gadiscount": "false"
                                    });

                                    self.correctDisplayAmountsForTaxExempts(totalDiscountTax, totalDiscountTax2, totalDiscountTax3, totalDiscountTax4, !isTaxExempt, false, makeOrderTaxExempt);
                                }
                            }

                            if (appliedCount > 0) {
                                self.applyPayment(false);
                                self.showBalance(true);
                                var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
                                if (appliedCount == 1) {
                                    messageProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "discountapplied", "A discount has been applied to your order.");
                                } else {
                                    messageProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "discountsapplied", "{2} discounts have been applied to your order.");
                                }
                                messageProp.message = messageProp.message.replace("{0}", parseFloat(discountValue).toFixed(2));
                                messageProp.message = messageProp.message.replace("{1}", self.balancedue().replace(/\$|\s/g, ''));
                                messageProp.message = messageProp.message.replace("{2}", appliedCount);
                                _iorderfast.assets.popupManager.showPopup(messageProp);
                            }
                        }
                    });
                });
            }
        }
    };

    self.ResetKOBindings = function () {
        try {
            if ((self.tenderForm) || (self.tenderForm !== null)) {
                ko.unapplyBindings(self.tenderForm, true);
            }
            ko.applyBindings(self.tendersModel, document.getElementById('checkout-tender-form'));
        }
        catch (e) {
            // handle timing issue gracefully
            console.log("resetkobindings - ignore binding error");
        }
    };

    self.reset = function () {
        self.currentTenderType("");
        self.currentTender = null;
        self.availableOffers([]);
        self.offerApplied = false;
        self.offerPrompted = false;
        for (var i = 0; i < self.tenderStack.length; i++) {
            self.tenderStack[i].remove(); /// remove any pending payments from the current order
        }

        self.tenderStack = [];
        self.temporarilyUnavailableTenders = [];
        self.showBalance(false);
        self.balancedue("$0.00");
        self.tenderReceipt.removeAll();
        _iorderfast.ordering.totals.exempttaxamount(currency.formatAsDollars(0), true);
        _iorderfast.ordering.calculateTotal(function () { });

        // TODO: loyalty reset
        // check if the loyalty info was preloaded
        self.loyaltyValid = ko.observable(false);
        self.loyaltyCardNumber = ko.observable("");
        self.loyaltyCardBalance = ko.observable("");
        self.loyaltyAppliedToOrder = ko.observable(false);
        self.loyaltyRewardsAvailable(false);
        self.loyaltyRewardsThreshold(0.0);

    };

    self.phaseLoaded = function () {

        // populate view model
        // available tenders
        //self.loadAvailableTenders();

        // when only one tender is available then set that as the current tender
        if (self.currentTender === null) {
            if (self.availableTenders().length === 1 && _iorderfast.customer.localAccount().length === 0 && !(_iorderfast.assets.theme.paymentProfile.DISCOUNTS && _iorderfast.assets.theme.paymentProfile.DISCOUNTS.auto && _iorderfast.assets.theme.paymentProfile.DISCOUNTS.auto.toLowerCase() === "true")) {
                if (_nex.context !== 'mobileApp') {
                    self.currentTender = _iorderfast.tenderFactory.createTender(self.availableTenders()[0].type);
                    self.currentTenderType(self.currentTender.tenderType);
                }

                if (self.availableTenders()[0].type.toLowerCase() === "counter") {
                    self.processOrder();
                }

                if (_nex.context === 'mobileApp') {
                    self.tenderTypesVisible(true);
                }
            } else {
                self.tenderTypesVisible(true);
            }
        }

        if (self.currentTender !== null) {
            self.loadTenderMedia();
        }

        self.tendersModel = $.extend(true, {}, _iorderfast.customer, _iorderfast.ordering.totals, self);

        if (self.tenderForm !== null) {
            ko.unapplyBindings(self.tenderForm, true);
        }

        // bind the customer data to the form
        ko.applyBindings(self.tendersModel, document.getElementById('checkout-tender-form'));

        self.tenderForm = $("#checkout-tender-form");

        // Keeping this here until we're confident on payments in the app are working
        // if (_nex.context === 'mobileApp') {
        //     self.ResetKOBindings(); 
        // }

        // set control button text
        _iorderfast.assets.theme.setControlButtonText("ctrl-back", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "back", "BACK"));
        _iorderfast.assets.theme.setControlButtonText("ctrl-cancel", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "cancel", "CANCEL"));
        _iorderfast.assets.theme.setControlButtonText("ctrl-submit", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "submit", "SUBMIT"));
    };

    self.loadAvailableTenders = function () {

        self.availableTenders.removeAll();

        self.isTenderAvailable(_iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "countertext", "In Store"), "counter", "counterflag");
        self.isTenderAvailable(_iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "credittext", "Credit Card"), "credit", "creditflag");
        self.isTenderAvailable(_iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "loyaltytext", "Gift Card"), "loyalty", "loyaltyflag");
        self.isTenderAvailable(_iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "employeetext", "Employee"), "employee", "employeeflag");
        self.isTenderAvailable(_iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "loyalty2text", "Gift Card"), "loyalty2", "loyalty2flag");
        self.isTenderAvailable(_iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "paypaltext", "PayPal"), "paypal", "paypalflag");
        self.loadGuestAccountTenders();
        self.loadBarcodeAccountTenders();
    };

    self.isTenderAvailable = function (tenderName, tenderType, tenderFlag) {

        if (_iorderfast.assets.theme.paymentProfile.TENDER.hasOwnProperty(tenderFlag) &&
            (_iorderfast.assets.theme.paymentProfile.TENDER[tenderFlag].toLowerCase() === "true") &&
            (_iorderfast.assets.theme.filter.doesTenderPassFilter(tenderType)) &&
            _iorderfast.tenderBehaviors.isAvailable(tenderType) &&
            !self.temporarilyUnavailableTenders.includes(tenderType)) {

            // Threshold testing for minimum and maximums
            var isTenderPastThreshold = true;

            var subtotal = Number(_iorderfast.ordering.totals.subtotal().replace(/[^0-9\.]+/g, ""));

            if ((_nex.assets.theme.system.oocountertendermaximum || 0) > 0 && (tenderType === "counter") && (subtotal > (_nex.assets.theme.system.oocountertendermaximum || 0))) {
                isTenderPastThreshold = false;
                self.failedTenders.push(tenderType);
            }

            if (tenderType === "credit" && (subtotal < (_nex.assets.theme.system.ooccreditcardminimum || 0))) {
                isTenderPastThreshold = false;
                self.failedTenders.push(tenderType);
            }

            if (self.passesLoyaltyExclusivityCheck(tenderType)) {
                if ((isTenderPastThreshold && (self.tenderStack.length === 0) ||
                    (self.tenderStack.length > 0 && _iorderfast.tenderFactory.splitTenderSupports(tenderType)))) {
                    if ((tenderType === "loyalty" || tenderType === "loyalty2") && (_iorderfast.customer.thirdpartyloyaltytype() === "loyalty" || _iorderfast.customer.thirdpartyloyaltytype() === "loyalty2")) {
                        if (_iorderfast.customer.thirdpartyloyaltytype() === tenderType) {
                            self.availableTenders.push({ "name": tenderName, "type": tenderType });
                        }
                        else {
                            self.availableTenders.push({ "name": tenderName, "type": tenderType });
                        }
                    }
                    else {
                        self.availableTenders.push({ "name": tenderName, "type": tenderType });
                    }
                }
            }
        }
    };

    self.passesLoyaltyExclusivityCheck = function (tenderType) {

        if (tenderType === "loyalty" || tenderType === "loyalty2") {
            for (var t = 0; t < self.tenderStack.length; t++) {
                if (self.tenderStack[t].model.hasOwnProperty("allowMultipleLoyalty")) {
                    if (!self.tenderStack[t].model.allowMultipleLoyalty()) {
                        if (self.tenderStack[t].tenderType === tenderType) {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    };

    self.addGuestAccountTender = function (result, gaLocalAccount, voucher) {
        var gaBalance = ($.isArray(result.GABALANCEINQUIRY.GABALANCE)) ? result.GABALANCEINQUIRY.GABALANCE : new Array(result.GABALANCEINQUIRY.GABALANCE);
        for (var ga = 0; ga < gaBalance.length; ga++) {
            gaLocalAccountBalance = gaBalance[ga];
            if (gaLocalAccountBalance && gaLocalAccountBalance.galocalid == gaLocalAccount.guestaccountlocalid) {
                gaLocalAccount.balance = gaLocalAccountBalance.gabalance;
                gaLocalAccount.dailybalance = gaLocalAccountBalance.gadailybalance;
                if (gaLocalAccountBalance.hasOwnProperty("OFFERS") && gaLocalAccountBalance.OFFERS.hasOwnProperty("OFFER")) {
                    gaLocalAccount.OFFER = gaLocalAccountBalance.OFFERS.OFFER;
                } else {
                    gaLocalAccount.OFFER = undefined;
                }
                break;
            }
        }

        // For inclining and open tenders, it doesn't make sense to show the balance...
        // For declining tenders, it does.
        if (gaLocalAccount.usagetype && (
            gaLocalAccount.usagetype.toLowerCase() === "incliningbalance" || gaLocalAccount.usagetype.toLowerCase() === "open")) {
            gaTenderName = gaLocalAccount.typename + " " + gaLocalAccount.accountnumberdisplay;
        } else if (gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "voucher") {
            gaTenderName = gaLocalAccount.typename + " " + gaLocalAccount.accountnumberdisplay + " - " + voucher.a + " - Exp " + dateFormatting.formatDateString(voucher.e, "{M}/{d} {h}:{mm}{tt}");
        } else {
            gaTenderName = gaLocalAccount.typename + " " + gaLocalAccount.accountnumberdisplay + " - " + gaLocalAccount.balance;
        }

        var isExclusive = self.isExclusive(gaLocalAccount.localtypeid, gaLocalAccount.localtypegroupid);
        var showTender = true;

        if (isExclusive) {
            var isUsed = false;
            for (var t = 0; t < self.tenderStack.length && !isUsed; t++) {
                if (self.tenderStack[t].model.hasOwnProperty("localtypeid")) {
                    isUsed = (gaLocalAccount.localtypeid === self.tenderStack[t].model.localtypeid());
                }
            }
            showTender = !isUsed;
        }

        if (gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "incliningbalance") {
            if (gaLocalAccount.gatransactioncount >= gaLocalAccount.gatransactionlimit) {
                showTender = false;
            }
        }

        if (gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "rewardsonly") showTender = false;


        var tenderType = "";
        //Match on either the localtypeid or localtypegroupid. This will allow payment type payments to show up and be paid with. 
        for (var g = 0; g < _iorderfast.assets.theme.system.GENERICTENDER.length; g++) {
            if (gaLocalAccount.localtypeid === _iorderfast.assets.theme.system.GENERICTENDER[g].guestaccountlocaltypeid || (gaLocalAccount.localtypegroupid !== "" && (gaLocalAccount.localtypegroupid === _iorderfast.assets.theme.system.GENERICTENDER[g].guestaccountlocaltypeid))) {
                tenderType = _iorderfast.assets.theme.system.GENERICTENDER[g].type;
                break;
            }
        }

        for (var x = 0; x < _iorderfast.assets.theme.paymentProfile.GENERICTENDER.length; x++) {
            if (tenderType === _iorderfast.assets.theme.paymentProfile.GENERICTENDER[x].paymenttype) {
                if (_iorderfast.assets.theme.paymentProfile.GENERICTENDER[x].enabled === "false") {
                    showTender = false;
                }
                break;
            }
        }

        if (gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "incliningbalance" &&
            gaLocalAccount.balance === "0.00" && gaLocalAccount.dailybalance === "0.00") {
            if (!gaLocalAccount.hasOwnProperty("isintenderstack") || gaLocalAccount.isintenderstack === "false") {
                showTender = false;
            }
        }


        //if this doesn't pass tender filtering on the menu. Make sure we don't show it. 
        if (showTender && tenderType !== "" && !_iorderfast.assets.theme.filter.doesTenderPassFilter(tenderType)) {
            showTender = false;
        }

        //If no tender type then don't show the tender cause its not in the system.xml
        if (tenderType === "") {
            showTender = false;
        }

        if (showTender) {
            self._guestAccountTenderIndex += 1;
            self.availableTenders.push({ "name": gaTenderName, "type": gaLocalAccount.usagetype + '-' + self._guestAccountTenderIndex.toString() });
        }

        if (gaLocalAccount.hasOwnProperty("OFFER")) {
            var offer = _iorderfast.tenderFactory.createTender("offer");
            offer.tenderCode = gaLocalAccount.paymenttypeid;
            offer.model.paymenttypeid(gaLocalAccount.paymenttypeid);
            offer.model.galocalid(gaLocalAccount.guestaccountlocalid);
            offer.model.guestaccountlocaltypeid(gaLocalAccount.localtypeid);
            offer.model.typename(gaLocalAccount.typename);
            offer.model.usagetype(gaLocalAccount.usagetype);
            offer.model.name = ko.observable(gaLocalAccount.name); // name
            offer.model.gaid = ko.observable(gaLocalAccount.guestaccountid); // guestaccountid
            offer.model.accountname = ko.observable(gaLocalAccount.accountname); // accountname
            offer.model.accountnumber = ko.observable(gaLocalAccount.accountnumber); //account number
            offer.model.email = ko.observable(gaLocalAccount.email); // email
            offer.model.istaxexempt(true);
            offer.model.makeordertaxexempt(false);
            offer.details = gaLocalAccount.OFFER;
            if (offer.details) {
                self.availableOffers.push(offer);
            }
        }
    };

    self.loadGuestAccountTenders = function () {
        if (_iorderfast.customer.localAccount().length > 0) {
            _iorderfast.command.send(new gaBalanceInquiryCmd(_iorderfast.customer.localAccount(), _iorderfast.checkoutService.selectedTime()), function (data) {
                var result = JSON.parse(data);
                if (result.success === "true") {
                    for (var i = 0; i < _iorderfast.customer.localAccount().length; i++) {
                        gaLocalAccount = _iorderfast.customer.localAccount()[i];
                        if (gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "voucher") {
                            if (gaLocalAccount.VOUCHERS && gaLocalAccount.VOUCHERS.length > 0) {
                                for (var v = 0; v < gaLocalAccount.VOUCHERS.length; v++) {
                                    self.addGuestAccountTender(result, gaLocalAccount, gaLocalAccount.VOUCHERS[v]);
                                }
                            }
                        }
                        else {
                            self.addGuestAccountTender(result, gaLocalAccount, null);
                        }
                    }

                    // KAV - 6-9-2018 
                    // These changes were implemented in a short period of time to due to a gap in requirements for Exxon, a CMP account
                    if ((self.availableOffers().length > 0) && (!self.offerApplied) && (!self.offerPrompted)) {
                        if (self.availableOffers()[0].details) {
                            self.offerPrompted = true;
                            // This code was implemented to only apply the first offer. 
                            // The message in the Yes/No popup needs to be update so it can be customized; in the future there maybe a need to support
                            // the displaying of mulitple offers. If so, then it needs to be implement to not break customers with this implementation
                            var yesNo = $.extend(true, {}, _iorderfast.assets.popupManager.yesNoPopup);
                            yesNo.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "singlerewardspopuptext", "You have {0} for {1}. Would you like to apply it to this order ?");
                            yesNo.message = yesNo.message.replace('{0}', self.availableOffers()[0].details.name);
                            yesNo.message = yesNo.message.replace('{1}', self.availableOffers()[0].details.dollarvalue);
                            yesNo.buttons[0].clickEvent = "_iorderfast.checkoutTender.redeemOffer(true)";
                            yesNo.buttons[1].clickEvent = "_iorderfast.checkoutTender.redeemOffer(false)";

                            self.offerAvailablePopup = _iorderfast.assets.popupManager.showPopup(yesNo);
                        }
                    }
                }
            });
        }
    };

    self.isExclusive = function (genericTenderId, genertenderGroupID) {
        var gtender = null;
        var tender = null;
        var tenders = [];
        var genericTender = _nex.assets.theme.system.GENERICTENDER;
        var isExclusive = false;

        try {

            //will be one or many so convert to an array
            var isArray = Array.isArray(genericTender);
            if (!isArray) {
                tenders.push(genericTender);
            }
            else {
                tenders = genericTender;
            }

            for (var index = 0; index < tenders.length; index++) {
                tender = tenders[index];
                if (tender.guestaccountlocaltypeid.toLowerCase() === genericTenderId.toLowerCase() || (genertenderGroupID !== "" && (tender.guestaccountlocaltypeid.toLowerCase() === genertenderGroupID.toLowerCase()))) {
                    gtender = tender;
                    break;
                }
            }

            try {
                if (gtender) {
                    defaultName = gtender.name.toString();
                    if (gtender.exclusive) {
                        isExclusive = (gtender.exclusive.toLowerCase() === "true");
                    }
                }
            } catch (ex) {
                console.log(ex);
            }

        } catch (ex) {
            console.log(ex);
        }
        return isExclusive;
    };


    self.redeemOffer = function (redeem) {

        if (self.offerAvailablePopup !== null) {
            self.offerAvailablePopup.modal('hide');
        }

        if (redeem) {
            _iorderfast.command.send(new gaRedeemOfferCmd(self.availableOffers()[0]), function (data) {
                var result = JSON.parse(data);

                if (result.success.toLowerCase() === "true") {
                    self.offerApplied = true;
                    self.currentTender = self.availableOffers()[0];
                    self.currentTender.id = result.tenderid;
                    self.currentTender.model.amount(result.amountapplied);
                    self.currentTender.model.taxamount(result.taxamount);
                    self.currentTender.model.taxamount2(result.taxamount2);
                    self.currentTender.model.taxamount3(result.taxamount3);
                    self.currentTender.model.taxamount4(result.taxamount4);
                    self.applyPayment(true);
                }
            });
        }
    };

    self.loadBarcodeAccountTenders = function () {
        if (_iorderfast.customer.barcodeAccounts().length > 0) {
            for (var i = 0; i < _iorderfast.customer.barcodeAccounts().length; i++) {
                var barcodeAccount = _iorderfast.customer.barcodeAccounts()[i];
                var onTenderStack = false;

                // only add the barcode tender if it is not on the tender stack
                if (barcodeAccount.localtypeid) {
                    for (var t = 0; (t < self.tenderStack.length) && !onTenderStack; t++) {
                        onTenderStack = (self.tenderStack[t].model.hasOwnProperty("localtypeid")) && (self.tenderStack[t].model.localtypeid() === barcodeAccount.localtypeid);
                    }
                }

                if (!onTenderStack) {
                    self.availableTenders.push({ "name": barcodeAccount.typename, "type": barcodeAccount.usagetype });
                }
            }
        }
    };

    self.isTenderTypeAvailable = function (tenderType) {
        var found = false;
        $.each(self.availableTenders(), function (index, value) {
            if (value.type === tenderType) {
                found = true;
            }
        });
        return found;
    };

    self.loadTenderMedia = function () {

        if (self.currentTender !== null) {
            var tenderClip = self.findTenderClip(self.currentTender.tenderType);
            if (tenderClip !== null) {
                var usebasethemefolder = false;
                if (tenderClip.hasOwnProperty('usebasethemefolder')) {
                    usebasethemefolder = tenderClip.usebasethemefolder.toLowerCase() === 'true';
                }
                _iorderfast.nav.loadMedia((tenderClip.mediafolder + "/" + tenderClip.filename),
                    "tenderTarget",
                    tenderClip.script,
                    self.clipLoaded,
                    usebasethemefolder);
            }
        }
    };

    self.clipLoaded = function (mediaId, data) {
        $('#' + mediaId).append(data);
    };

    self.findTenderClip = function (tenderType) {
        var tenderClip = null;

        if ((tenderType !== undefined) ||
            (tenderType !== "")) {
            var clips = _iorderfast.assets.phaseManager.findPhaseClips();

            // look for the PAYMENTCLIP for the current tender
            for (var i = 0; (i < clips.length) && (tenderClip === null); i++) {
                if (clips[i].hasOwnProperty("PAYMENTCLIP")) {
                    for (var j = 0; j < clips[i].PAYMENTCLIP.length; j++) {
                        if (clips[i].PAYMENTCLIP[j].id === tenderType) {
                            tenderClip = clips[i].PAYMENTCLIP[j];
                        }
                    }
                }
            }
        }

        return tenderClip;
    };

    self.loadPayment = function (paymentId) {

        // find the payment and load it
        paymentId = String(paymentId);
        var found = false;
        for (var i = 0; i < _iorderfast.customer.paymentMethod().length && !found; i++) {
            if (_iorderfast.customer.paymentMethod()[i].id === paymentId) {
                self.selectedTender(_iorderfast.customer.paymentMethod()[i].tendertype);
                self.currentTender.loadSavedPayment(_iorderfast.customer.paymentMethod()[i]);
            }
        }
    };

    self.removePayment = function (paymentId) {

        var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
        processingProp.message = 'Updating payments...';
        var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);

        var friendlyName = "<SERVICE PAYMENT METHOD>";
        var index = -1;
        for (var i = 0; i < _iorderfast.customer.paymentMethod().length && index === -1; i++) {
            if (_iorderfast.customer.paymentMethod()[i].id === paymentId.toString()) {
                friendlyName = _iorderfast.customer.paymentMethod()[i].friendlyname;
                index = i;
            }
        }
        if (index > -1) {
            _iorderfast.customer.paymentMethod.splice(index, 1);
        }

        var guestaccountlocalid = "";
        if (typeof gaLocalAccount !== "undefined" && gaLocalAccount && gaLocalAccount.guestaccountlocalid) {
            guestaccountlocalid = gaLocalAccount.guestaccountlocalid;
        }
        var fundingData = [guestaccountlocalid, friendlyName];

        _iorderfast.command.send(new removePaymentCmd(paymentId, fundingData), function (data) {
            var result = JSON.parse(data);

            if (result.success.toLowerCase() === "true") {
                _iorderfast.customer.updatePaymentMethods(function () {
                    processingPopup.modal('hide');
                });
            } else {
                processingPopup.modal('hide');
            }

        });
    };

    self.submit = function () {
        self.disableButtons();

        if (self.tenderForm.valid() && self.ccFormValid() && self.loyaltyFormValid()) {
            _nex.mviFormValidation.valid();

            if (self.currentTender.preAuthRequired) {
                self.preAuthTender();
            } else {
                _iorderfast.tenderBehaviors.preProcessPayment(self.currentTender, function () {
                    self.processOrder();
                });
            }
        } else {
            _nex.mviFormValidation.valid();
            self.enableButtons();
        }

        //This is called a second time to make the fields show the required stuff. Not sure why the first call doesn't do that but probable something in the if above. 
        self.ccFormValid();
    };

    self.ccFormValid = function () {
        //Validate CC form 
        var ccFormValid = true;

        //If the credit tender is never selected this will not be defined. 
        if (typeof ccForm !== 'undefined') {
            ccForm.valid();
            ccFormValid = ccForm.valid();
        }
        return ccFormValid;
    };

    self.loyaltyFormValid = function () {
        var formIsValid = true;
        if (typeof loyaltyForm !== 'undefined') {
            loyaltyForm.valid();
            formIsValid = loyaltyForm.valid();
        }
        return formIsValid;
    };

    self.addLoyaltyCard = function () {
        var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
        processingProp.message = 'Looking up Loyalty Card';
        var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);

        var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
        messageProp.message = 'Card lookup failed';

        var cardtype;
        if (_iorderfast.assets.theme.paymentProfile.rewardsloyalty === "1") {
            cardtype = "LOYALTY";
        } else {
            cardtype = "LOYALTY2";
        }

        _iorderfast.command.send(new rewardsInquiryCmd(self.loyaltyCardNumber(), cardtype), function (data) {
            var _data = JSON.parse(data);

            processingPopup.modal('hide');

            if (_data.success) {
                if (_data.valid) {
                    self.loyaltyValid(true);
                    self.loyaltyCardBalance(_data.value);

                    self.nonPaymentTender = _iorderfast.tenderFactory.createTender('loyalty');
                    self.nonPaymentTender.model.cardNumber(self.loyaltyCardNumber());
                    self.nonPaymentTender.model.value(_data.value);
                    self.nonPaymentTender.model.amount(_data.amount);
                    self.nonPaymentTender.model.isRewards(true);
                    self.nonPaymentTender.model.cardType(cardtype);
                } else {
                    self.loyaltyValid(false);
                    _iorderfast.assets.popupManager.showPopup(messageProp);
                }
            } else {
                self.loyaltyValid(false);
                _iorderfast.assets.popupManager.showPopup(messageProp);
            }
        });

    };

    self.applyLoyaltyBalance = function () {
        var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
        processingProp.message = 'Applying Loyalty Card';
        var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);

        var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
        messageProp.message = 'Unable to apply loyalty balance to order.';

        var carType;
        if (_iorderfast.assets.theme.paymentProfile.rewardsloyalty === "1") {
            carType = "LOYALTY";
        } else {
            carType = "LOYALTY2";
        }

        self.selectedTender('loyalty');
        self.currentTender.model.cardNumber(self.loyaltyCardNumber());
        self.currentTender.model.isRewards(true);
        self.currentTender.model.cardType(carType);

        self.currentTender.preAuth(function (result) {
            processingPopup.modal('hide');

            if (result.success) {
                self.loyaltyAppliedToOrder(true);
                self.applyPayment(true);
            } else {
                self.loyaltyAppliedToOrder(false);
                self.applyPayment(false);
                _iorderfast.assets.popupManager.showPopup(messageProp);
            }
        });

    };


    self.preAuthTender = function (lastStackTenderValue) {
        var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
        if (self.currentTender.model.hasOwnProperty("isintenderstack") && self.currentTender.model.isintenderstack() === "true") {
            processingProp.message = "Verifying Account"; // do we want to kiosk text this?
        }
        else {
            processingProp.message = self.currentTender.preAuthMessage();
        }
        var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);

        self.currentTender.preAuth(function (result) {

            // stacked tender that is last in stack
            if (IsLastTenderInStack(lastStackTenderValue)) {
                processingPopup.modal('hide');
            }
            else if (IsStackTender()) {
                processingPopup.modal('show');
            }
            else {
                processingPopup.modal('hide');
            }

            if (result && result.success && result.success === "true") {

                //This will handle if a tender type auto discount was stuffed into the order. 
                //It will be a partial discount; a percent of the remaining loyalty value, not
                //the order amount.
                if (result.TENDER) {
                    for (var n = 0; n < result.TENDER.length; n++) {
                        if (result.hasOwnProperty("TENDER") && result.TENDER[n].hasOwnProperty("DISCOUNT")) {

                            var isTaxExempt = result.istaxexempt === "true" || result.TENDER[n].DISCOUNT.istaxexempt === "true";
                            var makeOrderTaxExempt = result.makeordertaxexempt === "true" || result.TENDER[n].DISCOUNT.makeordertaxexempt === "true";
                            var discount = _iorderfast.tenderFactory.createTender("discount");
                            discount.id = result.TENDER[n].tenderid;
                            discount.isTaxExempt = result.TENDER[n].DISCOUNT.istaxexempt;
                            discount.model.istaxexempt(result.TENDER[n].DISCOUNT.istaxexempt);
                            discount.makeOrderTaxExempt = result.TENDER[n].DISCOUNT.makeordertaxexempt;
                            discount.model.makeordertaxexempt(result.TENDER[n].DISCOUNT.makeordertaxexempt);
                            discount.model.taxamount(result.TENDER[n].DISCOUNT.taxamount);
                            discount.model.taxamount2(result.TENDER[n].DISCOUNT.taxamount2);
                            discount.model.taxamount3(result.TENDER[n].DISCOUNT.taxamount3);
                            discount.model.taxamount4(result.TENDER[n].DISCOUNT.taxamount4);
                            discount.model.amount(result.TENDER[n].DISCOUNT.totalamount);
                            discount.model.value(result.TENDER[n].DISCOUNT.value);
                            console.log("Discount value: " + result.TENDER[n].DISCOUNT.value);
                            discount.model.type(result.TENDER[n].DISCOUNT.type);
                            discount.model.name(result.TENDER[n].DISCOUNT.name);
                            if (result.TENDER[n].DISCOUNT.hasOwnProperty("RECEIPTTEXT")) {
                                discount.model.receiptText(result.TENDER[n].DISCOUNT.RECEIPTTEXT.text);
                                discount.model.receiptTextLanguage(result.TENDER[n].DISCOUNT.RECEIPTTEXT.languageid);
                            }
                            discount.relatedTenderId = result.TENDER[n].tenderid;
                            _iorderfast.checkoutTender.tenderStack.push(discount);

                            _iorderfast.checkoutTender.tenderReceipt.push({
                                "name": _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", discount.tenderType + "text", discount.model.name()),
                                "value": currency.formatAsDollars(result.TENDER[n].DISCOUNT.value, true),
                                "gadiscount": "false"
                            });
                            self.correctDisplayAmountsForTaxExempts(discount.model.taxamount(), discount.model.taxamount2(), discount.model.taxamount3(), discount.model.taxamount4(), !isTaxExempt, false, makeOrderTaxExempt);

                            var dpMessage = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
                            dpMessage.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "discountapplied", "A discount has been applied to your order.");
                            _iorderfast.assets.popupManager.showPopup(dpMessage);
                        }
                    }
                }

                if (self.currentTender !== null && result.AVAILABLETENDERS && result.AVAILABLETENDERS.AVAILABLETENDER) {
                    self._availableTenders = [];
                    self._selectedAvailableTenders = [];

                    var mealsPerTransaction = 1;
                    if (_iorderfast.assets.theme.system.mealspertransaction && _iorderfast.assets.theme.system.mealspertransaction) {
                        mealsPerTransaction = Number(_iorderfast.assets.theme.system.mealspertransaction);
                    }

                    var aTenders = objectToArray(result.AVAILABLETENDERS.AVAILABLETENDER);
                    for (var i = 0; i < aTenders.length; i++) {
                        var aTender = aTenders[i];
                        var mealCount = 0;
                        //ensure that the tender doesn't already exist on the order and decide whether or not to keep it in case of meal plan limits
                        if (_iorderfast.checkoutTender.tenderStack.length > 0) {
                            for (var j = 0; j < _iorderfast.checkoutTender.tenderStack.length && aTender != null; j++) {
                                if (_iorderfast.checkoutTender.tenderStack[j].model.availableTenders[0].id && _iorderfast.checkoutTender.tenderStack[j].model.availableTenders[0].id.length > 0) {
                                    if (aTender.id === _iorderfast.checkoutTender.tenderStack[j].model.availableTenders[0].id) {
                                        if (aTender.accounttype === 'Meals') {
                                            mealCount++;
                                            if (mealCount >= mealsPerTransaction && mealsPerTransaction !== 0) {
                                                console.log("available tender " + aTender.id + " is already on the order, skipping and moving to the next one");
                                                aTender = null;
                                            }
                                        }
                                        else {
                                            console.log("available tender " + aTender.id + " is already on the order, skipping and moving to the next one");
                                            aTender = null;
                                        }
                                    }
                                }
                            }
                        }

                        if (aTender != null) {
                            self._availableTenders.push(aTender);
                        }
                    }
                    if (!Array.isArray(self._availableTenders)) self._availableTenders = [self._availableTenders];

                    if (self._availableTenders.length > 0) {
                        if (self._availableTenders.length === 1 && self.currentTender.isAvailableTenderAuto === true) {
                            self._selectedAvailableTenders.push(self._availableTenders[0]);
                            self.addSelectedLoyalty();
                        } else {
                            var setPriorities = false;
                            var foundPriority = false;
                            var usedPriority = false;
                            var fullAmount = false;
                            var priorityString = '';
                            var priorityList = [];
                            var priorityAvailableTenders = [];

                            //get list of priority tenders
                            var paymentProfile = _iorderfast.assets.theme.paymentProfile;

                            var cardtype = self.currentTender.model.cardType().toLowerCase();
                            if (cardtype.toLowerCase() === "loyalty2") {
                                if (paymentProfile.LOYALTY2) {
                                    if (paymentProfile.LOYALTY2.setpriorities) {
                                        setPriorities = paymentProfile.LOYALTY2.setpriorities === 'true';
                                    }
                                    if (paymentProfile.LOYALTY2.tenderids) {
                                        priorityString = paymentProfile.LOYALTY2.tenderids;
                                    }
                                    if (paymentProfile.LOYALTY2.fullamountonly) {
                                        fullAmount = paymentProfile.LOYALTY2.fullamountonly === 'true';
                                    }
                                }
                            } else {
                                if (paymentProfile.LOYALTY) {
                                    if (paymentProfile.LOYALTY.setpriorities) {
                                        setPriorities = paymentProfile.LOYALTY.setpriorities === 'true';
                                    }
                                    if (paymentProfile.LOYALTY.tenderids) {
                                        priorityString = paymentProfile.LOYALTY.tenderids;
                                    }
                                    if (paymentProfile.LOYALTY.fullamountonly) {
                                        fullAmount = paymentProfile.LOYALTY.fullamountonly === 'true';
                                    }
                                }
                            }

                            if (setPriorities) {
                                if (priorityString) {
                                    priorityList = priorityString.split(',');
                                }

                                //search for priority tender
                                for (var k = 0; k < priorityList.length; k++) {
                                    for (var l = 0; l < self._availableTenders.length; l++) {
                                        if (self._availableTenders[l].id === priorityList[k].trim() && !foundPriority) {
                                            foundPriority = true;
                                            if (fullAmount) {
                                                //check to see if this tender can handle the full order
                                                if (self._availableTenders[l].accounttype.toLowerCase() === 'meals') {
                                                    if (self._availableTenders[l].mealequivamount) {
                                                        if (parseInt(self._availableTenders[l].mealequivamount) >= Number(_iorderfast.ordering.totals.amountdue().replace(/\$|\s/g, ''))) {
                                                            usedPriority = true;
                                                            priorityAvailableTenders.push(self._availableTenders[l]);
                                                            self._selectedAvailableTenders = priorityAvailableTenders;
                                                            self.addSelectedLoyalty();
                                                        }
                                                    } else {
                                                        //full meal will be able to handle the full order
                                                        usedPriority = true;
                                                        priorityAvailableTenders.push(self._availableTenders[l]);
                                                        self._selectedAvailableTenders = priorityAvailableTenders;
                                                        self.addSelectedLoyalty();
                                                    }
                                                } else {
                                                    if (self._availableTenders[l].balance && (parseInt(self._availableTenders[l].balance) >= Number(_iorderfast.ordering.totals.amountdue().replace(/\$|\s/g, '')))) {
                                                        usedPriority = true;
                                                        priorityAvailableTenders.push(self._availableTenders[l]);
                                                        self._selectedAvailableTenders = priorityAvailableTenders;
                                                        self.addSelectedLoyalty();
                                                    }
                                                }
                                            } else {
                                                usedPriority = true;
                                                priorityAvailableTenders.push(self._availableTenders[l]);
                                                self._selectedAvailableTenders = priorityAvailableTenders;
                                                self.addSelectedLoyalty();
                                            }
                                        }
                                    }
                                }
                            }

                            if (!setPriorities || !usedPriority) {
                                // show the popup
                                var popup = $.extend(true, {}, _iorderfast.assets.popupManager.availableTendersPopup);
                                if (!popup.hasOwnProperty("message")) {
                                    console.log("Available Tenders Popup Not Found", "");
                                }
                                else {
                                    $("#popup-available-tenders").attr("data-keyboard", "false");
                                    // show available tenders
                                    $("#popup-available-tenders").on("show.bs.modal", function (e) {
                                        var $target = e;
                                        var $tender = document.getElementById("tender1");
                                        var $noTender = document.getElementById("noTender");
                                        var $priorTenders = document.getElementsByClassName("tender_availabletender");
                                        $($noTender).hide();
                                        $($priorTenders).remove();

                                        if (!Array.isArray(self._availableTenders)) {
                                            self._availableTenders = [self._availableTenders];
                                        }
                                        if (self._availableTenders.length > 0) {

                                            var lastTenderDiv = $tender;
                                            for (var index = 0; index < self._availableTenders.length; index++) {
                                                var tenderDiv = $tender.cloneNode(true);
                                                var rewardContent = '';
                                                var mealText = _nex.assets.theme.getTextAttribute("PAYMENT", "availabletendermealstext", "Meals");
                                                var mealEquivText = _nex.assets.theme.getTextAttribute("PAYMENT", "availabletendermealsequivtext", "Meals ({0} Meal Equivalency)");
                                                if (self._availableTenders.indexOf(self._availableTenders[index]) !== -1) {
                                                    if (self._availableTenders[index].accounttype === 'Meals') {
                                                        if (self._availableTenders[index].mealequivamount && self._availableTenders[index].mealequivamount !== '') {
                                                            rewardContent = parseFloat(self._availableTenders[index].balance) + ' ' + mealEquivText.replace('{0}', currency.formatAsDollars(parseFloat(self._availableTenders[index].mealequivamount), true));
                                                        }
                                                        else {
                                                            rewardContent = parseFloat(self._availableTenders[index].balance) + ' ' + mealText;
                                                        }
                                                    }
                                                    else {
                                                        rewardContent = currency.formatAsDollars(parseFloat(self._availableTenders[index].balance), true);
                                                    }

                                                    var buttonText = self._availableTenders[index].name;
                                                    if (buttonText === '[DECLINING]') {
                                                        buttonText = _nex.assets.theme.getTextAttribute("PAYMENT", "decliningbalanceplan", "Declining Balance Plan");
                                                    }
                                                    else if (buttonText === '[MEALEQUIV]') {
                                                        buttonText = _nex.assets.theme.getTextAttribute("PAYMENT", "mealequivalencyplan", "Meal Equivalency Plan");
                                                    }
                                                    else if (buttonText === '[FULLMEAL]') {
                                                        buttonText = _nex.assets.theme.getTextAttribute("PAYMENT", "fullmealplan", "Full Meal Plan");
                                                    }
                                                    var discountText = null;
                                                    if (self._availableTenders[index].discountpercent !== '' || self._availableTenders[index].discountamount != '') {
                                                        discountText = _nex.assets.theme.getTextAttribute("PAYMENT", "availabletenderdiscounttext", "Discount(s):");
                                                        if (self._availableTenders[index].discountpercent) {
                                                            discountText = discountText + ' ' + self._availableTenders[index].discountpercent + '%';
                                                            if (self._availableTenders[index].discountamount) {
                                                                discountText = discountText + '|' + currency.formatAsDollars(parseFloat(self._availableTenders[index].discountamount), true);
                                                            }
                                                        }
                                                        else if (self._availableTenders[index].discountamount) {
                                                            discountText = discountText + ' ' + currency.formatAsDollars(parseFloat(self._availableTenders[index].discountamount), true);
                                                        } else {
                                                            discountText = '';
                                                        }
                                                    }

                                                    $(tenderDiv).children("input").attr("id", "checked-" + self._availableTenders[index].id);

                                                    $(tenderDiv).children("label").attr("id", self._availableTenders[index].id);
                                                    $(tenderDiv).children("label").attr("name", self._availableTenders[index].name);
                                                    $(tenderDiv).children("label").attr("index", index);
                                                    $(tenderDiv).children("label").attr("data-id", self._availableTenders[index].id);
                                                    $(tenderDiv).children("label").attr("onclick", "_iorderfast.checkoutTender.rewardClickAvailableTender('" + self._availableTenders[index].id + "');");
                                                    $(tenderDiv).children("label").find("#tenderText").text(buttonText);
                                                    if (discountText) {
                                                        $(tenderDiv).children("label").find("#tenderDiscount").text(discountText);
                                                    }
                                                    else {
                                                        $(tenderDiv).children("label").find("#tenderDiscount").remove();
                                                    }
                                                    $(tenderDiv).children("label").find("#tenderAmount").text(rewardContent);
                                                    $(tenderDiv).children("label").removeAttr('disabled');
                                                    $(tenderDiv).children("label").removeClass("disabledTender");

                                                    $(tenderDiv).children("input").prop("checked", false);

                                                    $(tenderDiv).attr("id", "tender_availabletender" + index.toString());
                                                    $(tenderDiv).addClass("tender_availabletender");
                                                    $(tenderDiv).addClass("check");
                                                    $(tenderDiv).insertAfter(lastTenderDiv);
                                                    $(tenderDiv).show();

                                                    lastTenderDiv = $(tenderDiv);
                                                }
                                            }
                                            $($tender).hide();
                                        }
                                        else {
                                            $noTender.show();
                                        }

                                    });

                                    popup.message = _nex.assets.theme.getTextAttribute("PAYMENT", "hastendersmessage", "Select Your Loyalty Option");
                                    if (popup.hasOwnProperty("description")) {
                                        popup.description = _nex.assets.theme.getTextAttribute("PAYMENT", "hastendersdescription", "Select an option to use an available balance.");
                                    }

                                    if (popup.hasOwnProperty("amount")) {
                                        var balanceText = _nex.assets.theme.getTextAttribute("PAYMENT", "availabletenderbalance", "Remaining Balance: {0}");
                                        var amountText = currency.formatAsDollars(parseFloat(self.currentTender.model.amountDue()), true);
                                        balanceText = balanceText.replace('{0}', amountText);
                                        popup.amount = balanceText;
                                    }
                                }

                                popup.buttons[0].clickEvent = "_iorderfast.checkoutTender.addSelectedLoyalty();"; // add the tender and process the order with it
                                popup.buttons[1].text = _nex.assets.theme.getTextAttribute("PAYMENT", "availabletenderok", "OK");
                                popup.buttons[1].clickEvent = "_iorderfast.checkoutTender.cancelClickAvailableTenders();";
                                popup.buttons[1].text = _nex.assets.theme.getTextAttribute("PAYMENT", "availabletendercancel", "CANCEL");

                                $("#okTender").prop('disabled', true);
                                $('#okTender').addClass('btn-disabled');
                                _iorderfast.assets.popupManager.showPopup(popup);
                            }
                        }
                    }
                }
                else if (self.currentTender !== null) {
                    var isUsed = false;
                    if (self.currentTender.model.exclusive && self.currentTender.model.exclusive() === 'true' && !IsStackTender()) {
                        for (var t = 0; t < self.tenderStack.length && !isUsed; t++) {
                            if (self.currentTender.model.localtypeid && self.tenderStack[t].model.hasOwnProperty("localtypeid")) {
                                isUsed = (self.currentTender.model.localtypeid() === self.tenderStack[t].model.localtypeid());
                            }
                        }
                    }

                    if (self.currentTender.availableBalance() > 0 && !isUsed) {
                        if (self.currentTender.model.promptreasoncode && self.currentTender.model.promptreasoncode() && !IsStackTender()) {
                            HandleReasonCodeSelection(self.currentTender.model.localtypeid());
                        }
                        else {
                            self.UpdateClientWithCurrentTender();
                        }
                    } else {
                        // show $0.00 balance message

                        var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
                        // show the error popup only for the last tender in a tender stack
                        if (self.currentTender.model.hasOwnProperty("isintenderstack") && self.currentTender.model.isintenderstack() === "true" && lastStackTenderValue !== undefined && lastStackTenderValue === true) {
                            messageProp.message = self.currentTender.preAuthError();
                            _iorderfast.assets.popupManager.showPopup(messageProp);
                        }
                        // show the error popup only for the last tender in a tender stack
                        else if (!self.currentTender.model.hasOwnProperty("isintenderstack") || (self.currentTender.model.hasOwnProperty("isintenderstack") && self.currentTender.model.isintenderstack() === "false")) {
                            // if the balanced returned as zero due to all items being exempt from the tender, display the appropriate message
                            if ((result.hasOwnProperty("DECINCINQUIRY") && result.DECINCINQUIRY.hasOwnProperty("alltendereditemsexempt") && result.DECINCINQUIRY.alltendereditemsexempt === "true") ||
                                (result.hasOwnProperty("VOUCHERINQUIRY") && result.VOUCHERINQUIRY.hasOwnProperty("alltendereditemsexempt") && result.VOUCHERINQUIRY.alltendereditemsexempt === "true") ||
                                (result.hasOwnProperty("BARCODEINQUIRY") && result.BARCODEINQUIRY.hasOwnProperty("alltendereditemsexempt") && result.BARCODEINQUIRY.alltendereditemsexempt === "true")) {
                                messageProp.message = self.currentTender.preAuthAllExemptMessage();
                            }
                            else {
                                messageProp.message = self.currentTender.preAuthError();
                            }
                            _iorderfast.assets.popupManager.showPopup(messageProp);
                        }
                        // remove the tender
                        self.applyPayment(false);
                    }
                }
            }
            else {
                // show error popup
                self.applyPayment(false, true);
                var errorProp = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
                // show the error popup only for the last tender in a tender stack

                var displayMessageAndEnableButtons = false;

                if (IsLastTenderInStack(lastStackTenderValue)) {
                    displayMessageAndEnableButtons = true;
                }
                else if (IsStackTender()) {
                    displayMessageAndEnableButtons = false;
                }
                else {
                    displayMessageAndEnableButtons = true;

                }

                if (displayMessageAndEnableButtons) {
                    errorProp.message = _iorderfast.assets.theme.getTextAttribute("LOYALTYPAYMENTWEB", "loyaltynotendersfound", result.message);
                    _iorderfast.assets.popupManager.showPopup(errorProp);
                    self.enableButtons();
                }
            }
        });
    };

    self.UpdateClientWithCurrentTender = function () {

        if (self.currentTender.isFinal) {
            // wait for the popup to close before applying the payment.
            self.UpdateTaxTotalsForPreAuth();
            self.applyPayment(true);
        } else {
            var yesNo = $.extend(true, {}, _iorderfast.assets.popupManager.yesNoPopup);
            yesNo.message = self.currentTender.preAuthResponse();
            yesNo.buttons[0].clickEvent = " _iorderfast.checkoutTender.UpdateTaxTotalsForPreAuth(); _iorderfast.checkoutTender.applyPayment(true);";
            yesNo.buttons[1].clickEvent = "_iorderfast.checkoutTender.applyPayment(false)";
            var yesNoPopup = _iorderfast.assets.popupManager.showPopup(yesNo);
        }
    };

    self.UpdateTaxTotalsForPreAuth = function () {
    };

    self.cancelClickAvailableTenders = function () {
        self._availableTenders = [];
        self._selectedAvailableTenders = [];
        self.enableButtons();
    };

    self.rewardClickAvailableTender = function (availableTenderId) {
        var selectedAvailableTender = null;

        if (Array.isArray(self._availableTenders)) {
            for (x = 0; x < self._availableTenders.length; x++) {
                if (self._availableTenders[x].id == availableTenderId) {
                    selectedAvailableTender = self._availableTenders[x];
                    break;
                }
            }
        }
        else {
            if (self._availableTenders.id == availableTenderId) {
                selectedAvailableTender = self._availableTenders;
            }
        }

        var id = selectedAvailableTender.id;
        var accountType = selectedAvailableTender.accounttype;
        var balance = selectedAvailableTender.balance;

        if (accountType && accountType.toLowerCase() !== 'meals' && balance && (balance === "0.00" || balance == "0")) {
            event.stopPropagation();
            event.cancelBubble = true;
            return false;
        }

        var index = $.grep(self._selectedAvailableTenders, function (obj) { return obj.id === id; })[0];
        if (index == -1 || index === undefined) {
            self._selectedAvailableTenders.push(selectedAvailableTender);
            $('#' + id).parent().addClass('tenderSelected');
            $('#checked-' + id).prop('checked', true);
            $('#okTender').prop('disabled', false);
            $('#okTender').removeClass('btn-disabled');
            self.uncheckTenders(id);
        } else {
            self.uncheckTenders(null);
            $('#okTender').prop('disabled', true);
            $('#okTender').addClass('btn-disabled');
        }
    };

    self.uncheckTenders = function (tenderIdToSave) {
        $(".tender-item").each(function () {
            var tenderId = $(this).attr('data-id');
            if (tenderId !== tenderIdToSave) {
                var checkTender = $.grep(self._selectedAvailableTenders, function (obj) { return obj.id === tenderId; })[0];
                if (checkTender !== -1 && checkTender !== undefined) {
                    self._selectedAvailableTenders.splice(checkTender, 1);
                }
                $('#checked-' + tenderId).prop('checked', false);
                $('#' + tenderId).parent().removeClass('tenderSelected');
            }
        });
    };


    self.addSelectedLoyalty = function () {
        var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
        $("#popup-processing").attr("data-keyboard", "false");
        processingProp.message = 'Applying Loyalty Card';
        var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);
        self.currentTender.model.availableTenders = self._selectedAvailableTenders.slice();
        _iorderfast.command.send(new loyaltyInquiryCmd(self.currentTender, _iorderfast.customer.toObject(), "ProcessAvailableTenders"), function (data) {
            var result = JSON.parse(data);
            if (result.success == 'true') {
                if (result.TENDER) {
                    for (var n = 0; n < result.TENDER.length; n++) {
                        if (result.hasOwnProperty("TENDER") && result.TENDER[n].hasOwnProperty("DISCOUNT")) {

                            var isTaxExempt = result.istaxexempt === "true" || result.TENDER[n].DISCOUNT.istaxexempt === "true";
                            var makeOrderTaxExempt = result.makeordertaxexempt === "true" || result.TENDER[n].DISCOUNT.makeordertaxexempt === "true";
                            var discount = _iorderfast.tenderFactory.createTender("discount");
                            discount.id = result.TENDER[n].tenderid;
                            discount.isTaxExempt = result.TENDER[n].DISCOUNT.istaxexempt;
                            discount.model.istaxexempt(result.TENDER[n].DISCOUNT.istaxexempt);
                            discount.makeOrderTaxExempt = result.TENDER[n].DISCOUNT.makeordertaxexempt;
                            discount.model.makeordertaxexempt(result.TENDER[n].DISCOUNT.makeordertaxexempt);
                            discount.model.taxamount(result.TENDER[n].DISCOUNT.taxamount);
                            discount.model.taxamount2(result.TENDER[n].DISCOUNT.taxamount2);
                            discount.model.taxamount3(result.TENDER[n].DISCOUNT.taxamount3);
                            discount.model.taxamount4(result.TENDER[n].DISCOUNT.taxamount4);
                            discount.model.amount(result.TENDER[n].DISCOUNT.totalamount);
                            discount.model.value(result.TENDER[n].DISCOUNT.value);
                            console.log("Discount value: " + result.TENDER[n].DISCOUNT.value);
                            discount.model.type(result.TENDER[n].DISCOUNT.type);
                            discount.model.name(result.TENDER[n].DISCOUNT.name);
                            if (result.TENDER[n].DISCOUNT.hasOwnProperty("RECEIPTTEXT")) {
                                discount.model.receiptText(result.TENDER[n].DISCOUNT.RECEIPTTEXT.text);
                                discount.model.receiptTextLanguage(result.TENDER[n].DISCOUNT.RECEIPTTEXT.languageid);
                            }
                            discount.relatedTenderId = result.TENDER[n].tenderid;
                            _iorderfast.checkoutTender.tenderStack.push(discount);

                            _iorderfast.checkoutTender.tenderReceipt.push({
                                "name": _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", discount.tenderType + "text", discount.model.name()),
                                "value": currency.formatAsDollars(result.TENDER[n].DISCOUNT.value, true),
                                "gadiscount": "false"
                            });
                            self.correctDisplayAmountsForTaxExempts(discount.model.taxamount(), discount.model.taxamount2(), discount.model.taxamount3(), discount.model.taxamount4(), !isTaxExempt, false, makeOrderTaxExempt);
                        }
                    }
                }

                self.currentTender.id = result.tenderid;
                self.currentTender.model.value(result.value);
                self.currentTender.model.amount(result.amountapplied);
                self.currentTender.model.istaxexempt(result.istaxexempt);
                self.currentTender.isTaxExempt = result.istaxexempt == "true";
                self.currentTender.model.taxamount(Number(result.taxamount));
                self.currentTender.model.taxamount2(Number(result.taxamount2));
                self.currentTender.model.taxamount3(Number(result.taxamount3));
                self.currentTender.model.taxamount4(Number(result.taxamount4));

                if (result.hasOwnProperty("paid")) {
                    self.currentTender.isPaid = (result.paid.toString().toLowerCase() === "true");
                }
            }
            self.loyaltyAppliedToOrder(true);
            self.applyPayment(true);
            processingPopup.modal('hide');
        });
    };

    self.cardAlreadyUsed = function (cardNumber) {

        var isUsed = false;

        for (var i = 0; i < self.tenderStack.length && !isUsed; i++) {
            var allowSameCard = false;
            if (self.tenderStack[i].tenderType === "loyalty" || self.tenderStack[i].tenderType === "loyalty2") {
                allowSameCard = self.tenderStack[i].model.allowSameCard();
            }
            if (self.tenderStack[i].model.hasOwnProperty("cardNumber")) {
                isUsed = ((cardNumber == self.tenderStack[i].model.cardNumber()) && !allowSameCard);
            }
        }

        return isUsed;
    };

    self.gaDiscountAlreadyApplied = function (gaType) {

        var isApplied = false;

        for (var i = 0; i < self.tenderStack.length; i++) {
            if (self.tenderStack[i].tenderType == "discount" && self.tenderStack[i].model.associatedGuestAccount() == gaType) {
                isApplied = true;
                break;
            }
        }
        return isApplied;
    };

    // This method takes in taxamount, taxamount2, taxamount3, and taxamount4 for tender types that should be tax exempt like a tax exempt
    // discount or all rewards. It then manipulates the salestax, salestax2, salestax3, salestax4, and total to display correctly. (UI manipulations only)
    self.correctDisplayAmountsForTaxExempts = function (tax, tax2, tax3, tax4, updateExemptTax, isRefund, makeOrderTaxExempt) {
        tax = !makeOrderTaxExempt ? Number(tax.toString().replace(/[^0-9\.]+/g, "")) : 0;
        tax2 = !makeOrderTaxExempt ? Number(tax2.toString().replace(/[^0-9\.]+/g, "")) : 0;
        tax3 = !makeOrderTaxExempt ? Number(tax3.toString().replace(/[^0-9\.]+/g, "")) : 0;
        tax4 = !makeOrderTaxExempt ? Number(tax4.toString().replace(/[^0-9\.]+/g, "")) : 0;

        var subtotalSalesTax = !makeOrderTaxExempt ? Number(_iorderfast.ordering.totals.salestax().replace(/[^0-9\.]+/g, "")) : 0;
        var subtotalSalesTax2 = !makeOrderTaxExempt ? Number(_iorderfast.ordering.totals.salestax2().replace(/[^0-9\.]+/g, "")) : 0;
        var subtotalSalesTax3 = !makeOrderTaxExempt ? Number(_iorderfast.ordering.totals.salestax3().replace(/[^0-9\.]+/g, "")) : 0;
        var subtotalSalesTax4 = !makeOrderTaxExempt ? Number(_iorderfast.ordering.totals.salestax4().replace(/[^0-9\.]+/g, "")) : 0;
        var subtotal = Number(_iorderfast.ordering.totals.subtotal().replace(/[^0-9\.]+/g, ""));
        var amountDue = !makeOrderTaxExempt ? Number(_iorderfast.ordering.totals.amountdue().replace(/[^0-9\.]+/g, "")) : subtotal;
        var exemptTax = Number(_iorderfast.ordering.totals.exempttaxamount().replace(/[^0-9\.]+/g, ""));

        if (isRefund !== undefined && isRefund === true) {
            subtotalSalesTax = subtotalSalesTax + tax;
            subtotalSalesTax2 = subtotalSalesTax2 + tax2;
            subtotalSalesTax3 = subtotalSalesTax3 + tax3;
            subtotalSalesTax4 = subtotalSalesTax4 + tax4;
            amountDue = amountDue + tax + tax2 + tax3 + tax4;
            exemptTax = exemptTax - tax - tax2 - tax3 - tax4;
        }
        else {
            subtotalSalesTax = subtotalSalesTax - tax;
            subtotalSalesTax2 = subtotalSalesTax2 - tax2;
            subtotalSalesTax3 = subtotalSalesTax3 - tax3;
            subtotalSalesTax4 = subtotalSalesTax4 - tax4;
            amountDue = amountDue - tax - tax2 - tax3 - tax4;
            exemptTax = exemptTax + tax + tax2 + tax3 + tax4;
        }

        _iorderfast.ordering.totals.salestax(currency.formatAsDollars(subtotalSalesTax, true));
        _iorderfast.ordering.totals.salestax2(currency.formatAsDollars(subtotalSalesTax2, true));
        _iorderfast.ordering.totals.salestax3(currency.formatAsDollars(subtotalSalesTax3, true));
        _iorderfast.ordering.totals.salestax4(currency.formatAsDollars(subtotalSalesTax4, true));
        _iorderfast.ordering.totals.amountdue(currency.formatAsDollars(amountDue, true));
        if (updateExemptTax) {
            _iorderfast.ordering.totals.exempttaxamount(currency.formatAsDollars(exemptTax), true);
        }

        self.showSalesTax1 = (subtotalSalesTax !== 0);
        self.showSalesTax2 = (subtotalSalesTax2 !== 0);
        self.showSalesTax3 = (subtotalSalesTax3 !== 0);
        self.showSalesTax4 = (subtotalSalesTax4 !== 0);
    };

    self.applyPayment = function (apply, failedInquiry, keepRollingBack) {

        var tenderToCheck = self.currentTender;
        var isintenderstack = false;
        var nexttenderinstack = "100";
        var stackrequiredtender = false;
        if (IsStackTender()) {
            isintenderstack = self.currentTender.model.isintenderstack() === "true";
            nexttenderinstack = self.currentTender.model.nexttenderinstack();
            stackrequiredtender = self.currentTender.model.stackrequiredtender() === "true";
        }

        if (apply) {
            self.tenderStack.push(self.currentTender);
            if (self.currentTender.tenderType == "discount") {
                self.tenderReceipt.push({
                    "name": _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", self.currentTender.tenderType + "text", ko.isObservable(self.currentTender.model.name) ? self.currentTender.model.name() : self.currentTender.name),
                    "value": currency.formatAsDollars(self.currentTender.value(), true),
                    "gadiscount": "true",
                    "tenderId": self.currentTender.id
                });
            }
            else if (self.currentTender.model && typeof self.currentTender.model.usagetype === "function" && self.currentTender.model.usagetype() == "rewardsonly") {
                self.tenderReceipt.push({
                    "name": _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", self.currentTender.tenderType + "text", ko.isObservable(self.currentTender.model.name) ? self.currentTender.model.name() : self.currentTender.name),
                    "value": currency.formatAsDollars(Number(self.currentTender.details.value), true),
                    "gadiscount": "false",
                    "tenderId": self.currentTender.id
                });
                self.correctDisplayAmountsForTaxExempts(self.currentTender.model.taxamount(), self.currentTender.model.taxamount2(), self.currentTender.model.taxamount3(), self.currentTender.model.taxamount4(), self.currentTender.model.istaxexempt() !== "true", false, self.currentTender.model.makeordertaxexempt() === "true");
            }
            else if ((self.currentTender.tenderType === 'loyalty' || self.currentTender.tenderType === 'loyalty2') && self.currentTender.model.availableTenders.length > 0) {
                self.tenderReceipt.push({
                    "name": self.currentTender.model.availableTenders[0].name,
                    "value": currency.formatAsDollars(self.currentTender.model.value(), true),
                    "gadiscount": "false",
                    "tenderId": self.currentTender.id
                });
                self.correctDisplayAmountsForTaxExempts(self.currentTender.model.taxamount(), self.currentTender.model.taxamount2(), self.currentTender.model.taxamount3(), self.currentTender.model.taxamount4(), self.currentTender.model.istaxexempt() !== "true", false, self.currentTender.model.makeordertaxexempt() === "true");
            }
            else {
                self.tenderReceipt.push({
                    "name": _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", self.currentTender.tenderType + "text", ko.isObservable(self.currentTender.model.name) ? self.currentTender.model.name() : self.currentTender.name),
                    "value": currency.formatAsDollars(self.currentTender.amountApplied(), true),
                    "gadiscount": "false",
                    "tenderId": self.currentTender.id
                });
                self.correctDisplayAmountsForTaxExempts(self.currentTender.model.taxamount(), self.currentTender.model.taxamount2(), self.currentTender.model.taxamount3(), self.currentTender.model.taxamount4(), self.currentTender.model.istaxexempt() !== "true", false, self.currentTender.model.makeordertaxexempt() === "true");
            }
            if (self.currentTender.tenderType != "discount") {
                self.currentTender = null;
                self.unloadCurrentTender();
                self.loadAvailableTenders();
                self.loadTenderMedia();
            }
        }
        else {
            // send a message to remove the tender
            if (self.currentTender !== null) {
                for (var ten = 0; ten < self.tenderStack.length; ten++) {
                    var tenderItem = self.tenderStack[ten];
                    if (discountTender.prototype.isPrototypeOf(tenderItem) === true) {
                        tenderItem.remove();
                        _iorderfast.checkoutTender.tenderStack.splice(ten, 1);
                    }
                }

                if (self.currentTender.tenderType == "decliningbalance" || self.currentTender.tenderType == "incliningbalance" || self.currentTender.tenderType == "open" || self.currentTender.tenderType == "voucher") {
                    var t = self.tenderReceipt().length;
                    while (t--) {
                        if (self.tenderReceipt()[t].gadiscount == "true") {
                            self.tenderReceipt.remove(self.tenderReceipt()[t]);
                            break;
                        }
                    }
                }

                // Remove tender as an option if the inquiry failed
                if (_iorderfast.customer.isThirdPartySSO() === true) {
                    if (failedInquiry && (self.currentTender.tenderType === "loyalty" || self.currentTender.tenderType === "loyalty2")) {
                        self.temporarilyUnavailableTenders.push(self.currentTender.tenderType);
                    }
                }

                if (self.currentTender.tenderType != "decliningbalance" && self.currentTender.tenderType != "incliningbalance" && self.currentTender.tenderType != "open" && self.currentTender.tenderType != "voucher") {
                    self.unloadCurrentTender();
                    self.loadAvailableTenders();
                    self.loadTenderMedia();
                }
                if (self.currentTender !== null) {
                    self.currentTender.remove();
                }

                self.currentTender = null;
            }
        }

        // determine if there is still a balance
        var amountDue = _iorderfast.ordering.totals.amountdue().replace(/\$|\s/g, '');
        var exemptTaxAmount = _iorderfast.ordering.totals.exempttaxamount().replace(/\$|\s/g, '');

        // Why are we adding the taxes back in? Great question! For a tax exempt discount or reward,
        // we don't show the tax savings in the UI so we need to remove the the tax exempt amount 
        // from salestax, salestax2, salestax3, salestax4, and total (amountdue) so that the numbers in the UI all work out
        // correctly. However since amountdue is also used to calculate the balance, we need to add
        // taxes back in so the remaining math is right. Otherwise the tax on the tax exempt discount
        // or reward is removed twice. TMYK! This is for non tax exempt tenders.
        var balance = Number(amountDue) + Number(exemptTaxAmount);
        for (var i = 0; i < self.tenderStack.length; i++) {
            balance -= self.tenderStack[i].amountApplied();
        }

        balance = correctMathError(balance);

        if (balance <= 0 && (keepRollingBack === undefined || keepRollingBack === false)) {
            if (apply && isintenderstack && !stackrequiredtender) {
                // order has been fully funded, lets check the required tender
                self.GetRequiredTenderInStack(tenderToCheck);
            }
            else {
                self.processOrder();
            }

        } else {
            self.showBalance((self.tenderStack.length > 0));
            self.balancedue(currency.formatAsDollars(balance, true));

            if (apply && isintenderstack) {
                // a partially funded order passed inquiry on a tender in a tender stack, lets get the next tender
                self.ProcessNextTender(tenderToCheck, nexttenderinstack, stackrequiredtender);
            }
            else if (!apply && isintenderstack && !stackrequiredtender && keepRollingBack === undefined) {
                // a partially funded order failed inquiry on a unrequired tender in a tender stack, lets get the next tender
                self.ProcessNextTender(tenderToCheck, nexttenderinstack, stackrequiredtender);
            }
            else if (!apply && isintenderstack) {
                // a partially funded order failed inquiry on the required tender in a tender stack, lets roll back the tender stack
                self.RollBackTenderTenderStack(tenderToCheck);
            }
        }
        self.enableButtons();
    };

    self.ProcessNextTender = function (tenderToCheck, nexttenderinstack, stackrequiredtender) {
        if (!stackrequiredtender && nexttenderinstack !== "-1" && nexttenderinstack !== "") {
            _iorderfast.command.send(new RetrieveNextTenderInStackCmd(tenderToCheck, nexttenderinstack, stackrequiredtender), function (data) {
                var result = JSON.parse(data);
                var success = (result.success === "true");
                if (success) {
                    BuildCurrentTender(result);
                    self.currentTender.DontAddAutoDiscount = true;
                    nexttenderinstack = self.currentTender.model.nexttenderinstack();
                    if (self.currentTender.preAuthRequired) {
                        self.preAuthTender(nexttenderinstack === "-1" || nexttenderinstack === "");
                    }
                }
            });
        }
    };

    self.RollBackTenderTenderStack = function (tenderToCheck) {
        _iorderfast.command.send(new RollBackTenderInStackCmd(tenderToCheck), function (data) {
            var result = JSON.parse(data);
            var success = (result.success === "true");
            if (success) {
                if (result.LOCALACCOUNT !== undefined) {
                    BuildCurrentTender(result);
                    self.currentTender.id = result.tenderid;
                    self.currentTender.relatedTenderId = result.tenderid;
                    UpdateCurrentTenderTaxes(self.currentTender, result.tax1, result.tax2, result.tax3, result.tax4);
                    self.applyPayment(false, false, true);
                    RemoveTenderFromReceipt(result.tenderid);
                }
            }
        });
    };

    self.GetRequiredTenderInStack = function (tenderToCheck) {
        _iorderfast.command.send(new GetRequiredTenderInStackCmd(tenderToCheck), function (data) {
            var result = JSON.parse(data);
            var success = (result.success === "true");
            if (success) {
                BuildCurrentTender(result);
                self.ValidateRequiredTender();
            }
        });
    };

    self.ValidateRequiredTender = function () {
        if (self.currentTender !== null) {
            self.currentTender.SkipAdding = true;
            self.currentTender.preAuth(function (result) {
                var success = (result.success === "true" && result.DECINCINQUIRY.decincbalanceavailable == "true");
                if (!success) {
                    self.ShowFailedRequiredTenderMessage();
                    self.RollBackTenderTenderStack(self.currentTender);
                }
                else {
                    self.currentTender = null;
                    self.processOrder();
                }
            });
        } else {
            self.currentTender = null;
            self.processOrder();
        }
    };

    self.ShowFailedRequiredTenderMessage = function () {
        var processingProp = $("#popup-processing");
        processingProp.modal('hide');

        var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
        messageProp.message = self.currentTender.preAuthError();
        _iorderfast.assets.popupManager.showPopup(messageProp);
    };



    self.orderFailed = function () {
        if (_nex.context === 'mobileApp') {
            // setting fulfillmentDate needs to be done twice to get set properly  ¯\_(ツ)_/¯
            _iorderfast.checkoutService.fulfillmentDate(_iorderfast.mobileAppFulfillmentDate);
            _iorderfast.checkoutService.fulfillmentDate(_iorderfast.mobileAppFulfillmentDate);
        }

        var apopup;
        if (_iorderfast.ordering.order.status && _iorderfast.ordering.order.status !== "failed" &&
            _nex.assets.theme.system.allowalttimeslotprompting && _nex.assets.theme.system.allowalttimeslotprompting.toLowerCase() === 'true') {
            apopup = $.extend(true, {}, _iorderfast.assets.popupManager.alternateTimeSlotPrompt);
            var popupHtmlExist = $('#' + apopup.name);
            if (popupHtmlExist.length > 0) {
                if (_iorderfast.ordering.order.status === "timeslotalternatesavailable") {
                    apopup.message = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "unavailableheader", "Order Time Unavailable");
                    apopup.description = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "newtimes", "We're sorry, your selected order time has expired. Would you like to select a new time?");
                    apopup.buttons[0].hidden = false;
                } else {
                    if (_iorderfast.ordering.order.status === "timeslotsavailablefordifferentorder") {
                        apopup.message = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "unavailableheader", "Order Time Unavailable");
                        apopup.description = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "notimesrestart", "We're sorry, your selected order time has expired.");
                        apopup.buttons[0].hidden = true;
                    } else {
                        apopup.message = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "expiredheader", "Order Time Expired");
                        apopup.description = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "notimes", "Your selected order time has expired and there are no available times remaining today.");
                        apopup.buttons[0].hidden = true;
                    }
                }
            } else {
                apopup = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
                if ((_iorderfast.ordering.processingerror.trim() || "") === "") {
                    apopup.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "processingerror", "Sorry, unable to process your order at this time.");
                }
                else {
                    apopup.message = _iorderfast.ordering.processingerror.trim();
                    _iorderfast.ordering.processingerror = "";
                }
            }
        } else {
            apopup = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
            if ((_iorderfast.ordering.processingerror.trim() || "") === "") {
                apopup.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "processingerror", "Sorry, unable to process your order at this time.");
            }
            else {
                apopup.message = _iorderfast.ordering.processingerror.trim();
                _iorderfast.ordering.processingerror = "";
            }
        }

        _iorderfast.assets.popupManager.showPopup(apopup);

        // remove last tender on the stack
        if (self.currentTender !== null) {
            var lastTender = self.tenderStack.pop();
            if (lastTender !== undefined) {
                lastTender.remove();
            }
        }

        //renable submit button on orderfailure
        self.enableButtons();
    };

    //call this from timeslot thingy
    self.reSubmit = function () {
        var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
        processingProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "processingpayment", "Processing your order...");
        processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);

        var fulfillment = "";
        if (_nex.context === "mobileApp") {
            fulfillment = _iorderfast.mobileAppFulfillmentDate + " " + _iorderfast.mobileAppFulfillmentTime;
        }
        else {
            fulfillment = _iorderfast.checkoutService.fulfillmentDate() + " " + _iorderfast.checkoutService.fulfillmentTime();
        }

        var customerData = self.lastcustomerData;
        var serviceData = self.lastserviceData;
        var tenders = self.lasttenders;
        var nonpaymenttenders = self.lastnonpaymenttenders;

        // refractor to allow for non payment tender
        self.completeorder(fulfillment, customerData, serviceData, tenders, nonpaymenttenders, null, function (success) {
            console.log("complete order success: " + success);
            console.log("order status: " + _iorderfast.ordering.order.status);

            // necessary for manual charge
            if (processingPopup === null || processingPopup === undefined || $('#popup-processing').is(':hidden')) {
                var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
                processingProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "processingpayment", "Processing your order...");
                processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);
            }


            // complete processing one the modal dialog is closed
            processingPopup.on('hidden.bs.modal', function (e) {
                if (_iorderfast.ordering.order.status.toLowerCase() === "success") {
                    if (_nex.context === "mobileApp") {
                        window.ReactNativeWebView.postMessage(JSON.stringify({ command: "COMPLETE_ORDER" }));
                    }
                    else {
                        _iorderfast.complete.start();
                    }

                    // refresh payment methods
                    _iorderfast.customer.updatePaymentMethods();

                } else {
                    // show popup
                    // order failed
                    self.orderFailed();
                    if (callback && callback !== undefined) {
                        callback(false);
                    }
                }
            });

            processingPopup.modal('hide');
        });
    };


    self.processOrder = function (processingPopup, callback) {
        // this check is done for paypal since the processing popup is already being shown in paypal code
        if (processingPopup === null || processingPopup === undefined || $('#popup-processing').is(':hidden')) {
            var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
            processingProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "processingpayment", "Processing your order...");
            processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);
        }

        var customerData = _iorderfast.customer.toObject();
        var serviceData = _iorderfast.checkoutService.toObject();

        if (self.currentTender !== null) {
            self.tenderStack.push(self.currentTender);
        }

        var tenders = [];

        for (var i = 0; i < self.tenderStack.length; i++) {
            tenders.push(self.tenderStack[i].toObject());
        }

        var fulfillment = "";
        if (_nex.context === "mobileApp") {
            fulfillment = _iorderfast.mobileAppFulfillmentDate + " " + _iorderfast.mobileAppFulfillmentTime;
        }
        else {
            fulfillment = _iorderfast.checkoutService.fulfillmentDate() + " " + _iorderfast.checkoutService.fulfillmentTime();
        }

        var nonpaymenttenders = [];
        if (self.loyaltyAppliedToOrder() === false && self.loyaltyValid()) {
            nonpaymenttenders.push(self.nonPaymentTender.toObject());
        }

        self.lastcustomerData = customerData;
        self.lastserviceData = serviceData;
        self.lasttenders = tenders;
        self.lastnonpaymenttenders = nonpaymenttenders;
        self.autosubmitzerodollarorders = _iorderfast.assets.theme.system.autosubmitzerodollarorders;

        // refractor to allow for non payment tender
        self.completeorder(fulfillment, customerData, serviceData, tenders, nonpaymenttenders, self.autosubmitzerodollarorders, function (success) {
            console.log("complete order success: " + success);
            console.log("order status: " + _iorderfast.ordering.order.status);

            // necessary for manual charge
            if (processingPopup === null || processingPopup === undefined || $('#popup-processing').is(':hidden')) {
                var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
                processingProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "processingpayment", "Processing your order...");
                processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);
            }


            // complete processing one the modal dialog is closed
            processingPopup.on('hidden.bs.modal', function (e) {
                if (_iorderfast.ordering.order.status.toLowerCase() === "success") {
                    if (_nex.context === "mobileApp") {
                        window.ReactNativeWebView.postMessage(JSON.stringify({ command: "COMPLETE_ORDER" }));
                    }
                    else {
                        _iorderfast.complete.start();
                    }

                    // refresh payment methods
                    _iorderfast.customer.updatePaymentMethods();

                } else {
                    // show popup
                    // order failed
                    self.orderFailed();
                    if (callback && callback !== undefined) {
                        callback(false);
                    }
                }
            });

            processingPopup.modal('hide');
        });
    };

    self.completeorder = function (fulfillment, customerData, serviceData, tenders, nonpaymenttenders, autosubmitzerodollarorders, callback) {
        if ((typeof isOrderInStore !== 'undefined' && isOrderInStore === true) || (typeof _iorderfast.mobileAppNativeScanning !== 'undefined' && _iorderfast.mobileAppNativeScanning === true)) {
            var currentdate = new Date();
            var datetime = currentdate.getFullYear() + "-" + (currentdate.getMonth() + 1) + "-" + currentdate.getDate() + " " + currentdate.getHours() + ":" + (currentdate.getMinutes() < 10 ? '0' : '') + currentdate.getMinutes() + ":" + (currentdate.getSeconds() < 10 ? '0' : '') + currentdate.getSeconds();
            fulfillment = datetime.toString();
        }

        _iorderfast.command.send(new completeOrderCmd(fulfillment, _iorderfast.ordering.togo, customerData, serviceData, tenders, nonpaymenttenders, autosubmitzerodollarorders), function (data) {
            var result = JSON.parse(data);
            var success = ((result.success === "true") && (result.hasOwnProperty("orderstatus") && result.orderstatus.toLowerCase() === "success")); // complete order processed without throwing an exception; orderstatus is used to determine if order was processed
            if (success) {
                _iorderfast.ordering.order.status = result.orderstatus;

            } else {

                if (result.hasOwnProperty("orderstatus") && result.orderstatus.toLowerCase() === "timeslotalternatesavailable") {

                    //Alternate time slot dialog will need this list.
                    _iorderfast.checkoutService.alternateFulfillmentTimes = null;
                    if (result.TIMES !== null && result.TIMES.TIME !== null) {
                        _iorderfast.checkoutService.alternateFulfillmentTimes = objectToArray(result.TIMES.TIME);
                    }
                    _iorderfast.ordering.order.status = result.orderstatus.toLowerCase();
                    _iorderfast.ordering.processingerror = "";

                } else {
                    if (result.hasOwnProperty("orderstatus") && result.orderstatus.toLowerCase() === "timeslotsavailablefordifferentorder") {
                        _iorderfast.ordering.order.status = result.orderstatus.toLowerCase();
                        _iorderfast.ordering.processingerror = "";
                    } else {
                        _iorderfast.ordering.order.status = "failed";
                        _iorderfast.ordering.processingerror = (result.message || "");
                    }
                }

            }

            if (callback !== undefined) {
                callback(success);
            }
        });
    };

    self.unloadCurrentTender = function () {
        self.unloadTenderMedia();
        self.unloadTenderMedia = function () { }; // reset function
        $('#tenderTarget').empty(); // unload html
        self.currentTender = null;
        self.currentTenderType("");
        document.getElementById("ctrl-submit").style.display = "";
    };

    self.disableButtons = function () {
        //disable control buttons on submit
        $("#ctrl-submit").addClass('disabled').addClass('gray-out');
        $("#ctrl-cancel").addClass('disabled').addClass('gray-out');
        $("#ctrl-back").addClass('disabled').addClass('gray-out');

        _iorderfast.assets.theme.setControlButtonText("ctrl-submit", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "loading", "Loading.."));
    };

    self.enableButtons = function () {
        //enable control buttons on failure
        $("#ctrl-submit").removeClass('disabled').removeClass('gray-out');
        $("#ctrl-cancel").removeClass('disabled').removeClass('gray-out');
        $("#ctrl-back").removeClass('disabled').removeClass('gray-out');
        _iorderfast.assets.theme.setControlButtonText("ctrl-submit", _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "submit", "SUBMIT"));
    };

    self.phaseUnloaded = function () {
        try {
            self.unloadCurrentTender();
            ko.unapplyBindings(self.tenderForm, true);
            self.unload();
        }
        catch (e) {
            // fail gracefully to ensure the phase is unloaded
        }
    };

    self.doWeNavBackToScanItems = function () {
        if (typeof isOrderInStore !== 'undefined' && isOrderInStore === true) {
            _iorderfast.ordering.start();
        }
        else {
            _iorderfast.checkoutService.start();
        }
    };
};


_iorderfast.checkoutTender = new checkoutTender();
_iorderfast.command = {
    apiConnected : false
};

_iorderfast.command.apiUri = function () {
    return _iorderfast.authToken.uri + "api/";
};

_iorderfast.command.send = function(cmd, callback) {
    function success(result) {
        if (callback !== undefined) {
            callback(result);
        }
    }
    function failure(result) {
        console.error(result);
    }

    var obj = cmd.write();
    var msg = JSON.stringify(obj);
    if (!inPreviewer()) {
        // make REST Service call
        $.ajax({
            url: _iorderfast.command.apiUri() + _iorderfast.authToken.code,
            data: msg,
            contentType: (_iorderfast.isMobileApp === true) ? 'text/plain' : 'text/plain',
            type: 'POST',
            dataType: 'json',
            crossDomain: true,
            beforeSend: function (request) {
                if (_iorderfast.isMobileApp === true) {
                    request.setRequestHeader("IsMobileApp", "Mobile App");
                    request.setRequestHeader("Accept", "text/plain");
                }
            }
        }).then(function (data) {
            _iorderfast.command.apiConnected = true; // a response from the API means that the access code is valid
            if (callback !== undefined) {
                callback(data.ExecuteResult);
            }
        }).catch(function (data) {
            var result = JSON.parse(data.responseText);

            if ((data.status === 403) && (_iorderfast.command.apiConnected)) {
                // refresh the page because the session has expired
                location.reload();
            } else {
                callback(result.ExecuteResult);
            }
        });
    } else {
        SendJson("../../MenuManagement.asmx/ExecuteCommandMobile", obj.name, msg, success, failure, true);
    }
};

// *** COMMANDS *** 
// base command
function baseCmd() {
    this.body = {};
}
baseCmd.prototype.name = '';
baseCmd.prototype.msgHeader = function () {
    var header = {};
    header.authcode = _iorderfast.authToken.code;
    header.name = this.name;
    header.locationid = _iorderfast.loc.id.toUpperCase();
    header[this.name] = {};
    return header;
};

// NEXTEP Mobile only
// login 
function loginCmd(id, pwd) {
    this.userid = id;
    this.password = pwd;
}
loginCmd.prototype = new baseCmd();
loginCmd.prototype.name = 'LOGIN';
loginCmd.prototype.write = function () {
    var msg = this.msgHeader();
    if (this.userid === undefined) {
        // login as guest
        msg[this.name] = {
            "userid": "",
            "password": "",
            "asguest": "true",
            "context": _nex.context
        };
    } else {
        msg[this.name] = {
            "userid": this.userid,
            "password": this.password,
            "asguest": "false",
            "context": _nex.context
        };
    }
    return msg;
};

// NEXTEP Mobile only
// login SSO
// the token parameter is an object that contains login credentials specific to a identity provider
function loginSSOCmd(token) {
    this.authToken = token;
}
loginSSOCmd.prototype = new baseCmd();
loginSSOCmd.prototype.name = 'LOGINSSO';
loginSSOCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = this.authToken;
    return msg;
};

function getAllergiesCmd(guestAccountId) {
    this.guestAccountId = guestAccountId;
}
getAllergiesCmd.prototype = new baseCmd();
getAllergiesCmd.prototype.name = "GETALLERGIES";
getAllergiesCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestAccountId": this.guestAccountId
    };
    return msg;
};
function updateAllergiesCmd(guestAccountId, allergyArray, userId) {
    this.guestAccountId = guestAccountId;
    this.allergyArray = allergyArray;
    this.userId = userId;
}
updateAllergiesCmd.prototype = new baseCmd();
updateAllergiesCmd.prototype.name = "UPDATEALLERGIES";
updateAllergiesCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestAccountId": this.guestAccountId,
        "allergyArray": this.allergyArray,
        "userId": this.userId
    };
    return msg;
};

function mfaLookupUserCmd(oktaEmail) {
    this.oktaEmail = oktaEmail;
}
mfaLookupUserCmd.prototype = new baseCmd();
mfaLookupUserCmd.prototype.name = "MFALOOKUPUSER";
mfaLookupUserCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail
    };
    return msg;
};

function mfaRegisterUserCmd(firstName, lastName, email, sms) {
    this.oktaEmail = email;
    this.firstName = firstName;
    this.lastName = lastName;
    this.sms = sms;
}
mfaRegisterUserCmd.prototype = new baseCmd();
mfaRegisterUserCmd.prototype.name = "MFAREGISTERUSER";
mfaRegisterUserCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail,
        "firstName": this.firstName,
        "lastName": this.lastName,
        "sms": this.sms
    };
    return msg;
};

function mfaRequestFactorChallengeCmd(oktaEmail, factorId, factorStatus, factorType, smsNumber) {
    this.oktaEmail = oktaEmail;
    this.factorId = factorId;
    this.factorStatus = factorStatus;
    this.factorType = factorType;
    this.smsNumber = smsNumber;
}
mfaRequestFactorChallengeCmd.prototype = new baseCmd();
mfaRequestFactorChallengeCmd.prototype.name = "MFAREQUESTFACTORCHALLENGE";
mfaRequestFactorChallengeCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail,
        "factorId": this.factorId,
        "factorStatus": this.factorStatus,
        "factorType": this.factorType,
        "smsNumber": this.smsNumber
    };
    return msg;
};

function mfaEnrollInFactorCmd(oktaEmail, factorType, smsNumber, returnFactorStatus) {
    this.oktaEmail = oktaEmail;
    this.factorType = factorType;
    this.smsNumber = smsNumber;
    this.returnFactorStatus = returnFactorStatus;
}
mfaEnrollInFactorCmd.prototype = new baseCmd();
mfaEnrollInFactorCmd.prototype.name = "MFAENROLLFACTOR";
mfaEnrollInFactorCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail,
        "factorType": this.factorType,
        "smsNumber": this.smsNumber,
        "returnFactorStatus": this.returnFactorStatus
    };
    return msg;
};

function mfaResetSingleFactorCmd(oktaEmail, factorId) {
    this.oktaEmail = oktaEmail;
    this.factorId = factorId;
}
mfaResetSingleFactorCmd.prototype = new baseCmd();
mfaResetSingleFactorCmd.prototype.name = "MFARESETSINGLEFACTOR";
mfaResetSingleFactorCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail,
        "factorId": this.factorId
    };
    return msg;
};

function mfaResetAllFactorsCmd(oktaEmail) {
    this.oktaEmail = oktaEmail;
}
mfaResetAllFactorsCmd.prototype = new baseCmd();
mfaResetAllFactorsCmd.prototype.name = "MFARESETALLFACTORS";
mfaResetAllFactorsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail
    };
    return msg;
};

function mfaGetFactorsCmd(oktaEmail, isAccountManagement) {
    this.oktaEmail = oktaEmail;
    this.isAccountManagement = isAccountManagement;
}
mfaGetFactorsCmd.prototype = new baseCmd();
mfaGetFactorsCmd.prototype.name = "MFAGETFACTORS";
mfaGetFactorsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail,
        "isAccountManagement": this.isAccountManagement
    };
    return msg;
};

function mfaVerifyChallengeCmd(oktaEmail, passcode, factorId, isActivation, rememberLastMfaDate) {
    this.oktaEmail = oktaEmail;
    this.passcode = passcode;
    this.factorId = factorId;
    this.isActivation = isActivation;
    this.rememberLastMfaDate = rememberLastMfaDate;
}
mfaVerifyChallengeCmd.prototype = new baseCmd();
mfaVerifyChallengeCmd.prototype.name = "MFAVERIFYFACTORCHALLENGE";
mfaVerifyChallengeCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "oktaEmail": this.oktaEmail,
        "passcode": this.passcode,
        "factorId": this.factorId,
        "isActivation": this.isActivation,
        "rememberLastMfaDate": this.rememberLastMfaDate
    };
    return msg;
};

function mfaResendFactorChallengeCmd(factorId, oktaEmail, isActivation) {
    this.factorId = factorId;
    this.oktaEmail = oktaEmail;
    this.isActivation = isActivation;
}
mfaResendFactorChallengeCmd.prototype = new baseCmd();
mfaResendFactorChallengeCmd.prototype.name = "MFARESENDFACTORCHALLENGE";
mfaResendFactorChallengeCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "factorId": this.factorId,
        "oktaEmail": this.oktaEmail,
        "isActivation": this.isActivation
    };
    return msg;
};
// NEXTEP Mobile only
// logout 
function logoutCmd() {
}
logoutCmd.prototype = new baseCmd();
logoutCmd.prototype.name = 'LOGOUT';
logoutCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {};
    return msg;
};

// NEXTEP Mobile only command to create a new online ordering account.
function createAccountCmd(data) {
    this.customerData = data;
}
createAccountCmd.prototype = new baseCmd();
createAccountCmd.prototype.name = "CREATEACCOUNT";
createAccountCmd.prototype.write = function () {
    var msg = this.msgHeader();
    this.customerData.context = _nex.context;
    msg[this.name] = this.customerData;
    return msg;
};

// NEXTEP Mobile only command
// Change online ordering settings like address, phone, etc.
function changeAccountCmd(data) {
    this.customerData = data;
}
changeAccountCmd.prototype = new baseCmd();
changeAccountCmd.prototype.name = "CHANGEACCOUNT";
changeAccountCmd.prototype.write = function () {
    var msg = this.msgHeader();
    this.customerData.context = _nex.context;
    msg[this.name] = this.customerData;
    return msg;
};

//Nextep Mobile only command
// Finds and returns Guest Account Local(s) that belong to userID
function updateLocalAccountsCmd(guestaccountid, locationnumber) {
    this.guestaccountId = guestaccountid;
    this.locationnumber = locationnumber;

}
updateLocalAccountsCmd.prototype = new baseCmd();
updateLocalAccountsCmd.prototype.name = "UPDATELOCALACCOUNTS";
updateLocalAccountsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountid": this.guestaccountId,
        "locationnumber": this.locationnumber
    };
    return msg;
};

function HouseAccountOptInOutCmd(gaLocalId) {
    this.gaLocalId = gaLocalId;
}
HouseAccountOptInOutCmd.prototype = new baseCmd();
HouseAccountOptInOutCmd.prototype.name = "HOUSEACCOUNTOPTINOUT";
HouseAccountOptInOutCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "galocalid": this.gaLocalId
    };
    return msg;
};

// NEXTEP Mobile only
// Register an account with online ordering that is signed up for NEXTEP Rewards. 
// It will already have a guest account id at this point, so pass that across so the online ordering account can be linked.
function registerAccountCmd(guestAccountLocalId, data, existingAccount) {
    this.customerData = data;
    this.customerData.guestaccountlocalid = guestAccountLocalId;
    this.customerData.existingaccount = existingAccount;
}
registerAccountCmd.prototype = new baseCmd();
registerAccountCmd.prototype.name = "REGISTERACCOUNT";
registerAccountCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = this.customerData;
    return msg;
};

// NEXTEP Mobile only
function changePasswordCmd(currentPassword, newPassword) {
    this.currentPassword = currentPassword;
    this.newPassword = newPassword;
}
changePasswordCmd.prototype = new baseCmd();
changePasswordCmd.prototype.name = "CHANGEPASSWORD";
changePasswordCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "currentpwd": this.currentPassword,
        "newpwd": this.newPassword
    };
    return msg;
};

// NEXTEP Mobile only
function resetPasswordCmd(id) {
    this.userId = id;
}
resetPasswordCmd.prototype = new baseCmd();
resetPasswordCmd.prototype.name = "RESETPASSWORD";
resetPasswordCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "userid": this.userId
    };
    return msg;
};

// NEXTEP Mobile only
function locationStatusCmd() {
}
locationStatusCmd.prototype = new baseCmd();
locationStatusCmd.prototype.name = "LOCATIONSTATUS";
locationStatusCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "context": _nex.context
    };
    return msg;
};

// NEXTEP Mobile only
function locationThemeCmd() {
}
locationThemeCmd.prototype = new baseCmd();
locationThemeCmd.prototype.name = "LOCATIONTHEME";
locationThemeCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {};
    return msg;
};

// NEXTEP Mobile only
function getStatesCmd() {
}
getStatesCmd.prototype = new baseCmd();
getStatesCmd.prototype.name = "GETSTATES";
getStatesCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {};
    return msg;
};

// NEXTEP Mobile only
function getAvailableDayPartsCmd(dateTime) {
    this.dateTime = dateTime;
}
getAvailableDayPartsCmd.prototype = new baseCmd();
getAvailableDayPartsCmd.prototype.name = "GETAVAILABLEDAYPARTS";
getAvailableDayPartsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "datetime" : this.dateTime
    };
    return msg;
};

// NEXTEP Mobile only
// load menu
function loadMenuCmd() {}
loadMenuCmd.prototype = new baseCmd();
loadMenuCmd.prototype.name = "LOADMENU";
loadMenuCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "context": _nex.context,
        "basethemefolder": _iorderfast.mobileAppBaseThemeFolder
    };
    return msg;
};

function loadKioskTextSplashCmd() { }
loadKioskTextSplashCmd.prototype = new baseCmd();
loadKioskTextSplashCmd.prototype.name = "LOADKIOSKTEXTSPLASH";
loadKioskTextSplashCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {};
    return msg;
};

// NEXTEP Mobile only
// load time slots
function loadTimeSlotsCmd(orderType) {
    this.orderType = orderType;
}
loadTimeSlotsCmd.prototype = new baseCmd();
loadTimeSlotsCmd.prototype.name = "LOADTIMESLOTS";
loadTimeSlotsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "ordertype": this.orderType
    };
    return msg;
};

//NEXTEP Mobile Only
// Load Available Order Types
function loadAvailableOrderTypesCmd() {

}
loadAvailableOrderTypesCmd.prototype = new baseCmd();
loadAvailableOrderTypesCmd.prototype.name = "LOADAVAILABLEORDERTYPES";
loadAvailableOrderTypesCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "context": _nex.context
    };
    return msg;
};

function GetRobotDeliveryTimeSlotsCmd() {
}
GetRobotDeliveryTimeSlotsCmd.prototype = new baseCmd();
GetRobotDeliveryTimeSlotsCmd.prototype.name = "GETROBOTDELIVERYTIMESLOTS";
GetRobotDeliveryTimeSlotsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {};
    return msg;
};

function GetReasonCodesCmd(localTypeId) {
    this.localTypeId = localTypeId;
}
GetReasonCodesCmd.prototype = new baseCmd();
GetReasonCodesCmd.prototype.name = "GETREASONCODES";
GetReasonCodesCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "localTypeId": this.localTypeId
    };
    return msg;
};

function GetGuestQRToken(input_tokenID) {
    this.tokenid = input_tokenID;
}
GetGuestQRToken.prototype = new baseCmd();
GetGuestQRToken.prototype.name = "GETGUESTQRTOKEN";
GetGuestQRToken.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "tokenid": this.tokenid
    };
    return msg;
};

function RobotDeliveryLockTimeSlotCmd(selectedDate, selectedTime, email, phone, fname, lname) {
    this.time = selectedTime;
    this.date = selectedDate;
    this.email = email;
    this.phone = phone;
    this.fname = fname;
    this.lname = lname;
}
RobotDeliveryLockTimeSlotCmd.prototype = new baseCmd();
RobotDeliveryLockTimeSlotCmd.prototype.name = "ROBOTDELIVERYLOCKTIMESLOT";
RobotDeliveryLockTimeSlotCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "date": this.date,
        "time": this.time,
        "email": this.email,
        "phone": this.phone,
        "fname": this.fname,
        "lname": this.lname
    };
    return msg;
};

// NEXTEP Mobile only
function verifyPayPalTransactionCmd(captureId) {
    this.captureId = captureId;
}
verifyPayPalTransactionCmd.prototype = new baseCmd();
verifyPayPalTransactionCmd.prototype.name = "VERIFYPAYPALTRANSACTION";
verifyPayPalTransactionCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "captureid": this.captureId
    };
    return msg;
};

// NEXTEP Mobile only
function refundPayPalTransactionCmd(captureId, payerId) {
    this.captureId = captureId;
    this.payerId = payerId;
}
refundPayPalTransactionCmd.prototype = new baseCmd();
refundPayPalTransactionCmd.prototype.name = "REFUNDPAYPALTRANSACTION";
refundPayPalTransactionCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "captureid": this.captureId,
        "payerid": this.payerId
    };
    return msg;
};

// this is process order in UX... which builds the complete order command
// complete/submit order 
function completeOrderCmd(fulfillmentTime, togo, customerData, serviceData, tenders, nonpayment, autosubmitzerodollarorders) {
    this.fulfillmentTime = fulfillmentTime;
    this.toGo = togo;
    this.customer = customerData;
    this.service = serviceData;
    this.tenders = tenders;
    this.nonpayment = nonpayment;
    this.autosubmitzerodollarorders = autosubmitzerodollarorders;
}
completeOrderCmd.prototype = new baseCmd();
completeOrderCmd.prototype.name = 'COMPLETEORDER';
completeOrderCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "fulfillmenttime": this.fulfillmentTime,
        "togo": this.toGo.toString().toLowerCase(),
        "hastip": _iorderfast.ordering.totals.gratuity() > 0.0,
        "tipamount": _iorderfast.ordering.totals.gratuity(),
        "CUSTOMER": this.customer,
        "SERVICE": this.service,
        "TENDER": this.tenders,
        "NONPAYMENT": this.nonpayment,
        "IsOrderInStore": (typeof isOrderInStore !== 'undefined' && isOrderInStore === true) || (typeof _iorderfast.mobileAppNativeScanning !== 'undefined' && _iorderfast.mobileAppNativeScanning === true) ? true : false,
        "context": _nex.context,
        "ZERODOLLARORDER": this.autosubmitzerodollarorders,
    };
    return msg;
};

// nextep mobile only
// update comment - sets the special instruction on the item
function updateOrderTypeCmd(orderType) {
    this.orderType = orderType;
}
updateOrderTypeCmd.prototype = new baseCmd();
updateOrderTypeCmd.prototype.name = 'UPDATEORDERTYPE';
updateOrderTypeCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "ordertype": this.orderType
    };
    return msg;
};

function scannedItemLookupCmd(upc, mobileOSName) {
    this.upc = upc;
    this.mobileOSName = mobileOSName;
}
scannedItemLookupCmd.prototype = new baseCmd();
scannedItemLookupCmd.prototype.name = 'SCANNEDITEMLOOKUP';
scannedItemLookupCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "upc": this.upc,
        "mobileOSName": this.mobileOSName
    };
    return msg;
};

function getScanditLicenseKeyCmd() { }
getScanditLicenseKeyCmd.prototype = new baseCmd();
getScanditLicenseKeyCmd.prototype.name = 'GETSCANDITLICENSEKEY';
getScanditLicenseKeyCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {};
    return msg;
};

// nextep mobile only
// Loyalty Card Verification
function rewardsInquiryCmd(cardNumber, cardType) {
    this.cardnumber = cardNumber;
    this.cardtype = cardType;
}
rewardsInquiryCmd.prototype = new baseCmd();
rewardsInquiryCmd.prototype.name = 'REWARDSINQUIRY';
rewardsInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        cardnumber: this.cardnumber,
        LOYALTY: {
            cardnumber: this.cardnumber,
            cardtype: this.cardtype
        }
    };
    return msg;
};

// different between nextep mobile and ux
// EmployeeInquiry
function employeeInquiryCmd(employeeTender) {
    this.tender = employeeTender;
}
employeeInquiryCmd.prototype = new baseCmd();
employeeInquiryCmd.prototype.name = 'EMPLOYEEINQUIRY';
employeeInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject()
    };
    return msg;
};

// loyaltyInquiry
function loyaltyInquiryCmd(loyaltyTender, customerData, alternateProcess) {
    this.tender = loyaltyTender;
    this.customer = customerData;
    this.alternateProcess = null;
    if (alternateProcess) {
        this.alternateProcess = alternateProcess;
    }
}
loyaltyInquiryCmd.prototype = new baseCmd();
loyaltyInquiryCmd.prototype.name = 'LOYALTYINQUIRY';
loyaltyInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject(),
        "context": _nex.context,
        "alternateprocess": this.alternateProcess
    };
    return msg;
};

// nextep mobile only
// request settings for the loyalty tender
function requestLoyaltySettingsCmd(cardType) {
    this.cardType = ((cardType !== undefined) && (cardType !== null)) ? cardType : "";
}
requestLoyaltySettingsCmd.prototype = new baseCmd();
requestLoyaltySettingsCmd.prototype.name = 'REQUESTLOYALTYSETTINGS';
requestLoyaltySettingsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        cardtype : this.cardType
    };
    return msg;
};

// nextep mobile only
// request identity provider
function requestIdentityProviderCmd(logindata) {
    this.logindata = ((logindata !== undefined) && (logindata !== null)) ? logindata : {};
}
requestIdentityProviderCmd.prototype = new baseCmd();
requestIdentityProviderCmd.prototype.name = 'REQUESTIDENTITYPROVIDER';
requestIdentityProviderCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = this.logindata;
    return msg;
};

// nextep mobile only
// save a payment
function savePaymentCmd(data) {
    this.data = data;
}
savePaymentCmd.prototype = new baseCmd();
savePaymentCmd.prototype.name = 'SAVEPAYMENT';
savePaymentCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = this.data;
    return msg;
};

// nextep mobile only
// remove a payment
function removePaymentCmd(paymentid, fundingData) {
    this.paymentmethodid = paymentid;
    this.guestAccountLocalId = fundingData[0];
    this.friendlyName = fundingData[1];
}
removePaymentCmd.prototype = new baseCmd();
removePaymentCmd.prototype.name = 'REMOVEPAYMENT';
removePaymentCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "paymentmethodid": this.paymentmethodid,
        "guestaccountlocalid": this.guestAccountLocalId,
        "friendlyname": this.friendlyName
    };
    return msg;
};

// nextep mobile only
// request payment methods
function requestPaymentMethodsCmd() {
}
requestPaymentMethodsCmd.prototype = new baseCmd();
requestPaymentMethodsCmd.prototype.name = 'REQUESTPAYMENTMETHODS';
requestPaymentMethodsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "context": _nex.context
    };
    return msg;
};

// nextep mobile only
// update pricing
function updatePricingCmd(currentMenu, currentTemplate) {
    this.menu = currentMenu;
    this.template = currentTemplate;
}
updatePricingCmd.prototype = new baseCmd();
updatePricingCmd.prototype.name = 'UPDATEPRICING';
updatePricingCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "MENU": this.menu,
        "TEMPLATE" : this.template
    };
    return msg;
};

// nextep mobile only
// retrieve 
function localAccountActivityCmd(gaLocalId) {
    this.guestAccountLocalId = gaLocalId;

    console.log("Initiate the accountactivity.js page. Id: " + gaLocalId);
}
localAccountActivityCmd.prototype = new baseCmd();
localAccountActivityCmd.prototype.name = 'LOCALACCOUNTACTIVITY';
localAccountActivityCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountlocalid": this.guestAccountLocalId
    };
    return msg;
};


function addFundingCmd(fundingData, tenders) {
    this.fundingData = fundingData;
    this.tenders = tenders;
}
addFundingCmd.prototype = new baseCmd();
addFundingCmd.prototype.name = 'ADDFUNDING';
addFundingCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "FUNDINGDATA": this.fundingData,
        "TENDER": this.tenders
    };
    return msg;
};

function genericInquiryCmd(gaTender) {
    this.tender = gaTender;
}
genericInquiryCmd.prototype = new baseCmd();
genericInquiryCmd.prototype.name = 'GENERICINQUIRY';
genericInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject()
    };
    return msg;
};

function gaBalanceInquiryCmd(guestAccounts, pickupTime) {
    this.ga = guestAccounts;
    if (pickupTime !== undefined) {
        this.pickupTime = pickupTime;
    }
    else {
        this.pickupTime = "";
    }
}
gaBalanceInquiryCmd.prototype = new baseCmd();
gaBalanceInquiryCmd.prototype.name = 'GABALANCEINQUIRY';
gaBalanceInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        GUESTACCOUNT: this.ga,
        "pickuptime": this.pickupTime
    };
    return msg;
};


function gaRedeemOfferCmd(offer) {
    this.offer = offer;
}
gaRedeemOfferCmd.prototype = new baseCmd();
gaRedeemOfferCmd.prototype.name = 'GAREDEEMOFFER';
gaRedeemOfferCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        GENERIC : this.offer.write()
    };
    return msg;
};

// Get how many points and what rewards are available for a specific account.
function gaGetPointsCmd(guestAccountLocalId) {
    this.guestAccountLocalId = guestAccountLocalId;
    this.fetchRewards = true;
}
gaGetPointsCmd.prototype = new baseCmd();
gaGetPointsCmd.prototype.name = "GABALANCEINQUIRY";
gaGetPointsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "fetchrewards": this.fetchRewards,
        "guestaccountlocalid": this.guestAccountLocalId
    };
    return msg;
};

function decincInquiryCmd(gaTender, skipAdding, dontAddDiscounts, pickupTime) {
    if (skipAdding !== undefined) {
        this.skipAdding = skipAdding;
    }
    else {
        this.skipAdding = "false";
    }
    if (dontAddDiscounts !== undefined) {
        this.dontAddDiscounts = dontAddDiscounts;
    }
    else {
        this.dontAddDiscounts = "false";
    }
    if (pickupTime !== undefined) {
        this.pickupTime = pickupTime;
    }
    else {
        this.pickupTime = "";
    }
    this.tender = gaTender;
}
decincInquiryCmd.prototype = new baseCmd();
decincInquiryCmd.prototype.name = 'DECINCINQUIRY';
decincInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject(),
        "skipadding": this.skipAdding,
        "dontadddiscounts": this.dontAddDiscounts,
        "pickuptime": this.pickupTime,
        "context": _nex.context
    };
    return msg;
};

function voucherInquiryCmd(gaTender, skipAdding, dontAddDiscounts) {
    if (skipAdding !== undefined) {
        this.skipAdding = skipAdding;
    }
    else {
        this.skipAdding = "false";
    }
    if (dontAddDiscounts !== undefined) {
        this.dontAddDiscounts = dontAddDiscounts;
    }
    else {
        this.dontAddDiscounts = "false";
    }
    this.tender = gaTender;
}
voucherInquiryCmd.prototype = new baseCmd();
voucherInquiryCmd.prototype.name = 'VOUCHERINQUIRY';
voucherInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject(),
        "skipadding": this.skipAdding,
        "dontadddiscounts": this.dontAddDiscounts,
        "context": _nex.context
    };
    return msg;
};

function RetrieveNextTenderInStackCmd(currentTender, nextTenderId, isRequired) {
    this.tender = currentTender;
    this.nextTenderId = nextTenderId;
    this.isRequired = isRequired;
}
RetrieveNextTenderInStackCmd.prototype = new baseCmd();
RetrieveNextTenderInStackCmd.prototype.name = 'RETRIEVENEXTTENDERINSTACK';
RetrieveNextTenderInStackCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {

        TENDER: this.tender.toObject(),
        "nextTenderId": this.nextTenderId,
        "isRequired": this.isRequired,
        "context": _nex.context
    };
    return msg;
};

function GetRequiredTenderInStackCmd(currentTender) {
    this.tender = currentTender;
}
GetRequiredTenderInStackCmd.prototype = new baseCmd();
GetRequiredTenderInStackCmd.prototype.name = 'GETREQUIREDTENDERINSTACK';
GetRequiredTenderInStackCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject()
    };
    return msg;
};

function RollBackTenderInStackCmd(currentTender) {
    this.tender = currentTender;
}
RollBackTenderInStackCmd.prototype = new baseCmd();
RollBackTenderInStackCmd.prototype.name = 'ROLLBACKTENDERINSTACK';
RollBackTenderInStackCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject()
    };
    return msg;
};

function addAutoFundingCmd( fundingData )
{
    this.fundingData = fundingData;
}
addAutoFundingCmd.prototype = new baseCmd();
addAutoFundingCmd.prototype.name = 'AUTOFUNDING';
addAutoFundingCmd.prototype.write = function ()
{
    var msg = this.msgHeader();
    msg[this.name] = {
        "FUNDINGDATA": this.fundingData
    };
    return msg;
};

function getAutoFundingDataCmd( guestAccountLocalId )
{
    this.guestAccountLocalId = guestAccountLocalId;
}
getAutoFundingDataCmd.prototype = new baseCmd();
getAutoFundingDataCmd.prototype.name = "GETAUTOFUNDINGDATA";
getAutoFundingDataCmd.prototype.write = function ()
{
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountlocalid": this.guestAccountLocalId
    };
    return msg;
};

function getLocationsCmd() {
}
getLocationsCmd.prototype = new baseCmd();
getLocationsCmd.prototype.name = 'GETLOCATIONS';
getLocationsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
    };
    return msg;
};

function getGuestAccountLocalCmd(gaid) {
    this.gaid = gaid;
}
getGuestAccountLocalCmd.prototype = new baseCmd();
getGuestAccountLocalCmd.prototype.name = 'GETGUESTACCOUNTLOCAL';
getGuestAccountLocalCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "gaid": this.gaid
    };
    return msg;
};

function getLocationLocalTypeAccountsCmd(locationId) {
    this.locationId = locationId;
}
getLocationLocalTypeAccountsCmd.prototype = new baseCmd();
getLocationLocalTypeAccountsCmd.prototype.name = 'GETLOCATIONLOCALTYPEACCOUNT';
getLocationLocalTypeAccountsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "locationid": this.locationId
    };
    return msg;
};

function getLocationLocalTypesCmd(locationId) {
    this.locationId = locationId;
}
getLocationLocalTypesCmd.prototype = new baseCmd();
getLocationLocalTypesCmd.prototype.name = 'GETLOCATIONLOCALTYPE';
getLocationLocalTypesCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "locationid": this.locationId
    };
    return msg;
};

function assignLocalTypeAccountCmd(guestaccountid, accountnumber, localtypeid){
    this.guestaccountid = guestaccountid;
    this.accountnumber = accountnumber;
    this.localtypeid = localtypeid;
}
assignLocalTypeAccountCmd.prototype = new baseCmd();
assignLocalTypeAccountCmd.prototype.name = 'ASSIGNLOCATIONLOCALTYPEACCOUNT';
assignLocalTypeAccountCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountid": this.guestaccountid,
        "accountnumber": this.accountnumber,
        "localtypeid": this.localtypeid
    };
    return msg;
};

function deactivateLocalTypeAccountCmd(guestaccountid, accountnumber, localtypeid) {
    this.guestaccountid = guestaccountid;
    this.accountnumber = accountnumber;
    this.localtypeid = localtypeid;
}
deactivateLocalTypeAccountCmd.prototype = new baseCmd();
deactivateLocalTypeAccountCmd.prototype.name = 'DEACTIVATELOCALTYPEACCOUNT';
deactivateLocalTypeAccountCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountid": this.guestaccountid,
        "accountnumber": this.accountnumber,
        "localtypeid": this.localtypeid
    };
    return msg;
};

function getPreviousLocationsCmd(gaLocalId, themeId) {
    this.guestAccountId = gaLocalId;
    this.themeId = themeId;
}
getPreviousLocationsCmd.prototype = new baseCmd();
getPreviousLocationsCmd.prototype.name = 'GETPREVIOUSLOCATIONS';
getPreviousLocationsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountid": this.guestAccountId,
        "themeId": this.themeId
    };
    return msg;
};

function transferLocalTypeAccountFundsCmd(dataSet) {
    this.guestAccountId = dataSet[0];
    this.fromAccountNumber = dataSet[1];
    this.fromAccountTypeName = dataSet[2];
    this.toAccountNumber = dataSet[3];
    this.amountOfFundsToTransfer = dataSet[4];
    this.amountOfPointsToTransfer = dataSet[5];
    this.toAccountTypeName = dataSet[6];
}
transferLocalTypeAccountFundsCmd.prototype = new baseCmd();
transferLocalTypeAccountFundsCmd.prototype.name = 'TRANSFERLOCALTYPEACCOUNTFUNDS';
transferLocalTypeAccountFundsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountid": this.guestAccountId,
        "fromaccountnumber": this.fromAccountNumber,
        "fromaccounttypename": this.fromAccountTypeName,
        "toaccountnumber": this.toAccountNumber,
        "amountoffundstotransfer": this.amountOfFundsToTransfer,
        "amountofpointstotransfer": this.amountOfPointsToTransfer,
        "toAccountTypeName": this.toAccountTypeName
    };
    return msg;
};

function setDefaultLocationCmd(gaLocalId, locationId, themeId) {
    this.guestAccountId = gaLocalId;
    this.locationId = locationId;
    this.themeId = themeId;
}

setDefaultLocationCmd.prototype = new baseCmd();
setDefaultLocationCmd.prototype.name = 'SETDEFAULTLOCATION';
setDefaultLocationCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountid": this.guestAccountId,
        "locationid": this.locationId,
        "themeId": this.themeId

    };
    return msg;
};

function addAutoFundingCmd( fundingData )
{
    this.fundingData = fundingData;
}
addAutoFundingCmd.prototype = new baseCmd();
addAutoFundingCmd.prototype.name = 'AUTOFUNDING';
addAutoFundingCmd.prototype.write = function ()
{
    var msg = this.msgHeader();
    msg[this.name] = {
        "FUNDINGDATA": this.fundingData
    };
    return msg;
};

function getAutoFundingDataCmd( guestAccountLocalId )
{
    this.guestAccountLocalId = guestAccountLocalId;
}
getAutoFundingDataCmd.prototype = new baseCmd();
getAutoFundingDataCmd.prototype.name = "GETAUTOFUNDINGDATA";
getAutoFundingDataCmd.prototype.write = function ()
{
    var msg = this.msgHeader();
    msg[this.name] = {
        "guestaccountlocalid": this.guestAccountLocalId
    };
    return msg;
};

function processDiscountsCmd() {
}
processDiscountsCmd.prototype = new baseCmd();
processDiscountsCmd.prototype.name = 'PROCESSDISCOUNTS';
processDiscountsCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        "context": _nex.context
    };
    return msg;
};

function barcodeInquiryCmd(gaTender) {
    this.tender = gaTender;
}
barcodeInquiryCmd.prototype = new baseCmd();
barcodeInquiryCmd.prototype.name = 'BARCODEINQUIRY';
barcodeInquiryCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
        TENDER: this.tender.toObject()
    };

    return msg;
};

function getPrivacyPolicyCmd() {
}
getPrivacyPolicyCmd.prototype = new baseCmd();
getPrivacyPolicyCmd.prototype.name = "GETPRIVACYPOLICY";
getPrivacyPolicyCmd.prototype.write = function () {
    var msg = this.msgHeader();
    msg[this.name] = {
    };
    return msg;
};
/*
 * complete.js
 */
var complete = function () {
    var self = this;

    self.completeModel = null;

    // methods
    self.start = function () {
        _iorderfast.assets.phaseManager.phaseLoaded = self.phaseLoaded;
        _iorderfast.assets.phaseManager.changePhase("complete");
        _iorderfast.assets.phaseManager.phaseUnloaded = self.phaseUnloaded;
    };

    self.phaseLoaded = function () {
        self.completeModel = $.extend(true, {}, _iorderfast.loc, _iorderfast.ordering.totals);
        ko.applyBindings(self.completeModel, document.getElementById('complete'));
        var completeorderhtml = document.getElementById('ordernumbermessage');
        if (completeorderhtml) {
            document.getElementById('ordernumbermessage').innerText = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "completeordermessage", "Your order has been processed. An order confirmation will be sent to you shortly");
        }

        // set control button text
        _iorderfast.assets.theme.setControlButtonText("ctrl-complete", _iorderfast.assets.theme.getTextAttribute("COMPLETEWEB", "complete", "DONE"));

        // make any changes needed for web accessibility
        _nex.mviReader.completePhaseLoaded();
    };

    self.phaseUnloaded = function () {
        try {
            ko.unapplyBindings($('#complete'), true);
        }
        catch (e) {
            // fail gracefully to ensure the phase is unloaded
        }
    };
};

_iorderfast.complete = new complete();
/*
 * customer.js
 */
var tempLocalTypeAccountStorage = [];
var canBuildtempStorage = false;

var customer = function () {
    var self = this;
    self.firstname = ko.observable("");
    self.lastname = ko.observable("");
    self.accountNumber = ko.observable("");//TODO: this number refers to Guest Account Local in a Rewards context, eventual refactor for better name & clarity
    self.userid = ko.observable("");
    self.email = ko.observable("");
    self.password = ko.observable("");
    self.passwordConfirmed = ko.observable("");
    self.newPassword = ko.observable("");
    self.phone = ko.observable("");
    self.gaid = ko.observable("");
    self.localaccountselfmanage = ko.observable(false);
    self.galidlogin = ko.observable("");
    self.sms = ko.observable("");
    self.smsnotification = ko.observable(false);
    self.smsnotificationvisible = ko.computed(function () { return self.smsnotification() === 'true'; });
    self.displaysavepayment = ko.observable(false);
    self.changePasswordLogin = ko.observable(false);

    self.address1 = ko.observable("");
    self.address2 = ko.observable("");
    self.city = ko.observable("");
    self.state = ko.observable("");
    self.zip = ko.observable("");
    self.company = ko.observable("");
    self.states = ko.observableArray();
    self.specialInstructions = ko.observable("");
    self.rememberMe = ko.observable(false);
    self.isGuest = ko.observable(false);
    self.paymentMethod = ko.observableArray();
    self.isLoggedIn = ko.observable(false);
    self.notes = ko.observable("");
    self.allLocalAccountsNotArchivedNotPending = ko.observableArray();
    self.localAccount = ko.observableArray();
    self.localAccountRewardOffers = ko.observableArray();
    self.localAccountNumbers = ko.observableArray();
    self.barcodeAccounts = ko.observableArray();
    self.emailoncomplete = ko.observable(false);
    self.emailnotification = ko.observable(false);
    self.defaultLocation = ko.observable("");
    self.rewardOffers = ko.observableArray();
    self.nexRewardsSignonBonus = ko.observable("");
    self.remembermfadate = ko.observable(false);
    self.lastmfadate = ko.observable("");
    self.thirdpartyaccount = ko.observable("");
    self.thirdpartyloyaltytype = ko.observable("");
    self.isThirdPartySSO = ko.observable(false);
    self.pagernumber = ko.observable("");

    self.fundingbalancetotal = ko.computed(function () {
		var bal = Number(0);
        for (var i = 0; i < self.localAccount().length; i++) {

            gaLocalAccount = self.localAccount()[i];
			//check to see if account is a declining balance.
    		if (gaLocalAccount && gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "decliningbalance") {
    			var n = Number(gaLocalAccount.balance);
    			bal = Number(bal + n);
    		}
    	}
    	return bal.toFixed(2);
    });
    self.accountnumbers = ko.computed(function () {
    	self.localAccountNumbers = [];
    	for (var i = 0; i < self.localAccount().length; i++) {
    		gaLocalAccount = self.localAccount()[i];
    		//check to see if account is a declining balance.
    		if (gaLocalAccount && gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "decliningbalance") {
    			var numtoadd = gaLocalAccount.accountnumber;
    			self.localAccountNumbers.push(numtoadd);
    		}

    	}
    	if (self.localAccountNumbers.length > 0) {
    		var joined = self.localAccountNumbers.join(';');
    		if (self.localAccountNumbers.length == 1) {
    			joined = self.localAccountNumbers[0];
    		}
    		return joined;
    	}
    	else
    	{ return '';}
    });

    self.selectedState = ko.computed({
        read: function () {
            return self.state();
        },
        write: function (value) {
            if (value !== undefined) {
                self.state(value);
            } else {
                self.state("");
            }
        },
        owner: this
    });

    self.allergies = ko.observableArray();


    // non-observable properties and functions
    self.customerProfileId = "";
    self.identityProviderResp = null;
    self.previousOrders = [];
    self.fullname = function () {
        if (self.firstname() === "") {
            return self.lastname();
        } else {
            return self.firstname() + " " + self.lastname();
        }
    };

    // load user name from storage
    self.loadFromLocal = function () {
        try {
            if (localStorage.getItem("remember-me") !== null) {
                self.rememberMe(Boolean(localStorage.getItem("remember-me")));
            }

            if (localStorage.getItem("user-name") !== null) {
                self.userid(localStorage.getItem("user-name"));
                self.rememberMe(true);
            }
        } catch (e) {}
    };

    self.createAccount = function (callback) {

        // set the user id to the email if the user id is not already set
        if (self.userid() === "") {
            self.userid(self.email());
        }

        var customerData = self.toObject();
        _iorderfast.command.send(new createAccountCmd(customerData),
            function (data) {
                var result = JSON.parse(data);
                if (result.success === "true") {
                    self.passwordConfirmed("");
                }

                if (callback !== null) {
                    callback(result);
                }
            });
    };

    // Called if registering for online ordering for the first time.
    self.registerAccount = function (guestAccountLocalId, callback) {

        var customerData = self.toObject();
        _iorderfast.command.send(new registerAccountCmd(guestAccountLocalId, customerData, false), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                self.passwordConfirmed("");
            }

            if (callback !== null) {
                callback(result);
            }
        });
   };

    // Called to register an existing online ordering account with guest account.
    self.registerExistingAccount = function (guestAccountLocalId, callback) {

        var customerData = self.toObject();
        _iorderfast.command.send(new registerAccountCmd(guestAccountLocalId, customerData, true), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                self.passwordConfirmed("");
            }

            if (callback !== null) {
                callback(result);
            }
        });
    };


    self.changeAccount = function (callback) {

        var customerData = self.toObject();
        _iorderfast.command.send(new changeAccountCmd(customerData),
            function (data) {
                var result = JSON.parse(data);
                if (result.success === "true") {
                    self.passwordConfirmed("");
                }

                if (callback !== null) {
                    callback(result);
                }
            });
    };

    self.changePassword = function (callback) {
        _iorderfast.command.send(new changePasswordCmd(self.password(), self.newPassword()),
            function (data) {
                var result = JSON.parse(data);
                if (result.success === "true") {
                    self.password("");
                    self.passwordConfirmed("");
                    self.newPassword("");
                    self.changePasswordLogin = ko.observable(false);
                }

                if (callback !== null) {
                    callback(result);
                }
            });
    };

    self.resetPassword = function (callback) {
        _iorderfast.command.send(new resetPasswordCmd(self.userid()),
            function (data) {
                var result = JSON.parse(data);
                if (result.success === "true") {
                    self.userid("");
                }

                if (callback !== null) {
                    callback(result);
                }
            });
    };

    self.toObject = function() {
        return {
            "userid": self.userid(),
            "firstname": self.firstname(),
            "lastname": self.lastname(),
            "accountNumber" : self.accountNumber(),
            "fullname" : self.fullname(),
            "email": self.email(),
            "password": self.password(),
            "phone": self.phone().replace(/\(|\)|\-|\s/g, ''),
            "galidlogin": self.galidlogin(),
            "sms": self.sms().replace(/\(|\)|\-|\s/g, ''),
            "street1": self.address1(),
            "street2": self.address2(),
            "city": self.city(),
            "state": self.state(),
            "zip": self.zip(),
            "company": self.company(),
            "specialinstructions": self.specialInstructions(),
            "customerprofileid": self.customerProfileId,
            "notes": self.notes(),
            "emailoncomplete": self.emailoncomplete(),
            "pagernumber" : self.pagernumber()
        };
    };

    self.guestLogin = function (callback) {
        _iorderfast.command.send(new loginCmd(),
                function (data) {
                    var result = JSON.parse(data);
                    if (result.success === "true") {
                        self.isLoggedIn(true);
                        self.userid(result.CUSTOMER.userid);
                        self.password("");
                        self.passwordConfirmed("");
                        self.firstname("");
                        self.lastname("");
                        self.email("");
                        self.phone("");
                        self.gaid("");
                        self.galidlogin("");
                        self.sms("");
                        self.address1("");
                        self.address2("");
                        self.city("");
                        self.state("");
                        self.zip("");
                        self.company("");
                        self.customerProfileId = "";
                        self.isGuest(true);
                        self.notes("");
                        self.paymentMethod.removeAll();
                        self.emailoncomplete(false);
                        self.defaultLocation("");
                        self.pagernumber("");
                    }

                    if (callback !== null) {
                        callback(result);
                    }
                });

    };

    self.login = function (callback) {

        var cmd = null;
        if (self.identityProviderResp !== null) {
            cmd = new loginSSOCmd(self.identityProviderResp);
        } else {
            var userId = self.userid();
            var password = self.password();
            cmd = new loginCmd(userId, password);
        }

        console.log("LOG IN CUSTOMER.JS");

        _iorderfast.command.send(cmd,
                function (data) { 
                    self.loginUserWithData(JSON.parse(data), callback);
                });

        // save/update the user name in local storage
        if (self.rememberMe()) {
 
            try {
                // save the user name to local storage
                localStorage.setItem("user-name", self.userid());
                localStorage.setItem("remember-me", self.rememberMe());
            } catch(e) {}
        } else {
            try {
                // remove the user from local storage
                localStorage.removeItem("user-name");
                localStorage.removeItem("remember-me");
            } catch(e) {}
        }
    };

    self.loginUserWithData = function (result, callback) {
        if (result.success === "true") {
            self.isLoggedIn(true);
            self.password("");
            self.passwordConfirmed("");
            self.userid(result.CUSTOMER.userid);
            self.firstname(result.CUSTOMER.firstname);
            self.lastname(result.CUSTOMER.lastname);
            self.email(result.CUSTOMER.email);
            self.accountNumber(result.CUSTOMER.accountNumber);
            self.phone(result.CUSTOMER.phone);
            self.gaid(result.CUSTOMER.guestaccountid);
            self.galidlogin(result.CUSTOMER.galidlogin);
            if (result.CUSTOMER.smsphone !== undefined) {
                self.sms(result.CUSTOMER.smsphone);
            }
            else if (result.CUSTOMER.phone !== undefined) {
                self.sms(result.CUSTOMER.phone);
            }
            self.address1(result.CUSTOMER.address1);
            self.address2(result.CUSTOMER.address2);
            self.city(result.CUSTOMER.city);
            self.state(result.CUSTOMER.state);
            self.zip(result.CUSTOMER.zip);
            self.company(result.CUSTOMER.company);
            self.customerProfileId = result.CUSTOMER.customerprofileid;
            self.changePasswordLogin(result.CUSTOMER.changepassword.toLowerCase().trim());
            self.thirdpartyaccount(result.CUSTOMER.thirdpartyaccount);
            self.remembermfadate = result.CUSTOMER.remembermfadate;
            self.lastmfadate = result.CUSTOMER.lastmfadate;
            if (self.thirdpartyaccount() !== "") {
                self.isThirdPartySSO(true);
            }

            if (result.CUSTOMER.ACCOUNTSELFMANAGEMENT !== undefined && result.CUSTOMER.ACCOUNTSELFMANAGEMENT !== null) {
                if (result.CUSTOMER.ACCOUNTSELFMANAGEMENT.hasOwnProperty("accountselfmanage")) {
                    self.localaccountselfmanage = result.CUSTOMER.ACCOUNTSELFMANAGEMENT.accountselfmanage;
                }
            }
            self.isGuest(false);
            if (result.CUSTOMER.hasOwnProperty("notes")) {
                self.notes(result.CUSTOMER.notes);
            }
            if (result.CUSTOMER.smsmobilenotification == 'true') {
                self.smsnotification(result.CUSTOMER.smsmobilenotification.toLowerCase().trim());
            }
            if (result.CUSTOMER.emailnotification == 'true') {
                self.emailnotification(result.CUSTOMER.emailnotification.toLowerCase().trim());
            }
            if (result.CUSTOMER.displaysavepayment) {
                var isTrueSet = (result.CUSTOMER.displaysavepayment.toLowerCase().trim() === 'true');
                self.displaysavepayment(isTrueSet);
            }

            //populate allergies
            if (result.CUSTOMER.allergies && result.CUSTOMER.allergies.allergy) {
                var resultAllergies = objectToArray(result.CUSTOMER.allergies.allergy);
                $.each(resultAllergies, function () {
                    self.allergies.push(this);
                });
            }


            // populate the payment methods
            self.paymentMethod.removeAll();
            if ((result.CUSTOMER.hasOwnProperty("PAYMENT")) &&
                (result.CUSTOMER.PAYMENT.length > 0)) {
                for (var i = 0; i < result.CUSTOMER.PAYMENT.length; i++) {
                    if (result.CUSTOMER.PAYMENT[i].id.length > 0) {
                        self.paymentMethod.push(result.CUSTOMER.PAYMENT[i]);
                    }
                }
            }

            //populate reward offers
            self.localAccountRewardOffers.removeAll();
            if (result.CUSTOMER.hasOwnProperty("OFFER")) {
                result.CUSTOMER.OFFER = objectToArray(result.CUSTOMER.OFFER);
                if (result.CUSTOMER.OFFER.length > 0) {
                    for (var b = 0; b < result.CUSTOMER.OFFER.length; b++) {
                        self.localAccountRewardOffers.push(result.CUSTOMER.OFFER[b]);
                        console.log("Added " + result.CUSTOMER.OFFER[b].name);
                    }
                }
            }

            // populate the local accounts
            self.localAccount.removeAll();
            if (result.CUSTOMER.hasOwnProperty("LOCALACCOUNT")) {
                result.CUSTOMER.LOCALACCOUNT = objectToArray(result.CUSTOMER.LOCALACCOUNT);
                if (result.CUSTOMER.LOCALACCOUNT.length > 0) {
                    for (var j = 0; j < result.CUSTOMER.LOCALACCOUNT.length; j++) {
                        if (result.CUSTOMER.LOCALACCOUNT[j].accountnumber.length > 0) {
                            if (result.CUSTOMER.LOCALACCOUNT[j].VOUCHERS) {
                                result.CUSTOMER.LOCALACCOUNT[j].VOUCHERS = objectToArray(result.CUSTOMER.LOCALACCOUNT[j].VOUCHERS);
                                if (result.CUSTOMER.LOCALACCOUNT[j].VOUCHERS.length > 0) {
                                    result.CUSTOMER.LOCALACCOUNT[j].balance = result.CUSTOMER.LOCALACCOUNT[j].VOUCHERS[0].a;
                                }
                            }
                            if (result.CUSTOMER.LOCALACCOUNT[j].usagetype === "incliningbalance") {
                                result.CUSTOMER.LOCALACCOUNT[j].balance = result.CUSTOMER.LOCALACCOUNT[j].limit - result.CUSTOMER.LOCALACCOUNT[j].balance; 
                            }
                            if (result.CUSTOMER.LOCALACCOUNT[j].hasOwnProperty('nodefaultlimit') && result.CUSTOMER.LOCALACCOUNT[j].nodefaultlimit == 'true') {
                                result.CUSTOMER.LOCALACCOUNT[j].limit = 'N/A';
                            }
                            self.localAccount.push(result.CUSTOMER.LOCALACCOUNT[j]);
                            if (_iorderfast.ordering.overridePriceLevel.length === 0) {
                                if (result.CUSTOMER.LOCALACCOUNT[j].pricelevel) {
                                    _iorderfast.ordering.overridePriceLevel = result.CUSTOMER.LOCALACCOUNT[j].pricelevel;
                                }
                            }
                        }
                    }
                }
            }
            // populate the all of the local accounts regardless of status
            self.allLocalAccountsNotArchivedNotPending.removeAll();
            if ((result.CUSTOMER.hasOwnProperty("ALLLOCALACCOUNTS")) &&
                (result.CUSTOMER.ALLLOCALACCOUNTS.length > 0)) {
                for (var q = 0; q < result.CUSTOMER.ALLLOCALACCOUNTS.length; q++) {
                    if (result.CUSTOMER.ALLLOCALACCOUNTS[q].accountnumber.length > 0) {
                        if (result.CUSTOMER.ALLLOCALACCOUNTS[q].VOUCHERS) {
                            result.CUSTOMER.ALLLOCALACCOUNTS[q].VOUCHERS = objectToArray(result.CUSTOMER.ALLLOCALACCOUNTS[q].VOUCHERS);
                            if (result.CUSTOMER.ALLLOCALACCOUNTS[q].VOUCHERS.length > 0) {
                                result.CUSTOMER.ALLLOCALACCOUNTS[q].balance = result.CUSTOMER.ALLLOCALACCOUNTS[q].VOUCHERS[0].a;
                            }
                        }
                        self.allLocalAccountsNotArchivedNotPending.push(result.CUSTOMER.ALLLOCALACCOUNTS[q]);
                        console.log("Added " + result.CUSTOMER.ALLLOCALACCOUNTS[q].accountnumber);
                    }

                }
                tempLocalTypeAccountStorage = self.allLocalAccountsNotArchivedNotPending();
                canBuildtempStorage = true;
            }
            else if (result.CUSTOMER.hasOwnProperty("ALLLOCALACCOUNTS") && !Array.isArray(result.CUSTOMER.ALLLOCALACCOUNTS)) {
                self.allLocalAccountsNotArchivedNotPending.push(result.CUSTOMER.ALLLOCALACCOUNTS);
                console.log("Added " + result.CUSTOMER.ALLLOCALACCOUNTS.accountnumber);

                tempLocalTypeAccountStorage = self.allLocalAccountsNotArchivedNotPending();
                canBuildtempStorage = true;
            }

            // populate the barcode accounts
            self.barcodeAccounts.removeAll();
            if (result.CUSTOMER.hasOwnProperty("BARCODE") && result.CUSTOMER.BARCODE.length > 0) {
                for (var c = 0; c < result.CUSTOMER.BARCODE.length; c++) {
                    if (result.CUSTOMER.BARCODE[c].accountnumber.length > 0) {
                        self.barcodeAccounts.push(result.CUSTOMER.BARCODE[c]);
                    }
                }
            }

            if (result.CUSTOMER.hasOwnProperty("NEXREWARDSGUESTACCOUNTLOCALTYPE")) {
                self.nexRewardsSignonBonus = result.CUSTOMER.NEXREWARDSGUESTACCOUNTLOCALTYPE.signonbonus;
            }

            _iorderfast.command.send(new requestLoyaltySettingsCmd(""),
                function (data) {
                    var result = JSON.parse(data);
                    if (result.success === "true") {
                        if (result.thirdpartyloyaltyenabled && result.thirdpartyloyaltyenabled === "true") {
                            if (result.isloyaltyalternate && result.isloyaltyalternate === "true") {
                                self.thirdpartyloyaltytype("loyalty2");
                            }
                            else {
                                self.thirdpartyloyaltytype("loyalty");
                            }
                        }
                    }
                });
        } else {
            self.password("");
            self.passwordConfirmed("");
        }

        if (callback !== null) {
            callback(result);
        }

        // clear the identity provider response regardless of the result of the login
        self.identityProviderResp = null;
    };

    self.logout = function () {
        self.isLoggedIn(false);
        _iorderfast.command.send(new logoutCmd());
        self.reset();
    };

    self.updatePaymentMethods = function (callback) {
        _iorderfast.command.send(new requestPaymentMethodsCmd(), function (data) {

            var result = JSON.parse(data);
            if (result.success.toLowerCase() === "true") {
                self.paymentMethod.removeAll();
                if ((result.PAYMENTMETHODS.hasOwnProperty("PAYMENT")) &&
                    (result.PAYMENTMETHODS.PAYMENT.length > 0)) {
                    for (var i = 0; i < result.PAYMENTMETHODS.PAYMENT.length; i++) {
                        if (result.PAYMENTMETHODS.PAYMENT[i].id.length > 0) {
                            self.paymentMethod.push(result.PAYMENTMETHODS.PAYMENT[i]);
                        }
                    }
                }
            }

            if (callback !== undefined) {
                callback(result);
            }
        });
    };

    self.isRewardsAccountActive = function (guestAccountLocalTypeId, gaid, callback) {
        _iorderfast.command.send(new getGuestAccountLocalCmd(gaid !== null ? gaid : self.gaid()), function (data) {
            var result = JSON.parse(data);
            if (result.success.toLowerCase() === "true") {
                var guestAccountLocals = [];
                if (result.hasOwnProperty("GUESTACCOUNTLOCAL")) {
                    guestAccountLocals = objectToArray(result.GUESTACCOUNTLOCAL);
                }

                for (var x = 0; x < guestAccountLocals.length; x++) {
                    gaLocalAccount = guestAccountLocals[x];
                    if (gaLocalAccount.localtypeid === guestAccountLocalTypeId && gaLocalAccount.usagetype === "rewardsonly") {
                        if (callback !== undefined) {
                            return callback(gaLocalAccount.status === "Active");
                        }
                    }
                }
            }
            if (callback !== undefined) {
                return callback(false);
            }
        });
    };

    self.reset = function (loadFromLocal) {
        loadFromLocal = (loadFromLocal === undefined); // by default try to load the user id from local storage
        self.userid("");
        self.email("");
        self.accountNumber("");
        self.firstname("");
        self.lastname("");
        self.password("");
        self.phone("");
        self.gaid("");
        self.galidlogin("");
        self.sms("");
        self.address1("");
        self.address2("");
        self.city("");
        self.state("");
        self.zip("");
        self.company("");
        self.specialInstructions("");
        self.notes("");
        self.defaultLocation("");
        self.pagernumber("");

        if (loadFromLocal) {
            self.loadFromLocal();          
	}
        self.isGuest(false);
        self.emailoncomplete(false);
        self.paymentMethod.removeAll();
    };

};

_iorderfast.customer = new customer();
_iorderfast.customer.loadFromLocal();
var data = function () {
    var self = this;

    self.init = function (callbackStatesLoaded) {
        self.getStates(callbackStatesLoaded);
    };

    self.getStates = function (callbackStatesLoaded) {
        _iorderfast.command.send(new getStatesCmd(), function (data) {
            var resp = JSON.parse(data);
            if (resp.success.toLowerCase() === "true") {
                _iorderfast.customer.states(resp.STATE);  // STATE is an array of the states
            } else {
                self.states([]);
            }
            _iorderfast.ssoenabled = resp.SSO.enabled;
            _iorderfast.displayaddress = resp.DISPLAYADDRESS.enabled;

            _iorderfast.displaycreateaccount = resp.DISPLAYCREATEACCOUNT.enabled;

            _iorderfast.passwordstrength = ko.observable("");
            _iorderfast.passwordminlength = ko.observable("");
            _iorderfast.passwordmaxlength = ko.observable("");
            _iorderfast.policyfootermessage = ko.observable("");

            _iorderfast.passwordstrength(resp.AUTHENTICATION.oopasswordstrength.trim());
            _iorderfast.passwordminlength(resp.AUTHENTICATION.oopasswordminlength);
            _iorderfast.passwordmaxlength(resp.AUTHENTICATION.oopasswordmaxlength);
            _iorderfast.policyfootermessage(resp.PRIVACYPOLICY.policyfootermessage);

            if (callbackStatesLoaded) {
                callbackStatesLoaded();
            }
        });
    };
};

_iorderfast.data = new data();
function DTOScanTemplate() {

    var self = this;

    self.items = ko.observableArray();
    self.scannedUPC = ko.observable();
    self.isScanPopup = ko.observable(false);

    self.reset = function () {
        ResetDTOScanTemplate(_iorderfast.ordering.CancelScannedOrderPrompt());
    };

    self.ReviewScannedBarcode = function (scannedCode) {
        _iorderfast.DTOScanTemplate.UpdateScanItemsError("");
        self.scannedUPC(scannedCode);

        _iorderfast.command.send(new scannedItemLookupCmd(self.scannedUPC(), GetMobileOSUsed()), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                self.CreateScannedItemAndAddIt(result);
            }
            else {
                self.ClearHeaderText();
                console.log("UPC [" + self.scannedUPC() + "] was not found.");
                _iorderfast.DTOScanTemplate.UpdateScanItemsError('Error: ' + result.message.replace('Error: ', ''));
            }
        });
    };

    self.CreateScannedItemAndAddIt = function (result) {
        if (!Array.isArray(result.MATCHEDITEM)) {
            result.MATCHEDITEM = [result.MATCHEDITEM];
        }
        var scannedItemName;
        for (var i = 0; i < result.MATCHEDITEM.length; i++) {
            var scannedItem = new DTOScanItem(result.MATCHEDITEM[i].upc, result.MATCHEDITEM[i].posid, result.MATCHEDITEM[i].name, result.MATCHEDITEM[i].price, result.MATCHEDITEM[i].xmlString, 1);
            console.log("UPC [" + self.scannedUPC() + "], with POSID [" + result.MATCHEDITEM[i].posid + "] was added.");
            self.AddItem(scannedItem);
            scannedItemName = result.MATCHEDITEM[i].name;
        }
        if (result.MATCHEDITEM.length > 1) {
            scannedItemName = undefined;
        }
        self.UpdateHeaderText(scannedItemName);
    };

    self.AddItem = function (scannedItem) {
        if (self.ItemIsNotADuplicate(scannedItem)) {
            _iorderfast.ordering.addScannedItemToOrder(scannedItem.posid, '', null, null, this.isScanPopup);
            self.items.push(scannedItem);
        }
        else {
            self.IncreaseOrderItemQty(scannedItem);
        }

        self.EnableHtmlCheck();
    };

    self.UpdateHeaderText = function (scannedItem) {
        var headerText;
        if (scannedItem !== undefined) {
            headerText = _iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemfeedback", "{0} Added!");
            headerText = headerText.replace("{0}", scannedItem);
        } else {
            headerText = _iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemfeedbackmulti", "Multiple Items Added!");
        }
        var scanItemHeader = $('#scanningHeader');
        if (scanItemHeader) {
            self.ClearHeaderText();
            scanItemHeader.text(headerText);
        }
        this.UpdateScanItemsMessage(headerText);
    };

    self.UpdateScanItemsMessage = function (message) {
        var scanPopupMessage = document.getElementById('scanItemsMessageText');
        if (scanPopupMessage) {
            scanPopupMessage.textContent = "";
            if (message) {
                scanPopupMessage.textContent = message;
            }
        }
    };

    self.UpdateScanItemsError = function (error) {
        var scanningError = document.getElementById('scanningError');
        var scanPopupError = document.getElementById('scanItemsMessageError');
        if (scanningError) { scanningError.textContent = error; }
        if (scanPopupError) { scanPopupError.textContent = error; }
    };

    self.ClearHeaderText = function () {
        var scanItemHeader = $('#scanningHeader');
        if (scanItemHeader) {
            scanItemHeader.empty();
        }
    };

    self.IncreaseOrderItemQty = function (scannedItem) {
        for (var i = 0; i < self.items().length; i++) {
            if (self.items()[i].posid === scannedItem.posid) {
                self.items()[i].increaseQty();
            }
        }
    };

    self.EnableHtmlCheck = function () {
        if (self.items().length > 0) {
            _iorderfast.ordering.calculateTotal(function (success, timesUpdated) {
                if (success) {
                    EnableCheckoutButton(); //orderinstore.js
                }
            });
        }
    };

    self.ItemIsNotADuplicate = function (scannedItem) {
        var isUnique = true;
        for (var i = 0; i < self.items().length; i++) {
            if (self.items()[i].posid === scannedItem.posid) {
                isUnique = false;
            }
        }
        return isUnique;
    };

    self.RemoveMarkedItem = function () {
        self.ClearHeaderText();
        for (var i = 0; i < self.items().length; i++) {
            if (self.items()[i].markedForRemoval()) {
                _iorderfast.ordering.removeFromOrder(self.items()[i].posid);
                self.items.remove(self.items()[i]);
            }
        }
        self.DisableHtmlCheck();
    };

    self.UpdateItemQuantity = function (scannedItem, deltaAmount) {
        self.ClearHeaderText();
        for (var i = 0; i < _iorderfast.ordering.order.ITEM.length; i++) {
            if (_iorderfast.ordering.order.ITEM[i].posid == scannedItem.posid) {
                _iorderfast.ordering.sendUpdateQuantity(i, deltaAmount, false);
            }
        }
    };

    self.DisableHtmlCheck = function () {
        if (self.items().length <= 0) {
            DisableCheckoutButton(); //orderinstore.js
        }
    };

    self.ScannedOrderSubtotal = ko.computed(function () {
        var total = 0;
        for (var i = 0; i < self.items().length; i++) {
            total += Number(self.items()[i].price) * Number(self.items()[i].itemQty());
        }
        return FormatCurrency(total);
    });

    self.UpdateScanItemsPopupVisibility = function (canScan) {
        var visibility = (_iorderfast.customer.isLoggedIn() && canScan) ? 'visible' : 'hidden';
        if (!(typeof canScanItems !== 'undefined' && canScanItems === true)) {
            visibility = false;
        }
        if ($('#navScanItems') !== null) {
            $('#navScanItems').css('visibility', visibility);
        }
    };

    self.ShowScanItemsPopup = function () {
        this.isScanPopup = true;
        var scanItemsPopup = $.extend(true, {}, _iorderfast.assets.popupManager.scanItemsPopup);
        scanItemsPopup.header = _iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemsheader", "Scan Items!");
        scanItemsPopup.buttons[0].text = _iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemsdone", "Done");
        scanItemsPopup.buttons[0].clickEvent = "_iorderfast.DTOScanTemplate.CleanupScanItemsPopup()";
        _iorderfast.assets.popupManager.showPopup(scanItemsPopup);
        $('#scanner-container').empty();
        GetScanditLicenseKey();
    };

    self.CleanupScanItemsPopup = function () {
        this.isScanPopup = false;
        $('#scanner-container').empty();
        // refresh if on order review screen
        if (_iorderfast.ordering.isOrderReview) {
            _nex.ordering.loadOrderReview();
        }
    };
}

function FormatCurrency(value) {
    if (isNaN(value)) {
        return "NaN";
    }
    return "$" + Number(value).toFixed(2);
}

function ResetDTOScanTemplate(isCancelled) {
    if (isCancelled) {
        _iorderfast.DTOScanTemplate = new DTOScanTemplate();
    }
}

function DTOScanItem(upc, posid, name, price, xmlString, qty) {

    var self = this;
    self.upc = upc;
    self.posid = posid;
    self.itemDescription = name;
    self.price = price;
    self.xmlString = xmlString;
    self.itemQty = ko.observable(qty);
    self.markedForRemoval = ko.observable(false);
    self.formattedPrice = ko.computed(function () {
        if (price === undefined) return "";

        return "$" + Number(price).toFixed(2);
    });

    self.increaseQty = function () {
        self.itemQty(self.itemQty() + 1);
        _iorderfast.DTOScanTemplate.UpdateItemQuantity(self, 1);
    };
    self.decreaseQty = function () {
        var newQty = self.itemQty() - 1;
        if (newQty > 0) {
            self.itemQty(newQty);
            _iorderfast.DTOScanTemplate.UpdateItemQuantity(self, -1);
        }
        else {
            self.markedForRemoval(true);
            self.confirmRemoval();
        }
    };

    self.confirmRemoval = function () {
        var yesNo = $.extend(true, {}, _iorderfast.assets.popupManager.yesNoPopup);
        yesNo.message = _iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemsremoveitemfromorder", "Are you sure you want to remove this item from your order?");
        yesNo.buttons[0].text = "Yes, Remove Item";
        yesNo.buttons[0].clickEvent = "_iorderfast.DTOScanTemplate.RemoveMarkedItem();";
        yesNo.buttons[1].text = "No, Keep Item";
        _iorderfast.assets.popupManager.showPopup(yesNo);
    };
}

function GetMobileOSUsed() {
    var userAgent = navigator.userAgent || navigator.vendor || window.opera;

    if (/windows phone/i.test(userAgent)) {
        return "Windows Phone";
    }

    if (/android/i.test(userAgent)) {
        return "Android";
    }

    if (/iPad|iPhone|iPod/.test(userAgent) && !window.MSStream) {
        return "iPhone";
    }

    return "Unknown OS";
}
/*
 * futureorder.js - (phase)
 * used to display the future order options at the start of an order
 */
var futureOrder = function () {
    var self = this;

    self.futureUpFront = false;
    self.pickupTimeUpFront = false;
    self.isStoreClosed = false;
    self.selectTimeForm = null;
    self.isFutureOrder = false;
    self.askForRewards = true;
    self.filtertimeslots = false;

    self.start = function () {

        // reset the order and payment info
        _iorderfast.ordering.reset();
        _iorderfast.checkoutService.reset();
        _iorderfast.checkoutTender.reset();

        self.GrabStoreFutureSettings();

        noOrderTypesHavePickUpTimes = false;

        self.GetAvailableOrderTypes();
        var ordertypefilterenabled = _iorderfast.assets.theme.paymentProfile.ordertypefilterenabled;
        var numServiceTypes = _iorderfast.checkoutService.serviceTypes().reduce(function (n, serviceType) {
            return n + (serviceType.visible != 'false');
        }, 0);

        if (_iorderfast.robotDelivery === true && self.pickupTimeUpFront) {
            _iorderfast.checkoutService.loadServiceTypes(self.filtertimeslots, true, function () {
                self.checkForFutureOrder();
            });            
        }
        //if filtering time slots by order type and pick up times up front show the order types pop up. If that pop up has no ordertypes then show store is cloed message
        else if (self.filtertimeslots && self.pickupTimeUpFront) { 
            //If order type filters are enabled. Check to make sure something is still visible.
            //Only check that there are no order types when you are filtering on order type. 
            if (ordertypefilterenabled !== undefined && ordertypefilterenabled === 'true') {
                if (numServiceTypes > 0) {
                    //Do Nothing
                } else {
                    _iorderfast.noOrderTypesHavePickUpTimes = true;
                }
            }

            if (!_iorderfast.noOrderTypesHavePickUpTimes) {
                _iorderfast.checkoutService.loadServiceTypes(self.filtertimeslots, true, function () {
                    self.checkForFutureOrder();
                });
            }
            else {
                self.checkForFutureOrder();
            }
        }
        else if (self.filtertimeslots && !self.pickupTimeUpFront) { //if we are filtering by ordertype and we are choosing at the end of the order validate that we have order types and then show closed store message if we dont. 
            _iorderfast.command.send(new loadAvailableOrderTypesCmd(), function (data) {
                var result = JSON.parse(data);
                if (result.success === "true") {
                    var availableOrderTypes = objectToArray(result.ORDERTYPES.ORDERTYPE);
                    if (availableOrderTypes.length > 0) {
                        _iorderfast.noOrderTypesHavePickUpTimes = false;
                    } else {
                        _iorderfast.noOrderTypesHavePickUpTimes = true;
                    }



                    //If order type filters are enabled. Check to make sure something is still visible. 
                    if (ordertypefilterenabled !== undefined && ordertypefilterenabled === 'true') {
                        // build the dico pop up but don't show
                        _iorderfast.checkoutService.loadServiceTypes(self.filtertimeslots, false, function () {

                            // check the service types again if anything is visible.  This happens after the dico build to make sure the store closes at the front. 
                            numServiceTypes = _iorderfast.checkoutService.serviceTypes().reduce(function (n, serviceType) {
                                return n + (serviceType.visible != 'false');
                            }, 0);

                            //this validates we have at least 1 service type
                            //if we don't then close the store
                            //this handles a pick up in back but no service types will be there when ya get there. 
                            if (numServiceTypes > 0) {
                                //Do Nothing
                            } else {
                                _iorderfast.noOrderTypesHavePickUpTimes = true;
                            }

                            self.checkForFutureOrder();
                        });

                    } else {
                        self.checkForFutureOrder();
                    }
                }
                });
        }
        else { // this would be for non order type filter orders. This will flow down the old logic and determine if the store is closed or not. 
            //GetAvailableOrderTypes
            self.GetAvailableOrderTypes();

            //If order type filters are enabled. Check to make sure something is still visible. 
            //Only check that there are no order types when you are filtering on order type. 
            if (ordertypefilterenabled !== undefined && ordertypefilterenabled === 'true') {
                if (numServiceTypes > 0) {
                    //Do Nothing
                } else {
                    _iorderfast.noOrderTypesHavePickUpTimes = true;
                }
            }

            self.checkForFutureOrder();      
        }
    };

    self.GetAvailableOrderTypes = function () {
        _iorderfast.checkoutService.AddDineInOrderType();
        _iorderfast.checkoutService.AddPickupOrderType();
        _iorderfast.checkoutService.AddDriveThruOrderType();
        _iorderfast.checkoutService.AddDeliveryOrderType();
        _iorderfast.checkoutService.AddCustomOrderTypes();
        _iorderfast.checkoutService.ApplyOrderTypeFilters();

    };

    self.checkForFutureOrder = function () {
        self.isFutureOrder = false;

        self.GrabStoreFutureSettings();

        _iorderfast.checkoutService.loadAvailableDates();

        if (self.WeDisplayNoAvailablePickupTimes() && _iorderfast.robotDelivery === false) {
            self.showNoAvailablePickupTimes();
        }
        else {

            self.LoadPrevOrdersOrLoadFuturePhase();

            self.PromptForRewards();
        }
    };

    self.GrabStoreFutureSettings = function () {

        self.filtertimeslots = (_iorderfast.assets.theme.system.hasOwnProperty('filtertimeslots') &&
            (_iorderfast.assets.theme.system.filtertimeslots.toLowerCase() === 'true'));

        self.futureUpFront = (_iorderfast.assets.theme.system.hasOwnProperty('futureorderupfront') &&
            (_iorderfast.assets.theme.system.futureorderupfront.toLowerCase() === 'true'));

        self.pickupTimeUpFront = (_iorderfast.assets.theme.system.hasOwnProperty('openpickuptimeupfront') &&
            (_iorderfast.assets.theme.system.openpickuptimeupfront.toLowerCase() === 'true'));

        self.isStoreClosed = !_iorderfast.loc.isOpen;
    };

    self.WeDisplayNoAvailablePickupTimes = function () {

        var filtertimeslots = (_iorderfast.assets.theme.system.hasOwnProperty('filtertimeslots') &&
            (_iorderfast.assets.theme.system.filtertimeslots.toLowerCase() === 'true'));

        var custometimeslots = (_iorderfast.assets.theme.system.hasOwnProperty('filtertimeslotscustom') &&
            (_iorderfast.assets.theme.system.filtertimeslots.toLowerCase() === 'true'));

        var custometimesenabled = filtertimeslots && custometimeslots;

        var ordertypefilterenabled = _iorderfast.assets.theme.paymentProfile.ordertypefilterenabled;

        if ((!custometimesenabled && _iorderfast.checkoutService.fulfillmentDates().length === 0) || (_iorderfast.noOrderTypesHavePickUpTimes && (filtertimeslots || ordertypefilterenabled))) {
            return true;
        }
        else {
            return false;
        }
    };

    self.LoadPrevOrdersOrLoadFuturePhase = function () {
        // only load the future order phase if the location is configured for one of the following
        // 1. fulfill time at the start of the order
        // 2. prompt for future order if the location is currently closed
        if (self.pickupTimeUpFront ||
            self.futureUpFront ||
            self.isStoreClosed) {
            // load this phase
            _iorderfast.assets.phaseManager.phaseLoaded = self.phaseLoaded;
            _iorderfast.assets.phaseManager.changePhase("futureorder");
            _iorderfast.assets.phaseManager.phaseUnloaded = self.phaseUnloaded;

            $('#futureorder').attr("style", "visibility:hidden");
        } else {
            // go to ordering
            _iorderfast.previousOrders.start();
        }
    };

    self.PromptForRewards = function () {
        var genericTenderType = _iorderfast.assets.theme.paymentProfile.promptfornexteprewardscard;
        var promptForRewardsSignUp = _iorderfast.assets.theme.paymentProfile.promptforsignupinmobile;
        if (promptForRewardsSignUp && promptForRewardsSignUp === "true") {
            // if promptfornexteprewardscard has a value, then rewards are enabled
            if (genericTenderType && genericTenderType !== "") {
                _iorderfast.customer.isRewardsAccountActive(_iorderfast.loc.nexRewardsLocalTypeId.toString(), null, function (isRewardsAccountActive) {
                    console.log("Rewards enabled - guest account rewards active: " + isRewardsAccountActive);

                    // if rewards are not active and haven't already asked, ask to sign up
                    if (self.askForRewards && isRewardsAccountActive === false) {
                        var yesNo = $.extend(true, {}, _iorderfast.assets.popupManager.yesNoPopup);
                        yesNo.message = _iorderfast.assets.theme.getTextAttribute("REWARDS", "signupforrewards", "Would you like to sign up for rewards?");
                        yesNo.buttons[0].text = _iorderfast.assets.theme.getTextAttribute("REWARDS", "yessignup", "YES, SIGN UP");
                        yesNo.buttons[0].clickEvent = "_iorderfast.nav.loadContent('changeaccount');";
                        yesNo.buttons[1].text = _iorderfast.assets.theme.getTextAttribute("REWARDS", "noskipsignup", "NO, SKIP SIGN UP");
                        _iorderfast.assets.popupManager.showPopup(yesNo);
                        self.askForRewards = false;
                    }
                });
            }
            else {
                console.log("Rewards disabled - promptfornexteprewardscard is missing or empty");
            }
        }
        else {
            console.log("Rewards disabled - promptForRewardsSignUp is false or empty");
        }
    };

    self.phaseLoaded = function () {
        
        console.log("futureOrders.phaseLoaded - start");
		
        var futureDays = _iorderfast.loc.futureOrderDays;
        var msg = "";
        var popup = null;
        var messageText = null;
	
        if ((self.isStoreClosed && self.futureUpFront) || (!self.isStoreClosed && self.pickupTimeUpFront))
        {
            //prompt for pickup time up front if the store is closed and futureupfront is true 
            //OR prompt for pickup time up front if the store is open and pickupTimeUpFront is true
            self.showSelectTime();
        }
        else if(self.isStoreClosed && futureDays > 0 && !self.futureUpFront)
        {							
            msg = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "message", "This store is currently closed, would you like to place a future order?");
			
            // ask the guest if they would like to place a future order
            var futureProp = $.extend(true, {}, _iorderfast.assets.popupManager.futurePopup);
            futureProp.message = msg;
            futureProp.buttons[0].text = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "placeorder", "YES");
            futureProp.buttons[0].clickEvent = "_iorderfast.futureOrder.placeFutureOrder(true)";
            futureProp.buttons[1].clickEvent = "_iorderfast.futureOrder.placeFutureOrder(false)";
            _iorderfast.assets.popupManager.showPopup(futureProp, function () {
                if (self.isFutureOrder) {
                    // go to ordering
                    _iorderfast.previousOrders.start();
                } else {
                    _iorderfast.nav.loadContent('splash');
                }
            });
        }
        else if(self.isStoreClosed)
        {
            msg = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "nooptions", "The store is currently closed");
					
            // the stores is closed..return the guest to the splash screen
            var messageClosedProp = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
            messageClosedProp.message = msg;
            _iorderfast.assets.popupManager.showPopup(messageClosedProp, function () {
                _iorderfast.nav.loadContent('splash');
            });
        } else {
            // this should not occur but if it does start the ordering process
            _iorderfast.previousOrders.start();
        }

        // set control button text
        _iorderfast.assets.theme.setControlButtonText("ctrl-cancel", _iorderfast.assets.theme.getTextAttribute("FUTUREORDER", "cancel", "CANCEL"));
        _iorderfast.assets.theme.setControlButtonText("ctrl-submit", _iorderfast.assets.theme.getTextAttribute("FUTUREORDER", "start", "START"));
    };

    self.phaseUnloaded = function () {
        try {
            ko.unapplyBindings(self.selectTimeForm, true);
            self.selectTimeForm = null;
        }
        catch (e) {
            // fail gracefully to ensure the phase is unloaded
        }
    };

    self.placeFutureOrder = function (placeOrder) {
        self.isFutureOrder = placeOrder;
    };

    self.showNoAvailablePickupTimes = function () {
        console.debug("Showing no available pickup times.");
        var msg = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "noavailablepickuptimes", "The store is not currently accepting orders");
        var btn = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "noavailablepickuptimesbutton", "Okay");
        // show error message
        var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.messagePopup);
        messageProp.message = msg;
        _iorderfast.assets.popupManager.showPopup(messageProp, function () {
            _iorderfast.nav.loadContent('splash');
        });
        var cancelButton = $('#popup-message #cancel');
        if (cancelButton && cancelButton.length > 0) {
            $('#popup-message #cancel').text(btn);
        }
    };

    self.showNoAvailablePickupTimesCustomTypes = function () {
        console.debug("Showing no available pickup times Custom Types.");
        var msg = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "noavailablepickuptimescustomtypes", "The Order Type You Selected Has No Timeslots Available. Please Select a Different Order Type.");
        var btn = _iorderfast.assets.theme.getTextAttribute("CLOSEDPROMPT", "noavailablepickuptimescustomtypesbutton", "Okay");
        // show error message
        var messageProp = $.extend(true, {}, _iorderfast.assets.popupManager.dismissibleMessagePopup);
        messageProp.message = msg;
        messageProp.buttons[0].text = btn;
        _iorderfast.assets.popupManager.showPopup(messageProp, function () {
            self.start();
        });
    };

    self.showSelectTime = function () {

        $('#futureorder').attr("style", "visibility:visible");
        //// bind the customer data to the form
        ko.applyBindings(_iorderfast.checkoutService, document.getElementById('selecttime-form'));

        self.selectTimeForm = $("#selecttime-form");
    };

    self.submit = function () {
        if (self.selectTimeForm.valid()) {
            var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
            processingProp.message = _iorderfast.assets.theme.getTextAttribute("FUTUREORDER", "getdayparts", "Updating menu...");
            var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);
    

            // request the available day parts for the select time
            var fulfillment = _iorderfast.checkoutService.fulfillmentDate() + " " + _iorderfast.checkoutService.fulfillmentTime();
            _iorderfast.command.send(new getAvailableDayPartsCmd(fulfillment), function (data) {
                processingPopup.modal('hide');
                var result = JSON.parse(data);
                var success = (result.success === "true"); 
                if (success) {
                    // save the available day parts and start the ordering process
                    // the order process will only display menu items that match the day parts
                    _iorderfast.assets.theme.dayparts = result.DAYPARTS.DAYPART;

                    if (result.hasOwnProperty("ITEMS")) {
                        _iorderfast.assets.theme.items = result.ITEMS.ITEM;
                    }

                    if (_iorderfast.robotDelivery === true && _iorderfast.checkoutService.serviceType() === _iorderfast.robotDeliverOrderType) { // and is the correct ordertype
                        self.LockTimeSlotForRobot(true);
                    }
                    else {
                        _iorderfast.previousOrders.start();
                    }
                } else {
                    // show popup
                    $('#paymentError').empty();
                    $('#paymentError').append(nav.formatError('Processing Error', result.message));
                }
            });
        }
    };

    self.LockTimeSlotForRobot = function (isupfront) {
        var email = _iorderfast.customer.email();
        var phone = _iorderfast.customer.phone();
        var fname = _iorderfast.customer.firstname();
        var lname = _iorderfast.customer.lastname();
        _iorderfast.command.send(new RobotDeliveryLockTimeSlotCmd(_iorderfast.checkoutService.selectedDate(), _iorderfast.checkoutService.selectedTime(), email, phone, fname, lname), function (data) {
            var result = JSON.parse(data);
            var success = (result.success === "true");
            if (success && isupfront) {
                _iorderfast.previousOrders.start();
            }
            else if (success && !isupfront)
            {
                _iorderfast.checkoutTender.start();
            }
            else {
                self.ShowRobotTimeLockingError(isupfront);              
            }
        });
    };

    self.ShowRobotTimeLockingError = function (isupfront) {
        var errorProp = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
        errorProp.message = "Failed to reserve selected time.";
        _iorderfast.assets.popupManager.showPopup(errorProp);
        if (isupfront) {
            setTimeout(function () {
                $("#popup-error").modal('hide');
                _iorderfast.nav.loadContent('splash');
            }, 3500);
        }
        else {
            setTimeout(function () {
                $("#popup-error").modal('hide');

                _iorderfast.checkoutService.GetRobotDeliveryTimes();

            }, 2500);
        }
    };
    
};

_iorderfast.futureOrder = new futureOrder();
/* 
*   global-mobile.js - helper methods
*/

// auto-close bootstrap menu on touch
$('.navbar-collapse a').on("click", function (e) {
    $('.navbar-collapse').collapse('toggle');
});

// reset the nav bar positions
var correctNavbarPosition = true;
$(window).on('scroll', function () {
    if (correctNavbarPosition) {
        var $nav = $(".navbar");
        var scrollTop = $(window).scrollTop();
        var offsetTop = $nav.offset().top;

        if (Math.abs(scrollTop - offsetTop) > 1) {
            $nav.css('position', 'absolute');
            setTimeout(function () {
                $nav.css('position', 'fixed');
            }, 1);
        }
    }
});

// copyright notice for mobile
function copyrightNotice() {

    var copyright = "Copyright 2014-2015 NEXTEP SYSTEMS, Inc. All rights reserved.";
    if (_iorderfast.authToken.hasOwnProperty("copyright")) {
        copyright = _iorderfast.authToken.copyright;
        while ((copyright.indexOf("%lt;") > 0) && (copyright.indexOf("%gt;") > 0)) {
            copyright = copyright.replace("%lt;", "<").replace("%gt;", ">");
        }
    }
    return copyright;
}

// uri formatting for mobile
uriFormatting = {
    iorderfastUri: "{IORDERFAST_URI}",
    scriptUri: function (uri) {
        if (((_iorderfast.isMobileApp && _nex.context !== 'mobileApp') && _pullFilesLocally) || inPreviewer()) {
            var mobileUri = this.iorderfastUri + "js";

            if (uri.indexOf(mobileUri) > -1) {
                uri = uri.replace(mobileUri, 'scripts');
            }
        }
        else {
            if (uri.indexOf(this.iorderfastUri) > -1) {
                uri = uri.replace(this.iorderfastUri, _iorderfast.authToken.uri);
            }
        }

        return uri;
    }
};


/*! A fix for the iOS orientationchange zoom bug.
 Script by @scottjehl, rebound by @wilto.
 MIT / GPLv2 License.
*/
(function (w) {

    // Windows Phone 8 fix 
    if ("-ms-user-select" in document.documentElement.style && navigator.userAgent.match(/IEMobile\/10\.0/)) {
        var msViewportStyle = document.createElement("style");
        msViewportStyle.appendChild(
            document.createTextNode("@-ms-viewport{width:auto!important}")
        );
        document.getElementsByTagName("head")[0].appendChild(msViewportStyle);
        return;
    }

    // This fix addresses an iOS bug, so return early if the UA claims it's something else.
    var ua = navigator.userAgent;
    if (!(/iPhone|iPad|iPod/.test(navigator.platform) && /OS [1-5]_[0-9_]* like Mac OS X/i.test(ua) && ua.indexOf("AppleWebKit") > -1)) {
        return;
    }

    var doc = w.document;

    if (!doc.querySelector) { return; }

    var meta = doc.querySelector("meta[name=viewport]"),
        initialContent = meta && meta.getAttribute("content"),
        disabledZoom = initialContent + ",maximum-scale=1",
        enabledZoom = initialContent + ",maximum-scale=10",
        enabled = true,
        x, y, z, aig;

    if (!meta) { return; }

    function restoreZoom() {
        meta.setAttribute("content", enabledZoom);
        enabled = true;
    }

    function disableZoom() {
        meta.setAttribute("content", disabledZoom);
        enabled = false;
    }

    function checkTilt(e) {
        aig = e.accelerationIncludingGravity;
        x = Math.abs(aig.x);
        y = Math.abs(aig.y);
        z = Math.abs(aig.z);

        // If portrait orientation and in one of the danger zones
        if ((!w.orientation || w.orientation === 180) && (x > 7 || ((z > 6 && y < 8 || z < 8 && y > 6) && x > 5))) {
            if (enabled) {
                disableZoom();
            }
        } else if (!enabled) {
            restoreZoom();
        }
    }

    w.addEventListener("orientationchange", restoreZoom, false);
    w.addEventListener("devicemotion", checkTilt, false);

})(this);

// Gets a query variable from the query string.
function getQueryVariable(variable) {
    var query = window.location.search.substring(1);
    var vars = query.split('&');
    for (var i = 0; i < vars.length; i++) {
        var pair = vars[i].split('=');
        if (decodeURIComponent(pair[0]) == variable) {
            return decodeURIComponent(pair[1]);
        }
    }
    console.log('Query variable %s not found', variable);
}


function checkForInquiry(selectedName) {
    var ibDiscountApplied = _iorderfast.checkoutTender.gaDiscountAlreadyApplied("incliningbalance");
    var dbDiscountApplied = _iorderfast.checkoutTender.gaDiscountAlreadyApplied("decliningbalance");
    if (ibDiscountApplied || dbDiscountApplied) {
        _iorderfast.checkoutTender.applyPayment(false);
    }
    if ((selectedName == "decliningbalance" && !dbDiscountApplied) || (selectedName == "incliningbalance" && !ibDiscountApplied)) {
        var dt;
        if (selectedName == "decliningbalance") {
            dt = new decliningbalanceTender();
        }
        else {
            dt = new incliningbalanceTender();
        }
        dt.init();
        _iorderfast.command.send(new genericInquiryCmd(dt), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                if (result.GENERICINQUIRY.discountapplied == "true") {
                    var originalTender = _iorderfast.checkoutTender.currentTender;
                    var discountAmount = result.GENERICINQUIRY.discountamount;

                    var discount = new discountTender();
                    discount.init();
                    discount.id = result.GENERICINQUIRY.tenderid;
                    discount.type = result.GENERICINQUIRY.discountapplicationtype;
                    discount.model.amount(Number(discountAmount));
                    discount.model.type(result.GENERICINQUIRY.discountapplicationtype);
                    discount.model.value(result.GENERICINQUIRY.discountapplicationvalue);
                    discount.model.id(result.GENERICINQUIRY.discountid);
                    discount.model.name(result.GENERICINQUIRY.discountname);
                    discount.model.istaxexempt(result.GENERICINQUIRY.istaxexempt);
                    discount.model.makeordertaxexempt(result.GENERICINQUIRY.makeordertaxexempt);
                    discount.model.receiptText(result.GENERICINQUIRY.receipttext);
                    discount.model.receiptTextLanguage(result.GENERICINQUIRY.receipttextlanguage);

                    if (result.GENERICINQUIRY.gatype == "DECLININGBALANCE") {
                        $("#tenderType").val("decliningbalance");
                        discount.model.associatedGuestAccount("decliningbalance");
                    }
                    else {
                        $("#tenderType").val("incliningbalance");
                        discount.model.associatedGuestAccount("incliningbalance");
                    }

                    _iorderfast.checkoutTender.currentTender = discount;

                    _iorderfast.checkoutTender.applyPayment(true);

                    _iorderfast.checkoutTender.currentTender = originalTender;
                    _iorderfast.checkoutTender.currentTender.model.limit(Number(result.GENERICINQUIRY.limit));
                }
            }
        });
    }
    else if (selectedName !== "" && (selectedName != "decliningbalance" && dbDiscountApplied) && (selectedName != "incliningbalance" && ibDiscountApplied)) {
        _iorderfast.checkoutTender.applyPayment(false);
    }
}

function getPrivacyPolicyDiv() {
    var policyDiv = document.createElement('div');
    policyDiv.id = "privacy-policy";
    policyDiv.className = "privacy-policy";

    var policyLink = document.createElement('a');
    policyLink.id = "privacy-policy-link";
    policyLink.innerHTML = "Privacy Policy";
    policyLink.className = "privacy-policy-link";
    policyLink.style.display = 'inline-block';
    policyLink.href = "#";
    policyLink.onclick = function () {
        getPrivacyPolicyLink();
        return false;
    };

    var policyFooter = document.createElement('div');
    policyFooter.id = "privacy-policy-link-footer";
    policyFooter.innerHTML = _iorderfast.policyfootermessage();
    policyFooter.className = "privacy-policy-link-footer";
    policyFooter.style.display = 'inline-block';

    policyDiv.appendChild(document.createElement('br'));
    policyDiv.appendChild(policyLink);
    policyDiv.appendChild(policyFooter);
    policyDiv.appendChild(document.createElement('br'));
    policyDiv.appendChild(document.createElement('br'));
    return policyDiv;
}

function dataURLtoBlob(dataurl) {
    var arr = dataurl.split(',');
    var mime = arr[0].match(/:(.*?);/)[1];
    var blobString = atob(arr[1]);
    var blobLength = blobString.length;
    var u8arr = new Uint8Array(blobLength);

    while (blobLength--) {
        u8arr[blobLength] = blobString.charCodeAt(blobLength);
    }
    return new Blob([u8arr], { type: mime });
}

function getPrivacyPolicyLink() {
    $("#privacy-policy-link").html("Opening...");
    _iorderfast.command.send(new getPrivacyPolicyCmd(), function (data) {
        try {
            var result = JSON.parse(data);
            var link = "https://www.nextepsystems.com/privacy";
            if (result.PRIVACYPOLICY && result.PRIVACYPOLICY.fileOrUrl && result.PRIVACYPOLICY.fileOrUrl === "pdf") {
                if (result.PRIVACYPOLICY && result.PRIVACYPOLICY.policy && result.PRIVACYPOLICY.policy !== "") {
                    var blob = dataURLtoBlob(result.PRIVACYPOLICY.policy);
                    link = window.URL.createObjectURL(blob);
                }
            }
            else if (result.PRIVACYPOLICY && result.PRIVACYPOLICY.fileOrUrl && result.PRIVACYPOLICY.fileOrUrl === "url") {
                if (result.PRIVACYPOLICY && result.PRIVACYPOLICY.url && result.PRIVACYPOLICY.url !== "") {
                    link = result.PRIVACYPOLICY.url;
                }
            }
            window.open(link, '_blank');
        } catch (e) {

        } finally {
            $("#privacy-policy-link").html("Privacy Policy");
        }
    });
}

// Used to detect if we are using the UX previewer
function inPreviewer() {
    try {
        //the page will declare if it is the previewer or not
        return (_isPreviewer && _isPreviewer === true);
    } catch (e) {
        return false; //we are only the previewer if declared as the previewer! 
    }
}

// Return the text for another language.
function getMobileLanguageText(element, attributeName, language) {
    var text = "";

    if (element !== undefined) {
        if (element.constructor === Array) {
            // mulitple languages exist
            for (var i = 0; i < element.length; i++) {
                if ((element[i].languageid.toLowerCase() === "english") &&
                    (text.length === 0)) {
                    text = element[i][attributeName];  // load the english version by default
                }
                // check for alternate language text
                if (language && language.toLowerCase() !== "english" && element[i].languageid.toLowerCase() === language.toLowerCase()) {
                    text = element[i][attributeName];
                    if (text.length > 0) {
                        break;
                    }
                }
            }
        } else if (element.hasOwnProperty(attributeName)) {   // only one element exists so mulitple languages have not been defined
            text = element[attributeName];
        }
    }
    return text;
}
$.fn.extend({
    imageUpload: function(settings) {
        var control;
        if(Array.isArray(this)) {
            control = this[0];
        } else {
            control = this;
        }

        var root = control.closest(".avatar-container")[0];
        var initialPreview = settings.initialPreview;
        var defaultPreviewContent = settings.defaultPreviewContent;
        var allowedFileExtensions = settings.allowedFileExtensions;
        var browseIcon = settings.browseIcon;
        var removeIcon = settings.removeIcon;
        var removeTitle = settings.removeTitle;
        var maxFileSize = settings.maxFileSize;
        var errorContainer = settings.errorContainer;
        var msgErrorClass = settings.msgErrorClass;

        $(control).closest('form').id = "change-image-upload-form";

        var init = function () {
            var template = $.parseHTML(
                '<div class="file-input">' +
                    '<div class="file-preview">' +
                        '<div class="file-drop-disabled">' +
                            '<div class="file-preview-thumbnails file-preview-frame">' +
                                initialPreview +
                            '</div>' +
                            '<div class="clearfix"></div>' +
                            '<div class="file-preview-status text-center text-success"></div>' +
                            '<div class="kv-fileinput-error"></div>' +
                        '</div>' +
                    '</div>' +
                    '<div for="' + control[0].id + '" tabindex="500" class="btn btn-primary btn-file">' +
                        browseIcon +
                    '</div>' +
                    '<div id="btnRemoveSaveImage" type="button" tabindex="500" class="btn btn-default fileinput-remove fineinput-remove-button">' +
                        removeIcon +
                    '</div>' +
                '</div>');
            root.append(template[0]);
            $(control).attr('accept', allowedFileExtensions + "|image/*");
            $(control).detach().appendTo($(root).find('.btn-file')[0]);
        };
        
        init();
        //if changing a guest account, save the image after the file has been selected.
        $('#change-avatar').on("change fileclear", function (input) {
            var supportedFileTypes = [".jpg", ".png", "JPG", "PNG"];
            var passedFileTypeValidation = false;

            if(input.target.files.length > 0) {
                for(var i = 0; i < supportedFileTypes.length; i++) {
                    if($($("input[name*='avatar']")[0])[0].files[0].name.endsWith(supportedFileTypes[i])) {
                        passedFileTypeValidation = true;
                    }
                }
                if(passedFileTypeValidation) {
                    $($(".kv-fileinput-error")[0]).text("");
                    var reader = new FileReader();

                    reader.onload = function (e) {
                        $("#image-preview").attr('src', e.target.result);
                        disableRemoveButton();
                    };

                    reader.readAsDataURL(input.target.files[0]);

                    $("#change-image-upload-form").trigger("submit");
                } else {
                    $($(".kv-fileinput-error")[0]).text("File type not supported");
                }
            }
        });

        $('.btn-file').on("click", function (e) {
            $(this).find('input[type="file"]').trigger("click");
        });

        $('.btn-file input').on("click", function (e) {
            e.stopPropagation();
        });
    }
});

var guestAccountImage = function () {
    
    try {
        var encodedUserId = encodeURIComponent(_iorderfast.customer.userid());
        var defaultImage = "images/Avatar-Unisex-Default_295x295.jpg";

        $("input[name*='avatar']").imageUpload({
            initialPreview: "<img id='image-preview' class='file-preview-image' src=" + _iorderfast.command.apiUri() + "imageDownload/" + _iorderfast.authToken.code + "/" + encodedUserId + '?' + Math.random() * Math.random() + " onerror=this.src='" + defaultImage + "'>",
            defaultPreviewContent: "<img src=" + defaultImage + " id='default-image' class='file-preview-frame file-preview-initial'>",
            allowedFileExtensions: [".jpg", ".png", "JPG", "PNG"],
            browseIcon: '<i class="glyphicon glyphicon-plus"></i>',
            removeIcon: '<i class="glyphicon glyphicon-minus"></i>',
            removeTitle: 'Cancel or reset changes',
            maxFileSize: 1500,
            errorContainer: '#avatar-container-errors',
            msgErrorClass: 'alert alert-block alert-danger'
        });

        $('#change-image-upload-form').on('submit', function(e) {
            submit();
            e.preventDefault();
        });

        $('.fileinput-remove').on("click", function (e) {
            submit(true);
        });
    } catch (e) {

    }
    //This is used to get around the Safari IOS bug where empty input elements can cause FormData to crash.
    var getFormData = function (form) {
        var $inputs = $('input[type="file"]:not([disabled])', form);
        $inputs.each(function (_, input) {
            if(input.files.length > 0) return;
            $(input).prop('disabled', true);
        });
        var formData = new FormData(form);
        $inputs.prop('disabled', false);
        return formData;
    };

    var submit = function (remove) {

        var supportedFileTypes = [".jpg", ".png", "JPG", "PNG"];
        var passedFileTypeValidation = false;

        for(var i = 0; i < supportedFileTypes.length; i++) {
            if($($("input[name*='avatar']")[0])[0].files[0].name.endsWith(supportedFileTypes[i])) {
                passedFileTypeValidation = true;
            }
        }
               
        if(passedFileTypeValidation) {
            var defaultImage = "images/Avatar-Unisex-Default_295x295.jpg";
            var encodedUserId = encodeURIComponent(_iorderfast.customer.userid());
            var encodedFileName = encodeURIComponent($(".file-preview-image").attr("title"));
            var formData = getFormData($('#change-image-upload-form')[0]);
            if(remove) {
                $('#image-preview').attr('src', defaultImage);
                disableRemoveButton(true);
            }
            $.ajax({
                type: 'POST',
                enctype: 'multipart/form-data',
                url: _iorderfast.command.apiUri() + "/imageUpload/" + encodedFileName + "/" + _iorderfast.authToken.code + "/" + encodedUserId,
                data: formData,
                contentType: false,
                processData: false,
                cache: false,
                async: true,
                success: function (data, status, jqxhr) {
                    if(!remove) {
                        $('#image-preview').attr('src', _iorderfast.command.apiUri() + "imageDownload/" + _iorderfast.authToken.code + "/" + encodedUserId + '?' + Math.random() * Math.random());
                    } else {
                        $('#image-preview').attr('src', defaultImage);
                    }
                    disableRemoveButton();
                    $($(".kv-fileinput-error")[0]).text("");
                }
            });
        } else {
            $($(".kv-fileinput-error")[0]).text("File type not supported");
            disableRemoveButton();
        }
    };
};

function disableRemoveButton(override) {
    if ($("#image-preview").attr("src").length > 0 && $("#image-preview").attr("src") === "images/Avatar-Unisex-Default_295x295.jpg") {
        $("#btnRemoveSaveImage").attr("disabled", true);
    }
    else if (override) {
        $("#btnRemoveSaveImage").attr("disabled", true);
    }
    else {
        $("#btnRemoveSaveImage").attr("disabled", false);
    }
}

// The key handler helps with mobile users who are using their keyboard to navigate the site.
// This may be visually impaired users, or users who are just using a keyboard...
//
// Note on Screen Readers: If someone is using a screen reader, the key events are often intercepted, and will not be received!
// A screen reader may send a 'click' instead of an enter key... and may allow the user to use up and down arrows to 
// navigate rather than tabs.
function KeyHandler() {
    var self = this;

    // Debugging.
    self.debugEnabled = false;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug("KeyHandler", arguments);
        }
    };

    // Initialize to handle the tab and enter keys.
    self.initialize = function () {
        self.debug("initialize");
        $(document).on("keydown", function (e) {
            var keyCode = e.keyCode || e.which;
            //self.debug(e.which); // uncomment for debugging, this was creating a lot of spam
            if (keyCode === 13) {
                e.preventDefault(); 
                self.handleEnter();
            }
            if (keyCode === 9) { 
                if (self.handleTab()) {
                    e.preventDefault();
                }
            }
        });
    };

    // Handle the enter key.
    self.handleEnter = function handleEnter() {
        self.debug("handleEnter");
        // This code was added for accessibility for users who are using a keyboard to navigate the website.
        // We want it to work like the kiosk where the circle key is like 'enter'.
        // Sometimes a user will be navigating NEXTEP Mobile with a screen reader and sometimes without.
        // When they are using a screen reader, the enter key might be intercepted by the screen reader... and move the user along.
        // If they aren't using a screen reader, they expect the enter key to move ahead in the ordering process.
  
        // When you are on pages with a submit button, like the login page, it should handle that case.
        // This is a default in many browsers.
        var $submit = $("input[type='submit']");
        if ($submit.length > 0) {
            $(':focus').trigger("blur");
            $submit.trigger("click");
            return;
        }

        // Try to find the link or the onclick element and trigger a click on that.
        var $focused = $(':focus');
        var $link = $focused.find("a").first();
        if ($link.length === 0) {
            $link = $focused.find("[onclick]").first();
            if ($link.length === 0) {
                $link = $focused;
            }
        }
        self.debug("handleEnter: Triggering click");
        $link.trigger("click");
    };

    // Handle the tab key.
    self.handleTab = function () {
        self.debug("handleTab");

        // If there is a popup and we are on the last button, tab back to the first.
        var result = false;
        var $focused = $(':focus');
        var popupAlive = $(".modal:visible").length > 0;
        var onLastButton = $focused.attr("data-lastbutton") === "true";
        if (popupAlive && onLastButton) {
            self.debug("handleTab: Cycle to message text");
            $(".modal:visible #messageText").trigger("focus");
            result = true;
        }
        return result;
    };
}
/*
 * Loc.js
 */
var loc = function() {
    var self = this;

    self.id = ko.observable("");
    self.name = ko.observable("");
    self.address1 = ko.observable("");
    self.address2 = ko.observable("");
    self.city = ko.observable("");
    self.state = ko.observable("");
    self.zip = ko.observable("");
    self.phone = ko.observable("");
    self.fax = ko.observable("");
    self.hours = ko.observableArray();
    self.locations = ko.observableArray();

    self.locationlocaltypes = ko.observableArray();
    self.locationlocaltypeaccounts = ko.observableArray();

    // non-observable properties and methods
    self.status = "-1"; // status is unknown
    self.statusMessage = "";
    self.isOpen = false;
    self.futureOrderDays = 0;
    self.themeId = "";
    self.nexRewardsLocalTypeId = -1;

    self.checkLocationStatus = function (callback) {
        _iorderfast.command.send(new locationStatusCmd(),
                function (data) {
                    var result = JSON.parse(data);

                    self.status = result.status;

                    if (result.success === "true") {
                        self.statusMessage = result.statusmessage;
                        if (self.status === "0") {
                            self.name(result.LOCATION.name);
                            self.address1(result.LOCATION.address1);
                            self.address2(result.LOCATION.address2);
                            self.city(result.LOCATION.city);
                            self.state(result.LOCATION.state);
                            self.zip(result.LOCATION.zip);
                            self.phone(result.LOCATION.phone);
                            self.fax(result.LOCATION.fax);

                            self.hours(result.LOCATION.HOURS);

                            self.isOpen = (result.LOCATION.isopen.toLowerCase() === "true");

                            if (!isNaN(result.LOCATION.futureorderdays)) {
                                self.futureOrderDays = Number(result.LOCATION.futureorderdays);
                            }

                            if (!isNaN(result.LOCATION.nexrewardslocaltypeid)) {
                                self.nexRewardsLocalTypeId = Number(result.LOCATION.nexrewardslocaltypeid);
                            }
                        }
                    } else {
                        // error has occur on the server getting the status of the location
                        self.statusMessage = result.message;
                    }

                    if (callback !== null) {
                        callback();
                    }
                });
    };

    self.getLocations = function (callback) {
        _iorderfast.command.send(new getLocationsCmd(), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {

                if (result.Location) {

                    self.locations.removeAll();

                    for (var x = 0; x < result.Location.length; x++) {
                        if ( result.Location[x] && result.Location[x].themeid === _iorderfast.loc.themeId) {
                            var location = {
                                address: result.Location[x].address,
								address2: result.Location[x].address2,
								allowmobileordering: result.Location[x].allowmobileordering,
								city: result.Location[x].city,
								employeeendhour: result.Location[x].employeeEndHour,
								employeestarthour: result.Location[x].employeeStartHour,
								fax: result.Location[x].fax,
								fax2: result.Location[x].fax2,
								isapproved: result.Location[x].isApproved,
								isorderdeliveryenabled: result.Location[x].isOrderDeliveryEnabled,
								issupporthold: result.Location[x].isSupportHold,
								lat: result.Location[x].lat,
								locationid: result.Location[x].locationid,
								locationnumber: result.Location[x].locationnumber,
								lon: result.Location[x].lon,
								name: result.Location[x].name,
								phone: result.Location[x].phone,
								state: result.Location[x].state,
								themeId: result.Location[x].themeid,
								timezoneId: result.Location[x].timezoneId,
								zip: result.Location[x].zip
                            };

                            self.locations.push(location);
                        }
                    }
                }

                if (callback !== null) {
                    callback();
                }
            }
        });
    };
};

_iorderfast.loc = new loc();

/*
 * locationlocaltypeaccounts.js
 */
var locationlocaltypeaccounts = function() {
    var self = this;

    self.guestaccountlocalid = ko.observable("");
    self.guestaccountid = ko.observable("");
    self.accountnumber = ko.observable("");
    self.balance = ko.observable("");
    self.pointsbalance = ko.observable("");
    self.galimit = ko.observable("");
    self.status = ko.observable("");
    self.localtypeid = ko.observable("");
    self.name = ko.observable("");
    self.usagetype = ko.observable("");
    self.limit = ko.observable("");
    self.dailyusageamount = ko.observable("");
    self.requireoptin = ko.observable("");
    self.optedin = ko.observable("");

    self.optInOutButtonText = ko.computed(function () {
        if (self.optedin()) {
            return _iorderfast.assets.theme.getTextAttribute("ACCOUNTMANAGEMENT", "optoutbutton", "Opt-Out");
        }
        else {
            return _iorderfast.assets.theme.getTextAttribute("ACCOUNTMANAGEMENT", "optinbutton", "Opt-In");            
        }
    });

    self.applyGreyOutAccount = ko.computed(function () {
        if (self.requireoptin() && !self.optedin()) {
            return "greyOutAccount";
        }
        else {
            return "";
        }
    });

    self.localtypeaccounts = ko.observableArray();

    self.IsActive = ko.computed(function () {
        return self.status() == 'Active';
    });
    self.IsTransferrable = ko.computed(function () {
        if (self.pointsbalance() !== undefined) {
            return self.status() !== 'Locked' && (self.balance() > 0 || self.pointsbalance().replace(",", "") > 0);
        }
        else {
            return self.status() !== 'Locked' && (self.balance() > 0);
        }
    });

    self.filterDisplayedAccounts = ko.computed(function () {
        
        if (self.status() == 'Active') {
            return true;
        } else {
            if (_iorderfast.accountManagement !== undefined && _iorderfast.accountManagement.displayAllAccountTypes !== undefined) {
                return _iorderfast.accountManagement.displayAllAccountTypes();
            }
            else {
                return false;
            }
        }
    });

    self.accountChangefilterDisplayedAccounts = ko.computed(function () {

        if (self.status() === 'Active') {
            return true;
        } else {
            if (_iorderfast.accountChange !== undefined && _iorderfast.accountChange.displayAllAccountTypes !== undefined) {
                return _iorderfast.accountChange.displayAllAccountTypes();
            }
            else {
                return false;
            }
        }
    });
        
    // non-observable properties and methods
    self.getlocationlocaltypeaccounts = function (callback) {
        _iorderfast.command.send(new getLocationLocalTypeAccountsCmd(callback),
            function (data) {

                var result = JSON.parse(data);
                
                var accountsArray = buildLocationLocalTypeAccount(result);
                if (accountsArray.length > 0) {
                    self.localtypeaccounts.removeAll();
                    for (var i = 0; i < accountsArray.length; i++) {
                        self.localtypeaccounts.push(accountsArray[i]);
                    }
                }        
                
            });
    };
};

function assignLocalTypeAccount (callback) {
    _iorderfast.command.send(new assignLocalTypeAccountCmd(callback[0], callback[1], callback[2]),
        function (data) {
            var result = JSON.parse(data);
            rebindDisplayedLocalTypeAccounts(result);
            _iorderfast.accountManagement.closeModals();
        });

}

function deactivatelocaltypeaccounts (callback) {
    _iorderfast.command.send(new deactivateLocalTypeAccountCmd(callback[0], callback[1], callback[2]),
        function (data) {
            var result = JSON.parse(data);
            rebindDisplayedLocalTypeAccounts(result);
            _iorderfast.accountManagement.closeModals();
        });
}

function transferlocatypeaccountfunds (callback) {
    _iorderfast.command.send(new transferLocalTypeAccountFundsCmd(callback),
        function (data) {
            var result = JSON.parse(data);
            rebindDisplayedLocalTypeAccounts(result);
            _iorderfast.accountManagement.closeModals();
        });
}

function updateCustomerLocalAccounts(data) {
    console.log("Updating CUSTOMER LocalAccounts");
    for (var j = 0; j < data.length; j++) {
        for (var i = 0; i < _iorderfast.customer.localAccount().length; i++) {
            if (_iorderfast.customer.localAccount()[i].accountnumber == data[j].accountnumber()) {
                console.log(_iorderfast.customer.localAccount()[i].accountnumber + " is changing from: (" + _iorderfast.customer.localAccount()[i].balance + ", " + _iorderfast.customer.localAccount()[i].points + ") to (" + data[j].balance() + ", " + data[j].pointsbalance() + ").");
                _iorderfast.customer.localAccount()[i].balance = data[j].balance();
                _iorderfast.customer.localAccount()[i].points = data[j].pointsbalance();
            }
        }   
    }
}

function rebindDisplayedLocalTypeAccounts(data) {

    var accountsArray = buildLocationLocalTypeAccount(data);
    if (accountsArray.length > 0 && data.message === undefined) {
        _iorderfast.accountManagement.displayedLocalTypeAccounts.removeAll();
        for (var i = 0; i < accountsArray.length; i++) {
            _iorderfast.accountManagement.displayedLocalTypeAccounts.push(accountsArray[i]);
        }
        _iorderfast.accountManagement.displayedLocalTypeAccounts.sort();
        updateCustomerLocalAccounts(accountsArray);
        $('#PageError').empty();
    }
    else {
        if (_iorderfast.accountManagement !== undefined) {
            _iorderfast.accountManagement.responseMessage(accountsArray);
        
            $('#PageError').empty();
            $('#PageError').append('<div class="alert alert-danger" >Error: ' + data.message + '</div');
        
        }
    }
}

function buildLocationLocalTypeAccount (data) {    
    var result = data;
    var array = [];

    if (result.success === "true") {
        if (result.LOCATIONLOCALTYPEACCOUNT) {

            if (!Array.isArray(result.LOCATIONLOCALTYPEACCOUNT)) {
                result.LOCATIONLOCALTYPEACCOUNT = [result.LOCATIONLOCALTYPEACCOUNT];
            }
           
            for (var i = 0; i < result.LOCATIONLOCALTYPEACCOUNT.length; i++) {

                var ca = new locationlocaltypeaccounts();
                ca.guestaccountlocalid(result.LOCATIONLOCALTYPEACCOUNT[i].guestaccountlocalid);
                ca.guestaccountid(result.LOCATIONLOCALTYPEACCOUNT[i].guestaccountid);
                ca.accountnumber(result.LOCATIONLOCALTYPEACCOUNT[i].accountnumber);
                ca.balance(result.LOCATIONLOCALTYPEACCOUNT[i].balance);
                ca.pointsbalance(result.LOCATIONLOCALTYPEACCOUNT[i].pointsbalance);
                ca.galimit(result.LOCATIONLOCALTYPEACCOUNT[i].galimit);
                ca.status(result.LOCATIONLOCALTYPEACCOUNT[i].status);
                ca.localtypeid(result.LOCATIONLOCALTYPEACCOUNT[i].localtypeid);
                ca.name(result.LOCATIONLOCALTYPEACCOUNT[i].name);
                ca.usagetype(result.LOCATIONLOCALTYPEACCOUNT[i].usagetype);
                ca.limit(result.LOCATIONLOCALTYPEACCOUNT[i].limit);
                ca.dailyusageamount(result.LOCATIONLOCALTYPEACCOUNT[i].dailyusageamount);
                

                array.push(ca);
            }
        }
    }
    else if (result.success === "false") {
        return result.message;
    }
    return array;
}

function buildLocationLocalTypeAccountFromCustomerData (data)
{
    var result = data;
    var array = [];

    for(var i = 0; i < data.length; i++)
    {
        var ca = new locationlocaltypeaccounts();
        ca.guestaccountlocalid(data[i].guestaccountlocalid);
        ca.guestaccountid(data[i].guestaccountid);
        ca.accountnumber(data[i].accountnumber);
        ca.balance(data[i].balance);
        ca.pointsbalance(data[i].points);
        ca.galimit(data[i].galimit);
        ca.status(data[i].status);
        ca.localtypeid(data[i].localtypeid);
        ca.name(data[i].typename);
        ca.usagetype(data[i].usagetype);
        ca.limit(data[i].limit);
        ca.requireoptin(data[i].requireoptin === 'true');
        ca.optedin(data[i].optedin === 'true');

        array.push(ca);
    }

    return array;
}

/*
 * locationlocaltypes.js
 */
var locationlocaltypes = function () {
    var self = this;

    self.localtypeid = ko.observable("");
    self.name = ko.observable("");
    self.usagetype = ko.observable("");
    self.usageamount = ko.observable("");
    self.dailyusageamount = ko.observable("");
    self.responseMessage = ko.observable("");

    self.localtypes = ko.observableArray();

    // non-observable properties and methods
    self.getLocationLocalTypes = function (callback) {
        _iorderfast.command.send(new getLocationLocalTypesCmd(callback),
            function (data) {

                var result = JSON.parse(data);

                var typesArray = buildLocationLocalType(result);
                if (typesArray.length > 0) {
                    self.localtypes.removeAll();
                    for (var i = 0; i < typesArray.length; i++) {
                        self.localtypes.push(typesArray[i]);
                    }
                }
            });
    };
};

function buildLocationLocalType(data) {
    var result = data;
    var array = [];

    if (result.success === "true") {
        if (result.LOCATIONLOCALTYPE) {
            for (var i = 0; i < result.LOCATIONLOCALTYPE.length; i++) {
                var chargeableAccountType = {
                    localtypeid: result.LOCATIONLOCALTYPE[i].localtypeid,
                    name: result.LOCATIONLOCALTYPE[i].name,
                    usagetype: result.LOCATIONLOCALTYPE[i].usagetype,
                    usageamount: result.LOCATIONLOCALTYPE[i].usageamount,
                    dailyusageamount: result.LOCATIONLOCALTYPE[i].dailyusageamount
                };

                array.push(chargeableAccountType);
            }
        }
    }

    return array;
}

_iorderfast.locationlocaltypes = new locationlocaltypes();
// Manages ordering buttons for MVI.
function MviButtonManager() {
    var self = this;

    // Update the element to be accessible for visually impaired users.
    self.update = function (button, showChecked, quantity, limit) {
        if (!_nex.mviReader) {
            return;
        }
        console.debug("MVI Update called with showChecked set to " + showChecked);

        if (button.html.length <= 0) {
            console.debug('no html returning early');
            return;
        }

        if (button.html.find('[onclick]').length <= 0) {
            console.debug('no onclick returning early');
            return;
        }

        // We want to hide the actual button from screen readers... and inject a button that is friendly to screen readers.
        var $element = button.html.find('[onclick]').first();
        var $parent = $element.parent();
        $element.attr("aria-hidden", "true");
        $element.attr("tabindex", "-1");
      
        var clickScript = $element.attr("onclick");
        var labelText = self._getMviLabel(button.buttonText(), button.price(), button.descriptionText(), quantity);
       
        if (quantity > 0) {
            self._injectMviQuantity($parent, labelText);
        } else {
            self._injectMviElement($parent, labelText, showChecked, clickScript);
        }
    };

    // Generate a unique id for the element.
    self._generateId = function (parentElementId) {
        return "checkbox" + parentElementId;
    };

    // Inject a true semantically correct checkbox or button so screen readers like JAWS can work.
    self._injectMviElement = function ($element, labelText, checked, clickScript) {
        $element.find('.sritem').remove(); // we have to do .find(.sritem) rather than just $element.sritem for IE
        var id = self._generateId($element.attr("id"));
        if (checked === true || checked === false) { // checkboxes are explicitly set to true or false... not undefined, null, or empty string...
            self.injectCheckbox($element, id, checked, clickScript, labelText);
        } else { 
            $element.append('<button class="specialHidden sritem" onfocus="_nex.mviReader.buttonHasFocus(this);" onblur="_nex.mviReader.buttonHasBlur(this);" onclick="' + clickScript + '; ">' + labelText + '</div>');
        }
    };

    // Inject a semantically correct label on the element.
    self.getLabel = function (idFor, labelText) {
        var $element = $('<label>' + labelText + '</label>', {
            'for': idFor,
            'class': 'specialHidden sritem',
            'text': labelText});
        
        return $element;
    };

    // Inject a semantically correct checkbox on the element.
    self.injectCheckbox = function ($container, id, checked, clickScript, labelText) {
        var focusScript = "_nex.mviReader.buttonHasFocus(this);";
        var blurScript = "_nex.mviReader.buttonHasBlur(this);";

        // We are adding a refocus script to overcome an issue with NVDA and Firefox where checkboxes don't get announced when their state changes.
        // This refocus script adds a period or a , at the beginning to trick the screen reader into thinking the content changed, so it reads the text.
        // The reason the comma is needed is once the period was added, it would not announce 'unchcked' otherwise...
        // https://github.com/nvaccess/nvda/issues/5825
        var refocusScript = "$('#" + id + "').find('.hiddendot').before('<div class=hiddendot>,</div>');"; // This tricks it if the dot is there. It will be removed the second iteration.
        refocusScript += "$('#" + id + "').before('<div class=hiddendot>.</div>');"; // This is the fix from the site.

        refocusScript += "window.setTimeout(function() { ";
        refocusScript += clickScript;
        refocusScript += "$('#" + id + "').trigger('focus');";
        refocusScript += "}, 500);"; // Some delay needs to be added because otherwise the checkbox will be re-created while it is trying to read it. 

        var checkHtml = "";
        if (checked) {
            checkHtml = 'checked="checked"';
        }
        var $labelWithCheckbox = $('<label class="specialHidden sritem">' + labelText + '<input type="checkbox" onfocus="' + focusScript + '" onblur="' + blurScript + '" onclick="' + refocusScript + '" id="' + id + '" ' + checkHtml + '/></label>');

        $container.append($labelWithCheckbox);
       
    };

    // Inject semantically correct increase and decrease quantity buttons.
    self._injectMviQuantity = function ($element, text) {
        var decreaseScript = $element.find("#minusButton").attr("onclick");
        var increaseScript = $element.find("#plusButton").attr("onclick");
        $element.find('.sritem').remove();
        $element.append('<label class="specialHidden sritem"><button type="button" onclick="' + increaseScript + '" onfocus="_nex.mviReader.buttonHasFocus(this);" onblur="_nex.mviReader.buttonHasBlur(this);">Increase quantity for ' + text + '</button></label>');
        $element.append('<label class="specialHidden sritem"><button type="button" onclick="' + decreaseScript + '" onfocus="_nex.mviReader.buttonHasFocus(this);" onblur="_nex.mviReader.buttonHasBlur(this);">Decrease quantity for ' + text + '</button></label>');
    }; 

    // Build a label for visually impaired users.
    self._getMviLabel = function (item, price, description, quantity) {
        var result = item;
        var spacer = ", ";
        var priceNumber = Number(price);
        var priceFormatted = currency.formatAsDollars(price, true);
        var priceNoSpaces = priceFormatted.replace(/\s/g, '');

        if (price && priceNumber > 0) {
            result += spacer + priceNoSpaces;
        }
        if (description) {
            result += spacer + htmlEscape(description);
        }
        if (quantity && parseInt(quantity) > 1) {
            result += spacer + "Quantity " + quantity;
        }

        console.debug("MVI: " + result);
        return result;
    };
}
// Make the forms more friendly for mobile visually impaired users.
function MVIFormValidation() {
    // We use the jQuery validation plugin for form validation.
    // This does a pretty good job, but some of the elements are not as accessible 
    // as they need to be for visually impaired users.
    // Do some post processing to make things easier for them.
    // Add the aria-describedby attributes, for example.
    // https://www.deque.com/blog/accessible-client-side-form-validation-html5-wai-aria
    
    // Constants.
    var self = this;
    var ARIA_DESCRIBBEDBY = "aria-describedby";

    // Debugging.
    var debugEnabled = true;
    self.debug = function () {
        if (debugEnabled) {
            console.debug("MVIFormValidation", arguments);
        }
    };

    // Make the form more friendly for mobile visually impaired users.
    self.valid = function () {
        self.debug("valid");
        $helpBlocks = $(".help-block");
        self._makeHelpBlocksAccessible($helpBlocks);
    };
    
    // Helper to make all the help blocks more accessible.
    self._makeHelpBlocksAccessible = function ($helpBlocks) {
        if ($helpBlocks.length <= 0) {
            self.debug("Found no help blocks needed to make more accessible");
            return;
        }
        var $helpBlock = null;
        var inputGroup = false;
        $.each($helpBlocks, function (index) {
            $helpBlock = $(this);
            inputGroup = false;
            if ($helpBlock.is('[data-inputgroup="true"]')) {
                inputGroup = true;
            }
            self._makeHelpBlockAccessible($helpBlock, inputGroup);     
        });
    };

    // Helper to make a single help block more accessible.
    self._makeHelpBlockAccessible = function ($helpBlock, inputGroup) {
        var $element = null;
        var elementId = "";
        var helpBlockId = "";
        var idList = ""; // a list of ids that describe the element


        // If it is labelling the closest input group, handle that case slightly different.
        if (inputGroup) {
            $element = $helpBlock.closest(".input-group");
        } else {
            $element = $helpBlock.prev();
        }
        
        elementId = $element.attr("id");

        helpBlockId = "help-block-" + elementId;
        $helpBlock.attr("id", helpBlockId);

        console.log("-Setting aria-describedby");

        idList = self._getAriaDescribedBy($element, helpBlockId);
        self._setAriaDescribedBy($element, idList);
    };

    // Helper method. Return a list of ids that should be used for the aria-describedby.
    self._getAriaDescribedBy = function ($element, helpBlockId) {
        var currentAttr = "";
        var newAttr = "";
        if ($element.is("[" + ARIA_DESCRIBBEDBY + "]")) {
            // If the attribute is already there, add the new one to the list.
            // For input-groups.
            currentAttr = $element.attr(ARIA_DESCRIBBEDBY);
            newAttr = currentAttr + " " + helpBlockId;
        } else {
            // If the attribute is not set, set it.
            console.log("--Setting aria-describedby to " + helpBlockId);
            newAttr = helpBlockId;
        }
        return newAttr;
    };

    // Actually set the aria-describedby attribute.
    self._setAriaDescribedBy = function ($element, idList) {
        $element.attr(ARIA_DESCRIBBEDBY, idList);
    };

}
// Helper for mobile screen readers for the visually impaired.
function MVIReader() {
    var self = this;

    // The button manager handles everything for the ordering buttons.
    self.mviButtonManager = new MviButtonManager();

    // Debugging.
    var debugEnabled = true;
    self.debug = function () {
        if (debugEnabled) {
            console.debug("MVIReader", arguments);
        }
    };

    // Simulate focus on parent elements when MVI elements get focus that are visually hidden.
    var FOCUS_CLASSNAME = "simulate-focus";
    var FOCUS_SELECTOR = "." + FOCUS_CLASSNAME;

    // Add semantic roles to the page.
    self.addSemanticRoles = function () {
        $(".iorderfast-content").attr("role", "main");
        $("table").attr("role", "presentation");
    };

    // Called when the payment phase is loaded.
    self.paymentMobile = function () {
        _nex.tabManager.paymentMobile();
    };

    // Called when the complete phase is loaded.
    self.completePhaseLoaded = function () { 
        $(".jumbotron").attr("tabindex", "1");
        window.setTimeout(function () {
            $("[tabindex='1']").trigger("focus");
        }, 250);  
    };

    // Called when content is loaded on a page.
    self.loadContent = function () {
        self.debug("loadContent");
        self._tabAndLabel();
        _nex.domFocus.loadContent();
    };

    // Called when media is loaded on a page.
    self.loadMedia = function () {
        self.debug("loadMedia");
        self._tabAndLabel();
        _nex.domFocus.loadMedia();
    };

    // Called whenever a menu is loaded.
    self.loadMenu = function () {
        self.debug("loadMenu");
        _nex.domFocus.loadMenu(); 
    };

    // Called whenever the order state changes.
    self.orderUpdatedEvent = function () {
        self._tabAndLabel();
    };

    // Supplement additional tabs and labels.
    self._tabAndLabel = function () {
        _nex.tabManager.tabNav();
        _nex.labelManager.addMissingLabels();
        self.addSemanticRoles();
    };

    // Called whenever a button changes state.
    self.updateOrderingButton = function (button, showChecked, quantity, limit) {
        self.mviButtonManager.update(button, showChecked, quantity, limit);
    };

    // Called when an injected MVI element (like a button or checkbox) gets focus.
    self.buttonHasFocus = function (button) {
        $(FOCUS_SELECTOR).removeClass(FOCUS_CLASSNAME);
        if (focus) { 
            var $focusedElement = $(":focus");
            self.debug("Reading text: " + $(button).text());
            self._highlightParent(FOCUS_CLASSNAME, $focusedElement);
        } 
    };

    // Called when an injected MVI element loses focus.
    self.buttonHasBlur = function (button) {
        $(FOCUS_SELECTOR).removeClass(FOCUS_CLASSNAME);
    };

    // Highlight the parent of the one that has focus.
    // This way if the child is hidden, which it often will be a visibly hidden injected element,
    // the user knows what has focus.
    self._highlightParent = function (className, $focusedElement) {
        var $parent = $focusedElement.parents("div").first();
        if ($parent.length > 0) {
            $focusedElement.parents("div").first().addClass(className); 
        }
    };
}
// Make the tables more user friendly for mobile visually impaired users.
function MVITable() {
    var self = this;
    
    self._numRows = 0;
    self._numCols = 0;
    self._hasHeaderRow = false;
    self._hasHeaderCol = false;
    
    self.initialize = function (numRows, numCols, hasHeaderRow, hasHeaderCol) {
        if (numRows > 0) {
            self._numRows = numRows;
        }
        if (numCols > 0) {
            self._numCols = numCols;
        }
        self._hasHeaderRow = hasHeaderRow;
        self._hasHeaderCol = hasHeaderCol;
    };
    
    self.hasHeaderRow = function () {
        return self._hasHeaderRow;
    };
    
    self.hasHeaderCol = function () {
        return self._hasHeaderCol; 
    };
    
    // Get a table that is more friendly for screen readers. 
    // Takes a jQuery table as a parameter, and modifies it.
    self.getMVITable = function ($jqueryTable, caption) {
        var result = [];
        result.push("<table>");
        result.push("<caption>");
        result.push(caption);
        result.push("</caption>");

        var $rows = $jqueryTable.find("tr");
        $.each($rows, function (row) {
            result.push("<tr>");
            var $row = $(this);
            var $cols = $row.find("td");
            $.each($cols, function (col) {
                $col = $(this);
                var useTh = false;
                if (row === 0 && self.hasHeaderRow()) {
                    useTh = true;
                }
                if (col === 0 && self.hasHeaderCol()) {
                    useTh = true;
                }

                if (useTh) {
                    result += "<th>" + $col.text() + "</th>";
                } else {
                    result += "<td>" + $col.text() + "</td>";
                }
            });
            result.push("</tr>");
        });
        result.push("</table>");
        return result.join('\n');
    };
}

/*
 * nav.js
 * general site navigation
*/
var nav = function () {
    var self = this;

    self.pages = null;
    self.initialpage = 'login';
    self.defaultpage = 'splash';
    self.sitepages = 'pages.txt';
    self.currentpage = null;
    self.previouspage = [];

    // METHODS
    // load pages.txt (json) used to navigate the site
    self.init = function (callback) {

        if (_iorderfast.ssoenabled === 'true') self.sitepages = 'pages-sso.txt';

        if (_iorderfast.isMobileApp === true && _nex.context !== 'mobileApp') {
            Nextep.File.readFileToString(self.sitepages, function (result) {

                console.debug("Result: " + result);

                self.pages = JSON.parse(result);

                var success = false;

                if (self.pages !== null) {
                    success = true;
                    if (self.pages.hasOwnProperty('initialpage') &&
						self.pages.initialpage.length > 0) {
                        self.initialpage = self.pages.initialpage;
                    }
                }

                _iorderfast.command.send(new locationThemeCmd(_iorderfast.loc.id.toUpperCase()), function (data) {
                    var result = JSON.parse(data);

                    if (result.success === "true") {
                        if (result.hasOwnProperty('themeid') && result.themeid !== "") {
                            _iorderfast.loc.themeId = result.themeid;

                            //update the css to use
                            if ($('#themecss').length > 0) {
                                $('#themecss').attr('href', "css/" + _iorderfast.loc.themeId + ".css");
                            }
                        }
                    }

                    if (callback !== undefined) {
                        callback(success);
                    }
                });
            });
        }
        else {
            $.ajax({
                "url": self.sitepages,
                "cache": false
            }).then(function (data) {
                self.pages = JSON.parse(data);

                var success = false;

                if (self.pages !== null) {
                    success = true;
                    if (self.pages.hasOwnProperty('initialpage') &&
                        self.pages.initialpage.length > 0) {
                        self.initialpage = self.pages.initialpage;
                    }
                }

                _iorderfast.command.send(new locationThemeCmd(_iorderfast.loc.id.toUpperCase()), function (data) {
                    var result = JSON.parse(data);

                    if (result.success === "true") {
                        if (result.hasOwnProperty('themeid') && result.themeid !== "") {
                            _iorderfast.loc.themeId = result.themeid;

                            //update the css to use
                            if ($('#themecss').length > 0) {
                                $('#themecss').attr('href', "css/" + _iorderfast.loc.themeId + ".css");
                            }
                        }
                    }

                    if (callback !== undefined) {
                        callback(success);
                    }
                });
            }).catch(function (arg) {
                $('#content').empty();
                $('#content').append(self.formatError('Failed to initialize application', 'Could not load ' + self.sitepages));
                console.log(arg);
            });
        }
    };

    self.loadHeader = function (callback) {
        if (self.pages.HEADER !== undefined) {
            if (_iorderfast.isMobileApp === true && _nex.context !== 'mobileApp') {
                Nextep.File.readFileToString(self.pages.HEADER.src, function (data) {
                    $('#header').empty();
                    $('#header').append(data);
                    if ((self.pages.HEADER.script !== undefined) &&
							(self.pages.HEADER.script !== "")) {
                        $.getScript(uriFormatting.scriptUri(self.pages.HEADER.script));
                    }
                });
            }
            else {

                $.ajax({
                    "url": self.pages.HEADER.src,
                    "dataType": "html",
                    "cache": false
                }).then(function (data) {
                    $('#header').empty();
                    $('#header').append(data);
                    if ((self.pages.HEADER.script !== undefined) &&
                            (self.pages.HEADER.script !== "")) {
                        $.getScript(uriFormatting.scriptUri(self.pages.HEADER.script));
                    }
                }).catch(function (arg) {
                    console.log(arg);
                });
            }
        }
    };

    self.loadFooter = function (callback) {
        if (self.pages.FOOTER !== undefined) {
            if (_iorderfast.isMobileApp === true && _nex.context !== 'mobileApp') {
                Nextep.File.readFileToString(self.pages.FOOTER.src, function (data) {
                    $('#footer').empty();
                    $('#footer').append(data);
                    if ((self.pages.HEADER.script !== undefined) &&
							(self.pages.HEADER.script !== "")) {
                        $.getScript(uriFormatting.scriptUri(self.pages.FOOTER.script));
                    }
                });
            }
            else {

                $.ajax({
                    "url": self.pages.FOOTER.src,
                    "dataType": "html",
                    "cache": false
                }).then(function (data) {
                    $('#footer').empty();
                    $('#footer').append(data);
                    if ((self.pages.FOOTER.script !== undefined) &&
                            (self.pages.FOOTER.script !== "")) {
                        $.getScript(uriFormatting.scriptUri(self.pages.FOOTER.script));
                    }
                }).catch(function (arg) {
                    console.log(arg);
                });
            }
        }
    };

    self.loadPrevious = function (callback) {

        if (self.previouspage.length > 0) {
            self.loadContent(self.previouspage.pop(), callback, false);
        } else {
            self.loadContent(self.initialpage, callback, false);
        }

    };

    self.loadContent = function (id, callback, trackContent) {

        // clear error messages
        $("#errorNav").empty();
        if (trackContent === undefined) {
            trackContent = true;
        }

        try {
            // if the page to load is login and the customer is logged in then goto the default page
            var pageIndex = self.getPageIndex(id);

            // load content if found
            if (pageIndex !== -1) {
                // if the page is not public and the customer is logged in then redirect to the initial page
                if ((self.pages.PAGE[pageIndex].public === "false") &&
                    (!_iorderfast.customer.isLoggedIn())) {
                    id = self.initialpage;
                    pageIndex = self.getPageIndex(id);
                    console.log("Customer not logged in; redirecting to initial page");
                } else if ((self.pages.PAGE[pageIndex].id === self.initialpage) &&
                        (_iorderfast.customer.isLoggedIn())) {
                    // if the page to load is login and the customer is logged in then goto the default page
                    id = self.defaultpage;
                    pageIndex = self.getPageIndex(id);
                    console.log("Customer logged in; redirecting to default page");
                }

                // if in previewer go straight to ordering
                if (inPreviewer()) {
                    id = self.ordering;
                    pageIndex = self.getPageIndex(id);
                    console.log("redirecting to ordering page");
                }

                // have the current and previous pages
                if (self.currentpage === self.initialpage) {
                    self.previouspage = [];
                } else if ((self.currentpage !== null) && (trackContent)) {
                    self.previouspage.push(self.currentpage);
                }
                self.currentpage = id;

                if (_iorderfast.isMobileApp === true && _nex.context !== 'mobileApp') {
                    Nextep.File.readFileToString(self.pages.PAGE[pageIndex].src, function (data) {
                        console.debug("Result: " + data);
                        if (callback !== undefined) {
                            callback(true);
                        }

                        $('#content').empty();
                        $('#content').append(data);

                        if ((self.pages.PAGE[pageIndex].script !== undefined) &&
							(self.pages.PAGE[pageIndex].script !== "")) {

                            var sUri = uriFormatting.scriptUri(self.pages.PAGE[pageIndex].script);

                            var head = document.getElementsByTagName('head')[0];
                            var script = document.createElement('script');
                            script.type = 'text/javascript';
                            script.src = sUri;

                            // Then bind the event to the callback function.
                            // There are several events for cross browser compatibility.
                            script.onreadystatechange = callback;
                            script.onload = callback;

                            // Fire the loading
                            head.appendChild(script);
                        }

                        // hide/show header
                        var headerDisplay = "block";
                        if ((self.pages.PAGE[pageIndex].hasOwnProperty('showheader') &&
							(self.pages.PAGE[pageIndex].showheader.toLowerCase() !== 'true'))) {
                            headerDisplay = "none";
                        }
                        $('#header').css('display', headerDisplay);

                        // hide/show footer
                        var footerDisplay = "block";
                        if ((self.pages.PAGE[pageIndex].hasOwnProperty('showfooter') &&
							(self.pages.PAGE[pageIndex].showfooter.toLowerCase() !== 'true'))) {
                            footerDisplay = "none";
                        }
                        $('#footer').css('display', footerDisplay);
                    });

                }
                else {



                    //console.debug(self.pages.PAGE[pageIndex].src);
                    //var jxContent = $.get(self.pages.PAGE[pageIndex].src)
                    $.ajax({
                        "url": self.pages.PAGE[pageIndex].src,
                        "dataType": "html",
                        "cache": false
                    }).then(function (data) {
                        // notify calling function that the page is available to load
                        if (callback !== undefined) {
                            callback(true);
                        }
                        $('#content').empty();
                        $('#content').append(data);
                        if ((self.pages.PAGE[pageIndex].script !== undefined) &&
                            (self.pages.PAGE[pageIndex].script !== "")) {
                            $.getScript(uriFormatting.scriptUri(self.pages.PAGE[pageIndex].script));
                        }

                        // hide/show header
                        var headerDisplay = "block";
                        if ((self.pages.PAGE[pageIndex].hasOwnProperty('showheader') &&
                            (self.pages.PAGE[pageIndex].showheader.toLowerCase() !== 'true'))) {
                            headerDisplay = "none";
                        }
                        $('#header').css('display', headerDisplay);

                        // hide/show footer
                        var footerDisplay = "block";
                        if ((self.pages.PAGE[pageIndex].hasOwnProperty('showfooter') &&
                            (self.pages.PAGE[pageIndex].showfooter.toLowerCase() !== 'true'))) {
                            footerDisplay = "none";
                        }
                        $('#footer').css('display', footerDisplay);

                        console.debug("Finished loading content for id - setting tabindex for page-header" + id);
                        $(".page-header").attr("tabindex", 1);

                        // Inject additional HTML for MVI.
                        _nex.mviReader.loadContent();

                        $(document).trigger("contentLoaded");
                    }).catch(function (arg) {
                        // notify calling function that the page is not available to load
                        if (callback !== undefined) {
                            callback(false);
                        }
                        $('#errorNav').empty();
                        $('#errorNav').append(self.formatError('Failed to load page', 'Page: ' + self.pages.PAGE[pageIndex].src));
                        console.log(arg);
                    });
                }
            } else {
                $('#errorNav').empty();
                $('#errorNav').append(self.formatError('Content not defined', 'Id: ' + id));
            }
        }
        catch (e) {
            $('#errorNav').empty();
            $('#errorNav').append(self.formatError('Error!', e.message));
        }

        self.updateHeader();
    };

    self.getPageIndex = function (id) {
        // find the page to load
        var pageIndex = -1;
        console.log('loadContent - id: ' + id);
        for (var i = 0; i < self.pages.PAGE.length; i++) {
            if (self.pages.PAGE[i].id === id) {
                pageIndex = i;
            }
        }
        return pageIndex;
    };

    // loads site specific media
    // mediaId - is value that will be passed through to the callback so the calling 
    // script - (optional) uri of script to load; pass null if there is no script to load
    //  method can identify what media was loaded
    self.loadMedia = function (media, mediaId, scriptUri, callback, usebasethemefolder) {
        var uri = '';
        var notProductThemeFile = false;

        if (media.toLowerCase().includes('images/')) {
            notProductThemeFile = true;
        }
        if (media.toLowerCase().includes('banners/')) {
            notProductThemeFile = true;
        }
        if (media.toLowerCase().includes('other/')) {
            notProductThemeFile = true;
        }

        if (_iorderfast.isMobileApp && _nex.context !== 'mobileApp') {
            uri = 'Themes/' + _iorderfast.assets.theme.id + '/Media/' + media;

            Nextep.File.readFileToString(uri, function (data) {
                if ((scriptUri !== undefined) &&
					(scriptUri !== null) &&
					(scriptUri !== "")) {
                    $.getScript(uriFormatting.scriptUri(scriptUri));
                }
                // notify calling function that the page is available to load
                if (callback !== undefined) {
                    callback(mediaId, data);
                }
            });
        }
        else {
            if (usebasethemefolder && _iorderfast.assets.theme.baseThemeFolderUri !== "") {
                uri = _iorderfast.assets.theme.baseThemeFolderUri + media;
            } else {
                if (_iorderfast.assets.theme.productThemeId && !notProductThemeFile) {
                    uri = _iorderfast.assets.theme.productThemePathUri + '/media/' + media;
                } else {
                    uri = _iorderfast.assets.theme.mediaRootUri + 'themes/' + _iorderfast.assets.theme.id + '/media/' + media;
                }
            }
            console.debug("self.loadMedia");
            console.debug(uri);
            $.ajax({
                "url": uri,
                "dataType": "html",
                "cache": _nex.context === 'mobileApp'
            }).then(function (data) {
                if ((scriptUri !== undefined) &&
                    (scriptUri !== null) &&
                    (scriptUri !== "")) {
                    $.getScript(uriFormatting.scriptUri(scriptUri));
                }
                // notify calling function that the page is available to load
                if (callback !== undefined) {
                    callback(mediaId, data);
                }

                // Inject additional HTML for MVI.
                _nex.mviReader.loadMedia();
            }).catch(function (arg) {
                // notify calling function that the page is not available to load
                if (callback !== undefined) {
                    callback(mediaId, null);
                }
                console.log(arg);
            });
        }
    };

    self.formatError = function (primaryMessage, secondaryMessage) {
        return '<div class="alert alert-danger"><h2>' + primaryMessage + '</h2>' +
        '<h3>' + secondaryMessage + '</h3>' +
        '</div>';
    };

    self.updateHeader = function () {
        var visiblity = (_iorderfast.customer.isLoggedIn()) ? 'visible' : 'hidden';
        if ($('#navMobile') !== null) {
            $('#navMobile').css('visibility', visiblity);
        }
        if ($('navDesktop') !== null) {
            $('#navDesktop').css('visibility', visiblity);
        }
    };
};

_iorderfast.nav = new nav();
//const { Button } = require("bootstrap");

function OrderingMobile(orderingParams) {
    var self = this;
    Ordering.call(self, orderingParams);

    self.alcoholEnabled = true;
    self.ageVerified = false;
    self.savepaymentvisible = ko.computed(function () { return _iorderfast.customer.displaysavepayment(); });
    self.order = { "ITEM": [] };
    self.totals = new TotalsModel();
    self.togo = true;
    self.tipenabled = false;
    self.roundupcharityenabled = false;
    self.roundupcharityselected = false;
    self.pendingAddToOrders = 0;
    self.overridePriceLevel = "";

    self.start = function () {
        if (_nex.context === 'mobileApp' && !inPreviewer()) {
            window.ReactNativeWebView.postMessage(JSON.stringify({ command: "SHOW_HAMBURGER_BUTTON" }));
        }

        if (inPreviewer()) {
            self.startMenu = 1;
            self.order = { "ITEM": [] };
        }

        if (_iorderfast.assets.theme.system.hasOwnProperty('requiretoken') &&
            (_iorderfast.assets.theme.system.requiretoken.toLowerCase() === 'true')) {

            if ((_iorderfast.parameters != undefined) && (_iorderfast.parameters.token !== undefined)) {

                _iorderfast.command.send(new GetGuestQRToken(_iorderfast.parameters.token), function (data) {

                    var result = JSON.parse(data);
                    var success = (result.success === "true");

                    if (success) {
                        _iorderfast.customer.pagernumber(result.GUESTQRTOKEN.parsedtoken);
                        self.doStart();
                    }
                    else {
                        self.doRequiredTokenStop();
                    }
                });
            }
            else {
                self.doRequiredTokenStop();
            }
        }
        else {
            self.doStart();
        }

    };

    self.doStart = function () {

        self.cancelled = true;
        self.pending = false;
        _iorderfast.requiredTokenIsInvalid = false;
        _iorderfast.orderTypeWasChosenByMenuPath = false;

        _iorderfast.assets.phaseManager.phaseLoaded = self.phaseLoaded;
        _iorderfast.assets.phaseManager.changePhase("ordering");
        _iorderfast.assets.phaseManager.phaseUnloaded = self.phaseUnloaded;

        self.tipenabled = (_iorderfast.assets.theme.system.hasOwnProperty('acceptonlinetips') &&
            (_iorderfast.assets.theme.system.acceptonlinetips.toLowerCase() === 'true'));
        self.roundupcharityenabled = (_iorderfast.assets.theme.paymentProfile.hasOwnProperty('roundupcharityenabled') &&
            (_iorderfast.assets.theme.paymentProfile.roundupcharityenabled.toLowerCase() === 'true'));
    };

    self.doRequiredTokenStop = function () {
        // set token error and navigate away from the ordering process
        _iorderfast.requiredTokenIsInvalid = true;
        _iorderfast.customer.logout();
        _iorderfast.nav.loadContent('login');
    };

    self.reset = function () {
        self.togo = self.defaultDico();
        self.orderUpdated = function () { };
        self.pending = false;
        self.order = { "ITEM": [] };
        self.startMenu = 1;
        self.currentMenuBg = "";
        self.dragalongdesc = "";
        self.dragalongtext = "";
        self.dragalongmedia = null;
        self.roundupcharityselected = false;
        self.pending = false;
        _iorderfast.orderTypeWasChosenByMenuPath = false;
        _iorderfast.ordering.allergyCartWarningDismissed = false;
    };

    self.phaseLoaded = function () {
        console.log('ordering phase loaded');

        if (typeof isOrderInStore !== 'undefined' && isOrderInStore === true) {
            $('#header-text').empty();
            $('#menuDescription').empty();
            $("#clip-template").empty();
            $("#template").empty();
            $("#clip-templatebuttons").empty();
            $("#clip-itemdescription").empty();
            $("#ordering").css("background-image", "");
            $("#clip-moreForwardArrow").empty();
            $("#clip-orderinstore").css("display", "block");
            $("#orderinstore").css("display", "block");
        }
        else {
            $("#clip-orderinstore").empty();
            // load menu 1
            self.menus = $.extend(true, [], _iorderfast.assets.theme.menus);
            self.loadMenu();
        }

        // bind the HTML for location and customer
        self.orderingModel = $.extend(true, {}, _iorderfast.customer, _iorderfast.loc, self);

        ko.applyBindings(self.orderingModel, document.getElementById('ordering'));

        if (_nex.context === 'mobileApp' && !inPreviewer()) {
            window.ReactNativeWebView.postMessage(JSON.stringify({ command: "WEBVIEW_LOADED" }));
        }
    };

    self.phaseUnloaded = function () {
        try {
            $("#ordering").css("background-image", "");
            self.currentMenuBg = "";
            ko.unapplyBindings($("#ordering"), true);
        }
        catch (e) {
            // fail gracefully to ensure the phase is unloaded
        }
    };

    // default order type is either dine-in or take-out
    self.defaultDico = function () {
        var togo = true;

        try {
        if ((_iorderfast.assets.theme.paymentProfile.ORDERTYPE.takeoutflag.toString().toLowerCase() === "true") ||
            ((_iorderfast.assets.theme.paymentProfile.ORDERTYPE.hasOwnProperty("deliveryflag")) &&
            (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.deliveryflag.toString().toLowerCase() === "true"))) {
            togo = true;
        } else if (_iorderfast.assets.theme.paymentProfile.ORDERTYPE.dineinflag.toString().toLowerCase() === "true") {
            togo = false;
        }
        } catch (ex) {
            // gracefully fail
            console.log("Default togo failed... Setting it to true.");
        }

        return togo;
    };




    self.loadAd = function (ad, templateName) {
        if ((ad !== undefined) && (ad !== null) && (ad.toLowerCase() !== "empty.swf")) {
            // create an ad target
            $('#template').append("<div id='ad' ></div>");
            var adTarget = $('#template').find('#ad');
            adTarget.attr("style", "background-image: url('" + _iorderfast.assets.theme.mediaRootUri + "themes/" + _iorderfast.assets.theme.id + "/media/banners/" + itemFormatting.buttonImage(ad) + "');");
            var classNames = "ad";
            if (templateName !== undefined) {
                classNames += " " + templateName.replace(/ /g, "-") + "-ad";
            }
            adTarget.attr("class", classNames);

            $('#template').append(adTarget);
        }
    };

    self.addToOrder = function (posid, priceLevel, buttonName, nextMenu, callback, isscanned, priceOver, text, quantity, isBundled, immediateCallback) {
        // Allergy check for adding item to cart
        if (_nex.ordering.allergyCartWarningCheck(posid, buttonName, function () {
            self.addToOrder(posid, priceLevel, buttonName, nextMenu, callback, isscanned, priceOver, text, quantity, isBundled, immediateCallback);

            // clear out the verification item for next click after adding.
            _nex.ordering.allergyCartWarningItem = "";
        })) {
            return;
        }

        // send ADDTOORDER to the server
        if (!self.pending) {
            self.pending = true; // prevent multiple clicks
            var pricedBy = _nex.assets.templateManager.templatePricedBy(self.currentMenu.template);
            var buttonInfo = self.getButtonInfo(buttonName);
            var priceOverride = _nex.assets.templateManager.getPriceOverride(self.currentMenu.template, posid);
            if (priceOver) {
                priceOverride = priceOver;
            }

            if (!quantity) {
                quantity = "1";
            }

            self.pendingAddToOrders++;
            _iorderfast.command.send(new _nex.commands.AddToOrder(posid, priceLevel, quantity, self.currentMenuId, (self.menustack.length - 1), self.currentMenu.upsell, pricedBy, buttonInfo, isscanned, priceOverride, text, isBundled), function (data) {
                self.pending = false;
                var result = JSON.parse(data);
                if (result.success === "true") {
                    self.order = result.ORDER;
                    // bundles will send multiple items in the command to be added to the order
                    if (isBundled) {
                        console.debug("button name clicked: " + buttonName.toLowerCase());
                        var posids = [];
                        // the posid parameter should be an array of bundled items. create an array if it is not
                        if (Array.isArray(posid)) {
                            for (var i = 0; i < posid.length; i++) {
                                posids.push(posid[i]);
                            }
                        }
                        else {
                            posids.push(posid);
                        }
                        // add bundle posids to the menu stack
                        if (result.added === "true") {
                            for (var j = 0; j < posids.length; j++) {
                                // for each item in the array, add the posid to the menustack so it can be removed when the back button is pressed
                                self.menustack[self.menustack.length - 1].bundlePosids.push(posids[j]);
                                console.debug("bundle item " + posids[j] + " was added");
                            }
                        }
                    }
                    else {
                        if (result.added !== "true") {
                            self.menustack[self.menustack.length - 1].removePosid(posid);
                        } else {
                            // add the posid to the menustack so it can be removed when the back button is pressed
                            self.menustack[self.menustack.length - 1].posids.push(posid);
                        }
                    }

                    self.checkAlcoholLimit();

                    // update order totals
                    if (self.order.subtotal !== undefined) {
                        self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                        self.totals.salestax(currency.formatAsDollars(0, true));
                        self.totals.salestax2(currency.formatAsDollars(0, true));
                        self.totals.salestax3(currency.formatAsDollars(0, true));
                        self.totals.salestax4(currency.formatAsDollars(0, true));
                        self.totals.deliveryfee(currency.formatAsDollars(0, true));
                        self.totals.roundupcharity(currency.formatAsDollars(0, true));
                        self.totals.gratuity('');
                        self.totals.amountdue(currency.formatAsDollars(0, true));
                        self.totals.discount(currency.formatAsDollars(0, true));
                    }

                    if (self.orderUpdated !== undefined) {
                        self.orderUpdated();
                    }

                    if (nextMenu !== undefined) {
                        self.loadMenu(nextMenu);
                    }

                    self.updateReceipt();
                }
                

                //to hide done button if orders aren't back
                self.pendingAddToOrders--;
                //sanity check to make sure we never end up in a bad state and can't complete an order. 
                if (self.pendingAddToOrders < 0) {
                    self.pendingAddToOrders = 0;
                }

                //To help slow interent get all the mods on the order before submitting it.
                self.updateControlButtons(false);

                if (callback !== undefined) {
                    callback(result);
                }
            });
        }

        if (immediateCallback !== undefined) {
            immediateCallback();
        }
    };

    self.addScannedItemToOrder = function (posid, priceLevel, quantity, callback, orderAndScanFlow) {
        
        var pricedBy = "dtoscanitem";
        var buttonInfo = "button-0-0";

        if (!quantity) {
            quantity = "1";
        }

        orderAndScanFlow = orderAndScanFlow !== undefined ? orderAndScanFlow : false;
        self.pendingAddToOrders++;

        _iorderfast.command.send(new _nex.commands.AddToOrder(posid, priceLevel, quantity, self.currentMenuId, (self.menustack.length - 1), self.currentMenu.upsell, pricedBy, buttonInfo, true, '', '', false), function (data) {
            self.pending = false;
            var result = JSON.parse(data);
            if (result.success === "true") {
                self.order = result.ORDER;

                self.checkAlcoholLimit();

                // update order totals
                if (self.order.subtotal !== undefined) {
                    self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                    self.totals.salestax(currency.formatAsDollars(0, true));
                    self.totals.salestax2(currency.formatAsDollars(0, true));
                    self.totals.salestax3(currency.formatAsDollars(0, true));
                    self.totals.salestax4(currency.formatAsDollars(0, true));
                    self.totals.deliveryfee(currency.formatAsDollars(0, true));
                    self.totals.roundupcharity(currency.formatAsDollars(0, true));
                    self.totals.gratuity('');
                    self.totals.amountdue(currency.formatAsDollars(0, true));
                    self.totals.discount(currency.formatAsDollars(0, true));
                }

                if (self.orderUpdated !== undefined && orderAndScanFlow) {
                    self.orderUpdated();
                }

                self.updateReceipt();
                if (!orderAndScanFlow) {
                    var receipt = $("#receipt");
                    receipt.css("visibility", "hidden");
                }
            }


            //to hide done button if orders aren't back
            self.pendingAddToOrders--;
            //sanity check to make sure we never end up in a bad state and can't complete an order. 
            if (self.pendingAddToOrders < 0) {
                self.pendingAddToOrders = 0;
            }

            //To help slow interent get all the mods on the order before submitting it.
            self.updateControlButtons(!orderAndScanFlow);

            if (callback !== undefined) {
                callback(result);
            }
        });
    };

    self.selectOtherPressed = function (buttonName) {
        var buttonNameParts = buttonName.split('-');
        var buttonIndex = Number(buttonNameParts[2]);
        var buttonObj = self.buttons[buttonIndex];

        buttonObj.trigger("click");
    };

    self.calculateTotal = function (callback) {
        _iorderfast.command.send(new _nex.commands.CalculateTotal(), function (data) {
            var result = JSON.parse(data);
            var success = (result.success === "true");
            var timesUpdated = false;

            if (success) {
                if (result.ORDER.ITEM) {
                    self.order = result.ORDER;
                }
                self.totals.subtotal(currency.formatAsDollars(Number(result.ORDERTOTAL.subtotal), true));
                self.totals.salestax(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax), true));
                self.totals.salestax2(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax2), true));
                self.totals.salestax3(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax3), true));
                self.totals.salestax4(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax4), true));
                self.totals.deliveryfee(currency.formatAsDollars(Number(result.ORDERTOTAL.deliveryfee), true));
                self.totals.roundupcharity(currency.formatAsDollars(Number(result.ORDERTOTAL.roundupcharity), true));
                self.totals.amountdue(currency.formatAsDollars(Number(result.ORDERTOTAL.totalamountdue), true));
                self.totals.discount(currency.formatAsDollars(Number(result.ORDERTOTAL.discount), true));
                self.totals.gratuity(currency.formatAsDollars(Number(result.ORDERTOTAL.gratuity), true));

                if (result.ORDERTOTAL.hasOwnProperty("TIMES")) {
                    _iorderfast.assets.theme.times = objectToArray(result.ORDERTOTAL.TIMES.TIME);
                    timesUpdated = true;
                }
            } else {
                self.totals = new TotalsModel();
            }

            if (callback !== undefined) {
                callback(success, timesUpdated);
            }
        });
    };

    self.updateService = function (serviceType, callback) {
        var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
        processingProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "serviceupdate", "Updating order...");
        var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);

        _iorderfast.command.send(new updateOrderTypeCmd(serviceType), function (data) {

            processingPopup.modal('hide');

            var result = JSON.parse(data);
            var success = (result.success === "true");
            var timesUpdated = false;
            if (success) {
                self.totals.subtotal(currency.formatAsDollars(Number(result.ORDERTOTAL.subtotal), true));
                self.totals.salestax(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax), true));
                self.totals.salestax2(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax2), true));
                self.totals.salestax3(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax3), true));
                self.totals.salestax4(currency.formatAsDollars(Number(result.ORDERTOTAL.salestax4), true));
                self.totals.deliveryfee(currency.formatAsDollars(Number(result.ORDERTOTAL.deliveryfee), true));
                self.totals.roundupcharity(currency.formatAsDollars(Number(result.ORDERTOTAL.roundupcharity), true));
                self.totals.amountdue(currency.formatAsDollars(Number(result.ORDERTOTAL.totalamountdue), true));
                self.totals.discount(currency.formatAsDollars(Number(result.ORDERTOTAL.discount), true));

                if (result.ORDERTOTAL.hasOwnProperty("TIMES")) {
                    _iorderfast.assets.theme.times = objectToArray(result.ORDERTOTAL.TIMES.TIME);
                    timesUpdated = true;
                }

            } else {
                self.totals = new TotalsModel();
            }

            if (callback !== undefined) {
                callback(timesUpdated);
            }
        });
    };

    self.updateControlButtons = function (isDTOScanTemplate) {

        if (!isDTOScanTemplate && self.currentMenu.startmenu.toString().toLowerCase() === "true") {
            self.startMenu = self.currentMenuId;
        }

        var template = _nex.assets.templateManager.findTemplate(self.currentMenu.template);
        var addItemVisible = false;

        // update add item
        if ($('#ctrl-add-item').length > 0) {
            if ((template !== null) &&
                (template.additembutton !== undefined) &&
                (template.additembutton.toString().toLowerCase() === "true")) {

                // self.enableThisButton('#ctrl-add-item');
                // self.appendOnClickDisableToButton('#ctrl-add-item');

                addItemVisible = true;

                $('#ctrl-add-item').removeClass('control-button-hidden');

                // the addanother property might be on the ORDERREVIEW or ORDER element
                var addItemText = _iorderfast.assets.theme.getTextAttribute("ORDERREVIEW", "addanother", "ADD ITEM");
                if (addItemText.length === 0) {
                    _iorderfast.assets.theme.getTextAttribute("ORDER", "addanother", "ADD ITEM");
                }

                _iorderfast.assets.theme.setControlButtonText("ctrl-add-item", addItemText);

            } else {
                $('#ctrl-add-item').addClass('control-button-hidden');
            }
        }

        // update back button
        if ($('#ctrl-back').length > 0) {
            var backVisible = (self.startMenu !== self.currentMenuId);
            if ((backVisible) && (!addItemVisible)) {

                // self.enableThisButton('#ctrl-back');
                // self.appendOnClickDisableToButton('#ctrl-back');

                $('#ctrl-back').removeClass('control-button-hidden');
                _iorderfast.assets.theme.setControlButtonText("ctrl-back", _iorderfast.assets.theme.getTextAttribute("ORDER", "back", "BACK"));
            } else {
                $('#ctrl-back').addClass('control-button-hidden');
            }
        }

        // update cancel button
        if ($('#ctrl-cancel').length > 0) {
            self.enableThisButton('#ctrl-cancel');
            self.appendOnClickDisableToButton('#ctrl-cancel');
            _iorderfast.assets.theme.setControlButtonText("ctrl-cancel", _iorderfast.assets.theme.getTextAttribute("ORDER", "cancel", "CANCEL"));
            $('#ctrl-cancel').removeClass('control-button-hidden');
        }

        // update continue button
        if ($('#ctrl-continue').length > 0) {
            var continueVisible = false;

            if ((template !== null) &&
                (template.continuemenu !== undefined) &&
                (template.continuemenu.toString().toLowerCase() === "true")) {
                var continueMenu = (self.currentMenu.continuemenu.toString().length > 0) ? self.currentMenu.continuemenu : self.startMenu;

                if (_iorderfast.assets.templateManager.isContinueVisible(self.currentMenu)) {
                    continueVisible = true;
                }
            }

            if (continueVisible) {

                // self.enableThisButton('#ctrl-continue');
                // self.appendOnClickDisableToButton('#ctrl-continue');

                $('#ctrl-continue').removeClass('control-button-hidden');
                if ((self.currentMenu.upsell.toLowerCase() === "true") &&
                    (self.menustack[self.menustack.length - 1].posids.length === 0)) {
                    _iorderfast.assets.theme.setControlButtonText("ctrl-continue", _iorderfast.assets.theme.getTextAttribute("ORDER", "nothanksbutton", "NO, THANKS"));
                } else {
                    _iorderfast.assets.theme.setControlButtonText("ctrl-continue", _iorderfast.assets.theme.getTextAttribute("ORDER", "continuebutton", "CONTINUE"));
                }
            } else {
                $('#ctrl-continue').addClass('control-button-hidden');
            }
        }

        if ($('#ctrl-orderreview').length > 0) {
            var orderReviewVisible = ((self.startMenu === self.currentMenuId) &&
                                        (self.order.ITEM !== undefined) &&
                                        (self.order.ITEM.length > 0));
            _iorderfast.assets.theme.setControlButtonText("ctrl-orderreview", _iorderfast.assets.theme.getTextAttribute("ORDER", "orderreview", "DONE"));

            if (orderReviewVisible) {

                // self.enableThisButton('#ctrl-orderreview');
                // self.appendOnClickDisableToButton('#ctrl-orderreview');

                $('#ctrl-orderreview').removeClass('control-button-hidden');
            } else {
                $('#ctrl-orderreview').addClass('control-button-hidden');
            }
        }

        if ($('#ctrl-done').length > 0) {

            var doneVisible = false;
            if ((template !== null) &&
                (template.donebutton !== undefined) &&
                (template.donebutton.toString().toLowerCase() === "true")) {
                doneVisible = true;
            }
            else if (isDTOScanTemplate) {
                doneVisible = true;
            }

            if (doneVisible) {

                // self.enableThisButton('#ctrl-done');
                // self.appendOnClickDisableToButton('#ctrl-done');

                $('#ctrl-done').removeClass('control-button-hidden');
                //if we are still waiting for add to orders make sure they wait for them to complete. 
                if (self.pendingAddToOrders > 0) {
                    $('#ctrl-done').attr("disabled", true);
                    $('#ctrl-done').addClass('gray-out');
                    _iorderfast.assets.theme.setControlButtonText("ctrl-done", _iorderfast.assets.theme.getTextAttribute("ORDER", "doneloading", "LOADING..."));
                } else {
                    $('#ctrl-done').attr("disabled", false);
                    $('#ctrl-done').removeClass('gray-out');

                    if (!isDTOScanTemplate) {
                        _iorderfast.assets.theme.setControlButtonText("ctrl-done", _iorderfast.assets.theme.getTextAttribute("ORDER", "done", "DONE"));
                    }
                    else {
                        _iorderfast.assets.theme.setControlButtonText("ctrl-done", _iorderfast.assets.theme.getTextAttribute("SCANORDER", "checkout", "Checkout"));
                    }
                }

            } else {
                $('#ctrl-done').addClass('control-button-hidden');
            }

        }

        if ($('#navScanItems').length > 0) {
            var canScan = false;
            // allow scanning if on order review screen
            if (_iorderfast.ordering.isOrderReview) {
                canScan = true;
            }
            // allow scanning if on a main menu screen
            else if (self.startMenu === self.currentMenuId) {
                canScan = true;
            }

            // disallow isDTOScanTemplate to show button, it will break the flow as that's separate from the standard ordering flow.
            if (isDTOScanTemplate) {
                canScan = false;
            }

            if (canScan) {
                //if we are still waiting for add to orders make sure they wait for them to complete. 
                if (self.pendingAddToOrders > 0) {
                } else {
                    if (!(typeof canScanItems !== 'undefined' && canScanItems === true)) {
                        canScan = false;
                    }
                }
            }
            if (_iorderfast.DTOScanTemplate) {
                _iorderfast.DTOScanTemplate.UpdateScanItemsPopupVisibility(canScan);
            }
        }
    };

    //this function will append an onclick disable to a button. 
    self.appendOnClickDisableToButton = function (buttonName) {
        var button = $(buttonName);
        if (button) {
            button.on('click', function () { $(this).prop('disabled', true); });
        }        
    };

    //this will enable a disabled button. Likely from the above function. 
    self.enableThisButton = function (buttonName) {
        var button = $(buttonName);
        if (button) {
            button.prop('disabled', false);
        }
    };

    // this function should only be called from the goBack function.
    self.removePreviousMenu = function () {

        var gotoStartMenu = false;
        // remove the previous menu and pass the id to loadMenu
        if (self.menustack.length > 0) {

            // look for menus that have been skipped
            var menuInfoObj = self.menustack.pop();
            while (menuInfoObj !== null &&
                   menuInfoObj.skipped) {
                if (self.menustack.length > 0) {
                    menuInfoObj = self.menustack.pop();
                } else {
                    menuInfoObj = null;
                }
            }

            if (menuInfoObj !== null) {
                var menuRemoved = self.menus[menuInfoObj.menuId - 1];
                var template = _iorderfast.assets.templateManager.findTemplate(menuRemoved.template);

                if (template.defaultbuttontype === "SELECTONEMODIFIER") {
                    // remove all mods on the current item which is the last on the order
                    if (self.order.ITEM !== undefined) {
                        var index = self.order.ITEM.length - 1;
                        self.removeMods(menuRemoved.id, index);
                    }
                } else if (template.defaultbuttontype === "SELECTONE") {

                    // remove the last item on the order
                    if ((menuInfoObj !== undefined) &&
                        (menuInfoObj.posids.length > 0)) {
                        // there should only be one item to remove since it is a SELECTONE
                        for (var i = 0; i < menuInfoObj.posids.length; i++) {
                            self.removeFromOrder(menuInfoObj.posids[i]);
                        }
                    }
                }

                // load the menu
                self.loadMenu(menuRemoved.id);
            } else {
                gotoStartMenu = true;
            }
        } else {
            gotoStartMenu = true;
        }

        // return the start menu
        if (gotoStartMenu) {
            if (self.currentMenuId !== self.startMenu) {
                self.loadMenu(self.startMenu);
            } else {
                // navigate away from the ordering process
                _iorderfast.nav.loadContent('splash');
            }
        }
    };

    self.cancelOrderPromptCallback = function () {
        _iorderfast.nav.loadContent("splash");
    };

    self.resetOrder = function (callback) {
        self.order = null;
        self.order = {};
        self.togo = self.defaultDico();
        self.alcoholEnabled = true;
        self.ageVerified = false;
        self.roundupcharityselected = false;
        _iorderfast.command.send(new _nex.commands.CancelOrder(), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                // TOOD: do something here?
            }

            self.updateReceipt();

            if (callback !== undefined) {
                callback(result);
            }
        });

        if (typeof isOrderInStore !== 'undefined') {
            if (isOrderInStore === true) {
                ResetDTOScanTemplate();
            }
            else {
                _iorderfast.DTOScanTemplate.UpdateScanItemsPopupVisibility(false);
            }
        }
    };

    self.removeMultipleFromOrder = function (posids, callback) {
        if (posids.length > 0) {
            _iorderfast.command.send(new _nex.commands.RemoveFromOrder(posids), function (data) {
                var result = JSON.parse(data);            
                if (result.success === "true") {
                    self.order = result.ORDER;

                    // remove from the menu stack
                    for (var i = 0; i < posids.length; i++) {
                        self.menustack[self.menustack.length - 1].removePosid(posids[i]);
                    }

                    self.checkAlcoholLimit();

                    // update order totals
                    if (self.order.subtotal !== undefined) {
                        self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                        self.totals.salestax(currency.formatAsDollars(0, true));
                        self.totals.salestax2(currency.formatAsDollars(0, true));
                        self.totals.salestax3(currency.formatAsDollars(0, true));
                        self.totals.salestax4(currency.formatAsDollars(0, true));
                        self.totals.deliveryfee(currency.formatAsDollars(0, true));
                        self.totals.roundupcharity(currency.formatAsDollars(0, true));
                        self.totals.amountdue(currency.formatAsDollars(0, true));
                        self.totals.gratuity('');
                        self.totals.discount(currency.formatAsDollars(0, true));
                    }

                    if (self.orderUpdated !== undefined) {
                        self.orderUpdated();
                    }

                    self.updateReceipt();
                }

                if (callback !== undefined) {
                    callback(result);
                }
            });
        } else {

            if (callback !== undefined) {
                callback();
            }
        }

    };

    self.updatePricing = function (callback) {

        var currentTemplate = _iorderfast.assets.templateManager.findTemplate(self.currentMenu.template);

        if ((currentTemplate !== null) &&
            currentTemplate.hasOwnProperty("incquantity") &&
            currentTemplate.incquantity.toLowerCase() === "true") {

            _iorderfast.command.send(new updatePricingCmd(self.currentMenu, currentTemplate), function (data) {

                var result = JSON.parse(data);
                if (result.success === "true") {
                    try {
                        // update order
                        self.order = result.ORDER;

                        // update the list of posids for the current menu
                        var currentMenuStackIndex = self.menustack.length - 1;

                        self.menustack[currentMenuStackIndex].posids = []; // clear the current posids

                        var currentItem = self.currentItem();
                        for (var i = 0; i < currentItem.ITEM.length; i++) {
                            if (currentMenuStackIndex === Number(currentItem.ITEM[i].menustackindex)) {
                                self.menustack[currentMenuStackIndex].posids.push(currentItem.ITEM[i].posid);
                            }
                        }

                        // update order totals
                        if (self.order.subtotal !== undefined) {
                            self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                            self.totals.salestax(currency.formatAsDollars(0, true));
                            self.totals.salestax2(currency.formatAsDollars(0, true));
                            self.totals.salestax3(currency.formatAsDollars(0, true));
                            self.totals.salestax4(currency.formatAsDollars(0, true));
                            self.totals.deliveryfee(currency.formatAsDollars(0, true));
                            self.totals.roundupcharity(currency.formatAsDollars(0, true));
                            self.totals.amountdue(currency.formatAsDollars(0, true));
                            self.totals.discount(currency.formatAsDollars(0, true));
                        }

                        if (self.orderUpdated !== undefined) {
                            self.orderUpdated();
                        }

                        self.updateReceipt();
                    }
                    catch (e) {
                        console.log("Error occurred while updating the pricing");
                    }
                }

                if (callback !== undefined) {
                    callback();
                }
            });

        } else if (callback !== undefined) {
            callback();
        }
    };

    self.updateModifierQuantity = function (index, delta, posid, buttonName, callback) {

        var menu = null;
        var template = null;

        if ((self.buttons[index] && self.buttons[index].name === "SELECTNE") &&
                   (buttonName !== undefined)) {
            menu = self.currentMenu;
            template = _iorderfast.assets.templateManager.findTemplate(self.currentMenu.template);
            var updatePricing = ((template !== null) &&
                                template.hasOwnProperty("incquantity") &&
                                template.incquantity.toLowerCase() === "true");

            if (!updatePricing) {
                menu = null;
                template = null;
            }
        }

        _iorderfast.command.send(new _nex.commands.UpdateQuantity(index, delta, true, posid, menu, template), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                self.order = result.ORDER;

                self.checkAlcoholLimit();

                if (self.orderUpdated !== undefined) {
                    self.orderUpdated();
                }

                // update order totals
                if (self.order.subtotal !== undefined) {
                    self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                    self.totals.salestax(currency.formatAsDollars(0, true));
                    self.totals.salestax2(currency.formatAsDollars(0, true));
                    self.totals.salestax3(currency.formatAsDollars(0, true));
                    self.totals.salestax4(currency.formatAsDollars(0, true));
                    self.totals.deliveryfee(currency.formatAsDollars(0, true));
                    self.totals.roundupcharity(currency.formatAsDollars(0, true));
                    self.totals.amountdue(currency.formatAsDollars(0, true));
                    self.totals.gratuity('');
                    self.totals.discount(currency.formatAsDollars(0, true));
                }


                // update all the buttons for all modifiers on the current menu
                

                if ((self.buttons[index] && self.buttons[index].name === "SELECTNE") &&
                    (buttonName !== undefined)) {
                    var buttonNameParts = buttonName.split('-');
                    var buttonIndex = Number(buttonNameParts[2]);
                    self.buttons[buttonIndex].update(posid, self.buttons[buttonIndex].modQuantity + Number(delta));

                    // update all the buttons for all modifiers on the current menu
                    var mods = self.currentItem().ITEM;
                    for (var i = 0; i < mods.length; i++) {
                        if (Number(mods[i].menuid) === self.currentMenuId) {
                            buttonIndex = Number(mods[i].buttonindex);
                            if ((index >= 0) && (self.buttons[buttonIndex].html.data("active-posid") !== mods[i].posid)) {
                                self.buttons[buttonIndex].update(mods[i].posid, mods[i].modquantity);
                            }
                        }
                    }
                }

                self.updateReceipt();
            }

            if (callback !== undefined) {
                callback(result);
            }

            self.pending = false;
        });
    };

     self.sendUpdateQuantity = function (index, delta, isModifier, modPosid, callback) {
        _iorderfast.command.send(new _nex.commands.UpdateQuantity(index, delta, isModifier, modPosid), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                self.order = result.ORDER;

                self.checkAlcoholLimit();

                if (self.orderUpdated !== undefined) {
                    self.orderUpdated();
                }

                // update order totals
                if (self.order.subtotal !== undefined) {
                    self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                    self.totals.salestax(currency.formatAsDollars(0, true));
                    self.totals.salestax2(currency.formatAsDollars(0, true));
                    self.totals.salestax3(currency.formatAsDollars(0, true));
                    self.totals.salestax4(currency.formatAsDollars(0, true));
                    self.totals.deliveryfee(currency.formatAsDollars(0, true));
                    self.totals.roundupcharity(currency.formatAsDollars(0, true));
                    self.totals.amountdue(currency.formatAsDollars(0, true));
                    self.totals.gratuity('');
                    self.totals.discount(currency.formatAsDollars(0, true));
                }

                self.updateReceipt();
                
                if (typeof isOrderInStore !== 'undefined' && isOrderInStore === true) {
                    var receipt = $("#receipt");
                    receipt.css("visibility", "hidden");
                }

                window.setTimeout(function () {
                    $("#invisibleLabel" + index).trigger("focus");
                }, 250);
            }

            if (callback !== undefined) {
                callback(result);
            }
            self.pending = false;
        });    
    };

    self.checkAlcoholLimit = function () {
        var alcoholCount = 0;

		if (self.order.ITEM) {
			for (var i = 0; i < self.order.ITEM.length; i++) {
				if (self.order.ITEM[i].alcoholflag.toLowerCase() === "true") {
					alcoholCount += Number(self.order.ITEM[i].quantity);
				}
			}
        }

        self.alcoholEnabled = (alcoholCount < _iorderfast.assets.theme.alcoholLimit);
        return self.alcoholEnabled;
    };

    // load a previous order - the order
    // is sent to the server to be loaded into the session and a
    // new order object is returned
    self.loadOrder = function (order, callback) {

        // send LOADORDER to the server
        _iorderfast.command.send(new _nex.commands.LoadOrder(order), function (data) {
            var result = JSON.parse(data);
            if (result.success === "true") {
                self.order = result.ORDER;

                self.checkAlcoholLimit();

                // update order totals
                if (self.order.subtotal !== undefined) {
                    self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                    self.totals.salestax(currency.formatAsDollars(0, true));
                    self.totals.salestax2(currency.formatAsDollars(0, true));
                    self.totals.salestax3(currency.formatAsDollars(0, true));
                    self.totals.salestax4(currency.formatAsDollars(0, true));
                    self.totals.deliveryfee(currency.formatAsDollars(0, true));
                    self.totals.roundupcharity(currency.formatAsDollars(0, true));
                    self.totals.gratuity('');
                    self.totals.amountdue(currency.formatAsDollars(0, true));
                    self.totals.discount(currency.formatAsDollars(0, true));
                }

                if (self.orderUpdated !== undefined) {
                    self.orderUpdated();
                }

                self.updateReceipt();
            }

            if (callback !== undefined) {
                callback(result);
            }
        });
    };

}


/*
 * payment.js
 */
var payment = function () {
    var self = this;

    self.subtotal = ko.observable("");
    self.salestax = ko.observable("");
    self.salestax2 = ko.observable("");
    self.salestax3 = ko.observable("");
    self.salestax4 = ko.observable("");
    self.roundupcharity = ko.observable("");
    self.amountdue = ko.observable("");
    self.tenders = ko.observableArray();

    self.fulfillmentDates = ko.observableArray();
    self.fulfillmentDate = ko.observable("");
    self.fulfillmentTimes = ko.observableArray();
    self.fulfillmentTime = ko.observable("");
    self.selectedDate = ko.computed({
        read: function () {
            return self.fulfillmentDate();
        },
        write: function (value) {
            if (value !== undefined) {
                self.fulfillmentDate(value);
                self.fulfillmentTime("");
                self.fulfillmentTimes.removeAll();
                // populate fulfillments time based on the selected date
                var availableTimes = _iorderfast.assets.theme.times;
                for (var i = 0; i < availableTimes.length; i++) {
                    if (availableTimes[i].date === self.fulfillmentDate()) {
                        self.fulfillmentTimes.push(availableTimes[i].time);
                    }
                }
            } else {
                self.fulfillmentDate("");
                self.fulfillmentTime("");
            }
        },
        owner: this
    });

    self.creditCardNum = ko.observable("");
    self.cardType = ko.observable("");
    self.expMonth = ko.observable("");
    self.expYear = ko.observable("");
    self.acceptedCreditCards = ko.observableArray();
    self.selectedCreditCard = ko.computed({
        read: function () {
            return self.cardType();
        },
        write: function (value) {
            if (value !== undefined) {
                self.cardType(value);
            } else {
                self.cardType("");
            }
        },
        owner: this
    });

    self.months = ko.observableArray([
        { "month": "1" },
        { "month": "2" },
        { "month": "3" },
        { "month": "4" },
        { "month": "5" },
        { "month": "6" },
        { "month": "7" },
        { "month": "8" },
        { "month": "9" },
        { "month": "10" },
        { "month": "11" },
        { "month": "12" }
    ]);

    self.years = ko.observableArray();

    for (var i = 0; i < 10; i++) {
        var date = new Date();
        self.years.push({ 'year': (date.getFullYear() + i) });
    }

    self.paymentForm = null;
    self.paymentModel = {};

    // methods
    self.start = function () {
        _iorderfast.assets.phaseManager.phaseLoaded = self.phaseLoaded;
        _iorderfast.assets.phaseManager.changePhase("payment");
        _iorderfast.assets.phaseManager.phaseUnloaded = self.phaseUnloaded;
    };

    self.reset = function () {
        self.subtotal = ko.observable("");
        self.salestax = ko.observable("");
        self.salestax2 = ko.observable("");
        self.salestax3 = ko.observable("");
        self.salestax4 = ko.observable("");
        self.roundupcharity = ko.observable("");
        self.amountdue = ko.observable("");
        self.tenders = ko.observableArray();

        self.fulfillmentDate = ko.observable("");
        self.fulfillmentTime = ko.observable("");
        self.creditCardNum = ko.observable("");
        self.cardType = ko.observable("");
        self.expMonth = ko.observable("");
        self.expYear = ko.observable("");
    };

    self.phaseLoaded = function () {
        console.log('payment phase loaded');

        // populate view model
        //  accepted credit card types
        self.acceptedCreditCards(_iorderfast.assets.theme.system.CREDITCARD);

        //  available fulfillment date/times
        self.loadAvailableDates();

        self.paymentModel = $.extend(true, {}, _iorderfast.customer, self);
        // bind the customer data to the form
        ko.applyBindings(self.paymentModel, document.getElementById('payment-form'));

        // update payment
        _iorderfast.ordering.calculateTotal(function (success) {

            if (success) {
                self.subtotal(currency.formatAsDollars(Number(_iorderfast.ordering.order.subtotal), true));
                self.salestax(currency.formatAsDollars(Number(_iorderfast.ordering.order.salestax), true));
                self.roundupcharity(currency.formatAsDollars(Number(_iorderfast.ordering.order.roundupcharity), true));
                self.amountdue(currency.formatAsDollars(Number(_iorderfast.ordering.order.totalamountdue), true));
            } else {
                // TODO: display an error and return to ordering
            }
        });

        self.paymentForm = $("#payment-form");

        _nex.mviReader.paymentMobile();
    };

    self.loadAvailableDates = function () {
        //  available fulfillment date/times
        self.fulfillmentDates.removeAll();
        if (_iorderfast.assets.theme.times && _iorderfast.assets.theme.times.length > 0) {
            var lastDate = "";
            for (var i = 0; i < _iorderfast.assets.theme.times.length; i++) {
                if (_iorderfast.assets.theme.times[i].date != lastDate) {
                    lastDate = _iorderfast.assets.theme.times[i].date;
                    self.fulfillmentDates.push(lastDate);
                }
            }
        } else {
            self.fulfillmentDates.push("Not available");
        }
    };

    self.submit = function () {
        if (self.paymentForm.valid()) {
            var popup = $('#popup-processing');
            var messageText = popup.find('#messageText');
            messageText.empty();
            messageText.append("Processing order...");
            popup.modal('show');

            var customerData = _iorderfast.customer.toObject();
            var serviceData = { "servicetype": "pickup" }; // TODO: Get from 
            var tenders = [{
                "type": "1",
                "tenderdiscount": "0.00",
                "CREDITCARD": {
                    "istaxexempt": "false",
                    "makeordertaxexempt": "false",
                    "savetender": "false",
                    "CardNum": self.creditCardNum(),
                    "CardExpMonth": self.expMonth(),
                    "CardExpYear": self.expYear(),
                    "CardType": self.cardType(),
                    "NameOnCard": customerData.fullname
                }
            }];

            var fulfillment = self.fulfillmentDate() + " " + self.fulfillmentTime();
            self.completeorder(fulfillment, customerData, serviceData, tenders, function (success) {
                console.log("complete order success: " + success);
                console.log("order status: " + _iorderfast.ordering.order.status);

                // complete processing one the modal dialog is closed
                popup.on('hidden.bs.modal', function (e) {
                    if (_iorderfast.ordering.order.status.toLowerCase() === "success") {
                        if (_nex.context === "mobileApp") {
                            window.ReactNativeWebView.postMessage(JSON.stringify({ command: "COMPLETE_ORDER" }));
                        }
                        else {
                            _iorderfast.complete.start();
                        }

                    } else {
                        // TODO:  show error message in a popup
                    }
                });
                popup.modal('hide');
            });
        }
    };

    self.completeorder = function (fulfillment, customerData, serviceData, tenders, callback) {


        _iorderfast.command.send(new completeOrderCmd(fulfillment, _iorderfast.ordering.togo, customerData, serviceData, tenders), function (data) {
            var result = JSON.parse(data);
            var success = (result.success === "true"); // complete order processed without throwing an exception; orderstatus is used to determine if order was processed
            if (success) {
                _iorderfast.ordering.order.status = result.orderstatus;
                if (result.orderstatus.toLowerCase() !== "success") {
                    _iorderfast.ordering.order.message = result.message;
                }
            } else {
                _iorderfast.ordering.order.status = "failed";
                // show popup
                $('#paymentError').empty();
                $('#paymentError').append(nav.formatError('Processing Error', result.message));
            }

            if (callback !== undefined) {
                callback(success);
            }
        });
    };

    self.phaseUnloaded = function () {
        try {
            ko.unapplyBindings(self.paymentForm, true);
            self.paymentForm = null;
        }
        catch (e) {
            // fail gracefully to ensure the phase is unloaded
        }
    };
};

_iorderfast.payment = new payment();
/*s
 * previousorders.js - (phase)
 * used to display the future order options at the start of an order
 */
function HandleReasonCodeSelection(localtypeid) {
    _iorderfast.command.send(new GetReasonCodesCmd(localtypeid), function (data) {
        var result = JSON.parse(data);
        var success = (result.success === "true");

        if (success) {

            if (!Array.isArray(result.REASONCODE)) {
                result.REASONCODE = [result.REASONCODE];
            }

            if (result.REASONCODE.length > 0) {

                $("#popup-reasoncode").on("show.bs.modal", function (e) {
                    _iorderfast.assets.popupManager.SetupSelectReasonCodePopup(e, result.REASONCODE);
                });

                var selectReasonCode = $.extend(true, {}, _iorderfast.assets.popupManager.SelectReasonCode);
                selectReasonCode.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "reasoncodeheader", "Select a Reason Code");
                selectReasonCode.buttons[0].clickEvent = "_iorderfast.checkoutTender.applyPayment(false); _iorderfast.checkoutTender.unloadCurrentTender(); _iorderfast.checkoutTender.loadAvailableTenders(); _iorderfast.checkoutTender.loadTenderMedia();";
                _iorderfast.assets.popupManager.showPopup(selectReasonCode);
            }
            else {
                _iorderfast.checkoutTender.UpdateClientWithCurrentTender();
            }
        }
        else {
            DisplayReasonCodeError(result.message);
        }
    });
}

function AssignReasonCode(text, rcid) {
    _iorderfast.checkoutTender.currentTender.model.rc(text);
    _iorderfast.checkoutTender.currentTender.model.rcid(rcid);

    if (_iorderfast.checkoutTender.currentTender.model.promptreasoncodecount()) {

        $("#rcQty").attr("onkeypress", "return restrictCharsForCreditForm(this, event, digitsOnly);");
        $("#rcQty").attr("min", "1");
        $("#rcQty").attr("max", "99");
        $("#rcQty").attr("maxlength", "2");

        var setReasonCodeQty = $.extend(true, {}, _iorderfast.assets.popupManager.ReasonCodeGuestCount);
        setReasonCodeQty.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "reasoncodeqtyheader", "Number of Guests?");
        setReasonCodeQty.buttons[0].clickEvent = "UpdateTenderGuestQuantity();";
        _iorderfast.assets.popupManager.showPopup(setReasonCodeQty);
    }
    else {
        _iorderfast.checkoutTender.UpdateClientWithCurrentTender();
    }
}

function UpdateTenderGuestQuantity() {
    if (_iorderfast.checkoutTender.currentTender.model.rc() !== "" && $("#rcQty").val() !== "") {
        _iorderfast.checkoutTender.currentTender.model.guestqty($("#rcQty").val());
        $("#rcQty").val("");

        _iorderfast.checkoutTender.UpdateClientWithCurrentTender();
    }
    else {
        DisplayReasonCodeError();
    }
}

function DisplayReasonCodeError(message) {
    var text = message;
    if (message === undefined || message === "") {
        text = "An issue was encountered with the payment's Reason Code. Continuing payment.";
    }

    var errorProp = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
    errorProp.message = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "reasoncodeerror", text);
    _iorderfast.assets.popupManager.showPopup(errorProp);

    setTimeout(function () {
        $("#popup-error").modal('hide');
        _iorderfast.checkoutTender.UpdateClientWithCurrentTender();
    }, 3500);
}
// base command
function baseTender() {
}

baseTender.prototype.SkipAdding = false;
baseTender.prototype.DontAddAutoDiscount = false;
baseTender.prototype.init = function () { };
baseTender.prototype.isTaxExempt = false;
baseTender.prototype.makeOrderTaxExempt = false;
baseTender.prototype.preAuth = function (callback) { };
baseTender.prototype.preAuthRequired = false;
baseTender.prototype.isFinal = true;
baseTender.prototype.isPaid = false;
baseTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthmessage", "Authorizing...");
};
baseTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preautherror", "Authorization failed");
};
baseTender.prototype.preAuthAllExemptMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthallexempt", "Items on order are exempt from this account. Select a different method of payment");
};
baseTender.prototype.preAuthResponse = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthresponse", "Authorized. Would you like apply the this payment to your order?");
};
baseTender.prototype.id = "";
baseTender.prototype.name = "";
baseTender.prototype.tenderType = "";
baseTender.prototype.tenderCode = "0";
baseTender.prototype.paymentMethodId = "";
baseTender.prototype.relatedTenderId = "";
baseTender.prototype.availableBalance = function () {
	return 0;
};
baseTender.prototype.amountApplied = function () {
	return 0;
};
baseTender.prototype.saveTender = function () { return "false"; };
baseTender.prototype.friendlyName = function () { return ""; };
baseTender.prototype.model = {};
baseTender.prototype.write = function () {
	return {};
};
baseTender.prototype.toObject = function () {
	var tender = {};

	if (this.id !== "") {
		tender.tenderid = this.id;
	}
	tender.type = this.tenderCode;
	tender.tenderdiscount = "0.00";
	tender.istaxexempt = this.isTaxExempt.toString().toLowerCase();
	tender.makeordertaxexempt = !this.makeOrderTaxExempt ? 'false' : this.makeOrderTaxExempt.toString().toLowerCase();
	tender.savetender = this.saveTender();
	tender.friendlyname = this.friendlyName();
	tender.paymentmethodid = this.paymentMethodId;

	tender[this.name] = this.write();

	return tender;
};
baseTender.prototype.remove = function () {
	// remove the tender from order kept on the server
	_iorderfast.command.send(new _nex.commands.RemoveTender(this.id));

	// remove related tenders from the tender stack; the related tenders are removed in the server when the removeTenderCmd is sent
	for (var i = (_iorderfast.checkoutTender.tenderStack.length - 1); i >= 0; i--) {
		if (_iorderfast.checkoutTender.tenderStack[i].relatedTenderId === this.id) {
			_iorderfast.checkoutTender.tenderStack.splice(i, 1);
		}
	}
};
baseTender.prototype.loadSavedPayment = function (data) {
};

// counter 
function countTender() {
}

countTender.prototype = new baseTender();
countTender.prototype.name = "COUNTER";
countTender.prototype.tenderType = "counter";
countTender.prototype.tenderCode = "0";

// credit
function creditTender() {
}
console.log("CREDIT TENDER");
creditTender.prototype = new baseTender();
creditTender.prototype.name = "CREDITCARD";
creditTender.prototype.tenderType = "credit";
creditTender.prototype.tenderCode = "1";
creditTender.prototype.init = function () {
	this.model = new creditModel();
};
creditTender.prototype.saveTender = function () {
	return (this.model !== null) ? this.model.saveTender().toString().toLowerCase() : "false";
};
creditTender.prototype.friendlyName = function () {
	return (this.model !== null) ? this.model.friendlyName() : "";
};
creditTender.prototype.write = function () {
	return {
		"CardNum": this.model.creditCardNum(),
		"CardExpMonth": this.model.expMonth(),
		"CardExpYear": this.model.expYear(),
		"CardType": this.model.cardType(),
		"NameOnCard": _iorderfast.customer.fullname(),
		"cardid": this.model.cardId(),
		"billingstreet": this.model.billingAddress(),
		"billingzip": this.model.billingZip()
	};
};
creditTender.prototype.loadSavedPayment = function (data) {
	this.paymentMethodId = data.id;
	this.model.friendlyName(data.friendlyname);
	this.model.saveTender(true);
	this.model.loaded(true);
};

// loyalty
function loyaltyTender() {
}

loyaltyTender.prototype = new baseTender();
loyaltyTender.prototype.name = "LOYALTY";
loyaltyTender.prototype.tenderType = "loyalty";
loyaltyTender.prototype.tenderCode = "5";
loyaltyTender.prototype.init = function () {
	this.model = new loyaltyModel();
	if (this.model.istaxexempt() === "true") {
		this.isTaxExempt = true;
	}
	else {
		this.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(this.tenderType);
	}
	if (this.model.makeordertaxexempt() === "true") {
		this.makeOrderTaxExempt = true;
	}
	else {
		this.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(this.tenderType);
	}
	this.preAuthRequired = _iorderfast.assets.theme.isPreAuthRequired(this.tenderType);
	this.isFinal = _iorderfast.assets.theme.isFinal(this.tenderType);
	this.isAvailableTenderAuto = _iorderfast.assets.theme.isAvailableTenderAuto(this.tenderType);
	if (_iorderfast.customer.thirdpartyloyaltytype() === "loyalty" && _iorderfast.customer.thirdpartyaccount() !== "") {
		this.model.cardNumber(_iorderfast.customer.thirdpartyaccount());
	}
	this.model.amountDue(_iorderfast.ordering.totals.amountdue().replace(/\$|\s/g, ""));
	this.model.validateWithPin(_iorderfast.assets.theme.system.validatemobile == "true");
	this.model.loyaltyCardNumberPlaceholder(_iorderfast.assets.theme.getTextAttribute("LOYALTYPAYMENTWEB", "loyaltycardplaceholder", "Please Enter Student ID"));
	this.model.loyaltySavePaymentText(_iorderfast.assets.theme.getTextAttribute("LOYALTYPAYMENTWEB", "loyaltysavepaymentlabel", "Save this ID"));
	this.model.allowMultipleLoyalty(_iorderfast.assets.theme.isAllowMultipleLoyalty(this.tenderType));
	this.model.allowSameCard(_iorderfast.assets.theme.isAllowSameCard(this.tenderType));
};
loyaltyTender.prototype.availableBalance = function () {
	return Number(this.model.value());
};
loyaltyTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
};
loyaltyTender.prototype.saveTender = function () {
	return (this.model !== null) ? this.model.saveTender().toString().toLowerCase() : "false";
};

loyaltyTender.prototype.friendlyName = function () {
	return (this.model !== null) ? this.model.friendlyName() : "";
};
loyaltyTender.prototype.preAuth = function (callback) {
	var self = this;

	// perform a loyalty inquiry
	_iorderfast.command.send(new loyaltyInquiryCmd(this, _iorderfast.customer.toObject()), function (data) {
		var success = false;
		var result = JSON.parse(data);
		if (result.success === "true") {
			success = true;

			self.id = result.tenderid;
			self.model.value(result.value);
			self.model.amount(result.amountapplied);
			self.model.istaxexempt(result.istaxexempt);
			this.isTaxExempt = result.istaxexempt == "true";
			self.model.makeordertaxexempt(result.makeordertaxexempt);
			this.makeOrderTaxExempt = result.makeordertaxexempt == "true";
			self.model.taxamount(Number(result.taxamount));
			self.model.taxamount2(Number(result.taxamount2));
			self.model.taxamount3(Number(result.taxamount3));
			self.model.taxamount4(Number(result.taxamount4));

			if (result.hasOwnProperty("paid")) {
				self.isPaid = (result.paid.toString().toLowerCase() === "true");
			}
		}

		_iorderfast.tenderBehaviors.processPreAuth(self, result, function () {
			if (callback !== undefined) {
				callback(result);
			}
		});
	});
};
loyaltyTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthloyalty", "Looking up balance...");
};
loyaltyTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "zerobalance", "The current balance on the card is $0.00.");
};
loyaltyTender.prototype.preAuthResponse = function () {
	var msg = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "cardbalance", "The current balance on the card is {0}. Would you like to apply this payment?");
	msg = msg.replace("{0}", currency.formatAsDollars(this.availableBalance(), true));
	return msg;
};

loyaltyTender.prototype.write = function () {
	return {
		"cardnumber": this.model.cardNumber(),
		"userdata": this.model.userData(),
		"pin": this.model.pin(),
		"cardtype": this.model.cardType(),
		"preauthandpay": (_iorderfast.assets.theme.isPreAuthAndPay(this.tenderType)) ? "true" : "false",
		"paid": String(this.isPaid).toLowerCase(),
		"balance": this.model.amountDue(),
		"AVAILABLETENDER": this.model.availableTenders,
		"istaxexempt": this.model.istaxexempt(),
		"makeordertaxexempt": this.model.makeordertaxexempt(),
		"taxamount": this.model.taxamount(),
		"taxamount2": this.model.taxamount2(),
		"taxamount3": this.model.taxamount3(),
		"taxamount4": this.model.taxamount4(),
		"validateWithPin": this.model.validateWithPin()
	};
};
loyaltyTender.prototype.loadSavedPayment = function (data) {
	this.paymentMethodId = data.id;
	this.model.friendlyName(data.friendlyname);
	this.model.saveTender(true);
	this.model.loaded(true);
};

// loyalty 2 
function loyalty2Tender() {
}

loyalty2Tender.prototype = new loyaltyTender();
loyalty2Tender.prototype.init = function () {
	this.model = new loyaltyModel();
	this.model.cardType("LOYALTY2");
	if (this.model.istaxexempt() === "true") {
		this.isTaxExempt = true;
	}
	else {
		this.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(this.tenderType);
	}
	if (this.model.makeordertaxexempt() === "true") {
		this.makeOrderTaxExempt = true;
	}
	else {
		this.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(this.tenderType);
	}
	this.preAuthRequired = _iorderfast.assets.theme.isPreAuthRequired(this.tenderType);
	this.isFinal = _iorderfast.assets.theme.isFinal(this.tenderType);
	if (_iorderfast.customer.thirdpartyloyaltytype() === "loyalty2" && _iorderfast.customer.thirdpartyaccount() !== "") {
		this.model.cardNumber(_iorderfast.customer.thirdpartyaccount());
	}
	this.model.amountDue(_iorderfast.ordering.totals.amountdue().replace(/\$|\s/g, ""));
	this.model.validateWithPin(_iorderfast.assets.theme.system.validatemobile == "true");
	this.model.loyaltyCardNumberPlaceholder(_iorderfast.assets.theme.getTextAttribute("LOYALTYPAYMENTWEB", "loyaltycardplaceholder", "Please Enter Student ID"));
	this.model.loyaltySavePaymentText(_iorderfast.assets.theme.getTextAttribute("LOYALTYPAYMENTWEB", "loyaltysavepaymentlabel", "Save this ID"));
	this.model.allowMultipleLoyalty(_iorderfast.assets.theme.isAllowMultipleLoyalty(this.tenderType));
	this.model.allowSameCard(_iorderfast.assets.theme.isAllowSameCard(this.tenderType));
};

// employee
function employeeTender() {
}

employeeTender.prototype = new baseTender();
employeeTender.prototype.name = "EMPLOYEE";
employeeTender.prototype.tenderType = "employee";
employeeTender.prototype.tenderCode = "7";
employeeTender.prototype.init = function () {
	this.model = new employeeModel();
	this.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(this.tenderType);
	this.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(this.tenderType);
	this.preAuthRequired = _iorderfast.assets.theme.isPreAuthRequired(this.tenderType);
};
employeeTender.prototype.availableBalance = function () {
	return Number(this.model.amount());
};
employeeTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
};
employeeTender.prototype.saveTender = function () {
	return (this.model !== null) ? this.model.saveTender().toString().toLowerCase() : "false";
};

employeeTender.prototype.friendlyName = function () {
	return (this.model !== null) ? this.model.friendlyName() : "";
};
employeeTender.prototype.preAuth = function (callback) {
	var self = this;
	// perform a loyalty inquiry
	_iorderfast.command.send(new employeeInquiryCmd(this), function (data) {
		var result = JSON.parse(data);
		if (result.success === "true") {
			self.id = result.tenderid;

			// employee payments are typically payroll deductions so the remaining
			// balance of the order is applied to the tender.
			var amountDue = _iorderfast.ordering.totals.amountdue().replace(/\$|\s/g, "");
			self.model.amount(Number(amountDue));
		}

		_iorderfast.tenderBehaviors.processPreAuth(self, result, function () {
			if (callback !== undefined) {
				callback(result);
			}
		});
	});
};
employeeTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthemployee", "Verifying employee...");
};
employeeTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "zerobalance", "Employee verification failed");
};
employeeTender.prototype.preAuthResponse = function () {
	var msg = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "employeededuction", " will be deducted from your pay check. Would you like apply the this payment to your order?");
	return currency.formatAsDollars(this.availableBalance(), true) + msg;
};
employeeTender.prototype.write = function () {
	return {
		"employeenumber": this.model.employeeNumber(),
		"userdata": this.model.userData()
	};
};

// discount tender
function discountTender() {
}

discountTender.prototype = new baseTender();
discountTender.prototype.id = "";
discountTender.prototype.name = "DISCOUNT";
discountTender.prototype.tenderType = "discount";
discountTender.prototype.tenderCode = "9";
discountTender.prototype.type = "";


discountTender.prototype.init = function () {
	this.model = new discountModel();
};
discountTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
	// perform a loyalty inquiry

	// employee payments are typically payroll deductions so the remaining
	// balance of the order is applied to the tender.

};
discountTender.prototype.write = function () {
	return {
		"type": this.type,
		"amount": this.amountApplied(),
		"paymenttypeid": this.tenderCode,
		"ID": this.model.id(),
		"name": this.name,
		"value": this.model.value(),
		"istaxexempt": this.model.istaxexempt(),
		"makeordertaxexempt": this.model.makeordertaxexempt(),
		"taxamount": this.model.taxamount(),
		"taxamount2": this.model.taxamount2(),
		"taxamount3": this.model.taxamount3(),
		"taxamount4": this.model.taxamount4(),
		"RECEIPTTEXT": {
			"text": this.model.receiptText(),
			"languageid": this.model.receiptTextLanguage()
		}
	};
};

// paypal tender
function paypalTender() {
}

paypalTender.prototype = new baseTender();
paypalTender.prototype.name = "PAYPAL";
paypalTender.prototype.tenderType = "paypal";
paypalTender.prototype.tenderCode = "12";

paypalTender.prototype.init = function () {
	this.model = new paypalModel();
};

paypalTender.prototype.write = function () {
	return {
		"payerId": this.model.payerId,
		"captureId": this.model.captureId
	};
};

// guest account open balance tender
function openbalanceTender() {
}

openbalanceTender.prototype = new baseTender();
openbalanceTender.prototype.id = "";
openbalanceTender.prototype.relatedTenderId = "";
openbalanceTender.prototype.name = "OPEN";
openbalanceTender.prototype.tenderType = "open";
openbalanceTender.prototype.tenderCode = "";
openbalanceTender.prototype.mobileManual = "false";
openbalanceTender.prototype.HouseAccount = null;
openbalanceTender.prototype.SkipAdding = false;
openbalanceTender.prototype.DontAddAutoDiscount = false;

openbalanceTender.prototype.init = function () {
	this.model = new openbalanceModel();
	this.SkipAdding = false;
	this.DontAddAutoDiscount = false;
	this.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(this.tenderType);
	this.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(this.tenderType);
	if (this.mobileManual == "false") {
		this.preAuthRequired = true;

		for (var i = 0; i < _iorderfast.customer.localAccount().length; i++) {
			var gaLocalAccount = _iorderfast.customer.localAccount()[i];
			var gaTenderName = gaLocalAccount.typename + " " + gaLocalAccount.accountnumberdisplay;// for inclining balance we do not want to show the balance like declining, so it is not concatenated onto this string.
			if (gaLocalAccount.usagetype == this.tenderType && gaTenderName == $("#tenderType option:selected").text()) {
				this.HouseAccount = gaLocalAccount;
				this.BuildModel();
				break;
			}
		}
	}

	this.SetIsTaxExempt();
};
openbalanceTender.prototype.BuildModel = function () {
	this.tenderCode = this.HouseAccount.paymenttypeid;
	this.mobileManual = this.HouseAccount.mobilemanual;

	this.model = BuildGenericTenderModel(this.model, this.HouseAccount);

	this.model.usagebalance(this.HouseAccount.balance);
	this.model.galimit("9999.99");

};
openbalanceTender.prototype.SetIsTaxExempt = function () {
	for (var j = 0; j < _iorderfast.assets.theme.system.GENERICTENDER.length; j++) {
		if (this.model.localtypeid() === _iorderfast.assets.theme.system.GENERICTENDER[j].guestaccountlocaltypeid) {
			var isTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].istaxexempt;
			this.isTaxExempt = isTaxExempt;
			this.makeOrderTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].makeordertaxexempt;
			break;
		}
	}
};
openbalanceTender.prototype.write = function () {

	var openObj = {
		"paymenttypeid": this.tenderCode,
		"name": this.name,
		"badgenumber": this.badgeNumber,
		"mobilemanual": this.mobileManual,
	};
	var openResponse = {
		"usagebalance": this.model.usagebalance(),
		"guestaccountlimit": this.model.galimit(),
		"totalmax": this.model.usagebalance(),
		"maxcharge": this.model.galimit()
	};

	return WriteBaseGenericTender(this, openObj, openResponse);
};

openbalanceTender.prototype.availableBalance = function () {
	return Number("999.99");
};
openbalanceTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
};
openbalanceTender.prototype.preAuth = function (callback) {
	var self = this;
	_iorderfast.command.send(new decincInquiryCmd(this, this.SkipAdding, this.DontAddAutoDiscount, _iorderfast.checkoutService.selectedTime()), function (data) {

		console.log("openbalanceTender sending inquiry command");
		var result = JSON.parse(data);
		if (result.success === "true") {
			self.id = result.DECINCINQUIRY.tenderid;
			self.relatedTenderId = result.DECINCINQUIRY.tenderid;
			var amountAvailable = result.DECINCINQUIRY.usagebalance;
			self.model.amount(Number(amountAvailable));
			self.model.istaxexempt(result.DECINCINQUIRY.istaxexempt);
			this.isTaxExempt = result.DECINCINQUIRY.istaxexempt == "true";
			self.model.makeordertaxexempt(result.DECINCINQUIRY.makeordertaxexempt);
			this.makeOrderTaxExempt = result.DECINCINQUIRY.makeordertaxexempt == "true";
			self.model.taxamount(Number(result.DECINCINQUIRY.taxamount));
			self.model.taxamount2(Number(result.DECINCINQUIRY.taxamount2));
			self.model.taxamount3(Number(result.DECINCINQUIRY.taxamount3));
			self.model.taxamount4(Number(result.DECINCINQUIRY.taxamount4));
			self.model.exclusive(result.DECINCINQUIRY.exclusive);
		}

		_iorderfast.tenderBehaviors.processPreAuth(self, result, function () {
			if (callback !== undefined) {
				callback(result);
			}
		});
	});
};
openbalanceTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthopen", "Verifying open balance account...");
};
openbalanceTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "openlimit", "Failed to verify open balance account");
};

// guest account inclining balance tender
function incliningbalanceTender() {
}

incliningbalanceTender.prototype = new baseTender();
incliningbalanceTender.prototype.id = "";
incliningbalanceTender.prototype.relatedTenderId = "";
incliningbalanceTender.prototype.name = "INCLININGBALANCE";
incliningbalanceTender.prototype.tenderType = "incliningbalance";
incliningbalanceTender.prototype.tenderCode = "";
incliningbalanceTender.prototype.badgeNumber = "";
incliningbalanceTender.prototype.mobileManual = "false";
incliningbalanceTender.prototype.HouseAccount = null;
incliningbalanceTender.prototype.SkipAdding = false;
incliningbalanceTender.prototype.DontAddAutoDiscount = false;

incliningbalanceTender.prototype.init = function () {
	this.model = new incliningbalanceModel();
	this.SkipAdding = false;
	this.DontAddAutoDiscount = false;
	this.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(this.tenderType);
	this.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(this.tenderType);
	if (this.mobileManual == "false") {
		this.preAuthRequired = true;

		for (var i = 0; i < _iorderfast.customer.localAccount().length; i++) {
			var gaLocalAccount = _iorderfast.customer.localAccount()[i];
			var gaTenderName = gaLocalAccount.typename + " " + gaLocalAccount.accountnumberdisplay;// for inclining balance we do not want to show the balance like declining, so it is not concatenated onto this string.
			if (gaLocalAccount.usagetype == this.tenderType && gaTenderName == $("#tenderType option:selected").text()) {
				this.HouseAccount = gaLocalAccount;
				this.BuildModel();
				break;
			}
		}
	}

	this.SetIsTaxExempt();
};
incliningbalanceTender.prototype.BuildModel = function () {
	this.tenderCode = this.HouseAccount.paymenttypeid;
	this.mobileManual = this.HouseAccount.mobilemanual;

	this.model = BuildGenericTenderModel(this.model, this.HouseAccount);

	this.model.usagebalance(this.HouseAccount.balance);
	this.model.dailybalance(this.HouseAccount.dailybalance);
	this.model.galimit(this.HouseAccount.galimit);
	this.model.gadailylimit(this.HouseAccount.gadailylimit);
	this.model.gatransactioncount(this.HouseAccount.gatransactioncount);
	this.model.gatransactionlimit(this.HouseAccount.gatransactionlimit);

};
incliningbalanceTender.prototype.SetIsTaxExempt = function () {

	for (var j = 0; j < _iorderfast.assets.theme.system.GENERICTENDER.length; j++) {
		if (this.model.localtypeid() === _iorderfast.assets.theme.system.GENERICTENDER[j].guestaccountlocaltypeid) {
			var isTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].istaxexempt;
			this.isTaxExempt = isTaxExempt;
			this.makeOrderTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].makeordertaxexempt;
			break;
		}
	}
};
incliningbalanceTender.prototype.availableBalance = function () {
	return Number(this.model.amount());
};
incliningbalanceTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
};
incliningbalanceTender.prototype.preAuth = function (callback) {
	var self = this;
	_iorderfast.command.send(new decincInquiryCmd(this, this.SkipAdding, this.DontAddAutoDiscount, _iorderfast.checkoutService.selectedTime()), function (data) {
		var result = JSON.parse(data);
		if (result.success === "true") {
			self.id = result.DECINCINQUIRY.tenderid;
			self.relatedTenderId = result.DECINCINQUIRY.tenderid;
			var amountAvailable = result.DECINCINQUIRY.usagebalance;
			self.model.amount(Number(amountAvailable));
			self.model.istaxexempt(result.DECINCINQUIRY.istaxexempt);
			this.isTaxExempt = result.DECINCINQUIRY.istaxexempt == "true";
			self.model.makeordertaxexempt(result.DECINCINQUIRY.makeordertaxexempt);
			this.makeOrderTaxExempt = result.DECINCINQUIRY.makeordertaxexempt == "true";
			self.model.taxamount(Number(result.DECINCINQUIRY.taxamount));
			self.model.taxamount2(Number(result.DECINCINQUIRY.taxamount2));
			self.model.taxamount3(Number(result.DECINCINQUIRY.taxamount3));
			self.model.taxamount4(Number(result.DECINCINQUIRY.taxamount4));
			self.model.exclusive(result.DECINCINQUIRY.exclusive);
		}

		_iorderfast.tenderBehaviors.processPreAuth(self, result, function () {
			if (callback !== undefined) {
				callback(result);
			}
		});
	});
};
incliningbalanceTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthinclining", "Verifying inclining balance account...");
};
incliningbalanceTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "balancelimit", "Inclining balance account verification failed");
};
incliningbalanceTender.prototype.preAuthResponse = function () {
	var msg = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "incliningaddition", " will be added from your inclining balance account. Would you like apply the this payment to your order?");
	return currency.formatAsDollars(this.availableBalance(), true) + msg;
};

incliningbalanceTender.prototype.write = function () {

	var incliningObj = {
		"name": this.model.name(),
		"badgenumber": this.badgeNumber,
		"mobilemanual": this.mobileManual,
	};
	var incliningRespons = {
		"usagebalance": this.model.usagebalance(),
		"guestaccountlimit": this.model.galimit(),
		"guestaccountdailylimit": this.model.gadailylimit(),
		"dailybalance": this.model.dailybalance(),
		"totalmax": this.model.usagebalance(),
		"maxcharge": this.model.galimit()
	};

	return WriteBaseGenericTender(this, incliningObj, incliningRespons);
};

// guest account declining balance tender
function decliningbalanceTender() {
}

decliningbalanceTender.prototype = new baseTender();
decliningbalanceTender.prototype.id = "";
decliningbalanceTender.prototype.relatedTenderId = "";
decliningbalanceTender.prototype.name = "DECLININGBALANCE";
decliningbalanceTender.prototype.tenderType = "decliningbalance";
decliningbalanceTender.prototype.tenderCode = "";
decliningbalanceTender.prototype.HouseAccount = null;
decliningbalanceTender.prototype.SkipAdding = false;
decliningbalanceTender.prototype.DontAddAutoDiscount = false;

decliningbalanceTender.prototype.init = function () {
	this.model = new decliningbalanceModel();
	this.SkipAdding = false;
	this.DontAddAutoDiscount = false;
	this.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(this.tenderType);
	this.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(this.tenderType);
	this.preAuthRequired = true;

	for (var i = 0; i < _iorderfast.customer.localAccount().length; i++) {
		var gaLocalAccount = _iorderfast.customer.localAccount()[i];
		var gaTenderName = gaLocalAccount.typename + " " + gaLocalAccount.accountnumberdisplay + " - " + gaLocalAccount.balance;
		if (gaLocalAccount.usagetype == this.tenderType && gaTenderName == $("#tenderType option:selected").text()) {
			this.HouseAccount = gaLocalAccount;
			this.BuildModel();
			break;
		}
	}

	this.SetIsTaxExempt();
};
decliningbalanceTender.prototype.BuildModel = function () {
	this.tenderCode = this.HouseAccount.paymenttypeid;

	this.model = BuildGenericTenderModel(this.model, this.HouseAccount);

	this.model.usagebalance(this.HouseAccount.balance);
	this.model.galimit(this.HouseAccount.limit);

};
decliningbalanceTender.prototype.SetIsTaxExempt = function () {
	for (var j = 0; j < _iorderfast.assets.theme.system.GENERICTENDER.length; j++) {
		if (this.model.localtypeid() === _iorderfast.assets.theme.system.GENERICTENDER[j].guestaccountlocaltypeid) {
			var isTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].istaxexempt;
			this.isTaxExempt = isTaxExempt;
			this.makeOrderTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].makeordertaxexempt;
			break;
		}
	}
};
decliningbalanceTender.prototype.availableBalance = function () {
	return Number(this.model.amount());
};
decliningbalanceTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
};
decliningbalanceTender.prototype.preAuth = function (callback) {
	var self = this;
	_iorderfast.command.send(new decincInquiryCmd(this, this.SkipAdding, this.DontAddAutoDiscount, _iorderfast.checkoutService.selectedTime()), function (data) {
		var result = JSON.parse(data);
		if (result.success === "true") {
			self.id = result.DECINCINQUIRY.tenderid;
			self.relatedTenderId = result.DECINCINQUIRY.tenderid;
			var amountAvailable = result.DECINCINQUIRY.usagebalance;
			self.model.amount(Number(amountAvailable));
			self.model.istaxexempt(result.DECINCINQUIRY.istaxexempt);
			this.isTaxExempt = result.DECINCINQUIRY.istaxexempt == "true";
			self.model.makeordertaxexempt(result.DECINCINQUIRY.makeordertaxexempt);
			this.makeOrderTaxExempt = result.DECINCINQUIRY.makeordertaxexempt == "true";
			self.model.taxamount(Number(result.DECINCINQUIRY.taxamount));
			self.model.taxamount2(Number(result.DECINCINQUIRY.taxamount2));
			self.model.taxamount3(Number(result.DECINCINQUIRY.taxamount3));
			self.model.taxamount4(Number(result.DECINCINQUIRY.taxamount4));
			self.model.exclusive(result.DECINCINQUIRY.exclusive);
		}

		_iorderfast.tenderBehaviors.processPreAuth(self, result, function () {
			if (callback !== undefined) {
				callback(result);
			}
		});
	});
};

decliningbalanceTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthdeclining", "Verifying declining balance account...");
};
decliningbalanceTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "zerobalance", "Declining balance account verification failed");
};
decliningbalanceTender.prototype.preAuthResponse = function () {
	var msg = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "decliningdeduction", " will be deducted from your declining balance account. Would you like apply the this payment to your order?");
	return currency.formatAsDollars(this.availableBalance(), true) + msg;
};

decliningbalanceTender.prototype.write = function () {

	var decliningObj = {
		"name": this.model.name()
	};
	var decliningResponse = {
		"usagebalance": this.model.usagebalance(),
		"usagelimit": this.model.usagebalance(),
		"totalmax": this.model.usagebalance(),
		"maxcharge": this.model.galimit()
	};

	return WriteBaseGenericTender(this, decliningObj, decliningResponse);
};

// barcode
function barcodeTender() {
}

barcodeTender.prototype = new baseTender();
barcodeTender.prototype.name = "BARCODE";
barcodeTender.prototype.tenderType = "barcode";
barcodeTender.prototype.barcode = "0";
barcodeTender.prototype.init = function () {
	this.model = new barcodeModel();
	this.preAuthRequired = true;
	this.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(this.tenderType);
	this.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(this.tenderType);
	if (_iorderfast.customer.hasOwnProperty("barcodeAccounts"))
		for (var i = 0; i < _iorderfast.customer.barcodeAccounts().length; i++) {
			var barcodeTender = _iorderfast.customer.barcodeAccounts()[i];
			if (this.tenderType == barcodeTender.tendertype && barcodeTender.typename == $("#tenderType option:selected").text()) {
				this.model.genericTender(barcodeTender.generictender);
				break;
			}
		}
};
barcodeTender.prototype.preAuth = function (callback) {
	var self = this;
	_iorderfast.command.send(new barcodeInquiryCmd(this), function (data) {
		var result = JSON.parse(data);
		if (result.success === "true") {

			var amountAvailable = result.BARCODEINQUIRY.usagebalance;
			var barcodeTenderToRemove = result.BARCODEINQUIRY.name;

			var usageType = (result.BARCODEINQUIRY.usagetype) ? result.BARCODEINQUIRY.usagetype.toLowerCase() : "barcode"; // will not overwrite the original type if we don't get anything back from the command call

			var barcodeTender;

			if (usageType === "voucher") {
				barcodeTender = new voucherTender();
			}
			else {
				barcodeTender = new incliningbalanceTender();
			}

			barcodeTender.mobileManual = "true";
			barcodeTender.init();
			barcodeTender.preAuthRequired = false;
			barcodeTender.id = result.BARCODEINQUIRY.tenderid;
			barcodeTender.model.amount(Number(amountAvailable));
			barcodeTender.tenderCode = result.BARCODEINQUIRY.type;
			barcodeTender.model.name(result.BARCODEINQUIRY.name);
			barcodeTender.name = "MANUALACCOUNTENTRY";
			barcodeTender.model.accountnumber(result.BARCODEINQUIRY.badgenumber);
			barcodeTender.model.guestaccountid(result.BARCODEINQUIRY.guestaccountid);
			barcodeTender.model.guestaccountlocalid(result.BARCODEINQUIRY.guestaccountlocalid);
			barcodeTender.model.usagebalance(result.BARCODEINQUIRY.usagebalance);
			barcodeTender.model.localtypeid((result.BARCODEINQUIRY.localtypeid) ? result.BARCODEINQUIRY.localtypeid : "");
			barcodeTender.model.usagetype(usageType);

			if (usageType === "voucher") {
				barcodeTender.model.voucherid(result.BARCODEINQUIRY.voucherid);
				barcodeTender.model.rcid(result.BARCODEINQUIRY.rcid);
			}
			else {
				barcodeTender.model.galimit(result.BARCODEINQUIRY.usagelimit);
				barcodeTender.model.gadailylimit(result.BARCODEINQUIRY.usagelimit);
				barcodeTender.model.dailybalance(result.BARCODEINQUIRY.dailybalance);
			}

			var salestax = Number(result.salestax);
			var salestax2 = Number(result.salestax2);
			var salestax3 = Number(result.salestax3);
			var salestax4 = Number(result.salestax4);
			_iorderfast.ordering.totals.salestax(currency.formatAsDollars(salestax, true));
			_iorderfast.ordering.totals.salestax2(currency.formatAsDollars(salestax2, true));
			_iorderfast.ordering.totals.salestax3(currency.formatAsDollars(salestax3, true));
			_iorderfast.ordering.totals.salestax4(currency.formatAsDollars(salestax4, true));
			var subtotal = parseFloat(_iorderfast.ordering.totals.subtotal().replace("$", ""));

			_iorderfast.ordering.totals.amountdue(currency.formatAsDollars(subtotal + salestax + salestax2 + salestax3 + salestax4, true));
			_iorderfast.checkoutTender.balancedue(currency.formatAsDollars(subtotal + salestax + salestax2 + salestax3 + salestax4, true));


			_iorderfast.checkoutTender.currentTender = barcodeTender;
			_iorderfast.checkoutTender.applyPayment(true);

			for (var i = 0; i < _iorderfast.checkoutTender.availableTenders().length; i++) {
				var currentTender = _iorderfast.checkoutTender.availableTenders()[i];
				if (currentTender !== undefined && currentTender.type == "barcode" && currentTender.name == barcodeTenderToRemove) {
					_iorderfast.checkoutTender.availableTenders.splice(i, 1);
					break;
				}
			}
		}

		_iorderfast.tenderBehaviors.processPreAuth(self, result, function () {
			if (callback !== undefined) {
				callback(result);
			}
		});
	});
};

barcodeTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthdeclining", "Verifying inclining balance account...");
};
barcodeTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "zerobalance", "Inclining balance account verification failed");
};
barcodeTender.prototype.preAuthResponse = function () {
	var msg = _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "incliningdeduction", " will be deducted from your inclining balance account. Would you like apply the this payment to your order?");
	return currency.formatAsDollars(this.availableBalance(), true) + msg;
};

barcodeTender.prototype.write = function () {
	return {
		"name": this.name,
		"tendertype": this.tenderType,
		"generictender": this.model.genericTender(),
		"barcode": this.model.barcodeNumber(),
	};
};

// offer redemption 
function offerTender() {
}

offerTender.prototype = new baseTender();
offerTender.prototype.name = "GENERIC";
offerTender.prototype.tenderType = "genericTender";
offerTender.prototype.tenderCode = "";
offerTender.prototype.details = {};
offerTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
};
offerTender.prototype.init = function () {
	this.model = new offerModel();
};
offerTender.prototype.write = function () {
	return {
		"type": self.tenderCode,
		"paymenttypeid": this.model.paymenttypeid(),
		"guestaccountlocalid": this.model.galocalid(),
		"name": this.model.name(),
		"guestaccountid": this.model.gaid(),
		"accountname": this.model.accountname(),
		"accountnumber": this.model.accountnumber(),
		"totalamount": this.details.value,
		"istaxexempt": this.model.istaxexempt(),
		"makeordertaxexempt": this.model.makeordertaxexempt(),
		"taxamount": this.model.taxamount(),
		"taxamount2": this.model.taxamount2(),
		"taxamount3": this.model.taxamount3(),
		"taxamount4": this.model.taxamount4(),
		"OFFER": this.details,
		"GENERICINQUIRYRESPONSE": {
			"guestaccountlocalid": this.model.galocalid(),
			"guestaccountlocaltypeid": this.model.guestaccountlocaltypeid(),
			"name": this.model.name(),
			"guestaccountid": this.model.gaid(),
			"accountname": this.model.accountname(),
			"accountnumber": this.model.accountnumber(),
			"email": this.model.email(),
			"OFFERS": {
				"OFFER": this.details
			}
		}
	};
};

var offerModel = function () {
	var self = this;
	self.paymenttypeid = ko.observable("");
	self.galocalid = ko.observable("");
	self.typename = ko.observable("");
	self.usagetype = ko.observable("");
	self.name = ko.observable(""); // name
	self.gaid = ko.observable(""); // guestaccountid
	self.accountname = ko.observable(""); // accountname
	self.accountnumber = ko.observable(""); //account number
	self.email = ko.observable(""); // email
	self.guestaccountlocaltypeid = ko.observable(""); // guestaccountlocaltypeid
	self.id = ko.observable("");
	self.value = ko.observable("0");
	self.amount = ko.observable("0");
	self.istaxexempt = ko.observable("");
	self.makeordertaxexempt = ko.observable("");
	self.taxamount = ko.observable("0");
	self.taxamount2 = ko.observable("0");
	self.taxamount3 = ko.observable("0");
	self.taxamount4 = ko.observable("0");
};

// offer redemption 
// guest account voucher balance tender
function voucherTender() {
}

voucherTender.prototype = new baseTender();
voucherTender.prototype.id = "";
voucherTender.prototype.relatedTenderId = "";
voucherTender.prototype.name = "VOUCHER";
voucherTender.prototype.tenderType = "voucher";
voucherTender.prototype.tenderCode = "";
voucherTender.prototype.mobileManual = "false";
voucherTender.prototype.HouseAccount = null;
voucherTender.prototype.SkipAdding = false;
voucherTender.prototype.DontAddAutoDiscount = false;

voucherTender.prototype.init = function () {
	this.model = new voucherModel();
	this.SkipAdding = false;
	this.DontAddAutoDiscount = false;
	if (this.mobileManual == "false") {
		this.preAuthRequired = true;

		for (var i = 0; i < _iorderfast.customer.localAccount().length; i++) {
			var gaLocalAccount = _iorderfast.customer.localAccount()[i];
			if (gaLocalAccount.usagetype && gaLocalAccount.usagetype.toLowerCase() === "voucher") {
				if (gaLocalAccount.VOUCHERS && gaLocalAccount.VOUCHERS.length > 0) {
					for (var v = 0; v < gaLocalAccount.VOUCHERS.length; v++) {
						var voucher = gaLocalAccount.VOUCHERS[v];
						var gaTenderName = gaLocalAccount.typename + " " + gaLocalAccount.accountnumberdisplay + " - " + voucher.a + " - Exp " + dateFormatting.formatDateString(voucher.e, "{M}/{d} {h}:{mm}{tt}");
						if (gaLocalAccount.usagetype == this.tenderType && gaTenderName == $("#tenderType option:selected").text()) {
							this.HouseAccount = gaLocalAccount;
							this.BuildModel(voucher);
							break;
						}
					}
				}
			}
		}
	}

	this.SetIsTaxExempt();
};
voucherTender.prototype.BuildModel = function (voucher) {
	this.tenderCode = this.HouseAccount.paymenttypeid;
	this.mobileManual = this.HouseAccount.mobilemanual;
	this.HouseAccount.typename = "Voucher - " + this.HouseAccount.typename;

	this.model = BuildGenericTenderModel(this.model, this.HouseAccount);

	if (voucher === undefined) {
		this.model.voucherid(this.HouseAccount.VOUCHERS.id);
		this.model.rcid(this.HouseAccount.VOUCHERS.rc);
		this.model.usagebalance(this.HouseAccount.VOUCHERS.a);
	}
	else {
		this.model.voucherid(voucher.id);
		this.model.rcid(voucher.rc);
		this.model.usagebalance(this.HouseAccount.balance);
	}

	this.model.typename(this.HouseAccount.typename);
	this.model.accountnumberdisplay(this.HouseAccount.accountnumberdisplay);


};
voucherTender.prototype.SetIsTaxExempt = function () {
	for (var j = 0; j < _iorderfast.assets.theme.system.GENERICTENDER.length; j++) {
		if (this.model.localtypeid() === _iorderfast.assets.theme.system.GENERICTENDER[j].guestaccountlocaltypeid) {
			var isTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].istaxexempt;
			this.isTaxExempt = isTaxExempt;
			this.makeOrderTaxExempt = _iorderfast.assets.theme.system.GENERICTENDER[j].makeordertaxexempt;
			break;
		}
	}
};
voucherTender.prototype.availableBalance = function () {
	return Number(this.model.amount());
};
voucherTender.prototype.amountApplied = function () {
	return Number(this.model.amount());
};
voucherTender.prototype.preAuth = function (callback) {
	var self = this;
	_iorderfast.command.send(new voucherInquiryCmd(this, this.SkipAdding, this.DontAddAutoDiscount), function (data) {
		var result = JSON.parse(data);
		if (result.success === "true") {
			self.id = result.VOUCHERINQUIRY.tenderid;
			self.relatedTenderId = result.VOUCHERINQUIRY.tenderid;
			var amountAvailable = result.VOUCHERINQUIRY.usagebalance;
			self.model.amount(Number(amountAvailable));
			self.model.istaxexempt(result.VOUCHERINQUIRY.istaxexempt);
			this.isTaxExempt = result.VOUCHERINQUIRY.istaxexempt == "true";
			self.model.makeordertaxexempt(result.VOUCHERINQUIRY.makeordertaxexempt);
			this.makeOrderTaxExempt = result.VOUCHERINQUIRY.makeordertaxexempt == "true";
			self.model.taxamount(Number(result.VOUCHERINQUIRY.taxamount));
			self.model.taxamount2(Number(result.VOUCHERINQUIRY.taxamount2));
			self.model.taxamount3(Number(result.VOUCHERINQUIRY.taxamount3));
			self.model.taxamount4(Number(result.VOUCHERINQUIRY.taxamount4));
		}

		_iorderfast.tenderBehaviors.processPreAuth(self, result, function () {
			if (callback !== undefined) {
				callback(result);
			}
		});
	});
};
voucherTender.prototype.preAuthMessage = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "preauthvoucher", "Verifying voucher balance...");
};
voucherTender.prototype.preAuthError = function () {
	return _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", "voucherzerobalance", "Voucher balance verification failed");
};

voucherTender.prototype.write = function () {

	var voucherObj = {
		"name": this.name,
		"voucherid": this.model.voucherid(),
		"mobilemanual": this.mobileManual
	};
	var voucherResponse = {
		"usagebalance": this.model.usagebalance(),
		"usagelimit": this.model.usagebalance(),
		"totalmax": this.model.usagebalance(),
	};

	return WriteBaseGenericTender(this, voucherObj, voucherResponse);
};

function BuildGenericTenderModel(model, HouseAccount) {

	model.guestaccountid(HouseAccount.guestaccountid);
	model.guestaccountlocalid(HouseAccount.guestaccountlocalid);
	model.localtypeid(HouseAccount.localtypeid);
	model.discountid(HouseAccount.discountid);

	model.email(HouseAccount.email);

	model.name(HouseAccount.typename);
	model.accountnumber(HouseAccount.accountnumber);
	model.accountname(HouseAccount.accountname);
	model.usagetype(HouseAccount.usagetype);

	model.isintenderstack(HouseAccount.isintenderstack);
	model.nexttenderinstack(HouseAccount.nexttenderinstack);
	model.stackrequiredtender(HouseAccount.stackrequiredtender);

	model.promptreasoncode(HouseAccount.promptreasoncode === "true");
	model.promptreasoncodecount(HouseAccount.promptreasoncodecount === "true");

	return model;
}

function WriteBaseGenericTender(tender, tenderObj, responseObj) {
	var generic = {
		"paymenttypeid": tender.tenderCode,
		"amount": tender.model.amount(),
		"guestaccountid": tender.model.guestaccountid(),
		"guestaccountlocalid": tender.model.guestaccountlocalid(),
		"localtypeid": tender.model.localtypeid(),
		"discountid": tender.model.discountid(),
		"accountnumber": tender.model.accountnumber(),
		"accountname": tender.model.accountname(),
		"usagetype": tender.model.usagetype(),
		"istaxexempt": tender.model.istaxexempt(),
		"makeordertaxexempt": tender.model.makeordertaxexempt(),
		"taxamount": tender.model.taxamount(),
		"taxamount2": tender.model.taxamount2(),
		"taxamount3": tender.model.taxamount3(),
		"taxamount4": tender.model.taxamount4(),
		"isintenderstack": tender.model.isintenderstack(),
		"nexttenderinstack": tender.model.nexttenderinstack(),
		"stackrequiredtender": tender.model.stackrequiredtender(),
		"rc": tender.model.rc(),
		"guestqty": tender.model.guestqty(),
		"rcid": tender.model.rcid(),
		"GENERICINQUIRYRESPONSE": {
			"offline": "false",
			"success": "true",
			"guestaccountid": tender.model.guestaccountid(),
			"guestaccountlocalid": tender.model.guestaccountlocalid(),
			"name": tender.model.accountname(),
			"email": tender.model.email(),
			"usage": tender.tenderCode,
			"discountid": tender.model.discountid()
		}
	};

	generic = Object.assign(generic, tenderObj);
	generic.GENERICINQUIRYRESPONSE = Object.assign(generic.GENERICINQUIRYRESPONSE, responseObj);

	return generic;
}

// Models
// credit model 
var creditModel = function () {
	var self = this;
	self.id = ko.observable("");
	self.cardholderName = ko.observable("");
	self.creditCardNum = ko.observable("");
	self.cardType = ko.observable("");
	self.expMonth = ko.observable("");
	self.expYear = ko.observable("");
	self.cardId = ko.observable("");
	self.billingAddress = ko.observable("");
	self.billingCity = ko.observable("");
	self.billingState = ko.observable("");
	self.billingZip = ko.observable("");
	self.acceptedCreditCards = ko.observableArray(_iorderfast.assets.theme.system.CREDITCARD);
	self.selectedCreditCard = ko.computed({
		read: function () {
			return self.cardType();
		},
		write: function (value) {
			if (value !== undefined) {
				self.cardType(value);
			}
			else {
				self.cardType("");
			}
		},
		owner: this
	});
	self.months = ko.observableArray([
		{ "month": "1" },
		{ "month": "2" },
		{ "month": "3" },
		{ "month": "4" },
		{ "month": "5" },
		{ "month": "6" },
		{ "month": "7" },
		{ "month": "8" },
		{ "month": "9" },
		{ "month": "10" },
		{ "month": "11" },
		{ "month": "12" }
	]);

	self.years = ko.observableArray();
	self.saveTender = ko.observable(false);
	self.friendlyName = ko.observable("");
	self.loaded = ko.observable(false);

	for (var i = 0; i < 10; i++) {
		var date = new Date();
		self.years.push({ 'year': (date.getFullYear() + i) });
	}
};

// loyalty tender
var loyaltyModel = function () {
	var self = this;

	self.cardNumber = ko.observable("");
	self.userData = ko.observable("");
	self.pin = ko.observable("");
	self.value = ko.observable("0");
	self.amount = ko.observable("0");
	self.istaxexempt = ko.observable("");
	self.makeordertaxexempt = ko.observable("");
	self.taxamount = ko.observable("0");
	self.taxamount2 = ko.observable("0");
	self.taxamount3 = ko.observable("0");
	self.taxamount4 = ko.observable("0");
	self.saveTender = ko.observable(false);
	self.friendlyName = ko.observable("");
	self.loaded = ko.observable(false);
	self.cardType = ko.observable("LOYALTY");
	self.isRewards = ko.observable(false);
	self.amountDue = ko.observable("0");
	self.validateWithPin = ko.observable(false);
	self.availableTenders = ko.observableArray([]);
	self.loyaltyCardNumberPlaceholder = ko.observable("");
	self.loyaltySavePaymentText = ko.observable("");
	self.allowMultipleLoyalty = ko.observable(false);
	self.allowSameCard = ko.observable(false);
};

// employee tender model
var employeeModel = function () {
	var self = this;

	self.employeeNumber = ko.observable("");
	self.userData = ko.observable("");
	self.value = ko.observable("0");
	self.amount = ko.observable("0");
	self.taxamount = ko.observable("0");
	self.taxamount2 = ko.observable("0");
	self.taxamount3 = ko.observable("0");
	self.taxamount4 = ko.observable("0");
	self.saveTender = ko.observable(false);
	self.friendlyName = ko.observable("");
	self.loaded = ko.observable(false);
};

var discountModel = function () {
	var self = this;

	self.id = ko.observable("0");
	self.value = ko.observable("0");
	self.amount = ko.observable("0");
	self.taxamount = ko.observable("0");
	self.taxamount2 = ko.observable("0");
	self.taxamount3 = ko.observable("0");
	self.taxamount4 = ko.observable("0");
	self.type = ko.observable("");
	self.name = ko.observable("");
	self.associatedGuestAccount = ko.observable("");
	self.istaxexempt = ko.observable("");
	self.makeordertaxexempt = ko.observable("");
	self.receiptText = ko.observable("");
	self.receiptTextLanguage = ko.observable("English");
};

var paypalModel = function () {
	var self = this;

	self.payerId = ko.observable("");
	self.captureId = ko.observable("");
};

var baseGenericModel = function () {

	var self = this;

	self.amount = ko.observable("0");
	self.usagetype = ko.observable("");
	self.usagebalance = ko.observable("");
	self.galimit = ko.observable("");

	self.name = ko.observable("");
	self.email = ko.observable("");
	self.guestaccountid = ko.observable("");
	self.guestaccountlocalid = ko.observable("");
	self.localtypeid = ko.observable("");
	self.accountnumber = ko.observable("");
	self.accountname = ko.observable("");

	self.discountid = ko.observable("");

	self.istaxexempt = ko.observable("");
	self.makeordertaxexempt = ko.observable("");
	self.taxamount = ko.observable("0");
	self.taxamount2 = ko.observable("0");
	self.taxamount3 = ko.observable("0");
	self.taxamount4 = ko.observable("0");

	self.isintenderstack = ko.observable(false);
	self.nexttenderinstack = ko.observable("");
	self.stackrequiredtender = ko.observable(false);

	self.promptreasoncode = ko.observable(false);
	self.promptreasoncodecount = ko.observable(false);

	self.rc = ko.observable("");
	self.guestqty = ko.observable("");
	self.rcid = ko.observable("");
	self.exclusive = ko.observable(false);
};

var incliningbalanceModel = function () {
	var self = this;

	ko.utils.extend(self, new baseGenericModel());

	self.dailybalance = ko.observable("");
	self.gadailylimit = ko.observable("");
	self.gatransactioncount = ko.observable("");
	self.gatransactionlimit = ko.observable("");

};
var decliningbalanceModel = function () {
	var self = this;

	ko.utils.extend(self, new baseGenericModel());

	self.dailylimit = ko.observable("");
};
var voucherModel = function () {
	var self = this;

	ko.utils.extend(self, new baseGenericModel());

	self.voucherid = ko.observable("");
	self.rcid = ko.observable("");
	self.typename = ko.observable("");
	self.accountnumberdisplay = ko.observable("");

};
var openbalanceModel = function () {
	var self = this;

	ko.utils.extend(self, new baseGenericModel());

	self.dailylimit = ko.observable("");

};


var barcodeModel = function () {
	var self = this;
	self.barcodeNumber = ko.observable("");
	self.genericTender = ko.observable("");
};

// factory method to create classes
var tenderFactory = function () {
	var self = this;

	self.createTender = function (tenderType, stackedTender) {
		var tender = null;

		switch (tenderType) {
			case "counter":
				tender = new countTender();
				break;
			case "credit":
				tender = new creditTender();
				break;
			case "loyalty":
				tender = new loyaltyTender();
				break;
			case "loyalty2":
				tender = new loyalty2Tender();
				break;
			case "employee":
				tender = new employeeTender();
				break;
			case "discount":
				tender = new discountTender();
				break;
			case "paypal":
				tender = new paypalTender();
				break;
			case "incliningbalance":
				tender = new incliningbalanceTender();
				break;
			case "decliningbalance":
				tender = new decliningbalanceTender();
				break;
			case "open":
				tender = new openbalanceTender();
				break;
			case "barcode":
				tender = new barcodeTender();
				break;
			case "offer":
				tender = new offerTender();
				break;
			case "voucher":
				tender = new voucherTender();
				break;
		}

		if (tender !== null && (stackedTender === undefined || stackedTender === false)) {
			tender.init();
		}

		return tender;
	};

	self.splitTenderSupports = function (tenderType) {
		return (tenderType !== "counter");
	};
};

_iorderfast.tenderFactory = new tenderFactory();

// tender behaviors
var tenderBehaviors = function () {
	var self = this;

	self.getBehaviorName = function (tenderType) {
		var behavior = "";

		for (var i = 0; (i < _iorderfast.assets.theme.system.TENDER.length) && (behavior.length === 0); i++) {
			if (_iorderfast.assets.theme.system.TENDER[i].type === tenderType) {
				behavior = _iorderfast.assets.theme.system.TENDER[i].behavior;
			}
		}

		return behavior;
	};

	self.getBehaviorState = function (tenderType) {
		var state = "";

		for (var i = 0; (i < _iorderfast.assets.theme.system.TENDER.length) && (state.length === 0); i++) {
			if (_iorderfast.assets.theme.system.TENDER[i].type === tenderType) {
				state = _iorderfast.assets.theme.system.TENDER[i].behaviorstate;
			}
		}

		return state;
	};

	self.isAvailable = function (tenderType) {
		var available = true; // tender behaviors are optional so assume the tender is available unless behavior makes it unavailable
		var behavior = self.getBehaviorName(tenderType);

		if (behavior.length > 0) {
			if (self.behaviors.hasOwnProperty(behavior) &&
				self.behaviors[behavior].hasOwnProperty("isAvailable")) {
				available = self.behaviors[behavior].isAvailable(data);
			}
		}

		return available;
	};

	self.processPreAuth = function (tender, result, callback) {
		var behavior = self.getBehaviorName(tender.tenderType);

		if (result.BARCODEINQUIRY && result.BARCODEINQUIRY.usagetype !== "") {
			tender.tenderType = result.BARCODEINQUIRY.usagetype.toLowerCase();
		}
		if (tender.tenderType === 'open' || tender.tenderType === 'incliningbalance' || tender.tenderType === 'decliningbalance' || tender.tenderType === 'voucher') {
			behavior = "GuestAccount";
		}

		if (behavior.length > 0) {
			if (self.behaviors.hasOwnProperty(behavior) &&
				self.behaviors[behavior].hasOwnProperty("processPreAuth")) {
				self.behaviors[behavior].processPreAuth(tender, result, callback);
			}
			else if (callback !== undefined) {
				callback();
			}
		}
		else {
			if (callback !== undefined) {
				callback();
			}
		}
	};

	self.preProcessPayment = function (tender, callback) {
		var behavior = self.getBehaviorName(tender.tenderType);

		if (behavior.length > 0) {
			if (self.behaviors.hasOwnProperty(behavior) &&
				self.behaviors[behavior].hasOwnProperty("preProcessPayment")) {
				self.behaviors[behavior].preProcessPayment(tender, callback);
			}
			else if (callback !== undefined) {
				callback();
			}
		}
		else {
			if (callback !== undefined) {
				callback();
			}
		}
	};

	self.setTenderValues = function (tender) {
		var tenderType = tender.tenderType;
		var behavior = self.getBehaviorName(tenderType);

		if (behavior.length > 0) {
			if (self.behaviors.hasOwnProperty(behavior) &&
				self.behaviors[behavior].hasOwnProperty("setTenderValues")) {
				self.behaviors[behavior].setTenderValues(tender);
			}
		}
	};

	self.behaviors = {
		GuestAccount: {
			processPreAuth: function (tender, result, callback) {
				console.log("Guest Account Behavior");
				if (result.success.toLowerCase() === "true") {
					var r = result.DECINCINQUIRY;
					if (result.VOUCHERINQUIRY) {
						r = result.VOUCHERINQUIRY;
					}
					if (result.BARCODEINQUIRY) {
						r = result.BARCODEINQUIRY;
					}


					// add applicable discounts
					if (r.hasOwnProperty("TENDER")) {
						for (var i = 0; i < r.TENDER.length; i++) {
							if (r.TENDER[i].hasOwnProperty("DISCOUNT")) {

								var totalDiscountTax = Number(r.TENDER[i].DISCOUNT.taxamount);
								var totalDiscountTax2 = Number(r.TENDER[i].DISCOUNT.taxamount2);
								var totalDiscountTax3 = Number(r.TENDER[i].DISCOUNT.taxamount3);
								var totalDiscountTax4 = Number(r.TENDER[i].DISCOUNT.taxamount4);
								var isTaxExempt = r.TENDER[i].DISCOUNT.istaxexempt === "true";
								var makeOrderTaxExempt = r.makeordertaxexempt === "true" || r.TENDER[i].DISCOUNT.makeordertaxexempt === "true";
								var discount = _iorderfast.tenderFactory.createTender("discount");
								discount.id = r.TENDER[i].tenderid;
								discount.isTaxExempt = r.TENDER[i].DISCOUNT.istaxexempt;
								discount.model.istaxexempt(r.TENDER[i].DISCOUNT.istaxexempt);
								discount.makeOrderTaxExempt = r.TENDER[i].DISCOUNT.makeordertaxexempt;
								discount.model.makeordertaxexempt(r.TENDER[i].DISCOUNT.makeordertaxexempt);
								discount.model.taxamount(r.TENDER[i].DISCOUNT.taxamount);
								discount.model.taxamount2(r.TENDER[i].DISCOUNT.taxamount2);
								discount.model.taxamount3(r.TENDER[i].DISCOUNT.taxamount3);
								discount.model.taxamount4(r.TENDER[i].DISCOUNT.taxamount4);
								discount.model.amount(r.TENDER[i].DISCOUNT.totalamount);
								discount.model.value(r.TENDER[i].DISCOUNT.value);
								discount.model.type(r.TENDER[i].DISCOUNT.type);
								discount.model.name(r.TENDER[i].DISCOUNT.name);
								if (r.TENDER[i].DISCOUNT.hasOwnProperty("RECEIPTTEXT")) {
									discount.model.receiptText(r.TENDER[i].DISCOUNT.RECEIPTTEXT.text);
									discount.model.receiptTextLanguage(r.TENDER[i].DISCOUNT.RECEIPTTEXT.languageid);
								}
								discount.relatedTenderId = tender.id;
								_iorderfast.checkoutTender.tenderStack.push(discount);

								_iorderfast.checkoutTender.tenderReceipt.push({
									"name": _iorderfast.assets.theme.getTextAttribute("PAYMENTWEB", discount.tenderType + "text", discount.model.name()),
									"value": currency.formatAsDollars(r.TENDER[i].DISCOUNT.value, true),
									"gadiscount": "false"
								});

								_iorderfast.checkoutTender.correctDisplayAmountsForTaxExempts(totalDiscountTax, totalDiscountTax2, totalDiscountTax3, totalDiscountTax4, true, false, makeOrderTaxExempt);
							}
						}
					}
				}
				if (callback !== undefined) {
					callback();
				}
			}
		},
		FreedomPay: {
			isAvailable: function (data) {
				// The FreedomPay tender is only available if the payment method has already associates to the customer profile
				var available = false;
				for (var i = 0; i < _iorderfast.customer.paymentMethod().length; i++) {
					if (_iorderfast.customer.paymentMethod()[i].friendlyname === "FreedomPay_GuestExpress") {
						available = true;
					}
				}

				return available;
			},
			setTenderValues: function (tender) {
				for (var i = 0; i < _iorderfast.customer.paymentMethod().length; i++) {
					if (_iorderfast.customer.paymentMethod()[i].friendlyname === "FreedomPay_GuestExpress") {
						tender.paymentMethodId = _iorderfast.customer.paymentMethod()[i].id;
						tender.model.saveTender(true);
					}
				}
			},
			processPreAuth: function (tender, result, callback) {
				// apply the amount of the order to tender because processing FreedomPay online does not support partial payment                
				if (result.success.toLowerCase() === "true") {
					tender.model.amount(Number(result.amountapplied));

					// The Loyalty tender setting may be set to isFinal is false because the FreedomPay tags at the location can support partial payments
					// unless the tender is setup for pre-auth and pay
					if (!_iorderfast.assets.theme.isPreAuthAndPay(tender.tenderType)) {
						tender.isFinal = true;
					}

					// add applicable discounts
					if (result.hasOwnProperty("TENDER")) {
						for (var i = 0; i < result.TENDER.length; i++) {
							if (result.TENDER[i].hasOwnProperty("DISCOUNT")) {
								var totalDiscountTax = totalDiscountTax + Number(r.TENDER[i].DISCOUNT.taxamount);
								var totalDiscountTax2 = totalDiscountTax2 + Number(r.TENDER[i].DISCOUNT.taxamount2);
								var totalDiscountTax3 = totalDiscountTax3 + Number(r.TENDER[i].DISCOUNT.taxamount3);
								var totalDiscountTax4 = totalDiscountTax4 + Number(r.TENDER[i].DISCOUNT.taxamount4);
								var isTaxExempt = r.TENDER[i].DISCOUNT.istaxexempt === "true";
								var makeOrderTaxExempt = r.makeordertaxexempt === "true" || r.TENDER[i].DISCOUNT.makeordertaxexempt === "true";
								var discount = _iorderfast.tenderFactory.createTender("discount");
								discount.id = result.TENDER[i].tenderid;
								discount.isTaxExempt = r.TENDER[i].DISCOUNT.istaxexempt;
								discount.model.istaxexempt(r.TENDER[i].DISCOUNT.istaxexempt);
								discount.makeOrderTaxExempt = r.TENDER[i].DISCOUNT.makeordertaxexempt;
								discount.model.makeordertaxexempt(r.TENDER[i].DISCOUNT.makeordertaxexempt);
								discount.model.taxamount(r.TENDER[i].DISCOUNT.taxamount);
								discount.model.taxamount2(r.TENDER[i].DISCOUNT.taxamount2);
								discount.model.taxamount3(r.TENDER[i].DISCOUNT.taxamount3);
								discount.model.taxamount4(r.TENDER[i].DISCOUNT.taxamount4);
								discount.model.amount(r.TENDER[i].DISCOUNT.totalamount);
								discount.model.value(result.TENDER[i].DISCOUNT.value);
								discount.model.type(result.TENDER[i].DISCOUNT.type);
								discount.model.name(result.TENDER[i].DISCOUNT.name);
								if (result.TENDER[i].DISCOUNT.hasOwnProperty("RECEIPTTEXT")) {
									discount.model.receiptText(result.TENDER[i].DISCOUNT.RECEIPTTEXT.text);
									discount.model.receiptTextLanguage(result.TENDER[i].DISCOUNT.RECEIPTTEXT.languageid);
								}
								discount.relatedTenderId = tender.id;
								_iorderfast.checkoutTender.tenderStack.push(discount);

								_iorderfast.checkoutTender.correctDisplayAmountsForTaxExempts(totalDiscountTax, totalDiscountTax2, totalDiscountTax3, totalDiscountTax4, true, false, makeOrderTaxExempt);
							}
						}
					}
				}
				if (callback !== undefined) {
					callback();
				}
			},
		},
		NuSkin: {
			processPreAuth: function (tender, result, callback) {
				// apply a discount to the order when the preauth is successful
				if (result.success.toLowerCase() === "true") {
					// call calculate total to apply the discount
					_iorderfast.ordering.calculateTotal(function () {
						var amountDue = _iorderfast.ordering.totals.amountdue().replace(/\$|\s/g, "");
						tender.model.amount(Number(amountDue));
						tender.isFinal = true; // partial employee deductions are not supported.

						if (callback !== undefined) {
							callback();
						}
					});
				}
				else {
					if (callback !== undefined) {
						callback();
					}
				}
			},
			preProcessPayment: function (tender, callback) {
				if ((tender.model.employeeNumber !== undefined) &&
					(tender.model.employeeNumber().length > 0)) {
					var empTender = new employeeTender();
					empTender.init();
					empTender.model.employeeNumber(tender.model.employeeNumber());
					empTender.model.userData(tender.model.userData());

					// display popup while validating the employee tender
					var processingProp = $.extend(true, {}, _iorderfast.assets.popupManager.processingPopup);
					processingProp.message = empTender.preAuthMessage();
					var processingPopup = _iorderfast.assets.popupManager.showPopup(processingProp);

					_iorderfast.command.send(new employeeInquiryCmd(empTender), function (data) {
						processingPopup.on("hidden.bs.modal", function (e) {
							var result = JSON.parse(data);

							if (result.success.toLowerCase() === "true") {
								// call calculate total to apply the discount
								_iorderfast.ordering.calculateTotal(function () {
									if (callback !== undefined) {
										callback();
									}
								});
							}
							else {
								// employee validation failed; display error message
								var errorProp = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
								errorProp.message = empTender.preAuthError();
								_iorderfast.assets.popupManager.showPopup(errorProp);
							}
						});
						processingPopup.modal("hide");
					});
				}
				else {
					if (callback !== undefined) {
						callback();
					}
				}
			}
		}
	};
};

_iorderfast.tenderBehaviors = new tenderBehaviors();

_iorderfast.settings = {
	paypal: {}
};

function checkForInquiry(selectedName) {
	if (selectedName === "") {
		return;
	}
	var ibDiscountApplied = _iorderfast.checkoutTender.gaDiscountAlreadyApplied("incliningbalance");
	var dbDiscountApplied = _iorderfast.checkoutTender.gaDiscountAlreadyApplied("decliningbalance");
	if (ibDiscountApplied || dbDiscountApplied) {
		_iorderfast.checkoutTender.applyPayment(false);
	}
	var dt;
	if ((selectedName == "decliningbalance" && !dbDiscountApplied) || (selectedName == "incliningbalance" && !ibDiscountApplied) || (selectedName == "open" && !ibDiscountApplied)) {
		if (selectedName == "decliningbalance") {
			dt = new decliningbalanceTender();
		}
		else if (selectedName == "incliningbalance") {
			dt = new incliningbalanceTender();
		}
		else {
			dt = new openbalanceTender();
		}
	}
	else if (selectedName == "decliningbalance" || selectedName == "incliningbalance" || selectedName == "open") {
		dt = new discountTender();
	}
	if (dt !== undefined) {
		dt.init();
		_iorderfast.command.send(new genericInquiryCmd(dt), function (data) {
			var result = JSON.parse(data);
			var discountAmount = 0;
			if (result.success === "true") {
				if (result.GENERICINQUIRY.discountapplied == "true") {
					var originalTender = _iorderfast.checkoutTender.currentTender;
					discountAmount = result.GENERICINQUIRY.totaldiscountamount;
					var discount = new discountTender();
					discount.init();
					discount.id = result.GENERICINQUIRY.tenderid;
					discount.type = result.GENERICINQUIRY.discountapplicationtype;
					discount.model.amount(Number(discountAmount));
					discount.model.type(result.GENERICINQUIRY.discountapplicationtype);
					discount.model.value(result.GENERICINQUIRY.discountapplicationvalue);
					discount.model.id(result.GENERICINQUIRY.discountid);
					discount.model.name(result.GENERICINQUIRY.discountname);
					discount.model.istaxexempt(result.GENERICINQUIRY.istaxexempt);
					discount.model.makeordertaxexempt(result.GENERICINQUIRY.makeordertaxexempt);
					discount.model.receiptText(result.GENERICINQUIRY.receipttext);
					discount.model.receiptTextLanguage(result.GENERICINQUIRY.receipttextlanguage);
					originalTender.model.amount(result.GENERICINQUIRY.usagebalance);

					if (result.GENERICINQUIRY.gatype == "DECLININGBALANCE") {
						$("#tenderType").val("decliningbalance");
						discount.model.associatedGuestAccount("decliningbalance");
					}
					else if (result.GENERICINQUIRY.gatype == "INCLININGBALANCE") {
						$("#tenderType").val("incliningbalance");
						discount.model.associatedGuestAccount("incliningbalance");
					}
					else {
						$("#tenderType").val("open");
						discount.model.associatedGuestAccount("open");
					}
					_iorderfast.checkoutTender.currentTender = discount;

					_iorderfast.checkoutTender.applyPayment(true);

					_iorderfast.checkoutTender.currentTender = originalTender;
					_iorderfast.checkoutTender.currentTender.model.galimit(Number(result.GENERICINQUIRY.galimit));
				}

				var salestax = Number(result.GENERICINQUIRY.salestax);
				var salestax2 = Number(result.GENERICINQUIRY.salestax2);
				var salestax3 = Number(result.GENERICINQUIRY.salestax3);
				var salestax4 = Number(result.GENERICINQUIRY.salestax4);
				_iorderfast.ordering.totals.salestax(currency.formatAsDollars(salestax, true));
				_iorderfast.ordering.totals.salestax2(currency.formatAsDollars(salestax2, true));
				_iorderfast.ordering.totals.salestax3(currency.formatAsDollars(salestax3, true));
				_iorderfast.ordering.totals.salestax4(currency.formatAsDollars(salestax4, true));
				var subtotal = parseFloat(_iorderfast.ordering.totals.subtotal().replace("$", ""));

				var disct = Number(discountAmount);

				_iorderfast.ordering.totals.amountdue(currency.formatAsDollars(subtotal + salestax + salestax2 + salestax3 + salestax4, true));
				_iorderfast.checkoutTender.balancedue(currency.formatAsDollars(subtotal + salestax + salestax2 + salestax3 + salestax4 - disct, true));
			}
		});

		if (selectedName !== "" && (selectedName != "decliningbalance" && dbDiscountApplied) && (selectedName != "incliningbalance" && ibDiscountApplied) && (selectedName != "open" && ibDiscountApplied)) {
			_iorderfast.checkoutTender.applyPayment(false);
		}
	}
}




function MakeCurrentTenderFromStack(stackTender, usageType, data) {
	var tenderModel = MakeCurrentTenderModel(usageType);
	if (tenderModel !== null) {
		stackTender.model = tenderModel;
		stackTender.isTaxExempt = _iorderfast.assets.theme.isTenderTaxExempt(usageType);
		stackTender.makeOrderTaxExempt = _iorderfast.assets.theme.makeOrderTaxExempt(usageType);
		stackTender.preAuthRequired = true;
		stackTender.HouseAccount = data;
		stackTender.BuildModel();
		stackTender.SetIsTaxExempt();
		return stackTender;
	}
	return null;
}

function MakeCurrentTenderModel(usageType) {
	switch (usageType) {
		case "incliningbalance":
			return new incliningbalanceModel();
		case "decliningbalance":
			return new decliningbalanceModel();
		case "open":
			return new openbalanceModel();
		case "voucher":
			return new voucherModel();
	}
	return null;
}

function UpdateCurrentTenderTaxes(stackTender, tax1, tax2, tax3, tax4) {
	stackTender.model.taxamount(Number(tax1));
	stackTender.model.taxamount2(Number(tax2));
	stackTender.model.taxamount3(Number(tax3));
	stackTender.model.taxamount4(Number(tax4));

	CorrectMobileReceipt(stackTender);
}

function CorrectMobileReceipt(stackTender) {
	_iorderfast.checkoutTender.correctDisplayAmountsForTaxExempts(
		stackTender.model.taxamount(),
		stackTender.model.taxamount2(),
		stackTender.model.taxamount3(),
		stackTender.model.taxamount4(),
		false,
		true
	);
}

function BuildCurrentTender(data) {
	if (data.LOCALACCOUNT !== undefined) {
		var usageType = data.LOCALACCOUNT.usagetype;
		_iorderfast.checkoutTender.currentTenderType(usageType);
		_iorderfast.checkoutTender.currentTender = MakeCurrentTenderFromStack(
			_iorderfast.tenderFactory.createTender(usageType, true),
			usageType,
			data.LOCALACCOUNT);
	}
}

function RemoveTenderFromReceipt(tenderid) {
	for (var i = (_iorderfast.checkoutTender.tenderReceipt().length - 1); i >= 0; i--) {
		if (_iorderfast.checkoutTender.tenderReceipt()[i].tenderId === tenderid) {
			_iorderfast.checkoutTender.tenderReceipt.remove(_iorderfast.checkoutTender.tenderReceipt()[i]);
		}
	}
}

function IsStackTender() {
	return _iorderfast.checkoutTender.currentTender &&
		(_iorderfast.checkoutTender.currentTender.model.hasOwnProperty("isintenderstack") &&
			_iorderfast.checkoutTender.currentTender.model.isintenderstack() === "true");
}

function IsLastTenderInStack(lastTenderValue) {
	return _iorderfast.checkoutTender.currentTender &&
		(_iorderfast.checkoutTender.currentTender.model.hasOwnProperty("isintenderstack") &&
			_iorderfast.checkoutTender.currentTender.model.isintenderstack() === "true" &&
			lastTenderValue !== undefined && lastTenderValue === true);
}
/*
 * used to display an alternate timeslot selection; at the end of ordering if timeslot got filled.
 */

var alternateTimeSlot = function () {
    var self = this;
    var atsPopup = null;

    self.showPopup = function () {
        self.atsPopup = $.extend(true, {}, _iorderfast.assets.popupManager.alternateTimeSlotSelect);
        self.atsPopup.altTimes = _iorderfast.checkoutService.alternateFulfillmentTimes;
        self.atsPopup.orderType = _iorderfast.checkoutService.serviceType();
        self.atsPopup.fulfillmentDate = _iorderfast.checkoutService.fulfillmentDate();
        _iorderfast.assets.popupManager.showPopup(self.atsPopup);
    };

    self.altTimeSlotSelected = function (altTimeSlot, altTimeButton) {

        $("#ordertime-alternate-select-continue").removeClass("disabled");
        self.atsPopup.selectedTimeSlot = altTimeSlot;

        $(".selectAltTimeBtn").removeClass("selected");
        $("#" + altTimeButton).addClass("selected");
        
    };

    self.altTimeSlotContinue = function () {
        _iorderfast.checkoutService.fulfillmentTime = ko.observable(self.atsPopup.selectedTimeSlot);
        if (_nex.context === 'mobileApp') {
            _iorderfast.mobileAppFulfillmentTime = self.atsPopup.selectedTimeSlot;
        }
        _iorderfast.assets.popupManager.hideAllPopups();
        _iorderfast.checkoutTender.reSubmit();
    };


};

_iorderfast.alternateTimeSlot = new alternateTimeSlot();