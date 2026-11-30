describe("ButtonLayout", function() {
	var buttonLayout = new app.ButtonLayout();
	 beforeEach(function() {
		
    });
	
	it("constructor", function() {
		expect(buttonLayout).toBeDefined();
	});
	it("loadFromJson", function() {
		expect(buttonLayout.loadFromJson).toBeDefined();
	});
	it("loadFromJsonEnum", function () {
	    expect(buttonLayout.loadFromJsonEnum).toBeDefined();
	});
	it("getButtonsForGroup", function() {
		expect(buttonLayout.getButtonsForGroup).toBeDefined();	
	});
	it("getAvailableButtons", function() {
		expect(buttonLayout.getAvailableButtons).toBeDefined();	
	});
	it("getButtonsJSON", function () {
	    expect(buttonLayout.getButtonsJSON).toBeDefined();
	});
	it("getButtonsXML", function() {
		expect(buttonLayout.getButtonsXML).toBeDefined();	
	});
	it("toggleButtonById", function() {
		expect(buttonLayout.toggleButtonById).toBeDefined();	
	});
	it("moveSelectedButtonsUp", function() {
		expect(buttonLayout.moveSelectedButtonsUp).toBeDefined();	
	});
	it("moveSelectedButtonsDown", function() {
		expect(buttonLayout.moveSelectedButtonsDown).toBeDefined();	
	});
	it("moveSelectedButtonsLeft", function() {
		expect(buttonLayout.moveSelectedButtonsLeft).toBeDefined();	
	});
	it("moveSelectedButtonsRight", function() {
		expect(buttonLayout.moveSelectedButtonsRight).toBeDefined();	
	});
	it("getNumGroups", function() {
		expect(buttonLayout.getNumGroups).toBeDefined();	
		expect(buttonLayout.getNumGroups()).toBe(3);	
	});
	it("unselectAll", function() {
		expect(buttonLayout.unselectAll).toBeDefined();	
	});
	it("getDefaultButton", function() {
		expect(buttonLayout.getDefaultButton).toBeDefined();	
	});
	it("changeColors", function() {
		expect(buttonLayout.changeColors).toBeDefined();	
	});
	
});