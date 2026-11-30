using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{

    

    /// <summary>
    /// class to manage access to the loationaction table in the mynextep database
    /// </summary>
    public class LocationAction
    {
        public Guid LocationActionId { get; set; }
        public string Description { get; set; }
        public  Guid LocationId { get; set; }
        public System.Xml.XmlElement StateXml { get; set; }
        public string ExecutedUserName { get; set; }
        public DateTime? ExecutionTime { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public NEXTEP.Common.Enumerations.ActionType ActionType { get; set; }

        public LocationAction(Guid locationActionId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@locationActionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationActionId;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationAction_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];


                LocationActionId = locationActionId;
                
                if (dr["Description"] != DBNull.Value && dr["Description"] != null)
                {
                    Description = dr["Description"].ToString();
                }
                else
                {
                    Description = String.Empty;
                }
                LocationId = new Guid(dr["LocationId"].ToString());

                StateXml = null;
                if (dr["State"] != DBNull.Value && dr["State"] != null)
                {
                    string stateString = dr["State"].ToString();
                    if (!string.IsNullOrWhiteSpace(stateString))
                    {
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(stateString);
                        StateXml = doc.DocumentElement;
                    }
                }

                ExecutedUserName = null;
                if (dr["UserName"] != DBNull.Value && dr["UserName"] != null)
                {
                    ExecutedUserName = dr["UserName"].ToString();
                }

                ExecutionTime = null;
                if (dr["ExecutionTime"] != DBNull.Value && dr["ExecutionTime"] != null)
                {
                    ExecutionTime = Convert.ToDateTime(dr["ExecutionTime"]);
                }

                ExpirationDate = DateTime.MaxValue;
                if (dr["ExpirationDate"] != DBNull.Value && dr["ExpirationDate"] != null)
                {
                    ExpirationDate = Convert.ToDateTime(dr["ExpirationDate"]);
                }

                ActionType = (NEXTEP.Common.Enumerations.ActionType)Convert.ToInt32(dr["ActionType"]);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns true if the action completes successfully
        /// </summary>
        /// <returns></returns>
        public bool CompleteAction()
        {
            if (ExecutionTime != null)
            {
                return false;//already been run, bail
            }

            if (DateTime.Now > ExpirationDate)
            {
                return false; //expired!
            }

            //action has not bee run yet...build the execution message to send to the TM and update the db once sent
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
            writer.WriteStartElement("EXECUTEACTION");
            writer.WriteAttributeString("action", ((int)this.ActionType).ToString());
            if (StateXml != null)
            {
                writer.WriteRaw(StateXml.OuterXml);
            }
            writer.WriteEndElement();
            writer.Close();

            Locations loc = Locations.GetLocation(this.LocationId.ToString());

            Common.Utilities.LicensingUtility.SendCommand(loc.CompanyIdentifier, loc.LocationIdentifier, sb.ToString());

            //update the record in the db
            this.CloseAction();

            return true;
        }

        private void CloseAction()
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@locationActionId", SqlDbType.UniqueIdentifier);
                prm[0].Value = LocationActionId;
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Users.GetCurrentLoggedInUserId();

                Utilities.SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationAction_Update", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public string GetCompleteMessage()
        {
            //LocationAction_ActionComplete_EnablePaymentMethod
            try
            {
                string actionMessage = Utilities.Messages.GetNotificationMessage("LocationAction_ActionComplete_" + ActionType.ToString());

                API.Locations loc = API.Locations.GetLocation(LocationId.ToString());
                switch (ActionType)
                {
                    case NEXTEP.Common.Enumerations.ActionType.EnablePaymentMethod:
                        //A message has been sent to location: {0} to enable {1} payments.  {1} payments will be available in the next few minutes.
                        actionMessage = string.Format(actionMessage, loc.Name, StateXml.GetAttribute("paymenttype"));
                        break;
                    default:
                        actionMessage = string.Format(actionMessage, loc.Name);
                        break;
                }

                return actionMessage;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return "Action completed successfully";
            }
        }

        public string GetFailureMessage()
        {
            if (ExecutionTime != null)
            {
                string msg = Utilities.Messages.GetNotificationMessage("LocationAction_ActionFailed_AlreadyExecuted");
                return string.Format(msg, ExecutedUserName, ExecutionTime);
            }

            if (DateTime.Now > ExpirationDate)
            {
                return Utilities.Messages.GetNotificationMessage("LocationAction_ActionFailed_Expired");
            }

            return "Action Failed";
        }

        public static string GetLinkForAction(Guid locationActionId, NEXTEP.Common.Enumerations.ActionType actionType, string description, System.Xml.XmlElement actionStateXml)
        {
            string actionMessage = Utilities.Messages.GetNotificationMessage("ActionMessage_" + actionType.ToString());

            string actionUrl = NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL + "Web/LocationMaintenance/LocationAction.aspx?id=" + locationActionId.ToString();

            switch (actionType)
            {
                case NEXTEP.Common.Enumerations.ActionType.EnablePaymentMethod:
                    actionMessage = string.Format(actionMessage, actionUrl, actionStateXml.GetAttribute("paymenttype"));
                    break;
                default:
                    actionMessage = string.Format(actionMessage, actionUrl);
                    break;
            }

            return actionMessage;
        }

      
    }
}
