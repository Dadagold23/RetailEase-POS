function ThreadAssignmentModel() {
    var self = this;
    self.customerCount = ko.observable(0);
    self.locationCount = ko.observable(0);
    self.activeTab = ko.observable("customers");
    self.errorMessage = ko.observable("");
}

function CustomerThemeModel() {
    var self = this;
    self.currentThreadId = ko.observable(0);
    self.currentThreadName = ko.observable("");
    self.themes = ko.observableArray([]);
    self.errorMessage = ko.observable("");
    self.updated = false;

    self.addThread = function () {
        var selectedTheme = this;
        _softwareUpdates.threadAssignment.updateThemeAssignment(this.CustomerThemeId, true);
        return false; // prevents a postback
    };

    self.removeThread = function () {
        var selectedTheme = this;        
        _softwareUpdates.threadAssignment.updateThemeAssignment(this.CustomerThemeId, false);
        return false; // prevents a postback
    };
}

function LocationPopupModel() {
    var self = this;
    self.locationAdded = false;
    self.currentThreadId = ko.observable(0);
    self.locations = ko.observableArray([]);
    self.errorMessage = ko.observable("");
}

function ThreadAssignment() {

    var self = this;
    
    self.activeTab = 'customers'
    self.scrollPosition = 0;
    self.hiddenClass = 'su-customer-theme-btn-hidden';
    self.assignmentModel = new ThreadAssignmentModel();
    self.customerThemeModel = new CustomerThemeModel();
    self.locationPopupModel = new LocationPopupModel();
    self.locationForm = {};

    self.init = function (customerCount, locationCount) {

        self.assignmentModel.customerCount(customerCount);
        self.assignmentModel.locationCount(locationCount);
        self.assignmentModel.activeTab(self.activeTab);

        self.unbind('thread-assignment-container');
        self.bind('thread-assignment-container', self.assignmentModel);

        self.unbind('customer-theme-container');
        self.bind('customer-theme-container', self.customerThemeModel);

        self.unbind('add-location-container');
        self.bind('add-location-container', self.locationPopupModel);

        $('#grdCustomers').scrollTop(self.scrollPosition);

        $('a[data-toggle="tab"]').off('shown.bs.tab');

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            self.activeTab = 'customers';
            if (e.target.id === 'tabLocations') {
                self.activeTab = 'locations';
            }
            self.assignmentModel.activeTab(self.activeTab);
        });

        $('#' + ((self.activeTab === 'customers') ? "tabCustomers" : "tabLocations")).tab('show');

        self.locationForm = $("#frmAddLocation");
        self.locationForm.validate({
            rules: {
                ddCustomer: {
                    required: true
                },
                ddLocation: {
                    required: true
                }
            },
            messages: {
                ddCustomer: "Please select a customer",
                ddLocation: "Please select a location"
            },
            errorElement: 'span',
            errorPlacement: function (error, element) {
                error.appendTo($("label[for='" + element.attr("name") + "']"));
            }
        });

        $('#txtSearch').keyup(self.search);
        $('#txtThemeSearch').keyup(self.themeSearch);
    };

    self.search = function() {
        var searchValue = $(this).val(); // 'this' is the control that changed
        var customerGrid = $('#grdCustomers');
        if(customerGrid.length > 0)
        {            
            if (searchValue.length > 0) {
                customerGrid.find("tr").hide(); // hide all
                customerGrid.find("tr[data-search*='" + searchValue.toLowerCase() + "']").show();                
            } else {
                customerGrid.find("tr").show(); // show all
            }
        }
    };

    self.themeSearch = function () {
        var searchValue = $(this).val(); // 'this' is the control that changed
        var themeGrid = $('#grdThemes');
        if (themeGrid.length > 0) {
            if (searchValue.length > 0) {
                themeGrid.find("tr").hide(); // hide all
                themeGrid.find("tr[data-theme-search*='" + searchValue.toLowerCase() + "']").show();
            } else {
                themeGrid.find("tr").show(); // show all
            }
        }
    };

    self.bind = function (target, model) {
        ko.applyBindings(model, document.getElementById(target));
    };

    self.unbind = function (target) {
        try
        {
            ko.unapplyBindings($("#" + target), true);
        }
        catch(e) {}
    };

    self.removeTheme = function (threadId, customerId) {

        var uri = 'threadassignment/remove/customer/' + threadId + "/" + customerId;

        self.updateAssignment(customerId, uri, function () {
            var count = self.assignmentModel.customerCount();
            self.assignmentModel.customerCount(count-1);
            $('#btnRemoveTheme' + customerId).addClass(self.hiddenClass);
            $('#btnAddTheme' + customerId).removeClass(self.hiddenClass);            
            $('#txtThreadCount' + customerId).text('0');
            $('#row' + customerId).removeClass("su-thread-assignement-highlight");
        });
    };

    self.addTheme = function (threadId, customerId) {

        var uri = 'threadassignment/assign/customer/' + threadId + "/" + customerId;

        self.updateAssignment(customerId, uri, function () {
            var count = self.assignmentModel.customerCount();
            self.assignmentModel.customerCount(count+1);
            $('#btnRemoveTheme' + customerId).removeClass(self.hiddenClass);
            $('#btnAddTheme' + customerId).addClass(self.hiddenClass);
            $('#txtThreadCount' + customerId).text($('#txtThreadCount' + customerId).data("themecount"));
            $('#row' + customerId).addClass("su-thread-assignement-highlight");
        });
    };

    self.buttonsEnabled = function (customerId, enabled) {
        if (enabled) {
            $('#btnRemoveTheme' + customerId).removeAttr('disabled');
            $('#btnAddTheme' + customerId).removeAttr('disabled');
        } else {
            $('#btnRemoveTheme' + customerId).attr('disabled', 'disabled');
            $('#btnAddTheme' + customerId).attr('disabled', 'disabled');
        }
    };

    self.updateAssignment = function (customerId, uri, callback) {

        self.buttonsEnabled(customerId, false);
        _softwareUpdates.save(uri, {}, '', function (success, resp) {
            if (success) {
                if (resp.ErrorMessage.length === 0) {
                    if (callback) {
                        callback();
                    }
                    self.buttonsEnabled(customerId, true);
                } else {
                    self.model.errorMessage(resp.ErrorMessage);
                }
            } else {
                self.model.errorMessage("An unexpected error has occured.");
            }
        });
    };

    self.updateThemeAssignment = function (customerThemeId, addToThread) {
        console.log('updating ' + customerThemeId + '; add/remove: ' + (addToThread ? "add" : "remove"));
        var uri = (addToThread) ? 'threadassignment/assign/theme/' : 'threadassignment/remove/theme/';
        uri += self.customerThemeModel.currentThreadId() + '/' + customerThemeId;

        _softwareUpdates.save(uri, {}, '', function (success, resp) {
            if (success) {
                self.customerThemeModel.updated = true;
                // update the theme that was changed
                for (var i = 0; i < self.customerThemeModel.themes().length; i++) {
                    if (self.customerThemeModel.themes()[i].CustomerThemeId === customerThemeId) {
                        if (addToThread) {
                            self.customerThemeModel.themes()[i].ThreadId = self.customerThemeModel.currentThreadId();
                            self.customerThemeModel.themes()[i].ThreadName = self.customerThemeModel.currentThreadName();
                        } else {
                            self.customerThemeModel.themes()[i].ThreadId = 0;
                            self.customerThemeModel.themes()[i].ThreadName = "";
                        }

                        // remove and add the item back to the array to refresh the grid
                        var changedTheme = self.customerThemeModel.themes()[i];
                        self.customerThemeModel.themes.splice(i, 1);
                        self.customerThemeModel.themes.splice(i, 0, changedTheme);
                        break;
                    }
                }
            } else {
                self.customerThemeModel.errorMessage('An error has occurred updating the assignment of a theme');
            }
        });
    };

    self.showThemesPopup = function (threadId, threadName, customerId) {

        $('#txtThemeSearch').val("");

        self.customerThemeModel.updated = false;
        self.customerThemeModel.currentThreadId(threadId);
        self.customerThemeModel.currentThreadName(threadName);
        self.customerThemeModel.themes([]);
        
        $('#popupCustomerTheme').on('hidden.bs.modal', function () {
            if (self.customerThemeModel.updated) {
                // reload thread assignement
                self.scrollPosition = $('#grdCustomers').scrollTop();
                _softwareUpdates.loadContent('threadassignment/' + self.customerThemeModel.currentThreadId(), '#software-updates-container');
            }
        });

        $('#popupCustomerTheme').modal('show'); 
        _softwareUpdates.get('threadassignment/customer/' + customerId, function (success, data) {
            if (success) {
                self.customerThemeModel.themes(data);
            } else {
                // display error
            }
        });
    };

    self.hideThemesPopup = function () {
        $('#popupCustomerTheme').modal('hide');        
    };

    self.showLocationPopup = function (threadId) {
        self.locationPopupModel.errorMessage("");
        self.locationPopupModel.currentThreadId(threadId);
        self.locationPopupModel.locationAdded = false;
        $('#ddCustomer').val(-1);
        $('#ddLocation').val(-1);
        $('#ddLocation').attr('disabled', 'disabled');

        $('#popupAddLocation').on('hidden.bs.modal', function () {
            if (self.locationPopupModel.locationAdded) {
                // reload thread assignement
                _softwareUpdates.loadContent('threadassignment/' + self.locationPopupModel.currentThreadId(), '#software-updates-container');
            }
        });
        $('#popupAddLocation').modal('show');
    };

    self.addLocation = function () {
        
        var customerCode = $("#ddCustomer").find(":selected").val();
        var locationId = $("#ddLocation").find(":selected").val();

        if (self.locationForm.valid()) {
            var locationUpdate = {
                CustomerCode: customerCode,
                LocationId: locationId,
                ThreadId: self.locationPopupModel.currentThreadId()
            };
            _softwareUpdates.save('threadassignment/locationupdate/add', locationUpdate, '', function (success, resp) {
                if (success) {                    
                    if (resp.ErrorMessage.length === 0) {
                        self.locationPopupModel.locationAdded = true;
                        self.hideLocationPopup();
                    } else {
                        self.locationPopupModel.errorMessage(resp.ErrorMessage);
                    }
                } else {
                    self.locationPopupModal.errorMessage('An error has occurred while saving the location update.');
                }
            });
        }        
    };

    self.hideLocationPopup = function () {
        $('#popupAddLocation').modal('hide');
    };

    self.customerSelected = function () {
        self.locationPopupModel.locations([]);
        self.locationPopupModel.errorMessage("");

        var customerCode = $("#ddCustomer").find(":selected").val();
        if (customerCode !== -1) {            
            var uri = 'threadassignment/locationlist/' + customerCode;
            _softwareUpdates.get(uri, function (success, data) {
                if (success) {
                    self.locationPopupModel.locations(data);
                    $('#ddLocation').removeAttr('disabled');
                } else {
                    self.locationPopupModel.errorMessage("An error occured get locations for " + customerCode);
                }
            });
        }
    };

    self.removeLocation = function (threadId, locationUpdateId) {
        var currentThreadId = threadId;
        var uri = 'threadassignment/locationupdate/remove/' + locationUpdateId;
        _softwareUpdates.save(uri, {}, '', function (success, data) {
            if (success) {
                _softwareUpdates.loadContent('threadassignment/' + currentThreadId, '#software-updates-container');
            } else {
                _self.assignmentModel.errorMessage('An error occured removing a location update.');
            }
        });
    };

    self.close = function () {
        self.scrollPosition = 0; // reset scroll position for future visits
        self.activeTab = 'customers';
        _softwareUpdates.loadContent('deployment', '#software-updates-container')
    };
}
_softwareUpdates.threadAssignment = new ThreadAssignment();