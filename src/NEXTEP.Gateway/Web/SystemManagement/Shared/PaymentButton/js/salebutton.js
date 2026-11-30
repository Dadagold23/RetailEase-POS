//
// salebutton.js
//
// This file declares a type SaleButton that represents a single payment button
// on the point of sale (POS) system. 
//
// SaleButton is registered on the 'app' namespace as app.SaleButton.
//
(function(app) {
    "use strict";

    // Constants.
    var _DEFAULT_COLOR = "0000FF";

    // To make sure each element is unique, and allow the 'Blank' button
    // to be in multiple spots, use the serialNumber to put at the end
    // of each element id.
    app.serialNumber = 0;

	// Constructor.
    var SaleButton = function (id, title, color, type, discountId, discountText) {
        // A SaleButton will typically be initialized from the configuration.
        //      <PAYMENTBUTTONS defaultbutton="TenderCredit">
        //        <BUTTONGROUP>
        //            <BUTTON id="DeliveryFee" color="AAAA00" ></BUTTON>
        //            <BUTTON id="SpecialInstructions" color="AAAA00"></BUTTON>
        //            <BUTTON id="TenderDiscount1" type="TenderDiscount">
        //                <DISCOUNT id="77e79aac-3198-46cf-868d-b2f81b8be505">Employee 1/2 Off</DISCOUNT>

        // Id is read right from the XML.
        this._id = id;

        // Element id isn't as straight forward... It has to be unique, and can't start with a number.
        this._elementId = "btn" + id + app.serialNumber;
        app.serialNumber++;

        // What to display on the screen for the button.
        this._title = title;
		
        // What color it is.
        // Strip out the first occurrence of a # sign.
        this._color = _cleanColor(color);
    
		// Whether or not it is selected.
        this._selected = false;

        // What the type is
        this._type = type || "";
		
		// Whether or not it is queued for deletion.
		// This allows things like moving elements from one group to another, and then
		// going back and removing them from their previous group all in one shot.
        this._flagForDeletion = false;

        // Any child discount. Make it XML so it is easy to pass back to the server later on.
        if (discountId) {
            this._childXml = '<DISCOUNT id="' + discountId + '">' + escapeHtml(discountText) + '</DISCOUNT>';
        }
        
    };
	
    // Cleans up a color. Returns a default color if the color is not valid.
    var _cleanColor = function (color) {
        var result = _DEFAULT_COLOR;

        // A color should be a 6 hex-digit string.
        if (color && app.isString(color)) {
            var re = /#/;
            var colorWithoutHash = color.replace(re, "");
            color = colorWithoutHash;
            if (color && color.length === 6) {
                result = color.toUpperCase();
            }
        }
        return result;
    }


	// Prototype functions.
    SaleButton.prototype = {
		
		// Return the button id.
		getId: function() {
			return this._id;
		},
		
		// Return whether it is equal with another button.
		// If they have the same id, they are equal.
		isEqual: function(otherButton) {
			var result = false;
			if (otherButton && otherButton.getId) {
				if (this._id === otherButton.getId()) {
					result = true;
				}
			}
			return result;
		},
		
		// Return the id with "btn" prefixed.
		getElementId: function () {
		    return this._elementId;
		},
		
		// Return the button title.
		getTitle: function() {
			return this._title;
		},

        // Return the button type.
		getType: function () {
		    return this._type;
		},
		
		// Return the button color.
		getColor: function() {
			return this._color;
		},
		
		// Return whether or not the button is selected.
        getSelected: function() {
            return this._selected;
        },

        // Return child XML
        getChildXml: function() {
            return this._childXml;
        },
		
        select: function() {
            this._selected = true;
        },

		unSelect: function() {
			this._selected = false;
		},
		
		// Toggle whether the button is selected.
        toggleSelected: function() {
			// If it is selected ...
            if (this._selected) {
				// unselect it.
				this._selected = false;
			} else {
				this._selected = true;
			}
        },

        // Return a JSON representation of the button.
        getJSON: function () {
            return '{"@id": "' + this._id + '", "@color": "' + this._color + '", "@type": "' + this._type + '", "@childxml": "' + escapeHtml(this._childXml) + '"}';
        },
		
        // Return an XML representation of the button.
		getXML: function() {
		    return '<BUTTON id="' + this._id + '" color="' + this._color + ' type="' + this._type + '">' + this._childXml + '</BUTTON>';
		},
		
        // Return a string representation of the button.
		toString: function() {
		    return this.getJSON();
		},
		
		// Mark a button as being flagged for deletion.
		flagForDeletion: function() {
			this._flagForDeletion = true;
		},
		
		// Mark a button as not being flagged for deletion.
		flagForKeeping: function() {
			this._flagForDeletion = false;
		},
		
		// Returns true if a button is flagged for deletion.
		isFlaggedForDeletion: function() {
			return this._flagForDeletion;
		},
		
		// Change the color.
		setColor: function(newColor) {
			this._color = _cleanColor(newColor);
		},

        // Set child XML.
		setChildXml: function (newXml) {
            this._childXml = newXml;
		}
    };
	
    // Register the object on the app namespace.
    app.SaleButton = SaleButton;

// Pass in dependencies explicitly.
}(window.app));
