function DiscountModal(discountList, saveCallback) {
    var self = this;
    self._saveCallback = saveCallback;
    self._$selectElement = null;
    self._$buttonElement = null; // the butotn that launched the modal
    self._discountList = discountList;

    self._debugEnabled = true;
    self._debug = function () {
        if (self._debugEnabled) {
            console.debug(arguments);
        }
    };

    self.bind = function (modalId, actionId, closeId, selectId) {
        var $modal = self._getRequiredElement(modalId);
        var $action = self._getRequiredElement(actionId);
        var $close = self._getRequiredElement(closeId);
        self._$selectElement = self._getRequiredElement(selectId);

        $modal.on('show.bs.modal', function (e) {
            self._onShow(e, this);
        });
        $modal.on('hidden.bs.modal', function (e) {
            self._onHide(e, this);
        });
        $action.on('click', function (e) {
            self._onAction(e, this);
            $close.click();
        });
    };

    self.populateDropdown = function (options) {
        for (var index = 0; index < options.length; index++) {
            var option = options[index];
            var key = option.key;
            var val = option.val;
            // .text is used to encode any HTML characters before showing them... 
            // the key is a GUID and shouldn't have any special characters.
            $('<option value="' + key + '"></option>').text(val).appendTo(self._$selectElement);
        }
    };

    self._getRequiredElement = function (elementId) {
        if (!elementId) {
            throw "Missing required parameter elementId";
        }
        var $element = $("#" + elementId);
        if (!$element.length > 0) {
            throw "Missing element with id " + elementId;
        }
        return $element;
    };

    self._onShow = function (e, modal) {
        self._debug("onShow");
        var $button = self._findButton(e);
        var $modal = self._findModal(modal);
        self._$buttonElement = $button;

        self._debug("onShow Event", e);
        self._debug("onShow Modal", $modal);
        self._debug("onShow Button", $button);
    };

    self._onHide = function (e, modal) {
        self._debug("onHide");
        var $modal = self._findModal(modal);

        self._debug("onHide Event", e);
        self._debug("onHide Modal", modal);
    };

    self._findModal = function (modal) {
        var $result;
        if (modal) {
            $result = $(modal);
        } else {
            throw "Error getting modal";
        }
        return $result;
    };


    self._findButton = function (e) {
        var $result;
        if (e && e.hasOwnProperty("relatedTarget")) {
            $result = $(e.relatedTarget);
        } else {
            throw "Error getting button";
        }
        return $result;
    };

    self._onAction = function (e, modal) {
        self._debug("onAction");
        var $button = self._findButton(e);
        var $modal = self._findModal(modal);

        self._debug("onAction", e);
        self._debug("onAction", modal);

        var childXml = '<DISCOUNT id="' + self._$selectElement.val() + '">' + self._$selectElement.find('option:selected').text() + '</DISCOUNT>';

        self._saveCallback(self._$buttonElement, childXml);
    };
}