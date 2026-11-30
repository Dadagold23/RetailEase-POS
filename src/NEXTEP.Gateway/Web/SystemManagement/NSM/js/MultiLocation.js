/// <reference path="Libs/cookies.js" />
/// <reference path="Libs/jquery-1.10.2.min.js" />
/// <reference path="Libs/jquery.validate.min.js" />
/// <reference path="../../../Scripts/knockout-3.1.0.js" />
/// <reference path="../../../Scripts/knockout.mapping-latest.debug.js" />
/// <reference path="Libs/sammy.js" />


var SettingsPanelValue;
var SettingsPanelType = "";
var SettingsPanelApplication = "";
var SettingsPanelArea = "";

var SystemSettingName = "";

var SettingsHtml = null;
var SettingControl = null;

var DBType = docCookies.getItem('DBType');

// Data for picking the System Settings area/panel to change a setting on
var ViewModelSelectArea;
if (DBType == 'Foundation') {
    ViewModelSelectArea = {
        SettingPanels: [
		    { disp: "", val: "" },
		    { disp: "Foundation > Logging", val: "Foundation.Server.logging" },
		    { disp: "Foundation > SMS", val: "Foundation.Server.sms" },
		    { disp: "Foundation > Import Settings", val: "Foundation.Server.importsettings" },
		    { disp: "Foundation > Internet Proxy", val: "Foundation.Server.internetproxy" },
		    { disp: "Foundation > Price Formula", val: "Foundation.Server.priceformula" },
		    { disp: "Foundation > Software Updates", val: "Foundation.Server.softwareupdates" },
		    { disp: "Foundation > Revenue Center > Hours of Operation", val: "Foundation.Location.hoursofoperation" },
		    { disp: "Foundation > Revenue Center > DMD Redundancy", val: "Foundation.Location.dmdredundancy" },
		    { disp: "Foundation > Revenue Center > General", val: "Foundation.Location.general" },
		    { disp: "Foundation > Revenue Center > Language", val: "Foundation.Location.language" },
		    { disp: "Foundation > Revenue Center > Online Ordering", val: "Foundation.Location.onlineordering" },
		    { disp: "Foundation > Revenue Center > Order Governor", val: "Foundation.Location.ordergovernor" },
		    { disp: "Foundation > Revenue Center > Order Management", val: "Foundation.Location.osm" },
		    { disp: "Foundation > Revenue Center > Receipt", val: "Foundation.Location.receipt" },
		    { disp: "Foundation > Revenue Center > Sales Tax", val: "Foundation.Location.salestax" },
		    { disp: "Foundation > Revenue Center > Store Info", val: "Foundation.Location.storeinfo" },
		    { disp: "Foundation > Revenue Center > Tenders", val: "Foundation.Location.tenders" },
		    { disp: "Foundation > Revenue Center > User Interface", val: "Foundation.Location.userinterface" },
		    { disp: "Foundation > Revenue Center > POS Buttons", val: "Foundation.Location.posbuttons" }
        ]
    };
}

if (DBType == 'Deli') {
    ViewModelSelectArea = {
        SettingPanels: [
		    { disp: "", val: "" },
		    { disp: "Deli > Communication", val: "Deli.Server.communication" },
		    { disp: "Deli > SMS", val: "Deli.Server.sms" },
		    { disp: "Deli > Import Settings", val: "Deli.Server.importsettings" },
		    { disp: "Deli > Software Updates", val: "Deli.Server.softwareupdates" },
		    { disp: "Deli > Location > General", val: "Deli.Location.general" },
		    { disp: "Deli > Location > Online Ordering", val: "Deli.Location.onlineordering" },
		    { disp: "Deli > Location > Receipt", val: "Deli.Location.receipt" },
		    { disp: "Deli > Location > Store Info", val: "Deli.Location.storeinfo" },
		    { disp: "Deli > Location > User Interface", val: "Deli.Location.userinterface" }
        ]
    };
}

// Data for picking the specific System Setting to edit - this gets populated after the System Settings area/panel is selected
// This data comes from JQuery processing of Server.html or Location.html based on the selected area/panel
var ViewModelSelectSetting = null;
ClearSettingNames();

function ClearSettingNames() {
    ViewModelSelectSetting = {
        SystemSettings: [
            { disp: "", val: "" },
        ]
    };
}


// Called when user selects a System Settings Area/Panel to filter the list of Settings
function SettingsPanelSelected(selector) {

    if (document.getElementById(document.getElementById('locationsdivname').value).style.display == "none") {
        document.getElementById('editdiv').style.display = "none";
        document.getElementById('editlabeldiv').style.display = "none";
        document.getElementById('editsubmitdiv').style.display = "none";
        document.getElementById('settinglabeldiv').style.display = "none";
        document.getElementById('settingselectdiv').style.display = "none";

        if (selector.value != "") {
            $("div[id=settinghtml").html("");
            GetSettingNames(selector.value);
            document.getElementById('settinglabeldiv').style.display = "inline";
            document.getElementById('settingselectdiv').style.display = "inline";
        }
    }
}


function GetSettingNames(settingsArea) {

    var settingsAreas = settingsArea.split(".");   // The passed in settingsArea will be in the format "settingsName.applicationId.panelId" ex: "Foundation.Server.logging" and "Foundation.Location.hoursofoperation"
    SettingsPanelType = settingsAreas[0];
    SettingsPanelApplication = settingsAreas[1];
    SettingsPanelArea = settingsAreas[2];

    ApplicationController = SettingsPanelApplication + 'Service.asmx';  // For media lookups, if they can be done dynamically

    //var settingsPath = "config settings[name=Foundation] application[id=Server] panel[id=sms] setting[allowmultilocation=true]";
    var settingsPath = "config settings[name=" + SettingsPanelType + "] application[id=" + SettingsPanelApplication + "] panel[id=" + SettingsPanelArea + "] setting[allowmultilocation=true]";

    // Get source files needed - application-settings.xml will be used to get the settingid values that are in Location.html or Server.html, where the setting display names will be extracted from
    // These are loaded synchronously because they are needed immediately to populate the next step of the UI
    var appXml = GetSourceFile("./NSM/xml/application-settings.xml", "xml");
    
    if (settingsAreas[1] == "Location") {
        SettingsHtml = GetSourceFile("./NSM/Location.html", "html");
    }
    else {
        SettingsHtml = GetSourceFile("./NSM/Server.html", "html");
    }
    
    // Get all the setting id values from application-settings.xml for the selected System Settings area/panel that have allowmultilocation="true"
    var settingIds = $(settingsPath, appXml);
    
    // Populate the setting selection dropdown with the names and settingid values of the eligible (allowmultilocation="true") settings from that area/panel
    ClearSettingNames();
    settingIds.each(function (index) {
        var htmlPath = 'div[class="control-group"] label[for="' + $(this).attr('id') + '"]';
        var settingLabel = $(htmlPath, SettingsHtml).text();

        if (!settingLabel) {
            htmlPath = 'div[class="control-group card FoundationOnly"] label[for="' + $(this).attr('id') + '"]';
            settingLabel = $(htmlPath, SettingsHtml).text();
        }

        if (!settingLabel) {
            htmlPath = 'div[class="control-group card"] label[for="' + $(this).attr('id') + '"]';
            settingLabel = $(htmlPath, SettingsHtml).text();
        }

        if (settingLabel) {
            if (settingLabel.slice(-1) == ":") {
                settingLabel = settingLabel.substr(0, settingLabel.length - 1);
            }
            if (settingLabel.slice(-2) == ": ") {
                settingLabel = settingLabel.substr(0, settingLabel.length - 2);
            }

            // See if there is legend text - if so prepend it to make the complete label
            var firstChild = $(htmlPath, SettingsHtml).parent().parent()[0].firstElementChild;
            if (firstChild) {
                var childJ = $(firstChild);
                if (childJ.is('legend')) {
                    var childInner = firstChild.innerHTML;

                    // Chop childInner starting with any special character
                    var specialRegex = /[$-/:-?{-~!"^_`\[\]]/;
                    var specialsArray = specialRegex.exec(childInner);
                    if (specialsArray) {
                        childInner = childInner.substr(0, specialsArray.index);
                    }
                    if (childInner != 'General') {
                        settingLabel = childInner + ' > ' + settingLabel;
                    }
                }
                else {  // If the legend isn't found at this level, look one level higher (like in Foundation > Location > General > Temperature Monitor)
                    firstChild = $(htmlPath, SettingsHtml).parent().parent().parent()[0].firstElementChild;
                    if (firstChild) {
                        childJ = $(firstChild);
                        if (childJ.is('legend')) {
                            childInner = firstChild.innerHTML;

                            // Chop childInner starting with any special character
                            var specialRegex = /[$-/:-?{-~!"^_`\[\]]/;
                            var specialsArray = specialRegex.exec(childInner);
                            if (specialsArray) {
                                childInner = childInner.substr(0, specialsArray.index);
                            }
                            if (childInner != 'General') {
                                settingLabel = childInner + ' > ' + settingLabel;
                            }
                        }
                    }
                }
            }
            ViewModelSelectSetting.SystemSettings.push({ disp: settingLabel, val: $(this).attr('id') });
        }

        htmlPath = 'div[class="control-group ' + SettingsPanelType + 'Only"] label[for="' + $(this).attr('id') + '"]';
        settingLabel = $(htmlPath, SettingsHtml).text();

        if (settingLabel) {
            if (settingLabel.slice(-1) == ":") {
                settingLabel = settingLabel.substr(0, settingLabel.length - 1);
            }
            if (settingLabel.slice(-2) == ": ") {
                settingLabel = settingLabel.substr(0, settingLabel.length - 2);
            }
            
            // See if there is legend text - if so prepend it to make the complete label
            var firstChild = $(htmlPath, SettingsHtml).parent().parent()[0].firstElementChild;
            if (firstChild) {
                var childJ = $(firstChild);
                var childInner = firstChild.innerHTML;

                // Chop childInner starting with any special character
                var specialRegex = /[$-/:-?{-~!"^_`\[\]]/;
                var specialsArray = specialRegex.exec(childInner);
                if (specialsArray) {
                    childInner = childInner.substr(0, specialsArray.index);
                }

                if (childJ.is('legend') && childInner != 'General') {
                    settingLabel = childInner + ' > ' + settingLabel;
                }
            }
            ViewModelSelectSetting.SystemSettings.push({ disp: settingLabel, val: $(this).attr('id') });
        }
    });
    
    bindElement = document.getElementById('SettingSelect');
    ko.cleanNode(bindElement);
    ko.applyBindings(ViewModelSelectSetting, bindElement);
    sortSelect(bindElement);
}



// Get Server.html or Location.html, depending on the beginning of the jpath that's going to be used for the document elements
function GetSourceFile(filePath, fileType) {

    var result = null;
    $.ajax({
        url: filePath,
        type: 'get',
        dataType: fileType,
        async: false,
        cache: false,
        success: function (data) {
            result = data;
        }
    });

    return result;
}


// Called when user selects a specific System Setting to change - now grab the appropriate HTML from Server.html or Location.html to allow the edit
// setting.value will have the settingid of the setting. This will be in a <div id="" > value in the appropriate html file, which will already be loaded into the var SettingsHtml
function SettingSelected(setting) {
    if (setting.value != "") {

        // First look for an element inside a FoundationOnly or DeliOnly div (the two controls sometimes have the same ID in the HTML, just in different divs)
        var settingPath = 'div[class="control-group ' + SettingsPanelType + 'Only"] #' + setting.value;
        var settingHtml = $(settingPath, SettingsHtml);  // Get the input/edit element from Server.html or Location.html for this settingid

        // If no FoundationOnly or DeliOnly, look for a single
        if (settingHtml && settingHtml.length == 0) {
            settingPath = '#' + setting.value;
            settingHtml = $(settingPath, SettingsHtml);
        }

        if (settingHtml) {
            var tooltipHtml = settingHtml.nextAll('i').eq(0);
            if (tooltipHtml.length == 0) {
                tooltipHtml = settingHtml.parent().nextAll('i').eq(0);  // Account for setting inputs that are in their own little div
            }

            settingHtml.attr("name", "SettingValue");
            settingHtml.attr("id", "SettingValue");

            var controlType = settingHtml.attr("type");
            if (controlType) {
                controlType = controlType.toLowerCase();
            }
            else {
                if (settingHtml.is("textarea")) {
                    controlType = "textarea";
                }
                else {
                    controlType = "";
                }
            }
            $("#settinghtmlhidden").html('<INPUT type="hidden" id="ControlType" name="ControlType" value="' + controlType + '">');  // Pass the control type to the server

            if (controlType == "checkbox" || controlType == "number" || controlType == "text" || controlType == "textarea") {
                settingHtml.removeAttr("data-bind");
            }
            
            var classes = $(settingHtml).parent().closest('div').attr('class');   // get the class of the parent div, mostly applies to checkboxes
            
            $("div[id=settinghtml").html(settingHtml);
            if (tooltipHtml) {
                $("div[id=tooltiphtml").html(tooltipHtml);
            }

            var settingElement = document.getElementById('settinghtml');  // This is where the extracted html will be dynamically inserted into this document
            if (settingElement) {
                if (classes) {
                    // MP-TODO: This is working fine (applying the CSS class just like it is in the original Server.html / Location.html) except the event to toggle checkboxes isn't happening, so leaving this out for now
                    //$("#settinghtml").toggleClass(classes);
                }
                ko.cleanNode(settingElement);  // Need to unbind first in case this is a second time or + selection
                
                // Put the Submit button in the right spot
                SettingControl = document.getElementById('SettingValue');
                SettingControl.value = "";
                document.getElementById('editdiv').style.display = "inline";
                document.getElementById('editlabeldiv').style.display = "inline";

                var editsubmitdiv = document.getElementById('editsubmitdiv');
                var submitButton = document.getElementById(document.getElementById('btnSubmitSettingname').value);
                var rectSC = SettingControl.getBoundingClientRect();

                editsubmitdiv.style.left = rectSC.left + "px";
                editsubmitdiv.style.top = rectSC.top + rectSC.height + 9 + "px";
                submitButton.style.top = editsubmitdiv.style.top;
                editsubmitdiv.style.display = "inline";
                SettingControl.focus();
                
                // This is just to bind the list if it's a dropdown; also the data-bind attribute is removed for other types
                if ($('#SettingValue').attr("data-bind")) {
                    if (SettingsPanelApplication == "Server") {
                        ko.applyBindings(ViewModelOptionsServer, settingElement);
                    }
                    else {
                        ko.applyBindings(ViewModelOptionsLocation, settingElement);
                    }
                }

                // This has to happen last - this just sets the checked state to be text of "true", not actually checking the box
                if (controlType == "checkbox") {
                    $("#SettingValue").val("true");
                }
            }
        }
    }
}


// Called for each Location row after the grids are populated, from the two functions below
function ReplaceDataValueWithDisplayValue(settingCell) {
    var settingValue = $(settingCell).html();
    var inputType = SettingControl.tagName.toLowerCase();
    
    if (inputType == "select") {
        var displayValue = "";
        for (i = 0; i < SettingControl.options.length; i++) {
            if (SettingControl.options[i].value == settingValue) {
                displayValue = SettingControl.options[i].text;
            }
        }
        if (displayValue) {
            $(settingCell).html(displayValue);
        }
    }
}

    
// Gets called after the selection Locations grid is populated - it's also called when Select All is checked/unchecked
function LocationsGridCreated(sender, eventArgs) {

    document.getElementById('settinglabeldiv').style.display = "inline";
    document.getElementById('settingselectdiv').style.display = "inline";
    document.getElementById('editdiv').style.display = "inline";
    document.getElementById('editlabeldiv').style.display = "inline";
    document.getElementById('editsubmitdiv').style.display = "none";

    // Substitute displayed data values with the display value if it's a dropdown type
    $(".SettingValueClass").each(function () {
        ReplaceDataValueWithDisplayValue(this)
    });

}


// Gets called after the results Locations grid is populated
function LocationsUpdatedGridCreated(sender, eventArgs) {

    // Substitute displayed data values with the display value if it's a dropdown type
    $(".SettingValueClass").each(function () {
        ReplaceDataValueWithDisplayValue(this)
    });

}


function btnSubmitSetting_Click() {
    
    SetHiddenValue();

    document.getElementById(document.getElementById('locationsdivname').value).style.display = "none";

    var sps = document.getElementById("SettingsPanelSelect");
    var ss = document.getElementById("SettingSelect")
    sps.disabled = true;
    ss.disabled = true;
    sps.style.backgroundColor = "#dddddd";
    ss.style.backgroundColor = "#dddddd";
}


function SetHiddenValue() {
    var settingValue = $("#SettingValue");
    var settingValueHidden = $("#SettingValueHidden");
    
    // Putting the value into a hidden input to account for checkboxes and input type number which aren't getting back to server side Request.Form (HTML5 controls)
    if (settingValue.attr("type") == "checkbox") {
        if (settingValue.is(':checked')) {
            settingValueHidden.val("true");
        }
        else {
            settingValueHidden.val("false");
        }
    }
    else {
        settingValueHidden.val($("#SettingValue").val());
    }
 }


function CheckAll(id) {
    var masterTable = $find(document.getElementById('rgLocationsname').value).get_masterTableView();
    var row = masterTable.get_dataItems();
    if (id.checked == true) {
        for (var i = 0; i < row.length; i++) {
            masterTable.get_dataItems()[i].findElement("chkSelect").checked = true; // for checking the checkboxes
        }
    }
    else {
        for (var i = 0; i < row.length; i++) {
            masterTable.get_dataItems()[i].findElement("chkSelect").checked = false; // for unchecking the checkboxes
        }
    }
}

function unCheckHeader(id) {
    var masterTable = $find(document.getElementById('rgLocationsname').value).get_masterTableView();
    var row = masterTable.get_dataItems();
    if (id.checked == false) {
        var nameName = document.getElementById("chkAllnameName");
        var name = document.getElementById(nameName.value);
        var checkBox = document.getElementById(name.value);
        checkBox.checked = false;
    }
}

function sortSelect(selElem) {
    var tmpAry = new Array();
    for (var i = 0; i < selElem.options.length; i++) {
        tmpAry[i] = new Array();
        tmpAry[i][0] = selElem.options[i].text;
        tmpAry[i][1] = selElem.options[i].value;
    }
    tmpAry.sort();
    while (selElem.options.length > 0) {
        selElem.options[0] = null;
    }
    for (var i = 0; i < tmpAry.length; i++) {
        var op = new Option(tmpAry[i][0], tmpAry[i][1]);
        selElem.options[i] = op;
    }
    return;
}

function pageLoad()
{
    HideLoadingTimer();

    var perm = docCookies.getItem('isSysMg');
    var formControlsElem = document.getElementById('buttonsDiv');
    if (perm === 'true' && formControlsElem) {
        formControlsElem.removeAttribute('style');
    }
}

ko.applyBindings(ViewModelSelectArea, document.getElementById('settingspaneldiv'));
