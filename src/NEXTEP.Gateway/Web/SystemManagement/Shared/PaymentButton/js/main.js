//
// main.js
//
// The main entry point of the page's JavaScript.
//
(function(app, ButtonController) {
	"use strict";
	
	var main = function () {
	    // Log a trace message for troubleshooting if needed.
        // Note: Tracing can be turned off in app.js.
	    app.logTrace("Enter main.");

        // Setup the UI controller.
	    app.controller = new ButtonController();
	    app.controller.bodyOnLoad();

	    app.discountController = new DiscountController();
	    app.discountController.load();

	    app.logTrace("Exit main.");   
	};
	
	// Register the object on the app namespace.
	app.main = main;
	
// Pass in dependencies explicitly.
}(window.app, window.app.ButtonController));

// When the page has finished loading, and all the HTML elements are present ...
$(document).ready(function () {
    // Call main.
    app.main();
});