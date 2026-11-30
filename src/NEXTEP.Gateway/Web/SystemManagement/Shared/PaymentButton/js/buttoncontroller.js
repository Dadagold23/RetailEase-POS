// 
// buttoncontroller.js
//
// The ButtonController acts as the controller for the UI.
// It depends on the ButtonInterface and is registered on the app namespace.
//
(function(app, ButtonInterface) {
    "use strict";
	
	// Constructor.
    var ButtonController = function() {
        // Use ButtonInterface as the 'View Model' for the controller.
        // This follows the Model View View Model pattern (MVVM).
        this._vm = new ButtonInterface();

        // Other elements on the page.
        this._vm.inputElementId = 'ctl00_cphu_txtInput';
        this._vm.inputElementEnumId = 'ctl00_cphu_txtInputEnum';
        this._vm.outputButtonId = 'ctl00_cphu_btnSave';
        this._vm.outputElementId = 'ctl00_cphu_txtOutput';
        this._vm.colorPickerElementId = 'colorSelected';
        this._vm.commitColorChangesElementId = 'commitColorChanges';
        this._vm.defaultButtonId = "ctl00_cphu_selectDefaultButton";

        // The page requires certain elements to be present.
        // If those are missing, it should log an error.
        this._vm.missingElementMessage = "Missing required element with id: ";

        // Log this message if the element exists, but its value is missing.
        this._vm.missingValueMessage = "Missing required value for element with id: ";
    };
	

	// Button controller prototype.
    ButtonController.prototype = {
		
        // This is called when the page is finished loading.
        bodyOnLoad: function () {
            var vm = this._vm;
            var inputElement = document.getElementById(vm.inputElementId);
            var inputElementNum = document.getElementById(vm.inputElementEnumId);

            if (inputElement) {
                var inputString = inputElement.value;
                var inputStringEnum = inputElementNum.value;

                if (inputString && inputStringEnum) {
                    // When the page loads, parse the JSON strings.
                    var jsonData = app.parseJSON(inputString);
                    var jsonDataEnum = app.parseJSON(inputStringEnum);

                    // Put them in inputs.
                    vm.loadFromJson(jsonData, jsonDataEnum);

                    // Refresh the document.
                    vm.reloadElements();

                    // Bind event handlers. Pass in the element ids to bind to.
                    vm.bind(vm.colorPickerElementId, vm.commitColorChangesElementId, vm.outputButtonId, vm.outputElementId, vm.defaultButtonId);
                } else {
                    throw vm.missingValueMessage + vm.inputElementId;
                }
            } else {
                throw vm.missingElementMessage + vm.inputElementId;
            }
        },

        // Called when a discount is selected to be tied to a particular button.
        setDiscount: function (elementId, childXml) {
            this._vm.setDiscount(elementId, childXml)
        }
    };

    // Register the object on the app namespace.
    app.ButtonController = ButtonController;

// Pass in dependencies explicitly.
}(window.app, app.ButtonInterface));
