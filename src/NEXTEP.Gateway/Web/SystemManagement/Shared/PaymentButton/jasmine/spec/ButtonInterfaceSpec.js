describe("ButtonInterface", function() {
	
	var buttonInterface = new app.ButtonInterface();
	 beforeEach(function() {
		
    });
	
	it("constructor", function() {
	    expect(buttonInterface).toBeDefined();
	});
	it("loadFromJson", function () {
	    expect(buttonInterface.loadFromJson).toBeDefined();
	});
	it("reloadElements", function () {
	    expect(buttonInterface.reloadElements).toBeDefined();
	});
	it("bind", function () {
	    expect(buttonInterface.bind).toBeDefined();
	});
});