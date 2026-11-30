/// <reference path="Libs/cookies.js" />
/// <reference path="Libs/jquery-1.10.2.min.js" />
/// <reference path="Libs/jquery.validate.min.js" />
/// <reference path="../../../Scripts/knockout-3.1.0.js" />
/// <reference path="../../../Scripts/knockout.mapping-latest.debug.js" />
/// <reference path="Libs/sammy.js" />


var ApplicationController = 'ServerService.asmx';

var PopupWindow = null;

var ViewModels = {
	locations: {},
	communication: {},
	creditcardprocessing: {},
	paymentprofiles: {},
	clients: {},
	paymentdevices: {},
	logging: {},
	importsettings: {},
	internetproxy: {},
	loyaltyinterface: {},
	lockerinterface: {},
	priceformula: {},
	serverprinter: {},
	posinterface: {},
	softwareupdates: {},
	sms: {},
	configSections: {}
};

var XMLLookups = {
	AvailableSplashScreens: ko.observableArray(),
	AssignedLocations: ko.observableArray(),
	PaymentProfiles: ko.observableArray(),
	Clients: ko.observableArray(),
	AvailableDiscounts: ko.observableArray()
};

var InitXMLLookups = function () {
	return $.Deferred(function (def) {
		if (DBType === 'Foundation') {
			$.when(
				LookupSlashScreens(),
				LookupLocations(),
				LookupPaymentProfiles(),
				LookupClients(),
				HandleImportSettings(),
				HandleClientSettings(),
				HandlePOSInterfaceSettings(),
				HandleWFMSettings(),
				HandleSoftwareUpdates(),
				LookupDiscounts()
			).done(function () {
				def.resolve();
			}).fail(function () {
				def.reject();
			});
		} else {
			$.when(
				LookupSlashScreens(),
				LookupLocations(),
				HandleImportSettings(),
				HandleClientSettings(),
				HandleSoftwareUpdates()
                //LookupDiscounts()
			).done(function () {
				def.resolve();
			}).fail(function () {
				def.reject();
			});
		}
	}).promise();
};

var ViewModelValidators = {};
var ViewModelDirtyFlags = {};

var SortLoyaltyTypes = function () {
	var interfaceTypes = ViewModelOptionsServer.loyaltyinterfacetypes;

	// move types array to a temp Array to sort
	var tmpArray = (function (arr) {
		var a = [];
		for (var i = 0, len = arr.length; i < len; i++)
			a.push(arr[i]);
		return a;
	})(interfaceTypes);

	// sort temp Array
	tmpArray.sort(function (a, b) {
		var aText = a.disp.toLowerCase();
		var bText = b.disp.toLowerCase();
		return aText < bText ? -1 : aText > bText ? 1 : 0;
	});

	// remove all items from original array 
	interfaceTypes.splice(0, tmpArray.length);
	

	// push None item to first item in array.
	var tmpItem = { disp: "None", val: "" };
	interfaceTypes.push(tmpItem);
	//fill our type array with our sorted array data. 
	for (var i = 0; i < tmpArray.length; i++) {
		if (tmpArray[i].disp != "None")
			interfaceTypes.push(tmpArray[i]);
	}
}

var BindViewModels = function () {
	return $.Deferred(function (def) {
		try {
			if (DBType === 'Foundation') {
				SortLoyaltyTypes();

				ko.applyBindings(ViewModels.creditcardprocessing, document.getElementById('creditcardprocessing'));
				ViewModelValidators.creditcardprocessing = $('#creditcardprocessing form').validate();
				ViewModelDirtyFlags.creditcardprocessing = ko.dirtyFlag(ViewModels.creditcardprocessing, 'creditcardprocessing');

				ko.applyBindings(ViewModels.paymentprofiles, document.getElementById('paymentprofiles'));
				ViewModelValidators.paymentprofiles = $('#paymentprofiles form').validate();
				HandleGenericTenderSettings();
				HandleAutoDiscountSettings();
				HandleOrderTypeAutoDiscountSettings();
				HandleTenderTypeAutoDiscountSettings();
				ViewModelDirtyFlags.paymentprofiles = ko.dirtyFlag(ViewModels.paymentprofiles, 'paymentprofiles');
				HandleOrderTypeSettings();
				//if adding properties to payment profiles you must add
				//the property to oPaymentProfiles near the bottom of this file
				//so the binding stays intact when a new payment profile is created
				AddMobileAppPaymentProfile();
				AddRemoveDiscount();
				AddRemoveOrderTypeDiscount();
				AddRemoveTenderTypeDiscount();
				AddRemoveOrderTypeFilter();

				ko.applyBindings(ViewModels.internetproxy, document.getElementById('internetproxy'));
				ViewModelValidators.internetproxy = $('#internetproxy form').validate();
				ViewModelDirtyFlags.internetproxy = ko.dirtyFlag(ViewModels.internetproxy, 'internetproxy');

				ko.applyBindings(ViewModels.loyaltyinterface, document.getElementById('loyaltyinterface'));
				ViewModelValidators.loyaltyinterface = $('#loyaltyinterface form').validate();
				ViewModelDirtyFlags.loyaltyinterface = ko.dirtyFlag(ViewModels.loyaltyinterface, 'loyaltyinterface');

				ko.applyBindings(ViewModels.lockerinterface, document.getElementById('lockerinterface'));
				ViewModelValidators.lockerinterface = $('#lockerinterface form').validate();
				ViewModelDirtyFlags.lockerinterface = ko.dirtyFlag(ViewModels.lockerinterface, 'lockerinterface');

				ko.applyBindings(ViewModels.priceformula, document.getElementById('priceformula'));
				ViewModelValidators.priceformula = $('#priceformula form').validate();
				ViewModelDirtyFlags.priceformula = ko.dirtyFlag(ViewModels.priceformula, 'priceformula');

				ko.applyBindings(ViewModels.posinterface, document.getElementById('posinterface'));
				ViewModelValidators.posinterface = $('#posinterface form').validate();
				ViewModelDirtyFlags.posinterface = ko.dirtyFlag(ViewModels.posinterface, 'posinterface');
				RevalidateOrderTypes();
				RevalidateOrderTypesv25();

				ko.applyBindings(ViewModels.logging, document.getElementById('logging'));
				ViewModelValidators.logging = $('#logging form').validate();
				ViewModelDirtyFlags.logging = ko.dirtyFlag(ViewModels.logging, 'logging');

				BindPaymentDeviceUniqueId();
				ko.applyBindings(ViewModels.paymentdevices, document.getElementById('paymentdevices'));
				ViewModelValidators.paymentdevices = $('#paymentdevices form').validate();
				ViewModelDirtyFlags.paymentdevices = ko.dirtyFlag(ViewModels.paymentdevices, 'paymentdevices');

			}

			ko.applyBindings(ViewModels.configSections, document.getElementById('configSections'));
			ViewModelValidators.configSections = $('#configSections form').validate();
			ViewModelDirtyFlags.configSections = ko.dirtyFlag(ViewModels.configSections, 'configSections');

			var configsectiondisplay = $('#configsectiondisplay');
			for (var x in ViewModels.configSections) {
				if (x.charAt(0) !== '_') {
					configsectiondisplay.append('<li>' + ViewModels.configSections[x]() + '</li>');
				}
			};

			ko.applyBindings(ViewModels.locations, document.getElementById('locations'));
			ViewModelValidators.locations = $('#locations form').validate();
			ViewModelDirtyFlags.locations = ko.dirtyFlag(ViewModels.locations, 'locations');

			ko.applyBindings(ViewModels.communication, document.getElementById('communication'));
			ViewModelValidators.communication = $('#communication form').validate();
			ViewModelDirtyFlags.communication = ko.dirtyFlag(ViewModels.communication, 'communication');

			ko.applyBindings(ViewModels.clients, document.getElementById('clients'));
			ViewModelValidators.clients = $('#clients form').validate({ ignore: ".ignore" });
			ViewModelDirtyFlags.clients = ko.dirtyFlag(ViewModels.clients, 'clients');

			ko.applyBindings(ViewModels.sms, document.getElementById('sms'));
			ViewModelValidators.sms = $('#sms form').validate();
			ViewModelDirtyFlags.sms = ko.dirtyFlag(ViewModels.sms, 'sms');

			ko.applyBindings(ViewModels.importsettings, document.getElementById('importsettings'));
			ViewModelValidators.importsettings = $('#importsettings form').validate();
			ViewModelDirtyFlags.importsettings = ko.dirtyFlag(ViewModels.importsettings, 'importsettings');

			ko.applyBindings(ViewModels.serverprinter, document.getElementById('serverprinter'));
			ViewModelValidators.serverprinter = $('#serverprinter form').validate();
			ViewModelDirtyFlags.serverprinter = ko.dirtyFlag(ViewModels.serverprinter, 'serverprinter');

			ko.applyBindings(ViewModels.softwareupdates, document.getElementById('softwareupdates'));
			ViewModelValidators.softwareupdates = $('#softwareupdates form').validate();
			ViewModelDirtyFlags.softwareupdates = ko.dirtyFlag(ViewModels.softwareupdates, 'softwareupdates');

			ko.applyBindings(ViewModelDirtyFlags, document.getElementById('submenu'));

			$('input,select').keypress(function (event) { return event.keyCode !== 13; });
			$('i.fa').tooltip();

			$('input.required, input.ip, input.unique, input.number, input.digit').focusout();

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

var HandleClientSettings = function () {
	return $.Deferred(function (def) {
		ko.utils.arrayForEach(ViewModels.clients.clients(), function (obj) {

			obj.originalId = ko.observable(obj.data.pcid());

			obj.ComputedPcType = ko.computed(function () {
				var pct = obj.data.pctype();
				var retval = '';
				ko.utils.arrayForEach(ViewModelOptionsServer.pctypes, function (subobj) {
					if (subobj.val === pct)
						retval = subobj.disp;
				});

				return retval;
			}, obj);
		});

		def.resolve();
	}).promise();
};

var paymentDeviceExists = function (paymentDevice) {
    if (ViewModels.paymentdevices.paymentdevice().length > 0)
    {
        var found = false;

        $.each(ViewModels.paymentdevices.paymentdevice(), function (k, paymentDeviceToFind) {
            if (paymentDevice === paymentDeviceToFind.data.paymentdevicelocationtype()) {
                found = true;
            }
        });
    }
    
    if (found) {
        return true;
    }
    else {
        return false;
    }
};

var getFreedomPayUrl = function () {
	if (ViewModels.paymentdevices.paymentdevice().length > 0) {
		var foundFCC = false;

		$.each(ViewModels.paymentdevices.paymentdevice(), function (k, paymentDeviceToFind) {
			if (paymentDeviceToFind.data.paymentdevicelocationtype() === 'NEXTEP.POP.Server.Payment.Device.FreedomPayFCC') {
				foundFCC = true;
			}
		});
	}

	if (foundFCC) {
		return 'http://127.0.0.1:1011';
	}
	else {
		return 'https://cs.freedompay.us/Freeway/Service.asmx';
	}
};

var HandleGenericTenderSettings = function () {
	return $.Deferred(function (def) {

		$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {

			$.each(MediaLookups.GenericTenders, function (indx, locationGenericTender) {

				var found = false;

				$.each(paymentProfile.data.generictenders(), function (j, genericTender) {

				    if (locationGenericTender.paymenttype === genericTender.data.paymenttype()) {
				        found = true;

				        $.each(DiscountsArray, function (indxdc, locationDiscounts) {

				            var founddiscount = false;

				            $.each(genericTender.data.discounts(), function (k, discount) {
				                
				                if (locationDiscounts.id === discount.data.id()) {
				                    founddiscount = true;
				                    discount.data.name(locationDiscounts.name);
				                    discount.data.value(locationDiscounts.value);
				                    discount.data.type(locationDiscounts.type);
				                    return false;
				                }

				            });

				        });
					}
				});

				if (!found) {

					var gtData = {
						index: ko.observable('_new'),
						data: {
							paymenttype: ko.observable(locationGenericTender.paymenttype),
							enabled: ko.observable(false),
							name: ko.observable(locationGenericTender.name),
							nextgenerictender: ko.observable(''),
							required: ko.observable(false),
							paymenttypedisplay: ko.observable(locationGenericTender.paymenttypedisplay),
                            discounts: ko.observableArray([])
						}
					};

					paymentProfile.data.generictenders.push(gtData);
				}
			});
            
			$.each(paymentProfile.data.generictenders(), function (h, genericTender) {

			    genericTender.removeDiscount = function (discount) {
			        if (discount.index() === '_new') {
			            genericTender.data.discounts.remove(discount);
			        } else {
			            genericTender.data.discounts.destroy(discount);
			        }
			    }
			});

			var genericTendersCount = paymentProfile.data.generictenders().length;

			if (genericTendersCount >= 30) {
				$("#serverAddExternalTenderButton").hide();
			}

		});

		def.resolve();
	}).promise();
};

var HandleOrderTypeSettings = function () {
    return $.Deferred(function (def) {
        $.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {
            $.each(MediaLookups.OrderTypes, function (indx, locationOrderType) {
                var found = false;
                $.each(paymentProfile.data.ppordertype(), function (j, ordertype) {
                    if (locationOrderType.ordertype === ordertype.data.ordertype()) {
                        found = true;
                        if (locationOrderType.visible == true) {
                            var newOrderType = new Object();
                            newOrderType.disp = locationOrderType.ordertypedisplay;
                            newOrderType.val = locationOrderType.ordertype;

                            var hasOrderTypeInList = ViewModelOptionsServer.posordertypes.map(function(x) {return x.val}).indexOf(newOrderType.val)>-1
                            if (!hasOrderTypeInList) {
                                ViewModelOptionsServer.posordertypes.push(newOrderType);
                            }
                        }
                    }
                });
                if (!found && locationOrderType.visible == true) {
                    var gtData = {
                        index: ko.observable('_new'),
                        data: {
                            ordertype: ko.observable(locationOrderType.ordertype),
                            enabled: ko.observable(false),
                            name: ko.observable(locationOrderType.name),
                            ordertypedisplay: ko.observable(locationOrderType.ordertypedisplay)
                        }
                    };
                    paymentProfile.data.ppordertype.push(gtData);
                }
            });
        });
        def.resolve();
    }).promise();
};

var oPosFilter = function (ppIndex) {
    return {
        index: ko.observable('_new'),
        data: {
            ordertypefilter: ko.observable('_NEW_')
        }
    };
};

var addPosFilter = function (parent) {
    parent.data.posfilter.push(oPosFilter(parent.index()));
    $('input.required, input.ip, input.unique, input.number').focusout();
    ViewModelValidators.paymentprofiles.form();
};

var removePosFilter = function (parent, data) {
    if (data.index() === '_new') {
        parent.data.posfilter.remove(data);
    } else {
        parent.data.posfilter.destroy(data);
    }
};

var HandleAutoDiscountSettings = function () {
    return $.Deferred(function (def) {

        $.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {

            $.each(DiscountsArray, function (indx, locationDiscounts) {

                var found = false;

                $.each(paymentProfile.data.discounts(), function (j, discount) {

                    if (locationDiscounts.id === discount.data.id()) {
                        found = true;
                        discount.data.name(locationDiscounts.name);
                        discount.data.value(locationDiscounts.value);
                        discount.data.type(locationDiscounts.type);
                        return false;
                    }
                });
            });
        });

        def.resolve();
    }).promise();
};

var AddRemoveDiscount = function () {
    return $.Deferred(function (def) {

        $.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {

            paymentProfile.removeDiscount = function (discount) {
                if (discount.index() === '_new') {
                    paymentProfile.data.discounts.remove(discount);
                } else {
                    paymentProfile.data.discounts.destroy(discount);
                }
            }

        });

        def.resolve();
    }).promise();
};


var BindPaymentDeviceUniqueId = function () {
    return $.Deferred(function (def) {

        $.each(ViewModels.paymentdevices.pdfpdevices(), function (i, paymentDevice) {

            paymentDevice.data.pdfpuniquename = ko.computed (

                 {
                     read: function () {
                         try {

                             var locid = paymentDevice.data.pdfplocationid();
                             var pcid = paymentDevice.data.pdfppcid();
                             var str = "";
                             if (locid && pcid) {
                                 str = locid + '-' + pcid;
                             }
                             if (!locid && pcid) {
                                 str = pcid;
                             }
                             if (locid && !pcid) {
                                 str = locid;
                             }
                             if (!locid && !pcid && (str === '-' || str==='')) {
                                 str = "_new_";
                             }
                         
                             return str;
                         }
                         catch (e) {
                             console.log("BindPaymentUniqueId uniqueName computed error: " + e.message);
                             return "_new_";
                         }
                     },
                     deferEvaluation: true

                 }) 

        });

        def.resolve();
    }).promise();
};

var HandleOrderTypeAutoDiscountSettings = function () {
    return $.Deferred(function (def) {

        $.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {

            $.each(DiscountsArray, function (indx, locationDiscounts) {

                var found = false;

                $.each(paymentProfile.data.ordertypediscounts(), function (j, discount) {

                    if (locationDiscounts.id === discount.data.id()) {
                        found = true;
                        discount.data.name(locationDiscounts.name);
                        discount.data.value(locationDiscounts.value);
                        discount.data.type(locationDiscounts.type);
                        return false;
                    }
                });
            });
        });

        def.resolve();
    }).promise();
};

var AddRemoveOrderTypeDiscount = function () {
    return $.Deferred(function (def) {

        $.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {

            paymentProfile.removeOrderTypeDiscount = function (discount) {
                if (discount.index() === '_new') {
                    paymentProfile.data.ordertypediscounts.remove(discount);
                } else {
                    paymentProfile.data.ordertypediscounts.destroy(discount);
                }
            }

        });

        def.resolve();
    }).promise();
};

var AddRemoveOrderTypeFilter = function () {
	return $.Deferred(function (def) {
		$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {
			paymentProfile.removeOrderTypeFilter = function (filter) {
				if (filter.index() === '_new') {
					paymentProfile.data.ppordertypefilterdetails.remove(filter);
				} else {
					paymentProfile.data.ppordertypefilterdetails.destroy(filter);
                }
            }
		});
		def.resolve();
	}).promise();
};

var oDiscountTenderType = function (discountId, tenderType, filterId) {

	var dcData = {};

	var tenderTypeValue = '';

	switch (tenderType) {
		case 'credit':
			tenderTypeValue = 'Credit'
			break;
		case 'loyalty':
			tenderTypeValue = 'Loyalty'
			break;
		case 'loyalty2':
			tenderTypeValue = 'Loyalty 2'
			break;
	}

	$.each(DiscountsArray, function (indx, locationDiscounts) {
		if (locationDiscounts.id === discountId) {

			dcData = {
				index: ko.observable('_new'),
				data: {
					id: ko.observable(locationDiscounts.id),
					name: ko.observable(locationDiscounts.name),
					value: ko.observable(locationDiscounts.value),
					type: ko.observable(locationDiscounts.type),
					tendertype: ko.observable(tenderType),
					tendertypevalue: ko.observable(tenderTypeValue),
					tenderfiltervalue: ko.observable(filterId)
				}
			};

			return false;
		}
	});

	return dcData;
};

var addDiscountTenderType = function (parent, event) {
	var discountId = $(event.target).prevAll('.discountselect').eq(0).val();
	var tenderType = $(event.target).prevAll('.autodisctenderselect').eq(0).val();
	var filterId = $(event.target).prevAll('.tenderfiltervalue').val();

	var found = false;

	$.each(parent.data.tenderautodiscounts(), function (j, discount) {

		if (discountId === discount.data.id() && tenderType === discount.data.tendertype()) {
			if (discount['_destroy'] !== true) {
				found = true;
				return false;
			}
		}
	});

	if (!found) {
		parent.data.tenderautodiscounts.push(oDiscountTenderType(discountId, tenderType, filterId));
	}
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentprofiles.form();
};


var HandleTenderTypeAutoDiscountSettings = function () {
	return $.Deferred(function (def) {

		$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {

			$.each(DiscountsArray, function (indx, locationDiscounts) {

				var found = false;

				$.each(paymentProfile.data.tenderautodiscounts(), function (j, discount) {

					if (locationDiscounts.id === discount.data.id()) {
						found = true;
						discount.data.name(locationDiscounts.name);
						discount.data.value(locationDiscounts.value);
						discount.data.type(locationDiscounts.type);
						return false;
					}
				});
			});
		});

		def.resolve();
	}).promise();
};

var AddRemoveTenderTypeDiscount = function () {
	return $.Deferred(function (def) {

		$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {

			paymentProfile.removeTenderTypeDiscount = function (discount) {
				if (discount.index() === '_new') {
					paymentProfile.data.tenderautodiscounts.remove(discount);
				} else {
					paymentProfile.data.tenderautodiscounts.destroy(discount);
				}
			}

		});

		def.resolve();
	}).promise();
};


var HandlePOSInterfaceSettings = function () {
	return $.Deferred(function (def) {
		ViewModels.posinterface.posinterface.subscribe(function (newValue) {
			if (newValue === 'NEXTEP.POP.Server.POSInterface.InfoGenesis.RevelationTPG' || newValue === 'NEXTEP.POP.Server.POSInterface.InfoGenesis.RevelationTPGv44x') {
				ViewModels.posinterface.posassembly('NEXTEP.POP.Server.POSInterface.InfoGenesis');
			} else {
				ViewModels.posinterface.posassembly('NEXTEP.POP.Server');
			}
		});
		def.resolve();
	}).promise();
};

var HandleSoftwareUpdates = function() {
	return $.Deferred(function (def) {
		var tod = ViewModels.softwareupdates.timeofday();
		if(tod.length === 0){
			ViewModels.softwareupdates.timeofday('03:00');
		}

		if(tod.length === 8)
		{
			var tod = tod.substr(0, 5);
			if ($.inArray(tod, ViewModelOptionsServer.times) === -1)
			{
				ViewModels.softwareupdates.timeofday('03:00');
			}
			else
			{
				ViewModels.softwareupdates.timeofday(tod);
			}
		}
		def.resolve();
	}).promise();
}

var HandleImportSettings = function () {
	return $.Deferred(function (def) {
		ViewModels.importsettings.importsource.subscribe(function (newValue) {
			switch (newValue) {
				case 'aloha5300':
					ViewModels.importsettings.fieldsmappingfile('item-fields-aloha.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-aloha.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'epicore':
					ViewModels.importsettings.fieldsmappingfile('item-fields-epicore.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-epicore.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'micros3700':
					ViewModels.importsettings.fieldsmappingfile('item-fields-3700.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-3700.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'micros9700':
					ViewModels.importsettings.fieldsmappingfile('item-fields-9700.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-9700.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'micros-simphony-v1':
					ViewModels.importsettings.fieldsmappingfile('item-fields-simphony.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-simphony.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'revaltiontpg':
					ViewModels.importsettings.fieldsmappingfile('item-fields-InfoGenesisTPG.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-InfoGenesisTPG.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'positouch':
					ViewModels.importsettings.fieldsmappingfile('item-fields-positouch.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-positouch.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'mettlertoledo':
					ViewModels.importsettings.fieldsmappingfile('item-fields-MettlerToledo.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-MettlerToledo.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'plum':
					ViewModels.importsettings.fieldsmappingfile('item-fields-plum.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-plum.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'halo':
					ViewModels.importsettings.fieldsmappingfile('item-fields-halo.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-halo.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'scalevision':
					ViewModels.importsettings.fieldsmappingfile('item-fields-scalevision.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-scalevision.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'adcinterscale':
					ViewModels.importsettings.fieldsmappingfile('item-fields-adcinterscale.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-adcinterscale.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'adcinterscaletext':
					ViewModels.importsettings.fieldsmappingfile('item-fields-adctext.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-adctext.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'text':
					ViewModels.importsettings.fieldsmappingfile('');
					$('#fieldsmappingfile').removeAttr('disabled');
					break;
				case 'xoikos':
					ViewModels.importsettings.fieldsmappingfile('item-fields-xoikos.xml');
					//ViewModels.importsettings.importsettingsfieldsmapping('item-fields-scalevision.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				case 'xpient':
					ViewModels.importsettings.fieldsmappingfile('item-fields-xpient.xml');
					$('#fieldsmappingfile').attr('disabled', 'disabled');
					break;
				default:
					ViewModels.importsettings.fieldsmappingfile('');
					$('#fieldsmappingfile').removeAttr('disabled');
					break;
			}
		});

		def.resolve();
	}).promise();
};

var HandleWFMSettings = function () {
	ViewModels.posinterface.compwfmdicpct = ko.computed({
		read: function () {
			return (ViewModels.posinterface.wfmdicpct() * 100).toFixed(3);
		},
		write: function (val) {
			if (val > 0) {
				ViewModels.posinterface.wfmdicpct(((val * 1).toFixed(3) / 100).toFixed(5));
			} else {
				ViewModels.posinterface.wfmdicpct(0);
			}
		}
	});
};

var LookupPaymentProfiles = function () {
	return $.Deferred(function (def) {
		XMLLookups.PaymentProfiles.push('');
		$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (indx, obj) {
			XMLLookups.PaymentProfiles.push(obj.data.ppname());
		});

		ViewModels.paymentprofiles.mpaymentprofiles.subscribe(function () {
			$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (indx, obj) {
				if (obj.data.ppname() !== '_NEW_') {
					if (XMLLookups.PaymentProfiles.indexOf(obj.data.ppname()) === -1) {
						XMLLookups.PaymentProfiles.push(obj.data.ppname());
					}
				}
			});
		});

		def.resolve();
	}).promise();
};

var clientPPFocus = function () {
	$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (indx, obj) {
		if (obj.data.ppname() !== '_NEW_') {
			if (XMLLookups.PaymentProfiles.indexOf(obj.data.ppname()) === -1) {
				XMLLookups.PaymentProfiles.push(obj.data.ppname());
			}
		}
	});
}

var DiscountsArray = [];

var LookupDiscounts = function () {
    return $.Deferred(function (def) {
        $.each(MediaLookups.Discounts, function (indx, locationDiscounts) {
            var discountData = {
                disp: 'Name: ' + locationDiscounts.name + ' Value: ' + locationDiscounts.value + ' Type: ' + locationDiscounts.type,
                val: locationDiscounts.id
            };

            if (locationDiscounts.value != 0) {
                XMLLookups.AvailableDiscounts.push(discountData);
            }

            var dcData = {
                id: locationDiscounts.id,
                name: locationDiscounts.name,
                value: locationDiscounts.value,
                type: locationDiscounts.type
            };

            DiscountsArray.push(dcData);
        });

        def.resolve();
    }).promise();
};

var LookupLocations = function () {
	return $.Deferred(function (def) {
	    
		$.each(ViewModels.locations.locations(), function (indx, obj) {
			XMLLookups.AssignedLocations.push(obj.data.id());
		});

		ViewModels.locations.locations.subscribe(function () {
			XMLLookups.AssignedLocations.removeAll();
			
			$.each(ViewModels.locations.locations(), function (indx, obj) {
				XMLLookups.AssignedLocations.push(obj.data.id());
			});
		});

		def.resolve();
	}).promise();
};

var LookupClients = function () {
	return $.Deferred(function (def) {
		XMLLookups.Clients.push('');
		$.each(ViewModels.clients.clients(), function (indx, obj) {
			XMLLookups.Clients.push(obj.data.pcid());
		});

		// This is called anytime the ViewModels.clients.clients object changes.
		ViewModels.clients.clients.subscribe(function () {
			var clientsBefore = XMLLookups.Clients();

			// Extend the update limit so they update all at once.
			XMLLookups.Clients.extend({ rateLimit: 50 });
			var newClients = getUndeletedClients();
			for (var index = 0; index < newClients.length; index++) {
				var newClient = newClients[index];
				var alreadyExists = false;
				for (var i = 0; i < clientsBefore.length; i++) {
					var oldClient = clientsBefore[i];
					if (oldClient === newClient) {
						alreadyExists = true;
						// todo: add break
					}
				}
				if (!alreadyExists) {
					XMLLookups.Clients.push(newClient);
				}
			}

			// The code below was not working properly when removing a client.
			// After it had finished executing, in some cases, all the registers
			// had the same PCID. It has been commented out for future reference.
			// This pattern is still used elsewhere in the code.
			//XMLLookups.Clients.removeAll();
			//XMLLookups.Clients.push('');
			//$.each(ViewModels.clients.clients(), function (indx, obj) {
			//	XMLLookups.Clients.push(obj.data.pcid());
			//});
			});

		def.resolve();
	}).promise();
};

var LookupSlashScreens = function () {
	return $.Deferred(function (def) {
		XMLLookups.AvailableSplashScreens.push('');
		var lookupurl = '../LocationService.asmx/getControlValue';
		var lookupdata = {
			'customer': CurrentCustomerID,
			'location': CurrentServerLocationID,
			'panel': 'userinterface',
			'control': 'splashes'
		};

		$.get(lookupurl, lookupdata)
		.done(function (data) {
			var userinterface = JSON.parse($(data).first().text());
			$.each(userinterface.splashes, function (indx, obj) {
				XMLLookups.AvailableSplashScreens.push(obj.data.id);
			});
			def.resolve();
		})
		.fail(function (jqxhr, textStatus, error) {
			var err = textStatus + ', ' + error;
			window.console && console.log("Request Failed: " + err);
			def.reject();
		});
	}).promise();
};

var CleanViewModel = function (vm) {
	var _counter = 0;
	switch (vm) {
		case 'locations':
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.locations.locations(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.locations.locations.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			break;
		case 'communication': break;
		case 'creditcardprocessing':
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.creditcardprocessing.freewayregisters(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.creditcardprocessing.freewayregisters.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});
			break;
		case 'paymentprofiles':
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.paymentprofiles.mpaymentprofiles(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.paymentprofiles.mpaymentprofiles.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			break;
		case 'clients':
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.clients.clients(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.clients.clients.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
						if (DBType === 'Foundation') {
						    var _vdCounter = 0;
						    ko.utils.arrayForEach(obj.data.videodisplaytemplate, function (subobj) {
						        if (subobj && subobj['_destroy'] !== undefined) {
						            obj.data.videodisplaytemplate.remove(subobj);
						        } else {
						            subobj.index(_vdCounter);
						            _vdCounter++;
						        }
						    });
						}
					
					}
				}
			});
			break;
		case 'logging': break;
		case 'importsettings': break;
		case 'internetproxy': break;
		case 'loyaltyinterface':
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.loyaltyinterface.sims(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.loyaltyinterface.sims.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			// Cleanup any registers. They are displayed in the loyaltyInterface section
			// as well as the Payment Devices section... They could be cleaned up in either
			// section, clean them up here.
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.paymentdevices.pdfpdevices, function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.paymentdevices.pdfpdevices.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			break;
		case 'priceformula': break;
		case 'serverprinter':
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.serverprinter.printqueues(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.serverprinter.printqueues.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;

						var _subCounter = 0;
						ko.utils.arrayForEach(obj.data.queueprinters(), function (subobj) {
							if (subobj['_destroy'] !== undefined) {
								obj.data.queueprinters.remove(subobj);
							} else {
								subobj.index(_subCounter);
								_subCounter++;
							}
						});
					}
				}
			});
			break;
		case 'posinterface':
			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.positouchterminals(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.positouchterminals.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.ibm4690terminalusers(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.ibm4690terminalusers.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.ibm4690startenddays(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.ibm4690startenddays.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.revenuecenters(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.revenuecenters.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.micros3700COMdevices(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.micros3700COMdevices.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			RevalidateOrderTypes();
			RevalidateOrderTypesv25();

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.microssimphonyrevenuecenters(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.microssimphonyrevenuecenters.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.revelationtpgprofitcenters(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.revelationtpgprofitcenters.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.hsiscreengroup(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.hsiscreengroup.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.netposterminals(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.netposterminals.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.halostores(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.halostores.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.epicorregisters(), function (obj) {
				if (obj !== undefined) {
					if (obj['_destroy'] !== undefined) {
						ViewModels.posinterface.epicorregisters.remove(obj);
					} else {
						obj.index(_counter);
						_counter++;
					}
				}
			});

			_counter = 0;
			ko.utils.arrayForEach(ViewModels.posinterface.epicorexternaltender(), function (obj) {
			    if (obj !== undefined) {
			        if (obj['_destroy'] !== undefined) {
			            ViewModels.posinterface.epicorexternaltender.remove(obj);
			        } else {
			            obj.index(_counter);
			            _counter++;
			        }
			    }
			});
			break;
		case 'softwareupdates': break;
	}

	ViewModelDirtyFlags[vm].restOriginalData(ViewModels[vm]);
};

var CustomerLocations = [];

var resetAllowOfflineToFalse = function () {
    // Every change to the dropdown should reset this flag to false to prevent accidental offline transactions
    ViewModels.creditcardprocessing.ppallowoffline(false);
};

// This function is called by removeClient so the related registers for that client can be removed.
var removeRegisters = function (client) {
	// Get the PCID of the client we are removing.
	var pcid = client.data.pcid();

	// Remove all registers with that PCID.
	cleanupFreedompayRegisters(pcid);

}

// This function loops through all the Freedompay credit card processing registers,
// and all the other Freedompay registers, and deletes them as if the user clicked the 'X' to delete them.
var cleanupFreedompayRegisters = function (pcidDeleted) {
	var pcid = "";
	var creditcardRegisters = [];
	var otherRegisters = [];

	// Identify credit card processing registers that need to be deleted.
		ko.utils.arrayForEach(ViewModels.creditcardprocessing.freewayregisters(), function (objRegister) {
			if (objRegister !== undefined) {
				pcid = objRegister.data.pcid();
			// Add registers to the list for deletion with the matching PCID or that are unassigned.
				if (pcid === "" || (pcid === pcidDeleted)) {
				creditcardRegisters.push(objRegister);
				}
			}
		});

	// Identify other registers that need to be deleted.
	ko.utils.arrayForEach(ViewModels.paymentdevices.pdfpdevices(), function (item) {
		if (item !== undefined) {
		    pcid = item.data.pdfppcid();
			// Add registers to the list for deletion with the matching PCID or that are unassigned.
				if (pcid === "" || (pcid === pcidDeleted)) {
				otherRegisters.push(item);
				}
			}
		});

	// Delete them the same way clicking the 'X' on them does.
	cleanupCreditRegisters(creditcardRegisters);
	cleanupOtherRegisters(otherRegisters);
};

// Deletes credit registers.
var cleanupCreditRegisters = function (registers) {
	if (registers) {
		for (var index = registers.length - 1; index >= 0; index--) {
			var register = registers[index];
			removeFreewayRegister(register);
		}
	}

};

// Deletes freedompay registers.
var cleanupOtherRegisters = function (registers) {
	if (registers) {
		for (index = registers.length - 1; index >= 0; index--) {
			var register = registers[index];
			removepdFreedomPayRegister(register);
		}
	}

};

// Freeway
var oFreewayRegister = function () {
	return {
		index: ko.observable('_new'),
		data: {
		    pcid: ko.observable('_NEW_'),		   
			terminalid: ko.observable(''),
			registerid: ko.observable(''),
			clientid: ko.observable(''),
			storeid: ko.observable(''),
			url: ko.observable('')
		}
	};
};

var addFreewayRegister = function () {
	ViewModels.creditcardprocessing.freewayregisters.push(oFreewayRegister());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.creditcardprocessing.form();
};

var removeFreewayRegister = function (register) {
	if (register.index() === '_new') {
		ViewModels.creditcardprocessing.freewayregisters.remove(register);
	} else {
		ViewModels.creditcardprocessing.freewayregisters.destroy(register);
	}
};
// CDRLoyalty
var oCDRLoyalty = function () {
	return {
		index: ko.observable('_new'),
		data: {
			number: ko.observable('_NEW_'),
			venue: ko.observable(''),
			propertyno: ko.observable(''),
			revenuecenter: ko.observable(''),
			employeeid: ko.observable('')
		}
	};
};


var addCDRlocation = function () {
	ViewModels.loyaltyinterface.CDRlocations.push(oCDRLoyalty());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeCDRlocation = function (location) {
	if (location.index() === '_new') {
		ViewModels.loyaltyinterface.CDRlocations.remove(location);
	} else {
		ViewModels.loyaltyinterface.CDRlocations.destroy(location);
	}
};

//CDR Passholder Loyalty
var oCDRPassholderLoyalty = function () {
    return {
        index: ko.observable('_new'),
        data: {
            id: ko.observable('_NEW_'),
            venue: ko.observable(''),
            propertyno: ko.observable(''),
            revenuecenter: ko.observable(''),
            employeeid: ko.observable('')
        }
    };
};


var addCDRPassholderLocation = function () {
    ViewModels.loyaltyinterface.cdrPassholderLocations.push(oCDRPassholderLoyalty());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
};

var removeCDRPassholderLocation = function (location) {
    if (location.index() === '_new') {
        ViewModels.loyaltyinterface.cdrPassholderLocations.remove(location);
    } else {
        ViewModels.loyaltyinterface.cdrPassholderLocations.destroy(location);
    }
};

// MEMQuickchargeLoyalty
var oMEMClientDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			quickchargepassword: ko.observable('')
		}
	};
};

var addMEMClientDevice = function () {
	ViewModels.loyaltyinterface.MEMClientDevices.push(oMEMClientDevice());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeMEMClientDevice = function (clientDevice) {
	if (clientDevice.index() === '_new') {
		ViewModels.loyaltyinterface.MEMClientDevices.remove(clientDevice);
	} else {
		ViewModels.loyaltyinterface.MEMClientDevices.destroy(clientDevice);
	}
};


// QuickChargev371 Loyalty
var oQuickChargeClientDevice = function () {
    return {
        index: ko.observable('_new'),
        data: {
            quickcharge371pcid: ko.observable('_NEW_'),
            quickcharge371apikey: ko.observable('')
        }
    };
};

var addQuickChargev371Device = function () {
	ViewModels.loyaltyinterface.quickcharge371devices.push(oQuickChargeClientDevice());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
};

var removeQuickChargev371Device = function (quickChargeClientDevice) {
	if (quickChargeClientDevice.index() === '_new') {
		ViewModels.loyaltyinterface.quickcharge371devices.remove(quickChargeClientDevice);
    } else {
		ViewModels.loyaltyinterface.quickcharge371devices.destroy(quickChargeClientDevice);
    }
};

var oQuickChargeClientAccountUiOverride = function () {

	let id = $("#quickchargev371accounttype").val();

    let value = ViewModelOptionsServer.quickchargev371accounttypes.find(element => element.val === id);

	return {
		index: ko.observable('_new'),
        data: {
            quickcharge371accounttypeid: ko.observable(id),
            quickcharge371accounttype: ko.observable(value['disp']),
            quickcharge371overrideuitext: ko.observable($("#quickcharge371overrideuitext").val())
        }
    }
};

var addQuickChargev371AccountUiOverride = function () {
    ViewModels.loyaltyinterface.quickcharge371accounttypeoverride.push(oQuickChargeClientAccountUiOverride());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
};

var removeQuickChargev371AccountUiOverride = function (accountUiOverride) {
	if (accountUiOverride.index() === '_new') {
		ViewModels.loyaltyinterface.quickcharge371accounttypeoverride.remove(accountUiOverride);
    } else {
		ViewModels.loyaltyinterface.quickcharge371accounttypeoverride.destroy(accountUiOverride);
    }
};

//Xenial XPR Loyalty Terminals

var oXenialXprTerminal = function () {
    return {
        index: ko.observable('_new'),
        data: {
            xenialxprpcid: ko.observable('_NEW_'),
			xenialxprterminalid: ko.observable(''),
            xenialxprdeviceaccesstoken : ko.observable('')
        }
    };
};

var addXenialXprTerminal = function () {
	ViewModels.loyaltyinterface.xenialxprterminals.push(oXenialXprTerminal());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
};

var removeXenialXprTerminal = function (xprterminal) {
	if (xprterminal.index() === '_new') {
		ViewModels.loyaltyinterface.xenialxprterminals.remove(xprterminal);
    } else {
		ViewModels.loyaltyinterface.xenialxprterminals.destroy(xprterminal);
    }
};


//Xenial XGL Loyalty Terminals

var oXenialXglTerminal = function () {
	return {
		index: ko.observable('_new'),
		data: {
			xenialxglpcid: ko.observable('_NEW_'),
			xenialxglterminalid: ko.observable(''),
			xenialxgldeviceaccesstoken: ko.observable(''),
			xenialxgldevicecurrency: ko.observable('')
		}
	};
};

var addXenialXglTerminal = function () {
	ViewModels.loyaltyinterface.xenialxglterminals.push(oXenialXglTerminal());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeXenialXglTerminal = function (xglterminal) {
	if (xglterminal.index() === '_new') {
		ViewModels.loyaltyinterface.xenialxglterminals.remove(xglterminal);
	} else {
		ViewModels.loyaltyinterface.xenialxglterminals.destroy(xglterminal);
	}
};

//Paypal Loyalty
var oPaypalLoyaltyClient = function () {
    return {
        index: ko.observable('_new'),
        data: {
            pcid: ko.observable('_NEW_'),            
            loyaltypresentsqrcode: ko.observable('')
        }
    };
};

var addPaypalLoyaltyClient = function () {
    ViewModels.loyaltyinterface.paypalloyaltyclients.push(oPaypalLoyaltyClient());    
    ViewModelValidators.loyaltyinterface.form();
};
    
var removePaypalLoyaltyClient = function (client) {
    if (client.index() === '_new') {
        ViewModels.loyaltyinterface.paypalloyaltyclients.remove(client);
    } else {
        ViewModels.loyaltyinterface.paypalloyaltyclients.destroy(client);
    }
};


var loadPalpalLoyaltyLocationPage = function () {
	var apiEndPoint = $("#paypalloyaltyapiendpoint").val();
	var apiKey = $("#paypalloyaltyapikey").val();
	var apiSecret = $("#paypalloyaltyapisecret").val();
	var merchantId = $("#paypalloyaltymerchantid").val();
	var bnCode = $("#paypalloyaltybncode").val();

	var url = "../PayPalLocations.aspx?ApiEndPoint=" + apiEndPoint
		+ "&ApiKey=" + apiKey
		+ "&ApiSecret=" + apiSecret
		+ "&MerchantId=" + merchantId
		+ "&BNCode=" + bnCode;
	window.open(url, '_blank');
};

// LevelUp
var oLevelUpLocationMapping = function () {
	return {
		index: ko.observable('_new'),
		data: {
			nexteplocationid: ko.observable('_NEW_'),
			leveluplocationid: ko.observable('')
		}
	};
};

var addLevelUpLocationMapping = function () {
	ViewModels.loyaltyinterface.leveluplocationmappings.push(oLevelUpLocationMapping());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeLevelUpLocationMapping = function (locationMapping) {
	if (locationMapping.index() === '_new') {
		ViewModels.loyaltyinterface.leveluplocationmappings.remove(locationMapping);
	} else {
		ViewModels.loyaltyinterface.leveluplocationmappings.destroy(locationMapping);
	}
};

//Capstone DD Perks
var oCapstoneDDPerksDevice = function () {
    return {
        index: ko.observable('_new'),
        data: {
            pcid: ko.observable('_NEW_'),
            terminalnumber: ko.observable()
        }
    }
}

var addCapstoneDDPerksDevice = function () {
    ViewModels.loyaltyinterface.capstoneddperksdevices.push(new oCapstoneDDPerksDevice());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
}

var removeCapstoneDDPerksDevice = function (device) {
    if(device.index() === '_new') {
        ViewModels.loyaltyinterface.capstoneddperksdevices.remove(device);
    } else {
        ViewModels.loyaltyinterface.capstoneddperksdevices.destroy(device);
    }
}

var oCapstoneDDPerksDiscountMapping = function () {
    return {
        index: ko.observable('_new'),
        data: {
            discountcode: ko.observable('_NEW_'),
            attributename: ko.observable(),
            attributevalue: ko.observable()
        }
    }
}

var addCapstoneDDPerksDiscountCode = function () {
    ViewModels.loyaltyinterface.capstoneddperksdiscountmapping.push(new oCapstoneDDPerksDiscountMapping());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
}

var removeCapstoneDDPerksDiscountCode = function (discountcode) {
    if(discountcode.index() === '_new') {
        ViewModels.loyaltyinterface.capstoneddperksdiscountmapping.remove(discountcode);
    } else {
        ViewModels.loyaltyinterface.capstoneddperksdiscountmapping.destroy(discountcode);
    }
}

var oCapstoneDDPerksItemCategory = function () {
    return {
        index: ko.observable('_new'),
        data: {
            capstoneddperksitemcategorydepartment: ko.observable(),
            capstoneddperksitemcategoryclass: ko.observable(),
            perksdescription: ko.observable()
        }
    }
}

var addCapstoneDDPerksItemCategory = function () {
    ViewModels.loyaltyinterface.capstoneddperksitemcategories.push(new oCapstoneDDPerksItemCategory());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
}

var removeCapstoneDDPerksItemCategory = function (itemCategory) {
    if(itemCategory.index() === '_new') {
        ViewModels.loyaltyinterface.capstoneddperksitemcategories.remove(itemCategory);
    } else {
        ViewModels.loyaltyinterface.capstoneddperksitemcategories.destroy(itemCategory);
    }
}

var oCapstoneDDPerksCardNumberBin = function () {
    return {
        index: ko.observable('_new'),
        data: {
            perkstype: ko.observable(),
            start: ko.observable(),
            end: ko.observable(),
            length: ko.observable()
        }
    }
}

var addCapstoneDDPerksCardNumberBin = function () {
    ViewModels.loyaltyinterface.capstoneddperkscardnumberbins.push(new oCapstoneDDPerksCardNumberBin());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
}

var removeCapstoneDDPerksCardNumberBin = function (cardNumberBin) {
    if(cardNumberBin.index() === '_new') {
        ViewModels.loyaltyinterface.capstoneddperkscardnumberbins.remove(cardNumberBin);
    } else {
        ViewModels.loyaltyinterface.capstoneddperkscardnumberbins.destroy(cardNumberBin);
    }
}

// Paytronix
var oPaytronixBin = function () {
    return {
        index: ko.observable('_new'),
        data: {
            bin: ko.observable('_NEW_')
        }
    }
};

var oPaytronixTemplateCode = function () {
    return {
        index: ko.observable('_new'),
        data: {
            templateCode: ko.observable('_NEW_'),
            paytronixuse: ko.observable('')
        }
    }
};

var addTemplateCode = function () {
    ViewModels.loyaltyinterface.paytronixTemplateCodes.push(new oPaytronixTemplateCode());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
}

var removeTemplateCode = function (templateCode) {
    if(templateCode.index() === '_new') {
        ViewModels.loyaltyinterface.paytronixTemplateCodes.remove(templateCode);
    } else {
        ViewModels.loyaltyinterface.paytronixTemplateCodes.destroy(templateCode);
    }
};

var addLoyaltyBin = function () {
    ViewModels.loyaltyinterface.paytronixLoyaltyBins.push(new oPaytronixBin());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
}

var removeLoyaltyBin = function (bin) {
    if(bin.index() === '_new') {
        ViewModels.loyaltyinterface.paytronixLoyaltyBins.remove(bin);
    } else {
        ViewModels.loyaltyinterface.paytronixLoyaltyBins.destroy(bin);
    }
};

var addGiftBin = function () {
    ViewModels.loyaltyinterface.paytronixGiftBins.push(new oPaytronixBin());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
}

var removeGiftBin = function (bin) {
    if(bin.index() === '_new') {
        ViewModels.loyaltyinterface.paytronixGiftBins.remove(bin);
    } else {
        ViewModels.loyaltyinterface.paytronixGiftBins.destroy(bin);
    }
};

// Heartland OneCard Loyalty
var oHeartlandOneCardRevenueCenter = function()
{
	return {
		index: ko.observable("_new"),
		data: {
			revenuecenterid: ko.observable("_NEW_"),
			accounttype: ko.observable("0"),
			heartlandonecarddevices: ko.observableArray()
		}
	};
};

var addHeartlandOneCardRevenueCenter = function()
{
	ViewModels.loyaltyinterface.heartlandonecardrevenuecenters.push(oHeartlandOneCardRevenueCenter());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeHeartlandOneCardRevenueCenter = function()
{
	if(this.index() === "_new")
	{
		ViewModels.loyaltyinterface.heartlandonecardrevenuecenters.remove(this);
	}
	else
	{
		ViewModels.loyaltyinterface.heartlandonecardrevenuecenters.destroy(this);
	}
};

var oHeartlandOneCardDevice = function()
{
	return {
		index: ko.observable("_new"),
		data: {
		    pcid: ko.observable("_NEW_"),
			terminalid: ko.observable(""),
			terminaltype: ko.observable("ThirdParty"),
			taxableexemptcategories: ko.observable(""),
			operatorid: ko.observable(""),
			operatorpassword: ko.observable(""),
			decliningonly: ko.observable("true"),
			fullmealplanonly: ko.observable("")
		}
	};
};

var addHeartlandOneCardDevice = function(revenueCenter)
{
	revenueCenter.data.heartlandonecarddevices.push(oHeartlandOneCardDevice());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeHeartlandOneCardDevice = function(revenueCenter)
{
	if(this.index === "_new")
	{
		revenueCenter.data.heartlandonecarddevices.remove(this);
	}
	else
	{
		revenueCenter.data.heartlandonecarddevices.destroy(this);
	}
};
// End Heartland OneCard Loyalty

// VideoDisplay
var oVideoDisplay = function () {
	return {
		index: ko.observable('_new'),
		data: {
			name: ko.observable('_NEW_'),
			clickfeedback: ko.observable(''),
			url: ko.observable(''),
			userid: ko.observable(''),
			password: ko.observable('')
		}
	};
};

var addVideoDisplay = function (client) {
	//console.log(client);
	client.data.videodisplaytemplate.push(oVideoDisplay());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.clients.form();
};

var removeVideoDisplay = function (client) {
	//console.log(client);
	if (this.index() === '_new') {
		client.data.videodisplaytemplate.remove(this);
	} else {
		client.data.videodisplaytemplate.destroy(this);
	}
};

// item filters
var oItemFilter = function () {
	return {
		index: ko.observable('_new'),
		data: {
			progressive: ko.observable(''),
			attribute: ko.observable(''),
			value: ko.observable('')
		}
	};
};

var removeItemFliter = function (itemFilter) {
	if (itemFilter.index() === '_new') {
		ViewModels.clients.itemfilters.remove(itemFilter);
	} else {
		ViewModels.clients.itemfilters.destroy(itemFilter);
	}
};

var addItemFliter = function () {
	ViewModels.clients.itemfilters.push(oItemFilter());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	CheckValid('clients');
	ViewModelValidators.clients.form();
};

// clients
var oClient = function () {
	retClient = {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			pctype: ko.observable(''),
			origin: ko.observable(''),
			hardwaretype: ko.observable(''),
			ipaddress: ko.observable(''),
			altipaddress: ko.observable(''),
			paymentprofile: ko.observable(''),
			offlinebackground: ko.observable(''),
			splashbackground: ko.observable(''),
			orderbackground: ko.observable(''),
			startmenu: ko.observable(''),
			display: ko.observable(''),
			offlinestream: ko.observable(''),
			splashstream: ko.observable(''),
			splashvoiceover: ko.observable(''),
			splashid: ko.observable(''),
			attractloop: ko.observable(''),
			issecured: ko.observable(false),
			newnote: ko.observable(''),
			hasnonnextephardware: ko.observable(false),
			haskasa: ko.observable(false),
			hasvideo: ko.observable(false),
			hasleapmotion: ko.observable(false),
			leapmotionsplashtimeout: ko.observable(''),
			frbox: ko.observable(false),
			frboxcolor: ko.observable(''),
			frboxwidth: ko.observable(''),
			frgrid: ko.observable(false),
			frgridcolor: ko.observable(''),
			frgridwidth: ko.observable(''),
			cameraangle: ko.observable(false),
			phonenumber: ko.observable(''),
			osmtemplate: ko.observable(''),
			osmordercount: ko.observable(''),
			osmclosedordersonly: ko.observable(false),
			odstemplate: ko.observable(''),
			odscloseorder: ko.observable(false),
			odsautostart: ko.observable(false),
			multicashdrawer: ko.observable(false),
			odsexpo: ko.observable(false),
			odscloseallitems: ko.observable(false),
			odsbumpbar: ko.observable(''),
			videodisplaytemplate: ko.observableArray(),
			clientdefaultlocation: ko.observable(CurrentServerLocation),
			alternatelocations: ko.observableArray(),
            multilocation: ko.observable(false),
			omsprintonautostart: ko.observable(false),
			omsisdrivethru: ko.observable(false),
			omsisdualdrivethru: ko.observable(false),
			omshidefulfilleditems: ko.observable(false),
			odswideordersoverride: ko.observable(''),
		}
	};

	retClient.ComputedPcType = ko.computed(function () {
		var pct = retClient.data.pctype();
		var retval = '';
		ko.utils.arrayForEach(ViewModelOptionsServer.pctypes, function (obj) {
			if (obj.val === pct)
				retval = obj.disp;
		});

		return retval;
	}, retClient);

	retClient.originalId = ko.observable('_NEW_');

	return retClient;
};

var removeClient = function (client) {
	// Remove the registers tied to this client.
	removeRegisters(client);

	// Remove the client itself.
	if (client.index() === '_new') {
		ViewModels.clients.clients.remove(client);
	} else {
		ViewModels.clients.clients.destroy(client);
	}

	// Note: The ViewModels.clients.clients object is setup so anytime
	// it changes, the XMLLookups.Clients is also updated. It will re-synchronize
	// so that all the dropdowns that use XMLLookups.Clients will be updated as well.
};

// Returns a list of clients that have not been flagged for deletion.
var getUndeletedClients = function () {
	var result = [];
	var clientsBefore = ViewModels.clients.clients();
	for (var index = 0; index < clientsBefore.length; index++) {
		var client = clientsBefore[index];
		if (client) {
			if (client['_destroy'] === true) {
				// skip this one... It is marked for deletion.
			} else {
				result.push(client.data.pcid());
			}
		}

	}
	return result;
};

var addClient = function () {
	ViewModels.clients.clients.push(oClient());
	$('#clients a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.clients.form();
};

var _CopyClient;

var copyClient = function (_pcid) {
	var newClient = oClient();
	var index = ViewModels.clients.clients().length;
	newClient.index(index);
	newClient.data.pcid(_pcid);
	newClient.data.pctype(_CopyClient.data.pctype());
	newClient.data.origin(_CopyClient.data.origin());
	newClient.data.hardwaretype(_CopyClient.data.hardwaretype());
	newClient.data.ipaddress('');
	newClient.data.altipaddress('');
	newClient.data.paymentprofile(_CopyClient.data.paymentprofile());
	newClient.data.offlinebackground(_CopyClient.data.offlinebackground());
	newClient.data.splashbackground(_CopyClient.data.splashbackground());
	newClient.data.orderbackground(_CopyClient.data.orderbackground());
	newClient.data.startmenu(_CopyClient.data.startmenu());
	newClient.data.display(_CopyClient.data.display());
	newClient.data.offlinestream(_CopyClient.data.offlinestream());
	newClient.data.splashstream(_CopyClient.data.splashstream());
	newClient.data.splashvoiceover(_CopyClient.data.splashvoiceover());
	newClient.data.splashid(_CopyClient.data.splashid());
	newClient.data.attractloop(_CopyClient.data.attractloop());
	newClient.data.issecured(_CopyClient.data.issecured());
	newClient.data.hasnonnextephardware(_CopyClient.data.hasnonnextephardware());
	newClient.data.haskasa(_CopyClient.data.haskasa());
	newClient.data.hasleapmotion(_CopyClient.data.hasleapmotion());
	newClient.data.leapmotionsplashtimeout(_CopyClient.data.leapmotionsplashtimeout());
	newClient.data.hasvideo(_CopyClient.data.hasvideo());
	newClient.data.cameraangle(_CopyClient.data.cameraangle());
	newClient.data.phonenumber(_CopyClient.data.phonenumber());
	newClient.data.osmtemplate(_CopyClient.data.osmtemplate());
	newClient.data.osmordercount(_CopyClient.data.osmordercount());
	newClient.data.osmclosedordersonly(_CopyClient.data.osmclosedordersonly());
	newClient.data.odstemplate(_CopyClient.data.odstemplate());
	newClient.data.odscloseorder(_CopyClient.data.odscloseorder());
	newClient.data.odsautostart(_CopyClient.data.odsautostart());
	newClient.data.multicashdrawer(_CopyClient.data.multicashdrawer());
	newClient.data.odsexpo(_CopyClient.data.odsexpo());
	newClient.data.odsbumpbar(_CopyClient.data.odsbumpbar());
	newClient.data.omsprintonautostart(_CopyClient.data.omsprintonautostart());
	newClient.data.clientdefaultlocation(_CopyClient.data.clientdefaultlocation());
	newClient.data.alternatelocations(_CopyClient.data.alternatelocations());

	ko.utils.arrayForEach(_CopyClient.data.videodisplaytemplate, function(obj) {
		newClient.data.videodisplaytemplate.push(oVideoDisplay(obj.data.videodisplaytemplate));
	});

	

	newClient.originalId = ko.observable(_pcid);

	newClient.ComputedPcType = ko.computed(function () {
		var pct = newClient.data.pctype();
		var retval = '';
		ko.utils.arrayForEach(ViewModelOptionsServer.pctypes, function (subobj) {
			if (subobj.val === pct)
				retval = subobj.disp;
		});

		return retval;
	}, newClient);

	var requesturl = '../DeviceService.asmx/cloneClient';
	var requestData = {
		'customer': CurrentCustomerID,
		'location': CurrentServerLocationID,
		'origClient': _CopyClient.data.pcid(),
		'copyCLient': _pcid
	};

	$.post(requesturl, requestData).done(function () {
		ViewModels.clients.clients.push(newClient);
		$('#clients a.title').last().click();
		$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
		_CopyClient = null;
	}).fail(function (jqxhr, textStatus, error) {
		var err = textStatus + ', ' + error;
		window.console && console.log("Request Failed: " + err);
		toastr.error('Error Copying Client');
		_CopyClient = null;
	});
};

var copyClientBtnClick = function (copyclient) {
	_CopyClient = copyclient;
	$("#dialog-form").dialog("open");
};



$("#dialog-form").dialog({
	autoOpen: false,
	height: 300,
	width: 350,
	modal: true,
	buttons: {
		"Copy Client": function () {
			var copyClientPCID = $('#ccpcid').val();
			var valid = true;
			$.each(ViewModels.clients.clients(), function (key, val) {
				if (val.data.pcid() === copyClientPCID) {
					valid = false;
				}
			});

			if (valid && copyClientPCID !== '') {
				copyClient(copyClientPCID);
				$(this).dialog("close");
			} else {
				toastr.error("New Client PCID is invalid!");
				$(this).dialog("close");
			}
		},
		Cancel: function () {
			$(this).dialog("close");
		}
	},
	close: function () {
		$('#ccpcid').val('');
	}
});

// Client Locations (Revenue Centers)
var oClientLocation = function (locationid) {
    return {
        index: ko.observable('_new'),
        data: {
            id: ko.observable(locationid)
        }
    };
};

var addClientLocation = function (parent, event) {
    var locationid = $(event.target).prev('select').val();

    var found = false;

    if (locationid === parent.data.clientdefaultlocation()) {
        found = true;
        return false;
    }

    $.each(parent.data.alternatelocations(), function (j, clientLocation) {

        if (locationid === clientLocation.data.id()) {
            if (clientLocation['_destroy'] !== true) {
                found = true;
                return false;
            }
        }
    });

    if (!found) {
        parent.data.alternatelocations.push(oClientLocation(locationid));
    }
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.clients.form();
};

var removeClientLocation = function (parent, data) {
    if (data.index() === '_new') {
        parent.data.alternatelocations.remove(data);
    } else {
        parent.data.alternatelocations.destroy(data);
    }
};

// Auto Discounts
var oDiscount = function (discountId) {

    var dcData = {};

    $.each(DiscountsArray, function (indx, locationDiscounts) {
        if (locationDiscounts.id === discountId) {

            dcData = {
                        index: ko.observable('_new'),
                        data: {
                            id: ko.observable(locationDiscounts.id),
                            name: ko.observable(locationDiscounts.name),
                            value: ko.observable(locationDiscounts.value),
                            type: ko.observable(locationDiscounts.type),
                        }
                    };

            return false;    
        }
    });

    return dcData;
};

var addDiscount = function (parent, event) {
    var discountId = $(event.target).prev('select').val();

    var found = false;

    $.each(parent.data.discounts(), function (j, discount) {

        if (discountId === discount.data.id()) {
            if (discount['_destroy'] !== true) {
                found = true;
                return false;
            }
        }
    });

    if (!found) {
        parent.data.discounts.push(oDiscount(discountId));
    }
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.paymentprofiles.form();
};

var oDiscountOrderType = function (discountId, orderType) {

    var dcData = {};

    var orderTypeValue = '';

    switch (orderType) {
        case '0':
            orderTypeValue = 'Dine In'
            break;
        case '1':
            orderTypeValue = 'Take Out'
            break;
        case '2':
            orderTypeValue = 'Delivery'
            break;
        case '3':
            orderTypeValue = 'Drive-Thru'
            break;
    }

    $.each(DiscountsArray, function (indx, locationDiscounts) {
        if (locationDiscounts.id === discountId) {

            dcData = {
                index: ko.observable('_new'),
                data: {
                    id: ko.observable(locationDiscounts.id),
                    name: ko.observable(locationDiscounts.name),
                    value: ko.observable(locationDiscounts.value),
                    type: ko.observable(locationDiscounts.type),
                    ordertype: ko.observable(orderType),
                    ordertypevalue: ko.observable(orderTypeValue)
                }
            };

            return false;
        }
    });

    return dcData;
};

var addDiscountOrderType = function (parent, event) {
    var discountId = $(event.target).prevAll('.discountselect').eq(0).val();
    var orderType = $(event.target).prevAll('.ordertypeselect').eq(0).val();

    var found = false;

    $.each(parent.data.ordertypediscounts(), function (j, discount) {

        if (discountId === discount.data.id() && orderType === discount.data.ordertype()) {
            if (discount['_destroy'] !== true) {
                found = true;
                return false;
            }
        }
    });

    if (!found) {
        parent.data.ordertypediscounts.push(oDiscountOrderType(discountId, orderType));
    }
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.paymentprofiles.form();
};

var oOrderTypeFilter = function (ordertype, guestAccountLocatTypeId, guestAccountLocalTypeName) {
	var otfData = {};
	var orderTypeId = '';
	var ordertypeFriendlyName = ''
	switch (ordertype) {
		case 'DineIn':
			orderTypeId = '0';
			ordertypeFriendlyName = 'Dine In';
			break;
		case 'TakeOut':
			orderTypeId = '1'
			ordertypeFriendlyName = 'Take Out';
			break;
		case 'Delivery':
			orderTypeId = '2'
			ordertypeFriendlyName = 'Delivery';
			break;
		case 'DriveThru':
			orderTypeId = '3'
			ordertypeFriendlyName = 'Drive Thru';
			break;
		default:
			var cotIndex = parseInt(ordertype.charAt(ordertype.length - 1));
			if (cotIndex === 0) {
				cotIndex = 10;
            }
			orderTypeId = (cotIndex + 100).toString();
			ordertypeFriendlyName = 'Custom Order Type ' + cotIndex;
			break;
	}
	otfData = {
		index: ko.observable('_new'),
		data: {
			id: ko.observable(createGuid()),
			ordertypeid: ko.observable(orderTypeId),
			ordertype: ko.observable(ordertype),
			ordertypefriendlyname: ko.observable(ordertypeFriendlyName),
			guestaccountlocalname: ko.observable(guestAccountLocalTypeName),
			guestaccountlocaltypeid: ko.observable(guestAccountLocatTypeId)
		}
	};
	return otfData;
}

var createGuid = function () {
	return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
		var r = Math.random() * 16 | 0, v = c === 'x' ? r : (r & 0x3 | 0x8);
		return v.toString(16);
	});
}

var addOrderTypeFilter = function (parent, event) {
	var found = false;
	var galtSelectedIndex = $(event.target).prevAll('.otf-galt-select').eq(0).first()[0].selectedIndex
	var orderTypeSelectedIndex = $(event.target).prevAll('.otf-ordertype-select').eq(0).first()[0].selectedIndex
	var galtId = $(event.target).prevAll('.otf-galt-select').eq(0).val();
	var galtName = $(event.target).prevAll('.otf-galt-select').eq(0).first()[0].options[galtSelectedIndex].text;
	var orderType = $(event.target).prevAll('.otf-ordertype-select').eq(0).first()[0].options[orderTypeSelectedIndex].text;
	$.each(parent.data.ppordertypefilterdetails(), function (j, filter) {
		var ordertypeid;
		switch (orderType) {
			case 'DineIn':
				ordertypeid = '0'
				break;
			case 'TakeOut':
				ordertypeid = '1'
				break;
			case 'Delivery':
				ordertypeid = '2'
				break;
			case 'DriveThru':
				ordertypeid = '3'
				break;
			case 'customtype1':
				ordertypeid = '101'
				break;
			case 'customtype2':
				ordertypeid = '102'
				break;
			case 'customtype3':
				ordertypeid = '103'
				break;
			case 'customtype4':
				ordertypeid = '104'
				break;
			case 'customtype5':
				ordertypeid = '105'
				break;
			case 'customtype6':
				ordertypeid = '106'
				break;
			case 'customtype7':
				ordertypeid = '107'
				break;
			case 'customtype8':
				ordertypeid = '108'
				break;
			case 'customtype9':
				ordertypeid = '109'
				break;
			case 'customtype10':
				ordertypeid = '110'
				break;
		}
		if (galtId === filter.data.guestaccountlocaltypeid() && ordertypeid === filter.data.ordertypeid()) {
			if (filter['_destroy'] !== true) {
				found = true;
				return false;
			}
		}
	});
	if (!found && galtId.length > 0) {
		parent.data.ppordertypefilterdetails.push(oOrderTypeFilter(orderType, galtId, galtName));
	}
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentprofiles.form();
};

// Payment Devices
var oPaymentDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			paymentdevicename: ko.observable('_NEW_'),
			paymentdevicelocationid: ko.observable(''),
			paymentdevicelocationtype: ko.observable(''),
			paymentdevicelocationenabled: ko.observable('')
		}
	};
};

var addPaymentDevice = function () {
	ViewModels.paymentdevices.paymentdevice.push(oPaymentDevice());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removePaymentDevice = function (device) {
	if (device.index() === '_new') {
		ViewModels.paymentdevices.paymentdevice.remove(device);
	} else {
		ViewModels.paymentdevices.paymentdevice.destroy(device);
	}
};

var oCapstoneDevice = function () {
    return {
        index: ko.observable('_new'),
        data: {
            pcid: ko.observable(''),
            terminalnumber: ko.observable(''),
            terminalid: ko.observable(''),
            trainingmode: ko.observable('false'),
            requesttimeout: ko.observable('130'),
            servicetimeout: ko.observable('120')
        }
    };
}

var oCapstoneRevenueCenter = function () {
    return {
        index: ko.observable('_new'),
        data: {
            locationid: ko.observable('_NEW_'),
            storenumber: ko.observable(''),
            capstoneipaddress: ko.observable(''),
            capstoneport: ko.observable('8007')
        }
    }
}

var addCapstoneRevenueCenter = function () {

    ViewModels.creditcardprocessing.capstonerevenuecenters.push(new oCapstoneRevenueCenter());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.creditcardprocessing.form();
}

var removeCapstoneRevenueCenter = function (revenueCenter) {
    debugger;
    if(revenueCenter.index() === '_new') {
        ViewModels.creditcardprocessing.capstonerevenuecenters.remove(revenueCenter);
    } else {
        ViewModels.creditcardprocessing.capstonerevenuecenters.destroy(revenueCenter);
    }
}

var addCapstoneDevice = function () {
    ViewModels.paymentdevices.capstonedevices.push(new oCapstoneDevice());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.creditcardprocessing.form();
}

var removeCapstoneDevice = function (device) {
    if(device.index() === '_new') {
        ViewModels.paymentdevices.capstonedevices.remove(device);
    } else {
        ViewModels.paymentdevices.capstonedevices.destroy(device);
    }
};

// VeriFone Devices
var oVeriFoneDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			clientid: ko.observable('_NEW_'),
			kioskid: ko.observable(''),
			deviceip: ko.observable(''),
			deviceport: ko.observable('')
		}
	};
};

var addVeriFoneDevice = function () {
	ViewModels.paymentdevices.verifonesettings.push(oVeriFoneDevice());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removeVeriFoneDevice = function (device) {
	if (device.index() === '_new') {
		ViewModels.paymentdevices.verifonesettings.remove(device);
	} else {
		ViewModels.paymentdevices.verifonesettings.destroy(device);
	}
};

// P2PE Devices
var oP2PEdevice = function () {
    return {
        index: ko.observable('_new'),
        data: {
            kioskid: ko.observable('_NEW_'),
            deviceip: ko.observable(''),
            deviceport: ko.observable(''),
            lane: ko.observable(''),
            registerid: ko.observable('')
        }
    };
};

var addP2PEDevice = function () {
ViewModels.paymentdevices.ippsettings.push(oP2PEdevice());
$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
ViewModelValidators.paymentdevices.form();
};

	var removeP2PEDevice = function (device) {
		if (device.index() === '_new') {
			ViewModels.paymentdevices.ippsettings.remove(device);
			} else {
			ViewModels.paymentdevices.ippsettings.destroy(device);
}
};

	// CardConnect P2PE Devices
	var oCCP2PEdevice = function () {
		return {
			index: ko.observable('_new'),
			data: {
				kioskid: ko.observable('_NEW_'),
				deviceid: ko.observable(''),
				emvenabled: ko.observable(false),
				nfcenabled: ko.observable(false)
			}
		};
	};

	var addCCP2PEDevice = function () {
		ViewModels.paymentdevices.ccippsettings.push(oCCP2PEdevice());
		$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
		ViewModelValidators.paymentdevices.form();
	};

	var removeCCP2PEDevice = function (device) {
		if (device.index() === '_new') {
			ViewModels.paymentdevices.ccippsettings.remove(device);
		} else {
			ViewModels.paymentdevices.ccippsettings.destroy(device);
		}
	};

// Tender Retail Devices
var oTenderRetailDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable(''),
			terminalid: ko.observable('_NEW_')
		}
	};
};

var addTenderRetailDevice = function () {
	ViewModels.paymentdevices.tenderretailsettings.push(oTenderRetailDevice());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removeTenderRetailDevice = function (device) {
	if (device.index() === '_new') {
		ViewModels.paymentdevices.tenderretailsettings.remove(device);
	} else {
		ViewModels.paymentdevices.tenderretailsettings.destroy(device);
	}
};

// FreedomPay Registers
// Note: These are displayed in multiple spots.
var opdFreedomPayRegister = function () {
	var ret =  {
		index: ko.observable('_new'),
		data: {		    
		    pdfplocationid: ko.observable(''),
		    pdfppcid: ko.observable(''),
		    pdfpterminalid: ko.observable(''),
		    pdfpregisterid: ko.observable(''),
		    pdfpstoreid: ko.observable(''),
		    pdfpallowoffline: ko.observable(false),
		    pdfemvdata: ko.observable(false),
		    pdfpclientid: ko.observable(''),
		    pdfpurl: ko.observable(''),
		    pdfmultilane: ko.observable(false),
		    pdfpuniquename: ko.computed(
                 {
                     read: function () {

                         try {
                             var locid = ret.data.pdfplocationid();
                             var pcid = ret.data.pdfppcid();
                             var str = "";
                             if (locid && pcid) {
                                 str = locid + '-' + pcid;
                             } 
                             if (!locid && pcid) {
                                 str = pcid;
                             }
                             if (locid && !pcid) {
                                 str = locid;
                             }
                             if (!locid && !pcid && (str === '-' || str ==='')) {
                                 str = "_new_";
                             }
                           
                             return str;
                         }
                         catch (e) {
                             console.log("uniqueName computed error: " + e.message);
                             return "_new_";
                         }
                     },
                     deferEvaluation: true
		    })		    
		}	
	};

	return ret;

};

var addpdFreedomPayRegister = function () {
	ViewModels.paymentdevices.pdfpdevices.push(opdFreedomPayRegister());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removepdFreedomPayRegister = function (register) {
	if (register.index() === '_new') {
		ViewModels.paymentdevices.pdfpdevices.remove(register);
	} else {
		ViewModels.paymentdevices.pdfpdevices.destroy(register);
	}
};

// Mercury Pay Card Processing
var oMercuryPayOverride = function () {
	return {
		index: ko.observable('_new'),
		data: {
			id: ko.observable(''),
			merchantid: ko.observable(''),
			password: ko.observable('')
		}
	};
};
var addMercuryPayOverride = function () {
	ViewModels.creditcardprocessing.mercurymultirvcoverrides.push(oValueLinkOverride());
	//$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.creditcardprocessing.form();
};
var removeMercuryPayOverride = function (selectedObject) {
	if (selectedObject.index() === '_new') {
		ViewModels.creditcardprocessing.mercurymultirvcoverrides.remove(selectedObject);
	} else {
		ViewModels.creditcardprocessing.mercurymultirvcoverrides.destroy(selectedObject);
	}
};

// Mercury Pay Devices
var oMercuryPayDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			mercurypcid: ko.observable(''),
			mercurylaneid: ko.observable(''),
			mercurydevicetype: ko.observable(''),
			mercurydevicepadtype: ko.observable(''),
			mercurydevicecomport: ko.observable(''),
			mercuryoverrideoperatorid: ko.observable(''),
			mercuryoverridemerchantid: ko.observable(''),
		    mercuryallowoffline: ko.observable('')
		}
	};
};

var addMercuryDevice = function () {
	ViewModels.paymentdevices.mercurydevices.push(oMercuryPayDevice());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removeMercuryDevice = function (device) {
	if (device.index() === '_new') {
		ViewModels.paymentdevices.mercurydevices.remove(device);
	} else {
		ViewModels.paymentdevices.mercurydevices.destroy(device);
	}
};

// Cayan Genius Devices
var oCayanGeniusDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			terminalid: ko.observable(''),
			registernumber: ko.observable(''),
			deviceip: ko.observable(''),
			deviceport: ko.observable(''),
			devicetimeout: ko.observable(''),
			enableemvonreceipt: ko.observable('')			
		}
	};
};

var addCayanGeniusDevice = function () {
    ViewModels.paymentdevices.cayangeniusdevices.push(oCayanGeniusDevice());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removeCayanGeniusDevice = function (device) {
	if (device.index() === '_new') {
	    ViewModels.paymentdevices.cayangeniusdevices.remove(device);
	} else {
	    ViewModels.paymentdevices.cayangeniusdevices.destroy(device);
	}
};


// Adyen Devices
var oAdyenDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			terminalid: ko.observable(''),
			devicelocalapiendpointurl: ko.observable(''),
			devicetimeout: ko.observable(''),
			adyencryptoversion: ko.observable(''),
			encryptionkeyidentifier: ko.observable(''),
			encryptionpassword: ko.observable(''),
			encryptionkeyversion: ko.observable('')
		}
	};
};

var addAdyenDevice = function () {
	ViewModels.paymentdevices.adyendevices.push(oAdyenDevice());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removeAdyenDevice = function (device) {
	if (device.index() === '_new') {
		ViewModels.paymentdevices.adyendevices.remove(device);
	} else {
		ViewModels.paymentdevices.adyendevices.destroy(device);
	}
};

// Verifone Point Devices
var oVerifonePointDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),			
			deviceip: ko.observable(''),			
			eventtimeoutseconds: ko.observable('90')
		}
	};
};

var addVerifonePointDevice = function () {
	ViewModels.paymentdevices.verifonepointdevices.push(oVerifonePointDevice());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};


var removeVerifonePointDevice = function (device) {
	if (device.index() === '_new') {
		ViewModels.paymentdevices.verifonepointdevices.remove(device);
	} else {
		ViewModels.paymentdevices.verifonepointdevices.destroy(device);
	}
};

// First Data Swipe
var oFirstDataSwipeDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			firstdataswipepcid: ko.observable(''),
			firstdataswipeterminalid: ko.observable(''),
			firstdataswipeunattended: ko.observable(false)
		}
	};
};

var addFirstDataSwipeDevice = function () {
	ViewModels.paymentdevices.firstdataswipedevices.push(oFirstDataSwipeDevice());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentdevices.form();
};

var removeFirstDataSwipeDevice = function (device) {
	if (device.index() === '_new') {
		ViewModels.paymentdevices.firstdataswipedevices.remove(device);
	} else {
		ViewModels.paymentdevices.firstdataswipedevices.destroy(device);
	}
};

// sims
var oSIM = function () {
	return {
		index: ko.observable('_new'),
		data: {
			paymenttype: ko.observable(''),
			interfacenumber: ko.observable(''),
			servicename: ko.observable(''),
			requesttransform: ko.observable(''),
			responsetransform: ko.observable(''),
			validatesp: ko.observable('')
		}
	};
};

var addSIM = function () {
	ViewModels.loyaltyinterface.sims.push(oSIM());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeSIM = function (sim) {
	if (sim.index() === '_new') {
		ViewModels.loyaltyinterface.sims.remove(sim);
	} else {
		ViewModels.loyaltyinterface.sims.destroy(sim);
	}
};
var oValueLinkOverride = function () {
	return {
		index: ko.observable('_new'),
		data: {
			id: ko.observable(''),
			merchantid: ko.observable(''),
			terminalid: ko.observable(''),
			storenumber: ko.observable(''),
			DID: ko.observable('')
		}
	};
};

var oValueLinkOverride = function () {
	return {
		index: ko.observable('_new'),
		data: {
			id: ko.observable(''),
			merchantid: ko.observable('_NEW_'),
			terminalid: ko.observable(''),
			storenumber: ko.observable(''),
			DID: ko.observable('')
		}
	};
};

var addValueLinkOverride = function () {
	ViewModels.loyaltyinterface.vllmultirvcoverrides.push(oValueLinkOverride());
	$('#sims a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var removeValueLinkOverride = function (ValueLinkOverride) {
	if (ValueLinkOverride.index() === '_new') {
		ViewModels.loyaltyinterface.vllmultirvcoverrides.remove(ValueLinkOverride);
	} else {
		ViewModels.loyaltyinterface.vllmultirvcoverrides.destroy(ValueLinkOverride);
	}
};

var oSncCardType = function () {
	return {
		index: ko.observable('_new'),
		data: {
			snctype: ko.observable('_NEW_'),
			sncbase: ko.observable(''),
			sncdiscount: ko.observable(''),
			sncpatrons: ko.observable('')
		}
	};
};

var removeSncCardType = function (snccardtype) {
	if (snccardtype.index() === '_new') {
		ViewModels.loyaltyinterface.snccardtypes.remove(snccardtype);
	} else {
		ViewModels.loyaltyinterface.snccardtypes.destroy(snccardtype);
	}
};

var addSncCardType = function () {
	ViewModels.loyaltyinterface.snccardtypes.push(oSncCardType());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var oUGrydTerminal = function () {
    return {
        index: ko.observable('_new'),
        data: {
            ugrydterminalid: ko.observable('_NEW_'),
            ugrydterminalregister: ko.observable(''),
            ugrydterminalpcid: ko.observable('')
        }
    };
};

var removeUGrydTerminal = function (ugrydterminal) {
    if (ugrydterminal.index() === '_new') {
        ViewModels.loyaltyinterface.ugrydterminals.remove(ugrydterminal);
    } else {
        ViewModels.loyaltyinterface.ugrydterminals.destroy(ugrydterminal);
    }
};

var addUGrydTerminal = function () {
    ViewModels.loyaltyinterface.ugrydterminals.push(oUGrydTerminal());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
};

var oUGrydV2Terminal = function () {
    return {
        index: ko.observable('_new'),
        data: {
            ugrydV2terminalpcid: ko.observable('_NEW_'),
            ugrydV2terminalid: ko.observable(''),
			ugrydV2terminalregister: ko.observable(''),
			ugrydV2terminaltenderidfilter: ko.observable(''),
			ugrydV2terminalforcenooffline: ko.observable(false),
			ugrydV2terminalofflineusessearchpath: ko.observable(false),
			ugrydV2terminalonlymealsallowed: ko.observable(false)
        }
    };
};

var removeUGrydV2Terminal = function (ugrydV2terminal) {
    if (ugrydV2terminal.index() === '_new') {
        ViewModels.loyaltyinterface.ugrydV2terminals.remove(ugrydV2terminal);
    } else {
        ViewModels.loyaltyinterface.ugrydV2terminals.destroy(ugrydV2terminal);
    }
};

var addUGrydV2Terminal = function () {
    ViewModels.loyaltyinterface.ugrydV2terminals.push(oUGrydV2Terminal());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.loyaltyinterface.form();
};

var oUGrydV2OfflineTender = function () {
	return {
		index: ko.observable('_new'),
		data: {
			ugrydV2offlinetenderid: ko.observable('_NEW_'),
			ugrydV2offlinetenderaccountdisplayname: ko.observable(''),
			ugrydV2offlinetenderaccounttype: ko.observable(''),
			ugrydV2offlinetenderpaymentsystemtype: ko.observable(''),
			ugrydV2offlinetenderbalance: ko.observable('100.00'),
			ugrydV2offlinetendertaxable: ko.observable(false),
			ugrydV2offlinetenderdiscountpercent: ko.observable('0.00'),
			ugrydV2offlinetenderdiscountamount: ko.observable('0.00')
		}
	};
};

var removeUGrydV2OfflineTender = function (ugrydV2offlinetender) {
	if (ugrydV2offlinetender.index() === '_new') {
		ViewModels.loyaltyinterface.ugrydV2offlinetenders.remove(ugrydV2offlinetender);
	} else {
		ViewModels.loyaltyinterface.ugrydV2offlinetenders.destroy(ugrydV2offlinetender);
	}
};

var addUGrydV2OfflineTender = function () {
	ViewModels.loyaltyinterface.ugrydV2offlinetenders.push(oUGrydV2OfflineTender());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

var oAtriumTerminal = function () {
	return {
		index: ko.observable('_new'),
		data: {
			atriumterminalpcid: ko.observable('_NEW_'),
			atriumterminalid: ko.observable('')
		}
	};
};

var removeAtriumTerminal = function (atriumterminal) {
	if (atriumterminal.index() === '_new') {
		ViewModels.loyaltyinterface.atriumterminals.remove(atriumterminal);
	} else {
		ViewModels.loyaltyinterface.atriumterminals.destroy(atriumterminal);
	}
};

var addAtriumTerminal = function () {
	ViewModels.loyaltyinterface.atriumterminals.push(oAtriumTerminal());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.loyaltyinterface.form();
};

// payment profiles
var oPaymentProfiles = function (paymentProfileIndex, isMobileAppPP) {
	var ppName = '_NEW_';
	if (isMobileAppPP) {
		ppName = 'Mobile App';
	}

	return {
		index: ko.observable('_new'),
		data: {
		    ppname: ko.observable(ppName),
		    ppautoadvanceontimeout: ko.observable(0),
		    generictenders: ko.observableArray([]),
		    pptakeoutflag: ko.observable(false),
		    ppdineinflag: ko.observable(false),
		    ppdebitflag: ko.observable(false),
		    ppcreditflag: ko.observable(false),
		    ppcashflag: ko.observable(false),
		    ppcouponflag: ko.observable(false),
		    pployaltyflag: ko.observable(false),
		    pployalty2flag: ko.observable(false),
		    pproomchargeflag: ko.observable(false),
		    ppcounterflag: ko.observable(false),
		    ppemployeeflag: ko.observable(false),
		    ppcompflag: ko.observable(false),
		    pppromoflag: ko.observable(false),
		    pppagerenabled: ko.observable(false),
		    ppsplitpager: ko.observable(false),
		    ppdisablenamepager: ko.observable(false),
		    ppdisablenumberpager: ko.observable(false),
		    ppguestpromptalways: ko.observable(false),
		    ppguestname: ko.observable(),
		    ppguestpromptnorouting: ko.observable(false),
		    ppminguestlength: ko.observable(0),
		    ppmaxguestlength: ko.observable(0),
		    ppmaxlength: ko.observable(0),
		    ppminvalue: ko.observable(0),
		    ppmaxvalue: ko.observable(0),
		    ppskipgreenreceipt: ko.observable(false),
		    ppskippreptime: ko.observable(false),
		    ppautodiscounts: ko.observable(false),
		    discounts: ko.observableArray([]),
			ppordertypeautodiscounts: ko.observable(false),			
			ordertypediscounts: ko.observableArray([]),
			pptenderautodiscounts: ko.observable(false),
			tenderautodiscounts: ko.observableArray([]),
			posfilter: ko.observableArray([]),
			ppordertype: ko.observableArray([]),
			ppordertypefilters: ko.observable(false),
			ppordertypefilterdetails: ko.observableArray([]),
			pployaltyisexternallyauthenticated: ko.observable(false),
			pployalty2isexternallyauthenticated: ko.observable(false),
			ppautodisctenderselect: ko.observableArray([])
		}
	};
};

var addPaymentProfile = function () {
    ViewModels.paymentprofiles.mpaymentprofiles.push(oPaymentProfiles(ViewModels.paymentprofiles.mpaymentprofiles().length));
	$('#paymentprofiles a.title').last().click();
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.paymentprofiles.form();
	AddRemoveDiscount();
};

var removePaymentProfile = function (paymentProfile) {
    if (paymentProfile.index() === '_new') {
        ViewModels.paymentprofiles.mpaymentprofiles.remove(paymentProfile);
    } else {
        ViewModels.paymentprofiles.mpaymentprofiles.destroy(paymentProfile);
    }
};

var AddMobileAppPaymentProfile = function () {
	return $.Deferred(function (def) {
		var found = false;
		$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (i, paymentProfile) {
			if (paymentProfile.data.ppname() === 'Mobile App') {
				found = true;
			}
		});

		if (found === false) {
				ViewModels.paymentprofiles.mpaymentprofiles.push(oPaymentProfiles(ViewModels.paymentprofiles.mpaymentprofiles().length, true));
				$('#paymentprofiles a.title').last().click();
				$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
				ViewModelValidators.paymentprofiles.form();
		}
		def.resolve();
	}).promise();
};

// print queue
var oPrintQueue = function () {
	return {
		index: ko.observable('_new'),
		data: {
			name: ko.observable(''),
			type: ko.observable('Kitchen;Report;VOID'),
			tender: ko.observable(''),
			queueprinters: ko.observableArray()
		}
	};
};

var removePrintQueue = function (printQueue) {
	if (printQueue.index() === '_new') {
		ViewModels.serverprinter.printqueues.remove(printQueue);
	} else {
		ViewModels.serverprinter.printqueues.destroy(printQueue);
	}
};

var addPrintQueue = function () {
	ViewModels.serverprinter.printqueues.push(oPrintQueue());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.serverprinter.form();
};


// printers
var oQueuePrinter = function () {
	return {
		index: ko.observable('_new'),
		data: {
			name: ko.observable(''),
			driver: ko.observable('')
		}
	};
};

var removePrinter = function (printerQueue) {
	if (this.index() === '_new') {
		printerQueue.data.queueprinters.remove(this);
	} else {
		printerQueue.data.queueprinters.destroy(this);
	}
};

var addPrinter = function (printerQueue) {
	printerQueue.data.queueprinters.push(oQueuePrinter());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.serverprinter.form();
};


// pos itouch terminals
var oPositouchTerminal = function () {
	return {
		index: ko.observable('_new'),
		data: {
			deviceid: ko.observable('_NEW_'),
			terminalid: ko.observable(''),
			costcenter: ko.observable('')
		}
	};
};
var removePositouchterminal = function (pos) {
	if (pos.index() === '_new') {
		ViewModels.posinterface.positouchterminals.remove(pos);
	} else {
		ViewModels.posinterface.positouchterminals.destroy(pos);
	}

};
var addPositouchterminal = function () {
	ViewModels.posinterface.positouchterminals.push(oPositouchTerminal());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};
var oIbm4690TerminalUser = function () {
	return {
		index: ko.observable('_new'),
		data: {
			kioskid: ko.observable('_NEW_'),
			terminaluser: ko.observable(''),
			terminalpassword: ko.observable(''),
			terminal: ko.observable('')
		}
	};
};
var removeibm4690terminaluser = function (pos) {
	if (pos.index() === '_new') {
		ViewModels.posinterface.ibm4690terminalusers.remove(pos);
	} else {
		ViewModels.posinterface.ibm4690terminalusers.destroy(pos);
	}

};
var addibm4690terminaluser = function () {
	ViewModels.posinterface.ibm4690terminalusers.push(oIbm4690TerminalUser());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};
//start end days
var oibm4690StartEndDay = function () {
	return {
		index: ko.observable('_new'),
		data: {
			day: ko.observable('_NEW_'),
			start: ko.observable(''),
			end: ko.observable(''),
		}
	};
};
var removeibm4690startenddays = function (pos) {
	if (pos.index() === '_new') {
	    ViewModels.posinterface.ibm4690startenddays.remove(pos);
	} else {
	    ViewModels.posinterface.ibm4690startenddays.destroy(pos);
	}

};
var addibm4690startenddays = function () {
	ViewModels.posinterface.ibm4690startenddays.push(oibm4690StartEndDay());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};
//start end days


// revenue center
var oRevenueCenter = function () {
	return {
		index: ko.observable('_new'),
		data: {
			id: ko.observable('_NEW_'),
			locationid: ko.observable(''),
			serversarclient: ko.observable(''),
			splittendermenuid: ko.observable(''),
			taxexemptmenuid: ko.observable(''),
			driver: ko.observable(''),
			needassistance: ko.observable(''),
			holdcounter: ko.observable('')
		}
	};
};

var removeRevenuecenter = function (revCenter) {
	if (revCenter.index() === '_new') {
		ViewModels.posinterface.revenuecenters.remove(revCenter);
	} else {
		ViewModels.posinterface.revenuecenters.destroy(revCenter);
	}
};

var addRevenuecenter = function () {
	ViewModels.posinterface.revenuecenters.push(oRevenueCenter());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();

};

var oMicrosOrderTypes = function () {
	return {
		index: ko.observable('_new'),
		data: {
			micros9700ordertype: ko.observable(''),
			micros9700ordertypeid: ko.observable('_NEW_'),
		}
	};
};

var removeMicrosordertypes = function (microsOrdertypes) {
	if (microsOrdertypes.index() === '_new') {
		ViewModels.posinterface.microsordertypes.remove(microsOrdertypes);
	} else {
		ViewModels.posinterface.microsordertypes.destroy(microsOrdertypes);
	}
};

var addMicrosordertypes = function () {
	ViewModels.posinterface.microsordertypes.push(oMicrosOrderTypes());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();

};


// micro 3700 COM devices
var oMicros3700Device = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			revenuecenter: ko.observable(''),
			employeeid: ko.observable(''),
			micros3700COMdeviceRevenueCenters: ko.observableArray()
		}
	};
};

var oMicros3700Location = function () {
    return {
        index: ko.observable('_new'),
        data: {
            locationid: ko.observable('_NEW_'),
            pricetier: ko.observable('')
        }
    };
};

var removeMicros3700COMdevices = function (microsDevice) {
	if (microsDevice.index() === '_new') {
		ViewModels.posinterface.micros3700COMdevices.remove(microsDevice);
	} else {
		ViewModels.posinterface.micros3700COMdevices.destroy(microsDevice);
	}
};

var addMicros3700COMdevices = function () {
	ViewModels.posinterface.micros3700COMdevices.push(oMicros3700Device());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};

var removeMicros3700devices = function (microsDevice) {
    if (microsDevice.index() === '_new') {
        ViewModels.posinterface.micros3700devices.remove(microsDevice);
    } else {
        ViewModels.posinterface.micros3700devices.destroy(microsDevice);
    }
};

var addMicros3700devices = function () {
    ViewModels.posinterface.micros3700devices.push(oMicros3700Device());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.posinterface.form();
};

var addMicros3700locations = function () { 
    ViewModels.posinterface.micros3700Location.push(oMicros3700Location());
    $('input.required, input.ip, input.unique, input.number').focusout();
    ViewModelValidators.posinterface.form();
};

var removeMicros3700locations = function (microsLocation) {
    if (microsLocation.index() === '_new') {
        ViewModels.posinterface.micros3700Location.remove(microsLocation);
    } else {
        ViewModels.posinterface.micros3700Location.destroy(microsLocation);
    }
};

// micro 3700 device revenue centers
var oMicros3700DeviceRevenueCenter = function () {
    return {
        index: ko.observable('_new'),
        data: {
            id: ko.observable('_NEW_'),
            locationid: ko.observable(''),
            employeeid: ko.observable('')
        }
    };
};

var removeMicros3700COMdeviceRevenueCenters = function (device) {
    if (this.index() === '_new') {
        device.data.micros3700COMdeviceRevenueCenters.remove(this);
    } else {
        device.data.micros3700COMdeviceRevenueCenters.destroy(this);
    }
};

var addMicros3700COMdeviceRevenueCenters = function (device) {
    device.data.micros3700COMdeviceRevenueCenters.push(oMicros3700DeviceRevenueCenter());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.posinterface.form();
};


// Micros Simphony V25 Device
var oMicrosSimphonyV25Device = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			revenuecenter: ko.observable(''),
			employeeid: ko.observable(''),
			microsSimphonyV25RevenueCenters: ko.observableArray()
		}
	};
};

var removeMicrosSimphonyV25devices = function (microsDevice) {
	if (microsDevice.index() === '_new') {
		ViewModels.posinterface.microsSimphonyV25devices.remove(microsDevice);
	} else {
		ViewModels.posinterface.microsSimphonyV25devices.destroy(microsDevice);
	}
};

var addMicrosSimphonyV25devices = function () {
	ViewModels.posinterface.microsSimphonyV25devices.push(oMicrosSimphonyV25Device());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};

//Micros Simphony V25 Order Types
var RevalidateOrderTypesv25 = function () {
    _counter = 0;
    ko.utils.arrayForEach(ViewModels.posinterface.microsSimphonyV25dinein(), function (obj) {
        if (obj !== undefined) {
            if (obj['_destroy'] !== undefined) {
                ViewModels.posinterface.microsSimphonyV25dinein.remove(obj);
            } else {
                obj.index(_counter);
                _counter++;
            }
        }
    });
    if (_counter === 0) {
        ViewModels.posinterface.microsSimphonyV25dinein.push(oMicrosv25OrderType('DINEIN'));
    }

    _counter = 0;
    ko.utils.arrayForEach(ViewModels.posinterface.microsSimphonyV25takeout(), function (obj) {
        if (obj !== undefined) {
            if (obj['_destroy'] !== undefined) {
                ViewModels.posinterface.microsSimphonyV25takeout.remove(obj);
            } else {
                obj.index(_counter);
                _counter++;
            }
        }
    });
    if (_counter === 0) {
        ViewModels.posinterface.microsSimphonyV25takeout.push(oMicrosv25OrderType('TAKEOUT'));
    }
}

//micro v25 order types
var oMicrosv25OrderType = function (ordertype) {
    return {
        index: ko.observable('_new'),
        data: {
            ordertype: ko.observable(ordertype),
            ordertypeid: ko.observable(''),
            tendermediaid: ko.observable('')
        }
    }
}




//3700 order types
var RevalidateOrderTypes = function () {
    _counter = 0;
    ko.utils.arrayForEach(ViewModels.posinterface.micros3700COMdinein(), function (obj) {
        if (obj !== undefined) {
            if (obj['_destroy'] !== undefined) {
                ViewModels.posinterface.micros3700COMdinein.remove(obj);
            } else {
                obj.index(_counter);
                _counter++;
            }
        }
    });
    if (_counter === 0) {
        ViewModels.posinterface.micros3700COMdinein.push(oMicros3700OrderType('DINEIN'));
    }

    _counter = 0;
    ko.utils.arrayForEach(ViewModels.posinterface.micros3700COMtakeout(), function (obj) {
        if (obj !== undefined) {
            if (obj['_destroy'] !== undefined) {
                ViewModels.posinterface.micros3700COMtakeout.remove(obj);
            } else {
                obj.index(_counter);
                _counter++;
            }
        }
    });
    if (_counter === 0) {
        ViewModels.posinterface.micros3700COMtakeout.push(oMicros3700OrderType('TAKEOUT'));
    }

    _counter = 0;
    ko.utils.arrayForEach(ViewModels.posinterface.micros3700dinein(), function (obj) {
        if (obj !== undefined) {
            if (obj['_destroy'] !== undefined) {
                ViewModels.posinterface.micros3700dinein.remove(obj);
            } else {
                obj.index(_counter);
                _counter++;
            }
        }
    });
    if (_counter === 0) {
        ViewModels.posinterface.micros3700dinein.push(oMicros3700OrderType('DINEIN'));
    }

    _counter = 0;
    ko.utils.arrayForEach(ViewModels.posinterface.micros3700takeout(), function (obj) {
        if (obj !== undefined) {
            if (obj['_destroy'] !== undefined) {
                ViewModels.posinterface.micros3700takeout.remove(obj);
            } else {
                obj.index(_counter);
                _counter++;
            }
        }
    });
    if (_counter === 0) {
        ViewModels.posinterface.micros3700takeout.push(oMicros3700OrderType('TAKEOUT'));
    }
}

//micro 3700 order types
var oMicros3700OrderType = function (ordertype) {
    return {
        index: ko.observable('_new'),
        data: {
            ordertype: ko.observable(ordertype),
            ordertypeid: ko.observable(''),
            tendermediaid: ko.observable('')
        }
    }
}

// micros simphony revenue center
var oMicrosSimphonyRevenueCenter = function () {
	return {
		index: ko.observable('_new'),
		data: {
			id: ko.observable('_NEW_'),
			locationid: ko.observable(''),
			defaultworkstationid: ko.observable(''),
			propertyid: ko.observable(''),
			defaultpricelevel: ko.observable('')
		}
	};
};

var removemicrossimphonyrevenuecenter = function (simRevCenter) {
	if (simRevCenter.index() === '_new') {
		ViewModels.posinterface.microssimphonyrevenuecenters.remove(simRevCenter);
	} else {
		ViewModels.posinterface.microssimphonyrevenuecenters.destroy(simRevCenter);
	}
};

var addmicrossimphonyrevenuecenter = function () {
	ViewModels.posinterface.microssimphonyrevenuecenters.push(oMicrosSimphonyRevenueCenter());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};


// micros simphony device
var oMicrosSimphonyDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			workstationid: ko.observable('')
		}
	};
};

var removemicrossimphonydevice = function (simDevice) {
	if (simDevice.index() === '_new') {
		ViewModels.posinterface.microssimphonydevices.remove(simDevice);
	} else {
		ViewModels.posinterface.microssimphonydevices.destroy(simDevice);
	}
};

var addmicrossimphonydevice = function () {
	ViewModels.posinterface.microssimphonydevices.push(oMicrosSimphonyDevice());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};


// revelation tpg profit center
var oRevelationTPGProfitcenter = function () {
	return {
		index: ko.observable('_new'),
		data: {
			Location: ko.observable(''),
			Host: ko.observable(''),
			Port: ko.observable(''),
			Timeout: ko.observable(''),
			EmployeeID: ko.observable(''),
			ProfitCenterID: ko.observable(''),
			SplitTenderPOSID: ko.observable(''),
			DiscountPOSID: ko.observable(''),
			ClientID: ko.observable(''),
			AuthorizationCode: ko.observable('')
		}
	};
};

var removerevelationtpgprofitcenter = function (revProCenter) {
	if (revProCenter.index() === '_new') {
		ViewModels.posinterface.revelationtpgprofitcenters.remove(revProCenter);
	} else {
		ViewModels.posinterface.revelationtpgprofitcenters.destroy(revProCenter);
	}
};

var addrevelationtpgprofitcenter = function () {
	ViewModels.posinterface.revelationtpgprofitcenters.push(oRevelationTPGProfitcenter());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};


// HSI Screen Group
var oHIScreenGroup = function () {
	return {
		index: ko.observable('_new'),
		data: {
			screenid: ko.observable('')
		}
	};
};

var removeHsiScreenGroup = function (hsiScreen) {
	if (hsiScreen.index() === '_new') {
		ViewModels.posinterface.hsiscreengroup.remove(hsiScreen);
	} else {
		ViewModels.posinterface.hsiscreengroup.destroy(hsiScreen);
	}
};

var addHsiScreenGroup = function () {
	ViewModels.posinterface.hsiscreengroup.push(oHIScreenGroup());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};

// netpos Terminals
var NetPosTerminals = function () {
	return {
		index: ko.observable('_new'),
		data: {
			deviceid: ko.observable('_NEW_'),
			terminalid: ko.observable('')
		}
	};
};

var removenetposterminals = function (netposterm) {
	if (netposterm.index() === '_new') {
		ViewModels.posinterface.netposterminals.remove(netposterm);
	} else {
		ViewModels.posinterface.netposterminals.destroy(netposterm);
	}
};

var addnetposterminals = function () {
	ViewModels.posinterface.netposterminals.push(NetPosTerminals());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};

// Halo Stores
var oHaloStor = function () {
	return {
		index: ko.observable('_new'),
		data: {
			storeid: ko.observable('_NEW_'),
			locationid: ko.observable('')
		}
	};
};

var removeHaloStores = function (haloStore) {
	if (haloStore.index() === '_new') {
		ViewModels.posinterface.halostores.remove(haloStore);
	} else {
		ViewModels.posinterface.halostores.destroy(haloStore);
	}
};

var addHaloStores = function () {
	ViewModels.posinterface.halostores.push(oHaloStor());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};

// Epicore Registers
var oEpicorRegister = function () {
	return {
		index: ko.observable('_new'),
		data: {
			pcid: ko.observable('_NEW_'),
			number: ko.observable(''),
			employeeid: ko.observable('')
		}
	};
};

var removeEpicorRegisters = function (epicReg) {
	if (epicReg.index() === '_new') {
		ViewModels.posinterface.epicorregisters.remove(epicReg);
	} else {
		ViewModels.posinterface.epicorregisters.destroy(epicReg);
	}
};

var addEpicorRegisters = function () {
	ViewModels.posinterface.epicorregisters.push(oEpicorRegister());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.posinterface.form();
};

// Epicore External Registers
//
var oEpicorExternalTender = function () {
    return {
        index: ko.observable('_new'),
        data: {
            generictendertype: ko.observable(''),
            posCode: ko.observable(0),
        }
    };
};

var removeEpicorExternalTender = function (epicETIndex) {
    if (epicETIndex.index() === '_new') {
        ViewModels.posinterface.epicorexternaltender.remove(epicETIndex);
    } else {
        ViewModels.posinterface.epicorexternaltender.destroy(epicETIndex);
    }
};

var addEpicorExternalTender = function () {
    ViewModels.posinterface.epicorexternaltender.push(oEpicorExternalTender());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.posinterface.form();
};

// External Tenders
var oExternalTender = function (index, type, name) {
	return {
		index: ko.observable('_new'),
		data: {
			paymenttype: ko.observable(type),
			enabled: ko.observable(false),
			name: ko.observable(name),
			nextgenerictender: ko.observable(''),
			required: ko.observable(false),
			paymenttypedisplay: ko.observable(index),
			discounts: ko.observableArray([])
		}
	};
};

var addExternalTenderOverflow = function (parent, event) {

	var genericTendersCount = parseInt(parent.data.generictenders().length);

	if (genericTendersCount >= 10 && genericTendersCount <= 29) {

		var found = false;
		var newExtTenderIndex = genericTendersCount + 1;
		var newExtTenderType = 'generictender' + newExtTenderIndex;
		var newExtTenderName = 'External Tender ' + newExtTenderIndex;

		$.each(parent.data.generictenders(), function (i, tender) {

			if (newExtTenderType === tender.data.paymenttype()) {
				if (tender['_destroy'] !== true) {
					found = true;
					return false;
				}
			}
		});

		if (!found) {
			parent.data.generictenders.push(oExternalTender(newExtTenderIndex, newExtTenderType, newExtTenderName));
		}

	}

	if (genericTendersCount >= 29) {
		// max external tenders reached, hide add button
		$(event.target).hide();
    }

	ViewModelValidators.paymentprofiles.form();
};

// Omnivore
var newOmnivoreLocation = function () {
    return {
        index: ko.observable('_new'),
        data: {
            nexlocationid: ko.observable('_NEW_'),
            omnivorelocationid: ko.observable(''),
            omnivoreapiaccesstoken: ko.observable(''),
            omnivoreemployeeid: ko.observable(''),
            omnivorerevenuecenterid: ko.observable(''),
            omnivoretendercreditcode: ko.observable(''),
            omnivoretendercountercode: ko.observable(''),
            omnivoretenderloyaltycode: ko.observable(''),
            omnivoretenderdiscountcode: ko.observable(''),
            omnivorepaymenttype: ko.observable('3rd_party'),
            omnivoreupdateitems: ko.observable('true'),
            omnivoreupdateitemsfreq: ko.observable('1440'),
            omnivoreupdatepricelevel: ko.observable('1'),
            omnivorecalculatetotalsactive: ko.observable('true'),
            omnivoreorderstatusfrequency: ko.observable('60'),
            omnivorediscountsonly: ko.observable('true'),
			omnivoreservicechargestaxexempt: ko.observable('true'),
			omnivorekdsordernumber: ko.observable('false'),
			omnivorekdsordernumberprefix: ko.observable('')
        }
    };
};

var addOmnivoreLocation = function () {
    ViewModels.posinterface.omnivoreLocation.push(newOmnivoreLocation());
    $('input.required, input.ip, input.unique, input.number').focusout();
    ViewModelValidators.posinterface.form();
};

var removeOmnivoreLocation = function (omniLocation) {
    if (omniLocation.index() === '_new') {
        ViewModels.posinterface.omnivoreLocation.remove(omniLocation);
    } else {
        ViewModels.posinterface.omnivoreLocation.destroy(omniLocation);
    }
};

var newOmnivoreDevice = function () {
    return {
        index: ko.observable('_new'),
        data: {
            nexpcid: ko.observable('_NEW_'),
            omnivoredevicerevenuecenterid: ko.observable('')
        }
    };
};

var addOmnivoreDevice = function () {
    ViewModels.posinterface.omnivoreDevice.push(newOmnivoreDevice());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
    ViewModelValidators.posinterface.form();
};

var removeOmnivoreDevice = function (omniDevice) {
    if (omniDevice.index() === '_new') {
        ViewModels.posinterface.omnivoreDevice.remove(omniDevice);
    } else {
        ViewModels.posinterface.omnivoreDevice.destroy(omniDevice);
    }
};

// Revel
var oRevelLocation = function () {
    return {
        index: ko.observable('_new'),
        data: {
            revelid: ko.observable('_NEW_'),
            revelapikey: ko.observable(''),
            revelapisecret: ko.observable(''),
            revelestablishmentid: ko.observable(''),
            reveltendercountercode: ko.observable(''),
            reveltendercreditcode: ko.observable(''),
            revelupdateitems: ko.observable('true'),
            revelupdateitemsfreq: ko.observable('1440'),
            revelcalculatetotalsactive: ko.observable('true'),
            revelpunchhdiscountcode: ko.observable('')
        }
    };
};

var addRevelLocation = function () {
    ViewModels.posinterface.revelLocation.push(oRevelLocation());
    $('input.required, input.ip, input.unique, input.number').focusout();
    ViewModelValidators.posinterface.form();
};

var removeRevelLocation = function (revelLocation) {
    if (revelLocation.index() === '_new') {
        ViewModels.posinterface.revelLocation.remove(revelLocation);
    } else {
        ViewModels.posinterface.revelLocation.destroy(revelLocation);
    }
};

// Subway Fresh
var newSubwayLocation = function () {
	return {
		index: ko.observable('_new'),
		data: {
			nexlocationid: ko.observable('_NEW_'),
			subwaylocationid: ko.observable(''),
			subwayfreshapiclientid: ko.observable(''),
			subwayfreshapiclientsecret: ko.observable(''),
			subwayupdateitems: ko.observable('true'),
			subwayupdateitemsfreq: ko.observable('1440'),
			subwayupdatepricelevel: ko.observable('1'),
			subwayfreshordersourcetype: ko.observable('drive_thru_kiosk'),
			subwayfreshordertype: ko.observable('individual'),
			subwayfreshchannelinboundproviderid: ko.observable('nextep'),
			subwayfreshchanneloutbounddeliveryproviderid: ko.observable(''),
			subwayfreshdeliverymethod: ko.observable('pickup'),
			subwayfreshordernumberprefix: ko.observable('DriveThru')
		}
	};
};

var addSubwayLocation = function () {
	ViewModels.posinterface.subwayLocation.push(newSubwayLocation());
	$('input.required, input.ip, input.unique, input.number').focusout();
	ViewModelValidators.posinterface.form();
};

var removeSubwayLocation = function (sbwyLocation) {
	if (sbwyLocation.index() === '_new') {
		ViewModels.posinterface.subwayLocation.remove(sbwyLocation);
	} else {
		ViewModels.posinterface.subwayLocation.destroy(sbwyLocation);
	}
};

// Xenial
var newXenialLocation = function () {
	return {
		index: ko.observable('_new'),
		data: {
			nexlocationid: ko.observable('_NEW_'),
			xenialsiteid: ko.observable(''),
			xenialapikeyid: ko.observable(''),
			xenialapikeysecret: ko.observable(''),
			xenialstorenumber: ko.observable(''),
			xenialterminal: ko.observable('20'),
			xenialordersource: ko.observable(''),
			xenialcreditpaytypeid: ko.observable(''),
			xenialdestination: ko.observable(''),
			xenialcustomername: ko.observable(''),
			xenialupdateitems: ko.observable('false'),
			xenialupdateitemsfreq: ko.observable('1440'),
			xenialordersourceids: ko.observable('Kiosk'),
			xenialitemnamesyncoption: ko.observable('1'),
			xenialtaxinclusive: ko.observable('false'),
			xenialskipcheckin: ko.observable('false'),
			xenialallowxoovoid: ko.observable('false'),
			xenialcloseorder: ko.observable('false'),
			xenialtargetdatastream: ko.observable('false'),
			xenialitemdescriptionsyncoption: ko.observable('3')
		}
	};
};

var addXenialLocation = function () {
	ViewModels.posinterface.xenialLocation.push(newXenialLocation());
	$('input.required, input.ip, input.unique, input.number').focusout();
	ViewModelValidators.posinterface.form();
};

var removeXenialLocation = function (xenLocation) {
	if (xenLocation.index() === '_new') {
		ViewModels.posinterface.xenialLocation.remove(xenLocation);
	} else {
		ViewModels.posinterface.xenialLocation.destroy(xenLocation);
	}
};

// Third Party Connection
var oThirdpartyConnection = function () {
	return {
		index: ko.observable('_new'),
		data: {
			ipaddress: ko.observable(''),
			name: ko.observable(''),
			thirdpartydevices: ko.observableArray()
		}
	};
};

var removeThirdPartyConnection = function (thipcon) {
	if (thipcon.index() === '_new') {
		ViewModels.thirdpartyinterface.thirdpartyconnections.remove(thipcon);
	} else {
		ViewModels.thirdpartyinterface.thirdpartyconnections.destroy(thipcon);
	}
};

var addThirdPartyConnection = function () {
	ViewModels.thirdpartyinterface.thirdpartyconnections.push(oThirdpartyConnection());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.thirdpartyinterface.form();
};

// Thirdy Party Devices
var oThirdpartyDevice = function () {
	return {
		index: ko.observable('_new'),
		data: {
			id: ko.observable(''),
			name: ko.observable(''),
			locationid: ko.observable('')
		}
	};
};

var addthirdpartydevices = function (thipcon) {
	thipcon.data.thirdpartydevices.push(oThirdpartyDevice());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.thirdpartydevices.form();
};

var removethirdpartydevices = function (thipcon) {
	if (this.index() === '_new') {
		thipcon.data.thirdpartydevices.remove(this);
	} else {
		thipcon.data.thirdpartydevices.destroy(this);
	}
};

// Locations
var oLocation = function () {
	return {
		index: ko.observable('_new'),
		data: {
			id: ko.observable('')
		}
	};
};

var addLocation = function () {
	ViewModels.locations.locations.push(oLocation());
	$('input.required, input.ip, input.unique, input.number, input.digit').focusout();
	ViewModelValidators.locations.form();
};

var removeLocation = function (loc) {
	if (loc.index() === '_new') {
		ViewModels.locations.locations.remove(loc);
	} else {
		ViewModels.locations.locations.destroy(loc);
	}
};

var OpenLocation = function () {
	var self = this;
	if (DBType === 'Foundation') {
		GetPaymentProfilesFromViewModel(self.data.id())
	}
	
	var requesturl = '../LookupService.asmx/getLocationID';
	$.get(requesturl, { 'customer': CurrentCustomerID, 'location': self.data.id() }).done(function (data) {
		var locationid = $(data).first().text();
		CurrentLocation = self.data.id();
		CurrentLocationID = locationid;
		docCookies.setItem('location', CurrentLocation);
		docCookies.setItem('locationid', CurrentLocationID);

		$('#hideshield').show();
		$('#locationsframe').attr('src', 'Location.html');
		$("#locations-dialog").dialog({
			width: '95%',
			height: 580,
			resizable: false,
			draggable: false,
			title: CurrentLocation,
			close: function () {
				$('#locationsframe').attr('src', 'about:blank');
				CurrentLocation = null;
				CurrentLocationID = null;
				docCookies.setItem('location', '');
				docCookies.setItem('locationid', '');
				$('#hideshield').hide();
			},
			beforeClose: function (e) {
				var dirty = false;
				$.each(window.frames['locationsframe'].window.ViewModelDirtyFlags, function (key, val) {
					if (val() === true) {
						dirty = true;
					}
				});

				if (dirty) {
					e.stopPropagation();
					e.preventDefault();
					alert('There are unsaved changes, either save or cancel, then close.');
					return false;
				}
			}
		});
	});
};


var openClient = function () {
	CurrentClientLocation = CurrentServerLocation;
	CurrentClientLocationID = CurrentServerLocationID;
	CurrentClientID = this.data.pcid();

	docCookies.setItem('ClientID', CurrentClientID);
	docCookies.setItem('Clientlocation', CurrentClientLocation);
	docCookies.setItem('Clientlocationid', CurrentClientLocationID);
	$('#hideshield').show();
	$('#clientsframe').attr('src', 'Client.html');
	$("#client-dialog").dialog({
		width: '95%',
		height: 580,
		resizable: false,
		draggable: false,
		title: CurrentClientID,
		close: function () {
			$('#clientsframe').attr('src', 'about:blank');
			CurrentClientLocation = null;
			CurrentClientLocationID = null;
			CurrentClientID = null;
			docCookies.setItem('ClientID', '');
			docCookies.setItem('Clientlocation', '');
			docCookies.setItem('Clientlocationid', '');
			$('#hideshield').hide();
		},
		beforeClose: function (e) {
			var dirty = false;
			$.each(window.frames['clientsframe'].window.ViewModelDirtyFlags, function (key, val) {
				if (val() === true) {
					dirty = true;
				}
			});

			if (dirty) {
				e.stopPropagation();
				e.preventDefault();
				alert('There are unsaved changes, either save or cancel, then close.');
				return false;
			}
		}
	});

};

function allowOfflinePayment()
{
    var ret = false;
    
    try {
        if (ViewModels.posinterface.posinterface() === 'NEXTEP.POP.Server.POSInterface.NEXTEPPOS'
            || ViewModels.posinterface.posinterface().indexOf('NEXTEP.POP.Server.POSInterface.InfoGenesis.RevelationTPG') === 0) {

            var hasPaymentDevice = false;

            //must have at least one POS or OMS
            for (var i = 0; i < ViewModels.clients.clients().length; i++) {
                var client = ViewModels.clients.clients()[i];
                if (client.data.pctype() === "OMS" || client.data.pctype() === "EOS") {
                    ret = true;
                    break;
                }
            }

            if (ret) {

                if (ViewModels.creditcardprocessing.paymentprocessor().indexOf('NEXTEP.POP.Server.Payment.CardConnect') === -1
                       && ViewModels.creditcardprocessing.paymentprocessor().indexOf('NEXTEP.POP.Server.Payment.Mercury') === -1
                       && ViewModels.creditcardprocessing.paymentprocessor().indexOf('NEXTEP.POP.Server.Payment.FirstData') === -1) {
                    //no payment device and doesn't have the proper processor
                    ret = false;
                }

                if (!ret) {
                    //check for a valid payment devices that support offline (only freedompay and cardconnect)
                    for (var j = 0; j < ViewModels.paymentdevices.paymentdevice().length; j++) {
                        var device = ViewModels.paymentdevices.paymentdevice()[j];
                        var name = device.data.paymentdevicelocationtype();
                        if (name.indexOf('FreedomPay') > 0 || name.indexOf('CardConnect') > 0) {
                            ret = true;
                            break;
                        }
                    }
                }
            }
        }
    }
    catch (e) {
        ret = true;
    }

    return ret;
}

function ConfiguredPaymentDevices() {

	var arr = [];
	arr.push('');

	$.each(ViewModels.paymentdevices.paymentdevice(), function (indx, obj) {		
		arr.push(obj.data.paymentdevicelocationid);
	});
	
	return arr;
};

var GetPaymentProfilesFromViewModel = function (locationNumber) {
	var brk = false;
	$.each(ViewModels.paymentprofiles.mpaymentprofiles(), function (indx, paymentprofile) {
		if (paymentprofile.data.ppname().indexOf('Web') > -1 && !brk) {
			SaveCustomOrderTypeNameToCookie(paymentprofile);			
			brk = true;
		}
	});
};

var SaveCustomOrderTypeNameToCookie = function (paymentprofile) {
	$.each(paymentprofile.data.ppordertype(), function (index, ordertype) {
		if (ordertype.data.name() && ordertype.data.name().length > 0) {
			docCookies.setItem("customtype" + (index + 1) + "name", ordertype.data.name());
		}
		else {
			docCookies.setItem("customtype" + (index + 1) + "name", ordertype.data.ordertype());
        }
	});
};

var BuildOrderTypeDropdownOptions = function (customOrderTypes) {
	var paymentProfileOrderTypeFlags = ko.observableArray(); //set this to the not custom order type flags
	var allordertypes = ko.observableArray([]);
	allordertypes.push({ ordertype: ko.observable('DineIn'), enabled: ko.observable('true'), name: ko.observable('Dine In'), ordertypedisplay: ko.observable('Dine In'), visible: ko.observable('true') });
	allordertypes.push({ ordertype: ko.observable('TakeOut'), enabled: ko.observable('true'), name: ko.observable('Take Out'), ordertypedisplay: ko.observable('Take Out'), visible: ko.observable('true')});
	allordertypes.push({ ordertype: ko.observable('Delivery'), enabled: ko.observable('true'), name: ko.observable('Delivery'), ordertypedisplay: ko.observable('Delivery'), visible: ko.observable('true') });
	allordertypes.push({ ordertype: ko.observable('DriveThru'), enabled: ko.observable('true'), name: ko.observable('Drive Thru'), ordertypedisplay: ko.observable('Drive Thru'), visible: ko.observable('true')});
	$.each(customOrderTypes(), function (index, orderType) {
		allordertypes.push(orderType.data);
	});

	return allordertypes;
};

var GetOrderTypeName = function (item) {
	console.log(item.name);
	return item.name;
}

var FilteredExternalTenders = function (index, definedExtTenders) {
	var extTenders = [];
	extTenders.push({ disp: 'Next Tender...', val: '' });
	$.each(definedExtTenders, function (index, definedExtTenders) {
		var idx = index + 1;
		extTenders.push({ disp: 'External Tender ' + idx, val: idx });
	});
	extTenders.push({ disp: 'Tender Required', val: '-1' });
	return ko.utils.arrayFilter(extTenders, function (externalTender) {
		if (Number(externalTender.val) !== (index + 1)) {
			return true;
		}
	});
};

var AdjustRequired = function (parent) {
	var nextTender = parent.data.nextgenerictender();

	if (nextTender !== '-1') {
		parent.data.required(false);
	} else {
		parent.data.required(true);
	}
};

var createCanadaItemImportSample = function () {
	var data = [
		['1111', 'Sample Item', 'CATax', 'BakedGood', 'UnitQty', '3'],
		['1234', 'Sample Item', 'CATax', 'Food', 'UnitQty', '1']
	];

	var csv = 'POSID,ButtonText,attr0,attrvalue0,attr1,attrvalue1\n';
	data.forEach(function (row) {
		csv += row.join(',');
		csv += "\n";
	});

	console.log(csv);
	var hiddenElement = document.createElement('a');
	hiddenElement.href = 'data:text/csv;charset=utf-8,' + encodeURI(csv);
	hiddenElement.target = '_blank';
	hiddenElement.download = 'CanadaItemImportSample.csv';
	hiddenElement.click();
};

function ToggleContinuousBoardModePosIdsRequired(cbmEnableCheckBox) {
    let posidtextbox = document.getElementById('cbmposid');

	if (cbmEnableCheckBox.checked) {
        posidtextbox.required = true;
    } else {
        posidtextbox.required = false;
    }
};
