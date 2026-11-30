using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.API.Models.ControlPanel;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Gateway.Common.Repository;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Xml;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to retrieve performance data.
    /// </summary>
    public class ControlPanel
    {
        /// <summary>
        /// Retrieve control panel data by companyIdentifier and locationIdentifier
        /// </summary>
        /// <param name="companyIdentifier"></param>
        /// <param name="locationIdentifier"></param>
        /// <returns>ControlPanelData object</returns>
        public List<ControlPanelData> Get(string companyIdentifier, string locationIdentifier)
        {
            List<ControlPanelData> controlPanelDatas = new List<ControlPanelData>();
            try
            {
                DashboardRepository repository = new DashboardRepository();
                Company company = new Company(companyIdentifier, true);
                Common.API.Locations location = new Common.API.Locations(locationIdentifier, company.CompanyId);
                var appType = GetApplicationType(location);
                
                WebDashboardDto dashboardDto = repository.GetControlPanel(company.CompanyId, location, ((int)appType).ToString());

                if (dashboardDto?.DevicesStatus != null)
                {
                    Dashboard dashboard = new Dashboard(location.LocationId);
                    
                    foreach (DeviceStatus deviceStatus in dashboardDto.DevicesStatus)
                    {
                        Dashboard.DeviceStatusDisplay deviceStatusDisplay = dashboard.GetDeviceStatus(
                            location.LocationId, deviceStatus.Device, deviceStatus.StatusType, deviceStatus.Status, 
                            deviceStatus.PreferredStatus, deviceStatus.AzureMyNextepStatus, deviceStatus.AzureLicensingStatus, 
                            deviceStatus.AzurePublic1Status, deviceStatus.AzurePublic2Status);

                        ControlPanelData controlPanelData = new ControlPanelData
                        {
                            Device = deviceStatus.Device,
                            Status = deviceStatusDisplay.StatusText,
                            StatusType = deviceStatus.StatusType,
                            StatusColor = deviceStatusDisplay.StatusColor,
                            IsEnabled = deviceStatusDisplay.IsEnabled
                        };
                        controlPanelDatas.Add(controlPanelData);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return controlPanelDatas;
        }

        /// <summary>
        /// Update device state.
        /// </summary>
        /// <param name="deviceStatusUpdate"></param>
        /// <param name="userId"></param>
        public void ChangeDeviceState(DeviceStatusUpdate deviceStatusUpdate, string userId)
        {
            Company company = new Company(deviceStatusUpdate.CompanyIdentifier, true);
            Common.API.Locations locations = new Common.API.Locations(deviceStatusUpdate.LocationIdentifier, company.CompanyId);
            
            DeviceStatusDto deviceStatusDto = new DeviceStatusDto
            {
                Device = deviceStatusUpdate.Device,
                State = deviceStatusUpdate.State,
                StatusType = deviceStatusUpdate.StatusType,
                LoggedForUserId = userId
            };

            RequestStatusChangeCommand(locations.CompanyIdentifier, locations, deviceStatusDto);
        }

        private ApplicationType GetApplicationType(Common.API.Locations location)
        {
            return ApplicationType.KioskAndOnlineOrdering;
        }

        private string RequestStatusChangeCommand(string companyId, Common.API.Locations locations, DeviceStatusDto deviceStatusDto)
        {
            if (deviceStatusDto.StatusType == "onlineordering")
            {
                locations.IsOrderDeliveryEnabled = deviceStatusDto.State;
                locations.Update();
            }
            else
            {
                XmlDocument xDoc = new XmlDocument();
                string message = "<REQUESTSTATUSCHANGE reqpcid='" + deviceStatusDto.Device + "' pcid='" + deviceStatusDto.Device + "' pcstatus='" +
                                 (deviceStatusDto.State ? "Idle" : "Offline") + "' />";
                xDoc.LoadXml(message);
                SendCommand(xDoc, companyId, locations.LocationIdentifier);
                Dashboard.UpdateLocationStatusXML(companyId, locations.LocationIdentifier, deviceStatusDto.Device, deviceStatusDto.StatusType,
                    (deviceStatusDto.State ? "Idle" : "Offline"));
            }

            int restartActions = deviceStatusDto.State ? (int)RestartActions.Online : (int)RestartActions.Offline;
            RestartLogging.LogRestart(new Guid(locations.LocationId), deviceStatusDto.Device, restartActions, new Guid(deviceStatusDto.LoggedForUserId));

            return deviceStatusDto.State ? "Idle" : "Offline";
        }

        private void SendCommand(XmlDocument xDoc, string companyId, string locationId)
        {
            Common.Utilities.LicensingUtility.SendCommand(companyId, locationId, xDoc.DocumentElement);
        }
    }
}