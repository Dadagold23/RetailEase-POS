
/// <reference path='app.js'/>

$(document).ready(function () {
    GetTenderPanelData();
    //leaving this here for the next enhancement that will allow saving data
    //$('#SaveBtn').click(function () {
    //    ShowLoading("Saving...")
    //    SavePanel('tenders');
    //    HideLoading();
    //    NavigateToMySystem();  
    //});

    $('#CancelBtn').click(function () {
        NavigateToMySystem();       
    })
});
NavigateToMySystem = function () {
    ShowLoading('Returning to MySystem');
    var location = parent.window.location.href;
    var cancelLocation = location.replace('Tenders.aspx', 'Default.aspx');
    parent.window.location.href = cancelLocation;
}

GetTenderPanelData = function () {
    var requesturl = '../SystemManagement/LocationService.asmx/getPanelValues';
    var requestData = {
        'customer': encodeURI(docCookies.getItem('mysystem_customerid')),
        'location': encodeURI(docCookies.getItem('mysystem_locationid')),
        'panel': encodeURI('tenders')
    };

    $.get(requesturl, requestData).done(function (data) {
        ViewModels['tenders'] = ko.validatedObservable(ko.mapping.fromJSON($(data).first().text()));
        BindViewModel('tenders');
    });
}