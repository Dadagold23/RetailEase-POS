function ReportExclusionModel() {
    var self = this;
    self.errorMessage = ko.observable("");
}

function RevenueCenterModel() {
    var self = this;
    self.errorMessage = ko.observable("");
    self.companyId = ko.observable("");
    self.startDate = ko.observable("");
    self.endDate = ko.observable("");
    self.invalidDateMessage = ko.observable("");
    self.reason = ko.observable("");
    self.locations = ko.observableArray([]);
    self.saveEnabled = ko.observable(false);

    self.companyChanged = function () {

        _softwareUpdates.get('deployment/exclusions/locationlist/' + self.companyId(), function (success, data) {
            if (success) {
                self.locations(data);
            } else {
                // display error
            }
        });
    };
}

function ReportExclusion() {

    var self = this;

    self.revenueCentersSaved = false;
    self.reportExclusionModel = new ReportExclusionModel();
    self.revenueCenterModel = new RevenueCenterModel();
    self.form = {};

    self.init = function () {

        self.unbind('report-exclusion-container');
        self.bind('report-exclusion-container', self.reportExclusionModel);

        self.unbind('exclude-revenue-centers-container');
        self.bind('exclude-revenue-centers-container', self.revenueCenterModel);

        $('#txtSearch').keyup(self.search);
        $('#removeAll').change(self.toggleRemoveAll);
        $('#excludeAll').change(self.toggleExcludeAll);
        $('#btnUpdate').attr("disabled", true);
    };

    self.bind = function (target, model) {
        ko.applyBindings(model, document.getElementById(target));
    };

    self.unbind = function (target) {
        try {
            ko.unapplyBindings($("#" + target), true);
        }
        catch (e) { }
    };

    self.toggleRemoveAll = function () {
        var exclusionGrid = $('#grdExclusions');
        if (this.checked) {
            exclusionGrid.find("input[type='checkbox']").prop("checked", true);            
        } else {
            exclusionGrid.find("input[type='checkbox']").prop("checked", false);
        }

        self.refreshUpdateButton();
    };

    self.removeChecked = function () {

        if (!this.checked && $("#removeAll").prop("checked")) {
            $("#removeAll").prop("checked", false);
        }
        
        self.refreshUpdateButton();
    };

    self.refreshUpdateButton = function () {
        // determine if any checkboxes are checked
        var exclusionGrid = $('#grdExclusions');
        var enabledCount = 0;
        exclusionGrid.find("input[type='checkbox']").each(function () {
            if (this.checked) {
                enabledCount++;
            }
        });

        if (enabledCount === 0) {
            $('#btnUpdate').attr("disabled", true);
        } else {
            $('#btnUpdate').removeAttr("disabled");

            // determine if all checkboxes are checked
            var removeCheckboxes = exclusionGrid.find("input[type='checkbox']");
            if (enabledCount === removeCheckboxes.length) {
                $("#removeAll").prop("checked", true);
            }
        }
    };

    self.search = function () {
        var searchValue = $(this).val(); // 'this' is the control that changed
        var exclusionGrid = $('#grdExclusions');
        if (exclusionGrid.length > 0) {
            if (searchValue.length > 0) {
                exclusionGrid.find("tr").hide(); // hide all
                exclusionGrid.find("tr[data-search*='" + searchValue.toLowerCase() + "']").show();
            } else {
                exclusionGrid.find("tr").show(); // show all
            }
        }
    };

    self.updateLocations = function () {

        var exclusionGrid = $('#grdExclusions');
        var locations = [];
        exclusionGrid.find("input[type='checkbox']").each(function () {
            if (this.checked) {
                locations.push(this.id.replace("remove-", ""));
            }
        });

        var locationUpdate = {            
            Locations: locations
        };

        console.log(locationUpdate);

        _softwareUpdates.save('deployment/removeexclusions', locationUpdate, '', function (success, resp) {
            if (success) {
                if (resp.ErrorMessage.length === 0) {
                    self.refreshContent();
                } else {
                    self.reportExclusionModel.errorMessage(resp.ErrorMessage);
                }                
            }
        });
    };

    self.refreshContent = function () {
        var productId = _softwareUpdates.deployment.selectedProductId();
        _softwareUpdates.deployment.getExclusionCount(productId);
        // reload page
        _softwareUpdates.loadContent('deployment/exclusions/' + productId, '#deployment-container', undefined, function () {
        });
    };

    /* revenue center popup */
    self.showAddRevenueCenters = function () {

        $('#popupRevenueCenters').off('hidden.bs.modal');
        $('#popupRevenueCenters').on('hidden.bs.modal', function () {
            if (self.revenueCentersSaved) {
                self.refreshContent();
            }
        });

        self.revenueCentersSaved = false;
        $("#ddCustomer").val("-1");
        self.revenueCenterModel.companyId("");
        self.revenueCenterModel.startDate("");
        self.revenueCenterModel.endDate("");
        self.revenueCenterModel.reason("");
        self.revenueCenterModel.locations([]);
        self.refreshSaveButton();
        $('#excludeAll').prop("checked", false);

        $('#popupRevenueCenters').modal('show');
    };

    self.refreshSaveButton = function () {
        // determine if any checkboxes are checked
        var locationGrid = $('#grdLocations');
        var enabledCount = 0;
        locationGrid.find("input[type='checkbox']").each(function () {
            if (this.checked) {
                enabledCount++;
            }
        });

        if (enabledCount === 0) {
            $('#btnSave').attr("disabled", true);
        } else {
            $('#btnSave').removeAttr("disabled");

            // determine if all checkboxes are checked
            var excludeCheckboxes = locationGrid.find("input[type='checkbox']");
            if (enabledCount === excludeCheckboxes.length) {
                $("#excludeAll").prop("checked", true);
            }
        }
    };

    self.toggleExcludeAll = function () {
        var locationGrid = $('#grdLocations');
        if (this.checked) {
            locationGrid.find("input[type='checkbox']").prop("checked", true);
        } else {
            locationGrid.find("input[type='checkbox']").prop("checked", false);
        }

        self.refreshSaveButton();
    };

    self.excludeChecked = function () {

        if (!this.checked && $("#excludeAll").prop("checked")) {
            $("#excludeAll").prop("checked", false);
        }

        self.refreshSaveButton();
    };

    self.cancel = function () {
        $('#popupRevenueCenters').modal('hide');
    };

    self.save = function () {

        self.form = $("#frmRevenueCenters");

        self.form.validate({
            rules: {
                "datStartDate": {
                    required: true
                },
                "datEndDate": {
                    required: true
                },
                "txtExcludeReason": {
                    required: true
                }
            },
            messages: {
                "datStartDate": "Start date is required",
                "datEndDate": "End date is required",
                "txtExcludeReason": "A reason is required"
            },
            errorElement: 'span',
            errorPlacement: function (error, element) {
                error.appendTo($("label[for='" + element.attr("name") + "']"));
            }
        });

        if (self.form.valid()) {
            if(self.revenueCenterModel.startDate() > self.revenueCenterModel.endDate()) {
                self.form.find("label[for='datStartDate']").text("End date must greater than the start date");
            } else {

                $('#btnSave').attr("disabled", true);
                var excludeLocations = {
                    startDate: self.revenueCenterModel.startDate(),
                    endDate: self.revenueCenterModel.endDate(),
                    reason: self.revenueCenterModel.reason(),
                    locationids: []
                };

                self.form.find("input[type='checkbox']").each(function () {
                    if (this.checked) {
                        var locationId = $(this).data("location-id");
                        if (locationId) {
                            excludeLocations.locationids.push(locationId);
                        }                        
                    }
                });

                _softwareUpdates.save('deployment/excludelocations', excludeLocations, '', function (success, resp) {
                    $('#btnSave').removeAttr("disabled");
                    if (success) {
                        if (resp.ErrorMessage.length === 0) {
                            self.revenueCentersSaved = true;
                            $('#popupRevenueCenters').modal('hide');
                        } else {
                            self.revenueCenterModel.errorMessage(resp.ErrorMessage);
                        }
                    } else {
                        self.revenueCenterModel.errorMessage('An error has occurred while saving the location update.');
                    }
                });
            }            
        }
    };
}

_softwareUpdates.reportExclusion = new ReportExclusion();