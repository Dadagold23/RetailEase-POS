/*global vars*/
var _ph_SetMainContent = false;
var _resizeGrid = "";
var _resizeGridOffset = 0;
var _resizeGrid2 = "";
var _resizeGridOffset2 = 0;
var _ph_offset = 0;
var _skipDisable = false;
var _revCenterText = "Revenue Center";
/*fix for browsers that do not have a console object, or are missing certain console functions*/
(function () {
    var method;
    var noop = function () { };
    var methods = [
        'assert', 'clear', 'count', 'debug', 'dir', 'dirxml', 'error',
        'exception', 'group', 'groupCollapsed', 'groupEnd', 'info', 'log',
        'markTimeline', 'profile', 'profileEnd', 'table', 'time', 'timeEnd',
        'timeStamp', 'trace', 'warn'
    ];
    var length = methods.length;
    var console = (window.console = window.console || {});

    while (length--) {
        method = methods[length];

        // Only stub undefined methods.
        if (!console[method]) {
            console[method] = noop;
        }
    }
}());

/*global on ready */
$(document).ready(function () {
    masterResize();
    window.onresize = masterResize;

    UserActivityWrapper();
});

var _sender;

/*global ajax begin and end handlers*/
function beginRequestHandler(sender, args) {
	if (!_skipDisable && args._postBackElement.id.indexOf("_cdd_") < 0) {
		DisableButtons();
	}
}


function endRequestHandler(sender, args) {
	// $.loading();  
	gridSize();
}


/*master page functions*/
function Revert(sender) {
	var res = confirm('All changes will be lost!\n\nAre you sure you want to revert pending myMenus changes?\n\nClick OK to revert the pending changes now.');
	if (res) {
		__doPostBack(sender.name, "_MasterRevertSave");
		return false;
	}
	else {
		return false;
	}
}


function OverridePublishLock(sender) {
	var res = confirm('Do you wish to override the myMenus publish confirmation lock for this publish?\n\nDoing so may result in a loss of data if a publish confirmation arrives after you override.\n\nClick OK to override now.');
	if (res) {
		__doPostBack(sender.name, "_MasterOverridePublish");
		return false;
	}
	else {
		return false;
	}
}

function OverrideSystemManagementPublishLock(sender) {
	var res = confirm('Do you wish to override the System Settings publish confirmation lock for this publish?\n\nDoing so may result in a loss of data if a publish confirmation arrives after you override.\n\nClick OK to override now.');
	if (res) {
		__doPostBack(sender.name, "_MasterOverrideSystemManagementPublish");
		return false;
	}
	else {
		return false;
	}
}

//used by the item import to track if import is complete
var _myMenuTimer;
var _nextMenuPage = "";
var _currentMenuPage = "";

function CheckForMyMenusWait(currentPage, nextPage) {
    _currentMenuPage = currentPage;
    _nextMenuPage = nextPage;
    _myMenuTimer = setInterval("SendMenuSaveWaitingRequest()", 5000);
    return;
}

function SendMenuSaveWaitingRequest() {
    NEXTEP.Gateway.Web.MenuManagement.MenuManagement.HasMenuSaveFinished(onMenuSaveWaitingComplete);
}
// processes the Web Service return value.
function onMenuSaveWaitingComplete(result) {
    if (result.toString() !== "false") {
        clearInterval(_myMenuTimer);
        var path = location.href.toString();
        var newPath = location.href.toString().replace(_currentMenuPage, _nextMenuPage);
        location.href = newPath;
    }
}


function CheckForLocationPublishWait() {
    _locTimer = setInterval("SendLocationWaitingRequest()", 5000);
}


//used by the master to track if the location pending flag has changed
var _locTimer;
function SendLocationWaitingRequest() {
	NEXTEP.Gateway.Web.MenuManagement.MenuManagement.HasLocationWaitingChanged(onLocationWaitingComplete);
}


// processes the Web Service return value.
function onLocationWaitingComplete(result) {
	if (result.toString() !== "false") {
		//turn off the waiting icon.
		$("[src$='SavedCopy.gif']").hide();
		clearInterval(_locTimer);
		//if on menu management the reload the page...
		if (location.href.indexOf("MenuManagement") > 0) {
			location.href = location.href;
		}
	}
}


function CheckForLocationPublishWait() {
	_locTimer = setInterval("SendLocationWaitingRequest()", 5000);
}

var _publishItemTimer;
function CheckForPublishItemIsWaiting(publishItemType) {
	_publishItemTimer = setInterval(function () { SendPublishItemIsWaiting(publishItemType); }, 5000);
}

function SendPublishItemIsWaiting(publishItemType) {
	NEXTEP.Gateway.WebServices.PublishStatus.IsPublishItemWaitingStatus(publishItemType, onPublishItemIsWaitingComplete);
}

function onPublishItemIsWaitingComplete(result) {
	if (result.isWaiting === false) {
		//$("[src$='SavedCopy.gif']").hide();
		clearInterval(_publishItemTimer);

		if (location.href.indexOf(result.location) > 0) {
			if (location.href.indexOf('?NotifyPublish=true') <= 0) {
				location.href = location.href + '?NotifyPublish=true';
			}
		}
	}
}

/*comon function for launching the menu preview*/
function PreviewMenu() {
	
	if (location.href.indexOf("Preview/") > 0) {
	    window.open('./MenuPreviewer.aspx', 'menupreview', 'width=800px,height=800px,location=0,menubar=0,resizable=1,scrollbars=1,titlebar=0,toolbar=0', false);
	}
	else
	{
	    window.open('./Preview/MenuPreviewer.aspx', 'menupreview', 'width=1465px,height=920px,location=0,menubar=0,resizable=1,scrollbars=1,titlebar=0,toolbar=0', false);
	    
	}
}


/*resizing methods*/
function masterResize() {
    try {
        var nexHeader = $("#pnlHeader");
        var header = $("[id$='header']");
        var contentTop = $("[id$='contentTop']");
        var bcloc = $("[id$='bcloc']");
        var footer = $("[id$='footer']");

        var h = header.outerHeight(true);
		if (nexHeader != null) {
		    h = h + nexHeader.outerHeight(true);
		}
		if (contentTop != null) {
		    h = h + contentTop.outerHeight(true);
		}

		h = h + $('#NotificationPnl').outerHeight(true);
		h = h + bcloc.outerHeight(true);

        if (footer.css('display') != "none")
        {
            h = h + footer.outerHeight(true);
        }

		if (document.body.clientHeight > h) {
		    var newHeight = (document.body.clientHeight - h);
		    if (newHeight < 100)
		    {
		        newHeight = 100;
            }

            var main = document.getElementById('main');

            if (main !== undefined && main !== null) {
                main.style.height = newHeight + "px";
            }
		}
    }
    catch (e) {
        if (e.Message) {
            console.log(e.Message);
        } else {
            console.log(e);
        }
	}

    try {
        gridSize();
    }
    catch (e) {
        if (e.Message) {
            console.log(e.Message);
        } else {
            console.log(e);
        }
    }
}


function SetGridSize(sender, args) {
	gridSize();
}


function gridSize() {
	try {
		//if a rad grid then set its scroll arear to the main div's height minus an offset.
		if (_resizeGrid != "") {
			var grid = $find(_resizeGrid);
			if (grid != null) {
				var scrollArea = grid.GridDataDiv;
				var parent = $get("main"); //main is the id of the main window div.
				var gridHeader = grid.GridHeaderDiv;
				var newHeight = parent.clientHeight - _resizeGridOffset - gridHeader.clientHeight - 35;

				var searchCriteria = $("[id$='searchCriteria']");
				if (searchCriteria != null) {
				    newHeight = newHeight - searchCriteria.outerHeight(true);
				}

				if (newHeight < 100)
					newHeight = 100;
				scrollArea.style.height = newHeight + "px";
			}
			else if (_resizeGrid2 != "") {
				var grid = $find(_resizeGrid2);
				if (grid != null) {
					var scrollArea = grid.GridDataDiv;
					var parent = $get("main"); //main is the id of the main window div.
					var gridHeader = grid.GridHeaderDiv;
					var newHeight = parent.clientHeight - _resizeGridOffset2 - gridHeader.clientHeight - 35;

					var searchCriteria = $("[id$='searchCriteria2']");
					if (searchCriteria != null) {
					    newHeight = newHeight - searchCriteria.outerHeight(true);
					}
					if (newHeight < 100)
						newHeight = 100;
					scrollArea.style.height = newHeight + "px";
				}
			}
		}
	}
	catch (e) { }
}


//button hiding code used by some pages
var _disabledCalled = false;
function DisableButtons() {
	if (_disabledCalled) {
		return true;
	}
	_disabledCalled = true;

	var inputs = document.getElementsByTagName('input');
	for (element in inputs)
		if (inputs[element].type == 'submit' || inputs[element].type == 'button') {
			inputs[element].disabled = true;
		}

	return true;
}


/*company dropdown scripts */
function CompanyDropDown_Focus(ddl) {
	ddl.select();
	_cdd_selected = "true";
	if (_cdd_txtid != "") {
		_cdd_oldval = document.getElementById(_cdd_txtid).value;
	}
	else {
		_cdd_oldval = document.getElementById(_cdd_companyId).value;
	}
}


function CompanyDropDown_KeyDown() {
	try {
		if (_cdd_txtid != "") {
			document.getElementById("ctl00_LoginStatus").focus();
			document.getElementById(_cdd_txtid).focus();

			_cdd_txtid = "";
		}
		if (window.event.keyCode == 13 && _cdd_selected == "true") {
			//if same don't select...
			if (document.getElementById(_cdd_companyId).value != _cdd_currentval) {
				document.getElementById(_cdd_btnSelectId).click();

				__doPostBack(_cdd_btnSelectId, 'OnClick');
				ShowLoading("Loading Revenue Center...");
				//WebForm_FireDefaultButton(event, _cdd_btnSelectId);
			}
			window.event.returnValue = false;
		}
		else if (window.event.keyCode == 13) {
			window.event.returnValue = false;
		}
	} catch (e) {
		window.console && console.log(e.Message);
	}
}


var _cdd_txtid = "";
var _cdd_oldval = "";
function CompanyDropDown_SetFocus(txt) {
	document.getElementById(txt).focus();
	_cdd_txtid = txt;
}


function CompanyDropDown_FocusOut(ddl) {
	_cdd_selected = "false";
}

function CompanyDropDown_CompanySelected() {
	ShowLoading("Loading Company...");
	_cdd_selected = "false";
	__doPostBack(_cdd_btnSelectId, 'OnClick');
}


function CompanyDropDown_CompanyPop() { _cdd_selected = "false"; }
function CompanyDropDown_CompanyPopDone() { _cdd_selected = "false"; }
function CompanyDropDown_CompanyItemOver() { _cdd_selected = "false"; }
var _cdd_currentval = "";
var _cdd_selected = "false";
function CompanyDropDown_SaveCurrent() {
	_cdd_currentval = document.getElementById(_cdd_companyId).value;
}

function SetRevCenterText(revcentertext)
{
    _RevCenterText = revcentertext;
   
}
//location drop down methods
function LocationDropown_IndexChanged(sender, eventArgs) {


   
	ShowLoading("Loading " + _RevCenterText + "...", 200);
}


function cmbCompanies_IndexChanged(sender, eventArgs) {
   
	ShowLoading("Loading Company ...");
}


//loading messages
var _loadingText = "Loading...";
function ShowLoading(text, delay, but) {
	_loadingText = text;
	setTimeout(ShowLoadingTimer, delay);

	//disable the triggering button
	if (but != null) {
		try {
			but.style.display = 'none'; // = true;
		}
		catch (e) { }
	}
}

function ShowLoadingInstant(text) {
    _loadingText = text;
    ShowLoadingTimer();
}


function ShowLoadingTimer() {
	$("<div id='loader' ><div class='loaderText'>" + _loadingText + "</div></div>").appendTo("#loaderContainer");
	$("<div class='loaderMask' ></div>").appendTo("#loaderContainer");
}


function HideLoadingTimer() {
    $("#loaderContainer").html("");
}


//Can be used to popup a page, from reports or elsewhere. url should be the portion of the page to popup after web. for example,
// OrderManagement/Default.aspx should be sent to open https://www.mynextep.net/Web/OrderManagement/Default.aspx
function OpenPopup(url) {
	window.radopen(window.location.protocol + "//" + window.location.host + "/" + window.location.pathname.split('/')[1] + "/" + url, null);
}


function formatCurrency(e) {
	var self = $(e);
	var value = self.val();
	var splitvalue = value.split('$');
	var ammount = splitvalue[1];
	if (ammount == undefined || ammount === null) {
		self.val('$' + Number(value).toFixed(2));
	} else {
		self.val('$' + Number(ammount).toFixed(2));
	}
}


function DecimalOnly(evt, allowNegative) {
	var keyCode, Char, inputField, filter = '';
	var num = '0123456789';
	if (window.event) {
		keyCode = window.event.keyCode;
		evt = window.event;
	} else if (evt) keyCode = evt.which;
	else return true;
	// Setup the allowed Character Set.
	filter = num;

	// Get the Element that triggered the event.
	inputField = evt.srcElement ? evt.srcElement : evt.target || evt.currentTarget;

	// Allow CTRL keys like Esc, Enter etc.
	if ((keyCode == null) || (keyCode == 0) || (keyCode == 8) || (keyCode == 9) || (keyCode == 13) || (keyCode == 27)) return true;

	// Get the pressed key.
	Char = String.fromCharCode(keyCode);

	// Allow for numbers.
	if ((filter.indexOf(Char) > -1)) return true;
		// Allow for '.' once.
	else if ((Char == '.') && inputField.value.indexOf('.') == -1) return true;

	else if (allowNegative && (Char == '-') && inputField.value.indexOf('-') == -1) return true;

	else return false;
}

function DecimalOnlyNutrition(evt, allowNegative) {
    var keyCode, Char, inputField, filter = '';
    var num = '0123456789';
    if (window.event) {
        keyCode = window.event.keyCode;
        evt = window.event;
    } else if (evt) keyCode = evt.which;
    else return true;
    // Setup the allowed Character Set.
    filter = num;

    // Get the Element that triggered the event.
    inputField = evt.srcElement ? evt.srcElement : evt.target || evt.currentTarget;

    // Count dashes in string
    var dashCount = inputField.value.split("-").length - 1;

    // Allow CTRL keys like Esc, Enter etc.
    if ((keyCode == null) || (keyCode == 0) || (keyCode == 8) || (keyCode == 9) || (keyCode == 13) || (keyCode == 27)) return true;

    // Get the pressed key.
    Char = String.fromCharCode(keyCode);

    // Allow for numbers.
    if ((filter.indexOf(Char) > -1)) return true;
        // Allow for '.' once.
    else if ((Char == '.') && inputField.value.indexOf('.') == -1) return true;

    else if (allowNegative && (Char == '-') && dashCount < 3) return true;

    else return false;
}


function NumericOnly() {
	if (((window.event.keyCode < 48) || (window.event.keyCode > 57)) && (window.event.keyCode != 13)) {
		window.event.returnValue = false;
	}
}


function NumbersOnly(evt) {
	var keyCode, Char, inputField, filter = '';
	var num = '0123456789';
	if (window.event) {
		keyCode = window.event.keyCode;
		evt = window.event;
	} else if (evt) keyCode = evt.which;
	else return true;
	// Setup the allowed Character Set.
	filter = num;

	// Get the Element that triggered the event.
	inputField = evt.srcElement ? evt.srcElement : evt.target || evt.currentTarget;

	// Allow CTRL keys like Esc, Enter etc.
	if ((keyCode == null) || (keyCode == 0) || (keyCode == 8) || (keyCode == 9) || (keyCode == 13) || (keyCode == 27)) return true;

	// Get the pressed key.
	Char = String.fromCharCode(keyCode);

	// Allow for numbers only.
	if ((filter.indexOf(Char) > -1)) return true;
	else return false;
}


function NumbersAndDecimalOnly(evt) {
	var keyCode, Char, inputField, filter = '';
	var num = '.0123456789';
	if (window.event) {
		keyCode = window.event.keyCode;
		evt = window.event;
	} else if (evt) {
		keyCode = evt.which;
	} else {
		return true;
	}
	// Setup the allowed Character Set.
	filter = num;

	// Get the Element that triggered the event.
	inputField = evt.srcElement ? evt.srcElement : evt.target || evt.currentTarget;

	// Allow CTRL keys like Esc, Enter etc.
	if ((keyCode == null) || (keyCode == 0) || (keyCode == 8) || (keyCode == 9) || (keyCode == 13) || (keyCode == 27)) return true;

	// Get the pressed key.
	Char = String.fromCharCode(keyCode);

	// Allow for numbers only.
	if ((filter.indexOf(Char) > -1)) return true;
	else return false;
}


function autoTab(input, len, e) {
	var isNN = (navigator.appName.indexOf("Netscape") != -1);

	var keyCode = (isNN) ? e.which : e.keyCode;
	var filter = (isNN) ? [0, 8, 9] : [0, 8, 9, 16, 17, 18, 37, 38, 39, 40, 46];

	if (input.value.length >= len && !containsElement(filter, keyCode)) {
		input.value = input.value.slice(0, len);
		input.form[(getIndex(input) + 1) % input.form.length].focus();

	}

	function containsElement(arr, ele) {
		var found = false, index = 0;
		while (!found && index < arr.length) {
			if (arr[index] == ele)
				found = true;
			else
				index++;
		}

		return found;
	}

	function getIndex(input) {
		var index = -1, i = 0, found = false;
		while (i < input.form.length && index == -1) {
			if (input.form[i] == input)
				index = i;
			else
				i++;
		}
		return index;
	}

	return true;
}


function AcceptInteger(evt) {
	var keyCode, Char, inputField, filter = '';
	var num = '0123456789';
	if (window.event) {
		keyCode = window.event.keyCode;
		evt = window.event;
	} else if (evt) keyCode = evt.which;
	else return true;
	// Setup the allowed Character Set.
	filter = num;

	// Get the Element that triggered the event.
	inputField = evt.srcElement ? evt.srcElement : evt.target || evt.currentTarget;

	// Allow CTRL keys like Esc, Enter etc.
	if ((keyCode == null) || (keyCode == 0) || (keyCode == 8) || (keyCode == 9) || (keyCode == 13) || (keyCode == 27)) return true;

	// Get the pressed key.
	Char = String.fromCharCode(keyCode);

	// Allow for numbers only.
	if ((filter.indexOf(Char) > -1)) return true;
	else return false;
}


function AcceptDecimal(evt) {
	var keyCode, Char, inputField, filter = '';
	var num = '0123456789';
	if (window.event) {
		keyCode = window.event.keyCode;
		evt = window.event;
	} else if (evt) keyCode = evt.which;
	else return true;
	// Setup the allowed Character Set.
	filter = num;

	// Get the Element that triggered the event.
	inputField = evt.srcElement ? evt.srcElement : evt.target || evt.currentTarget;

	// Allow CTRL keys like Esc, Enter etc.
	if ((keyCode == null) || (keyCode == 0) || (keyCode == 8) || (keyCode == 9) || (keyCode == 13) || (keyCode == 27)) return true;

	// Get the pressed key.
	Char = String.fromCharCode(keyCode);

	// Allow for numbers.
	if ((filter.indexOf(Char) > -1)) return true;
		// Allow for '.' once.
	else if ((Char == '.') && inputField.value.indexOf('.') == -1) return true;
	else return false;
}


if (window.toastr) {
	toastr.options = {
		"positionClass": "toast-top-right",
		"showDuration": "0",
		"hideDuration": "1000",
		"timeOut": "0",
		"extendedTimeOut": "0"
	};
}

var canUseLocalStorage = false;
try {
    if (window.localStorage) {
        canUseLocalStorage = true;
    }
} catch (exception) {
    console.log("Access denied to window.localStorage... This can happen in Internet Explorer with heightened security.");
    canUseLocalStorage = false;
}



$(document).ready(function () {
	var ToasterNotifications = [];

	$(document).on('click', '#toast-container div.toast', function () {
		var id = $(this).find('input').val();
		if (canUseLocalStorage) {
			localStorage.setItem(id, 'hide');
		}
	});


	$('#NotificationPnl button').each(function (i) {
		var id = $(this).val();
		if ($(this).hasClass('False')) {
			if (canUseLocalStorage) {
				localStorage.setItem(id, 'show');
			}
		}

		if (canUseLocalStorage) {
			if (localStorage.getItem(id)) {
				if (localStorage.getItem(id) === 'show') {
					$(this).closest('div.alert').show();
				} else {
					$(this).closest('div.alert').hide();
				}
			} else {
				localStorage.setItem(id, 'show');
				$(this).closest('div.alert').show();
			}
		} else {
			$(this).closest('div.alert').show();
		}
	}).promise().done(function () {
		masterResize();
	});


	$('#ShowAlertsBtn').click(function (e) {
		e.preventDefault();
		$('.alert').slideDown(function () { masterResize(); });

		$.each(ToasterNotifications, function (index, obj) {
			if ($('#toast-container input[value="' + obj.Id + '"]').length === 0) {
				switch (obj.Type) {
					case 'error':
						toastr.error("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
						break;
					case 'warning':
						toastr.warning("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
						break;
					case 'success':
						toastr.success("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
						break;
					default:
						toastr.info("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
						break;
				}
			}
		});
		if (canUseLocalStorage) {
			localStorage.clear();
		}
	});

	$('#NotificationPnl button.close').click(function (e) {
		e.preventDefault();
		$(this).closest('div.alert').slideUp(function () { masterResize(); });
		if (canUseLocalStorage) {
			localStorage.setItem($(this).val(), 'hide');
		}
	});

	$.get('/WebServices/Utilities.asmx/GetToastNotifications')
		.done(function (data) {
			$(data).find('Table').each(function (obj) {
				var $this = $(this);
				var notification = {};
				notification.Id = $this.find('NotificationId').text();
				notification.Title = $this.find('Title').text();
				notification.Text = $this.find('NotificationText').text();
				notification.Type = $this.find('Type').text();
				ToasterNotifications.push(notification);
			});
		})
		.always(function () {
			$.each(ToasterNotifications, function (index, obj) {
				var show = true;
				if (canUseLocalStorage) {
					if (localStorage.getItem(obj.Id)) {
						if (localStorage.getItem(obj.Id) === 'hide') {
							show = false;
						}
					} else {
						localStorage.setItem(obj.Id, 'show');
					}
				}

				if (show) {
					switch (obj.Type) {
						case 'error':
							toastr.error("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
							break;
						case 'warning':
							toastr.warning("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
							break;
						case 'success':
							toastr.success("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
							break;
						default:
							toastr.info("<input type='hidden' value='" + obj.Id + "'/>" + obj.Text, obj.Title);
							break;
					}
				}

			});
		});
});




function UserActivityWrapper() {
	var _folder = window.location.pathname.split('/')[2];
	var _page = window.location.pathname.split('/')[3];

	if (_folder == "CustomerMaintenance" && _page == "Audit.aspx" && window.location.search.includes("tableName=LocationMenus")) {
		_folder = "MenuManagement";
	}
	else if (_folder == "PriceManagement" && _page == "Items.aspx" && window.location.search.includes("tableName=LocationMenus")) {
		_folder = "MenuManagement";
	}
	else if (_folder == "CustomerMaintenance" && _page == "Audit.aspx" && window.location.search.includes("tableName=ConfigurationXml")) {
		_folder = "SystemManagement";
	}

	var _pageList = [];
	var _folderList = [];
	var _userList = [];


	//var $pageIcon = $('i.PageActivityIcon');
	var $folderIcon = $('table.masterMenuSelectedStyle a.FolderActivityIcon');

	var $pageIcon = $('#PageActivityIcon');
	//var $folderIcon = $('#FolderActivityIcon');

	var pageToastOpen = false;
	$pageIcon.click(function (e) {
		e.preventDefault();
		if (pageToastOpen === false) {
			pageToastOpen = true;
			var x = '';
			for (var y in _pageList) {
				x = x + _pageList[y] + '<br/>';
			}
			toastr.info(x, 'Users in this page', {
				'timeOut': 10000, 'extendedTimeOut': 5000, onHidden: function () {
					pageToastOpen = false;
				}
			});
		}
		return false;
	});

	var folderToastOpen = false;
	$folderIcon.click(function (e) {
		e.preventDefault();
		if (folderToastOpen === false) {
			folderToastOpen = true;
			var x = '';
			for (var y in _folderList) {
				x = x + _folderList[y] + '<br/>';
			}
			var section = $(this).siblings('span').text().replace(/\u00A0/g, '');
			if (!section) {
				section = 'section';
			}
			toastr.info(x, 'Users in ' + section, {
				'timeOut': 10000, 'extendedTimeOut': 5000, onHidden: function () {
					folderToastOpen = false;
				}
			});
		}
		return false;
	});

	var MenuToastTracker = [];
	$('a.MenuCount').click(function (e) {
		e.preventDefault();

		var name = $(this).attr('name');

		if (MenuToastTracker.indexOf(name) === -1) {
			MenuToastTracker.push(name);

			var x = '';
			$.each(_userList, function (index, row) {
				if (row.folder == _folder) {
					if (row.page.replace('.aspx', '') === name.replace('MenuCounter_', '')) {
						x = x + row.username + '<br/>';
					}
				}
			});

			var pageTitle = $(this).parent().siblings('td.menuTitle').select('a').text();

			if (!pageTitle) {
				pageTitle = 'page';
			}

			toastr.info(x, 'Users in ' + pageTitle, {
				'timeOut': 10000, 'extendedTimeOut': 5000, onHidden: function () {
					MenuToastTracker.splice(MenuToastTracker.indexOf(name));
				}
			});
		}
		return false;
	});

	if (_folder && _page) {
		(function SendUserActivity() {
			$.post('/WebServices/Utilities.asmx/UpdateUserPageActivity', { folder: _folder, page: _page }, 'json')
				.done(function (data) {
					var $data = $(data);

					_folderList = [];
					_pageList = [];
					_userList = [];

					$('a.MenuCount').text('');

					$data.find('Table').each(function (index, row) {
						var $this = $(this);
						var username = $this.find('UserName').text();
						var folder = $this.find('Folder').text();
						var page = $this.find('Page').text();

						if ((_folder !== 'CustomerMaintenance') &&
							(_folder !== 'SystemManagement') &&
							(_folder !== 'Account') &&
							(_folder !== 'Support') &&
							(_folder !== 'NextepForms') &&
							(_folder !== 'Reporting') &&
							(_page !== 'Preview')
						) {

							if (folder === _folder) {
								_folderList.push(username);

								if (page === _page) {
									_pageList.push(username);
								}

								var aspxPage = page.replace('.aspx', '');

								if (aspxPage === 'Items' && _folder === 'PriceManagement') {
								    aspxPage = 'PriceItems';
								}

								var menuCounter = $('a[name="MenuCounter_' + aspxPage + '"]');
								if (menuCounter) {
									var count = menuCounter.text();
									if (count.length === 0) {
										count = 0;
									}
									menuCounter.text('');
									menuCounter.text(Number(count) + 1);
								}
							}
						}

						_userList.push({ 'username': username, 'folder': folder, 'page': page });
					});

					if (_folderList.length > 0) {
						$folderIcon.text(_folderList.length);
						$folderIcon.show();
					} else {
						$folderIcon.hide();
					}

					if (_pageList.length > 0) {
						if (_pageList.length === 1)
							$pageIcon.text(_pageList.length + ' other user in this page');
						else
							$pageIcon.text(_pageList.length + ' other users in this page');

						$pageIcon.show();
					} else {
						$pageIcon.hide();
					}

				})
				.fail(function (ajxr, status, message) {
					window.console && console.log(status + ': ' + message);
				});
			setTimeout(SendUserActivity, 30000);
		})();
	}
}


var detectCSSFeature = function (featurename) {
	var feature = false,
    domPrefixes = 'Webkit Moz ms O'.split(' '),
    elm = document.createElement('div'),
    featurenameCapital = null;

	featurename = featurename.toLowerCase();

	if (elm.style[featurename] !== undefined) { feature = true; }

	if (feature === false) {
		featurenameCapital = featurename.charAt(0).toUpperCase() + featurename.substr(1);
		for (var i = 0; i < domPrefixes.length; i++) {
			if (elm.style[domPrefixes[i] + featurenameCapital] !== undefined) {
				feature = true;
				break;
			}
		}
	}
	return feature;
}