function setting(index, parent) {
    var self = this;

    //self.myParent = ko.observable(parent);
    self.type = ko.observable();
    self.typeDisplay = ko.computed(function () {
        if (self.type() != undefined) {
            return self.type().name();
        } else {
            return '';
        }
    });
    self.index = ko.observable(index);
    self.locationType = ko.observable();
    self.id = ko.observable(generateNewID());
    self.points = ko.observable();
    self.dollars = ko.observable();
    self.minRedeemDollars = ko.observable();
    self.pointsMultiplier = ko.observable();
    self.selectableLocations = ko.observableArray([]);
    self.locationsIncludedExcluded = ko.observableArray([]);
    self.redeemPoints = ko.observable();
    self.title = ko.observable();
    self.locations = ko.observableArray([]);
    self.beginHour = ko.observable();
    self.endHour = ko.observable();
    self.multiPurchaseQuantity = ko.observable();
    self.multiPurchaseStartDate = ko.observable();
    self.startDate = ko.observable();
    self.excludeFromPoints = ko.observable();

    self.settingTypes = ko.observableArray([]);
    self.locationTypes = ko.observableArray([]);

    self.showID = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() !== "1" && self.type().val() !== "3"
        }

        return false;
    });

    self.showHourData = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "2"
        }

        return false;
    });

    self.showMultiplier = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "2"
        }

        return false;
    });

    self.showMinRedeemDollars = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "3" || self.type().val() === "8"
        }

        return false;
    });

    self.showRedeemPoints = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "6"
        }

        return false;
    });

    self.showPoints = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "1" || self.type().val() === "3" || self.type().val() === "4" || self.type().val() === "7" || self.type().val() === "8"
        }

        return false;
    });

    self.showDollars = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "1" || self.type().val() === "3" || self.type().val() === "7" || self.type().val() === "8"
        }

        return false;
    });

    self.showMultiPurchaseQuantity = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "5"
        }

        return false;
    });

    self.showMultiPurchaseStartDate = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "5"
        }

        return false;
    });

    self.showExcludeFromPoints = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "5"
        }

        return false;
    });

    self.idEnabled = ko.computed(function () {
        if (self.type() != null) {
            return self.type().val() === "2" || self.type().val() === "4" || self.type().val() === "5" || self.type().val() === "6" || self.type().val() === "7" || self.type().val() === "8"
        }

        return false;
    });

    self.includeExcludeDisplay = ko.computed(function () {
        if (self.type() != null && self.locationType() != null && self.locationType().val() !== "1") {
            var result = '';
            var operation = '';
            for (var x = 0; x < self.locationsIncludedExcluded().length; x++) {
                var location = self.locationsIncludedExcluded()[x];
                result += location;
                if (x < self.locationsIncludedExcluded().length - 1) {
                    result += ', ';
                }
            }

            operation = self.locationType().name();

            return operation + ': ' + result;
        }

        return '';
    });

    self.loadSettingTypes = function () {
        var hasRestrictedSetting = false;

        for (var i = 0; i < settings.settings().length; i++) {
            if (settings.settings()[i].type().val() === "8") {
                hasRestrictedSetting = true;
                break;
            }
        }

        self.settingTypes.push(new settingType("1", "Points Earned"));
        self.settingTypes.push(new settingType("2", "Points Multiplier"));
        self.settingTypes.push(new settingType("3", "Cash Redemption"));
        self.settingTypes.push(new settingType("4", "Points Per Item"));
        self.settingTypes.push(new settingType("5", "Multi-Purchase"));
        self.settingTypes.push(new settingType("6", "Item Redemption"));
        self.settingTypes.push(new settingType("7", "Points Earned By Item"));

        if (!hasRestrictedSetting) {
            self.settingTypes.push(new settingType("8", "Redeem Points By Item"));
        }
    };

    self.loadLocationTypes = function () {
        self.locationTypes.push(new settingType("1", "All(Default)"));
        self.locationTypes.push(new settingType("2", "Includes"));
        self.locationTypes.push(new settingType("3", "Excludes"));
    };

    self.loadLocations = function () {
        for (var i = 0; i < settings.locations().length; i++) {
            self.selectableLocations.push(settings.locations()[i]);
        }
    };

    self.showLocationTypes = ko.computed(function () {
        return true;
    });

    self.showLocations = ko.computed(function () {
        if (self.type() != null && self.locationType() != null) {
            return self.locationType().val() !== "1";
        }

        return false;
    });

    function generateNewID() {
        var text = "";
        var possible = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        for (var i = 0; i < 6; i++) {
            text += possible.charAt(Math.floor(Math.random() * possible.length));
        }
        return text;
    };

    self.loadSettingTypes();
    self.loadLocationTypes();
    self.loadLocations();
}

function settingsViewModel() {
    var self = this;

    self.settings = ko.observableArray([]);
    self.locations = ko.observableArray([]);
    self.selectedSetting = ko.observable();
    self.selectSetting = function (setting) {
        self.selectedSetting(setting);
    };

    self.loadSettings = function (data) {
        var settings = JSON.parse(data);
        if (!Array.isArray(settings.SETTINGS.SETTING)) {
            settings.SETTINGS = [settings.SETTINGS.SETTING];
        } else {
            settings.SETTINGS = settings.SETTINGS.SETTING;
        }

        for (var i = 0; i < settings.SETTINGS.length; i++) {
            var newSetting = new setting(i, self);
            var savedSetting = settings.SETTINGS[i];
            newSetting.title(savedSetting.title);
            newSetting.id(savedSetting.id);
            switch (savedSetting.type) {
                case "1": //Points Earned
                    newSetting.type(newSetting.settingTypes()[0]);
                    newSetting.points(savedSetting.points);
                    newSetting.dollars(savedSetting.dollars);


                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }

                    break;
                case "2": //Points Multiplier
                    newSetting.type(newSetting.settingTypes()[1]);
                    newSetting.pointsMultiplier(savedSetting["points-multiplier"]);
                    newSetting.beginHour(savedSetting["begin-hour"]);
                    newSetting.endHour(savedSetting["end-hour"]);
                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }

                    break;
                case "3": //Cash Redemption
                    newSetting.type(newSetting.settingTypes()[2]);
                    newSetting.points(savedSetting.points);
                    newSetting.dollars(savedSetting.dollars);
                    newSetting.minRedeemDollars(savedSetting.minRedeemDollars)
                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }
                    break;
                case "4": //Points per Item
                    newSetting.type(newSetting.settingTypes()[3]);
                    newSetting.points(savedSetting.points);
                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }
                    break;
                case "5": //Multi-Purchase Item
                    newSetting.type(newSetting.settingTypes()[4]);
                    newSetting.multiPurchaseQuantity(savedSetting['multi-purchase-quantity']);
                    var exclude = savedSetting['exclude-from-points'] === "true" ? 1 : 0;
                    newSetting.excludeFromPoints(exclude);
                    newSetting.multiPurchaseStartDate(savedSetting['multi-purchase-start-date']);
                    newSetting.startDate(savedSetting.startDate);
                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }
                    break;
                case "6":
                    newSetting.type(newSetting.settingTypes()[5]);
                    newSetting.redeemPoints(savedSetting["redeem-points"]);
                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }
                    break;
                case "7":
                    newSetting.type(newSetting.settingTypes()[6]);
                    newSetting.points(savedSetting.points);
                    newSetting.dollars(savedSetting.dollars);
                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }
                    break;
                case "8":
                    newSetting.type(newSetting.settingTypes()[7]);
                    newSetting.points(savedSetting.points);
                    newSetting.dollars(savedSetting.dollars);
                    newSetting.minRedeemDollars(savedSetting.minRedeemDollars)
                    switch (savedSetting['location-type']) {
                        case "1":
                            newSetting.locationType(newSetting.locationTypes()[0]);
                            break;
                        case "2":
                            newSetting.locationType(newSetting.locationTypes()[1]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                        case "3":
                            newSetting.locationType(newSetting.locationTypes()[2]);
                            if (!Array.isArray(savedSetting.LOCATION)) {
                                savedSetting.LOCATION = [savedSetting.LOCATION];
                            }

                            for (var x = 0; x < savedSetting.LOCATION.length; x++) {
                                newSetting.locationsIncludedExcluded.push(savedSetting.LOCATION[x].id);
                            }
                            break;
                    }
                    break;

            }

            self.settings.push(newSetting);
        }
    };

    self.loadLocations = function (data) {
        var locations = JSON.parse(data);
        for (var i = 0; i < locations.length; i++) {
            self.locations.push(locations[i]);
        }
    }

    self.addSetting = function () {
        var newSetting = new setting(self.settings().length, self);
        self.settings.push(newSetting);
        self.selectSetting(newSetting);
    };

    self.deleteSetting = function (setting) {
        self.settings.remove(setting);
        self.selectedSetting(null);
    };

    self.settingsJson = ko.computed(function () {
        return ko.toJSON(self.settings());
    });
}

function settingType(val, name) {
    var self = this;

    self.val = ko.observable(val);
    self.name = ko.observable(name);
}

function locationType(val, name) {
    var self = this;

    self.val = ko.observable(val);
    self.name = ko.observable(name);
}

var settings = new settingsViewModel();
settings.loadLocations($("input[class='hdnExxonLocations']").val());
settings.loadSettings($("input[class='hdnExxon']").val());

ko.applyBindings(settings);