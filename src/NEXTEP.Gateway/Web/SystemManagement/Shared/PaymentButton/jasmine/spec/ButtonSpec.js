describe("SaleButton", function() {
    var saleButton = new app.SaleButton("TenderCredit", "Tender Credit", "0000FF");
	 beforeEach(function() {
		
    });
	
	it("constructor", function() {
		expect(saleButton).toBeDefined();
	});
	
	it("getId", function() {
	    expect(saleButton.getId()).toBe("TenderCredit");
	});
	it("isEqual", function() {
		expect(saleButton.isEqual).toBeDefined();
		var button2 = new app.SaleButton("TenderCredit", "Tender Credit 2", "FF00FF");
		var areEqual = saleButton.isEqual(button2);
		expect(areEqual).toBe(true);
	});
	it("getElementId", function() {
	    expect(saleButton.getElementId()).toBe("btnTenderCredit0");
	});
	it("getTitle", function() {
	    expect(saleButton.getTitle()).toBe("Tender Credit");
	});	
	it("getColor", function() {
		expect(saleButton.getColor()).toBe('0000FF');
	});	
	it("getSelected", function() {
		expect(saleButton.getSelected()).toBe(false);
	});	
	it("unSelect", function() {
		expect(saleButton.unSelect).toBeDefined();
	});	
	it("toggleSelected", function() {
		saleButton.toggleSelected();
		expect(saleButton.getSelected()).toBe(true);
	});
	it("getJSON", function () {
	    expect(saleButton.getJSON()).toBe('{"@id": "TenderCredit", "@color": "0000FF"}');
	});
	it("getXML", function() {
	    expect(saleButton.getXML()).toBe('<BUTTON id="TenderCredit" color="0000FF"></BUTTON>');
	});	
	it("toString", function() {
		expect(saleButton.toString).toBeDefined();
	});	
	it("flagForDeletion", function() {
		expect(saleButton.flagForDeletion).toBeDefined();
	});	
	it("isFlaggedForDeletion", function() {
		expect(saleButton.isFlaggedForDeletion).toBeDefined();
	});
	it("setColor", function () {
	    expect(saleButton.setColor).toBeDefined();
	});
});