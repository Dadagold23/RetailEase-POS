$(document).on('click.collapse.data-api', '[data-toggle=collapse]', function (e) {
	e.preventDefault();
	var target = $(this).closest('div.collapse-group');
	if (target.hasClass('open')) {
		target.removeClass('open');
	} else {
		var ccontainer = $(this).closest('.collapse-container');
		ccontainer.find('div.collapse-group').removeClass('open');
		target.addClass('open');
	}
});

$(document).on('click.collapse.data-api', '[data-toggle=subcollapse]', function (e) {
    e.preventDefault();
    var target = $(this).closest('div.collapse-subgroup');
    target.find('div.collapse-subcontainer').toggle();
});

// Adapt code above for collapsible divs to have expandable/collapsible table rows.
$(document).on('click.collapse.data-api', '[data-toggle=togglerow]', function (e) {
    if (e.target.nodeName === "INPUT" || e.target.nodeName === "LABEL") return;

    e.preventDefault();

    // Find the header.
    var headerRow = $(this).closest('tr.collapse-header');
    if (headerRow.length > 0) {
        // Find the sibling row to the header.
        var bodyRow = headerRow.next('tr.collapse-body');
        if (bodyRow.hasClass("close")) {
            bodyRow.show();
            bodyRow.removeClass("close");
        } else {
            bodyRow.hide();
            bodyRow.addClass("close");
        }
    }
});

String.prototype.format = function() {
    var formatted = this;
    for (var i = 0; i < arguments.length; i++) {
        var regexp = new RegExp('\\{'+i+'\\}', 'gi');
        formatted = formatted.replace(regexp, arguments[i]);
    }
    return formatted;
};

var DecimalOnly = function (event) {
	var keyVal;
	if (event.which) {
		keyVal = String.fromCharCode(event.which);
	} else {
		keyVal = String.fromCharCode(window.event.which);
	}

	if (keyVal === '.')
		return true;

	var filter = '0123456789';
	if (filter.indexOf(keyVal) !== -1)
		return true;

	return false;

};

var NumberOnly = function (event) {
	var keyVal;
	if (event.which) {
		keyVal = String.fromCharCode(event.which);
	} else {
		keyVal = String.fromCharCode(window.event.which);
	}

	var filter = '0123456789';
	if (filter.indexOf(keyVal) !== -1)
		return true;

	return false;
};

var AlphaNumericOnly = function (event) {
	var keyVal;
	if (event.which) {
		keyVal = String.fromCharCode(event.which);
	} else {
		keyVal = String.fromCharCode(window.event.which);
	}

	var filter = 'QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm0123456789';
	if (filter.indexOf(keyVal) !== -1)
		return true;

	return false;
};

ko.dirtyFlag = function (root, viewModelName) {
	var _isDirty = ko.observable(false);
	var _originalData = ko.mapping.toJSON(root);
	var _viewModelName = viewModelName;

	var result = ko.computed(function () {
		_isDirty(encodeURI(ko.mapping.toJSON(root)) !== encodeURI(_originalData));
		return _isDirty();
	});

	var sub = result.subscribe(function () {
		if (!_isDirty()) {
			_isDirty(true);
		}

		var panelLink = $("a[href='#/" + _viewModelName + "']");
		if (ViewModelValidators[_viewModelName].valid() === false) {
			panelLink.addClass('warningLink');
		} else {
			panelLink.removeClass('warningLink');
		}

	});

	result.disposeMe = function () {
		sub.dispose();
		_isDirty = null;
		_originalData = null;
	};

	result.restOriginalData = function (root) {
		_originalData = ko.mapping.toJSON(root);
		_isDirty(false);
	};

	return result;
};


var isDark = function( color ) {
    var match = /rgb\((\d+).*?(\d+).*?(\d+)\)/.exec(color);
    return parseFloat(match[1])
         + parseFloat(match[2])
         + parseFloat(match[3])
           < 3 * 256 / 2; // r+g+b should be less than half of max (3 * 256)
};


ko.bindingHandlers.checkboxesToSwitches = {
	init: function (element, valueAccesor) {
		var $elem = $(element);
		$elem.attr('id', $elem.attr('name'));
		$elem.siblings('label').attr('for', $elem.attr('name'));
	}
}

$('.btn-expand-collapse').click(function (e) {
    $('.navbar-primary').toggleClass('collapsed');
    $('.btn-expand-collapse').toggleClass('collapsed');

    if ($('#navbarIcon').hasClass('fa-angle-double-left')) {
        $('#navbarIcon').removeClass();
        $('#navbarIcon').addClass('fa fa-angle-double-right')
    } else {
        $('#navbarIcon').removeClass();
        $('#navbarIcon').addClass('fa fa-angle-double-left');
    }
});