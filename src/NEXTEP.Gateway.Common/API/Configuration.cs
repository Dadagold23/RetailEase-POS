using System;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
using System.Xml.XPath;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Log;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.API
{
    public class Configuration
    {

		public enum ConfigurationPublishResults
		{
			Success,
			FailToPublish,
			FailToBackup
		}

        private Locations _location;
        private ConfigurationFileType _fileType;
		private string _configId;

        #region Constructors

        public Configuration(ConfigurationFileType fileType, Locations location)
        {
            try
            {
                _location = location;
                _fileType = fileType;
            }
            catch (Exception e)
            {
                Logger.Publish(e);
            }
        }

        #endregion

        #region Public

        public DataTable GetPrintQueues()
        {
            DataTable printQueues = new DataTable();
            DataColumn printQueueName = new DataColumn("Name");
            printQueues.Columns.Add(printQueueName);

            XmlDocument kiosk = Get();
            XmlNodeList printQueueNodes = kiosk.SelectNodes("PROFILE/FILE[@name='NEXTEP.POP.Server.Manager.v452.exe.config']/configuration/printers/print-queue");
            
            // If print node is null, look for additional configuration files 
            if (printQueueNodes.Count <= 0)
            {
                IEnumerable<XmlNodeList> additionalPrintQueueNodes = new List<XmlNodeList>()
            {
                kiosk.SelectNodes("PROFILE/FILE[@name='NEXTEP.POP.Server.Manager.exe.config']/configuration/printers/print-queue"),
                kiosk.SelectNodes("PROFILE/FILE[@name='NEXTEP.POP.Server.Service.exe.config']/configuration/printers/print-queue"),
                kiosk.SelectNodes("PROFILE/FILE[@name='NEXTEP.POP.Server.Service.v452.exe.config']/configuration/printers/print-queue")
            };
                foreach (XmlNodeList queueNode in additionalPrintQueueNodes)
                {
                    if (queueNode.Count > 0)
                    {
                        printQueueNodes = queueNode;
                        break;
                    }
                }
            }
        
            foreach (XmlNode printQueue in printQueueNodes)
            {
                DataRow dr = printQueues.NewRow();
                dr["Name"] = printQueue.Attributes["name"].Value;
                printQueues.Rows.Add(dr);
            }
            return printQueues;
        }

        public string GetPrintQueueOfPrinter(string printerName)
        {
            string printQueueName = String.Empty;
            try
            {
                XmlDocument kiosk = Get();
                XmlNode queueNode = kiosk.SelectSingleNode("//printer[@name='" + printerName.ToUpper() + "']");
                XmlNode printerNode = queueNode.ParentNode;
                printQueueName = printerNode.Attributes["name"].Value;  
            }
            catch (Exception e)
            {
                Logger.Publish(e);
            }
            return printQueueName;

        }


		public DataTable GetClientPCIDs()
		{
			DataTable clients = new DataTable();
			clients.Columns.Add("pcid");
			try
			{
				XmlDocument kiosks = Get();
				foreach (XmlElement kiosk in kiosks.SelectNodes("//kiosks/kiosk"))
				{
					clients.Rows.Add(kiosk.GetAttribute("pcid"));
				}
			}
			catch (Exception e)
			{
				Logger.Publish(e);
			}

			clients.DefaultView.Sort = "pcid asc";

			return clients;
		}

        public DataTable GetPrintQueuesOfDevice(string pcid)
        {
            DataTable printQueues = new DataTable();
            DataColumn printQueuesName = new DataColumn("Name");
            printQueues.Columns.Add(printQueuesName);

            XmlDocument kiosk = Get();
            XmlNodeList printQueueNodes = kiosk.SelectNodes("./kiosks/kiosk[@pcid='" + pcid + "']/computer-device/configuration/printers/print-queue");

            foreach (XmlNode printQueue in printQueueNodes)
            {
                DataRow dr = printQueues.NewRow();
                dr["Name"] = printQueue.Attributes["name"].Value;
                printQueues.Rows.Add(dr);
            }
            return printQueues;
        }
        
        public DataTable GetOMSOrOSMDevices(NEXTEP.Common.Enumerations.DestinationType destination)
        {
            DataTable queues = new DataTable();
            DataColumn queueName = new DataColumn("Name");
            queues.Columns.Add(queueName);

            XmlDocument kiosk = Get();
            //Select kiosk nodes where pctype is OMS and a child location element has a LocationIdentifier matching the customer's location
            
            if (destination == DestinationType.OSM)
            {
                AppendToDeviceList(queues, "Status", kiosk, false);
                AppendToDeviceList(queues, "DDMD", kiosk, true);
                AppendToDeviceList(queues, "MenuBoard", kiosk, true);
                AppendToDeviceList(queues, "DMD", kiosk, true);
            }
            else
            {
                AppendToDeviceList(queues, "OMS", kiosk, false);
            }

            return queues;
        }

        private void AppendToDeviceList(DataTable deviceTable, string pcType, XmlDocument kioskXml, bool lookForOSM)
        {
            XmlNodeList deviceList = kioskXml.SelectNodes(String.Format("//kiosks/kiosk[@pctype='{1}'][./location[@id='{0}']]", _location.LocationIdentifier, pcType));

            foreach (XmlElement deviceXml in deviceList)
            {
                if (lookForOSM) 
                {
                    //skip menuboards and ddmds if they don't have a osm template defined
                    XmlElement osmXml = (XmlElement)deviceXml.SelectSingleNode("./osm");
                    if (pcType != "dmd"  && ((osmXml == null) || (osmXml.GetAttribute("template").Length == 0)))
                    {
                        continue;
                    }
                }
                DataRow dr = deviceTable.NewRow();
                dr["Name"] = deviceXml.GetAttribute("pcid");
                deviceTable.Rows.Add(dr);
            }
        }

		public bool GetIsWaitingStatus()
		{
			// JAH told me to make this const name really descriptive - CGF
			int fileType = ((int)this._fileType) + PublishItemTracking.CONFIGURATION_FILE_TYPE_ENUMERATION_TO_PUBLISH_ITEM_TYPE_ENUMERATION_CONVERSION_RATIO_NUMBER;
			PublishItemType pit = (PublishItemType)Enum.Parse(typeof(PublishItemType), fileType.ToString());
			return PublishItemTracking.GetPublishItemStatus(this._location.LocationId, PublishItemCategory.CongifurationData, pit);
		}

		public string GetConfigurationId()
		{
			if (string.IsNullOrEmpty(_configId))
			{
				GetConfiguration();
			}

			return _configId;
		}

        public string GetConfiguration(bool includeDisabled = true)
        {
            string results = string.Empty;

			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_location.CompanyId);

            try
            {
				SqlParameter[] prm;
                DataSet ds = null;

				if (_fileType == ConfigurationFileType.TMProfile)
				{
					prm = new SqlParameter[1];
					prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
					prm[0].Value = _location.LocationIdentifier;
					
					ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Configuration_GetTransactionManagerProfileXml", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        results = ds.Tables[0].Rows[0][0].ToString();
						_configId = ds.Tables[0].Rows[0][1].ToString();

                    }
				}
                else if(_fileType == ConfigurationFileType.CombosXml)
                {
                    prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(_location.LocationId);

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "OrderProcess_GetOrderProcessCombosXml", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        results = ds.Tables[0].Rows[0][0].ToString();
                        _configId = ds.Tables[0].Rows[0][1].ToString(); //OrderProcessId
                    }
                }
				else
				{
					prm = new SqlParameter[2];
					// Add input parameters.
					prm[0] = new SqlParameter("@FileType", SqlDbType.TinyInt);
					prm[0].Value = _fileType;

					prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[1].Value = new Guid(_location.LocationId);

					ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Configuration_GetConfigurationXml", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        results = ds.Tables[0].Rows[0][0].ToString();
						_configId = ds.Tables[0].Rows[0][1].ToString();
                    }


                    if (_fileType == ConfigurationFileType.DiscountXML)
                    {
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(results);
                        XmlNodeList discounts = xmlDoc.SelectNodes("//DISCOUNTS/DISCOUNT");
                        // clean up any attributes that may have spaces....
                        foreach (XmlNode discount in discounts)
                        {
                            foreach(XmlAttribute attribute in discount.Attributes)
                            {
                                attribute.Value = attribute.Value.Trim();
                            }
                        }

                        results = xmlDoc.OuterXml;
                    }

                    if (_fileType == ConfigurationFileType.DiscountXML && !includeDisabled)
                    {
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(results);
                        XmlNodeList disabledDiscounts = xmlDoc.SelectNodes("//DISCOUNTS/DISCOUNT[@enabled='false']");
                        foreach(XmlNode discount in disabledDiscounts)
                        {
                            discount.ParentNode.RemoveChild(discount);
                        }

                        results = xmlDoc.OuterXml;
                    }
				}
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
			finally
			{
				sqlConn.Close();
			}

            return results;
        }

        public XmlDocument Get(bool includeDisabled = true)
        {
            XmlDocument configurationDoc = new XmlDocument();
            try
            {
                string configXml = GetConfiguration(includeDisabled);
                if (!string.IsNullOrWhiteSpace(configXml))
                {
                    configurationDoc.LoadXml(configXml);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return configurationDoc;
        }

        /// <summary>
        /// Returns an XDocument version of the configuration Xml
        /// </summary>
        /// <param name="includeDisabled"></param>
        /// <returns></returns>
        public XDocument GetXDocument(bool includeDisabled = true)
        {
            XDocument configurationDoc = new XDocument();

            try
            {
                string configXml = GetConfiguration(includeDisabled);
                if (!string.IsNullOrWhiteSpace(configXml))
                {
                    configurationDoc = XDocument.Parse(configXml);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return configurationDoc;
        }

		public bool CheckIntegrity()
		{
			XmlDocument configurationDoc = new XmlDocument();
			try
			{
				configurationDoc.LoadXml(GetConfiguration());
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

        public int Update(XmlDocument configuration, string auditNotes = "")
        {
            return Update(configuration.InnerXml, auditNotes);
        }

		public int Update(string configurationXmlString, string auditNotes = "", bool toPublish = true)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_location.CompanyId);

			int retVal = 0;

            try
            {
				SqlParameter[] prm;

				if (_fileType == ConfigurationFileType.TMProfile)
				{
					prm = new SqlParameter[3];
					prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
					prm[0].Value =  _location.LocationIdentifier;
					prm[1] = new SqlParameter("@ConfigurationXml", SqlDbType.Xml);
					prm[1].Value = configurationXmlString;
                    prm[2] = new SqlParameter("@ToPublish", SqlDbType.Bit);
                    prm[2].Value = toPublish;
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_SaveTransactionManagerProfileXml", prm);
					retVal = 1;
				}
				else
				{
					prm = new SqlParameter[4];
					prm[0] = new SqlParameter("@FileType", SqlDbType.TinyInt);
					prm[0].Value = _fileType;
					prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
					prm[1].Value = new Guid(_location.LocationId);
					prm[2] = new SqlParameter("@ConfigurationXml", SqlDbType.Xml);
					prm[2].Value = configurationXmlString;
                    prm[3] = new SqlParameter("@ToPublish", SqlDbType.Bit);
                    prm[3].Value = toPublish;
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_SaveConfigurationXml", prm);
					retVal = 1;
				}

				if (string.IsNullOrEmpty(auditNotes))
				{
					auditNotes = "Configuration file updated";
				}

				Audit audit = new Audit(_location.CompanyId, Audit.AuditAction.Informational, "ConfigurationXML", new Guid(_location.LocationId), auditNotes);
				audit.AddDetail(Audit.AuditAction.Informational, "File : " + _fileType.ToString(), null);
				audit.Save();

				return retVal;
			}
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return 0;
            }
            finally
            {
                sqlConn.Close();
            }
        }


		public ConfigurationPublishResults Publish(Audit audit, Guid publishId, Company company, bool includeDisabled = true, DateTime? delayExecuteTime = null)
		{
			if (Publish(includeDisabled, delayExecuteTime) == ConfigurationPublishResults.Success)
			{
				if (audit == null)
				{
					audit = new Audit(company.CompanyId, Audit.AuditAction.Publish, "ConfigurationXML", new Guid(_location.LocationId), "Publish Configuration");
					audit.AddDetail(Audit.AuditAction.Publish, "File: " + _fileType.ToString(), null);
					audit.Save();
				}
				else
				{
					audit.AddDetail(Audit.AuditAction.Publish, "File: " + _fileType.ToString(), null);
				}

				if (publishId == null || publishId == Guid.Empty) 
				{
					publishId = Guid.NewGuid();
				}

				bool backedup = SavePublishedConfigurationBackup(audit.AuditId.ToString(), publishId.ToString(), GetConfigurationId(), _location.CompanyId);

				if (backedup)
				{
					return ConfigurationPublishResults.Success;
				}
				else
				{
					return ConfigurationPublishResults.FailToBackup;
				}
			}
			else
			{
				return ConfigurationPublishResults.FailToPublish;
			}
		}

		public ConfigurationPublishResults Publish(bool includeDisabled = true, DateTime? delayExecuteTime = null)
        {
            try
            {
                XmlDocument toPubish = Get(includeDisabled);

                string publishString = toPubish.OuterXml;
                // Send the command down to the kiosk with the new xml
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);

				if (_fileType == ConfigurationFileType.PrintJobs)
				{
					writer.WriteStartElement("SAVEPRINTRULES");
					writer.WriteAttributeString("locationid", _location.LocationIdentifier);
					writer.WriteRaw(publishString);
					writer.WriteEndElement();
					writer.Close();

					Common.Utilities.LicensingUtility.SendCommand(_location, "SAVEPRINTRULES", sb.ToString(), delayExecuteTime);
				}
                else
				{
					writer.WriteStartElement("SAVECONFIGXML");
					writer.WriteAttributeString("locationid", _location.LocationIdentifier);
					writer.WriteAttributeString("source", "0"); //0 source is for mynextep
					writer.WriteAttributeString("configFileType", _fileType.ToString());
					writer.WriteRaw(publishString);
					writer.WriteEndElement();
					writer.Close();

					//send via command processor
					Common.Utilities.LicensingUtility.SendCommand(_location, "SAVECONFIGXML", sb.ToString(), delayExecuteTime);
				}

				// Publish Tracking Stuff
				// JAH told me to make this const name really descriptive - CGF
				int fileType = ((int)this._fileType) + PublishItemTracking.CONFIGURATION_FILE_TYPE_ENUMERATION_TO_PUBLISH_ITEM_TYPE_ENUMERATION_CONVERSION_RATIO_NUMBER;
				PublishItemType pit = (PublishItemType)Enum.Parse(typeof(PublishItemType), fileType.ToString());
				PublishItemTracking.TrackPublishItemChange(_location.LocationId, PublishItemCategory.CongifurationData, pit, true, null, null);
                
                return  ConfigurationPublishResults.Success;
            }
            catch(Exception ex)
            {
				Logger.Publish(ex);
                return ConfigurationPublishResults.FailToPublish;
            }
        }
        #endregion

		public static DataTable GetConfigurationFilesForLocation(string locationid)
		{
			Locations _loc = Locations.GetLocation(locationid);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_loc.CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(_loc.LocationId);

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Configuration_GetConfigurationsForLocation", prm);

				if (ds.Tables.Count != 0)
					return ds.Tables[0];
				else
					return null;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static bool CopyAllConfigurationFiles(string fromLocationId, string toLocationId)
		{
			Locations _loc = Locations.GetLocation(fromLocationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_loc.CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@FromLocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(fromLocationId);
				prm[1] = new SqlParameter("@ToLocationId", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(toLocationId);

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_CopyAllConfigsFromLocation", prm);
				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static bool CopySingleConfigurationFile(string fromLocationId, string fromConfigId, string toLocationId, string toConfigId = null)
		{
			Locations _loc = Locations.GetLocation(fromLocationId);
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_loc.CompanyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@FromLocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(fromLocationId);

				prm[1] = new SqlParameter("@FromConfigID", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(fromConfigId);

				prm[2] = new SqlParameter("@ToLocationId", SqlDbType.UniqueIdentifier);
				prm[2].Value = new Guid(toLocationId);

				prm[3] = new SqlParameter("@ToConfigID", SqlDbType.UniqueIdentifier);
				if (toConfigId != null)
					prm[3].Value = new Guid(toConfigId);
				else
					prm[3].Value = DBNull.Value;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_CopySingleConfig", prm);
				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static bool WaitingOnAnyConfigToPublish(string locationid)
		{
			return PublishItemTracking.GetCategoryIsWaitingStatus(locationid, PublishItemCategory.CongifurationData);
		}

		public static bool RevertConfigurationFilesFromAudit(string auditIdToRevert, string companyId, string auditIdOfRevert = "", string userId = "")
		{
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@AuditId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(auditIdToRevert);

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_RevertFromPublish", prm);



				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static bool SavePublishedConfigurationBackup(string auditId, string publishId, string configId, string companyId)
		{
            if (!string.IsNullOrEmpty(configId))
            {
                SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
                try
                {
                    SqlParameter[] prm = new SqlParameter[3];
                    prm[0] = new SqlParameter("@AuditId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(auditId);
                    prm[1] = new SqlParameter("@PublishId", SqlDbType.UniqueIdentifier);
                    prm[1].Value = new Guid(publishId);
                    prm[2] = new SqlParameter("@configurationId", SqlDbType.UniqueIdentifier);
                    prm[2].Value = new Guid(configId);

                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_SavePublishedCopy", prm);
                    return true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                    return false;
                }
                finally
                {
                    sqlConn.Close();
                }
            }
            else
            {
                return true; // no config to backup
            }
		}

		public static bool AuditHasBackups(string auditId, string companyId)
		{

			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@AuditId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(auditId);

				 int hasRecords = (int)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Configuration_AuditHasBackups", prm);

				 if (hasRecords == 1)
				 {
					 return true;
				 }
				 else
				 {
					 return false;
				 }
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static List<string> GetLocationsFromTM(string companyId, string locationId)
		{
			List<string> locations = new List<string>();
			Locations loc = Locations.GetLocation(locationId);

			Configuration tmProfile = new Configuration(ConfigurationFileType.TMProfile, loc);
			XmlDocument tmXml = tmProfile.Get();

			foreach (XmlElement locElem in tmXml.SelectNodes("PROFILE/LOCATIONS/LOCATION"))
			{
                if (locElem.GetAttribute("id") != loc.LocationIdentifier)
                {
                    locations.Add(locElem.GetAttribute("id"));
                }
			}
            //ensure that the location requesting this is always last in the list
            //this is useful for sys man publishes so the requesting location publishes the TM profile only at the end
            //the TM relies on this order and want the TM profile to be the last item published
            locations.Add(loc.LocationIdentifier);

            return locations;
		}

		public static bool CleanOldConfiguraitonBackups(string companyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			try
			{
				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_CleanOldBackups");
				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
			finally
			{
				sqlConn.Close();
			}
		}

        public static DataRow GetConfigurationsForComparison(string companyId, string locationId, string auditId1, string auditId2, string configurationId)
		{
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(locationId);
				prm[1] = new SqlParameter("@AuditId1", SqlDbType.UniqueIdentifier);
				if (!string.IsNullOrEmpty(auditId1))
				{
					prm[1].Value = new Guid(auditId1);
				}
				else
				{
					prm[1].Value = DBNull.Value;
				}
				
				prm[2] = new SqlParameter("@AuditId2", SqlDbType.UniqueIdentifier);
				if (!string.IsNullOrEmpty(auditId2))
				{
					prm[2].Value = new Guid(auditId2);
				}
				else
				{
					prm[2].Value = DBNull.Value;
				}
				prm[3] = new SqlParameter("@ConfigurationId", SqlDbType.UniqueIdentifier);
				prm[3].Value = new Guid(configurationId);

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Configuration_GetPublishedConfigurationsForComparison", prm);

				if (ds.Tables.Count != 0 && ds.Tables[0].Rows.Count != 0)
					return ds.Tables[0].Rows[0];
				else
					return null;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static DataTable GetConfigurationInformationForComparison(string auditId1, string auditId2, string companyId)
		{
			SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@AuditId1", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(auditId1);
				prm[1] = new SqlParameter("@AuditId2", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(auditId2);

				DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Configuration_GetPublishedConfigurationInformationForComparison", prm);

				if (ds.Tables.Count != 0)
					return ds.Tables[0];
				else
					return null;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
			finally
			{
				sqlConn.Close();
			}
		}

        public static bool ConfigurationFilesReadyToPublish(string locationId)
        {
            Locations loc = Locations.GetLocation(locationId);
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(loc.CompanyId);
            bool returnVal = false;
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);

                object tempStatus = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Configuration_HasFilesToPublish", prm);

                if (Convert.ToInt16(tempStatus) == 1)
                {
                    returnVal = true;
                }

                return returnVal;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void PopulateAvailableResolutions(DropDownList dropDown, bool isMobileApp = false)
        {
            if (isMobileApp)
            {
                foreach (MobileAppViewportResolution res in Enum.GetValues(typeof(MobileAppViewportResolution)))
                {
                    ListItem li = new ListItem(res.GetDescription(), ((int)res).ToString());
                    dropDown.Items.Add(li);
                }
            }
            else
            {
                foreach (ViewportResolution res in Enum.GetValues(typeof(ViewportResolution)))
                {
                    ListItem li = new ListItem(res.GetDescription(), ((int)res).ToString());
                    dropDown.Items.Add(li);
                }
            }
        }

        public bool GetConfigurationPublishStatus(string companyId, string locationId, int fileType)
        {

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@FileType", SqlDbType.Int);
                prm[1].Value = fileType;

                int readyToPublish = Convert.ToInt16(SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Configuration_ReadyToPublish", prm));

                if (readyToPublish == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetLatestPublishedConfiguration(string companyCode, string locationNumber, ConfigurationFileType fileType)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnectionByIdentifier(companyCode);
            DataTable dt = new DataTable();
            try
            {
                sqlConn.Open();
                SqlCommand command = new SqlCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PublishedConfigurationXml_GetLatest";
                command.Parameters.Add(new SqlParameter("@LocationNumber", SqlDbType.VarChar) { Value = locationNumber });
                command.Parameters.Add(new SqlParameter("@FileType", SqlDbType.Int) { Value = (int)fileType });

                dt = SqlHelper.ExecuteDataTable(sqlConn, command);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }

        public void ResetConfigurationPublishStatus(string companyId, string configurationId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ConfigurationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(configurationId); 

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Configuration_ResetPublishStatus", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// will bind a dropdown list to the list of device for this location... and optionally will filter based on the device type
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="kioskType"></param>
        public static void PopulateDeviceListForLocation(System.Web.UI.WebControls.DropDownList dropDown, Locations location, NEXTEP.Common.Enumerations.KioskType? kioskType = null)
        {
            SortedList<string, Tuple<string, string>> devices = GetDeviceListForLocation(location, kioskType);

            foreach (Tuple<string, string> device in devices.Values)
            {
                dropDown.Items.Add(device.Item1);
            }
        }

        /// <summary>
        /// returns a sort list of device. each device is a two item tuple. item1 is the device name, item2 is the device type
        /// </summary>
        /// <param name="location"></param>
        /// <param name="kioskType"></param>
        /// <returns></returns>
        public static SortedList<string, Tuple<string, string>> GetDeviceListForLocation(Locations location, NEXTEP.Common.Enumerations.KioskType? kioskType = null)
        {
            SortedList<string, Tuple<string, string>> results = new SortedList<string, Tuple<string, string>>();
            try
            {
                Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, location);
                XmlDocument tmProfile = config.Get();

                // the list of devices that have been configured are in the FILE element for kiosks.xml
                // <PROFILE><FILE name="kiosk.xml"><kiosks><kiosk><location /></kiosk></kiosks></FILE></PROFILE>
                if (tmProfile.DocumentElement != null)
                {
                    XmlNodeList devices;

                    if (kioskType != null)
                    {
                        devices = tmProfile.DocumentElement.SelectNodes($"./FILE[@name='kiosk.xml']/kiosks/kiosk[@pctype='{ kioskType.ToString() }'][./location[@id='{location.LocationIdentifier}']]"); 
                    }
                    else
                    {
                        devices = tmProfile.DocumentElement.SelectNodes($"./FILE[@name='kiosk.xml']/kiosks/kiosk[./location[@id='{location.LocationIdentifier}']]");
                    }

                    if (devices.Count > 0)
                    {
                        foreach (XmlElement device in devices)
                        {
                            results.Add(device.GetAttribute("pcid"), new Tuple<string, string>(device.GetAttribute("pcid"), device.GetAttribute("pctype")));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return results;
        }

        public static string GetLatestTransactionManagerVersionFromConfiguration(string companyCode, string locationNumber)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyCode);
            SqlParameter[] parameters = new SqlParameter[1];
            string retVal = string.Empty;

            try
            {
                sqlConn.Open();

                parameters[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar) { Value = locationNumber };

                retVal = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Configuration_GetTransactionManagerVersionNumber", parameters) as string;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return retVal;
        }

        /// <summary>
        /// Compare the Primary and Secondary TM profiles and return any conflicts with IPPrinters, TMRoles, or Locations
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="locationNumber"></param>
        /// <returns></returns>
        public static DataTable GetPrimarySecondaryTMConflicts(string companyCode, string locationNumber)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyCode);
            try
            {
                sqlConn.Open();

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
                prm[0].Value = locationNumber;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetPrimarySecondaryTMConflicts", prm);

                if (ds.Tables.Count != 0)
                    return ds.Tables[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static List<StmDescrepancies> CheckSecondaryTMForDescrepancies(string companyCode, string locationNumber)
        {
            List<StmDescrepancies> stmDescrepancies = new List<StmDescrepancies>();
            try
            {
                DataTable dt = Common.API.Configuration.GetPrimarySecondaryTMConflicts(companyCode, locationNumber);
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        // check for missing locations, and invalid payment-profiles.xml and server.manager.v452.config files
                        if (dr["SettingName"] != null && dr["SettingId"] != null && 
                           (dr["SettingName"].ToString().ToLower() == "location" || dr["SettingName"].ToString().ToLower() == "paymentprofile" || 
                            dr["SettingName"].ToString().ToLower() == "configuration"))
                        {
                            StmDescrepancies stmDescrepancy = new StmDescrepancies();
                            stmDescrepancy.SettingName = dr["SettingName"].ToString();
                            stmDescrepancy.SettingId = dr["SettingId"].ToString();
                            // add the missing locations and the invalid files to the list
                            stmDescrepancies.Add(stmDescrepancy);
                        }
                    }
                }
                return stmDescrepancies;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return stmDescrepancies;
            }
        }

        public bool UpdateXenialWebhookAttribute(string locationNumber, string xenialSiteId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
                prm[0].Value = locationNumber;
                prm[1] = new SqlParameter("@XenialSiteId", SqlDbType.VarChar);
                prm[1].Value = xenialSiteId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Location_UpdateXenialWebhookAttribute", prm);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }

    public class StmDescrepancies
    {
        public string SettingName { get; set; }
        public string SettingId { get; set; }
    }
}
