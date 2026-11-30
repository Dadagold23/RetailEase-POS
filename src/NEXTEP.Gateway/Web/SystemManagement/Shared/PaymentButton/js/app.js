//
// app.js
//
// The purpose of this file is to declare a namespace called 'app' for a page
// that controls the button layout and button colors for the POS system.
//

// Throw an exception if there already is an app object on the global namespace.
if (window.app) {
    throw "Unexpected exception: window.app already exists!";
}

function escapeHtml(unsafe) {
    var result = "";
    if (unsafe && unsafe.length > 0) {
        result = unsafe
             .replace(/&/g, "&amp;")
             .replace(/</g, "&lt;")
             .replace(/>/g, "&gt;")
             .replace(/"/g, "&quot;")
             .replace(/'/g, "&#039;");
    }
    return result;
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



// The app namespace depends only on the global window object, window.docoment, 
// and jQuery. Create the methods in a closure to avoid creating global
// variables.
var app = (function(window, document, $, JSON) {
	"use strict";
	
	// Change to false to hide debug messages sent to the console.
	var LOG_TRACE_MESSAGES = true; // Trace messages are the lowest level details.
	var LOG_DEBUG_MESSAGES = true; // Debug is good for common things that might be useful to see for debugging, e.g. a JSON string.
	var LOG_INFO_MESSAGES = true; // Info is good for things that could almost appear in a toaster message.
	var LOG_WARNING_MESSAGES = true; // A message that the page will still work, but is somehow compromised.
	var LOG_ERROR_MESSAGES = true; // Something that the page is broken because of.
	
	// Avoid 'console' errors in browsers that lack a console.
	(function() {
		var method;
		var noop = function () {};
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

	
	// Common type checking. 
	// JavaScript has 5 primited types: Undefined, Null, Boolean, Number, and String.
	// Rather than writing typeof value === 'undefined' inline, it is usually 
	// easier to read isUndefined(value), so these wrappers are added for 
	// readability.
	var isUndefined = function(value) {
		return typeof value === 'undefined';
	};
	var isDefined = function(value) {
		return typeof value !== 'undefined';
	};
	var isNull = function(value) {
		return value === null;
	};
	var isBoolean = function(value) {
		return typeof value === 'boolean';
	};
	var isNumber = function(value) {
		return typeof value === 'number';
	};
	var isNaN = function(value) {
		return window.isNaN(value);
	};
	var isString = function(value) {
		return typeof value === 'string';
	};
	var isObject = function(value) {
		// Oddly ECMAScript defines typeof null as 'object'.
		return typeof value === "object" && value != null;
	};
	var isFunction = function (value) {
	    // A function is an object that implements 'call'.
	    return typeof value === "function";
	};

	// These functions are wrappers for standard JavaScript/jQuery DOM manipulation.
	// Many times browsers each do things a little differently, and jQuery changes
	// how they recommend things are done, so placing these in one spot helps.

	// Get an element from the DOM by its id.
	var getElement = function(elementId) {
		// Supported in all browsers, and the preferred way to get an element.
		return document.getElementById(elementId); // returns null if the element doesn't exist.
	};
	
	// Get an element from the DOM by its name.
	var getElementsByName = function(name) {
		// Supported in all browsers.
		return document.getElementsByName(name);
	};

	// Get elements from the DOM by their tagname.
	var getElementsByTagName = function(tagname) {
		// Supported in all browsers.
		return document.getElementsByTagName(tagname);
	};
	
	// Get elements from the DOM by their class name.
	var getElementsByClassName = function(classname) {
		var result = null;
		if ($) {
			// Use jQuery for older browser support.
			result = $("." + classname);
		} else if (document && document.getElementsByClassName) {
			// If we don't have jQuery, use standard JavaScript.
			// Supported in IE9 and above, will break with IE-8.
			result = document.getElementsByClassName(classname);
		}
		return result;
	};
	
	// Get the parent element.
	var getElementParent = function(element) {
		// Supported in all browsers.
		return element.parentNode;
	};
	
	// Get the previous element (sibling).
	var getElementPrevious = function(element) {
		// Supported in all browsers.
		return element.previousSibling;
	};
	
	// Get the next element (sibling).
	var getElementNext = function(element) {
		// Supported in all browsers.
		return element.nextSibling;
	};
	
	// Get an attribute value of an element.
	var getAttribute = function(element, attributeName) {
		if (element) {
			// element.getAttribute is supported in all browsers.
			return element.getAttribute(attributeName);
		}
	};
	
	// Create an element and return it.
	var createElement = function(nodename) {
		// document.createElement is supported in all browsers.
		return document.createElement(nodename);
	};
	
	// Set an attribute on an element.
	var setAttribute = function(element, attributeName, value) {
		// Some older browsers (e.g. IE8) don't support setAttribute. Use jQuery.
		if ($) {
			$(element).attr(attributeName,value);
		} else if (element && element.setAttribute) {
			// Sniff if the browser supports it if jQuery is missing.
			element.setAttribute(attributeName, value);
		}
	};
	
	// Clear the content of an element.
	var clearContent = function(element) {
		if (element) {
			element.innerHTML = "";
		}
	};
	
	// Set the text within an element.
	var setText = function(element, text) {
		var newText = document.createTextNode(text);
		if (element) {
			element.appendChild(newText); // element.appendChild is supported in all browsers.
		}
	};
		
	// Swap two elements anywhere in the DOM.
	function swapElements(element1, element2) {
		if (element1 && element2) {
			// They must have parents...
		    var parent1 = element1.parentNode;
			var next1 = element1.nextSibling;
			var parent2 = element2.parentNode;
			var next2 = element2.nextSibling;
			
			// Do the swap.
			parent1.insertBefore(element2, next1);
			parent2.insertBefore(element1, next2);
		}
	}
	
	// Append a child to a DOM element.
	var appendChild = function(elementParent, elementChild) {
		if (elementParent && elementChild) {
			// appendChild is supported in all browsers.
			elementParent.appendChild(elementChild);
		}
	};
	
	// Remove a DOM element.
	var deleteElement = function(element) {
		// parentNode and removeChild are supported in all browsers.
		// JavaScript does not permit an element to remove itself,
		// but it does permit a parent to remove a child.
		element.parentNode.removeChild(element);
	};
	
	// Click event handling.
	var addClickEventListener = function(elementId, callbackFunction, parameters) {
	    if (elementId) {
            // use jQuery to retrieve the element.
	        var element = $("#" + elementId);

            // If the element exists ...
	        if (element) {
	            element.click(function (event) {
                    if (event) {
                        parameters.event = event;
                    }
	                callbackFunction(parameters);
	            });
	        }
		}
	};
	
    // "Parse a string into an array of DOM nodes."
    // Returns null if jQuery is undefined or the string is invalid.
	var parseHTML = function(str) {
		// Use jQuery.
		var result = null;
		if ($) {
			// jQuery has a way of parsing HTML... John Resig, the developer of jQuery
			// also has his own.
			result = $.parseHTML(str);
		}
		return result;
	};
	
    // "Takes a well-formed JSON string and returns the resulting JavaScript value."
    // Returns null if jQuery is undefined.
    // Throws an exception if the string is invalid.
	var parseJSON = function (jsonString) {
	    var result = null;
		// Use jQuery.
		if ($) {
			result = $.parseJSON(jsonString);
		}
		return result;
	};
	
    // "Parses a string into an XML document.."
    // Returns null if jQuery is undefined.
    // Throws an exception if the string is invalid.
	var parseXML = function(str) {
		// Use jQuery.
		var result = null;
		if ($) {
			result = $.parseXML(str);
		}
		return result;
	};
	
	// Get a JSON representation of a primitive or object.
	var getJSON = function(value) {
		// Newer browsers support the JSON object natively. 
		// Douglas Crockford's JSON library (json2.js) will add methods if the browser
		// does not have them already (e.g. for IE8 and earlier, some mobile browsers).
		var result = "";
		if (JSON) {
			result = JSON.stringify(value);
		}
		return result;
	};
	
	
	// Serialize an element to HTML.
	var serializeToHTML = function (elementId) {
	    var element = document.getElementById(elementId);
	    return element.innerHTML;
	};
	
	// Serialize a JavaScript object to JSON.
	var serializeToJSON = function(object) {
		// Use getJSON that works on primitive or objects...
		// here we just need the object.
		return getJSON(object);
	};
	
	// Serialize a JavaScript object to XML.
	var serializeToXML = function(node) {
	    // Supported in IE-9 and above, and most other browsers.
	    var serializer = new XMLSerializer();
	    var str = serializer.serializeToString(node);
	    return str;
	}
	
	// Log to the console trace information.
	var logTrace = function(message) {
		// Only log the trace messages if we want to show them.
		if (LOG_TRACE_MESSAGES) {
			// Log the trace messages slightly indented.
			console.log("   TRACE: ", message);
		}
	};
	
	// Log to the console debugging information.
	var logDebug = function(message) {
		// Only log the debug messages if we want to show them.
		if (LOG_DEBUG_MESSAGES) {
			console.log("DEBUG: ", message);
		}
	};
	
	// Log informational messages to the console.
	var logInfo = function(message) {
		if (LOG_INFO_MESSAGES) {
			console.log("[info]: ", message);
		}
		
	};
	
	// Log warning messages to the console.
	var logWarning = function(message) {
		if (LOG_WARNING_MESSAGES) {
			console.log("[*warning*]: ", message);
		}
	};
	
	// Log error messages to the console.
	var logError = function(message) {
		if (LOG_ERROR_MESSAGES) {
			console.log("[*ERROR*]: ", message);
		}
	};

	// Use the revealing module pattern to reveal specific methods.
	return {
		// Type checking wrappers
		isDefined: isDefined,
		isUndefined: isUndefined,
		isNull: isNull,
		isBoolean: isBoolean,
		isNumber: isNumber,
		isNaN: isNaN,
		isString: isString,
		isObject: isObject,
		isFunction: isFunction,

		// DOM querying wrappers
		getElement: getElement,
		getElementsByName: getElementsByName,
		getElementsByTagName: getElementsByTagName,
		getElementsByClassName: getElementsByClassName,
		getElementParent: getElementParent,
		getElementPrevious: getElementPrevious,
		getElementNext: getElementNext,
		getAttribute: getAttribute,
		
	    // HTML DOM manipulation wrappers
		swapElements: swapElements,
		createElement: createElement,
		setAttribute: setAttribute,
		clearContent: clearContent,
		setText: setText,
		appendChild: appendChild,
				
		// Event wrappers
		addClickEventListener: addClickEventListener,
		
		// JSON and XML wrappers
		parseHTML: parseHTML,
		parseJSON: parseJSON,
		parseXML: parseXML,

		serializeToHTML: serializeToHTML,
		serializeToJSON: serializeToJSON,
		serializeToXML: serializeToXML,
		
		// Logging
		logTrace: logTrace,
		logDebug: logDebug,
		logInfo: logInfo,
		logWarning: logWarning,
		logError: logError
	}
// Pass in dependencies explicitly.
}(window, window.document, window.jQuery, window.JSON));








