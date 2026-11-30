
//  -   -   -   -   -   -   -   -   -   -   -   -   -   Data load/cache & Doc load   -   -   -   -   -   -   -   -   -   -   -   -   -

// This code supports client side data binding to the radgrid using JSON web services. This works fine but is not complete
//   * data binding needs to be done separately for each sub-grid
//   * filtering of data and rebinding of those data sets would need to be performed on the client side

/*
var UniverseDashboardData = {

    GetJsonData: function (dataUrl, dataParameter, successFunction) {
        $.ajax({
            url: dataUrl,
            type: "POST",
            contentType: "application/json",
            async: false,
            dataType: "json",
            data: dataParameter,
            //beforeSend: function (request)
            //{
                //request.setRequestHeader("Content-Type", "application/json; charset=utf-8");
                //request.setRequestHeader("Content-Length", 0);
            //},
            success: successFunction,
            error: function(request, status, error) {
                alert(request);
                alert(status);
                alert(error);
            }
        }); 
    },  // GetJsonData

    GetUniverseData: function () {

    //    // Get Company level data from web service and parse to JSON
    //    UniverseDashboardData.GetJsonData("./Service/DataProvider.asmx/GetCompanyData", "{companyId : ''}", 
    //        function(serverData) {
    //            UniverseDashboardData.CompanyData = JSON.parse(serverData.d);

    //            // Now bind immediately to the outer/master grid
    //            UniverseDashboardData.CompanyGrid = $find(document.getElementById('CompanyGridId').value);
    //            if (UniverseDashboardData.CompanyGrid) {
    //                UniverseDashboardData.CompanyMasterTableView = UniverseDashboardData.CompanyGrid.get_masterTableView();
    //                if (UniverseDashboardData.CompanyMasterTableView) {
    //                    UniverseDashboardData.CompanyMasterTableView.set_dataSource(UniverseDashboardData.CompanyData);
    //                    UniverseDashboardData.CompanyMasterTableView.dataBind();
    //                }
    //            }
    //        }
    //    );

    //    // Now get JSON Location & Device data; this is just saved for later
    //    UniverseDashboardData.GetJsonData("./Service/DataProvider.asmx/GetLocationData", "{companyId : '', locationId : ''}", 
    //        function(serverData) {
    //            UniverseDashboardData.LocationData = JSON.parse(serverData.d);
    //        }
    //    );

    //    UniverseDashboardData.GetJsonData("./Service/DataProvider.asmx/GetDeviceData", "{locationId : '', deviceId : ''}", 
    //        function(serverData) {
    //            UniverseDashboardData.DeviceData = JSON.parse(serverData.d);
    //        }
    //    );
    },  // GetUniverseData

    Databind: function () {
        alert('Databind');

        UniverseDashboardData.CompanyGrid = $find(document.getElementById('CompanyGridId').value);
        if (UniverseDashboardData.CompanyGrid) {
            UniverseDashboardData.CompanyMasterTableView = UniverseDashboardData.CompanyGrid.get_masterTableView();
            if (UniverseDashboardData.CompanyMasterTableView) {
                UniverseDashboardData.CompanyMasterTableView.dataBind();
                UniverseDashboardData.CompanyMasterTableView.rebind();
            }
        }

    }  // Databind

};  // UniverseDashboardData
*/

//  -   -   -   -   -   -   -   -   -   -   -   -   RadGrid Client Event handlers  -   -   -   -   -   -   -   -   -   -   -   -

/*function CompanyGrid_OnHierarchyExpanding(sender, args) {

    //find the parent item that is expanding
    var itemId = args.get_id();
    args.get_tableView().get_dataItems();
    var parentItem = $find(itemId);

    //find the detail table that needs to be bound
    var detailTable = parentItem.get_nestedViews()[0];


    var view = sender.get_masterTableView();
    if (view) {
        //view.set_dataSource(UniverseDashboardData.CompanyData);
        //view.dataBind();
        nestedView = GetNestedTableView(view, "LocationGrid");
        if (nestedView) {
            nestedView.dataBind();
        }
    }
}
*/

//  -   -   -   -   -   -   -   -   -   -   -   -   -   RadGrid bind/filter/sort/helper methods   -   -   -   -   -   -   -   -   -   -   -   -   -
/*
function AddFilterExpression(grid, columnUniqueName, dataField, filterFunction, filterValue) {
    //var filterExpression = new Telerik.Web.UI.GridFilterExpression();
    //var column = grid.get_masterTableView().getColumnByUniqueName(columnUniqueName);

    //column.set_filterFunction("Contains");
    //filterExpression.set_fieldName(dataField);
    //filterExpression.set_fieldValue(filterValue);
    //filterExpression.set_filterFunction(filterFunction);
    //filterExpression.set_columnUniqueName(columnUniqueName);

    //grid.get_masterTableView()._updateFilterControlValue(filterValue, columnUniqueName, filterFunction);
    //grid.get_masterTableView()._filterExpressions.add(filterExpression);
}


function AddSortExpression(grid, fieldName, sortOrder) {
    //var sortExpression = new Telerik.Web.UI.GridSortExpression();

    //sortExpression.set_fieldName(fieldName);
    //sortExpression.set_sortOrder(sortOrder);

    //grid.get_masterTableView()._sortExpressions.add(sortExpression);
    //grid.get_masterTableView()._showSortIconForField(fieldName, sortOrder);
}


// Example function from telerik - probably discard when done
function traverseChildTables(gridTableView) {
    //var dataItems = gridTableView.get_dataItems();
    //for (var i = 0; i < dataItems.length; i++) {
    //    if (dataItems[i].get_nestedViews().length > 0) {
    //        var nestedView = dataItems[i].get_nestedViews()[0];
    //        //here you can access the nested table's data items using nestedView.get_dataItems()
    //        alert(nestedView.get_name());
    //        traverseChildTables(nestedView);
    //    }

    //}
}

// Get a specific nested view RadGrid from the passed in MasterTableView
function GetNestedTableView(gridTableView, nestedName) {
    var dataItems = gridTableView.get_dataItems();
    for (var i = 0; i < dataItems.length; i++) {
        if (dataItems[i].get_nestedViews().length > 0) {
            var nestedView = dataItems[i].get_nestedViews()[0];
            //here you can access the nested table's data items using nestedView.get_dataItems()
            if (nestedView.get_name() == nestedName) {
                return nestedView;
            }
        }
    }
}
*/
