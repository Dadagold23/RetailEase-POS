using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class DatabaseMaintenance : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Changes the culture of RadCalendar to follow ISO standrad for dateTime
                System.Globalization.CultureInfo sd = new System.Globalization.CultureInfo(dpBaseDate.Calendar.CultureInfo.ToString());
                sd.DateTimeFormat.CalendarWeekRule = System.Globalization.CalendarWeekRule.FirstFourDayWeek;
                dpBaseDate.Calendar.CultureInfo = sd;
                dpBaseDate.SelectedDate = Common.API.DatabaseMaintenance.NearestQuarterEnd(DateTime.Now);
                txtCutoffDate.Text = dpBaseDate.SelectedDate.Value.AddMonths(-24).ToShortDateString();
            }
        }

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerMaintenance_DatabaseMaintenance; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            if (rights != Common.Enumerations.PermissionRights.Full)
            {
                btnRunMaintenance.Visible = false;
            }
        }

        #endregion

        protected void btnRunMaintenance_Click(object sender, EventArgs e)
        {
            maintFooter.Visible = false;

            //get list of SPs to run from DBMaintenancePlan table
            DataTable dtDatabaseMaintenanceExecutionPlan = Common.API.DatabaseMaintenance.GetDatabaseMaintenanceExecutionPlan();

            //get all location info for DB Maintenance
            List<LocationDBMaintenanceInfo> listLocationMaintenanceInfo = Common.API.DatabaseMaintenance.GetAllLocationsMaintenanceInfo();

            //List<LocationDBMaintenanceInfo> listLocationMaintenanceInfo = new List<LocationDBMaintenanceInfo>();
            //Common.API.Locations loc = new Common.API.Locations("JMM ZOU Test", "1F10C9DE-86EC-432D-B6F2-5C76C3428B57");
            //loc.CompanyId = "1F10C9DE-86EC-432D-B6F2-5C76C3428B57";
            //loc.LocationId = "8C368F13-E276-474A-8207-8F74187BF7CE";
            //LocationDBMaintenanceInfo ldbmi = new LocationDBMaintenanceInfo(loc);
            //listLocationMaintenanceInfo.Add(ldbmi);

            //Common.API.Locations loc = new Common.API.Locations("DEV-#120 Twelve Oaks Mall", "1F10C9DE-86EC-432D-B6F2-5C76C3428B57");
            //loc.CompanyId = "4199851F-11EB-4B3E-94F4-2A5F28AF5D72";
            //loc.LocationId = "93D7371A-AF9C-41D6-A82E-2C352000FFDF";
            //LocationDBMaintenanceInfo ldbmi = new LocationDBMaintenanceInfo(loc);
            //listLocationMaintenanceInfo.Add(ldbmi);

            //loc = new Common.API.Locations("DEV-#161 Toledo", "4199851F-11EB-4B3E-94F4-2A5F28AF5D72");
            //loc.CompanyId = "4199851F-11EB-4B3E-94F4-2A5F28AF5D72";
            //loc.LocationId = "E57D3805-DB58-46D4-8D40-4F8A69FD5E6B";
            //ldbmi = new LocationDBMaintenanceInfo(loc);
            //listLocationMaintenanceInfo.Add(ldbmi);

            //loc = new Common.API.Locations("DEV-#158 - Grand Junction", "4199851F-11EB-4B3E-94F4-2A5F28AF5D72");
            //loc.CompanyId = "4199851F-11EB-4B3E-94F4-2A5F28AF5D72";
            //loc.LocationId = "49401B52-8ECB-4B26-86D0-70DCB12841C4";
            //ldbmi = new LocationDBMaintenanceInfo(loc);
            //listLocationMaintenanceInfo.Add(ldbmi);

            //loc = new Common.API.Locations("DEV-#156 Points East", "4199851F-11EB-4B3E-94F4-2A5F28AF5D72");
            //loc.CompanyId = "4199851F-11EB-4B3E-94F4-2A5F28AF5D72";
            //loc.LocationId = "206674D9-8FFB-4AE4-B266-D026F7658FE6";
            //ldbmi = new LocationDBMaintenanceInfo(loc);
            //listLocationMaintenanceInfo.Add(ldbmi);

            //loc = new Common.API.Locations("DEV-#163 Montrose Centre", "4199851F-11EB-4B3E-94F4-2A5F28AF5D72");
            //loc.CompanyId = "4199851F-11EB-4B3E-94F4-2A5F28AF5D72";
            //loc.LocationId = "6512F8EE-392B-4031-BFA8-FFDAB12B833C";
            //ldbmi = new LocationDBMaintenanceInfo(loc);
            //listLocationMaintenanceInfo.Add(ldbmi);

            Dictionary<string, int> dctCustomRetentionPeriods = Common.API.DatabaseMaintenance.GetCustomRetentionPeriods();
            string spName = "";
            DateTime dtStartDate = dpBaseDate.SelectedDate.Value;
            DateTime dtCutOff = dtStartDate.AddMonths(-24);
            DataTable dtDatabaseType = null;

            imgProgress.Visible = true;
            foreach (LocationDBMaintenanceInfo locationMaintenanceInfo in listLocationMaintenanceInfo)
            {
                //Filter plans by location DBType
                dtDatabaseMaintenanceExecutionPlan.DefaultView.RowFilter = "[DatabaseType] = '" + locationMaintenanceInfo.LocationDBType + "'";
                dtDatabaseType = dtDatabaseMaintenanceExecutionPlan.DefaultView.ToTable();

                foreach (DataRow rowExecutionPlan in dtDatabaseType.Rows)
                {
                    spName = rowExecutionPlan["SPName"].ToString();
                    try
                    {
                        if (dctCustomRetentionPeriods.ContainsKey(locationMaintenanceInfo.LocationId)) //Custom Retention Period in months
                        {
                            dtCutOff = dtStartDate.AddMonths(dctCustomRetentionPeriods[locationMaintenanceInfo.LocationId] * -1);
                        }
                        else //default retention period: 2 years
                        {
                            dtCutOff = dtStartDate.AddMonths(-24);
                        }
                        int results = Common.API.DatabaseMaintenance.ExecutePlanSP(locationMaintenanceInfo, spName, dtCutOff, UserId, true);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }

                if (chkMyNextep.Checked)
                {
                    dtDatabaseMaintenanceExecutionPlan.DefaultView.RowFilter = "[DatabaseType] = 'MYNEXTEP'";
                    dtDatabaseType = dtDatabaseMaintenanceExecutionPlan.DefaultView.ToTable();

                    foreach (DataRow rowExecutionPlan in dtDatabaseType.Rows)
                    {
                        spName = rowExecutionPlan["SPName"].ToString();
                        Common.API.Locations maintenanceLocation = new Common.API.Locations(Guid.Empty.ToString());
                        //LocationDBMaintenanceInfo locationMaintenanceInfo = new LocationDBMaintenanceInfo(maintenanceLocation);
                        try
                        {
                            int results = Common.API.DatabaseMaintenance.ExecutePlanSP(locationMaintenanceInfo, spName, dtCutOff, UserId, false);
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                        }
                    }
                }
            }
            DBMaintenanceComplete.Visible = true;
        }

        protected void btnGenerateScript_Click(object sender, EventArgs e)
        {
            int fromLoc = -1;
            int whereLoc = -1;
            string inpath = @"C:\Project Info\7518 - Data Retention Policy\Templates\";
            string foutpath = @"C:\Project Info\7518 - Data Retention Policy\SPs\Foundation\";
            string moutpath = @"C:\Project Info\7518 - Data Retention Policy\SPs\MyNextep\";
            string outpath = string.Empty;
            string SQLHeader = string.Empty;
            string SQLTemplate = string.Empty;
            string SQLTenderTemplate = string.Empty;
            string SQLFooter = string.Empty;
            string SQLCountFooter = string.Empty;
            string tableName = string.Empty;
            string sectionName = string.Empty;
            string SQL = string.Empty;
            string tFooter = string.Empty;
            string pass = string.Empty;
            string outputfile = String.Empty;
            string mode = "DELETE";
            DataTable dtBatch = null;
            DataTable dtBatchSection = null;
            StringBuilder sbTemplate = null;
            StringBuilder sbTSQL = null;

            dtBatch = Common.API.DatabaseMaintenance.GetSQLBatch();
            SQLFooter = File.ReadAllText(inpath + "footer.sql");
            SQLCountFooter = File.ReadAllText(inpath + "Countfooter.sql");

            for (int y = 1; y < 3; y++)
            {
                if (y == 2)
                {
                    pass = "_Deli";
                }

                for (int x = 1; x < 4; x++)
                {
                    switch (x)
                    {
                        case 1:
                            mode = "DELETE";
                            break;
                        case 2:
                            mode = "SELECT";
                            break;
                        case 3:
                            mode = "COUNT";
                            break;
                    }

                    SQLTemplate = File.ReadAllText(inpath + string.Format("{0}.sql", mode));
                    SQLTenderTemplate = SQLTemplate.Replace("WHILE(@BatchNumber < (@Batches + 1))", "WHILE(@BatchNumber < (@TenderBatches + 1))");

                    for (int i = 1; i < 6; i++)
                    {
                        switch (i)
                        {
                            case 1:
                                sectionName = "Order";
                                break;
                            case 2:
                                sectionName = "Employee";
                                break;
                            case 3:
                                sectionName = "GuestAccount";
                                break;
                            case 4:
                                sectionName = "MenuAudit";
                                break;
                            default:
                                break;
                        }


                        if (mode.Equals("COUNT"))
                        {
                            SQLHeader = File.ReadAllText(inpath + string.Format("{0}_Header.sql", mode));
                        }
                        else if (mode.Equals("DELETE") && !sectionName.Equals("MenuAudit"))
                        {
                            SQLHeader = File.ReadAllText(inpath + string.Format("{0}_Header{1}.sql", sectionName, pass));
                        }
                        else
                        {
                            SQLHeader = File.ReadAllText(inpath + string.Format("{0}_Header.sql", sectionName));
                        }

                        sbTSQL = new StringBuilder();

                        sbTSQL.Append(SQLHeader);

                        if (pass.Equals("_Deli"))
                        {
                            dtBatch.DefaultView.RowFilter = string.Format("[Section] = '{0}' AND Deli = 1", sectionName);
                        }
                        else if(sectionName.Equals("Order")){
                            dtBatch.DefaultView.RowFilter = "[Section] = 'Order' OR [Section] ='OrderTender'";
                            dtBatch.DefaultView.Sort = "Section DESC";
                        }
                        else
                        {
                            dtBatch.DefaultView.RowFilter = string.Format("[Section] = '{0}'", sectionName);
                        }
                        
                        dtBatchSection = dtBatch.DefaultView.ToTable();
                        foreach (DataRow drBatch in dtBatchSection.Rows)
                        {
                            tableName = drBatch["TableName"].ToString();
                            SQL = drBatch["SQL"].ToString().Replace("\r", " ").Replace("\n", "");
                            switch (x)
                            {
                                case 1: //DELETE
                                    fromLoc = SQL.IndexOf("FROM");
                                    SQL = string.Format("DELETE {0}", SQL.Substring(fromLoc));
                                    break;
                                case 2: //SELECT
                                    SQL = SQL.Replace(" WHERE rowId BETWEEN ((@BatchNumber-1)*@DeleteBatchSize)+1 AND (@batchNumber*@DeleteBatchSize)", string.Empty);
                                    break;
                                case 3: //COUNT
                                    whereLoc = SQL.IndexOf("WHERE");
                                    SQL = SQL.Substring(0, whereLoc);
                                    break;
                            }
                            ;
                            if (drBatch["Section"].ToString().Equals("OrderTender"))
                            {
                                sbTemplate = new StringBuilder(SQLTemplate.Replace("WHILE (@BatchNumber < (@Batches + 1))", "WHILE(@BatchNumber < (@TenderBatches + 1))"));
                            }
                            else
                            {
                                sbTemplate = new StringBuilder(SQLTemplate);
                            }
                            sbTemplate.Replace("<TABLENAME>", tableName);
                            sbTemplate.Replace("<SQL>", SQL);

                            sbTSQL.Append(sbTemplate.ToString());
                        }
                        if (mode.Equals("COUNT"))
                        {
                            tFooter = SQLCountFooter;
                            sbTSQL.Append(tFooter);
                        }
                        else
                        {
                            tFooter = SQLFooter;
                            sbTSQL.Append(tFooter.Replace("<TABLENAME>", sectionName));
                        }
                        if (sectionName == "MenuAudit")
                        {
                            outpath = moutpath;
                        }
                        else
                        {
                            outpath = foutpath;
                        }

                        if (pass.Equals("_Deli"))
                        {
                            outputfile = String.Format("{0}{1}_{2}{3}.sql", outpath, mode, sectionName, pass);
                        }
                        else
                        {
                            outputfile = String.Format("{0}{1}_{2}.sql", outpath, mode, sectionName);
                        }
                        File.WriteAllText(outputfile, sbTSQL.ToString());
                    }
                }
            }
        }
        protected void dpBaseDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            txtCutoffDate.Text = dpBaseDate.SelectedDate.Value.AddMonths(-24).ToShortDateString();
        }
    }
}