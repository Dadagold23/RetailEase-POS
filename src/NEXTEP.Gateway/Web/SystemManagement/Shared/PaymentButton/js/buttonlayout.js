//
// buttonlayout.js
//
// ButtonLayout is a domain object that describes the layout of the payment
// buttons for the point of sale (POS) system.
//
// It depends on the SaleButton and SaleButtons objects, and is registered
// as app.ButtonLayout.
//
(function(app, SaleButton, SaleButtons) {
	"use strict";
    //
    // There are currently only three button groups, organized into rows.
    //
	//   Row 1: [Credit][Check]
	//   Row 2: [Cash]
    //   Row 3: [Coupon][Voucher]
    //
	// Group 0 is considered the 'available' group, where one has not been
    // assigned to a row yet.
    //

    // Constants.
	var AVAILABLE_GROUP = 0;
	var NUM_GROUPS = 3;

    // Workaround.
    var that;

	// Constructor.
    var ButtonLayout = function() {
        // All the buttons are arranged in an array with 4 Button groups.
        //
		// this._allButtons[0] // Available group.
		// this._allButtons[1] // Buttons for row 1
		// this._allButtons[2] // Buttons for row 2.
        // this._allButtons[3] // Buttons for row 3.
        //
		// This allows for iterating through all the groups easily, or just
		// one particular group, in a straight forward manner.
        this._allButtons = new Array();

		// Setup 4 button groups... again group 0 is the available group.
		for (var index = 0; index <= NUM_GROUPS; index++) {
			this._allButtons[index] = new SaleButtons();
		}

        // Workaround.
		that = this;
    };

    // Sort the buttons in the available group.
    var _sortAvailableGroup = function() {
        that._allButtons[AVAILABLE_GROUP].sortByTitle();
    };

	// Helper function to check if a group number is in the valid range.
	// Returns true if it is and false if it is not.
	var _groupIsValid = function(groupNumber) {
		// Group 0 is the available group, and rows 1-3 inclusive are valid.
		var result = false;
		if (groupNumber >= 0 && groupNumber <= NUM_GROUPS) {
			result = true;
		}
		return result;
	};

	// Helper function to get the buttons from a particular group.
	// If selectedOnly is set to true, it only returns the elements that have been selected.
	// Returns null if the group is invalid.
	var _getButtonsFromGroup = function(allButtons, groupNumber, selectedOnly) {
		var result = null;
		if (_groupIsValid(groupNumber)) {
			if (selectedOnly) {
				result = allButtons[groupNumber].getSelected();
			} else {
				result = allButtons[groupNumber];
			}

		}
		return result;
	};

	// Helper function to get the buttons from the available group.
	// If selectedOnly is set to true, it only returns the elements that have been selected.
	// Returns null if the group is invalid.
	var _getAvailableButtons = function(allButtons, selectedOnly) {
		// Use _getButtonsFromGroup, but simply pass in the AVAILALBE_GROUP.
		return _getButtonsFromGroup(allButtons, AVAILABLE_GROUP, selectedOnly);
	};

	// Helper function to add a button to a particular group.
    // Does nothing if the group is invalid.
	var _addButtonToGroup = function(buttonsArray, groupNumber, newButton) {
		app.logTrace("ButtonLayout._addButtonToGroup");
		if (_groupIsValid(groupNumber)) {
			buttonsArray[groupNumber].add(newButton);
		}
	};

    // Special case for blank buttons in the available group.
    // They should be kept in the available group.
	var _isBlankButtonInAvailableGroup = function(button, group) {
	    var result = false;
        if (button.getId() === 'Blank' && group === AVAILABLE_GROUP) {
            result = true;
        }
	    return result;
	};

	// Helper function to remove a button from a particular group.
	// Does nothing if the group is invalid.
	var _removeSelectedButtonsFromGroup = function(allButtons, groupNumber) {
		app.logTrace("ButtonLayout._addButtonToGroup");

		// Go through all the buttons in that group.
		var selectedOnly = false;
		var saleButtonsToRemove = _getButtonsFromGroup(allButtons, groupNumber, selectedOnly);
		for (var index = 0; index < saleButtonsToRemove.numButtons(); index++) {
		    var button = saleButtonsToRemove.getButton(index);
		    button.flagForKeeping();
		    // Ignore blank buttons in the available group ...
		    if (!_isBlankButtonInAvailableGroup(button, groupNumber)) {
		        // If they are selected ...
		        if (button.getSelected()) {
		            // Flag them for deletion.
		            app.logTrace("flagging element " + index + " for removal from group " + groupNumber);
		            button.flagForDeletion();
		        }
		    }
		}
		// Remove the flagged ones all at once.
		saleButtonsToRemove.removeFlagged();
	};

	// Helper function to move selected buttons from one group to another.
	var _moveSelectedButtons = function(allButtons, groupCurrent, groupNew) {
		app.logTrace("Enter buttonlayout._moveSelectedButtons. Moving from " + groupCurrent + " to " + groupNew);
		// We only want to move buttons in a particular group.
		var selectedOnly = true;
		var saleButtonsToMove = _getButtonsFromGroup(allButtons, groupCurrent, selectedOnly);
		for (var index = 0; index < saleButtonsToMove.numButtons(); index++) {
			// If it is indeed selected ...
			var button = saleButtonsToMove.getButton(index);
			if (button.getSelected()) {
			    if (button.getId() === 'Blank') {
                    // Don't add the Blank button to the available group more than once.
			        if (groupNew !== AVAILABLE_GROUP) {
			            // Create a copy of the blank button.
			            var newButton = new app.SaleButton(button.getId(), button.getTitle(), button.getColor(), button.getType());

			            // Add the new button to the new group.
			            _addButtonToGroup(allButtons, groupNew, newButton);
			        }
			    } else {
                    // Add the existing button to the new group.
                    _addButtonToGroup(allButtons, groupNew, button);
                }
			}
		}

		// Remove buttons that have been moved from their old groups.
		_removeSelectedButtonsFromGroup(allButtons, groupCurrent);

	    // Sort the available group.
	    _sortAvailableGroup();
	};

    // Helper function to get the JSON from a button layout.
	var _getButtonsJSON = function (buttonLayout, defaultButtonId) {
	    var result = '{';
	    result += ' "PAYMENTBUTTONS": {';

        // Add JSON for the default button.
	    result += '"@defaultbutton": "' + buttonLayout.getDefaultButton(defaultButtonId) + '",';

	    // Loop through all the groups except the available group.
	    result += '"BUTTONGROUP": [';
	    for (var group = 1; group <= NUM_GROUPS; group++) {
	        var buttonGroup = buttonLayout.getButtonsForGroup(group);
	        result += buttonGroup.getJSON();

            // Add a comma between each array element for valid JSON.
	        if (group != NUM_GROUPS) {
	            result += ",";
	        }
	    }
	    result += ']}';

	    result += "}";
	    return result;
	};

	// Helper function to get the XML from a button layout.
	var _getButtonsXML = function(buttonLayout) {
		var result = '<PAYMENTBUTTONS defaultbutton="' + buttonLayout.getDefaultButton() + '">';
		// Loop through all the groups except the available group.
		for (var group = 1; group <= NUM_GROUPS; group++) {
			var buttonGroup = buttonLayout.getButtonsForGroup(group);
			result += buttonGroup.getXML();
		}
		result += '</PAYMENTBUTTONS>';
		return result;
	};

    // Search all the assigned groups if a button exists in them.
	var _findButtonInGroups = function(buttonLayout, buttonId) {
	    var result = false;
        for (var group = 1; group <= NUM_GROUPS; group++) {
            var buttonGroup = buttonLayout.getButtonsForGroup(group);
            var buttonExistsInGroup = buttonGroup.hasButton(buttonId);
            if (buttonExistsInGroup) {
                result = true;
                break;
            }
        }
	    return result;
	};

    // Check if the JSON object is what we expect.
	var _validateJsonObject = function (jsonObject) {
	    var isValid = false;
	    if (jsonObject && jsonObject.PAYMENTBUTTONS && jsonObject.PAYMENTBUTTONS.BUTTONGROUP) {
	        isValid = true;
	    }
	    return isValid;
	};

    // Utility method.
	var _convertToArray = function (obj) {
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

	// Prototype.
	ButtonLayout.prototype = {

		// Load the button layout from JSON.
        loadFromJson: function(jsonData) {
            app.logDebug(jsonData);
            if (_validateJsonObject(jsonData)) {
                var buttonGroups = jsonData.PAYMENTBUTTONS.BUTTONGROUP;
                for (var group = 0; group < buttonGroups.length; group++) {
                    var buttonGroup = buttonGroups[group];
                    // The button group should have an array of buttons in it.
                    if (buttonGroup && buttonGroup.BUTTON) {
                        var buttonArray = buttonGroup.BUTTON;
                        buttonArray = _convertToArray(buttonArray);
                        for (var index = 0; index < buttonArray.length; index++) {
                            // Get the specific button data transfer object.
                            // Add it to the list.
                            var buttonDto = buttonArray[index];
                            
                            var childXml = "";
                            var discountId = "";
                            var discountText = "";
                            if (buttonDto.hasOwnProperty("DISCOUNT")) {
                                childXml = buttonDto.DISCOUNT;
                                discountId = childXml["@id"];
                                discountText = childXml["#text"];
                            } 
                            var newButton = new SaleButton(buttonDto["@id"], buttonDto["@title"], buttonDto["@color"], buttonDto["@type"], discountId, discountText);
                            if (buttonDto["@childxml"]) {
                                newButton._childXml = htmlUnescape(buttonDto["@childxml"]);
                            }

                            // The actual group/row it is in is either row 1, 2, or 3... Which is not zero based.
                            // Add one for the actual group.
                            var actualGroup = group + 1;
                            _addButtonToGroup(this._allButtons, actualGroup, newButton);

                        }
                    }

                }
            }
        },

	    // There is an enum behind the scenes for all possible buttons.
	    // Load the 'available' group with buttons that are not in a group yet,
        // but are available to be chosen according to the enum.
        loadFromJsonEnum: function(buttonLayout, jsonData) {
            app.logDebug(jsonData);
            if (jsonData) {
                var buttonsDto = jsonData.buttons;
                for (var index = 0; index < buttonsDto.length; index++) {
                    // Get the button at the specified index.
                    var buttonDto = buttonsDto[index];
                    var id = buttonDto.Id;
                    var title = buttonDto.Title;
                    var color = buttonDto.Color;
                    var type = null;
                    
                    if (buttonDto.hasOwnProperty("Type")) {
                        type = buttonDto.Type;
                    }
                    if (buttonDto.hasOwnProperty("type")) {
                        type = buttonDto.type;
                    }

                    // If it is the blank button, always add it to the available group at least once.
                    if (id === 'Blank') {
                        var newButtonBlank = new SaleButton(id, title, color, type);
                        _addButtonToGroup(this._allButtons, AVAILABLE_GROUP, newButtonBlank);
                    }
                    else if (!_findButtonInGroups(buttonLayout, id)) {
                        // If the button isn't already in a group, add it to the available group.
                        var newButtonNormal = new SaleButton(id, title, color, type);
                        _addButtonToGroup(this._allButtons, AVAILABLE_GROUP, newButtonNormal);
                    }
                }
            }
            // Sort the buttons in the available group.
            _sortAvailableGroup();
        },

		// Get the buttons for a particular group.
		getButtonsForGroup: function(groupNumber) {
			var selectedOnly = false;
			return _getButtonsFromGroup(this._allButtons, groupNumber, selectedOnly);
		},

		// Get the buttons for the available group.
		getAvailableButtons: function() {
			var selectedOnly = false;
			return _getAvailableButtons(this._allButtons, selectedOnly);
		},

		// Returns a single button in a particular group.
		//getButton: function(groupNumber, index) {
		//	return _getButtonFromGroup(this._allButtons, groupNumber, index);
		//},

	    // Return a JSON representation of the positioned buttons, sorted per the layout.
		getButtonsJSON: function (parameters) {
            if (!parameters) {
                app.logError("Missing parameters to getButtonsJSON");
            } else if (!parameters.outputElementId && parameters.buttonLayout && parameters.defaultButtonId) {
                app.logError("Missing parameters to getButtonsJSON");
            } else {
                app.getElement(parameters.outputElementId).value = _getButtonsJSON(parameters.buttonLayout, parameters.defaultButtonId);
            }
		},

	    // Return an XML representation of the positioned buttons, sorted per the layout.
		getButtonsXML: function (parameters) {
		    if (parameters) {
		        if (parameters.outputElementId && parameters.buttonLayout) {
		            app.getElement(parameters.outputElementId).value = _getButtonsXML(parameters.buttonLayout);
		        }
		    }
		},

		// Toggles whether a particular button is selected by its id.
		toggleButtonById: function(parameters) {
			// This is called from a click event... for simplicity, pass in all
			// needed parameters as a single object.
			app.logTrace("Enter toggleButtonById");
			var elementId = "";
			var buttonLayout = null;
			var reloadFunction = null;
		    var event = window.event || parameters.event;
		    if (parameters) {
				if (parameters.elementId) {
					elementId = parameters.elementId;
				}
				if (parameters.buttonLayout) {
					buttonLayout = parameters.buttonLayout;
				}
				if (parameters.reloadFunction) {
					reloadFunction = parameters.reloadFunction;
				}
			}
            if (buttonLayout) {
			    // Loop through all the buttons, and if one matches, toggle it.
			    // We have to go through all the buttons because there is no easy mapping
			    // from elementId to its exact group and position chosen in the layout.
			    for (var group = 0; group <= NUM_GROUPS; group++) {
				    var buttons = buttonLayout.getButtonsForGroup(group);
				    if (buttons) {
					    for (var index = 0; index < buttons.numButtons(); index++) {
					        var button = buttons.getButton(index);
					        if (button.getElementId() === elementId) {
					            var selected = button.getSelected();
					            app.logTrace("toggling " + elementId);

					            // If the control key is not held down, unselect the other items.
					            if (event) {
                                    if (!event.ctrlKey) {
                                        buttonLayout.unselectAll({ "buttonLayout": buttonLayout });
                                    }
						        }

                                // Toggle whether or not it is selected.
						        if (!selected) {
						            button.select();
						        } else {
						            button.unSelect();
						        }
						    }
					    }
				    }
			    }
            }

			if (reloadFunction && app.isFunction(reloadFunction)) {
				reloadFunction(buttonLayout);
			}
		},

	    // Sets a discount on a button by its id.
		setDiscountById: function (parameters) {
		    // This is called from a click event... for simplicity, pass in all
		    // needed parameters as a single object.
		    app.logTrace("Enter setDiscountById");
		    var elementId = "";
		    var buttonLayout = null;
		    var reloadFunction = null;
		    var childXml = "";
		    var event = window.event || parameters.event;
		    if (parameters) {
		        if (parameters.elementId) {
		            elementId = parameters.elementId;
		        }
		        if (parameters.buttonLayout) {
		            buttonLayout = parameters.buttonLayout;
		        }
		        if (parameters.reloadFunction) {
		            reloadFunction = parameters.reloadFunction;
		        }
		        if (parameters.childXml) {
		            childXml = parameters.childXml;
		        }
		    }
		    app.logTrace('buttonLayout: setDiscountById: ' + elementId + ', ' + childXml);
		    if (buttonLayout) {
		        // Loop through all the buttons, and if one matches, toggle it.
		        // We have to go through all the buttons because there is no easy mapping
		        // from elementId to its exact group and position chosen in the layout.
		        for (var group = 0; group <= NUM_GROUPS; group++) {
		            var buttons = buttonLayout.getButtonsForGroup(group);
		            if (buttons) {
		                for (var index = 0; index < buttons.numButtons() ; index++) {
		                    var button = buttons.getButton(index);
		                    console.trace(button.getElementId() + " ?= " + elementId);
                            
		                    if (button.getElementId() === elementId) {
		                        app.logTrace("setting discount " + elementId);
		                        button.setChildXml(childXml);
		                    }
		                }
		            }
		        }
		    }

		    if (reloadFunction && app.isFunction(reloadFunction)) {
		        reloadFunction(buttonLayout);
		    }
		},

		// Move selected buttons 'up'.
		moveSelectedButtonsUp: function(groupNumber) {
			app.logTrace("Enter buttonlayout.moveSelectedButtonsUp");
			// Get all the selected buttons for the group specified.
			var selectedOnly = false;
			var buttonsInGroup = _getButtonsFromGroup(this._allButtons, groupNumber, selectedOnly);
			if (buttonsInGroup) {
				// Move the selected ones in the group up.
				buttonsInGroup.moveSelectedUp();
			}
		},

		// Move buttons 'down'.
		moveSelectedButtonsDown: function(groupNumber) {
			app.logTrace("Enter buttonlayout.moveSelectedButtonsDown");
			// Get all the selected buttons for the group specified.
			var selectedOnly = false;
			var buttonsInGroup = _getButtonsFromGroup(this._allButtons, groupNumber, selectedOnly);
			if (buttonsInGroup) {
				// Move the selected ones in the group down.
				buttonsInGroup.moveSelectedDown();
			}
		},

		// Move a button 'left' (moving it from its current group to the available group).
		moveSelectedButtonsLeft: function(groupCurrent) {
			app.logTrace("Enter buttonlayout.moveSelectedButtonsLeft");
			_moveSelectedButtons(this._allButtons, groupCurrent, AVAILABLE_GROUP);
		},

		// Move a button 'right' (moving it from the available group to a new group).
		moveSelectedButtonsRight: function(newGroupNumber) {
			app.logTrace("Enter buttonlayout.moveSelectedButtonsRight");
			_moveSelectedButtons(this._allButtons, AVAILABLE_GROUP, newGroupNumber);
		},

		// Get the number of groups.
		getNumGroups: function() {
			return NUM_GROUPS;
		},

		// Unselect all buttons.
		unselectAll: function (parameters) {
		    app.logTrace("Enter unselectAll");
			if (parameters) {
				if (parameters.buttonLayout) {
					var buttonLayout = parameters.buttonLayout;
					for (var group = 0; group <= buttonLayout.getNumGroups(); group++) {
						var saleButtons = buttonLayout.getButtonsForGroup(group);
						saleButtons.unselectAll();
					}
					if (parameters.reloadFunction) {
					    // Refresh the DOM.
					    parameters.reloadFunction(buttonLayout);
					}
				}
			}
		},

		// Get default button value.
		getDefaultButton: function(defaultButtonId) {
		    // Returns the default button.
		    var element = document.getElementById(defaultButtonId);
		    var value = element.options[element.selectedIndex].value;
		    return value;
		},

		// Change colors of all the selected buttons.
		changeColors: function(parameters) {
			// This could be called from a click event, so for simplicity,
		    // pass the parameters together as a single object.
		    app.logInfo("Changing colors.");
			if (parameters) {
				if (parameters.buttonLayout && parameters.colorPickerElementId) {

					// Read the parameters.
					var buttonLayout = parameters.buttonLayout;
					var colorPickerElementId = parameters.colorPickerElementId;
					var newColor = app.getElement(colorPickerElementId).value;

                    // We only want to change colors to buttons that have been assigned a row.
					for (var group = 1; group <= buttonLayout.getNumGroups(); group++) {
						var saleButtons = buttonLayout.getButtonsForGroup(group);
						for (var index = 0; index < saleButtons.numButtons(); index++) {
							var button = saleButtons.getButton(index);
							if (button.getSelected()) {
								button.setColor(newColor);
							}
						}
					}
					if (parameters.reloadFunction) {
						// Refresh the DOM.
						parameters.reloadFunction(buttonLayout);
					}
				}
			}
		}
	};

	// Register the object on the app namespace.
	app.ButtonLayout = ButtonLayout;

// Pass in dependencies explicitly.
}(window.app, window.app.SaleButton, window.app.SaleButtons));