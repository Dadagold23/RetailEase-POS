function ProductModel() {
    var self = this;

    self.id = 0;
    self.productType = ko.observable("");
    self.name = ko.observable("");
    self.errorMessage = ko.observable("");
}

function Product() {

    var self = this;
    self.model = new ProductModel();
    self.editMode = false;

    self.bind = function () {
        ko.applyBindings(_softwareUpdates.product.model, document.getElementById('software-updates-container'));
    };

    self.unbind = function () {
        ko.unapplyBindings($("#software-updates-container"), true);
    };

    self.cancel = function () {
        self.unbind();
        self.reset();
        _softwareUpdates.loadContent('deployment', '#software-updates-container');
    };

    self.reset = function () {
        self.model = new ProductModel();
        if ($('#productId').val()) {
            self.model.id = $('#productId').val();
        }
        if ($('#productType').val()) {
            self.model.productType($('#productType').val);
        }
        if ($('#name').val()) {
            self.model.name($('#name').val());
        }
        if ($('#editMode').val()) {
            self.editMode = ($('#editMode').val().toLowerCase() == "update");
        }
    };

    self.submit = function () {
        var form = $("#addProduct");

        form.validate({
            rules: {
                "Product.ProductType": {
                    required: true
                },
                "Product.Name": {
                    required: true
                }
            },
            messages: {
                "Product.ProductType" : "Please select a product type",
                "Product.Name": "Please enter a name"
            },
            errorElement: 'span',            
            errorPlacement: function (error, element) {
                error.appendTo($("label[for='" + element.attr("name") + "']"));
            }
        });

        if (form.valid()) {
            self.unbind();
            ShowLoading("Saving product...");

            var url = (self.editMode) ? 'product/update' : 'product/save';
            
            var product = {
                Id : self.model.id,
                Name: self.model.name(),
                ProductType : self.model.productType()
            };

            _softwareUpdates.save(url, product, '#software-updates-container', function (success, resp) {
                HideLoadingTimer();
                if (success) {
                    if (resp.ErrorMessage.length === 0) {
                        self.reset();
                        _softwareUpdates.loadContent('deployment', '#software-updates-container');
                    } else {
                        self.bind();
                        self.model.errorMessage(resp.ErrorMessage);
                    }
                } else {    
                    console.log("error occured."); // TODO display error
                }
            });            
        } else {
            console.log("invalid");
        }
    };
};


_softwareUpdates.product = new Product();