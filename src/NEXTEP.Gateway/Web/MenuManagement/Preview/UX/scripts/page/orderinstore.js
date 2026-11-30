
if (typeof isOrderInStore !== 'undefined' && isOrderInStore === true) {
	ToggleMobileScanClass();
	if(_iorderfast.DTOScanTemplate.items().length > 0) {
		EnableCheckoutButton();
	}
	else {
		DisableCheckoutButton();
	}
	$("#ScanItemsHeader").append(_iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemsheader", "Scan Items!"));
	_iorderfast.assets.theme.setControlButtonText("ctrl-done", _iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemscheckoutbtn", "Checkout"));
	GetScanditLicenseKey();
}

function EnableCheckoutButton() {
	$("#ctrl-done").attr("disabled", false);
	$("#ctrl-done").prop("disabled", false);
}

function DisableCheckoutButton() {
	$("#ctrl-done").attr("disabled", true);
	$("#ctrl-done").prop("disabled", true);
}

function UpdateTotalsAndSendToCheckoutTender() {
	if (ValidateOrderObject() != _iorderfast.DTOScanTemplate.items().length) {
		$('#scanningError').empty();
		var message = _iorderfast.assets.theme.getTextAttribute("DTOSCANNING", "scanitemsfailuretocreateorder", "Failed to properly create order.");
		$('#scanningError').append('<span>' + message + ' </span>');
	}
	else {
		_iorderfast.ordering.calculateTotal(function (success, timesUpdated) {
			if (success) {
				SendToCheckoutTender();
			}
		});
	}
}

function ValidateOrderObject() {
	var totalMatched = 0;
	if (_iorderfast.ordering.order.ITEM !== undefined) {
		for (var i = 0; i < _iorderfast.DTOScanTemplate.items().length; i++) {
			for (var j = 0; j < _iorderfast.ordering.order.ITEM.length; j++) {
				if (_iorderfast.ordering.order.ITEM[j].posid == _iorderfast.DTOScanTemplate.items()[i].posid) {
					totalMatched++;
				}
			}
		}
	}
	return totalMatched;
}

function SendToCheckoutTender() {
	picker.pauseScanning();
	ToggleMobileScanClass();
	_iorderfast.checkoutTender.start();
}

var scanditLicenseKey = "";
var scanDelay = "";

function GetScanditLicenseKey() {
	
	_iorderfast.command.send(new getScanditLicenseKeyCmd(), function (data) {
		var result = JSON.parse(data);
		if (result.success === "true") {
			scanditLicenseKey = result.LicenseKey;
			scanDelay = result.ScanDelay;
			StartScandIt();
		}
		else {
			console.log("Error retrieving scandit license key from config file.");
		}

	});
}

var picker;

function StartScandIt() {
	if (!scanDelay) {
		scanDelay = 2000;
    }
	scanDelay = Number(scanDelay);
	ScanditSDK.configure(scanditLicenseKey,{
		//engineLocation: "https://cdn.jsdelivr.net/npm/scandit-sdk/build/scandit-engine-sdk.min.js"
		engineLocation: GetScanditEngineLocation()
	}).then(function () {
		return ScanditSDK.BarcodePicker.create(document.getElementById("scanner-container"), { playSoundOnScan: true, vibrateOnScan: true })
			.then(function (barcodePicker) {
				picker = barcodePicker;
				var scanSettings = new ScanditSDK.ScanSettings({ enabledSymbologies: ["qr", "upca", "upce", "code128", "code39"], codeDuplicateFilter: scanDelay });
				barcodePicker.applyScanSettings(scanSettings);
				barcodePicker
					.on("scan", function (scanResult) {
						scanResult.barcodes.reduce(function (string, barcode) {
							var barcodeType = ScanditSDK.Barcode.Symbology.toHumanizedName(barcode.symbology);
							var barcodeData = barcode.data;
							if (barcodeType === "UPC-A" || barcodeType === "UPC-E") {
								var trimmedData = barcodeData.substring(1);
								_iorderfast.DTOScanTemplate.ReviewScannedBarcode(trimmedData);
								return trimmedData;
							}
							else {
								_iorderfast.DTOScanTemplate.ReviewScannedBarcode(barcode.data);
								return barcode.data;
							}
						}, "");
					})
					.on("scanError", function (error) {
						console.error(error);
						document.getElementById('scanningError').textContent = "Cannot scan item right now. Please try again.";
					});
			});
	}).catch(function (error) {
		console.error(error);
		if (error === "error = DOMException: Permission denied") {
			document.getElementById('scanningError').textContent = "Camera needs to be enabled for this feature.";
		}
		else {
			document.getElementById('scanningError').textContent = "Cannot scan item right now. Please try again.";
        }
	});
}

function GetScanditEngineLocation() {
	var scanditEngineScriptUri = "{IORDERFAST_URI}js/lib/scandit-sdk/build";
	return uriFormatting.scriptUri(scanditEngineScriptUri);
}

function ToggleMobileScanClass() {
	if (!document.body.classList.contains('mobileScan')) {
		document.body.classList.add('mobileScan');
	}
	else if (document.body.classList.contains('mobileScan')) {
		document.body.classList.remove('mobileScan');
    }
}