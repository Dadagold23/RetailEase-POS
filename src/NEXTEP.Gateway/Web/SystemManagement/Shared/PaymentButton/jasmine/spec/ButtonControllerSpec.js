describe("ButtonController", function() {
	
	var buttonController = new app.ButtonController();
	 beforeEach(function() {
		
    });
	
	it("constructor", function() {
		expect(buttonController).toBeDefined();
	});
	it("bodyOnLoad", function () {
		expect(buttonController.bodyOnLoad).toBeDefined();
	});
});