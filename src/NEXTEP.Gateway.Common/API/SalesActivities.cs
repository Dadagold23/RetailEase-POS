using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class SalesActivities : IDisposable
    {
        private bool disposed = false;

        public SalesActivities()
        {

        }

        public DataSet GetSalesActivities(string userName, DateTime monday, DateTime friday)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();

            ds.EnforceConstraints = false;

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;
                prm[1] = new SqlParameter("@StartDateTime", SqlDbType.DateTime);
                prm[1].Value = monday;
                prm[2] = new SqlParameter("@StopDateTime", SqlDbType.DateTime);
                prm[2].Value = friday;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetSalesActivity", prm);
                ds.EnforceConstraints = false;

                return ds;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private DataSet GetUsers()
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();

            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetSalesUsers", null);

                return ds;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void CreateDataSet(DataSet ds)
        {
            ds.Tables.Add(new DataTable("SalesActivities"));

            DataColumn dt = new DataColumn();
            dt.ColumnMapping = MappingType.Attribute;
            dt.ColumnName = "Header";
            dt.DefaultValue = "false";
            ds.Tables[0].Columns.Add(dt);

            dt = new DataColumn();
            dt.ColumnMapping = MappingType.Attribute;
            dt.ColumnName = "Category";
            ds.Tables[0].Columns.Add(dt);
            
            dt = new DataColumn();
            dt.ColumnMapping = MappingType.Attribute;
            dt.ColumnName = "Description";
            ds.Tables[0].Columns.Add(dt);
        }

        public void CreateUserColumn(DataSet ds, string name)
        {
            DataColumn dt = new DataColumn();
            dt.ColumnMapping = MappingType.Attribute;
            dt.ColumnName = name;
            dt.DefaultValue = "0";
            ds.Tables[0].Columns.Add(dt);
        }

        public DataSet GetAllSalesActivities(DateTime start, DateTime stop)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            DataSet dsUsers = GetUsers();

            try
            {
                // This will creat the main columns
                CreateDataSet(ds);

                foreach (DataRow dr in dsUsers.Tables[0].Rows)
                {
                    CreateUserColumn(ds, dr["FullName"].ToString());
                }

                CreateUserColumn(ds, "Total");

                int columnCount = 3;

                foreach (DataRow dr in dsUsers.Tables[0].Rows)
                {
                    SqlParameter[] prm = new SqlParameter[3];
                    prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                    prm[0].Value = dr["Name"].ToString();
                    prm[1] = new SqlParameter("@StartDateTime", SqlDbType.DateTime);
                    prm[1].Value = start;
                    prm[2] = new SqlParameter("@StopDateTime", SqlDbType.DateTime);
                    prm[2].Value = stop;

                    DataSet dsCurrentUser;
                    dsCurrentUser = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetAllSalesActivity", prm);

                    // If the dataset has now rows then we need to create them.
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        foreach (DataRow drEntry in dsCurrentUser.Tables[0].Rows)
                        {
                            DataRow drNewRow = ds.Tables[0].NewRow();

                            drNewRow["Header"] = drEntry["Seq"].ToString().PadLeft(3,'0');
                            drNewRow["Category"] = drEntry["Category"].ToString();
                            drNewRow["Description"] = drEntry["Description"].ToString();
                            drNewRow["Total"] = drEntry["GrandTotal"].ToString();

                            drNewRow[ds.Tables[0].Columns[3].ColumnName] = drEntry["Total"].ToString();

                            ds.Tables[0].Rows.InsertAt(drNewRow, ds.Tables[0].Rows.Count); 

                        }
                    }
                    else
                    {
                        int rowCount = 0;

                        foreach (DataRow drEntry in dsCurrentUser.Tables[0].Rows)
                        {
                            DataRow drNewRow = ds.Tables[0].Rows[rowCount];

                            drNewRow["Header"] = drEntry["Seq"].ToString().PadLeft(3, '0');
                            drNewRow[ds.Tables[0].Columns[columnCount].ColumnName] = drEntry["Total"].ToString();

                            rowCount++;
                        }

                    }

                    columnCount++;
                }

                return ds;

            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public void Dispose()
        {
            // dispose of the managed and unmanaged resources
            Dispose(true);

            // tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }
    }
}
