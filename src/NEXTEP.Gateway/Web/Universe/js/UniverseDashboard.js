
var filterAccordionOpen = true;

$(document).ready(function()
{
    _disabledCalled = true;  // keep top panel buttons from becoming disabled on partial postbacks; referenced in common.js
    _resizeGrid = $('#CompanyGridId').val();  // referenced in common.js for window resizing

    var scrollToPositionInput = $('#scrollPosition');
    if (scrollToPositionInput) {
        if (scrollToPositionInput.val() > 0) {
            $('#main').scrollTop(scrollToPositionInput.val());
        }
    }

    $(function() {
        $("#tabFilter").tabs({heightStyle:'auto'}).css({
            'overflow': 'visible'
        });
    });

    var activeParm = 0;
    filterAccordionOpenHidden = $('#filterAccordionOpen');
    if (filterAccordionOpenHidden) {
        if (filterAccordionOpenHidden.val() == 'false') {
            //$('#divFilter').accordion("option", "active", false);
            filterAccordionOpen = false;
            activeParm = 1;  // This will set "no" panel to active
        }
    }
    
    // Header accordion for Filter
    $(function() {
        $("#divFilter").accordion({
            collapsible: true,
            navigation: true,
            active: activeParm,
            heightStyle:"auto",
            beforeActivate: 
                function(event, ui) {
                    if (filterAccordionOpen) {
                        filterAccordionOpen = false;
                        $('#filterAccordionOpen').val('false');
                        masterResize();
                    }
                    else {
                        filterAccordionOpen = true;
                        $('#filterAccordionOpen').val('true');
                        masterResize();
                    }
                },
            activate: 
                function(event, ui) {
                    masterResize();
                },
            animate:50}
        ).css({
            overflow: "visible"
        });;
    });

    $(".jQueryDate").datepicker({
        dateFormat: "m/d/yy"
    });
    
    $(document).on ("blur", "#btnExport", btnExport_blur);
    $(document).on ("blur", "#divExportMenu", btnExport_blur);

    // Chosen select inputs
    $(".singleOperator").chosen({
        allow_single_deselect:false,
        disable_search:true,
        width: "51px"
    });

    $(".singleNoSearch").chosen({
        allow_single_deselect:true,
        disable_search:true,
        width:"100%",
        height:"25px",
        placeholder_text_single:" "
    });
   
    $(".singleWithSearch").chosen({
        allow_single_deselect:true,
        disable_search:false,
        search_contains:true,
        width:"100%",
        height:"25px",
        placeholder_text_single:" "
    });

    $("#CompanyIdentifier").chosen({
        allow_single_deselect:true,
        disable_search:false,
        search_contains:true,
        width:"100%",
        height:"25px",
        placeholder_text_single:" ",
        placeholder_text_multiple:"Select Customer",
        visible:true
    });

    $("#LocationNumber").chosen({
        allow_single_deselect:true,
        disable_search:false,
        search_contains:true,
        width:"100%",
        height:"25px",
        placeholder_text_single:" ",
        placeholder_text_multiple: "Select Revenue Center(s)",
        visible:true
    });

    $(".chosen-search").css('font-size','11px');
    $(".chosen-results").css('font-size','11px');
    $(".chosen-choices").css('font-size','11px');
    $(".chosen-default").css('font-size','11px');
    $(".chosen-single").css('font-size','11px');
    $(".chosen-drop").css('font-size','11px');
    $(".chosen-container").css('font-size','11px');
    $(".chosen-container-single").css('font-size','11px');
    $(".chosen-container-multi").css('font-size','11px');
    $(".chosen-container-active").css('font-size','11px');
    $(".chosen-container.chosen-with-drop").css('font-size','11px');
    $(".chosen-container-active.chosen-with-drop").css('font-size','11px');
    $(".chosen-single-with-deselect").css('font-size','11px');
    $(".search-choice").css('font-size','11px');
    $(".result-selected").css('font-size','11px');

    setTimeout(function() { masterResize(); }, 100);
    $("#divFilter").show();
    $("#divGrids").show();
    //setTimeout(function(){ $("#divGrids").show(); }, 50);
});

function updatePosition() {
    $('#scrollPosition').val($('#main').scrollTop().toString());
}

//  -   -   -   -   -   -   -   -   -   -   -   -   -   Client Event handlers   -   -   -   -   -   -   -   -   -   -   -   -   -

function btnExport_Click() {
    $("#divExportMenu").show();
    return false;
}

function btnExport_blur() {
    setTimeout(function(){ $("#divExportMenu").hide(); }, 250);
}

//  -   -   -   -   -   -   -   -   -   -   -   -   RadGrid Client Event handlers  -   -   -   -   -   -   -   -   -   -   -   -


function CompanyGrid_OnCommand(sender, args) {
    document.getElementById('btnShowAll').enabled = true;
    document.getElementById('btnSearch').enabled = true;
}

function RadGrid_OnCommand (sender, args) {
    $("#divFilter").accordion({ active: 2 });
}

function OnGridCreated (sender, args) {
    $("#divGrids").show();
}

function scrollItemToTop(itemID) {
    //window.scrollTo(0, $telerik.$($get(itemID)).offset().top);
    var topPosition = $(itemID).offset().top;
    if (topPosition) {
        window.scrollTo(0, topPosition);
    }
}
