function UpdateThreadModel() {
    var self = this;

    self.threadId = 0;
    self.productType = "";
    self.productId = 0;
    self.newName = ko.observable("");
    self.previousName = ko.observable("");
    self.configPath = ko.observable("");
    self.prerelease = ko.observable(false);
    self.deleteFolder = ko.observable(false);
    self.errorMessage = ko.observable("");    
}

function UpdateThreads() {
    var self = this;

    self.model = new UpdateThreadModel();
    self.editMode = false;
    self.editForm = {};
    self.deleteForm = {};
    self.threadUpdated = false;
    self.saveButton = {};
    self.cancelButton = {};
    self.yesButton = {};
    self.noButton = {};

    self.init = function () {
        self.editForm = $("#frmUpdateThread");

        self.saveButton = $('#btnSave');
        self.saveButton.button();
        self.cancelButton = $('#btnCancel');

        self.yesButton = $("#btnYes");
        self.yesButton.button();
        self.noButton = $("#btnNo");

        self.editForm.validate({
            rules: {
                txtName: {
                    required: true
                },
                ConfigPaths: {
                    required: true
                }
            },
            messages: {
                txtName: "Please enter a name",
                ConfigPaths: "Please select a configuration path"
            },
            errorElement: 'span',
            errorPlacement: function (error, element) {
                error.appendTo($("label[for='" + element.attr("name") + "']"));
            }
        });
    };

    self.bind = function (target) {
        ko.applyBindings(_softwareUpdates.updateThreads.model, document.getElementById(target));
    };

    self.unbind = function (target) {
        ko.unapplyBindings($("#" + target), true);
    };

    self.edit = function (productId, threadId, threadName, configPath) {
    
        self.threadUpdated = false;
        self.editMode = true;
        self.model = new UpdateThreadModel();
        self.model.threadId = threadId;
        self.model.productId = productId;
        self.model.newName(threadName);
        self.model.previousName(threadName);
        self.model.configPath(configPath);
        
        self.showPopup();
    };

    self.add = function (productId, productType) {

        self.threadUpdate = false;
        self.editMode = false;
        self.model = new UpdateThreadModel();
        self.model.productType = productType;
        self.model.productId = productId;
        
        self.showPopup();
    };

    self.deletePopup = function (threadId, threadName) {
        
        self.threadUpdated = false;
        self.model = new UpdateThreadModel();
        self.model.threadId = threadId;
        self.model.newName(threadName);
        self.model.deleteFolder(false);

        self.bind("delete-thread-container");
        $('#popupDeleteThread').on('hidden.bs.modal', function (e) {
            if (self.threadUpdated) {
                _softwareUpdates.deployment.loadSelectedTab();
            }
        });

        // show model
        $('#popupDeleteThread').modal('show');
    };

    self.hideDeletePopup = function () {
        self.unbind('delete-thread-container');
        $('#popupDeleteThread').modal('hide');
    };

    self.deleteThread = function() {
        
        self.threadUpdated = true;
        self.yesButton.button('loading');
        self.noButton.attr("disabled","disabled");

        var uri = 'deployment/updatethreads/delete/' + self.model.threadId + "/" + self.model.deleteFolder();
        
        _softwareUpdates.save(uri, {}, '', function (success, resp) {
            if (success) {
                if (resp.ErrorMessage.length === 0) {
                    self.unbind('delete-thread-container');
                    $('#popupDeleteThread').modal('hide');
                } else {
                    self.yesButton.button('reset');
                    self.noButton.removeAttr("disabled");
                    self.model.errorMessage(resp.ErrorMessage);
                }
            } else {
                console.log("error occured."); // TODO display error
            }
        });
    };

    // show popup is should only be called by this object
    self.showPopup = function () {
        self.bind("edit-thread-container");

        $('#popupUpdateThread').on('hidden.bs.modal', function (e) {
            if (self.threadUpdated) {
                _softwareUpdates.deployment.loadSelectedTab();
            }
        });

        // show model
        $('#popupUpdateThread').modal('show');
    };

    self.hideThread = function () {

        self.unbind("edit-thread-container");
        $('#popupUpdateThread').modal('hide');
    };

    self.saveThread = function () {
        
        self.threadUpdated = true;
        if (self.editForm.valid()) {
            self.unbind("edit-thread-container");
            self.saveButton.button('loading');
            self.cancelButton.attr("disabled", "disabled");
            if (self.editMode) {
                if (self.model.newName() != self.model.previousName()) {

                    var rename = {
                        ThreadId: self.model.threadId,
                        NewName: self.model.newName(),
                        PreviousName: self.model.previousName()
                    };

                    _softwareUpdates.save('deployment/updatethreads/rename', rename, '', function (success, resp) {
                        if (success) {
                            if (resp.ErrorMessage.length === 0) {
                                self.saveConfigPath();
                            } else {
                                self.saveButton.button('reset');
                                self.cancelButton.removeAttr("disabled");
                                self.bind("edit-thread-container");
                                self.model.errorMessage(resp.ErrorMessage);
                            }
                        } else {
                            console.log("error occured."); // TODO display error
                        }
                    });
                } else {
                    self.saveConfigPath();
                }            
            } else {
                // add a new thread
                var addThread = {
                    ProductId: self.model.productId,
                    ProductTypeId: self.model.productType,
                    Name: self.model.newName(),
                    ConfigFilePath: self.model.configPath()
                };

                _softwareUpdates.save('deployment/updatethreads/add', addThread, '', function (success, resp) {
                    if (success) {
                        if (resp.ErrorMessage.length === 0) {
                            $('#popupUpdateThread').modal('hide');
                        } else {
                            self.saveButton.button('reset');
                            self.cancelButton.removeAttr("disabled");
                            self.bind("edit-thread-container");
                            self.model.errorMessage(resp.ErrorMessage);
                        }
                    } else {
                        console.log("error occured."); // TODO display error
                    }
                });
            }
        } else {
            console.log("invalid");
        }
    };

    self.saveConfigPath = function () {
        
        var configPathUpdate = {
            ConfigFilePath: self.model.configPath(),
            ThreadId: self.model.threadId
        };
        
        _softwareUpdates.save('deployment/updatethreads/setconfigpath', configPathUpdate, '', function (success, resp) {
            if (success) {
                if (resp.ErrorMessage.length === 0) {
                    $('#popupUpdateThread').modal('hide');
                } else {
                    self.cancelButton.removeAttr("disabled");
                    self.bind("edit-thread-container");
                    self.model.errorMessage(resp.ErrorMessage);
                }
            } else {
                console.log("error occured."); // TODO display error
            }
        });
    }

    self.setAsDefault = function (productId, threadId, productTypeId) {

        ShowLoading("Saving default...");

        var url = "deployment/updatethreads/setasdefault/" + productId + "/" + threadId + "/" + productTypeId;

        _softwareUpdates.save(url, {}, '', function (success, resp) {
            HideLoadingTimer();
            if (success) {
                _softwareUpdates.deployment.loadSelectedTab();
                _softwareUpdates.deployment.getExceptionCount(_softwareUpdates.deployment.selectedProductId());
            } else {
                console.log("error occured."); // TODO display error
            }
        });
    };

    self.setAsPreRelease = function (productId, threadId, prerelease) {

        ShowLoading("Saving Pre-Release...");

        var url = "deployment/updatethreads/setasprerelease/" + productId + "/" + threadId + "/" + prerelease;

        _softwareUpdates.save(url, {}, '', function (success, resp) {
            HideLoadingTimer();
            if (success) {
                _softwareUpdates.deployment.loadSelectedTab();
                _softwareUpdates.deployment.getExceptionCount(_softwareUpdates.deployment.selectedProductId());
            } else {
                console.log("error occured."); // TODO display error
            }
        });
    };

}
_softwareUpdates.updateThreads = new UpdateThreads();