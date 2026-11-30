function DashboardService(baseUrl, controllerAction) {
    var self = this;
    self.url = baseUrl + controllerAction;


    self.savePanelPositions = function (data) {

        console.log("DashboardService.Saving panel positions");
        $.ajax({
            type: "POST",
            url: self.url,
            data: JSON.stringify(data),
            contentType: "application/json",
            dataType: "json", // datatype of the response
            async: false,
            success: function () { console.log('Success', arguments); },
            error: function () { console.error('Error', arguments); }
        });
    };

    self.saveAutoRefresh = function ( data )
    {
        console.log( "DashboardService.Saving refresh state" );
        $.ajax( {
            type: "POST",
            url: self.url,
            data: JSON.stringify( data ),
            contentType: "application/json",
            dataType: "json", // datatype of the response
            success: function () { console.log( 'Success', arguments ); },
            error: function () { console.error( 'Error', arguments ); }
        } );
    }
}