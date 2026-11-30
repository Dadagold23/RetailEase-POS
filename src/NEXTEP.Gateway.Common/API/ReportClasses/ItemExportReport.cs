using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.ReportClasses
{
    class ItemExportReport : ReportClass
    {
        /* Menu Item Export process
            mynextep.Reports table points to NEXTEP.Gateway.Common.API.ReportClasses.ItemExportReport
            ItemExportReport.Init creates an OrderProcess.OrderProcess class
            OrderProcess.OrderProcess constructor calls database proc OrderProcess_GetOrderProcess and gets location rows from OrderProcess table
        */
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            //pull items from the db and use the order process objects to figure out what is there...
            string companyIdentifier = prms[1];
            string locationIdentifier = prms[0];

            Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
            Locations loc = Locations.GetLocation(comp.CompanyId, locationIdentifier);

            string locationMenuId = MenuManagement.FindActiveLocationMenuId(loc.Company, loc.LocationId);
            Logger.Publish(Log.LogLevel.Informational, "ItemExportReport.Init: Starting Item Export; CompanyId='" + companyIdentifier + "'; LocationId='" + locationIdentifier + "'");
            OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(loc.Company, new Guid(loc.LocationId), locationMenuId, false, true, new Guid(comp.CompanyId));

            DataTable dt = op.GetItemsDataTable(true, null, null);
            DataSet ds = new DataSet();
            ds.Tables.Add(dt);

            ReportResults rs = new ReportResults();
            rs.DataSetName = "OtherReports_ItemsExport";
            rs.DataResults = ds;

            //execute stored procedure
            return rs;
        }
    }
}
