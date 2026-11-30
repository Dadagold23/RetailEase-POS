using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class State
    {

        /// <summary>
        /// loads a dropdown list with all available states and selects the passed in value
        /// if the passed in value doesn't exist then it will be added to the dropdown
        /// </summary>
        public static void LoadWithStatesAndSelect(string companyId, System.Web.UI.WebControls.DropDownList dropDown, string selectedStateAbbreviation)
        {
            try
            {
                DataTable dt = GetAllStates(companyId);
                dropDown.Items.Clear();

                dropDown.AppendDataBoundItems = true;
                dropDown.DataTextField = "StateName";
                dropDown.DataValueField = "State";
                dropDown.DataSource = dt;
                dropDown.DataBind();

                if (!string.IsNullOrWhiteSpace(selectedStateAbbreviation))
                {
                    System.Web.UI.WebControls.ListItem foundState = dropDown.Items.FindByValue(selectedStateAbbreviation);
                    if (foundState == null)
                    {
                        //state not found! add it tothe drop down
                        foundState = new System.Web.UI.WebControls.ListItem(selectedStateAbbreviation, selectedStateAbbreviation);
                        dropDown.Items.Add(foundState);
                    }

                    foundState.Selected = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        /// <summary>
        /// returns a datatable of all available states.
        /// Columns returned: State, StateName
        /// </summary>
        public static DataTable GetAllStates(string companyId)
        {
            //FUTURE: could cache this as it never really changes... 
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetAllStates");
                return ds.Tables[0];
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return null;
        }
    }
}
