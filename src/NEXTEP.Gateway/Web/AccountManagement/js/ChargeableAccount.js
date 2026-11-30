$(document).ready(function () {
    ShowHideDefaultLimitControls();
});

var ShowHideDefaultLimitControls = function () {
    var noLimitAccount = $('.default-limit-label')[0].innerText === "No Limit";
    if (noLimitAccount) {
        $('.inclining-balance-override-default-limit-input').parent().css('display', 'none');
        $('.override-default-limit-label').css('display', 'inline-block');
    } else {
        $('.inclining-balance-override-default-limit-input').parent().css('display', 'inline-block');
        $('.override-default-limit-label').css('display', 'none');
    }
};