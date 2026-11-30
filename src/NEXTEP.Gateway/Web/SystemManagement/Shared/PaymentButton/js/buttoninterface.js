// 
// buttoninterface.js
//
// The purpose of this file is to define functions for the UI to hook into.
//
(function(app, ButtonLayout) {
    "use strict";
	
    // Constructor.
    var ButtonInterface = function () {
        this._buttonLayout = new ButtonLayout();
    };

    // By convention, each of the group elements is prefixed with "list".
    // This is because they are rendered as ordered lists <ol>.
    // <select id="list0">...</select> <select id="list1">...</select> ... 
    var GROUP_ELEMENT_PREFIX = "list";

    // Helpers.
    var _btnUpClick = function (parameters) {
        if (parameters && parameters.buttonLayout) {
            var buttonLayout = parameters.buttonLayout;
            if (parameters.group) {
                var group = parameters.group;
                app.logTrace("Moving buttons up in group " + group);
                buttonLayout.moveSelectedButtonsUp(group);
                _reloadElements(buttonLayout);
            }
        }
    };
    var _btnDownClick = function (parameters) {
        if (parameters && parameters.buttonLayout) {
            var buttonLayout = parameters.buttonLayout;
            if (parameters.group) {
                var group = parameters.group;
                app.logTrace("Moving buttons down in group " + group);
                buttonLayout.moveSelectedButtonsDown(group);
                _reloadElements(buttonLayout);
            }
        }
    };
    var _btnLeftClick = function (parameters) {
        if (parameters && parameters.buttonLayout) {
            var buttonLayout = parameters.buttonLayout;
            if (parameters.group) {
                var group = parameters.group;
                app.logTrace("Moving buttons left from group" + group);

                // Move the selected buttons to the left.
                buttonLayout.moveSelectedButtonsLeft(group);

                // Unselect those elements and refresh the document.
                buttonLayout.unselectAll({ "buttonLayout": buttonLayout, "reloadFunction": _reloadElements });
            }
        }
    };
    var _btnRightClick = function (parameters) {
        if (parameters && parameters.buttonLayout) {
            var buttonLayout = parameters.buttonLayout;
            if (parameters.group) {
                var group = parameters.group;
                app.logTrace("Moving buttons right to group " + group);

                // Move the selected buttons to the right.
                buttonLayout.moveSelectedButtonsRight(group);

                // Unselect those elements and refresh the document.
                buttonLayout.unselectAll({ "buttonLayout": buttonLayout, "reloadFunction": _reloadElements });
            }
        }
    };



    // When users click the up, down, left, and right buttons.
    var _bindArrows = function (buttonLayout) {
        for (var group = 1; group <= buttonLayout.getNumGroups() ; group++) {
            app.addClickEventListener("btnUp" + group, _btnUpClick, { "buttonLayout": buttonLayout, "group": group });
            app.addClickEventListener("btnDown" + group, _btnDownClick, { "buttonLayout": buttonLayout, "group": group });
            app.addClickEventListener("btnLeft" + group, _btnLeftClick, { "buttonLayout": buttonLayout, "group": group });
            app.addClickEventListener("btnRight" + group, _btnRightClick, { "buttonLayout": buttonLayout, "group": group });
        }
    };

    // When users click the other buttons.
    var _bindSalesButtons = function (buttonLayout) {
        for (var group = 0; group <= buttonLayout.getNumGroups() ; group++) {
            var buttons = buttonLayout.getButtonsForGroup(group);
            for (var index = 0; index < buttons.numButtons() ; index++) {
                var button = buttons.getButton(index);
                var id = button.getElementId();

                // The click event listener toggles 'selected' for the specified element... updates
                // the view model and reloads the elements.
                app.addClickEventListener(id, buttonLayout.toggleButtonById, { "elementId": id, "buttonLayout": buttonLayout, "reloadFunction": _reloadElements });
            }
        }
    };

    // Whenever the user clicks 'unselect all', unselect all the buttons.
    var _bindUnselected = function (buttonLayout) {
        app.addClickEventListener("clear", buttonLayout.unselectAll, { "buttonLayout": buttonLayout, "reloadFunction": _reloadElements });
    };

    // When the user hits 'save', we want to store important information going back to the server in the output element id.
    var _bindJSON = function (buttonLayout, outputButtonId, outputElementId, defaultButtonId) {
        app.logTrace("Binding JSON output");
        app.addClickEventListener(outputButtonId, buttonLayout.getButtonsJSON, { "buttonLayout": buttonLayout, "outputElementId": outputElementId, "defaultButtonId": defaultButtonId });
    };

    // Whenever user changes the color in the color picker, all selected elements also get their color updated.
    var _bindColorPicker = function (buttonLayout, colorPickerElementId, commitColorChangesElementId) {
        app.logTrace("Binding color picker");
        app.addClickEventListener(commitColorChangesElementId, buttonLayout.changeColors, { "buttonLayout": buttonLayout, "colorPickerElementId": colorPickerElementId, "reloadFunction": _reloadElements });
    };

    // Helper function to do all the element binding.
    var _bind = function (buttonLayout, colorPickerElementId, commitColorChangesElementId, outputButtonId, outputElementId, defaultButtonId) {
        // When users click the up, down, left, and right buttons.
        _bindArrows(buttonLayout);

        // When user clicks the button to unselect all.
        _bindUnselected(buttonLayout);

        // When user clicks the button to 'save'.
        _bindJSON(buttonLayout, outputButtonId, outputElementId, defaultButtonId);

        // When user picks a different color in the color picker.
        _bindColorPicker(buttonLayout, colorPickerElementId, commitColorChangesElementId);
    }

    // Helper function to clear the document for a single group.
    var _clearList = function (index) {
        var element = app.getElement(GROUP_ELEMENT_PREFIX + index);
        app.clearContent(element);
    };

    // Helper function to clear the document for all the groups.
    var _clearLists = function (numGroups) {
        for (var index = 0; index <= numGroups; index++) {
            _clearList(index);
        }
    };

    // Helper function to add a single button to a group.
    var _addButtonToGroup = function (newElement, groupId) {
        var group = app.getElement(GROUP_ELEMENT_PREFIX + groupId);
        app.appendChild(group, newElement);
    };

    // Add an element to a list based on the button data provided.
    var _addElementToGroup = function (button, group) {
        if (button) {
            // Get all the button properties.
            var id = button.getId();
            var title = button.getTitle();
            var color = button.getColor();
            var elementId = button.getElementId();
            var selected = button.getSelected();
            var type = button.getType();
            var childXml = button.getChildXml();
            var childXmlText = "";
            if (childXml) {
                childXmlText = $(childXml).text();
            }
           
            // Create a new element.
            var newElement = app.createElement("li");

            // Set the element id.
            app.setAttribute(newElement, "id", elementId);

            // Set the id from the XML file it came in on.
            app.setAttribute(newElement, "data-id", id);
            app.setText(newElement, title);
            app.setAttribute(newElement, "data-selected", selected.toString());
            if (type && type.length > 0) {
                app.logTrace("childXml:" + childXml + ", inner text: " + childXmlText);
                var typeLink = app.createElement("button");
                app.setAttribute(typeLink, "id", "discount" + elementId);
                app.setAttribute(typeLink, "class", "btn btn-link discountlink");
                app.setAttribute(typeLink, "data-toggle", "modal");
                app.setAttribute(typeLink, "data-target", "#discountModal");
                app.setAttribute(typeLink, "keyboard", "true"); // keyboard=true means you can hit escape to close the popup
                app.setAttribute(typeLink, "backdrop", "static"); // static means you can click anywhere to close the popup

                if (childXml) {
                    if (childXmlText.length > 0) {
                        app.setText(typeLink, childXmlText);
                    } else {
                        app.setText(typeLink, "...");
                    }
                } else {
                    app.setText(typeLink, "...");
                }
                
                //app.setAttribute(typeLink, "href", "#");
                app.setAttribute(typeLink, "data-type", type);
                app.appendChild(newElement, typeLink);
            }
            app.setAttribute(newElement, "data-color",  color);


            // Add a small box within the element to sample the color.
            if (id !== 'Blank') {
                var childColor = app.createElement("div");
                app.setText(childColor, '\xa0'); // Place some fake text inside the element so it sizes in all browsers. Non-breakable space is char 0xa0 (160 dec)
                app.setAttribute(childColor, "class", 'colorswatch'); // Give it a CSS class for the stylesheet
                app.setAttribute(childColor, "style", 'background-color: ' + "#" + color); // Set its color
                app.appendChild(newElement, childColor); // Add it  
            }

            // Add the button to the appropriate group.
            _addButtonToGroup(newElement, group);
        }
    };

    // When the model changes, refresh the DOM.
    var _reloadElements = function (buttonLayout) {
        app.logTrace("Enter _reloadElements");
        if (buttonLayout) {
            // Clear any previously set elements.
            _clearLists(buttonLayout.getNumGroups());

            // For each group ...
            for (var group = 0; group <= buttonLayout.getNumGroups() ; group++) {
                // Get all the buttons for that particular group.
                var buttons = buttonLayout.getButtonsForGroup(group);

                // For each of the buttons ...
                for (var index = 0; index < buttons.numButtons() ; index++) {
                    // Get the button.
                    var button = buttons.getButton(index);

                    // Add it to the appropriate group.
                    _addElementToGroup(button, group);
                }
            }

            // The buttons have just been wiped out and added back.
            // Have to re-attach event listeners.
            _bindSalesButtons(buttonLayout);
        }
    };


    // Prototype.
    ButtonInterface.prototype = {
        // Load the button layout from JSON.
        loadFromJson: function (jsonData, jsonDataEnum) {
            this._buttonLayout.loadFromJson(jsonData);
            this._buttonLayout.loadFromJsonEnum(this._buttonLayout, jsonDataEnum);
        },

        // Reload the page.
        reloadElements: function () {
            _reloadElements(this._buttonLayout);
        },

        // Bind the event listeners.
        bind: function (colorPickerElementId, commitColorChangesElementId, outputButtonId, outputElementId, defaultButtonId) {
            _bind(this._buttonLayout, colorPickerElementId, commitColorChangesElementId, outputButtonId, outputElementId, defaultButtonId);
        },

        // Bind discount listener.
        setDiscount: function (elementId, childXml) {
            this._buttonLayout.setDiscountById({ "elementId": elementId, "buttonLayout": this._buttonLayout, "reloadFunction": _reloadElements, "childXml": childXml });
        }
    };

    // Register the object on the app namespace.
    app.ButtonInterface = ButtonInterface;

// Pass in dependencies explicitly.
}(window.app, app.ButtonLayout));
