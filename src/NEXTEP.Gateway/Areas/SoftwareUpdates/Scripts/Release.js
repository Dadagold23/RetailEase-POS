
function ReleaseThreadModel() {
    var self = this;

    self.Index = 0;
    self.ReleaseThreadId = ko.observable(0);
    self.ThreadId = ko.observable(0);
    self.ThreadName = ko.observable("");
    self.ReleaseId = ko.observable(0);
    self.Status = ko.observable(0);
    self.DeploymentOffset = ko.observable(0);
    self.DeploymentDate = ko.observable("");
    self.WeekendWarning = ko.observable("");
    self.ExcludeThread = ko.observable(false);
    self.PrevisousOffset = 0;

    self.DeploymentDateFormated = ko.computed(function () {
        try {
            return self.formatDate(self.DeploymentDate());
        }
        catch (e) { }
    });

    self.formatDate = function(dateToFormat) {
        var formatted = "";

        if (dateToFormat.length > 0) {
            var formattedDate = new Date(dateToFormat)
            formatted = _softwareUpdates.release.formatDate(formattedDate);
        }

        return formatted;
    };

    self.StatusText = ko.computed(function () {

        var statusText = "";
        switch (self.Status()) {
            case 1: // scheduled
                {
                    var tempDate = new Date(self.DeploymentDate());
                    tempDate.setDate(tempDate.getDate() - 1);
                    statusText = "Scheduled - the deployment will be staged at 11pm on " + self.formatDate((tempDate.getMonth() + 1) + "/" + tempDate.getDate() + "/" + tempDate.getFullYear());
                    break;
                }
            case 2: // deployed
                {
                    statusText = "Deployed";
                    break;
                }
            case 3: // canceled
                {
                    statusText = "Canceled";
                    break;
                }
        }

        return statusText;
    });

    self.showManifest = function () {
        _softwareUpdates.release.showManifestPopup(self.ReleaseThreadId(), self.ThreadName());
    };
}

function ReleaseModel() {
    var self = this;

    self.releaseId = ko.observable(0);
    self.productId = ko.observable(0);
    self.status = ko.observable(0);
    self.version = ko.observable("");
    self.startDate = ko.observable("");
    self.releaseThreads = ko.observableArray([]);
    self.invalidDateMessage = ko.observable("");
    self.errorMessage = ko.observable("");

    self.excludeThreadUpdated = function (releaseThread) {

        if (releaseThread.ExcludeThread()) {
            releaseThread.PreviousOffset = releaseThread.DeploymentOffset();
            releaseThread.DeploymentOffset(-1);
        } else {
            releaseThread.DeploymentOffset(releaseThread.PreviousOffset);
            self.offsetChange(releaseThread);
        }
    };

    self.offsetChange = function (releaseThread) {

        var rt;

        if (releaseThread) {
            rt = releaseThread;
        } else {
            rt = this;
        }
        // ensure the value is a number        
        if (isNaN(rt.DeploymentOffset())) {
            rt.DeploymentOffset(0);
        }
        
        // limit the offset from 0 to 20
        rt.DeploymentOffset(Number(rt.DeploymentOffset())); 
        if (rt.DeploymentOffset() < 0) {
            rt.DeploymentOffset(0);
        } else if (rt.DeploymentOffset() > 30) {
            rt.DeploymentOffset(30);
        }

        // change date from internal to standard        
        var offsetDate = self.standardizeDate(self.startDate());
        rt.DeploymentDate(self.applyOffsetDays(offsetDate, rt.DeploymentOffset()));
        rt.WeekendWarning(self.checkForWeekend(new Date(rt.DeploymentDate())));
    };

    self.standardizeDate = function (isoDate) {
        var dateParts = self.startDate().split("-");
        return new Date(dateParts[1] + "/" + dateParts[2] + "/" + dateParts[0]);
    };

    self.applyOffsetDays = function (startDate, offset) {        
        startDate.setDate(startDate.getDate() + offset);
        return (startDate.getMonth() + 1) + "/" + startDate.getDate() + "/" + startDate.getFullYear();
    };

    self.checkForWeekend = function (date) {

        var warning = "";
        // sunday = 0, saturday = 6
        if((date.getDay() === 0) ||
            (date.getDay() === 6)) {
            warning = "The offset will cause software to be deployed on a weekend";
        }

        return warning;
    };

    self.validStartDate = function () {
        var valid = false;

        // only validate the start when the status of the release prior to it being deployed
        // status of 3 is deploying; less than three the release has not be deployed
        if (self.status() < 3) {
            var today = new Date();
            var date = new Date(self.standardizeDate(self.startDate()));
            valid = !(isNaN(date.getMonth()));

            if (!valid) {
                self.invalidDateMessage("Invalid Start Date");
            } else if (date < today) {  // the start date must be great than today's date
                valid = false;
                self.invalidDateMessage("Start Date must be in the future");
            }
        } else {
            valid = true;
        }

        
        return valid;
    };

    self.startDateChanged = function () {
        // refresh the deployment dates                
        for (var i = 0; i < self.releaseThreads().length ; i++) {
            if (self.validStartDate()) {
                var startDate = self.standardizeDate(self.startDate());
                self.releaseThreads()[i].DeploymentDate(self.applyOffsetDays(startDate, self.releaseThreads()[i].DeploymentOffset()));
                self.releaseThreads()[i].WeekendWarning(self.checkForWeekend(new Date(self.releaseThreads()[i].DeploymentDate())));
            } else {
                self.releaseThreads()[i].DeploymentDate("");
                self.releaseThreads()[i].WeekendWarning("");
            }
        }
    };
}

function CopyReleaseModel() {
    var self = this;

    self.version = ko.observable("")
    self.startDate = ko.observable("");
    self.invalidDateMessage = ko.observable("");
    self.errorMessage = ko.observable("");
    self.copySaved = false;

    self.validStartDate = function () {
        var valid = false;

        var today = new Date();
        var date = new Date(self.standardizeDate(self.startDate()));
        valid = !(isNaN(date.getMonth()));

        if (!valid) {
            self.invalidDateMessage("Invalid Start Date");
        } else if (date < today) {  // the start date must be great than today's date
            valid = false;
            self.invalidDateMessage("Start Date must be in the future");
        }

        return valid;
    };

    self.standardizeDate = function (isoDate) {
        var dateParts = self.startDate().split("-");
        return new Date(dateParts[1] + "/" + dateParts[2] + "/" + dateParts[0]);
    };
}

function CancelReleaseModel(){
    var self = this;

    self.saved = false;
    self.reason = ko.observable("");
    self.errorMessage = ko.observable("");
}

function PauseReleaseModel() {
    var self = this;

    self.saved = false;
    self.reason = ko.observable("");
    self.errorMessage = ko.observable("");
}

function ResumeReleaseModel() {
    var self = this;
    
    self.releaseStartDate = ko.observable("");
    self.saved = false;
    self.errorMessage = ko.observable("");
    self.today = ko.observable("");
    self.resumeDate = ko.observable("");
    self.nextDeploymentDate = ko.computed(function () {
        
        var nextDateFormatted = "";
        if (self.today().length > 0) {
            var startDate = new Date(self.releaseStartDate());
            var nextDate = new Date(self.today());

            if (nextDate > startDate) {
                nextDate.setDate(nextDate.getDate() + 1);

                // make sure the resume date is not a weekend; add a day until it is not a weekend
                // sunday = 0, saturday = 6
                while ((nextDate.getDay() === 0) ||
                        (nextDate.getDay() === 6)) {
                    nextDate.setDate(nextDate.getDate() + 1);
                }
            } else {
                nextDate = startDate;
            }

            self.resumeDate(nextDate);
            nextDateFormatted = _softwareUpdates.release.formatDate(nextDate);
        }

        return nextDateFormatted;
    }, this);
}

function ReleaseActionsModel() {
    var self = this;

    self.actions = ko.observableArray([]);
    self.version = ko.observable("");
    self.errorMessage = ko.observable("");
}

function ManifestModel() {
    var self = this;

    self.filesUpdated = ko.observableArray([]);
    self.noFilesFound = ko.observable(false);
    self.threadName = ko.observable("");
    self.errorMessage = ko.observable("");
}

function Release() {
    var self = this;

    self.days = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    self.months = ["Janurary", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    
    self.form = {};
    self.model = new ReleaseModel();
    self.copyModel = new CopyReleaseModel();
    self.cancelModel = new CancelReleaseModel();
    self.pauseModel = new PauseReleaseModel();
    self.resumeModel = new ResumeReleaseModel();
    self.actionsModel = new ReleaseActionsModel();
    self.manifestModel = new ManifestModel();
    self.editMode = false;
    self.copyForm = {};
    self.cancelForm = {};
    self.pauseForm = {};

    self.init = function (threads) {

        self.unbind();
        
        self.model.startDate($("#startDate").val());
        self.model.productId($("#productId").val());
        self.model.releaseId($("#releaseId").val());
        self.model.version($("#version").val());
        self.model.status(Number($("#status").val()));
        
        self.editMode = ($('#editMode').val().toLowerCase() == "update");

        if (threads) {
            // convert each element into an obsevable value
            for (var i = 0; i < threads.length; i++) {
                var rt = new ReleaseThreadModel();
                
                rt.Index = i;
                rt.ReleaseThreadId(Number(threads[i].ReleaseThreadId));
                rt.ThreadId(Number(threads[i].ThreadId));
                rt.ThreadName(threads[i].ThreadName);
                rt.ReleaseId(Number(threads[i].ReleaseId));
                rt.Status(Number(threads[i].Status));
                rt.DeploymentOffset(Number(threads[i].DeploymentOffset));
                rt.ExcludeThread(rt.DeploymentOffset() === -1);
                rt.DeploymentDate(self.model.applyOffsetDays(new Date(threads[i].DeploymentDate), 0));
                rt.WeekendWarning(self.model.checkForWeekend(new Date(threads[i].DeploymentDate)));
                
                self.model.releaseThreads.push(rt);
            }
        }

        $.validator.addMethod("valueNotNull", function (value, element, arg) {
            return value !== null;
        }, "Value must not equal arg.");

        self.form = $("#frmRelease");

        self.form.validate({
            rules: {
                "Release.Version": {
                    required: true
                },
                "ddPreRelease": {
                    valueNotNull: true
                }
            },
            messages: {
                "Release.Version": {
                    required: "A version number is required"
                },
                "ddPreRelease": {
                    valueNotNull: "A pre-release must be selected"
                }
            },
            errorElement: 'span',
            errorPlacement: function (error, element) {
                error.appendTo($("label[for='" + element.attr("name") + "']"));
            }
        }); 

        self.bind();

        // load popups
        self.loadCancelPopup();
        self.loadPausePopup();
        self.loadResumePopup();
        self.loadReleaseActionsPopup();
        self.loadManifestPopup();
    };

    self.formatDate = function(date) {
        return self.days[date.getDay()] + ", " + self.months[date.getMonth()] + " " + date.getDate() + ", " + date.getFullYear()
    };

    self.bind = function () {
        ko.applyBindings(self.model, document.getElementById('release-container'));
    };
        
    self.unbind = function () {
        try
        {
            self.model = new ReleaseModel();
            ko.unapplyBindings($("#release-container"), true);
        }
        catch(e){}
    };

    self.save = function () {
        if (self.form.valid() && self.model.validStartDate()) {

            ShowLoading("Saving release...");
            var preReleaseThreadId = ($("#ddPreRelease").length > 0) ? $("#ddPreRelease").find(":selected").val() : $("#preReleaseThread").val();
            
            // create object to pass to save
            var releaseObj = {
                ReleaseId : self.model.releaseId(),
                ProductId : self.model.productId(),
                Version : self.model.version(),
                StartDate : self.model.startDate(),
                PreReleaseThreadId: preReleaseThreadId,
                ReleaseThreads : []
            }

            // add each release thread
            for (var i = 0; i < self.model.releaseThreads().length; i++) {

                // only add a release thread when a release is being created or the release thread has a status of 0 (ready) or 1 (scheduled)
                if (self.model.releaseThreads()[i].Status() < 2) {
                    var rt = {
                        ReleaseThreadId: self.model.releaseThreads()[i].ReleaseThreadId(),
                        ThreadId: self.model.releaseThreads()[i].ThreadId(),
                        DeploymentOffset: self.model.releaseThreads()[i].DeploymentOffset()
                    };
                    releaseObj.ReleaseThreads.push(rt);
                }
            }

            var uri = 'release/';
            uri += (self.editMode) ? 'update' : 'add';
            _softwareUpdates.save(uri, releaseObj, '', function (success, resp) {
                HideLoadingTimer();
                if (success) {
                    if (resp.ErrorMessage.length === 0) {
                        self.unbind();
                        _softwareUpdates.loadContent('deployment', '#software-updates-container');
                    } else {
                        self.model.errorMessage(resp.ErrorMessage);
                    }
                } else {
                    self.model.errorMessage("An error has occurred attempting to save the release");
                }
            });
            
        }        
    };

    self.cancel = function () {
        self.unbind();
        _softwareUpdates.loadContent('deployment', '#software-updates-container');
    };

    self.loadRelease = function (releaseId) {
        _softwareUpdates.loadContent('release/load/' + releaseId, '#software-updates-container');
    };

    self.createRelease = function (productId) {
        _softwareUpdates.loadContent('release/create/' + productId, '#software-updates-container');
    };

    self.toggleExcludeThread = function (checkBox) {
        var index = Number($(checkBox).data('index'));
        if (index !== undefined) {

            var rt = self.model.releaseThreads()[index];
            var exclude = !rt.ExcludeThread(); //toggle the value

            rt.ExcludeThread(exclude);
            self.model.excludeThreadUpdated(rt);

            $(checkBox).removeClass("glyphicon-unchecked glyphicon-check"); 
            $(checkBox).addClass((exclude ? "glyphicon-check" :"glyphicon-unchecked"));
        } else {
            console.log("unable to exclude a thread; possible rendering error or data-index does not exist");
        }
    };

    /* copy popup */    
    self.loadCopyPopup = function () {
        self.copyModel = new CopyReleaseModel();
        ko.unapplyBindings($("#copy-release-container"), true);

        self.copyForm = $("#frmCopyRelease");
        if (self.copyForm.length > 0) {
            self.copyForm.validate({
                rules: {
                    txtVersion: {
                        required: true
                    }
                },
                messages: {
                    txtVersion : "A version number is required"
                },
                errorElement: 'span',
                errorPlacement: function (error, element) {
                    error.appendTo($("label[for='" + element.attr("name") + "']"));
                }
            });
        }

        ko.applyBindings(self.copyModel, document.getElementById('copy-release-container'));
    };

    self.showCopyRelease = function () {
        $('#popupCopyRelease').on('hidden.bs.modal', function () {
            ko.unapplyBindings($("#copy-release-container"), true);
            if (self.copyModel.copySaved) {
                _softwareUpdates.loadContent('deployment', '#software-updates-container');
            }
        });

        self.copyModel.startDate($('#nextWednesday').val());
        $('#popupCopyRelease').modal('show');
    };

    self.cancelCopy = function () {
        $('#popupCopyRelease').modal('hide');
    };

    self.saveCopy = function () {

        if (self.copyForm.valid() && self.copyModel.validStartDate()) {
            var previousReleaseId = $("#ddRelease").find(":selected").val();
            var copyObj = {
                PreviousReleaseId: previousReleaseId,
                Version: self.copyModel.version(),
                StartDate: self.copyModel.startDate()
            }
            _softwareUpdates.save("release/copy", copyObj, '', function(success, resp){
                if (success) {
                    if (resp.ErrorMessage.length == 0) {
                        self.copyModel.copySaved = true;
                        $('#popupCopyRelease').modal('hide');                        
                    } else {
                        self.copyModel.errorMessage(resp.ErrorMessage);
                    }
                } else {
                    self.copyModel.errorMessage("An error has occurred trying to copy a release.");
                }
            });            
        }
    };

    /* update release status */
    self.updateStatus = function (releaseId, status, reason) {
        $("#txtErrorMessage").empty();
        var updateStatusObj = {
            ReleaseId: releaseId,
            Status: status,
            Reason: (reason) ? reason : ""
        }
        ShowLoading("Updating status...");
        _softwareUpdates.save("release/status", updateStatusObj, '', function (success, resp) {
            HideLoadingTimer();
            if (success) {
                if (resp.ErrorMessage.length > 0) {
                    $("#txtErrorMessage").append(resp.ErrorMessage);
                } else {
                    _softwareUpdates.loadContent('deployment', '#software-updates-container');
                }
            } else {
                $("#txtErrorMessage").append("An error occured trying to update the status of a release.");
            }
        });
    }

    /* cancel popup */
    self.loadCancelPopup = function () {
        self.cancelModel = new CancelReleaseModel();
        ko.unapplyBindings($("#cancel-release-container"), true);

        self.cancelForm = $("#frmCancelRelease");
        if (self.cancelForm.length > 0) {
            self.cancelForm.validate({
                rules: {
                    txtCancelReason: {
                        required: true
                    }
                },
                messages: {
                    txtCancelReason: "A reason is required"
                },
                errorElement: 'span',
                errorPlacement: function (error, element) {
                    error.appendTo($("label[for='" + element.attr("name") + "']"));
                }
            });
        }
    };

    self.showCancelPopup = function () {

        ko.unapplyBindings($("#cancel-release-container"), true);
        self.cancelModel.reason("");
        ko.applyBindings(self.cancelModel, document.getElementById('cancel-release-container'));

        $('#popupCancelRelease').on('hidden.bs.modal', function () {
            ko.unapplyBindings($("#cancel-release-container"), true);
            if (self.cancelModel.saved) {
                _softwareUpdates.loadContent('deployment', '#software-updates-container');
            }
        });

        $('#popupCancelRelease').modal('show');
    };

    self.cancelRelease = function () {

        if (self.cancelForm.valid()) {
            self.cancelModel.saved = true;
            var btnCancel = $("#btnCancelRelease");
            btnCancel.button();
            btnCancel.button('loading');
            var cancelObj = {
                ReleaseId : self.model.releaseId(),
                Reason : self.cancelModel.reason()
            };

            _softwareUpdates.save("release/cancel", cancelObj, '', function (success, resp) {
                btnCancel.button('reset');
                if (success) {
                    if (resp.ErrorMessage.length > 0) {
                        self.cancelModel.errorMessage(resp.ErrorMessage);
                    } else {
                        $('#popupCancelRelease').modal('hide');
                    }
                } else {
                    self.cancelModel.reason("An unexpected error has occured trying to cancel the release.");
                }
            });
        }
    };

    /* pause popup */
    self.loadPausePopup = function () {
        self.pauseModel = new PauseReleaseModel();
        ko.unapplyBindings($("#pause-release-container"), true);

        self.pauseForm = $("#frmPauseRelease");
        if (self.pauseForm.length > 0) {
            self.pauseForm.validate({
                rules: {
                    txtPauseReason: {
                        required: true
                    }
                },
                messages: {
                    txtPauseReason: "A reason is required"
                },
                errorElement: 'span',
                errorPlacement: function (error, element) {
                    error.appendTo($("label[for='" + element.attr("name") + "']"));
                }
            });
        }

        
    };

    self.showPausePopup = function () {

        ko.unapplyBindings($("#pause-release-container"), true);
        self.pauseModel.reason("");
        ko.applyBindings(self.pauseModel, document.getElementById('pause-release-container'));

        $('#popupPauseRelease').on('hidden.bs.modal', function () {
            ko.unapplyBindings($("#pause-release-container"), true);
            if (self.pauseModel.saved) {
                _softwareUpdates.loadContent('deployment', '#software-updates-container');
            }
        });

        $('#popupPauseRelease').modal('show');
    };

    self.pauseRelease = function () {

        if (self.pauseForm.valid()) {
            self.pauseModel.saved = true;
            var btnPause = $("#btnPauseRelease");
            btnPause.button();
            btnPause.button('loading');
            var pauseObj = {
                ReleaseId: self.model.releaseId(),
                Reason: self.pauseModel.reason()
            };

            _softwareUpdates.save("release/pause", pauseObj, '', function (success, resp) {
                btnPause.button('reset');
                if (success) {
                    if (resp.ErrorMessage.length > 0) {
                        self.pauseModel.errorMessage(resp.ErrorMessage);
                    } else {
                        $('#popupPauseRelease').modal('hide');
                    }
                } else {
                    self.pauseModel.reason("An unexpected error has occured trying to pause the release.");
                }
            });
        }
    };

    /* resume popup */
    self.loadResumePopup = function () {
        self.resumeModel = new ResumeReleaseModel();
    };

    self.showResumePopup = function () {

        ko.unapplyBindings($("#resume-release-container"), true);
        self.resumeModel.releaseStartDate(self.model.standardizeDate());
        self.resumeModel.today($("#today").val());
        ko.applyBindings(self.resumeModel, document.getElementById('resume-release-container'));

        $('#popupResumeRelease').on('hidden.bs.modal', function () {
            ko.unapplyBindings($("#resume-release-container"), true);
            if (self.resumeModel.saved) {
                _softwareUpdates.loadContent('deployment', '#software-updates-container');
            }
        });

        $('#popupResumeRelease').modal('show');
    };

    self.resumeRelease = function () {

        self.resumeModel.saved = true;
        var btnResume = $("#btnResumeRelease");
        btnResume.button();
        btnResume.button('loading');
        var resumeObj = {
            ReleaseId: self.model.releaseId(),
            ResumeDate: self.resumeModel.resumeDate()
        };

        _softwareUpdates.save("release/resume", resumeObj, '', function (success, resp) {
            btnResume.button('reset');
            if (success) {
                if (resp.ErrorMessage.length > 0) {
                    self.resumeModel.errorMessage(resp.ErrorMessage);
                } else {
                    $('#popupResumeRelease').modal('hide');
                }
            } else {
                self.resumeModel.reason("An unexpected error has occured trying to resume the release.");
            }
        });
    };

    /* release action popup */
    self.loadReleaseActionsPopup = function () {        
        self.actionsModel = new ReleaseActionsModel();
        ko.unapplyBindings($("#release-actions-container"), true);
        ko.applyBindings(self.actionsModel, document.getElementById('release-actions-container'));
    };

    self.showReleaseActionsPopup = function () {        
        self.actionsModel.actions([]);
        self.actionsModel.version(self.model.version());
        
        $('#popupReleaseActions').modal('show');

        // load actions
        _softwareUpdates.get('release/' + self.model.releaseId() + "/actions", function (success, data) {
            if (success) {
                self.actionsModel.actions(data.Actions);
            }
        });
    };

    /* manifest popup */
    self.loadManifestPopup = function () {

        self.manifestModel = new ManifestModel();
        ko.unapplyBindings($("#manifest-container"), true);
        ko.applyBindings(self.manifestModel, document.getElementById('manifest-container'));
    };

    self.showManifestPopup = function (releaseThreadId, threadName) {

        self.manifestModel.noFilesFound(false);
        self.manifestModel.filesUpdated([]);
        self.manifestModel.threadName(threadName);

        $('#popupManifest').modal('show');

        // load manifest
        _softwareUpdates.get('release/releasethreads/' + releaseThreadId + "/manifest", function (success, data) {
            if (success) {
                self.manifestModel.filesUpdated(data.FilesUpdated);
                var noFiles = (data.FilesUpdated.length === 0);
                self.manifestModel.noFilesFound(noFiles);
            }
        }); 
    };
}
_softwareUpdates.release = new Release();

