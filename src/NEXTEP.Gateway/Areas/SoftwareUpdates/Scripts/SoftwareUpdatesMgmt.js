function SoftwareUpdates() {
    var self = this;
    
    self.baseUri = '../../SoftwareUpdates/';
    self.deployment = {};
    self.product = {};
    self.release = {};
    self.threadAssignment = {};
    self.updateThreads = {};

    self.loadContent = function (contentUri, target, errorHtml, callback) {

        var uri = self.baseUri + contentUri

        $(target).empty();
        $(target).html('<div class="su-loading"><center><img src="../../Images/Circle-loader.gif" /></center></div>');

        $.ajax({
            url: uri,
            type: 'GET',
            cache: false,
            success: function (data) {
                $(target).empty();
                $(target).html(data);
                if (callback) {
                    callback();
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                var error = (errorHtml) ? errorHtml : '<div class="panel panel-danger"><div class="panel-heading"><center>Sorry, unable to load content.</center></div></div>';
                $(target).empty();
                $(target).html(error);
                console.log(jqXHR, textStatus, errorThrown);
                if (callback) {
                    callback();
                }
            }
        });
    };

    self.get = function (uri, callback) {
        uri = self.baseUri + uri;
        $.ajax({
            url: uri,
            type: 'GET',
            cache: false,
            success: function (data) {
                if (callback) {
                    callback(true, data);
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                if (callback) {
                    callback(false);
                }
            }
        });
    };

    self.save = function (uri, data, target, callback) {

        uri = self.baseUri + uri;

        $.ajax({
            type: "POST",
            url: uri,
            data: JSON.stringify(data),
            dataType: 'json',
            contentType: 'application/json; charset=utf-8',
            success: function (resp) {
                if (callback) {
                    callback(true, resp);
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                console.log(jqXHR, textStatus, errorThrown);
                if (callback) {
                    callback(false);
                }
            }
        });
    };
}

var _softwareUpdates = new SoftwareUpdates();