 function Deployment() {
    var self = this;
    self.activeTab = "tabRelease";

    self.bind = function () {
        $('#exceptionRefresh').hide();
        $('#exceptionCount').hide();
        // set the selected product type
        $("#btnAddProduct").hide();

        // remove the event handler to prevent it from being creaed mulitple times 
        $('a[data-toggle="tab"]').off('shown.bs.tab');

        $('#' + self.activeTab).tab('show'); // do this before the event handler to prevent double loads of data

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            self.loadSelectedTab(e.target.id);
        });

        _softwareUpdates.deployment.loadSelectedProductId();
    };

    self.loadSelectedTab = function (tabId) {

        if (!tabId) {
            tabId = self.activeTab;
        }

        var uriAction = "";
        var productId = self.selectedProductId()
        switch(tabId) {
            case "tabRelease": {
                uriAction = "releases";
                break;
            }
            case "tabThreads": {
                uriAction = "updatethreads";
                break;
            }
            case "tabReportExclusions": {
                uriAction = "exclusions";
                break;
            }
            case "tabExceptions": {
                uriAction = "exceptions";
                break;
            }
            default: {
                console.log("tab not supported " + tabId);
                break;
            }
        }

        if (uriAction.length > 0) {
            self.activeTab = tabId;
            self.enableTabs(false);
            _softwareUpdates.loadContent('Deployment/' + uriAction + '/' + productId, '#deployment-container', undefined, function () {
                if (self.selectedProductId() !== "-1") {
                    self.enableTabs(true);
                }                
            });
        }
    };

    self.productSelected = function () {
        var productId = self.selectedProductId();
        self.setSelectedProductId(productId);
        self.loadSelectedTab(self.activeTab);
        self.getExceptionCount(productId);
        self.getExclusionCount(productId);

        if (productId === "-1") {
            $("#btnAddProduct").hide();
            self.enableTabs(false);
        } else {
            $("#btnAddProduct").show();
            self.enableTabs(true);
        }
    };

    self.enableTabs = function(enable) {
        if (enable) {
            $("#tabRelease").removeClass("disabled");
            $("#tabThreads").removeClass("disabled");
            $("#tabExceptions").removeClass("disabled");
        } else {
            $("#tabRelease").addClass("disabled");
            $("#tabThreads").addClass("disabled");
            $("#tabExceptions").addClass("disabled");
        }
    };

    self.getExceptionCount = function (productId) {
        $('#exceptionCount').hide();        
        if (productId !== "-1") {
            $('#exceptionRefresh').show();
            _softwareUpdates.get('Deployment/exceptioncount/' + productId, function (success, data) {
                $('#exceptionRefresh').hide();
                if (success) {
                    if (data.ExceptionCount > 0) {
                        $('#exceptionCount').empty();
                        $('#exceptionCount').append(data.ExceptionCount);
                        $('#exceptionCount').show();
                    }
                }
            });
        }
    };

    self.getExclusionCount = function (productId) {
        $('#exclusionCount').hide();
        if (productId !== "-1") {
            $('#exclusionRefresh').show();
            _softwareUpdates.get('Deployment/exclusioncount/' + productId, function (success, data) {
                $('#exclusionRefresh').hide();
                if (success) {
                    if (data.ExclusionCount > 0) {
                        $('#exclusionCount').empty();
                        $('#exclusionCount').append(data.ExclusionCount);
                        $('#exclusionCount').show();
                    }
                }
            });
        }
    };

    self.selectedProductId = function() {
        return $("#ddProducts").find(":selected").val();
    };

    self.loadSelectedProductId = function () {
        var productId = -1;
        try {
            if (localStorage.getItem("su-product-id") !== null) {
                productId = (Number(localStorage.getItem("su-product-id")));
            }

            if (productId !== -1) {
                $("#ddProducts").val(productId);
                self.enableTabs(false);
                self.productSelected();
            } else {
                self.enableTabs(false);
                self.loadSelectedTab("tabRelease");
            }
        } catch (e) {
            console.log(e.message);
        }
    };

    self.setSelectedProductId = function (productId) {
        localStorage.setItem("su-product-id", productId);
    };

    self.editProduct = function () {
        var uri = 'Product/Edit/' + self.selectedProductId();
        _softwareUpdates.loadContent(uri, '#software-updates-container');
    };

    self.addProduct = function() {
        _softwareUpdates.loadContent('Product/Create', '#software-updates-container');
    };
}
_softwareUpdates.deployment = new Deployment();