var originalThemeCss = "";
var lastModifiedDateTime = "";
var activePanelSelector = "";

$(document).ready(function () {
    var expireDate = new Date('11/01/2018');
    var currentDate = Date();

    if ($("#iframeux").contents().find("head").length > 0)
        activePanelSelector = "#iframeux";
    if (new Date(currentDate).getTime() > expireDate.getTime()) {
        $('.newbadge').remove();
    }

    function peekPreviewer() {
        //$(".check").prop("checked", false);

        setTimeout(function () {
            $(".drawer-menu").css("opacity", "1.0").css("transition", "1.5");
        }, 1500);

    }

    $("#txtCustomWidth").on("change", function () {
        $("#resolutionSelect").val("-1");
        $('iframe#iframeux').css({
            'width': $(this).val() + "px"
        });

        $('iframe#iframeux').contents().find('#wrap').css({
            'width': $(this).val() + "px"
        });

        $('iframe#iframedmdux').css({
            'width': $(this).val() + "px"
        });

        $('iframe#iframedmdux').contents().find('#wrap').css({
            'width': $(this).val() + "px"
        });
    });

    $("#txtCustomHeight").on("change", function () {
        $("#resolutionSelect").val("-1");
        $('iframe#iframeux').css({
            'height': $(this).val() + "px"
        });

        $('iframe#iframeux').contents().find('#wrap').css({
            'height': $(this).val() + "px"
        });

        $('iframe#iframedmdux').css({
            'height': $(this).val() + "px"
        });

        $('iframe#iframedmdux').contents().find('#wrap').css({
            'height': $(this).val() + "px"
        });
    });

    $("#resolutionSelect").on("change", function () {
        $(".drawer-menu").css("opacity", ".3").css("transition", "1.5");
        var resolutionId = $(this).val();

        peekPreviewer();
        overridePreviewerResolution(parseInt(resolutionId), 'MobileApp');
    });
});

function ChangeResolution() {
    var resolutionPicked = document.getElementById("ddlResolutionMobileApp").value;
    overridePreviewerResolution(parseInt(resolutionPicked), 'MobileApp');
}

function ShowLoadingText() {
    ShowLoading("Loading Previewer...")
}

function ClosePreview() {

    alert("Notes have been submitted to NEXTEP. The preview window will now close.");

    this.close();
    var win = window.open('', 'menupreview', 'width=1px,height=1px,location=0,menubar=0,resizable=1,scrollbars=0,titlebar=0,toolbar=0', false);
}