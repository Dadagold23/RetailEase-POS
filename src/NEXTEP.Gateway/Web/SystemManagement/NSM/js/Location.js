/// <reference path="Libs/cookies.js" />
/// <reference path="Libs/jquery-1.10.2.min.js" />
/// <reference path="Libs/jquery.validate.min.js" />
/// <reference path="../../../Scripts/knockout-3.1.0.js" />
/// <reference path="../../../Scripts/knockout.mapping-latest.debug.js" />
/// <reference path="Libs/sammy.js" />


var ApplicationController = 'LocationService.asmx';

var ViewModels = {
    hoursofoperation: {},
    dmdredundancy: {},
    general: {},
    language: {},
    onlineordering: {},
    ordergovernor: {},
    osm: {},
    receipt: {},
    salestax: {},
    storeinfo: {},
    tenders: {},
    userinterface: {},
    posbuttons: {},
    posalert: {},
    mealtimes: {}
};

var InitXMLLookups = function () {
	return $.Deferred(function (def) {
		if (DBType === 'Foundation') {
		    HandleSalesTax();
		} else {
			// do nothing for now.
		}
        def.resolve();
    }).promise();
};

var HandleSalesTax = function(){
    ViewModels.salestax.compSalestax = ko.computed({
        read: function () {
            return (ViewModels.salestax.salestax() * 100).toFixed(3);
        },
        write: function (val) {
            if (val > 0) {
                ViewModels.salestax.salestax(((val * 1 ).toFixed(3) / 100).toFixed(5));
            } else {
                ViewModels.salestax.salestax(0);
            }
        }
    });

    ViewModels.salestax.compSalestax2 = ko.computed({
        read: function () {
            return (ViewModels.salestax.salestax2() * 100).toFixed(3);
        },
        write: function (val) {
            if (val > 0) {
                ViewModels.salestax.salestax2(((val * 1).toFixed(3) / 100).toFixed(5));
            } else {
                ViewModels.salestax.salestax2(0);
            }
        }
    });

    ViewModels.salestax.compSalestax3 = ko.computed({
        read: function () {
            return (ViewModels.salestax.salestax3() * 100).toFixed(3);
        },
        write: function (val) {
            if (val > 0) {
                ViewModels.salestax.salestax3(((val * 1).toFixed(3) / 100).toFixed(5));
            } else {
                ViewModels.salestax.salestax3(0);
            }
        }
    });

    ViewModels.salestax.compSalestax4 = ko.computed({
        read: function () {
            return (ViewModels.salestax.salestax4() * 100).toFixed(3);
        },
        write: function (val) {
            if (val > 0) {
                ViewModels.salestax.salestax4(((val * 1).toFixed(3) / 100).toFixed(5));
            } else {
                ViewModels.salestax.salestax4(0);
            }
        }
    });

    // set the sales tax names(labels), if they are different in the database
    GetLocationSalesTaxNames();
}
function getHasEditPermissions() {
    $.ajax({
        type: "POST",
        url: "../../../Default.aspx/HasEditPermissions",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            var data = result.d;
            if (data == 'true') {
                $("#divDisplaysavepayment").css("visibility", "visible");
            }
            else {
                $("#divDisplaysavepayment").css("visibility", "hidden");
            }
            return;
        }
    });
}
var BindViewModels = function () {
    return $.Deferred(function (def) {
        try {

            if (DBType === 'Foundation') {

                ko.applyBindings(ViewModels.dmdredundancy, document.getElementById('dmdredundancy'));
                ViewModelValidators.dmdredundancy = $('#dmdredundancy form').validate();
                ViewModelDirtyFlags.dmdredundancy = ko.dirtyFlag(ViewModels.dmdredundancy, 'dmdredundancy');


                ko.applyBindings(ViewModels.language, document.getElementById('language'));
                ViewModelValidators.language = $('#language form').validate();
                ViewModelDirtyFlags.language = ko.dirtyFlag(ViewModels.language, 'language');

                ko.applyBindings(ViewModels.ordergovernor, document.getElementById('ordergovernor'));
                ViewModelValidators.ordergovernor = $('#ordergovernor form').validate();
                ViewModelDirtyFlags.ordergovernor = ko.dirtyFlag(ViewModels.ordergovernor, 'ordergovernor');

                ko.applyBindings(ViewModels.osm, document.getElementById('osm'));
                ViewModelValidators.osm = $('#osm form').validate();
                ViewModelDirtyFlags.osm = ko.dirtyFlag(ViewModels.osm, 'osm');

                ko.applyBindings(ViewModels.salestax, document.getElementById('salestax'));
                ViewModelValidators.salestax = $('#salestax form').validate();
                ViewModelDirtyFlags.salestax = ko.dirtyFlag(ViewModels.salestax, 'salestax');

                HandleGenericTenderSettings();
                ko.applyBindings(ViewModels.tenders, document.getElementById('tenders'));
                ViewModelValidators.tenders = $('#tenders form').validate();
                ViewModelDirtyFlags.tenders = ko.dirtyFlag(ViewModels.tenders, 'tenders');


                ko.applyBindings(ViewModels.posbuttons, document.getElementById('posbuttons'));
                ViewModelValidators.posbuttons = $('#posbuttons form').validate();
                ViewModelDirtyFlags.posbuttons = ko.dirtyFlag(ViewModels.posbuttons, 'posbuttons');

                ko.applyBindings(ViewModels.posalert, document.getElementById('posalert'));
                ViewModelValidators.posalert = $('#posalert form').validate();
                ViewModelDirtyFlags.posalert = ko.dirtyFlag(ViewModels.posalert, 'posalert');

                ko.applyBindings(ViewModels.mealtimes, document.getElementById('mealtimes'));
                ViewModelValidators.mealtimes = $('#mealtimes form').validate();
                ViewModelDirtyFlags.mealtimes = ko.dirtyFlag(ViewModels.mealtimes, 'mealtimes');
            }


            ko.applyBindings(ViewModels.hoursofoperation, document.getElementById('hoursofoperation'));
            ViewModelValidators.hoursofoperation = $('#hoursofoperation form').validate();
            ViewModelDirtyFlags.hoursofoperation = ko.dirtyFlag(ViewModels.hoursofoperation, 'hoursofoperation');

            ko.applyBindings(ViewModels.general, document.getElementById('general'));
            ViewModelValidators.general = $('#general form').validate();
            ViewModelDirtyFlags.general = ko.dirtyFlag(ViewModels.general, 'general');

            LoadCustomOrderTypeNamesFromCookie();
            ko.applyBindings(ViewModels.onlineordering, document.getElementById('onlineordering'));          
            ViewModelValidators.onlineordering = $('#onlineordering form').validate();
            ViewModelDirtyFlags.onlineordering = ko.dirtyFlag(ViewModels.onlineordering, 'onlineordering');

            ko.applyBindings(ViewModels.receipt, document.getElementById('receipt'));
            ViewModelValidators.receipt = $('#receipt form').validate();
            ViewModelDirtyFlags.receipt = ko.dirtyFlag(ViewModels.receipt, 'receipt');

            ko.applyBindings(ViewModels.storeinfo, document.getElementById('storeinfo'));
            ViewModelValidators.storeinfo = $('#storeinfo form').validate();
            ViewModelDirtyFlags.storeinfo = ko.dirtyFlag(ViewModels.storeinfo, 'storeinfo');

            ko.applyBindings(ViewModels.userinterface, document.getElementById('userinterface'));
            ViewModelValidators.userinterface = $('#userinterface form').validate();
            ViewModelDirtyFlags.userinterface = ko.dirtyFlag(ViewModels.userinterface, 'userinterface');

            ko.applyBindings(ViewModelDirtyFlags, document.getElementById('submenu'));

            $('input,select').keypress(function (event) { return event.keyCode !== 13; });
            $('i.fa').tooltip();

            $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
            getHasEditPermissions();

            var perm = docCookies.getItem('isSysMg');
            var formControlsElem = document.getElementById('buttonsDiv');
            if (perm === 'true' && formControlsElem) {
                formControlsElem.removeAttribute('style');
            }

            def.resolve();

        } catch (e) {
            toastr.error(e.Message, "Binding Error!");
            window.console && console.log("Binding Error: " + e.message);
            $('.LoadingSpinner').remove(); //LoadingSpinner.stop();
            $('#ErrorPage').show();
            def.reject();
        }
    }).promise();
};

var CleanViewModel = function (vm) {
    var _counter = 0;
    switch (vm) {
        case 'hoursofoperation': break;
        case 'dmdredundancy': break;
        case 'general':
            _counter = 0;
            if (DBType === 'Foundation') {
                ko.utils.arrayForEach(ViewModels.general.gratuityamounts(), function (obj) {
                    if (obj !== undefined) {
                        if (obj['_destroy'] !== undefined) {
                            ViewModels.general.gratuityamounts.remove(obj);
                        } else {
                            obj.index(_counter);
                            _counter++;
                        }
                    }
                });

                ko.utils.arrayForEach(ViewModels.general.fundamounts(), function (obj) {
                    if (obj !== undefined) {
                        if (obj['_destroy'] !== undefined) {
                            ViewModels.general.fundamounts.remove(obj);
                        } else {
                            obj.index(_counter);
                            _counter++;
                        }
                    }
                });
            }
            break;
        case 'language': break;
        case 'posalert': break;
        case 'onlineordering': break;
        case 'ordergovernor': break;
        case 'osm': break;
        case 'receipt': break;
        case 'salestax':
            // set the sales tax names(labels) in the database
            SaveLocationSalesTaxNames();
            break;
        case 'storeinfo': break;
        case 'tenders': break;
        case 'userinterface':
            _counter = 0;
            ko.utils.arrayForEach(ViewModels.userinterface.splashes(), function (splash) {
                if (splash !== undefined) {
                    if (splash['_destroy'] !== undefined) {
                        ViewModels.userinterface.splashes.remove(splash);
                    } else {
                        splash.index(_counter);
                        _counter++;

                        var _subCounter = 0;
                        //splash text
                        ko.utils.arrayForEach(splash.data.splashtext(), function (obj) {
                            if (obj !== undefined) {
                                if (obj['_destroy'] !== undefined) {
                                    splash.data.splashtext.remove(obj);
                                } else {
                                    obj.index(_counter);
                                    _counter++;
                                }
                            }
                        });

                        _subCounter = 0;
                        //splash action themes
                        ko.utils.arrayForEach(splash.data.splashactionthemes(), function (obj) {
                            if (obj !== undefined) {
                                if (obj['_destroy'] !== undefined) {
                                    splash.data.splashactionthemes.remove(obj);
                                } else {
                                    obj.index(_counter);
                                    _counter++;
                                }
                            }
                        });

                        _subCounter = 0;
                        //splashactionlanguages
                        ko.utils.arrayForEach(splash.data.splashactionlanguages(), function (obj) {
                            if (obj !== undefined) {
                                if (obj['_destroy'] !== undefined) {
                                    splash.data.splashactionlanguages.remove(obj);
                                } else {
                                    obj.index(_counter);
                                    _counter++;
                                }
                            }
                        });
                    }
                }
            });
            break;
        case 'posbuttons': break;
        case 'mealtimes': break;
    }

    ViewModelDirtyFlags[vm].restOriginalData(ViewModels[vm]);
};


var oGratuityAmount = function () {
    return {
        index: ko.observable('_new'),
        data: {
            percent: ko.observable('')
        }
    };
};

var oSplash = function () {
    return {
        index: ko.observable('_new'),
        data: {
            splashid: ko.observable(''),
            align: ko.observable(''),
            resolution: ko.observable(''),
            animation: ko.observable(''),
            header: ko.observable(''),
            footer: ko.observable(''),
            startorderenabled: ko.observable(''),
            startorderbuttonid: ko.observable(''),
            futureorderenabled: ko.observable(''),
            futureorderbuttonid: ko.observable(''),
            cardswipeenabled: ko.observable(''),
            cardswipeuseashash: ko.observable(''),
            adminswipeenabled: ko.observable(''),
            posorderscanenabled: ko.observable(''),
            playanimationenabled: ko.observable(''),
            playanimationbuttonid: ko.observable(''),
            loginenabled: ko.observable(''),
            loginbuttonid: ko.observable(''),
            clockinenabled: ko.observable(''),
            clockinbuttonid: ko.observable(''),
            clockoutenabled: ko.observable(''),
            clockoutbuttonid: ko.observable(''),
            barcodescanenabled: ko.observable(''),
            barcodescanmenu: ko.observable(''),
            generictenderid: ko.observable(''),
            loyaltytenderid: ko.observable(''),

            splashtext: ko.observableArray(),
            splashactionthemes: ko.observableArray(),
            splashactionlanguages: ko.observableArray()
        }
    };
};

var oSplashText = function () {
    return {
        index: ko.observable('_new'),
        data: {
            sequence: ko.observable(''),
            message: ko.observable(''),
            showlogo: ko.observable(false)
        }
    };
};

var oSplashActionTheme = function () {
    return {
        index: ko.observable('_new'),
        data: {
            themeid: ko.observable(''),
            enabled: ko.observable(false),
            buttonid: ko.observable('')
        }
    };
};

var oSplashActionLanguage = function () {
    return {
        index: ko.observable('_new'),
        data: {
            languageid: ko.observable(''),
            enabled: ko.observable(false),
            buttonid: ko.observable('')
        }
    };
};

var addGratuity = function () {
    ViewModels.general.gratuityamounts.push(oGratuityAmount());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
};

var removeGratuity = function (ammount) {
    if (ammount.index() === '_new') {
        ViewModels.general.gratuityamounts.remove(ammount);
    } else {
        ViewModels.general.gratuityamounts.destroy(ammount);
    }
};

var oMealTime = function (daypartName) {
    return {
        index: ko.observable('_new'),
        data: {
            mealtimesdaypart: ko.observable(daypartName),
            mealtimesequiv: ko.observable('')
        }
    };
};

var oODSMessage = function (orderTypeInt, orderTypeName) {
    return {
        index: ko.observable('_new'),
        data: {
            msgordertype: ko.observable(orderTypeInt),
            msgsmsmessage: ko.observable(''),
            msgemailsubject: ko.observable(''),
            msgemailbody: ko.observable(''),
            msgordertypename: ko.observable(orderTypeName),
            msgassignlocker: ko.observable(false),
			msgpushnotification: ko.observable('')
        }
    };
};

var oOMSOrderTypeCustomColors = function (orderTypeInt, orderTypeName) {
    return {
        index: ko.observable('_new'),
        data: {
            ccordertypeid: ko.observable(orderTypeInt),
            ccordertypename: ko.observable(orderTypeName),
            cctextcolor: ko.observable('#ffffff'),
            ccbgcolor: ko.observable('#000000'),
        }
    };
};

var addOMSCustomColors = function (parent, event) {
    var orderTypeValue = $(event.target).prev('select').val();
    var orderTypeText = $("#customOrderTypeColorsDropdown option:selected").text();

    var found = false;
    var orderTypeInt = '-1';

    switch (orderTypeValue) {

        case 'DineIn':
            orderTypeInt = '0';
            break;
        case 'TakeOut':
            orderTypeInt = '1';
            break;
        case 'Delivery':
            orderTypeInt = '2';
            break;
        case 'DriveThru':
            orderTypeInt = '3';
            break;
        case 'customtype1':
            orderTypeInt = '101';
            break;
        case 'customtype2':
            orderTypeInt = '102';
            break;
        case 'customtype3':
            orderTypeInt = '103';
            break;
        case 'customtype4':
            orderTypeInt = '104';
            break;
        case 'customtype5':
            orderTypeInt = '105';
            break;
        case 'customtype6':
            orderTypeInt = '106';
            break;
        case 'customtype7':
            orderTypeInt = '107';
            break;
        case 'customtype8':
            orderTypeInt = '108';
            break;
        case 'customtype9':
            orderTypeInt = '109';
            break;
        case 'customtype10':
            orderTypeInt = '110';
            break;
        default:
            break;
    }

    $.each(ViewModels.posbuttons.omscustomcolorsbyordertype(), function (j, customcolors) {
        if (orderTypeInt === customcolors.data.ccordertypeid()) {
            if (customcolors['_destroy'] !== true) {
                found = true;
                return false;
            }
        }
    });

    if (!found) {
        ViewModels.posbuttons.omscustomcolorsbyordertype.push(oOMSOrderTypeCustomColors(orderTypeInt, orderTypeText));
    }
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
}

var removeOMSCustomColors = function (omscustomcolors) {
    if (omscustomcolors.index() === '_new') {
        ViewModels.posbuttons.omscustomcolorsbyordertype.remove(omscustomcolors);
    } else {
        ViewModels.posbuttons.omscustomcolorsbyordertype.destroy(omscustomcolors);
    }
};

var addODSCustomText = function (parent, event) {

    var orderTypeName = $(event.target).prev('select').val();
    var orderTypeText = $("#customOrderTypeDropdown option:selected").text();

    var found = false;
    var orderTypeInt = '-1';

    switch (orderTypeName) {

        case 'DineIn':
            orderTypeInt = '0';
            break;
        case 'TakeOut':
            orderTypeInt = '1';
            break;
        case 'Delivery':
            orderTypeInt = '2';
            break;
        case 'DriveThru':
            orderTypeInt = '3';
            break;
        case 'customtype1':
            orderTypeInt = '101';
            break;
        case 'customtype2':
            orderTypeInt = '102';
            break;
        case 'customtype3':
            orderTypeInt = '103';
            break;
        case 'customtype4':
            orderTypeInt = '104';
            break;
        case 'customtype5':
            orderTypeInt = '105';
            break;
        case 'customtype6':
            orderTypeInt = '106';
            break;
        case 'customtype7':
            orderTypeInt = '107';
            break;
        case 'customtype8':
            orderTypeInt = '108';
            break;
        case 'customtype9':
            orderTypeInt = '109';
            break;
        case 'customtype10':
            orderTypeInt = '110';
            break;
        default:
            break;
    }

    $.each(ViewModels.osm.odsmessages(), function (j, odsmessage) {
        if (orderTypeInt === odsmessage.data.msgordertype()) {
            if (odsmessage['_destroy'] !== true) {
                found = true;
                return false;
            }
        }
    });

    if (!found) {
        ViewModels.osm.odsmessages.push(oODSMessage(orderTypeInt, orderTypeText));
    }
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
};

var addMealTime = function (parent, event) {
    var daypartName = $(event.target).prev('select').val();

    var found = false;

    $.each(ViewModels.mealtimes.mealtimes(), function (j, mealtime) {

        if (daypartName === mealtime.data.mealtimesdaypart()) {
            if (mealtime['_destroy'] !== true) {
                found = true;
                return false;
            }
        }
    });

    if (!found) {
        ViewModels.mealtimes.mealtimes.push(oMealTime(daypartName));
    }
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
};

var removeMealTime = function (mealTime) {
    if (mealTime.index() === '_new') {
        ViewModels.mealtimes.mealtimes.remove(mealTime);
    } else {
        ViewModels.mealtimes.mealtimes.destroy(mealTime);
    }
};

var removeODSMessage = function (odsMessage) {
    if (odsMessage.index() === '_new') {
        ViewModels.osm.odsmessages.remove(odsMessage);
    } else {
        ViewModels.osm.odsmessages.destroy(odsMessage);
    }
};

//#region Knockout Help
    /*Notes: see Location.Data for binding a static ko array for UI. example loyaltytenderidtypes: [ ]
     So you are here to add a new application settings hope this bit of information will help along the way.
        * Add the new settings requirements to the application settings file. Note the structure in this file. example: loyaltytendertypearray
        * see the parameter in this file: ViewModels.tenders.loyaltytendertypearray. The application-settings file is dynamically created at runtime - read as xml, convert to json to vm.
          notes on my take on the way it works:
              ViewModels - is the dynamically created application settings file;
              ViewModels{tenders} - is a panel in the a application settings file;
              {loyaltytendertypearray} is the new array setting in the application settings file;
        * Create the ko object to represent the new application settings - this sample has an array with additional properties - see oLoyaltyTenderType.
        * Create the ko object to represent the UI user input for the new settings via application (view model) ko bindings -  see  LoyaltyTenderIdViewModel
        * Create the add/delete functions.
        * Create the UI html - bind the User input to the ko view model (LoyaltyTenderIdViewModel) see Location.html
        * Create the UI html - bind to the new setting array and ko.objects. for adding items to an array and displaying it back to the UI -
        * Correct spelling of the properties/bindings (need to match to bind correctly).
        * If you find a cleaner way, feel free to remove/update/add these notes.
        * Good luck. Hope this speeds up the process.
     */
//#endregion

//#region Loyalty Tender global items

const _maxLoyaltyTenderCnt = 10;

function UpdateTenderTitle(tenderId) {
    return 'Tender ID: ' + tenderId();
}
//#endregion

// #region Loyalty 1 Tender Types 

//ko.binding for loyalty 1 tender UI input - example html: <input type="text" id="loyaltytenderid" data-bind="value: LoyaltyTenderIdViewModel.id" maxlength="20" />
var LoyaltyTenderIdViewModel = {
    id: '',
    enable: true,
    type: '',
    name: '',
    taxexempt: false
};

//ko reset the vm bound to UI. also reset UI controls. Not sure on why the binding is not resetting the controls.
function ResetLoyaltyTenderTypeObj() {
    LoyaltyTenderIdViewModel.id = '';
    LoyaltyTenderIdViewModel.type = '';
    LoyaltyTenderIdViewModel.enable = true;
    LoyaltyTenderIdViewModel.taxexempt = false;
    LoyaltyTenderIdViewModel.name = '';

    $('#loyaltytenderid').val('');
    $('#loyaltyenabledcb').prop('checked', true);
    $('#tendertypes').val('');
    $('#loyaltytendername').val('');
    $('#loyaltytaxexemptcb').prop('checked', false);
}

var addLoyaltyTenderType = function () {

    let loyaltyTenderTypeCnt = parseInt(ViewModels.tenders.loyaltytendertypearray().length);

    if (LoyaltyTenderIdViewModel.type === '') {
        return;
    }

    let found = false;
    $.each(ViewModels.tenders.loyaltytendertypearray(), function (k, tender) {

        if (LoyaltyTenderIdViewModel.id === tender.data.loyaltytenderid()) {
            found = true;
        }
    });

    if (loyaltyTenderTypeCnt < _maxLoyaltyTenderCnt && (!found)) {
        ViewModels.tenders.loyaltytendertypearray.push(oLoyaltyTenderType(LoyaltyTenderIdViewModel));
        ResetLoyaltyTenderTypeObj();
    }
};

var removeLoyaltyTenderType = function (loyaltyTenderType) {
    if (loyaltyTenderType.index() === "_new") {
        ViewModels.tenders.loyaltytendertypearray.remove(loyaltyTenderType);
    } else {
        ViewModels.tenders.loyaltytendertypearray.destroy(loyaltyTenderType);
    }
};

//ko.binding to the array element loyaltytendertypearray from the application-settings file. each property is in the file - example <setting id="loyaltytenderid" ...... />
var oLoyaltyTenderType = function (loyaltytendertype) {
    return{
        index: ko.observable('_new'),
        data: {
            loyaltytenderid: ko.observable(loyaltytendertype.id),
            loyaltyenable: ko.observable(loyaltytendertype.enable),
            loyaltytendertype: ko.observable(loyaltytendertype.type),
            loyaltytendername: ko.observable(loyaltytendertype.name),
            loyaltytaxexempt: ko.observable(loyaltytendertype.taxexempt)
        }
    };
};

// #endregion


// #region Loyalty 2 Tender Types

var Loyalty2TenderIdViewModel = {
    id: '',
    enable: true,
    type: '',
    name: '',
    taxexempt: false
};
function ResetLoyalty2TenderTypeObj() {
    Loyalty2TenderIdViewModel.id = '';
    Loyalty2TenderIdViewModel.type = '';
    Loyalty2TenderIdViewModel.enable = true;
    Loyalty2TenderIdViewModel.taxexempt = false;
    Loyalty2TenderIdViewModel.name = '';

    $('#loyalty2tenderid').val('');
    $('#loyalty2enabledcb').prop('checked', true);
    $('#tender2types').val('');
    $('#loyalty2tendername').val('');
    $('#loyalty2taxexemptcb').prop('checked', false);
}

var addLoyalty2TenderType = function () {

    let loyalty2TenderTypeCnt = parseInt(ViewModels.tenders.loyalty2tendertypearray().length);

    if (Loyalty2TenderIdViewModel.type === '') {
        return;
    }

    let found = false;
    $.each(ViewModels.tenders.loyalty2tendertypearray(), function (k, tender) {

        if (Loyalty2TenderIdViewModel.id === tender.data.loyalty2tenderid()) {
            found = true;
        }
    });

    if (loyalty2TenderTypeCnt < _maxLoyaltyTenderCnt && (!found)) {
        ViewModels.tenders.loyalty2tendertypearray.push(oLoyalty2TenderType(Loyalty2TenderIdViewModel));
        ResetLoyalty2TenderTypeObj();
    }
};

var removeLoyalty2TenderType = function (loyalty2TenderType) {
    if (loyalty2TenderType.index() === "_new") {
        ViewModels.tenders.loyalty2tendertypearray.remove(loyalty2TenderType);
    } else {
        ViewModels.tenders.loyalty2tendertypearray.destroy(loyalty2TenderType);
    }
};

var oLoyalty2TenderType = function (loyalty2tendertype) {
    return {
        index: ko.observable('_new'),
        data: {
            loyalty2tenderid: ko.observable(loyalty2tendertype.id),
            loyalty2enable: ko.observable(loyalty2tendertype.enable),
            loyalty2tendertype: ko.observable(loyalty2tendertype.type),
            loyalty2tendername: ko.observable(loyalty2tendertype.name),
            loyalty2taxexempt: ko.observable(loyalty2tendertype.taxexempt)
        }
    };
};


//#endregion

// External Tenders
var oExternalTender = function (index, type, name) {
    return {
        index: ko.observable('_new'),
        data: {
            issaved: ko.observable(true),
            exclusive: ko.observable(false),
            type: ko.observable(type),
            final: ko.observable(false),
            name: ko.observable(name),
            preauth: ko.observable(false),
            validate: ko.observable(false),
            validateasset: ko.observable("keyboard"),
            maxlength: ko.observable("5"),
            opendrawer: ko.observable(true),
            guestaccountlocaltypeid: ko.observable(""),
            kioskvalidate: ko.observable(false),
            kioskfund: ko.observable(false),
            allowoffline: ko.observable(false),
            fullamount: ko.observable(true),
            maxorderpercent: ko.observable("100"),
            printbalance: ko.observable(true),
            printrewardpointbalance: ko.observable(true),
            istaxexempt: ko.observable(false),
            mobilemanual: ko.observable(false),
            maskaccount: ko.observable(false),
            notpaidinkitchen: ko.observable(false),
            accountlength: ko.observable("0"),
            blankbarcodesentinal: ko.observable(false),
            usepricelevelatorder: ko.observable(false),
            promptforguestqty: ko.observable(false),
            excludelist: ko.observable(true),
            itemschecklist: ko.observableArray(),

            paymenttypedisplay: ko.observable(name)
        }
    };
};

var addExternalTenderOverflow = function (parent, event) {
    var genericTendersCount = parseInt(parent.systemgenerictenders().length);
    if (genericTendersCount >= 10 && genericTendersCount <= 29) {
        var found = false;
        var newExtTenderIndex = genericTendersCount + 1;
        var newExtTenderType = 'generictender' + newExtTenderIndex;
        var newExtTenderName = 'External Tender ' + newExtTenderIndex;
        $.each(parent.systemgenerictenders(), function (i, tender) {
            if (newExtTenderType === tender.data.type()) {
                if (tender['_destroy'] !== true) {
                    found = true;
                    return false;
                }
            }
        });
        if (!found) {
            parent.systemgenerictenders.push(oExternalTender(newExtTenderIndex, newExtTenderType, newExtTenderName));
        }
    }
    if (genericTendersCount >= 29) {
        // max external tenders reached, hide add button
        $(event.target).hide();
    }
};

var oFundAmount = function () {
    return {
        index: ko.observable('_new'),
        data: {
            value: ko.observable('')
        }
    };
};

var addFundAmount = function () {
    ViewModels.general.fundamounts.push(oFundAmount());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
};

var removeFundAmount = function (ammount) {
    if (ammount.index() === '_new') {
        ViewModels.general.fundamounts.remove(ammount);
    } else {
        ViewModels.general.fundamounts.destroy(ammount);
    }
};

var addSplash = function () {
    ViewModels.userinterface.splashes.push(oSplash());
    $('#splashes a.title').last().click();
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
};

var removeSplash = function (splashObject) {
    if (splashObject.index() === '_new') {
        ViewModels.userinterface.splashes.remove(splashObject);
    } else {
        ViewModels.userinterface.splashes.destroy(splashObject);
    }
};

var removeSplashText = function (splash) {
    if (this.index() === '_new') {
        splash.data.splashtext.remove(this);
    } else {
        splash.data.splashtext.destroy(this);
    }
};

var addSplashText = function (splash) {
    splash.data.splashtext.push(oSplashText());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
};

var removeSplashAction = function (splash) {
    if (this.index() === '_new') {
        splash.data.splashactionthemes.remove(this);
    } else {
        splash.data.splashactionthemes.destroy(this);
    }
};

var addSplashAction = function (splash) {
    splash.data.splashactionthemes.push(oSplashActionTheme());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
};

var removeSplashLanguage = function (splash) {
    if (this.index() === '_new') {
        splash.data.splashactionlanguages.remove(this);
    } else {
        splash.data.splashactionlanguages.destroy(this);
    }
};

var addSplashLanguage = function (splash) {
    splash.data.splashactionlanguages.push(oSplashActionLanguage());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();

};


//OloExternalTendermapping
var oOloExternalTendermap = function () {
    return {
        index: ko.observable("_new"),
        data: {
            tendername: ko.observable(""),
            olo: ko.observable("")
        }
    };
};

var oOloDiscountMap = function () {
    return {
        index: ko.observable("_new"),
        data: {
            discountname: ko.observable(""),
            olo: ko.observable("")
        }
    };
};

var oOloExternalOrdermap = function () {
    return {
        index: ko.observable("_new"),
        data: {
            ordertype: ko.observable(""),
            olo: ko.observable("")
        }
    };
};

var validatePrepTime = function () {
    var prepTime = Number((document.getElementById("preptimessagebasetime").value || 0)) * 60; //Convert to seconds. ;
    var warningTime = Number((document.getElementById("preptimessagewarningtime").value || 0));
    
    var warningLabel = document.getElementById("warningtimewarning");

    if (warningTime > prepTime) {
        //document.getElementById("preptimessagewarningtime").value = prepTime;
        warningLabel.style.visibility = "visible";
    }
    else {
        warningLabel.style.visibility = "hidden";
    }
}

var addOloExternalTendermap = function () {
    var map = oOloExternalTendermap();
    ViewModels.onlineordering.oloexternaltendermapping.push(map);
    $('#oloexternaltendermapping a.title').last().click();
    $("input.required, input.ip, input.unique, input.number, input.digit").focusout();


};

var removeOloExternalTendermap = function (oTendermap) {
    if (oTendermap.index() === "_new") {
        ViewModels.onlineordering.oloexternaltendermapping.remove(oTendermap);
    }
    else {
        ViewModels.onlineordering.oloexternaltendermapping.destroy(oTendermap);
    }
};

var addOloDiscountMap = function () {
    var map = oOloDiscountMap();
    ViewModels.onlineordering.olodiscountmapping.push(map);
    $('#olodiscouantmapping a.title').last().click();
    $("input.required, input.ip, input.unique, input.number, input.digit, input.domainnamelist").focusout();
};

var removeOloDiscountMap = function (oDiscountMap) {
    if(oDiscountMap.index() === "_new") {
        ViewModels.onlineordering.olodiscountmapping.remove(oDiscountMap);
    }
    else {
        ViewModels.onlineordering.olodiscountmapping.destroy(oDiscountMap);
    }
};


var addOloExternalOrdermap = function () {
    var map = oOloExternalOrdermap();
    ViewModels.onlineordering.oloexternalordermapping.push(map);
    console.log(map);
    $('#oloexternalordermapping a.title').last().click();
    $("input.required, input.ip, input.unique, input.number, input.digit, input.domainnamelist").focusout();
};

var removeOloExternalOrdermap = function (oOrdermap) {
    if (oOrdermap.index() === "_new") {
        ViewModels.onlineordering.oloexternalordermapping.remove(oOrdermap);
    }
    else {
        ViewModels.onlineordering.oloexternalordermapping.destroy(oOrdermap);
    }
};


var oGenericTenderItemCheck = function (row, name, value) {
    return {
        index: ko.observable("_new"),
        data: {
            row: ko.observable(row),
            a: ko.observable(name),
            v: ko.observable(value)
        }
    };
};

var addGenericTenderItemCheck = function (parent, event) {

    var found = false;
    var rowCount = 0;

    var errorLabel = $(event.target).siblings('label#exempitemswarning.error');
    var attrNameInput = $(event.target).siblings('input#exemptItemAttrName');
    var attrValueInput = $(event.target).siblings('input#exemptItemAttrVal');

    var newItemName = attrNameInput.val();
    var newItemValue = attrValueInput.val();

    //clear input boxes
    attrNameInput.val('');
    attrValueInput.val('');

    // create new item check and push into list if not found
    if ((newItemName !== undefined && newItemName.length > 0)
        && (newItemValue !== undefined && newItemValue.length > 0)) {

        errorLabel.attr("style", "visibility: hidden");
        rowCount = parseInt(parent.data.itemschecklist().length) + 1;
        $.each(parent.data.itemschecklist(), function (i, item) {
            if ((newItemName.trim().toLowerCase() === item.data.a().trim().toLowerCase()) &&
                (newItemValue.trim().toLowerCase() === item.data.v().trim().toLowerCase())) {
                if (item['_destroy'] !== true) {
                    found = true;
                    return false;
                }
            }
        });
        if (!found) {
            parent.data.itemschecklist.push(oGenericTenderItemCheck(rowCount, newItemName, newItemValue));
        }
    }
    else {
        errorLabel.attr("style", "visibility: visible");
    }
};

var removeGenericTenderItemList = function (genericTender) {
    if (confirm("Remove the attribute name / value from the list?")) {
        if (this.index() === '_new') {
            genericTender.data.itemschecklist.remove(this);
        } else {
            genericTender.data.itemschecklist.destroy(this);
        }
    }
};

var HandleGenericTenderSettings = function () {
    return $.Deferred(function (def) {

        $.each(MediaLookups.GenericTenders, function (j, locationGenericTender) {

            var found = false;

            $.each(ViewModels.tenders.systemgenerictenders(), function (i, genericTender) {

                if (locationGenericTender.paymenttype === genericTender.data.type()) {
                    found = true;
                }
            });

            if (!found) {

                var gtData = {
                    index: ko.observable('_new'),
                    data: {
                        type: ko.observable(locationGenericTender.paymenttype),
                        final: ko.observable(false),
                        name: ko.observable(locationGenericTender.name),
                        paymenttypedisplay: ko.observable(locationGenericTender.paymenttypedisplay),
                        preauth: ko.observable(false),
                        validate: ko.observable(false),
                        validateasset: ko.observable("keyboard"),
                        guestaccountlocaltypeid: ko.observable(""),
                        kioskvalidate: ko.observable(true),
                        validate: ko.observable(false),
                        excludelist: ko.observable(true),
                        itemschecklist: ko.observableArray(),
                        istaxexempt: ko.observable(false),
                        makeordertaxexempt: ko.observable(false)
                    }
                };

                ViewModels.tenders.systemgenerictenders().push(gtData);
            }

            var genericTendersCount = ViewModels.tenders.systemgenerictenders().length;

            if (genericTendersCount >= 30) {
                $("#locationAddExternalTenderButton").hide();
            }

        });




        def.resolve();
    }).promise();
};

var HandleOrderTypeSettings = function () {
    return $.Deferred(function (def) {

        $.each(MediaLookups.OrderTypes, function (j, locationOrderType) {
           var found = false;
            $.each(ViewModels.ordertype(), function (i, ordertype) {
                if (locationOrderType.ordertype === ordertype.data.type()) {
                    found = true;
                }
            });

            if (!found) {

                var gtData = {
                    index: ko.observable('_new'),
                    data: {
                        ordertype: ko.observable(locationOrderType.ordertype),
                        enabled: ko.observable(false),
                        name: ko.observable(locationOrderType.name),
                        ordertypedisplay: ko.observable(locationOrderType.ordertypedisplay)
                    }
                };
                ViewModels.ordertype().push(gtData);
            }
        });
        def.resolve();
    }).promise();
};

var GetGenericTendersInUse = function () {
    
    var whattoreturn = [];
        $.each(MediaLookups.GenericTenders, function (j, locationGenericTender) {
            if (locationGenericTender.paymenttype && locationGenericTender.name) {
                if (locationGenericTender.name.length > 0 && locationGenericTender.paymenttype.length > 0) {
                    whattoreturn.push(locationGenericTender);
                }
            }

        });
        return whattoreturn;
};

var GetDiscountsInUse = function () {
    var whattoreturn = [];
    $.each(MediaLookups.Discounts, function (j, locationDiscount) {
        if(locationDiscount.name) {
            whattoreturn.push(locationDiscount);
        }
    });

    return whattoreturn;
};

var GetGenericOrdersInUse = function () {

    var whattoreturn = [];
    $.each(MediaLookups.OrderTypes, function (j, locationGenericOrderType) {
        
        var isVisibleAndEnabled = (locationGenericOrderType && locationGenericOrderType.name && locationGenericOrderType.name.length > 0) === true;
        if (isVisibleAndEnabled) {
            whattoreturn.push(locationGenericOrderType);
        }
        

    });
    return whattoreturn;
};

var GetOrderTypesInUse = function () {
    var returnTypes = [];

    var dineInObj = {
        name: 'Dine-In',
        ordertype: 'DineIn'
    };
    returnTypes.push(dineInObj);

    var takeoutObj = {
        name: 'Take Out',
        ordertype: 'TakeOut'
    };
    returnTypes.push(takeoutObj);

    var deliveryObj = {
        name: 'Delivery',
        ordertype: 'Delivery'
    };
    returnTypes.push(deliveryObj);

    var driveThruObj = {
        name: 'Drive-Thru',
        ordertype: 'DriveThru'
    };
    returnTypes.push(driveThruObj);

    $.each(MediaLookups.OrderTypes, function (j, orderType) {
        if (orderType.name.length > 0) {
            returnTypes.push(orderType);
        }
    });

    return returnTypes;
};

var GetDayPartsInUse = function () {
    var whattoreturn = [];
    $.each(MediaLookups.DayParts, function (j, locationDayPart) {
        if (locationDayPart.daypart) {
            whattoreturn.push(locationDayPart);
        }
    });

    return whattoreturn;
};

// web service call to pull sales tax names/labels from the database
var GetLocationSalesTaxNames = function () {
    return $.Deferred(function (def) {
        var lookupurl = '../LocationService.asmx/getLocationSalesTax';
        var lookupdata = {
            'customer': CurrentCustomerID,
            'location': CurrentLocationID
        };

        $.get(lookupurl, lookupdata)
            .done(function (data) {
                var locationSalesTaxData = JSON.parse($(data).first().text());
                if (locationSalesTaxData !== null) {
                    $.each(locationSalesTaxData, function (j, locationSalesTax) {
                        // only update the sales tax name in system settings if it differs from the database
                        switch (locationSalesTax.salestaxenum) {
                            case '1':
                                if (locationSalesTax.salestaxname !== ViewModels.salestax.salestaxtext()) {
                                    ViewModels.salestax.salestaxtext(locationSalesTax.salestaxname);
                                }
                                break;
                            case '2':
                                if (locationSalesTax.salestaxname !== ViewModels.salestax.salestax2text()) {
                                    ViewModels.salestax.salestax2text(locationSalesTax.salestaxname);
                                }
                                break;
                            case '3':
                                if (locationSalesTax.salestaxname !== ViewModels.salestax.salestax3text()) {
                                    ViewModels.salestax.salestax3text(locationSalesTax.salestaxname);
                                }
                                break;
                            case '4':
                                if (locationSalesTax.salestaxname !== ViewModels.salestax.salestax4text()) {
                                    ViewModels.salestax.salestax4text(locationSalesTax.salestaxname);
                                }
                                break;
                            default:
                                break;
                        }
                    });
                }

                def.resolve();
            })
            .fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                window.console && console.log("Request Failed: " + err);
                def.reject();
            });
    }).promise();
};

var SaveLocationSalesTaxNames = function () {
    return $.Deferred(function (def) {
        var requesturl = '../LocationService.asmx/saveLocationSalesTax';
        var requestData;
        var salesTaxArr;

        // create sales tax array {enum, name}
        salesTaxArr = {
            '1': ViewModels.salestax.salestaxtext(),
            '2': ViewModels.salestax.salestax2text(),
            '3': ViewModels.salestax.salestax3text(),
            '4': ViewModels.salestax.salestax4text()
        };

        requestData = {
            'customer': CurrentCustomerID,
            'location': CurrentLocationID,
            'salestaxarr': JSON.stringify(salesTaxArr)
        };

        $.post(requesturl, requestData)
            .done(function (data) {
                var result = data.documentElement.innerHTML;
                if (result === "true") {
                    console.log("Location.js: SaveLocationSalesTaxNames called: Successfully updated the sales tax names in the database");
                } else {
                    console.log("Location.js: SaveLocationSalesTaxNames called: Failed to update the sales tax names in the database");
                }
                def.resolve();
            })
            .fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                window.console && console.log("Request Failed: " + err);
                def.reject();
            });
    }).promise();
};

var LoadCustomOrderTypeNamesFromCookie = function () {
    for (var t = 1; t < 11; t++) {
        var cookieData = docCookies.getItem("customtype" + t + "name");
        if (cookieData && cookieData.length > 0) {
            switch (t) {
                case 1:
                    ViewModels.onlineordering.customtype1name = cookieData;
                    break;
                case 2:
                    ViewModels.onlineordering.customtype2name = cookieData;
                    break;
                case 3:
                    ViewModels.onlineordering.customtype3name = cookieData;
                    break;
                case 4:
                    ViewModels.onlineordering.customtype4name = cookieData;
                    break;
                case 5:
                    ViewModels.onlineordering.customtype5name = cookieData;
                    break;
                case 6:
                    ViewModels.onlineordering.customtype6name = cookieData;
                    break;
                case 7:
                    ViewModels.onlineordering.customtype7name = cookieData;
                    break;
                case 8:
                    ViewModels.onlineordering.customtype8name = cookieData;
                    break;
                case 9:
                    ViewModels.onlineordering.customtype9name = cookieData;
                    break;
                case 10:
                    ViewModels.onlineordering.customtype10name = cookieData;
                    break;
            }
        }
    }
    
};

var colorUnfocus = function (vm, e) {
    this[$(e.target).attr('id')]($(e.target).val());
};

// This function was copied from menu management.
// It is used to force lower-case values without spaces on menu tag names.
var forceLowerCase = function (sender) {
    sender.value = sender.value.replace(" ", "").toLowerCase();
};

var TaxExemptCheck = function (parent) {
    var taxExempt = parent.data.istaxexempt();

    if (taxExempt === true) {
        parent.data.makeordertaxexempt(false);
    }
};
