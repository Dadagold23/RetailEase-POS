function DiscountController() {
    var self = this;
    self.MODAL_ID = "discountModal";
    self.SAVE_ID = "discountSave";
    self.CLOSE_ID = "discountClose";
    self.SELECT_ID = "discountSelect";
    self.DISCOUNT_CHOICES = 'ctl00_cphu_txtDiscountChoices';
    self.discountList = [];

    self.loadChoices = function () {
        var element = $("#" + self.DISCOUNT_CHOICES);
        if (!element.length > 0) {
            throw "Missing element " + self.DISCOUNT_CHOICES;
        }

        var value = element.val();
        console.log(value);
        if (value.length > 0) {
            self.discountList = app.parseJSON(value);
        } else {
            app.logDebug("No discounts to show!");
        }
    };

    self.load = function () {
        self.loadChoices();
        var discountModal = new DiscountModal(self.discountList, self.save);
        discountModal.bind(self.MODAL_ID, self.SAVE_ID, self.CLOSE_ID, self.SELECT_ID);
        discountModal.populateDropdown(self.discountList);
    };

    self.save = function ($buttonElement, formData) {
        app.logTrace('save called... Passing it down to the button layout controller.');
        var discountParentId = $buttonElement.closest("li").prop("id");
        if (!discountParentId.length > 0) {
            throw vm.missingValueMessage + discountParentId;
        }

        app.controller.setDiscount(discountParentId, formData);
        debugger;
    };
}