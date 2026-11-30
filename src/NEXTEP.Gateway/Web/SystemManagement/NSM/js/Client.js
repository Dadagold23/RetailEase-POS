/// <reference path="../typings/knockout/knockout.d.ts"/>
/// <reference path="../typings/jquery/jquery.d.ts"/>
/// <reference path="Libs/cookies.js" />
/// <reference path="Libs/jquery-1.10.2.min.js" />
/// <reference path="Libs/jquery.validate.min.js" />
/// <reference path="../../../Scripts/knockout-3.1.0.js" />
/// <reference path="../../../Scripts/knockout.mapping-latest.debug.js" />
/// <reference path="Libs/sammy.js" />


var ApplicationController = 'DeviceService.asmx';

var ViewModels = {
    barcodescanner: {},
    cashhandler: {},
    logging: {},
    movie: {},
    msr: {},
    pager: {},
    clientprinter: {},
    serverip: {},
    turnstileinterface: {},
    biometricdevice: {},
    customerdisplay: {},
    scaledevice: {},
    configSections: {},
    clientui: {}
};

var MediaLookups = {
    Images: [],
    Banners: [],
    Sounds: [],
    Other: [],
    Videos: [],
    TemplatesSurvey: [],
    Timezones: []
};

var InitXMLLookups = function () {
	return $.Deferred(function (def) {
        $.when(
		  HandleLoggingSettings(),
            HandlePrinterMargins(),
            HandleClientUiSettings(),
			HandleMSRSettings()
        ).done(function () {
			def.resolve();
		}).fail(function () {
			def.reject();
		});
    }).promise();
};

var HandleLoggingSettings = function(){
	return $.Deferred(function (def) {
		ViewModels.logging.casheloggingenabled.subscribe(function (newValue) {
			if (newValue) {
				ViewModels.logging.cashlogginglevel(3);
			} else {
				ViewModels.logging.cashlogginglevel(0);
			}
		});
		def.resolve();
	}).promise();
}

var HandlePrinterMargins = function() {
    return $.Deferred(function (def) {
        ViewModels.clientprinter.Windowsvisible = ko.computed(function () {
            var used = false;
            $.each(ViewModels.clientprinter.printqueues(), function (i, q) {
                $.each(q.data.queueprinters(), function (i2, p) {
                    if (p.data.driver() === 'Windows') {
                        used = true;
                    }
                });
            });

            return used;
        });

        ViewModels.clientprinter.HPH300visible = ko.computed(function () {
            var used = false;
            $.each(ViewModels.clientprinter.printqueues(), function (i, q) {
                $.each(q.data.queueprinters(), function (i2, p) {
                    if (p.data.driver() === 'HP H300') {
                        used = true;
                    }
                });
            });

            return used;
        });

        ViewModels.clientprinter.EpsonTMT88visible = ko.computed(function () {
            var used = false;
            $.each(ViewModels.clientprinter.printqueues(), function (i, q) {
                $.each(q.data.queueprinters(), function (i2, p) {
                    if (p.data.driver() === 'Epson TM-T88') {
                        used = true;
                    }
                });
            });

            return used;
        });

            ViewModels.clientprinter.EpsonTMT88ESCvisible = ko.computed(function () {
                var used = false;
                $.each(ViewModels.clientprinter.printqueues(), function (i, q) {
                    $.each(q.data.queueprinters(), function (i2, p) {
                        if (p.data.driver() === 'Epson TM-T88 ESC') {
                            used = true;
                        }
                    });
                });

                return used;
            });

            ViewModels.clientprinter.EpsonTML90ESCvisible = ko.computed(function () {
                var used = false;
                $.each(ViewModels.clientprinter.printqueues(), function (i, q) {
                    $.each(q.data.queueprinters(), function (i2, p) {
                        if (p.data.driver() === 'Epson TM-L90 ESC') {
                            used = true;
                        }
                    });
                });

                return used;
            });

            ViewModels.clientprinter.Swecoinvisible = ko.computed(function () {
                var used = false;
                $.each(ViewModels.clientprinter.printqueues(), function (i, q) {
                    $.each(q.data.queueprinters(), function (i2, p) {
                        if (p.data.driver() === 'Swecoin TTP') {
                            used = true;
                        }
                    });
                });

                return used;
            });

		
        
        
        ViewModels.clientprinter.EpsonTML90visible = ko.computed(function(){
            var used = false;
            $.each(ViewModels.clientprinter.printqueues(), function(i, q){
               $.each(q.data.queueprinters(), function(i2, p){
                    if(p.data.driver() === 'Epson TM-L90'){
                        used = true;
                    }
                }); 
            });      
            
            return used;   
        });
        

        ViewModels.clientprinter.FutureLogicGen2visible = ko.computed(function(){
            var used = false;
            $.each(ViewModels.clientprinter.printqueues(), function(i, q){
               $.each(q.data.queueprinters(), function(i2, p){
                    if(p.data.driver() === 'Future Logic Gen2'){
                        used = true;
                    }
                }); 
            });      
            
            return used;   
        });
        
        ViewModels.clientprinter.FutureLogicEclipsevisible = ko.computed(function(){
            var used = false;
            $.each(ViewModels.clientprinter.printqueues(), function(i, q){
               $.each(q.data.queueprinters(), function(i2, p){
                    if(p.data.driver() === 'Future Logic Eclipse'){
                        used = true;
                    }
                }); 
            });      
            
            return used;   
        });
        
        
		def.resolve();
	}).promise();
}


var HandleClientUiSettings = function () {
    return $.Deferred(function (def) {
        if (DBType === 'Foundation') {
            ViewModels.clientui.clientuiclass.subscribe(function (newValue) {
                if (newValue === 'NEXTEP.ZOU.RethermUI.Retherm.RethermClient') {
                    ViewModels.clientui.clientuiassembly('NEXTEP.ZOU.RethermUI');
                } else {
                    ViewModels.clientui.clientuiassembly('NEXTEP.POP.Client.WPF');
                }
            });
        }
        def.resolve();
    }).promise();
}

var HandleMSRSettings = function () {
	return $.Deferred(function (def) {
		ViewModels.msr.msrtype.subscribe(function (newValue) {
			if (newValue === 'NEXTEP.POP.Client.Interface.MagReader.MSRTrio') {
				ViewModels.msr.msrassembly('NEXTEP.POP.Client.Interface');
			} else {
				ViewModels.msr.msrassembly('NEXTEP.POP.Client');
			}
		});
		def.resolve();
	}).promise();
}



var ViewModelValidators = {};
var ViewModelDirtyFlags = {};

var BindViewModels = function () {
    return $.Deferred(function (def) {
        try {
            if (DBType === 'Foundation') {
                ko.applyBindings(ViewModels.cashhandler, document.getElementById('cashhandler'));
                ViewModelValidators.cashhandler = $('#cashhandler form').validate();
                ViewModelDirtyFlags.cashhandler = ko.dirtyFlag(ViewModels.cashhandler, 'cashhandler');

                ko.applyBindings(ViewModels.pager, document.getElementById('pager'));
                ViewModelValidators.pager = $('#pager form').validate();
                ViewModelDirtyFlags.pager = ko.dirtyFlag(ViewModels.pager, 'pager');

                ko.applyBindings(ViewModels.turnstileinterface, document.getElementById('turnstileinterface'));
                ViewModelValidators.turnstileinterface = $('#turnstileinterface form').validate();
                ViewModelDirtyFlags.turnstileinterface = ko.dirtyFlag(ViewModels.turnstileinterface, 'turnstileinterface');

                ko.applyBindings(ViewModels.biometricdevice, document.getElementById('biometricdevice'));
                ViewModelValidators.biometricdevice = $('#biometricdevice form').validate();
                ViewModelDirtyFlags.biometricdevice = ko.dirtyFlag(ViewModels.biometricdevice, 'biometricdevice');

                ko.applyBindings(ViewModels.customerdisplay, document.getElementById('customerdisplay'));
                ViewModelValidators.customerdisplay = $('#customerdisplay form').validate();
                ViewModelDirtyFlags.customerdisplay = ko.dirtyFlag(ViewModels.customerdisplay, 'customerdisplay');

                ko.applyBindings(ViewModels.scaledevice, document.getElementById('scaledevice'));
                ViewModelValidators.scaledevice = $('#scaledevice form').validate();
                ViewModelDirtyFlags.scaledevice = ko.dirtyFlag(ViewModels.scaledevice, 'scaledevice');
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

            ko.applyBindings(ViewModels.barcodescanner, document.getElementById('barcodescanner'));
            ViewModelValidators.barcodescanner = $('#barcodescanner form').validate();
            ViewModelDirtyFlags.barcodescanner = ko.dirtyFlag(ViewModels.barcodescanner, 'barcodescanner');

            ko.applyBindings(ViewModels.logging, document.getElementById('logging'));
            ViewModelValidators.logging = $('#logging form').validate();
            ViewModelDirtyFlags.logging = ko.dirtyFlag(ViewModels.logging, 'logging');

            ko.applyBindings(ViewModels.movie, document.getElementById('movie'));
            ViewModelValidators.movie = $('#movie form').validate();
            ViewModelDirtyFlags.movie = ko.dirtyFlag(ViewModels.movie, 'movie');

            ko.applyBindings(ViewModels.clientui, document.getElementById('clientui'));
            ViewModelValidators.clientui = $('#clientui form').validate();
            ViewModelDirtyFlags.clientui = ko.dirtyFlag(ViewModels.clientui, 'clientui');

            ko.applyBindings(ViewModels.msr, document.getElementById('msr'));
            ViewModelValidators.msr = $('#msr form').validate();
            ViewModelDirtyFlags.msr = ko.dirtyFlag(ViewModels.msr, 'msr');

            ko.applyBindings(ViewModels.clientprinter, document.getElementById('clientprinter'));
            ViewModelValidators.clientprinter = $('#clientprinter form').validate();
            ViewModelDirtyFlags.clientprinter = ko.dirtyFlag(ViewModels.clientprinter, 'clientprinter');

            ko.applyBindings(ViewModels.serverip, document.getElementById('serverip'));
            ViewModelValidators.serverip = $('#serverip form').validate();
            ViewModelDirtyFlags.serverip = ko.dirtyFlag(ViewModels.serverip, 'serverip');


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

var ViewModelOptions = {
    barcodetypes: [
		{ disp: 'None', val: '' },
		{ disp: 'Data Logic', val: 'NEXTEP.POP.Client.BarcodeScanner.DataLogicDiamond' },
        { disp: 'Motorola SSI', val: 'NEXTEP.POP.Client.BarcodeScanner.MotorolaSSI' },
        { disp: 'Samsung Employee Badge Reader', val: 'NEXTEP.POP.Client.BarcodeScanner.SamsungReader' }
    ],

    cashmachinetypes: [
		{ disp: 'Fujitsu', val: 'NEXTEP.POP.Client.CashMachine.Devices.Fujitsu.F53.Dispenser' },
		{ disp: 'LG', val: 'NEXTEP.POP.Client.CashMachine.Devices.LG.ezCDM.Dispenser' },
		{ disp: 'Cash and Coin', val: 'NEXTEP.POP.Client.CashMachine.Devices.CashAndCoinDispenser' },
    ],

    cashandcoindevicetypes: [
		{ disp: 'Fujitsu', val: 'NEXTEP.POP.Client.CashMachine.Devices.Fujitsu.F53.Dispenser' },
		{ disp: 'LG', val: 'NEXTEP.POP.Client.CashMachine.Devices.LG.ezCDM.Dispenser' }
    ],

    cashandcoincointypes: [
		{ disp: 'Telequip', val: 'NEXTEP.POP.Client.CashMachine.Devices.Telequip.TFlex2.Dispenser' }
    ],

    biometricdevicetype: [
        { disp: 'UareU4500', val: 'NEXTEP.POP.Client.Biometrics.UareU4500' }
    ],

    logginglevels: [
		{ disp: 'Informational', val: '1' },
		{ disp: 'Debug', val: '2' }
    ],

    moviescalemodes: [
		{ disp: 'Stretch', val: 'exactFit' },
		{ disp: 'Letterbox', val: 'showAll' }
    ],

    msrtypes: [
		{ disp: 'None or (Keyboard Emulation)', val: '' },
		{ disp: 'ID Tech USB/RS232', val: 'NEXTEP.POP.Client.MagReader.IDTech' },
		{ disp: 'MagTek Insert', val: 'NEXTEP.POP.Client.MagReader.Magtek' },
		{ disp: 'HCR360', val: 'NEXTEP.POP.Client.MagReader.HCR360' },
		{ disp: 'MagTek Swipe', val: 'NEXTEP.POP.Client.MagReader.MagtekHID' },
		{ disp: 'Trio', val: 'NEXTEP.POP.Client.Interface.MagReader.MSRTrio' }
    ],

    pagertypes: [
		{ disp: 'LRS T74C232', val: 'NEXTEP.Pager.LRS.T74C232' }
    ],

    drivers: [
		{ disp: 'None', val: 'None' },
        { disp: 'HP H300', val: 'HP H300' },
        { disp: 'EPSON TM-T88 ESC', val: 'Epson TM-T88 ESC' },
		{ disp: 'Epson TM-T88', val: 'Epson TM-T88' },
		{ disp: 'Epson TM-L90', val: 'Epson TM-L90' },
        { disp: 'File (.txt)', val: 'File' },
		{ disp: 'Swecoin TTP', val: 'Swecoin TTP' },
		{ disp: 'Windows', val: 'Windows' },
		{ disp: 'Zebra TTP WMI', val: 'Zebra TTP WMI' },
		{ disp: 'Future Logic Gen2', val: 'Future Logic Gen2' },
		{ disp: 'Future Logic Eclipse', val: 'Future Logic Eclipse' }
    ],

    turnstileports: [
		{ disp: 'COM1', val: 'COM1' }
    ],

    customerdisplaytypes: [
		{ disp: 'ELO 2 Line', val: 'NEXTEP.Common.Display.ELO' },
        { disp: 'DMD (ELO 7in Color Display)', val: 'NEXTEP.POP.Client.CustomerDisplay.DMDCustomerDisplay' },
        { disp: 'DDMD (ELO 7in Color Display)', val: 'NEXTEP.POP.Client.CustomerDisplay.DDMDCustomerDisplay' }
    ], 

    dmdscreens: [
		{ disp: 'None', val: '' },
		{ disp: '1', val: '1' },
		{ disp: '2', val: '2' },
		{ disp: '3', val: '3' }
    ],

    scaletypes: [
		{ disp: 'Demo', val: 'NEXTEP.POP.Client.Scale.DemoScale' },
		{ disp: 'Honeywell 2320', val: 'NEXTEP.POP.Client.Scale.Honeywell2320' }
    ],

    clientuiclasses: [
        { disp: 'EOS', val: 'NEXTEP.POP.Client.WPF.EOS.EOSClient' },
        { disp: 'OMS', val: 'NEXTEP.POP.Client.WPF.OMS.OMSClient' },
        { disp: 'Retherm', val: 'NEXTEP.ZOU.RethermUI.Retherm.RethermClient' }
    ],

    clienttypes: [
        { disp: 'TCPClient', val: 'TCPClient' },
        { disp: 'WPF', val: 'InProcClient' }
    ]

};


var CleanViewModel = function (vm) {
    var _counter = 0;
    switch (vm) {
        case 'barcodescanner': break;
        case 'cashhandler': break;
        case 'logging': break;
        case 'movie': break;
        case 'msr': break;
        case 'pager': break;
        case 'clientprinter':
            _counter = 0;
            ko.utils.arrayForEach(ViewModels.clientprinter.printqueues(), function (obj) {
                if (obj !== undefined) {
                    if (obj['_destroy'] !== undefined) {
                        ViewModels.clientprinter.printqueues.remove(obj);
                    } else {
                        obj.index(_counter);
                        _counter++;

                        var _subCounter = 0;
                        ko.utils.arrayForEach(obj.data.queueprinters(), function (subobj) {
                            if (subobj !== undefined) {
                                if (subobj['_destroy'] !== undefined) {
                                    obj.data.queueprinters.remove(subobj);
                                } else {
                                    subobj.index(_subCounter);
                                    _subCounter++;
                                }
                            }
                        });
                    }
                }
            });
            break;
        case 'serverip': break;
        case 'turnstileinterface': break;
        case 'biometricdevice': break;
        case 'customerdisplay': break;
        case 'scaledevice': break;
    }

    ViewModelDirtyFlags[vm].restOriginalData(ViewModels[vm]);
};


// print queue
var oPrintQueue = function () {
    return {
        index: ko.observable('_new'),
        data: {
            name: ko.observable(''),
            type: ko.observable('Receipt;Coupon;VOID'),
            tender: ko.observable(''),
            queueprinters: ko.observableArray()
        }
    };
};

var removePrintQueue = function (printQueue) {
    if (printQueue.index() === '_new') {
        ViewModels.clientprinter.printqueues.remove(printQueue);
    } else {
        ViewModels.clientprinter.printqueues.destroy(printQueue);
    }
};

var addPrintQueue = function () {
    ViewModels.clientprinter.printqueues.push(oPrintQueue());
    $('input.required, input.ip, input.unique, input.number, input.digit').focusout();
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
};

var updateAssembly = function () {
    if (customerdisplaytype.value === "NEXTEP.Common.Display.ELO") {
        customerdisplaytypeassembly.value = "NEXTEP.Common"
    } else {
        customerdisplaytypeassembly.value = "NEXTEP.POP.Client"
    }    
};

$("#customerdisplaytype").on("change", function (event) {
    updateAssembly();
});