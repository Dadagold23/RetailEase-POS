using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;
using System.Data;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance.Sales
{
    public partial class SalesDashboard : BasePage
    {

        public override bool ShowLocationChange => false;
        public override bool ShowCompanyChange => false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Year = DateTime.Now.Year;
                DateRange = Common.API.UserSalesQuota.DateRangeType.Year;
                Common.API.Users.SetLastModule(User.Identity.Name, "SalesDashboard");
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {

            string rangePercent = (PercentOfRange * 100).ToString("##0.0");
            switch (DateRange)
            {
                case Common.API.UserSalesQuota.DateRangeType.Year:
                    lblStatus.Text = Year.ToString() + " - Year";
                    break;
                case Common.API.UserSalesQuota.DateRangeType.Quarter:
                    lblStatus.Text = $"{Year} - Q{DateValue}";

                    break;
                case Common.API.UserSalesQuota.DateRangeType.Month:
                    lblStatus.Text = $"{Year} - {GetMonth()}";
                    break;
            }

            if (PercentOfRange > 0)
            {
                lblStatus.Text = lblStatus.Text + " (" + rangePercent + "%)";
            }
            else
            {
                lblStatus.Text = lblStatus.Text + " (0.0%)";
            }
        }

        private string GetMonth()
        {
            switch (DateValue)
            {
                case 1:
                    return "January";
                case 2:
                    return "February";
                case 3:
                    return "March";
                case 4:
                    return "April";
                case 5:
                    return "May";
                case 6:
                    return "June";
                case 7:
                    return "July";
                case 8:
                    return "August";
                case 9:
                    return "September";
                case 10:
                    return "October";
                case 11:
                    return "November";
                case 12:
                    return "December";
            }

            return "";
        }

        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.CustomerMaintenance_LocationSales;
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }

        private decimal PercentOfRange
        {
            get
            {
                decimal val;
                if (ViewState["PercentOfRange"] != null && decimal.TryParse(ViewState["PercentOfRange"].ToString(), out val))
                {
                    return val;
                }

                return 0.0m;
            }
            set
            {
                ViewState["PercentOfRange"] = value;
            }
        }

        private decimal TotalQuota
        {
            get
            {
                decimal val;
                if (ViewState["TotalQuota"] != null && decimal.TryParse(ViewState["TotalQuota"].ToString(), out val))
                {
                    return val;
                }

                return 0.0m;
            }
            set
            {
                ViewState["TotalQuota"] = value;
            }
        }

        private decimal TotalSales
        {
            get
            {
                decimal val;
                if (ViewState["TotalSales"] != null && decimal.TryParse(ViewState["TotalSales"].ToString(), out val))
                {
                    return val;
                }

                return 0.0m;
            }
            set
            {
                ViewState["TotalSales"] = value;
            }
        }
        private int Year
        {
            get
            {
                int val;
                if (ViewState["Year"] != null && int.TryParse(ViewState["Year"].ToString(), out val))
                {
                    return val;
                }

                return DateTime.Now.Year;
            }
            set
            {
                ViewState["Year"] = value;
            }
        }

        private Common.API.UserSalesQuota.DateRangeType DateRange
        {
            get
            {
                int val;
                if (ViewState["DateRange"] != null && int.TryParse(ViewState["DateRange"].ToString(), out val))
                {
                    return (Common.API.UserSalesQuota.DateRangeType)val;
                }

                return Common.API.UserSalesQuota.DateRangeType.Year;
            }
            set
            {
                ViewState["DateRange"] = (int)value;
            }
        }
        private int DateValue
        {
            get
            {
                int val;
                if (ViewState["DateValue"] != null && int.TryParse(ViewState["DateValue"].ToString(), out val))
                {
                    return val;
                }

                if (DateRange == Common.API.UserSalesQuota.DateRangeType.Year)
                {
                    return DateTime.Now.Year;
                }
                else if (DateRange == Common.API.UserSalesQuota.DateRangeType.Quarter)
                {
                    return DateTime.Now.Month / 3 + (DateTime.Now.Month % 3 == 0 ? 0 : 1);
                }
                else if (DateRange == Common.API.UserSalesQuota.DateRangeType.Month)
                {
                    return DateTime.Now.Month;
                }

                return 1;
            }
            set
            {
                ViewState["DateValue"] = value;
            }
        }


        protected void grdSales_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            System.Data.DataTable dt = Common.API.UserSalesQuota.GetQuotaDashboardData(this.DateRange, DateValue, Year);
            TotalQuota = 0m;
            TotalSales = 0m;
            foreach (System.Data.DataRow dr in dt.Rows)
            {
                TotalQuota += Convert.ToDecimal(dr["Quota"]);
                TotalSales += Convert.ToDecimal(dr["Actual"]);
                PercentOfRange = Convert.ToDecimal(dr["PercentOfRange"]);
            }

            grdSales.DataSource = dt;
        }

        protected void lnkYear_Click(object sender, EventArgs e)
        {
            DateRange = Common.API.UserSalesQuota.DateRangeType.Year;
            DateValue = DateTime.Now.Year;
            RebindGrids();

        }

        protected void lnkQuarter_Click(object sender, EventArgs e)
        {
            DateRange = Common.API.UserSalesQuota.DateRangeType.Quarter;
            DateValue = DateTime.Now.Month / 3 + (DateTime.Now.Month % 3 == 0 ? 0 : 1);
            RebindGrids();
        }

        private void RebindGrids()
        {
            grdSales.Rebind();
            rgVerts.Rebind();
        }

        protected void lnkMonth_Click(object sender, EventArgs e)
        {
            DateRange = Common.API.UserSalesQuota.DateRangeType.Month;
            DateValue = DateTime.Now.Month;
            RebindGrids();
        }

        protected void lnkNext_Click(object sender, ImageClickEventArgs e)
        {
            DateValue++;

            switch (DateRange)
            {
                case Common.API.UserSalesQuota.DateRangeType.Year:
                    Year++;
                    break;
                case Common.API.UserSalesQuota.DateRangeType.Quarter:
                    if (DateValue > 4)
                    {
                        DateValue = 1;
                        Year++;
                    }
                    break;
                case Common.API.UserSalesQuota.DateRangeType.Month:
                    if (DateValue > 12)
                    {
                        DateValue = 1;
                        Year++;
                    }
                    break;
            }
            RebindGrids();
        }

        protected void lnkBack_Click(object sender, ImageClickEventArgs e)
        {
            DateValue--;

            switch (DateRange)
            {
                case Common.API.UserSalesQuota.DateRangeType.Year:
                    Year--;
                    break;
                case Common.API.UserSalesQuota.DateRangeType.Quarter:
                    if (DateValue < 1)
                    {
                        DateValue = 4;
                        Year--;
                    }
                    break;
                case Common.API.UserSalesQuota.DateRangeType.Month:
                    if (DateValue < 1)
                    {
                        DateValue = 12;
                        Year--;
                    }
                    break;
            }
            RebindGrids();
        }

        public string GetLabelColor(decimal percentComplete, decimal percentOfRange)
        {
            PercentOfRange = percentOfRange;
            if (percentComplete >= 90.0m)
            {
                return "sales_ontrack";
            }
            else if (percentComplete >= 50.0m)
            {
                return "sales_warning";
            }
            else if (percentComplete < 0.0m) //future date, not formatting
            {
                return "";
            }

            return "sales_behind";
        }


        public string GetFooterColor()
        {
            decimal percent = GetFooterPercent();
            decimal percentTotal = PercentOfRange <= 0m ? 0m : percent / PercentOfRange;

            if (percentTotal >= .9m)
            {
                return "sales_ontrack";
            }
            else if (percentTotal >= .5m)
            {
                return "sales_warning";
            }
            else if (PercentOfRange < 0.0m) //future date, not formatting
            {
                return "";
            }

            return "sales_behind";
        }

        public decimal GetFooterPercent()
        {
            if (TotalQuota <= 0)
            {
                return 0m;
            }
            else
            {
                return (TotalSales / TotalQuota);
            }
        }


        private class RepSales
        {
            public RepSales()
            {
                CurrentSales = null;
                LastSales = null;
            }
            //string 
            public decimal? CurrentSales;
            public decimal? LastSales;
        }

        protected void rgVerts_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            try
            {
                System.Data.DataTable dt = Common.API.UserSalesQuota.GetVerticalDashboardData(this.DateRange, DateValue, Year);

                if (dt.Rows.Count > 0)
                {
                    DataRow firstRow = dt.Rows[0];
                    string firstVert = firstRow["VerticalMarket"].ToString();

                    //first get all unique sales people... these are the new columns
                    Dictionary<string, RepSales> salesPeople = new Dictionary<string, RepSales>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        string vert = dr["VerticalMarket"].ToString();
                        if (vert == firstVert)
                        {
                            salesPeople.Add(dr["SalesRep"].ToString(), new RepSales());
                        }
                        else
                        {
                            break;
                        }
                    }

                    System.Data.DataTable resultsTable = new DataTable();
                    resultsTable.Columns.Add("Vertical", typeof(string));
                    resultsTable.Columns.Add("Total", typeof(string));
                    resultsTable.Columns.Add("Annualized", typeof(string));
                    resultsTable.Columns.Add("PercentChange", typeof(string));
                    bool added = false;
                    if (rgVerts.MasterTableView.Columns.Count <= 3)
                    {
                        added = true;
                    }

                    foreach (string sales in salesPeople.Keys)
                    {
                        resultsTable.Columns.Add(sales.Replace(" ", string.Empty), typeof(decimal));

                        if (added)
                        {
                            Telerik.Web.UI.GridBoundColumn col = new Telerik.Web.UI.GridBoundColumn();
                            rgVerts.MasterTableView.Columns.Add(col);
                            col.DataField = sales.Replace(" ", string.Empty);
                            col.DataFormatString = "${0:#,###,###}";
                            col.FooterAggregateFormatString = "${0:#,###,###}";
                            col.ItemStyle.Width = Unit.Pixel(100);
                            col.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                            col.DataType = typeof(decimal);
                            col.Aggregate = Telerik.Web.UI.GridAggregateFunction.Sum;
                            col.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                            col.HeaderStyle.HorizontalAlign = HorizontalAlign.Right;
                            col.HeaderText = sales;
                        }
                    }

                    if (added)
                    {
                        Telerik.Web.UI.GridBoundColumn col = new Telerik.Web.UI.GridBoundColumn();
                        rgVerts.MasterTableView.Columns.Add(col);
                        col.DataField = "Total";
                        col.ItemStyle.Width = Unit.Pixel(100);
                        col.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        col.DataType = typeof(string);
                        col.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                        col.HeaderStyle.HorizontalAlign = HorizontalAlign.Right;
                        col.HeaderText = "Total";

                        col = new Telerik.Web.UI.GridBoundColumn();
                        rgVerts.MasterTableView.Columns.Add(col);
                        col.DataField = "Annualized";
                        col.ItemStyle.Width = Unit.Pixel(100);
                        col.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        col.DataType = typeof(string);
                        col.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                        col.HeaderStyle.HorizontalAlign = HorizontalAlign.Right;
                        col.HeaderText = "Annualized";

                        Telerik.Web.UI.GridBoundColumn col2 = new Telerik.Web.UI.GridBoundColumn();
                        rgVerts.MasterTableView.Columns.Add(col2);
                        col2.DataField = "PercentChange";
                        col2.DataType = typeof(string);
                        col2.ItemStyle.Width = Unit.Pixel(80);
                        col2.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                        col2.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                        col2.HeaderStyle.HorizontalAlign = HorizontalAlign.Right;
                        col2.HeaderText = "% Change";
                    }

                    //now load up the data
                    decimal? totalForVert = 0m;
                    decimal? priorTotalForVert = 0m;
                    string lastvert = firstVert;
                    DataRow newRow = null;
                    decimal grandTotal = 0m;

                    foreach (DataRow dr in dt.Rows)
                    {
                        string vert = dr["VerticalMarket"].ToString();
                        string rep = dr["SalesRep"].ToString();
                        if (vert != lastvert)
                        {
                            //add new row for last one
                            newRow = resultsTable.NewRow();
                            newRow["Vertical"] = lastvert;
                            newRow["Total"] = "$" + totalForVert.Value.ToString("###,###,##0");

                            newRow["Total"] = "$" + totalForVert.Value.ToString("###,###,##0");

                            if (PercentOfRange > 0)
                            {
                                newRow["Annualized"] = "$" + (totalForVert.Value / PercentOfRange).ToString("###,###,##0");
                            }
                            else
                            {
                                newRow["Annualized"] = "$" + totalForVert.Value.ToString("###,###,##0");
                            }

                            SetPercent(newRow, totalForVert, priorTotalForVert);

                            foreach (string sales in salesPeople.Keys)
                            {
                                if (salesPeople[sales].CurrentSales == null)
                                {
                                    newRow[sales.Replace(" ", string.Empty)] = DBNull.Value;
                                }
                                else
                                {
                                    newRow[sales.Replace(" ", string.Empty)] = salesPeople[sales].CurrentSales;
                                }
                            }
                            resultsTable.Rows.Add(newRow);

                            lastvert = vert;
                            priorTotalForVert = 0;
                            totalForVert = 0;
                        }

                        if (dr["CurrentSales"] != DBNull.Value)
                        {
                            salesPeople[rep].CurrentSales = Convert.ToDecimal(dr["CurrentSales"]);
                            totalForVert += salesPeople[rep].CurrentSales.Value;
                            grandTotal += salesPeople[rep].CurrentSales.Value;
                        }
                        else
                        {
                            salesPeople[rep].CurrentSales = null;
                        }
                        if (dr["LastSales"] != DBNull.Value)
                        {
                            salesPeople[rep].LastSales = Convert.ToDecimal(dr["LastSales"]);
                            priorTotalForVert += salesPeople[rep].LastSales.Value;
                        }
                        else
                        {
                            salesPeople[rep].LastSales = null;
                        }


                    }

                    //add last row 
                    newRow = resultsTable.NewRow();
                    newRow["Vertical"] = lastvert;
                    newRow["Total"] = "$" + totalForVert.Value.ToString("###,###,###");

                    if (PercentOfRange > 0)
                    {
                        newRow["Annualized"] = "$" + (totalForVert.Value / PercentOfRange).ToString("###,###,##0");
                    }
                    else
                    {
                        newRow["Annualized"] = "$" + totalForVert.Value.ToString("###,###,##0");
                    }

                    SetPercent(newRow, totalForVert, priorTotalForVert);

                    foreach (string sales in salesPeople.Keys)
                    {
                        if (salesPeople[sales].CurrentSales == null)
                        {
                            newRow[sales.Replace(" ", string.Empty)] = DBNull.Value;
                        }
                        else
                        {
                            newRow[sales.Replace(" ", string.Empty)] = salesPeople[sales].CurrentSales;
                        }
                    }
                    resultsTable.Rows.Add(newRow);
                    rgVerts.MasterTableView.Columns[rgVerts.MasterTableView.Columns.Count - 3].FooterText = "$" + grandTotal.ToString("###,###,###");
                    if (PercentOfRange > 0)
                    {
                        rgVerts.MasterTableView.Columns[rgVerts.MasterTableView.Columns.Count - 2].FooterText = "$" + (grandTotal / PercentOfRange).ToString("###,###,###");
                    }
                    else
                    {
                        rgVerts.MasterTableView.Columns[rgVerts.MasterTableView.Columns.Count - 2].FooterText = "$" + grandTotal.ToString("###,###,###");
                    }
                    rgVerts.DataSource = resultsTable;
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }


        private void SetPercent(DataRow newRow, decimal? totalForVert, decimal? priorTotalForVert)
        {
            decimal percentChange;
            bool noPrior = false;
            if (totalForVert != 0 && priorTotalForVert != 0)
            {
                decimal diff = totalForVert.Value - priorTotalForVert.Value;
                percentChange = diff / priorTotalForVert.Value;
            }
            else if (priorTotalForVert > 0 && totalForVert == 0)
            {
                percentChange = -1.0m;
            }
            else if (totalForVert > 0 && priorTotalForVert == 0)
            {
                noPrior = true;
                percentChange = -1.0m;
            }
            else
            {
                percentChange = 0;
            }
            if (noPrior)
            {
                newRow["PercentChange"] = "";
            }
            else
            {
                newRow["PercentChange"] = (percentChange * 100.0m).ToString("0.0") + "%";
            }
        }

        protected void grdSales_DetailTableDataBind(object sender, Telerik.Web.UI.GridDetailTableDataBindEventArgs e)
        {
            GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
            Guid? userId = new Guid(dataItem.GetDataKeyValue("UserId").ToString());
            e.DetailTableView.DataSource = Common.API.UserSalesQuota.GetQuotaDashboardDataDetails(this.DateRange, DateValue, Year, userId, null);
        }

        protected void rgVerts_DetailTableDataBind(object sender, GridDetailTableDataBindEventArgs e)
        {
            GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
            string vertical = dataItem.GetDataKeyValue("Vertical").ToString();
            e.DetailTableView.DataSource = Common.API.UserSalesQuota.GetQuotaDashboardDataDetails(this.DateRange, DateValue, Year, null, vertical);
        }
    }
}