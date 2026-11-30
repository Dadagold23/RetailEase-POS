// Helper function for testing.
// Add three buttons to saleButtons.
var _addThreeButtons = function(saleButtons) {
	// Add three buttons.
	var id1 = "OneButton";
	var title1 = "One Button";
	var color1 = "FF0000"; // Red
	var newButton1 = new app.SaleButton(id1, title1, color1);
	saleButtons.add(newButton1);
	
	var id2 = "TwoButton";
	var title2 = "Two Button";
	var color2 = "00FF00"; // Green
	var newButton2 = new app.SaleButton(id2, title2, color2);
	saleButtons.add(newButton2);
	
	var id3 = "ThreeButton";
	var title3 = "Three Button";
	var color3 = "0000FF"; // Blue
	var newButton3 = new app.SaleButton(id3, title3, color3);
	saleButtons.add(newButton3);
};

// Helper function for testing.
// Add a single button to saleButtons.
var _addOneButton = function(saleButtons) {
	// Add three buttons.
	var id1 = "OneButton";
	var title1 = "One Button";
	var color1 = "FF0000"; // Red
	var newButton1 = new app.SaleButton(id1, title1, color1);
	saleButtons.add(newButton1);
};

describe("SaleButtons", function() {

	// Declare buttons for the whole describe block.
	var buttons = new app.SaleButtons();
	

	 beforeEach(function() {
		
    });
	
	it("constructor", function() {
		expect(buttons).toBeDefined();
	});
	it("numButtons", function() {
		expect(buttons.numButtons).toBeDefined();	
	});
	it("add", function() {
		// There should be an add method.
		expect(buttons.add).toBeDefined();
		
		// The length before the add should be zero.
		expect(buttons.numButtons()).toBe(0);
		
		// Add the button.
		var id1 = "OneButton";
		var title1 = "One Button";
		var color1 = "FF0000"; // Red
		var newButton1 = new app.SaleButton(id1, title1, color1);
		buttons.add(newButton1);
		
		// The length should of increased.
		expect(buttons.numButtons()).toBe(1);
		
		// The button added should have the same properties.
		var buttonAdded = buttons.getButton(0);
		expect(buttonAdded.getId()).toBe(id1);
		expect(buttonAdded.getTitle()).toBe(title1);
		expect(buttonAdded.getColor()).toBe(color1);
		
		// We should be able to remove that button.
		buttons.removeAll();
		
		// The length should be back to zero.
		expect(buttons.numButtons()).toBe(0);
	});
	it("getButton", function() {
		expect(buttons.getButton).toBeDefined();	
	});
	it("hasButton", function () {
	    expect(buttons.hasButton).toBeDefined();
	    buttons.removeAll();
	    _addThreeButtons(buttons);
	    var arrayHasButtonTwo = buttons.hasButton("TwoButton");
	    expect(arrayHasButtonTwo).toBe(true);

	});
	it("remove", function() {
		expect(buttons.remove).toBeDefined();
		buttons.removeAll();
		// Add a test button.
		_addOneButton(buttons);
		expect(buttons.numButtons()).toBe(1);
		
		// Remove it.
		buttons.remove(0);
	
		// Check the length.
		expect(buttons.numButtons()).toBe(0);
	});
	it("removeButton", function() {
		expect(buttons.removeButton).toBeDefined();	
		
		var button1 = new app.SaleButton("OneButton", "One Button", "FF0000");
		
		// Add a test button.
		var buttons1 = new app.SaleButtons();
		buttons1.add(button1);
		expect(buttons1.numButtons()).toBe(1);
		
		// Remove it.
		buttons1.removeButton(button1);
	
		// Check the length.
		expect(buttons1.numButtons()).toBe(0);
		
	});
	it("unselectAll", function() {
		expect(buttons.unselectAll).toBeDefined();
		// Tested in the next section.
	});
	it("toggleSelected", function() {
		expect(buttons.toggleSelected).toBeDefined();
		// Tested in the next section.
	});
	it("getSelected", function() {
		expect(buttons.getSelected).toBeDefined();
		// Clear the list.
		buttons.removeAll();
		
		// Add a test button.
		var id = 123;
		var title = "hello";
		var color = "00FF00";
		var newButton = new app.SaleButton(id, title, color);
		buttons.add(newButton);
		
		// Selected it.
		buttons.toggleSelected(0);
		
		// Check there is now one selected button.
		var selectedButtons = buttons.getSelected();
		expect(selectedButtons.numButtons).toBeDefined();
		expect(selectedButtons.numButtons()).toBe(1);
		
		// Unselect it.
		buttons.toggleSelected(0);
		
		// Check that it is unselected.
		var selectedButtonsNow = buttons.getSelected();
		expect(selectedButtonsNow.numButtons()).toBe(0);
		
		// Cleanup.
		buttons.removeAll();
	});
	it("moveSelectedUp", function() {
		expect(buttons.moveSelectedUp).toBeDefined();
		buttons.removeAll();
		_addThreeButtons(buttons);

		// Move the last one to the top.
		buttons.toggleSelected(2); // indexed at two.
		buttons.moveSelectedUp();
		buttons.moveSelectedUp();
		
		var buttonAtIndex0 = buttons.getButton(0);
		var buttonAtIndex1 = buttons.getButton(1);
		var buttonAtIndex2 = buttons.getButton(2);
		
		// Should now be blue, red, green.
		expect(buttonAtIndex0.getId()).toBe("ThreeButton");
		expect(buttonAtIndex0.getColor()).toBe("0000FF");
		expect(buttonAtIndex0.getTitle()).toBe("Three Button");
		
		expect(buttonAtIndex1.getId()).toBe("OneButton");
		expect(buttonAtIndex1.getColor()).toBe("FF0000");
		expect(buttonAtIndex1.getTitle()).toBe("One Button");
		
		expect(buttonAtIndex2.getId()).toBe("TwoButton");
		expect(buttonAtIndex2.getColor()).toBe("00FF00");
		expect(buttonAtIndex2.getTitle()).toBe("Two Button");
		
		// Cleanup.
		buttons.removeAll();
		expect(buttons.numButtons()).toBe(0);
	});
	it("moveSelectedDown", function() {
		expect(buttons.moveSelectedDown).toBeDefined();	
		buttons.removeAll();
		// Add three buttons.
		_addThreeButtons(buttons);
		
		// Move the first one to the bottom.
		buttons.toggleSelected(0); // indexed at two.
		buttons.moveSelectedDown();
		buttons.moveSelectedDown();
		buttons.toggleSelected(0);
		
		var buttonAtIndex0 = buttons.getButton(0);
		var buttonAtIndex1 = buttons.getButton(1);
		var buttonAtIndex2 = buttons.getButton(2);
		
		// Should now be green, blue, red.
		expect(buttonAtIndex0.getId()).toBe("TwoButton");
		expect(buttonAtIndex0.getColor()).toBe("00FF00");
		expect(buttonAtIndex0.getTitle()).toBe("Two Button");
		
		expect(buttonAtIndex1.getId()).toBe("ThreeButton");
		expect(buttonAtIndex1.getColor()).toBe("0000FF");
		expect(buttonAtIndex1.getTitle()).toBe("Three Button");
		
		expect(buttonAtIndex2.getId()).toBe("OneButton");
		expect(buttonAtIndex2.getColor()).toBe("FF0000");
		expect(buttonAtIndex2.getTitle()).toBe("One Button");
		
		// Cleanup.
		buttons.removeAll();
		expect(buttons.numButtons()).toBe(0);
	});
	it("getJSON", function () {
	    expect(buttons.getJSON).toBeDefined();
	    buttons.removeAll();
	    expect(buttons.getJSON()).toBe('{"BUTTON":[]}');
	});
	it("getXML", function() {
		expect(buttons.getXML).toBeDefined();
		buttons.removeAll();
		expect(buttons.getXML()).toBe("<BUTTONGROUP></BUTTONGROUP>");
	});
	it("removeAll", function() {
		expect(buttons.removeAll).toBeDefined();
		buttons.removeAll();
		_addThreeButtons(buttons);
		expect(buttons.numButtons()).toBe(3);
		buttons.removeAll();
		expect(buttons.numButtons()).toBe(0);
	});	
	it("flagForDeletion", function() {
		expect(buttons.flagForDeletion).toBeDefined();
	});	
	it("removeFlagged", function() {
		expect(buttons.removeFlagged).toBeDefined();
		
		// Test out deleting elements that are marked as flagged for deletion.
		buttons.removeAll();
		_addThreeButtons(buttons);
		expect(buttons.numButtons()).toBe(3);
		
		// Flag the second element, and remove it.
		buttons.flagForDeletion(1);
		buttons.removeFlagged();
		
		// Should now have two buttons. The 'blue' and 'red' ones.
		// We deleted the green one.
		expect(buttons.numButtons()).toBe(2);
		var buttonRed = buttons.getButton(0);
		var buttonBlue = buttons.getButton(1);
		expect(buttonRed.getColor()).toBe("FF0000");
		expect(buttonBlue.getColor()).toBe("0000FF");
		
	});
	it("sortById", function () {
	    expect(buttons.sortById).toBeDefined();

	    buttons.removeAll();
	    _addThreeButtons(buttons);

	    expect(buttons.numButtons()).toBe(3);
	    buttons.sortById();

	    var buttonAtIndex0 = buttons.getButton(0);
	    var buttonAtIndex1 = buttons.getButton(1);
	    var buttonAtIndex2 = buttons.getButton(2);

	    // Should now be green, blue, red.
	    expect(buttonAtIndex0.getId()).toBe("OneButton");
	    expect(buttonAtIndex0.getColor()).toBe("FF0000");
	    expect(buttonAtIndex0.getTitle()).toBe("One Button");

	    expect(buttonAtIndex1.getId()).toBe("ThreeButton");
	    expect(buttonAtIndex1.getColor()).toBe("0000FF");
	    expect(buttonAtIndex1.getTitle()).toBe("Three Button");

	    expect(buttonAtIndex2.getId()).toBe("TwoButton");
	    expect(buttonAtIndex2.getColor()).toBe("00FF00");
	    expect(buttonAtIndex2.getTitle()).toBe("Two Button");



	});
});