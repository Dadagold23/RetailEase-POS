//
// salebuttons.js
//
// SaleButtons are a collection of type SaleButton.
//
// SaleButtons are registered on the app namespace as app.SaleButtons.
//
(function(app) {
    "use strict";
	
    // Constructor.
    var SaleButtons = function() {
        this._buttons = new Array();
    };
	
	// Helper function to check if an index is valid for an array.
	// Helps prevent index out of bounds exceptions.
	var _checkIndex = function(array, index) {
		var result = false;
		if (index >= 0 && index < array.length) {
			result = true;
		}
		return result;
	}
	
	// Helper function to swap two buttons in an array.
	var _safeSwapButtons = function (buttonsArray, x, y) {
	    // Double checks the indexing to make sure there are no out of bounds errors.
	    if (_checkIndex(buttonsArray, x) && _checkIndex(buttonsArray, y)) {
            // Typical swap logic.
			var temp = buttonsArray[y];
			buttonsArray[y] = buttonsArray[x];
			buttonsArray[x] = temp;
		}
	};
	
	// Helper function to move a button up in its array.
	// Does not check whether or not the button is selected.
	var _moveUp = function(buttonsArray, currentIndex) {
		// Index of the previous element in the array.
		var indexPrevious = currentIndex -1;
		_safeSwapButtons(buttonsArray, currentIndex, indexPrevious);		
	};
	
	// Helper function to move a button down in its array.
	// Does not check whether or not the button is selected.
	var _moveDown = function(buttonsArray, currentIndex) {
		// Index of the next element in the array.
		var indexNext = currentIndex + 1;
		_safeSwapButtons(buttonsArray, currentIndex, indexNext);
	};

    // Comparison function for sorting.
	function _compareById(a, b) {
        // a is less than b by the ordering criteria...
	    if (a.getId() < b.getId()) {
	        return -1;
	    }
        // A is greater than b by the ordering criteria...
	    if (a.getId() > b.getId()) {
	        return 1;
	    }
	    // a must be equal to b
	    return 0;
	}

    // Comparison function for sorting.
	function _compareByTitle(a, b) {
	    // a is less than b by the ordering criteria...
	    if (a.getTitle() < b.getTitle()) {
	        return -1;
	    }
	    // A is greater than b by the ordering criteria...
	    if (a.getTitle() > b.getTitle()) {
	        return 1;
	    }
	    // a must be equal to b
	    return 0;
	}
	
	// Prototype.
    SaleButtons.prototype = {
		// How many buttons are in the array.
        numButtons: function() {
			var result = 0;
			if (this._buttons && this._buttons.length) {
				result = this._buttons.length;
			}
			return result;
		},
		
        // Add a button to the array.
        add: function(newSalesButton) {
			// Push the button on the end of the array.
            this._buttons.push(newSalesButton);
        },
		
		// Get a button from the array.
		// Returns null if the index is invalid.
		getButton: function(index) {
			var result = null;
			if (_checkIndex(this._buttons, index)) {
				result = this._buttons[index];
			}
			return result;
		},

        // Check if a particular button is in the array.
		hasButton: function (buttonId) {
		    var result = false;
            for (var index = 0; index < this._buttons.length; index++) {
                var button = this._buttons[index];
                if (button.getId() === buttonId) {
                    result = true;
                    // Found a match... break out of the loop.
                    break;
                }
            }
            return result;
		},
		
		// Remove a button from the array at a particular index.
        remove: function(index) {
			if (index > -1) {
				// Use the splice function common to all JavaScript implementations.
				this._buttons.splice(index, 1);
			}
        },
		
		// Remove a particular button from the array.
        removeButton: function(button) {
			for (var index = 0; index < this._buttons.length; index++) {
				var currentButton = this._buttons[index];
				if (currentButton.isEqual(button)) {
					this.remove(index);
					return;
				}
			}
        },
		
		// Unselect all the buttons.
        unselectAll: function () {
			for (var index = 0; index < this._buttons.length; index++) {
				var button = this._buttons[index];
				button.unSelect();
			}
		},
		
		// Toggle a selected button.
		toggleSelected: function(index) {
			if (index > -1 && index < this._buttons.length) {
				var button = this._buttons[index];
				button.toggleSelected();
			}
		},
		
		// Return a new array of only the selected elements.
		getSelected: function() {
			var newArray = new SaleButtons();
			for (var index = 0; index < this._buttons.length; index++) {
				var button = this._buttons[index];
				if (button.getSelected()) {
					newArray.add(button);
				}
			}
			return newArray;
		},
		
		// Move selected buttons up in the array.
		moveSelectedUp: function() {
			app.logTrace("Enter SaleButtons.moveSelectedUp");
			for (var index = 0; index < this._buttons.length; index++) {
				var button = this._buttons[index];
				var selected = button.getSelected();
				if (selected) {
					_moveUp(this._buttons, index);
				}
			}
		},
	
		// Move selected buttons down in the array.
		moveSelectedDown: function() {
			app.logTrace("Enter SaleButtons.moveSelectedDown");
			// Step through the array backwards to prevent hitting the same element twice.
			for (var index = this._buttons.length-1; index >=0; index--) {
				var button = this._buttons[index];
				var selected = button.getSelected();
				// Only move the selected buttons down.
				if (selected) {
					_moveDown(this._buttons, index);
				}
			}
		},

        // Get a JSON representation of the buttons.
		getJSON: function() {
		    app.logTrace("Enter SaleButtons.getJSON");
		    var result = '{"BUTTON":[';
		    var lastIndex = this._buttons.length - 1;
		    for (var index = 0; index < this._buttons.length; index++) {
		        var button = this._buttons[index];
		        result += button.getJSON();

                // Add a comma between buttons when getting a list.
		        if (index !== lastIndex) {
		            result += ",";
		        }
		    }
		    result += "]}";
		    return result;
		},
		
		// Get an XML representation of the buttons.
		getXML: function() {
			app.logTrace("Enter SaleButtons.getXML");
			var result = "<BUTTONGROUP>";
			for (var index = 0; index < this._buttons.length; index++) {
				var button = this._buttons[index];
				result += button.getXML();
			}
			result += "</BUTTONGROUP>";
			return result;
		},
		
		// Clear the array.
		removeAll: function() {
		    // There are many ways to do this... using splice should be
            // just as good in performance, if not better, than others.
		    this._buttons.splice(0, this._buttons.length);
            // These options would work as well.
			// this._buttons.length = 0; // length is read and write.
			// popping them off one by one is also an option, but slower.
		},
		
		// Flag a particular button for deletion.
		flagForDeletion: function(index) {
			if (_checkIndex(this._buttons,index)) {
				this._buttons[index].flagForDeletion();
			}
		},
		
		// Delete buttons flagged for deletion.
		removeFlagged: function () {
			var newArray = new Array();
			// Generate a new array without the elements that are flagged for deletion.
			for (var index = 0; index < this._buttons.length; index++) {
				var button = this._buttons[index];
				if (!this._buttons[index].isFlaggedForDeletion()) {
					newArray.push(button);
				}
			}
			this._buttons = newArray;
		},

        // Sort the buttons by id
		sortById: function () {
		    this._buttons.sort(_compareById);
		},

        // Sort the buttons by id
		sortByTitle: function () {
		    this._buttons.sort(_compareByTitle);
		}
    };

    // Register the object on the app namespace.
    app.SaleButtons = SaleButtons;

// Pass in dependencies explicitly.
}(window.app, window.app.SaleButton));