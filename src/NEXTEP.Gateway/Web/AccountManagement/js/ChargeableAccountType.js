$(document).ready(function () {
    ShowHideDefaultLimitControls();

});
var ShowHideDefaultLimitControls = function (noDefaultLimit) {
    var noDefaultLimit = $('.no-default-limit-chkbx')[0].firstChild.checked;
    var defaultLimitInput = $('.default-limit-input').parent();
    var defaultLimitLabel = $('.no-default-limit-label');
    if (noDefaultLimit) {
        defaultLimitLabel.css("display", "inline-block");
        $('.default-limit-input')[0].value = '100';
        defaultLimitInput.css("display", "none");
    } else {
        defaultLimitLabel.css("display", "none");
        defaultLimitInput.css("display", "inline-block");
    }
};