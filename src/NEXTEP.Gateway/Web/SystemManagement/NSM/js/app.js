/// <reference path="Libs/cookies.js" />
/// <reference path="Libs/jquery-1.10.2.min.js" />
/// <reference path="Libs/jquery.validate.min.js" />
/// <reference path="../../../Scripts/knockout-3.1.0.js" />
/// <reference path="../../../Scripts/knockout.mapping-latest.debug.js" />
/// <reference path="Libs/sammy.js" />

var GetMediaForClient = function (client, media) {
	var locations = [];
	var retmedia = ko.observableArray();
	var cdl = client.data.clientdefaultlocation();

	var setCdlMedia = function () {
		if (cdl && AllMedia[cdl]) {
			var cdlmedia = AllMedia[cdl][media];
			for (var i = 0, len = cdlmedia.length; i < len; i++) {
				if (retmedia.indexOf(cdlmedia[i]) === -1) {
					retmedia.push(cdlmedia[i]);
				}
			}
		}
	}

	var cdlSubscription = client.data.clientdefaultlocation.subscribe(function (newValue) {
		cdl = newValue;
		setCdlMedia();
	});

	setCdlMedia();
	// we need to return an observable so when we change the options it will update the list!
	return retmedia;
};


var SetActiveLink = function (name) {
	var submenu = $('#submenu');
	submenu.children().removeClass('active');
	submenu.find('a[href="#/' + name + '"]').addClass('active');
	var submenualt = $('#submenualt');
	submenualt.children().removeClass('active');
	submenualt.find('a[href="#/' + name + '"]').addClass('active');
};

var SetErrorLink = function (name) {
	var submenu = $('#submenu');
	submenu.children().removeClass('error');
	submenu.find('a[href="#/' + name + '"]').addClass('error');
};

var SetWarningLink = function (name) {
	var submenu = $('#submenu');
	submenu.children().removeClass('warning');
	submenu.find('a[href="#/' + name + '"]').addClass('warning');
};


function CheckTenderPanelIsValid() {

	var skipAttrsAreValid = true;
	$('input[id^="skiptenderattrname_"]').each(function () {
		console.log(this.value);
		var arr = this.id.split("_");

		if (arr.length > 0) {
			var idx = arr[1];
			var name = $("#skiptenderattrname_" + idx).val();
			var val = $("#skiptenderattrval_" + idx).val();

			if (name.length > 0 && val.length == 0) {
				skipAttrsAreValid = false;  //name filled, val not
			}

			if (name.length == 0 && val.length > 0) {
				skipAttrsAreValid = false;  //val filled, name not
			}
		}
	});

	return skipAttrsAreValid;

};

var InitFormPlugins = function () {
	$.validator.addMethod('IP4Checker', function (value) {
		if (value === '...') return true;
		if (value.length === 0) return true;
		var ip = "\\b(?:\\d{1,3}\\.){3}\\d{1,3}\\b";
		return value.match(ip);
	}, 'Not A Valid IP Address!');

	$.validator.addClassRules('ip', {
		IP4Checker: true
	});

	$.validator.addMethod('clientpcid', function (value) {
		var valid = true;
		if (value.length > 50) {
			valid = false;
		}

		var space = /\s/;
		if (space.test(value)) {
			valid = false;
		}

		var characters = /^[ A-Za-z0-9\_\-]*$/;
		if (!characters.test(value)) {
			valid = false;
		}

		return valid;
	}, 'PCID must be less than 50 characters. Valid Characters: Letters, Numbers, -, _');

	$.validator.addClassRules('clientpcid', {
		clientpcid: true
	});

	$.validator.addMethod('validurl', function (value) {
		var valid = true;

		var characters = /^$|(http|https):\/\/(\w+:{0,1}\w*@)?(\S+)(:[0-9]+)?(\/|\/([\w#!:.?+=&%@!\-\/]))?/;
		if (!characters.test(value)) {
			valid = false;
		}

		return valid;
	}, 'Please Enter a Valid URL');

	$.validator.addClassRules('validurl', {
		validurl: true
	});

	$.validator.addMethod('unique', function (value, element) {
		var parentForm = $(element).closest('form');
		var timeRepeated = 0;
		var uniqueName = $(element).attr('data-unique');

		$(parentForm.find('input[data-unique="' + uniqueName + '"]')).each(function () {
			if ($(this).val() === value) {
				timeRepeated++;
			}
		});

		if (timeRepeated === 1 || timeRepeated === 0) {
			return true;
		} else {
			return false;
		}

	}, 'Duplicate Value!');

	$.validator.addClassRules('unique', {
		unique: true
	});

	$.validator.addMethod('pcid', function (value) {
		if ($('#loyaltyinterfacetype').val() != undefined && $('#loyaltyinterfacetype').val().toLowerCase().indexOf('usconnect') != -1) {
			if (value.length <= 12 && value.length > 0) {
				return true;
			} else {
				return false;
			}
		} else {
			return true;
		}
	}, 'PC ID must be 12 characters or less when using USConnect loyalty interface');

	$.validator.addClassRules('pcid', {
		pcid: true
	});

	$.validator.addMethod('skiptenderattr', function (value, element) {

		var arr = element.id.split("_");
		if (arr.length < 1) { //should never happen
			return true;
		}

		var idx = arr[1];
		var name = $("#skiptenderattrname_" + idx).val();
		var val = $("#skiptenderattrval_" + idx).val();

		if (name.length > 0 && val.length == 0) {
			return false;  //name filled, val not
		}

		if (name.length == 0 && val.length > 0) {
			return false;  //val filled, name not
		}

		//both are empty or filled
		return true;

	}, 'Both Attribute Name and Value must be filled in, or both must be blank');

	$.validator.addClassRules('skiptenderattr', {
		skiptenderattr: true
	});


	$.validator.addMethod('minmaxlen', function (value, element) {
		if (value.length > element.maxLength || value.length < element.minLength) {
			return false;
		}
		return true;
	}, "Does not meet minimum/maximum length requirement.  See tooltip.");

	$.validator.addClassRules('minmaxlen', {
		minmaxlen: true
	});

	$.validator.setDefaults({
		highlight: function (element) {
			$(element).closest('.control-group').removeClass('success').addClass('error');
			$(element).closest('.collapse-group').removeClass('success').addClass('error');
			$(element).closest('fieldset').children('legend').removeClass('success').addClass('error');
		},
		success: function (element) {
			$(element).closest('.control-group').removeClass('error').addClass('success');
			$(element).closest('.collapse-group').removeClass('error').addClass('success');
			$(element).closest('fieldset').children('legend').removeClass('error').addClass('success');
		},
		errorPlacement: function (error, element) {
			error.appendTo(element.parent());
		}
	});
};

// Reloads the current page.
var pageRefresh = function () {
	// This sets the 'forceReload' parameter to true, asking the browser to get the
	// page from the server again, and not use a cached copy.
	document.location.reload(true);
};

var InitiRouting = function () {
	SammyApp = $.sammy(function () {
		self = this;
		var currentPanel = null;

		$('#SaveBtn').click(function () {
			var $saveBtn = $(this);
			$saveBtn.attr('disabled', true);
			$('input.required, input.ip, input.unique, input.number, input.digit').focusout();

			var valid = true;

			for (var x in ViewModels) {
				var panelLink = $("a[href='#/" + x + "']");
				// Custom validation for hours of operation requested by QA.
				if (x === "hoursofoperation") {
					valid = checkHoursPanelIsValid();
				} else if (x === "tenders") {
					valid = CheckTenderPanelIsValid();
					if (!valid) {
						toastr.warning(x + ' is Not Valid, unable to save.');
						panelLink.addClass('warningLink');
					}

				} else if (valid) {
					if (ViewModelValidators[x].form() === false) {
						valid = false;
						toastr.warning(x + ' is Not Valid, unable to save.');
						panelLink.addClass('warningLink');
					} else {
						panelLink.removeClass('warningLink').removeClass('errorLink');
					}
				}
			}

			if (valid) {
				currentPanel.hide();
				$('#content').append('<div id="loading" class="LoadingSpinner"><h2>Saving</h2><img src="css/processingbar.gif"></div>');
				$.when(SaveViewModels())
					.done(function () {
						toastr.success('Done Saving');
						$('.LoadingSpinner').remove();
						currentPanel.show();
						$saveBtn.attr('disabled', false);

						// Refresh the page.
						pageRefresh();
					});
			} else {
				$saveBtn.attr('disabled', false);

			}
		});

		$('#CancelBtn').click(function () {
			pageRefresh();
		});

		// check if the Convert to UX button should be accessible
		try {
			var $divConvertToUX = $('#divConvertToUX');
			var requesturl = '../' + ApplicationController + "/showConvertToUX";
			var requestData;

			requestData = {
				'customer': CurrentCustomerID,
				'location': CurrentServerLocationID,
			};

			// post to the showConvertToUX function in LocationService.asmx
			$.post(requesturl, requestData)
				.done(function (data) {
					var result = data.documentElement.innerHTML;

					if (result === "true") {
						console.log("showConvertToUX returned true. display the Convert to UX button");
						$divConvertToUX.css({
							'display': 'block'
						});
					} else {
						$divConvertToUX.css({
							'display': 'none'
						});
					}
				})
				.fail(function () {
					$divConvertToUX.css({
						'display': 'none'
					});
				});
		} catch (e) {
			window.console && console.log('Error validating Show Convert to UX button: ' + e.message);
		}

		// call the ConvertToUX function when the button is clicked
		$('#btnConvertToUX').click(function () {
			var $btnConvertToUX = $(this);
			$btnConvertToUX.attr('disabled', true);

			console.log(currentPanel);
			currentPanel.hide();
			$('#content').append('<div id="loading" class="LoadingSpinner"><h2>Converting to UX</h2><img src="css/processingbar.gif"></div>');
			try {
				var requesturl = '../' + ApplicationController + "/convertToUX";
				var requestData;

				requestData = {
					'customer': CurrentCustomerID,
					'location': CurrentServerLocationID,
				};

				// post to the convertToUX function in LocationService.asmx
				$.post(requesturl, requestData)
					.done(function () {
						$('.LoadingSpinner').remove();
						currentPanel.show();
						$btnConvertToUX.attr('disabled', false);

						toastr.success('UX Conversion Successful');
					})
					.fail(function () {
						toastr.error('Error Converting to UX');
					});
			} catch (e) {
				toastr.error('Error Converting to UX: ' + e.message);
				window.console && console.log('Error Converting to UX: ' + e.message);
			}
		});

		self.get('#/', function (context) {
			if (ApplicationController === 'LocationService.asmx') {
				window.location.hash = '/general';
			} else if (ApplicationController === 'DeviceService.asmx') {
				window.location.hash = '/serverip';
			} else {
				window.location.hash = '/clients';
			}

		});

		self.get('#/:panel', function (context) {
			var panelName = this.params['panel'];
			if (currentPanel !== null) {
				currentPanel.hide();
			}

			SetActiveLink(panelName);
			currentPanel = $('#' + panelName);
			currentPanel.show();
		});

	});
};



var InitSettings = function () {
	CurrentCutomer = docCookies.getItem('customer');
	CurrentCustomerID = docCookies.getItem('customerid');

	CurrentServerLocation = docCookies.getItem('ServerLocation');
	CurrentServerLocationID = docCookies.getItem('ServerLocationid');

	CurrentLocation = docCookies.getItem('location');
	CurrentLocationID = docCookies.getItem('locationid');

	CurrentClientID = docCookies.getItem('ClientID');
	CurrentClientLocation = docCookies.getItem('Clientlocation');
	CurrentClientLocationID = docCookies.getItem('Clientlocationid');

	DBType = docCookies.getItem('DBType');

	CurrentClient = docCookies.getItem('client');

	var LocationCreationStatus;
	var locationCreated;

	$.get('../LookupService.asmx/getLocationCreationStatus', { 'locationId': encodeURI(CurrentServerLocationID) })
		.success(function (locationcreationstatus) {
			LocationCreationStatus = locationcreationstatus.documentElement.innerHTML;
			if (LocationCreationStatus === "NoCustomer") {
				$('#onlineorderingnocustomer').css({
					'display': 'inline-block'
				});
			} else if (LocationCreationStatus === "NoLocation") {
				$('#onlineorderingnolocation').css({
					'display': 'inline-block'
				});
				$("#createlocationbutton").click(function () {
					//CREATE LOCATION - CHANGE VISABLE DIV
					var licence = prompt("Please enter licence key", "");
					if (licence) {
						$.get('../LocationService.asmx/createLocation', { 'licence': licence, 'locationId': encodeURI(CurrentServerLocationID) })
							.success(function (locationcreationstatus) {
								locationCreated = locationcreationstatus.documentElement.innerHTML;
								if (locationCreated === "true") {
									$('#onlineorderingnolocation').css({
										'display': 'none'
									});
									$('#onlineorderinglocationexists').css({
										'display': 'inline-block'
									});
								}
								else {
									$('#onlineorderingunknown').css({
										'display': 'inline-block'
									});
									$('#onlineorderingnolocation').css({
										'display': 'none'
									});
								};
							})
							.error(function (jqxhr, textStatus, error) {
								//fail
								var err = textStatus + ', ' + error;
								window.console && console.log("Request Failed: " + err);
								$('#onlineorderingunknown').css({
									'display': 'inline-block'
								});
							});
					}

				});

			} else if (LocationCreationStatus === "LocationExists") {
				$('#onlineorderinglocationexists').css({
					'display': 'inline-block'
				});
			} else {
				$('#onlineorderingunknown').css({
					'display': 'inline-block'
				});
			}
		})
		.error(function (jqxhr, textStatus, error) {
			//fail
			var err = textStatus + ', ' + error;
			window.console && console.log("Request Failed: " + err);
			$('#onlineorderingunknown').css({
				'display': 'inline-block'
			});
		});



};

var SaveViewModels = function () {
	return $.Deferred(function (def) {
		var numberofviewmodels = 0;
		var viewModelsArray = [];
		var currentSavingViewModel = ko.observable();

		var decnumberofviewmodels = function () {
			numberofviewmodels--;
			if (numberofviewmodels !== 0) {
				var tnum = currentSavingViewModel();
				tnum = tnum + 1;
				currentSavingViewModel(tnum);
			} else {

				def.resolve();
			}
		};

		var SaveModel = function (panelName) {
			if (panelName === undefined) {
				return;
			}

			try {

				var valid = ViewModelValidators[panelName].valid();
				var panelLink = $("a[href='#/" + panelName + "']");
				panelLink.removeClass('warningLink').removeClass('errorLink');

				if (valid === true) {
					var requesturl = '../' + ApplicationController + "/savePanelValues";
					var requestData;

					if (panelName === "tenders" && ApplicationController === 'LocationService.asmx') {
						requestData = {
							'customer': CurrentCustomerID,
							'location': CurrentLocationID,
							'panel': panelName,
							'sdata': JSON.stringify(ko.mapping.toJS(ViewModels[panelName])),
							'tenderImagesData': JSON.stringify(getTenderImageData())
						};
                    } else if (ApplicationController === 'ServerService.asmx') {
						requestData = {
							'customer': CurrentCustomerID,
							'location': CurrentServerLocationID,
							'panel': panelName,
							'sdata': JSON.stringify(ko.mapping.toJS(ViewModels[panelName]))
						};
					} else if (ApplicationController === 'LocationService.asmx') {
						var locationId;
						if (CurrentLocationID) {
							locationId = CurrentLocationID;
						}
						else {
							locationId = CurrentServerLocationID;
						}
						requestData = {
							'customer': CurrentCustomerID,
							'location': locationId,
							'panel': panelName,
							'sdata': JSON.stringify(ko.mapping.toJS(ViewModels[panelName])),
							'tenderImagesData': ''
						};
					} else {
						requestData = {
							'customer': CurrentCustomerID,
							'location': CurrentServerLocationID,
							'kiosk': CurrentClientID,
							'panel': panelName,
							'sdata': JSON.stringify(ko.mapping.toJS(ViewModels[panelName]))
						};
					}

					$.post(requesturl, requestData)
						.done(function () {
							//toastr.success('Success Saving: ' + panelName);
							CleanViewModel(panelName);
						})
						.fail(function () {
							toastr.error('Error Saving: ' + panelName);
							panelLink.addClass('errorLink');
						})
						.always(function () {
							decnumberofviewmodels();
						});

				} else {
					toastr.warning(panelName + ' is Not Valid, unable to save.');
					panelLink.addClass('warningLink');
					decnumberofviewmodels();
				}
			} catch (e) {
				toastr.error(panelName + ' ' + e.message);
				window.console && console.log(panelName + ' ' + e.message);
				decnumberofviewmodels();
			}
		};

		for (var x in ViewModels) {
			numberofviewmodels++;
			viewModelsArray.push(x);
		}

		currentSavingViewModel.subscribe(function (newValue) {
			if (newValue !== undefined) {
				SaveModel(viewModelsArray[newValue]);
			}
		});

		currentSavingViewModel(0);
	}).promise();
};

function getTenderImageData() {
	var selectList = {};
	$('select', $('#tendersimages')).each(function () {
		var imgSelect = $(this).prop("id");
		var itemIndex = $(this).prop("selectedIndex");
		selectList[imgSelect] = itemIndex;
	})
	return selectList;
}


var LoadData = function () {

};

$(function () {
	var loadingajaxisvalid = true;
	var NumberOfViewModels = 0;
	var viewModelsArray = [];
	var CurrentLoadingViewModel = ko.observable();

	$('#content').append('<div id="loading" class="LoadingSpinner"><h2>Loading</h2><img src="css/processingbar.gif"></div>');

	toastr.optionsfadeOut = 500;

	InitSettings();
	InitFormPlugins();
	InitiRouting();

	$('.ClientName').html(CurrentClientID);
	$('.LocationName').html(CurrentLocation);

	if (ApplicationController === 'ServerService.asmx') {
		document.title = CurrentCutomer;
	} else if (ApplicationController === 'LocationService.asmx') {
		document.title = CurrentLocation;
	} else {
		document.title = CurrentClientID;
	}

	InitializeApp = function () {
		if (loadingajaxisvalid === true) {
			InitXMLLookups()
				.done(
					BindViewModels()
						.done(function () {
							setTimeout(function () {
								$('.color').colorpicker({
									select: function (event, color) {
										$(this).css('background-color', '#' + $(this).val());
										$(this).css("color", isDark($(this).css("background-color")) ? 'white' : 'black');
										$(this).val($(this).val());
									}
								});

								$('.color').each(function () {
									$(this).css('background-color', '#' + $(this).val());
									$(this).css("color", isDark($(this).css("background-color")) ? 'white' : 'black');
								});

								SammyApp.run('#/');
								$('.LoadingSpinner').remove(); // LoadingSpinner.stop();
							}, 1000);

							window.onbeforeunload = function () {
								var dirty = false;
								$.each(ViewModelDirtyFlags, function (key, val) {
									if (val() === true) {
										dirty = true;
									}
								});

								if (dirty) return 'There are unsaved changes!';
							};
						})
				);
		} else {
			$('.LoadingSpinner').remove(); //LoadingSpinner.stop();
			$('#ErrorPage').show();
			toastr.error("An Error happened, Please try a refresh or contact Development", "Critical Error!");
		}
	};

	if (DBType === 'Deli') {
		$('.FoundationOnly').remove();

		if (ApplicationController === 'ServerService.asmx') {
			delete ViewModels.creditcardprocessing;
			delete ViewModels.paymentprofiles;
			delete ViewModels.paymentdevices;
			delete ViewModels.logging;
			delete ViewModels.internetproxy;
			delete ViewModels.loyaltyinterface;
			delete ViewModels.lockerinterface;
			delete ViewModels.priceformula;
			delete ViewModels.posinterface;
		} else if (ApplicationController === 'LocationService.asmx') {
			delete ViewModels.dmdredundancy;
			delete ViewModels.language;
			delete ViewModels.ordergovernor;
			delete ViewModels.osm;
			delete ViewModels.salestax;
			delete ViewModels.tenders;
			delete ViewModels.posbuttons;
			delete ViewModels.posalert;
			delete ViewModels.mealtimes;
		} else {
			delete ViewModels.cashhandler;
			delete ViewModels.pager;
			delete ViewModels.turnstileinterface;
			delete ViewModels.biometricdevice;
			delete ViewModels.customerdisplay;
			delete ViewModels.scaledevice;
		}
	} else {
		$('.DeliOnly').remove();
	}


	for (var x in ViewModels) {
		NumberOfViewModels++;
		viewModelsArray.push(x);
	}

	var DecNumberOfViewModels = function () {
		NumberOfViewModels--;
		if (NumberOfViewModels === 0) {
			InitializeApp();
		} else {
			var tnum = CurrentLoadingViewModel();
			tnum = tnum + 1;
			CurrentLoadingViewModel(tnum);
		}
	};

	var subscription = CurrentLoadingViewModel.subscribe(function (newValue) {
		if (typeof (newValue) !== undefined) {
			if (CurrentCustomerID !== null && (CurrentServerLocationID !== null || CurrentLocationID !== null)) {
				var requesturl = '../' + ApplicationController + "/getPanelValues";

				var requestData;

				if (ApplicationController === 'ServerService.asmx') {
					requestData = {
						'customer': encodeURI(CurrentCustomerID),
						'location': encodeURI(CurrentServerLocationID),
						'panel': encodeURI(viewModelsArray[newValue])
					};
				} else if (ApplicationController === 'LocationService.asmx') {
					var locationId;
					if (CurrentLocationID) {
						locationId = CurrentLocationID;
					}
					else {
						locationId = CurrentServerLocationID;
					}
					requestData = {
						'customer': encodeURI(CurrentCustomerID),
						'location': encodeURI(locationId),
						'panel': encodeURI(viewModelsArray[newValue])
					};
				} else {
					requestData = {
						'customer': encodeURI(CurrentCustomerID),
						'location': encodeURI(CurrentServerLocationID),
						'kiosk': encodeURI(CurrentClientID),
						'panel': encodeURI(viewModelsArray[newValue])
					};
				}

				$.get(requesturl, requestData).done(function (data) {
					ViewModels[viewModelsArray[newValue]] = ko.mapping.fromJSON($(data).first().text());
					loadingajaxisvalid = (loadingajaxisvalid === false) ? false : true;
					//toastr.success('Success: ' + viewModelsArray[newValue]);
				}).fail(function (jqxhr, textStatus, error) {
					var err = textStatus + ', ' + error;
					window.console && console.log("Request Failed: " + err);
					loadingajaxisvalid = false;
					//toastr.error('error: ' + viewModelsArray[newValue]);
				}).always(function () {
					DecNumberOfViewModels();
				});
			} else {
				$('.LoadingSpinner').remove();
				$('#ErrorPage').show();
				toastr.error("An Error happened, Please try a refresh or contact Development", "Critical Error!");
			}
		}
	});

	var MediaRequesturl = '../LookupService.asmx/getMediaLookupValues';

	var MediaRequestData;

	if (ApplicationController === 'ServerService.asmx') {
		MediaRequestData = {
			'customer': encodeURI(CurrentCustomerID),
			'location': encodeURI(CurrentServerLocationID)
		};
	} else if (ApplicationController === 'LocationService.asmx') {
		var locationId;
		if (CurrentLocationID) {
			locationId = CurrentLocationID;
		}
		else {
			locationId = CurrentServerLocationID;
		}
		MediaRequestData = {
			'customer': encodeURI(CurrentCustomerID),
			'location': encodeURI(locationId)
		};
	} else {
		MediaRequestData = {
			'customer': encodeURI(CurrentCustomerID),
			'location': encodeURI(CurrentServerLocationID),
			'kiosk': encodeURI(CurrentClientID)
		};
	}

	if (DBType === 'Deli') {
		$.when(
			$.get(MediaRequesturl, MediaRequestData),
			$.get('../LookupService.asmx/getLocations', { 'customer': encodeURI(CurrentCustomerID) }),
			$.get('../LookupService.asmx/getThemes', { 'customer': encodeURI(CurrentCustomerID) }),
			$.get('../LookupService.asmx/GetTimeZones'),
			$.get('../LookupService.asmx/getMediaLookupValuesForTM', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentServerLocationID) })

		)
			.done(function (media, locations, themes, timezones, allmedia) {
				CustomerLocations = JSON.parse($(locations[0]).first().text());
				MediaLookups = JSON.parse($(media[0]).first().text());
				MediaLookups.Themes = JSON.parse($(themes[0]).first().text());
				MediaLookups.Timezones = JSON.parse($(timezones[0]).first().text());
				AllMedia = JSON.parse($(allmedia[0]).first().text());
			})
			.fail(function (jqxhr, textStatus, error) {
				//fail
				var err = textStatus + ', ' + error;
				window.console && console.log("Request Failed: " + err);
				loadingajaxisvalid = false;
			})
			.always(function () {
				CurrentLoadingViewModel(0);
			});
	} else {
		$.when(
			$.get(MediaRequesturl, MediaRequestData),
			$.get('../LookupService.asmx/getLocations', { 'customer': encodeURI(CurrentCustomerID) }),
			$.get('../LookupService.asmx/getThemes', { 'customer': encodeURI(CurrentCustomerID) }),
			$.get('../LookupService.asmx/getGenericTenders', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentServerLocationID) }),
			$.get('../LookupService.asmx/GetTimeZones'),
			$.get('../LookupService.asmx/getMediaLookupValuesForTM', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentServerLocationID) }),
			$.get('../LookupService.asmx/getGuestAcountLocalTypes', { 'customer': encodeURI(CurrentCustomerID) }),
			$.get('../LookupService.asmx/getOrderTypes', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentServerLocationID) }),
			$.get('../LookupService.asmx/getDiscounts', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentServerLocationID) }),
			$.get('../LookupService.asmx/getDayParts', { 'customer': encodeURI(CurrentCustomerID), 'location': encodeURI(CurrentServerLocationID) })
		)
			.done(function (media, locations, themes, genericTenders, timezones, allmedia, guestAcountLocalTypes, ordertypes, discounts, dayparts) {
				CustomerLocations = JSON.parse($(locations[0]).first().text());
				MediaLookups = JSON.parse($(media[0]).first().text());
				MediaLookups.Themes = JSON.parse($(themes[0]).first().text());
				MediaLookups.GenericTenders = JSON.parse($(genericTenders[0]).first().text());
				MediaLookups.Timezones = JSON.parse($(timezones[0]).first().text());
				AllMedia = JSON.parse($(allmedia[0]).first().text());
				MediaLookups.GuestAcountLocalTypes = JSON.parse($(guestAcountLocalTypes[0]).first().text());
				var guestAccountLocalTypes = JSON.parse($(guestAcountLocalTypes[0]).first().text());
				var filteredguestAccountLocalTypes = guestAccountLocalTypes.filter(element => element.localtypeid != "");
				var filteredguestAccountLocalTypes = guestAccountLocalTypes.filter(element => Number(element.localtypeid) > 0);
				MediaLookups.GenericTendersNoGroups = filteredguestAccountLocalTypes;
				MediaLookups.OrderTypes = JSON.parse($(ordertypes[0]).first().text());
				MediaLookups.Discounts = JSON.parse($(discounts[0]).first().text());
				MediaLookups.DayParts = JSON.parse($(dayparts[0]).first().text());
			})
			.fail(function (jqxhr, textStatus, error) {
				//fail
				var err = textStatus + ', ' + error;
				window.console && console.log("Request Failed: " + err);
				loadingajaxisvalid = false;
			})
			.always(function () {
				CurrentLoadingViewModel(0);
			});
	}

});


