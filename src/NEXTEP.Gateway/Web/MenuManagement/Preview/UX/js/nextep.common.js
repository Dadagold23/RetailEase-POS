// Helper for getting and setting focus to elements in the DOM.
function DomFocus() {
    var self = this;
    self.looped = false;

    var FOCUS_DELAY = 100; // milliseconds

    // Debugging.
    self.debugEnabled = false;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug("DomFocus", arguments);
        }
    };
    self.error = function (message) {
        console.log("DomFocus Error: ", message);
    };

    // Used to control if we are already focusing on something.
    self.pendingFocus = false;

    // Called when an item receives focus.
    self.focusIn = function () {
        if (_nex.context !== "UX") {
            return;
        }
        _nex.assets.soundManager.cancelSpeak();
        self.debug("Focusin event");
        var text = $(this).find(".caption").text();
        var hasDownState = $(this).hasClass("button-down-state");

       // If we didn't find text in the caption, get text from the element itself.
        if (!text || text.length <= 0) {
            text = $(this).text();
        }
        if (text && text.length > 0) {
            if (hasDownState) {
                text = "selected " + text;
            }
            
            self.debug("Speaking text " + text);
            _nex.assets.soundManager.speak(text);
        }
    };

    // Positive numbers (1,2,3, ...) are handled in tab order.
    // 0 is handled in source order (the order it appears in the DOM)
    // -1 is ignored during tabbing but is focusable.

    // Cycle focus to the next element.
    // If nothing has focus, it cycles to the first focusable element.
    // If previous is set to true, cycle to the previous element.
    self.cycleFocus = function (prev) {
        if (!_nex.context === "UX") {
            return;
        }
        self.debug("Cycle focus", "enter");
        var anythingHasFocus = self.anythingHasFocus();
        if (!anythingHasFocus) {
            self.debug("Cycle focus", "Nothing has focus... Cycling focus to the first tabable element.");
            self.cycleFocusDefault();
            return;
        }
        if (_nex.kviReader) {
            _nex.kviReader.rebind();
        }

        var $focused = self.getCurrentFocus();
        var tabables = self.getTabableElements();
        var maxIndex = tabables.length - 1;
        var currentIndex = tabables.index($focused);
        var nextIndex;
        if (prev) {
            nextIndex = self.getPrevIndex(currentIndex, maxIndex);
        } else {
            nextIndex = self.getNextIndex(currentIndex, maxIndex);
        }
        if (self.looped) {
            self.playLoopSound();
        }

        self.debug("Cycle focus", "Cycling focus from the current focused item " + currentIndex + " to " + nextIndex);
       
        // Add a slight delay between the chime and the next item when it loops around.
        if (self.looped) {
            window.setTimeout(function () {
                tabables.eq(nextIndex).focus();
            }, 500);
        } else {
            tabables.eq(nextIndex).focus();
        }
         
        self.debug("Cycle focus", "exit");
    };

    // Play a sound to let the user know they went from the last to the first thing, or the first to the last.
    self.playLoopSound = function () {
        if (!_nex.context === "UX") {
            return;
        }
        _nex.assets.soundManager.playChime();
    };

    // Cycle focus to the first tabable element.
    self.cycleFocusDefault = function () {
        if (!_nex.context === "UX") {
            return;
        }
        var tabables = self.getTabableElements();
        if (tabables.length <= 0) {
            self.error("No tabable element found to focus to for default");
            return;
        }
        tabables.first().focus();
        if (_nex.kviReader) {
            _nex.kviReader.rebind();
        }
    };

    // Check if anything currently has focus.
    self.anythingHasFocus = function () {
        var result = false;
        var $focused = self.getCurrentFocus();
        if ($focused.length > 0) {
            result = true;
        }
        return result;
    };

    // Helper function. Return the order based on the tab index and also the index within the document.
    function getDomOrder(element, tabindex) {
        return $("[tabindex='" + tabindex + "']").index(element);
    }

    // Helper function. Return the tabable elements in sorted order.
    function getSorted(tabableElements) {
        return tabableElements.toArray().sort(function (a, b) {
            var aTab = parseInt(a.getAttribute("tabindex"));
            var bTab = parseInt(b.getAttribute("tabindex"));
            if (aTab === bTab) {
                // If they have the same tab index, defer to DOM order.
                var aOrder = getDomOrder(a, aTab);
                var bOrder = getDomOrder(b, bTab);
                return aOrder - bOrder;
            } else {
                return aTab - bTab;
            }            
        });
    }

    // Return a jQuery object of all the elements we can tab to.
    self.getTabableElements = function () {
        var tabableElements = $(self.tabableElementString()).not("[tabindex='-1']");
        var sortedTabableElements = getSorted(tabableElements); // sort by tab order

        return $(sortedTabableElements);
    };

    // Return a jQuery string of all the elements we can tab to.
    self.tabableElementString = function () {
        var result = "";
        if ($(".modal-open").length > 0) {
            // There is a modal dialog open. Only tab to items on the dialog.
            result = ".modal [tabindex]:visible"; 
        } else {
            result += "a:visible";
            //result += ", area[href]:not([tabindex='-1'])";
            //result += ", input:visible:not([disabled]))";
            //result += ", select:visible:not([disabled]):not([tabindex='-1'])";
            //result += ", textarea:visible:not([disabled]):not([tabindex='-1'])";
            //result += ", button:visible:not([disabled]):not([tabindex='-1'])";
            //result += ", iframe:visible:not([tabindex='-1'])";
            result += ", [tabindex]:visible";
            //result += ", [contentEditable=true]:visible:not([tabindex='-1'])";
        }
       

        return result;
    };

    // Return the current element that has focus.
    self.getCurrentFocus = function () {
        return $(':focus');
    };

    // Set the focus on a specific element by id.
    self.setFocusById = function (elementId) {
        $("#" + elementId).focus();
    };

    // Based on the current index, get the next index we can cycle to.
    self.getNextIndex = function (currentIndex, lastIndex) {
        var nextIndex = currentIndex + 1;
        self.looped = false;
        if (nextIndex > lastIndex) {
            nextIndex = 0;
            self.looped = true;
        }
        return nextIndex;
    };

    // Based on the current index, get the previous index we can cycle to.
    self.getPrevIndex = function (currentIndex, lastIndex) {
        var nextIndex = currentIndex - 1;
        self.looped = false;
        if (nextIndex < 0) {
            nextIndex = lastIndex;
            self.looped = true;
        }
        return nextIndex;
    };

    self.focusOrderingHeader = function () {
        window.setTimeout(function () {
            self.debug("Setting focus on menu header");
            if (_nex.mviReader) {
                $(".menu-header-text").first().focus();
            } else {
                $('#header-text').first().focus();
            }
        }, 250); // give some time for it to finish speaking
    };

    self.loadContent = function () {
        if (_nex.context === "UX") {
            return;
        }
        self.debug("Content loaded");
        self.focusDefault();
    };

    self.loadMedia = function () {
        if (_nex.context === "UX") {
            return;
        }
        self.debug("loadMedia");
        self.focusDefault();
    };

    // Whenever we load a new menu, this function is called.
    self.loadMenu = function () {
        if (_nex.context === "UX") {
            return;
        }
        self.debug("loadMenu");
        self.focusDefault(); // focus on the first element
    };

    // Put focus on the menu header, page header, or start button depending on the circumstances.
    self.focusDefault = function () {
        self.debug("focusDefault");
        if ($("#userid").length > 0) {
            self.forceFocus($("#userid").first());
        } else if ($(".menu-header-text").length > 0) {
            self.forceFocus($(".menu-header-text").first());
        } else if ($(".page-header").length > 0) {
            $(".page-header").attr('role', 'heading');
            $(".page-header").attr('aria-level', '1');
            self.forceFocus($(".page-header").first());
        } else if ($("a#btnStart").length > 0) {
            self.forceFocus($("a#btnStart").first());
        }
    };

    // Force focus on an element.
    self.forceFocus = function ($element) {
        // Temporarily add a tab index so we can give it focus... Remove it after because the tabindex
        // breaks certain screen reader and browser combinations like IE with JAWS, where you can't get
        // to the content from the item with the tab index.
        if (self.pendingFocus) {
            return;
        }
        var addedIndex = false;
        if (!$element.is('[tabindex]')) {
            addedIndex = true;
            $element.attr("tabindex", "0");
        }

        self.pendingFocus = true;
        window.setTimeout(function () {
            $element.focus();
            window.setTimeout(function () {
                self.pendingFocus = false;
                self.debug("Reading text: " + $element.text());
            }, 0);
        }, FOCUS_DELAY);
    };

    self.refocus = function () {
        window.setTimeout(function () {
            $(":focus").focus();
        }, 100); // after a brief delay, put the focus back on the tiem
    }
}

/**
 * FilterCriteria
 * @constructor
 */
function FilterCriteria() {
    var self = this;
    self.itemFilter = null;
    self.hideUpsellMenus = false;
    self.hideAlcoholMenus = false;
    self.orderTypes = null;
    self.tenderFilter = null;//if set, only tenders in this list are shown during selectpayment
    self.itemIncludePriceLevel = "";//for ux; will only show items that have this price level and will use this price level
    self.allowedLoyaltyIDs = [];  // list of allowed loyalty tender IDs
    self.notAllowedLoyaltyIDs = [];  // list of NOT allowed loyalty tender IDs
    self.allowedTenders = null; //just like the Flash, we keep a list of allowed tenders for tender filtering
    self.setPriorToOrdering = false;

    // remove all criteria
    self.clear = function () {
        self.itemFilter = null;
        self.tenderFilter = null;
        self.hideUpsellMenus = false;
        self.hideAlcoholMenus = false;
        self.orderTypes = null;
        self.itemIncludePriceLevel = "";
        self.setPriorToOrdering = false;
        self.allowedLoyaltyIDs = [];
        self.notAllowedLoyaltyIDs = [];
    };

    self.applyItemFilter = function (filter) {

        //if a filter was already set prior to ordering then do not apply new filters. can't have both. 
        if (self.setPriorToOrdering) {
            _nex.log.logger.publish(true, "FilterCriteria - item filter requested, but a filter was site prior to order and that overrides and menu level filters");
            return;
        }

        self.clear();
        self.itemFilter = $.extend(true, {}, filter.ITEMFILTER); // create a copy of the filter

        // convert data to arrays
        if (self.itemFilter.INCLUDEATTRIBUTES && self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE) {
            self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE = objectToArray(self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE);
        }
        else {
            self.itemFilter.INCLUDEATTRIBUTES = null;
        }

        if (self.itemFilter.EXCLUDEATTRIBUTES && self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE) {
            self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE = objectToArray(self.itemFilter.EXCLUDEATTRIBUTES);
        }
        else {
            self.itemFilter.EXCLUDEATTRIBUTES = null;
        }

        if (self.itemFilter.INCLUDETEXTS && self.itemFilter.INCLUDETEXTS.TEXT) {
            self.itemFilter.INCLUDETEXTS.TEXT = objectToArray(self.itemFilter.TEXT);
        }
        else {
            self.itemFilter.INCLUDETEXTS = null;
        }


        if (self.itemFilter.hasOwnProperty('pricelevel')) {
            self.itemIncludePriceLevel = self.itemFilter.pricelevel;
        } else {
            self.itemIncludePriceLevel = "";
        }

        if (filter.TENDERFILTER) {
            self.tenderFilter = filter.TENDERFILTER; // create a copy of the tender filter
        }
        else {
            self.tenderFilter = {};
        }

        // This code was added to fix a bug with UX.
        // In order to not break mobile, there is a condition around it.
        if (_nex.context === "UX"){
            if (self.tenderFilter) {
                var includeList = objectToArray(self.tenderFilter.INCLUDE);
                console.log(includeList);

                // if tender filtering exists on the current menu, clear the allowed tenders set by prior menus
                if (includeList.length > 0) {
                    self.allowedTenders = {};
                }

                for (var index = 0; index < includeList.length; index++) {
                    var include = includeList[index];
                    if (include.name) {

                        if (include.name === "loyalty" && (include.loyaltyids || include.notloyaltyids)) {

                            if (include.loyaltyids) {
                                var idString = include.loyaltyids.split(',').map(function (item) {
                                    return item.trim();
                                });

                                for (i = 0; i < idString.length; i++) {
                                    self.allowedLoyaltyIDs[i] = idString[i];
                                }
                            }

                            if (include.notloyaltyids) {
                                var notIdString = include.notloyaltyids.split(',').map(function (item) {
                                    return item.trim();
                                });

                                for (i = 0; i < notIdString.length; i++) {
                                    self.notAllowedLoyaltyIDs[i] = notIdString[i];
                                }
                            }
                        }

                        self.addAllowedTender(include.name);
                    }
                }
            }
        }

        if (filter.MENUFILTER) {
            self.hideUpsellMenus = (filter.MENUFILTER.hideupsell && filter.MENUFILTER.hideupsell.toLowerCase() === "true");
            self.hideAlcoholMenus = (filter.MENUFILTER.hidealcohol && filter.MENUFILTER.hidealcohol.toLowerCase() === "true");
            self.orderTypes = filter.MENUFILTER.ordertypes;
        }
    };

    self._convertToArray = function (val) {
        if (!Array.isArray(val)) {
            val = val.hasOwnProperty("value") ? new Array(val) : [];
        }

        return val;
    };
    // Adds an allowed tender to the list.
    self.addAllowedTender = function (tenderName) {
        console.log("FilterCriteria.AddAllowedTender - tender: " + tenderName); // log just like the Flash does
        if (!self.allowedTenders) {
            self.allowedTenders = {};
        }
        self.allowedTenders[tenderName] = tenderName;
    };

    // Clears out the list of allowed tenders.
    self.clearAllowedTenders = function () {
        self.allowedTenders = null;
    };

    // Returns true if the passed in tender name is allowed per the filtering. Modeled after the Flash.
    self.doesTenderPassFilter = function (tenderName) {
        var pass = false;

        if (_nex.context === "UX") {
            // ux we use the allowedTenders object like the Flash
            if (!self.allowedTenders) {
                pass = true;
            }
            else if (self.allowedTenders[tenderName]) {
                pass = true;
            }
        } else {
            // mobile code was here before and has not been tested being converted to the UX style
            if ((self.tenderFilter !== null) && (self.tenderFilter.length > 0)) {
                for (var i = 0; i < self.tenderFilter.length && !pass; i++) {
                    if (self.tenderFilter[i].name === tenderName) {
                        pass = true;
                    }
                }
            } else {
                pass = true;
            }
        }

        console.log("FilterCriteria.DoesTenderPassFilter - tender: " + tenderName + "; pass: " + pass);

        return pass;
    };

    // returns true if the item passes the existing item filters...
    /*
        {
            "type": "filter",
            "ITEMFILTER": {
                "INCLUDEATTRIBUTES": [],
                "EXCLUDEATTRIBUTES": [],
                "INCLUDETEXTS": []
            },
            "MENUFILTER": {
                "hideupsell": "false",
                "hidealcohol": "true",
                "ordertypes": []
            },
            "TENDERFILTER": []
        }
     */
    self.doesItemPassFilter = function (item) {
        var pass = true;
        var i = 0;
        var attr = null;

        try {
            if (self.itemFilter !== null) {
                if (self.itemFilter.EXCLUDEATTRIBUTES && self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE) {
                    //if the item has excluded attributes....
                    for (i = 0; i < self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE.length && pass; i++) {
                        attr = _nex.assets.theme.findItemAttribute(item, self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE[i].name);
                        if (attr !== null &&
                            (self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE[i].value === "" ||
                            self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE[i].value === " " ||
                            attr.value === self.itemFilter.EXCLUDEATTRIBUTES.ATTRIBUTE[i].value)) {
                            pass = false; //if any attribute is found then FAIL! since it is on the exclude list
                        }
                    }
                }

                if (pass) {
                    var hasAllAttributes = true;

                    //if the item doesn't have all include attributes....
                    if (self.itemFilter.INCLUDEATTRIBUTES && self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE) {
                        for (i = 0; i < self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE.length && pass; i++) {
                            attr = _nex.assets.theme.findItemAttribute(item, self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE[i].name);

                            if (attr && attr !== null) {
                                //attribute found! if it doesn't match on value them FAIL it
                                if (attr.value !== self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE[i].value) {
                                    pass = false;
                                }
                                else {
                                    pass = true;
                                    if (self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE[i].maxitemqty && self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE[i].maxitemqty.length > 0) {
                                        item.filteredMaxQty = self.itemFilter.INCLUDEATTRIBUTES.ATTRIBUTE[i].maxitemqty;
                                    }
                                }
                            }
                            else {
                                //does not have attribute, fail by default unless attrbuteonly is true
                                if (self.itemFilter.attributeonly && self.itemFilter.attributeonly === "true") {
                                    pass = true;
                                }
                                else {
                                    pass = false;
                                }
                            }
                        }
                    }
                }

                if (pass) {
                    ////fail if the item text doesn't match all filtered item text values (based on text type)
                    if (self.itemFilter.INCLUDETEXTS && self.itemFilter.INCLUDETEXTS.TEXT) {
                        for (i = 0; i < self.itemFilter.INCLUDETEXTS.TEXT.length && pass; i++) {
                            var realText = _nex.assets.theme.itemTextByType(item, self.itemFilter.INCLUDETEXTS.TEXT[i].textType);
                            if (realText.indexOf(self.itemFilter.INCLUDETEXTS.TEXT[i].value) < 0) {
                                pass = false;
                            }
                        }
                    }
                }

                // Price level filtering is only for UX and not NEXTEP Mobile
                if (_nex.context === "UX") {
                    if (pass) {
                        if (self.itemIncludePriceLevel !== null && self.itemIncludePriceLevel.length > 0) {
                            ////fail if the item text doesn't match all filtered item text values (based on text type)
                            priceLevelObj = _nex.assets.theme.findPriceLevel(item, self.itemIncludePriceLevel);
                            if (priceLevelObj === null) {
                                pass = false;
                            }
                            else {
                                pass = true;
                            }
                        }
                    }
                }
            }

            if (pass && self.hideUpsellMenus) {
                //Remove upsell if hideUpsell is true
                if (item.DETAIL && item.DETAIL.upsellflag && item.DETAIL.upsellflag === 'true') {
                    pass = false;
                }
            }

            if (pass && self.hideAlcoholMenus) {
                //Remove alcohol if hideAlcohol is true
                if (item.DETAIL && item.DETAIL.alcoholflag && item.DETAIL.alcoholflag === 'true') {
                    pass = false;
                }
            }

        } catch (e) {
            _nex.log.logger.publishError(e);
        }
        
        return pass;
    };
}
/* 
*   global-common.js - helper methods
*/

// Add a 'trim' method to the string object.
if (!String.prototype.trim) {
    String.prototype.trim = function () {
        return this.replace(/^\s+|\s+$/g, '');
    };
} 
 
// Add an 'endsWith' method to the string object.
if (!String.prototype.endsWith) {
    String.prototype.endsWith = function (searchString, position) {
        var subjectString = this.toString(); 
        if (typeof position !== 'number' || !isFinite(position) || Math.floor(position) !== position || position > subjectString.length) {
            position = subjectString.length;
        }
        position -= searchString.length;
        var lastIndex = subjectString.indexOf(searchString, position);
        return lastIndex !== -1 && lastIndex === position;
    };
}

// Add an 'startsWith' method to the string object.
if (!String.prototype.startsWith) {
    String.prototype.startsWith = function (search, pos) {
        return this.substr(!pos || pos < 0 ? 0 : +pos, search.length) === search;
    };
}

if (!String.prototype.includes) {
    String.prototype.includes = function (search, start) {
        if (search instanceof RegExp) {
            throw TypeError('first argument must not be a RegExp');
        }
        if (start === undefined) { start = 0; }
        return this.indexOf(search, start) !== -1;
    };
}

if (!Array.prototype.includes) {
    Object.defineProperty(Array.prototype, 'includes', {
        value: function (searchElement, fromIndex) {

            if (this == null) {
                throw new TypeError('"this" is null or not defined');
            }

            // 1. Let O be ? ToObject(this value).
            var o = Object(this);

            // 2. Let len be ? ToLength(? Get(O, "length")).
            var len = o.length >>> 0;

            // 3. If len is 0, return false.
            if (len === 0) {
                return false;
            }

            // 4. Let n be ? ToInteger(fromIndex).
            //    (If fromIndex is undefined, this step produces the value 0.)
            var n = fromIndex | 0;

            // 5. If n ≥ 0, then
            //  a. Let k be n.
            // 6. Else n < 0,
            //  a. Let k be len + n.
            //  b. If k < 0, let k be 0.
            var k = Math.max(n >= 0 ? n : len - Math.abs(n), 0);

            function sameValueZero(x, y) {
                return x === y || (typeof x === 'number' && typeof y === 'number' && isNaN(x) && isNaN(y));
            }

            // 7. Repeat, while k < len
            while (k < len) {
                // a. Let elementK be the result of ? Get(O, ! ToString(k)).
                // b. If SameValueZero(searchElement, elementK) is true, return true.
                if (sameValueZero(o[k], searchElement)) {
                    return true;
                }
                // c. Increase k by 1.
                k++;
            }

            // 8. Return false
            return false;
        }
    });
}

// Fix browsers that do not have a console object or are missing common console methods.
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

// Correct math errors in IEEE-754 arithmetic.
function correctMathError(num) {
    num = Math.round(num * 100.0);
    return num / 100.0;
}

// Common regular expressions.
var digitsOnly = /[1234567890]/g;
var everythingExceptDigits = /[^0-9]/g;
var digitsAndDashOnly = /[1234567890-]/g;
var floatOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var alphaNumOnly = /[A-Za-z1234567890\s]/g;

// Helper method to restrict characters entered into an input.
function restrictCharacters(myfield, e, restrictionType) {
    if (!e) e = window.event;
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    // if they pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }
    // ignore if they are press other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code !== 9 && code !== 8 && code !== 46 && code !== 36 && code !== 37 && code !== 38 && (code !== 39 || (code === 39 && character === "'")) && code !== 40) {
        if (character.match(restrictionType)) {
            return true;
        } else {
            return false;
        }
    } else {
        //console.log(code);
        return true;
    }
}

function restrictCharsForCreditForm(myfield, e, comparer) {
    if (!e) e = window.event;
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    // if they pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }
    // ignore if they are press other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code !== 9 && code !== 8 && (code !== 39 || (code === 39 && character === "'"))) {
        if (character.match(comparer)) {
            return true;
        } else {
            return false;
        }
    } else {
        //console.log(code);
        return true;
    }
}

// Escape character that must be encoded to HTML.
function htmlEscape(str) {
    return String(str)
            .replace(/&/g, '&amp;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;');
}

// Unescape characters from HTML.
function htmlUnescape(value) {
    return String(value)
        .replace(/&quot;/g, '"')
        .replace(/&#39;/g, "'")
        .replace(/&lt;/g, '<')
        .replace(/&gt;/g, '>')
        .replace(/&amp;/g, '&');
}

// Currency formatting.
currency = {
    moneySymbol: "$",
    thousandSeparator: ",",
    centsSeparator: ".",
    // Formats strings or numbers as dollars.
    formatAsDollars: function (amount, showMoneySymbol, removeSpace) {
        if (typeof amount === "string") {
            amount = amount.replace("$", ""); // strip out the dollar sign
            amount = amount.replace(/,/g, ""); // strip out all commas
            amount = parseFloat(amount);
        }

        // Make sure we're given a real number to work with:  
        if (isNaN(amount)) {
            return "";
        }

        if (showMoneySymbol === null) {
            showMoneySymbol = false;
        }

        amount = amount * 100;
        amount = Math.round(amount);

        //
        // Handle less-than-a-dollar single-digit and double-digit cases:   
        var money = String(Math.floor(amount));
        if (money.length === 1) {
            money = ("0" + this.centsSeparator + "0" + money);
        } else if (money.length === 2) {
            money = ("0" + this.centsSeparator + money);
        } else {
            //
            // First grab the last two characters as cents, and remove them
            // from the amount string:
            var cents = money.slice(-2);
            money = money.substring(0, money.length - 2);
            //
            // Now stuff the last three digits at a time into an array, removing
            // them from the string. (We have to work backwards to figure where
            // commas should go.)
            var dollars = [];
            do {
                dollars.push(money.slice(-3));
                money = money.substring(0, money.length - 3);
            } while (money.length > 3);
            //
            // If there are 1 or 2 numbers remaining, they'll need to be at
            // the front of the number, with their own comma. (We need to test
            // to make sure we don't end up with $,123.00 or such.)   
            if (money.length) {
                dollars.push(money);
            }
            //
            // Now reverse the array, so the last elements appear first:   
            dollars.reverse();

            // format the dollars amount
            money = "";
            for (var i = 0; i < dollars.length; i++) {
                money += dollars[i];
                money += (i !== (dollars.length - 1)) ? this.thousandSeparator : "";
            }

            money = (money + this.centsSeparator + cents);
        }

        if (showMoneySymbol) {
            if (removeSpace) {
                money = this.moneySymbol + "" + money;
            }
            else {
                money = this.moneySymbol + " " + money;
            }
        }

        return money;
    },

    // Formats a total plus tip as dollars.
    formatTotalPlusTip: function (total, tip, showMoneySymbol) {
        if (typeof total === "string") {
            total = total.replace("$", "");
            total = total.replace(/,/g, ""); // strip out all commas
            total = parseFloat(total);
            if (isNaN(total)) {
                total = 0.00;
            }
        } else {
            total = 0.00;
        }
        if (typeof tip === "string") {
            tip = tip.replace("$", "");
            tip = tip.replace(/,/g, ""); // strip out all commas
            tip = parseFloat(tip);
            if (isNaN(tip)) {
                tip = 0.00;
            }
        } else {
            tip = 0.00;
        }
        var grandTotal = total + tip;
        return currency.formatAsDollars(grandTotal, showMoneySymbol);
    }
};

// Date formatting functions.
dateFormatting = {
    days: ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
    months: ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"],
    dayOfWeek: function (day) {
        return this.days[day];
    },
    month: function (m) {
        return this.months[m];
    },
    formatDateString: function (dateString, format) {
        var date = new Date(dateString);
        return this.formatDate(date, format);
    },
    formatDate: function (date, format) {
        // "{M}/{d} {h}:{mm}{tt}" -> "4/9 8:30am"
        format = format.replace("{MMMM}", (this.month(date.getMonth())));
        format = format.replace("{MMM}", (this.month(date.getMonth())).substring(0, 3));
        format = format.replace("{MM}", (date.getMonth() + 1) < 10 ? '0' + (date.getMonth() + 1) : (date.getMonth() + 1));
        format = format.replace("{M}", (date.getMonth() + 1));
        format = format.replace("{yyyy}", date.getFullYear());
        format = format.replace("{yyy}", date.getFullYear());
        format = format.replace("{y}", date.getFullYear().toString().substr(-2));
        format = format.replace("{dddd}", this.dayOfWeek(date.getDay()));
        format = format.replace("{ddd}", this.dayOfWeek(date.getDay()).substring(0, 3));
        format = format.replace("{dd}", date.getDate() < 10 ? '0' + date.getDate() : date.getDate());
        format = format.replace("{d}", date.getDate());

        var seconds = date.getSeconds();
        var secondsWithLeadingZero = seconds < 10 ? '0' + seconds : seconds;
        var minutes = date.getMinutes();
        var minutesWithLeadingZero = minutes < 10 ? '0' + minutes : minutes;

        var hours = date.getHours();
        var hoursWithLeadingZero = hours < 10 ? '0' + hours : hours;
        var ampm = hours >= 12 ? 'pm' : 'am';
        var hours12 = hours % 12
        hours12 = hours12 ? hours12 : 12; // the hour '0' should be '12'
        var hours12WithLeadingZero = hours12 < 10 ? '0' + hours12 : hours12;

        format = format.replace("{ss}", secondsWithLeadingZero);
        format = format.replace("{s}", seconds);
        format = format.replace("{mm}", minutesWithLeadingZero);
        format = format.replace("{m}", minutes);
        format = format.replace("{HH}", hoursWithLeadingZero);
        format = format.replace("{H}", hours);
        format = format.replace("{hh}", hours12WithLeadingZero);
        format = format.replace("{h}", hours12);
        format = format.replace("{tt}", ampm);
        format = format.replace("{t}", ampm.substring(0, 1));

        return format;
    }
};

// Itemformatting functions for ordering.
itemFormatting = {
    buttonText: function (text) {
        if (text !== undefined) {
            text = text.replace(/~/g, "<br/>");
            text = text.replace(/&#160;/gi, " ");
            text = text.trim();
        }
        return text;
    },
    buttonImage: function (image) {
        return image.replace(".swf", ".png").replace("&amp;", "&");
    },
    menuImage: function (image) { // for menu images, do the same as button image for now...
        return image.replace(".swf", ".png").replace("&amp;", "&");
    },
    getPrice: function (item) {
        var amount = Number(item.amountdue);
        if (item.ITEM !== undefined) {
            for (var i = 0; (i < item.ITEM.length) ; i++) {
                amount += Number(item.ITEM[i].amountdue);
            }
        }

        return correctMathError(amount);
    },
    buildItemReceiptText: function (item) {
        var isComboRollup = false;
        var isComboItem = false;
        var receiptText = "";
        if (_nex.assets.theme.system.RECEIPT && _nex.assets.theme.system.RECEIPT.comborollup) {
            isComboRollup = (_nex.assets.theme.system.RECEIPT.comborollup.toLowerCase() === "true");
        }
        if (item.iscomboitem) {
            isComboItem = (item.iscomboitem === "1") ? true : false;
        }
        // if we have comborollup && item is a combo item then we can display the comboname as the title of the item
        if (isComboRollup && isComboItem) {
            receiptText = (item.comboreceipttext) ? item.comboreceipttext : "Combo Item";
            return itemFormatting.buttonText(receiptText);
        }
        else {
            receiptText = (item.receipttext) ? item.receipttext : "";
            var tempItem = _nex.assets.theme.itemByPosid(item.posid);
            item.receipttext = (tempItem !== null) ? _nex.assets.theme.itemTextByType(tempItem, "RECEIPTTEXT") : receiptText;
            return itemFormatting.buttonText(item.receipttext);
        }
    },
    buildModReceiptText: function (item) {
        var receiptText = "";
        var includeQuantity = false;
        var includePriceLevel = false;
        var isComboRollup = false;
        var isComboItem = false;
        if (_nex.assets.theme.system.RECEIPT && _nex.assets.theme.system.RECEIPT.comborollup) {
            isComboRollup = (_nex.assets.theme.system.RECEIPT.comborollup.toLowerCase() === "true");
        }
        if (item.iscomboitem) {
            isComboItem = (item.iscomboitem === "1") ? true : false;
        }
        if (_nex.assets.theme.system.RECEIPT && _nex.assets.theme.system.RECEIPT.printmodquantity) {
            includeQuantity = (_nex.assets.theme.system.RECEIPT.printmodquantity.toLowerCase() === "true");
        }
        if (_nex.assets.theme.system.RECEIPT && _nex.assets.theme.system.RECEIPT.printmodpricelevel) {
            includePriceLevel = (_nex.assets.theme.system.RECEIPT.printmodpricelevel.toLowerCase() === "true");
        }

        if (item.ITEM !== undefined) {
            // if we have comborollup && item is a combo item then we can display the comboname as the title of the item
            if (isComboRollup && isComboItem) {
                var orderingId = "";
                var linkId = "";
                
                orderingId = item.orderingid;
                var textval = (item.receipttext) ? item.receipttext : "";
                var tempItem = _nex.assets.theme.itemByPosid(item.posid);
                // grab the initial item's receipt text before looping through the sub-items
                if (tempItem !== null) {
                    var itemPrice = correctMathError(Number(tempItem.price));
                    receiptText += _nex.assets.theme.itemTextByType(tempItem, "RECEIPTTEXT")
                                + "<span>1 @ "
                                + currency.formatAsDollars(itemPrice, true)
                                + "</span><span>"
                                + currency.formatAsDollars(item.price, true)
                                + "</span>"
                                + " <br/>";
                }
                else {
                    receiptText += textval + " <br/>";
                }

                for(var i = 0; i < item.ITEM.length; i++) {
                    // if the ITEM[i] has a link id then we know it's linked to another item and is part of the combo
                    if(item.ITEM[i].linkid) {
                        linkId = item.ITEM[i].linkid;
                        // if the link id is the same as the first item's ordering id then they are both linked and in the same combo within the order
                        if (linkId === orderingId) {
                            textval = (item.ITEM[i].receipttext) ? item.ITEM[i].receipttext : "";
                            tempItem = _nex.assets.theme.itemByPosid(item.ITEM[i].posid);
                            if (tempItem !== null) {
                                var itemPrice = correctMathError(Number(tempItem.price));
                                receiptText += _nex.assets.theme.itemTextByType(tempItem, "RECEIPTTEXT")
                                            + "<span>1 @ "
                                            + currency.formatAsDollars(itemPrice, true)
                                            + "</span><span>"
                                            + currency.formatAsDollars(item.ITEM[i].price, true)
                                            + "</span>"
                                            + " <br/>";
                            }
                            else {
                                receiptText += textval + " <br/>";
                            }
                        }
                    }
                }
            }
            else {
                var lastModIsItem = false;
                for (var i = 0; i < item.ITEM.length; i++) {
                    var mod = item.ITEM[i];
                    if (i > 0) {
                        if (lastModIsItem) {
                            receiptText += "<br/>";
                        }
                        else {
                            receiptText += ", ";
                        }
                    }

                    //if the item has a weight then don't lose the weight from receipt text
                    var weightString = "";
                    if (mod.hasOwnProperty("weight") && mod.weight.length > 0) {
                        weightString = mod.weight;
                    }

                    // set the receipt text, check if itemByPosId returns null
                    var tempReceiptText = (mod.receipttext) ? mod.receipttext : "";
                    var tempModItem = _nex.assets.theme.itemByPosid(mod.posid);
                    mod.receipttext = (tempModItem !== null) ? _nex.assets.theme.itemTextByType(tempModItem, "RECEIPTTEXT") : tempReceiptText;

                    if ((includeQuantity) &&
                        mod.hasOwnProperty('modquantity')) {
                        mod.receipttext = mod.modquantity.toString() + " " + mod.receipttext;
                    }

                    if (weightString.length > 0 && mod.receipttext.indexOf("{0}") > -1) {
                        //has a weight and a place holder to put it. do a string replace to do this.
                        mod.receipttext = mod.receipttext.replace("{0}", weightString);
                    }

                    if (includePriceLevel) {
                        var priceLevelText = _nex.assets.theme.itemPriceLevelText(mod);
                        if (priceLevelText !== "") {
                            receiptText += _nex.assets.theme.itemPriceLevelText(mod) + "-";
                        }
                    }

                    receiptText += mod.receipttext;

                    lastModIsItem = (mod.hasOwnProperty("itemtype") && (mod.itemtype.toLowerCase() == "item"));
                }
            }
        }
        return receiptText.trim();
    },
    buildSingleModReceiptText: function (mod) {
        var receiptText = "";

        var includeQuantity = (_nex.assets.theme.system.RECEIPT.printmodquantity !== undefined) ? (_nex.assets.theme.system.RECEIPT.printmodquantity.toLowerCase() === "true") : false;
        var includePriceLevel = (_nex.assets.theme.system.RECEIPT.printmodpricelevel !== undefined) ? (_nex.assets.theme.system.RECEIPT.printmodpricelevel.toLowerCase() === "true") : false;

        if (mod !== undefined) {

            if ((includeQuantity) &&
                mod.hasOwnProperty('modquantity')) {
                receiptText += mod.modquantity.toString() + " ";
            }

            // set the receipt text, check if itemByPosId returns null
            var tempReceiptText = (mod.receipttext) ? mod.receipttext : "";
            var tempModItem = _nex.assets.theme.itemByPosid(mod.posid);
            mod.receipttext = (tempModItem !== null) ? _nex.assets.theme.itemTextByType(tempModItem, "RECEIPTTEXT") : tempReceiptText;

            if (includePriceLevel) {
                var priceLevelText = _nex.assets.theme.itemPriceLevelText(mod);
                if (priceLevelText !== "") {
                    receiptText += _nex.assets.theme.itemPriceLevelText(mod) + "-";
                }
            }

            receiptText += mod.receipttext;
        }
        return receiptText.trim();
    }
};


phoneFormatting = {


    formatPhone : function(phoneNumber){
        var newPhone = "";
        try {

            if (phoneNumber.length >= 3)
            {
                newPhone = "(";
            }
            
			
            for(var i = 0; i < 10; i ++)
            {
                if(i == 2)
                {
                    if (i <= phoneNumber.length - 1)
                    {
                        newPhone += phoneNumber.substr(i, 1);
                    }
                    else
                    {
                        newPhone = newPhone + " ";
                    }
					
                    if (phoneNumber.length >= 3)
                    {
                        newPhone = newPhone + ")";
                    }
                }
                else if(i == 5)
                {
											
                    if (i <= phoneNumber.length - 1)
                    {
                        newPhone = newPhone + phoneNumber.substr(i, 1);
                    }
                    else
                    {
                        newPhone = newPhone + " ";
                    }
					
                    if (phoneNumber.length >= 5)
                    {
                        newPhone = newPhone + "-";
                    }
                }
                else
                {
                    if (i > phoneNumber.length - 1)
                    {
                        newPhone = newPhone + " ";
                    }
                    else
                    {
                        newPhone = newPhone + phoneNumber.substr(i, 1);
                    }
                }
            }
			
            return newPhone;
    
        } catch (e) {
    
        }

        return newPhone;
    }
}

var lastReset = new Date().getTime();
// If a user does some activity, restart the timer, and hide the need more time popup.
// Making this function global is necessary to keep one and only one instance of it.
function resetFunction() {
    var logPrefix = "Global.js.resetFunction: ";

    closeReceiptPopover();

    var currentTime = new Date().getTime();
    if ((currentTime - lastReset) < 1000) {
        console.debug(logPrefix + "skipped");
        return;
    } 

    lastReset = currentTime;

    if (_nex.context !=="UX" || (_nex.assets.phaseManager.currentPhase !== _nex.assets.phaseManager.phaseType.SPLASH)) {
        _nex.utility.orderTimer.restart();
    }
    $('#popup-message').modal('hide');
    $('#popup-error').modal('hide');
    if (_nex.context === "UX" && _nex.ordering) {
        _nex.ordering.resetNudge();
    }
}

function closeReceiptPopover() {
    if ($("#receipt").next('div.popover:visible').length) {
        var par = $(event.target).parent();
        var rec = false;
        if (par.attr('id')) {
            rec = (par.attr('id').indexOf("receipt") > -1);
        }
        else if (par.attr('class')) {
            rec = (par.attr('class').indexOf("receipt") > -1);
        }

        if (!rec) {
            $("#receipt").popover("destroy");
            self.pulldownVisible = false;
            _nex.log.logger.publish(true, "Close Receipt Popover.");
        }
    }
}

// Used for both UX and NEXTEP Mobile to ask the user if they need more time.
// Pass true for forceNew to force a new order timer to be created, and dispose of the old one.
function refreshOrderTimer(forceNew) {
    if (_nex.utility.orderTimer && !forceNew) {
        // If the orderTimer is already initialized, simply restart it.
        _nex.utility.orderTimer.restart();
    } else {
        // If the order timer is not initialized, initialize it. 
        var cancelFunction = null;
        if (_nex.context === "UX") {
            cancelFunction = function () { _nex.manager.cancelCurrentPhase() };
        } else {
            cancelFunction = function () {
                _iorderfast.nav.loadContent('splash');
            };
        }
        if (_nex.utility.orderTimer) {
            _nex.utility.orderTimer.stop();
        }

        _nex.utility.orderTimer = new OrderTimer(cancelFunction);
        _nex.utility.orderTimer.restart();

        // If a user does some activity, restart the timer.
        var eventList = "scroll click swipe taphold tap";

        // For online ordering, we need to also reset for keypresses.
        // We don't want to do this on UX kiosk because then for every keypress/scanned item it will try and restart the order timer,
        // causing a lot of lag on the kiosk, and even a white screen possibly.
        if (_nex.context !== "UX") {
            eventList += " keypress keydown";
        }

        $(document).off(eventList, resetFunction);
        $(document).on(eventList, resetFunction);
    }
}

// Helper to convert a JavaScript object to an array of objects.
function objectToArray(obj) {
    // This function is useful for a scenario we run into a lot.
    // Sometimes when we get JSON back that was converted from XML, the XML to JSON conversion could bring back a single object or an array of objects.
    // If there was only one XML element, it brings back an object; if there is more than one, it brings back an array.
    // If it is a  object, this will convert it to an array, so we can work with what is returned the same either way.
    // There is a property called 'childarray' that can be used sometimes and put in the XML to guarentee an array comes back as well.
    if (Array.isArray(obj)) {
        return obj;
    }
    var result = [];
    if (typeof obj === "object") {
        result.push(obj);
    }
    return result;
}

// Helper function to get whether or not current screen configuration is in portrait or landscape mode
function GetScreenSize() {
    var result = "";

    //get height and width of browser viewport
    var windowHeight = $(window).height();
    var windowWidth = $(window).width();

    if (windowHeight > windowWidth) {
        result = "portrait";
    } else {
        result = "landscape";
    }

    return result;
}
/**
 * Prepends labels on inputs that don't already have them for screen readers.
 * @constructor
 */
function LabelManager() {
    var self = this;

    // Help debug what is going on.
    var debugEnabled = true;
    self.debug = function () {
        if (debugEnabled) {
            console.debug("LabelManager", arguments);
        }
    }

    /**
     * Add missing labels to a page for inputs without labels.
     * @memberof LabelManager
     */
    self.addMissingLabels = function () {   
        $('input[type="text"], textarea, select').each(function (index, item) {
            self.debug("Checking index " + index + " of inputs.");
            var $item = $(item);
            self.addMissingIdToInput($item);
            self.addMissingLabelToInput($item);
        });
    };

    /**
     * Add a missing id to an input if it has a name but not an id.
     * @memberof LabelManager
     */
    self.addMissingIdToInput = function ($item) {
        var itemId = $item.attr("id");
        var itemName = $item.attr("name");
        if (itemName && (!itemId)) {
            self.debug("Giving id of " + itemName);
            $item.attr("id", itemName);
        }
    };

    /**
     * Add a missing label in front of an element if there isn't one already.
     * @memberof LabelManager
     */
    self.addMissingLabelToInput = function ($item) {
        var id = $item.attr("id");
        if (!self.hasLabel(id)) {
            self.prependLabel(id, id);
        } else {
            self.debug("Input with id of " + id + " already has a label.");
        }
    };

    /**
     * Detect if an input already has a label or not.
     * @memberof LabelManager
     */
    self.hasLabel = function (inputId) {
        var result = false;
        var $input = $("#" + inputId);
        if ($input.length > 0) {
            var labelSelector = 'label[for="' + inputId + '"]';
            self.debug("Checking if anything has label with criteria " + labelSelector);
            var $label = $(labelSelector);
            if ($label.length > 0) {
                result = true;
            }
        }
        return result;
    };

    /**
     * Add a label in front of an element.
     * @memberof LabelManager
     */
    self.prependLabel = function (inputId, labelText) {
        var $input = $("#" + inputId);
        if ($input.length > 0) {
            // make the label invisible by setting its width and height to 0px.
            self.debug("Adding label to id " + inputId);
            var labelText = '<label class="specialHidden" for="' + inputId + '">' + labelText + '</label>';
            $input.before(labelText);
        }
    };
}
// Let the user switch languages in the middle of ordering.
function LanguageSwitcher(theme, buttonId, phaseManager) {
    var self = this;

    // Constants.
    var BUTTON_ID = buttonId;
    var BUTTON_SELECTOR = "#" + BUTTON_ID;

    // Store a reference to the phase manager for later.
    // This way we could do different things in different phases once you change your language.
    var _phaseManager = phaseManager;

    // Debugging.
    self.debugEnabled = true;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug("LanguageSwitcher", arguments);
        }
    };

    // Store a reference to the theme for later.
    self.theme = theme;


    // Return a list of languages to choose from.
    self.getList = function () {
        var result = [];
        if (_nex.assets.theme.otherLanguages) {
            $.each(_nex.assets.theme.otherLanguages, function (key, value) {
                result.push(key);
            });
        }
        return result;
    };

    // Switch to a different language.
    self.switchLanguage = function (language) {
        self.debug("Switching language to " + language);
        _nex.assets.theme.languageSelected = language;
        $("body").attr("data-language", language);
        $(BUTTON_SELECTOR).attr("data-language", language);
        refreshOrderTimer(true);
        self.recreatePopupManager(); 
    };

    // Reset to English.
    self.reset = function () {
        if (_nex.context === "UX") {
            _nex.assets.theme.languageSelected = 'english';
            self.recreatePopupManager();
        }
        $("body").attr("data-language", "english");
        $(BUTTON_SELECTOR).attr("data-language", "english");
    };

    // Recreate the popup manager.
    self.recreatePopupManager = function (callback) {
        var params = {
            popups: _nex.assets.theme.currentTheme().POPUPS,
            theme: _nex.assets.theme
        };
        _nex.assets.popupManager = new PopupManager(params, function () {
            if (callback) {
                callback();
            }
        });
    };


    // Hide the button.
    self.hideButton = function () {
        $(BUTTON_SELECTOR).hide();
    };

    // Show the button.
    self.showButton = function () {
        if (self.getList().length < 1) {
            console.log("Not showing the language switcher because there is only one language enabled.");
            return;  // if there is only 1 language, it doesn't make sense to show the language switcher
        }
        if ($(BUTTON_SELECTOR).length <= 0) {
            console.log("Not showing the language switcher because the button is not in the HTML.");
            return; // If the button for select languages hasn't been put in the HTML, return.
        }
        if (self.getList().length > 1) {
            self.bindOptions();
            $(BUTTON_SELECTOR).popover({
                html: true,
                content: function () {
                    return $("#popover-languages").html();
                },
                trigger: 'focus'
            });
        } else {
            $(BUTTON_SELECTOR).attr("onclick", self._getSelectScript());
        }

        $(BUTTON_SELECTOR).show();
    };

    // Return the appropriate script for the select a language button.
    self._getSelectScript = function () {
        return "_nex.assets.languageSwitcher.selectLanguageButtonClick();";
    };

    // This method is called once the user hits the select language button.
    self.selectLanguageButtonClick = function () {
        _nex.assets.soundManager.playButtonHit();
        self._trackSelectLanguage();
        var languageList = self.getList();
        if (languageList.length <= 1) {
            self.swapLanguage(languageList);
        } else {
            self.showPopover();
        }
    };

    // Called if there are only two languages, we want to just switch without showing a popover of languages to switch from.
    self.swapLanguage = function (languageList) {
        console.log(languageList);
        var currentLanguage = _nex.assets.theme.languageSelected;
        if (currentLanguage === 'english') {
            self.optionSelected(languageList[0]);
        } else {
            self.optionSelected('english');
        }
    };

    // Track button selected
    self._trackSelectLanguage = function () {
        var BUTTON_ID = "";
        var BUTTON_TEXT = "selectlanguage";
        var MENU_ID = "";
        var CONTEXT = "Ordering";
        var BUTTON_TYPE = "control";
        _nex.utility.buttonTracking.track(BUTTON_ID, BUTTON_TEXT, MENU_ID, CONTEXT, BUTTON_TYPE);
    };

    // Track alternate language selected.
    self._trackAlternateLanguage = function (language) {
        var BUTTON_ID = "";
        var BUTTON_TEXT = language;
        var MENU_ID = "";
        var CONTEXT = "Ordering";
        var BUTTON_TYPE = "control";
        _nex.utility.buttonTracking.track(BUTTON_ID, BUTTON_TEXT, MENU_ID, CONTEXT, BUTTON_TYPE);
    };

    // Show a list of options.
    self.bindOptions = function () {
        var options = self.getList();
        $("#language-english").attr("onclick", self._getClickScript("english"));
        for (var index = 0; index < options.length; index++) {
            var $languageEnglish = $("#language-english");
            var $newElement = $languageEnglish.clone();
           
            var option = options[index];
            var defaultText = self.titleCase(option);
            var kioskText = _nex.assets.theme.getTextAttribute("ORDER", option, defaultText);

            $newElement.attr("id", "language-" + option);

            $("#language-" + option).remove();
            $newElement.appendTo("#language-options");
            $("#language-" + option).text(kioskText);
            $("#language-" + option).attr("onclick", self._getClickScript(option));    
        }
    };

    // Utility method to show some default text for the language in proper title case.
    self.titleCase = function (str) {
        str = str.toLowerCase().split(' ');
        for (var i = 0; i < str.length; i++) {
            str[i] = str[i].charAt(0).toUpperCase() + str[i].slice(1); 
        }
        return str.join(' ');
    };

    // Returns the appropriate script when the user clicks on a specific language.
    self._getClickScript = function (option) {
        return "_nex.assets.languageSwitcher.optionSelected('" + option + "');";
    }

    // Present to the user the different language options.
    self.showPopover = function () {
        $(BUTTON_SELECTOR).popover("show");
        self.bindOptions();
    };

    // Hide the popover.
    self.hidePopover = function (callback) {
        $(BUTTON_SELECTOR).popover("hide");
        $(".popover").hide();
        if (callback) {
            callback();
        }
    };

    // Called once a user picks an option on the popup.
    self.optionSelected = function (userChoice) {
        self.debug("enter optionSelected with choice " + userChoice);
        _nex.assets.soundManager.playButtonHit();
        self._trackAlternateLanguage(userChoice);
        self.switchLanguage(userChoice);

        self.hidePopover(function () {
            if (userChoice === "english") {
                self.refresh();
            } else {
                var options = self.getList();
                for (var index = 0; index < options.length; index++) {
                    var option = options[index];
                    if (option === userChoice) {
                        self.refresh();
                        return;
                    }
                }
            }
        });
    };

    // Refresh the screen to reflect the language changed.
    self.refresh = function () {
        if (_phaseManager.currentPhase === _phaseManager.phaseType.ORDERING) {
            _nex.ordering.loadMenu(_nex.ordering.currentMenuId, function () {

                self.debug("Finished refreshing menu.");
            }, true);
        } else {
            if (_phaseManager.currentPhaseObject && _phaseManager.currentPhaseObject.restart) {
                _phaseManager.currentPhaseObject.restart();
            }
        }
    };
}
// Switch _nex.log from null to an object.
_nex.log = {};

// Just like Foundation, have a LogLevel object.
_nex.log.logLevel = {
    none: 0,
    informational: 1,
    debug: 2,
    transaction: 3
};

// The Logger is here to work similar to the Logger in Foundation.
// Originally console.log was overwritten and that is still supported. 
// This logger does not overwrite console.log.
// The dependendies are passed in.
function Logger(sendFunction, WriteToLog) {
    var self = this;
    var PREFIX = "[ux] ";

    // Use the writeToLog command.
    self._writeToLog = new WriteToLog("");

    // Publish a log message.
    self.publish = function (logLevel, message) {
        // Note: console.info is used here instead of console.log because console.log could send a WRITETOLOG as well.
        console.info(message);
        if (_nex.context === 'UX' && !inPreviewer()) {
            self._writeToLog.setLogLevel(logLevel);
            self._writeToLog.setMessage(PREFIX + message);
            sendFunction(self._writeToLog);
        }
    };

    //publish an exception to the client log
    self.publishError = function (e) {
        try{
            var logMsg = "Error: " + e.message + "\r\n\tSTACKTRACE: " + e.stack;
            self.publish(true, logMsg);
        }
        catch(e){}
    }
}

_nex.log.initializeLogger = function () {
    if (_nex.context === "UX") {
        // init the logger for sending log messages just like Foundation.
        // we can't send a message yet until a connection is established..
        _nex.log.logger = new Logger(_nex.communication.send, _nex.commands.WriteToLog);
    } else {
        _nex.log.logger = new Logger(_iorderfast.command.send, _nex.commands.WriteToLog);
    }
}

/**
 * MenuInfo
 * @constructor
 */
function MenuInfo(menuId) {
    var self = this;

    self.menuId = menuId;
    self.skipped = false;
    self.scrollIndex = 0;
    self.posids = [];
    self.bundlePosids = [];
    self.removePosid = function (posid) {
        // remove from the menu stack
        for (var i = 0; i < self.posids.length; i++) {
            if (self.posids[i] === posid) {
                self.posids.splice(i, 1);
                break;
            }
        }
    };
}
// Add mergeSort to the array prototype. Browsers are allowed to implement their own implementations of
// the built in sort algorithm, so one browser may sort ties differently than another. This will always
// leave ties in place, and work the same way across different browsers.
// Adapted from:
// http://stackoverflow.com/questions/1427608/fast-stable-sorting-algorithm-implementation-in-javascript
(function () {

    // define a simple comparison function
    var simpleCompare = function (left, right) {
        if (left < right) {
            return -1;
        }
        if (left == right) {
            return 0;
        } else {
            return 1;
        }
    }; 

    // merge helper function
    var merge = function (left, right, compare) {
        var result = [];

        while (left.length > 0 || right.length > 0) {
            if (left.length > 0 && right.length > 0) {
                if (compare(left[0], right[0]) <= 0) {
                    result.push(left[0]);
                    left = left.slice(1);
                }
                else {
                    result.push(right[0]);
                    right = right.slice(1);
                }
            }
            else if (left.length > 0) {
                result.push(left[0]);
                left = left.slice(1);
            }
            else if (right.length > 0) {
                result.push(right[0]);
                right = right.slice(1);
            }
        }

        // return the result
        return result;
    };

    // the actual sort function
    var mergeSort = function (compare) {
        var self = this;
        var length = self.length;
        var middle = Math.floor(length / 2);

        // if a comparison function wasn't specified, just use one
        if (!compare) {
            compare = simpleCompare;
        }

        // base case: one or no items are already sorted
        if (length <= 1) {
            return self;
        }

        // merge csae: merge the left and merge the right
        return merge(
            self.slice(0, middle).mergeSort(compare), // recursively merge the left side
            self.slice(middle, length).mergeSort(compare),// recursively merge the right side
            compare
        );
    };

    // Register the sort on the prototype.
    Array.prototype.mergeSort = mergeSort;
})();
// Manages displaying nutrition information on the screen.
// @constructor
// An instance of NutionSummary is used for updating the running total nutrition information.
// @param clipId - element id of the clip. 
// @param orderManager - a dependency we are injecting. Used to get the current order object.
function NutritionSummary(clipId, orderManager) {
    var self = this;

    self.debugEnabled = false;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug(arguments);
        }
    };

    // In the Flash there is a NutritionInfo object.
    // This tries to use similar functionality.
    // It is only used by this object, so it is declared inline here.
    function NutritionInfo() {
        var self = this;
        //self.SERVING = "Serving Size";
        self.CALORIES = "Calories Per Serving";
        self.TOTALFAT = "Total Fat";
        self.SATFAT = "Saturated Fat";
        self.TRANSFAT = "Trans Fat";
        self.CHOLESTEROL = "Cholesterol";
        self.SODIUM = "Sodium";
        self.TOTALCARBS = "Total Carbohydrates";
        self.SUGARS = "Sugar";
        self.PROTEIN = "Protein";
        self.FIBER = "Fiber";
    }

    var nutritionInfo = new NutritionInfo();
    self._clip = clipId;
    self._orderManager = orderManager;

    self.update = function () {
        self._amount = 0;
        if (self._clip) {
            var show = false;
            var orderManager = self._orderManager;

            // If there is at least one item.
            if (orderManager.currentOrder !== null && orderManager.currentOrder.ITEM && orderManager.currentOrder.ITEM.length > 0) {
                //var servingData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.SERVING, "serving");
                var caloriesData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.CALORIES, "calories", "nutritionTextCalories");
                var totalFatData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.TOTALFAT, "totalFat", "nutritionTextTotalFat");
                var satFatData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.SATFAT, "satFat", "nutritionTextSatFat");
                var transFatData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.TRANSFAT, "transFat", "nutritionTextTransFat");
                var cholesterolData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.CHOLESTEROL, "cholesterol", "nutritionTextCholesterol");
                var sodiumData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.SODIUM, "sodium", "nutritionTextSodium");
                var totalCarbsData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.TOTALCARBS, "totalCarbs", "nutritionTextTotalCarbs");
                var sugarsData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.SUGARS, "sugars", "nutritionTextSugars");
                var proteinData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.PROTEIN, "protein", "nutritionTextProtein");
                var fiberData = new NutritionSummaryData(self._nutritionClip, nutritionInfo.FIBER, "fiber", "nutritionTextFiber");

                //sum up the nutritional amounts for each value

                
                for (var i = 0; i < orderManager.currentOrder.ITEM.length; i++) {
                    //self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], servingData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], caloriesData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], totalFatData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], satFatData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], transFatData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], cholesterolData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], sodiumData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], totalCarbsData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], sugarsData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], proteinData);
                    self.calcTotalNutritionForItem(orderManager.currentOrder.ITEM[i], fiberData);
                }
                //calculations are done! update the UI 
                //servingData.updateUI(self._nutritionClip);
                caloriesData.updateUI(self._nutritionClip);
                totalFatData.updateUI(self._nutritionClip);
                satFatData.updateUI(self._nutritionClip);
                transFatData.updateUI(self._nutritionClip);
                cholesterolData.updateUI(self._nutritionClip);
                sodiumData.updateUI(self._nutritionClip);
                totalCarbsData.updateUI(self._nutritionClip);
                sugarsData.updateUI(self._nutritionClip);
                proteinData.updateUI(self._nutritionClip);
                fiberData.updateUI(self._nutritionClip);

                //only showif it makes sense to
                show = caloriesData.isFoundOnAllItems() ||
                    totalFatData.isFoundOnAllItems() ||
                    satFatData.isFoundOnAllItems() ||
                    transFatData.isFoundOnAllItems() ||
                    cholesterolData.isFoundOnAllItems() ||
                    sodiumData.isFoundOnAllItems() ||
                    totalCarbsData.isFoundOnAllItems() ||
                    sugarsData.isFoundOnAllItems() ||
                    proteinData.isFoundOnAllItems() ||
                    fiberData.isFoundOnAllItems();
                //servingData.isFoundOnAllItems() &&

                self.debug("Show = " + show);

                if (!_nex.nutritionData) {
                    _nex.nutritionData = {};
                }

                _nex.nutritionData = {
                    NUTRITIONDATA: [
                        //servingData.write(),
                        caloriesData.write(),
                        totalFatData.write(),
                        satFatData.write(),
                        transFatData.write(),
                        cholesterolData.write(),
                        sodiumData.write(),
                        totalCarbsData.write(),
                        fiberData.write(),
                        sugarsData.write(),
                        proteinData.write()
                    ]
                };

            }

            if (!show) {
                self.debug("hiding nutritional summary because at least one item is missing the required nutrition information");
                self.hide();
            } else {
                self.show();
            }
        }
    };

    function getItemObject(itemData, attributeName) {
        var result = null;
        if (itemData) {
            result = _nex.assets.theme.findItemAttribute(itemData, attributeName);
        } else {
            self.debug("Could not find attribute " + attributeName);
            self.debug("Item: ");
            self.debug(itemData);
        }
        return result;
    }


    self.calcTotalNutritionForItem = function (orderItem, summaryData) {

        // Get the item information, e.g. calories.
        var itemInfo = getItemObject(orderItem, summaryData.getName());
        if (itemInfo) {
            // Get the amount and quantity from the order item.
            var quantity = 1;
            var amount = itemInfo.value;
            var isNegative = false;

            if (orderItem.modquantity && orderItem.quantity) {
                quantity = Number(orderItem.modquantity) * Number(orderItem.quantity);
            }
            else if (orderItem.quantity) {
                quantity = Number(orderItem.quantity);
            }

            // check for negative values and range 
            isNegative = amount.toString().startsWith("-");
            if (isNegative) {
                // remove leading dash(negative) 
                amount = amount.substring(1);
            }

            // replace the range divider, if a double dash exists
            amount = amount.replace("--", "-");

            var lowRange = 0;
            var highRange = 0;
            //check for nutrition range. negative values will be reset after the split
            if (amount.toString().indexOf("-") !== -1 && amount.toString().indexOf("-") !== 0) {
                var splitRange = amount.split("-");
                lowRange = Number(splitRange[0]);
                highRange = Number(splitRange[1]);
            } else {
                lowRange = Number(amount);
                highRange = Number(amount);
            }

            // update the values back to negative
            if (isNegative) {
                lowRange = lowRange * -1;
                highRange = highRange * -1;
            }

            // Add to the running total.
            if (summaryData.addAmount(lowRange * quantity, highRange * quantity)) {
                // Take into consideration the mods.
                var mods = orderItem.ITEM;
                if (mods) {
                    for (var i = 0; i < mods.length; i++) {
                        // Recursive call for the mods.
                        self.calcTotalNutritionForItem(mods[i], summaryData);
                    }
                }
            } else {
                // Just in case a bad amount is in.
                summaryData.foundMissingItem();
            }
        } else {
            summaryData.foundMissingItem();
        }
    };

    self.hide = function () {
        $("#" + self._clip).hide();
    };

    self.show = function () {
        $("#" + self._clip).show();
    };
}

// Constructor. 
function NutritionSummaryData(clipId, name, uiName, elementId) {
    // Follows along with the Flash.
    var self = this;

    // Private properties.
    if (clipId) {
        self._clipId = clipId;
    } else if (_nex.context === "UX") {
        self._clipId = "clip-nutritionSummary";
    } else {
        self._clipId = "nutritionSummary";
    }

    if (name) {
        self._nutritionName = name;
    } else {
        self._nutritionName = "Total Calories";
    }

    if (uiName) {
        self._nutritionUiName = uiName;
    } else {
        self._nutritionUiName = "calories";
    }

    if (elementId) {
        self._elementId = elementId;
        self._labelId = elementId.replace("Text", "Label");
    } else {
        self._elementId = "";
        self._labelId = "";
    }

    self._lowRange = 0;
    self._highRange = 0;

    self._isFoundOnAllItems = true;
    self._isUiAvailable = true;

    // Public getters.
    self.getName = function () {
        return self._nutritionName;
    };
    self.getUiName = function () {
        return self._nutritionUiName;
    };
    self.getAmount = function () {
        return self._amount;
    };
    self.isFoundOnAllItems = function () {
        return self._isFoundOnAllItems;
    };
    self.isUiAvailable = function () {
        return self._isUiAvailable;
    };

    // Called as soon as an item is found missing nutrition information.
    self.foundMissingItem = function () {
        self._isFoundOnAllItems = false;
    };

    // Add/subtract from the running total.
    // Returns true if the value was added; otherwise, false.
    self.addAmount = function (lowRange, highRange) {
        var result = false;
        
        if (typeof lowRange === "number" && typeof highRange === "number") {
            if (!window.isNaN(lowRange) && !window.isNaN(highRange)) { // NaN is still a number in JavaScript, oddly
                if (window.isFinite(lowRange) && window.isFinite(highRange)) {
                    self._lowRange += lowRange;
                    self._highRange += highRange;
                    result = true;
                }
            }
        }
        return result;
    };

    // Refresh the UI/DOM.
    self.updateUI = function () {
        var rangeDivider = "-";
        // Write the amount out.
        if (_nex.kviReader && _nex.kviReader.jackedIn()) {
            rangeDivider = " to ";
        }

        // verify the element exists
        var nutritionElement = document.getElementById(self._elementId);

        if (nutritionElement) {
            // if the low range and high range match, display the single value
           if (self._lowRange === self._highRange) {
               self._setNutritionField(self._lowRange.toFixed(0));
            }else{
               self._setNutritionField(self._lowRange.toFixed(0) + rangeDivider + self._highRange.toFixed(0));
            }
        }
    };

    // Helper method.
    self._setNutritionField = function (value) {
        var $element = self._getValueElement();
        if ($element.length > 0) {
            if (self.isFoundOnAllItems()) {
                // Show the labe and text with the value.
                self._showLabelAndText(true, value);
            } else {
                // We are missing nutrition info on at least one item.
                // We may have complete nutrition info on other items though, so hide just this item.
                self._showLabelAndText(false);
            }
        } else {
            //console.debug("Could not find field " + selector);
        }
    };

    // Helper to show the label and the text.
    self._showLabelAndText = function (show, value) {
        var $label = self._getLabelElement();
        var $text = self._getValueElement();
        if (show) {
            $label.show();
            $text.show();
        } else {
            $label.hide();
            $text.hide();
        }
        $text.html(value || "");
    };

    // Return the jQuery element for the label.
    self._getLabelElement = function () {
        var labelSelector = "#" + self._clipId + " #" + self._labelId;
        console.debug(labelSelector);
        return $(labelSelector);
    };

    // Return the jQuery element for the text.
    self._getValueElement = function () {
        // Make sure we are getting the element that is part of this clip, and not another clip on the page.
        var valueSelector = "#" + self._clipId + " #" + self._elementId;
        console.debug(valueSelector);
        return $(valueSelector);
    };

    self.write = function () {
        var result = {};
        result.type = self._nutritionUiName;

        // if the low range and high range match, display the single value
        if (self._lowRange === self._highRange) {
            result.amount = self._lowRange;
        } else {
            // format the low/high range
            result.amount = self._lowRange + "-" + self._highRange;
        }

        // default values
        var attributeValue = "";
        switch (result.type) {
            case "calories":
                attributeValue = " cals";
                break;
            case "totalFat":
            case "satFat":
            case "transFat":
            case "totalCarbs":
            case "fiber":
            case "sugars":
            case "protein":
                attributeValue = " g";
                break;
            case "cholesterol":
            case "sodium":
                attributeValue = " mg";
                break;
            default:
                break;
        }
        // check for kiosktext.xml values
        result.valueOnly = result.amount;
        result.UOM = _nex.assets.theme.getTextAttribute("RECEIPTTEXT", result.type.toLowerCase(), attributeValue);
        result.amount += " " + _nex.assets.theme.getTextAttribute("RECEIPTTEXT", result.type.toLowerCase(), attributeValue);

        result.isfoundonallitems = self._isFoundOnAllItems;
        result.name = self._nutritionName;

        return result;
    };
}
/// <reference path="c:\projects\products\shared\javascript\nextep.commonjs\grunt\gruntfile.js" />
/**
 * Ordering phase.
 * @constructor
 * @param orderingParams - contains the theme and order manager
 */
function Ordering(orderingParams) {

    var showOrderUsageGl = false;
    var ouButtonUsageGl = "";
    var ouOrderUsageContextGl = "";
    var outOrderUageTimeGL = "";
    var lastMenuId = "";
    var lastMenuChangeTime = "";

    var self = this;
    if (orderingParams) {
        self.theme = orderingParams.theme;
        self.orderManager = orderingParams.orderManager || null;
    }
    ////self.alcoholEnabled = true; moved to common
    ////self.ageVerified = false;
    self.allergyCartWarningDismissed = false;
    self.allergyCartWarningItem = "";
    self.allergyCartWarningVerified = false;
    self.cancelled = false;
    self.currentMenuId = -1;
    self.pages_topindex = 0;
    self.pagination = "none";
    self.buttonfill = "partialbot";
    self.currentMenu = {};
    self.currentTemplateClass = "";
    self.menus = [];
    self.menustack = [];
    self.menuScrollIndex = 0;
    self.startMenu = 1;
    ////self.order = { "ITEM": [] }; the order object i on the Ordering phase for mobile and tracked by the order manager for UX
    ////self.totals = new TotalsModel();
    self.buttons = [];
    self.removeIndex = -1;
    self.removeDelta = 0;
    self.showingBundle = false;
    self._pending = false;
    Object.defineProperty(self, 'pending', {
        get: function () { return this._pending; },
        set: function (y) {
            this._pending = y;
            if (y) {
                // Creative can show an hourglass or other indicator with this.
                $("body").addClass("pending");
            } else {
                $("body").removeClass("pending");
            }
        }
    });
    self.orderUpdated = function () { }; // event fired when the order is updated
    self.pullDownShown = function () { };
    self.currentIButton = null;
    self.pulldownVisible = false;
    self.currentMenuBg = "";
    self.orderingModel = null;
    self.togo = true;
    self.dragalongtext = "";
    self.dragalongmedia = null;
    self.dragalongdesc = "";
    self.dragalongusedat = "";
    self.dragalongbgusedat = "";
    self.nutritionSummary = null;
    self.processingerrormessage = "";
    self.pfmCallback = null;
    self.orderBgSet = false;
    // UX ONLY
    self.commandListener = null;
    self.isOrderReview = null; // to detect if we are on the order review screen, and if so, don't let the user pull down the receipt    
    self.orderItemTemplate = null;
    self.orderDetailsPopup = null;
    self.maxQtyLimitGroups = {};

    /**
     * @memberof Ordering
     */
    self.loadActions = function (buttonName) {
        var buttonNameParts = buttonName.split('-');
        if (buttonNameParts.length >= 3) {
            var buttonIndex = Number(buttonNameParts[2]);
            var buttonObj = self.buttons[buttonIndex];

            // assign the menu items to the next menu
            if (buttonObj !== null) {
                if (buttonObj.hasOwnProperty("executeActions")) {
                    buttonObj.executeActions();
                } else {
                    console.log("Ordering.loadActions - buttonObj is missing executeActions!");
                }

            }
        }
    };

    /**
     * Called from MultiMenuButton.js.
     * @memberof Ordering
     */
    self.loadMenuAndButtons = function (menuId, buttonName, callback) {
        var buttonNameParts = buttonName.split('-');
        if (buttonNameParts.length >= 3) {
            var buttonIndex = Number(buttonNameParts[2]);
            var buttonObj = self.buttons[buttonIndex];

            // assign the menu items to the next menu
            self.menus[menuId - 1].MENUITEM = []; // remove the existing menu items
            self.menus[menuId - 1].MENUITEM = buttonObj.getMenuItems();

            self.loadMenu(menuId, callback);
        }
    };

    /**
     * Called when a user hits 'Add Item' on order review.
     * @memberof Ordering
     */
    self.addItem = function () {
        var hasCombo = false;
        if (inPreviewer() && _nex.context !== 'mobileApp') {
            parent.document.getElementById("btnGenerateBarcode").disabled = true;
        }
        if (self.order.hasOwnProperty("ITEM")) {
            for (var i = 0; i < self.order.ITEM.length; i++) {
                if(self.order.ITEM[i].hasOwnProperty("iscomboitem")){
                    hasCombo = true;
                }
            }
        }

        if (self.isOrderReview && hasCombo === true) {
            // send the new command... 
            self.reloadOrder(function () {
                self.loadMenu(self.startMenu);
            });
        } else {
            self.loadMenu(self.startMenu);
        }
    };

    // Revert the order items back to their original state before combo calculations were made in order review
    self.reloadOrder = function (callback) {

        _nex.communication.send(new _nex.commands.ReloadOrder(), function (result) {
            self.order.update(result.ORDER, true, true);

            if (self.orderUpdated) {
                self.orderUpdated();
            }

            self.updateReceipt();

            if (callback) {
                callback();
            }
        }, "RELOADORDERRESPONSE");
    };

    /**
     * @memberof Ordering
     */
    self.loadMenu = function (menuId, callback, languageSwitch) {
        self.maxQtyLimitGroups = self.findItemsWithCustomMaxQtyAttr(_nex.assets.theme.items);
        // if quick start mode is enabled, create and start an order before moving to the next menu
        if (_nex.context === "UX" && menuId !== null && menuId !== undefined && _nex.quickStart !== null && _nex.quickStart.enabled === true && _nex.quickStart.idle === true) {
            _nex.communication.send(new _nex.commands.CreateOrder(_nex.assets.theme.hasvideo, _nex.assets.theme.frenabled), function (response) {
                _nex.assets.phaseManager.changePhase(_nex.assets.phaseManager.phaseType.ORDERING, function () {
                    $("#ordering #quickStartBanner").hide();
                    $("#ordering #clip-controlbuttons").show();
                    $("#ordering #clip-nutritionSummary").show();
                    $("#ordering #clip-receipt").show();
                    
                    _nex.ordering.start();

                    self.doLoadMenu(menuId, callback, languageSwitch);

                    // now that an order has been started, quick start is no longer idle
                    _nex.quickStart.idle = false;
                });
            }, "CREATEORDERRESPONSE");
        }
        else {
            self.doLoadMenu(menuId, callback, languageSwitch);

            $('.iorderfast-content').scrollTop($('#button-0-0'));
        }
    };

    self.doLoadMenu = function (menuId, callback, languageSwitch) {
        console.debug("Ordering.js.loadMenu: enter with menuId " + menuId);     
        self.isOrderReview = false;
        if (menuId === undefined) {
            menuId = self.startMenu;
            var orderReview = self.findOrderReview();

            //handle orderreview for mobile
            if (_nex.context !== "UX") {
                var theme = self.theme;

                // goto the start menu or order review
                if (theme.system && theme.system.PREVIOUSORDERS.hasOwnProperty("route")) {
                    if (theme.system.PREVIOUSORDERS.route.toLowerCase() === 'orderreview') {
                        if ((self.order.ITEM !== undefined) &&
                        (self.order.ITEM.length > 0)) {
                            menuId = orderReview;
                        }
                    }
                    else if (theme.system.PREVIOUSORDERS.route.toLowerCase() === 'menu') {
                        if (Number(self.currentMenuId) === Number(orderReview)) {
                            //we are on order review so stay here and not go back to start menu
                            menuId = orderReview;
                            self.loadOrderReview(true, null, true);
                        }
                    }
                    else {
                        //do old functionality
                        if ((self.order.ITEM !== undefined) &&
                        (self.order.ITEM.length > 0)) {
                            menuId = self.findOrderReview();
                        }
                    }
                }
                else {
                    //do old functionality
                    if ((self.order.ITEM !== undefined) &&
                    (self.order.ITEM.length > 0)) {
                        menuId = self.findOrderReview();
                    }
                }
            }
        } else if (typeof (menuId) === "string") {
            menuId = isNaN(menuId) ? 1 : Number(menuId);
        }

        if (menuId === self.startMenu) {
            self.dragalongusedat = "";
            self.dragalongbgusedat = "";
            lastMenuId = menuId;
            lastMenuChangeTime = Date();
        } else {
            if (menuId != lastMenuId) {
                var date = Date();
                var timeDiff = new Date(date).getTime() - new Date(lastMenuChangeTime).getTime();
                var timeDiffSeconds = timeDiff / 1000;                
                var buttonName = "TimeTracking-0-100000";
                var buttonText = timeDiffSeconds;
                _nex.ordering.trackClick(buttonName, buttonText, lastMenuId);
                lastMenuChangeTime = Date();
                lastMenuId = menuId;
            }
        }

        // reset scroll position so the first button on the next menu is visible
        // this also fixes the positioning of the top and bottom nav (need to confirm)
        $(window).scrollTop(0);

        // reset orderEvent
        self.orderUpdated = function () { };

        // determine if the next menu is order Order Review
        var isOrderReview = _nex.assets.templateManager.isOrderReview(self.menus[menuId - 1].template);
        if (_nex.context === "UX" && isOrderReview) {
            $("#receipt").attr('tabindex', 3);
        } else {
            $("#receipt").attr('tabindex', -1);
        }

        var nextMenu = self.menus[menuId - 1];
        // reset the menuStack if the menu is a startMenu
        if ((nextMenu.hasOwnProperty("startmenu") &&
            (nextMenu.startmenu.toString().toLowerCase() === "true")) ||
            (menuId === 1)) {
            if (_nex.context === "UX") {
                if (!_nex.manager.theme.filter.setPriorToOrdering) {
                    _nex.assets.theme.filter.clear();
                }
            }
            
            self.startMenu = menuId;
            self.menustack = [];
            // send a message to the ordering service that the menu stack is being reset
            // this is done to reset things like combos
            if (_nex.context !== "UX") {
                _iorderfast.command.send(new _nex.commands.MenuStackReset()); // ignore the response
            } else {
                _nex.communication.send(new _nex.commands.MenuStackReset());
            }
        }

        self.currentMenuId = menuId;

        if (_nex.context === "UX") {
            _nex.previousOrders.showPopOutButton('startmenu', self.startMenu, self.currentMenuId);
        }
        else if (_nex.context === "mobileApp") {
            $("#popOutButton").hide();
        }
        else {
            _iorderfast.previousOrders.showPopOutButton('startmenu', self.startMenu, self.currentMenuId);
        }
         
        // For language switching we are just reloading the current menu.
        // Don't push a new menu on the menu stack.
        if (!languageSwitch) {
            self.menustack.push(new MenuInfo(menuId));
        }

        // reset iButton
        if (self.currentIButton !== null) {
            self.currentIButton.popover('destroy');
            self.currentIButton.removeClass("ibutton-showing");
            self.currentIButton = null;
        }

        // unload the current template
        if (self.currentMenu) {
            _nex.assets.templateManager.templateUnloaded(self.currentMenu);
        }

        // make a copy of the menu
        // menu id in the json is base 1; the array of menus is base 0 so always subtract 1 from the menu id
        self.currentMenu = {};
        self.currentTemplateClass = "";
        self.menuScrollIndex = 0;

        $.extend(true, self.currentMenu, nextMenu);

        if (isOrderReview) {
            self.isOrderReview = true;
            self.executePFM();       
        } else {
            self.loadTemplate();
        }

        $('#template').removeClass();
        $('#template').attr("class", "menu-" + self.currentMenuId.toString());
        if ((self.currentMenu.tag !== null) && (self.currentMenu.tag !== undefined)) {
            $('#template').addClass(self.currentMenu.tag.toString());
        }
        //Add class to targets for better menu manipulation.
        $('#targets').removeClass();
        $('#targets').attr("class", "menu-id-" + self.currentMenuId.toString());
        if ((self.currentMenu.tag !== null) && (self.currentMenu.tag !== undefined) && (self.currentMenu.tag !== "")) {
            $('#targets').addClass("menu-tag-" + self.currentMenu.tag.toString());
        }

        //if bundle button is shown add a new class to help with styling
        if (self.showingBundle) {
            $('#template').addClass("showingBundleButton");
        }

        // inject the layout to allow the UX template to have more info on how to style a particular menu
        var templateDetail = _nex.assets.templateManager.findTemplate(self.currentMenu.template);
        if (templateDetail.hasOwnProperty("layout") &&
            templateDetail.layout.length) {
            var layouts = templateDetail.layout.split(" ");
            for (var i = 0; i < layouts.length; i++) {
                if (layouts[i].length > 0) {
                    $("#targets").addClass(layouts[i]);
                }
            }
        }

        if (isOrderReview) {
            $('#targets').addClass("order-review");
        }

        self.updateControlButtons();
        self.updateReceipt();
        if (self.currentMenu && self.currentMenu.MENUITEM && objectToArray(self.currentMenu.MENUITEM).length) {
            if (_nex.context === "UX") {
                var buttonTypes = [];
                var sButtonTypes = "";
                if(self.currentMenu.hasOwnProperty("MENUITEM")) {
                    for (var i = 0; i < objectToArray(self.currentMenu.MENUITEM).length; i++) {
                        var buttonType = objectToArray(self.currentMenu.MENUITEM)[i].buttontype;
                        if (buttonTypes.indexOf(buttonType) === -1) {
                            buttonTypes.push(buttonType);
                            sButtonTypes += (buttonType + ", ");
                        }
                    }
                }

                // raise an event that the menu has changed
                self.menuChangedEvent(sButtonTypes.substring(0, sButtonTypes.length - 2));
            }

            for (var i = 0; i < self.currentMenu.MENUITEM.length; i++) {
                console.log(self.currentMenu.MENUITEM[i]);
                if (self.currentMenu.MENUITEM[i].SELECTONE) {
                    var posid = self.currentMenu.MENUITEM[i].SELECTONE.posid;
                    var itemToFind =  _nex.assets.theme.itemByPosid(posid);
                    if (itemToFind.hasOwnProperty("custommaxqty") && self.checkGroupMaxQtyLimits(itemToFind.custommaxqty)) {
                        console.log("disable combo btn");
                        $('#button-0-' + (self.currentMenu.MENUITEM[i].buttonnumber - 1).toString()).addClass("disabled");
                    }
                }
            }
        }
        else if (isOrderReview) {
            // raise an event that the menu has entered order review
            self.menuChangedEvent(self.currentMenu.title);

            self.pulldownVisible = false;

            var content = $("#receipt").find("receiptContent");
            if (content.length > 0) {
                content.remove();
            }

            $("#receipt").off("shown.bs.popover", function () { });
            $("#receipt").off("hide.bs.popover", function () { });
            $("#receipt").off("hidden.bs.popover", function () { });

            $("#receipt").popover("destroy");
        }
        else {
            self.menuChangedEvent("");
        }

        // For both UX and Mobile, we want to refresh the ordering timer.
        refreshOrderTimer();

        // Hook in visually impaired logic.
        if (_nex.kviReader) {
            _nex.kviReader.loadMenu();
        } else if (_nex.mviReader) {
            _nex.mviReader.loadMenu();
        }

        //Only show button usage in previwer
        if (inPreviewer() && _nex.context !== 'mobileApp') {
            self.orderUsage(showOrderUsageGl, ouButtonUsageGl, ouOrderUsageContextGl, outOrderUageTimeGL);
        }

        self.mobileAppScanButtonCheck();

        if (_nex.context === 'mobileApp' && !inPreviewer()) {
            window.ReactNativeWebView.postMessage(JSON.stringify({ command: "WEBVIEW_LOADED" }));
        }

        if (self.currentMenu.announce && self.currentMenu.announce === "true") {

            var announcedMenus = null;
            if (_nex.context === "UX") {
                announcedMenus = _nex.orderManager.currentOrder.announcedMenus;
            } else {
                if (!_iorderfast.ordering.hasOwnProperty("announcedMenus")) {
                    _iorderfast.ordering.announcedMenus = [];
                }
                announcedMenus = _iorderfast.ordering.announcedMenus;
                
            }
            if (announcedMenus && announcedMenus[self.currentMenuId] === undefined) {
                //doesn't have it yet! so ok to show
                var announceHeader = (self.theme.itemTextByType(self.currentMenu, "ATITLE"));
                var announceText = (self.theme.itemTextByType(self.currentMenu, "ATEXT"));

                if (_nex.context === "UX") {
                    _nex.orderManager.currentOrder.announcedMenus[self.currentMenuId] = true;

                } else {
                    _iorderfast.ordering.announcedMenus[self.currentMenuId] = true;
                }

                var announcePopup = null;
                if ($("#popup-menu-announcement").length > 0) {
                    //use new popup html & Show Menu Details
                    var announcePopup = $.extend(true, {}, _nex.assets.popupManager.menuAnnouncementPopup);
                    announcePopup.header = announceHeader.toUpperCase();
                    announcePopup.message = announceText;

                    _nex.assets.popupManager.showPopup(announcePopup, function () {

                    });
                }
                else {
                    // use old popup html & Show Menu Details
                    var announcePopup = $.extend(true, {}, _nex.assets.popupManager.dismissibleMessagePopup);
                    announcePopup.message = announceHeader + "<br /><br />" + announceText;

                    _nex.assets.popupManager.showPopup(announcePopup, function () {

                    });
                }
             }
        }

        if (callback !== undefined) {
            callback();
        }
    }; // end loadMenu

    self.menuChangedEvent = function (buttonType) {
        // used by the UX previewer to know which menu we are on
        var menuObject = {
            "menuId": self.currentMenuId,
            "menuName": self.currentMenu.title,
            "menuTemplate": self.currentMenu.template,
            "buttonType": buttonType
        };

        try {
            if (inPreviewer() && _nex.context !== 'mobileApp') {
                window.parent.MenuReady(menuObject); // used by the UX previewer
            }
        } catch (e) {

        }
    }

    self.orderUpdatedEvent = function () {
        _nex.assets.templateManager.executeBehavior(self.currentMenu);
        _nex.assets.templateManager.refreshButtons(self.currentMenu, self.buttons);
        self.updateControlButtons();

        refreshOrderTimer();

        if (_nex.kviReader) {
            _nex.kviReader.orderUpdatedEvent();
        } else if (_nex.mviReader) {
            _nex.mviReader.orderUpdatedEvent();
        }
    };

    /**
     * @memberof Ordering
     */
    self.loadTemplate = function (callback) {

        // Reset.
        $('#header-text').empty();
        $('#menuDescription').empty();
        $('#template').empty();

        self.orderUpdated = self.orderUpdatedEvent;

        // Setup order updated event; load the header and menu description.
        if (_nex.context === "UX") {
            self.stopNudge();
            $('#header-text').append(self.theme.itemTextByType(self.currentMenu, "HEADER"));
            $('#menuDescription').append(itemFormatting.buttonText(self.theme.itemTextByType(self.currentMenu, "MENUDESCRIPTION")));

            //Enable Kiosk Future Orders button, OR display already selected future order date/time
            _nex.futureOrderManager.updateParentPhaseElements("start", "menu-header");
          
            // play voice over
            if (self.currentMenu.hasOwnProperty("voiceover") &&
                self.currentMenu.voiceover.length > 0) {
                _nex.assets.soundManager.playVoiceover(self.currentMenu.voiceover);
            }
        } else {
            var currentMenuHeaderText = self.theme.itemTextByType(self.currentMenu, "HEADER");
            $('#header-text').append(currentMenuHeaderText);

            if (_iorderfast.customer.isGuest() && _iorderfast.customer.pagernumber() && _iorderfast.customer.pagernumber().length > 0) {
                var formattedMenuHeaderText = currentMenuHeaderText.replace("{TOKEN}", _iorderfast.customer.pagernumber());
                $('#header-text').empty();
                $('#header-text').append(formattedMenuHeaderText);
            }

            if (self.currentMenu.MENUDESCRIPTION.length !== 0) {
                $('#menuDescription').append(itemFormatting.buttonText(self.theme.itemTextByType(self.currentMenu, "MENUDESCRIPTION")));
            }
        }
        if (_nex.kviReader) {
            _nex.kviReader.loadMenuHeader();
        }

        // Load advertisement.
        if (self.loadAd) {
            self.loadAd(self.currentMenu.ad, self.currentMenu.template);
        }

        // Load drag-a-long.
        self.loadDragALong(self.currentMenu.template);

        // Get the template details.
        var templateDetail = _nex.assets.templateManager.findTemplate(self.currentMenu.template);

        // Add template buttons.
        $('#template').attr("class", "");

        self.pagination = "none";
        self.showingBundle = false;

        // Load bundle if available and enabled
        if (templateDetail !== null && templateDetail.hasOwnProperty("showbundlebutton") &&
            templateDetail.showbundlebutton.toLowerCase() === "true") {
                
            if (self.currentMenu && self.currentMenu.hasOwnProperty("BUNDLE")) {
                // create a bundle target
                var hasActiveDayPart = false;
                var bundle = self.currentMenu.BUNDLE;
                // check the bundle daypart
                if (bundle.hasOwnProperty("daypart")) {
                    hasActiveDayPart = _nex.assets.theme.isDayPartActive(bundle.daypart);
                }
                // if the bundle is enabled
                if ((bundle.hasOwnProperty("enabled") && bundle.enabled.toLowerCase() === "true") && hasActiveDayPart) {

                    var buttonFactory = new _nex.assets.buttons.ButtonFactory();
                    var bundleButton = buttonFactory.createBundle(self.currentMenu.template);
                    bundleButton.loadBundle(bundle);
                    // check if the bundle is enabled
                    if (_nex.assets.templateManager.isButtonAvailable(self.currentMenu, templateDetail, bundleButton) && bundleButton.itemsEnabled()) {
                        _nex.log.logger.publish(true, "Ordering.js.loadTemplate: The menu has a bundle available to display");
                        // load the bundle html
                        bundleButton.loadButton(bundleButton.buttonId);
                        // display the bundle
                        $('#template').append(bundleButton.html);
                        self.showingBundle = true;
                    }
                }
                else {
                    _nex.log.logger.publish(true, "Ordering.js.loadTemplate: The menu has a bundle available to display, but it is not enabled");
                }
            }
        }

        if (_nex.context === "UX" && templateDetail.hasOwnProperty("pagination")) {
            self.pagination = templateDetail.pagination.toLowerCase();
            
            //backwards compatability fix
            if (self.pagination === "true") {
                self.pagination = "moreforward";
            }
            if (self.pagination === "false") {
                self.pagination = "none";
            }
        }

        // KVI Low Vision Mode pagination
        if (_nex.kvi && _nex.kvi.active) {
            self.pagination = "scroll";
        }

        self.buttonfill = "partialbot";
        if (templateDetail.hasOwnProperty("buttonfill")) {
            self.buttonfill = templateDetail.buttonfill.toLowerCase();
        }

        if (self.pagination !== "none") {
            //turn off buttonfill,otherwise we have a very stupid looking menu
            self.buttonfill = "partialbot";
        }

        if (self.pagination === "carousel") {
            if (_nex.context !== "UX") {
                $('#template').append("<div id='fixedbuttonscarousel' class='carousel slide' data-interval='false' data-wrap='true' data-ride='carousel' ><div id='fixedbuttonscontainer' class='carousel-inner buttons' role='listbox'></div></div>");
            }
            $('#template').append("<div id='buttonscarousel' class='carousel slide' data-interval='false' data-wrap='true' data-ride='carousel' ><div id='buttons' class='carousel-inner buttons' role='listbox'></div></div>");
        }
        else {
            if (_nex.context !== "UX") {
                $('#template').append("<div id='fixedbuttonscontainer' class='buttons' ></div>");
            }
            if (self.pagination === "scroll") {
                $('#template').append("<div id='scrollbuttons' class='scrollbuttons' ></div>");
                self._injectScrollButtons();
            }
            $('#template').append("<div id='buttons' class='buttons' ></div>");
        }
        var templateButtons = $('#template').find('#buttons');
        templateButtons.empty();

        // Get all the available buttons.
        self.buttons = self.getAvailableButtons();

        // Load any custom HTML and JavaScript if needed.

        // If we are in UX, and the template truly should have no buttons ...
        if ((_nex.context === "UX") && (!_nex.assets.templateManager.hasButtons(self.currentMenu))) {
            if (templateDetail.hasOwnProperty('buttonrendermode') &&
                (templateDetail.buttonrendermode.toLowerCase() === "asset")) {
                // asset button rendering - buttons are loaded from a specific file
                self._loadTemplateHtml(templateDetail, templateButtons, 0);
            }
            // If we are in NEXTEP Mobile or UX, and there are buttons ...
        } else if (self.buttons.length > 0) {
            // Load those buttons.
            self._loadButtons(templateButtons, templateDetail);
            // If there aren't any buttons or custom HTML or JS ...
        } else {
            // Show no items available... or if there is a continue menu it skips the menu and goes to the next one.
            window.setTimeout(function () {
                self._showNoItemsPopup();
            }, 0); // Make sure all events finish before we try to show this popup.
            
        }
    };

    self._injectScrollButtons = function () {

        var scrollButtons = $('#template').find('#scrollbuttons');

        var scrollUp = $("#templatescrollup");
        var scrollDown = $("#templatescrolldown");
        if(scrollUp.length === 0) {
            scrollButtons.append("<div id='templatescrollup' class='scroll scroll-up'><div id='scrolltext' class='scroll-text scroll-text-up'><span class='glyphicon glyphicon-chevron-up'></span><div class='specialHidden sritem' role='button' tabindex='2'>Scroll Up</div></div></div>");
        } else {
            scrollUp.html.attr("id", 'templatescrollup');
            scrollButtons.append(scrollUp.clone());
        }

        if (scrollDown.length === 0) {
            scrollButtons.append("<div id='templatescrolldown' class='scroll scroll-down'><div id='scrolltext' class='scroll-text scroll-text-down'><span class='glyphicon glyphicon-chevron-down'></span><div class='specialHidden sritem' role='button' tabindex='2'>Scroll Down</div></div></div>");
        } else {
            scrollUp.html.attr("id", 'templatescrolldown');
            scrollButtons.append(scrollDown.clone());
        }

        $("#templatescrollup").attr("onclick", "_nex.assets.soundManager.playButtonHit();_nex.ordering.scrollMenuUp()");
        $("#templatescrollup").addClass("scroll-disabled");
        $("#templatescrollup").attr("tabindex", "-1");
        $("#templatescrolldown").attr("onclick", "_nex.assets.soundManager.playButtonHit();_nex.ordering.scrollMenu()");
        $("#templatescrolldown").addClass("scroll-disabled");
        $("#templatescrolldown").attr("tabindex", "-1");
    };

    self._loadTemplateHtml = function (templateDetail, templateButtons, buttonStart) {
        // asset button rendering - buttons are loaded from a specific file
        var htmlFileName = templateDetail.name;
        if (templateDetail.hasOwnProperty("htmlsrc") &&
            (templateDetail.htmlsrc.length > 0)) {
            htmlFileName = templateDetail.htmlsrc;
        }
        if (htmlFileName.indexOf(".html") === -1) {
            htmlFileName += ".html";
        }

        self.theme.loadMedia("templates/" + htmlFileName, self.currentMenu.id, null, function (mediaId, data) {
            if (data !== null) {
                templateButtons.append(data);
                self._loadTemplateAssetButtons(templateDetail, templateButtons, self.buttons, buttonStart);
            } else {
                self._unableToLoadMenu();
            }
        });
    };

    /**
     * Used by loadTemplate to show all the menu buttons.
     * @memberof Ordering
     */
    self._loadButtons = function (templateButtons, templateDetail) {
        // load buttons
        var buttonCount = 0;
        var rowCount = -1;
        var rowId = "";
        var fixedButtonCount = 0;
        var fixedRowCount = -1;
        var fixedRowId = "";
        var visibleButtons = 0;
        var visibleButtonsFirstRow = 0;

        //hide carousel buttons
        $(".carousel-buttons").removeClass("No-Specials-Carousel-Control");
        $(".carousel-buttons").removeClass("Specials-Carousel-Control");
        $(".carousel-buttons").hide();
        $(".carousel-fixedbuttons").hide();


        var loadButtons = true;
        // if there is only one button determine if menu can be auto advanced
        if ((self.buttons.length === 1) &&
            (self.theme.system.USERINTERFACE.autoselectmenu.toLowerCase() == "true")) {
            // do not allow the button loop on to itself
            if ((self.buttons[0].name === "MENUBUTTON") && (self.buttons[0].nextMenu !== self.currentMenuId)) {
                loadButtons = false;

                var hasMenuPathDiscount = false;

                // check for manager approval on alcohol
                var approvalNeeded = false;
                if (_nex.context === "UX") {
                    if (_nex.manager.theme.system.ORDERREVIEW.hasOwnProperty("alcoholapprovalrequired") && _nex.manager.theme.system.ORDERREVIEW.alcoholapprovalrequired === "true") {
                        approvalNeeded = true;
                    }
                }

                // Check if this menu has a discount on it.
                if (self.buttons[0].menuItem && self.buttons[0].menuItem[self.buttons[0].name].discountid && _nex.context === "UX") {
                    hasMenuPathDiscount = true;
                    loadButtons = true;
                }

                //trigger and button actions that might be there for filtering...
                self.buttons[0].executeActions();
                
                self.menustack[self.menustack.length - 1].skipped = true;

                // if manager approval is needed for alcohol, do not show the age verification popup
                if (!_nex.ordering.order.ageVerified &&
                    _nex.assets.theme.menuHasAlcohol(self.buttons[0].nextMenu()) &&
                    !approvalNeeded) {
                    loadButtons = true;
                    if (hasMenuPathDiscount) {
                        _nex.orderManager.currentOrder.currentMenuDiscount = self.buttons[0].menuItem[self.buttons[0].name].discountid;
                        _nex.ordering.ageVerificationPrompt(self.buttons[0].nextMenu());
                    }
                    else {
                        _nex.ordering.ageVerificationPrompt(self.buttons[0].nextMenu());
                    }
                } else {
                    if (hasMenuPathDiscount) {
                        if (self.buttons[0].discountText()) {
                            _nex.ordering.menuDiscountVerificationPrompt(self.buttons[0].nextMenu(), self.buttons[0].menuItem[self.buttons[0].name].discountid, self.buttons[0].menuItem.buttonnumber);
                        }
                        else {
                            _nex.orderManager.currentOrder.currentMenuDiscount = self.buttons[0].menuItem[self.buttons[0].name].discountid;
                            _nex.ordering.loadMenu(self.buttons[0].nextMenu());
                        }
                    }
                    else {
                        _nex.ordering.loadMenu(self.buttons[0].nextMenu());
                    }
                }
            } else if (self.buttons[0].name === "SELECTONEMODIFIER" || self.buttons[0].name === "SELECTONE") {
                loadButtons = false;
                self.menustack[self.menustack.length - 1].skipped = true;
                self.addToOrder(self.buttons[0].item.posid, self.buttons[0].priceLevel(), self.buttons[0].buttonName, self.buttons[0].nextMenu());
            }
        }

        if (loadButtons &&
            (self.currentMenuId === 1)) {
            // if menu 1 look to see if a menubutton test was passed as part of the query string
            if (_nex.hasOwnProperty("parameters") &&
                _nex.parameters.hasOwnProperty("menubutton") &&
                (_nex.parameters.menubutton.length > 0)) {

                // look to see if the button text of any of the buttons matches the menubutton parameter
                for (var b = 0; (b < self.buttons.length) && loadButtons; b++) {
                    if (self.buttons[b].buttonText().toLowerCase().indexOf(_nex.parameters.menubutton.toLowerCase()) > -1) {

                        loadButtons = false;

                        self.menustack[self.menustack.length - 1].skipped = true;
                        self.loadMenu(self.buttons[b].nextMenu());
                    }
                }
            }
        }

        if (loadButtons) {

            var buttonStart = 0;
            var freezeItems = 0;
            var buttonLength = self.buttons.length;
            //get start index after fixed buttons and new length (fixed buttons are always first)
            if (self.buttons[0].fixed && self.buttons[0].fixed === "true") {
                for (var i = 0; i < self.buttons.length; i++) {
                    if (self.buttons[i].fixed === "true") {
                        buttonStart++;
                        buttonLength--;
                    }
                }
            }

            var buttonsPerRow = _nex.assets.templateManager.getColumnCount(self.currentMenu.template, buttonLength);
            self.pages_topindex = 0;
            // add the template name as a css classname
            // modify template if there are no specials
            if (buttonStart === 0 && (self.currentMenu.template.replace(/ /g, "-") === 'Select-One-Item-Special' || self.currentMenu.template.replace(/ /g, "-") === 'Select-One-Item-Special-Text')) {
                templateButtons.addClass(self.currentMenu.template.replace(/ /g, "-") + "-buttons");
                templateButtons.addClass("No-Specials");
                $(".carousel-buttons").addClass("No-Specials-Carousel-Control");
            } else {
                templateButtons.addClass(self.currentMenu.template.replace(/ /g, "-") + "-buttons");
                if (buttonStart > 0) {
                    if (self.pagination === "carousel") {
                        if (_nex.context === "UX") {
                            $('#template').append("<div id='fixedbuttonscarousel' class='carousel slide' data-interval='false' data-wrap='true' data-ride='carousel' ><div id='fixedbuttonscontainer' class='carousel-inner buttons' role='listbox'></div></div>");
                        }
                        $(".carousel-buttons").addClass("Specials-Carousel-Control");
                    }
                    else {
                        if (_nex.context === "UX") {
                            $('#template').append("<div id='fixedbuttonscontainer' class='buttons' ></div>");
                        }
                    }

                    var screenResolution = GetScreenSize();

                    //check if portrait vs landscape
                    if (screenResolution === 'portrait') {
                        //portrait
                        if (templateDetail.freezeitemsportrait && templateDetail.freezeitemsportrait.length > 0) {
                            freezeItems = parseInt(templateDetail.freezeitemsportrait);
                        } else if (templateDetail.freezeitems && templateDetail.freezeitems.length > 0) {
                            freezeItems = parseInt(templateDetail.freezeitems);
                        }
                    } else {
                        //landscape
                        if (templateDetail.freezeitemslandscape && templateDetail.freezeitemslandscape.length > 0) {
                            freezeItems = parseInt(templateDetail.freezeitemslandscape);
                        } else if (templateDetail.freezeitems && templateDetail.freezeitems.length > 0) {
                            freezeItems = parseInt(templateDetail.freezeitems);
                        }
                    }
                } else {
                    if (_nex.context !== "UX") {
                        if (self.pagination === "carousel") {
                            $('#fixedbuttonscarousel').remove();
                        }
                        else {
                            $('#fixedbuttonscontainer').remove();
                        }
                    }
                }
            }

            var templateButtonsFixed = $('#template').find('#fixedbuttonscontainer');
            templateButtonsFixed.empty();
            templateButtonsFixed.addClass(self.currentMenu.template.replace(/ /g, "-") + "-buttons");

            if (templateDetail !== null) {
                self.currentTemplateClass = templateDetail.classname || "";

                if (templateDetail.hasOwnProperty('buttonrendermode') &&
                    (templateDetail.buttonrendermode.toLowerCase() === "asset")) {
                    self._loadTemplateHtml(templateDetail, templateButtons, buttonStart);
                } else {
                    // determine if pagination is being used
                    var maxButtons = -1;
                    var screenResolution = GetScreenSize();

                    // check ordering window resolution
                    var orderingWindow = $("#wrap");

                    if (orderingWindow && orderingWindow.length > 0) {
                        var wrapHeight = orderingWindow.height();
                        var wrapWidth = orderingWindow.width();

                        if (wrapHeight > wrapWidth) {
                            screenResolution = "portrait";
                        } else {
                            screenResolution = "landscape";
                        }
                    }

                    //check if portrait vs landscape
                    if (screenResolution === 'portrait') {
                        //portrait
                        if (templateDetail.hasOwnProperty("maxbuttonsportrait") && templateDetail.maxbuttonsportrait.length > 0) {
                            maxButtons = parseInt(templateDetail.maxbuttonsportrait);
                        } else {
                            maxButtons = templateDetail.hasOwnProperty("maxbuttons") ? Number(templateDetail.maxbuttons) : -1;
                        }  
                    } else {
                        //landscape
                        if (templateDetail.hasOwnProperty("maxbuttonslandscape") && templateDetail.maxbuttonslandscape.length > 0) {
                            maxButtons = parseInt(templateDetail.maxbuttonslandscape);
                        } else {
                            maxButtons = templateDetail.hasOwnProperty("maxbuttons") ? Number(templateDetail.maxbuttons) : -1;
                        }
                    }

                    var hideRows = false;
                    var fixedHideRows = false;
                    var pageNumber = 0;
                    var fixedPageNumber = 0;

                    // KVI Low Vision
                    if (_nex.kvi && _nex.kvi.active) {
                        maxButtons = 5;
                        buttonsPerRow = 5;
                    }

                    // pre-process buttons to insert the more button
                    self._paginateButtons(maxButtons, templateDetail);

                    // partial top is the fill method where it's an upside down pyramid
                    var modus = 0;
                    if (self.buttonfill === "partialtop") {
                        modus = (Math.round(buttonLength % buttonsPerRow)) - 1;
                        if (modus <= 0) modus = buttonsPerRow;
                    }

                    // Append a separate div with the page number
                    if (self.pagination === "carousel" && pageNumber === 0) {
                        if (!$("#pagin" + pageNumber).length) {
                            templateButtons.append("<div id='pagin" + pageNumber + "' data-pagenumber=" + pageNumber + " class='active item'></div>");
                        }
                    }

                    if (buttonStart > 0) {
                        // Append a separate div with the page number for fixed specials buttons
                        if (self.pagination === "carousel" && fixedPageNumber === 0) {
                            if (!$("#fixpagin" + fixedPageNumber).length) {
                                templateButtonsFixed.append("<div id='fixpagin" + fixedPageNumber + "' data-pagenumber=" + fixedPageNumber + " class='active item'></div>");
                            }
                        }
                    }

                    for (var i = 0; (i < self.buttons.length) ; i++) {

                        if (i < buttonStart) {
                            //This creates the rows for fixed special buttons
                            if (fixedRowCount === -1 || fixedButtonCount >= freezeItems) {
                                if ((fixedButtonCount === freezeItems) && self.pagination === "carousel") {
                                    fixedHideRows = true;
                                    fixedPageNumber++;
                                    templateButtonsFixed.append("<div id='fixpagin" + fixedPageNumber + "' data-pagenumber=" + fixedPageNumber + " class='item'></div>");
                                    $(".carousel-fixedbuttons").show();
                                }
                                if (self.pagination !== "carousel") {
                                    if (fixedRowCount === -1) {
                                        fixedRowCount++;
                                        fixedRowId = "fixedrow" + fixedRowCount;
                                        var rowVisiblity = (fixedHideRows) ? "row-hidden" : "";
                                        templateButtonsFixed.append("<div id='" + fixedRowId + "' class='row row-centered " + rowVisiblity + "' data-pagenumber=" + fixedPageNumber + " ></div>");
                                    }
                                }
                                else {
                                    fixedRowCount++;
                                    fixedButtonCount = 0;
                                    fixedRowId = "fixedrow" + fixedRowCount;
                                    $("#fixpagin" + fixedPageNumber).append("<div id='" + fixedRowId + "' class='row row-centered' data-pagenumber=" + fixedPageNumber + " ></div>");
                                }
                            }
                        }
                        else {
                            //This creates the rows
                            if ((rowCount === -1) || (buttonCount >= buttonsPerRow) || (self.buttonfill === "partialtop" && (buttonCount > modus && rowCount <= 0))) {
                                //check if we are in "partialtop" buttonfill mode, if so, put the least number of buttons up top and flow down
                                rowCount++;
                                buttonCount = 0;
                                rowId = "row" + rowCount;
                                if (self.pagination !== "carousel") {
                                    var rowVisiblity = (hideRows) ? "row-hidden" : "";
                                    templateButtons.append("<div id='" + rowId + "' class='row row-centered " + rowVisiblity + "' data-pagenumber=" + pageNumber + " ></div>");
                                }
                                else {
                                    $("#pagin" + pageNumber).append("<div id='" + rowId + "' class='row row-centered' data-pagenumber=" + pageNumber + " ></div>");
                                }
                            }
                        }

                        var buttonName = "";
                        if (i < buttonStart) {
                            buttonName = "button" + "-" + fixedRowCount + "-" + i.toString();
                        }
                        else {
                            buttonName = "button" + "-" + rowCount + "-" + i.toString();
                            if (rowCount === 0 && self.buttons[i].name !== "BLANK" && self.buttons[i].name !== "MORE") {
                                visibleButtonsFirstRow++;
                            }
                        }
                        buttonCount++;
                        var button = self.buttons[i];
                        if (!button.canShow()) {
                            continue;
                        }

                        if (!button.isDescOverrideSet) {
                            button.descriptionType = (templateDetail.hasOwnProperty("descriptiontype") && (templateDetail.descriptiontype.length > 0)) ? templateDetail.descriptiontype : "i-button";
                        }
                        button.loadButton(buttonName);

                        //populate rows with the button
                        if (button.html !== null) {
                            
                            if (i < buttonStart) {
                                fixedButtonCount++;
                                button.html.addClass("col-" + fixedButtonCount.toString());
                                button.html.appendTo('#' + fixedRowId);
                            }
                            else {
                                button.html.addClass("col-" + buttonCount.toString());
                                button.html.appendTo('#' + rowId);
                            }
                        }

                        if (button.name !== "BLANK") {
                            visibleButtons++;
                        }

                        //console.log("button.name : " + button.name);
                        //if we hit a "more" button force a new page
                        if (button.name === "MORE") {
                            pageNumber++;
                            buttonCount = buttonsPerRow; // make sure the next time through the loop it creates a new row
                            //button.html.removeClass("right carousel-control");
                            //if (self.pagination === "carousel") {
                            //	button.html.addClass("right carousel-control");
                            //}
                            //console.log("MORE BUTTON DETECTED, NEW PAGE " + pageNumber);
                            hideRows = true;    						
                            self.pages_topindex = pageNumber;

                            if (self.pagination === "carousel") {
                                if (i < self.buttons.length - 1) {
                                    if (!$("#pagin" + pageNumber).length) {
                                        templateButtons.append("<div id='pagin" + pageNumber + "' class='item' data-pagenumber=" + pageNumber + "></div>");
                                        $(".carousel-buttons").show();

                                        if (_nex.context === "UX") {
                                            $(".carousel").on("touchstart", function (event) {
                                                try {
                                                    var xClick = event.originalEvent.touches[0].pageX;
                                                    $(this).one("touchmove", function (event) {
                                                        var xMove = event.originalEvent.touches[0].pageX;
                                                        if (Math.floor(xClick - xMove) > 10) {
                                                            $(this).carousel('next');
                                                        }
                                                        else if (Math.floor(xClick - xMove) < -10) {
                                                            $(this).carousel('prev');
                                                        }
                                                    });
                                                    $(".carousel").on("touchend", function () {
                                                        $(this).off("touchmove");
                                                    });
                                                } catch (e) {
                                                    _nex.log.logger.publishError(e);
                                                }
                                            });
                                        }

                                    }
                                }
                            }
                        }
                        else if ((self.pagination === "scroll") &&
                                    ((buttonCount) === maxButtons) &&
                                    ((i + 1) < self.buttons.length)) {
                            pageNumber++;
                            hideRows = true;
                            self.pages_topindex = pageNumber;
                        }
                    }

                    visibleButtons = visibleButtons - buttonStart;
                    $('#template').attr("data-button-count", visibleButtons.toString());
                    $('#template').attr("data-button-count-first-row", visibleButtonsFirstRow.toString());

                    self._showPage();

                    // update the menustack with the posids for mod on the current item
                    var current = self.currentItem();
                    if ((current !== null) && (current.ITEM !== undefined)) {
                        for (var m = 0; m < current.ITEM.length; m++) {
                            if (current.ITEM[m].menuid === self.currentMenu.id) {
                                self.menustack[self.menustack.length - 1].posids.push(current.ITEM[m].posid);
                            }
                        }
                    }
                }
            } else {
                var gotoSplash = (self.currentMenuId === self.startMenu);
                var templateErrorProp = $.extend(true, {}, _nex.assets.popupManager.errorPopup);
                templateErrorProp.message = _nex.assets.theme.getTextAttribute("ORDERING", "loadmenuerror", "Sorry, unable to load menu.");
                _nex.assets.popupManager.showPopup(templateErrorProp, function () {
                    if (gotoSplash) {
                        if (_nex.context === "UX") {
                            _nex.manager.cancelCurrentPhase();
                        } else {
                            _iorderfast.nav.loadContent("splash");
                        }
                    } else {
                        self.goBack();
                    }
                });
            }

            // load menu background
            if (self.currentMenu.menubg.length > 0 && !self.orderBgSet && !self.currentMenu.menubg.toLowerCase().endsWith(".swf") && _nex.context === "UX") {
                // only change the menubg if it is different
                if (self.currentMenuBg !== self.currentMenu.menubg) {
                    self.currentMenuBg = self.currentMenu.menubg;
                    // set the background-image on the #ordering target so the image is behind all content
                    if (inPreviewer()) {
                        $("#ordering").attr("style", "background-image: url('../Media.aspx?media=other/" + itemFormatting.menuImage(self.currentMenuBg) + "');");
                    } else {
                        if (_nex.context === "UX") {
                            var url = _nex.assets.theme.mediaPath() + "other/" + itemFormatting.menuImage(self.currentMenuBg);
                            $("#ordering").attr("style", "background-image: url('" + url + "');");
                        } else {
                            if (typeof self.theme.mediaRootUri !== 'undefined' && self.theme.mediaRootUri) {
                                $("#ordering").attr("style", "background-image: url('" + self.theme.mediaRootUri + "/themes/" + _iorderfast.assets.theme.id + "/media/other/" + itemFormatting.menuImage(self.currentMenuBg) + "');");
                            } else {
                                $("#ordering").attr("style", "background-image: url('themes/" + _iorderfast.assets.theme.id + "/media/other/" + itemFormatting.menuImage(self.currentMenuBg) + "');");
                            }
                        }
                    }
                }
            } else if (!self.orderBgSet){
                $("#ordering").attr("style", "background-image: none");
            }

            // update the menu stack with modifiers that are on the order
            var currentMenuStackIndex = (self.menustack.length - 1);
            //console.debug("self.currentMenu : " + JSON.stringify(self.currentMenu));
            _nex.assets.templateManager.templateLoaded(self.currentMenu);
        }

    };

    self._createMoreButton = function (templateDetail) {
        // create a new more button
        var moreButton = new _nex.assets.buttons.More();
        if (templateDetail.hasOwnProperty("morebuttonid") &&
			templateDetail.morebuttonid.length > 0) {
            moreButton.templateButtonName(templateDetail.morebuttonid);
        } else {
            //console.log("MISSING MORE BUTTON IN TEMPLATE");
        }
        return moreButton;
    };

    // Helper method to inject the 'more' button in to paginate.
    self._paginateButtons = function (maxButtons, templateDetail) {

        var buttonStart = 0;
        var maxButtonsForPaginate = 0;

        if ($('#moreforward').length > 0) {
            maxButtonsForPaginate = 1;
        }

        if (self.pagination !== "none" && self.buttons.length > maxButtons) {
            var newArray = [];
            for (var i = 0; i < self.buttons.length; i++) {
                try {
                    
                    newArray.push(self.buttons[i]);

                    if (self.buttons[i].fixed && self.buttons[i].fixed === "true") {
                        //nothing to do as fixed butttons are outside of scrolling
                        buttonStart++;
                    }
                    else {
                        // if we are at the right number of buttons, or we are on the last page, add a more button
                        if (self.pagination === "scroll") {
                            // more button is not used
                        } else if (self._paginate(i - buttonStart, self.buttons.length - buttonStart, maxButtons - maxButtonsForPaginate, self.pagination === "carousel")) {
                            newArray.push(self._createMoreButton(templateDetail));
                        }
                    }
                }
                catch (err) {
                    console.debug("Error : " + err.message);
                    return;
                }
            }
            self.buttons = newArray;
        }
    };

    // Helper for pagination.
    // ButtonsPerScreen is the number of buttons not including the 'more' button, so maxbuttons-1.
    self._paginate = function (index, buttonCount, buttonsPerScreen, useCarousel) {

        // If there aren't valid arguments passed to this method, return early.
        if (index < 0 || buttonCount < 0 || buttonsPerScreen < 0) {
            console.log("Invalid argument passed to ordering _paginate");
            return false;
        }

        // If there aren't enough buttons on the screen to merit pagination, return early.
        if (buttonCount <= buttonsPerScreen) {
            console.debug("There are less buttons than the max, so no pagination needed");
            return false;
        }

        var result = false;
        var currentButton = index + 1;
        var mod = currentButton % buttonsPerScreen;
        var buttonsLeft = buttonCount - currentButton;

        if (mod === 0 && buttonsLeft >= 1) {
            result = true;
        } else if (buttonsLeft === 0 && useCarousel) {
            result = true;
        }

        return result;
    };

    /**
     * Used by loadTemplate to show no items are currently available.
     * @memberof Ordering
     */
    self._showNoItemsPopup = function () {
        
        var errorProp = $.extend(true, {}, _nex.assets.popupManager.errorPopup);
        var popupClosed = false;
        // If there is a continue menu (and we are not already on it) then skip to that menu;
        // otherwise show an error that no buttons are available.
        if (self.currentMenu.continuemenu.length > 0 && self._checkSkipAhead()) {
            self.menustack[self.menustack.length - 1].skipped = true;
            self.loadMenu(Number(self.currentMenu.continuemenu));
        } else if (self.currentMenuId === self.startMenu) {
            // go to the splash
            errorProp.message = _nex.assets.theme.getTextAttribute("ORDERING", "noitemserrortrylater", "Sorry, no items are currently available. Please try again later.");
            _nex.assets.popupManager.showPopup(errorProp, function () {
                if (_nex.context === "UX") {
                    if (!popupClosed) {
                        popupClosed = true;
                        _nex.manager.cancelCurrentPhase();
                    }
                } else {
                    _iorderfast.nav.loadContent("splash");
                }
            });
        } else {
            // go back one menu
            errorProp.message = _nex.assets.theme.getTextAttribute("ORDERING", "noitemserror", "Sorry, no items are currently available.");
            _nex.assets.popupManager.showPopup(errorProp, function () {
                self.goBack();
            });
        }
    };

    // Helper function. Returns true if we should skip to the next menu; otherwise, false.
    self._checkSkipAhead = function () {
        var logPrefix = "Ordering.js._checkSkipAhead: ";
        if (self.currentMenu.continuemenu.length <= 0) {
            _nex.log.logger.publish(true, logPrefix + "There is no continue menu... Returning early");
            return false;
        }
        // There is extra logging in here to troubleshoot issues where menus are being skipped.
        // It could be bad menu configuration.
        var result;
        try {
            var currentMenuId = Number(self.currentMenuId);
            var continueMenuId = Number(self.currentMenu.continuemenu);
             if (currentMenuId === continueMenuId) {
                 _nex.log.logger.publish(true, logPrefix + "The current menu and the continue menu is " + currentMenuId+ ". We should not skip ahead to the continue menu because we are already on it.");
                result = false;
            } else {
                 _nex.log.logger.publish(true, logPrefix + "The current menu and the continue menu are different. We should be able to skip ahead from the current menu " + currentMenuId + " to the continue menu " + continueMenuId);
                result = true;
            }
        } catch (ex) {
            _nex.log.logger.publish(true, logPrefix +  "There was an exception checking if we can skip ahead...");
            _nex.log.logger.publish(true, logPrefix + ex);
            result = false;
        }

        _nex.log.logger.publish(true, logPrefix + "Returning " + result);
        return result;
    };

    // load each button of a template based on what is in html
    self._loadTemplateAssetButtons = function (templateDetail, templateHtml, buttons, buttonStart) {
        var buttonCount = 0;
        for (var i = 0; (i < self.buttons.length) ; i++) {
            var buttonName = "button-0-" + i.toString();

            var button = self.buttons[i];
            var buttonHtml = templateHtml.find("#" + buttonName);
            buttonHtml.show();
            if (!button.isDescOverrideSet) {
                button.descriptionType = (templateDetail.hasOwnProperty("descriptiontype") && (templateDetail.descriptiontype.length > 0)) ? templateDetail.descriptiontype : "i-button";
            }
            button.loadButton(buttonName, buttonHtml);
        }

        // hide buttons that are skipped
        var maxButtons = 0;
        var maxButtonsFound = false;
        var screenResolution = GetScreenSize();

        //check if portrait vs landscape
        if (screenResolution === 'portrait') {
            //portrait
            if (buttonStart > 0) {
                if (templateDetail.hasOwnProperty("maxbuttonsportrait") && templateDetail.maxbuttonsportrait.length > 0) {
                    maxButtons = parseInt(templateDetail.maxbuttonsportrait);
                    maxButtonsFound = true;
                } else if (templateDetail.hasOwnProperty("maxbuttons")) {
                    maxButtons = templateDetail.hasOwnProperty("maxbuttons") ? Number(templateDetail.maxbuttons) : 0;
                    maxButtonsFound = true;
                }
            } else if (templateDetail.hasOwnProperty("maxbuttons")) {
                maxButtons = templateDetail.hasOwnProperty("maxbuttons") ? Number(templateDetail.maxbuttons) : 0;
                maxButtonsFound = true;
            }
        } else {
            //landscape
            if (buttonStart > 0) {
                if (templateDetail.hasOwnProperty("maxbuttonslandscape") && templateDetail.maxbuttonslandscape.length > 0) {
                    maxButtons = parseInt(templateDetail.maxbuttonslandscape);
                    maxButtonsFound = true;
                } else if (templateDetail.hasOwnProperty("maxbuttons")) {
                    maxButtons = templateDetail.hasOwnProperty("maxbuttons") ? Number(templateDetail.maxbuttons) : 0;
                    maxButtonsFound = true;
                }
            } else if (templateDetail.hasOwnProperty("maxbuttons")) {
                maxButtons = templateDetail.hasOwnProperty("maxbuttons") ? Number(templateDetail.maxbuttons) : 0;
                maxButtonsFound = true;
            }
        }

        if (maxButtonsFound) {
            var skipped = maxButtons - buttons.length;
            if (skipped > 0) {
                for (var i = buttons.length; i <= (buttons.length + skipped) ; i++) {
                    var skipButtonName = "button-0-" + i.toString();
                    var skipButtonHtml = templateHtml.find("#" + skipButtonName);
                    skipButtonHtml.hide();
                }
            }
        }

        _nex.assets.templateManager.templateLoaded(self.currentMenu);
    };

    self._unableToLoadMenu = function () {

        var gotoSplash = (self.currentMenuId === self.startMenu);
        var templateErrorProp = $.extend(true, {}, _nex.assets.popupManager.errorPopup);
        templateErrorProp.message = "Sorry, unable to load menu.";
        _nex.assets.popupManager.showPopup(templateErrorProp, function () {
            if (gotoSplash) {
                _nex.manager.cancelCurrentPhase();
                //_iorderfast.nav.loadContent("splash"); TODO - update NEXTEP Mobile
            } else {
                self.goBack();
            }
        });
    };

    /**
     * Called when a user hits the continue button during ordering.
     * @memberof Ordering
     */
    self.gotoNextMenu = function () {

        var continueMenuId = self.startMenu;

        if ((self.currentMenu.continuemenu !== undefined) &&
                (self.currentMenu.continuemenu.toString().length > 0)) {
            continueMenuId = self.currentMenu.continuemenu;
        }

        if ((self.currentMenu.upsell !== undefined) &&
            (self.currentMenu.upsell.toLowerCase() === "true") &&
            (self.menustack[self.menustack.length - 1].posids.length === 0)) {

            if ((self.currentMenu.nothanksmenu !== undefined) &&
                (self.currentMenu.nothanksmenu.toString().length > 0)) {
                continueMenuId = self.currentMenu.nothanksmenu;
            }
        }

        self.loadMenu(continueMenuId);
    };

    // update the menu scroll index when the guest touches the "MORE" button
    self.scrollMenuUp = function () {
        self.menuScrollIndex--;
        self._showPage();
    };

    self.scrollMenu = function () {
        self.menuScrollIndex++;
        self._showPage();
    };

    // hide/show the appropriate rows based on the current scroll index
    self._showPage = function () {

        if (self.menustack && (self.menustack.length >= 1)) {
            self.menustack[self.menustack.length - 1].scrollIndex = self.menuScrollIndex;
        }

        if (self.pagination !== "carousel") {
            var rowId = 0;
            var rowHtml = $('#template').find('#buttons').find('#row' + rowId);

            while (rowHtml.length > 0) {
                if (rowHtml.data("pagenumber") === self.menuScrollIndex) {
                    rowHtml.removeClass("row-hidden");
                } else {
                    rowHtml.addClass("row-hidden");
                }
                rowId++;
                rowHtml = $('#template').find('#buttons').find('#row' + rowId);
            }

            if (self.pagination === "scroll") {
                if (self.menuScrollIndex > 0) {
                    $("#templatescrollup").removeClass("scroll-disabled");
                    $("#templatescrollup").attr("tabindex", "3");
                } else {
                    $("#templatescrollup").addClass("scroll-disabled");
                    $("#templatescrollup").attr("tabindex", "-1");
                }

                console.log("topindex: " + self.pages_topindex);
                if ((self.pages_topindex > 0) &&
                    (self.menuScrollIndex < self.pages_topindex)) {
                    $("#templatescrolldown").removeClass("scroll-disabled");
                    $("#templatescrolldown").attr("tabindex", "3");
                } else {
                    $("#templatescrolldown").addClass("scroll-disabled");
                    $("#templatescrolldown").attr("tabindex", "-1");
                }
            }
        } else {
            //console.debug("self._showPage; self.menuScrollIndex: " + self.menuScrollIndex + " ;self.pages_topindex: " + self.pages_topindex);
            if (self.menuScrollIndex > self.pages_topindex || !$("#pagin" + self.menuScrollIndex).length) {
                $('#template').find('#buttonscarousel').carousel(0);
                self.menuScrollIndex = 0;
                //$('#template').find('#buttonscarousel').carousel("next");

            }
            else {
                $('#template').find('#buttonscarousel').carousel(self.menuScrollIndex);
            }
            //$('#buttonscarousel').carousel().swipeCarousel({
            //    // low, medium or high
            //    sensitivity: 'high'
            //});
            //$('#fixedbuttonscarousel').carousel().swipeCarousel({
            //    // low, medium or high
            //    sensitivity: 'high'
            //});
        }


        self.updateControlButtons();
    };

    /**
     * @memberof Ordering
     */
    self.goBack = function () {
        self.dragalongusedat = "";
        self.dragalongbgusedat = "";
        if (self.pagination === "carousel") {
            self.menuScrollIndex = 0;
        }
        if (!self.pending) {
            if (self.menuScrollIndex > 0) {
                self.menuScrollIndex--;
                if (self.menuScrollIndex < 0) {
                    self.menuScrollIndex = 0;
                }
                self._showPage();
            } else {
                var gotoStart = false;

                if (self.menustack.length > 0) {
                    // remove current menu
                    var menuInfoObj = self.menustack.pop();
                    var index = -1;

                    // remove many modifiers/item
                    var waitForRemove = false;
                    var menuRemoved = self.menus[menuInfoObj.menuId - 1];
                    var template = _nex.assets.templateManager.findTemplate(menuRemoved.template);

                    if (template !== null) {

                        if (_nex.context === "UX") {
                            if ((!template.itemtype || template.itemtype.length === 0)) {

                                if (template.hasOwnProperty("classname") &&
                                    (template.classname.toLowerCase() === "selectmanyofnintegratedflavor")) {
                                    template.itemtype = "modifier";
                                } else {
                                    template.itemtype = "item";
                                }
                            }
                        }

                        if ((template.defaultbuttontype === "SELECTMANYMODIFIER") ||
                            (template.defaultbuttontype === "SELECTNE") ||
                            (template.defaultbuttontype === "LESSMORE") ||
                            ((template.defaultbuttontype === "SELECTONEQUANTITY") &&
                                template.hasOwnProperty("itemtype") &&
                                (template.itemtype.toLowerCase() !== "item"))) {

                            // remove all mods on the current item which is the last on the order
                            if (self.order.ITEM !== undefined) {
                                index = self.order.ITEM.length - 1;
                                waitForRemove = true;
                                self.removeMods(menuRemoved.id, index, function () {
                                    self.removePreviousMenu();
                                });
                            }

                        } else if ((template.defaultbuttontype === "SELECTMANYITEM") ||
                                    ((template.defaultbuttontype === "SELECTONEQUANTITY") &&
                                     template.hasOwnProperty("itemtype") &&
                                     (template.itemtype.toLowerCase() === "item"))) {
                            waitForRemove = true;
                            self.removeItemsByMenu(menuRemoved.id, function () {
                                self.removePreviousMenu();
                            });
                        }

                        if (!waitForRemove) {
                            self.removePreviousMenu();
                        }
                    } else {
                        gotoStart = true;
                    }
                } else {
                    gotoStart = true;
                }

                if (gotoStart) {
                    // return the start menu
                    if (self.currentMenuId !== self.startMenu) {
                        self.loadMenu(self.startMenu);
                    } else {
                        // navigate away from the ordering process
                        if (_nex.context === "UX") {
                            _nex.manager.cancelCurrentPhase();
                        } else {
                            _iorderfast.nav.loadContent('splash');
                        }
                    }
                }
            }
        }
    };

    /**
     * @memberof Ordering
     */
    self.currentItem = function () {
        var current = null;
        if ((self.order.ITEM !== undefined) &&
            (self.order.ITEM.length > 0)) {
            current = self.order.ITEM[self.order.ITEM.length - 1];
        }
        return current;
    };

    /**
     * @memberof Ordering
     */
    self.currentItemIndex = function () {
        var index = -1;
        if ((self.order.ITEM !== undefined) &&
            (self.order.ITEM.length > 0)) {
            index = (self.order.ITEM.length - 1);
        }
        return index;
    };

    /**
     * Used by buttons like SelectNE and SelectOther
     * @memberof Ordering
     */
    self.isOnCurrentItem = function (posid) {
        var found = false;
        var currentItem = self.currentItem();
        for (var i = 0; (i < currentItem.ITEM.length) && !found; i++) {
            found = (currentItem.ITEM[i].posid === posid);
        }
        return found;
    };

    /**
     * @memberof Ordering
     */
    self.over21 = function (isOver21) {
        self.order.ageVerified = isOver21; // for ux the order object has been moved
    };

    /**
     * @memberof Ordering
     */
    self.ageVerificationPrompt = function (menuId) {
        // show age verification popup
        var ageVerifyProp = $.extend(true, {}, _nex.assets.popupManager.ageVerificationPopup);
        ageVerifyProp.header = _nex.assets.theme.getTextAttribute("AGEVERIFICATION", "title", "VERIFY YOUR AGE");

        var disclaimerKioskText = _nex.assets.theme.getTextAttribute("DISCLAIMER", "alcohol", "");

        if (disclaimerKioskText) {
            ageVerifyProp.message = itemFormatting.buttonText(disclaimerKioskText);
        }
        else {
            ageVerifyProp.message = itemFormatting.buttonText(_nex.assets.theme.getFileTextAttribute("AlcoholDisclaimer", "Are you old enough to purchase alcohol?"));
        }

        ageVerifyProp.buttons[0].clickEvent = "_nex.ordering.over21(true)";
        ageVerifyProp.buttons[1].clickEvent = "_nex.ordering.over21(false)";
        _nex.assets.popupManager.showPopup(ageVerifyProp, function () {
            if (self.order.ageVerified) {
                self.loadMenu(menuId);
            }
        });
    };

    /**
     * @memberof Ordering
     */
    self.addAlcoholToOrder = function (posid, priceLevel, buttonName, nextMenu, isBundle, callback) {

        if (!self.pending) {
            // check for manager approval on alcohol
            var approvalNeeded = false;
            if (_nex.context === "UX") {
                if (_nex.manager.theme.system.ORDERREVIEW.hasOwnProperty("alcoholapprovalrequired") && _nex.manager.theme.system.ORDERREVIEW.alcoholapprovalrequired === "true") {
                    approvalNeeded = true;
                }
            }

            if (!self.order.ageVerified && !approvalNeeded) {
                // show age verification popup
                var ageVerifyProp = $.extend(true, {}, _nex.assets.popupManager.ageVerificationPopup);
                ageVerifyProp.header = _nex.assets.theme.getTextAttribute("AGEVERIFICATION", "title", "VERIFY YOUR AGE");

                var disclaimerKioskText = _nex.assets.theme.getTextAttribute("DISCLAIMER", "alcohol", "");

                if (disclaimerKioskText) {
                    ageVerifyProp.message = itemFormatting.buttonText(disclaimerKioskText);
                }
                else {
                    ageVerifyProp.message = itemFormatting.buttonText(_nex.assets.theme.getFileTextAttribute("AlcoholDisclaimer", "Are you old enough to purchase alcohol?"));
                }

                ageVerifyProp.buttons[0].clickEvent = "_nex.ordering.over21(true)";
                ageVerifyProp.buttons[1].clickEvent = "_nex.ordering.over21(false)";
                _nex.assets.popupManager.showPopup(ageVerifyProp, function () {
                    if (self.order.ageVerified) {
                        if (isBundle) {
                            self.processBundle(posid, buttonName);
                        } else {
                            self.addToOrder(posid, priceLevel, buttonName, nextMenu, callback);
                        }
                        
                    }
                });
            } else {
                if (isBundle) {
                    self.processBundle(posid, buttonName);
                } else {
                    self.addToOrder(posid, priceLevel, buttonName, nextMenu, callback);
                }
            }
        }
    };

    /**
     * @memberof Ordering
     */
    self.allergyCartWarningVerify = function (posid, verified) {
        if (self.allergyCartWarningItem === posid) {
            self.allergyCartWarningVerified = verified;
        }
        _nex.assets.popupManager.removePopupPersistant(_nex.assets.popupManager.yesNoDismissPopup.name);
    };


    /**
     * @memberof Ordering
     */
    self.allergyCartWarningCheck = function (posid, buttonName, callback) {
        // if allergies enabled, allergy cart warning enabled, and user has not dismissed allergy prompt for this order
        if (_nex.assets.theme.system.enableallergies &&
            _nex.assets.theme.system.enableallergies.toLowerCase() == 'true' &&
            _nex.assets.theme.system.enableallergiescartwarning &&
            _nex.assets.theme.system.enableallergiescartwarning.toLowerCase() == 'true' &&
            !self.allergyCartWarningDismissed) {
            // grab allergies, if user does not have allergies configured exit
            var allergies = [];
            if (_nex.context === 'UX') {
                if (_nex.orderManager.currentOrder.customer && _nex.orderManager.currentOrder.customer.ALLERGY) {
                    allergies = (Array.isArray(_nex.orderManager.currentOrder.customer.ALLERGY)) ? _nex.orderManager.currentOrder.customer.ALLERGY : new Array(_nex.orderManager.currentOrder.customer.ALLERGY);
                }
            } else {
                allergies = _iorderfast.customer.allergies();
            }

            if (allergies.length === 0) {
                return;
            }

            // if not verifying this item or it has not been verified yet, check for prompt
            if (self.allergyCartWarningItem !== posid ||
                self.allergyCartWarningVerified === false) {
                var allergyMatch = false;

                // modifiers call addtoorder to both add and remove items. Check the state and result to figure out if we are actually adding an allergen.
                var modifierButton = false;
                var button = $("#" + buttonName);
                if (button.length > 0) {
                    var itemType = button.data("item-type");
                    if (itemType === "modifier") {
                        // if removing a modifier, skip running the check
                        if (button.data("state") === "down") {
                            return;
                        }
                    }
                }

                // Check if we're passing in an array due to add with mods
                var posids = [];
                if (Array.isArray(posid)) {
                    for (var i = 0; i < posid.length; i++) {
                        posids.push(posid[i]);
                    }
                }
                else {
                    posids.push(posid);
                }

                // loop through all posids for allergy matches
                for (var i = 0; i < posids.length; i++) {
                    var item = _nex.assets.theme.itemByPosid(posid);

                    // build list of additional items from 
                    var recipeItems = [];
                    if (item && item.RECIPE) {
                        var recipesArray = [];
                        var recipes = item.RECIPE;

                        if (!Array.isArray(item.RECIPE)) {
                            recipesArray.push(recipes);
                        }
                        else {
                            recipesArray = recipes;
                        }

                        for (var ri = 0; ri < recipesArray.length; ri++) {
                            var recipeItem = _nex.assets.theme.itemByPosid(recipesArray[ri].posid);
                            if (recipeItem) {
                                //verify that the recipe item is available
                                if (self.theme.itemIsAvailable(recipeItem.posid)) {
                                    recipeItems.push(recipeItem);
                                }
                            }
                        }
                    }

                    // check each allergy the customer has configured on item + recipe items
                    for (var j = 0; j < allergies.length; j++) {
                        var allergyAttribute = _nex.assets.theme.findItemAttribute(item, allergies[j].name);
                        if ((allergyAttribute !== null) &&
                            (allergyAttribute.value.toLowerCase() === "allergy")) {
                            allergyMatch = true;
                        }
                        for (var k = 0; k < recipeItems.length; k++) {
                            allergyAttribute = _nex.assets.theme.findItemAttribute(recipeItems[k], allergies[j].name);
                            if ((allergyAttribute !== null) &&
                                (allergyAttribute.value.toLowerCase() === "allergy")) {
                                allergyMatch = true;
                            }
                        }
                    }
                }

                //prompt and cancel out if allergy found
                if (allergyMatch) {
                    self.allergyCartWarningPrompt(posid, function () {
                        // If user responded to add the item
                        if (self.allergyCartWarningVerified) {
                            callback();
                        }
                    });
                    return true;
                }
            }
        }
    }

    /**
     * @memberof Ordering
     */
    self.allergyCartWarningPrompt = function (posid, callback) {
        try {
            self.allergyCartWarningItem = posid;
            self.allergyCartWarningVerified = false;
            // display a popup to notify item contains selected allergen the guest has marked
            var allergyCartWarningPrompt = $.extend(true, {}, _nex.assets.popupManager.yesNoDismissPopup);

            allergyCartWarningPrompt.header = self.theme.getTextAttribute("ALLERGIES", "allergycartwarningheader", "Warning!");
            allergyCartWarningPrompt.message = self.theme.getTextAttribute("ALLERGIES", "allergycartwarningmessage", "This item contains ingredients that conflict with your preferences. Would you like to continue?");
            
            allergyCartWarningPrompt.buttons[0].text = self.theme.getTextAttribute("ALLERGIES", "allergycartwarningdismiss", "Yes, Don't Show Again");
            allergyCartWarningPrompt.buttons[0].clickEvent = "_nex.ordering.allergyCartWarningDismissed = true;_nex.ordering.allergyCartWarningVerify('" + posid + "', true);";
            allergyCartWarningPrompt.buttons[1].text = self.theme.getTextAttribute("ALLERGIES", "allergycartwarningyes", "Yes");
            allergyCartWarningPrompt.buttons[1].clickEvent = "_nex.ordering.allergyCartWarningDismissed = false;_nex.ordering.allergyCartWarningVerify('" + posid + "', true);";
            allergyCartWarningPrompt.buttons[2].text = self.theme.getTextAttribute("ALLERGIES", "allergycartwarningno", "No");
            allergyCartWarningPrompt.buttons[2].clickEvent = "_nex.ordering.allergyCartWarningDismissed = false;_nex.ordering.allergyCartWarningVerify('" + posid + "', false);";

            _nex.assets.popupManager.makePopupPersistant(allergyCartWarningPrompt.name);
            _nex.assets.popupManager.showPopup(allergyCartWarningPrompt, callback);
        } catch (e) {
            _nex.log.logger.publishError(e);
        }
    };

    self.checkAlcoholLimit = function () {
        var alcoholCount = self.alcoholCount();

        self.alcoholEnabled = (alcoholCount < _nex.assets.theme.alcoholLimit) && _nex.assets.theme.alcoholEnabled;

        return self.alcoholEnabled;
    };

    self.alcoholCount = function () {

        var alcoholCount = 0;

        if (self.order.hasOwnProperty("ITEM")) {

            for (var i = 0; i < self.order.ITEM.length; i++) {
                if ((self.order.ITEM[i].alcoholflag && self.order.ITEM[i].alcoholflag.toLowerCase() === "true")) {
                    alcoholCount += Number(self.order.ITEM[i].quantity);
                }
            }
        }

        return alcoholCount;
    };

    /**
     * @memberof Ordering
     */
    self.menuDiscountVerify = function (isVerified) {
        self.order.menuDiscountVerified = isVerified; // for ux the order object has been moved
    };

    /**
     * @memberof Ordering
     */
    self.menuDiscountVerificationPrompt = function (menuId, discountId, buttonNumber) {
        try{
            // show menu discount verification popup
            var menuDiscountVerifyPrompt = $.extend(true, {}, _nex.assets.popupManager.menuDiscountVerificationPopup);

            menuDiscountVerifyPrompt.message = self.theme.getTextAttribute("MENUDISCOUNTVERIFICATION", "defaultMsg", "You will have to verify that you qualify for the current menu discount at the register");

            var currentMenuButtonArray = [];
            if (self.currentMenu.MENUITEM) {
                currentMenuButtonArray = objectToArray(self.currentMenu.MENUITEM);
            }

            currentMenuButtonArray.forEach(function (menuItem) {
                if (menuItem.buttonnumber === buttonNumber) {
                    menuDiscountVerifyPrompt.message = itemFormatting.buttonText(_nex.assets.theme.itemTextByType(menuItem["MENUBUTTON"], "DISCOUNTTEXT"));
                    return;
                }
            });

            menuDiscountVerifyPrompt.buttons[0].clickEvent = "_nex.ordering.menuDiscountVerify(true)";
            menuDiscountVerifyPrompt.buttons[1].clickEvent = "_nex.ordering.menuDiscountVerify(false)";
            _nex.assets.popupManager.showPopup(menuDiscountVerifyPrompt, function () {
                if (self.order.menuDiscountVerified) {
                    _nex.orderManager.currentOrder.currentMenuDiscount = discountId;
                    self.loadMenu(menuId);
                }
            });
        } catch (e) {
            _nex.log.logger.publishError(e);
        }
    };

    /**
     * @memberof Ordering
     */
    self.loadDragALong = function (templateName) {

        try {
            self.orderBgSet = false;
            var templateDetail = _nex.assets.templateManager.findTemplate(templateName);
            if ((templateDetail !== null) &&
                templateDetail.hasOwnProperty("displaydragalong") &&
                (templateDetail.displaydragalong.toString().toLowerCase() == "true") &&
                (self.dragalongtext.length > 0)) {

                if (self.dragalongusedat === templateName) {
                    self.dragalongusedat = "";
                } else {
                    self.dragalongusedat = templateName;
                }

                // create an ad target
                $('#template').append("<div id='dragalong' tabindex='1'></div>");
                var dragalongTarget = $('#template').find('#dragalong');
                if (self.dragalongmedia !== null) {
                    if (_nex.context === "UX") {
                        if (inPreviewer()) {
                            var url = "../Media.aspx?media=banners/" + self.dragalongmedia;
                            dragalongTarget.attr("style", "background-image: url('" + url + "');");
                        } else {
                            var url = self.theme.mediaRootUri;
                            if (self.theme.mediaRootUri.toLowerCase().indexOf(self.theme.id.toLowerCase()) === -1) {
                                url += "/" + self.theme.id;
                            }
                            url += "/media/banners/" + self.dragalongmedia;
                            dragalongTarget.attr("style", "background-image: url('" + url + "');");
                        }
                    } else {
                        if (typeof self.theme.mediaRootUri !== 'undefined' && self.theme.mediaRootUri) {
                            dragalongTarget.attr("style", "background-image: url('" + self.theme.mediaRootUri + "/themes/" + _iorderfast.assets.theme.id + "/media/banners/" + self.dragalongmedia + "');");
                        } else {
                            dragalongTarget.attr("style", "background-image: url('themes/" + _iorderfast.assets.theme.id + "/media/banners/" + self.dragalongmedia + "');");
                        }
                    }
                }

                dragalongTarget.append("<div id='dragalongtext'>" + self.dragalongtext + "</div>");
                dragalongTarget.append("<div id='dragalongdesc'>" + self.dragalongdesc + "</div>");

                var classNames = "dragalong";
                if (templateName !== undefined) {
                    classNames += " " + templateName.replace(/ /g, "-") + "-dragalong";
                }
                dragalongTarget.attr("class", classNames);

                $('#template').append(dragalongTarget);
            }


            if (templateDetail !== null && templateDetail.hasOwnProperty("usedragalongbg") &&
                templateDetail.usedragalongbg.toString().length > 0) {

                // usedragalongbg defines if the the drage along bg image will be used for the 
                //header/background or both. creates a dedicated div for eacn that can be moved around as needed
                if (self.dragalongbgusedat === templateName) {
                    self.dragalongbgusedat = "";
                } else {
                    self.dragalongbgusedat = templateName;
                }

                var menuHeaderImage = self.dragalongImage;
                if (self.dragalongBackgroundImage && self.dragalongBackgroundImage.length > 0) {
                    menuHeaderImage = self.dragalongBackgroundImage;
                }

                var headerSet = false;
                var bgSet = false;

                if (menuHeaderImage && menuHeaderImage.length > 0 && !menuHeaderImage.toLowerCase().endsWith(".swf")) {

                    var imageUrl = "";
                    if (inPreviewer() && _nex.context !== "mobileApp") {
                        imageStyle = "background-image: url('../Media.aspx?media=images/" + itemFormatting.menuImage(menuHeaderImage) + "');";
                    } else {
                        if (_nex.context === "UX") {
                            var url = _nex.assets.theme.mediaPath() + "images/" + itemFormatting.menuImage(menuHeaderImage);
                            imageStyle = "background-image: url('" + url + "');";
                        } else {
                            if (typeof self.theme.mediaRootUri !== 'undefined' && self.theme.mediaRootUri) {
                                imageStyle = "background-image: url('" + self.theme.mediaRootUri + "/themes/" + _iorderfast.assets.theme.id + "/media/images/" + itemFormatting.menuImage(menuHeaderImage) + "');";
                            } else {
                                imageStyle = "background-image: url('themes/" + _iorderfast.assets.theme.id + "/media/images/" + itemFormatting.menuImage(menuHeaderImage) + "');";
                            }  
                        }
                    }

                    if (templateDetail.usedragalongbg.toLowerCase() === "both" || templateDetail.usedragalongbg.toLowerCase() === "header") {
                        headerSet = true;
                        $('#menu-header').attr("style", imageStyle);
                    }
                    if (templateDetail.usedragalongbg.toLowerCase() === "both" || templateDetail.usedragalongbg.toLowerCase() === "background") {
                        bgSet = true;
                        $('#ordering').attr("style", imageStyle);
                        self.orderBgSet = true;
                    }
                }
            }
            else {
                //clear the drag along bg if the use is not set. 
                $('#menu-header').attr("style", "");
                $('#ordering').attr("style", "");
                self.currentMenuBg = "";
            }

        } catch (e) {
            _nex.log.logger.publishError(e);
        }
    };

    /**
     * @memberof Ordering
     */
    self.setDragALong = function (buttonName, callback) {

        var templateDetail = _nex.assets.templateManager.findTemplate(self.currentMenu.template);
        if (self.dragalongusedat ==="" &&
            (templateDetail !== null) &&
            templateDetail.hasOwnProperty("setdragalong") &&
            (templateDetail.setdragalong.toString().toLowerCase() == "true") &&
            (buttonName !== undefined)) {
            var buttonNameParts = buttonName.split('-');
            if (buttonNameParts.length >= 3) {
                var buttonIndex = Number(buttonNameParts[2]);
                var buttonObj = self.buttons[buttonIndex];

                // assign the menu items to the next menu
                if (buttonObj !== null) {
                    self.dragalongtext = buttonObj.buttonText();
                    self.dragalongdesc = buttonObj.descriptionText();
                    self.dragalongmedia = buttonObj.image();
                    // console.log("drag-a-long text: " + self.dragalongtext);
                }
            }
        }

        if (self.dragalongbgusedat === "" &&
           (templateDetail !== null) &&
           templateDetail.hasOwnProperty("setdragalongbg") &&
           (templateDetail.setdragalongbg.toString().toLowerCase() == "true") &&
           (buttonName !== undefined)) {
            var buttonNameParts = buttonName.split('-');
            if (buttonNameParts.length >= 3) {
                var buttonIndex = Number(buttonNameParts[2]);
                var buttonObj = self.buttons[buttonIndex];

                // assign the menu items to the next menu
                if (buttonObj !== null) {
                    self.dragalongImage = buttonObj.image();
                    self.dragalongBackgroundImage = buttonObj.bgimage();
                }
            }
        }
    };

    /**
     * @memberof Ordering
     */
    self.sortButtonTextOrder = function (item1, item2) {
        if (item1.hasOwnProperty("sortvalue") && item2.hasOwnProperty("sortvalue")) {
            var sortValue1 = item1.sortvalue;
            var sortValue2 = item2.sortvalue;

            // if both sort values are numbers then cast values to a number so they sort correctly
            if (!isNaN(sortValue1) && !isNaN(sortValue2)) {
                sortValue1 = Number(sortValue1);
                sortValue2 = Number(sortValue2);
            }

            if (sortValue1 < sortValue2) {
                return -1;
            } else if (sortValue1 > sortValue2) {
                return 1;
            } else {
                return 0;
            }
        } else {
            return -1; // not sorted
        }
    };

    /**
     * @memberof Ordering
     */
    self.getButtonInfo = function (buttonName) {
        
        var buttonInfo = {};
        if (buttonName !== undefined) {
            var buttonNameParts = buttonName.split('-');
            if (buttonNameParts.length >= 3) {
                var buttonIndex = Number(buttonNameParts[2]);
                var buttonObj = self.buttons[buttonIndex];

                // assign the menu items to the next menu
                if (buttonObj !== null) {
                    buttonInfo = buttonObj.buttonInfo();
                }
            }
        }

        return buttonInfo;
    };

    self.addToOrderWithSuggestedMods = function (posid, priceLevel, buttonName, nextMenu) {
        var currentItem = "";
        var addedMods = false;
        if (_nex.context === "UX") {
            currentItem = _nex.orderManager.currentOrder.currentItem();
        } else {
            currentItem = self.currentItem();
        }

        if (currentItem) {
            var currentItemWithSuggested = _nex.assets.theme.itemByPosid(currentItem.posid);
            var suggestedArray = [];
            var posids = [];
            var suggesteds = currentItemWithSuggested.SUGGESTED;

            if (suggesteds) {
                if (!Array.isArray(suggesteds)) {
                    suggestedArray.push(suggesteds);
                }
                else {
                    suggestedArray = suggesteds;
                }

                for (var si = 0; si < suggestedArray.length; si++) {
                    var suggestedItem = _nex.assets.theme.itemByPosid(suggestedArray[si].posid);
                    if (suggestedItem) {
                        //verify that the suggested item is available
                        if (self.theme.itemIsAvailable(suggestedItem.posid)) {
                            posids.push(suggestedItem.posid);
                            addedMods = true;
                        }
                    }
                }

                if (!addedMods) {
                    self.addToOrder(posid, priceLevel, buttonName, nextMenu);
                } else {
                    self.addToOrder(posids, priceLevel, buttonName, nextMenu);
                }
            } else {
                if (!addedMods) {
                    self.addToOrder(posid, priceLevel, buttonName, nextMenu);
                }
            }
        }
    };

    self.addToOrderWithQuantity = function (posid, priceLevel, buttonName, nextMenu, callback) {
        var popup = $.extend(true, {}, _nex.assets.popupManager.quantityPopup);

        popup.message = _nex.assets.theme.getTextAttribute("QUANTITY", "title", "How many would you like?");

        _nex.ordering.quantitySelected = "1"; // default quantity; if the popup html doesn't exist this is the fallback value
        // Bind methods to call when they hit the buttons.
        for (var i = 1; i <= 9; i++) {
            var button = {
                id: "btnQty" + i,
                text: i.toString(),
                clickEvent: "_nex.ordering.quantitySelected = '" + i.toString() + "';"
            };
            popup.buttons.push(button);
        }

        _nex.assets.popupManager.showPopup(popup, function () {
            if (_nex.context === "UX") {
                self.addToOrder(posid, priceLevel, buttonName, nextMenu, callback, false, undefined, undefined, _nex.ordering.quantitySelected);
            } else {
                self.addToOrder(posid, priceLevel, buttonName, nextMenu, callback, false, _nex.ordering.quantitySelected);
            }
        });
    };

    /**
     * @memberof Ordering
     */
    self.addManyModifier = function (posid, priceLevel, buttonName, callback) {
        if (self.pending) {
            console.warn("ordering.js.addManyModifier returning early");
            return;
        }

        // Allergy check for adding modifier to item
        if (_nex.ordering.allergyCartWarningCheck(posid, buttonName, function () {
            self.addManyModifier(posid, priceLevel, buttonName, callback);
            _nex.ordering.allergyCartWarningItem = null;
        })) {
            return;
        }

        var button = $("#" + buttonName);
        if (button.length > 0) {

            var buttonNameParts = buttonName.split('-');
            var buttonIndex = Number(buttonNameParts[2]);
            var buttonObj = self.buttons[buttonIndex];

            var itemType = button.data("item-type");
            if (itemType === "modifier") {
                self.addToOrder(posid, priceLevel, buttonName, undefined, callback);
            } else {
                if (button.data("state") === "up") {
                    self.addToOrder(posid, priceLevel, buttonName, undefined, callback);
                } else {
                    self.removeFromOrder(posid, callback);
                }
            }

            var checkMark = button.find('#check');

            if (button.data("state") === "up") {
                button.data("state", "down");
                button.addClass("button-down-state");
                if (checkMark.length > 0) {
                    checkMark.removeClass("button-many-unselected");
                    checkMark.addClass("button-many-selected");
                }
            } else {
                button.data("state", "up");
                button.removeClass("button-down-state");
                if (checkMark.length > 0) {
                    checkMark.removeClass("button-many-selected");
                    checkMark.addClass("button-many-unselected");
                }
            }

            buttonObj.update();
        }
    };

    self.deselectModifierButton = function (buttonName) {

        try {
            var button = $("#" + buttonName);

            if (button.length > 0) {

                var buttonNameParts = buttonName.split('-');
                var buttonIndex = Number(buttonNameParts[2]);
                var buttonObj = self.buttons[buttonIndex];
                var itemType = button.data("item-type");

                if (itemType === "modifier" && buttonObj.activeSubButton) {
                    buttonObj.activeSubButton.click();
                }
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
        }
    };

    /**
     * Called from LessMore and SelectNE buttons right when the user clicks.
     * @memberof Ordering
     */
    self.updateMultiState = function (posid, priceLevel, buttonName, event, callback) {
        //console.log("updateMultiState - posid: " + posid + "; priceLevel: " + priceLevel + "; button: " + buttonName);
        refreshOrderTimer();
        if ((event !== null) && (event.stopPropagation !== undefined)) event.stopPropagation();

        // Allergy check for adding modifier to item
        if (_nex.ordering.allergyCartWarningCheck(posid, buttonName, function () {
            self.updateMultiState(posid, priceLevel, buttonName, event, callback);
            _nex.ordering.allergyCartWarningItem = null;
        })) {
            return;
        }

        var buttonNameParts = buttonName.split('-');
        if (buttonNameParts.length >= 3) {
            var buttonIndex = Number(buttonNameParts[2]);
            var buttonHtml = $("#" + buttonName);
            var buttonObj = self.buttons[buttonIndex];

            if (buttonHtml.data("active-posid") !== posid) {
                self.substituteModifier(buttonObj, buttonIndex, posid, priceLevel, undefined, undefined, undefined, callback);
            }

            buttonObj.click(posid, priceLevel, buttonName);
        }
    };

    self.processBundle = function (posids, buttonName, callback) {
        try {
            if (self.pending) {
                console.warn("ordering.js.processBundle returning early");
                return;
            }

            var posIds = [];
            posIds = posids.split(",");

            var button = $("#" + buttonName);
            if (button.length > 0) {
                if (button.data("state") === "up") {
                    self.addToOrder(posIds, undefined, buttonName, undefined, callback, undefined, undefined, undefined, undefined, true);
                } else {
                    self.removeFromOrder(posIds, callback);
                }

                if (button.data("state") === "up") {
                    button.data("state", "down");
                    button.removeClass("bundle-unselected");
                    button.addClass("bundle-selected");
                } else {
                    button.data("state", "up");
                    button.removeClass("bundle-selected");
                    button.addClass("bundle-unselected");
                }
            }
        }
        catch (e) {
            _nex.log.logger.publishError(e);
        }
    };

    /**
     * Set special instructions on a specific item.
     * @memberof Ordering
     */
    self.updateComment = function (orderItemIndex, comment) {
        if (_nex.context === "UX") {
            _nex.communication.send(new _nex.commands.UpdateComment(orderItemIndex, comment), function (result) {
                if (result.responseReceived === "true") {
                    $("input[name='specialins" + orderItemIndex + "']").val(_nex.keyboard.keypad.data);
                }
            }, "UPDATECOMMENTRESPONSE");
        } else {
            _iorderfast.command.send(new _nex.commands.UpdateComment(orderItemIndex, comment), function (data) {
                var result = JSON.parse(data);
                //if (result.success === "true") {
                //}
            });
        }
        
    };

    /**
     * @memberof Ordering
     */
    self.getAvailableFilteredMenuItems = function (filterAtributesList, itemClassId, buttonItemType, priceLevel, selectRecipe, selectSuggested) {

        var items = [];
        var startingItems = _nex.assets.theme.items;

        if (!priceLevel) {
            priceLevel = "";
        }

        //console.log("class id: " + itemClassId + "; attr list: " + filterAtributesList.length + ", priceLevel: " + priceLevel.toString() + ", selectRecipe " + selectRecipe.toString() + ", selectSuggested: " + selectSuggested.toString());

        if (selectRecipe || selectSuggested) {

            var currentItem = "";
            if (_nex.context === "UX") {
                currentItem = _nex.orderManager.currentOrder.currentItem();
            } else {
                currentItem = self.currentItem();
            }
            if (currentItem) {

                startingItems = []; // make a new array for the starting items

                if (selectRecipe) {
                    var currentItemWithRecipes = _nex.assets.theme.itemByPosid(currentItem.posid);
                    var recipesArray = [];
                    var recipes = currentItemWithRecipes.RECIPE;

                    if (recipes) {
                        if (!Array.isArray(recipes)) {
                            recipesArray.push(recipes);
                        }
                        else {
                            recipesArray = recipes;
                        }

                        for (var ri = 0; ri < recipesArray.length; ri++) {
                            var recipeItem = _nex.assets.theme.itemByPosid(recipesArray[ri].posid);
                            if (recipeItem) {
                                //verify that the recipe item is available
                                if (self.theme.itemIsAvailable(recipeItem.posid)) {
                                    startingItems.push(recipeItem);
                                }
                            }
                        }
                    }
                }

                if (selectSuggested) {
                    var currentItemWithSuggested = _nex.assets.theme.itemByPosid(currentItem.posid);
                    var suggestedArray = [];
                    var suggesteds = currentItemWithSuggested.SUGGESTED;

                    if (suggesteds) {
                        if (!Array.isArray(suggesteds)) {
                            suggestedArray.push(suggesteds);
                        }
                        else {
                            suggestedArray = suggesteds;
                        }

                        for (var si = 0; si < suggestedArray.length; si++) {
                            var suggestedItem = _nex.assets.theme.itemByPosid(suggestedArray[si].posid);
                            if (suggestedItem) {
                                //verify that the suggested item is available
                                if (self.theme.itemIsAvailable(suggestedItem.posid)) {
                                    startingItems.push(suggestedItem);
                                }
                            }
                        }
                    }
                }
            }
            else {
                console.log("There is no current item. selectRecipe and selectSuggested menu genie options require a current item to work");
            }
        }


        if ((filterAtributesList.length > 0) || (itemClassId.length > 0)) {
            var item = {};


            //get the first filter and search for items that match it
            var filtername = "";
            var filtervalue = "";
            var filterOperator = "";
            var attributeIndex = 0;

            //console.log(filtername + "-" + filterOperator + "-" + filtervalue);

            var foundItemsList = [];

            if (itemClassId.length > 0) {
                foundItemsList = self.theme.itemsByClassId(startingItems, itemClassId);
            } else if (filterAtributesList.length > 0) {
                filtername = filterAtributesList[attributeIndex].name.toString();
                filtervalue = filterAtributesList[attributeIndex].value.toString();
                filterOperator = filterAtributesList[attributeIndex].operator;
                if (filterOperator === undefined) { filterOperator = "Equals"; }
                foundItemsList = self.theme.itemsByAttribute(startingItems, filtername, filtervalue, filterOperator);
                attributeIndex++;
            }

            //console.log("items found: " + foundItemsList.length);
            //for each item that matched  the first filter, loop through and:
            //1. compare against the rest of the filters
            //2. make sure the item is available
            for (var j = 0; j < foundItemsList.length; j++) {
                var containsAllFilters = true;

                item = foundItemsList[j];

                //make sure the itemtype matches the itemtype of the button
                if ((item.DETAIL.itemtype.toString().toLowerCase() !== buttonItemType.toLowerCase()) &&
                    (buttonItemType.length > 0)) {
                    containsAllFilters = false;
                }

                //loop through all filters or until a filter is not found for this item.
                for (var i = attributeIndex; i < filterAtributesList.length && containsAllFilters; i++) {
                    filtername = filterAtributesList[i].name;
                    filtervalue = filterAtributesList[i].value;
                    filterOperator = filterAtributesList[i].operator;
                    if (filterOperator === undefined) { filterOperator = "equals"; }

                    //console.log(filtername + "-" + filterOperator + "-" + filtervalue);

                    var attr = self.theme.findItemAttribute(item, filtername);
                    if (attr === null) {
                        containsAllFilters = false;
                    }
                    else {
                        if (filterOperator.toLowerCase() === "equals") {
                            if (attr.value !== filtervalue) {
                                containsAllFilters = false;
                            }
                        }
                        else if (filterOperator.toLowerCase() === "not equal") {
                            if (attr.value === filtervalue) {
                                containsAllFilters = false;
                            }
                        }
                    }
                }

                //make sure pricelevel exists on the item if a price level exists
                if (containsAllFilters && priceLevel !== "") {
                    var priceLevelFound = false;
                    for (var p = 0; p < item.PRICELEVEL.length && !priceLevelFound; p++) {
                        priceLevelFound = (item.PRICELEVEL[p].name === priceLevel);
                    }
                    containsAllFilters = priceLevelFound;
                }

                if (containsAllFilters && self.theme.itemIsAvailable(item.posid)) {
                    items.push(item);
                }
            }

            return items;
        }
        else if (selectSuggested || selectRecipe) {
            //no other filters are being used, so just accept all startingItems from the suggested mods and recipe filter
            return startingItems;
        }

    };

    /**
     * @memberof Ordering
     */
    self.updateSubButton = function (posid, priceLevel, buttonName, quantity, event, callback) {
        //console.log("updateSubButton - posid: " + posid + "; priceLevel: " + priceLevel + "; button: " + buttonName);
        if (refreshOrderTimer) { refreshOrderTimer(); }
        if ((event !== null) && (event.stopPropagation !== undefined)) event.stopPropagation();

        var buttonNameParts = buttonName.split('-');
        if (buttonNameParts.length >= 3) {
            var buttonIndex = Number(buttonNameParts[2]);
            var buttonHtml = $("#" + buttonName);
            var buttonObj = self.buttons[buttonIndex];          
            
            if ((buttonHtml.data("active-posid") !== posid) &&
                (posid !== "")) {
                self.substituteModifier(buttonObj, buttonIndex, posid, priceLevel, buttonHtml.data("active-posid"), buttonHtml.data("active-pricelevel"), quantity, callback);
            } else if ((buttonObj.hasRecipe) &&
                      (posid !== "")) {
                self.substituteModifier(buttonObj, buttonIndex, buttonObj.noPosid(), buttonObj.noPriceLevel(), buttonHtml.data("active-posid"), buttonHtml.data("active-pricelevel"), quantity, callback);
            } else {                
                self.substituteModifier(buttonObj, buttonIndex, undefined, undefined, buttonHtml.data("active-posid"), buttonHtml.data("active-pricelevel"), quantity, callback);
            }

            // update the html
            buttonObj.update(posid, quantity);
        }
        else {
            console.log('unable to find button index');
        }
    };

    /**
     * Used by multistate buttons to update the order and pricing.
     * @memberof Ordering
     */
    self.substituteModifier = function (button, buttonIndex, posid, pricelevel, removePosid, removePriceLevel, quantity, callback) {
        if (self.pending) {
            console.warn("ordering.js.substituteModifier returning early");
            return;
        }
        self.pending = true;



        // request the pricing to be updated if the template uses included quantities
        var menu = self.currentMenu;
        var template = _nex.assets.templateManager.findTemplate(self.currentMenu.template);
        var updatePricing = ((template !== null) &&
                            template.hasOwnProperty("incquantity") &&
                            template.incquantity.toLowerCase() === "true");

        if (!updatePricing) {
            menu = undefined;
            template = undefined;
        }

        var pricedBy = _nex.assets.templateManager.templatePricedBy(self.currentMenu.template);
        quantity = quantity || 1;

        if (_nex.context === "UX") {

            //Chunk of logging to prove a guest has removed a modifier from an item
            if ((posid === undefined) && removePosid !== undefined) {
                var currentItem = _nex.orderManager.currentOrder.currentItem();
                var itemName = "";
                var itemPosId = "";
                if (currentItem) {
                    itemName = currentItem.receipttext;
                    itemPosId = currentItem.posid;
                }
                _nex.log.logger.publish(true, "ordering.js.substituteModifier: The guest is removing a modifier from the current item. Item: "+itemName+", itemposid="+itemPosId+",  removePosid (modifier)=" + removePosid + ", currentMenuId=" + self.currentMenuId);
            }

            var cmd = new _nex.commands.SubstituteModifier(posid, pricelevel, removePosid, removePriceLevel, quantity, self.currentMenuId, (self.menustack.length - 1), self.currentMenu.upsell, pricedBy, buttonIndex, button.buttonInfo(), menu, template);
            _nex.communication.send(cmd, function (result) {
                var currentItem = _nex.orderManager.currentOrder.currentItem();
                if (currentItem && currentItem.hasOwnProperty("ITEM") && currentItem.ITEM) {
                    var currentMenuStackIndex = self.menustack.length - 1;
                    self.menustack[currentMenuStackIndex].posids = []; // clear the current posids

                    for (var j = 0; j < currentItem.ITEM.length; j++) {
                        if (currentMenuStackIndex === Number(currentItem.ITEM[j].menustackindex)) {
                            self.menustack[currentMenuStackIndex].posids.push(currentItem.ITEM[j].posid);
                        }
                    }

                    //This sets a flag to prevent the button.update from executing in the next loop
                    //if we have a SelectOther button in the array.  
                    var hasSelectOther = false;
                    for (var i = 0; i < self.buttons.length; i++) {
                        if (self.buttons[i] instanceof _nex.assets.buttons.SelectOther) {
                            hasSelectOther = true;
                            break;
                        }
                    }

                    // update all the buttons for all modifiers on the current menu
                    var mods = currentItem.ITEM;
                    for (var i = 0; i < mods.length; i++) {
                        if (Number(mods[i].menuid) === self.currentMenuId) {
                            var index = Number(mods[i].buttonindex);
                            if ((index >= 0) && (self.buttons[index].html.data("active-posid") !== mods[i].posid) && !hasSelectOther) {
                               self.buttons[index].update(mods[i].posid, mods[i].modquantity);
                            }
                        }
                    }

                    for (var idx = 0; idx < self.buttons.length; idx++) {
                        if (result.includedQtyMet === "true") {
                            if ((self.buttons[idx].hasOwnProperty("showChargePrice")) && (self.buttons[idx].hasOwnProperty("isIncludedMod")) && (!self.buttons[idx].isIncludedMod())) {
                                self.buttons[idx].showChargePrice();
                            }
                        } else if (self.buttons[idx].hasOwnProperty("resetChargePrice")) {
                            self.buttons[idx].resetChargePrice();
                        }
                    };

                    self.updateControlButtons();
                    
                    self.pending = false;

                    if (callback !== undefined) {
                        if (result) {
                            console.warn("Calling callback substitutde modifier");
                            callback(result);
                        } else {
                            console.warn("Calling callback substitutde modifier without result");
                            callback();
                        }
                    }
                }
            }, "ADDTOORDERRESPONSE");

        } else {
            if (self.pendingAddToOrders !== undefined) {
                self.pendingAddToOrders++;
            }

            var cmd2 = new _nex.commands.SubstituteModifier(posid, pricelevel, removePosid, removePriceLevel, quantity.toString(), self.currentMenuId, (self.menustack.length - 1), self.currentMenu.upsell, pricedBy, buttonIndex, button.buttonInfo(), menu, template);
            _iorderfast.command.send(cmd2, function (data) {

                var result = JSON.parse(data);
                if (result.success === "true") {
                    self.order = result.ORDER;

                    self.checkAlcoholLimit();

                    var currentItem = self.currentItem();
                    var currentMenuStackIndex = self.menustack.length - 1;
                    self.menustack[currentMenuStackIndex].posids = []; // clear the current posids

                    for (var j = 0; j < currentItem.ITEM.length; j++) {
                        if (currentMenuStackIndex === Number(currentItem.ITEM[j].menustackindex)) {
                            self.menustack[currentMenuStackIndex].posids.push(currentItem.ITEM[j].posid);
                        }
                    }

                    // update order totals
                    if (self.order.subtotal !== undefined) {
                        self.totals.subtotal(currency.formatAsDollars(Number(self.order.subtotal), true));
                        self.totals.salestax(currency.formatAsDollars(0, true));
                        self.totals.salestax2(currency.formatAsDollars(0, true));
                        self.totals.salestax3(currency.formatAsDollars(0, true));
                        self.totals.salestax4(currency.formatAsDollars(0, true));
                        self.totals.deliveryfee(currency.formatAsDollars(0, true));
                        self.totals.gratuity('');
                        self.totals.amountdue(currency.formatAsDollars(0, true));
                        self.totals.discount(currency.formatAsDollars(0, true));
                    }

                    // update all the buttons for all modifiers on the current menu
                    var mods = self.currentItem().ITEM;
                    for (var i = 0; i < mods.length; i++) {
                        if (Number(mods[i].menuid) === self.currentMenuId) {
                            var index = Number(mods[i].buttonindex);
                            if ((index >= 0) && (self.buttons[index].html.data("active-posid") !== mods[i].posid)) {
                                self.buttons[index].update(mods[i].posid, mods[i].modquantity);
                            }
                        }
                    }

                    for (var idx = 0; idx < self.buttons.length; idx++) {
                        if (self.order.includedQtyMet === "true") {
                            if ((self.buttons[idx].hasOwnProperty("showChargePrice")) && (self.buttons[idx].hasOwnProperty("isIncludedMod")) && (!self.buttons[idx].isIncludedMod())) {
                                self.buttons[idx].showChargePrice();
                            }
                        } else if (self.buttons[idx].hasOwnProperty("resetChargePrice")) {
                            self.buttons[idx].resetChargePrice();
                        }
                    };


                    if (self.pendingAddToOrders !== undefined) {
                        self.pendingAddToOrders--;
                        if (self.pendingAddToOrders < 0) {
                            self.pendingAddToOrders = 0;
                        }

                        self.updateControlButtons();
                    }                    

                    self.updateReceipt();

                    if (self.orderUpdated !== undefined) {
                        self.orderUpdated();
                    }
                }
            });

            self.pending = false;

            if (callback !== undefined) {
                if (result) {
                    callback(result);
                } else {
                    callback();
                }
            }
        }// end ux vs mobile
    };

    /**
     * Called by SELECTONEQUANTITY buttons, for example.
     * @memberof Ordering
     */
    self.updateQuantityButton = function (posid, priceLevel, buttonName, event) {
        if (refreshOrderTimer) { refreshOrderTimer(); }
        if (event.stopPropagation !== undefined) event.stopPropagation();
        // We don't want to check pending here... otherwise it will break certain menus...
        self.addToOrder(posid, priceLevel, buttonName, undefined, self.doUpdateOrderQtyButtons, undefined, undefined, undefined, undefined, undefined, function () {
            var buttonNameParts = buttonName.split('-');
            if (buttonNameParts.length >= 3) {
                var buttonIndex = Number(buttonNameParts[2]);
                var buttonObj = self.buttons[buttonIndex];

                buttonObj.click(posid);
            }
        });
    };

    self.doUpdateOrderQtyButtons = function () {
        var buttons = self.buttons;
        for (var j = 0; j < buttons.length; j++) {
            if (buttons[j].name === "SELECTONEQUANTITY") {
                buttons[j].state();
            }
        }
    };

    /**
     * Called by SELECTONEQUANTITY buttons, for example, when the button is already in the down state and the minus and plus buttons are visible.
     * @memberof Ordering
     */
    self.changeQuantity = function (posid, buttonName, delta, event) {
        if (refreshOrderTimer) { refreshOrderTimer(); }
        if (event.stopPropagation !== undefined) event.stopPropagation();
            var buttonNameParts = buttonName.split('-');
            if (buttonNameParts.length >= 3) {
                var buttonIndex = Number(buttonNameParts[2]);
                var buttonObj = self.buttons[buttonIndex];

                if (!self.pending) {
                    // only pending when quantity plus the delta is greater than zero
                    // when zero the item will be removed and the pending variable will be set by that code
                    self.pending = ((buttonObj.quantity + delta) > 0);

                    // search the list from the bottom up to find the item
                    var itemIndex = -1;
                    for (var i = (self.order.ITEM.length - 1) ; (i >= 0) && (itemIndex == -1) ; i--) {
                        if (self.order.ITEM[i].posid == posid) {
                            itemIndex = self.order.ITEM[i].index; // get the item index to pass to the service to update the correct item on the order
                        }
                    }

                    buttonObj.update(delta, itemIndex);
                }
            }
    };

    /**
     * Called by SELECTNE and SELECTONEQUANTITY buttons, for example, when the button is already in the down state and the minus and plus buttons are visible.
     * @memberof Ordering
     */
    self.updateModifierQuantity = function (index, delta, posid, buttonName, callback) {

        var menu = null;
        var template = null;

        buttonName = buttonName || "";
        var buttonNameParts = buttonName.split('-');
        var buttonIndex = (buttonNameParts.length >= 3) ? Number(buttonNameParts[2]) : -1;

        //console.log("ordering.updateModifierQuantity - index: " + index.toString() + "; buttons length: " + self.buttons.length.toString() + "; buttonIndex: " + buttonIndex.toString());

        // this method is used by the SELECTONEQUANTITY and SELECTNE button types.
        if ((buttonIndex > 0) &&
            (self.buttons[buttonIndex].name === "SELECTNE")) {
            menu = self.currentMenu;
            template = _nex.assets.templateManager.findTemplate(self.currentMenu.template);
            var updatePricing = ((template !== null) &&
                                template.hasOwnProperty("incquantity") &&
                                template.incquantity.toLowerCase() === "true");

            if (!updatePricing) {
                menu = null;
                template = null;
            }
        }

        if (callback) {
            //if you are using this the callback has to call line below
            //_nex.ordering.pending = false;
            self.sendUpdateQuantity(index, delta, true, posid, callback);
        }
        else {
            self.sendUpdateQuantity(index, delta, true, posid, function () {

                // update all the buttons for all modifiers on the current menu
                if ((buttonIndex > 0) &&
                    (self.buttons[buttonIndex].hasOwnProperty("name") &&
                        (self.buttons[buttonIndex].name === "SELECTNE"))) {
                    self.buttons[buttonIndex].update(posid, self.buttons[buttonIndex].modQuantity + Number(delta));

                    // update all the buttons for all modifiers on the current menu
                    var mods = self.currentItem().ITEM;
                    if (mods) {
                        for (var i = 0; i < mods.length; i++) {
                            if (Number(mods[i].menuid) === self.currentMenuId) {
                                buttonIndex = Number(mods[i].buttonindex);
                                if ((index >= 0) && (self.buttons[buttonIndex].html.data("active-posid") !== mods[i].posid)) {
                                    self.buttons[buttonIndex].update(mods[i].posid, mods[i].modquantity);
                                }
                            }
                        }
                    }
                }

                self.pending = false;
            });
        }
    };

    /** @memberof Ordering */
    self.showDescription = function (buttonName, ibuttonId, event) {
        //if you are using a pop over and want to use a button you need to add it to the white list. This would include any tags you need EX onclick. 
        var whitelist = $.fn.tooltip.Constructor.DEFAULTS.whiteList;
        whitelist.button = ['onclick'];


        var that = self;

        // close the currently visible item description
        if (self.currentIButton !== null) {
            self.currentIButton.on('hidden.bs.popover', function () {
                that.currentIButton.removeClass("ibutton-showing");

                // remove the html from DOM
                var popover = $("#" + that.currentIButton.data("parent-button")).find(".popover");
                if (popover.length > 0) {
                    popover.remove();
                }
                var tempId = that.currentIButton.attr('id');
                that.currentIButton = null;
                if (_nex.context === "UX") {
                    that.currentPopover = null;
                }
                if (tempId !== ibuttonId) {
                    that.showDescription(buttonName, ibuttonId, event);
                }
            });
            self.currentIButton.tooltip('destroy');
            return; // this method will be called once the popover is hidden
        }

        // show the item button description
        var buttonNameParts = buttonName.split('-');
        if ((buttonNameParts.length >= 3) &&
            ((self.currentIButton === null) ||
                ((self.currentIButton !== null) && (self.currentIButton.attr('id') !== ibuttonId)))) {
            var buttonIndex = Number(buttonNameParts[2]);
            var buttonObj = self.buttons[buttonIndex];


            var hasOldIButton = $("#itemDescriptionContent").length > 0;
            var hasNewIButton = $("#popup-ibutton").length > 0;
            var useNewIButton = false;
            if (hasOldIButton && hasNewIButton) {
                //check setting
                if (_nex.assets.theme.system.USERINTERFACE.ibuttonpopup && _nex.assets.theme.system.USERINTERFACE.ibuttonpopup === 'true') {
                    useNewIButton = true;
                }
            } else if (!hasOldIButton && hasNewIButton) {
                useNewIButton = true;
            } 
            
            if (useNewIButton) {

                var itemDescription = $("#popup-ibutton").clone();
                itemDescription.css("display", "");
    
                var popup = $.extend(true, {}, _nex.assets.popupManager.iButtonPopup);
                popup.header = buttonObj.buttonText();              
                popup.description = buttonObj.descriptionText();                
                popup.item = buttonObj.item;
               
                var price = buttonObj.price();
                if (price !== 0) {
                    popup.amount = currency.formatAsDollars(price, true);
                } else {
                    popup.amount = " ";
                }

                var nextMenu = buttonObj.html.find("#nextmenu");
                if (nextMenu.length > 0) {                
                    popup.buttons[0].clickEvent = nextMenu.attr("onclick") + "; _nex.assets.popupManager.hideAllPopups()";
                } else {                   
                    popup.buttons[0].clickEvent = "";
                }

                 _nex.assets.popupManager.showPopup(popup);
              
            } else if ($("#itemDescriptionContent").length > 0) {
                var itemDescription = $("#itemDescriptionContent").clone();
                itemDescription.css("display", "");

                // get the item description
                var descText = itemDescription.find("#infoText");
                descText.empty();
                descText.append(buttonObj.descriptionText());

                var addButton = itemDescription.find("#addButton");
                if (addButton.length === 0) {
                    // if the is a nutrition button set the click event
                    var nutritionButton = itemDescription.find("#nutritionButton");
                    if (nutritionButton.length > 0) {
                        nutritionButton.attr("onclick", "_nex.ordering.showNutrition('" + buttonName + "');");
                    }
                } else {
                    // set the onclick of the addbutton to the onclick event of the parent button
                    var nextMenu = buttonObj.html.find("#nextmenu");
                    addButton.attr("onclick", nextMenu.attr("onclick"));
                }

                var nutritionInfo = itemDescription.find("#nutritionInfo");
                if (nutritionInfo.length > 0) {
                    buttonObj.loadNutrition(nutritionInfo);
                }

                // get the placement of the popover from the data-placement attribute
                var popoverPlacement = "top";

                // look for the default placement
                if ((itemDescription.data("placement") !== undefined) &&
                    (itemDescription.data("placement") !== "")) {
                    popoverPlacement = itemDescription.data("placement");
                }

                // look for placement based on size of the media
                if ((itemDescription.data("placement-media") !== undefined) &&
                    (itemDescription.data("placement-media") !== "")) {
                    try {
                        var placementMedia = itemDescription.data("placement-media");
                        // the value of placement media is JSON
                        // ex. [ {"width" : 1024, "placement" : "right"}, {"width" : 767, "placement" : "left"} ]
                        for (var i = 0; i < placementMedia.length; i++) {
                            if (placementMedia[i].width >= $(window).width()) {
                                popoverPlacement = placementMedia[i].placement;
                            }
                        }
                    } catch (e) {
                        // fail gracefully
                        console.log("Unable to parse placement-media; value: " + itemDescription.data("placement-media"));
                        console.log(e.description);
                    }
                }

                var options = {
                    content: itemDescription.html(),
                    html: true,
                    placement: popoverPlacement
                };

                self.currentIButton = $("#" + ibuttonId);

                if (_nex.context !== "UX") {
                    self.currentIButton.data("parent-button", buttonName);
                    self.currentIButton.popover(options);
                    self.currentIButton.popover("toggle");

                    self.currentIButton.addClass("ibutton-showing");
                } else {
                    if (self.currentIButton.length > 0) {
                        self.currentIButton.on('shown.bs.popover', function () {
                            self.currentPopover = $(".popover-content");
                        });
                        self.currentIButton.data("parent-button", buttonName);
                        self.currentIButton.popover(options);
                        self.currentIButton.popover("toggle");

                        self.currentIButton.addClass("ibutton-showing");

                        $(document).on("mousedown", self._popoverHitTest);

                        self.currentIButton.blur(function () {
                            if ((self.currentPopover !== null) && (self.currentPopover.data("keepshowing") !== "true") && (that.currentIButton !== null)) {
                                that.currentIButton.removeClass("ibutton-showing");
                                that.currentIButton.on('hidden.bs.popover', function () {
                                    that.currentIButton.removeClass("ibutton-showing");

                                    // remove the html from DOM
                                    var popover = $("#" + that.currentIButton.data("parent-button")).find(".popover");
                                    if (popover.length > 0) {
                                        popover.remove();
                                    }
                                    that.currentIButton = null;
                                    that.currentPopover = null;
                                });
                                $(document).off("mousedown", self._popoverHitTest);
                                self.currentIButton.popover("destroy");
                            }
                        });
                    }
                }
            }
        } else {
            self.currentIButton = null;
        }
    };

    self.executePFM = function (callback) {

        if (self.isOrderReview) {
            var logPrefix = "ordering.js.executePFM: ";

        //console.log("execute pfm...");
        var executePFM = false;
        _nex.pfmCallback = callback;

        executePFM = (self.theme.system.hasOwnProperty("ORDERREVIEW") &&
                        self.theme.system.ORDERREVIEW.hasOwnProperty("executepfm") &&
                        (self.theme.system.ORDERREVIEW.executepfm.toLowerCase() == "true"));

            if (executePFM) {
                self.showProcessingPopup(self.theme.getTextAttribute("PAYMENT", "processingorder", "Calculating Total"));

                if (_nex.context === "UX") {
                    // Send the command to calculate the total for the current order. This will take into account tax on the previous balance.
                    _nex.communication.send(new _nex.commands.CalculateTotal(_nex.orderManager.currentOrder), function (result) {
                        self.hideProcessingPopup(function () {
                            // if a response was received, update the order totals
                            if (result.responseReceived === "true") {
                                self.order.update(result, false);
                            }

                            // update the receipt. executePFM is true and the amountdue should be displayed
                            self.updateReceipt(true);

                            if (_nex.context === "UX" && _nex.manager.theme.kiosk.PAYMENTPROFILE.hasOwnProperty("touchlessskiporderreview") && _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessskiporderreview === "true") {
                                //Skip order review
                                _nex.ordering.gotoPayment();
                            } else {
                                // CalculateTotal has already been called. set updateOms to false
                                self.loadOrderReview(null, null, false);
                            }

                            // We can potentially skip calculate total at payment now since we just calculated total.
                            // always force payment to recalc if the amount is somehow off
                            if (_nex.payment && result.amountdue !== "-1.00") {
                                _nex.log.logger.publish(true, logPrefix + "Setting skipCalculateTotal to true!");
                                _nex.payment.skipCalculateTotal = true;
                            } else {
                                _nex.payment.skipCalculateTotal = false;
                            }

                        });
                    }, "ORDERTOTAL");
                } else {
                    // Send the command to calculate the total for the current order. This will take into account tax on the previous balance.
                    _iorderfast.ordering.calculateTotal(function () {
                        self.hideProcessingPopup(function () {
                            // update the receipt. executePFM is true and the amountdue should be displayed
                            self.updateReceipt(true);

                            // CalculateTotal has already been called. set updateOms to false
                            self.loadOrderReview(null, null, false);
                        });
                    }, "ORDERTOTAL");
                }
            } else {
                if (_nex.context === "UX" && _nex.manager.theme.kiosk.PAYMENTPROFILE.hasOwnProperty("touchlessskiporderreview") && _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessskiporderreview === "true") {                 
                    if (_nex.orderManager.currentOrder.ITEM.length > 0) {
                        _nex.ordering.gotoPayment();
                    } else {
                        _nex.log.logger.publish(true, logPrefix + "touchlessskiporderreview with no items on order.  Blocked advance to Payment screen.");
                    }                    
                } else {
                    self.loadOrderReview();
                }
            }
        }
    };

    // For UX, we want to see the item on the OMS when we hit order review.
    self.updateOms = function (callback) {
        // Normally we don't need to call CALCULATETOTAL... But do it anyways so we can see it on the OMS if needed.
        if (_nex.context === "UX") {
            console.log("Sending a command to force update the OMS");
            var forceUpdateOms = true;
            _nex.communication.send(new _nex.commands.CalculateTotal(_nex.orderManager.currentOrder, forceUpdateOms), function (result) {
                console.log("OMS updated");
                if (callback) {
                    callback();
                }
            }, "ORDERTOTAL");
        }
    };

    // Show teh processing popup and call a specific callback when it is hidden.
    self.showProcessingPopup = function (message, onShowCallback) {
        //console.log("ordering-showing processing popup");
        var processingPopup = $.extend(true, {}, _nex.assets.popupManager.processingPopup);
        processingPopup.message = message ? message : "Processing ...";
        if (onShowCallback) {
            processingPopup.onShowCallback = onShowCallback;
        }
        _nex.assets.popupManager.showPopup(processingPopup);
        if (_nex.utility.orderTimer) {
            _nex.utility.orderTimer.stop(true);
        }
    };

    // Hide the processing popup.
    self.hideProcessingPopup = function (callback) {
        //console.log("ordering-hiding processing popup");
        _nex.assets.popupManager.hidePopup(_nex.assets.popupManager.processingPopup, callback);
        if (_nex.utility.orderTimer) {
            _nex.utility.orderTimer.restart(true);
        }
    };

    /**
     * Called just before going to order review. The performConsolidate parameter determines
     * if the consolidation should be skipped which is a use case when updating the quantity at order review.
     * @memberof Ordering
     **/
    self.consolidateOrder = function (performConsolidate, callback) {
        if ((performConsolidate === undefined) ||
            (performConsolidate === null)) {
            performConsolidate = true;
        }

        if (_nex.context === "UX" && self.theme.consolidate && performConsolidate) {
            _nex.communication.send(new _nex.commands.ConsolidateOrder(), function (result) {
                if (result.responseReceived === "true") {
                    self.order.update(result.ORDER);
                }

                if (callback !== undefined) {
                    callback();
                }
            }, "CONSOLIDATEORDERRESPONSE");
        } else if (_nex.context !== "UX" && _iorderfast.assets.theme.consolidate && performConsolidate) {
            _iorderfast.command.send(new _nex.commands.ConsolidateOrder(), function (data) {

                var result = JSON.parse(data);
                if (result.success === "true") {
                    self.order = result.ORDER;
                }

                if (callback !== undefined) {
                    callback();
                }
            });
        } else {
            if (callback !== undefined) {
                callback();
            }
        }
    };

    /** @memberof Ordering */
    self.loadOrderReview = function (performConsolidate, callback, updateoms) {
        if (performConsolidate === undefined) {
            performConsolidate = true;
        }

        if ((updateoms === undefined) ||
            (updateoms === null)) {
            updateoms = true;
        }

        if (_nex.context === "UX") {
            _nex.previousOrders.showPopOutButton('orderreview', null, null);
        }
        else {
            _iorderfast.previousOrders.showPopOutButton('orderreview', null, null);
        }

        if (_nex.context === 'mobileApp' && !inPreviewer()) {
            window.ReactNativeWebView.postMessage(JSON.stringify({ command: "WEBVIEW_LOADED" }));
        }

        //remove class from targets on phase change to prevent css mishaps
        $('#targets').removeAttr('class');
        $('#template').removeAttr('class');
        $('#targets').addClass("order-review");
        //Add class to targets for better menu manipulation.
        $('#targets').addClass("menu-id-" + self.currentMenuId.toString());
        $('.orderusagetime').remove();
        if ((self.currentMenu.tag !== null) && (self.currentMenu.tag !== undefined) && (self.currentMenu.tag !== "")) {
            $('#targets').addClass("menu-tag-" + self.currentMenu.tag.toString());
        }

        // inject the layout to allow the UX template to have more info on how to style a particular menu
        var templateDetail = _nex.assets.templateManager.findTemplate(self.currentMenu.template);
        if (templateDetail.hasOwnProperty("layout") &&
            templateDetail.layout.length) {
            var layouts = templateDetail.layout.split(" ");
            for (var i = 0; i < layouts.length; i++) {
                if (layouts[i].length > 0) {
                    $("#targets").addClass(layouts[i]);
                }
            }
        }

        var alcoholEnabled = false;
        if (_nex.context === "UX") {
            alcoholEnabled = _nex.orderManager.currentOrder.alcoholEnabled;
        } else {
            alcoholEnabled = _iorderfast.ordering.alcoholEnabled;
        }

        if ((self.order.ITEM === undefined) ||
            (self.order.ITEM.length === 0)) {
            self.loadMenu(self.startMenu);
        } else {

            self.orderUpdated = function () {
                // this only occurs when the user is at the order review screen so do not perform the consolidate since the quantity of items are changing
                self.loadOrderReview(false);
            };

            $('#header-text').empty();
            if (_nex.context === "UX") {
                $('#header-text').append(self.theme.itemTextByType(self.currentMenu, "HEADER"));// self.currentMenu.HEADER[0].headertext : self.currentMenu.HEADER.headertext);
                $('#menuDescription').empty();
                $('#menuDescription').append(itemFormatting.buttonText(self.theme.itemTextByType(self.currentMenu, "MENUDESCRIPTION")));

                // play voiceover
                if (self.currentMenu.hasOwnProperty("voiceover") &&
                    self.currentMenu.voiceover.length > 0) {
                    _nex.assets.soundManager.playVoiceover(self.currentMenu.voiceover);
                }
            } else {
                var currentMenuHeaderText = self.theme.itemTextByType(self.currentMenu, "HEADER");
                $('#header-text').append(currentMenuHeaderText);

                if (_iorderfast.customer.isGuest() && _iorderfast.customer.pagernumber() && _iorderfast.customer.pagernumber().length > 0) {
                    var formattedMenuHeaderText = currentMenuHeaderText.replace("{TOKEN}", _iorderfast.customer.pagernumber());
                    $('#header-text').empty();
                    $('#header-text').append(formattedMenuHeaderText);
                }

                $('#menuDescription').empty();
                if (self.currentMenu.MENUDESCRIPTION.length !== 0) {
                    $('#menuDescription').append(itemFormatting.buttonText(self.theme.itemTextByType(self.currentMenu, "MENUDESCRIPTION")));
                }
            }

            //from now on, .swf files are not allowed other then empty.swf which will convert over to empty.png later when the image is pulled up
            if (self.currentMenu.menubg.length > 0 && !self.currentMenu.menubg.toLowerCase().endsWith(".swf") && _nex.context === "UX") {
                // only change the menubg if it is different
                if (self.currentMenuBg !== self.currentMenu.menubg) {
                    self.currentMenuBg = self.currentMenu.menubg;
                    // set the background-image on the #ordering target so the image is behind all content
                    if (inPreviewer()) {     
                        $("#ordering").attr("style", "background-image: url('../Media.aspx?media=other/" + self.currentMenuBg + "');");
                    } else {
                        if (_nex.context === "UX") {
                            var url = _nex.assets.theme.mediaPath() + "other/" + self.currentMenuBg;
                            $("#ordering").attr("style", "background-image: url('" + url + "');");
                        } else {
                            if (typeof self.theme.mediaRootUri !== 'undefined' && self.theme.mediaRootUri) {
                                $("#ordering").attr("style", "background-image: url('" + self.theme.mediaRootUri + "/themes/" + _iorderfast.assets.theme.id + "/media/other/" + self.currentMenuBg + "');");
                            } else {
                                $("#ordering").attr("style", "background-image: url('themes/" + _iorderfast.assets.theme.id + "/media/other/" + self.currentMenuBg + "');");
                            }  
                        }
                    }
                }
            } else {
                $("#ordering").attr("style", "background-image: none");
            }

            self.consolidateOrder(performConsolidate, function () {
                // Store the scroll position of the order review buttons for UX.
                if (_nex.context === "UX" && $('.order-review-buttons').length) {
                    self.scrollTop = $('.order-review-buttons').scrollTop();
                }

                $('#template').empty();

                self.pagination = "none";
                if (_nex.kvi && _nex.kvi.active) {
                    self.pagination = "scroll";
                } else if (_nex.context === "UX" && templateDetail.hasOwnProperty("pagination")) {
                    self.pagination = templateDetail.pagination.toLowerCase();
                }

                if (self.pagination === "scroll") {
                    $('#template').append("<div id='scrollbuttons' class='scrollbuttons' ></div>");
                    self._injectScrollButtons();
                }

                $('#template').append("<div id='buttons' class='buttons order-review-buttons' ></div>");

                if (_nex.context === "UX") {
                    self.isOrderReview = true; // set this flag so we can hide the receipt; there is probably a better place for setting this.
                } else {
                    self.loadAd(self.currentMenu.ad, self.currentMenu.template);
                }

                // load menu background
                if (self.currentMenu.menubg.length > 0 && !self.currentMenu.menubg.toLowerCase().endsWith(".swf") && _nex.context === "UX") {
                    // only change the menubg if it is different
                    if (self.currentMenuBg !== self.currentMenu.menubg) {
                        self.currentMenuBg = self.currentMenu.menubg;
                        // set the background-image on the #ordering target so the image is behind all content
                        if (_nex.context === "UX" && inPreviewer()) {
                            var url = "../Media.aspx?media=other/" + self.currentMenuBg;
                            $("#ordering").attr("style", "background-image: url('" + url + "');");
                        } else if (_nex.context === "UX") {
                            var url = _nex.assets.theme.mediaPath() + "other/" + self.currentMenuBg;
                            $("#ordering").attr("style", "background-image: url('" + url + "');");
                        } else {
                            if (typeof self.theme.mediaRootUri !== 'undefined' && self.theme.mediaRootUri) {
                                $("#ordering").attr("style", "background-image: url('" + self.theme.mediaRootUri + "/themes/" + self.theme.id + "/media/other/" + self.currentMenuBg + "');");
                            } else {
                                $("#ordering").attr("style", "background-image: url('themes/" + self.theme.id + "/media/other/" + self.currentMenuBg + "');");
                            }  
                        }

                    }
                } else {
                    $("#ordering").attr("style", "background-image: none");
                }

                if (self.order.ITEM !== undefined) {
                    
                    var orderItems = [];
                    var lastItem = null;
                    // pre-process items - remove hidden items and combine linked items
                    for (var i = 0; i < self.order.ITEM.length; i++) {
                        if (self.order.ITEM[i].hidden === "false") {
                            if ((self.order.ITEM[i].linkid.length > 0) && (lastItem !== null)) {
                                if (lastItem.ITEM === undefined) {
                                    lastItem.ITEM = [];
                                }
                                // linked items are added to the menu item
                                lastItem.ITEM.push($.extend(true, {}, self.order.ITEM[i]));

                                // add the modifiers to the last item
                                if (self.order.ITEM[i].hasOwnProperty("ITEM")) {
                                    for (var m = 0; m < self.order.ITEM[i].ITEM.length; m++) {
                                        lastItem.ITEM.push($.extend(true, {}, self.order.ITEM[i].ITEM[m]));
                                    }
                                }
                            }
                            else {
                                lastItem = $.extend(true, {}, self.order.ITEM[i]);
                                orderItems.push(lastItem);
                            }
                        }
                    }

                    var orderReviewContainer = $('#template').find('#buttons');
                    
                    var rowId = 0;
                    var buttonIndex = 0;
                    var paymentProfile = _nex.assets.theme.paymentProfile;
                    var buttonsPerRow = (self.pagination === "scroll") ? 5 : orderItems.length;//original logic
                    // new override logic
                    if (paymentProfile.orderreviewpagination && paymentProfile.orderreviewpagination !== "") {
                        self.pagination = paymentProfile.orderreviewpagination;
                        if (paymentProfile.orderreviewpagesize && paymentProfile.orderreviewpagesize !== "") {
                            buttonsPerRow = parseInt(paymentProfile.orderreviewpagesize);
                        }
                    }
                    self.pages_topindex = 0;

                    var itemQtyMax = self.theme.quantityLimit;
                    var maxItemQty = itemQtyMax;
                    var maxQtyAttr = null;

                    for (var j = 0; j < orderItems.length; j++) {

                        if (self.pagination === "scroll") {
                            if (buttonsPerRow === buttonIndex) {
                                buttonIndex = 0
                                rowId++;
                                self.pages_topindex = rowId;
                            }

                            if (buttonIndex === 0) {
                                $('#template').find('#buttons').append("<div id='row" + rowId + "' data-pagenumber=" + rowId + " ></div>")
                                orderReviewContainer = $('#template').find('#buttons').find('#row' + rowId);
                            }
                        }

                        var orderReviewItem = $('#orderreview').clone();

                        orderReviewItem.addClass('col-xs-12');  // TODO: set class in html
                        orderReviewItem.addClass('order-review-item');

                        var itemQuantity = Number(orderItems[j].quantity);
                        
                        // set quantity
                        var quantity = orderReviewItem.find('#quantity');
                        quantity.empty();
                        quantity.append(orderItems[j].quantity);

                        var minus = orderReviewItem.find("#quantMinus");
                        var plus = orderReviewItem.find("#quantPlus");
                        var remove = orderReviewItem.find("#removeCombo");
                        
                        minus.css("visibility", "visible");
                        plus.css("visibility", "visible");
                        remove.css("visibility", "hidden");
                        quantity.css("visibility", "visible");

                        var clickScript = "";
                        if (minus !== undefined) {
                            if (_nex.orderManager.currentOrder.linkedOrders && _nex.orderManager.currentOrder.linkedOrders.length > 0) {
                                minus.css("visibility", "hidden");
                            }
                            else {
                                clickScript = "_nex.ordering.updateItemQuantity(" + orderItems[j].index + ",-1, false); _nex.utility.buttonTracking.track('', '-', '" + self.currentMenuId + "', 'Review Order', 'control');";
                                if (_nex.addSound) {
                                    clickScript = _nex.addSound(clickScript);
                                }
                                minus.attr("onclick", clickScript);
                                minus.attr("aria-label", "Decrease quantity");
                            }
                        }

                        if (plus !== undefined) {
                            plus.css("visibility", "hidden");
                            if (!_nex.orderManager.currentOrder.linkedOrders || _nex.orderManager.currentOrder.linkedOrders.length < 1) {
                                itemQtyMax = self.theme.quantityLimit;
                                maxItemQty = itemQtyMax;
                                if (orderItems[j].maxqty && orderItems[j].maxqty.length > 0) {
                                    maxItemQty = Number(orderItems[j].maxqty);
                                }

                                //take the lesser for the max if set on the item
                                if (!isNaN(maxItemQty) && maxItemQty > 0) {
                                    itemQtyMax = maxItemQty;
                                }

                                if (orderItems[j].alcoholflag.toLowerCase() === "true") {
                                    if(alcoholEnabled) {
                                        clickScript = "_nex.ordering.updateItemQuantity(" + orderItems[j].index + ",1, true);_nex.utility.buttonTracking.track('', '+', '" + self.currentMenuId + "', 'Review Order', 'control');";
                                        if (_nex.addSound) {
                                            clickScript = _nex.addSound(clickScript);
                                        }
                                        plus.attr("onclick", clickScript);
                                        plus.css("visibility", "visible");
                                        plus.attr("aria-label", "Increase quantity");
                                    }
                                    else {
                                        clickScript = "_nex.ordering.updateItemQuantity(" + orderItems[j].index + ",0, true); _nex.utility.buttonTracking.track('', '+', '" + self.currentMenuId + "', 'Review Order', 'control');"; //Should the button actually show up by a theme, it will increase the quantity by 0.
                                        if(_nex.addSound) {
                                            clickScript = _nex.addSound(clickScript);
                                        }
                                        plus.attr("onclick", clickScript);
                                        //plus.css("visibility", "visible"); //Lets not control the visibility here...don't want to mess with the theme.
                                        plus.attr("aria-label", "Increase quantity");
                                    }
                                } else if (orderItems[j].iscomboitem != "1" && itemQuantity < itemQtyMax) {
                                    clickScript = "_nex.ordering.updateItemQuantity(" + orderItems[j].index + ",1, true); _nex.utility.buttonTracking.track('', '+', '" + self.currentMenuId + "', 'Review Order', 'control');";
                                    if (_nex.addSound) {
                                        clickScript = _nex.addSound(clickScript);
                                    }
                                    plus.attr("onclick", clickScript);
                                    plus.css("visibility", "visible");
                                    plus.attr("aria-label", "Increase quantity");
                                } else if (orderItems[j].iscomboitem != "1" && itemQuantity >= itemQtyMax) {
                                    clickScript = "_nex.ordering.updateItemQuantity(" + orderItems[j].index + ",0, true); _nex.utility.buttonTracking.track('', '+', '" + self.currentMenuId + "', 'Review Order', 'control');"; //Should the button actually show up by a theme, it will increase the quantity by 0.
                                    if(_nex.addSound) {
                                        clickScript = _nex.addSound(clickScript);
                                    }
                                    plus.attr("onclick", clickScript);
                                    //plus.css("visibility", "visible"); //Lets not control the visibility here...don't want to mess with the theme.
                                    plus.attr("aria-label", "Increase quantity");
                                }
                            }
                        }
                        
                        // if we have a combo item then we want to display the "Remove" button and hide the +/- buttons
                        
                        if (orderItems[j].iscomboitem !== undefined && remove !== undefined) {

                            remove.attr("style", "visibility: hidden");
                            plus.css("visibility", "visible");
                            minus.css("visibility", "visible");
                            quantity.css("visibility", "visible");

                            if (orderItems[j].iscomboitem == 1) {
                                if (_nex.orderManager.currentOrder.linkedOrders && _nex.orderManager.currentOrder.linkedOrders.length > 0) {
                                    remove.attr("style", "visibility: hidden");
                                }
                                else {
                                    clickScript = "_nex.ordering.updateItemQuantity(" + orderItems[j].index + ",-1, false); _nex.utility.buttonTracking.track('', '-', '" + self.currentMenuId + "', 'Review Order', 'control');";
                                    if (_nex.addSound) {
                                        clickScript = _nex.addSound(clickScript);
                                    }
                                    remove.attr("onclick", clickScript);
                                    remove.attr("aria-label", "Decrease quantity");

                                    //plus.detach();
                                    //minus.detach();

                                    plus.attr("style", "visibility: hidden");
                                    minus.attr("style", "visibility: hidden");
                                    quantity.attr("style", "visibility: hidden");
                                    remove.css("visibility", "visible");
                                }
                            }
                        }

                        if (orderItems[j].hasOwnProperty("custommaxqty")) {
                            if (self.checkGroupMaxQtyLimits(orderItems[j].custommaxqty)) {
                                plus.css("visibility", "hidden");
                            } else {
                                plus.css("visibility", "visible");
                            }
                        }

                        // If it is in the custom filter, do not allow us to increase or decrease the quantity.
                        if (self.hasOwnProperty("checkCustomFilter") && self.checkCustomFilter(orderItems[j].posid) && plus !== undefined) {
                            plus.css("visibility", "hidden");
                            minus.css("visibility", "hidden");
                        }

                        //set image to the theme's item image
                        var bimage = orderReviewItem.find('#bimage');
                        bimage.empty();
                        var posid = orderItems[j].posid;

                        orderReviewItem.data("posid", posid);

                        var item = _nex.assets.theme.itemByPosid(posid);
                        if (item !== null) {
                            var imageurl = item.DETAIL.image;
                            if (imageurl.length > 0) {
                                if (_nex.context === "UX" && inPreviewer()) {
                                    var url = "../Media.aspx?media=images/" + imageurl;
                                    $(bimage).css({
                                        "background-image": "url(" + url + ")"
                                    });
                                }
                                else {
                                    if (_nex.context === "UX") {
                                        $(bimage).css({
                                            "background-image": "url(themes/" + self.theme.id + "/media/images/" + imageurl + ")"
                                        });
                                    }
                                    else {
                                        if (typeof self.theme.mediaRootUri !== 'undefined' && self.theme.mediaRootUri) {
                                            $(bimage).css({
                                                "background-image": "url(" + self.theme.mediaRootUri + "/themes/" + self.theme.id + "/media/images/" + imageurl + ")"
                                            });
                                        } else {
                                            $(bimage).css({
                                                "background-image": "url(themes/" + self.theme.id + "/media/images/" + imageurl + ")"
                                            });
                                        }
                                    }
                                }
                            }
                        }
                        // set receipt text
                        var itemtext = orderReviewItem.find('#receipttext');
                        itemtext.empty();
                        itemtext.append(itemFormatting.buildItemReceiptText(orderItems[j]));

                        var modReceiptText = itemFormatting.buildModReceiptText(orderItems[j]);
                        var modtext = orderReviewItem.find('#modtext');
                        modtext.empty();
                        modtext.append(modReceiptText);
                      
                        // special instructions
                        var comment = orderReviewItem.find("#comment");
                        if (comment.length > 0) {
                            // hide the comment if the attribute 'Disable Instructions' is true
                            var item = self.theme.itemByPosid(orderItems[j].posid);
                            var disableInstruct = self.theme.findItemAttribute(item, "Disable Instructions");
                            if ((disableInstruct !== null) &&
                                (disableInstruct.value.toLowerCase() === "true")) {
                                comment.css("display", "none");
                            } else {
                                // set the comment if it exists
                                if (orderItems[j].hasOwnProperty("comment")) {
                                    comment.val(orderItems[j].comment);
                                }
                                comment.css("display", "");


                                comment.attr("name", "specialins" + orderItems[j].index);
                                if (_nex.context === "UX") {
                                    comment.attr("onclick", "_nex.ordering.popupKeyboard(" + orderItems[j].index + ");");
                                }
                                else {
                                    comment.attr("onblur", "_nex.ordering.updateComment(" + orderItems[j].index + ", this.value);");
                                    comment.attr("onkeypress", "return restrictCharacters(this, event, alphaNumOnly);");
                                }
                            }
                        }

                        // price
                        var amountDue = orderReviewItem.find('#amountdue');
                        amountDue.empty();
                        amountDue.append(currency.formatAsDollars(itemFormatting.getPrice(orderItems[j]), true));
                        if (_nex.mviReader) {
                            console.log("Order review - injecting invisible label");
                            var mviContent = '<div id="invisibleLabel' + j + '" class="invisible" aria-hidden="false" data-tabindex="2">' + itemQuantity + ' ' + itemFormatting.buttonText(orderItems[j].receipttext) + ' ' + modReceiptText + ' ' + currency.formatAsDollars(itemFormatting.getPrice(orderItems[j]), true) + ' </div>';
                            $('#template').find('#buttons').append(mviContent);
                        }

                        orderReviewContainer.append(orderReviewItem);
                        orderReviewItem = null;
                        buttonIndex++;
                    }

                    // Checks to see if the setting is turned on, then if it is on show special instructions and if off hides them for each item. 
                    if (_nex.assets.theme.system.USERINTERFACE.showspecialinstructions && _nex.assets.theme.system.USERINTERFACE.showspecialinstructions === 'true') {

                        $('input[name^="specialins"]').show();
                    }
                    else {
                        $('input[name^="specialins"]').hide();
                    }

                    // if the scroll index isn't on the first page and the item count is less than the required amount for the current index, scroll up
                    if (self.menuScrollIndex > 0 && (orderItems.length <= (buttonsPerRow * self.menuScrollIndex))) {
                        self.scrollMenuUp();
                    } else {
                        self._showPage();
                    }
                    

                    _nex.assets.templateManager.templateLoaded(self.currentMenu);

                    if (updateoms === true) {
                        self.updateOms();
                    }
                    
                }
            });

            // Restore the scroll position if applicable.
            if (self.scrollTop) {
                $('.order-review-buttons').scrollTop(self.scrollTop);
            }
        }
        if (inPreviewer() && _nex.context !== 'mobileApp') {
            var barcodeData = GenerateBarcodeData(self.order.ITEM);
            parent.document.getElementById("barcodeDataHidden").value = barcodeData;
            parent.document.getElementById("barcodePriceHidden").value = currency.formatAsDollars(self.order.totals.subtotal(), true);
            parent.document.getElementById("barcodeCaloriesHidden").value = "";
            if (_nex.nutritionData) {
                var calorieData = _nex.nutritionData.NUTRITIONDATA.filter(function (d) { return d.type == "calories" })[0];
                if (calorieData && calorieData.isfoundonallitems) {
                    parent.document.getElementById("barcodeCaloriesHidden").value = calorieData.amount;
                }
            }
            ShowHideBarcodeError(barcodeData, parent.document.getElementById("ddlBarcodeType").value);
            parent.document.getElementById("ddlBarcodeType").onchange = function () { ShowHideBarcodeError(barcodeData, parent.document.getElementById("ddlBarcodeType").value) };
        }
    };

    ShowHideBarcodeError = function (barcodeData, barcodeType) {
        if (inPreviewer() && _nex.context !== "mobileApp") {
            if (barcodeType === "39") {
                if (barcodeData.length > 15) {
                    parent.document.getElementById("lblBarcodeLengthError").style.display = "block";
                    //parent.document.getElementById("btnGenerateBarcode").disabled = true;
                }
                else {
                    parent.document.getElementById("lblBarcodeLengthError").style.display = "none";
                    //parent.document.getElementById("btnGenerateBarcode").disabled = false;
                }
                if (BarcodeContainsLower(barcodeData)) {
                    parent.document.getElementById("lblBarcodeCharError").style.display = "block";
                    //parent.document.getElementById("btnGenerateBarcode").disabled = true;
                }
                else {
                    parent.document.getElementById("lblBarcodeCharError").style.display = "none";
                    //parent.document.getElementById("btnGenerateBarcode").disabled = false;
                }
                if (parent.document.getElementById("lblBarcodeCharError").style.display === "block" || parent.document.getElementById("lblBarcodeLengthError").style.display === "block") {
                    parent.document.getElementById("btnGenerateBarcode").disabled = true;
                }
                else {
                    parent.document.getElementById("btnGenerateBarcode").disabled = false;
                }
            }
            else {
                parent.document.getElementById("btnGenerateBarcode").disabled = false;
                parent.document.getElementById("lblBarcodeLengthError").style.display = "none";
                parent.document.getElementById("lblBarcodeCharError").style.display = "none";
            }
        }
    }

    BarcodeContainsLower = function (barcodeData) {
        return barcodeData.toUpperCase() != barcodeData;
    }

    GenerateBarcodeData = function (orderItemArray) {
        var barcodeData = ""
        var barcodeItems = "";
        for (var i = 0; i < orderItemArray.length; i++) {
            var orderItem = orderItemArray[i];
            for (var t = 0; t < orderItem.quantity; t++) {
                barcodeData += orderItem.posid;
                barcodeData += ',';
                barcodeItems += orderItem.receipttext + " - ";
                if (orderItem.ITEM != undefined && orderItem.ITEM.length > 0) {
                    var mods = orderItem.ITEM;
                    for (var j = 0; j < mods.length; j++) {
                        barcodeData += mods[j].posid;
                        barcodeData += ',';

                        // priced modifiers need to be bolded
                        if (Number(mods[j].price) > 0) {
                            barcodeItems += "`!";
                        }
                        barcodeItems += mods[j].receipttext;
                        barcodeItems += ',';
                    }
                }
                if (barcodeItems.endsWith(" - "))
                    barcodeItems = barcodeItems.slice(0, -3);

                if (barcodeItems.endsWith(','))
                    barcodeItems = barcodeItems.slice(0, -1);

                barcodeItems += "[]";
            }
        }
        if (barcodeData.endsWith(','))
            barcodeData = barcodeData.slice(0, -1);

        if (barcodeData.endsWith('[]'))
            barcodeItems = barcodeItems.slice(0, -2);

        parent.document.getElementById("barcodeDataHidden").value = barcodeData;
        parent.document.getElementById("barcodeItemsHidden").value = barcodeItems;
        return barcodeData
    }

    /** @memberof Ordering */
    self.gotoOrderReview = function (callback) {
        var menuId = self.findOrderReview();
        self.loadMenu(menuId);
    };

    /** @memberof Ordering */
    self.findOrderReview = function () {
        var menuId = -1;

        for (var i = 0; (i < self.menus.length) && (menuId === -1) ; i++) {
            var template = _nex.assets.templateManager.findTemplate(self.menus[i].template);
            if ((template !== null) &&
                template.hasOwnProperty("classname") &&
                ((template.classname.toString().toLowerCase() === "orderreview") ||
                (_nex.context === "UX" && template.classname.toString().toLowerCase() === "checkout"))) {
                console.debug("Found menu for order review");
                menuId = self.menus[i].id;
            }
        }

        if (menuId === -1) {
            menuId = 1;
        }

        return menuId;
    };

    /** @memberof Ordering */
    self.findMenuByTag = function (tagName) {
        var menuId = -1;

        for (var i = 0; (i < self.menus.length) && (menuId === -1) ; i++) {
            var menu = self.menus[i];
            if (menu && menu.hasOwnProperty("tag") && menu.tag === tagName) {
                console.debug("Found menu for " + tagName);
                menuId = self.menus[i].id;
            }
        }

        if (menuId === -1) {
            menuId = 1;
        }

        return menuId;
    };


    // Updating and showing the receipt

    /** @memberof Ordering */
    self.updateReceipt = function (executePFM) {
        if (executePFM === null) {
            executePFM = false;
        }
        var receipt = $("#receipt");
        if (receipt.length > 0) {

            var pulldownScript = "";
            var isReceiptVisible = false;
            var receiptBehavior = receipt.data("receipt-behavior");
            receiptBehavior = receiptBehavior || "pulldown";
            var amount = 0;
            var updatedTotal = 0;
            var salesTax = 0;

            if (_nex.context === "UX") {
                // check if executePFM is true and use the amountdue if its available
                if (executePFM === true && self.order.totals.amountdue !== undefined) {
                    amount = correctMathError(Number(self.order.totals.amountdue()));
                }
                else if (self.order.totals.subtotal !== undefined) {
                    // default to the subtotal if available
                    amount = correctMathError(Number(self.order.totals.subtotal()));
                }
                // if the amount is valid set the updatedTotal
                if (amount !== undefined) {
                    pulldownScript = ($('#receiptItemTemplate').length > 0) ? "_nex.ordering.showPulldownReceipt()" : "";
                    updatedTotal = Number(amount);
                }
                if(executePFM === true && self.order.totals.salestax !== undefined) {
                    salesTax = correctMathError(Number(self.order.totals.salestax()));
                }
            } else {
                if (self.order.subtotal !== undefined) {
                    var subtotal = correctMathError(Number(self.order.subtotal));

                    pulldownScript = ($('#receiptItemTemplate').length > 0) ? "_iorderfast.ordering.showPulldownReceipt()" : "";
                    updatedTotal = Number(self.order.subtotal);
                }
            }

            isReceiptVisible = _nex.assets.templateManager.isReceiptVisible(self.currentMenu.template, updatedTotal);


            // Update the label, e.g TOTAL that appears above the amount.
            var txtTotalLabel = receipt.find('#txtTotalLabel');
            if (txtTotalLabel.length > 0) {
                txtTotalLabel.empty();
                txtTotalLabel.append(self.theme.getTextAttribute("ORDER", "currenttotal", "Test"));
            } 

            // Update the amount itself.
            var totalText = receipt.find('#txtTotal');
            if (totalText.length > 0) {
                totalText.empty();
                totalText.append(currency.formatAsDollars(updatedTotal, true));
            }

            var salesTaxTotal = receipt.find('#txtSalesTax');
            if (salesTaxTotal.length > 0) {
                salesTaxTotal.empty();
                salesTaxTotal.append(currency.formatAsDollars(salesTax, true));
            }

            // Update the field below, e.g. the PLUS TAX label.
            var plusTax = receipt.find('#txtPlusTax');
            if (plusTax.length > 0) {
                plusTax.empty();
                // only show the txtPlusTax element if it is styled, and has absolute positioning set.
                // otherwise, it can push the content down in ordering, and you can't see any order items.
                if ($("#txtPlusTax").css("position").toLowerCase() === 'absolute') {
                    if (self.isOrderReview && executePFM) {
                        plusTax.append(self.theme.getTextAttribute("ORDER", "includestax", "Includes tax"));
                    } else {
                        plusTax.append(self.theme.getTextAttribute("ORDER", "plustax", "Plus tax"));
                    }
                }
            }

            if (receiptBehavior.toLowerCase() === "visible") {
                // build receipt content
                var visibleReceipt = $("#visibleReceipt");
                if (visibleReceipt.length > 0) {
                    var receiptContent = self._buildReceiptContent();
                    visibleReceipt.empty();
                    visibleReceipt.append(receiptContent);
                }
            } else {
                receipt.attr("onclick", pulldownScript);
            }

            receipt.css("visibility", (isReceiptVisible) ? "visible" : "hidden");

            // set template class info
            receipt.parent().attr("class", "");
            if (typeof isOrderInStore === 'undefined' || isOrderInStore === false) {
                receipt.parent().addClass(self.currentMenu.template.replace(/ /g, "-"));
            }            
            if (self.currentTemplateClass &&
               (self.currentTemplateClass.length > 0)) {
                receipt.parent().addClass(self.currentTemplateClass);
            }
        }

        // hide the pulldown if it is visible
        if (self.pulldownVisible) {
            self.showPulldownReceipt();
        }

        // update the nutrition summary as well
        if (typeof isOrderInStore === 'undefined' || isOrderInStore === false) {
            self.updateNutritionSummary();
        }
    };

    /** @memberof Ordering */
    self.showPulldownReceipt = function () {
        if (self.isOrderReview || self.order.ITEM.length < 1) {
            return; // We don't want to show the pull down receipt on order review for UX
        }

        console.debug("showpulldownreceipt - " + self.pulldownVisible.toString());
        if (self.pulldownVisible) {
            self.pulldownVisible = false;

            var content = $("#receipt").find("receiptContent");
            if (content.length > 0) {
                content.remove();
            }

            $("#receipt").off("shown.bs.popover", function () { });
            $("#receipt").off("hide.bs.popover", function () { });
            $("#receipt").off("hidden.bs.popover", function () { });

            $("#receipt").popover("destroy");           

        } else {

            try {
                if ($("#popup-orderdetails").length > 0) {
                    console.debug("showpulldownreceipt - using popup-orderdetails");

                    var popup = $.extend(true, {}, _nex.assets.popupManager.orderDetails);
                    $("#popup-orderdetails").find("#takeover-headerText").html(_nex.assets.theme.getTextAttribute("ORDER", "orderdetailstitle", "Order Details"));
                    $("#popup-orderdetails").find("#takeover-descriptionText").html(_nex.assets.theme.getTextAttribute("ORDER", "orderdetailsmessage", ""));
                    popup.detailcontent = self._buildReceiptContent('#receipt-item-template');

                    var enableCheckoutBtn = ((self.startMenu === self.currentMenuId) &&
                        (self.order.ITEM !== undefined) &&
                        (self.order.ITEM.length > 0));

                    $("#popup-orderdetails").find("#takeover-orderBtn").removeClass().addClass("btn btn-takeover");
                    if (!enableCheckoutBtn) {
                        $("#popup-orderdetails").find("#takeover-orderBtn").addClass("disabled");
                    }

                    //Low vision - set close button text
                    if (_nex.context === "UX" && _nex.splashPhase._lowVisionMode) {
                        popup.buttons[0].text = self.theme.getTextAttribute("ORDER", "close", "Close");
                    }

                    self.orderDetailsPopup = popup;
                    self.mobileAppScanButtonCheck();
                    _nex.assets.popupManager.showPopup(popup);
                } else { //Do plain old jquery-style popover for older themes
                    console.debug("showpulldownreceipt - popup-orderdetails not found, using popover code.");

                    var receiptContent = self._buildReceiptContent();

                    var placementPosition = "bottom";
                    if ((receiptContent.data("placement-media") !== undefined) &&
                        (receiptContent.data("placement-media") !== "")) {
                        placementPosition = receiptContent.data("placement-media");
                    }

                    var options = {
                        content: $('<div>').append(receiptContent.clone()).html(),
                        html: true,
                        placement: placementPosition,
                        trigger: "focus"
                    };
                    self.pulldownVisible = true;

                    $("#receipt").popover(options);

                    $("#receipt").on("shown.bs.popover", function () {
                        self.pullDownShown();
                    });

                    $("#receipt").on("hide.bs.popover", function () {
                        self.pulldownVisible = false;
                    });

                    $("#receipt").on("hidden.bs.popover", function () {
                        window.setTimeout(function () {
                            $("#receipt").popover("destroy");
                        }, 0);
                    });

                    $("#receipt").popover("show");
                }

            } catch (e) {
                _nex.log.logger.publishError(e);
            }
   
        }
    };

    self.changeQuantityOrderDetail = function (itemIndex, receiptItemId, delta, event, force) {

        if (refreshOrderTimer) { refreshOrderTimer(); }
        if (event.stopPropagation !== undefined) event.stopPropagation();

        if (!self.pending) {
          
            if (itemIndex < 0) {
                console.debug("Cant change quantity, itemIndex is -1");
                return;
            }

            self.recid = receiptItemId;
            var itemQuantity = Number(self.order.ITEM[itemIndex].quantity);
            var confirmationPrompt = !((itemQuantity + delta) <= 0);

            _nex.ordering.updateItemQuantity(itemIndex, delta, confirmationPrompt, function () {

                //Update Quantity button
                var recBtn = $("#" + self.recid).find("#receipt-qty-txtQuantity");
                recBtn.empty();
                recBtn.append(self.order.ITEM[itemIndex].quantity);

                //Update plus button (enable/disable based on max)
                var qtyPlusButton = $("#receiptItem" + itemIndex).find("#receipt-qty-plusButton");
                var maxQuantityReached = self.orderDetailsMaxQuantityReached(self.order.ITEM[itemIndex], 1);
                if (maxQuantityReached) {
                    qtyPlusButton.addClass("receipt-qty-btn-diabled");
                } else {
                    qtyPlusButton.removeClass("receipt-qty-btn-diabled");
                }

                //Update order amount due text
                var amountDue = $("#" + self.recid).find("#receipt-item-amount");
                amountDue.empty();
                var isSingleLine = self.isSingleLineModifier();
                if (isSingleLine) {
                    amountDue.append(currency.formatAsDollars(itemFormatting.getPrice(self.order.ITEM[itemIndex]), true));
                } else {
                    amountDue.append(currency.formatAsDollars(self.order.ITEM[itemIndex].amountdue, true));
                }

                //update modifier prices
                if (self.order.ITEM[itemIndex].ITEM !== undefined) {
                    var modText = null;
                    var modAmountDue = null;

                    for (var m = 0; m < self.order.ITEM[itemIndex].ITEM.length; m++) {
                        var theMod = self.order.ITEM[itemIndex].ITEM[m];
                        var modAmountDiv = $("#" + self.recid).find("#receipt-mod-amount-" + theMod.posid);
                        modAmountDiv.empty();

                        var priceString = "";
                        if (Number(theMod.amountdue) > 0) {
                            priceString = currency.formatAsDollars(itemFormatting.getPrice(theMod), true);
                            modAmountDiv.append(priceString);
                        }
                    }
                }

                //Update order total amount
                var subTotal = 0;
                if (_nex.context === "UX") {
                    subTotal = self.order.totals.subtotal();
                } else {
                    subTotal = Number(self.order.subtotal);
                }
                var subTotalFmt = currency.formatAsDollars(subTotal, true);
                var subTotalDiv = $("#popup-orderdetails").find("#takeover-price");
                subTotalDiv.empty();
                subTotalDiv.append(subTotalFmt);

                //Update Nutrition
                var nutritionSummary = $("#popup-orderdetails").find("#nutritionInfo");
                if (nutritionSummary.length > 0) {
                    nutritionSummary.hide();
                }

                var orderNutritionData = _nex.nutritionData.NUTRITIONDATA;

                for (var i = 0; i < orderNutritionData.length; i++) {

                    var nutritionData = orderNutritionData[i];

                    var nutritionType = nutritionData.type;
                    var nutritionValue = nutritionData.valueOnly;
                    var nutritionTotalUOM = nutritionData.UOM;

                    var nutritionContainer = nutritionSummary.find("#" + nutritionType + "Container");

                    if (nutritionData.isfoundonallitems) {

                        var nutritionValueDiv = nutritionSummary.find("#" + nutritionType);
                        var nutritionUOMDiv = nutritionSummary.find("#" + nutritionType + "UOM");
                        var nutritionLabelDiv = nutritionSummary.find("#" + nutritionType + "Label");

                        if (nutritionValueDiv.length > 0) {
                            nutritionValueDiv.empty();
                            nutritionValueDiv.append(nutritionValue);

                            nutritionSummary.show(); // at least one value set, show summary div
                        }

                        if (nutritionUOMDiv.length > 0) {
                            nutritionUOMDiv.empty();
                            nutritionUOMDiv.append(nutritionTotalUOM);
                        }

                        if (nutritionLabelDiv.length > 0) {

                            var labelText = self.theme.getTextAttribute("RECEIPTTEXT", (nutritionType + "label").toLowerCase(), nutritionType);

                            nutritionLabelDiv.empty();
                            nutritionLabelDiv.append(labelText);
                        }

                        nutritionContainer.show();
                    }
                    else if (nutritionContainer.length > 0) {
                        nutritionContainer.hide();
                    }
                }

                _nex.ordering.loadTemplate();

            });

        }

    };
    
    self._buildReceiptContent = function (targetTemplateId) {

        var itemTemplateId = '#receiptItemTemplate';
        var receiptItemTextId = '#receiptItemText';
        var receiptItemAmountId = '#receiptItemAmount';
        var receiptModId = '#receiptMod';
        var receiptModTextId = "#receiptModText";
        var receiptModAmountId = "#receiptModAmount";
        var receiptQtyId = "";
        var isDetailedPopup = false;

        if (targetTemplateId !== null && targetTemplateId === '#receipt-item-template') {
            isDetailedPopup = true;
            itemTemplateId = '#receipt-item-template';
            receiptItemTextId = '#receipt-item-text';
            receiptItemAmountId = '#receipt-item-amount';
            receiptModId = '#receipt-mod';
            receiptModTextId = "#receipt-mod-text";
            receiptModAmountId = "#receipt-mod-amount";
            receiptQtyId = "#receipt-qty";
        }

        var receiptContent = $('<div id="receiptContent" class="receipt-content" ></div>');

        var pulldownReceipt = $('#pulldownReceipt');
        if ((pulldownReceipt.length > 0) &&
            (pulldownReceipt.data("placement-media") !== undefined) &&
            (pulldownReceipt.data("placement-media") !== "")) {
            receiptContent.data("placement-media", pulldownReceipt.data("placement-media"));
        }
        // build receipt text
        if (self.order.ITEM !== undefined) {

            var orderItems = [];
            var lastItem = null;
            // pre-process items - remove hidden items and combine linked items
            for (var i = 0; i < self.order.ITEM.length; i++) {
                if (self.order.ITEM[i].hidden === "false") {
                    if ((self.order.ITEM[i].linkid.length > 0) && (lastItem !== null)) {
                        if (lastItem.ITEM === undefined) {
                            lastItem.ITEM = [];
                        }
                        // linked items are added to the menu item
                        lastItem.ITEM.push($.extend(true, {}, self.order.ITEM[i]));
                    }
                    else {
                        lastItem = $.extend(true, {}, self.order.ITEM[i]);
                        orderItems.push(lastItem);
                    }
                }
            }

            if (self.orderItemTemplate === null) {
                self.orderItemTemplate = $(itemTemplateId).clone();
            }

            //If UX then the current menu must be the start menu
            var isMenuOk = _nex.context === "UX" ? (self.startMenu === self.currentMenuId) : true;
            var enableEditBtns = (!self.isOrderReview &&
                isMenuOk && 
                (self.order.ITEM !== undefined) &&
                (self.order.ITEM.length > 0) &&
                (self.orderDetailsPopupAllowQuantityEdit()));

            //Display items
            for (var j = 0; j < orderItems.length; j++) {

                var itemTemplate = self.orderItemTemplate.clone();

                var receiptItemId = "receiptItem" + j.toString();
                itemTemplate.attr("id", receiptItemId);
                // set receipt text
                var itemtext = itemTemplate.find(receiptItemTextId);
                itemtext.empty();

                if (isDetailedPopup) {
                    itemtext.append(itemFormatting.buildItemReceiptText(orderItems[j]));

                    var qtyStaticDiv = itemTemplate.find("#receipt-qty-static");
                    var qtyEditableDiv = itemTemplate.find("#receipt-qty-editable");
                    var qty = itemTemplate.find(receiptQtyId); //target & populate receipt-qty span
                    qty.empty();
                    qty.append(orderItems[j].quantity);

                    var qtyMinusButton = itemTemplate.find("#receipt-qty-minusButton");                    
                    qtyMinusButton.attr("onclick", "_nex.assets.soundManager.playButtonHit(_nex.ordering.pending); _nex.ordering.changeQuantityOrderDetail(" + j + ",'" + receiptItemId + "',-1, event);");

                    var txtQuantity = itemTemplate.find("#receipt-qty-txtQuantity");
                    txtQuantity.empty();
                    txtQuantity.append(orderItems[j].quantity);

                    var qtyPlusButton = itemTemplate.find("#receipt-qty-plusButton");
                    qtyPlusButton.attr("onclick", "_nex.assets.soundManager.playButtonHit(_nex.ordering.pending);_nex.ordering.changeQuantityOrderDetail(" + j + ",'" + receiptItemId + "',1, event);");
                    
                    var maxQuantityReached = self.orderDetailsMaxQuantityReached(orderItems[j], 1);
                    if (maxQuantityReached) {
                        qtyPlusButton.addClass("receipt-qty-btn-diabled");
                    } else {
                        qtyPlusButton.removeClass("receipt-qty-btn-diabled");
                    }
                                   
                    if (enableEditBtns) {
                        qtyStaticDiv.hide();
                        qtyEditableDiv.show();
                    } else {
                        qtyStaticDiv.show();
                        qtyEditableDiv.hide();
                    }


                } else {
                    itemtext.append(orderItems[j].quantity + "-" + itemFormatting.buildItemReceiptText(orderItems[j]));
                }

                //// price
                var amountDue = itemTemplate.find(receiptItemAmountId);
                amountDue.empty();

                var isSingleLine = self.isSingleLineModifier();
                if (isSingleLine) {
                    amountDue.append(currency.formatAsDollars(itemFormatting.getPrice(orderItems[j]), true));
                } else {
                    amountDue.append(currency.formatAsDollars(orderItems[j].amountdue, true));
                }

                var modHtmlClone = itemTemplate.find(receiptModId).clone();
                itemTemplate.find(receiptModId).remove(); // remove the original

                // add modifiers
                if (orderItems[j].ITEM !== undefined) {
                    var modText = null;
                    var modAmountDue = null;

                    for (var m = 0; m < orderItems[j].ITEM.length; m++) {

                        var modHtml = isSingleLine ? modHtmlClone : modHtmlClone.clone();
                        modHtml.attr("id", "receipt-mod-" + orderItems[j].ITEM[m].posid);

                        if (!isSingleLine || m == 0) {
                            modText = modHtml.find(receiptModTextId);
                            modText.attr("id", "receipt-mod-text-" + orderItems[j].ITEM[m].posid);
                            modText.empty();

                            if (isDetailedPopup) {
                                modText.append("<div class='receipt-mod-symbol' />");
                            } else {
                                modText.append("* ");
                            }

                            modAmountDue = modHtml.find(receiptModAmountId);
                            modAmountDue.attr("id", "receipt-mod-amount-" + orderItems[j].ITEM[m].posid);
                            modAmountDue.empty();
                        }
                        else if (isSingleLine && m > 0) {
                            modText.append(", ");
                        }

                        var priceString = "";
                        if (Number(orderItems[j].ITEM[m].amountdue) > 0) {
                            priceString = currency.formatAsDollars(itemFormatting.getPrice(orderItems[j].ITEM[m]), true);
                        }

                        if (priceString.length > 0) {
                            if (isSingleLine) {
                                //uncomment to add the price to the single line mods
                                //modText.append(priceString);
                                //modText.append(" - ");
                            }
                            else {
                                modAmountDue.append(priceString);
                            }
                        }

                        modText.append(itemFormatting.buildSingleModReceiptText(orderItems[j].ITEM[m]));

                        if (!isSingleLine || m + 1 >= orderItems[j].ITEM.length) {
                            itemTemplate.append(modHtml.clone());
                        }
                    }
                }

                if (isDetailedPopup) {
                    var subTotal = 0;
                    if (_nex.context === "UX") {
                        subTotal = self.order.totals.subtotal();
                    } else {
                        subTotal = Number(self.order.subtotal);
                    }                    
                    var subTotalFmt = currency.formatAsDollars(subTotal, true);
                    var subTotalDiv = $("#popup-orderdetails").find("#takeover-price");
                    subTotalDiv.empty();
                    subTotalDiv.append(subTotalFmt);
                }

                receiptContent.append(itemTemplate);
                itemTemplate = null;
            }
        }
       
        return isDetailedPopup ? receiptContent.html() : receiptContent;
    };

    self.isSingleLineModifier = function () {
        var singleLine = (_nex.assets.theme.system.RECEIPT.singlelinemodifiers !== undefined) ? (_nex.assets.theme.system.RECEIPT.singlelinemodifiers.toLowerCase() === "true") : false;
        return singleLine;
    };


    self.orderDetailsPopupAllowQuantityEdit = function () {            
        if (_nex.assets.theme.system.changeqtyonreceipt) { 
            return _nex.assets.theme.system.changeqtyonreceipt === 'true';
        } else {
            return false;
        }        
    };

    // Cancelling the order

    /** Shows the cancel order popup. @memberof Ordering */
    
    self.cancelOrderPrompt = function () {
        var cancelOrder = $.extend(true, {}, _nex.assets.popupManager.yesNoPopup);
        cancelOrder.message = _nex.assets.theme.getTextAttribute("ORDER", "cancelorder", "Cancel your order?");
        cancelOrder.buttons[0].clickEvent = "_nex.ordering.cancelled = true;";
        if (_nex.context === "UX") {
            cancelOrder.buttons[1].clickEvent = "_nex.ordering.cancelled = false;";
        } else {
            cancelOrder.buttons[1].clickEvent = "_nex.ordering.cancelled = false; $('#ctrl-cancel').prop('disabled', false);";
        }
        cancelOrder.voiceover = "Cancel Order.mp3"; // the default voiceover can be overridden in htmltheme.xml
        _nex.assets.popupManager.showPopup(cancelOrder, function () {
            if (_nex.ordering.cancelled) {
                _nex.ordering.cancelOrder(true);
            }
        });
    };

    self.CancelScannedOrderPrompt = function () {
        var cancelOrder = $.extend(true, {}, _nex.assets.popupManager.yesNoPopup);
        cancelOrder.message = _nex.assets.theme.getTextAttribute("ORDER", "cancelorder", "Cancel your order?");
        cancelOrder.buttons[0].clickEvent = "_nex.ordering.cancelled = true;";
        if (_nex.context === "UX") {
            cancelOrder.buttons[1].clickEvent = "_nex.ordering.cancelled = false;";
        } else {
            cancelOrder.buttons[1].clickEvent = "_nex.ordering.cancelled = false; $('#ctrl-cancel').prop('disabled', false);";
        }
        cancelOrder.voiceover = "Cancel Order.mp3"; // the default voiceover can be overridden in htmltheme.xml
        _nex.assets.popupManager.showPopup(cancelOrder, function () {
            if (_nex.ordering.cancelled) {
                _nex.ordering.cancelOrder(true);
                ResetDTOScanTemplate(true);
            }
            else {
                ResetDTOScanTemplate(false);
            }
        });
    };

    /**
     * Called from the cancel order popup.
     * @memberof Ordering
     */
    self.cancelOrder = function (cancel) {
        self.cancelled = cancel;
        if (cancel) {
            // Reset order is implemented differently in UX from NEXTEP Mobile.
            self.resetOrder(self._cancelOrderPromptCallback);
            if (inPreviewer() && _nex.context !== "mobileApp") {
                parent.document.getElementById("lblBarcodeCharError").style.display = "none";
                parent.document.getElementById("btnGenerateBarcode").disabled = true;
            }

            if (_nex.context !== "UX") {
                _iorderfast.ordering.announcedMenus = [];
            }

            if (inPreviewer() && _nex.context === "mobileApp") {
                _iorderfast.ordering.start();
            }
        }
    };

    // This will be called from a method in common
    self._cancelOrderPromptCallback = function () {
        if (_nex.context === "UX") {
            _nex.manager.cancelCurrentPhase();
        } else if (_nex.context === "mobileApp") {
            if (!inPreviewer()) {
                window.ReactNativeWebView.postMessage(JSON.stringify({ command: "CANCEL_ORDER" }));
            }
        } else {
            _iorderfast.nav.loadContent("splash");
        }
    };

    // Removing an item from the order

    /**
     * Removes an item from the order.
     * @memberof Ordering
     **/
    self.removeFromOrder = function (posid, callback) {
        var posids = [];
        if (Array.isArray(posid)) {
            for (var i = 0; i < posid.length; i++) {
                posids.push(posid[i]);
            }
        }
        else {
            posids.push(posid);
        }
 
        self.removeMultipleFromOrder(posids, callback);
    };

    /**
     * Called from a popup when the user confirms they want to remove the item.
     * @memberof Ordering
     **/
    self.confirmRemoveItem = function (remove) {
        if (!remove) {
            self.removeIndex = -1;
            self.removeDelta = 0;
        }
    };

    /** @memberof Ordering */
    self.removeMods = function (menuId, itemIndex, callback) {
        // clone the object since the original item will be updated asynchronously
        var item = $.extend(true, {}, self.order.ITEM[itemIndex]);
        if (item.ITEM !== undefined) {
            var posids = [];
            for (var i = 0; (i < (item.ITEM.length)) ; i++) {
                if (item.ITEM[i].menuid === menuId) {
                    //self.removeFromOrder(item.ITEM[i].posid);
                    posids.push(item.ITEM[i].posid);
                }
            }

            self.removeMultipleFromOrder(posids, function () {
                if (callback !== undefined) {
                    callback();
                }
            });
        } else { // Note: UX called the callback for the undefined case; merged to common, not sure if this will cause any unexpected issues
            if (callback !== undefined) {
                callback();
            }
        }
    };

    /** @memberof Ordering */
    self.removeItemsByMenu = function (menuId, callback) {
        // clone the object since the original order will be updated asynchronously
        var orderClone = $.extend(true, {}, self.order);
        var posids = [];
        for (var i = 0; (i < (orderClone.ITEM.length)) ; i++) {
            if (orderClone.ITEM[i].menuid === menuId) {
                posids.push(orderClone.ITEM[i].posid);
            }
        }

        if (posids.length > 0) {
            self.removeMultipleFromOrder(posids, function () {
                if (callback !== undefined) {
                    callback();
                }
            });
        } else {
            if (callback !== undefined) {
                callback();
            }
        }
    };

    /** @memberof Ordering */
    self.popupRemoveClosed = function () {
        if (self.removeIndex !== -1) {
            self.updateItemQuantity(self.removeIndex, self.removeDelta, true);
        }
    };

    self.orderDetailsPopupRemoveClosed = function () {
        if (self.removeIndex !== -1) {
            self.updateItemQuantity(self.removeIndex, self.removeDelta, true, self.reshowReceiptPanel);
        } else {
            self.reshowReceiptPanel();
        }
    };


    self.reshowReceiptPanel = function () {
        _nex.ordering.loadTemplate();
        self.showPulldownReceipt();
    };

    // Updating an items quantity

    /** @memberof Ordering */
    self.updateItemQuantity = function (index, delta, force, callback) {
        var logPrefix = "ordering.js.updateItemQuantity: ";
        if (_nex.payment) {
            // They changed a quantity on order review. Do not skip calculate total at the payment phase, even if calculate total was called before.
            _nex.log.logger.publish(true, logPrefix + "Setting skipCalculateTotal to false!");
            _nex.payment.skipCalculateTotal = false;
        }

        // if the delta is negative check to see if the item is to be removed
        // show a popup if the item is to be removed
        var itemQuantity = Number(self.order.ITEM[index].quantity);
        if (((itemQuantity + delta) <= 0) &&
            (force !== undefined) &&
            (!force)) {

            // prompt the guest to confirm they would like the item removed
            self.removeIndex = index;
            self.removeDelta = delta;
             
            var cancelItem = $.extend(true, {}, _nex.assets.popupManager.yesNoPopup);
            cancelItem.message = _nex.assets.theme.getTextAttribute("ORDERREVIEW", "removemessage", "Remove {ITEMNAME}?");
            cancelItem.message = cancelItem.message.replace("{ITEMNAME}", self.order.ITEM[index].receipttext);

            cancelItem.buttons[0].clickEvent = "_nex.ordering.confirmRemoveItem(true);";
            cancelItem.buttons[1].clickEvent = "_nex.ordering.confirmRemoveItem(false);";
            cancelItem.voiceover = "Remove This Item.mp3"; // the default sound can be overridden in htmltheme.xml
            var popupCallback = self.popupRemoveClosed;

            if (self.orderDetailsPopup !== null) {
                _nex.assets.popupManager.hidePopup(_nex.assets.popupManager.orderDetails);            
                popupCallback = self.orderDetailsPopupRemoveClosed;
            } 

            _nex.assets.popupManager.showPopup(cancelItem, popupCallback);

        } else {
            // Implemented differently in UX from NEXTEP Mobile

            //For ordersDetailPopup, enable/disable the plus button based on max quantity for item,
            //and if max would be reached, do not send the update quantity command.
            if (self.orderDetailsPopup !== null) {
            
                var plusButton = $("#receiptItem" + index).find("#receipt-qty-plusButton");
                if (self.orderDetailsMaxQuantityReached(self.order.ITEM[index], delta)) {                
                    plusButton.addClass("receipt-qty-btn-diabled");
                    return;
                } else {
                    plusButton.removeClass("receipt-qty-btn-diabled");
                }

                if (self.order.ITEM[index].hasOwnProperty("custommaxqty") && self.checkGroupMaxQtyLimits(self.order.ITEM[index].custommaxqty)) {
                    plusButton.addClass("receipt-qty-btn-diabled");
                } else {
                    plusButton.removeClass("receipt-qty-btn-disabled");
                }

            }

            self.sendUpdateQuantity(index, delta, false, "", callback);           
        }
    };

    self.orderDetailsPopupClose = function () {
        if (self.orderDetailsPopup !== null) {
            _nex.assets.popupManager.hidePopup(self.orderDetailsPopup);
            self.orderDetailsPopup = null;
            self.mobileAppScanButtonCheck();
        }
    };

    self.orderDetailsMaxQuantityReached = function (orderItem, delta) {
        var quantityLimitReached = false;
        var maxQuantity = _nex.assets.theme.quantityLimit;

        //Alchohol has its own quantity limit
        var itemIsAlchohol = orderItem.alcoholflag.toLowerCase() === "true";
        if (itemIsAlchohol) {
            maxQuantity = _nex.assets.theme.alcoholLimit;
        }

        if (orderItem.filteredMaxQty && orderItem.filteredMaxQty.length > 0) {
            maxQuantity = self.item.filteredMaxQty;
        }
        var maxItemQty = maxQuantity;
        var maxQtyAttr = _nex.assets.theme.findItemAttribute(orderItem, "maxqty", true);
        if (maxQtyAttr && maxQtyAttr.value) {
            maxItemQty = Number(maxQtyAttr.value);
        }

        //take the lesser for the max if set on the item
        if (!isNaN(maxItemQty) && maxItemQty > 0) {
            maxQuantity = maxItemQty;
        }

        var orderItemMods = "";
        if (orderItem.ITEM) {
            for (var i = 0; i < orderItem.ITEM.length; i++) {                
                orderItemMods = orderItemMods + orderItem.ITEM[i].posid + ",";
            }
        }

        var countCurrentlyOnOrder = 0;
        for (var i = 0; i < _nex.ordering.order.ITEM.length; i++) {
            if (_nex.ordering.order.ITEM[i].posid === orderItem.posid) {               
                var modsMatch = true;
                if (orderItemMods !== "") {
                    for (var j = 0; j < _nex.ordering.order.ITEM[i].ITEM.length; j++) {                        
                        var modPosId = _nex.ordering.order.ITEM[i].ITEM[j].posid;
                        if (orderItemMods.indexOf(modPosId) === -1) {
                            modsMatch = false;
                        }
                    }
                }

                if (orderItemMods === "" || modsMatch) {
                    countCurrentlyOnOrder = countCurrentlyOnOrder + Number(_nex.ordering.order.ITEM[i].quantity);
                }
            }
        }

        quantityLimitReached = ((countCurrentlyOnOrder + delta) > maxQuantity);       
        return quantityLimitReached;

    };


    // Nutrition
    /** @memberof Ordering */
    self.showNutrition = function (buttonName) {
        var buttonNameParts = buttonName.split('-');
        if (buttonNameParts.length >= 3) {

            var buttonIndex = Number(buttonNameParts[2]);
            var buttonObj = self.buttons[buttonIndex];
            var nutritionProp = $.extend(true, {}, _nex.assets.popupManager.nutritionPopup);
            nutritionProp.item = buttonObj.item;

            _nex.assets.popupManager.showPopup(nutritionProp);
        }
    };

    /** @memberof Ordering */
    self.updateNutritionSummary = function () {
        if (!self.nutritionSummary) {
            // initialize it if it hasn't been already
            var clipId = "clip-nutritionSummary";
            self.nutritionSummary = new NutritionSummary(clipId, _nex.orderManager);
        }
        self.nutritionSummary.update();
    };


    self.getAvailableButtons = function (menu, state) {
        var buttonFactory = new _nex.assets.buttons.ButtonFactory();
        var availableButtons = [];
        // if the menu parameter is not passed in use the current menu
        if (menu === undefined) {
            menu = self.currentMenu;
        }
        if (state === undefined) {
            state = "";
        }

        var templateDetail = _nex.assets.templateManager.findTemplate(menu.template);
        var menuItems = (Array.isArray(menu.MENUITEM)) ? menu.MENUITEM : new Array(menu.MENUITEM);
        var menuSortByPopularity = menu.hasOwnProperty("sortby") && menu.sortby.toUpperCase() === "POPULARITY";
        var posid = "";

        var freezeItems = 0;
        var fixedItemButtons = [];
        var skipAdd = false;
        //if freeze items are set move them to the top
        var screenResolution = GetScreenSize();

        //check if portrait vs landscape
        if (screenResolution === 'portrait') {
            //portrait
            if (templateDetail.freezeitemsportrait && templateDetail.freezeitemsportrait.length > 0) {
                freezeItems = parseInt(templateDetail.freezeitemsportrait);
            } else if (templateDetail.freezeitems && templateDetail.freezeitems.length > 0) {
                freezeItems = parseInt(templateDetail.freezeitems);
            }
        } else {
            //landscape
            if (templateDetail.freezeitemslandscape && templateDetail.freezeitemslandscape.length > 0) {
                freezeItems = parseInt(templateDetail.freezeitemslandscape);
            } else if (templateDetail.freezeitems && templateDetail.freezeitems.length > 0) {
                freezeItems = parseInt(templateDetail.freezeitems);
            }
        }

        for (var i = 0; (i < menuItems.length) ; i++) {
            skipAdd = false;
            var itemRank = "zzzzzzzzzz";
            var button = buttonFactory.createButton(menuItems[i], menu.template);
            if (button !== null) {
                button.hasItemRank = false;
                button.init(menuItems[i]);
                // check if the menu item is enabled
                if (button.enabled(state)) {

                    // determine if the button contains a filter (aka Menu Genie); non-filtering buttons are add to the available button array
                    if (!button.hasFilter()) {
                        // non-filter button with menu items to be sorted by popularity
                        if (menuSortByPopularity && _nex.assets.theme.hasOwnProperty("itemRank")) {
                            posid = menuItems[i][menuItems[i].buttontype].posid;
                            //use posid2 for LESSMORE, SELECTNND, SELECTNNL, SELECTNLN  & SELECTNE
                            if (typeof (posid) === "undefined") posid = menuItems[i][menuItems[i].buttontype].posid2;
                            itemRank = self.findItemRank(posid);
                            if (itemRank !== "zzzzzzzzzz") {
                                button.sortvalue = itemRank;
                                button.hasItemRank = true;
                            }
                        }

                        // custom logic per customer to check available buttons, injected outside of this method
                        if (_nex.assets.templateManager.isButtonAvailable(self.currentMenu, templateDetail, button)) {
                            
                            //if item button are being "frozen" (forced together), then pull out the normal array and group them together
                            //also only keep the max number allowed for the template
                            if (freezeItems > 0) {
                                var hasItems = !(buttonFactory.hasNoItems(button.name));
                                if (hasItems) {
                                    var itemType = buttonFactory.getItemTypeForButton(button.name);
                                    if (itemType && itemType === "Item") {
                                        fixedItemButtons.push(button);
                                        skipAdd = true;
                                    }
                                }
                            }

                            if (!skipAdd) {
                                // add it to the list
                                availableButtons.push(button);
                            }
                            
                        }
                    } else {
                        // filtered button (aka Menu Genie)
                        var filtered = true;

                        if ((button.attributes().length === 0) && (button.itemClassId().length === 0) && button.selectRecipe() !== true && button.selectSuggested() !== true) {
                            filtered = false;
                        } else {
                            var itemType = buttonFactory.getItemTypeForButton(button.name);
                            var filteredItemsList = self.getAvailableFilteredMenuItems(button.attributes(), button.itemClassId(), itemType, button.priceLevel(), button.selectRecipe(), button.selectSuggested());
                            if (filteredItemsList.length === 0) {
                                filtered = false;
                            } else {

                                //add the filtered items.
                                for (var j = 0; j < filteredItemsList.length; j++) {
                                    skipAdd = false;
                                    var menuItem = menuItems[i];
                                    var tempMenuItem = $.extend(true, {}, menuItem);
                                    var tempButton = buttonFactory.createButton(tempMenuItem, menu.template);

                                    tempMenuItem[menuItem.buttontype].posid = filteredItemsList[j].posid;
                                    tempMenuItem[menuItem.buttontype] = self.setPriceLevelFromMenuFilter(tempMenuItem[menuItem.buttontype]);

                                    // determine button sort order
                                    var sortby = menuItem[menuItem.buttontype].sortby.toLowerCase();
                                    switch (sortby) {
                                        case "attribute":
                                            // sort by attribute
                                            var attr = self.theme.findItemAttribute(filteredItemsList[j], menuItem[menuItem.buttontype].sortattribute);
                                            tempButton.sortvalue = (attr !== null) ? attr.value.toLowerCase() : "";
                                            if (tempButton.sortvalue.toString().length === 0) {
                                                tempButton.sortvalue = "zzzzzzzzzz";
                                            }
                                            break;
                                        case "popularity":
                                            // sort by popularity
                                            if (_nex.assets.theme.itemRank) {
                                                posid = tempMenuItem[menuItem.buttontype].posid;
                                                if (typeof (posid) === "undefined") posid = tempMenuItem[menuItem.buttontype].posid2;
                                                itemRank = self.findItemRank(posid);
                                                if (itemRank !== "zzzzzzzzzz") {
                                                    tempButton.sortvalue = itemRank;
                                                    tempButton.hasItemRank = true;
                                                }
                                                tempButton.sortvalue = self.findItemRank(posid);
                                            }
                                            break;
                                        default:
                                            // default sort by name (button text)
                                            tempButton.sortvalue = self.theme.itemTextByType(filteredItemsList[j], "BUTTONTEXT");
                                            break;
                                    }

                                    tempButton.init(tempMenuItem);
                                    if (_nex.assets.templateManager.isButtonAvailable(self.currentMenu, templateDetail, tempButton)) {


                                        //if item button are being "frozen" (forced together), then pull out the normal array and group them together
                                        //also only keep the max number allowed for the template
                                        if (freezeItems > 0) {
                                            var hasItems = !(buttonFactory.hasNoItems(button.name));
                                            if (hasItems) {
                                                var itemType = buttonFactory.getItemTypeForButton(tempButton.name);
                                                if (itemType && itemType === "Item") {
                                                    fixedItemButtons.push(tempButton);
                                                    skipAdd = true;
                                                }
                                            }
                                        }

                                        if (!skipAdd) {
                                            // add it to the list
                                            availableButtons.push(tempButton);
                                        }
                                    }
                                    tempMenuItem = null;
                                }
                            }
                        }
                    }
                }
            }
        }

        // sort the buttons
        for (i = 0; i < availableButtons.length; i++) {
            if (!availableButtons[i].hasOwnProperty("sortvalue")) {
                //give non ranked buttons lower presidence by adding 10000.
                //the menu sortby property takes presidence.
                if (!availableButtons[i].hasItemRank && menu.hasOwnProperty("sortby") && menu.sortby.toLowerCase() === "popularity") availableButtons[i].sortvalue = String(i + 10000);
            }
        }

        availableButtons = availableButtons.mergeSort(self.sortButtonTextOrder);

        try {
            //any fixed position buttons will be sorted and added back to the top
            if (fixedItemButtons.length > 0) {

                for (i = 0; i < fixedItemButtons.length; i++) {
                    if (!fixedItemButtons[i].hasOwnProperty("sortvalue")) {
                        //give non ranked buttons lower presidence by adding 10000.
                        //the menu sortby property takes presidence.
                        if (!fixedItemButtons[i].hasItemRank && menu.hasOwnProperty("sortby") && menu.sortby.toLowerCase() === "popularity") fixedItemButtons[i].sortvalue = String(i + 10000);
                    }
                }

                fixedItemButtons = fixedItemButtons.mergeSort(self.sortButtonTextOrder);

                for (var fixed = fixedItemButtons.length - 1; fixed >= 0; fixed--) {
                    fixedItemButtons[fixed].fixed = "true";
                    availableButtons.unshift(fixedItemButtons[fixed]);
                }
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
        }

        return availableButtons;
    };

    self.setPriceLevelFromMenuFilter = function (menu) {

        if (menu !== undefined &&
            (self.theme !== null && self.theme !== undefined) &&
            self.theme.filter !== undefined &&
            (self.theme.filter.itemIncludePriceLevel !== undefined &&
            self.theme.filter.itemIncludePriceLevel !== null &&
            self.theme.filter.itemIncludePriceLevel.length > 0)) {
            var priceleveltouse = self.theme.filter.itemIncludePriceLevel;
            if (menu.posid.length > 0) {
                menu.pricelevel = priceleveltouse;
            }
            else {
                menu.pricelevel1 = priceleveltouse;
                menu.pricelevel2 = priceleveltouse;
                menu.pricelevel3 = priceleveltouse;
            }
        }
        return menu;
    };

    self._menuRankExists = function () {
        var result = true;
        if (!_nex.assets.theme.hasOwnProperty("itemRank")) {
            result = false;
        }
        else if (typeof _nex.assets.theme.itemRank !== 'object') {
            result = false;
        }
        else if (!_nex.assets.theme.itemRank.hasOwnProperty("MENURANK")) {
            result = false;
        }
        return result;
    };

    self.findItemRank = function (posid) {
        var itemRank = "zzzzzzzzzz";
        if (!self._menuRankExists()) {
            return itemRank;
        }

        if (!Array.isArray(_nex.assets.theme.itemRank.MENURANK)) {
            _nex.assets.theme.itemRank.MENURANK = self.convertToArray(_nex.assets.theme.itemRank.MENURANK);
        }
        _nex.assets.theme.itemRank.MENURANK.forEach(function (menu) {
            //case where item rank contains multiple items
            if (!Array.isArray(menu) && Array.isArray(menu.ITEM)) {
                menu.ITEM.forEach(function (item) {
                    if (item.posid === posid) {
                        itemRank = item.rank;
                    }
                });
            }
                //case where menu has only one item
            else {
                if (menu.ITEM.posid === posid) {
                    itemRank = menu.ITEM.rank;
                }
            }
        });

        return itemRank;
    };

    self.selectOtherPressed = function (buttonName) {
        var buttonNameParts = buttonName.split('-');
        var buttonIndex = Number(buttonNameParts[2]);
        var buttonObj = self.buttons[buttonIndex];
        buttonObj.click();
    };

    self.convertToArray = function (obj) {
        var result = [];
        if (obj) {
            if (obj instanceof Array) {
                result = obj;
            } else {
                result.push(obj);
            }
        }
        return result;
    };

    // Called when Special Instructions are needed.
    self.popupKeyboard = function (orderItemIndex) {
        // Get the popup object.
        var popupString = "keyboardPopup";
        var popup = $.extend(true, {}, _nex.assets.popupManager[popupString]);
        popup.buttons[0].clickEvent = "_nex.ordering.saveComments(" + orderItemIndex + ");";
        popup.buttons[1].clickEvent = "_nex.ordering.cancelComments();";

        // Show the popup.
        _nex.assets.popupManager.showPopup(popup);

        // Bind the keys.
        _nex.keyboard.keypad.bindKeys();

        //set initial comment if it exists
        var comment = $("input[name='specialins" + orderItemIndex + "']").val();
        if (comment !== undefined && comment.length > 0) {
            _nex.keyboard.keypad.updateText(comment);
        }

        // The keypad needs tab indexes for visually impaired
        if (_nex.kvi && _nex.kvi.active) {
            _nex.keyboard.keypad.setKVI();
        }
    };

    // User clicked 'save' on the email screen.
    self.saveComments = function (orderItemIndex) {
        console.debug("Saving comments - Order Index: " + orderItemIndex);
        _nex.ordering.updateComment(orderItemIndex, _nex.keyboard.keypad.data);
    };

    // User clicked 'cancel' on the email screen.
    self.cancelComments = function () {
        // console.debug("Cancel comments");
    };

    /**
     * Called whenever a user clicks on certain buttons. Returns true if we are allowed to proceed or not.
     * @memberof Ordering
     */
    self.clickCheck = function (event) {
        var result = true;
        if (refreshOrderTimer) {
            refreshOrderTimer();
        }
        if (event && event.stopPropagation) {
            event.stopPropagation();
        }
        if (self.pending) {
            result = false;
        }
        return result;
    };  

    self.orderUsage = function (show, ouButtonUsage, ouOrderUsageContext, ouOrderUsageTime) {
        // So it doesnt have to load everytime - Set Globals
        showOrderUsageGl = show;
        ouButtonUsageGl = ouButtonUsage;
        ouOrderUsageContextGl = ouOrderUsageContext;
        outOrderUageTimeGL = ouOrderUsageTime;

        //Show Order Usage On Buttons
        if (show === true && ouButtonUsage && ouButtonUsage !== "") {
                var currentMenuId = self.currentMenuId;
                var ouButtonUsageJson = JSON.parse(ouButtonUsage);
                //Handle all Button Percents
                for (var i = 0; (i < self.buttons.length) ; i++) {
                    var button = self.buttons[i];
                    var buttonNameParts = button.buttonName.split('-');
                    var buttonId = buttonNameParts[2];
                    var result = ouButtonUsageJson.filter(function (r) { return r.menuId == currentMenuId && r.buttonId == buttonId })[0] || '0%';
                    var clickPercent;
                    if (result === '0%') {
                        clickPercent = '0.0%';
                    }
                    else {
                        clickPercent = result.clickPercent;
                    }
                    $('#' + button.buttonName).append('<div class="orderusagebtn">' + clickPercent + '</div>');
                }
                //Handle Continue Code
                var ctrlContine = document.getElementById("ctrl-continue");
                if (ctrlContine) {
                    var ouButtonControlJson = JSON.parse(ouButtonUsage);
                    var resultContinue = ouButtonControlJson.filter(function (r) { return r.menuId == currentMenuId && r.buttonId == 10000 })[0] || '0';
                    if (resultContinue !== '0') {
                        $('#ctrl-continue').append('<div class="orderusagectrl">' + resultContinue.clickPercent + '</div>');
                    }
                    else {
                        $('#ctrl-continue').append('<div class="orderusagectrl">0.0%</div>');
                    }
                }
        }

        if (show === true && ouOrderUsageContext && ouOrderUsageContext !== "") {
            var ouOrderContext = JSON.parse(ouOrderUsageContext);
            $('#ordering').append('<div class="orderusagecontext">Last Publish: ' + ouOrderContext.lastpublishdate + '<br />Number of Orders: ' + ouOrderContext.numberoforders + '<br />Avg. Order Size: ' + ouOrderContext.averageordersize +'<br /> Avg. Order Time: ' + ouOrderContext.averageordertime + 's</div>');
        }

        if (show === true && ouOrderUsageTime && ouOrderUsageTime !== "") {
            $('.orderusagetime').remove();
            var currentMenuId = self.currentMenuId;
            var ouOrderTimeJson = JSON.parse(ouOrderUsageTime);
            var result = ouOrderTimeJson.filter(function (r) { return r.menuId == currentMenuId })[0] || '0';
            if (result !== '0') {
                $('#clip-receipt').append('<div class="orderusagetime">Avg. Time on Menu: ' + result.avgElapseTime + 's</div>');
            }
            else {
                $('#clip-receipt').append('<div class="orderusagetime">Avg. Time on Menu: 0s</div>');
            }
        }

        //Remove if not to be shown
        if(show === false) {
            $('.orderusagebtn').remove();
            $('.orderusagecontext').remove();
            $('.orderusagectrl').remove();
            $('.orderusagetime').remove();
        }
    }

    self.mobileAppScanButtonCheck = function () {
        if (_nex.context === 'mobileApp' && !inPreviewer()) {
            if (self.orderDetailsPopup == null && (self.isOrderReview === true || self.currentMenuId === self.startMenu)) {
                window.ReactNativeWebView.postMessage(JSON.stringify({ command: "SHOW_SCAN_BUTTON" }));
            }
            else {
                window.ReactNativeWebView.postMessage(JSON.stringify({ command: "HIDE_SCAN_BUTTON" }));
            }
        }
    }

    //grabbing all the items that have a maxqty_ attribute into an array that will then be separated into groupings
    self.findItemsWithCustomMaxQtyAttr = function (items) {
        var itemsInGroupings = [];
        items.forEach(function (item) {
            if (item.ATTRIBUTE != undefined) {
                if (Array.isArray(item.ATTRIBUTE)) {
                    item.ATTRIBUTE.forEach(function (attr) {
                        if (attr.name.indexOf("maxqty_") > -1) {
                            item.custommaxqty = attr.name;
                            itemsInGroupings.push(item);
                        }
                    })
                } else {
                    if (item.ATTRIBUTE.name.indexOf("maxqty_") > -1) {
                        itemsInGroupings.push(item);
                        item.custommaxqty = attr.name;
                    }
                }
            }
        })

        var result = {};
 
        if (itemsInGroupings.length > 0) {
            //create object for each group to store the max qty of grouping and items
            itemsInGroupings.forEach(function (item) {
                if (!result[item.custommaxqty]) {
                    result[item.custommaxqty] = {};
                    result[item.custommaxqty].itemArr = [];
                    result[item.custommaxqty].itemArr.push(item);
                } else {
                    result[item.custommaxqty].itemArr.push(item);
                }
            })
        
        //assigning the max qty by looping through all the attr values, in case there is a discrepancy we will take the highest one
            for (var key in result) {
                var maxQtyArr = [];
                if (result.hasOwnProperty(key)) {
                    result[key].itemArr.forEach(function (item) {
                        if (Array.isArray(item.ATTRIBUTE)) {
                            item.ATTRIBUTE.forEach(function (attr) {
                                if (attr.name.indexOf("maxqty_") > -1) {
                                    maxQtyArr.push(attr.value);
                                }
                            })
                        } else {
                            if (attr.name.indexOf("maxqty_") > -1) {
                                maxQtyArr.push(attr.value);
                            }
                        }
                    })
                    result[key].maxQty = Math.max.apply(Math, maxQtyArr);
                }
            }
        }
        
        return result;
    }

    self.updateGroupMaxQtyItemsCount = function (custommaxqty) {
        var currentCount = 0;
        for (var i = 0; i < self.order.ITEM.length; i++) {
            if (self.order.ITEM[i].custommaxqty === custommaxqty) {
                self.maxQtyLimitGroups[custommaxqty].itemArr.forEach(function (item) {
                    if (item.posid === self.order.ITEM[i].posid) {
                        currentCount += Number(self.order.ITEM[i].quantity);
                    }
                })
            }
        }
        return currentCount;
    }

    self.checkGroupMaxQtyLimits = function (custommaxqty) {
        var itemCount = self.updateGroupMaxQtyItemsCount(custommaxqty);
        if (itemCount >= self.maxQtyLimitGroups[custommaxqty].maxQty) {
            return true;
        }
    }
}
/**
 * The OrderTimer keeps track of how much time has been spent on the current order.
 * When too much time has been spent, it produces a popup message to ask the user if they need more time.
 * If they don't respond soon enough, then it kicks them back to the main screen.
 * If they click 'yes' that they do more time, it lets them stay on the current screen.
 * At times like payment we don't want to kick them back... and if for whatever the reason the timer
 * expires and they are in a phase it doesn't make sense to show them the popup (e.g. the popup started
 * and then expired unexpectedly at a different screen than usual), we want to not show the popup.
 *
 * @constructor OrderTimer
 * @param {object} cancelFunction - The function to call if the user doesn't pick 'yes' in time.
 */
function OrderTimer(cancelFunction) {

    // Store self for object context in events.
    var self = this;

    var _locked = false;
    // CONSTANTS
    var SECONDS_BEFORE_POPUP = 24; // user has 24 seconds before they see the popup
    var SECONDS_FOR_RESPONSE = 4; // user has 4 seconds to respond to the dialogue

    if (_nex.context !== "UX") {
        SECONDS_BEFORE_POPUP = 60 * 15; // 15 minutes
        SECONDS_FOR_RESPONSE = 20;
    }
    // PRIVATE VARIABLES

    // use the phase manager to decide whether or not action is needed.
    var _phaseManager = _nex.assets.phaseManager;

    // hold on to the cancel function for later
    var _cancelFunction = cancelFunction;

    if (_nex.context === "UX") {
        if (_nex.assets.theme.system.hasOwnProperty("ordertimeout") &&
            _nex.assets.theme.system.ordertimeout.length > 0) {
            SECONDS_BEFORE_POPUP = Number(_nex.assets.theme.system.ordertimeout);
            if (SECONDS_BEFORE_POPUP > 86280) {
                SECONDS_BEFORE_POPUP = 86280;
            }
        }

        if (_nex.assets.theme.system.hasOwnProperty("needmoretime") &&
            _nex.assets.theme.system.needmoretime.length > 0) {
            SECONDS_FOR_RESPONSE = Number(_nex.assets.theme.system.needmoretime);
            if (SECONDS_FOR_RESPONSE > 120) {
                SECONDS_FOR_RESPONSE = 120;
            }
        }
    } else {
        if (_iorderfast.assets.theme.system.hasOwnProperty("ooordertimeout") &&
            _iorderfast.assets.theme.system.ooordertimeout.length > 0) {
            SECONDS_BEFORE_POPUP = Number(_iorderfast.assets.theme.system.ooordertimeout);
            if (SECONDS_BEFORE_POPUP > 86280) {
                SECONDS_BEFORE_POPUP = 86280;
            }
        }

        if (_iorderfast.assets.theme.system.hasOwnProperty("ooneedmoretime") &&
            _iorderfast.assets.theme.system.ooneedmoretime.length > 0) {
            SECONDS_FOR_RESPONSE = Number(_iorderfast.assets.theme.system.ooneedmoretime);
            if (SECONDS_FOR_RESPONSE > 120) {
                SECONDS_FOR_RESPONSE = 120;
            }
        }
    }

    console.log("OrderTimer Timeout time: " + SECONDS_BEFORE_POPUP);
    console.log("OrderTimer Response time: " + SECONDS_FOR_RESPONSE);

    // timer logic
    var _doubleTimer = new DoubleTimer(self, _orderTimerExpired, SECONDS_BEFORE_POPUP,
        self, _noResponse, SECONDS_FOR_RESPONSE);

    // PUBLIC METHODS

    // Start/restart the timers. 
    self.restart = function (unlock) {
        if (unlock) {
            _locked = !unlock;
        }

        if (!_locked) {
            _smartRestart();
        }
    };

    self.stop = function (locked) {
        if (locked) {
            _locked = locked;
        }
        _hidePopup();
        _doubleTimer.stop();
    };

    // When the user clicks yes for need more time.
    self.needMoreTimeClicked = function () {
        // Log for informational purposes back to the UI manager.
        console.log("User clicked 'yes' that they need more time.");

        // Restart the timers if needed.
        _smartRestart();
    };

    // PRIVATE/SUPPORTING FUNCTIONS

    // Show the need more time popup (if it is not already visible).
    function _showPopup() {
        if ($('#popup-need-more-time:visible').length <= 0) {
            var circle = $("circle");
            if (circle.length > 0) {
                // Take a little bit off the time so that the user gets to see the progress bar run out before things time-out.
                circle[0].style.WebkitAnimationDuration = (SECONDS_FOR_RESPONSE - 0.25) + "s";
            }

            // Add a fail safe if the popup does not exist.
            if ($('#popup-need-more-time').length > 0) {
                console.log("Prompting the user if they need more time.");
                var needMoreTime = $.extend(true, {}, _nex.assets.popupManager.needMoreTimePopup);
                needMoreTime.message = _nex.assets.theme.getTextAttribute("ORDER", "needmoretime", "Need More Time?");
                needMoreTime.buttons[0].clickEvent = "_nex.utility.orderTimer.needMoreTimeClicked();";
                needMoreTime.voiceover = "Need More Time.mp3"; // the default voiceover can be overridden in htmltheme.xml
                _nex.assets.popupManager.showPopup(needMoreTime);
            } else {
                console.log("Need more time popup does not exist!");
                _doubleTimer.stop();
            }
            
        }
    }

    // Hide the need more time popup (if it is not already hidden).
    function _hidePopup(callback) {
        if ($('#popup-need-more-time:visible').length > 0) {
            var needMoreTime = $.extend(true, {}, _nex.assets.popupManager.needMoreTimePopup);
            _nex.assets.popupManager.hidePopup(needMoreTime, callback);
        }
    }

    // Restart the timer if it makes sense to do so.
    // Otherwise, just stop it.
    function _smartRestart() {
        // Hide the popup if it is open.
        _hidePopup();

        // Restart the timers if we are in a phase where we should.
        var phaseMatters = _checkPhase();
        if (phaseMatters) {
            _doubleTimer.restart();
        } else {
            _doubleTimer.stop();
        }
    }

    // Function called if the timer expires.
    function _orderTimerExpired() {
        console.log("Order timer has expired");
        var phaseMatters = _checkPhase();
        if (phaseMatters) {
            // Log for informational purposes back to the UI manager.
            // console.log("The user has been idle for too long in the ordering phase and the phase matters. Showing popup for more time.");
            _showPopup();
        } else {
            // Hide the popup just in case it is still up.
            _hidePopup();
            _doubleTimer.stop();
        }
    }

    // When the user doesn't click yes soon enough.
    function _noResponse() {
        // Log for informational purposes back to the UI manager.
        console.log("User did NOT click 'yes' that they need more time. Cancelling current phase.");

        // Adjust the timers.
        _doubleTimer.stop();

        _nex.ordering.resetOrder(function () {
            // Hide the popup that shows whether or not more time is needed.
            _hidePopup(function () {
                // Go back to the main screen.
                _nex.timingOut = true;
                if (_nex.context === "mobileApp") {
                    if (!inPreviewer()) {
                        window.ReactNativeWebView.postMessage(JSON.stringify({ command: "ORDER_TIMEOUT" }));
                    } else {
                        _iorderfast.ordering.start();
                    }
                }
                else {
                    _cancelFunction();
                }
            });
        });
    }

    // The need more time popup only applies in certain phases. This helps check the phase.
    function _checkPhase() {
        var result = false;

        if (_nex.context === "UX") {
            // Show the need more time popup if we are in ordering or previous orders.
            if (_phaseManager.currentPhase === _phaseManager.phaseType.ORDERING ||
                _phaseManager.currentPhase === _phaseManager.phaseType.PREVIOUS_ORDERS ||
                _phaseManager.currentPhase === _phaseManager.phaseType.PAYMENT ||
                _phaseManager.currentPhase === _phaseManager.phaseType.LOCATION) {
                // After payment it should not timeout...
                // each phase has its own timer to progress the user forward.
                result = true;
            } 
            else
            if (_phaseManager.currentPhase === _phaseManager.phaseType.SPLASH &&
                _nex.manager.theme.kiosk.PAYMENTPROFILE.futureordersstartingpoint &&
                _nex.manager.theme.kiosk.PAYMENTPROFILE.futureordersstartingpoint.indexOf('splash') !== -1 ) {
                //Allow it on splash for future orders.  FutureOrderManager will manage the timer
                //appropriately for clearing the splash of FO popup.
                result = true;
            }

        } else {
            result = true; // the phase always matters for mobile.
        }

        if (_nex.kviReader && _nex.kviReader.jackedIn()) {
            // If the user is visually impaired and has headphones jacked in, do not show the need more time popup
            result = false;
        }
        else if (_checkTenders()) {
            // If tenders are applied, do not show the need more time popup
            result = false;
        }
        else if ($("#popup-lookupvideo:visible").length > 0) {
            // If facial recognition is going on, do not show the need more time popup
            result = false;
        }

        return result;
        // The timer doesn't apply in any of the other phases ...
        //self.phaseType = {     
        //    "PREVIOUS_ORDERS": "previousorders",
        //    "OFFLINE": "__offline",
        //    "PAYMENT": "payment",
        //    "SURVEY": "survey",
        //    "COMPLETE": "complete",
        //    "ORDER_GOVERNOR": "ordergovernor",
        //    "MENUBOARD": "menuboard",
        //    "SMS": "sms",
        //    "GREEN_RECEIPT": "greenreceipt",
        //    "DDMD": "ddmd",
        //    "STATUS": "status"
        //};
    }

    // Check if a tender has been applied. If a tender has been applied we no longer want to prompt the user if they need more time.
    function _checkTenders() {
        var result = false;
        if (_nex.orderManager && _nex.orderManager.currentOrder && _nex.orderManager.currentOrder.TENDER && _nex.orderManager.currentOrder.TENDER.length > 0) {
            console.log("OrderTimer _checkTenders: There are tenders applied to this order.");
            result = true;
        }
        return result;
    }

    function _checkConstructorParameters(popupManager, messageText, phaseManager, callbackScript) {
        // Check popupManager
        if (typeof popupManager !== "object") {
            throw "Must specify a valid popupManager to OrderTimer.";
        }

        // Check messageText
        if (typeof popupManager !== "string") {
            throw "Must specify a valid string to OrderTimer.";
        }

        // Check phaseManager
        if (typeof phaseManager !== "object") {
            throw "Must specify a valid phaseManager to OrderTimer.";
        }

        // Check callbackScript
        if (typeof callbackScript !== "string") {
            throw "Must specify a string for callbackScript to OrderTimer.";
        }
    }
}


/**
 * @private
 * A helper for the OrderTimer. It handles the timer portion of the logic. 
 * It actually consists of two timers... one for when to show the popup, and
 * another for how long the user has to click 'yes'.
 *
 * @constructor DoubleTimer
 * @param {object} popupObject - Object to use for showing popups.
 * @param {function} popupMethod - Method to call on the object.
 * @param {number} popupTime - Time to wait before showing the first popup.
 * @param {object} callbackObject - Object to use for no response.
 * @param {function} callbackMethod - Method to use for no response.
 * @param {callbackTime} callbackTime - Time to wait before going back to the main screen.
 */
function DoubleTimer(popupObject, popupMethod, popupTime, callbackObject, callbackMethod, callbackTime) {

    // Check constructor parameters to catch configuration errors early.
    _checkConstructorParameters(popupObject, popupMethod, popupTime, callbackObject, callbackMethod, callbackTime);

    // Store self for object context in events.
    var self = this;

    // Private variables.
    var _popupObject = popupObject;
    var _popupMethod = popupMethod;
    var _timeSeconds = popupTime;

    var _callbackObject = callbackObject;
    var _callbackMethod = callbackMethod;
    var _timePopup = callbackTime;

    // Use one timer for when to show the popup, and a second for when to 
    // kick the user back to the main screen if they don't make a choice.
    var _timer1 = new TimeoutTimer(self, _showPopup, _timeSeconds);
    var _timer2 = new TimeoutTimer(_callbackObject, _callbackMethod, _timeSeconds + _timePopup);

    // Start the countdown timers.
    self.start = function () {
        _timer1.start(); 
        _timer2.start();
    };

    // Stop all the countdown timers. 
    self.stop = function () {
        _timer1.stop();
        _timer2.stop();
    };

    // Restart the countdown timers.
    self.restart = function () {
        // Stop timers that may be already running.
        _timer1.stop();
        _timer2.stop();

        // Start the timers.
        _timer1.start();
        _timer2.start();
    };

    // SUPPORTING FUNCTIONS

    function _checkConstructorParameters(popupObject, popupMethod, popupTime, callbackObject, callbackMethod, callbackTime) {
        // Check popupObject
        if (typeof popupObject !== "object") {
            throw "DoubleTimer: Must specify a valid popupObject. Expected object and got " + popupObject;
        }

        // Check popupMethod
        if (typeof popupMethod !== "function") {
            throw "DoubleTimer: Must specify a function for popupMethod. Expected function and got " + popupMethod;
        }

        // Check popupTime
        if (typeof popupTime !== "number") {
            throw "DoubleTimer: Must specify a valid popupTime. Expected number and got " + popupTime;
        }

        // Check callbackObject
        if (typeof callbackObject !== "object") {
            throw "DoubleTimer: Must specify an object for callbackObject. Expected object and got " + callbackObject;
        }

        // Check callbackObject
        if (typeof callbackMethod !== "function") {
            throw "DoubleTimer: Must specify a valid method for callbackMethod. Expected function and got " + callbackMethod;
        }

        // Check callbackTime
        if (typeof callbackTime !== "number") {
            throw "DoubleTimer: Must specify a number for callbackTime. Expected number and got " + callbackTime;
        }
    }

    // Show the popup after the specified time interval. If the user doesn't respond
    // after the second interval, call the callback function.
    function _showPopup(args) {
        // Show the popup.
        _callFunction(_popupObject, _popupMethod, args);
    }

    // Explicitly call a specific function on a specific object with certain arguments.
    // Helps remove ambiguity for what the timer should do on a specific interval.
    function _callFunction(specifiedObject, specifiedMethod, specifiedArguments) {
        // Note: The arguments object is a local variable available within all functions.
        if (typeof specifiedObject !== "object") {
            throw "_callFunction: Must specify a valid object to call.";
        }
        if (typeof specifiedMethod !== "function") {
            throw "_callFunction: Must specify a valid function to call.";
        }
        specifiedMethod.call(specifiedObject, specifiedArguments);
    }
}
/**
 * The PhaseManager sets a div up for each phase; it keeps track of all the phases specified in the htmltheme;
 * it also keeps track of the current phase.
 * @constructor
 * @param phaseParams - an object that contains the theme and offlinePhase for UX.
 */
function PhaseManager(phaseParams) {
    var self = this;

    self.currentPhase = "";
    self.currentPhaseObject = {};
    self.clipsLoaded = 0;
    self.paymentClipsLoaded = 0;
    self.phases = [];
    self.clips = null;
    self.paymentClips = null;
    self.phaseId = "";
    self.phaseLoaded = function () { }; // event fired when the phase has been loaded
    self.phaseUnloaded = function () { }; // event fired when the phase is unloaded
    self.refreshPhase = false;

    $('#targets').empty();

    // Initialize additional properties for UX.
    if (_nex.context === "UX") {

        // add an offline div
        $('#targets').append('<div id="__offline" style="display:none" ></div>');

        // enum of phases for ux
        self.phaseType = {
            "SPLASH": "splash",
            "AUTH": "auth",
            "LOCATION": "location",
            "PREVIOUS_ORDERS": "previousorders",
            "ORDERING": "ordering",
            "POST_ORDERING": "postordering",
            "OFFLINE": "__offline",
            "PAYMENT": "payment",
            "SURVEY": "survey",
            "COMPLETE": "complete",
            "ORDER_GOVERNOR": "ordergovernor",
            "MENUBOARD": "menuboard",
            "SMS": "sms",
            "GREEN_RECEIPT": "greenreceipt",
            "DMD": "dmd",
            "STATUS": "status",
            "ACCOUNT_MANAGEMENT": "accountmanagement"
        };

        self.phaseMover = new PhaseMover("wrap");
        self.phaseMover.bind('moveUp', 'moveDown', 'moveLeft', 'moveRight');
        self.phaseMover.hide();

        // allow the user to choose different languages throughout the process
        _nex.assets.languageSwitcher = new LanguageSwitcher(_nex.assets.theme, "languageSwitcher", self);
        _nex.assets.languageSwitcher.hideButton();

        if (!phaseParams) {
            console.log("ERROR: Missing phaseParams to PhaseManager");
        }

        self.theme = phaseParams.theme;
        self.offlinePhase = phaseParams.offlinePhase || {
            id: self.phaseType.OFFLINE,
            CLIP: [
                {
                    id: "offline",
                    filename: "offline.html",
                    mediafolder: "html"
                }
            ]
        };
    }

    self.debugEnabled = false;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug(arguments);
        }
    };

    // Creates a div for each of the phases.
    self.loadTheme = function (phases) {

        // for ux, remove all phase target divs except for offline for existing phases
        if (_nex.context === "UX") {
            for (var j = 0; j < self.phases.length; j++) {
                if (self.phases[j].id !== self.offlinePhase.id) {
                    $('#' + self.phases[j].id).remove();
                }
            }
        }
        if (self.currentPhase !== 'splash') {
            self.currentPhase = "";
        }
        self.phases = phases;

        // create a target for each phase
        for (var i = 0; i < self.phases.length; i++) {
            $('#targets').append('<div id="' + self.phases[i].id + '" style="display:none" ></div>');
        }

        // for ux, add the offline phase as well
        if (_nex.context === "UX") {
            self.phases.push(self.offlinePhase);
        }
    };

    // Updates phases for location change
    self.updatePhases = function (phases) {
        self.phases = phases;
    };

    self.loadPhase = function (phaseid) {

        // empty the contents of current phase
        if (self.currentPhase !== '') {
            // phase unload
            self.phaseUnloaded();

            $('#' + self.currentPhase).css("display", "none");
            $('#' + self.currentPhase).empty();
        }

        if (self.phases !== undefined) {
            self.phaseId = phaseid;
            self.clips = self.findPhaseClips(phaseid);
        }
        else {
            self.clips = [];
        }

        self.currentPhase = phaseid;
        return self.clips;
    };

    //returns the PHASE object from the htmltheme.xml's PHASE node
    self.getPhaseObject = function (phaseId) {
        if ((phaseId === undefined) ||
            (phaseId === "")) {
            phaseId = self.currentPhase;
        }

        try {
            for (var i = 0; i < self.phases.length; i++) {
                if (self.phases[i].id === phaseId) {
                    return self.phases[i];
                }
            }
        }
        catch (ex) {
            console.log("Exception finding phase clips for phase " + phaseId + "!");
            console.log(ex);
        }

        return self.offlinePhase;
    }

    self.findPhaseClips = function (phaseId) {

        if ((phaseId === undefined) ||
            (phaseId === "")) {
            phaseId = self.currentPhase;
        }

        var clips = null;
        try {
            for (var i = 0; ((i < self.phases.length) && (clips === null)) ; i++) {
                if (self.phases[i].id === phaseId) {
                    clips = self.phases[i].CLIP;
                    clips = $.isArray(clips) ? clips : new Array(clips);
                }
            }
        }
        catch (ex) {
            console.log("Exception finding phase clips for phase " + phaseId + "!");
            console.log(ex);
        }

        if (clips === undefined || clips === null) {
            clips = [];
        }

        return clips;
    };

    self.changePhase = function (phaseId, callback, scriptCallback) {
        var logPrefix = "PhaseManager.js.changePhase: ";
        _nex.log.logger.publish(true, logPrefix + "called with phaseId " + phaseId);

        if (_nex.context === "UX") {

            //Turn off listeners during phase change
            if (_nex.utility.deviceListener) {
                _nex.utility.deviceListener.stop();
                _nex.utility.deviceListener = null;
            }

            //Only turn off dmd if we are truly leaving the splash phase
            if (_nex.assets.theme.dmdOnSplash && _nex.assets.theme.dmdOnSplash === 'true' && self.currentPhase === 'splash' && phaseId !== 'splash') {
                _nex.log.logger.publish(true, "Leaving splash phase so turning off dmd on splash");
                _nex.dmdPhase.hide();
            }

            if (phaseId === 'splash' && _nex.assets.theme.multiLocation == true && _nex.assets.currentThemeIndex !== 0) {
                _nex.assets.theme.switchLocationId();
            }

            self.phaseLoaded = callback || function () { };
            self.loadPhaseMover(phaseId);
            if (self.currentPhase === phaseId && self.refreshPhase === false) {
                _nex.log.logger.publish(true, logPrefix + "phase is already loaded. Calling callback.");

                if (self.currentPhase === "splash" && _nex.splashPhase.swipeToStartAction && _nex.greenReceipt && _nex.greenReceipt._greenReceiptEnabled()) {
                    _nex.log.logger.publish(true, logPrefix + "reloading splash phase because green receipts is enabled and you need a barcode listener.");
                    // check if the pos order scan action is enabled
                    if (_nex.splashPhase.actions.posorderscan) {
                        // listen for scanned pos orders
                        _nex.splashPhase.swipeToStartAction.startListening(_nex.splashPhase.recallScannedPOSOrder);
                    }
                    else {
                        _nex.splashPhase.swipeToStartAction.startListening(_nex.splashPhase.barcodeToStart);
                    }
                }

                self.phaseLoaded();
                return;
            }
        }
        //remove class from targets on phase change to prevent css mishaps
        $('#targets').removeAttr('class');
        $('#template').removeAttr('class');

        // load each clip
        self.clipsLoaded = 0;
        self.paymentClipsLoaded = 0;
        self.clips = self.loadPhase(phaseId);

        if (phaseId === 'payment' && _nex.context === "UX") {
            // Gather tenders available to use, and then filter out any payment clips that are not needed
            // do not apply tender filtering when checking on the available tenders
            var availableTenders = _nex.assets.theme.tendersAvailable(false);
            var newPaymentClips = [];
            for (var i = 0; i < self.clips.length; i++) {
                if (self.clips[i].hasOwnProperty("PAYMENTCLIP") && self.clips[i].PAYMENTCLIP.length > 0) {
                    for (var j = 0; j < self.clips[i].PAYMENTCLIP.length; j++) {
                        //always add the markup for select
                        if (availableTenders.indexOf(self.clips[i].PAYMENTCLIP[j].id) > -1 || self.clips[i].PAYMENTCLIP[j].id === 'select') {
                            newPaymentClips.push(self.clips[i].PAYMENTCLIP[j]);
                        }
                    }

                    self.clips[i].PAYMENTCLIP = newPaymentClips;
                }
            }
        }

        self.paymentClips = [];
        for (var i = 0; i < self.clips.length; i++) {
            // load each clip into the 'ordering' div
            var clipId = self.clips[i].id;

            if (clipId.length > 0) {
                var clipName = "clip-" + self.clips[i].id;
                var scriptUri = null;

                if (self.clips[i].hasOwnProperty('script')) {
                    scriptUri = self.clips[i].script;
                }

                if ($('#' + clipName).length > 0) {
                    $('#' + clipName).empty();
                } else {
                    $('#' + phaseId).append("<div id='" + clipName + "'></div>");
                }

                if (_nex.context !== "UX") {
                    var usebasethemefolder = false;
                    if (self.clips[i].hasOwnProperty('usebasethemefolder')) {
                        usebasethemefolder = self.clips[i].usebasethemefolder.toLowerCase() === 'true';
                    }
                    _iorderfast.nav.loadMedia((self.clips[i].mediafolder + "/" + self.clips[i].filename),
                        clipName,
                        scriptUri,
                        self.clipLoaded,
                        usebasethemefolder);
                } else {
                    var clip = self.clips[i];

                    self.theme.loadMedia((clip.mediafolder + "/" + clip.filename),
                        clipName,
                        scriptUri,
                        self.clipLoaded,
                        scriptCallback);

                    // If there are any payment clips load those as well.
                    if (clip.hasOwnProperty("PAYMENTCLIP") && clip.PAYMENTCLIP.length > 0) {
                        self.paymentClips = $.isArray(clip.PAYMENTCLIP) ? clip.PAYMENTCLIP : new Array(clip.PAYMENTCLIP);
                        self.loadPaymentClips(phaseId, clip);
                    }
                }

            } else {
                self.clipsLoaded++;
            }
        }
        if (self.clips.length === 0) {
            self.phaseLoaded();
        }
    };

    self.clipLoaded = function (mediaId, data, isPaymentClip) {
        $('#' + mediaId).append(data);

        if (isPaymentClip) {
            self.paymentClipsLoaded++;
        } else {
            self.clipsLoaded++;
        }
        // we want to make sure all the clips are loaded and all the payment clips
        if (self.clipsLoaded === self.clips.length && self.paymentClipsLoaded === self.paymentClips.length) {
            // let DOM updates finish
            window.setTimeout(function () {
                _nex.log.logger.publish(true, "PhaseManager.js.clipLoaded final clip loaded. Calling callback stored as phaseLoaded and displaying phase.");
                self.phaseLoaded();
                $('#' + self.currentPhase).css("display", "");
            }, 0);
        }

        // if quick start is enabled, hide these controls on the idling main menu screen
        if (_nex.context === "UX" && _nex.quickStart !== null && _nex.quickStart.enabled === true && _nex.quickStart.idle === true) {
            $("#ordering #clip-nutritionSummary").hide();
            $("#ordering #clip-controlbuttons").hide();
            $("#ordering #clip-receipt").hide();
        }
    };

    self.paymentClipLoaded = function (mediaId, data) {
        self.clipLoaded(mediaId, data, true);
    };

    // Load the payment clip children for a specific clip.
    // Assumes there is a clip id.
    // Does nothing if there aren't any <PAYMENTCLIP children.
    self.loadPaymentClips = function (phaseId, clip, paymentScriptLoaded) {

        var paymentClipArray = clip.PAYMENTCLIP;
        if (paymentClipArray) {
            for (var index = 0; index < paymentClipArray.length; index++) {
                var paymentClip = paymentClipArray[index];
                var paymentClipId = paymentClip.id;
                if (paymentClipId) {
                    var paymentClipName = "paymentclip-" + paymentClipId;
                    // Look for the script property. This is required currently.
                    var scriptUri = null;
                    if (paymentClip.hasOwnProperty('script')) {
                        scriptUri = paymentClip.script;
                    }

                    var usebasethemefolder = false;
                    if (paymentClip.hasOwnProperty('usebasethemefolder')) {
                        usebasethemefolder = paymentClip.usebasethemefolder.toLowerCase() === 'true';
                    }
                    // Append the div. We set the class to the hidden class for fine control over when we show the specific payment clips we want.
                    $('#' + phaseId).append("<div class='paymentclip' id='" + paymentClipName + "' style='display: none;'></div>");

                    // Load the related HTML into the div. Load the related script.
                    self.theme.loadMedia((paymentClip.mediafolder + "/" + paymentClip.filename),
                        paymentClipName,
                        scriptUri,
                        self.paymentClipLoaded,
                        paymentScriptLoaded,
                        usebasethemefolder);
                }
            }
        }
    };

    // This will change the phase to OFFLINE, and load the offline HTML file and JavaScript file.
    // Once the HTML is done it calls callback.
    // Once the JavaScript is done it calls scriptCallback.
    self.goOffline = function (callback, scriptCallback) {

        // center the offline screen
        var wrap = document.getElementById('wrap');
        if (wrap) {
            wrap.style.left = "0%";
            wrap.style.transform = 'translateX(0%)';
        }

        // load the offline media
        self.changePhase(self.phaseType.OFFLINE, function () {
            var offlineBgUrl = "";
            var fileName = "";
            try {
                if (_nex.assets.theme.hasOwnProperty('kiosk') && _nex.assets.theme.kiosk.offlinebg) {
                    fileName = _nex.assets.theme.kiosk.offlinebg;
                    if (itemFormatting && itemFormatting.menuImage) {
                        fileName = itemFormatting.menuImage(_nex.assets.theme.kiosk.offlinebg); // replace .swf with .png
                    } else {
                        console.log("Missing itemFormatting.menuImage function");// should never happen
                    }
                    offlineBgUrl = _nex.assets.theme.mediaPath();
                    offlineBgUrl += 'Other/';
                    offlineBgUrl += fileName;

                    console.log("prepending " + offlineBgUrl);
                    $("#offline-background-image").remove();
                    $("body").prepend('<div id="offline-background-image" style="background-image: url(' + offlineBgUrl + ')"></div>');
                }
            } catch (ex) {
                console.log("Exception prepending offline background: " + offlineBgUrl);
            }
            if (callback) {
                callback();
            }
        }, scriptCallback);
    };


    // Loads the phase mover for situations like drive-thru.
    self.loadPhaseMover = function (phaseId) {
        // This logic follows along with the Flash, where there is a PhaseMover that manages
        // where on the screen the phase is shown. For locked screens, sush as the OFFLINE and SPLASH,
        // there is no phase mover. On other screens, if the system is configured like a drive-thru, you get
        // the option of moving the screen around.

        // Positions 0-8 are top-left, top-center, etc.
        // The 9th option is 'touch' positioning, where it puts the screen where you touch.
        var TOUCH_POSITIONING = '9';

        // Setup screen moving.
        if (phaseId === self.phaseType.OFFLINE || phaseId === self.phaseType.SPLASH) {
            // Hide the screen mover for 'locked' phases like OFFLINE and SPLASH.
            self.phaseMover.reset();
            self.phaseMover.hide();
            _nex.assets.languageSwitcher.hideButton();
        } else {
            // Read the configuration.
            var splashTouchBehavior = (_nex.assets.theme.system.USERINTERFACE.hasOwnProperty("POSITION")) ? (_nex.assets.theme.system.USERINTERFACE.POSITION.align || 9) : 9;
            var resolution = (_nex.assets.theme.system.USERINTERFACE.hasOwnProperty("POSITION")) ? (_nex.assets.theme.system.USERINTERFACE.POSITION.resolution || 8) : 8;

            // Read any configuration overrides.
            if (_nex.splashPhase) {
                if (_nex.splashPhase.splashSettings) {
                    if (_nex.splashPhase.splashSettings.align) {
                        splashTouchBehavior = _nex.splashPhase.splashSettings.align;
                    }
                    if (_nex.splashPhase.splashSettings.resolution) {
                        resolution = _nex.splashPhase.splashSettings.resolution;
                    }
                }
                if (!_nex.splashPhase.handledSplashClick) {
                    // If we are coming from the touch on the splash screen,
                    // position according to the 'splash touch behavior' setting.
                    if (splashTouchBehavior === TOUCH_POSITIONING) {
                        self.phaseMover.show(_nex.splashPhase.clickX, _nex.splashPhase.clickY);
                    } else {
                        // all the others are 0-8 for the top-left, top-center, etc.
                        self.phaseMover.positionToSpot(splashTouchBehavior);
                        self.phaseMover.show();
                    }
                    _nex.assets.languageSwitcher.showButton();
                    _nex.splashPhase.handledSplashClick = true;
                }
            }

            // Resize.
            self.phaseMover.size(resolution);
        }
    };
};
/**
 * The PopupManager shows and hides popups.
 * @constructor
 */
function PopupManager(popupParams, callback) {
    var self = this;
    var bootstrap52 = "bootstrap 5.2";

    self.popupInfo = new Array();
    self.popupstarttime = null;

    // houses a list of ids of popups which shouldn't be auto closed by hideallpopups due to some workflows
    self.persistantPopups = new Array();

    // properties
    if (_nex.context === "UX") {
        self.popups = popupParams.popups;
        self.theme = popupParams.theme;

        if (self.popups.hasOwnProperty("POPUP")) {
            self.popupInfo = $.isArray(self.popups.POPUP) ? self.popups.POPUP : new Array(self.popups.POPUP);
        }
    } else {
        self.popups = popupParams;
        self.theme = _iorderfast.assets.theme;
    }

    self.debugEnabled = false;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug("PopupManager", arguments);
        }
    };

    self.initCallback = callback;

    // methods
    self.popupsLoaded = function (mediaId, data) {
        $('#' + mediaId).append(data).append(function () {
            $(document).trigger("popupsLoaded");
        });

        // console.log("popupManager - popupsLoaded");

        if (self.initCallback) {
            self.initCallback();
        }
    };

    // initialization
    if (self.popups !== undefined) {
        // create a target for the popups
        // load it into the targets
        var popups = $("#targets").find("#popups");
        if (popups.length > 0) {
            popups.remove();
        }
        $('#targets').append('<div id="' + self.popups.id + '" ></div>');

        var scriptUri = null;
        if (self.popups.hasOwnProperty('script')) {
            scriptUri = self.popups.script;
        }

        if (_nex.context === "UX") {
            self.theme.loadMedia((self.popups.mediafolder + "/" + self.popups.filename),
                self.popups.id,
                scriptUri,
                self.popupsLoaded);
        } else {
            var usebasethemefolder = false;
            if (self.popups.hasOwnProperty('usebasethemefolder')) {
                usebasethemefolder = self.popups.usebasethemefolder.toLowerCase() === 'true';
            }
            _iorderfast.nav.loadMedia((self.popups.mediafolder + "/" + self.popups.filename),
                self.popups.id,
                scriptUri,
                self.popupsLoaded,
                usebasethemefolder);
        }

    }

    self._getPopup = function (id) {
        var popup = null;

        for (var i = 0; (i < self.popupInfo.length) && (popup === null); i++) {
            if (self.popupInfo[i].id.toLowerCase() === id.toLowerCase()) {
                popup = self.popupInfo[i];
            }
        }

        return popup;
    }

    // Used for logging to tell popups apart.
    self.id = 0;
    self.getNextPopupId = function () {
        self.id++;
        return self.id;
    };

    self.reloadPopup = function (jElement, callback) {
        if (self.popups !== undefined) {
            // create a target for the popups
            // load it into the targets
            var popups = jElement.find("#popups");
            if (popups.length > 0) {
                popups.remove();
            }
            jElement.append('<div id="' + self.popups.id + '" ></div>');

            var scriptUri = null;
            if (self.popups.hasOwnProperty('script')) {
                scriptUri = self.popups.script;
            }

            if (_nex.context === "UX") {
                self.theme.loadMedia((self.popups.mediafolder + "/" + self.popups.filename),
                    self.popups.id,
                    scriptUri,
                    self.popupsLoaded);
            } else {
                var usebasethemefolder = false;
                if (self.popups.hasOwnProperty('usebasethemefolder')) {
                    usebasethemefolder = self.popups.usebasethemefolder.toLowerCase() === 'true';
                }
                _iorderfast.nav.loadMedia((self.popups.mediafolder + "/" + self.popups.filename),
                    self.popups.id,
                    scriptUri,
                    self.popupsLoaded,
                    usebasethemefolder);
            }
        }

        if (callback) {
            callback();
        }
    }

    /*
     * Parameters:
     * popup - object of properties of the popoup
     * {
     *  name: (string),
     *  message: (string),
     *  buttons: [
     *      text: (string),
     *      clickEvent: (string)
     *  ]
     * }
     */
    self.showPopup = function (popupProp, callback, timeout) {
        // The callback will be called once the popup is hidden.
        // If a callback is needed once the popup is shown use the onShownCallback property.


        var popupHtml = null;
        if (typeof popupProp === "object") {
            popupProp.id = popupProp.id || self.getNextPopupId();

            var logPrefix = "PopupManager.js.showPopup." + popupProp.name + "." + popupProp.id + ": ";
            _nex.log.logger.publish(true, logPrefix + " enter");

            popupHtml = $('#' + popupProp.name);
            if (popupHtml.length > 0) {
                // Based on this article: https://github.com/twbs/bootstrap/issues/11793
                // Let’s remove the "fade" class from all the popups. This remove the animation which needs to complete before the "shown" event fires. 
                popupHtml.removeClass("fade");
                var messageText = popupHtml.find('#messageText');
                if ((messageText.length > 0) && (popupProp.message.length > 0)) {
                    messageText.empty();
                    messageText.append(popupProp.message);
                    if (_nex.kviReader) {
                        messageText.attr("tabindex", "1");
                    }
                }

                //any popup can have an optional descriptionText div to display a more detailed message
                var descriptionText = popupHtml.find('#descriptionText');
                if (descriptionText && (descriptionText.length > 0) && popupProp.description && (popupProp.description.length > 0)) {
                    descriptionText.empty();
                    descriptionText.append(popupProp.description);
                    if (_nex.kviReader) {
                        messageText.attr("tabindex", "1");
                    }
                }

                if (popupProp.hasOwnProperty("roundUpYesAmount")) {
                    var roundUpYesAmountText = popupHtml.find('#roundUpYesAmountText');
                    if ((roundUpYesAmountText.length > 0) && (popupProp.roundUpYesAmount.length > 0)) {
                        roundUpYesAmountText.empty();
                        roundUpYesAmountText.append(popupProp.roundUpYesAmount);
                    }
                }
                if (popupProp.hasOwnProperty("roundUpNoAmount")) {
                    var roundUpNoAmountText = popupHtml.find('#roundUpNoAmountText');
                    if ((roundUpNoAmountText.length > 0) && (popupProp.roundUpNoAmount.length > 0)) {
                        roundUpNoAmountText.empty();
                        roundUpNoAmountText.append(popupProp.roundUpNoAmount);
                    }
                }

                if (popupProp.hasOwnProperty("header")) {
                    var headerText = popupHtml.find('#headerText');
                    if ((headerText.length > 0) && (popupProp.header.length > 0)) {
                        headerText.empty();
                        headerText.append(popupProp.header);
                    }
                }
                if (popupProp.hasOwnProperty("subHeader")) {
                    var subHeaderText = popupHtml.find('#subHeaderText');
                    if ((subHeaderText.length > 0) && (popupProp.subHeader.length > 0)) {
                        subHeaderText.empty();
                        subHeaderText.append(popupProp.subHeader);
                    }
                }
                if (popupProp.hasOwnProperty("amount")) {
                    var amountText = popupHtml.find('#amountText');
                    if ((amountText.length > 0) && (popupProp.amount.length > 0)) {
                        amountText.empty();
                        amountText.append(popupProp.amount);
                    }
                }
                if (popupProp.hasOwnProperty("amountType")) {
                    var amountTypeText = popupHtml.find('#amountTypeText');
                    if ((amountTypeText.length > 0) && (popupProp.amountType.length > 0)) {
                        amountTypeText.empty();
                        amountTypeText.append(popupProp.amountType);
                    }
                }

                if (popupProp.hasOwnProperty("setContent")) {
                    popupProp.setContent(popupHtml);
                }

                self.debug(popupProp.buttons);
                if (popupProp.buttons !== undefined) {
                    var firstCustomPosition = -1;
                    for (var i = 0; i < popupProp.buttons.length; i++) {
                        var button = popupHtml.find("#" + popupProp.buttons[i].id);
                        if (button.length > 0) {
                            // reset the state of the button
                            button.button();

                            // Hide the button if the hidden property is set to true.
                            if (popupProp.buttons[i].hidden) {
                                button.hide();
                            } else {
                                button.show();
                            }

                            if (popupProp.buttons[i].id.startsWith("customtype")) {
                                if (firstCustomPosition === -1) {
                                    firstCustomPosition = i;
                                }
                                if (_nex.context === "UX") {
                                    if (!_nex.assets.theme.kiosk.PAYMENTPROFILE.ORDERTYPE.hasOwnProperty("CUSTOM")) {
                                        button.hide();
                                    }
                                    else {
                                        if (_nex.assets.theme.kiosk.PAYMENTPROFILE.ORDERTYPE.CUSTOM[i - firstCustomPosition] && _nex.assets.theme.kiosk.PAYMENTPROFILE.ORDERTYPE.CUSTOM[i - firstCustomPosition].enabled === "true") {
                                            popupProp.buttons[i].text = _nex.assets.theme.kiosk.PAYMENTPROFILE.ORDERTYPE.CUSTOM[i - firstCustomPosition].name;
                                        }
                                        else {
                                            button.hide();
                                        }
                                    }
                                }
                                else {
                                    if (!_nex.assets.theme.paymentProfile.hasOwnProperty("CUSTOM")) {
                                        button.hide();
                                    }
                                    else {
                                        if (_nex.assets.theme.paymentProfile.CUSTOM[i - firstCustomPosition] && _nex.assets.theme.paymentProfile.CUSTOM[i - firstCustomPosition].enabled === "true") {
                                            popupProp.buttons[i].text = _nex.assets.theme.paymentProfile.CUSTOM[i - firstCustomPosition].name;
                                        }
                                        else {
                                            button.hide();
                                        }
                                    }
                                }
                            }
                            // Show button text if it exists.
                            if (popupProp.buttons[i].text !== undefined) {
                                button.empty();
                                button.append(popupProp.buttons[i].text);
                            }

                            // Setup the click event.
                            var clickEvent = popupProp.buttons[i].clickEvent || "";

                            // Only for UX, also play a button hit sound.
                            if (_nex.context === "UX") {
                                if (clickEvent.length > 0) {
                                    clickEvent = "_nex.assets.soundManager.playButtonHit();" + clickEvent;
                                }
                            }

                            // Set the event info.
                            self.debug("setting click event to " + clickEvent);
                            button.attr("onclick", clickEvent);
                            if (_nex.kviReader) {
                                if (!button.attr("tabindex")) {
                                    button.attr("tabindex", "1");

                                }
                                // For things like the phonepad popup we need to add tabindexes to the buttons.
                                $(".symbol, input, textarea").attr("tabindex", "1");
                            }
                        }
                    }
                }

                // Before we show the modal, we have to setup the onShowCallback.
                if (popupProp.hasOwnProperty('onShowCallback') &&
                    (popupProp.onShowCallback) && (typeof popupProp.onShowCallback === "function")) {
                    _nex.log.logger.publish(true, logPrefix + "Listening for shown.bs.modal");
                    popupHtml.off('shown.bs.modal');
                    popupHtml.on('shown.bs.modal', function () {
                        _nex.log.logger.publish(true, logPrefix + "Received shown.bs.modal event.");
                        self._kviReader(messageText);
                        window.setTimeout(function () {
                            popupProp.onShowCallback();
                            popupProp.onShowCallback = function () { }; // reset the callback after so it is not available when the popup is reused
                        }, 0);

                    });
                } else {
                    popupHtml.off('shown.bs.modal');
                    popupHtml.on('shown.bs.modal', function () {
                        _nex.log.logger.publish(true, logPrefix + "PopupManager.js.showPopup " + popupProp.name + " is now shown for KVI.");
                        self._kviReader(messageText);
                    });
                }

                if (self.usingClassicFramework()) {
                    // Showing modal at this point.
                    // Anytime we show the modal we want to log something.
                    var logMessage = "(Calling popupHtml.modal('show'). Showing modal " + popupProp.name + " with message " + popupProp.message + ")";
                    _nex.log.logger.publish(true, logPrefix + logMessage);
                    popupHtml.modal('show');
                }
                else {
                    // Anytime we show the modal we want to log something.
                    var logMessage = "(Calling myModal.show. Showing modal " + popupProp.name + " with message " + popupProp.message + ")";

                    var myModal = new bootstrap.Modal(popupHtml);
                    myModal.show();
                }
                
                if (self._kviReader && self._kviReader.rebind) {
                    self._kviReader.rebind();
                }

                // set the start time, if the popup type uses a delay
                if (popupProp.usedelay) {
                    self.popupstarttime = new Date();
                }

                if (_nex.context === "UX") {
                    // Move the backdrop under popup, but in front of the rest of the page.                    
                    $(".modal-backdrop").appendTo("#wrap");
                    if (popupProp.autotimeout) {

                        var defaultCallback = function () {
                            _nex.log.logger.publish(true, logPrefix + "popup hit an autotimeout.");
                            popupHtml.modal('hide');
                        }
                        popupProp.timeoutTimerId = setTimeout(popupProp.timeoutCallback || defaultCallback, timeout || 4000);
                    }

                    // play voiceover
                    if (popupProp.hasOwnProperty("voiceover") &&
                        popupProp.voiceover.length > 0) {

                        var voiceover = popupProp.voiceover;
                        var popupInfo = self._getPopup(popupProp.name);
                        if ((popupInfo !== null) &&
                            popupInfo.hasOwnProperty("voiceover") &&
                            popupInfo.voiceover.length > 0) {
                            voiceover = popupInfo.voiceover;
                        }

                        _nex.assets.soundManager.playVoiceover(voiceover);
                    }
                }

                popupHtml.off('hidden.bs.modal');

                // If there is a callback, call it when the popup hides.
                if (callback !== undefined) {
                    _nex.log.logger.publish(true, logPrefix + "Listening for hidden.bs.modal");
                    popupHtml.on('hidden.bs.modal', function (e) {
                        _nex.log.logger.publish(true, logPrefix + "Received hidden.bs.modal event");
                        try {
                            if (popupProp.hasOwnProperty("clearContent")) {
                                popupProp.clearContent(popupHtml);
                            }
                        } catch (e) { }
                        if (!_nex.timingOut) {
                            _nex.log.logger.publish(true, logPrefix + "is not timing out to the splash. Calling callback.");
                            if (self.usingClassicFramework()) {
                                callback();
                            }
                            else {
                                //For updated version of bootstrap, onclick events are processed after hidden.bs.modal event
                                //use setTimeout with no delay to defer callback execution until the stack is clear (and 
                                //onclick events have been processed)
                                setTimeout(callback);
                            }
                        } else {
                            // We are in the process of going back to the splash screen. Don't call any callbacks at this moment.
                            _nex.log.logger.publish(true, logPrefix + "is timing out to the splash. Skipping callback.");
                            window.setTimeout(function () {
                                _nex.log.logger.publish(true, logPrefix + "_nex.timingOut is now false");
                                _nex.timingOut = false;
                            }, 0);
                        }
                    });
                }
            } else {
                console.error("PopupManager: popup " + popupProp.name + " not found");
                if (callback !== undefined) {
                    callback();
                }
            }
        } else {
            console.error("PopupManager: Could not find popup " + popupProp.name);
        }
        return popupHtml;
    };

    // Helper for reading text on the popup to the visually impaired.
    self._kviReader = function ($messageText) {
        if (_nex.kviReader && _nex.kviReader.rebind) {
            _nex.kviReader.rebind();
            if ($messageText.length > 0) {
                $messageText.focus()
            }
        }
    };

    self.usingClassicFramework = function () {
        return _nex.assets.theme.frontEndFrameworkVersion !== bootstrap52;
    }

    // Hide a specific popup.
    self.hidePopup = function (popupProp, callback) {

        // The name of the popup is the id of the element.
        var elementId = popupProp.name;

        // remove it from the persistant popup list
        self.removePopupPersistant(elementId);

        // Use jQuery to get and hide the element.
        var element = $("#" + elementId);

        var logPrefix = "PopupManager.js.hidePopup." + elementId + "." + (popupProp.id ? popupProp.id : "") + ": ";
        _nex.log.logger.publish(true, logPrefix + "enter");

        if (element.length <= 0 && callback) {
            _nex.log.logger.publish(true, logPrefix + "does not exist calling callback early and not waiting for it to be hidden.");
            callback();
            return;
        }

        if (elementId === "popup-processing") {
            // set the delay
            var delay = 0;
            if (popupProp.usedelay !== undefined && popupProp.usedelay && self.theme.system.USERINTERFACE.popupdelaytime !== undefined && self.theme.system.USERINTERFACE.popupdelaytime !== "" && $.isNumeric(self.theme.system.USERINTERFACE.popupdelaytime)) {
                var delaytimesetting = 0;
                delay = 1500; // delay default 1.5 seconds. Setting it in here in the case there should be no delay
                // check for the delay setting in system.xml
                delaytimesetting = Number(self.theme.system.USERINTERFACE.popupdelaytime);
                if (delaytimesetting < delay) {
                    delaytimesetting = delay;
                }
                // subtract the time the popup has already been open
                delay = delaytimesetting - self.popupElapsedTime(self.popupstarttime);
                // delay
                if (delay < 0) {
                    delay = 0;
                }
                // reset the global variable
                self.popupstarttime = null;
            }

            _nex.log.logger.publish(true, logPrefix + "enter popup-processing branch");

            // If a callback was given, call it.
            if (callback !== undefined) {
                _nex.log.logger.publish(true, logPrefix + "listening for hidden.bs.modal event");
                element.off('hidden.bs.modal');
                element.on('hidden.bs.modal', function (e) {
                    _nex.log.logger.publish(true, logPrefix + "received hidden.bs.modal. Calling callback.");
                    element.off('hidden.bs.modal');
                    callback();
                });
            } else {
                _nex.log.logger.publish(true, logPrefix + "No callback was defined.");
            }

            _nex.log.logger.publish(true, logPrefix + "Calling setTimeout to hide the popup after " + delay);
            setTimeout(function () {
                if (element.length > 0) {
                    // Because we are using .modal('show') to show the popup, use .modal('hide') to hide it.
                    if (!element.is(":visible") && callback) {
                        _nex.log.logger.publish(true, logPrefix + "the delay has completed and the popup is not visible. Calling callback early and not waiting for it to be hidden.");
                        callback();
                        return;
                    } else {
                        _nex.log.logger.publish(true, logPrefix + "the delay has completed and the popup is visible. Hiding the modal and removing backdrop.");
                        element.modal("hide");
                    }
                }
                else {
                    // For the UX previewer, suppress the error that the popup is missing.
                    if (!inPreviewer()) {
                        console.log("popupManager: Missing element " + elementId + " to hide.");
                    }
                }
            }, delay);
        } else {
            // If a callback was given, call it when the popup is hidden.
            if (callback !== undefined) {
                _nex.log.logger.publish(true, logPrefix + "Listening for hidden.bs.modal.");
                element.off('hidden.bs.modal');
                element.on('hidden.bs.modal', function (e) {
                    element.off('hidden.bs.modal');
                    _nex.log.logger.publish(true, logPrefix + "Received hidden.bs.modal event. Calling callback.");
                    callback();
                });
            } else {
                _nex.log.logger.publish(true, logPrefix + "No callback was defined.");
            }

            if (element.length > 0) {
                // Because we are using .modal('show') to show the popup, use .modal('hide') to hide it.
                _nex.log.logger.publish(true, logPrefix + "calling element.modal('hide').");
                element.modal("hide");
            }
            else {
                // For the UX previewer, suppress the error that the popup is missing.
                if (!inPreviewer()) {
                    console.log("popupManager: Missing element " + elementId + " to hide.");
                }
            }
        }
    };

    // Hide not just one popup, but all the popups.
    self.hideAllPopups = function (callback) {
        var logPrefix = "PopupManager.js.hideAllPopups: ";
        _nex.log.logger.publish(true, logPrefix + "enter");

        var modalCount = $(".modal:visible").length;

        // If there aren't any modals to close, simply return early.
        if (modalCount <= 0) {
            _nex.log.logger.publish(true, logPrefix + "No visible popups calling callback.");
            if (callback) {
                callback();
            }
            return;
        }

        // This is a safer way to close all modals.
        // They must be closed one at a time.
        // Also, only try to close visible modals.
        var id = "";
        $(".modal:visible").each(function (index) {
            // in case we have some popups that need to be addressed and should not be closed with everything
            if (self.persistantPopups.indexOf($(this)[0].id) >= 0) {
                _nex.log.logger.publish(true, logPrefix + "skip hiding popup #" + index + " " + $(this).id);
                return;
            }

            if (index !== (modalCount - 1)) {
                // all the popups beside the last one
                _nex.log.logger.publish(true, logPrefix + "hiding popup #" + index);
                $(this).modal("hide");
            } else {
                // last one, when it is hidden, call the callback.
                _nex.log.logger.publish(true, logPrefix + "hiding last popup #" + index);
                $(this).off('hidden.bs.modal');
                if (callback &&
                    self.persistantPopups.length === 0) {
                    $(this).on('hidden.bs.modal', function (e) {
                        $(this).off('hidden.bs.modal');
                        _nex.log.logger.publish(true, logPrefix + "last popup is hidden calling callback");
                        callback();
                    });
                }
                $(this).modal("hide");
            }
        });
    };

    // Helper to change just the text on the popup.
    self.changePopupText = function (popupProp, newText) {

        if (typeof popupProp !== "object") {
            console.log("Invalid popupProperty passed to changePopupText");
            return;
        }

        var popupHtml = $('#' + popupProp.name);
        if (popupHtml.length > 0) {
            var $messageText = $(popupHtml).find("#messageText");
            if ($messageText.length > 0) {
                $messageText.text(newText);
            }
        }
    };

    // determine the amount of time the popup has been open
    self.popupElapsedTime = function (starttime) {
        var timeperiod = 0;
        var currdatetime = new Date();

        // if the starttime is valid
        if (starttime != undefined && $.isNumeric(starttime.getTime())) {
            // milliseconds between start and now 
            timeperiod = currdatetime.getTime() - starttime.getTime();
            if (timeperiod < 0) {
                timeperiod = 0;
            }
        }
        return timeperiod;
    };

    // make popup persist over hide all popups in some scenarios where we try and clear everything out
    self.makePopupPersistant = function (popupName) {
        if (self.persistantPopups.indexOf(popupName) === -1) {
            self.persistantPopups.push(popupName);
        }
    }

    // removes the persistant flag
    self.removePopupPersistant = function (popupName) {
        if (self.persistantPopups.indexOf(popupName) >= 0) {
            self.persistantPopups.splice(self.persistantPopups.indexOf(popupName), 1);
        }
    }

    self.errorPopup = {
        name: "popup-error",
        message: "",
        buttons: [],
        autotimeout: true
    };

    self.messagePopup = {
        name: "popup-message",
        message: "",
        buttons: [],
        autotimeout: true
    };

    self.processingPopup = {
        name: "popup-processing",
        message: "Processing...",
        buttons: [],
        usedelay: false,
        onShowCallback: function () { }
    };

    self.quantityPopup = {
        name: "popup-quantity",
        message: "",
        buttons: []
    };

    self.futurePopup = {
        name: "popup-future",
        message: "",
        buttons: [
            {
                id: "yes",
                text: self.theme.getTextAttribute("ORDER", "yes", "YES"),
                clickEvent: ""
            },
            {
                id: "no",
                text: self.theme.getTextAttribute("ORDER", "no", "NO"),
                clickEvent: ""
            }
        ]
    };

    self.yesNoPopup = {
        name: "popup-yes-no",
        message: "",
        buttons: [
            {
                id: "yes",
                text: self.theme.getTextAttribute("ORDER", "yes", "YES"),
                clickEvent: ""
            },
            {
                id: "no",
                text: self.theme.getTextAttribute("ORDER", "no", "NO"),
                clickEvent: ""
            }
        ]
    };

    self.yesNoDismissPopup = {
        name: "popup-yes-no-dismiss",
        header: "",
        message: "",
        buttons: [
            {
                id: "dismiss",
                text: self.theme.getTextAttribute("ORDER", "dismiss", "DISMISS"),
                clickEvent: ""
            },
            {
                id: "yes",
                text: self.theme.getTextAttribute("ORDER", "yes", "YES"),
                clickEvent: ""
            },
            {
                id: "no",
                text: self.theme.getTextAttribute("ORDER", "no", "NO"),
                clickEvent: ""
            }
        ]
    };

    self.charityYesNoPopup = {
        name: "popup-charity-yes-no",
        message: "",
        roundUpYesAmount: "",
        roundUpNoAmount: "",
        buttons: [
            {
                id: "yes",
                text: self.theme.getTextAttribute("ORDER", "yes", "YES"),
                clickEvent: ""
            },
            {
                id: "no",
                text: self.theme.getTextAttribute("ORDER", "no", "NO"),
                clickEvent: ""
            }
        ]
    };

    self.SelectReasonCode = {
        name: "popup-reasoncode",
        message: "",
        buttons: [
            {
                id: "cancel",
                text: "Cancel",
                clickEvent: ""
            }
        ]
    };

    self.SetupSelectReasonCodePopup = function (e, arrayOfCodes) {
        var target = e;
        var reasonCodeDiv = document.getElementById("reasoncodeX");

        var priorList = document.getElementsByClassName("reasoncodelistitem");
        $(priorList).remove();

        var lastDiv = reasonCodeDiv;
        for (var i = 0; i < arrayOfCodes.length; i++) {
            var rcDiv = reasonCodeDiv.cloneNode(true);
            $(rcDiv).text(arrayOfCodes[i].Text);
            $(rcDiv).attr("id", "reasoncode" + i.toString());
            $(rcDiv).addClass("reasoncodelistitem");

            if (_nex.context === "UX") {

                var reasonId = arrayOfCodes[i].id;
                var reasonCode = arrayOfCodes[i].code;
                var buttonText = arrayOfCodes[i].text;

                $(rcDiv).text(buttonText);
                $(rcDiv).attr("onclick", "_nex.payment.addSelectedReasonCode('" + reasonId + "','" + reasonCode + "'" + ")");
            }
            else {
                $(rcDiv).attr("onclick", "AssignReasonCode(" + "'" + arrayOfCodes[i].Text + "', '" + arrayOfCodes[i].RCId + "'" + ")");
            }

            $(rcDiv).insertAfter(lastDiv);
            $(rcDiv).show();

            lastDiv = $(rcDiv);
        }
        $(reasonCodeDiv).hide();

    };

    self.ReasonCodeGuestCount = {
        name: "popup-reasoncodecount",
        message: "",
        buttons: [
            {
                id: "ok",
                text: "Ok",
                clickEvent: ""
            }
        ]
    };

    self.dicoPopup = {
        name: "popup-dico",
        message: "",
        buttons: [
            {
                id: "dinein",
                text: self.theme.getTextAttribute("ORDER", "dinein", "DINE IN"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "takeout",
                text: self.theme.getTextAttribute("ORDER", "takeout", "TAKE OUT"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "drivethru",
                text: self.theme.getTextAttribute("ORDER", "drivethru", "DRIVE THRU"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "delivery",
                text: self.theme.getTextAttribute("ORDER", "delivery", "DELIVERY"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype1",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom1text", "CUSTOM1"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype2",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom2text", "CUSTOM2"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype3",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom3text", "CUSTOM3"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype4",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom4text", "CUSTOM4"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype5",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom5text", "CUSTOM5"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype6",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom6text", "CUSTOM6"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype7",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom7text", "CUSTOM7"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype8",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom8text", "CUSTOM8"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype9",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom9text", "CUSTOM9"),
                clickEvent: "",
                hidden: ""
            },
            {
                id: "customtype10",
                text: self.theme.getTextAttribute("ORDERREVIEW", "custom10text", "CUSTOM10"),
                clickEvent: "",
                hidden: ""
            }
        ],
        voiceover: "Dine In or Take Out.mp3"
    };

    self.needMoreTimePopup = {
        name: "popup-need-more-time",
        message: "",
        buttons: [
            {
                id: "yes",
                text: self.theme.getTextAttribute("ORDER", "yes", "YES"),
                clickEvent: ""
            }
        ],
        voiceover: "Need More Time.mp3"
    };

    self.dismissibleMessagePopup = {
        name: "popup-dismissible-message",
        message: "",
        buttons: [
            {
                id: "dismissibleok",
                text: self.theme.getTextAttribute("ORDER", "ok", "OK"),
                clickEvent: ""
            }
        ],

    };

    self.menuAnnouncementPopup = {
        name: "popup-menu-announcement",
        header: "",
        message: "",
        buttons: [
            {
                id: "closeBtn",
                text: self.theme.getTextAttribute("ORDER", "x", "X"),
                clickEvent: "_nex.assets.popupManager.hideAllPopups()",

                id: "dismissibleok",
                text: self.theme.getTextAttribute("ORDER", "ok", "OK"),
                clickEvent: ""
            }
        ],
    };

    self.menuDiscountVerificationPopup = {
        name: "popup-menudiscount-verification",
        message: "",
        buttons: [
            {
                id: "yesAgree",
                text: self.theme.getTextAttribute("MENUDISCOUNTVERIFICATION", "yesAgree", "Yes, I agree"),
                clickEvent: ""
            },
            {
                id: "noAgree",
                text: self.theme.getTextAttribute("MENUDISCOUNTVERIFICATION", "noAgree", "I don't agree"),
                clickEvent: ""
            }
        ]
    };

    self.ageVerificationPopup = {
        name: "popup-age-verification",
        header: "",
        message: "",
        buttons: [
            {
                id: "over21",
                text: self.theme.getTextAttribute("AGEVERIFICATION", "over21", "I am over 21"),
                clickEvent: ""
            },
            {
                id: "under21",
                text: self.theme.getTextAttribute("AGEVERIFICATION", "under21", "I am under 21"),
                clickEvent: ""
            }
        ]
    };

    self.frVerificationPopup = {
        name: "popup-fr-verification", // we re-use the age verification popup for facial recognition verification
        header: "",
        message: "",
        buttons: [
            {
                id: "fryes",
                text: self.theme.getTextAttribute("FRVERIFICATION", "fryes", "I AGREE"),
                clickEvent: ""
            },
            {
                id: "frno",
                text: self.theme.getTextAttribute("FRVERIFICATION", "frno", "NO, THANKS"),
                clickEvent: ""
            }
        ]
    };

    self.nutritionPopup = {
        name: "popup-nutrition",
        header: "",
        message: "",
        buttons: [],
        item: null,
        setContent: function (popupHtml) {
            if (this.item !== null) {
                self.theme.setNutrition(this.item, popupHtml, false);
            }
        }
    };

    // Popup for on screen keyboard
    self.keyboardPopup = {
        name: "popup-keyboard",
        message: "",
        buttons: [
            {
                id: "ok", // This might be 'save' in the HTML. If so it needs to be fixed in the HTML by the UX team.
                text: self.theme.getTextAttribute("ORDER", "keyboardsave", "SAVE"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "keyboardcancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    // Popup for on screen keyboard with additional keys to help with email
    self.emailPopup = {
        name: "popup-email",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "save", "SAVE"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    // Popup for just entering numbers.
    self.numpadPopup = {
        name: "popup-numpad",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "ok", "OK"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ],
        onShowCallback: function () { }
    };

    self.upcpadPopup = {
        name: "popup-upcpad",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "save", "SAVE"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    // Popup for entering a pin
    self.pinpadPopup = {
        name: "popup-pinpad",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "save", "SAVE"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    // Popup for a phon enumber
    self.phonepadPopup = {
        name: "popup-phonepad",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "ok", "OK"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };
    // Popup for name
    self.NamePopup = {
        name: "popup-name",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "namepopupok", "OK"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "namepopupcancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };
    // Popup for name
    self.PagerPopup = {
        name: "popup-pager",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "ok", "OK"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ],
        onShowCallback: function () { }
    };
    self.orderOptionsPopup = {
        name: "popup-orderOptions",
        message: "",
        buttons: [
            {
                id: "lookupPin",
                text: self.theme.getTextAttribute("ORDER", "pin", "I HAVE AN ORDER PIN"),
                clickEvent: ""
            },
            {
                id: "previousOrder",
                text: self.theme.getTextAttribute("ORDER", "previous", "LOOKUP PREVIOUS ORDERS"),
                clickEvent: ""
            },
            {
                id: "newOrder",
                text: self.theme.getTextAttribute("ORDER", "new", "START A NEW ORDER"),
                clickEvent: ""
            }
        ]
    };

    self.lookupPopupVideo = {
        name: "popup-lookupvideo",
        message: "",
        buttons: [
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ],
        setContent: function (popupHtml) {
            // Show the video feed.
            self.theme.setVideoFeed(popupHtml);
        },
        clearContent: function (popupHtml) {
            self.theme.clearVideoFeed(popupHtml);
        },
        autotimeout: false
    };

    self.lookupPopup = {
        name: "popup-lookup",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("ORDER", "ok", "OK"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    self.lookupRewardsPopup = {
        name: "popup-lookuprewards",
        message: "",
        buttons: [
            {
                id: "cancel",
                text: self.theme.getTextAttribute("NEXOFFERS", "cancellookuprewards", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    self.previousItemsPopOut = {
        name: "popup-previousOrders",
        message: "",
        buttons: [
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    self.offersPopup = {
        name: "popup-offers",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("OFFERS", "ok", "OK"),
                clickEvent: ""
            }
        ]
    };

    self.availableTendersPopup = {
        name: "popup-available-tenders",
        message: "",
        description: "",
        amount: "",
        buttons: [
            {
                id: "okTender",
                text: self.theme.getTextAttribute("ORDER", "ok", "OK"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("ORDER", "cancel", "CANCEL"),
                clickEvent: ""
            }
        ]
    };

    self.selectLanguagePopup = {
        name: "popup-language",
        message: ""
    };

    self.nexRewardsPopup = {
        name: "popup-nexsignup",
        message: "",
        buttons: [
            {
                // The yes button has special styling on it at times... so the button may appear larger on this popup (for example) if we just give it an id of 'yes'... 
                // Changes to nexsignup-yes to differentiate it.
                id: "nexsignup-yes",
                text: self.theme.getTextAttribute("ORDER", "yes", "YES"),
                clickEvent: ""
            },
            {
                id: "nexsignup-signup",
                text: self.theme.getTextAttribute("ORDER", "signup", "SIGN UP"),
                clickEvent: ""
            },
            {
                id: "nexsignup-skip",
                text: self.theme.getTextAttribute("ORDER", "skip", "SKIP"),
                clickEvent: ""
            },

        ]
    };

    self.tipPopupAmount = {
        name: "popup-tip-amount",
        message: "",
        buttons: [
            {
                id: "btnOther",
                text: self.theme.getTextAttribute("TIP", "other", "Other"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("TIP", "cancel", "Cancel"),
                clickEvent: ""
            }
        ]
    };

    self.tipPopupOther = {
        name: "popup-tip-other",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("TIP", "ok", "Ok"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("TIP", "cancel", "Cancel"),
                clickEvent: ""
            },

        ]
    };

    self.fundPopupAmount = {
        name: "popup-fund-amount",
        message: "",
        description: "",
        buttons: [
            {
                id: "btnOtherFund",
                text: self.theme.getTextAttribute("FUND", "other", "Other"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("FUND", "cancel", "Cancel"),
                clickEvent: ""
            }
        ]
    };

    self.fundPopupOther = {
        name: "popup-fund-other",
        message: "",
        buttons: [
            {
                id: "ok",
                text: self.theme.getTextAttribute("FUND", "ok", "Ok"),
                clickEvent: ""
            },
            {
                id: "cancel",
                text: self.theme.getTextAttribute("FUND", "cancel", "Cancel"),
                clickEvent: ""
            },

        ]
    };

    self.signupBonusPopup = {
        name: "popup-signup-bonus",
        header: "",
        subHeader: "",
        message: "",
        amount: "",
        amountType: "",
        secondaryMessage: "",
        buttons: [
            {
                id: "close",
                text: self.theme.getTextAttribute("ORDER", "close", "Close"),
                clickEvent: ""
            },

        ]
    };

    self.mfaProceedPopup = {
        name: "popup-proceed-mfa",
        header: "",
        subHeader: "",
        message: "",
        amount: "",
        amountType: "",
        secondaryMessage: "",
        buttons: []
    };
    self.mfaEnrollPopup = {
        name: "popup-enroll-mfa",
        header: "",
        subHeader: "",
        message: "",
        amount: "",
        amountType: "",
        secondaryMessage: "",
        buttons: []
    };
    self.mfaVerifyFactorPopup = {
        name: "popup-verify-mfa",
        header: "",
        subHeader: "",
        message: "",
        amount: "",
        amountType: "",
        secondaryMessage: "",
        buttons: []
    }
    self.mfaSelectFactorPopup = {
        name: "popup-select-mfa",
        header: "",
        subHeader: "",
        message: "",
        amount: "",
        amountType: "",
        secondaryMessage: "",
        buttons: []
    }

    self.scanItemsPopup = {
        name: "popup-scan-items",
        message: "",
        buttons: [
            {
                id: "done",
                text: self.theme.getTextAttribute("DTOSCANNING", "done", "Done"),
                clickEvent: ""
            },

        ]
    };

    self.getMediaPath = function (directory, filename) {
        var url = "";

        if (_nex.context === "UX") {
            if (inPreviewer()) {
                // For the UX previewer the media comes from Media.aspx in mynextep.
                url = "../Media.aspx?media=" + directory + "/" + filename;
            } else {
                // For the UX kiosk the media path does not contain a themes directory.
                url = _nex.assets.theme.mediaRootUri;
                if (url.toLowerCase().indexOf(_nex.assets.theme.id.toLowerCase()) === -1) {
                    url += "/" + _nex.assets.theme.id;
                }
                url += "/media/" + directory + "/" + filename;
            }
        } else {
            // For NEXTEP Mobile the media path contains a 'themes' directory.
            url = _iorderfast.assets.theme.mediaRootUri + "themes/" + _iorderfast.assets.theme.id + "/media/" + directory + "/" + filename;
        }
        return url;
    };

    self.iButtonPopup = {
        name: "popup-ibutton",
        header: "",
        description: "",
        amount: "",
        item: null,

        buttons: [
            {
                id: "orderBtn",
                text: self.theme.getTextAttribute("ORDER", "i-buttonorder", "Order"),
                clickEvent: "_nex.assets.popupManager.hideAllPopups()"
            },
            {
                id: "closeBtn",
                text: self.theme.getTextAttribute("ORDER", "i-buttonclose", "X"),
                clickEvent: "_nex.assets.popupManager.hideAllPopups()"
            },
        ],
       

        setContent: function (popupHtml) {

            if (this.item !== null) {

                var imageFilename = this.item.DETAIL.image;
                if (imageFilename && imageFilename.length > 0) {
                    var imageUrl = _nex.assets.theme.mediaRootUri + "media/images/" + imageFilename;
                    if (_nex.context !== 'UX') {
                        imageUrl = _iorderfast.assets.theme.mediaRootUri + "themes/" + _iorderfast.assets.theme.id + "/media/" + "Images" + "/" + imageFilename;
                    }
                    else if (inPreviewer()) {
                        imageUrl = "../Media.aspx?media=Images/" + imageFilename;
                    }
                    var iButtonImgElm = popupHtml.find("#ibutton-image-img");
                    var iButtonImgDiv = popupHtml.find("#ibutton-image");
                    if (iButtonImgElm.length > 0 && iButtonImgDiv.length > 0) {
                        if (imageFilename === 'empty.png') {
                            iButtonImgElm.attr("src", ' ');
                            iButtonImgDiv.hide();
                        }
                        else {
                            iButtonImgElm.attr("src", imageUrl);
                            iButtonImgDiv.show();
                        }
                    }
                }

                //create a list of overlays from attributes     
                var overlays = [];
                if (this.item.ATTRIBUTE && Array.isArray(this.item.ATTRIBUTE)) {
                    for (var i = 0; i < this.item.ATTRIBUTE.length; i++) {
                        if (this.item.ATTRIBUTE[i].name.toLowerCase().includes("imageoverlay")) {
                            overlays.push(this.item.ATTRIBUTE[i].value);
                        }
                    }
                } else {
                    if (this.item.ATTRIBUTE && this.item.ATTRIBUTE.name.toLowerCase().includes("imageoverlay")) {
                        overlays.push(this.item.ATTRIBUTE.value);
                    }
                }

                //helper function to get overlay title text
                var getOverlayText = function (ovFileName) {
                    var retStr = "";
                    try {

                        //eg: In: ~overlay~Dairy~Free.svg Out: Dairy Free
                        var myRegexp = /~overlay~(.*?)\..*/ig;
                        var match = myRegexp.exec(ovFileName);
                        var defaultStr = match[1];
                        var lookupName = "overlay-" + defaultStr.replace(/~/g, '').toLowerCase(); //eg overlay-dairyfree
                        defaultStr = defaultStr.replace(/~/g, ' '); //eg Dairy Free

                        //override with kiosktext if it's defined
                        retStr = _nex.assets.theme.getTextAttribute("ORDER", lookupName, defaultStr);

                    } catch (e) {
                        console.log("Overlay filename does not match expected pattern " + ovFileName);

                    }

                    return retStr;
                };

                var getMediaPath = function (directory, filename) {
                    var url = "";
                    if (_nex.context === "UX") {
                        if (inPreviewer()) {
                            // For the UX previewer the media comes from Media.aspx in mynextep.
                            url = "../Media.aspx?media=" + directory + "/" + filename;
                        } else {
                            // For the UX kiosk the media path does not contain a themes directory.
                            url = _nex.assets.theme.mediaRootUri;
                            if (url.toLowerCase().indexOf(_nex.assets.theme.id.toLowerCase()) === -1) {
                                url += "/" + _nex.assets.theme.id;
                            }
                            url += "/media/" + directory + "/" + filename;
                        }
                    } else {
                        // For NEXTEP Mobile the media path contains a 'themes' directory.
                        url = _iorderfast.assets.theme.mediaRootUri + "themes/" + _iorderfast.assets.theme.id + "/media/" + directory + "/" + filename;
                    }
                    return url;
                };


                guestAllergyMatches=function (item) {
                    
                    var matches = [];

                    var allergies = [];
                    if (_nex.context === 'UX') {
                        if (_nex.orderManager.currentOrder.customer && _nex.orderManager.currentOrder.customer.ALLERGY) {
                            allergies = (Array.isArray(_nex.orderManager.currentOrder.customer.ALLERGY)) ? _nex.orderManager.currentOrder.customer.ALLERGY : new Array(_nex.orderManager.currentOrder.customer.ALLERGY);
                        }
                    } else {
                        allergies = _iorderfast.customer.allergies();                     
                    }
                    
                    if (item.ATTRIBUTE) {
                        //return array of allergy names where guest's allergies == item's allergies                       
                        var attrs = (Array.isArray(item.ATTRIBUTE)) ? item.ATTRIBUTE : new Array(item.ATTRIBUTE);
                        for (var i = 0; i < attrs.length; i++) {
                            if (attrs[i].value.toLowerCase() === "allergy") {
                                for (var j = 0; j < allergies.length; j++) {
                                    if (allergies[j].name.toLowerCase() === attrs[i].name.toLowerCase()) {
                                        matches.push(attrs[i].name);
                                    }
                                }                             
                            }
                        }
                    }

                    return matches;
                };                          
                
                var allergenMatchedInfoDiv = popupHtml.find("#allergenMatchedInfo");
                var allergenUnMatchedInfoDiv = popupHtml.find("#allergenUnMatchedInfo");
                var overlayInfoDiv = popupHtml.find("#overlayInfo")
                var dietaryContainerDiv = popupHtml.find("#dietaryContainer")
                var showDietaryDiv = false;

                allergenMatchedInfoDiv.hide();
                allergenUnMatchedInfoDiv.hide();              
                dietaryContainerDiv.hide();

                if (_nex.assets.theme.system.USERINTERFACE.showallergens && _nex.assets.theme.system.USERINTERFACE.showallergens === 'true') {
                    //Get images where guest's allergies and item's allegens match
                    var matches = guestAllergyMatches(this.item);
                    var guestHasMatches = matches.length > 0;

                    if (guestHasMatches) {

                        //guest has allergies to the item.  Populate and display matched Info Div

                        allergenMatchedInfoDiv.show();
                        showDietaryDiv = true;
                        var matchedContainer = popupHtml.find("#allergenMatchedContainer");
                        matchedContainer.empty();

                        for (var i = 0; i < matches.length; i++) {

                            var allergenContainerDiv = document.createElement("div");
                            allergenContainerDiv.id = "allergenContainer" + i;
                            allergenContainerDiv.className = "AllergenContainer";

                            var imageDiv = document.createElement("div");
                            imageDiv.id = "matchedImage" + i;
                            imageDiv.className = "AllergyImage hasAllergy";

                            var textDiv = document.createElement("div");
                            textDiv.id = "matchedText" + i;
                            textDiv.className = "allergyText";

                            //allergy Name, eg matches[i] = "Tree Nuts", lookup attr="allergytreenuts", default text="Tree Nuts"
                            textDiv.innerHTML = _nex.assets.theme.getTextAttribute("ALLERGIES", "allergy" + matches[i].replace(/ /g, "").toLowerCase(), matches[i]);

                            allergenContainerDiv.appendChild(imageDiv)
                            allergenContainerDiv.appendChild(textDiv)
                            matchedContainer.append(allergenContainerDiv);

                            var mi = popupHtml.find("#matchedImage" + i);                            
                            var url = getMediaPath("/html/images/allergies/", matches[i].replace(/ /g, "") + ".svg");
                            mi.attr("style", "background-image: url('" + url + "');");
                        }
                        var matchedText = _nex.assets.theme.getTextAttribute("ALLERGIES", "matchedallergyheader", "Your allergies");
                        popupHtml.find("#allergenMatchedTitle").html(matchedText);

                    }

                    //Guest Unmatched allergens..
                    if (this.item.ATTRIBUTE) {

                        var unmatchedContainer = popupHtml.find("#allergenUnMatchedContainer");
                        unmatchedContainer.empty();

                        var attrs = (Array.isArray(this.item.ATTRIBUTE)) ? this.item.ATTRIBUTE : new Array(this.item.ATTRIBUTE);
                        for (var i = 0; i < attrs.length; i++) {
                            if (attrs[i].value.toLowerCase() === "allergy") {

                                var guestHasThisAllergy = false;
                                for (var j = 0; j < matches.length; j++) {
                                    if (matches[j].toLowerCase() === attrs[i].name.toLowerCase()) {
                                        guestHasThisAllergy = true;
                                    }
                                }

                                if (!guestHasThisAllergy) {
                                    //Unmatched. 

                                    var uallergenContainerDiv = document.createElement("div");
                                    uallergenContainerDiv.id = "uallergenContainer" + i;
                                    uallergenContainerDiv.className = "AllergenContainer";

                                    var imageDiv = document.createElement("div");
                                    imageDiv.id = "unmatchedImage" + i;
                                    imageDiv.className = "AllergyImage";

                                    var textDiv = document.createElement("div");
                                    textDiv.id = "unmatchedText" + i;
                                    textDiv.className = "allergyText";

                                    //allergy Name, eg attrs[i].name = "Tree Nuts", lookup attr="allergytreenuts", default text="Tree Nuts"
                                    textDiv.innerHTML = _nex.assets.theme.getTextAttribute("ALLERGIES", "allergy" + attrs[i].name.replace(/ /g, "").toLowerCase(), attrs[i].name);

                                    uallergenContainerDiv.appendChild(imageDiv);
                                    uallergenContainerDiv.appendChild(textDiv);
                                    unmatchedContainer.append(uallergenContainerDiv);

                                    var umi = popupHtml.find("#unmatchedImage" + i);                                    
                                    var url = getMediaPath("/html/images/allergies/", attrs[i].name.replace(/ /g, "") + ".svg");
                                    umi.attr("style", "background-image: url('" + url + "');");

                                    allergenUnMatchedInfoDiv.show();
                                    showDietaryDiv = true;
                                }
                            }
                        }

                        if (!guestHasMatches) {
                            popupHtml.find("#allergenUnMatchedTitle").hide();
                        } else {
                            var txt = _nex.assets.theme.getTextAttribute("ALLERGIES", "unmatchedallergyheader", "Item also contains.");
                            popupHtml.find("#allergenUnMatchedTitle").html(txt);
                            popupHtml.find("#allergenUnMatchedTitle").show();
                        }

                    }

                }
     
                //Overlays
                var overlayDiv = popupHtml.find("#overlayContainer")
                overlayDiv.empty();

                for (var i = 0; i < overlays.length; i++) {

                    var overlayContainerDiv = document.createElement("div");
                    overlayContainerDiv.id = "overlayContainer" + i;
                    overlayContainerDiv.className = "OverlayContainer";

                    var overlayImageDiv = document.createElement("div");
                    overlayImageDiv.id = "overlayimage" + i;
                    overlayImageDiv.className = "OverlayImage";

                    var overlayTextDiv = document.createElement("div");
                    overlayTextDiv.id = "overlaytext" + i;
                    overlayTextDiv.className = "OverlayText";
                    overlayTextDiv.innerHTML = getOverlayText(overlays[i]);

                    overlayContainerDiv.appendChild(overlayImageDiv);
                    overlayContainerDiv.appendChild(overlayTextDiv);

                    overlayDiv.append(overlayContainerDiv);
                    var newDynamicOverlayDiv = popupHtml.find("#overlayimage" + i);

                    var url = self.getMediaPath("Images", overlays[i]);
                    newDynamicOverlayDiv.attr("style", "background-image: url('" + url + "');");

                }

                var allergyAndOverlayTitle = popupHtml.find("#allergyAndOverlayTitle");
                if (allergyAndOverlayTitle.length > 0) {
                    var txt = _nex.assets.theme.getTextAttribute("ALLERGIES", "nutritionheader", "Allergy & Dietary Info"); 
                    allergyAndOverlayTitle.html(txt);
                }

                if (overlays.length > 0) {                       
                    var overlayTitle = popupHtml.find("#overlayTitle");                    
                    if (allergyAndOverlayTitle.length > 0) {
                        var txt = _nex.assets.theme.getTextAttribute("ALLERGIES", "overlayheader", "");
                        overlayTitle.html(txt);
                    }
                    overlayInfoDiv.show();
                    showDietaryDiv = true;
                } else {                     
                    overlayInfoDiv.hide();
                }

                //if any of the 3 main divs have data then show the parent div, else keep it hidden.
                if (showDietaryDiv) {
                    dietaryContainerDiv.show();
                } 
                
                self.theme.setNutrition(this.item, popupHtml, true);
            }
        }

    };


    self.futureOrder = {
        name: "popup-futureorders",
        message: "",
        buttons: [
            {
                id: "closeBtn",
                text: "X",
                clickEvent: "_nex.futureOrderManager.hideFutureOrderPopup()"
            },
        ],
        autotimeout: false
    };

    self.orderDetails = {
        name: "popup-orderdetails",
        message: "",
        buttons: [
            {
                id: "takeover-closeBtn",
                text: "X",
                clickEvent: "_nex.assets.popupManager.hideAllPopups();_nex.ordering.orderDetailsPopup=null;_nex.ordering.mobileAppScanButtonCheck();"
            },
            {
                id: "takeover-orderBtn",
                text: self.theme.getTextAttribute("ORDER", "orderdetailscheckoutbutton", "Checkout"),
                clickEvent: "_nex.ordering.gotoOrderReview(); _nex.assets.popupManager.hideAllPopups(); _nex.ordering.orderDetailsPopup=null;_nex.ordering.mobileAppScanButtonCheck();"
            },
        ],
        detailcontent: "",
        autotimeout: false,

        setContent: function (popupHtml) {

            try {

                var contentDiv = popupHtml.find("#receipt-item-template");
                contentDiv.empty();
                contentDiv.html(this.detailcontent);

                var nutritionSummary = popupHtml.find("#nutritionInfo");
                if (nutritionSummary.length > 0) {
                    nutritionSummary.hide();
                }

                var orderNutritionData = _nex.nutritionData.NUTRITIONDATA;

                for (var i = 0; i < orderNutritionData.length; i++) {

                    var nutritionData = orderNutritionData[i];

                    var nutritionType = nutritionData.type;
                    var nutritionValue = nutritionData.valueOnly;
                    var nutritionTotalUOM = nutritionData.UOM;

                    var nutritionContainer = popupHtml.find("#" + nutritionType + "Container");

                    if (nutritionData.isfoundonallitems) {

                        var nutritionValueDiv = popupHtml.find("#" + nutritionType);
                        var nutritionUOMDiv = popupHtml.find("#" + nutritionType + "UOM");
                        var nutritionLabelDiv = popupHtml.find("#" + nutritionType + "Label");

                        if (nutritionValueDiv.length > 0) {
                            if (nutritionType !== "Serving Size") {
                                nutritionValue = correctMathError(nutritionValue);
                            }
                            nutritionValueDiv.empty();
                            nutritionValueDiv.append(nutritionValue);

                            nutritionSummary.show(); // at least one value set, show summary div
                        }

                        if (nutritionUOMDiv.length > 0) {
                            nutritionUOMDiv.empty();
                            nutritionUOMDiv.append(nutritionTotalUOM);
                        }

                        if (nutritionLabelDiv.length > 0) {

                            var labelText = self.theme.getTextAttribute("RECEIPTTEXT", (nutritionType + "label").toLowerCase(), nutritionType);

                            nutritionLabelDiv.empty();
                            nutritionLabelDiv.append(labelText);
                        }

                        nutritionContainer.show();
                    }
                    else if (nutritionContainer.length > 0) {
                        nutritionContainer.hide();
                    }

                }

            } catch (e) {
                _nex.log.logger.publish(true, "PopupManager.js - error setting content for popup-orderdetails: " + e.message);
            }

        }
    };

    self.alternateTimeSlotPrompt = {
        name: "popup-ordertime-alternate",
        messageText: "",
        descriptionText: "",   
        buttons: [
            {
                id: "ordertime-alternate-new",
                text: _nex.assets.theme.getTextAttribute("PAYMENTWEB", "newtimebtn", "Select New Time"),
                clickEvent: "_iorderfast.assets.popupManager.hideAllPopups();_iorderfast.alternateTimeSlot.showPopup();",
                hidden: false
            },
            {
                id: "ordertime-alternate-cancel",
                text: _nex.assets.theme.getTextAttribute("PAYMENTWEB", "cancelbtn", "Cancel Order"),
                clickEvent: "_nex.ordering.cancelOrder(true);"
            },
        ]
       
    };

    //This is only coded for Online and Mobile at this time.
    self.alternateTimeSlotSelect = {
        name: "popup-ordertime-alternate-select",
        messageText: "",
        altTimes: null,
        orderType: "",
        fulfillmentDate: "",
        selectedTimeSlot: "",
    
        buttons: [
            {
                id: "closeBtn",
                text: _nex.assets.theme.getTextAttribute("PAYMENTWEB", "selectcancel", "X"),
                clickEvent: "_nex.ordering.cancelOrder(true)"
               
            },
            {
                id: "ordertime-alternate-select-continue",
                text: _nex.assets.theme.getTextAttribute("PAYMENTWEB", "selectcontinue", "Continue"),
                clickEvent: "_iorderfast.alternateTimeSlot.altTimeSlotContinue();"
            }
        ],

        setContent: function (popupHtml) {

            //Disable the continue button.
            $("#ordertime-alternate-select-continue").addClass("disabled");


            var headerText = popupHtml.find("#ordertime-alternate-select-header");
            if (headerText.length > 0) {
                var txt = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "selecttimeheader", "Please select a time!");
                headerText.html(txt);
            }

            var othText = popupHtml.find("#ordertime-alternate-select-ordertype-header");
            if (othText.length > 0) {
                var txt = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "selecttimeot", "Order Type!");
                othText.html(txt);
            }

            var datehText = popupHtml.find("#ordertime-alternate-select-date-header");
            if (datehText.length > 0) {
                var txt = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "selectdate", "Date!");
                datehText.html(txt);
            }

            var timeText = popupHtml.find("#ordertime-alternate-select-time-header");
            if (timeText.length > 0) {
                var txt = _nex.assets.theme.getTextAttribute("PAYMENTWEB", "selecttime", "Time!");
                timeText.html(txt);
            }
           
            var otText = popupHtml.find("#ordertime-alternate-select-ordertype");
            if (otText.length > 0) {
                var txt = _nex.assets.theme.getTextAttribute("PAYMENTWEB", this.orderType, this.orderType.toUpperCase()+"!");
                otText.html(txt);
            }

            var dateText = popupHtml.find("#ordertime-alternate-select-date");
            if (dateText.length > 0) {           
                dateText.html(this.fulfillmentDate);
            }

            if (this.altTimes !== null) {                                                    
                var selectAltTimeOptsDiv = popupHtml.find("#selectAltTimeOpts");
                selectAltTimeOptsDiv.empty();
                for (var i = 0; i < this.altTimes.length; i++) {

                    var selectAltTimeBtnDiv = "<div type=\"button\" id=\"selectAltTimeBtn"+ i +
                        "\" class=\"selectAltTimeBtn box\" " +
                        "onclick=\"_iorderfast.alternateTimeSlot.altTimeSlotSelected('" + this.altTimes[i].time + "', 'selectAltTimeBtn" + i + "')\">" +
                        this.altTimes[i].time+"</div>";

                    selectAltTimeOptsDiv.append(selectAltTimeBtnDiv);
                }

            }

        }
    };


}
/**
 * Gets previous items for the loaded guest account.  Returns back the specified number of the most recent unique orders.
 * @constructor
 */
function PreviousOrders() {

    // Make self synonymous with this.
    var self = this;

    // Like all the phases, we use certain parts of the theme object.
    //self._theme = parameters.theme;

    // Set a property for the previous order.
    self._previousOrderSelected = null;

    // User's choice to lookup previous orders.
    self.lookupPrevious = false;

    // What previous orders came back if they choose to look up previous orders.
    self.previousOrdersFound = [];

    // Whether or not the user started the process with a card swipe.
    self.deviceData = null;

    // Any phone data entered at this phase to be used later.
    self.phoneData = "";

    // Used in previewer to return the number of orders requested
    self.ordersRequested = 0;

    // Any customer information.
    self.customer = null; // { email, facesearch, firstname, guestaccountid, lastname, notes, phone }

    // Any customer information.
    self.guestAccountLookup = false; // boolean to track if guest account has went and got previous orders

    // Boolean to see if the new version of Previous Orders is on.  
    self.priorItemLookup = false;

    // Boolean to see if there are valid previous orders to show
    self.previousOrdersToShow = false;

    // Turn to true to enable debugging the previous orders phase.
    var DEBUG_ENABLED = true;
    self._debug = function () {
        if (DEBUG_ENABLED) {
            console.debug("PreviousOrders", arguments); // use built-in arguments object
        }
    };

    // Reset properties.
    self.reset = function () {
        self._previousOrderSelected = null;
        if (!self.guestAccountLookup) {
            self.lookupPrevious = false;
            self.previousOrdersFound = [];
            self.customer = null;
            self.deviceData = null;
            self.phoneData = "";
        }
        self.guestAccountLookup = false;
    };

    // Start the 'previous orders' process.
    self.start = function (deviceData) {
        if (_nex.context === "UX") {
            self._debug("start", "Enter the previous orders phase");

            if (self.guestAccountLookup && self.previousOrdersFound.length === 0) {
                // This customer doesn't have any previous orders available regardless if phase is configured or not
                // Go directly to the ordering phase.
                self._debug("start", "going to ordering");
                self.gotoOrdering();
            }
            else {
                // Reset variables.
                self.reset();

                // Send an update of the current status.
                _nex.manager.sendStatusUpdate(_nex.manager.statusType.PREVIOUS_ORDERS);

                // Hide the content of this phase for now.
                self.hideClip();

                // Update the control buttons for when we show it.
                self.updateControlButtons();

                // User scanned a barcode or something to start.
                if (deviceData) {
                    self.deviceData = deviceData;
                }

                // Check if the customer is configured to use this phase.
                if (self.isPreviousOrdersEnabled()) {
                    self._debug("start", "previous orders is enabled... checking card swiped");

                    // Check if they did a card swipe already
                    if (self.deviceData) {
                        self.fetchOrders(self.deviceData);
                    } else {
                        // Repeat a previous order, if lookup options are enabled
                        try {
                            if (self.hasRepeatOrderOptionsEnabled() > 0) {
                                _nex.repeatOrderPhase = new RepeatOrderPhase();
                                _nex.repeatOrderPhase.start();
                            }
                            else {
                                self._debug("previous orders is enabled but no options are available. Skipping to Ordering!");
                                self.gotoOrdering();
                            }
                        } catch (ex) {
                            // This may happen if we are missing an asset for repeat orders
                            console.log("ERROR entering repeat order phase.");
                            self.gotoOrdering();
                        }

                    }
                } else {
                    // This customer is not configured to use this phase.
                    // Go directly to the ordering phase.
                    self._debug("start", "going to ordering");
                    self.gotoOrdering();
                }

                refreshOrderTimer();
                _nex.assets.phaseManager.currentPhaseObject = self;

                // If NEXTEP Rewards are enabled, show the NEXTEP rewards popup.
                if (_nex.guestManager && _nex.guestManager.enabled()) {
                    _nex.guestManager.start(self.isPreviousOrdersEnabled());
                }
            }
        }
        else {
            // only load previous orders if
            // 1. fulfill time at the start of the order
            // 2. prompt for future order if the location is currently closed
            if (self.isEnabled()) {
                _iorderfast.futureOrder.GrabStoreFutureSettings();
                if (_iorderfast.futureOrder.futureUpFront) {
                    _iorderfast.customer.previousOrders = [];

                    try {
                        // request previous orders again with dayparts
                        _iorderfast.previousOrders.request(function (success) {
                            if (success && _iorderfast.customer.previousOrders.length > 0) {
                                // load this phase
                                _iorderfast.assets.phaseManager.phaseLoaded = self.phaseLoaded;
                                _iorderfast.assets.phaseManager.changePhase("previousorders");
                                _iorderfast.assets.phaseManager.phaseUnloaded = self.phaseUnloaded;
                            } else {
                                // go to ordering
                                _iorderfast.ordering.start();
                            }
                        });
                    } catch(e) {
                        // if the command fails goto ordering. 
                        // go to ordering
                        self._debug("Error getting previous orders. starting ordering.");
                        _iorderfast.ordering.start();
                    }
                } else {
                    // go to ordering
                    _iorderfast.ordering.start();
                }

            } else {
                // go to ordering
                _iorderfast.ordering.start();
            }
        }
    };

    // Stop the previous orders process.
    self.stop = function () {
        self.reset();
    };

    // Do a restart.
    self.restart = function () {
        var deviceData = self.deviceData;

        // Determine where we start in previous orders.
        var repeatOrderPrompt = ($("#repeatOrderPrompt:visible").length > 0);
        var repeatOptionsShowing = ($(".repeatOrderButton:visible").length > 0);
        var previousOrdersShowing = ($("#previousorder0:visible").length > 0);


        // Return back to that state.
        if (previousOrdersShowing) {
            console.log("previous orders were showing; trying to show them again.");
            $("#clip-orders").show();
            $("#clip-controlbuttons").show();

            // Try to redisplay the orders. This is important for switching languages that the orders show the changed language.
            var callbackFound = function () { };
            var callbackNotFound = function () { };
            self.displayOrders(callbackFound, callbackNotFound);
            self.refreshText();
        } else if (repeatOptionsShowing) {
            console.log("repeat options are showing; trying to show them again.");
            $("#repeatOrderPrompt").hide();
            _nex.repeatOrderPhase.showLookupOptions();
        } else {
            self.stop();
            self.start(self.deviceData);
        }
    };

    // Hide the clip.
    self.hideClip = function () {
        // Hide the content of this clip.
        $("#clip-orders").hide();
        $("#clip-controlbuttons").hide();
    };

    self.hideRepeatOptions = function () {
        $("#repeatOrderPromptText").hide();
        $("#repeatOrderPhase").hide();
    };

    self.showRepeatOptions = function () {
        $("#repeatOrderPromptText").show();
        $("#repeatOrderPhase").show();
    };

    // Show the clip.
    self.showClip = function () {
        self._debug('showing previous orders to select from');

        $("#clip-repeatorders").hide();
        $("#clip-orders").show();
        $("#clip-controlbuttons").show();
    };

    // Tracking logic common to buttons in previous orders.
    self._trackClick = function ($button, context) {
        var buttonId = ""; // button id is left as empty string.
        var buttonText = $button.text();
        var menuId = ""; // menu id is not applicable in this phase.
        var BUTTON_TYPE = "control";
        _nex.utility.buttonTracking.track(buttonId, buttonText, menuId, context, BUTTON_TYPE);
    };

    // Callback.
    self._continueButtonClicked = function ($button) {
        self._trackClick($button, "New Order");
        if (_nex.context === "UX") {
            _nex.previousOrders.gotoOrdering();
        }
        else {
            _iorderfast.previousOrders.gotoOrdering();
        }
    };

    // Callback.
    self._cancelButtonClicked = function ($button) {
        self._trackClick($button, "Cancel");
        if (_nex.context === "UX") {
            _nex.previousOrders.gotoSplash();
        }
        else {
            _iorderfast.previousOrders.gotoSplash();
        }
    };

    // Update all the text at the top of the screen.
    self.refreshText = function () {
        self.updateHeaderText();
        self.updateWelcomeText();
        self.updateInstructions();
    };

    // Update the text that appears at the top of the previous orders screen.
    self.updateHeaderText = function () {
        var headerMessage = _nex.assets.theme.getTextAttribute("PREVIOUSORDERS", "title", "PREVIOUS ORDERS");
        $("#txtheader").html(headerMessage);
    };

    // Update the welcome message if needed.
    self.updateWelcomeText = function () {
        var welcomeMessage = _nex.assets.theme.getTextAttribute("PREVIOUSORDERS", "welcome", "Welcome back {0}!");
        var firstName = self.getCustomerFirstName();
        var welcomeMessageWithName = welcomeMessage.replace("{0}", firstName);
        $("#txtwelcome").html(welcomeMessageWithName);
    };

    // Update any additional instructions we want to give the user.
    self.updateInstructions = function () {
        var instructions = _nex.assets.theme.getTextAttribute("PREVIOUSORDERS", "instructions", "To place an order based upon a previous order, click on an order now.  Or, press \"NEW ORDER\" to start a new order.");
        $("#txtinstructions").html(instructions);
    };

    // Update control buttons.
    self.updateControlButtons = function () {
        self._debug("Updating control buttons");
        var text = "";
        // new order button
        var btnNewOrder = $('#ctrl-continue');
        if (btnNewOrder.length > 0) {
            btnNewOrder.attr("onclick", "");
            btnNewOrder.unbind("click");
            btnNewOrder.click(function () {
                self._continueButtonClicked(btnNewOrder);
            });
            text = _nex.assets.theme.getTextAttribute("PREVIOUSORDERS", "continue", "NEW ORDER");
            btnNewOrder.html(text);
        }

        // update cancel button
        var btnCancel = $('#ctrl-cancel');
        if (btnCancel.length > 0) {
            btnCancel.attr("onclick", "");
            btnCancel.unbind("click");
            btnCancel.click(function () {
                self._cancelButtonClicked(btnCancel);
            });
            text = _nex.assets.theme.getTextAttribute("ORDER", "cancel", "CANCEL");
            btnCancel.html(text);
        }
    };

    // Check if 'previous orders' is enabled.
    self.isPreviousOrdersEnabled = function () {
        // Default the result to false.
        var result = false;

        var theme = self.getTheme();

        // Check the theme object if 'previous orders' is enabled.
        if (theme.system && theme.system.PREVIOUSORDERS && theme.system.PREVIOUSORDERS.hasOwnProperty("enabled")) {
            if (theme.system.PREVIOUSORDERS.enabled.toLowerCase() === 'true') {
                result = true;
            }
        }

        // Return the result.
        return result;
    };

    self.hasRepeatOrderOptionsEnabled = function () {

        var optionsCount = 0;

        try {

            if (_nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS) {
                // check all repeat order options available
                if (_nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS.hasOwnProperty("phone") &&
                    _nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS["phone"] === "true") {
                    optionsCount++;
                }

                if (_nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS.hasOwnProperty("face") &&
                    _nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS["face"] === "true") {
                    optionsCount++;
                }

                if (_nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS.hasOwnProperty("credit") &&
                    _nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS["credit"] === "true") {
                    optionsCount++;
                }

                if (_nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS.hasOwnProperty("loyalty") &&
                    _nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS["loyalty"] === "true") {
                    optionsCount++;
                }

                if (_nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS.hasOwnProperty("loyalty2") &&
                    _nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS["loyalty2"] === "true") {
                    optionsCount++;
                }

                // iterate through the generic tenders
                var genericTenderCount = 30;
                for (var i = 1; i <= genericTenderCount; i++) {
                    var genericTenderAttr = "generic" + i;

                    if (_nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS.hasOwnProperty(genericTenderAttr) &&
                        _nex.assets.theme.kiosk.PAYMENTPROFILE.REPEATORDERS[genericTenderAttr] === "true") {
                        optionsCount++;
                    }
                }
            }

        } catch (e) {
            self._debug("Error checking enabled repeat order lookup options!");
            optionsCount = 0;
        }

        return optionsCount;
    };

    // Check if popout button should show up
    self.showPopOutButton = function (location, startMenu, currentMenuId) {

        // set the onclick event to pop the previous items popout
        if (_nex.context === "UX") {
            $("#popOutButton").attr("onclick", "_nex.previousOrders.showPreviousItemsPopOut()");
        }
        else {
            $("#popOutButton").attr("onclick", "_iorderfast.previousOrders.showPreviousItemsPopOut()");
        }

        var theme = self.getTheme();

        $("#popOutButton").html(theme.getTextAttribute("PREVIOUSORDERS", "popoutbuttontext", "My Available Favorites"));

        if (Number(currentMenuId) === Number(_nex.ordering.findOrderReview())) {
            location = 'orderreview';
        }

        if (_nex.context === "UX" && inPreviewer() && self.previousOrdersFound.length > 0) {
            $("#previousItems").show();
            return true;
        }

        var previousOrdersEnabled = false;

        if (_nex.context === "UX") {
            previousOrdersEnabled = self.isPreviousOrdersEnabled();
        }
        else {
            previousOrdersEnabled = self.isEnabled();
        }

        // Check the theme object if 'previous orders' is enabled and check to see if the menu popout should be on and showing
        if (previousOrdersEnabled === true) {
            if (theme.system.PREVIOUSORDERS.hasOwnProperty("usage") && theme.system.PREVIOUSORDERS.hasOwnProperty("menupopout")) {
                if (location === 'startmenu') {
                    if ((theme.system.PREVIOUSORDERS.usage.toLowerCase() === 'popout' || theme.system.PREVIOUSORDERS.usage.toLowerCase() === 'both') && (theme.system.PREVIOUSORDERS.menupopout.toLowerCase() === 'startmenu' || theme.system.PREVIOUSORDERS.menupopout.toLowerCase() === 'both')) {
                        if (startMenu === currentMenuId) {
                            if (self.previousOrdersFound.length > 0 && self.previousOrdersToShow) {
                                $("#previousItems").show();
                                return true;
                            }
                            else {
                                $("#previousItems").hide();
                                return false;
                            }
                        }
                        else {
                            $("#previousItems").hide();
                            return false;
                        }
                    }
                }
                else if (location === 'orderreview') {
                    if ((theme.system.PREVIOUSORDERS.usage.toLowerCase() === 'popout' || theme.system.PREVIOUSORDERS.usage.toLowerCase() === 'both') && (theme.system.PREVIOUSORDERS.menupopout.toLowerCase() === 'orderreview' || theme.system.PREVIOUSORDERS.menupopout.toLowerCase() === 'both')) {
                        if (self.previousOrdersFound.length > 0 && self.previousOrdersToShow) {
                            $("#previousItems").show();
                            return true;
                        }
                        else {
                            $("#previousItems").hide();
                            return false;
                        }
                    }
                }
                else {
                    $("#previousItems").hide();
                    return false;
                }
            }
        }

        $("#previousItems").hide();
        return false;
    };

    // Clear previous orders shown.
    self.clearPreviousOrders = function () {
        // Use a jQuery selector for this to remove all the ones except the first one,
        // which is actually a template that is cloned for the others.
        $('div.previous-order:not(:first)').remove();
    };

    // Copied from NEXTEP Mobile.
    self.isOrderItemsAvailable = function (items) {
        var isAvailable = true;

        // look at all items and modifiers - if any are not available the entire order is not available
        for (var i = 0; (i < items.length) && (isAvailable) ; i++) {
            isAvailable = _nex.assets.theme.itemIsAvailable(items[i].posid);

            // check the pricelevel price; if the price of the item is $0 then the item should not be included
            try {
                var item = _nex.assets.theme.itemByPosid(items[i].posid);
                if (isAvailable &&
                    items[i].hasOwnProperty("price") &&
                    (item !== null)) {
                    var originalPrice = (items[i].price.length > 0) ? Number(items[i].price) : 0;
                    var currentPrice = _nex.assets.theme.itemPrice(item, items[i].pricelevel);
                    currentPrice = (currentPrice.length > 0) ? Number(currentPrice) : 0;

                    if ((originalPrice > 0) && (currentPrice === 0)) {
                        isAvailable = false;
                    }
                }
            }
            catch (e) {
                console.log("unable to determine price of item");
            }

            // check modifiers
            if (isAvailable) {
                var itemsArray = self._convertToArray(items[i].ITEM);
                isAvailable = self.isOrderItemsAvailable(itemsArray);
            }
        }

        return isAvailable;
    };

    // Utility method.
    self._convertToArray = function (obj) {
        var result = [];
        if (obj) {
            if (obj instanceof Array) {
                result = obj;
            } else {
                result.push(obj);
            }
        }
        return result;
    };

    // Check if all the items exist on the previous order.
    self._allItemsExist = function (previousOrder) {
        var result = false;
        var items = [];
        var itemsArray = [];
        if (previousOrder.ORDER) {
            items = previousOrder.ORDER.ITEM;
            itemsArray = self._convertToArray(items);
            result = self.isOrderItemsAvailable(itemsArray);
        }
        else if (previousOrder.ITEM) {
            //handle mobile
            items = previousOrder.ITEM;
            itemsArray = self._convertToArray(items);
            result = self.isOrderItemsAvailable(itemsArray);
        }
        self._debug("previousOrders._allItemsExist returning " + result);
        return result;
    };

    // Returns the customers first name if it is available.
    self.getCustomerFirstName = function () {
        var result = "";
        if (self.customer && self.customer.firstname) {
            result = self.customer.firstname;
        }
        return result;
    };

    // Display the orders to choose from.
    self.displayOrders = function (callbackFound, callbackNotFound) {
        self._debug("enter display orders");
        self.clearPreviousOrders();

        self._debug("Displaying previous orders. Here were the ones that were found:");
        var previousOrderTemplate = $('#previousorder');
        self._debug(self.previousOrdersFound);

        self.previousOrdersToShow = false;
        if (self.previousOrdersFound.length >= 1) {
            var totalToShow = 5;

            var theme = self.getTheme();

            // Check the theme object if 'previous orders' is enabled and check to see if the menu popout should be on and showing
            if (_nex.context === "UX") {
                if (theme.system && theme.system.PREVIOUSORDERS && theme.system.PREVIOUSORDERS.hasOwnProperty("count")) {
                    totalToShow = Number(theme.system.PREVIOUSORDERS.count);
                }
            }
            else {
                if (theme.system && theme.system.PREVIOUSORDERS && theme.system.PREVIOUSORDERS.hasOwnProperty("onlinecount")) {
                    totalToShow = Number(theme.system.PREVIOUSORDERS.onlinecount);
                }
            }
            
            for (var index = 0; index < self.previousOrdersFound.length; index++) {
                var previousOrder = self.previousOrdersFound[index];
                // If all the items exist on the previous order ...
                if (self._allItemsExist(previousOrder)) {
                    // write the HTML out for the order.
                    self.buildOrder(index, previousOrder);
                    // set a flag so we know there is at least one order to show.
                    self.previousOrdersToShow = true;
                }

                if (index === (totalToShow - 1)) {
                    break;
                }
            }

            //push previous orders onto the previousItems pop out in case it is needed later
            var previousOrdersHTML = $("#orders.previous-orders").clone();
            $("#previousItemsPopOut").empty();
            $("#previousItemsPopOut").append(previousOrdersHTML);
        }

        if (self.previousOrdersToShow || _nex.context === 'mobileApp') {
            if (callbackFound) {
                callbackFound();
            }

            self._debug("Showing control buttons");
            self.updateControlButtons();
            self.refreshText();
            self.showClip();

            refreshOrderTimer();

            var theme = self.getTheme();

            // Check to see if the menu popout should be the only case for previous orders
            if (theme.system.PREVIOUSORDERS.hasOwnProperty("usage") || _nex.context === 'mobileApp') {
                if (theme.system.PREVIOUSORDERS.usage.toLowerCase() === 'popout' || _nex.context === 'mobileApp') { // previous orders should only be shown in a popup on the mobile app
                    if (_nex.assets.phaseManager.currentPhase === "previousorders" || _nex.context === 'mobileApp') { // only start a new order if we are in the previous orders phase
                        self.newOrder();
                    }
                }
            }

        } else {
            if (!callbackNotFound) {
                self._popupNoPreviousOrdersFound();
            } else {
                callbackNotFound();
            }

        }
    };

    // Called if a previous order is selected.
    self.orderSelected = function (order) {
        self._debug("Previous order selected: ", order);
        self.loadOrder(order);
    };

    // Called if new order is touched.
    self.newOrder = function () {
        // This is bound to the control button for New Order in the PreviousOrders phase.
        self.gotoOrdering();
    };

    // Go back to the splash phase.
    self.gotoSplash = function () {
        if (_nex.context === "UX") {
            _nex.assets.phaseManager.changePhase(_nex.assets.phaseManager.phaseType.SPLASH, function () {
                //_nex.splash.start();
            });
        }
        else {
            _iorderfast.nav.loadContent("splash");
        }
    };

    // Called when leaving this phase to go to the ordering phase.
    self.gotoOrdering = function (order) {
        // If we have a previous order that was selected ...
        if (order) {
            self._gotoOrderingWithOrder(order);
        } else {
            self._gotoOrderingWithoutOrder();
        }
    };

    // This method is in Nextep mobile. It is called when the user selects a previous order to go to.
    self.loadOrder = function (orderIndex) {
        if (_nex.context === "UX") {
            _nex.assets.popupManager.hideAllPopups();
        }
        else {
            _iorderfast.assets.popupManager.hideAllPopups();
        }

        // Get the order by its index.
        // Deep copy it so you don't mess with the previous orders array
        var previousOrder = $.extend(true, {}, self.previousOrdersFound[orderIndex]);

        if (previousOrder) {
            if (_nex.context === "UX") {
                //strip the items out to remove
                var orderHTML = $("#previousorder" + orderIndex);

                var order = previousOrder.ORDER;

                var items = self._convertToArray(order.ITEM);

                var goodItems = [];

                for (var i = 0; i < items.length; i++) {
                    var itemHTML = orderHTML.find("#previousOrderItem" + i);

                    if (itemHTML && !itemHTML.hasClass("remove")) {
                        goodItems.push(items[i]);
                    }
                }

                previousOrder.ORDER.ITEM = goodItems;
            }
            else {
                //strip the items out to remove
                var orderHTML = $("#previousorder" + orderIndex);

                var items = self._convertToArray(previousOrder.ITEM);

                var goodItems = [];

                for (var i = 0; i < items.length; i++) {
                    var itemHTML = orderHTML.find("#previousOrderItem" + i);

                    if (itemHTML && !itemHTML.hasClass("remove")) {
                        goodItems.push(items[i]);
                    }
                }

                previousOrder.ITEM = goodItems;
            }

            // Go to the ordering phase with that modified order.
            self.gotoOrdering(previousOrder);
        }

    };

    //turn item on or off
    self.changeItem = function (itemHTML, orderHTML) {

        if (itemHTML) {
            if (!itemHTML.hasClass("remove")) {
                itemHTML.addClass("remove");
            }
            else {
                itemHTML.removeClass("remove");
            }

            var addRemoveButton = itemHTML.find('#addremovebutton');
            if (addRemoveButton) {
                if (addRemoveButton.hasClass("addItem")) {
                    addRemoveButton.removeClass("addItem");
                    addRemoveButton.addClass("removeItem");
                    addRemoveButton.html(_nex.assets.theme.getTextAttribute("PREVIOUSORDERS", "additembuttontext", "ADD"));
                }
                else if (addRemoveButton.hasClass("removeItem")) {
                    addRemoveButton.removeClass("removeItem");
                    addRemoveButton.addClass("addItem");
                    addRemoveButton.html(_nex.assets.theme.getTextAttribute("PREVIOUSORDERS", "removeitembuttontext", "REMOVE"));
                }
            }
        }

        self.calculateTotal(orderHTML);

    };

    self.showHamburgerButton = function () {
        if (_nex.context === "mobileApp") {
            window.ReactNativeWebView.postMessage(JSON.stringify({ command: "SHOW_HAMBURGER_BUTTON" }));
        }
    };

    // Select a fund amount.
    self.showPreviousItemsPopOut = function () {
        _nex.assets.popupManager.hideAllPopups();
        var popup = $.extend(true, {}, _nex.assets.popupManager.previousItemsPopOut);
        popup.message = self.getTheme().getTextAttribute("PREVIOUSORDERS", "popoutmessagetext", "My Available Favorites");
        //popup.description = _nex.assets.theme.getTextAttribute("PREVIOUSORDERS", "popoutdescriptiontext", "Previous Orders Description");

        //$('.previous-order').css('width', '100%');

        _nex.assets.popupManager.showPopup(popup, function () {
            self.showHamburgerButton();
        });
    };

    // Display the message that no previous orders were found.
    self.displayNoPreviousOrdersFound = function () {
        self._popupNoPreviousOrdersFound();
    };

    // Show an error letting the user know there was a problem with the card data;
    // Go ahead and jump ahead to ordering when this happens (give up on trying to look up previous orders).
    self._popupErrorCardData = function (message, callback) {
        // Show a generic error message.
        var popup = $.extend(true, {}, _nex.assets.popupManager.errorPopup);
        if (message && message.length > 0) {
            popup.message = message;
        }
        _nex.assets.popupManager.showPopup(popup, function () {
            _nex.assets.phaseManager.changePhase(_nex.assets.phaseManager.phaseType.ORDERING, function () {

            });
        });
    };

    // This is called from onlineOrder.js
    self._lookupPreviousSelected = function () {
        if (self.cardSwiped) {
            _nex.previousOrders.fetchOrders(self.deviceData);
        }
    };

    // User chose to fetch previous orders.
    self.fetchOrders = function (lookup, callbackFound, callbackNotFound) {
        if (self.previousOrdersFound && self.previousOrdersFound.length > 0) {
            if (_nex.context === "UX") {
                var modalCount = $(".modal:visible").length;
                // don't hide the popups if authfirst is enabled
                if (!_nex.guestManager.guestInquiry.isActiveNextepRewardsPrompting("authfirst")) {
                    _nex.assets.popupManager.hideAllPopups();
                }
            }
            self.displayOrders(callbackFound, callbackNotFound);
            return;
        }

        self._debug('fetching orders');
        if (_nex.utility.deviceListener) {
            _nex.utility.deviceListener.stop();
            _nex.utility.deviceListener = null;
        }

        if (typeof lookup === "object") {
            switch (lookup.lookupType) {
                case "2": {
                    // credit -TODO: parse card data
                    break;
                }
            }
        }

        // If we don't have a callback to handle the popups, show the popup in here.
        if (!callbackFound) {
            self._popupProcessing();
        }


        var requestObject = new _nex.commands.RequestRepeatOrders(lookup);
        _nex.communication.send(requestObject, function (result) {
            if (!callbackFound) {
                self._popupProcessingHide();
            }

            if (typeof lookup.lookupValue === "string") {
                self.ordersRequested = lookup.lookupValue.substring(0, 1);
            }

            self._responseReceived(result, callbackFound, callbackNotFound);
        }, "PREVIOUSORDERS");
    };

    // User clicked the cancel button on the fetch orders dialog.
    self.cancelFetchOrders = function () {
        if (_nex.utility.deviceListener) {
            _nex.utility.deviceListener.stop();
            _nex.utility.deviceListener = null;
        }
        // No need to do anything else. Stay on the same screen.
    };

    // Called if the user swiped a card on the screen that prompts for phone number or card swipe.
    self._cardEventListener = function (cardData) {
        if (_nex.utility.deviceListener) {
            _nex.utility.deviceListener.stop();
            _nex.utility.deviceListener = null;
        }
        //_nex.assets.popupManager.hideAllPopups();
        self._debug(cardData);
        if (cardData && cardData !== "ERROR") {
            // Card case.
            if (cardData.track1) {
                var cardParser = new CardParser(_nex.assets.theme);
                cardParser.parse(cardData.track1, cardData.track2, function (cardData) {
                    var cardNum = cardData.cardNumber;
                    var first2 = "";
                    var last4 = "";
                    var cardType = cardData.cardType;
                    if (cardNum) {
                        if (cardNum.length >= 2) {
                            first2 = cardNum.substr(0, 2);
                        }
                        if (cardNum.length >= 4) {
                            last4 = cardNum.substr(cardNum.length - 4, 4);
                        }
                    }
                    var name = cardData.fullName();
                    var profile = cardType + name + first2 + last4;

                    var lookup = new LookupData(_nex.types.lookup.CANCEL, profile);
                    _nex.orderManager.currentOrder.lookupData = lookup;
                    self.fetchOrders(lookup, self.callbackFound, self.callbackNotFound);
                }, function () {
                    self._sendRequestPreviousOrders("");
                });
            }
        } else {
            // Error reading card data.
            self._popupErrorCardData(self.getTheme().getTextAttribute("PAYMENT", "swipeerror", "Error reading card data"));
        }
    };

    // These are set from the repeat order phase.
    self.callbackFound = function () {

    };

    self.callbackNotFound = function () {


    };

    // The no previous orders popup.
    self._popupNoPreviousOrdersFound = function () {
        console.log("_popupNoPreviousOrdersFound");
        var popup = $.extend(true, {}, _nex.assets.popupManager.errorPopup);
        popup.message = self.getTheme().getTextAttribute("PREVIOUSORDERS", "promptnotfound", "Sorry, no previous orders available.");
        _nex.assets.popupManager.showPopup(popup, function () {
            self._gotoOrderingWithoutOrder();
        });
    };

    // The processing popup. Optional parameters message and callback.
    self._popupProcessing = function (message, callback) {
        var popup = $.extend(true, {}, _nex.assets.popupManager.processingPopup);
        popup.message = message ? message : self.getTheme().getTextAttribute("PREVIOUSORDERS", "lookingup", "Looking Up<br/>Previous Orders...");
        _nex.assets.popupManager.showPopup(popup, function () {
            if (callback) {
                callback();
            }
        });
    };


    // Hide processing popup.
    self._popupProcessingHide = function (callback) {
        var popup = $.extend(true, {}, _nex.assets.popupManager.processingPopup);
        _nex.assets.popupManager.hidePopup(popup, function () {
            if (callback) {
                callback();
            }
        });
    };

    // Hide the phonepad popup.
    self._phonepadPopupHide = function (message, callback) {
        var popup = $.extend(true, {}, _nex.assets.popupManager.phonepadPopup);
        _nex.assets.popupManager.hidePopup(popup, function () {
            if (callback) {
                callback();
            }
        });
    };

    // Check card data.
    self._isValidCard = function (data) {
        var result = false;
        if (data) {
            return true;
        }
        return result;
    };

    // Returns true if it looks like a phone #.
    self._isValidPhone = function (data) {
        // For the purposes of previous orders, any 10 digits are a valid phone.
        var result = false;
        if (data && data.length === 10) {
            result = true;
        }
        return result;
    };

    // Send the request previous orders command.
    self._sendRequestPreviousOrders = function (data) {
        self._debug("Fetching previous orders with data ", data);
        // Hide the phonepad popup if it is still up.
        self._phonepadPopupHide();

        // Check that it is a phone number of credit card data.
        if (data && (self._isValidPhone(data) || self._isValidCard(data))) {
            // Show the processing popup.
            self._popupProcessing();

            // Make a place for the SMS number if there isn't one already.
            if (!_nex.orderManager.currentOrder) {
                _nex.orderManager.currentOrder = {};
            }
            // Set the SMS number.
            _nex.orderManager.currentOrder.smsNumber = data;


            var requestObject = new _nex.commands.RequestPreviousOrders(_nex.orderManager.currentOrder);
            _nex.communication.send(requestObject, function (result) {

                self._popupProcessingHide();
                self._responseReceived(result);
            }, "PREVIOUSORDERS");
        } else {
            console.error("No data or bad data specified for fetching previous orders! Going right to ordering.");
            self._gotoOrderingWithoutOrder();
        }
    };

    self._getSimulatedOrders = function (numOrders) {
        var orders = [];
        var currentdate = new Date();
        var rand = Math.floor(Math.random() * _nex.assets.theme.items.length) + 1;
        for (var i = 0; i < numOrders; i++) {
            var order = {
                ORDER: {
                    ITEM: self._getSimulatedOrderItems(rand)
                },
                date: currentdate,
                orderintid: 123,
                orderid: 123,
                ordernumber: 456,
                time: currentdate.getHours() + ":" + currentdate.getMinutes() + ":" + currentdate.getSeconds(),
                previousorderid: 111,
            };

            orders.push(order);
        }
        return orders;
    };

    self._getSimulatedOrderItems = function (i) {
        var items = [];
        var modifiers = [];
        if (!i) {
            i = 0;
        }
        var itemCount = 0;
        var itemsNeeded = 5;
        var modifierCount = 0;
        var modifiersNeeded = Math.floor(Math.random() * 3) + 1;
        var newItem;
        var baseItem = {
            quantity: 1
        };
        var baseModifier = {
            quantity: 1
        };
        while (itemCount < itemsNeeded && i <= _nex.assets.theme.items.length) {
            var item = _nex.assets.theme.items[i];
            if (item && item.DETAIL && _nex.assets.theme.itemIsAvailable(item.posid)) {
                if (item.DETAIL.itemtype === "Item" && newItem === undefined) {
                    newItem = item;
                }
                else if (item.DETAIL.itemtype === "Modifier" && modifierCount < modifiersNeeded) {
                    var newModifier = $.extend(true, {}, baseModifier);
                    modifiers.push($.extend(true, newModifier, item));
                    modifierCount++;
                }

                if ((newItem !== undefined && modifierCount >= modifiersNeeded) || (newItem !== undefined && i === _nex.assets.theme.items.length)) {
                    item = $.extend(true, {}, baseItem);
                    var addedItem = $.extend(true, item, newItem);
                    addedItem.ITEM = $.extend(true, [], $.extend(true, [], modifiers));

                    items.push(addedItem);

                    modifiers = [];
                    modifierCount = 0;
                    newItem = undefined;

                    itemCount++;
                }
            }
            i++;
        }

        return items;
    };

    // Called when previous orders are found.
    self._responseReceived = function (msg, callbackFound, callbackNotFound) {
        if (msg.responseReceived === "true") {
            self._debug(msg);

            if (_nex.context === "UX" && inPreviewer() && !msg.PREVIOUSORDER) {
                //CREATE BOGUS DATA SO PREVIEWER HAS SOMETHING TO SHOW FOR STYLING PURPOSES
                if (Number(self.ordersRequested) > 0) {
                    msg.PREVIOUSORDER = self._getSimulatedOrders(self.ordersRequested);
                }
            }

            // Extract the customer info
            self.customer = msg.CUSTOMER || null;

            // Extract the previous order array from the message object.
            var previousOrderArray = msg.PREVIOUSORDER;

            // Double check that it is an array.
            if (Array.isArray(previousOrderArray)) {
                // If there are more than one previous orders, it comes back as an array.
                self.previousOrdersFound = previousOrderArray;
            } else if (typeof previousOrderArray === 'object') {
                // If only one order comes back, it comes back as an object rather than an array.
                self.previousOrdersFound.push(msg.PREVIOUSORDER);
            }
            // Display the orders.
            self.displayOrders(callbackFound, callbackNotFound);
        } else {
            self._debug("error getting previous orders");
            self.previousOrdersFound = null;

            // Display orders will handle the null case by showing a message.
            self.displayOrders(callbackFound, callbackNotFound);
        }
    };

    // Called when previous orders are found.
    self.loadPreviousOrders = function (msg, callbackFound, callbackNotFound) {
        if (msg.PREVIOUSORDER) {
            self._debug(msg);

            // Extract the previous order array from the message object.
            var previousOrderArray = msg.PREVIOUSORDER;

            // Double check that it is an array.
            if (Array.isArray(previousOrderArray)) {
                // If there are more than one previous orders, it comes back as an array.
                self.previousOrdersFound = previousOrderArray;
            } else if (typeof previousOrderArray === 'object') {
                // If only one order comes back, it comes back as an object rather than an array.
                self.previousOrdersFound.push(msg.PREVIOUSORDER);
            }

            self.guestAccountLookup = true;
        } else {
            self._debug("error getting previous orders");
            self.previousOrdersFound = null;
        }
    };

    // For the simple case of going to ordering without a previous
    // order selected.
    self._gotoOrderingWithoutOrder = function () {
        if (_nex.context === "UX") {
            _nex.assets.phaseManager.changePhase(_nex.assets.phaseManager.phaseType.ORDERING, function () {
                _nex.ordering.start();
            });
        }
        else {
            _iorderfast.ordering.start();
        }
    };

    // For the simple case of going to ordering without a previous
    // order selected.
    self._gotoOrderingWithOrder = function (order) {

        // Show a popup to let the user know we are doing a round trip.
        self._popupProcessing(self.getTheme().getTextAttribute("PREVIOUSORDERS", "loadorder", "Loading Order..."));
        console.log('previousorders: Going to ordering with order');
        if (_nex.context === "UX") {
            // Build and send the request object.
            var requestObject = new _nex.commands.LoadOrder(order);
            _nex.communication.send(requestObject, function (result) {

                // Once the response is received, hide the popup.
                self._popupProcessingHide(function () {
                    // Update the ordering object.
                    _nex.orderManager.currentOrder.update(result.ORDER);

                    console.log('previousorders: Changing to ordering phase');
                    // Change phases to the ordering phase; go to order review.
                    _nex.assets.phaseManager.changePhase(_nex.assets.phaseManager.phaseType.ORDERING, function () {
                        
                        var theme = self.getTheme();

                        if (theme.system && theme.system.PREVIOUSORDERS.hasOwnProperty("route")) {
                            if (theme.system.PREVIOUSORDERS.route.toLowerCase() === 'orderreview') {
                                _nex.ordering.start(); 
                                if (_nex.context === "UX" && _nex.manager.theme.kiosk.PAYMENTPROFILE.hasOwnProperty("touchlessskiporderreview") && _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessskiporderreview === "true") {                                 
                                    _nex.ordering.gotoPayment();
                                } else {                                  
                                    _nex.ordering.loadOrderReview(true, null, false);
                                    _nex.ordering.gotoOrderReview();
                                }
                            }
                            else {
                                if (_nex.ordering.currentMenuId === Number(_nex.ordering.findOrderReview())) {
                                    _nex.ordering.start();
                                    _nex.ordering.loadOrderReview(true, null, false);
                                    _nex.ordering.gotoOrderReview();
                                }
                                else {
                                    _nex.ordering.start();
                                }
                            }
                        }
                        else {
                            _nex.ordering.start(); // there is logic in ordering that will move the user to order review - not anymore there isn't 7/16/2019
                            _nex.ordering.loadOrderReview(true, null, false);
                            _nex.ordering.gotoOrderReview();
                        }
                    });
                });
            }, "LOADORDERRESPONSE");
        }
        else {
            //do mobile
            // load the previous order and then start the ordering process
            _iorderfast.ordering.loadOrder(order, function (result) {
                if (result.success !== "true") {
                    // show error message
                    var errorProp = $.extend(true, {}, _iorderfast.assets.popupManager.errorPopup);
                    errorProp.message = "Sorry, unable to load order. Please select a different order or start a new order.";
                    _iorderfast.assets.popupManager.showPopup(errorProp);
                } else {
                    self._popupProcessingHide();

                    var theme = self.getTheme();

                    if (_iorderfast.assets.phaseManager.currentPhase === "ordering") {
                        if (theme.system && theme.system.PREVIOUSORDERS.hasOwnProperty("route")) {
                            if (theme.system.PREVIOUSORDERS.route.toLowerCase() === 'orderreview') {
                                _iorderfast.ordering.loadOrderReview(true, null, true);
                            }
                            else {
                                if (_iorderfast.ordering.currentMenuId === Number(_iorderfast.ordering.findOrderReview())) {
                                    _iorderfast.ordering.loadOrderReview(true, null, true);
                                }
                                else {
                                    _iorderfast.ordering.start(); 
                                }
                            }
                        }
                        else {
                            _iorderfast.ordering.loadOrderReview(true, null, true);
                        }
                    }
                    else {
                        _iorderfast.ordering.start(); // there is logic in ordering that will move the user to order review
                    }
                }
            });
        }
    };

    // Build a previous order. This is called for each previous order.
    // Note: the order passed in is actually the PREVIOUSORDER element.
    self.buildOrder = function (orderIndex, previousOrder) {
        // Taken from Nextep mobile.
        self._debug("build order - " + orderIndex);
        self._debug(previousOrder);

        // clone the template for displaying a previous order
        var orderHtml = $("#previousorder").clone();

        // set the order date time to be displayed
        orderHtml.attr("id", "previousorder" + String(orderIndex));
        var date = orderHtml.find("#orderdate");

        // Get the date off the PREVIOUSORDER object
        var orderDate = new Date(previousOrder.date);
        var dayOfWeek = dateFormatting.dayOfWeek(orderDate.getDay());
        date.append(dayOfWeek + ", " + dateFormatting.month(orderDate.getMonth()) + " " + orderDate.getDate());

        //set the REMOVE text on the template for the previous item
        orderHtml.find('#addremovebutton').html(self.getTheme().getTextAttribute("PREVIOUSORDERS", "removeitembuttontext", "REMOVE"));

        // set the onclick event to load the previous order
        var loadOrderLink = orderHtml.find('#loadOrder');
        if (_nex.context === "UX") {
            loadOrderLink.attr("onclick", "_nex.previousOrders.loadOrder(" + orderIndex + ")");
            if (loadOrderLink.hasClass("btn")) {
                loadOrderLink.html(self.getTheme().getTextAttribute("PREVIOUSORDERS", "loadorderbuttontext", "ORDER"));

                self.priorItemLookup = true;

                // take the quantity back to 1 for the new functionality
                var qtyItemsUX = self._convertToArray(previousOrder.ORDER.ITEM);

                for (var i = 0; i < qtyItemsUX.length; i++) {
                    qtyItemsUX[i].quantity = "1";
                }
            }
            else {
                orderHtml.find('#loadOrder').show();
            }
        }
        else {
            loadOrderLink.attr("onclick", "_iorderfast.previousOrders.loadOrder(" + orderIndex + ");");
            if (loadOrderLink.hasClass("btn")) {
                loadOrderLink.html(self.getTheme().getTextAttribute("PREVIOUSORDERS", "loadorderbuttontext", "ORDER"));

                self.priorItemLookup = true;

                // take the quantity back to 1 for the new functionality
                var qtyItemsMobile = self._convertToArray(previousOrder.ITEM);

                for (var i = 0; i < qtyItemsMobile.length; i++) {
                    qtyItemsMobile[i].quantity = "1";
                }
            }
            else {
                orderHtml.find('#loadOrder').show();
            }
        }

        // build the item/mod list
        var itemHtml = orderHtml.find('#previousOrderItem').clone();
        //$('#previousOrderItem').remove();

        if (previousOrder.ORDER) {
            var order = previousOrder.ORDER;
            var previousOrderItem = null;
            previousOrder.ORDER.previousorderid = previousOrder.orderintid;
            console.log(previousOrder);

            var items = self._convertToArray(order.ITEM);

            for (var i = 0; i < items.length; i++) {
                // The content of this for loop has been moved to getItemHtml.
                var orderItem = items[i];
                previousOrderItem = self._getItemHtml(orderItem, itemHtml, i);

                if (previousOrderItem !== null) {
                    orderHtml.find("#items").append(previousOrderItem);
                    self._debug("1 ORDER HTML NOW: ");
                    self._debug(orderHtml.html());
                }
            }

            //set total for order
            self.calculateTotal(orderHtml);

        } else if (previousOrder.ITEM) {
            // handle for mobile
            var order = previousOrder.ITEM;

            var items = self._convertToArray(order);

            for (var i = 0; i < items.length; i++) {
                // The content of this for loop has been moved to getItemHtml.
                var orderItem = items[i];
                previousOrderItem = self._getItemHtml(orderItem, itemHtml, i);

                if (previousOrderItem !== null) {
                    orderHtml.find("#items").append(previousOrderItem);
                    self._debug("1 ORDER HTML NOW: ");
                    self._debug(orderHtml.html());
                }
            }

            //set total for order
            self.calculateTotal(orderHtml);

        } else {
            console.log("ORDER is not an array and is expected to be");
            //self._appendHtml(order.ITEM, itemHtml);
        }

        if (!loadOrderLink.hasClass("btn")) {
            orderHtml.find('#loadOrder').show();
        }

        // append all the order HTML to the orders element
        orderHtml.css('visibility', '');
        orderHtml.css('display', '');
        self._debug("Appending total order HTML now...");
        self._debug(orderHtml.html());
        orderHtml.appendTo("#orders");
        self._debug("Orders is now: ");
        self._debug($("#orders").html());
    };

    self.calculateTotal = function (orderHtml) {
        var totalPrice = 0;

        orderHtml.find('div[id^="previousOrderItem"]:not(.remove)').each(function () {
            var price = $(this).find('#pricetext').text();
            totalPrice += price.substring(2, price.length) * 1;
        });

        var loadOrderButtonHtml = orderHtml.find('#loadOrder');

        if (totalPrice > 0) {
            loadOrderButtonHtml.show();
        }
        else {
            loadOrderButtonHtml.hide();
        }

        var totalPriceHtml = orderHtml.find('#totalPreviousOrder');
        totalPriceHtml.html(self.getTheme().getTextAttribute("PREVIOUSORDERS", "total", "Total:") + ' ' + currency.formatAsDollars(totalPrice, true, _nex.context === "mobileApp") + ' ' + self.getTheme().getTextAttribute("PREVIOUSORDERS", "plustax", "plus tax"));
    };


    // Get HTML for the item that is to be added.
    // Pass in a unique id.
    self._getItemHtml = function (orderItem, itemHtml, index) {
        // Clone the previous order item.
        var previousOrderItem = itemHtml.clone();
        var totalPrice = 0;

        // Copy the item.
        var item = self.getTheme().itemByPosid(orderItem.posid);
        if (item) {
            // Re-assign the id.
            var tempId = previousOrderItem.attr("id");
            var newId = tempId + index;
            previousOrderItem.attr("id", newId);

            // Update the item text.
            var itemtext = previousOrderItem.find('#receipttext');
            itemtext.empty();

            if (self.priorItemLookup) {
                itemtext.append(itemFormatting.buttonText(self.getTheme().itemTextByType(item, "RECEIPTTEXT")));
            }
            else {
                itemtext.append(orderItem.quantity + " - " + itemFormatting.buttonText(self.getTheme().itemTextByType(item, "RECEIPTTEXT")));
            }

            //set the price
            var currentPrice = self.getTheme().itemPrice(item, orderItem.pricelevel);
            totalPrice += Number(currentPrice);

            // set the onclick event to load the previous order
            var loadItemLink = previousOrderItem.find('#changeItem');
            if (_nex.context === "UX") {
                loadItemLink.attr("onclick", "_nex.previousOrders.changeItem($(this).parent(), $(this).parent().parent().parent().parent())");
            }
            else {
                loadItemLink.attr("onclick", "_iorderfast.previousOrders.changeItem($(this).parent(), $(this).parent().parent().parent().parent())");
            }

            var bimage = previousOrderItem.find('#bimage');
            if (bimage.length > 0) {
                bimage.empty();
                var posid = order.ITEM[i].posid;
                var imageurl = self.getTheme().itemByPosid(posid).DETAIL.image;

                if (imageurl.length > 0 && themeid.length > 0) {
                    url = self.getTheme().mediaRootUri;
                    if (url.toLowerCase().indexOf(self.getTheme().id.toLowerCase()) === -1) {
                        url += "/" + self.getTheme().id;
                    }
                    url += "/media/images/" + imageurl;

                    $(bimage).css({
                        "background-image": "url(" + url + ")"
                    });
                }
            }

            // create the mod array if it does not exist
            orderItem.ITEM = self._convertToArray(orderItem.ITEM);

            for (var i = 0; i < orderItem.ITEM.length; i++) {
                var modItem = self.getTheme().itemByPosid(orderItem.ITEM[i].posid);
                if (modItem) {
                    var modPrice = self.getTheme().itemPrice(modItem, orderItem.ITEM[i].pricelevel);

                    if (modPrice) {
                        totalPrice += Number(modPrice);
                    }
                }
            }

            var priceHtml = previousOrderItem.find('#pricetext');
            priceHtml.html(currency.formatAsDollars(totalPrice, true));

            // use the itemFormatting method in global.js
            var modReceiptText = itemFormatting.buildModReceiptText(orderItem);
            var modtext = previousOrderItem.find('#modtext');
            modtext.empty();
            modtext.append(modReceiptText);

            // unhide the previous order item that was cloned
            self._debug(previousOrderItem.html());
            previousOrderItem.css('visibility', '');
            previousOrderItem.css('display', '');

        } else {
            self._debug("Could not lookup item in POS");

            previousOrderItem.css('visibility', 'hidden');
            previousOrderItem.css('display', 'none');

            //itemHtml.find('#items').append("-");
        }

        index++;
        return previousOrderItem;
    };

    //added the next functions for mobile compatibility
    self.isEnabled = function () {
        return ((_iorderfast.assets.theme.system !== undefined) &&
                (_iorderfast.assets.theme.system.PREVIOUSORDERS !== undefined) &&
                _iorderfast.assets.theme.system.PREVIOUSORDERS.hasOwnProperty('onlineenabled') &&
                (_iorderfast.assets.theme.system.PREVIOUSORDERS.onlineenabled.toLowerCase() === 'true') &&
                !_iorderfast.customer.isGuest());
    };

    self.phaseLoaded = function () {
        // bind the customer data to the form
        ko.applyBindings(_iorderfast.customer, document.getElementById('previousorders-form'));

        // build the previous orders
        // default maximum number of previous orders to display is 3
        // if the onlinecount property is available then that specifies the maxOrderCount
        var maxOrderCount = 3;

        if ((_iorderfast.assets.theme.system !== undefined) &&
                (_iorderfast.assets.theme.system.PREVIOUSORDERS !== undefined) &&
                _iorderfast.assets.theme.system.PREVIOUSORDERS.hasOwnProperty('onlinecount') &&
                !isNaN(_iorderfast.assets.theme.system.PREVIOUSORDERS.hasOwnProperty('onlinecount'))) {
            // get the maximum number of previous orders to display
            maxOrderCount = Number(_iorderfast.assets.theme.system.PREVIOUSORDERS.onlinecount);
        }

        self.previousOrdersFound = _iorderfast.customer.previousOrders;

        //var orderCount = 0;
        //for (var i = 0; (i < _iorderfast.customer.previousOrders.length) && (orderCount < maxOrderCount) ; i++) {
        //    if (self.isOrderItemsAvailable(_iorderfast.customer.previousOrders[i].ITEM)) {
        //        self.buildOrder(i, _iorderfast.customer.previousOrders[i]);
        //        orderCount++;
        //    }
        //}

        //$('#previousorder').remove();

        if (!_iorderfast.customer.previousOrders.length > 0) {
            self.newOrder();
        } else {
            var callbackFound = function () { };
            var callbackNotFound = function () { };
            self.displayOrders(callbackFound, callbackNotFound);

            // set control button text
            _iorderfast.assets.theme.setControlButtonText("ctrl-cancel", _iorderfast.assets.theme.getTextAttribute("PREVIOUSORDERS", "cancel", "CANCEL"));
            _iorderfast.assets.theme.setControlButtonText("ctrl-continue", _iorderfast.assets.theme.getTextAttribute("PREVIOUSORDERS", "continue", "NEW ORDER"));
        }

        // update tab indexes
        _nex.tabManager.previousOrders();
    };

    // requesting of previous orders is first called after the theme is loaded
    // this is done to reduce the number of delays after they start the ordering process
    self.request = function (callback) {
        // only request previous orders when enabled
        if (self.isEnabled()) {
            var lookupMessage = $(".iorderfast-content").find(".container");
            if (lookupMessage.length > 0) {
                lookupMessage.prepend("<div class='previous-order-lookup'>" + _iorderfast.assets.theme.getTextAttribute("PREVIOUSORDERS", "lookup", "Looking up previous orders...") + "</div>");
            }

            //_iorderfast.command.send(new requestPreviousOrdersCmd(), function (data) {
            _iorderfast.command.send(new _nex.commands.RequestPreviousOrders(null, _iorderfast.customer.gaid()), function (data) {
                var result = JSON.parse(data);
                var success = (result.success === "true");
                if (success) {
                    // store the previous orders on the customer
                    _iorderfast.customer.previousOrders = result.PREVIOUSORDER;
                }

                if (callback !== undefined) {
                    callback(success);
                }

                lookupMessage = $(".previous-order-lookup");
                if (lookupMessage.length > 0) {
                    lookupMessage.remove();
                }
            });
        } else {
            if (callback !== undefined) {
                callback(true);
            }
        }
    };

    self.getTheme = function () {
        if (_nex.context === "UX") {
            return _nex.assets.theme;
        }
        else {
            return _iorderfast.assets.theme;
        }
    };

    self.phaseUnloaded = function () {
        try {
            ko.unapplyBindings(document.getElementById('previousorders-form'), true);
        }
        catch (e) {
            // fail gracefully to ensure the phase is unloaded
        }
    };
}
/**
 * Manages the tabindexes on elements. For mobile, tab indexes have been removed per suggestion of our consultants.
 * They may be added in the near future though.
 * @constructor
 */
function TabManager() {
    var self = this;

    self.debugEnabled = false;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug("TabManager", arguments);
        }
    };

    self.tabNav = function () {
        if (!_nex.mviReader) {
            return;
        }
        $("#navChangeAccount").attr("tabindex", "21");
        $("#navChangePassword").attr("tabindex", "22");
        $("#navLogout").attr("tabindex", "23");
    };

    self.previousOrders = function () {
        if (_nex.mviReader) {
            return;
        }
        self.addTabIndex("a", 2);
        self.addTabIndex("button#ctrl-continue", 3); // continue should come before cancel
        self.addTabIndex("button", 4);
    };

    self.ordering = function () {
        if (_nex.mviReader) {
            return;
        }
        $(".menu-header-text").attr("tabindex", "1");
        self.tabButtons();
    };

    self.greenReceiptUX = function () {
        if (_nex.mviReader) {
            return;
        }
        $("#receiptText").attr("tabindex", "1");
        $("button").attr("tabindex", "2");
    };

    self.orderCompleteUX = function () {
        if (_nex.mviReader) {
            return;
        }
        $("#ordercomplete").attr("tabindex", "1");
    };

    self.tabInputs = function () {
        if (_nex.mviReader) {
            return;
        }
        $('input[type="text"], select,textarea').attr('tabindex', 2);

    };


    self.tabButtons = function () {
        if (_nex.mviReader) {
            return;
        }

        // order review buttons are in the middle of the page
        $("div#orderreview").each(function (index) {
                $(this).attr("tabindex", "2");
        });

        // order review item
        $(".order-review-item").each(function (index) {
            $(this).attr("tabindex", "2");
        });

        $(".minusButton").each(function (index) {
            $(this).attr("tabindex", "2");
            $(this).attr("aria-label", "Decrease quantity");
        });

        $(".plusButton").each(function (index) {
            $(this).attr("tabindex", "2");
            $(this).attr("aria-label", "Increase quantity");
        });

        // continue, done, submit, orderview... these kind of buttons are in the footer
        $('#ctrl-continue, #ctrl-done, #ctrl-submit, #ctrl-orderreview').each(function (index) {
            $(this).attr("tabindex", "3");
        });
        // add item shows up on order review after that
        $('#ctrl-add-item').each(function (index) {
            $(this).attr("tabindex", "4");
        });
        // add floating control button(s)
        $('#ctrl-float-add-item').each(function (index) {
            $(this).attr("tabindex", "4");
        });
        // then back
        $('#ctrl-back').each(function (index) {
            $(this).attr("tabindex", "5");
        });
        // then cancel last, which doesn't appear in UX, but only in mobile
        $('#ctrl-cancel').each(function (index) {
            $(this).attr("tabindex", "10");
        });
    };

    // Check if a DOM item has a tab index.
    self.hasTabIndex = function ($item) {
        return $($item).is('[tabindex]');
    };

    // Add a tab index.
    self.addTabIndex = function (selector, tabindex, override) {
        if (!selector || typeof selector !== "string") {
            return;
        }
        var $items = $(selector);
        $items.each(function (index, item) {
            var $item = $(item);
            if ((!self.hasTabIndex($item)) || override) {
                self.debug("Adding tab index " + tabindex + " to " + selector + " index " + index);
                $item.attr('tabindex', tabindex);
            } 
        });
    };

    // Remove a tab index.
    self.removeTabIndex = function (selector) {
        if (!selector || typeof selector !== "string") {
            return;
        }
        var $items = $(selector + " [tabindex]");
        $items.each(function (index, $item) {
            $item.removeAttr('tabindex', tabindex);
        });
    };

}
/**
 * TemplateManager
 * @constructor
 */
function TemplateManager(templates) {
    var self = this;

    self._pendingScan = false;

    self.templates = templates.TEMPLATE;
    self.buttonRegions = $.isArray(templates.BUTTONREGIONS) ? templates.BUTTONREGIONS : new Array(templates.BUTTONREGIONS);

    // global variable used with touchless kiosk scanning 
    self._scannedCode = null;
    
    // preload scripts
    try {
        for (var i = 0; i < self.templates.length; i++) {
            if (self.templates[i].hasOwnProperty("scripturl") &&
                (self.templates[i].scripturl.length > 0)) {

                if (_nex.assets.theme.loadScript) {
                    var baseJSPath = _nex.assets.theme.mediaPath() + "html/js/";
                    var jsPath = baseJSPath + self.templates[i].scripturl;
                    _nex.assets.theme.loadScript(jsPath);
                }
            }
        }
    }
    catch (e) { }

    self.findTemplate = function (templateName) {

        var template = null;

        for (var i = 0; (i < self.templates.length) && (template === null) ; i++) {
            if (self.templates[i].name === templateName) {
                template = $.extend(true, {}, self.templates[i]); // copy the template so if an object changes the template it does not impact other objects
            }
        }

        return template;
    };

    self.templatePricedBy = function (templateName) {
        var pricedBy = "item";
        var template = self.findTemplate(templateName);

        if ((template !== null) &&
            template.hasOwnProperty("pricedby")) {
            pricedBy = template.pricedby;
        }

        return pricedBy;
    };

    self.isOrderReview = function (templateName) {

        var isOrderReview = false;

        var template = self.findTemplate(templateName);
        if ((template !== null) &&
            template.hasOwnProperty("classname")) {
            isOrderReview = ((templateName.toLowerCase() === "order review") ||
            (template.classname.toLowerCase() === "orderreview"));
        } else {
            isOrderReview = (templateName.toLowerCase() === "order review");
        }

        return isOrderReview;
    };

    self.isReceiptVisible = function (templateName, orderTotal) {
        var displayReceipt = true;

        var template = self.findTemplate(templateName);
        if ((template !== null) &&
            template.hasOwnProperty("displayreceipt")) {
            displayReceipt = (template.displayreceipt.toLowerCase() === "true");
        }

        displayReceipt = ((orderTotal > 0) ||
                         (_nex.assets.theme.system.USERINTERFACE.hasOwnProperty("alwaysshowreceipt") && (_nex.assets.theme.system.USERINTERFACE.alwaysshowreceipt.toLowerCase() === "true")));

        return displayReceipt;
    };

    self.findButtonRegions = function (buttonRegionsId) {

        var buttonRegions = null;
        buttonRegionsId = buttonRegionsId || "";

        if (buttonRegionsId.length > 0) {
            for (var i = 0; (i < self.buttonRegions.length) && (buttonRegions === null) ; i++) {
                if (self.buttonRegions[i].id === buttonRegionsId) {
                    buttonRegions = self.buttonRegions[i];
                }
            }
        } else if (self.buttonRegions.length > 0) {
            buttonRegions = self.buttonRegions[0]; // return the first button region when a button region id is not specified
        }

        return buttonRegions;
    };

    //returns a SUPPORTEDBUTTONTYPE object from the template that matches the passed in button type name
    //example original xml: <SUPPORTEDBUTTONTYPE buttontype="MENUBUTTON" descriptiontype="description-text buttonid="menubutton" />
    self.getSupportedButtonType = function (templateName, buttonType) {

        //default object that will work for all with empty buttonid
        var supportedButtonType = {
           buttonid : "" 
        };

        if ((templateName !== undefined) && (buttonType !== undefined)) {
            var template = self.findTemplate(templateName);
            if ((template !== null) &&
                template.hasOwnProperty('SUPPORTEDBUTTONTYPE')) {

                var buttonTypes = $.isArray(template.SUPPORTEDBUTTONTYPE) ? template.SUPPORTEDBUTTONTYPE : new Array(template.SUPPORTEDBUTTONTYPE);
                for (var i = 0; (i < buttonTypes.length) && (supportedButtonType.buttonid === "") ; i++) {
                    if ((buttonTypes[i].buttontype === buttonType) &&
                        (buttonTypes[i].buttonid !== undefined)) {
                        supportedButtonType = buttonTypes[i];
                    }
                }
            }
        }

        return supportedButtonType;
    };

    self.getColumnCount = function (templateName, buttonCount) {
        var columnCount = 4;

        try {
            if ((templateName !== undefined) && (templateName !== null)) {
                var template = self.findTemplate(templateName);
                if (template !== null) {

                    if ((template.hasOwnProperty('buttonrendermode')) &&
                        (template.buttonrendermode.toLowerCase() === "dynamic")) {

                        var buttonRegions = self.findButtonRegions(template.buttonregionsid);
                        
                        if (buttonRegions !== null) {
                            var buttonRegion = $.isArray(buttonRegions.BUTTONREGION) ? buttonRegions.BUTTONREGION : new Array(buttonRegions.BUTTONREGION);
                            for (var i = 0; i < buttonRegion.length; i++) {
                                if ((buttonCount <= Number(buttonRegion[i].buttoncount)) ||
                                    (i === buttonRegion.length - 1)) {

                                    columnCount = Number(buttonRegion[i].columns);
                                    if ((buttonCount < columnCount) && (buttonRegion[i].colalign === "center")) {
                                        // set the column count to button to ensure the columns are centered
                                        columnCount = buttonCount;
                                    }

                                    break;
                                }
                            }
                        }
                    } else if ((template.hasOwnProperty('htmlcolumns')) &&
                                (template.htmlcolumns.length > 0)) {
                        columnCount = Number(template.htmlcolumns);
                    }
                }
            }
        } catch (e) {
            // fail gracefully
        }

        return columnCount;
    };

    self.executeBehavior = function (menu) {
        var template = self.findTemplate(menu.template);
        if (template !== null) {
            if (self.templateBehaviors.hasOwnProperty(template.classname)) {
                if (self.templateBehaviors[template.classname].hasOwnProperty("executeBehavior")) {
                    return self.templateBehaviors[template.classname].executeBehavior(menu, template);
                }
            }

          
        }
    };

    self.hasButtons = function (menu) {
        var hasBtns = true;
        var template = self.findTemplate(menu.template);
        if (template !== null) {
            if (self.templateBehaviors.hasOwnProperty(template.classname)) {
                if (self.templateBehaviors[template.classname].hasOwnProperty("hasButtons")) {
                    return self.templateBehaviors[template.classname].hasButtons(menu, template);
                }
            }
        }

        return hasBtns;
    };

    self.templateLoaded = function (menu) {
        var template = self.findTemplate(menu.template);
        var ret = null;
        if (template !== null) {
            if (self.templateBehaviors.hasOwnProperty(template.classname)) {
                if (self.templateBehaviors[template.classname].hasOwnProperty("templateLoaded")) {
                    ret = self.templateBehaviors[template.classname].templateLoaded(menu, template);
                }
            }

            if (_nex.context === "UX") {
                //ALL template can potentially scan item
                //note this will not add scanning to ScanItems template as that logic is added by its behavior code
                if (self.allowItemScan(template, menu)) {
                    //always allow for scanning on order review
                    _nex.splashPhase.barcodeData = null; // reset this variable so we don't add it more than once
                    console.debug('setting up scan listener for template: ' + menu.template.toString());
                    if (_nex.utility.deviceListener) {
                        _nex.utility.deviceListener.stop();
                    }
                    _nex.utility.deviceListener = new DeviceListener("BARCODE", self.addItemBarcode, false);
                    _nex.utility.deviceListener.start();
                }
            }
        }

        return ret;
    };

    self.templateUnloaded = function (menu) {
        try {
            if (_nex.utility.deviceListener) {
                _nex.utility.deviceListener.stop();
            }

            if (menu) {
                var template = self.findTemplate(menu.template);
                if (template !== null) {
                    var className = self._getClassName(template);
                    if (self.templateBehaviors[className].hasOwnProperty("templateUnloaded")) {
                        return self.templateBehaviors[className].templateUnloaded(menu, template);
                    }
                }
            }
        } catch (e) {

        }
    };

    // performs template specific logic to update the buttons on the current template
    self.refreshButtons = function (menu, buttons) {

        var template = self.findTemplate(menu.template);
        if (template !== null) {
            var className = self._getClassName(template);
            
            if (self.templateBehaviors[className].hasOwnProperty("refreshButtons")) {
                return self.templateBehaviors[className].refreshButtons(menu, template, buttons);
            }
        }
    };

    self.isButtonAvailable = function (menu, template, button) {
        var isAvailable = true;

        if (template) {
            var className = self._getClassName(template);
            
            if (self.templateBehaviors.hasOwnProperty(className) &&
                self.templateBehaviors[className].hasOwnProperty("isButtonAvailable")) {
                isAvailable = self.templateBehaviors[className].isButtonAvailable(menu, template, button);
            }
        }

        return isAvailable;
    };

    self.getPriceOverride = function (templateName, posid) {
        var priceOverride = "";

        if (templateName) {
            var template = self.findTemplate(templateName);
            var className = self._getClassName(template);

            if (self.templateBehaviors.hasOwnProperty(className) &&
                self.templateBehaviors[className].hasOwnProperty("getPriceOverride")) {
                priceOverride = self.templateBehaviors[className].getPriceOverride(posid);
            }
        }

        return priceOverride;
    };

    self._getClassName = function (template) {
        var className = "_defaultBehavior"; // if the template does not have a behavior return the default behavior

        if(template.classname &&
           self.templateBehaviors.hasOwnProperty(template.classname)) {
            className = template.classname;
        }

        return className;
    };

    self.isContinueVisible = function (menu) {
        var isVisible = true;
        var template = self.findTemplate(menu.template);
        if (template !== null) {
            if (self.templateBehaviors.hasOwnProperty(template.classname)) {
                if (self.templateBehaviors[template.classname].hasOwnProperty("continueButton")) {
                    return self.templateBehaviors[template.classname].continueButton(menu, template);
                }
            }
        }

        return isVisible;
    };

    /*
     * template behaviors
     * classname : {
     *  executeBehavior : function(menu) {
     *          // perform logic specific to the template        
     *      },
     *  templateLoaded : function(menu, template) {
     *          // perform logic specific to the template        
     *      },
     *  templateUnloaded : function (menu, template) {
     *          // perform logic when a template is about to be unloaded
     *       },
     *  refreshButtons : function(menu, template, buttons) {
     *          // performs logic to update the current visible buttons
     *          //  for example, button state changes when a quantity threshold is reached
     *      },
     *  continueButton : function(menu, template) {
     *          // return true/false if the continue button is visible
     *      },
     *  doneButton : function(menu, template) {
     *          // return true/false if the done button is visible
     *      },
     *  isButtonAvailable : function (menu, template, button) {
     *          // return true/false if the button is available
     *      },
     *  getPriceOverride : function(price) {
     *          // return a price if exists; if an override does not exist then return an empty string
     *      }
     * }
     */
    self.templateBehaviors = {
        _defaultBehavior :{
            refreshButtons: function (menu, template, buttons, isLoading) {
                // calculate max quantity
                var _scrollIndex = 0; // TODO - Future use if pagination is added

                if (template.hasOwnProperty("incquantity") &&
                    template.incquantity.toLowerCase() === "true") {

                    var currentItem = null;
                    if (_nex.context === "UX") {
                        currentItem = _nex.orderManager.currentOrder.currentItem();
                    } else {
                        currentItem = _iorderfast.ordering.currentItem();
                    }

                    var maxQuantity = (menu.hasOwnProperty("maxquantity") && (menu.maxquantity.length > 0)) ? Number(menu.maxquantity) : 0;
                    if ((maxQuantity > 0) && (currentItem !== null)) {
                        var total = 0;
                        var mods = currentItem.ITEM; // array
                        var byMenu = (template.hasOwnProperty("pricedby") && (template.pricedby.toLowerCase() === "menu"));

                        if (mods) {
                            // count the total number of mods
                            for (var i = 0; i < mods.length; i++) {
                                // skip "-NO" items
                                var includeQuantity = true;
                                var buttonInfo = mods[i].BUTTONINFO;
                                if (((buttonInfo) &&
                                    (buttonInfo.hasOwnProperty("removeposid")) &&
                                    (buttonInfo.removeposid === mods[i].posid)) ||
                                    _nex.assets.theme.isNoItem(mods[i].posid)) {
                                    includeQuantity = false;
                                }

                                if (includeQuantity) {
                                    if (byMenu) {
                                        if (mods[i].menuid === _nex.ordering.currentMenuId.toString()) {
                                            total += Number(mods[i].modquantity);
                                        }
                                    } else {
                                        total += Number(mods[i].modquantity);
                                    }
                                }
                            }
                        }

                        if (total >= maxQuantity) {
                            for (var i = 0; i < buttons.length; i++) {
                                var found = false;
                                for (var j = 0; j < mods.length && !found; j++) {
                                    found = (Number(mods[j].bindex) === (i + _scrollIndex)) &&
                                            (mods[j].menuid === _nex.ordering.currentMenuId.toString());
                                }

                                // disable the button if it is not a selected modifier; found will be false if it is not selected mod
                                if (!found) {
                                    var state = buttons[i].html.data("state");
                                    if ((state) && (state.toLowerCase() === "up")) {
                                        buttons[i].html.addClass("gray-out");
                                    }
                                }
                            }

                            if (!isLoading && (_nex.assets.theme.system.USERINTERFACE.autoadvance.toLowerCase() !== "false")) {
                                _nex.ordering.loadMenu(Number(menu.continuemenu));
                            }
                        } else {
                            // re-enable all disabled buttons
                            for (var j = 0; j < buttons.length; j++) {
                                // disable the button if it is not a selected modifier; found will be false if it is not selected mod
                                buttons[j].html.removeClass("gray-out");
                            }
                        }
                    }
                }
            }
        },
        SelectManyofNIntegratedFlavor: {
            templateLoaded: function (menu, template) {
                if (template.hasOwnProperty("itemtype") &&
                    (template.itemtype.toLowerCase() === "item")) {
                    // future use
                } else {
                    var currentItem = _nex.ordering.currentItem();

                    var maxCount = this.calcMaxCount(menu, template, currentItem);
                    var flavorCount = this.getModifierCount(menu, template, currentItem);

                    currentItem.flavorcount = flavorCount;
                }

                this.refreshButtons(menu, template, _nex.ordering.buttons, true);
            },
            executeBehavior: function (menu, template) {

                if (template.hasOwnProperty("itemtype") &&
                    template.itemtype.toLowerCase() === "item") {
                    // future use
                } else {
                    var currentItem = _nex.ordering.currentItem();
                    var maxCount = this.calcMaxCount(menu, template, currentItem);
                    var flavorCount = this.getModifierCount(menu, template, currentItem);

                    currentItem.flavorcount = flavorCount;

                    // auto advance if the limit has been reached
                    if ((currentItem !== null) &&
                        (currentItem.flavorcount >= maxCount) &&
                        (_nex.assets.theme.system.USERINTERFACE.autoadvance.toLowerCase() !== "false")) {
                        _nex.ordering.loadMenu(menu.continuemenu);
                    }
                }
            },
            refreshButtons: function (menu, template, buttons, isLoading) {

                if (template.hasOwnProperty("itemtype") &&
                    (template.itemtype.toLowerCase() === "item")) {

                    var total = _nex.orderManager.currentOrder.alcoholCount(); // TODO - need to update for nextep mobile
                    var maxQuantity = ((menu.maxquantity !== "") && (!isNaN(menu.maxquantity))) ? Number(menu.maxquantity) : -1;
                    if (_nex.ordering.currentMenu.alcohol.toLowerCase() === "true") {
                        maxQuantity = _nex.assets.theme.alcoholLimit;
                    }

                    if (maxQuantity > -1) {
                        

                        if (total >= maxQuantity) {
                            for (var b = 0; b < buttons.length; b++) {
                                var state = buttons[b].html.data("state");

                                //// disable the button if it is not a selected modifier; found will be false if it is not selected mod
                                if ((state) && (state.toLowerCase() === "up")) {
                                    buttons[b].html.addClass("gray-out");
                                } else {
                                    buttons[b].quantityLimitReached = true;
                                    buttons[b].refreshSubButtons();
                                }
                            }

                            if (!isLoading && (_nex.assets.theme.system.USERINTERFACE.autoadvance.toLowerCase() !== "false")) {
                                _nex.ordering.loadMenu(Number(menu.continuemenu));
                            }
                        } else {
                            // re-enable all disabled buttons
                            for (var j = 0; j < buttons.length; j++) {

                                // disable the button if it is not a selected modifier; found will be false if it is not selected mod
                                buttons[j].html.removeClass("gray-out");

                                if ((buttons[j].quantity < maxQuantity) &&
                                    (buttons[j].quantityLimitReached)) {
                                    buttons[j].quantityLimitReached = false;
                                    buttons[j].refreshSubButtons();
                                }
                            }
                        }
                    }
                } else {

                    //modifier - update buttons
                    // call the state method on each button
                    for (var i = 0; i < buttons.length; i++) {
                        buttons[i].state();
                    }
                }
            },
            continueButton: function (menu, template) {
                var isVisible = true;

                if (template.hasOwnProperty("itemtype") &&
                    template.itemtype.toLowerCase() === "item") {

                    var minQuantity = ((menu.incquantity !== "") && (!isNaN(menu.incquantity))) ? Number(menu.incquantity) : 1;
                    var itemCount = this.getItemCount(menu);

                    //// update the control button in the ordering phase
                    isVisible = (itemCount >= minQuantity);

                } else {
                    // find the most recent item on the order from the previous menu
                    var currentItem = _nex.ordering.currentItem();
                    var maxCount = this.calcMaxCount(menu, template, currentItem);

                    if ((currentItem !== null) &&
                        currentItem.hasOwnProperty("flavorcount") &&
                        (currentItem.flavorcount >= maxCount)) {
                        isVisible = true;
                    } else {
                        // update the control button in the ordering phase
                        isVisible = (template.hasOwnProperty("allownoselection") && (template.allownoselection.toLowerCase() === "true"));
                    }
                }

                return isVisible;
            },
            getItemCount: function (menu) {
                var itemCount = 0;
                // private function to count the items on the current menu
                for (var i = 0; i < _nex.ordering.order.ITEM.length; i++) {
                    var item = _nex.ordering.order.ITEM[i];
                    if (item.menuid === menu.id) {
                        itemCount += Number(item.quantity);
                    }
                }
                return itemCount;
            },
            getModifierCount: function (menu, template, currentItem) {
                var modCount = 0;
                if (currentItem.ITEM) {
                    var mods = $.isArray(currentItem.ITEM) ? currentItem.ITEM : new Array(currentItem.ITEM);
                    for (var i = 0; i < mods.length; i++) {
                        if (mods[i].menuid === menu.id) {
                            modCount += Number(mods[i].modquantity);
                        }
                    }
                }

                return modCount;
            },
            calcMaxCount: function (menu, template, currentItem) {
                // private function to cal max
                var maxCount = menu.hasOwnProperty("incquantity") ? Number(menu.incquantity) : 1;
                var quantity = 0;

                if (template.hasOwnProperty("currentitemonly") &&
                (template.currentitemonly.toLowerCase() === "false")) {
                    // sum the quantity of all items that are not on the current menu
                    for (var i = 0; i < _nex.ordering.order.ITEM.length; i++) {
                        var item = _nex.ordering.order.ITEM[i];
                        if (item.menuid !== menu.id) {
                            quantity += Number(item.quantity);
                        }
                    }
                } else {
                    quantity = (currentItem !== null) ? Number(currentItem.quantity) : 0;
                }

                if (template.hasOwnProperty("productofitem") && (template.productofitem.toLowerCase() === "true")) {
                    maxCount *= quantity;
                }

                return maxCount;
            }
        },
        SelectManyofNIntegrated: {
            templateLoaded: function (menu, template) {
                this.refreshButtons(menu, template, _nex.ordering.buttons, true);
            },
            getItemCount: function (menu) {
                var itemCount = 0;
                // private function to count the items on the current menu
                for (var i = 0; i < _nex.ordering.order.ITEM.length; i++) {
                    var item = _nex.ordering.order.ITEM[i];
                    if (item.menuid === menu.id) {
                        itemCount += Number(item.quantity);
                    }
                }
                return itemCount;
            },
            continueButton: function (menu, template) {
                var isVisible = true;
                if (template.hasOwnProperty("incquantity") && template.hasOwnProperty("itemminqty")) {
                    if (template.itemminqty.toLowerCase() === "true") {
                        var minQuantity = ((menu.incquantity !== "") && (!isNaN(menu.incquantity))) ? Number(menu.incquantity) : 0;
                        if (minQuantity > 0) {
                            var itemCount = this.getItemCount(menu);
                            isVisible = (itemCount >= minQuantity);
                        }
                    }
                } 

                return isVisible;
            },
            refreshButtons: function (menu, template, buttons, isLoading) {

                if (isLoading === undefined) {
                    isLoading = false;
                }

                var maxQuantity = (menu.hasOwnProperty("maxquantity") && (menu.maxquantity.length > 0)) ? Number(menu.maxquantity) : 0;
                if ((maxQuantity > 0) && (_nex.ordering.currentItem() !== null)) {
                    console.log("menu " + menu.id + " - maxquanity: " + maxQuantity);

                    var total = 0;
                    var mods = _nex.ordering.currentItem().ITEM;
                    var byMenu = (template.hasOwnProperty("pricedby") && (template.pricedby.toString().toLowerCase() === "menu"));

                    if (mods !== undefined) {
                        // count the total number of mods
                        for (var i = 0; i < mods.length; i++) {
                            if (byMenu) {
                                if (mods[i].menuid === menu.id) {
                                    total += (mods[i].modquantity.length > 0) ? Number(mods[i].modquantity) : 1;
                                }
                            } else {
                                total += (mods[i].modquantity.length > 0) ? Number(mods[i].modquantity) : 1;
                            }
                        }
                    }

                    if (total >= maxQuantity) {
                        for (var b = 0; b < buttons.length; b++) {
                            var state = buttons[b].html.data("state");

                            //// disable the button if it is not a selected modifier; found will be false if it is not selected mod
                            if ((state) && (state.toLowerCase() === "up")) {
                                buttons[b].html.addClass("gray-out");
                            }
                        }

                        if (!isLoading && (_nex.assets.theme.system.USERINTERFACE.autoadvance.toLowerCase() !== "false")) {
                            _nex.ordering.loadMenu(Number(menu.continuemenu));
                        }
                    } else {
                        // re-enable all disabled buttons
                        for (var j = 0; j < buttons.length; j++) {

                            // disable the button if it is not a selected modifier; found will be false if it is not selected mod
                            buttons[j].html.removeClass("gray-out");
                        }
                    }

                    // refresh select other buttons
                    for (var k = 0; k < buttons.length; k++) {
                        if (buttons[k].name === "SELECTOTHER") {
                            buttons[k].orderUpdated();
                        }
                    }
                }
            }

        },
        Toggle: {
            _selectedButtons: [],
            _isProcessing: false,
            templateLoaded: function (menu, template) {

                var buttons = _nex.ordering.buttons;
                this._selectedButtons = new Array(buttons.length);

                if (template.hasOwnProperty("RULE")) {

                    var rules = $.isArray(template.RULE) ? template.RULE : new Array(template.RULE);

                    for (var r = 0; r < rules.length; r++) {
                        for (var i = 0; i < buttons.length; i++) {
                            this._selectedButtons[i] = ((buttons[i].name.toUpperCase() === "SELECTMANYMODIFIER") &&
                                                        (buttons[i].html.data("state") === "down"));
                        }
                    }
                }

                console.log("Toggle.templateLoaded - _selectedButtons count: " + this._selectedButtons.length.toString());
                this.refreshButtons(menu, template, buttons, true);
            },
            refreshButtons: function (menu, template, buttons, isLoading) {
                if (template.hasOwnProperty("RULE") && !this._isProcessing) {
                    this._isProcessing = true;
                    var rules = $.isArray(template.RULE) ? template.RULE : new Array(template.RULE);

                    for (var r = 0; r < rules.length; r++) {

                        try {
                            var rule = rules[r];
                            var startIndex = Number(rule.startbutton);
                            var endIndex = Number(rule.endbutton);
                            var maxSelected = Number(rule.maxselected);
                            var selectedCount = 0;
                            var i = 0;

                            console.log("Toggle.refreshButtons - executing rule w/ start: " + startIndex.toString() + "; end: " + endIndex.toString() + "; max selected: " + maxSelected.toString());
                            for (var b = startIndex; (b <= endIndex) && (b < buttons.length) ; b++) {
                                if ((buttons[b].name.toUpperCase() === "SELECTMANYMODIFIER") &&
                                   (buttons[b].html.data("state") === "down")) {
                                    selectedCount++;
                                }
                            }

                            console.log("Toggle.refreshButtons - selected count: " + selectedCount.toString());

                            if (maxSelected === 1) {

                                for (i = startIndex; (i <= endIndex) && (i < buttons.length) ; i++) {
                                    if ((buttons[i].name.toUpperCase() === "SELECTMANYMODIFIER") &&
                                        (buttons[i].html.data("state") === "down")) {
                                        console.log("Toggle.refreshButtons -button down: " + i.toString() + "; isselected: " + this._selectedButtons[i].toString());
                                        if ((this._selectedButtons[i]) &&
                                           (selectedCount > maxSelected)) {
                                            console.log("Toggle.refreshButtons -autclick button; index: " + i.toString());
                                            this._selectedButtons[i] = false;
                                            buttons[i].autoClick();
                                        }
                                        else if ((!this._selectedButtons[i]) &&
                                                (selectedCount >= maxSelected)) {
                                            console.log("Toggle.refreshButtons -set isselected: " + i.toString());
                                            this._selectedButtons[i] = true;
                                        }
                                    }
                                    else if ((buttons[i].name.toLowerCase() === "SELECTMANYMODIFIER") &&
                                           (buttons[i].html.data("state") === "up")) {

                                        if ((this._selectedButtons[i]) &&
                                           (selectedCount === 0)) {
                                            console.log("Toggle.refreshButtons -autclick button; index: " + i.toString());
                                            this._selectedButtons[i] = false;
                                            buttons[i].autoClick();
                                        }
                                    }
                                }
                            } else {

                                if (selectedCount >= maxSelected) {
                                    for (i = startIndex; i <= endIndex; i++) {
                                        if (buttons[i].name.toUpperCase() === "SELECTMANYMODIFIER") {

                                            if (buttons[i].html.data("state") === "down") {
                                                buttons[i].disableButton(false);
                                            } else {
                                                if (!this._selectedButtons[i]) {
                                                    this._selectedButtons[i] = true;
                                                    buttons[i].disableButton(true);
                                                }
                                            }
                                        }
                                    }
                                } else {
                                    for (i = startIndex; i <= endIndex; i++) {
                                        buttons[i].disableButton(false);
                                        if (buttons[i].name.toUpperCase() === "SELECTMANYMODIFIER") {
                                            if (buttons[i].html.data("state") === "up") {
                                                if (this._selectedButtons[i]) {
                                                    this._selectedButtons[i] = false;
                                                }
                                            } else {
                                                if (!this._selectedButtons[i]) {
                                                    this._selectedButtons[i] = true;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        } catch (e) {
                            console.log(e.message);
                        }
                    }
                    this._isProcessing = false;
                }
            }
        },
        WeighItem: {
            hasButtons: function (menu, template) {
                return false;
            },
            templateLoaded: function (menu, template) {
                _nex.log.logger.publish(true, "TemplateManager.js.WeighItem templateLoaded");
                $("#ctrl-continue").addClass("control-button-hidden");
                $("#clip-receipt").hide();
                
                // Create a weigh item listener object.
                self._weighItemListener = _nex.communication.createListener("ITEMWEIGHT", self._itemWeightReceived, true);

                // Remove any previous listeners.
                _nex.communication.removeListener(self._weighItemListener);

                // Start listening and send the message.
                _nex.communication.addListener(self._weighItemListener);
                _nex.communication.send(new _nex.commands.EnableScale("EnableScale"));

            },
            templateUnloaded: function () {
                // When the back button is pressed or the user has moved onto the 'order review' screen, remove the weigh item listener.
                _nex.log.logger.publish(true, "TemplateManager.js.WeighItem templateUnloaded");
                _nex.communication.removeListener(self._weighItemListener);

                // Show the continue button and receipt again.
                $("#ctrl-continue").removeClass("control-button-hidden");
                $("#clip-receipt").show();
            }
        },
        ScanItems: {
            hasButtons: function (menu, template) {
                return false;
            },
            templateLoaded: function (menu, template) {
                // If the user scanned a barcode to start, then when this template loads, add that barcode item to the order.
                if (_nex.splashPhase.hasOwnProperty("barcodeData") && _nex.splashPhase.barcodeData) {
                    self.addItemBarcode(_nex.splashPhase.barcodeData);
                    _nex.splashPhase.barcodeData = null; // reset this variable so we don't add it more than once
                }

                console.debug('Scan template loaded');
                self.upcOverride($("#ctrl-scanoverride"));
                if (_nex.utility.deviceListener) {
                    _nex.utility.deviceListener.stop();
                }
                _nex.utility.deviceListener = new DeviceListener("BARCODE", self.addItemBarcode, false);
                _nex.utility.deviceListener.start();
                console.debug('Listener started');
                ko.applyBindings(new ScanItems(), document.getElementById("scanItems"));

                // load items that are currently on the order
                for (var i = 0; i < _nex.ordering.order.ITEM.length; i++) {
                    var item = _nex.ordering.order.ITEM[i];
                    //console.log(item);
                    
                    // if the scanItems object exists, and we have an item to add to it
                    if (_nex.scanItems !== null && item !== null) {
                        var price = item.price;
                        var description = item.receipttext;
                        var quantity = item.quantity;

                        // consolidate and add any item modifiers to the scanItems object first. so they will display below the actual item
                        if (item.hasOwnProperty("ITEM")) {
                            var modItems = item.ITEM;
                            var modSummary = "";
                            var modTotal = 0.0;
                            for (var j = 0; j < modItems.length; j++) {
                                var modItem = modItems[j];
                                var modPrice = modItem.price;
                                var modQuantity = modItem.quantity;
                                if (modItem.itemtype.toLowerCase() === 'modifier') {
                                    // sum up the modifier prices
                                    modTotal = modTotal + (modPrice * modQuantity);

                                    // consolidate the modifier descriptions
                                    if (j === 0) {
                                        modSummary = modItem.receipttext;
                                    } else {
                                        modSummary = modSummary + ", " + modItem.receipttext;
                                    }
                                }
                            }
                            // add the modifier summary and total
                            _nex.scanItems.addItem("*" + modSummary, modTotal);
                        }
                        // add the item to the scanItems object
                        _nex.scanItems.addItem(quantity + "-" + description, price * quantity);

                    }
                }

                // show the scan to pay div if enabled
                var scanPaymentEnabled = ((_nex.splashPhase.actions.hasOwnProperty("cardswipe") && _nex.splashPhase.actions.cardswipe.hasOwnProperty("generictenderid") && _nex.splashPhase.actions.cardswipe.generictenderid.length > 0) || (_nex.manager.theme.kiosk.PAYMENTPROFILE.TENDER.loyaltyflag === "true" || _nex.manager.theme.kiosk.PAYMENTPROFILE.TENDER.loyalty2flag === "true"));
                if (_nex.manager.theme.kiosk.PAYMENTPROFILE.hasOwnProperty("touchlessscantopay") &&
                    _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessscantopay === "true" && scanPaymentEnabled) {
                    // add a css helper for styling
                    var scanToPayDiv = $("#scan-to-pay-message");
                    if (scanToPayDiv.length > 0) {
                        scanToPayDiv.addClass("showing-scan-to-pay-message");
                        scanToPayDiv.empty();
                        // check kiosk text for an assigned message
                        scanToPayDiv.append(_nex.assets.theme.getTextAttribute("ORDER", "touchlessscantopay", "Scan Badge To Pay"));
                    }
                }
            }
        }
    };

    // This function is called once an item is weighed.
    self._itemWeightReceived = function (result) {
        _nex.log.logger.publish(true, "TemplateManager.js._itemWeightReceived enter");
        $("#ctrl-continue").removeClass("control-button-hidden");
        $("#clip-receipt").show();
        var errorPopup = $.extend(true, {}, _nex.assets.popupManager.errorPopup);
        if ((result.responseReceived) && (result.result === "0")) {
            if (_nex.ordering.buttons.length > 0) {
                // Call self.AddWeight once we receive a successful response from the scale.
                self.AddWeight(_nex.ordering.buttons[0].posid(), result.weight, result.uom);
            } else {
                console.error("EnableScale Failed! Weight modifier not found");
            }
        } else if (result.result === "1") {
            _nex.log.logger.publish(true, "TemplateManager.js._itemWeightReceived ERROR 1");
            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "weighitemtimeout", "Item not weighed, please place the item on the scale");
            _nex.assets.popupManager.showPopup(errorPopup);
        } else if (result.result === "2") {
            _nex.log.logger.publish(true, "TemplateManager.js._itemWeightReceived ERROR 2");
            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "weighitemerror", "Item not weighed, please place the item on the scale");
            _nex.assets.popupManager.showPopup(errorPopup);
        }
    };

    // Called once we receive a successful response from the scale.
    self.AddWeight = function (posid, weight, uom) {
        _nex.log.logger.publish(true, "TemplateManager.js.AddWeight enter");
        _nex.communication.send(new _nex.commands.AddWeight(posid, weight, uom), function (result) {
            if (_nex.kviReader && _nex.kviReader.jackedIn()) {
                // Update the order early rather than waiting for the global ADDTOORDERRESPONSE listener to do it so we can get at the current items price.
                _nex.orderManager.currentOrder.update(result.ORDER);
                console.log(result.ORDER);
                var currentItem = _nex.orderManager.currentOrder.currentItem();
                if (currentItem && currentItem.hasOwnProperty("amountdue")) {
                    var priceString = currency.formatAsDollars(itemFormatting.getPrice(currentItem), true);
                    self._accounceWeight(posid, weight, uom, priceString, function () {
                        _nex.log.logger.publish(true, "TemplateManager.js.AddWeight KVI exit");
                        if (_nex.ordering.currentMenu.continuemenu) {
                            _nex.ordering.loadMenu(Number(_nex.ordering.currentMenu.continuemenu));
                        }
                        else {
                            _nex.ordering.loadMenu(_nex.ordering.findOrderReview());
                        }
                    });
                } else {
                    console.log("error getting at current item");
                }
            } else {
                _nex.log.logger.publish(true, "TemplateManager.js.AddWeight exit");
                if (_nex.ordering.currentMenu.continuemenu) {
                    _nex.ordering.loadMenu(Number(_nex.ordering.currentMenu.continuemenu));
                }
                else {
                    _nex.ordering.loadMenu(_nex.ordering.findOrderReview());
                }
            }
        }, "ADDTOORDERRESPONSE");
    };

    // Accounces how much the item weighs. 
    self._accounceWeight = function (posid, weight, uom, priceString, callback) {
        _nex.log.logger.publish(true, "TemplateManager.js._accountWeight enter");
        var units = new Array(1);
        units[0] = "pounds"; // If the C# enum is given more values, this will need to be updated as well. There is only one unit right now... Pounds.
        var unitsSpoken = _nex.assets.theme.getTextAttribute("ORDER", "defaultweight", "pounds");
        try {
            unitsSpoken = units[uom];
        } catch (e) {
            console.log("Unknown unit encountered " + uom);
        }
        var messagePopup = $.extend(true, {}, _nex.assets.popupManager.messagePopup);
        var messageTemplate = _nex.assets.theme.getTextAttribute("ORDER", "kviweight", "This item weighs {0} " + unitsSpoken + " and costs {1}");
       

        var message = messageTemplate.replace("{0}", weight);
        message = message.replace("{1}", priceString);
        messagePopup.message = message; 
        _nex.assets.popupManager.showPopup(messagePopup, function () {
            callback();
        }, 7000); // Give the user time to hear the message.
    };

    //handle upc override button clicked
    self.upcOverride = function ($btnUpcOverride) {

        if ($btnUpcOverride === null || $btnUpcOverride === undefined) return;

        $btnUpcOverride.click(function () {
            var popup = $.extend(true, {}, _nex.assets.popupManager.upcpadPopup);
            popup.buttons[0].clickEvent = "_nex.assets.templateManager.addUpcOverrideItem()";
            popup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanoverride", "Please enter a upc code");
            _nex.assets.popupManager.showPopup(popup);
            _nex.keyboard.numpad.bindKeys();
        });
    };

    self.addUpcOverrideItem = function () {
        var upc = _nex.keyboard.numpad.data;
        self.addItemBarcode(upc);
    };

    self.itemLookupCallback = function (result) {
        //callback fired. no longer pending the item lookup. control buttons can now fire. 
        if (_nex.context === "UX") {
            _nex.ordering.pending = false;
            $("#ctrl-back").prop('disabled', false);
            $("#ctrl-continue").prop('disabled', false);
        }

        var errorPopup = $.extend(true, {}, _nex.assets.popupManager.errorPopup);

        if (!result.responseReceived) {
            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanitems", "An error occured during scanning. Please scan again");
            _nex.assets.popupManager.showPopup(errorPopup);
            console.log("No response received from server after scan.");
            self._pendingScan = false;
        }

        // check if touchless kiosk setting is enabled
        var touchlessScanToPay = (_nex.manager.theme.kiosk.PAYMENTPROFILE.hasOwnProperty("touchlessscantopay") &&
             _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessscantopay === "true");
        // if touchless is enabled, and the scanned item was not valid, check for a badge scan
        if (_nex.context === "UX" && touchlessScanToPay && result.ITEM === undefined) {
            _nex.log.logger.publish(true, "TemplateManager.js.itemLookupCallback: Touchless scan to pay is enabled. Checking for badge scan");
            self.scanToPayAccountIsValid(self._scannedCode, function (accountScanIsValid) {
                if (accountScanIsValid) {
                    _nex.log.logger.publish(true, "TemplateManager.js.itemLookupCallback: Touchless scan to pay is enabled. Valid badge was scanned");
                    // reset scan to pay auto attempt flag
                    if (_nex.manager.theme.kiosk.PAYMENTPROFILE.hasOwnProperty("touchlessautoappliedonce") && _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessautoappliedonce === "true") {
                        _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessautoappliedonce = "false";
                    }
                    // reset global variables
                    self._pendingScan = false;
                    self._scannedCode = null;
                    // go to payment if skip order review setting is enabled
                    if (_nex.ordering) {
                        _nex.ordering.stopNudge();

                        // check if the touchless kiosk skip order review setting is enabled
                        var touchlessSkipOrderReviewEnabled = (_nex.manager.theme.kiosk.PAYMENTPROFILE.hasOwnProperty("touchlessskiporderreview") &&
                             _nex.manager.theme.kiosk.PAYMENTPROFILE.touchlessskiporderreview === "true");

                        if (touchlessSkipOrderReviewEnabled && _nex.ordering.order.ITEM.length > 0) {
                            _nex.log.logger.publish(true, "TemplateManager.js.itemLookupCallback: Touchless scan to pay is enabled. Skip order review enabled. Going directly to payment");
                            // reset the skip calculate totals flag
                            _nex.payment.skipCalculateTotal = false;
                            _nex.ordering.gotoPayment();
                        }
                        else if (_nex.ordering.order.ITEM.length === 0) {
                            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "touchlessnoitemsfound", "No items found. Please scan an item or select Back");
                            _nex.assets.popupManager.showPopup(errorPopup);
                            _nex.log.logger.publish(true, "TemplateManager.js.itemLookupCallback: Touchless scan to pay is enabled. No items are on the order. The user will not be directed to the next menu.");
                        }
                        else {
                            _nex.log.logger.publish(true, "TemplateManager.js.itemLookupCallback: Touchless scan to pay is enabled. Going to next menu");
                            _nex.ordering.gotoNextMenu();
                        }
                    }
                }
                else {
                    // touchless scan cannot be executed, process the item results per usual
                    _nex.log.logger.publish(true, "TemplateManager.js.itemLookupCallback: Touchless scan to pay is enabled. No account found on scan");
                    self.handleItemLookupResults(result, errorPopup);
                }
            });
        }
        else {
            // nothing to do with touchless, process the item results per usual
            self.handleItemLookupResults(result, errorPopup);
        }
    };

    self.handleItemLookupResults = function (result, errorPopup) {
        _nex.log.logger.publish(true, "TemplateManager.js.handleItemLookupResults: Processing results of scan");
        if (result.ITEM === undefined) {
            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanitems", "Item not recognized. Please scan again");
            _nex.assets.popupManager.showPopup(errorPopup, function () {
                self._pendingScan = false; // do not allow another scan to occur until the popup is closed
            });
            console.log("Server response - Item Undefined.");
        } else if (result.responseReceived) {
            self._pendingScan = false;
            // Convert To items to array to handle single item returns. 
            var items = [];
            if (result.ITEM instanceof Array) {
                items = result.ITEM;
            } else {
                items.push(result.ITEM);
            }
            // Check to make sure the item is available and that the first item on the order is and Item not a Modifier
            var available = true;
            for (var i = 0; i < items.length ; i++) {

                if (items[i].DETAIL.itemtype !== "Item" & i === 0) {
                    errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanitems", "Item not recognized. Please scan again");
                    _nex.assets.popupManager.showPopup(errorPopup);
                    console.log("The first item on the scan is not an ITEM - POSID: " + items[i].posid);
                    return undefined;
                }

                //available = _nex.assets.theme.itemIsAvailable(items[i].posid);
                available = _nex.assets.theme.itemIsAvailableXml(items[i]);
                if (available === false) {
                    errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanitems", "Item not recognized. Please scan again");
                    _nex.assets.popupManager.showPopup(errorPopup);
                    console.log("Item unavailable on scanned barcode - POSID: " + items[i].posid);
                    return undefined;
                }
            }

            if (items.length > 0) {
                self.processScan(items, 0);
            }

            return result;
        }
        else {
            return undefined;
        }
    };

    self.orderLookupCallback = function (result) {
        var errorPopup = $.extend(true, {}, _nex.assets.popupManager.errorPopup);

        if (!result.responseReceived) {
            _nex.orderManager.currentOrder.linkedOrders.pop(); // remove the order that was scanned
            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanitems", "An error occured during scanning. Please scan again");
            _nex.assets.popupManager.showPopup(errorPopup);
            console.log("No response received from server after scan.");
            self._pendingScan = false;
        }

        if (!result.ORDER) {
            _nex.orderManager.currentOrder.linkedOrders.pop(); // remove the order that was scanned
            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanitems", "Order not recognized. Please scan again");
            _nex.assets.popupManager.showPopup(errorPopup, function () {
                self._pendingScan = false; // do not allow another scan to occur until the popup is closed
            });
            console.log("Server response - Order Undefined.");

        } else if (result.responseReceived) {

            var items = [];

            if (result.ORDER.ITEM instanceof Array) {
                for (var i = 0; i < result.ORDER.ITEM.length; i++) {

                    if (result.ORDER.ITEM[i].ITEM) {
                  
                        var syncQtyAttr = null;
                        if (result.ORDER.ITEM[i].hasOwnProperty("syncqty")) {
                            syncQtyAttr = result.ORDER.ITEM[i].syncqty;
                        }
                      
                        if (result.ORDER.ITEM[i].ITEM instanceof Array) {
                            for (p = 0; p < result.ORDER.ITEM[i].ITEM.length; p++) {
                                if (!(syncQtyAttr && syncQtyAttr.toLowerCase() === 'true')) {
                                    result.ORDER.ITEM[i].ITEM[p].quantity = 1;
                                }
                                items.push(result.ORDER.ITEM[i].ITEM[p])
                            }
                        }
                        else {
                            if (!(syncQtyAttr && syncQtyAttr.toLowerCase() === 'true')) {                            
                                result.ORDER.ITEM[i].ITEM.quantity = 1;
                            }
                            items.push(result.ORDER.ITEM[i].ITEM)
                        }
                    }
                    items.push(result.ORDER.ITEM[i]);
                }
            }
            else {
                items.push(result.ORDER.ITEM);
            }

            // variables for modifier consolidation
            var modSummary = "";
            var modTotal = 0.0;
            var addConsolidatedMods = false;

            for (var i = _nex.scanItems.items().length; i < items.length; i++) {
                var price = items[i].price;
                var description = items[i].receipttext;
                var quantity = items[i].quantity;

                if (_nex.kviReader && _nex.kviReader.jackedIn()) {
                    // if kvi mode is active, add the items and modifiers individually, so the customer can hear the descriptions and prices individually
                    if (items[i].itemtype === 'Modifier') {
                        var amountdue = items[i].amountdue;
                        _nex.scanItems.addItem("*" + description, amountdue);
                    }
                    else {
                        _nex.scanItems.addItem(quantity + "-" + description, price * quantity);
                    }

                    var messagePopup = $.extend(true, {}, _nex.assets.popupManager.messagePopup);
                    var messageTemplate = _nex.assets.theme.getTextAttribute("ORDER", "kvibarcode", "Item scanned: {0} " + " for " + " {1}");

                    var message = messageTemplate.replace("{0}", description);
                    message = message.replace("{1}", "$" + price);
                    messagePopup.message = message;
                    _nex.assets.popupManager.showPopup(messagePopup, function () {
                        _nex.kviReader.rebind();
                        $("#scan-current-item-prompt").focus();
                    }, 7000); // Give the user time to hear the message.
                } else {
                    // kvi is inactive. consolidate the item modifiers to clean up the Scan Items template display
                    if (items[i].itemtype.toLowerCase() === 'modifier') {
                        var modItem = items[i];
                        var modPrice = modItem.price;
                        var modQuantity = modItem.quantity;

                        // sum up the modifier prices
                        modTotal = modTotal + (modPrice * modQuantity);

                        // consolidate the modifier descriptions
                        if (modSummary === "") {
                            modSummary = modItem.receipttext;
                        } else {
                            modSummary = modSummary + ", " + modItem.receipttext;
                        }

                        // flag to add the modifiers before moving to the next item
                        addConsolidatedMods = true;
                    }
                    else {
                        // if modifier consolidation is complete and they can be added
                        if (addConsolidatedMods) {
                            // add the modifier summary and total
                            _nex.scanItems.addItem("*" + modSummary, modTotal);

                            // reset the modifier variables
                            modSummary = "";
                            modTotal = 0.0;
                            addConsolidatedMods = false;
                        }
                        // add the item to the scanItems object
                        _nex.scanItems.addItem(quantity + "-" + description, price * quantity);
                    }
                }
            }

            _nex.ordering.order.update(result.ORDER);

            if (_nex.ordering.orderUpdated) {
                _nex.ordering.orderUpdated();
            }

            _nex.ordering.updateReceipt();

            // display a popup that the order has been added to the order
            var messagePopup = $.extend(true, {}, _nex.assets.popupManager.messagePopup);
            var message = _nex.assets.theme.getTextAttribute("ORDER", "scanorderlookupsuccess", "Order has been added. Scan next barcode.");
            messagePopup.message = message;
            _nex.assets.popupManager.showPopup(messagePopup, function () {
                self._pendingScan = false;
            });


            return result;
        }
        return undefined;
    };

    self.allowItemScan = function (template, menu) {
        var allowScanning = false; //default to not allow
        try{
            var templateName = "";
            if (template.classname) {
                templateName = template.classname;
            }
            switch (templateName.toLowerCase())
            {
                case "orderreview":
                case "order review":
                case "weighitem":
                    allowScanning = true;//always allow on order review and weight (mimic flash)
                    break;
                case "": //to mimic flash...if a template doesn't have a class it is allowed to scan as long as it doesn't have an unsupported button
                case "select1ofn":
                case "select1ofnintegrated":
                case "selectmanyofnintegrated":
                case "selectmanyofnintegratedflavor":
                case "selectmanyofn":
                case "selectoneupsell":
                    {
                        allowScanning = true;
                        if (_nex.ordering && _nex.ordering.buttons) {
                            for (var m = 0; m < _nex.ordering.buttons.length; m++) {
                                var buttonType = _nex.ordering.buttons[m].name;
                                switch (buttonType.toUpperCase()) {
                                    case "SELECTONEMODIFIER":
                                    case "SELECTMANYMODIFIER":
                                    case "LESSMORE":
                                    case "SELECTNND":
                                    case "SELECTNNL":
                                    case "SELECTNLN":
                                    case "SELECTNE":
                                    case "SELECTOTHER":
                                    case "SELECTMODIFIERPOPUP":
                                        {
                                            allowScanning = false;
                                            break;
                                        }
                                    case "SELECTONEQUANTITY":
                                        {
                                            if (_nex.ordering.buttons[m].item && _nex.ordering.buttons[m].item.DETAIL) {
                                                allowScanning = (_nex.ordering.buttons[m].item.DETAIL.itemtype.toUpperCase() === "ITEM");
                                            }
                                            break;
                                        }
                                }
                            }
                        }
                        break;
                    }
                case "pager":
                case "smsprompt":
                case "ageverification":
                case "buffet":
                case "buffetreservation":
                default:
                    allowScanning = false;
            }
        }
        catch (e) {
            _nex.log.logger.publishError(e);
        }
        return allowScanning;
    };
    //callback called after bar code is read by barcode listener or after manual upc entry via pinpad. 
    self.addItemBarcode = function (upc) {

        // Re-initialize the order timer.
        if (_nex.utility.orderTimer) {
            _nex.utility.orderTimer.restart();
        }

        if (!self._pendingScan) {
            self._pendingScan = true;

            var prefixAvailable = false;
            var prefix = "";
            
            var barcode = _nex.assets.theme.system.BARCODE;
            if (barcode && barcode.orderidprefix) {
                prefix = barcode.orderidprefix;
                prefixAvailable = prefix !== "";
            }

            var barCodeOrderNumber = (barcode && barcode.barcodeordernumber && barcode.barcodeordernumber === "true");
            var barCodeOrderId = (barcode && barcode.barcodeorderid && barcode.barcodeorderid === "true");

            var thirdParty = (_nex.context === "UX" && _nex.manager.theme.lastUpdate.THEMES.POS.thirdparty.toLowerCase() === "true");
            var doItemLookup = false;

            if (barcode.useprefixfororderlookup === undefined || barcode.useprefixfororderlookup.toLowerCase() === "true") {
                if (prefixAvailable && upc.startsWith(prefix)) {
                    var lookupTerm = upc.replace(new RegExp("^" + prefix), '');
                    self.orderLookup(lookupTerm);
                }
                else {
                    doItemLookup = true;
                } 
            }
            else {
                //do an item lookup instead of an order if 3rd party pos and the upc looks like a upc and not a order id/number
                //using a UPC standard of an 8 digit minimum. assume anthing over 7 digits is a UPC and can't possibly be an order id
                if (thirdParty && upc.length > 7 && barCodeOrderNumber && !barCodeOrderId) {
                    doItemLookup = true;
                }
                else {
                    self.orderLookup(upc);
                }
            }

            if (doItemLookup) {
                if (_nex.context === "UX") {
                    _nex.ordering.pending = true;
                    $("#ctrl-back").prop('disabled', true);
                    $("#ctrl-continue").prop('disabled', true);
                }

                self._scannedCode = upc;
                _nex.communication.send(new _nex.commands.ItemLookup(2, upc, "ItemLookup"), self.itemLookupCallback, "ITEMLOOKUPRESPONSE");
            }

        }
    };

    self.orderLookup = function (orderId) {
        var alreadyOnOrder = -1;
        if (!_nex.orderManager.currentOrder.linkedOrders) {
            _nex.orderManager.currentOrder.linkedOrders = [];
        }
        else
        {
            alreadyOnOrder = $.inArray(orderId, _nex.orderManager.currentOrder.linkedOrders);
        }

        if (alreadyOnOrder === -1) {
            _nex.orderManager.currentOrder.linkedOrders.push(orderId);
            _nex.communication.send(new _nex.commands.OrderLookup("", "OrderId", orderId, false, true), self.orderLookupCallback, "ORDERLOOKUPRESPONSE");
        } else {
            self._pendingScan = false;
            // display an error 
            var errorPopup = $.extend(true, {}, _nex.assets.popupManager.errorPopup);
            errorPopup.message = _nex.assets.theme.getTextAttribute("ORDER", "scanorderalreadyexists", "These items have already been added to the order.");
            _nex.assets.popupManager.showPopup(errorPopup);
        }
    };

    self.processScan = function (items, i) {

        var price = items[i].price;
        var description = _nex.assets.theme.itemTextByType(items[i], "RECEIPTTEXT");
        _nex.ordering.addToOrder(items[i].posid, undefined, undefined, undefined, function () {
            if (_nex.scanItems) {
                _nex.scanItems.addItem("1-" + description, price);
            }

            if (_nex.kviReader && _nex.kviReader.jackedIn()) {
                var messagePopup = $.extend(true, {}, _nex.assets.popupManager.messagePopup);
                var messageTemplate = _nex.assets.theme.getTextAttribute("ORDER", "kvibarcode", "Item scanned: {0} " + " for " + " {1}");

                var message = messageTemplate.replace("{0}", description);
                message = message.replace("{1}", "$" + price);
                messagePopup.message = message;
                _nex.assets.popupManager.showPopup(messagePopup, function () {
                    _nex.kviReader.rebind();
                    $("#scan-current-item-prompt").focus();
                }, 7000); // Give the user time to hear the message.
            }

            i++;
            if (i < items.length) {
                window.setTimeout(function () {
                    self.processScan(items, i);
                }, 0);
            }
            else {
                if (_nex.assets.templateManager.isOrderReview(_nex.ordering.currentMenu.template)) {
                    //jump back to order review if the scan happened here.
                    //this is to force PFM to execute as well as order consolidation/combos
                    window.setTimeout(function () {
                        _nex.ordering.gotoOrderReview(); //jump back to order review
                    }, 0);
                }
            }
        }, true, price, description);
    };

    self.scanToPayAccountIsValid = function (scannedCode, callback) {
        try {
            var cardSwipeActionGenericTenderId = "";

            // if a generic tender is selected for the scan at splash action, validate the guest account. else, validate as loyalty
            if (_nex.splashPhase.actions.hasOwnProperty("cardswipe") && _nex.splashPhase.actions.cardswipe.hasOwnProperty("generictenderid") && _nex.splashPhase.actions.cardswipe.generictenderid.length > 0) {
                cardSwipeActionGenericTenderId = _nex.splashPhase.actions.cardswipe.generictenderid;
                _nex.log.logger.publish(true, "TemplateManager.js.scanToPayAccountIsValid: Splash action cardswipe generic tender id: " + cardSwipeActionGenericTenderId + ". Performing a guest account inquiry");
                self.validateGuestAccount(scannedCode, cardSwipeActionGenericTenderId, function (validGuestAccount) {
                    callback(validGuestAccount);
                });
            }
            else {
                _nex.log.logger.publish(true, "TemplateManager.js.scanToPayAccountIsValid: Splash action cardswipe generic tender id is not set. Performing a loyalty account inquiry");
                var loyaltyEnabled = (_nex.manager.theme.kiosk.PAYMENTPROFILE.TENDER.loyaltyflag === "true" || _nex.manager.theme.kiosk.PAYMENTPROFILE.TENDER.loyalty2flag === "true");
                if (loyaltyEnabled) {
                    self.validateLoyaltyAccount(scannedCode, function (validLoyaltyAccount) {
                        if (validLoyaltyAccount) {
                            // get the tendertype and configuration
                            var tenderType = _nex.splashPhase.swipeToStartAction.tenderType;
                            var tenderConfig = _nex.assets.theme.getLoyaltyTenderByType(tenderType);

                            // make sure the loyalty tender config has preauth enabled and preauthandpay disabled
                            if (tenderConfig.preauth === "true" && tenderConfig.preauthandpay === "false") {
                                callback(true);
                            }
                            else {
                                _nex.log.logger.publish(true, "TemplateManager.js.scanToPayAccountIsValid: Loyalty tender configuration is incorrect for use with Touchless scanning");
                                callback(false);
                            }
                        }
                        else {
                            callback(false);
                        }
                    });
                }
                else {
                    _nex.log.logger.publish(true, "TemplateManager.js.scanToPayAccountIsValid: Loyalty tender is not enabled in the payment profile");
                    callback(false);
                }
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
            callback(false);
        }
    };

    self.validateGuestAccount = function (scannedCode, cardSwipeActionGenericTenderId, callback) {
        try {
            // if a guest inquiry has not already been performed, validate the scanned code with a new inquiry
            if (!_nex.guestManager || (_nex.guestManager.guestInquiry.card === "") || (scannedCode !== _nex.guestManager.guestInquiry.card)) {
                _nex.log.logger.publish(true, "TemplateManager.js.validateGuestAccount: Guest not found. Performing a guest inquiry");

                _nex.guestManager.guestInquiry.card = scannedCode;

                // load the tender info if it is missing
                if ((_nex.guestManager.guestInquiry.paymentTypeId === "" || _nex.guestManager.guestInquiry.guestAccountLocalTypeId === "") && cardSwipeActionGenericTenderId.length > 0) {
                    var genericTender = _nex.assets.theme.getGenericTenderByType("generictender" + cardSwipeActionGenericTenderId);

                    if (genericTender && genericTender.hasOwnProperty("type") && genericTender.type.length > 0) {
                        _nex.guestManager.guestInquiry.loadTenderInfo(genericTender.type);
                    }
                    else {
                        // generic tender by type could not be found
                        _nex.log.logger.publish(true, "TemplateManager.js.validateGuestAccount: The generic tender type could not be found. Unable to load the tender");
                        callback(false);
                    }
                }

                _nex.guestManager.guestInquiry.execute("", scannedCode, function (isValidAccount) {
                    if (isValidAccount) {
                        _nex.log.logger.publish(true, "TemplateManager.js.validateGuestAccount: Guest inquiry returned valid");
                        callback(true);
                    }
                    else {
                        _nex.log.logger.publish(true, "TemplateManager.js.validateGuestAccount: Guest inquiry returned invalid");
                        _nex.guestManager.guestInquiry.card = "";
                        callback(false);
                    }
                });
            }
            else if (scannedCode === _nex.guestManager.guestInquiry.card) {
                // if a guest inquiry has been performed, check for a match with the scanned code
                _nex.log.logger.publish(true, "TemplateManager.js.validateGuestAccount: Current guest account matches badge scan");
                callback(true);
            }
            else {
                _nex.log.logger.publish(true, "TemplateManager.js.validateGuestAccount: Guest inquiry was not performed");
                callback(false);
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
            callback(false);
        }
    };

    self.validateLoyaltyAccount = function (scannedCode, callback) {
        try {
            // if a loyalty inquiry has not already been performed, validate the scanned code with a new inquiry
            if (!_nex.orderManager.currentOrder.loyaltyResponse || (_nex.orderManager.currentOrder.loyaltyResponse.number === "") || (scannedCode !== _nex.orderManager.currentOrder.loyaltyResponse.number)) {
                _nex.log.logger.publish(true, "TemplateManager.js.validateLoyaltyAccount: Guest not found. Performing a loyalty inquiry");

                _nex.splashPhase.swipeToStartAction.validateLoyalty(scannedCode, function (isValidAccount, loyaltyResponse) {
                    var tenderType = _nex.splashPhase.swipeToStartAction.tenderType;
                    var tenderConfig = _nex.assets.theme.getLoyaltyTenderByType(tenderType);
                    if (isValidAccount) {
                        _nex.log.logger.publish(true, "TemplateManager.js.validateLoyaltyAccount: Loyalty inquiry returned valid");
                        if (loyaltyResponse) {
                            _nex.orderManager.currentOrder.loyaltyResponse = loyaltyResponse;
                            _nex.orderManager.currentOrder.loyaltyResponse.autoTried = false;
                            callback(true);
                        }
                        else {
                            _nex.log.logger.publish(true, "TemplateManager.js.validateLoyaltyAccount: Loyalty inquiry response was null or undefined");
                            callback(false);
                        }
                    }
                    else {
                        _nex.log.logger.publish(true, "TemplateManager.js.validateLoyaltyAccount: Loyalty inquiry returned invalid");
                        callback(false);
                    }
                });
            }
            else if (scannedCode === _nex.orderManager.currentOrder.loyaltyResponse.number) {
                // if a loyalty inquiry has been performed, check for a match with the scanned code
                _nex.log.logger.publish(true, "TemplateManager.js.validateLoyaltyAccount: Current loyalty account matches badge scan");
                callback(true);
            }
            else {
                _nex.log.logger.publish(true, "TemplateManager.js.validateLoyaltyAccount: Loyalty inquiry was not performed");
                callback(false);
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
            callback(false);
        }
    };
}
/*
 * Theme
 * @constructor
 */
function Theme(themeId, themeMediaPath) {
    var self = this;
    var NO_ATTRIBUTE = "No Item";

    self.menus = null;
    self.items = null;
    self.times = null;
    self.system = null;
    self.id = themeId || null;
    self.kioskText = null;
    self.priceLevels = null;
    self.paymentProfile = null;
    self.filter = new FilterCriteria();
    self.consolidate = false;
    self.baseThemeFolderUri = ""; // used with Mobile App for the Base Theme Folder
    self.mediaRootUri = themeMediaPath || ""; // default downloads the media from the host website
    self.productThemeId = null; // used with product theme configuration
    self.productThemePathUri = null; // used with product theme configuration
    self.ispaymenthosted = false;   // used with hosted payment solution
    self.hostedpaymentsolution = "";// used with hosted payment solution
    self.alcoholLimit = 2; // get from system
    self.quantityLimit = 9; // get from self.system
    self.itemRank = null;
    self.loaded = function () { };
    self.voiceoversEnabled = false;
    self.splashVoiceover = "";

    self.load = function (callback) {
        if (_nex.context === 'mobileApp' && !inPreviewer()) {
            self.loadMenu(callback, _iorderfast.mobileAppMenuData);

            if (_iorderfast.previousOrders.isEnabled()) {
                window.ReactNativeWebView.postMessage(JSON.stringify({ command: "SHOW_PREVORDER_BUTTON" }));
            }

        }
        else {
            _iorderfast.command.send(new loadMenuCmd(), function (data) {
                var result = JSON.parse(data);
                self.loadMenu(callback, result);
            });
        }
    };

    self.loadMenu = function (callback, result) {
        console.log("menu download complete");
        if (result.success === "true") {
            self.id = result.SYSTEM.themeid;
            if (_nex.context === 'mobileApp' && inPreviewer()) {
                self.id = _iorderfast.mobileAppThemeId;
            }
            self.system = result.SYSTEM;
            //add store id for consistency with UX
            self.system.storeid = _iorderfast.loc.id;
            // store the menus/items to be use
            if (typeof isOrderInStore !== 'undefined' && isOrderInStore === true) {
                self.dayparts = undefined;
                self.menus = undefined;
                self.items = undefined;
                self.times = undefined;
            }
            else {
                self.dayparts = result.DAYPARTS.DAYPART;
                self.menus = result.MENUS.MENU;
                self.items = result.ITEMS.ITEM;
                self.times = result.TIME;
            }                
            self.kioskText = result.KIOSKTEXT;
            self.priceLevels = result.PRICELEVELS;
            self.paymentProfile = result.PAYMENTPROFILE;

            if (result.hasOwnProperty("PAYPALCLIENTID")) {
                _nex.log.logger.publish(true, "PAYPALCLIENTID: " + result.PAYPALCLIENTID + " email: " + _iorderfast.customer.email());
                _iorderfast.settings.paypal.clientId = result.PAYPALCLIENTID;
            }

            if (_iorderfast.settings.paypal.clientId !== null && !inPreviewer()) {
                _nex.log.logger.publish(true, "PAYPALCLIENTID: " + _iorderfast.settings.paypal.clientId + " email: " + _iorderfast.customer.email());
                var script = document.createElement('script');
                var clientId = _iorderfast.settings.paypal.clientId !== "" ? _iorderfast.settings.paypal.clientId : "";
                // TODO: Update currency code to work with multiple currencies
                var url = 'https://www.paypal.com/sdk/js?client-id=' + clientId + '&currency=USD&disable-funding=credit,card';
                _nex.log.logger.publish(true, "PayPal SDK URL: " + url + " email: " + _iorderfast.customer.email());
                try {
                    script.setAttribute('src', url);
                    document.head.appendChild(script);
                    _nex.log.logger.publish(true, "PayPal SDK Loaded - " + _iorderfast.customer.email());
                } catch (error) {
                    _nex.log.logger.publishError(error);
                }
            }

            _iorderfast.assets.phaseManager = new PhaseManager();
            _iorderfast.assets.phaseManager.loadTheme(result.THEME.PHASE);

            _iorderfast.assets.templateManager = new TemplateManager(result.TEMPLATES);

            // set limits
            if (self.system.hasOwnProperty('quantitylimit')) {
                self.quantityLimit = Number(self.system.quantitylimit);
            }

            if (self.system.hasOwnProperty('alcohollimit')) {
                self.alcoholLimit = Number(self.system.alcohollimit);
            }

            if (self.system.hasOwnProperty('consolidate')) {
                self.consolidate = (self.system.consolidate.toLowerCase() === "true");
            }

            if (result.hasOwnProperty("basethemefolderpath")) {
                self.baseThemeFolderUri = result.basethemefolderpath;
            }

            if (result.hasOwnProperty("productthemeid") && result.productthemeid) {
                self.productThemeId = result.productthemeid;
                _nex.log.logger.publish(true, 'Product level theme ' + self.productThemeId + ' is in use.');
            }

            if (result.hasOwnProperty("productthemepath") && result.productthemeid) {
                self.productThemePathUri = result.productthemepath;
                if ((_nex.context !== 'UX' && _nex.context !== 'mobileApp') || (_nex.context === 'mobileApp' && self.baseThemeFolderUri === '')) {
                    var filePath = self.productThemePathUri + "/media/html/css/kiosk.css";
                    filePath = filePath.replace("//media", "/media");
                    $("link[href$='kiosk.css']").attr('href', filePath);
                }
            }

            if (result.hasOwnProperty("ispaymenthosted") && result.ispaymenthosted) {
                self.ispaymenthosted = result.ispaymenthosted;
            }

            if (result.hasOwnProperty("hostedpaymentsolution") && result.hostedpaymentsolution) {
                self.hostedpaymentsolution = result.hostedpaymentsolution;
            }

            if (result.hasOwnProperty("thememediapath")) {
                self.mediaRootUri = result.thememediapath;
            }

            if (result.hasOwnProperty("ITEMRANK")) {
                self.itemRank = result.ITEMRANK;
            }

            // popup need to be loaded before calling the loaded method since popup could be used within the method
            _iorderfast.assets.popupManager = new PopupManager(result.THEME.POPUPS, function () {
                $(document).trigger("themeLoaded");
                self.loaded();

                if (_nex.context === 'mobileApp') {
                    if (callback !== undefined) {
                        callback(result);
                    }
                }
                else {
                    // request previous orders
                    _iorderfast.previousOrders.request(function (success) {
                        // return regardless if loading of previous orders was successful
                        if (callback !== undefined) {
                            callback(result);
                        }
                    });
                }
            });

        } else {
            // todo: what is displayed if the menu fails to download? retry button?
        }
    };

    self.loadKioskText = function (callback) {
        if (_nex.context === 'mobileApp') {
            self.loadKioskTextData(callback, _iorderfast.mobileAppKioskTextSplashData);
        }
        else {
            _iorderfast.command.send(new loadKioskTextSplashCmd(), function (data) {
                var result = JSON.parse(data);
                self.loadKioskTextData(callback, result);
            });
        }
    };

    self.loadKioskTextData = function (callback, result) {
        console.log("kioskText download complete");
        if (result.success === "true") {
            self.kioskText = result.KIOSKTEXT;

            if (callback !== undefined) {
                callback(result);
            }
        }
    };

    self.isDayPartActive = function (daypart) {
        // If a daypart is undefined or empty string, it is active.
        if (!daypart) {
            return true;
        }
        var active = false;
        try {
            if (self.dayparts !== null) {
                for (var i = 0; (i < self.dayparts.length) && (!active) ; i++) {
                    if (daypart.toLowerCase() == self.dayparts[i].name.toLowerCase()) {
                        active = true;
                    }
                }
            }
        } catch (ex) {
            active = true;
        }
        return active;
    };

    self.itemByPosid = function (posid) {

        var item = null;
        for (var i = 0; ((i < self.items.length) && (item === null)); i++) {

            //Check to make sure the button has text. We don't want blank buttons displaying
            //-We made a change to MyNEXTEP to prevent them from making it through, so this is just a precaution
            var buttonText = "";

            // get the active language button text for the item
            if (self.items[i].BUTTONTEXT) {
                buttonText = self.items[i].BUTTONTEXT.buttontext;
            }
            else if (self.items[i].TEXT && self.items[i].TEXT.BUTTONTEXT) {
                buttonText = self.items[i].TEXT.BUTTONTEXT.buttontext;
            }

            if (self.items[i].posid === posid && (buttonText != "")) {
                item = $.extend(true, {}, self.items[i]); //clone item
            }
        }

        return item;
    };

    self.getItemNo = function (posid) {
        console.debug("getItemNo " + posid);
        if (!posid) {
            return null;
        }
        var posidno = self.getPosidNo(posid);
        return self.itemByPosid(posidno);
    };

    self.getPosidNo = function (posid) {
        console.debug("getPosidNo " + posid);
        if (!posid) {
            return "";
        }

        // Default to the item with a -NO at the end.
        var result = posid + "-NO";
        var item = self.itemByPosid(posid);

        // Allow an override with a special attribute to be any other POSID.
        var noItem = self.findItemAttribute(item, NO_ATTRIBUTE);
        if (noItem) {
            //console.debug("Found a no item override for " + posid);
            result = noItem.value;
        } else {
            //console.debug("Did not find a no item override for " + posid);
        }
        return result;
    };

    self.isNoItem = function (posid) {
        console.debug("isNoItem " + posid);
        if (!posid) {
            return false;
        }
        var item = self.itemByPosid(posid);
        return self.isNoItemCheck(item, posid);
    };

    self.isNoItemCheck = function (item, posid) {
        console.debug("isNoItemCheck " + posid);
        var result = false;
        var noItem = self.findItemAttribute(item, NO_ATTRIBUTE);
        if (noItem) {
            result = true;
        } else if (posid && posid.toLowerCase().indexOf("-no") !== -1) {
            result = true;
        }
        return result;
    };

    // Returns the price assigned to an for a specific price level. If the price level
    // does not exist the default price of the item will be returned
    self.itemPrice = function (item, priceLevel) {
        if (!item) {
            return 0;
        }
        var price = item.price;

        try {
            //check if a price level override is set at the order level.
            //if it is then use that price for all items on the order
            var overridePriceSet = false;
            if (_nex.context === "UX") {
                if (!_nex.isDMD() && !(_nex.assets.phaseManager.currentPhase === _nex.assets.phaseManager.phaseType.SPLASH) && _nex.orderManager.currentOrder.overridePriceLevel && _nex.orderManager.currentOrder.overridePriceLevel.length > 0) {
                    if (item.hasOwnProperty("PRICELEVEL")) {
                        var priceLevelObj = self.findPriceLevel(item, _nex.orderManager.currentOrder.overridePriceLevel);
                        if (priceLevelObj !== null) {
                            price = priceLevelObj.price;
                            overridePriceSet = true;
                        }
                    }
                }
            } else {
                if (_iorderfast.ordering.overridePriceLevel && _iorderfast.ordering.overridePriceLevel.length > 0) {
                    if (item.hasOwnProperty("PRICELEVEL")) {
                        var priceLevelObj = self.findPriceLevel(item, _iorderfast.ordering.overridePriceLevel);
                        if (priceLevelObj !== null) {
                            price = priceLevelObj.price;
                            overridePriceSet = true;
                        }
                    }
                }
            }
        

            if (!overridePriceSet && (priceLevel !== undefined) && (priceLevel.length > 0)) {
                if (item.hasOwnProperty("PRICELEVEL")) {
                    var priceLevelObj = self.findPriceLevel(item, priceLevel);
                    if (priceLevelObj !== null) {
                        price = priceLevelObj.price;
                    }
                }
            }
            return price;
        } catch (e) {
            _nex.log.logger.publishError(e);
            return price;
        }
    };

    self.findPriceLevel = function (item, priceLevel) {

        var priceLevelObj = null;
        if (item.hasOwnProperty("PRICELEVEL")) {

            for (var i = 0; (i < item.PRICELEVEL.length) && (priceLevel !== null) ; i++) {
                if (item.PRICELEVEL[i].name === priceLevel) {
                    priceLevelObj = item.PRICELEVEL[i];
                }
            }
        }

        return priceLevelObj;
    };

    self.itemRecipe = function (posid) {

        var item = self.itemByPosid(posid);
        var recipe = [];

        if (item && item.RECIPE) {
            recipe = $.isArray(item.RECIPE) ? item.RECIPE : new Array(item.RECIPE);
        }

        return recipe;
    };

    self.itemTextByType = function (item, textType, language) {
        if (!item) {
            return "";
        }
        // Note: pricelevel used to be a parameter, but it was never being used, so it has been removed.
        var text = "";
        var textAttribute = textType.toLowerCase();

        switch (textType) {
            case "DESCRIPTION": {
                textAttribute = "descriptiontext";
                break;
            }
            case "DESC": {
                textAttribute = "text";
                break;
            }
            case "HEADER": {
                textAttribute = "headertext";
                break;
            }
            case "MENUDESCRIPTION": {
                textAttribute = "menudescriptiontext";
                break;
            }
            case "MENUBOARDTEXT": {
                textAttribute = "menuboardtext";
                break;
            }
            case "MENUBOARDDESCRIPTION": {
                textAttribute = "menuboarddescription";
                break;
            }
            case "ATITLE": {
                textAttribute = "atitle";
                textType = "HEADER";
                break;
            }
            case "ATEXT": {
                textAttribute = "atext";
                textType = "HEADER";
                break;
            }
        }

        var itemText = null;
        if (item.hasOwnProperty("TEXT")) {
            itemText = item.TEXT[textType.toUpperCase()];
        } else if (item.hasOwnProperty(textType.toUpperCase())) {
            itemText = item[textType.toUpperCase()];
        }

        if (itemText !== null) {
            if (_nex.context === "UX") {
                text = self.getActiveLanguageText(itemText, textAttribute, language);
            } else {
                if (_nex.context === "mobileApp" && inPreviewer()) {
                    text = getMobileLanguageText(itemText, textAttribute, "ENGLISH");
                } else {
                    if (Array.isArray(itemText)) {
                        text = itemText[0][textAttribute];
                    }
                    else {
                        text = itemText[textAttribute];
                    }
                }
            }
        }

        // Hack for issue found where the text was coming back undefined
        if (!text) {
            if (itemText && itemText[0] && itemText[0].buttontext) {
                text = itemText[0].buttontext;
            }
        }

        if (!text) {
            text = "";
        }

        return text;
    };

    self.itemIsAvailableXml = function (item) {
        var isAvailable = false;

        if (item !== null) {
            // item enabled
            isAvailable = (item.enabled.toString().toLowerCase() == "true");

            //	day parting
            if (isAvailable && item.DETAIL.daypart.toString().length > 0) {
                isAvailable = self.isDayPartActive(item.DETAIL.daypart);
            }
            // check if the item is alcohol and if the alcohol is being display
            if ((isAvailable) && (item.DETAIL.alcoholflag.toLowerCase() == "true") && (item.DETAIL.itemtype == "Item")) {
                if (_nex.context === "UX") {
                    isAvailable = _nex.orderManager.currentOrder.alcoholEnabled;
                } else {
                    isAvailable = _iorderfast.ordering.alcoholEnabled;
                }

            }

            if (isAvailable) {
                isAvailable = this.filter.doesItemPassFilter(item);
            }
        }
        return isAvailable;
    };

    self.itemIsAvailable = function (posid) {
        var isAvailable = false;
        var item = self.itemByPosid(posid);

        if (item !== null) {
            // item enabled
            isAvailable = (item.enabled.toString().toLowerCase() == "true");

            //	day parting
            if (isAvailable && item.DETAIL.daypart.toString().length > 0) {
                isAvailable = self.isDayPartActive(item.DETAIL.daypart);
            }
            // check if the item is alcohol and if the alcohol is being display
            if ((isAvailable) && (item.DETAIL.alcoholflag.toLowerCase() == "true") && (item.DETAIL.itemtype == "Item")) {
                if (_nex.context === "UX") {
                    isAvailable = _nex.orderManager.currentOrder.alcoholEnabled;
                } else {
                    isAvailable = _iorderfast.ordering.alcoholEnabled;
                }

            }

            if (isAvailable) {
                isAvailable = this.filter.doesItemPassFilter(item);
            }
        }
        return isAvailable;
    };

    self.itemsByClassId = function (itemsToSearchArray, itemClassId) {
        var items = [];
        for (var i = 0; i < itemsToSearchArray.length ; i++) {
            if ((itemsToSearchArray[i].hasOwnProperty("itemclassid") &&
				(itemsToSearchArray[i].itemclassid === itemClassId)) ||
				(itemsToSearchArray[i].hasOwnProperty("parentitemclassid") &&
				(itemsToSearchArray[i].parentitemclassid === itemClassId))) {

                items.push($.extend(true, {}, itemsToSearchArray[i])); //clone item
            }
        }

        return items;
    };

    self.itemsByAttribute = function (itemsToSearchArray, attrName, attrValue, operator) {
        var items = [];
        for (var i = 0; i < itemsToSearchArray.length ; i++) {
            if (itemsToSearchArray[i].hasOwnProperty("ATTRIBUTE")) {
                var attr = self.findItemAttribute(itemsToSearchArray[i], attrName, attrValue);
                if (attr !== null) {
                    if (operator.toLowerCase() === "equals" && attr.value.toLowerCase() === attrValue.toLowerCase()) {
                        items.push($.extend(true, {}, itemsToSearchArray[i])); //clone item
                    }
                    else if (operator.toLowerCase() === "not equal" && attr.value.toLowerCase() !== attrValue.toLowerCase()) {
                        items.push($.extend(true, {}, itemsToSearchArray[i])); //clone item
                    }
                }
            }
        }

        return items;
    };

    self.findItemAttribute = function (item, attrName, caseInsensitive) {
        var attr = null; // return null if the attribute does not exist

        if ((item) && (item.hasOwnProperty("ATTRIBUTE"))) {
            item.ATTRIBUTE = $.isArray(item.ATTRIBUTE) ? item.ATTRIBUTE : new Array(item.ATTRIBUTE);
            for (var i = 0; (i < item.ATTRIBUTE.length) && (attr === null); i++) {

                if (caseInsensitive && (item.ATTRIBUTE[i].name.toLowerCase() === attrName.toLowerCase())) {
                    attr = item.ATTRIBUTE[i];
                }
                else if (item.ATTRIBUTE[i].name === attrName) {
                    attr = item.ATTRIBUTE[i];
                }
            }
        }

        return attr;
    };

    self.getText = function (textName) {
        var textObj = null;

        if ((self.kioskText !== null) &&
             self.kioskText.hasOwnProperty(textName)) {
            textObj = self.kioskText[textName];
        }

        return textObj;
    };

    self.itemPriceLevelText = function (item) {
        var priceLevelText = "";

        if ((item !== null) && item.hasOwnProperty("pricelevel")) {
            priceLevelText = item.pricelevel;

            if (self.priceLevels && self.priceLevels !== null) {
                var found = false;
                for (var i = 0; i < self.priceLevels.length && !found; i++) {
                    if ((self.priceLevels[i].name === item.pricelevel) &&
                        (self.priceLevels[i].hasOwnProperty('display'))) {

                        priceLevelText = self.priceLevels[i].display;
                        found = true;
                    }
                }
            }
        }

        return priceLevelText;
    };

    // Returns the attribute text for a given KioskText element. Will return the default text if the attribute is not found
    self.getTextAttribute = function (textName, attributeName, defaultText, alternatelanguage) {

        if (defaultText === undefined) {
            defaultText = "";
        }
        var text = defaultText;

        var textObj = self.getText(textName);
        if ((textObj !== null) &&
            textObj.hasOwnProperty(attributeName) &&
            textObj[attributeName].trim() !== "") {

            text = textObj[attributeName];
        }

        if (_nex.context !== "UX") {
            return text;
        }

        // For UX, if another language was selected ...
        if (self.languageSelected !== 'english') {
            // override it.
            if (self.otherLanguages) {
                textObj = self.getLanguageText(self.languageSelected, textName);
                if ((textObj !== null) && textObj.hasOwnProperty(attributeName) && textObj[attributeName] !== "") {
                    text = textObj[attributeName];
                }
            }
        }
        else if (alternatelanguage && alternatelanguage.length > 0 && alternatelanguage.toLowerCase() !== 'english') {
            // find alternate language value text
            if (self.otherLanguages) {
                textObj = self.getLanguageText(alternatelanguage.toLowerCase(), textName);
                if ((textObj !== null) && textObj.hasOwnProperty(attributeName) && textObj[attributeName] !== "") {
                    text = textObj[attributeName];
                }
            }
        }
        return itemFormatting.buttonText(text); // button text trims text and replaces "~" with a <br/>
    };

    // returns text in kiosk text that is stored in a separate file on the server
    self.getFileTextAttribute = function (fileId, defaultText) {

        if (defaultText === undefined) {
            defaultText = "";
        }

        var text = "";

        if (self.kioskText.hasOwnProperty("FILE")) {
            for (var i = 0; (i < self.kioskText.FILE.length) && (text === "") ; i++) {
                if (self.kioskText.FILE[i].id === fileId) {
                    text = self.kioskText.FILE[i].contents;
                }
                // In the UX previewer, it reuses a command from the Flash, which writes out a FILETEXT element.
                // This code checks the FILETEXT element, as well as the TEXT.value on that element.
                if (!text && self.kioskText.FILE[i].hasOwnProperty("FILETEXT")) {
                    var fileText = self.kioskText.FILE[i].FILETEXT;
                    if (!$.isArray(fileText)) {
                        var tempArray = new Array();
                        tempArray.push(fileText);
                        fileText = tempArray;
                    }
                    for (var j = 0; (j < fileText.length) && (!text); j++) {
                        if (fileText[j]) {
                            try {
                                text = fileText[j].TEXT.value;
                            } catch (ex) {
                                console.log("Could not find TEXT element on FILETEXT!");
                                console.log(fileText[j]);
                            }
                        }
                    }
                }
            }
        }



        if ((text === undefined) || (text === "")) {
            text = defaultText;
        }

        return _nex.context === "UX" ? itemFormatting.buttonText(text) : text;
    };

    // determine if a menu is flag as an alcohol menu
    self.menuHasAlcohol = function (menuId) {
        var hasAlcohol = false;
        var menuIndex = Number(menuId) - 1;
        if (menuIndex < self.menus.length) {
            var menu = self.menus[menuIndex];
            hasAlcohol = ((menu !== null) && (menu.alcohol.toLowerCase() === "true"));
        }

        return hasAlcohol;
    };

    // determine if the tender is tax exempt
    self.isTenderTaxExempt = function (tenderType) {
        var taxExempt = false;

        for (var i = 0; i < self.system.TENDER.length && !taxExempt; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                taxExempt = (self.system.TENDER[i].istaxexempt.toLowerCase() === "true");
            }
        }

        return taxExempt;
    };

    // determine if the tender can make order tax exempt
    self.makeOrderTaxExempt = function (tenderType) {
        var makeOrderTaxExempt = false;

        for (var i = 0; i < self.system.TENDER.length && !makeOrderTaxExempt; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                var value = self.system.TENDER[i].makeOrderTaxExempt;
                if (value) {
                    makeOrderTaxExempt = value.toLowerCase() === "true";
                }
            }
        }

        return makeOrderTaxExempt;
    };

    // determine if the tender requires a pre-auth
    self.isPreAuthRequired = function (tenderType) {
        var preAuth = false;

        for (var i = 0; i < self.system.TENDER.length && !preAuth; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                preAuth = ((self.system.TENDER[i].preauth.toLowerCase() === "true") ||
                           (self.system.TENDER[i].hasOwnProperty("preauthandpay") && (self.system.TENDER[i].preauthandpay.toLowerCase() === "true")));
            }
        }

        return preAuth;
    };

    self.isPreAuthAndPay = function (tenderType) {
        var preAuthAndPay = false;

        for (var i = 0; i < self.system.TENDER.length && !preAuthAndPay; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                preAuthAndPay = ((self.system.TENDER[i].hasOwnProperty("preauthandpay") && (self.system.TENDER[i].preauthandpay.toLowerCase() === "true")));
            }
        }

        return preAuthAndPay;
    };

    self.isAllowMultipleLoyalty = function (tenderType) {
        var allowMultipleLoyalty = false;

        for (var i = 0; i < self.system.TENDER.length && !allowMultipleLoyalty; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                allowMultipleLoyalty = ((self.system.TENDER[i].hasOwnProperty("allowmultipleloyalty") && (self.system.TENDER[i].allowmultipleloyalty.toLowerCase() === "true")));
            }
        }

        return allowMultipleLoyalty;
    };

    self.isAllowSameCard = function (tenderType) {
        var allowSameCard = false;

        if (!self.isAllowMultipleLoyalty(tenderType)) {
            return false;
        }

        for (var i = 0; i < self.system.TENDER.length && !allowSameCard; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                allowSameCard = ((self.system.TENDER[i].hasOwnProperty("allowsamecard") && (self.system.TENDER[i].allowsamecard.toLowerCase() === "true")));
            }
        }

        return allowSameCard;
    };

    // determine if the tender is a final tender
    self.isFinal = function (tenderType) {
        var isFinal = true;

        for (var i = 0; i < self.system.TENDER.length; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                isFinal = (self.system.TENDER[i].final.toLowerCase() === "true");
                break;
            }
        }

        return isFinal;
    };

    self.isAvailableTenderAuto = function (tenderType) {
        var availableTenderAuto = false;

        for (var i = 0; i < self.system.TENDER.length && !availableTenderAuto; i++) {
            if (self.system.TENDER[i].type === tenderType) {
                availableTenderAuto = ((self.system.TENDER[i].hasOwnProperty("availabletenderauto") && (self.system.TENDER[i].availabletenderauto.toLowerCase() === "true")));
            }
        }

        return availableTenderAuto;
    };

    self.setControlButtonText = function (buttonId, buttonText) {
        var button = $("#" + buttonId);
        if (button.length > 0) {
            var btext = button.find("#btext");
            if (btext.length > 0) {
                btext.empty();
                btext.append(buttonText);
            } else {
                button.empty();
                button.append(buttonText);
            }
        }
    };

    self.setButtonText = function (buttonId, buttonText) {
        var button = $("#" + buttonId);
        if (button.length > 0) {
            var btext = button.find(".buttonText");
            if (btext.length > 0) {
                btext.empty();
                btext.append(buttonText);
            } else {
                button.empty();
                button.append(buttonText);
            }
        }
    };

    self.setNutrition = function (item, html) {

        var fillNutritionAmount = function (attrName, elementId, htmlSnippet, itemObj) {
            var valueSet = false;
            var itemAttr = _iorderfast.assets.theme.findItemAttribute(itemObj, attrName);
            var amount = (itemAttr !== null) ? itemAttr.value : "";

            var amountText = htmlSnippet.find("#" + elementId);
            if (amountText.length > 0 && amount.length > 0) {
                if (attrName !== "Serving Size" && !isNaN(amount)) {
                    amount = correctMathError(amount);
                }
                amountText.empty();
                amountText.append(amount);
                valueSet = amount !=="" ; //at least one nutritional value was found and set             
            }

            var UOMText = htmlSnippet.find("#" + elementId + "UOM");
            if (UOMText && UOMText.length > 0) {
                UOMText.empty();

                var defaultUOM = "";

                switch (elementId) {
                    case "calories":
                        defaultUOM = " cals";
                        break;
                    case "totalFat":
                    case "satFat":
                    case "transFat":
                    case "totalCarbs":
                    case "fiber":
                    case "sugars":
                    case "protein":
                        defaultUOM = " g";
                        break;
                    case "cholesterol":
                    case "sodium":
                        defaultUOM = " mg";
                        break;
                    default:
                        break;
                }

                var UOMVal = self.getTextAttribute("RECEIPTTEXT", elementId.toLowerCase(), defaultUOM);
                UOMText.append(UOMVal);
            }

            var labelText = htmlSnippet.find("#" + elementId + "Label");
            if (labelText && labelText.length > 0) {
                labelText.empty();
                var labelVal = self.getTextAttribute("RECEIPTTEXT", (elementId + "Label").toLowerCase(), attrName);
                labelText.append(labelVal);
            }

            var container = htmlSnippet.find("#" + elementId + "Container");
            if (container) {
                if (valueSet) {
                    container.show();
                } else {
                    container.hide();
                }
            }

            return valueSet;

        };
        
        if (item !== null) {
            var valueSet = false;
            valueSet = fillNutritionAmount("Serving Size", "serving", html, item);
            valueSet = fillNutritionAmount("Calories Per Serving", "calories", html, item) || valueSet;
            valueSet = fillNutritionAmount("Total Fat", "totalFat", html, item) || valueSet;
            valueSet = fillNutritionAmount("Saturated Fat", "satFat", html, item) || valueSet;
            valueSet = fillNutritionAmount("Trans Fat", "transFat", html, item) || valueSet;
            valueSet = fillNutritionAmount("Cholesterol", "cholesterol", html, item) || valueSet;
            valueSet = fillNutritionAmount("Sodium", "sodium", html, item) || valueSet;
            valueSet = fillNutritionAmount("Total Carbohydrates", "totalCarbs", html, item) || valueSet;
            valueSet = fillNutritionAmount("Sugar", "sugars", html, item) || valueSet;
            valueSet = fillNutritionAmount("Protein", "protein", html, item) || valueSet;
            valueSet = fillNutritionAmount("Fiber", "fiber", html, item) || valueSet;

            var container = html.find("#nutritionInfo");
           
            if (!valueSet) {
                html.hide();
                if (container.length > 0) {
                    container.hide();
                }

            }
            else {
                var nutritionTitle = html.find("#nutritionTitle");
                if (nutritionTitle.length > 0) {
                    var labelVal = self.getTextAttribute("ORDER", "nutritontitle", "Nutrition Facts");
                    nutritionTitle.empty();
                    nutritionTitle.append(labelVal);
                }

                html.show();
                if (container.length > 0) {
                    container.show();
                }
            }


        }
    };
}

/**
 * A timer that calls a specified method on a specific object after so many seconds.
 * @constructor TimeoutTimer
 * @param {object} specifiedObject - e.g. window.
 * @param {function} specifiedMethod - e.g. alert.
 * @param {number} timeoutSeconds - e.g. 10.
 * @return 
 */
function TimeoutTimer(specifiedObject, specifiedMethod, timeoutSeconds, autoReset) {
    // Setup constant properties.
    var MIN_TIMEOUT_SECONDS = 1;
    var MAX_TIMEOUT_SECONDS = 60 * 60 * 24; // Number of seconds in a day

    // Make sure what was passed is valid.
    _checkConstructorParameters(specifiedObject, specifiedMethod, timeoutSeconds, MIN_TIMEOUT_SECONDS, MAX_TIMEOUT_SECONDS);

    // Setup properties.
    var self = this;
    self.specifiedObject = specifiedObject;
    self.specifiedMethod = specifiedMethod;
    self.timeoutMilliseconds = timeoutSeconds * 1000;

    // Debugging
    self.enableDebugging = false;
    self.debug = function () {
        if (self.enableDebugging) {
            console.debug(arguments);
        }
    };

    // Start timer.
    self.start = function (args) {
        self.timeoutId = window.setTimeout(function () {
            _callFunction(self.specifiedObject, self.specifiedMethod, args);
        }, self.timeoutMilliseconds);
        self.debug("Started timer ", self.timeoutId);
        if (autoReset) {
            var eventList = "keypress scroll click swipe taphold tap touchmove keydown";
            $(document).off(eventList, self.restart);
            $(document).on(eventList, self.restart);
        }
    };

    // Stop timer.
    self.stop = function () {
        self.debug("Clearing timer ", self.timeoutId);
        var eventList = "keypress scroll click swipe taphold tap touchmove keydown";
        $(document).off(eventList, self.restart);
        window.clearTimeout(self.timeoutId);
    };

    // Restart the timer.
    self.restart = function () {
        self.stop();
        self.start();
    };

    // SUPPORTING FUNCTIONS

    // Helper to make sure the constructor paramaters are valid.
    function _checkConstructorParameters(specifiedObject, specifiedMethod, timeoutSeconds, minTimeout, maxTimeout) {
        if (typeof specifiedObject !== 'object') {
            throw "You must specify an object for the timer. Type is " + specifiedObject;
        }
        if (typeof specifiedMethod !== 'function') {
            console.log(specifiedMethod);
            throw "You must specifify a method to call for the timer.";
        }
        if (timeoutSeconds < minTimeout) {
            throw "Out of range exception for timeout. Timeout too small: " + timeoutSeconds + ". Must be greater than " + minTimeout;
        }
        if (timeoutSeconds > maxTimeout) {
            throw "Out of range exception. Timeout too large: " + timeoutSeconds + ". Must be less than " + maxTimeout;
        }
    }

    // Explicitly call a specific function on a specific object with certain arguments.
    function _callFunction(specifiedObject, specifiedMethod, specifiedArguments) {
        if (typeof specifiedObject !== "object") {
            throw "_callFunction: Must specify a valid object to call.";
        }
        if (typeof specifiedMethod !== "function") {
            throw "_callFunction: Must specify a valid function to call.";
        }
        specifiedMethod.call(specifiedObject, specifiedArguments);
    }
}
function TotalsModel() {
    var self = this;

    self.subtotal = ko.observable("0.00");
    self.salestax = ko.observable("");
    self.salestax2 = ko.observable("");
    self.salestax3 = ko.observable("");
    self.salestax4 = ko.observable("");
    self.deliveryfee = ko.observable("");
    self.takeoutfee = ko.observable("0.00");
    self.roundupcharity = ko.observable("");
    self.amountdue = ko.observable("");
    self.gratuity = ko.observable(""); // used for online tips
    self.discount = ko.observable("0.00");
    self.remainingbalance = ko.observable("0.00"); // used for split tenders in UX
    self.finalbalance = ko.observable("0.00");
    self.thirdPartyDiscount = ko.observable("0.00");
    self.exempttaxamount = ko.observable("0.00");

    // What shows on the order complete screen.
    self.completescreentotal = ko.computed(function () {
        // It has been requested to show total minus discount for some customers.
        var amountdue = Number(self.amountdue());
        var discount = Number(self.discount());
        var result = amountdue - discount;
        result = currency.formatAsDollars(result);
        return result;
    }, this);
}

_nex.assets.buttons._BaseButton = function () {

    var self = this;
    self.name = "";
    self.buttonId = "";
    self.menuItem = {};
    self.html = null;
    self.getProperty = function (propertyName, defaultValue) {
        var val = defaultValue;
        if (self.menuItem.hasOwnProperty(self.name) &&
            self.menuItem[self.name].hasOwnProperty(propertyName)) {
            val = self.menuItem[self.name][propertyName];

            // convert the return value to an array if the default is an array
            if (!Array.isArray(val) && Array.isArray(defaultValue)) {
                val = new Array(val);
            }
        }
        return val;
    };

    self.action = function () { };
    self.attributes = function () {
        return self.getProperty("ATTRIBUTE", []);
    };

    self.autoClick = function (posid, callback) {
        if ((callback !== undefined) &&
            (callback !== null)) {
            callback();
        }
    };

    self.buttonText = function () { };
    self.buttonInfo = function () { return { "name": self.buttonName }; };
    self.descriptionText = function () { return ""; };
    self.descriptionType = "description-text";
    self._disabled = false;
    self.hasItemRank = false;
    self.hasFilter = function () { return false; };
    self.hasPosid = function () { return false; };
    self.image = function () { };
    self.bgimage = function () { return ""; };
    self.isDescOverrideSet = false;

    self.overlayimages = function () {
        var images = [];
        if (self.item && self.item.ATTRIBUTE) {
            var attrs = (Array.isArray(self.item.ATTRIBUTE)) ? self.item.ATTRIBUTE : new Array(self.item.ATTRIBUTE);
            for (var i = 0; i < attrs.length;i++) {
                var attribute = attrs[i];
                if (attribute.name.toLowerCase().indexOf('imageoverlay') === 0) {
                    images.push(itemFormatting.buttonImage(attribute.value));
                }
            }
        }
        return images;
    };

    
    self.allergyimages = function () {
     
        var images = [];
        if (self.item && self.item.ATTRIBUTE) {
            //return array of images where guest's allergies == item's allergies
            var allergies = []; 

            if (_nex.context === 'UX') {
                if (_nex.orderManager.currentOrder.customer && _nex.orderManager.currentOrder.customer.ALLERGY) {
                    allergies = (Array.isArray(_nex.orderManager.currentOrder.customer.ALLERGY)) ? _nex.orderManager.currentOrder.customer.ALLERGY : new Array(_nex.orderManager.currentOrder.customer.ALLERGY);
                }
            } else {                 
                allergies = _iorderfast.customer.allergies();             
            } 
            var attrs = (Array.isArray(self.item.ATTRIBUTE)) ? self.item.ATTRIBUTE : new Array(self.item.ATTRIBUTE);
            for (var i = 0; i < attrs.length; i++) {
                if (attrs[i].value.toLowerCase() === "allergy") {
                    for (var j = 0; j < allergies.length; j++) {
                        if (allergies[j].name.toLowerCase() === attrs[i].name.toLowerCase()) {
                            images.push(itemFormatting.buttonImage((attrs[i].name + ".svg")));
                        }
                    }                  
                }
            }          
        }

        return images;
    };



    self.itemsEnabled = function () { return true; };
    self.itemClassId = function () {
        return self.getProperty("itemclassid", "");
    };

    self.isIButtonVisible = function () {
        //only show ibutton on actual items
        return (self.item &&
                self.descriptionText().length > 0 &&
                (self.descriptionType !== undefined) &&
                (self.descriptionType.toLowerCase() === "i-button" || self.descriptionType.toLowerCase() === "description-text-i-button"));

        
    };

    // isNutritionButton is of an iButton style nutrition; instead
    // of popping up the item description the nutrition popup is displayed
    self.isNutritionButtonVisible = function () {
        return false;
    };

    self.isComesWithVisible = function (visible) {

        if (self.html !== null) {
            var comesWith = self.html.find("#comeswith");
            comesWith.addClass("comeswith");
            comesWith.removeClass("comeswith-visible");

            if (visible) {
                comesWith.addClass("comeswith-visible");
            }
        }
    };

    self.loadItem = function () { };
    self.posid = function () { return ""; };
    self.nextMenu = function () { return ""; };
    self.nutrition = function () {
        if ((self.item !== null) && (self.html !== null)) {
            // look to see if there is a nutrition clip in the html
            var nutritionInfo = self.html.find("#nutritionInfo");
            if (nutritionInfo.length > 0) {
                self.loadNutrition(nutritionInfo);
            }
        }
    };

    self.loadNutrition = function (nutritionHtml) {
        if (self.item) {
            _nex.assets.theme.setNutrition(self.item, nutritionHtml, true);
        }
        else {
            nutritionHtml.hide();
        }
    };

    self.price = function () { return 0.0; };

    self.showPriceFlag = function () {
        return (self.getProperty("showpriceflag", "false").toLowerCase() === "true");
    };

    self.showHighlight = function () {

        if (self.menuItem != null && self.menuItem.hasOwnProperty("highlight")) {

            return self.menuItem["highlight"].toLowerCase() === "true";
        }

        return false;
    };

    self.priceLevel = function () {
        return self.getProperty("pricelevel", "");
    };

    self.selectRecipe = function () {
        return (self.getProperty("selectrecipe", "false").toLowerCase() === "true");
    };

    self.selectSuggested = function () {
        return (self.getProperty("selectsuggested", "false").toLowerCase() === "true");
    };

    self.state = function () {
        self.mviUpdate("");
    };
    // this function can be called to either set the buttonId or get the buttonId
    // to set pass in the button Id of button
    // to get the button do not pass in the buttonId or null
    self.templateButtonName = function (buttonId) {
        if ((buttonId !== undefined) &&
            (buttonId !== null) &&
            (buttonId !== "")) {
            self.buttonId = buttonId;
        }
        return self.buttonId;
    };

   

    self.init = function (menuItem) {
        self.menuItem = menuItem;
        self.loadItem();
    };
    self.enabled = function (state) {
        return ((self.menuItem.enabled.toLowerCase() === "true") &&
                self.itemsEnabled(state) &&
                !self._disabled);
    };
    self.disableButton = function (disable) {
        if (disable === undefined) {
            disbable = true;
        }
        self._disabled = disable;

        if (self._disabled) {
            self.html.addClass("disabled");
        } else {
            self.html.removeClass("disabled");
        }
    };

    // Returns the correct media path for NEXTEP Mobile, UX, or the UX Previewer depending on the context.
    self._getMediaPath = function (directory, filename) {
        var url = "";
        if (_nex.context === "UX") {
            if (inPreviewer()) {
                // For the UX previewer the media comes from Media.aspx in mynextep.
                url = "../Media.aspx?media=" + directory +"/" + filename;
            } else {
                // For the UX kiosk the media path does not contain a themes directory.
                url = _nex.assets.theme.mediaRootUri;
                if (url.toLowerCase().indexOf(_nex.assets.theme.id.toLowerCase()) === -1) {
                    url += "/" + _nex.assets.theme.id;
                }
                url += "/media/" + directory + "/" + filename;
            }
        } else {
            // For NEXTEP Mobile the media path contains a 'themes' directory.
            url =  _iorderfast.assets.theme.mediaRootUri + "themes/" + _iorderfast.assets.theme.id + "/media/" + directory + "/" + filename;
        }
        return url;
    };

    // Sets the background image for an element.
    self._setBackgroundImage = function (element, filename) {
        var url = self._getMediaPath("images", filename);

        // If this is the mobile app, check and see if a special mobile_ version of the image exists.
        // If it does then use it, otherwise use the standard image.
        if (_nex.context === "mobileApp") {
            var mobileUrl = self._getMediaPath("images", "mobile_" + filename);

            var request = new XMLHttpRequest();
            request.open('GET', mobileUrl, true);
            request.onreadystatechange = function () {
                if (request.readyState === 4) {
                    if (request.status === 404) {
                        element.attr("style", "background-image: url('" + url + "');");
                    }
                    else {
                        element.attr("style", "background-image: url('" + mobileUrl + "');");
                    }
                }
            };
            request.send();
        }
        else {
            // Use the standard image if this is not the mobile app
            element.attr("style", "background-image: url('" + url + "');");
        }
    };

    // Sets the background container for an element.
    self._setOverlayContainer = function (overlaycontainer, filename) {
        var url = self._getMediaPath("images", filename);
        //console.debug("Applying overlay " + url);
        overlaycontainer.append("<div class='overlay' style='background-image: url(\"" + url + "\")'></div>");
    };

    //Allergies    
    self._setAllergyContainer = function (allergycontainer, filename) {
        var url = self._getMediaPath("/html/images/allergies/", filename);    
        allergycontainer.append("<div class='allergy' style='background-image: url(\"" + url + "\")'></div>");
    };

    self.loadButton = function (buttonName, buttonHtml) {
        self.buttonName = buttonName;

        if (buttonHtml) {
            self.html = buttonHtml;
        } else {
            self.html = $("#" + self.templateButtonName().toLowerCase()).clone();
        }

        if (self.html.length > 0) {

            // button id
            self.html.attr("id", self.buttonName);
            if (_nex.kviReader) {
                self.html.attr("tabindex", "2");
            }

            // add button id as a css class name
            if (self.buttonId !== "") {
                self.html.addClass(self.buttonId);
            }

            // button text
            var btext = self.html.find('#btext');
            btext.empty();
            btext.append(self.buttonText());

            if (self.descriptionType.toLowerCase() === "description-text" || self.descriptionType.toLowerCase() === "description-text-i-button") {
                var desc = self.html.find('#textDesc');
                if (desc.length > 0) {
                    desc.empty();
                    desc.append(self.descriptionText());
                }
            }

            // set image on the button
            if (self.image() !== "") {
                var element = self.html.find("#bimage");
                if (element.length > 0) {
                    self._setBackgroundImage(element, self.image());
                }
            }

            // set background image on the button
            if (self.bgimage() !== "") {
                var element = self.html.find("#bgimage");
                if (element.length > 0) {
                    self._setBackgroundImage(element, self.bgimage());
                }
            }

            // set button highlight
            if (self.showHighlight()) {
                self.html.addClass("highlight-button");
            }

            // apply all overlays
            var overlaycontainer = self.html.find('.overlaycontainer');
            if (overlaycontainer.length > 0) {
                var overlays = self.overlayimages();
                for (var oimage in overlays) {
                    if (overlays.hasOwnProperty(oimage)) { // property is not inherited
                       self._setOverlayContainer(overlaycontainer, overlays[oimage]);
                    }
                }
            }

            // apply guest's allergies - based on allergens in the item             
            if (_nex.assets.theme.system.USERINTERFACE.showallergens && _nex.assets.theme.system.USERINTERFACE.showallergens === 'true') {
                var allergycontainer = self.html.find('.allergycontainer');
                if (allergycontainer.length > 0) {
                    var allergies = self.allergyimages();
                    var applied = false;
                    for (var aimage in allergies) {
                        if (allergies.hasOwnProperty(aimage)) {
                            self._setAllergyContainer(allergycontainer, allergies[aimage]);
                            applied = true;
                        }
                    }

                    if (applied) {
                        var buttonsDiv = document.getElementById("buttons");
                        if (buttonsDiv) {
                            buttonsDiv.classList.add("hasallergycontainer");
                        }
                    }
                }
            }
            

            // load nutrition
            self.nutrition();

            // next menu
            var next = self.html.find('#nextmenu');
            // if the button has actions assigned to it then load the actions before executing its click event
            var clickScript = (self.getProperty("ACTION", []).length > 0) ? "_nex.ordering.loadActions('" + self.buttonName + "');" : "";
            clickScript += self.clickEvent();

            // track the button click
            clickScript = "_nex.ordering.trackClick('" + self.buttonName + "','" + htmlEscape(self.buttonText()) + "');" + clickScript;

            if (_nex.addSound) {
                clickScript = _nex.addSound(clickScript);
            }
            next.attr("onclick", clickScript);

            // price
            var price = self.html.find('#price');
            if (price.length > 0) {
                price.empty();
                if ((self.price() > 0)) {
                    if (_nex.kviReader && _nex.kviReader.jackedIn()) {
                        price.append(currency.formatAsDollars(self.price(), true));
                    } else {
                        price.append(currency.formatAsDollars(self.price(), self._showCurrencySymbol()));
                    }
                    price.removeClass("button-price-hidden");
                } else {
                    price.css('visibility', "hidden");
                    price.addClass("button-price-hidden");
                }
            }

            // set the iButton
            var iButton = self.html.find("#iButton");
            if (iButton.length > 0) {
                if (self.isIButtonVisible()) {
                    var iButtonId = self.buttonName + "-ibutton";
                    iButton.attr("id", iButtonId);
                    iButton.attr("onclick", "_nex.ordering.showDescription('" + self.buttonName + "','" + iButtonId + "', event)");
                } else {
                    iButton.css("display", "none");
                }
            } else {
                iButton = self.html.find("#nutritionButton");
                if (iButton.length > 0) {
                    if (self.isNutritionButtonVisible()) {
                        iButton.attr("onclick", "_nex.ordering.showNutrition('" + self.buttonName + "');");
                    } else {
                        iButton.css("display", "none");
                    }
                }
            }

            self.state();
        } else {
            console.log("Unable to load button; id: " + self.templateButtonName());
            if (_nex && _nex.authToken && _nex.authToken.hasOwnProperty("debug") &&
                (_nex.authToken.debug === "true")) {
                self.html = $("<div class='has-error' ><span class='help-block' >Unable to load " + self.templateButtonName() + "</span></div>");
            }
        }
    };

    // Helper for injecting additional MVI elements.
    self.mviUpdate = function (showChecked, quantity, limit) {
        if (_nex.mviReader) {
            _nex.mviReader.updateOrderingButton(self, showChecked, quantity, limit);
        }
    };

    // Helper for injecting nutrition info.
    self.nutritionUpdate = function (showCheck, nutritionId, posId) {
        var nutritionItemElement = self.html.find("#nutritionInfo #" + nutritionId); // element id of the nutrition item
        var removesNutritionText = _nex.assets.theme.getTextAttribute("NUTRITIONINFO", "removesnutrition", "").trim();
        var addsNutritionText = _nex.assets.theme.getTextAttribute("NUTRITIONINFO", "addsnutrition", "").trim();
        var isNegative = false;

        if (removesNutritionText && addsNutritionText && nutritionItemElement && nutritionItemElement.length > 0 && nutritionItemElement[0].innerHTML) {
            // remove the currently prepended nutrition text, if it exists
            if (nutritionItemElement[0].innerHTML.substring(0, removesNutritionText.length) === removesNutritionText) {
                nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace(removesNutritionText, "").trim();
            }
            else if (nutritionItemElement[0].innerHTML.substring(0, addsNutritionText.length) === addsNutritionText)
            {
                nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace(addsNutritionText, "").trim();
            }

            if (posId) {
                var item = _nex.assets.theme.itemByPosid(posId);

                if (item) {
                    var nutritionalAttr = _nex.assets.theme.findItemAttribute(item, self.getNutritionalAttributeName(nutritionId));

                    // check for negative values and range 
                    if (nutritionalAttr && nutritionalAttr.value && nutritionalAttr.value.toString().startsWith("-")) {
                        isNegative = true;
                    }
                }
            }

            if (isNegative && nutritionItemElement[0].innerHTML.toString().startsWith("-")) {
                // remove leading dash(negative) 
                nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.substring(1);
            }

            // replace the range divider, if a double dash exists
            nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace("--", "-");

            // reverse the action text if the calories are negative
            if (isNegative) {
                showCheck = !showCheck;
            }

            // Prepend the nutrition text
            if (showCheck) {
                nutritionItemElement.prepend(" ").prepend(removesNutritionText);
            } else {
                nutritionItemElement.prepend(" ").prepend(addsNutritionText);
            }
        }
        else {
            if (nutritionItemElement.length > 0 && nutritionItemElement[0].innerHTML) {
                if (nutritionItemElement[0].innerHTML.toString().startsWith("-")) {
                    // remove leading dash(negative) 
                    nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.substring(1);
                }

                // replace the range divider, if a double dash exists
                nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace("--", "-");
            }
        }
    };

    self.getNutritionalAttributeName = function (nutritionId) {
        var attributeValue = "";
        switch (nutritionId.toString().toLowerCase()) {
            case "calories":
                attributeValue = "Calories Per Serving";
                break;
            case "totalfat":
                attributeValue = "Total Fat";
                break;
            case "satfat":
                attributeValue = "Saturated Fat";
                break;
            case "transfat":
                attributeValue = "Trans Fat";
                break;
            case "totalcarbs":
                attributeValue = "Total Carbohydrates";
                break;
            case "fiber":
                attributeValue = "Fiber";
                break;
            case "sugar":
                attributeValue = "Sugar";
                break;
            case "protein":
                attributeValue = "Protein";
                break;
            case "cholesterol":
                attributeValue = "Cholesterol";
                break;
            case "sodium":
                attributeValue = "Sodium";
                break;
            default:
                attributeValue = "Calories Per Serving";
                break;
        }
        return attributeValue;
    };

    self._showCurrencySymbol = function () {
        var result = false;
        if (_nex.assets.theme.system.USERINTERFACE.hasOwnProperty("showcurrencyonitems") &&
            _nex.assets.theme.system.USERINTERFACE.showcurrencyonitems.toString().toLowerCase() === "true") {
            result = true;
        }
        return result;
    };

    self.executeActions = function () {
        try {
            var actions = self.getProperty("ACTION", []);
            for (var i = 0; i < actions.length; i++) {
                switch (actions[i].type.toLowerCase()) {
                    case "dico": {
                        if (actions[i].hasOwnProperty("value") &&
                            (typeof actions[i].value === "string") &&
                            (actions[i].value.length > 0)) {
                            if (actions[i].value.toLowerCase().startsWith("customtype")) {
                                _nex.orderManager.currentOrder.ordertype = actions[i].value.toLowerCase();
                                _nex.orderManager.currentOrder.togoSet = true;
                            }
                            else {
                                _nex.orderManager.currentOrder.togo = (actions[i].value.toLowerCase() === "togo");
                                _nex.orderManager.currentOrder.togoSet = true;
                            }

                            if (_nex.context !== "UX") {
                                if (actions[i].value.toLowerCase().startsWith("customtype")) {
                                    _iorderfast.checkoutService.serviceType(actions[i].value.toLowerCase());
                                    _iorderfast.ordering.togo = true;
                                    _iorderfast.orderTypeWasChosenByMenuPath = true;
                                }
                                if (actions[i].value.toLowerCase() === "dinein") {
                                    _iorderfast.checkoutService.serviceType("dinein");
                                    _iorderfast.ordering.togo = false;
                                    _iorderfast.orderTypeWasChosenByMenuPath = true;
                                }
                                if (actions[i].value.toLowerCase() === "togo") {
                                    _iorderfast.checkoutService.serviceType("pickup");
                                    _iorderfast.ordering.togo = true;
                                    _iorderfast.orderTypeWasChosenByMenuPath = true;
                                }
                                _iorderfast.ordering.updateService(_iorderfast.checkoutService.serviceType());

                            }
                        }
                        break;
                    }
                    case "filter": {
                        _nex.assets.theme.filter.applyItemFilter(actions[i]);
                        //_iorderfast.ordering.alcoholEnabled = ((_iorderfast.ordering.alcoholEnabled) && (!_iorderfast.assets.theme.filter.hideAlcoholMenus));
                        break;
                    }
                    case "clearfilter": {
                        _nex.assets.theme.filter.clear();
                        break;
                    }
                }
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
        }
    };

    self.getPriceFromNextMenu = function (nextMenu, itemIndex) {

        var price = 0;

        try {
            var menuIndex = Number(nextMenu) - 1;
            var menu = _nex.assets.theme.menus[menuIndex];
            var menuItems = _nex.ordering.getAvailableButtons(menu);
            if (itemIndex < menuItems.length) {

                var button = menuItems[itemIndex];
                var menuButton = button.menuItem[button.menuItem.buttontype];
                var posid = null;
                var priceLevel = "";

                switch (button.menuItem.buttontype.toUpperCase()) {
                    case "SELECTONE":
                    case "SELECTONEMODIFIER":
                    case "SELECTMANYMODIFIER":
                    case "SELECTMANYITEM":
                    case "SELECTONEQUANTITY":
                        {
                            posid = menuButton.posid;
                            priceLevel = menuButton.pricelevel;
                            break;
                        }
                    case "LESSMORE":
                    case "SELECTNND":
                    case "SELECTNNL":
                    case "SELECTNLN":
                    case "SELECTNE":
                        {
                            posid = menuButton.posid2;
                            priceLevel = menuButton.priceleve2;
                            break;
                        }
                }

                if ((posid !== null) && (posid.length > 0)) {
                    var item = _nex.assets.theme.itemByPosid(posid);
                    if (item !== null) {
                        price = _nex.assets.theme.itemPrice(item, priceLevel);
                    }
                }
            }
        }
        catch (e)
        { }
        return price;

    };

    self.getDescriptionFromNextMenu = function (nextMenu, itemIndex) {
        var desc = "";

        try {
            var menuIndex = Number(nextMenu) - 1;
            var menu = _nex.assets.theme.menus[menuIndex];
            var menuItems = _nex.ordering.getAvailableButtons(menu);
            if (menuItems.length <= itemIndex) {
                return "";
            }

            var button = menuItems[itemIndex];
            var menuButton = button.menuItem[button.menuItem.buttontype];
            var posid = null;

            switch (button.menuItem.buttontype.toUpperCase()) {
                case "SELECTONE":
                case "SELECTONEMODIFIER":
                case "SELECTMANYMODIFIER":
                case "SELECTMANYITEM":
                case "SELECTONEQUANTITY": {
                    posid = menuButton.posid;
                    break;
                }
                case "LESSMORE":
                case "SELECTNND":
                case "SELECTNNL":
                case "SELECTNLN":
                case "SELECTNE": {
                    posid = menuButton.posid2;
                    break;
                }
            }

            if ((posid !== null) && (posid.length > 0)) {
                var item = _nex.assets.theme.itemByPosid(posid);
                if (item !== null) {
                    desc = _nex.assets.theme.itemTextByType(item, "DESCRIPTION");
                }
            }
        }
        catch (e) {
            console.log(e.message);
        }

        return desc;
    };

    self.canShow = function () {
        return true;
    }
};

_nex.assets.buttons.SelectOne = function () {

    _nex.assets.buttons._BaseButton.call(this);

    var self = this;
    self.item = null;
    self.name = "SELECTONE";
    self.buttonId = "selectone";
    self.descriptionText = function () {
        return itemFormatting.buttonText(_nex.assets.theme.itemTextByType(self.item, "DESCRIPTION"));
    };
    self.isNutritionButtonVisible = function () {
        return true;
    };
    self.hasFilter = function () {
        return ((self.menuItem[self.name].hasOwnProperty("filter")) &&
                (self.menuItem[self.name].filter.toLowerCase() === "true"));
    };
    self.itemsEnabled = function () {

        var enabled = true;

        if (self.item !== null) {

            if (_nex.context === "UX") {
                enabled = ((self.item.DETAIL.alcoholflag.toLowerCase() !== "true") ||
                            ((self.item.DETAIL.alcoholflag.toLowerCase() === "true") && _nex.orderManager.currentOrder.alcoholEnabled));
            } else {
                enabled = ((self.item.DETAIL.alcoholflag.toLowerCase() !== "true") ||
                                            ((self.item.DETAIL.alcoholflag.toLowerCase() === "true") && _iorderfast.ordering.alcoholEnabled));
            }
        }

        if (enabled) {
            
            enabled = (self.hasFilter() || (self.item && _nex.assets.theme.itemIsAvailableXml(self.item)));
        }
        return enabled;
    };

    self.loadItem = function () {
        self.item = _nex.assets.theme.itemByPosid(self.menuItem.SELECTONE.posid);
    };
    self.buttonText = function () {
        return itemFormatting.buttonText(_nex.assets.theme.itemTextByType(self.item, "BUTTONTEXT"));
    };
    self.image = function () {
        var result = "";
        if (self.item && self.item.hasOwnProperty("DETAIL")) {
            result = itemFormatting.buttonImage(self.item.DETAIL.image);
        }
        return result;
    };

    self.posid = function () {
        return self.menuItem[self.name].posid;
    };

    self.nextMenu = function () {
        return self.menuItem.SELECTONE.nextmenu;
    };
    self.hasPosid = function (posid) {
        return (self.menuItem.SELECTONE.posid === posid);
    };

    self.selectQuantity = function () {
        return (self.menuItem[self.name].hasOwnProperty("selectquantity")) ? (self.menuItem[self.name].selectquantity.toLowerCase() === "true") : false;
    };

    self.showHighlight = function () {

        if (self.menuItem != null && self.menuItem.hasOwnProperty("highlight")) {
            if (self.menuItem["highlight"].toLowerCase() === "true") {
                return true;
            }
        }

        if (self.item && self.item.ATTRIBUTE) {

            for (var i = 0; i < self.item.ATTRIBUTE.length; i++) {

                if (self.item.ATTRIBUTE[i].name.toLowerCase() === "highlight" && self.item.ATTRIBUTE[i].value === "true") {
                    return true;
                }
            }
        }

        return false;
    };

    self.clickEvent = function () {
        //console.debug("_selectOne.clickEvent");
        var clickScript = "_nex.ordering.setDragALong('" + self.buttonName + "');";

        var autoMods = false;

        if (self.menuItem.hasOwnProperty("automods") && self.menuItem.automods.toLowerCase() === "true") {
            autoMods = true;
        }

        if (self.item.DETAIL.alcoholflag.toLowerCase() === "true") {
            clickScript += "_nex.ordering.addAlcoholToOrder('" + self.item.posid + "','" + self.priceLevel() + "','" + self.buttonName + "'," + self.nextMenu() + ");";
        } else if (self.selectQuantity()) {
            clickScript += "_nex.ordering.addToOrderWithQuantity('" + self.item.posid + "','" + self.priceLevel() + "','" + self.buttonName + "'," + self.nextMenu() + ");";
        } else if (autoMods) {
            clickScript += "_nex.ordering.addToOrderWithSuggestedMods('" + self.item.posid + "','" + self.priceLevel() + "','" + self.buttonName + "'," + self.nextMenu() + ");";
        } else {
            clickScript += "_nex.ordering.addToOrder('" + self.item.posid + "','" + self.priceLevel() + "','" + self.buttonName + "'," + self.nextMenu() + ");";
        }
        return clickScript;
    };

    self.price = function () {
        var itemPrice = _nex.assets.theme.itemPrice(self.item, self.priceLevel());
        if ((itemPrice.length > 0) && (self.showPriceFlag())) {
            return Number(itemPrice);
        } else {
            return 0.0;
        }
    };
};
_nex.assets.buttons.SelectOne.prototype = Object.create(_nex.assets.buttons._BaseButton.prototype);
// blank button
_nex.assets.buttons.Blank = function () {

    _nex.assets.buttons._BaseButton.call(this);

    var self = this;

    self.name = "BLANK";
    self.clickEvent = function () { };

    self.enabled = function () {
        return ((_nex.context === "UX") &&
                (self.menuItem.enabled.toLowerCase() === "true") &&
                !self._disabled);
    };

    // override load button to hide the html
    self.loadButton = function (buttonName, buttonHtml) {
        if (buttonHtml) {
            buttonHtml.css("visibility", "hidden");
        }
    };
};
_nex.assets.buttons.Blank.prototype = Object.create(_nex.assets.buttons._BaseButton.prototype);
_nex.assets.buttons.Bundle = function () {

    _nex.assets.buttons._BaseButton.call(this);

    var self = this;
    self.bundle = null;
    self.name = "BUNDLE";
    self.buttonId = "bundle";
    self.bundleAlcoholFlag = false;
    self.bundleText = [];
    self.bundleItems = [];

    self.descriptionText = function () {
        var textAttribute = "description";

        return self.getBundleText(textAttribute);
    };

    self.itemsEnabled = function () {
        var enabled = true;

        // check if bundle is alcohol enabled
        if (self.bundle !== null) {

            if (_nex.context === "UX") {
                enabled = ((!self.bundleAlcoholFlag) || ((self.bundleAlcoholFlag) && _nex.orderManager.currentOrder.alcoholEnabled));
            } else {
                enabled = ((!self.bundleAlcoholFlag) || ((self.bundleAlcoholFlag) && _iorderfast.ordering.alcoholEnabled));
            }
        }

        if (enabled) {
            // check each item in bundle for availability
            enabled = (self.bundle && self.itemsAvailableXml(objectToArray(self.bundleItems)));
        }
        return enabled;
    };

    self.loadBundle = function (bundle) {
        if (Array.isArray(bundle)) {
            self.bundle = bundle[0];
        }
        else {
            self.bundle = bundle;
        }
        // set bundle text
        if (self.bundle && self.bundle.TEXT && objectToArray(self.bundle.TEXT).length) {
            self.bundleText = objectToArray(self.bundle.TEXT);
        }
        // set bundle items
        if (self.bundle && self.bundle.ITEM && objectToArray(self.bundle.ITEM).length) {
            self.bundleItems = objectToArray(self.bundle.ITEM);
        }
        // set alcohol flag
        if (self.bundle.hasOwnProperty("alcoholflag") && self.bundle.alcoholflag.toLowerCase() === "true") {
            self.bundleAlcoholFlag = true;
        }
    };

    self.buttonText = function () {
        var textAttribute = "text";

        return self.getBundleText(textAttribute);
    };

    self.image = function () {
        var result = "";
        if (self.bundle && self.bundle.hasOwnProperty("image")) {
            result = itemFormatting.buttonImage(self.bundle.image);
        }
        return result;
    };

    self.clickEvent = function () {
        //console.debug("Bundle.clickEvent");
        var clickScript = "_nex.ordering.setDragALong('" + self.buttonName + "');";
        var isBundle = true;

        var posids = [];
        for (var i = 0; (i < objectToArray(self.bundleItems).length) ; i++) {
            posids.push(self.bundleItems[i].posid);
        }

        if (self.alcoholFlag) {
            clickScript += "_nex.ordering.addAlcoholToOrder('" + posids + "','','" + self.buttonName + "',''," + isBundle + ");";
        } else {
            clickScript += "_nex.ordering.processBundle('" + posids + "','" + self.buttonName + "');";
        }

        return clickScript;
    };

    // Updates the state of the bundle.
    self.state = function () {
        if (self.isSelected) {
            self.html.removeClass("bundle-unselected");
            self.html.addClass("bundle-selected");
            self.html.data("state", "down");
        } else {
            self.html.removeClass("bundle-selected");
            self.html.addClass("bundle-unselected");
            self.html.data("state", "up");
        }
        self.html.data("item-type", self.itemType);
    };

    self.itemsAvailableXml = function (items) {
        var isAvailable = false;

        try {
            if (items !== null && items.length > 0) {
                for (var i = 0; (i < items.length) ; i++) {
                    if (items[i].hasOwnProperty("posid")) {
                        // lookup the item by posid
                        var item = _nex.assets.theme.itemByPosid(items[i].posid);
                        // make sure the item exists
                        if (item !== null && item !== undefined) {
                            // item enabled
                            isAvailable = (item.hasOwnProperty("enabled") && item.enabled.toString().toLowerCase() === "true");

                            // item details
                            if (item.hasOwnProperty("DETAIL")) {
                                var itemDetail = item.DETAIL;

                                //	day parting
                                if (isAvailable && itemDetail.daypart.toString().length > 0) {
                                    isAvailable = _nex.assets.theme.isDayPartActive(itemDetail.daypart);
                                }
                                // check if the item is alcohol and if the alcohol is being display
                                if ((isAvailable) && (itemDetail.alcoholflag.toLowerCase() === "true")) {
                                    if (_nex.context === "UX") {
                                        isAvailable = _nex.orderManager.currentOrder.alcoholEnabled;
                                    } else {
                                        isAvailable = _iorderfast.ordering.alcoholEnabled;
                                    }
                                }
                            }
                        }
                        else {
                            isAvailable = false;
                            _nex.log.logger.publish(true, "Bundle.js.itemsAvailableXml: The bundle item lookup returned null. posid: " + items[i].posid);
                        }
                    }
                    else {
                        isAvailable = false;
                        _nex.log.logger.publish(true, "Bundle.js.itemsAvailableXml: The bundle item posid is missing");
                    }

                    if (!isAvailable) {
                        _nex.log.logger.publish(true, "Bundle.js.itemsAvailableXml: One or more bundle items are disabled or invalid");
                        break;
                    }
                }
            }
            else {
                _nex.log.logger.publish(true, "Bundle.js.itemsAvailableXml: The bundle is missing items");
            }
        }
        catch (e) {
            _nex.log.logger.publishError(e);
        }
        return isAvailable;
    };

    self.getBundleText = function (textAttribute) {
        var itemText = null;
        var returnText = null;

        // load the bundle text
        if (self.bundleText !== null && self.bundleText.length > 0) {
            if (_nex.context === "UX") {
                returnText = _nex.assets.theme.getActiveLanguageText(self.bundleText, textAttribute);
            } else {
                returnText = self.bundleText[0][textAttribute];
            }
        }

        if (!returnText) {
            returnText = "";
        }

        return returnText;
    };
};
_nex.assets.buttons.Bundle.prototype = Object.create(_nex.assets.buttons._BaseButton.prototype);
// buttonFactory.js
_nex.assets.buttons.ButtonFactory = function () {
    var self = this;
    self.ITEM_TYPE_ITEM = "Item";
    self.ITEM_TYPE_MOD = "Modifier";

    self.createButton = function (menuItem, templateName) {
        var button = null;

        if (!menuItem || !menuItem.buttontype) {
            console.log("no button available on this menu. template: " + templateName);
            return null;
        }

        var supportedButtonType = _nex.assets.templateManager.getSupportedButtonType(templateName, menuItem.buttontype);
        var buttonId = supportedButtonType.buttonid;
        if (_nex.context === "UX" && _nex.splashPhase._lowVisionMode) {
            buttonId = menuItem.buttontype;
        }

        switch (menuItem.buttontype) {
            case "MENUBUTTON":
                {
                    button = new _nex.assets.buttons.MenuButton();
                    break;
                }
            case "SELECTONE":
                {
                    button = new _nex.assets.buttons.SelectOne();
                    break;
                }
            case "MULTIMENUBUTTON":
                {
                    button = new _nex.assets.buttons.MultiMenuButton();
                    break;
                }
            case "SELECTONEMODIFIER":
                {
                    button = new _nex.assets.buttons.SelectOneModifier();
                    break;
                }
            case "SELECTMANYITEM":
                {
                    button = new _nex.assets.buttons.SelectManyItem();
                    break;
                }
            case "SELECTMANYMODIFIER":
                {
                    button = new _nex.assets.buttons.SelectManyModifier();
                    break;
                }
            case "SELECTONEQUANTITY":
                {
                    button = new _nex.assets.buttons.SelectOneQuantity();
                    break;
                }
            case "SELECTOTHER":
                {
                    button = new _nex.assets.buttons.SelectOther();
                    break;
                }
            case "LESSMORE":
                {
                    button = new _nex.assets.buttons.LessMore();
                    break;
                }
            case "SELECTNE":
                {
                    button = new _nex.assets.buttons.SelectNE();
                    break;
                }
            default:
                {
                    button = new _nex.assets.buttons.Blank();
                    break;
                }
        }

        // set the button id
        if ((button !== null) && (buttonId !== "")) {
            button.templateButtonName(buttonId);
            if (supportedButtonType && supportedButtonType.descriptiontype && supportedButtonType.descriptiontype.length > 0) {
                button.descriptionType = supportedButtonType.descriptiontype;
                button.isDescOverrideSet = true;
            }
        }

        return button;
    };

    self.createBundle = function (templateName) {
        var button = null;
        var supportedButtonType = _nex.assets.templateManager.getSupportedButtonType(templateName, "BUNDLE");

        button = new _nex.assets.buttons.Bundle();

        // set the button id
        if ((button !== null) && supportedButtonType) {
            button.templateButtonName(supportedButtonType.buttonid);
        }

        return button;
    };

    self.hasNoItems = function (buttonType) {
        return ((buttonType === null) ||
                (buttonType.toUpperCase() === "BLANK") ||
                (buttonType.toUpperCase() === "MENUBUTTON") ||
                (buttonType.toUpperCase() === "MULTIMENUBUTTON") ||
                (buttonType.toUpperCase() === "ORDERREVIEWITEM") ||
                (buttonType.toUpperCase() === "SELECTALL") ||
                (buttonType.toUpperCase() === "SELECTOTHER") ||
                (buttonType.toUpperCase() === "SELECTMODIFIERPOPUP"));
    };

    self.getItemTypeForButton = function (buttonType) {
        if (self.hasNoItems(buttonType)) {
            return self.ITEM_TYPE_ITEM;
        }
        else {
            if (buttonType.toUpperCase() == "SELECTONE") {
                return self.ITEM_TYPE_ITEM;
            }
            else if (buttonType.toUpperCase() == "SELECTONEQUANTITY" || buttonType.toUpperCase() == "SELECTMANYITEM") {
                return "";
            }
            else {
                return self.ITEM_TYPE_MOD;
            }
        }
    };
};

// lessmore button
_nex.assets.buttons.LessMore = function () {

    _nex.assets.buttons.SelectOne.call(this);

    var self = this;
    self.hasRecipe = false;
    self.recipePosidAttr = "";
    self.recipePriceLevelAttr = "";
    self.isDown = false;
    self.activePosidAttr = "posid2";
    self.activePriceLevelAttr = "pricelevel2";

    self.name = "LESSMORE";
    self.buttonInfo = function () {
        return {
            "name": self.buttonName,
            "removeposid": _nex.assets.theme.getPosidNo(self.menuItem[self.name].posid2),
            "removequantity": -1,
            "defaultposid": self.menuItem[self.name].posid2,
            "defaultquantity": 1,
            "chargeableposid": self.menuItem[self.name].posid3,
	        "chargeablequantity": 2,
	        "posid1": self.menuItem[self.name].posid1,
	        "posid2": self.menuItem[self.name].posid2,
	        "posid3": self.menuItem[self.name].posid3
        };
    };
	self.noPosid = function () {
	    return self.menuItem[self.name].noposid || "";
	};
	self.noPriceLevel = function () {
	    return self.menuItem[self.name].pricelevelno || "";
	};
	self.isIncludedMod = function () {
	    return (self.html.data("active-posid") === self.menuItem[self.name].posid2);
	};
	self.showChargePrice = function () {
	    if (self.isIncludedMod() == false) {
	        self.showButtonPrice(self.getprice("posid3", "pricelevel3"));
	    };
	};
	self.resetChargePrice = function () {
	    self.showButtonPrice(self.price());
	};
    // set the initial state of the button when the template is loaded
    self.loadItem = function () {

        self.item = _nex.assets.theme.itemByPosid(self.menuItem[self.name].posid2);

        // create the noposid attribute to be used as part of a recipe
        self.menuItem[self.name].noposid = _nex.assets.theme.getPosidNo(self.menuItem[self.name].posid2);
    	self.menuItem[self.name].pricelevelno = self.menuItem[self.name].pricelevel2;

        var currentItem = _nex.ordering.currentItem();
        if (currentItem !== null) {

            // get recipe items since item on the order has the minimum info
            var recipe = _nex.assets.theme.itemRecipe(currentItem.posid);
            // determine if the modifier is on the recipe
            for (var i = 0; (i < recipe.length) && (!self.hasRecipe) ; i++) {
                if (recipe[i].posid === self.menuItem[self.name].posid1) {
                    self.hasRecipe = true;
                    self.recipePosidAttr = "posid1";
                    self.recipePriceLevelAttr = "pricelevel1";
                } else if (recipe[i].posid === self.menuItem[self.name].posid2) {
                    self.hasRecipe = true;
                    self.recipePosidAttr = "posid2";
                    self.recipePriceLevelAttr = "pricelevel2";
                } else if (recipe[i].posid === self.menuItem[self.name].posid3) {
                    self.hasRecipe = true;
                    self.recipePosidAttr = "posid3";
                    self.recipePriceLevelAttr = "pricelevel3";
                }
            }

            // determine if the item is already on the order
            var found = false;
            if ((currentItem.ITEM !== undefined) &&
                (currentItem.ITEM.length > 0)) {

                for (var j = 0; (j < currentItem.ITEM.length) && (!self.isOnOrder) ; j++) {
                    if (currentItem.ITEM[j].menuid === String(_nex.ordering.currentMenuId)) {
                        if (currentItem.ITEM[j].posid === (self.menuItem[self.name].posid1)) {
                            found = true; // posid1 is the no item
                            self.activePosidAttr = "posid1";
                            self.activePriceLevelAttr = "pricelevel1";
                        } else if (currentItem.ITEM[j].posid === (self.menuItem[self.name].posid2)) {
                            found = true;
                            self.activePosidAttr = "posid2";
                            self.activePriceLevelAttr = "pricelevel2";
                        } else if (currentItem.ITEM[j].posid === (self.menuItem[self.name].posid3)) {
                            found = true;
                            self.activePosidAttr = "posid3";
                            self.activePriceLevelAttr = "pricelevel3";
                        } else if (currentItem.ITEM[j].posid === _nex.assets.theme.getPosidNo(self.menuItem[self.name].posid2)) { 
                            found = true;
                            self.activePosidAttr = "noposid";
                            self.activePriceLevelAttr = "";
                        }
                    }
                }
            }

            if ((found) ||
                (!found && self.hasRecipe)) {

                self.isDown = true;
            }
        }
    };

    self.nextMenu = function () {
        return "";
    };
    self.buttonId = "lessmore";
    self.itemsEnabled = function () {
        return _nex.assets.theme.itemIsAvailable(self.menuItem[self.name].posid1) &&
            _nex.assets.theme.itemIsAvailable(self.menuItem[self.name].posid2) &&
            _nex.assets.theme.itemIsAvailable(self.menuItem[self.name].posid3);
    };
    self.buttonText = function () {
        var posidAttr = self.activePosidAttr;
        var priceLeveAttr = self.activePriceLevelAttr;
        if ((self.hasRecipe) && (!self.isDown)) {
            posidAttr = "noposid";
            priceLeveAttr = "";
        }
        var activeItem = _nex.assets.theme.itemByPosid(self.menuItem[self.name][posidAttr]);
        return itemFormatting.buttonText(_nex.assets.theme.itemTextByType(activeItem, "BUTTONTEXT", priceLeveAttr));
    };
    self.image = function () {
        var result = "";
        if (self.item && self.item.hasOwnProperty("DETAIL")) {
            result = itemFormatting.buttonImage(self.item.DETAIL.image);
        }
        return result;
    };
    self.priceLevel = function () {
        return self.menuItem[self.name][self.activePriceLevelAttr];
    };

    self.price = function () {
        var posidAttr = self.activePosidAttr;
        var priceLevelAttr = self.activePriceLevelAttr;
        if ((self.hasRecipe) && (!self.isDown)) {
            posidAttr = "posid1";
            priceLevelAttr = "pricelevel1";
        }

        return self.getprice(posidAttr, priceLevelAttr);
    };
    self.getprice = function (posidAttr, priceLevelAttr) {

        if (posidAttr === undefined) {
            posidAttr = self.activePosidAttr;
        };
        if (priceLevelAttr === undefined) {
            priceLevelAttr = self.activePosidAttr;
        };

        var activeItem = _nex.assets.theme.itemByPosid(self.menuItem[self.name][posidAttr]);

        var itemPrice = _nex.assets.theme.itemPrice(activeItem, self.menuItem[self.name][priceLevelAttr]);
        if ((itemPrice.length > 0) && (self.showPriceFlag())) {
            return Number(itemPrice);
        } else {
            return 0.0;
        }
    };
        self.hasPosid = function (posid) {
        return (self.menuItem[self.name].posid1 === posid) ||
            (self.menuItem[self.name].posid2 === posid) ||
            (self.menuItem[self.name].posid3 === posid);
    };
    self.clickEvent = function () {
        return "void(0);"; // default click event is void since the click event script changes based on the state of the button
    };
    self._clickScript = function () {
        // when button is part of a recipe and the button and button is in the up state then the no modifier needs to be removed from the order
        var posidAttr = "posid2";
        var priceLevelAttr = "pricelevel2";

        if ((self.hasRecipe) && (!self.isDown)) {
            posidAttr = "noposid";
        	priceLevelAttr = "pricelevelno";
        }

        var primaryClickEvent = "_nex.ordering.updateMultiState('" + self.menuItem[self.name][posidAttr] + "','" + self.menuItem[self.name][priceLevelAttr] + "','" + self.buttonName + "', event);";
        if (self.isDown) {
            primaryClickEvent = "_nex.ordering.deselectModifierButton('" + self.buttonName + "');";
        } else {
            primaryClickEvent += "_nex.ordering.trackClick('" + self.buttonName + "','" + htmlEscape(self.buttonText()) + "');";
             
            if (_nex.addSound) {
                primaryClickEvent = _nex.addSound(primaryClickEvent);
            }
        }
        return primaryClickEvent;
    };
    self.autoClick = function (posid, callback) {

        var priceLevel = self.menuItem[self.name].pricelevel2;

        var priceLevelAttr = "";
        if (self.menuItem[self.name].posid1 == posid) {
            priceLevelAttr = self.menuItem[self.name].pricelevel1;
        } else if (self.menuItem[self.name].posid3 == posid) {
            priceLevelAttr = self.menuItem[self.name].pricelevel3;
        }

        if (self._clickScript().indexOf("updateMultiState") !== -1) {
            _nex.ordering.updateMultiState(posid, priceLevelAttr, self.buttonName, null, function () {
                if (callback !== undefined) {
                    callback();
                }
            });
        } else {
            _nex.ordering.updateSubButton(posid, priceLevelAttr, self.buttonName, null, 1, function () {
                if (callback !== undefined) {
                    callback();
                }
            });
        }
    };
    self.state = function () {

        var subButtonVisibilty = "hidden";
        this.activeSubButton = null;
        if (self.isDown) {
            self.html.addClass("button-down-state");

            subButtonVisibilty = "visible";
            self.subButtonState("less", "posid1", "pricelevel1");
            self.subButtonState("normal", "posid2", "pricelevel2");
            self.subButtonState("more", "posid3", "pricelevel3");

            self.html.data("state", "down");

        } else {
            self.html.removeClass("button-down-state");
            self.subButtonState("less", null, null);
            self.subButtonState("normal", null, null);
            self.subButtonState("more", null, null);
            self.html.data("state", "up");
        }

        // update the onclick of the button
        var next = self.html.find('#nextmenu');
        next.attr("onclick", self._clickScript());

        // update visibility  of the sub buttons
        var subButtons = self.html.find("#subButtons");
        if (subButtons !== undefined) {
            subButtons.css("visibility", subButtonVisibilty);
        }

        // Set Button Text and Price
        self.showButtonText(self.buttonText());
        self.showButtonPrice(self.price());

        // set the active-posid unless it is part of the recipe
        if (self.hasRecipe) {
            self.html.data("active-posid", (self.recipePosidAttr === self.activePosidAttr) ? "" : self.menuItem[self.name][self.activePosidAttr]);
            self.html.data("active-pricelevel", (self.recipePriceLevelAttr === self.activePriceLevelAttr) ? "" : self.menuItem[self.name][self.activePriceLevelAttr]);
        } else {
            self.html.data("active-posid", (!self.isDown) ? "" : self.menuItem[self.name][self.activePosidAttr]);
            self.html.data("active-pricelevel", (!self.isDown) ? "" : self.menuItem[self.name][self.activePriceLevelAttr]);
        }
        self.html.data("item-type", "modifier");

        self.mviUpdate(self.isDown);

        // update nutrition text based on button status, nutrition id, and posid
        self.nutritionUpdate(self.isDown, "calories", self.menuItem[self.name][self.activePosidAttr]);
    };
    self.showButtonText = function (buttonText) {
        var btext = self.html.find('#btext');
        btext.empty();
        btext.append(buttonText);
    }
    self.showButtonPrice = function (buttonPrice) {
        var price = self.html.find('#price');

        if (price.length > 0) {
            price.empty();
            if (buttonPrice > 0) {
                price.append(currency.formatAsDollars(buttonPrice, false));
                price.css("visibility", "visible");
                price.addClass("button-price-hidden");
            } else {
                price.css("visibility", "hidden");
                price.removeClass("button-price-hidden");
            }
        }
    }
    self.subButtonState = function (name, posidAttr, priceLevelAttr) {
        var subButton = self.html.find("#" + name);
        if (subButton !== undefined) {
            var checkMark = subButton.find('#check');
            var active = (self.activePosidAttr === posidAttr);
            checkMark.css("visibility", (active) ? "visible" : "hidden");

            if (active) {
                subButton.addClass("sub-button-down-state");
                this.activeSubButton = subButton;
            } else {
                subButton.removeClass("sub-button-down-state");
            }

            var clickEvent = "void(0)";

            if ((posidAttr !== null) &&
                (posidAttr !== undefined)) {
                // add sub button onclick event
                // when the button in on the recipe and the active posid is a the recipe modifier
                // then add the "-NO" pass the no item
                if (self.hasRecipe) {
                    if ((self.recipePosidAttr === posidAttr) &&
                        (self.activePosidAttr !== "posid3")) {
                        posidAttr = "noposid"; // posid1 is the NO modifier
                    	priceLevelAttr = "pricelevelno";
                    } else if (self.recipePosidAttr === posidAttr) {
                        // this will cause the active posid to be removed from the order
                        // and prevent the recipe posid from being added to the order
                        posidAttr = "";
                        priceLevelAttr = "";
                    }
                }

                var buttonText = subButton.find("#btext" + name);
                if (buttonText.length > 0) {
                    buttonText.empty();
                    buttonText.append(_nex.assets.theme.getTextAttribute("ORDER", name, name.toUpperCase()));
                }

                var posid = (posidAttr !== "") ? self.menuItem[self.name][posidAttr] : "";
                var priceLevel = (priceLevelAttr !== "") ? self.menuItem[self.name][priceLevelAttr] : "";

                if (posid.length > 0) {
                    // show the button price on the sub-button (if a price field exists)
                    var priceField = "price1text";
                    if (posidAttr === "posid1") {
                        priceField = "price0text";
                    } else if (posidAttr === "posid3") {
                        priceField = "price2text";
                    }

                    var priceText = subButton.find("#" + priceField);
                    if (priceText.length > 0) {
                        priceText.empty();

                        if (active) {
                            var mod = _nex.assets.theme.itemByPosid(posid);
                            var modPrice = _nex.assets.theme.itemPrice(mod, priceLevel);

                            if ((modPrice.length > 0) &&
                                (Number(modPrice) > 0) &&
                                self.showPriceFlag()) {
                                priceText.append(currency.formatAsDollars(modPrice, false));
                            }
                        }
                    }
                }

                clickEvent = "_nex.ordering.updateSubButton('" + posid + "','" + priceLevel + "','" + self.buttonName + "',1, event);";
                clickEvent += "_nex.ordering.trackClick('" + self.buttonName + "','" + htmlEscape(self.buttonText()) + "');";

                if (_nex.addSound) {
                    clickEvent = _nex.addSound(clickEvent);
                }
            }

            subButton.attr("onclick", clickEvent);
        }
    };

    // click method puts the button in the down state
    self.click = function (posid) {
        self.isDown = true;

        if (self.hasRecipe) {
            // the active posid to the recipe attribute when the button is enabled
            self.activePosidAttr = self.recipePosidAttr;
            self.activePriceLevelAttr = self.recipePriceLevelAttr;
        } else {
            if (self.menuItem[self.name].posid1 === posid) {
                self.activePosidAttr = "posid1";
                self.activePriceLevelAttr = "pricelevel1";
            } else if (self.menuItem[self.name].posid2 === posid) {
                self.activePosidAttr = "posid2";
                self.activePriceLevelAttr = "pricelevel2";
            } else if (self.menuItem[self.name].posid3 === posid) {
                self.activePosidAttr = "posid3";
                self.activePriceLevelAttr = "pricelevel3";
            } else if (self.menuItem[self.name].noposid === posid) {
                self.activePosidAttr = "noposid";
            	self.activePriceLevelAttr = "pricelevelno";
            }
        }

        self.state();
    };

    // update is called to update the sub buttons or to put the button in the up state
    self.update = function (posid) {

        if (posid === "") {
            posid = self.menuItem[self.name][self.recipePosidAttr];
        }
        // determine the state of the button
        // toggle the button on off
        if (self.menuItem[self.name][self.activePosidAttr] === posid) {
            // the active posid is the one selected - toggle the button on/off
            self.isDown = !self.isDown;
	    } else if ((self.hasRecipe) && (posid === self.menuItem[self.name].noposid)) {
	        self.isDown = false;
        }

        // update sub button
        if (self.isDown) {
            if (self.menuItem[self.name].posid1 === posid) {
                self.activePosidAttr = "posid1";
                self.activePriceLevelAttr = "pricelevel1";
            } else if (self.menuItem[self.name].posid2 === posid) {
                self.activePosidAttr = "posid2";
                self.activePriceLevelAttr = "pricelevel2";
            } else if (self.menuItem[self.name].posid3 === posid) {
                self.activePosidAttr = "posid3";
                self.activePriceLevelAttr = "pricelevel3";
            }
        } else {
            self.activePosidAttr = "posid2";
            self.activePriceLevelAttr = "pricelevel2";
        }

        self.state();
    };

    // override for injecting nutrition info.
    self.nutritionUpdate = function (showCheck, nutritionId, posId) {
        try {
            var nutritionItemElement = self.html.find("#nutritionInfo #" + nutritionId); // element id of the nutrition item
            var removesNutritionText = _nex.assets.theme.getTextAttribute("NUTRITIONINFO", "removesnutrition", "").trim();
            var addsNutritionText = _nex.assets.theme.getTextAttribute("NUTRITIONINFO", "addsnutrition", "").trim();
            var isNegative = false;

            if (removesNutritionText && addsNutritionText && nutritionItemElement && nutritionItemElement.length > 0 && nutritionItemElement[0].innerHTML) {
                // remove the currently prepended nutrition text, if it exists
                if (nutritionItemElement[0].innerHTML.substring(0, removesNutritionText.length) === removesNutritionText) {
                    nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace(removesNutritionText, "").trim();
                }
                else if (nutritionItemElement[0].innerHTML.substring(0, addsNutritionText.length) === addsNutritionText) {
                    nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace(addsNutritionText, "").trim();
                }

                if (posId) {
                    var item = _nex.assets.theme.itemByPosid(posId);

                    if (item) {
                        var nutritionalAttr = _nex.assets.theme.findItemAttribute(item, self.getNutritionalAttributeName(nutritionId));

                        // check for negative values and range 
                        if (nutritionalAttr && nutritionalAttr.value && nutritionalAttr.value.toString().startsWith("-")) {
                            isNegative = true;
                        }
                    }
                }

                if (isNegative && nutritionItemElement[0].innerHTML.toString().startsWith("-")) {
                    // remove leading dash(negative) 
                    nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.substring(1);
                }

                // replace the range divider, if a double dash exists
                nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace("--", "-");

                // reverse the action text if the calories are negative
                if (isNegative) {
                    showCheck = !showCheck;
                }

                // Prepend the nutrition text
                if (showCheck) {
                    nutritionItemElement.prepend(" ").prepend(removesNutritionText);
                } else {
                    nutritionItemElement.prepend(" ").prepend(addsNutritionText);
                }
            }
            else {
                if (nutritionItemElement.length > 0 && nutritionItemElement[0].innerHTML) {

                    // retrieve nutrition info for item and update ui
                    var nutrientValue = null;

                    if (posId) {
                        var item = _nex.assets.theme.itemByPosid(posId);

                        if (item) {
                            var nutritionalAttr = _nex.assets.theme.findItemAttribute(item, self.getNutritionalAttributeName(nutritionId));

                            if (nutritionalAttr && nutritionalAttr.value && nutritionalAttr.value.length > 0) {
                                nutrientValue = nutritionalAttr.value;
                            }
                        }
                    }

                    if (nutrientValue && nutrientValue.toString().startsWith("-")) {
                        // remove leading dash(negative) 
                        nutrientValue = nutrientValue.substring(1);
                    }

                    // replace the range divider, if a double dash exists
                    nutritionItemElement[0].innerHTML = nutritionItemElement[0].innerHTML.replace("--", "-");

                    if (nutrientValue !== null) {
                        nutritionItemElement[0].innerHTML = nutrientValue;
                    }
                }
            }
        } catch (e) {
            _nex.log.logger.publishError(e);
        }
    };
};
_nex.assets.buttons.LessMore.prototype = Object.create(_nex.assets.buttons.SelectOne.prototype);
_nex.assets.buttons.MenuButton = function () {

    _nex.assets.buttons._BaseButton.call(this);

    var self = this;
    self.name = "MENUBUTTON";
    self.buttonId = "menubutton";
    self.currentOrderType = null;

    self.itemsEnabled = function (state) {
        // if it is enabled
        var display = (self.menuItem.enabled.toLowerCase() === "true");

        if (display) {

            // if it isn't dayparted out
            display = _nex.assets.theme.isDayPartActive(self.menuItem[self.name].daypart);

            if (display) {

                // just like the Flash... if we find an enabled button, display is true
                //if multi menu button. enable it if any item is enabled
                if (self.name === "MULTIMENUBUTTON") {
                    display = false;
                    if (self.menuItem.MULTIMENUBUTTON && self.menuItem.MULTIMENUBUTTON.MENUITEM) {
                        for (var i = 0; i < self.menuItem.MULTIMENUBUTTON.MENUITEM.length; i++) {
                            var mmItem = self.menuItem.MULTIMENUBUTTON.MENUITEM[i];
                            if (mmItem.hasOwnProperty("enabled") && mmItem.enabled.toLowerCase() === "true") {
                                if (mmItem.SELECTONE && _nex.assets.theme.itemIsAvailable(mmItem.SELECTONE.posid)) {
                                    // uncomment for troubleshooting
                                    //console.debug("showing multi menu button because one of the child buttons is enabled!");
                                    //console.debug(mmItem);
                                    display = true;
                                    break;
                                }
                            } else {
                                console.debug("Item is not enabled", mmItem);
                            }
                        }
                    }

                    //bail out if no items were available
                    if (!display) {
                        return display;
                    }
                    //uncomment for troubleshooting
                    //console.log("Currently set to " + display);
                }
                //end Flash

                // In the Flash alcohol is done here... We do it later.
                var menuToSearch = _nex.ordering.menus[Number(self.nextMenu()) - 1];
                if (menuToSearch) {

                    var template = _nex.assets.templateManager.findTemplate(menuToSearch.template);
                    if ((template !== null) &&
                        (template.classname !== undefined) &&
                        (template.classname.toLowerCase() !== "orderreview") &&
                        (template.classname.toLowerCase() !== "buffet") &&
                        (template.classname.toLowerCase() !== "buffetreservation") &&
                        (template.classname.toLowerCase() !== "checkout") &&
                        (template.classname.toLowerCase() !== "merchandising") &&
                        (template.classname.toLowerCase() !== "pager") &&
                        (template.classname.toLowerCase() !== "scanitems") &&
                        (template.classname.toLowerCase() !== "smsprompt") &&
                        (template.classname.toLowerCase() !== "weighitem")) {

                        var currentKey = menuToSearch.id.toString() + ",";
                        if (state === undefined) {
                            state = "";
                        }

                        //console.debug("current state: " + state);
                        if (state.indexOf(currentKey) >= 0) {
                            console.log("Found a loop in processing the menu enabled logic. Existing that loop. Menu: " + menuToSearch.id.toString());
                            return display;
                        }
                        else {
                            state = state + currentKey;
                        }

                        if (template.hasOwnProperty("htmlsrc") && (template.htmlsrc.length > 0)) {
                            // show static menus
                            display = true;
                        } else {
                            // If it is not a MULTIMENUBUTTON search forward.
                            // Flash version:
                            //var nextItems = nextMenuClip.Template.GetAvailableItems(state);
                            //if (nextItems.length() == 0) {
                            //    display = false;
                            //}
                            if (self.name !== "MULTIMENUBUTTON") {
                                if (_nex.assets.theme.system.USERINTERFACE.hasOwnProperty("searchmenubuttons") &&
                                    _nex.assets.theme.system.USERINTERFACE.searchmenubuttons.toString().toLowerCase() === "true") {
                                    var menuItems = _nex.ordering.getAvailableButtons(menuToSearch, state);
                                    if (menuItems.length === 0) {
                                        console.log("hiding menu button because no items are available");
                                        display = false;
                                    }
                                }
                            }
                        }

                    }
                }
            }
        }

        if (display) {
            var alcoholEnabled = false;
            if (_nex.context === "UX") {
                alcoholEnabled = _nex.orderManager.currentOrder.alcoholEnabled;
            } else {
                alcoholEnabled = _iorderfast.ordering.alcoholEnabled;
            }

            if ((!alcoholEnabled) && _nex.assets.theme.menuHasAlcohol(self.nextMenu())) {
                display = false;
            }
        }

        // Check if this menu is visible for online ordering.
        if ((display) && self.menuItem[self.name].hasOwnProperty("VISIBILITY")) {
            if (_nex.context !== "UX") {
                if (_nex.context !== 'mobileApp') {
                    display = self.menuItem[self.name].VISIBILITY.online.toLowerCase() === "true";
                } else {
                    display = self.menuItem[self.name].VISIBILITY.mobile.toLowerCase() === "true";
                }
            } else {
                if (self.menuItem[self.name].VISIBILITY.hasOwnProperty("kiosk")) {
                    display = self.menuItem[self.name].VISIBILITY.kiosk.toLowerCase() === "true";

                    if (display && 
                        self.menuItem[self.name].VISIBILITY.hasOwnProperty("devicenamefilter") &&
                        self.menuItem[self.name].VISIBILITY.devicenamefilter.length > 0) {

                        var devicefilter = self.menuItem[self.name].VISIBILITY.devicenamefilter;
                        //if there is a comma in the list then append that to the PCID to find the device.
                        //this is done for backwards compat because the new way of saving the device list appends 
                        //a comma to each device, the old code didn't have commas and the device names just ran together
                        var postFix = "";
                        if (devicefilter.indexOf(",") > 0)
                        {
                            postFix = ",";
                        }
										
                        if (devicefilter.toLowerCase().indexOf(_nex.device.computerName().toLowerCase() + postFix, 0) == -1) {
                            display = false;
                        }else {
                            display = true;
                        }
                    }
                }
            }
        }

        return display;
    };

    self.descriptionText = function () {
        var desc = "";

        if (self.menuItem[self.name].showdescription.toLowerCase() === "true") {
            desc = self.getDescriptionFromNextMenu(self.nextMenu(), 0);
        }
        else if (self.menuItem && self.menuItem.MENUBUTTON && self.menuItem.MENUBUTTON["DESC"]) {
            desc = itemFormatting.buttonText(_nex.assets.theme.itemTextByType(self.menuItem[self.name], "DESC"));
        }
        return itemFormatting.buttonText(desc);
    };

    self.buttonText = function () {
        return itemFormatting.buttonText(_nex.assets.theme.itemTextByType(self.menuItem[self.name], "BUTTONTEXT")); // TODO - multi-lingual; does not work for NEXTEP Mobile
    };

    self.discountText = function () {
        return itemFormatting.buttonText(_nex.assets.theme.itemTextByType(self.menuItem[self.name], "DISCOUNTTEXT")); // TODO - multi-lingual; does not work for NEXTEP Mobile
    };

    self.image = function () {
        return itemFormatting.buttonImage(self.menuItem[self.name].image);
    };

    self.bgimage = function () {
        //the background image of a menu button is only used if the current menu's template is setting the drag along bg
        if (self.menuItem[self.name].bgr && self.menuItem[self.name].bgr.length > 0) {
            return itemFormatting.buttonImage(self.menuItem[self.name].bgr);
        }
        return "";
    };

    self.clickEvent = function () {
        var script = "";

        var hasMenuPathDiscount = false;
        
        // check for manager approval on alcohol
        var approvalNeeded = false;
        if (_nex.context === "UX") {
            if (_nex.manager.theme.system.ORDERREVIEW.hasOwnProperty("alcoholapprovalrequired") && _nex.manager.theme.system.ORDERREVIEW.alcoholapprovalrequired === "true") {
                approvalNeeded = true;
            }
        }

        // Check if this menu has a discount on it.
        if (self.menuItem && self.menuItem[self.name].discountid && _nex.context === "UX") {
            hasMenuPathDiscount = true;
        }

        // if manager approval is needed for alcohol, do not show the age verification popup
        if (!_nex.ordering.order.ageVerified &&
             _nex.assets.theme.menuHasAlcohol(self.nextMenu()) &&
             !approvalNeeded) {
            if (hasMenuPathDiscount) {
                script = "_nex.ordering.ageVerificationPrompt(" + self.nextMenu() + ");";
                script += "_nex.orderManager.currentOrder.currentMenuDiscount = '" + self.menuItem[self.name].discountid + "';";
            }
            else {
                script = "_nex.ordering.ageVerificationPrompt(" + self.nextMenu() + ");";
            }
        } else {
            script = "_nex.ordering.setDragALong('" + self.buttonName + "');";
            if (hasMenuPathDiscount) {
                if (self.discountText()) {
                    script += "_nex.ordering.menuDiscountVerificationPrompt(" + self.nextMenu() + ", '" + self.menuItem[self.name].discountid + "', '" + self.menuItem.buttonnumber + "');";
                }
                else {
                    script += "_nex.ordering.loadMenu(" + self.nextMenu() + ");";
                    script += "_nex.orderManager.currentOrder.currentMenuDiscount = '" + self.menuItem[self.name].discountid + "';";
                }
            }
            else {
                script += "_nex.ordering.loadMenu(" + self.nextMenu() + ");";
            }

        }
        return script;
    };

    self.showPriceFlag = function () {
        return false;
    };

    self.nextMenu = function () {
        return self.menuItem[self.name].nextmenu;
    };

    self.canShow = function () {
        var actions = self.getProperty("ACTION", []);
        if (actions) {
            for (var i = 0; i < actions.length; i++) {
                if (actions[i].type.toLowerCase() === "filter") {
                    var orderTypes = objectToArray(actions[i].MENUFILTER.ORDERTYPE);
                    if (orderTypes && orderTypes.length) {
                        var currentOrderType = getCurrentOrderType();
                        if (!currentOrderType) {
                            return false;
                        }

                        if (_nex.context === "UX") {
                            for (var ot = 0; ot < orderTypes.length; ot++) {
                                if (orderTypes[ot].name === currentOrderType) {
                                    return true;
                                }
                            }

                            return false;
                        }
                        else if (0 > orderTypes.indexOf(currentOrderType)) {
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }

    function getCurrentOrderType() {
        if (self.currentOrderType) {
            return self.currentOrderType;
        }

        if (_nex.context === "UX") {
            if (_nex.orderManager.currentOrder.ordertype) {
                self.currentOrderType = _nex.orderManager.currentOrder.ordertype;
            }
            else if (_nex.futureOrderManager._selectedOrderMethod) {
                self.currentOrderType = _nex.futureOrderManager._selectedOrderMethod;
            }
        }
        else {
            self.currentOrderType = _iorderfast.checkoutService.serviceType();
        }

        if (self.currentOrderType == 'pickup') {
            self.currentOrderType = 'takeout';
        }

        return self.currentOrderType;
    }
};
_nex.assets.buttons.MenuButton.prototype = Object.create(_nex.assets.buttons._BaseButton.prototype);

// blank button
_nex.assets.buttons.More = function () {

    _nex.assets.buttons._BaseButton.call(this);

    var self = this;

    self.name = "MORE";
    self.buttonId = "moreforward";

    self.buttonText = function () {
        return _nex.assets.theme.getTextAttribute("ORDER", "scroll","MORE");
    };

    self.clickEvent = function () {
        return "_nex.ordering.scrollMenu();";
    };

    self.enabled = function () {
        return (_nex.context === "UX");
    };
};
_nex.assets.buttons.More.prototype = Object.create(_nex.assets.buttons._BaseButton.prototype);
// multi-menu button
_nex.assets.buttons.MultiMenuButton = function () {

    _nex.assets.buttons.MenuButton.call(this);

    var self = this;
    self.name = "MULTIMENUBUTTON";
    self.clickEvent = function () {
        var result = "_nex.ordering.setDragALong('" + self.buttonName + "');";
        result += "_nex.ordering.loadMenuAndButtons(" + self.nextMenu() + ",'" + self.buttonName + "');";
        return result;
    };
    self.getMenuItems = function () {
        return self.menuItem.MULTIMENUBUTTON.MENUITEM;
    };
};
_nex.assets.buttons.MultiMenuButton.prototype = Object.create(_nex.assets.buttons.MenuButton.prototype);
// select many item
_nex.assets.buttons.SelectManyItem = function () {

    _nex.assets.buttons.SelectOne.call(this);

    var self = this;
    self.hasRecipe = false;
    self.isSelected = false;
    self.name = "SELECTMANYITEM";
    self.buttonId = "selectmanyitem";
    self.itemType = "item";
    self.noItemSelected = false;

    // Initial load of the item when coming to the menu.
    self.loadItem = function () {

        self.item = _nex.assets.theme.itemByPosid(self.menuItem[this.name].posid);

        var currentItem = _nex.ordering.currentItem();
        if ((currentItem !== null) && (self.item !== null)) {
            var item = _nex.assets.theme.itemByPosid(currentItem.posid);
            // determine if the modifier is on the recipe
            if (item && item.RECIPE) {
                item.RECIPE = $.isArray(item.RECIPE) ? item.RECIPE : new Array(item.RECIPE);
                for (var i = 0; (i < item.RECIPE.length) && (!self.hasRecipe) ; i++) {
                    self.hasRecipe = (item.RECIPE[i].posid === self.item.posid);
                }
            }

            // determine if the item is already on the order
            if ((currentItem.ITEM !== undefined) &&
                (currentItem.ITEM.length > 0)) {

                for (var j = 0; (j < currentItem.ITEM.length) && (!self.isSelected) ; j++) {
                    if (self.hasRecipe) {
                        if ((currentItem.ITEM[j].posid === self.noPosId(self.item.posid))) {
                            // In this case the item itself wasn't selected, but the no version of the item.
                            // Set a flag to indicate the no item was selected, so when we go back to this item, it doesn't show as checked.
                            self.noItemSelected = true;
                        }
                    } else {
                        self.isSelected = (currentItem.ITEM[j].posid === self.item.posid);
                    }
                }
            }
        }
    };

    self.nextMenu = function () {
        return "";
    };

    self.noPosId = function (posid) {
        return _nex.assets.theme.getPosidNo(posid);
    };

    self.itemNo = function (posid) {
        return _nex.assets.theme.getItemNo(posid);
    };

    // Respond to a click on the button.
    self.clickEvent = function () {
        var posid = (self.hasRecipe) ? self.noPosId(self.item.posid) : self.item.posid;
        var result = "_nex.ordering.addManyModifier('" + posid + "','" + self.priceLevel() + "','" + self.buttonName + "');";
        return result;
    };

    self.autoClick = function (callback) {
        var posid = (self.hasRecipe) ? self.noPosId(self.item.posid) : self.item.posid;
        _nex.ordering.addManyModifier(posid, self.priceLevel(), self.buttonName, function () {
            if (callback !== undefined) {
                callback();
            }
        });
    };

    // Updates the state of the checkbox.
    self.state = function () {

        var $checkMark = self.html.find('#check');
        var showCheck = false;
        if (self.hasRecipe && !self.noItemSelected) {
            self.html.addClass("button-down-state");
            self.html.data("state", "down");
            showCheck = true;
            self.isComesWithVisible(true);
        } else {

            if (self.isSelected) {
                self.html.addClass("button-down-state");
                self.html.data("state", "down");
                showCheck = true;
            } else {
                self.html.removeClass("button-down-state");
                self.html.data("state", "up");
            }
            
            self.isComesWithVisible(false);
        }

        if (showCheck) {
            $checkMark = self.html.find('#check');
            if ($checkMark !== undefined) {
                $checkMark.removeClass("button-many-unselected");
                $checkMark.addClass("button-many-selected");
            }

        }

        self.html.data("item-type", self.itemType);

        // Update will call mviUpdate as well.
        self.update();
    };

    // Updates the text on the button if a recipe is being used.
    self.update = function () {

        if (self.hasRecipe) {
            var modText = self.buttonText();
            if (self.html.data("state") === "up") {
                var mod = self.itemNo(self.item.posid);
                if (mod !== null) {
                    modText = itemFormatting.buttonText(_nex.assets.theme.itemTextByType(mod, "BUTTONTEXT"));
                }
            }

            var btext = self.html.find('#btext');
            btext.empty();
            btext.append(modText);
        }

        self.mviUpdate(self.html.data("state") === "down");

        // update nutrition text based on button status, nutrition id, and posid
        self.nutritionUpdate(self.html.data("state") === "down", "calories", self.menuItem[this.name].posid);
    };

};
_nex.assets.buttons.SelectManyItem.prototype = Object.create(_nex.assets.buttons.SelectOne.prototype);
_nex.assets.buttons.SelectManyModifier = function () {

    _nex.assets.buttons.SelectManyItem.call(this);

    var self = this;
    self.name = "SELECTMANYMODIFIER";
    self.buttonId = "selectmanyof";
    self.itemType = "modifier";
};
_nex.assets.buttons.SelectManyModifier.prototype = Object.create(_nex.assets.buttons.SelectManyItem.prototype);
/* SELECT NE button */
_nex.assets.buttons.SelectNE = function () {

    _nex.assets.buttons.SelectOne.call(this);

    var self = this;
    self.hasRecipe = false;
    self.recipePosidAttr = "";
    self.recipePriceLevelAttr = "";
    self.isDown = false;
    self.activePosidAttr = "posid2";
    self.activePriceLevelAttr = "pricelevel2";
    self.modQuantity = 0;
    self.name = "SELECTNE";
    self.includedMod = false;
    self.buttonInfo = function () {
        return {
            "name": self.buttonName,
            "removeposid": self.menuItem[self.name].posid1,
            "removequantity": -1,
            "defaultposid": self.menuItem[self.name].posid2,
            "defaultquantity": 1,
            "chargeableposid": self.menuItem[self.name].posid3,
            "chargeablequantity": 2,
            "activeposidattr": self.activePosidAttr,
            "activepricelevelattr": self.activePriceLevelAttr,
            "posid1": self.menuItem[self.name].posid1,
            "posid2": self.menuItem[self.name].posid2,
            "posid3": self.menuItem[self.name].posid3
        };
    };
	self.noPosid = function () {
	    return self.menuItem[self.name].posid1 || "";
	};
	self.noPriceLevel = function () {
	    return self.menuItem[self.name].pricelevel1 || "";
	};
	self.isIncludedMod = function () {
	    return (self.html.data("active-posid") === self.menuItem[self.name].posid2);
	}
	self.showChargePrice = function () {
	    if (self.isIncludedMod() == false) {
	        self.showButtonPrice(self.getprice("posid3", "pricelevel3"));
	    };
	};
	self.resetChargePrice = function () {
	    self.showButtonPrice(self.price());
	};
    // set the initial state of the button when the template is loaded
    self.loadItem = function () {

        self.item = _nex.assets.theme.itemByPosid(self.menuItem[self.name].posid2);

        var currentItem = _nex.ordering.currentItem();
        if (currentItem !== null) {

            // get recipe items since item on the order has the minimum info
            var recipe = _nex.assets.theme.itemRecipe(currentItem.posid);
            // determine if the modifier is on the recipe
            for (var i = 0; (i < recipe.length) && (!self.hasRecipe) ; i++) {
                if (recipe[i].posid === self.menuItem[self.name].posid1) {
                    self.hasRecipe = true;
                    self.recipePosidAttr = "posid1";
                    self.recipePriceLevelAttr = "pricelevel1";
                } else if (recipe[i].posid === self.menuItem[self.name].posid2) {
                    self.hasRecipe = true;
                    self.recipePosidAttr = "posid2";
                    self.recipePriceLevelAttr = "pricelevel2";
                } else if (recipe[i].posid === self.menuItem[self.name].posid3) {
                    self.hasRecipe = true;
                    self.recipePosidAttr = "posid3";
                    self.recipePriceLevelAttr = "pricelevel3";
                }
            }

            // determine if the item is already on the order
            var found = false;
            if ((currentItem.ITEM !== undefined) &&
                (currentItem.ITEM.length > 0)) {

                for (var j = 0; (j < currentItem.ITEM.length) && (!self.isOnOrder) ; j++) {
                    if ((currentItem.ITEM[j].posid === (self.menuItem[self.name].posid1)) &&
                        (currentItem.ITEM[j].menuid === _nex.ordering.currentMenu.id)) {
                        found = true; // posid1 is the no item
                        self.activePosidAttr = "posid1";
                        self.activePriceLevelAttr = "pricelevel1";
                    } else if ((currentItem.ITEM[j].posid === (self.menuItem[self.name].posid2)) &&
                        (currentItem.ITEM[j].menuid === _nex.ordering.currentMenu.id)) {
                        found = true;
                        self.activePosidAttr = "posid2";
                        self.activePriceLevelAttr = "pricelevel2";
                    } else if ((currentItem.ITEM[j].posid === (self.menuItem[self.name].posid3))  &&
                        (currentItem.ITEM[j].menuid === _nex.ordering.currentMenu.id)) {
                        found = true;
                        self.activePosidAttr = "posid3";
                        self.activePriceLevelAttr = "pricelevel3";
                    }
                }
            }

            if ((found) ||
                (!found && self.hasRecipe)) {
                self.isDown = true;

                if (self.hasRecipe) {
                    self.activePosidAttr = self.recipePosidAttr;
                    self.activePriceLevelAttr = self.recipePriceLevelAttr;
                }
            }
        }
    };
    self.nextMenu = function () {
        return "";
    };
    self.buttonId = "selectne";
    self.itemsEnabled = function () {
        return _nex.assets.theme.itemIsAvailable(self.menuItem[self.name].posid1) &&
                _nex.assets.theme.itemIsAvailable(self.menuItem[self.name].posid2) &&
                _nex.assets.theme.itemIsAvailable(self.menuItem[self.name].posid3);
    };
    self.buttonText = function () {
        var posidAttr = self.activePosidAttr;
        var priceLevelAttr = self.activePriceLevelAttr;
        if ((self.hasRecipe) && (!self.isDown)) {
            posidAttr = "posid1";
            priceLevelAttr = "pricelevel1";
        }
        var activeItem = _nex.assets.theme.itemByPosid(self.menuItem[self.name][posidAttr]);
        return itemFormatting.buttonText(_nex.assets.theme.itemTextByType(activeItem, "BUTTONTEXT", self.menuItem[self.name][priceLevelAttr]));
    };
    self.image = function () {
        var result = "";
        if (self.item && self.item.hasOwnProperty("DETAIL")) {
            result = itemFormatting.buttonImage(self.item.DETAIL.image);
        }
        return result;
    };
    self.hasPosid = function (posid) {
        return (self.menuItem[self.name].posid1 === posid) ||
            (self.menuItem[self.name].posid2 === posid) ||
            (self.menuItem[self.name].posid3 === posid);
    };
	self._getQuantity = function (posid) {

	    var info = self.buttonInfo();
	    var quantity = info.defaultquantity;

	    if(self.isDown && (posid === self.menuItem[self.name][self.activePosidAttr])) {
	        quantity = self.modQuantity;
	    } else if (posid === info.removeposid) {
	        quantity = info.removequantity;
	    } else if (posid === info.chargeableposid) {
	        quantity = info.chargeablequantity;
	    }

	    return quantity;
	};
	self.clickEvent = function () {
	    return "void(0);"; // default click event is void since the click event script changes based on the state of the button
	};
	self._clickScript = function () {
        // when button is part of a recipe and the button and button is in the up state then the no modifier needs to be removed from the order
        var posidAttr = "posid2";
        var priceLevelAttr = "pricelevel2";

        if ((self.hasRecipe) && (!self.isDown)) {
            posidAttr = "posid1";
            priceLevelAttr = "pricelevel1";
        }

        var primaryClickEvent = "_nex.ordering.updateMultiState('" + self.menuItem[self.name][posidAttr] + "','" + self.menuItem[self.name][priceLevelAttr] + "','" + self.buttonName + "', event);";
        var trackAndSound = true;
        if (self.isDown) {
            var subButtons = self.html.find("#subButtons");
            if (subButtons.length === 0) {
                // determine if there are sub buttons; if no sub buttons exist then treat the entire button as a sub-button
                if (self.hasRecipe) {
                    posidAttr = "posid1";
                    priceLevelAttr = "pricelevel1";
                } else {
                    posidAttr = self.activePosidAttr;
                    priceLevelAttr = self.activePriceLevelAttr;
                }

                var posid = (posidAttr !== "") ? self.menuItem[self.name][posidAttr] : "";
                var priceLevel = (priceLevelAttr !== "") ? self.menuItem[self.name][priceLevelAttr] : "";

                primaryClickEvent = "_nex.ordering.updateSubButton('" + posid + "','" + priceLevel + "','" + self.buttonName + "'," + self._getQuantity(posid).toString() + ", event);";
            } else {
                primaryClickEvent = "void(0)";
                trackAndSound = false;
            }
        }

        if (trackAndSound) {
            primaryClickEvent += "_nex.ordering.trackClick('" + self.buttonName + "','" + htmlEscape(self.buttonText()) + "');";

            if (_nex.addSound) {
                primaryClickEvent = _nex.addSound(primaryClickEvent);
            }
        }

        return primaryClickEvent;
	};

    self.autoClick = function (posid, callback) {

        var priceLevel = self.menuItem[self.name].pricelevel2;

        if (self.menuItem[self.name].posid1 == posid) {
            priceLevel = self.menuItem[self.name].pricelevel1;
        } else if (self.menuItem[self.name].posid3 == posid) {
            priceLevel = self.menuItem[self.name].pricelevel3;
        }

        if (self._clickScript().indexOf("updateMultiState") !== -1) {
            _nex.ordering.updateMultiState(posid, priceLevel, self.buttonName, null, function () {
                if (callback !== undefined) {
                    callback();
                }
            });
        } else {
            _nex.ordering.updateSubButton(posid, priceLevel, self.buttonName, null, self._getQuantity(posid).toString(), function () {
                if (callback !== undefined) {
                    callback();
                }
            });
        }
    };
    self.state = function () {

        var subButtonVisibilty = "hidden";
        if (self.isDown) {
            self.html.addClass("button-down-state");

            subButtonVisibilty = "visible";
            self.subButtonState("none", "posid1", "pricelevel1");
            self.subButtonState("normal", "posid2", "pricelevel2");
            self.subButtonState("extra", "posid3", "pricelevel3");

            self.html.data("state", "down");

        } else {
            self.html.removeClass("button-down-state");
            self.subButtonState("none", null, null); // disable the button by not passing a posid attribute
            self.subButtonState("normal", null, null);
            self.subButtonState("extra", null, null);
            self.html.data("state", "up");
        }

        // update the onclick of the button
        var next = self.html.find('#nextmenu');
        next.attr("onclick", self._clickScript());

        // update visibility  of the sub buttons
        var subButtons = self.html.find("#subButtons");
        if (subButtons !== undefined) {
            subButtons.css("visibility", subButtonVisibilty);
        }

        // Set Button Text and Price
        self.showButtonText(self.buttonText());
        self.showButtonPrice(self.price());

        // set the active-posid unless it is part of the recipe
        if (self.hasRecipe) {
            self.html.data("active-posid", (self.recipePosidAttr === self.activePosidAttr) ? "" : self.menuItem[self.name][self.activePosidAttr]);
            self.html.data("active-pricelevel", (self.recipePriceLevelAttr === self.activePriceLevelAttr) ? "" : self.menuItem[self.name][self.activePriceLevelAttr]);
        } else {
            self.html.data("active-posid", (!self.isDown) ? "" : self.menuItem[self.name][self.activePosidAttr]);
            self.html.data("active-pricelevel", (!self.isDown) ? "" : self.menuItem[self.name][self.activePriceLevelAttr]);
        }

        self.html.data("item-type", "modifier");

	    if ((self.isDown) && (self.modQuantity === 0)) {
	        self.modQuantity = (self.menuItem[self.name][self.activePosidAttr] === self.buttonInfo().removeposid) ? self.buttonInfo().removequantity : 1;
	    } else if(!self.isDown) {
	        self.modQuantity = 0;
	    }

	    self.mviUpdate(self.isDown);

        // update nutrition text based on button status, nutrition id, and posid
	    self.nutritionUpdate(self.isDown, "calories", self.menuItem[self.name][self.activePosidAttr]);
    };
    self.showButtonText = function (buttonText) {
        var btext = self.html.find('#btext');
        btext.empty();
        btext.append(buttonText);
    }
    self.showButtonPrice = function (buttonPrice) {
        var price = self.html.find('#price');

        if (price.length > 0) {
            price.empty();
            if (buttonPrice > 0) {
                price.append(currency.formatAsDollars(buttonPrice, false));
                price.css("visibility", "visible");
                price.addClass("button-price-hidden");
            } else {
                price.css("visibility", "hidden");
                price.removeClass("button-price-hidden");
            }
        }
    }
    self.price = function () {
        var posidAttr = self.activePosidAttr;
        var priceLevelAttr = self.activePriceLevelAttr;
        if ((self.hasRecipe) && (!self.isDown)) {
            posidAttr = "posid1";
            priceLevelAttr = "pricelevel1";
        }

        return self.getprice(posidAttr, priceLevelAttr);
    };
    self.getprice = function (posidAttr, priceLevelAttr) {

        if (posidAttr === undefined) {
            posidAttr = self.activePosidAttr;
        };
        if (priceLevelAttr === undefined) {
            priceLevelAttr = self.activePosidAttr;
        };

        var activeItem = _nex.assets.theme.itemByPosid(self.menuItem[self.name][posidAttr]);

        var itemPrice = _nex.assets.theme.itemPrice(activeItem, self.menuItem[self.name][priceLevelAttr]);
        if ((itemPrice.length > 0) && (self.showPriceFlag())) {
            return Number(itemPrice);
        } else {
            return 0.0;
        }
    };
    self._isOnCurrentItem = function (posid) {
	    var found = false;

	    var currentItem = _nex.ordering.currentItem();
	    if (currentItem && currentItem.hasOwnProperty("ITEM")) {
	        for (var i = 0; (i < currentItem.ITEM.length) && (!found) ; i++) {
	            found = (currentItem.ITEM[i].posid === posid);
	        }
	    }

	    return found;
	};
    self.subButtonState = function (name, posidAttr, priceLevelAttr) {
        var subButton = self.html.find("#" + name);
        if (subButton !== undefined) {
            var checkMark = subButton.find('#check');
            var active = (self.activePosidAttr === posidAttr);
            checkMark.css("visibility", (active) ? "visible" : "hidden");

            if (active) {
                subButton.addClass("sub-button-down-state");
            } else {
                subButton.removeClass("sub-button-down-state");
            }

            var clickEvent = "void(0)";

            if ((posidAttr !== null) &&
                (posidAttr !== undefined)) {
                // add sub button onclick event
                // when the button in on the recipe and the active posid is a the recipe modifier
                // then add the "-NO" pass the no item
                if (self.hasRecipe) {
                    if ((self.recipePosidAttr === posidAttr) &&
                        (self.activePosidAttr !== "posid3")) {
                        posidAttr = "posid1"; // posid1 is the NO modifier
                        priceLevelAttr = "pricelevel1";
                    } else if ((self.recipePosidAttr === posidAttr) &&
                        (self.activePosidAttr === "posid3")) {
                        // this will cause the active posid to be removed from the order
                        // and prevent the recipe posid from being added to the order
                        posidAttr = "";
                        priceLevelAttr = "";
                    }
                }

                var buttonText = subButton.find("#btext" + name);
                if (buttonText.length > 0) {
                    buttonText.empty();
                    buttonText.append(_nex.assets.theme.getTextAttribute("ORDER", name, name.toUpperCase()));
                }

                var posid = (posidAttr !== "") ? self.menuItem[self.name][posidAttr] : "";
                var priceLevel = (priceLevelAttr !== "") ? self.menuItem[self.name][priceLevelAttr] : "";
	            var splitMod = (self._isOnCurrentItem(self.buttonInfo().defaultposid) && 
	                            self._isOnCurrentItem(self.buttonInfo().chargeableposid));

                if (posid.length > 0) {
                    // show the button price on the sub-button (if a price field exists)
                    var priceField = "price1text";
                    if (posidAttr === "posid1") {
                        priceField = "price0text";
	                    if (!self.hasRecipe) {
	                        posid = (self.activePosidAttr === "posid3") ? self.menuItem[self.name].posid3 : self.menuItem[self.name].posid2; // this will cause the mod to be removed from the order when the none is touched 
	                    } 
	                } else if (posidAttr === "posid2") {
	                    priceField = "price1text";
	                    if (splitMod) {
	                        posid = self.menuItem[self.name][self.activePosidAttr];
	                        priceLevel = self.menuItem[self.name][self.activePriceLevelAttr];
	                        active = false;
	                        checkMark.css("visibility", "hidden");
	                    } else if (self.activePosidAttr === "posid3") {
	                        // the normal button is to show the price and text of the extra button
	                        posid = self.menuItem[self.name][self.activePosidAttr];
	                        priceLevel = self.menuItem[self.name][self.activePriceLevelAttr];

	                        if (self.modQuantity === 1) {
	                            active = true;
	                            checkMark.css("visibility", "visible");
	                        }
	                    } else if ((self.activePosidAttr === "posid2") &&
	                        (self.modQuantity > 1)) {
	                        active = false;
	                        checkMark.css("visibility", "hidden");
	                    }
                    } else if (posidAttr === "posid3") {
                        priceField = "price2text";

	                    if (splitMod) {
	                        active = true;
	                        checkMark.css("visibility", "visible");
	                    } else if (self.activePosidAttr === "posid2") {
	                        posid = self.menuItem[self.name][self.activePosidAttr];
	                        priceLevel = self.menuItem[self.name][self.activePriceLevelAttr];
	                        active = false;
	                        if (self.modQuantity > 1) {
	                            checkMark.css("visibility", "visible");
	                        }
	                    } else if (self.modQuantity > 1) {
	                        active = true;
	                    } else {
	                        active = false;
	                        checkMark.css("visibility", "hidden");
	                    }
	                }

                    var priceText = subButton.find("#" + priceField);
                    if (priceText.length > 0) {
                        priceText.empty();

                        if (active) {
                            var mod = _nex.assets.theme.itemByPosid(posid);
                            var modPrice = _nex.assets.theme.itemPrice(mod, priceLevel);

                            if ((modPrice.length > 0) &&
                                (Number(modPrice) > 0) &&
                                self.showPriceFlag()) {
	                            if (self.modQuantity > 1) {
	                                modPrice = (Number(modPrice) * self.modQuantity).toString();
	                            }
                                priceText.append(currency.formatAsDollars(modPrice, false));
                            }
                        }
                    }
                }

	            if (((posidAttr === "posid2") || (posidAttr === "posid3")) && splitMod) {
	                clickEvent = "_nex.ordering.updateSubButton('" + posid + "','" + priceLevel + "','" + self.buttonName + "', 1, event);";
	            } else if ((posidAttr === "posid2") &&
	                (self.activePosidAttr === "posid3") &&
	                (self.modQuantity === 2)) {
	                clickEvent = "_nex.ordering.updateModifierQuantity('" + _nex.ordering.currentItemIndex() + "','-1','" + posid + "','" + self.buttonName + "');";
	            } else if ((posidAttr === "posid3") &&
	                ((self.activePosidAttr === "posid2") || (self.activePosidAttr === "posid3")) &&
	                (self.modQuantity <= 1)) {
	                clickEvent = "_nex.ordering.updateModifierQuantity('" + _nex.ordering.currentItemIndex() + "','1','" + posid + "','" + self.buttonName + "');";
	            } else {
	                clickEvent = "_nex.ordering.updateSubButton('" + posid + "','" + priceLevel + "','" + self.buttonName + "'," + self._getQuantity(posid).toString() + ", event);";
	            }

	            clickEvent += "_nex.ordering.trackClick('" + self.buttonName + "','" + htmlEscape(self.buttonText()) + "');";

	            if (_nex.addSound) {
	                clickEvent = _nex.addSound(clickEvent);
	            }
            }

            subButton.attr("onclick", clickEvent);
        }
    };

    // click method puts the button in the down state
    self.click = function (posid) {
        self.isDown = true;

        if (self.hasRecipe) {
            // the active posid to the recipe attribute when the button is enabled
            self.activePosidAttr = self.recipePosidAttr;
        } else {
            if (self.menuItem[self.name].posid1 === posid) {
                self.activePosidAttr = "posid1";
                self.activePriceLevelAttr = "pricelevel1";
            } else if (self.menuItem[self.name].posid2 === posid) {
                self.activePosidAttr = "posid2";
                self.activePriceLevelAttr = "pricelevel2";
            } else if (self.menuItem[self.name].posid3 === posid) {
                self.activePosidAttr = "posid3";
                self.activePriceLevelAttr = "pricelevel3";
            }
        }

        self.state();
    };

    // update is called to update the sub buttons or to put the button in the up state
    self.update = function (posid, quantity) {

	    quantity = quantity || "1";
	    quantity = Number(quantity);

        if (posid === "") {
            posid = self.menuItem[self.name][self.recipePosidAttr];
        }

	    var splitMod = (self._isOnCurrentItem(self.buttonInfo().defaultposid) &&
	                            self._isOnCurrentItem(self.buttonInfo().chargeableposid));

        // determine the state of the button
        // 1. always turn the button off it is the NO posid (posid1)
        // 2. toggle the button on off
        if (self.menuItem[self.name].posid1 === posid) {
            self.isDown = false;
	    } else if (splitMod) {
	        if ((self.menuItem[self.name][self.activePosidAttr] === posid) && 
	            (self.buttonInfo().chargeableposid === posid)) {
	            self.isDown = false;
	        }
	    } else if ((self.menuItem[self.name][self.activePosidAttr] === posid) &&
	                (self.modQuantity === quantity)) {
	        // the active posid is the one selected - toggle the button on/off
	        self.isDown = !self.isDown; 
	    }
        self.modQuantity = quantity;

        // update sub button
        if (self.isDown) {
            if (self.menuItem[self.name].posid1 === posid) {
                self.activePosidAttr = "posid1";
                self.activePriceLevelAttr = "pricelevel1";
            } else if (self.menuItem[self.name].posid2 === posid) {
                self.activePosidAttr = "posid2";
                self.activePriceLevelAttr = "pricelevel2";
            } else if (self.menuItem[self.name].posid3 === posid) {
                self.activePosidAttr = "posid3";
                self.activePriceLevelAttr = "pricelevel3";
            }
        } else {
            self.activePosidAttr = "posid2";
            self.activePriceLevelAttr = "pricelevel2";
        }

        self.state();
    };
};
_nex.assets.buttons.SelectNE.prototype = Object.create(_nex.assets.buttons.SelectOne.prototype);
_nex.assets.buttons.SelectOneModifier = function () {

    _nex.assets.buttons.SelectOne.call(this);

    var self = this;
    self.hasRecipe = false;
    self.name = "SELECTONEMODIFIER";

    self.loadItem = function () {
        self.item = _nex.assets.theme.itemByPosid(self.menuItem.SELECTONEMODIFIER.posid);

        var currentItem = _nex.ordering.currentItem();
        if ((currentItem !== null) && (self.item !== null)) {
            var item = _nex.assets.theme.itemByPosid(currentItem.posid);
            // determine if the modifier is on the recipe
            if (item && item.RECIPE) {
                item.RECIPE = $.isArray(item.RECIPE) ? item.RECIPE : new Array(item.RECIPE);
                for (var i = 0; (i < item.RECIPE.length) && (!self.hasRecipe) ; i++) {
                    self.hasRecipe = (item.RECIPE[i].posid === self.item.posid);
                }
            }
        }
    };

    self.nextMenu = function () {
        return self.menuItem.SELECTONEMODIFIER.nextmenu;
    };

    self.price = function () {
        var price = 0.0;
        var itemPrice = _nex.assets.theme.itemPrice(self.item, self.priceLevel());
        if ((itemPrice.length > 0) && (self.showPriceFlag())) {
            price = Number(itemPrice);
        }

        if ((price === 0) && (self.priceLevel().length > 0) && self.showPriceFlag()) {
            var currentItem = _nex.ordering.currentItem();
            if (currentItem !== null) {
                var fullItem = _nex.assets.theme.itemByPosid(currentItem.posid);
                itemPrice = _nex.assets.theme.itemPrice(fullItem, self.priceLevel());
                if ((itemPrice.length > 0) && !isNaN(itemPrice)) {
                    price = Number(itemPrice);
                }
            }
        }

        return price;
    };

    self.state = function () {
        // enable/disable the comes with options
        self.isComesWithVisible(self.hasRecipe);

        self.mviUpdate("");

        // update nutrition text based on button status, nutrition id, and posid
        self.nutritionUpdate(self.hasRecipe, "calories", self.menuItem.SELECTONEMODIFIER.posid);
    };
};
_nex.assets.buttons.SelectOneModifier.prototype = Object.create(_nex.assets.buttons.SelectOne.prototype);
_nex.assets.buttons.SelectOneQuantity = function () {

    _nex.assets.buttons.SelectOne.call(this);

    var self = this;
    self.item = null;
    self.name = "SELECTONEQUANTITY";
    self.buttonId = "selectonequantity";
    self.isDown = false;
    self.quantity = 0;
    self.quantityLimitReached = false;
    self.delta = 0;

    self.loadItem = function () {
        self.item = _nex.assets.theme.itemByPosid(self.menuItem.SELECTONEQUANTITY.posid);

        // determine if the item is already on the order
        var found = false;
        if (self.item !== null) {
            if (self.item.DETAIL.itemtype.toLowerCase() == "modifier") {
                // look at the current item
                // TODO : needs to be tested with a menu that use selectonequantity with modifiers
                var currentItem = _nex.ordering.currentItem();
                if (currentItem && currentItem.ITEM) {
                    for (var m = 0; m < currentItem.ITEM.length; m++) {
                        if (currentItem.ITEM[m].posid === self.item.posid) {
                            found = true;
                            self.quantity = (currentItem.ITEM[m].hasOwnProperty("modquantity")) ? Number(currentItem.ITEM[m].modquantity) : Number(currentItem.ITEM[m].quantity);
                            self.isDown = true;
                        }
                    }
                }
            } else {
                for (var i = _nex.ordering.order.ITEM.length - 1 ; (i >= 0) && (!found) && (_nex.ordering.order.ITEM.length > 0) ; i--) {
                    if ((_nex.ordering.order.ITEM[i].posid === self.item.posid) &&
                        (_nex.ordering.order.ITEM[i].menuid === String(_nex.ordering.currentMenuId))) {
                        found = true;
                        self.quantity = Number(_nex.ordering.order.ITEM[i].quantity);
                        self.isDown = true;
                    }
                }
            }
        }
    };

    self.nextMenu = function () { return ""; };
    self.clickEvent = function () {
        var primaryClickEvent = "_nex.ordering.updateQuantityButton('" + self.menuItem[self.name].posid + "','" + self.priceLevel() + "','" + self.buttonName + "', event);";
        if (self.isDown ||
           (!self.isDown && self.quantityLimitReached)) {
            primaryClickEvent = "void(0);";
        } else {
            primaryClickEvent += "_nex.ordering.trackClick('" + self.buttonName + "','" + htmlEscape(self.buttonText()) + "');";
            if (_nex.addSound) {
                primaryClickEvent = _nex.addSound(primaryClickEvent);
            }
        }

        return primaryClickEvent;
    };

    // click method puts the button in the down state
    self.click = function (posid) {
        self.isDown = true;
        self.quantity = 1;
        self.state();
    };

    self.subButtonState = function (name, delta) {
        var subButton = self.html.find("#" + name);
        if (subButton !== undefined) {

            var visibility = "visible";
            var clickEvent = "void(0);";

            if (((name == "plusButton") && (self.quantityLimitReached)) ||
                (!self.isDown)) {
                visibility = "hidden";
            }

            if ((self.isDown) && (visibility === "visible")) {
                clickEvent = "_nex.ordering.changeQuantity('" + self.item.posid + "','" + self.buttonName + "'," + delta + ", event);";
            }

            clickEvent += "_nex.ordering.trackClick('" + self.buttonName + "','" + htmlEscape(self.buttonText()) + "');";

            if (_nex.addSound) {
                clickEvent = _nex.addSound(clickEvent);
            }
            
            subButton.attr("onclick", clickEvent);

            subButton.css("visibility", visibility);
        }
    };

    //// show/hide the quantity sub buttons
    self.state = function () {
        // determine if the quantity limit as been reached
        self.quantityLimitReached = false;
        var maxQuantity = _nex.assets.theme.quantityLimit;

        var template = _nex.assets.templateManager.findTemplate(_nex.ordering.currentMenu.template);
        var useTemplateMaxQuantity = ((template !== null) &&
                            template.hasOwnProperty("incquantity") &&
                            template.incquantity.toLowerCase() === "true");

        var isItemType = ((template !== null) &&
                            template.hasOwnProperty("itemtype") &&
                            template.itemtype.toLowerCase() === "item");

        if (!isItemType) {
            if (_nex.ordering.currentMenu.hasOwnProperty("incquantity") &&
                (_nex.ordering.currentMenu.incquantity.length > 0) &&
                !isNaN(_nex.ordering.currentMenu.incquantity) && useTemplateMaxQuantity) {
                maxQuantity = Number(_nex.ordering.currentMenu.incquantity);
            }
        }
        else {
            if (_nex.ordering.currentMenu.hasOwnProperty("maxquantity") &&
                (_nex.ordering.currentMenu.maxquantity.length > 0) &&
                !isNaN(_nex.ordering.currentMenu.maxquantity) && useTemplateMaxQuantity) {
                maxQuantity = Number(_nex.ordering.currentMenu.maxquantity);
            }
        }

        if (_nex.ordering.currentMenu.alcohol.toLowerCase() === "true") {
            maxQuantity = _nex.assets.theme.alcoholLimit;
        }

        if (self.item.filteredMaxQty && self.item.filteredMaxQty.length > 0) {
            maxQuantity = self.item.filteredMaxQty;
        }

        var maxItemQty = maxQuantity;
        var maxQtyAttr = _nex.assets.theme.findItemAttribute(self.item, "maxqty", true);
        if (maxQtyAttr && maxQtyAttr.value) {
            maxItemQty = Number(maxQtyAttr.value);
        }

        //take the lesser for the max if set on the item
        if (!isNaN(maxItemQty) && maxItemQty > 0) {
            maxQuantity = maxItemQty;
        }




        if (self.item.DETAIL.itemtype.toLowerCase() === "modifier") {
            // check the flavor count of the current item
            var currentItem = _nex.ordering.currentItem();
            console.log("selectonequantity - max quant: " + maxQuantity.toString());
            if ((currentItem !== null) &&
                currentItem.hasOwnProperty("flavorcount")) {
                self.quantityLimitReached = (currentItem.flavorcount >= maxQuantity);
            } else {
                // modifier without flavorcount on the item
                if (currentItem !== null) {
                    self.quantityLimitReached = (self.addCurrentMods(currentItem) >= maxQuantity);
                }
                else {
                    self.quantityLimitReached = (self.quantity >= maxQuantity);
                }
            }
        } else { // item
            var countCurrentlyOnOrder = 0;

            if (_nex.ordering.order.ITEM && _nex.ordering.order.ITEM.length > 0) {
                var posIdToFind = self.item.posid;
                for (var i = 0; i < _nex.ordering.order.ITEM.length; i++) {
                    if (_nex.ordering.order.ITEM[i].posid === posIdToFind) {
                        countCurrentlyOnOrder += parseInt(_nex.ordering.order.ITEM[i].quantity);
                    }
                }
            }

            var delta = self.delta === 0 ? 1 : self.delta;
            self.quantityLimitReached = ((countCurrentlyOnOrder + delta) >= maxQuantity);
        }

       if ( self.item.hasOwnProperty("custommaxqty") && _nex.ordering.checkGroupMaxQtyLimits(self.item.custommaxqty)) {
            self.quantityLimitReached = true;
       }

        // check alcohol limits
        if (self.item.DETAIL.alcoholflag.toLowerCase() === "true") {
            if (!_nex.ordering.checkAlcoholLimit()) {
                // cannot add any more alcohol
                self.quantityLimitReached = true;
            }
        }

        self.refreshSubButtons();

        self.mviUpdate("", self.quantity, self.quantityLimitReached);

        // update nutrition text based on button status, nutrition id, and posid
        self.nutritionUpdate(self.isDown, "calories", self.menuItem.SELECTONEQUANTITY.posid);
    };

    self.addCurrentMods = function (currentItem) {
        var mods = currentItem.ITEM;
        var total = 0;

        if (mods !== undefined) {
            // count the total number of mods
            for (var i = 0; i < mods.length; i++) {
                if (mods[i].menuid === String(_nex.ordering.currentMenuId)) {
                    total += (mods[i].modquantity.length > 0) ? Number(mods[i].modquantity) : 1;
                }
            }
        }

        return total;
    };

    self.refreshSubButtons = function () {

        var subButtonVisibilty = "hidden";

        if (self.isDown) {
            self.html.addClass("button-down-state");

            subButtonVisibilty = "visible";
            self.subButtonState("minusButton", -1);
            self.subButtonState("plusButton", 1);

            // update the quantity text 
            var quantityText = self.html.find("#txtQuantity");
            if (quantityText.length > 0) {
                quantityText.empty();
                quantityText.append(self.quantity.toString());
            }

            self.html.data("state", "down");
        } else {
            self.html.removeClass("button-down-state");
            self.subButtonState("minusButton", 0);
            self.subButtonState("plusButton", 0);
            self.html.data("state", "up");
        }

        // update the onclick of the button
        var next = self.html.find('#nextmenu');
        next.attr("onclick", self.clickEvent());

        // update visibility of the sub buttons
        var subButtons = self.html.find("#subButtons");
        if (subButtons !== undefined) {
            subButtons.css("visibility", subButtonVisibilty);
        }

        console.log("select one quantity - quantity limit reached: " + self.quantityLimitReached.toString())
        if (self.quantityLimitReached &&
            !self.isDown) {
            self.html.addClass("disabled");
        } else {
            self.html.removeClass("disabled");
        }
    };


    self.modifierPressed = function (delta) {

        // update the quantity
        if (self.quantity > 0) {
            // subtract the current quantity then set the new quantity
            var itemIndex = _nex.ordering.currentItemIndex();
            if (itemIndex > -1) {
                _nex.ordering.updateModifierQuantity(itemIndex, delta, self.menuItem[self.name].posid, undefined, self.addToOrderResponse);
            }
            else {
                // show an error or handle gracefully when no items are on the order (?)
            }
        }
        else {
            // remove the item from the order
            _nex.ordering.addToOrder(self.menuItem[self.name].posid, undefined, undefined, undefined, self.addToOrderResponse);
        }
    };

    self.addToOrderResponse = function () {
        _nex.ordering.pending = false;
        var buttons = _nex.ordering.buttons;
        for (var j = 0; j < buttons.length; j++) {
            buttons[j].state();
        }
    };

    self.itemPressed = function (delta, itemIndex) {
        _nex.ordering.updateItemQuantity(itemIndex, delta, true, _nex.ordering.doUpdateOrderQtyButtons);
    };

    //// update is called to update the sub buttons or to put the button in the up state
    self.update = function (delta, itemIndex) {
        self.delta = delta;
        // determine the state of the button
        self.quantity += delta;
        self.isDown = (self.quantity > 0);
        if (self.item.DETAIL.itemtype.toLowerCase() == "modifier") {
            self.modifierPressed(delta);
        }
        else if(self.quantity !== undefined && self.quantity >= 0) {
            self.itemPressed(delta, itemIndex);
        }
        
        // update the state of the button
        self.state();
    };
};
_nex.assets.buttons.SelectOneQuantity.prototype = Object.create(_nex.assets.buttons.SelectOne.prototype);
// select other button
_nex.assets.buttons.SelectOther = function () {

    _nex.assets.buttons._BaseButton.call(this);

    var self = this;
    self.selected = false;
    self.itemIndex = 0;
    self.ignoreOrderUpdates = false;

    self.name = "SELECTOTHER";
    self.buttonText = function () {
        return itemFormatting.buttonText(_nex.assets.theme.itemTextByType(self.menuItem.SELECTOTHER, "BUTTONTEXT"));
    };
    self.image = function () {
        return itemFormatting.buttonImage(self.menuItem.SELECTOTHER.image);
    };
    self.itemsEnabled = function () {
        var display = false;

        for (var i = 0; ((i < self.menuItem.SELECTOTHER.SELECTITEM.length) && (!display)) ; i++) {
            var selectItem = _nex.assets.theme.itemByPosid(self.menuItem.SELECTOTHER.SELECTITEM[i].posid);
            if (selectItem !== null) {
                var detail = selectItem.DETAIL;

                // item enabled
                display = (selectItem.enabled.toString().toLowerCase() === "true");

                // check if the item is alcohol and if the alcohol is being display
                if ((display) && (detail.alcoholflag.toString().toLowerCase() === "true")) {
                    if (_nex.context === "UX") {
                        display = _nex.orderManager.currentOrder.alcoholEnabled;
                    } else {
                        display = _iorderfast.ordering.alcoholEnabled;
                    }
                }
            }
        }

        return display;
    };
    self.clickEvent = function () {
        var result = "_nex.ordering.selectOtherPressed('" + self.buttonName + "');";
        return result;
    };
    self.state = function () {

        var checkMark;

        if (self.selected) {
            self.html.addClass("button-down-state");

            checkMark = self.html.find('#check');
            if (checkMark !== undefined) {
                checkMark.removeClass("button-many-unselected");
                checkMark.addClass("button-many-selected");
            }
            self.html.data("state", "down");
        } else {
            self.html.removeClass("button-down-state");

            checkMark = self.html.find('#check');
            if (checkMark !== undefined) {
                checkMark.removeClass("button-many-selected");
                checkMark.addClass("button-many-unselected");
            }

            self.html.data("state", "up");
        }

        self.mviUpdate(self.selected);
    };
    self.click = function () {
        console.log('SelectOther.js.click: Received click');
        // Don't process the click if we are still looping through items and autoclicking them.
        if (self.ignoreOrderUpdates) {
            console.log("SelectOther.js.click: Ignoring click");
            return; 
        } else {
            console.log("SelectOther.js.click: Processing click");
        }
        self.selected = !self.selected;

        // update the buttons when the posid of the button is on the order
        self.ignoreOrderUpdates = true;
        self.itemIndex = 0;
        self.state();
        self.updateButtons(self.itemIndex);
    };

    self.updateButtons = function (index) {

        var self = this;

        var nextItemCallback = function () {
            self.itemIndex++;
            self.updateButtons(self.itemIndex);
        };

        if ((index !== undefined) &&
            (index < self.menuItem.SELECTOTHER.SELECTITEM.length)) {

            var onMenu = false;
            var posid = self.menuItem.SELECTOTHER.SELECTITEM[index].posid;

            for (var i = 0; i < _nex.ordering.buttons.length && !onMenu; i++) {

                onMenu = _nex.ordering.buttons[i].hasPosid(posid);

                if (onMenu) {
                    var isModSelected = _nex.ordering.isOnCurrentItem(posid);

                    if ((isModSelected && !self.selected) ||
                        (!isModSelected && self.selected)) {
                        console.log("SelectOther.js.click: auto clicking " + i);
                        _nex.ordering.buttons[i].autoClick(posid, nextItemCallback);
                    } else {
                        // reset the onMenu to false since the mod is already on the order
                        onMenu = false;
                    }
                }
            }

            if (!onMenu) {
                nextItemCallback();
            }

        } else {
            console.log("SelectOther.js.click: Resetting ignoreOrderUpdates");
            // There was an issue if you clicked the select other button too quickly, not all the items for the select other would be checked.
            // Adding a small timeout resolved it.
            // Ideally the callbacks should handle this, but depending on the timing even the callbacks were not fixing it.
            window.setTimeout(function () {
                self.ignoreOrderUpdates = false;
            }, 1000);
        }
    };

    self.orderUpdated = function () {

        if (!self.ignoreOrderUpdates) {
            // if all the items are on the order then the button is on otherwise the button is off
            var found = true;
            for (var i = 0; i < self.menuItem.SELECTOTHER.SELECTITEM.length && found; i++) {
                var posid = self.menuItem.SELECTOTHER.SELECTITEM[i].posid;
                found = _nex.ordering.isOnCurrentItem(posid);

                // if the modifier is not on the current item then look to see if like modifiers of a multi select button are 
                // on the order. Ex. If Tomato is assigned to the SELECTOTHER button but is not on the order then look to 
                // see if the Tomato is assign to a button like LessMore. If it is assigned to a LessMore then look to see if 
                // Less Tomato or More Tomato is on the order. 
                if (!found) {
                    for (var j = 0; j < Number(_nex.ordering.buttons.length) && !found; j++) {
                        var button = _nex.ordering.buttons[j];
                        if (button.hasPosid(posid)) {
                            found = _nex.ordering.isOnCurrentItem(button.getProperty("posid1", ""));
                            if (!found) found = _nex.ordering.isOnCurrentItem(button.getProperty("posid2", ""));
                            if (!found) found = _nex.ordering.isOnCurrentItem(button.getProperty("posid3", ""));
                        }
                    }
                }
            }

            if (!found && self.selected) {
                self.selected = false;
            }
            else if (found && !self.selected) {
                self.selected = true;
            }

            self.state();
        }
    };
};
_nex.assets.buttons.SelectOther.prototype = Object.create(_nex.assets.buttons._BaseButton);
/** 
 * Parent object to all the commands. Implements msgHeader.
 * @constructor 
 */
_nex.commands._BaseRequest = function () {

    var self = this;
    self.name = "";
    self.msgHeader = function () {
        var header = {};

        if (_nex.context !== 'UX') {
            header.authcode = _iorderfast.authToken.code;
        }

        header.name = this.name;

        if (_nex.context !== 'UX') {
            header.locationid = _iorderfast.loc.id;
        }

        header[this.name] = {};

        return header;
    };

    self.write = function () { };
};

_nex.commands.AddToOrder = function (id, priceLevel, quant, menuId, menuStackIndex, upsell, pricedBy, buttonInfo, isScanned, price, text, isBundled) {

    _nex.commands._BaseRequest.call(this);
    var self = this;

    self.posids = [];

    if (Array.isArray(id)) {
        for (var i = 0; i < id.length; i++) {
            self.posids.push({ "id": id[i] });
            
        }
        self.posid = id[0];
    }
    else {
        self.posids.push({ "id": id });
        self.posid = id;
    }

    self.pricelevel = priceLevel;
    self.quantity = quant;
    self.menuid = menuId;
    self.menuStackIndex = menuStackIndex;
    self.upsell = upsell;
    self.pricedBy = pricedBy;
    self.buttonInfo = (buttonInfo !== undefined) ? buttonInfo : {};
    self.isscanned = isScanned;
    self.price = price;
    self.text = text;
    self.isBundled = isBundled;

    self.name = "ADDTOORDER";

    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "posid": self.posids,
            "pricelevel": self.pricelevel,
            "quantity": self.quantity.toString(),
            "menuid": self.menuid.toString(),
            "menustackindex": self.menuStackIndex.toString(),
            "upsell": self.upsell,
            "pricedby": self.pricedBy,
            "isscanned": self.isscanned,
            "price": self.price,
            "BUTTONINFO": self.buttonInfo,
            "text": self.text,
            "isbundled": self.isBundled
        };
        console.log(msg);
        return msg;
    };
};
_nex.commands.AddToOrder.prototype = Object.create(_nex.commands._BaseRequest.prototype);

//function addToOrderCmd(id, priceLevel, quant, menuId, menuStackIndex, upsell, pricedBy, buttonInfo) {
//    this.posid = id;
//    this.pricelevel = priceLevel;
//    this.quantity = quant;
//    this.menuid = menuId;
//    this.menuStackIndex = menuStackIndex;
//    this.upsell = upsell;
//    this.pricedBy = pricedBy;
//    this.buttonInfo = (buttonInfo !== undefined) ? buttonInfo : {};
//}
//addToOrderCmd.prototype = new baseCmd();
//addToOrderCmd.prototype.name = 'ADDTOORDER';
//addToOrderCmd.prototype.write = function () {
//    var msg = this.msgHeader();
//    msg[this.name] = {
//        "posid": this.posid,
//        "pricelevel": this.pricelevel,
//        "quantity": this.quantity.toString(),
//        "menuid": this.menuid.toString(),
//        "menustackindex": this.menuStackIndex.toString(),
//        "upsell": this.upsell,
//        "pricedby": this.pricedBy,
//        "BUTTONINFO": this.buttonInfo
//    };
//    return msg;
//};
/** 
 * Calculates all the totals (taxes, fees, sub-totals, grand-totals).
 * @constructor 
 */
_nex.commands.CalculateTotal = function (order, omsUpdate) {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.name = 'CALCULATETOTAL';

    if (order) {
        self.subtotal = order.totals.subtotal().replace("$", "");
        self.togo = order.togo.toString();
        self.takeoutfee = order.totals.takeoutfee();
        self.roundUpCharitySelected = order.roundUpCharitySelected.toString();
        if(_nex && _nex.orderManager && _nex.orderManager.customData && _nex.orderManager.customData.customXML) {
            self.customXML = _nex.orderManager.customData.customXML;
        }
    }

    self.omsUpdate = omsUpdate || false;

    self.write = function () {
        var msg = self.msgHeader();

        if (_nex.context === "UX") {
            msg[self.name] = {
                "togo": self.togo,
                "takeoutfee": self.takeoutfee,
                "subtotal": self.subtotal,
                "roundupcharityselected": self.roundUpCharitySelected,
                "sendtoserver": "true",
                "omsupdate": self.omsUpdate,
                "currentphase": _nex.assets.phaseManager.currentPhase,
                "CUSTOMXML": self.customXML
            };
        } else {
            msg[self.name] = { "roundupcharityselected": _nex.ordering.roundupcharityselected };
        }

        return msg;
    };
};
_nex.commands.CalculateTotal.prototype = Object.create(_nex.commands._BaseRequest.prototype);
/** 
 * Cancels the order. 
 * @constructor 
 */
_nex.commands.CancelOrder = function () {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.name = "CANCELORDER";
    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "cancel": "true"
        };
        return msg;
    };
};
_nex.commands.CancelOrder.prototype = Object.create(_nex.commands._BaseRequest.prototype);
/** 
 * Consolidate items that are the same just before order review. 
 * @constructor 
 */
_nex.commands.ConsolidateOrder = function () {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.name = "CONSOLIDATEORDER";
    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {};
        return msg;
    };
};
_nex.commands.ConsolidateOrder.prototype = Object.create(_nex.commands._BaseRequest.prototype);





_nex.commands.LoadOrder = function (order) {
    _nex.commands._BaseRequest.call(this);
    var self = this;

    if (order) {
        self.order = order;
    }
    self.name = "LOADORDER";
    self.write = function () {
        var msg = self.msgHeader();

        // The items should still be on this property from the previous order element.
        var items;
        if (_nex.context === "UX") {
            items = self.order.ORDER.ITEM;
        } else {
            items = self.order.ITEM;
        }
        
        msg[self.name] = {
            "orderid": order.orderid,
            "date": order.date,
            "orderintid": order.orderintid,
            "ordernumber": order.ordernumber,
            "time": order.time,
            "previousorderid": order.previousorderid,
            "ITEM": items
        };
        
        return msg;
    };
};
_nex.commands.LoadOrder.prototype = Object.create(_nex.commands._BaseRequest.prototype);
_nex.commands.LoyaltyInquiry = function (cardnumber, userdata, cardtype, track1, track2, preauthandpay, resendloyalty, customloyalty, phone, loyaltyTenderId) {
    // Constructor logic.
    var self = this;

    _nex.commands._BaseRequest.call(self);

    self._cardnumber = "";
    self._userdata = "";
    self._cardtype = "LOYALTY";
    self._track1 = "";
    self._track2 = "";
    self._preauthandpay = "false";
    self._isresentloyalty = "false";

    // Convert the boolean to a string.
    if (preauthandpay) {
        self._preauthandpay = "true";
    }
  // Convert the boolean to a string.
    if (resendloyalty) {
        self._isresentloyalty = "true";
    }

    if (cardnumber) {
        self._cardnumber = cardnumber;
    }

    if (userdata) {
        self._userdata = userdata;
    }

    if (track1) {
        self._track1 = track1;
    }

    if (track2) {
        self._track2 = track2;
    }

    if(cardtype) {
        self._cardtype = cardtype;
    }

    if(customloyalty) {
        self._customloyalty = customloyalty;
    }

    if (phone) {
        self._phone = phone;
    }

    if (loyaltyTenderId) {
        self._loyaltyTenderId = loyaltyTenderId;
    }

    self.name = "LOYALTYINQUIRY";

    // Write method.
    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "cardnumber": self._cardnumber,
            "userdata": self._userdata,
            "cardtype": self._cardtype,
            "track1": self._track1,
            "track2": self._track2,
            "preauthandpay": self._preauthandpay,
            "isresentloyalty": self._isresentloyalty,
            "CUSTOMLOYALTY": self._customloyalty,
            "phone": self._phone,
            "loyaltytenderid": self._loyaltyTenderId,
        };
        return msg;
    };
};
_nex.commands.LoyaltyInquiry.prototype = Object.create(_nex.commands._BaseRequest.prototype);

/**
 * Send a message to the ordering service that the menu stack is being reset.
 * This is done to reset things like combos.
 * @constructor
 */
_nex.commands.MenuStackReset = function () {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.name = 'MENUSTACKRESET';
    self.write = function () {
        var msg = this.msgHeader();
        msg[this.name] = {};
        return msg;
    };
};
_nex.commands.MenuStackReset.prototype = Object.create(_nex.commands._BaseRequest.prototype);
/** 
 * Reload the original order to a state before combos where calculated. 
 * @constructor 
 */
_nex.commands.ReloadOrder = function () {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.name = "RELOADORDER";
    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {};
        return msg;
    };
};
_nex.commands.ReloadOrder.prototype = Object.create(_nex.commands._BaseRequest.prototype);
/**
 * Removes a list of items from the order.
 * @constructor
 */
_nex.commands.RemoveFromOrder = function (ids, isback) {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.name = 'REMOVEFROMORDER';
    self.isback = isback || "false";
    self.posids = [];
    for (var i = 0; i < ids.length; i++) {
        self.posids.push({ "id": ids[i] });
    }

    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "POSIDS": self.posids,
            "isback": self.isback
        };
        return msg;
    };
};
_nex.commands.RemoveFromOrder.prototype = Object.create(_nex.commands._BaseRequest.prototype);
/**
 * For iOrderFast RemoveTender removes a specified tender from the order. 
 * For UX, it removes the most recent tender, and the tenderId is optional.
 * @constructor
 */
_nex.commands.RemoveTender = function (tenderId, removeAllTenders, removeAllChainedTenders, chainedTenderId) {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.name = "REMOVETENDER";

    self.tenderId = "";
    if (tenderId) {
        self.tenderId = tenderId;
    }

    self._removeAllTenders = "";
    if (removeAllTenders) {
        self._removeAllTenders = removeAllTenders;
    }

    self._removeAllChainedTenders = "";
    if (removeAllChainedTenders) {
        self._removeAllChainedTenders = removeAllChainedTenders;
    }

    self._chainedTenderId = "";
    if (chainedTenderId) {
        self._chainedTenderId = chainedTenderId;
    }

    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "tenderid": self.tenderId,
            "removealltenders": self._removeAllTenders,
            "removeallchainedtenders": self._removeAllChainedTenders,
            "chainedtenderid": self._chainedTenderId
        };
        return msg;
    };
};
_nex.commands.RemoveTender.prototype = Object.create(_nex.commands._BaseRequest.prototype);

/**
 * Used to lookup all the previous orders for the user. 
 * @constructor
 * @param data - For UX, the data has either the phone number entered or card swipe data (not needed for NEXTEP Mobile).
 */
_nex.commands.RequestPreviousOrders = function (data, gaid) {
    _nex.commands._BaseRequest.call(this);
    var self = this;
    self.name = 'REQUESTPREVIOUSORDERS';

    self.data = "";
    if (data) {
        self.data = data;
    }
    self.gaid = "";
    if (gaid) {
        self.gaid = gaid;
    }

    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "cardnumber": self.data, // send the card data (which isn't sensitive credit card data, it's a phone number, or pieces of the user info concatenated) for UX
            "locationid": _nex.assets.theme.system.storeid, // send the 8 character location id for this command (for UX)
            "dayparts": _iorderfast.assets.theme.dayparts,
            "gaid": self.gaid
        };
        return msg;
    };
};
_nex.commands.RequestPreviousOrders.prototype = Object.create(_nex.commands._BaseRequest.prototype);

/**
 * Used by the less-normal-more buttons.
 * @constructor
 */
_nex.commands.SubstituteModifier = function (posid, priceLevel, removePosid, removePriceLevel, quantity, menuid, menustackindex, upsell, pricedby, buttonIndex, buttonInfo, menu, template) {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.posid = posid || "";
    self.priceLevel = priceLevel || "";
    self.removePosid = removePosid || "";
    self.removePriceLevel = removePriceLevel || "";
    self.quantity = quantity || 1;
    self.menuid = menuid || "";
    self.menuStackIndex = menustackindex || "";
    self.upsell = upsell || "false";
    self.pricedBy = pricedby || "";
    self.buttonIndex = buttonIndex;
    self.buttonInfo = buttonInfo || "";
    self.menu = menu || null;
    self.template = template || null;

    self.name = 'SUBSTITUTEMODIFIER';

    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "posid": self.posid,
            "pricelevel": self.priceLevel,
            "removeposid": self.removePosid,
            "removepricelevel": self.removePriceLevel,
            "quantity": self.quantity.toString(),
            "menuid": self.menuid.toString(),
            "menustackindex": self.menuStackIndex.toString(),
            "upsell": self.upsell,
            "pricedby": self.pricedBy,
            "buttonindex": self.buttonIndex,
            "BUTTONINFO": self.buttonInfo
        };

        if (self.menu !== null) {
            msg[self.name].MENU = self.menu;
            msg[self.name].TEMPLATE = self.template;
        }

        return msg;
    };
};
_nex.commands.SubstituteModifier.prototype = Object.create(_nex.commands._BaseRequest.prototype);

/** 
 * Update the special instructions / comment on an individual item.
 * @constructor 
 */
_nex.commands.UpdateComment = function (index, comment) {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.itemIndex = index.toString();
    self.comment = comment;
    self.name = 'UPDATECOMMENT';
    self.write = function () {
        var msg = this.msgHeader();
        msg[this.name] = {
            "index": self.itemIndex,
            "comment": self.comment
        };
        return msg;
    };
};
_nex.commands.UpdateComment.prototype = Object.create(_nex.commands._BaseRequest.prototype);
/** 
 * Update the quantity of an individual item.
 * @constructor 
 * @param menu - for NEXTEP Mobile
 * @param template - for NEXTEP Mobile
 */
_nex.commands.UpdateQuantity = function (index, delta, isModifier, modPosid, menu, template) {
    _nex.commands._BaseRequest.call(this);

    var self = this;
    self.itemIndex = index.toString();
    self.delta = delta.toString();
    self.isModifier = (isModifier === undefined) ? false : isModifier;
    self.modPosid = modPosid;
    self.menu = menu || null;
    self.template = template || null;

    self.name = 'UPDATEQUANTITY';
    self.write = function () {
        var msg = this.msgHeader();
        msg[self.name] = {
            "index": this.itemIndex,
            "delta": this.delta
        };

        if (this.isModifier) {
            msg[self.name].ismodifier = "true";
            msg[self.name].modposid = self.modPosid;
        }

        // For NEXTEP Mobile
        if (self.menu !== null) {
            msg[self.name].MENU = self.menu;
        }
        if (self.template !== null) {
            msg[self.name].TEMPLATE = self.template;
        }

        return msg;
    };
};
_nex.commands.UpdateQuantity.prototype = Object.create(_nex.commands._BaseRequest.prototype);
// This object helps us build the WRITETOLOG command.
_nex.commands.WriteToLog = function (message) {
    _nex.commands._BaseRequest.call(this);
    var self = this;
    self.name = "WRITETOLOG";

    // Set constants for the different log levels.
    var NONE_LOG_LEVEL = 0;
    var INFO_LOG_LEVEL = 1;
    var DEBUG_LOG_LEVEL = 2;
    var TRANSACTION_LOG_LEVEL = 4;

    // Default to a log level of INFO. We want the message to make it across without having to turn on DEBUG logging.
    self.logLevel = INFO_LOG_LEVEL;

    // Default the message to what the user specified in the constructor if they did.
    self.message = message;

    // Set the log level. Pass in true for info and false for debug.
    self.setLogLevel = function (level) {
        if (level === true) {
            self.logLevel = INFO_LOG_LEVEL;
        } else if (level === false) {
            self.logLevel = DEBUG_LOG_LEVEL;
        } else {
            self.logLevel = level; // In case someone ever wanted to explicitly specify transaction log level or something along those lines. May never happen.
        }
    };

    // Prepare the message to be sent.
    self.setMessage = function (message) {
        var newMessage = "";
        if (typeof message === "string") {
            newMessage = message;
        }
        self.message = newMessage;
    };

    // Return the message object.
    self.write = function () {
        var msg = self.msgHeader();
        msg[self.name] = {
            "message": self.message,
            "loglevel": self.logLevel // Without a log level it will fail.
        };
        return msg;
    };
};
_nex.commands.WriteToLog.prototype = Object.create(_nex.commands._BaseRequest.prototype);