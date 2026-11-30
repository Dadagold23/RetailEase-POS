var ViewModels = {
    hoursofoperation: {},
    receipt: {},
    salestax: {},
    notifications: {},
    privacypolicy: {},
    externalids: {},
    tenders: {},
    externalidsdelete: []
};

var MediaLookups = {
    Images: [],
    Banners: [],
    Sounds: [],
    Other: [],
    Videos: [],
    TemplatesSurvey: [],
    Themes: [],
    Timezones: []
};

// Based off Enum
var ThirdPartyTypes = [
    {
        name: 'OLO',
        value: 1
    }
];

CurrentCutomer = docCookies.getItem('mysystem_customer');
CurrentCustomerID = docCookies.getItem('mysystem_customerid');
CurrentLocation = docCookies.getItem('mysystem_location');
CurrentLocationID = docCookies.getItem('mysystem_locationid');
DBType = docCookies.getItem('mysystem_DBType');
VMSubscriptions = {};

var CurrentPolicyType = "";

var bindSaveClick = function () {
    $('a.save').click(function (e) {
        e.preventDefault();
        var panel = $(this).attr('href').split('/')[2];
        $('#' + panel + ' .invalidnotification').slideUp();
        ShowLoading('Saving');
        SavePanel(panel).done(function () {
            UnloadPanelHelper(panel).done(function () {
                $('#' + panel).fadeOut(function () {
                    $('#mysystemmenu').fadeIn();
                });
                HideLoading();
                window.location.reload();
            }).fail(function () {
                window.console && console.log('fail unloading panel: ' + panel);
                toastr.error("An Error happened, Please try a refresh or contact Nextep", "Critical Error!");
                HideLoading();
                window.location.reload();
            });
        })
            .fail(function (error) {
                if (error === 'Not Valid') {
                    $('#' + panel + ' .invalidnotification').slideDown();
                } else {
                    window.console && console.log('fail saving panel: ' + panel);
                    toastr.error("An Error happened, Please try a refresh or contact Nextep", "Critical Error!");
                }
                HideLoading();
            });
    });
};

$(function () {

    var hasCssTransitionSupport = detectCSSFeature("transition");

    if (hasCssTransitionSupport == false) {
        $('div.checkbox').removeClass('checkbox');
    }

    if (DBType === 'Deli') {
        $('.FoundationOnly').remove();
        delete ViewModels.salestax;
    } else {
        $('.DeliOnly').remove();
    }

    bindSaveClick();

    $('a.menulink').click(function (e) {
        e.preventDefault();
        ShowLoading('Loading...');
        var hrefParts = $(this).attr('href').split('/');
        var panel = hrefParts[1];
        if (panel !== 'SystemManagement' && hrefParts.length < 3) {
            LoadPanel(panel).done(function () {
                $('#mysystemmenu').fadeOut(function () {
                    $('#' + panel).fadeIn();
                    HideLoading();
                });
            }).fail(function () {
                window.console && console.log('');
                toastr.error("An Error happened, Please try a refresh or contact Nextep", "Critical Error!");
                HideLoading();
            });
        }
        else {
            window.location = $(this).attr('href');
        }
    });

    if (CurrentCutomer === 'CMP') {
        ThirdPartyTypes.push({
            name: 'CDLThrive',
            value: 2
        });
    }

    InitFormPlugins();

    // we don't need to load the media right now. 
    //ShowLoading('Loading...');
    //LoadMedia().done(function () {
    //	$('#mysystemmenu').show();
    //	HideLoading();
    //}).fail(function () {
    //	alert('fail');
    //	toastr.error("An Error happened, Please try a refresh or contact Nextep", "Critical Error!");
    //});

    $('#mysystemmenu').show();
});

// load and save

var LoadPanel = function (panel) {
    return $.Deferred(function (def) {

        var requestData = {
            'customer': encodeURI(CurrentCustomerID),
            'location': encodeURI(CurrentLocationID),
            'panel': encodeURI(panel)
        };

        switch (panel) {
            case 'externalids':
                var requesturl = '../SystemManagement/LocationService.asmx/getExternalIds';
                break;
            case 'notifications':
                var requesturl = '../SystemManagement/LocationService.asmx/getNotificationData';
                break;
            default:
                var requesturl = '../SystemManagement/LocationService.asmx/getPanelValues';
                break;
        }

        $.get(requesturl, requestData).done(function (data) {
            switch (panel) {
                case 'externalids':
                    ViewModels[panel] = ko.validatedObservable(ko.mapping.fromJSON($(data).first().text()));
                    ViewModels.externalids(JSON.parse($(data).first().text()));
                    ViewModels.externalidsdelete = [];
                    break;
                case 'hoursofoperation':
                    // Hours of operation is special. We want to load it the same way that system management loads it.
                    ViewModels["hoursofoperation"] = ko.mapping.fromJSON($(data).first().text());
                    break;
                case 'notifications':
                    ViewModels[panel] = ko.validatedObservable(ko.mapping.fromJSON($(data).first().text()));
                    ViewModels.notifications(JSON.parse($(data).first().text()));
                    break;
                default:
                    ViewModels[panel] = ko.validatedObservable(ko.mapping.fromJSON($(data).first().text()));
                    break;
            }

            PreBindHandelers(panel)
                .done(function () {
                    BindViewModel(panel)
                        .done(function () {
                            PostBindHandlers(panel)
                                .done(function () {
                                    def.resolve();
                                })
                                .fail(function () {
                                    window.console && console.log('fail post binding: ' + panel);
                                    def.reject();
                                })
                        })
                        .fail(function () {
                            window.console && console.log('fail binding: ' + panel);
                            def.reject();
                        })
                })
                .fail(function () {
                    window.console && console.log('fail prebinding: ' + panel);
                    def.reject();
                });
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            window.console && console.log("Request Failed: " + err);
            def.reject();
        });
    }).promise();
};

var SavePanel = function (panel) {
    return $.Deferred(function (def) {
        var valid;
        var posturl;
        switch (panel) {
            case "hoursofoperation":
                valid = checkHoursPanelIsValid();
                break;
            case "notifications":
                valid = IsNotificationPanelValid();
                break;
            default:
                valid = ViewModels[panel].isValid();
                break;
        }

        if (valid) {
            switch (panel) {
                case "notifications":
                    var notificationData = GetNotificationPostData();
                    if (notificationData.Index.length > 0) {
                        posturl = '../SystemManagement/LocationService.asmx/UpdateCustomerNotification';
                    }
                    else {
                        posturl = '../SystemManagement/LocationService.asmx/saveNotification';
                    }
                    var postData = {
                        'customer': CurrentCustomerID,
                        'location': CurrentLocationID,
                        'panel': panel,
                        'sdata': JSON.stringify(notificationData),
                        'tenderImagesData': ""
                    };
                    break;
                case "tenders":
                    posturl = '../SystemManagement/LocationService.asmx/savePanelValues';
                    var postData = {
                        'customer': CurrentCustomerID,
                        'location': CurrentLocationID,
                        'panel': panel,
                        'sdata': JSON.stringify(ko.mapping.toJS(ViewModels[panel])),
                        'tenderImagesData': JSON.stringify(getTenderImageData())
                    };
                    break;
                default:
                    posturl = '../SystemManagement/LocationService.asmx/savePanelValues';

                    var postData = {
                        'customer': CurrentCustomerID,
                        'location': CurrentLocationID,
                        'panel': panel,
                        'sdata': JSON.stringify(ko.mapping.toJS(ViewModels[panel])),
                        'tenderImagesData': ""
                    };
                    break;
            }

            $.post(posturl, postData).done(function () {
                //CleanViewModel(panel);
                def.resolve();
            }).fail(function () {
                window.console && console.log('fail saving: ' + panel);
                def.reject();
            });
        } else {
            window.console && console.log(panel + ' not valid, not saving');
            def.reject('Not Valid');
        }
    }).promise();
};

function UpdateCustomerNotification(notificationData) {
    var posturl = '../SystemManagement/LocationService.asmx/UpdateCustomerNotification';
    var postData = {
        'customer': CurrentCustomerID,
        'location': CurrentLocationID,
        'panel': panel,
        'sdata': JSON.stringify(notificationData)
    };
    $.post(posturl, postData).done(function () {
        def.resolve();
    }).fail(function () {
        window.console && console.log('fail updating customer notification with index: ' + notificationData.Index());
        def.reject();
    }).promise();
};

function ExpireCustomerNotification(notificationData) {
    return $.Deferred(function (def) {
        ShowLoading('Loading...');
        var posturl = '../SystemManagement/LocationService.asmx/ExpireCustomerNotification';
        var postData = {
            'customer': CurrentCustomerID,
            'location': CurrentLocationID,
            'panel': 'notifications',
            'sdata': notificationData.Index
        };
        $.post(posturl, postData).done(function () {
            RefreshNotificationTable();
            def.resolve();
        }).fail(function () {
            HideLoading();
            def.reject();
        });
    }).promise();
}

function GetExpirationSdata(notificationData) {
    var sdata = {
        "Index": notificationData.Index(),
        "IsExpired": notificationData.IsExpired()
    };
    return sdata;
}

function GetNotificationPostData() {
    var startDateInput = $find("ctl00_cph_StartDateInput_dateInput");
    var endDateInput = $find("ctl00_cph_EndDateInput_dateInput");
    var selectedLocations = [];
    $('#ctl00_cph_mlpLocs_lbSelectedLocations option').each(function () {
        selectedLocations.push($(this).val());
    });

    var not = {
        "Index": $('#NotificationIndex').val(),
        "Startdate": startDateInput.get_selectedDate().toLocaleString(),
        "EndDate": endDateInput.get_selectedDate().toLocaleString(),
        "Title": $("#notificationTitleInput").val(),
        "Text": $("#notificationTextInput").val(),
        "NotificationType": $("#notificationTypeSelect").val(),
        "Revenuecenters": selectedLocations,
        "Canclose": $("#notificationCanClose").prop("checked"),
        "Broadcast": $("#notificationBroadcastAll").prop("checked")
    };

    console.log(not);
    return not;
}

function IsNotificationPanelValid() {
    var isPanelValid = true;
    var startDateIsNull = false;
    var endDateIsNull = false;

    var startDateInput = $find("ctl00_cph_StartDateInput_dateInput");
    if (startDateInput.get_selectedDate() == null || startDateInput.get_selectedDate() == '') {
        $('#StartDateInput_Validation').css('display', '');
        isPanelValid = false;
        startDateIsNull = true;
    }
    else {
        $('#StartDateInput_Validation').css('display', 'none');
        startDateIsNull = false;
    }

    var endDateInput = $find("ctl00_cph_EndDateInput_dateInput");
    if (endDateInput.get_selectedDate() == null || endDateInput.get_selectedDate() == '') {
        $('#EndDateInput_Validation').css('display', '');
        isPanelValid = false;
        endDateIsNull = true;
    }
    else {
        $('#EndDateInput_Validation').css('display', 'none');
        endDateIsNull = false;
    }

    if (!startDateIsNull && !endDateIsNull && startDateInput.get_selectedDate() >= endDateInput.get_selectedDate()) {
        $('#EndDateAndStartDate_Validation').css('display', '');
        isPanelValid = false;
    } else {
        $('#EndDateAndStartDate_Validation').css('display', 'none');
    }

    var notificationTitleInput = $("#notificationTitleInput");
    if (notificationTitleInput.val() == '') {
        $('#notificationTitleInput_Validation').css('display', '');
        isPanelValid = false;
    } else {
        $('#notificationTitleInput_Validation').css('display', 'none');
    }

    var notificationTextInput = $("#notificationTextInput");
    if (notificationTextInput.val() == '') {
        $('#notificationTextInput_Validation').css('display', '');
        isPanelValid = false;
    } else {
        $('#notificationTextInput_Validation').css('display', 'none');
    }

    if ($('#ctl00_cph_mlpLocs_lbSelectedLocations option').length == 0) {
        $('#lbSelectedLocations_Validation').css('display', '');
        isPanelValid = false;
    } else {
        $('#lbSelectedLocations_Validation').css('display', 'none');
    }

    return isPanelValid;
}

function HideNotificationErrorMessages() {
    $('#StartDateInput_Validation').css('display', 'none');
    $('#EndDateInput_Validation').css('display', 'none');
    $('#EndDateAndStartDate_Validation').css('display', 'none');
    $('#notificationTitleInput_Validation').css('display', 'none');
    $('#notificationTextInput_Validation').css('display', 'none');
    $('#lbSelectedLocations_Validation').css('display', 'none');
}

function GetNotificationDetails(notificationData) {
    HideNotificationErrorMessages();
    $('#NotificationIndex').val(notificationData.Index);
    var startDateInput = $find("ctl00_cph_StartDateInput_dateInput");
    startDateInput.set_selectedDate(new Date(notificationData.Startdate));

    var endDateInput = $find("ctl00_cph_EndDateInput_dateInput");
    endDateInput.set_selectedDate(new Date(notificationData.EndDate));

    $('#notificationTitleInput').val(notificationData.Title);
    $('#notificationTextInput').val(notificationData.Text);
    getTextLength($('#notificationTextInput'));
    $('#notificationTypeSelect').val(notificationData.NotificationType);
    $('#notificationCanClose').prop("checked", notificationData.Canclose);
    $("#notificationBroadcastAll").prop("checked", notificationData.Broadcast);

    $("#ctl00_cph_mlpLocs_lbSelectedLocations").empty();
    $('#ctl00_cph_mlpLocs_lbAvailableLocations').html('').append(all_revenue_list);
    $('#ctl00_cph_mlpLocs_lbAvailableLocations option').each(function () {
        var currentItem = $(this);
        var text = currentItem.text();
        var value = currentItem.val();
        $.each(notificationData.Revenuecenters, function (index, item) {
            if (item == value) {
                $('#ctl00_cph_mlpLocs_lbSelectedLocations').append("<option value=" + value + ">" + text + "</option>");
                currentItem.remove();
            }
        });
    });

    ShowNotificationForm();
}

function NotificationCreateClick() {
    HideNotificationErrorMessages();
    $('#NotificationIndex').val('');
    var startDateInput = $find("ctl00_cph_StartDateInput_dateInput");
    var currentDate = new Date();
    startDateInput.set_selectedDate(currentDate);
    var endDateInput = $find("ctl00_cph_EndDateInput_dateInput");
    endDateInput.set_selectedDate(new Date(currentDate.getTime() + 24 * 60 * 60 * 1000));
    $('#notificationTitleInput').val('');
    $('#notificationTextInput').val('');
    getTextLength($('#notificationTextInput'));
    $('#notificationTypeSelect').val('info');
    $('#notificationCanClose').prop("checked", true);
    $("#notificationBroadcastAll").prop("checked", false);
    $('#ctl00_cph_mlpLocs_lbAvailableLocations').html('').append(all_revenue_list);
    $("#ctl00_cph_mlpLocs_lbAvailableLocations option:selected").prop("selected", false);
    setTimeout(function () { $("#ctl00_cph_mlpLocs_lbAvailableLocations").scrollTop(0); }, 1);
    $("#ctl00_cph_mlpLocs_lbSelectedLocations").empty();
    ShowNotificationForm();
    return false;
}

function NotificationSaveClick() {
    valid = IsNotificationPanelValid();

    if (valid) {
        ShowLoading('Saving...');
        HideNotificationForm();

        var notificationData = GetNotificationPostData();
        var posturl;
        if (notificationData.Index.length > 0) {
            posturl = '../SystemManagement/LocationService.asmx/UpdateCustomerNotification';
        }
        else {
            posturl = '../SystemManagement/LocationService.asmx/saveNotification';
        }
        var postData = {
            'customer': CurrentCustomerID,
            'location': CurrentLocationID,
            'panel': 'notifications',
            'sdata': JSON.stringify(notificationData)
        }
        $.post(posturl, postData).done(function () {
            RefreshNotificationTable();
        }).fail(function () {
            window.console && console.log('fail saving: ' + postData.panel);
            HideLoading();
        });
    }
    else {
        window.console && console.log('notifications not valid, not saving');
    }
    return false;
}

function NotificationCancelClick() {
    HideNotificationForm();

}

function UpdateNotificationTable() {
    var requestData = {
        'customer': encodeURI(CurrentCustomerID),
        'location': encodeURI(CurrentLocationID),
        'panel': encodeURI('notifications')
    };
    var requesturl = '../SystemManagement/LocationService.asmx/getNotificationData';

    $.get(requesturl, requestData).done(function (data) {
        ViewModels.notifications(JSON.parse($(data).first().text()));
        SetButtonsStatus();
        HideLoading();
    });
}

function ShowNotificationForm() {
    document.getElementById("notificationFormArea").style.display = "";
    document.getElementById("notificationTableArea").style.display = "none";
}

function HideNotificationForm() {
    document.getElementById("notificationFormArea").style.display = "none";
    document.getElementById("notificationTableArea").style.display = "";
}

function GetPastNotificationTable() {
    var requestData = {
        'customer': encodeURI(CurrentCustomerID),
        'location': encodeURI(CurrentLocationID),
        'panel': encodeURI('notifications')
    };
    var requesturl = '../SystemManagement/LocationService.asmx/getPastNotificationData';

    $.get(requesturl, requestData).done(function (data) {
        ViewModels.notifications(JSON.parse($(data).first().text()));
        SetButtonsStatus();
        HideLoading();
    });
}

function RefreshNotificationTable() {
    var ddlFutureOrPastSelectedValue = $('#ddlFutureOrPast').val();
    ddlFutureOrPast_SelectedIndexChanged(ddlFutureOrPastSelectedValue);
}

function ddlFutureOrPast_SelectedIndexChanged(selectedValue) {
    ShowLoading('Loading...');
    if (selectedValue == 'CurrentAndFuture') {
        UpdateNotificationTable();
    } else {
        GetPastNotificationTable();
    }
}

function CopyCustomerNotification(notificationData) {
    HideNotificationErrorMessages();
    $('#NotificationIndex').val("");
    var startDateInput = $find("ctl00_cph_StartDateInput_dateInput");
    var currentDate = new Date();
    startDateInput.set_selectedDate(currentDate);
    var endDateInput = $find("ctl00_cph_EndDateInput_dateInput");
    endDateInput.set_selectedDate(new Date(currentDate.getTime() + 24 * 60 * 60 * 1000));

    $('#notificationTitleInput').val("Copy " + notificationData.Title);
    $('#notificationTextInput').val(notificationData.Text);
    getTextLength($('#notificationTextInput'));
    $('#notificationTypeSelect').val(notificationData.NotificationType);
    $('#notificationCanClose').prop("checked", notificationData.Canclose);
    $("#notificationBroadcastAll").prop("checked", notificationData.Broadcast);

    $("#ctl00_cph_mlpLocs_lbSelectedLocations").empty();
    $('#ctl00_cph_mlpLocs_lbAvailableLocations').html('').append(all_revenue_list);
    $('#ctl00_cph_mlpLocs_lbAvailableLocations option').each(function () {
        var currentItem = $(this);
        var text = currentItem.text();
        var value = currentItem.val();
        $.each(notificationData.Revenuecenters, function (index, item) {
            if (item == value) {
                $('#ctl00_cph_mlpLocs_lbSelectedLocations').append("<option value=" + value + ">" + text + "</option>");
                currentItem.remove();
            }
        });
    });

    ShowNotificationForm();
}

function DeleteCustomerNotification(notificationData) {
    if (confirm("Are you sure you want to delete this record?")) {
        return $.Deferred(function (def) {
            ShowLoading('Loading...');
            var posturl = '../SystemManagement/LocationService.asmx/DeleteCustomerNotification';
            var postData = {
                'notificationId': notificationData.Index
            };
            $.post(posturl, postData).done(function () {
                RefreshNotificationTable();
                def.resolve();
            }).fail(function () {
                HideLoading();
                def.reject();
            });
        }).promise();
    }
}

function SetButtonsStatus() {
    var ddlFutureOrPastSelectedValue = $('#ddlFutureOrPast').val();
    if (ddlFutureOrPastSelectedValue == 'CurrentAndFuture') {
        $('a[name="btnCopy"]').show();
        $('a[name="btnExpire"]').show();
    } else {
        $('a[name="btnActivateCopy"]').show();
        $('a[name="btnCopy"]').hide();
        $('a[name="btnExpire"]').hide();
        $('span[name="spanExpireEmpty"]').hide();
    }
}

// unloading section

var PreUnloadHandelers = function (panel) {
    return $.Deferred(function (def) {
        def.resolve();
    }).promise();
};

var UnloadPanelHelper = function (panel) {
    return $.Deferred(function (def) {
        PreUnloadHandelers(panel).done(function () {
            UnloadPanel(panel).done(function () {
                PostUnloadHandelers(panel).done(function () {
                    def.resolve();
                })
                    .fail(function () {
                        window.console && console.log('fail post unload handler');
                        def.reject();
                    })
            })
                .fail(function () {
                    window.console && console.log('fail unload handler');
                    def.reject();
                })
        })
            .fail(function () {
                window.console && console.log('fail pre unload handler');
                def.reject();
            });
    }).promise();
}

var UnloadPanel = function (panel) {
    return $.Deferred(function (def) {
        ko.cleanNode($('#' + panel + ' div.controls')[0]);
        ViewModels[panel] = {};
        //ViewModelValidators[panel] = {};
        def.resolve();
    }).promise();
};

var PostUnloadHandelers = function (panel) {
    return $.Deferred(function (def) {
        def.resolve();
    }).promise();
};

// Binding section

var PreBindHandelers = function (panel) {
    return $.Deferred(function (def) {
        if (panel === 'salestax') {
            HandleSalesTax();

            ViewModels.salestax().salestax.extend({ min: 0, max: 999, required: true, number: true });
        }

        if (panel === 'hoursofoperation') {



        }

        if (panel === 'receipt') {

        }

        def.resolve();
    }).promise();
};

var PostBindHandlers = function (panel) {
    return $.Deferred(function (def) {
        $('div.checkbox span').remove();
        def.resolve();
    }).promise();
};

//var ViewModelValidators = {};
//var ViewModelDirtyFlags = {};

var BindViewModel = function (panel) {
    return $.Deferred(function (def) {
        if (panel !== 'hoursofoperation') {
            ko.applyBindings(ViewModels[panel], $('#' + panel + ' div.controls')[0]);
            //ViewModelValidators[panel] = $('#' + panel + ' form').validate();

        } else {
            // Hours of operation is shared between system management and mysystem. Do the bindings the
            // same way system management does for hours of operation.
            var element = $('#hoursofoperation')[0];

            ko.cleanNode(element);
            ko.applyBindings(ViewModels.hoursofoperation, document.getElementById('hoursofoperation'));
            bindSaveClick();


            // Note sure if these are needed here... Commented out for now.
            //ViewModelValidators.hoursofoperation = $('#hoursofoperation form').validate();
            //ViewModelDirtyFlags.hoursofoperation = ko.dirtyFlag(ViewModels.hoursofoperation, 'hoursofoperation');

            // after the hours of operation section is bound, setup the AnyTime controls on
            // any of the ordering/pickup time ranges
            refreshOpenTimeBindings();
            refreshOrderTimeBindings();

        }
        def.resolve();
    }).promise();
};



var HandleSalesTax = function () {
    ViewModels.salestax().compSalestax = ko.computed({
        read: function () {
            return (ViewModels.salestax().salestax() * 100).toFixed(3);
        },
        write: function (val) {
            if (val > 0) {
                ViewModels.salestax().salestax(((val * 1).toFixed(3) / 100).toFixed(5));
            } else {
                ViewModels.salestax().salestax(0);
            }
        }
    });
}


var LoadMedia = function () {
    return $.Deferred(function (def) {
        var MediaRequesturl = '../SystemManagement/LookupService.asmx/getMediaLookupValues';
        var MediaRequestData = {
            'customer': encodeURI(CurrentCustomerID),
            'location': encodeURI(CurrentLocationID)
        };

        if (DBType === 'Deli') {
            $.when(
                $.get(MediaRequesturl, MediaRequestData),
                $.get('../SystemManagement/LookupService.asmx/getLocations', { 'customer': encodeURI(CurrentCustomerID) }),
                $.get('../SystemManagement/LookupService.asmx/getThemes', { 'customer': encodeURI(CurrentCustomerID) }),
                $.get('../SystemManagement/LookupService.asmx/GetTimeZones'),
                $.get('../SystemManagement/LookupService.asmx/getMediaLookupValuesForTM', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentLocationID) })

            )
                .done(function (media, locations, themes, timezones, allmedia) {
                    CustomerLocations = JSON.parse($(locations[0]).first().text());
                    MediaLookups = JSON.parse($(media[0]).first().text());
                    MediaLookups.Themes = JSON.parse($(themes[0]).first().text());
                    MediaLookups.Timezones = JSON.parse($(timezones[0]).first().text());
                    AllMedia = JSON.parse($(allmedia[0]).first().text());
                    def.resolve();
                })
                .fail(function (jqxhr, textStatus, error) {
                    //fail
                    var err = textStatus + ', ' + error;
                    window.console && console.log("Request Failed: " + err);
                    def.reject();
                })
        } else {
            $.when(
                $.get(MediaRequesturl, MediaRequestData),
                $.get('../SystemManagement/LookupService.asmx/getLocations', { 'customer': encodeURI(CurrentCustomerID) }),
                $.get('../SystemManagement/LookupService.asmx/getThemes', { 'customer': encodeURI(CurrentCustomerID) }),
                $.get('../SystemManagement/LookupService.asmx/getGenericTenders', { 'customer': encodeURI(CurrentCustomerID) }),
                $.get('../SystemManagement/LookupService.asmx/GetTimeZones'),
                $.get('../SystemManagement/LookupService.asmx/getMediaLookupValuesForTM', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentLocationID) }),
                $.get('../SystemManagement/LookupService.asmx/getOrderTypes', { 'customer': encodeURI(CurrentCustomerID) })
            )
                .done(function (media, locations, themes, genericTenders, timezones, allmedia, ordertypes) {
                    CustomerLocations = JSON.parse($(locations[0]).first().text());
                    MediaLookups = JSON.parse($(media[0]).first().text());
                    MediaLookups.Themes = JSON.parse($(themes[0]).first().text());
                    MediaLookups.GenericTenders = JSON.parse($(genericTenders[0]).first().text());
                    MediaLookups.Timezones = JSON.parse($(timezones[0]).first().text());
                    MediaLookups.OrderTypes = JSON.parse($(ordertypes[0]).first().text());
                    AllMedia = JSON.parse($(allmedia[0]).first().text());
                    def.resolve();
                })
                .fail(function (jqxhr, textStatus, error) {
                    //fail
                    var err = textStatus + ', ' + error;
                    window.console && console.log("Request Failed: " + err);
                    def.reject();
                });
        }
    }).promise();
};

var HideLoading = function () {
    setTimeout(function () {
        $('#loaderContainer').children().fadeOut(
            function () {
                $("#loaderContainer").empty();
            });

    }, 100);

}

var InitFormPlugins = function () {
    ko.validation.init();
};

// Privacy Policy
function uploadPolicyClick(policyType) {
    // 1 Default
    // 2 Company
    // 3 Revenue Center
    CurrentPolicyType = policyType;
    var fileOrUrl = getPrivacyPolicyFormat(policyType);
    console.log('Format: ' + fileOrUrl);
    if (fileOrUrl === "pdf") {
        document.getElementById("ctl00_cph_lblValidationError").textContent = "";
        if (policyType === 3) {
            document.getElementById("ctl00_cph_lblUpload").textContent = "Upload Revenue Center Privacy Policy";
        }
        else if (policyType === 2) {
            document.getElementById("ctl00_cph_lblUpload").textContent = "Upload Company Privacy Policy";
        }

        $find('pnlUpload').show();
    }
    if (fileOrUrl === "url") {
        uploadConfirmPolicyYesClick(policyType);
    }
    return false;
}

function getPrivacyPolicyFormat(policyType) {
    if (policyType === 3) {
        if ($("#ctl00_cph_RcUrl").prop("checked")) {
            return "url";
        }
        if ($("#ctl00_cph_RcPdf").prop("checked")) {
            return "pdf";
        }
    }
    else {
        if ($("#ctl00_cph_CoUrl").prop("checked")) {
            return "url";
        }
        if ($("#ctl00_cph_CoPdf").prop("checked")) {
            return "pdf";
        }
    }
}

$(document).ready(function () {
     $('.RcPdfOrUrl').click(function () {
          var privacyPolicyFormat = this.children[0].value;
          switch (privacyPolicyFormat) {
              case "pdf":
                  $(".RcPrivacyPdfUpload").show();
                  $(".RcPrivacyUrl").hide();
                  $("#ctl00_cph_RcUrl").prop('checked', false);
                  $("#ctl00_cph_RcPdf").prop('checked', true);
                  break;
              case "url":
                  $(".RcPrivacyPdfUpload").hide();
                  $(".RcPrivacyUrl").show();
                  $("#ctl00_cph_RcPdf").prop('checked', false)
                  $("#ctl00_cph_RcUrl").prop('checked', true);
                  break;
          }
     });
    $('.CoUrlOrPdf').click(function () {
        var privacyPolicyFormat = this.children[0].value;
        switch (privacyPolicyFormat) {
            case "pdf":
                $(".CoPrivacyPdfUpload").show();
                $(".CoPrivacyUrl").hide();
                $("#ctl00_cph_CoUrl").prop('checked', false);
                $("#ctl00_cph_CoPdf").prop('checked', true);
                break;
            case "url":
                $(".CoPrivacyPdfUpload").hide();
                $(".CoPrivacyUrl").show();
                $("#ctl00_cph_CoPdf").prop('checked', false)
                $("#ctl00_cph_CoUrl").prop('checked', true);
                break;
        }
    });
})

$(document).on('change', '#ctl00_cph_fileUpload', function (val, e) {
    var fileInput = document.getElementById("ctl00_cph_fileUpload");
    if (fileInput && fileInput.files.length > 0) {
        var fileType = fileInput.files[0].type;
        var fileSize = fileInput.files[0].size;

        if (fileType !== "application/pdf") {
            document.getElementById("ctl00_cph_fileUpload").value = "";
            document.getElementById("ctl00_cph_lblValidationError").textContent = "The privacy policy must be a PDF.";
        }
        else if ((fileSize / 1048576) > 20) {
            document.getElementById("ctl00_cph_fileUpload").value = "";
            document.getElementById("ctl00_cph_lblValidationError").textContent = "The privacy policy must be 20MB or less.";
        }
        else {
            document.getElementById("ctl00_cph_lblValidationError").textContent = "";
        }
    }
    else {
        document.getElementById("ctl00_cph_lblValidationError").textContent = "";
    }
});

function uploadPolicyOkClick() {
    var fileInput = document.getElementById("ctl00_cph_fileUpload");
    if (fileInput && fileInput.files.length > 0) {
        $find('pnlUploadConfirm').show();
    }
    else {
        $find('pnlUpload').hide();
    }
    return false;
}

function uploadPolicyCancelClick() {
    $find('pnlUpload').hide();
    clearUploadField();
    return false;
}

function uploadConfirmPolicyYesClick(policyType) {
    try {
        ShowLoading('Loading...');
        var fileInput = document.getElementById("ctl00_cph_fileUpload");
        var reader = new FileReader();
        var fileOrUrl = getPrivacyPolicyFormat(policyType);
        var url = "";
        if (policyType === 2) {
            url = $('#ctl00_cph_CoPrivacyInputUrl').val();
        }
        else {
            url = $('#ctl00_cph_RcPrivacyInputUrl').val();
        }

        reader.onload = function () {
            if (fileOrUrl === "pdf") {
                var requestData = {
                    'policyType': encodeURI(CurrentPolicyType),
                    'locationId': encodeURI(CurrentLocationID),
                    'filename': encodeURI(fileInput.files[0].name),
                    'fileString': encodeURI(this.result),
                    'fileOrUrl': encodeURI(fileOrUrl),
                    'url': encodeURI(url)
                };
            }
            else if (fileOrUrl === "url") {
                var requestData = {
                    'policyType': encodeURI(CurrentPolicyType),
                    'locationId': encodeURI(CurrentLocationID),
                    'filename': encodeURI(""),
                    'fileString': encodeURI(this.result),
                    'fileOrUrl': encodeURI(fileOrUrl),
                    'url': encodeURI(url)
                };
            }

            $.post("../SystemManagement/LocationService.asmx/uploadPrivacyPolicy", requestData).done(function (data) {
                try {
                    var filename = document.getElementById("ctl00_cph_fileUpload").files[0].name;
                    setPrivacyPolicyFields(CurrentPolicyType, true, filename);
                    hideUploadDialogs();
                } catch (e) {
                    window.console && console.log(e);
                    HideLoading();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                window.console && console.log("Request Failed: " + err);
                hideUploadDialogs();
            });
        }
        if (fileOrUrl === "pdf") {
            reader.readAsDataURL(fileInput.files[0]);
        }
        else {
            reader.readAsDataURL(new Blob([""]));
        }
    } catch (e) {
        window.console && console.log(e);
        hideUploadDialogs();
    }

    return false;
}

function hideUploadDialogs() {
    $find('pnlUpload').hide();
    $find('pnlUploadConfirm').hide();
    clearUploadField();
    HideLoading();
}

function uploadConfirmPolicyNoClick() {
    $find('pnlUpload').show();
    $find('pnlUploadConfirm').hide();
    return false;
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

function viewPolicyClick(policyType) {
    try {
        ShowLoading('Loading...');
        var requestData = {
            'policyType': encodeURI(policyType),
            'locationId': encodeURI(CurrentLocationID)
        };

        $.get("../SystemManagement/LocationService.asmx/viewPrivacyPolicy", requestData).done(function (data) {
            try {
                var blob = dataURLtoBlob($(data).first().text());
                var link = window.URL.createObjectURL(blob);
                window.open(link, '_blank');
            } catch (e) {
                window.console && console.log(e);
            } finally {
                HideLoading();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            window.console && console.log("Request Failed: " + err);
            HideLoading();
        });
    } catch (e) {
        window.console && console.log(e);
        HideLoading();
    }

    return false;
}

function deletePolicyClick(policyType) {
    CurrentPolicyType = policyType;
    $find('pnlDeleteConfirm').show();
    return false;
}

function deleteConfirmPolicyYesClick() {
    try {
        ShowLoading('Loading...');
        var requestData = {
            'policyType': encodeURI(CurrentPolicyType),
            'locationId': encodeURI(CurrentLocationID)
        };

        $.post("../SystemManagement/LocationService.asmx/deletePrivacyPolicy", requestData).done(function (data) {
            $find('pnlDeleteConfirm').hide();
            setPrivacyPolicyFields(CurrentPolicyType, false, '');
            HideLoading();
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            window.console && console.log("Request Failed: " + err);
            HideLoading();
        });
    } catch (e) {
        window.console && console.log(e);
        HideLoading();
    }

    return false;
}

function deleteConfirmPolicyNoClick() {
    $find('pnlDeleteConfirm').hide();
    return false;
}

function clearUploadField() {
    document.getElementById("ctl00_cph_fileUpload").value = "";
}

function setPrivacyPolicyFields(policyType, visible, filenameText) {
    if (policyType === 2) {
        document.getElementById("ctl00_cph_lblCompanyFileName").textContent = visible ? filenameText : 'No file has been uploaded.';
        document.getElementById("ctl00_cph_btnCompanyView").style.display = visible ? '' : 'none';
        document.getElementById("ctl00_cph_btnCompanyDelete").style.display = visible ? '' : 'none';
    }
    else if (policyType === 3) {
        document.getElementById("ctl00_cph_lblRCFileName").textContent = visible ? filenameText : 'No file has been uploaded.';
        document.getElementById("ctl00_cph_btnRCView").style.display = visible ? '' : 'none';
        document.getElementById("ctl00_cph_btnRCDelete").style.display = visible ? '' : 'none';
    }
}

// External Ids
function addExternalId() {
    var tempArray = ViewModels.externalids();
    tempArray.push({
        Vedorlocationid: "",
        Description: "",
        ThirdPartyTypeId: 1
    });
    ViewModels.externalids(tempArray);
}

function deleteExternalId(obj) {
    var tempArray = ViewModels.externalids();
    var deleteArray = tempArray.splice(tempArray.indexOf(obj), 1);
    ViewModels.externalids(tempArray);

    if (deleteArray[0]["TargetVedorlocationid"]) {
        var deleteItem = deleteArray[0];
        deleteItem["Vedorlocationid"] = "";
        ViewModels.externalidsdelete.push(deleteItem);
    }
}

function checkExternalIdsPanelIsValid(saveFunction) {
    ShowLoading('Validating External Id changes...');
    var isPanelValid = true;
    var alphanumericExp = /^[0-9a-zA-Z]+$/;
    var uniqueIds = [];

    // Validate individual fields
    ViewModels.externalids().forEach(function (item) {
        if (item.Vedorlocationid === "") {
            isPanelValid = false;
            toastr.error("External Id missing from a row", "Required Field");
            return;
        } else if (uniqueIds.indexOf(item.Vedorlocationid) > -1) {
            isPanelValid = false;
            toastr.error(item.Vedorlocationid + " ExternalId has a duplicate entry", "Required Field");
        } else if (!item.Vedorlocationid.match(alphanumericExp)) {
            isPanelValid = false;
            toastr.error(item.Vedorlocationid + " is not a valid id, external ids must be alphanumeric with no spaces or special characters.", "Validation Error");
            return;
        }
        uniqueIds.push(item.Vedorlocationid);

        if (item.Description === "") {
            isPanelValid = false;
            toastr.error(item.Vedorlocationid + " is missing a description.", "Required Field");
        }

    });

    // Server call to validate unique external ids
    if (isPanelValid) {
        var posturl = '../SystemManagement/LocationService.asmx/ValidateExternalIds';
        var postData = {
            'locationid': CurrentLocationID,
            'sdata': JSON.stringify(uniqueIds)
        };

        $.post(posturl, postData).done(function (response) {
            var respData = JSON.parse($(response).text());
            if (respData.length > 0) {
                isPanelValid = false;
                var errString = "Duplicate external ids found in system: "
                respData.forEach(function (id) { errString += id; });
                toastr.error(errString, "Validation Failure");
            }
            HideLoading();
            if (isPanelValid && saveFunction) {
                saveFunction();
            }
        }).fail(function () {
            toastr.error("There was an error validating external ids, please try again or contact Nextep support", "Validation Failure");
            window.console && console.log('fail validating external ids');
            HideLoading();
        });
    }
    else {
        HideLoading();
    }
}

function saveExternalIdsPanel() {
    ShowLoading('Saving External Id changes...');
    var panel = 'externalids';
    var posturl = '../SystemManagement/LocationService.asmx/UpdateExternalIds';
    var postArray = ViewModels.externalids().concat(ViewModels.externalidsdelete);
    var postData = {
        'customer': CurrentCustomerID,
        'location': CurrentLocationID,
        'panel': panel,
        'sdata': JSON.stringify(postArray)
    };

    $.post(posturl, postData).done(function () {
        UnloadPanelHelper(panel).done(function () {
            $('#' + panel).fadeOut(function () {
                $('#mysystemmenu').fadeIn();
            });
            HideLoading();
            window.location.reload();
        }).fail(function () {
            window.console && console.log('fail unloading panel: ' + panel);
            toastr.error("An Error happened, Please try a refresh or contact Nextep", "Critical Error!");
            HideLoading();
            window.location.reload();
        });
    }).fail(function () {
        window.console && console.log('fail saving: ' + panel);
        HideLoading();
    });
    HideLoading();
}

function submitExternalIdsPanel() {
    checkExternalIdsPanelIsValid(saveExternalIdsPanel);
    return false;
}

function getTenderImageData() {
    var selectList = {};
    $('select', $('#tendersimages')).each(function () {
        var imgSelect = $(this).prop("id");
        var itemIndex = $(this).prop("selectedIndex");
        selectList[imgSelect] = itemIndex;
    })
    return selectList;
}