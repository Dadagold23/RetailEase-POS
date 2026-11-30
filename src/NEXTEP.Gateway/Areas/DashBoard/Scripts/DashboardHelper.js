function createUUID() {
    // http://stackoverflow.com/questions/105034/create-guid-uuid-in-javascript
    // http://www.ietf.org/rfc/rfc4122.txt
    var s = [];
    var hexDigits = "0123456789abcdef";
    for (var i = 0; i < 36; i++) {
        s[i] = hexDigits.substr(Math.floor(Math.random() * 0x10), 1);
    }
    s[14] = "4";  // bits 12-15 of the time_hi_and_version field to 0010
    s[19] = hexDigits.substr((s[19] & 0x3) | 0x8, 1);  // bits 6-7 of the clock_seq_hi_and_reserved to 01
    s[8] = s[13] = s[18] = s[23] = "-";

    var uuid = s.join("");
    return uuid;
}

// Utility methods.
function isString(val) {
    return typeof val === 'string';
}
function isNumber(val) {
    return typeof val === 'number';
}
function isObject(val) {
    return typeof val === 'object';
}

// In case we need HTML cleanup.
function tidy(html) {
    // Adding the HTML to a div and getting it back out is a common way to cleanup HTML.
    var d = document.createElement('div');
    d.innerHTML = html;
    return d.innerHTML;
}

// Represents a single dashboard panel.
function DashboardPanel() {
    var self = this;

    self._panelId = createUUID(); // default the panel id to a guid
    self._panelType = "";
    self._name = "";
    self._title = "";
    self._locationId = "";
    self._locationName = "";
    self._row = 0;
    self._position = 0;
    self._contentURL = "";
    self._contentHTML = "";

    var baseUrl = "../../Dashboard/DashBoard/";
    var fullUrl = baseUrl + "TransactionCountPanel";


    // Panel id
    self.getPanelId = function () {
        return self._panelId;
    };
    self.setPanelId = function (panelId) {
        if (panelId) {
            self._panelId = panelId;
        }
    };

    self.getPanelDomId = function() {
        return "id" + self._panelId;
    };

    // Panel type
    self.getPanelType = function () {
        return self._panelType;
    };
    self.setPanelType = function (type) {
        if (type) {
            self._panelType = type;
        }
    };

    // Panel name
    self.getPanelName = function () {
        return self._panelName;
    };
    self.setPanelName = function (name) {
        self._panelName = name;
    };

    // Panel title
    self.getPanelTitle = function () {
        return self._panelTitle;
    };
    self.setPanelTitle = function (title) {
        self._panelTitle = title;
    };

    // Location guid
    self.getLocationId = function () {
        return self._locationId;
    }
    self.setLocationId = function (locationId) {
        if (!isString(locationId)) {
            throw "Invalid location id given " + locationName;
        }
        self._locationId = locationId;
    };

    // Location friendly name
    self.getLocationName = function () {
        return self._locationName;
    };
    self.setLocationName = function (locationName) {
        if (!isString(locationName)) {
            throw "Invalid location name given" + locationName;
        }
    };

    // Row
    self.getRow = function () {
        return self._row;
    };
    self.setRow = function (row) {
        if (!isNumber(row)) {
            throw "Invalid row given" + row;
        }
        self._row = row;
    };

    // Position
    self.getPosition = function () {
        return self._position;
    };
    self.setPosition = function (position) {
        if (!isNumber(position)) {
            throw "Invalid position given" + position;
        }
        self._position = position;
    };

    // Content URL
    self.getContentURL = function () {
        return fullUrl;// self._contentURL;
    };
    self.setContentURL = function (contentURL) {
        if (!isString(contentURL)) {
            throw "Argument exception contentURL";
        }
        self._contentURL = contentURL; // todo: format URL?
    };

    self.getContentHTML = function () {
        return self._contentHTML;
    };
    self.setContentHTML = function (contentHTML) {
        if (!isString(contentHTML)) {
            throw "Argument exception contentURL";
        }
        self._contentHTML = tidy(contentHTML);
    };

}

// Represents all the panels on the dashboard.
function Dashboard() {
    var self = this;

    self.panels = [];

    // Add a single panel to the dashboard.
    self.addPanel = function (panel) {
        if (!isObject(panel)) {
            throw "ArgumentException panel";
        }
        self.panels.push(panel);
    };

    // Remove a single panel from the dashboard.
    self.removePanel = function (panelId) {
        if (!isNumber(panelId)) {
            throw "ArgumentException panelId";
        }
        var panel;
        for (var index = 0; index < self.panels.length; index++) {
            panel = self.panels[index];
            if (panel.id === panelId) {
                self.panels.splice(index, 1);
                return;
            }
        }
    };

    self.clearPanels = function () {
        self.panels.splice(0, self.panels.length);
    };
}

// Return HTML snippets for the dashboad. Similar to returning views.
function DashboardUI(parentElementId, dashboard) {
    var self = this;
    self.debugEnabled = true;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug("DashboardUI", arguments);
        }
    };

    // For example, the id of a div to add the content to.
    if (!parentElementId) {
        throw "Argument exception parentElementId";
    }
    self.parentElementId = parentElementId;

    // The dashboard object itself.
    if (!dashboard) {
        throw "Dashboard UI depends on a dashboard to be passed in.";
    }

    self.dashboard = dashboard;

    // Get the HTML for a single panel.
    self._getPanelHTML = function (panel, panelId) {

        // Load up just enough of a panel shell so that it can be filled in through an AJAX call from Lobipanel.
        var result = '<div class="panel panel-info" data-panelid="' + panelId + '" id="id' + panelId + '" data-nexteptype="' + panel.getPanelType() + '" data-nexteptitle="' + panel.getPanelTitle() + '">';
        result += '<div class="panel-heading"><div class="panel-title"><h4>' + panel.getPanelTitle() + '</h4></div></div>';
        result += '<div class="panel-body pre-scrollable">';
        result += "";
        result += '</div>';
        result += '</div>';
        return result;
    };

    // Get the HTML for new panels.
    self.getContentHTML = function () {
        var result = '';
        var panel;
        var panels = self.dashboard.panels;
        var panelId = '';
        for (var index = 0; index < panels.length; index++) {
            panel = panels[index];
            panelId = panel.getPanelId();
            //panelId = "id" + panelId; // a guid could start with a number.. so prepend some text to make it a valid id
            result += self._getPanelHTML(panel, panelId);
        }
        return result;
    };

    // Append the HTML to the parent element id.
    self.appendHTML = function () {
        self.debug("Redrawing");
        var element = $("#" + parentElementId);
        if (!element.length > 0) {
            throw "Argument exception. Could not find element " + parentElementId;
        }
        var html = self.getContentHTML();
        self.debug(html);
        element.append(html);
    };

}

// Used to create dashboard panels or dashboard panel data.
function PanelFactory() {
    var self = this;

    // Helper method to create a DashboardPanel object
    self.createPanel = function (panelDto) {
        if (!isObject(panelDto)) {
            throw "ArgumentException panelDto";
        }

        var result = new DashboardPanel();
        result.setPanelId(panelDto.panelId);
        result.setPanelType(panelDto.panelType);
        result.setPanelName(panelDto.name);
        result.setPanelTitle(panelDto.title);
        result.setLocationId(panelDto.locationId);
        result.setLocationName(panelDto.locationName);
        result.setRow(panelDto.row);
        result.setPosition(panelDto.position);
        result.setContentURL(panelDto.contentURL);
        result.setContentHTML(panelDto.contentHTML);

        return result;
    };

    // Helper method to create dashboard panel data object.
    self.createPanelData = function (panelId, panelType, name, title, locationId, locationName, row, position, contentHTML) {
        var result = {
            "panelId": panelId,
            "panelType": panelType,
            "name": name,
            "title": title,
            "locationId": locationId,
            "locationName": locationName,
            "row": row,
            "position": position,
            "contentURL": "",
            "contentHTML": contentHTML
        };
        return result;
    };
}

// Utility to help adding panels to the dashboard.
function DashboardHelper(dashboard, dashboardUI, panelFactory) {
    var self = this;
    self.dashboard = dashboard;
    self.dashboardUI = dashboardUI;
    self.panelFactory = panelFactory;

    self.debugEnabled = true;
    self.debug = function () {
        if (self.debugEnabled) {
            console.debug("DashboardHelper", arguments);
        }
    };

    // Adds a list of panels to the UI.
    self.addPanels = function (panelsToAdd) {
        self.debug("addPanels", panelsToAdd);
        var panelsAdded = [];
        var panelFactory = new PanelFactory();
        self.dashboard.clearPanels();

        // Add the new panels
        for (var index = 0; index < panelsToAdd.length; index++) {
            var panel = panelsToAdd[index];
            var panelId = createUUID();
            var panelName = panel.checkedvalue; // the name and the type are allowed to be the same, e.g. PerformancePanelKiosk
            var panelType = panel.checkedvalue;
            var panelLabel = panel.labelvalue;  // the label value is a more friendly name, e.g. Performance Panel
            var locationId = ""; // This will use the selected location id when the panel is created
            var locationName = "";
            var panelData = self.panelFactory.createPanelData(panelId, panelType, panelType, panelLabel, locationId, locationName, 0, 0, "");
            var createdPanel = panelFactory.createPanel(panelData);
            self.dashboard.addPanel(createdPanel);
        }

        // Return an array of all the panels.
        return self.dashboard.panels;

    };

    // Called to refresh the DOM to match panels that were recently added.
    self.updateHTML = function () {
        // Append them to the first column.
        self.dashboardUI.appendHTML();
    };

}
