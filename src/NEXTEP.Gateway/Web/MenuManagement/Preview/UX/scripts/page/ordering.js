// ordering
// load the menu
$('#ordering').empty();
$('#ordering').append("<h1>Loading theme...</h1>");

_iorderfast.assets.theme.load(function (result) {
	if (typeof isOrderInStore !== 'undefined' && isOrderInStore === true) {		
		_iorderfast.ordering.start();
	}
	else {

		$('#ordering').empty();
		try {
			if (_iorderfast.assets.theme && _iorderfast.assets.theme.system) {
				var closeaccountallowed = (_iorderfast.assets.theme.system.hasOwnProperty('fundingallowcloseflag') &&
					(_iorderfast.assets.theme.system.fundingallowcloseflag.toLowerCase() === 'true'));
				if (closeaccountallowed) {
					$('#navAccountCloseLi').css('visibility', 'visible');
				}
			}

		}
		catch (exception) {
			// ignore
		}
		if (result.success === "true") {
			// refresh payment methods
			_iorderfast.futureOrder.start();

		} else {
			$('#ordering').append("<h1>Unable to load theme.</h1>");
		}
	}

});

// UI Event Handlers
// Login button
var navBack = $("#navBack");
navBack.button();
navBack.on("click", function () {
    navBack.button('loading');
    _iorderfast.nav.loadPrevious(function () {
        navBack.button('reset');
    });
});


// used for debugging in Chrome
//# sourceURL=ordering.js