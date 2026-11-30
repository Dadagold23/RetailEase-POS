using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Areas.DashBoard.Models;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using NEXTEP.Gateway.Common.Repository;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using WebGrease.Css.Extensions;

namespace NEXTEP.Gateway.Areas.DashBoard.Dashboard.Service
{
    public class ControlPanelService : IControlPanelService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public ControlPanelService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }
        public WebDashboardDto ChangeDeviceState(string companyId, Locations locations, DeviceStatusDto deviceStatusDto, string applicationType)
        {
            WebDashboardDto webDashboardDto = GetControlPanel(companyId, locations, applicationType);
            if (deviceStatusDto.Device.ToLower() == "location")
            {
                webDashboardDto = ChangeDeviceStateForLocation(webDashboardDto, deviceStatusDto);
            }
            else
            {
                string preferredStatus = RequestStatusChangeCommand(locations.CompanyIdentifier, locations, deviceStatusDto);
                webDashboardDto.DevicesStatus.ForEach(x =>
                {
                    if (x.Device == deviceStatusDto.Device)
                    {
                        x.PreferredStatus = preferredStatus;
                    }
                });
            }

            return webDashboardDto;
        }

        public WebDashboardDto RequestAlcoholChangeCommand(string companyId, Locations locations, string applicationType)
        {
            WebDashboardDto webDashboardDto = GetControlPanel(companyId, locations, applicationType);
            webDashboardDto.AlcoholEnabled = RequestAlcoholChangeCommand(companyId, locations, webDashboardDto.AlcoholEnabled);

            return webDashboardDto;
        }

        public WebDashboardDto GetControlPanel(string companyId, Locations locations, string applicationType)
        {
            IList<string> devicesNeedingAttention = LocationDevice.SpecialAttention(new Guid(companyId));
            WebDashboardDto webDashboardDto = _dashboardRepository.GetControlPanel(companyId, locations, applicationType);
            webDashboardDto.HasAlcohol = LocationHasAlcohol(webDashboardDto, locations.LocationId);
            webDashboardDto.AlcoholEnabled = GetAlcoholFlag(locations.Company, locations.LocationId);
            webDashboardDto.LocationHasNotes = LocationHasNotes(webDashboardDto, locations);
            webDashboardDto.DevicesStatus.ForEach(x =>
            {
                x.DeviceNeedsAttention = devicesNeedingAttention.Any(d => d == x.Device);
                x.DeviceHasNotes = devicesNeedingAttention.Any(n => n == $"{locations.LocationIdentifier}.{x.Device}");

                if (x.StatusType == "__server")
                {
                    if (x.PrimaryTm != null && x.PrimaryTm.ToLower() == "true") x.Device = x.Device + " (Primary TM)";
                    if (x.PrimaryTm != null && x.PrimaryTm.Length == 0) x.Device = x.Device + " (Secondary TM)";
                }
            });

            return webDashboardDto;
        }

        public bool LocationHasNotes(WebDashboardDto dto, Locations locations)
        {
            return _dashboardRepository.LocationHasNotes(locations);
        }

        public string GetIframeUrl(DeviceControlViewModel deviceControlViewModel, string locationId)
        {
            string iframeUrl = string.Empty;
            switch (deviceControlViewModel.Action)
            {
                case DeviceControlViewModel.ACTION_RESTART:
                    iframeUrl = GetIframeRestartUrl(deviceControlViewModel, locationId);
                    break;
                case DeviceControlViewModel.ACTION_LOCATION_NOTES:
                    iframeUrl = GetIframeLocationNotesUrl(deviceControlViewModel, locationId);
                    break;
                case DeviceControlViewModel.ACTION_NOTES:
                    iframeUrl = GetIframeNotesUrl(deviceControlViewModel, locationId);
                    break;

                case DeviceControlViewModel.ACTION_LOCATION:
                    iframeUrl = GetIframeLocationUrl(deviceControlViewModel);
                    break;
            }

            return iframeUrl;
        }

        private bool RequestAlcoholChangeCommand(string companyId, Locations locations, bool alcoholEnabled)
        {
            Company company = new Company(companyId);
            XmlDocument xDoc = new XmlDocument();
            bool changedAlcoholState = !alcoholEnabled;
            xDoc.LoadXml("<REQUESTALCOHOLCHANGE locationid='" + locations.LocationIdentifier + "' status='" + changedAlcoholState.ToString().ToLower() + "' />");
            SendCommand(xDoc, company.CompanyIdentifier, locations.LocationIdentifier);
            string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(locations.Company, locations.LocationId);
            MenuManagement.SetAlcoholFlag(locations.Company, new Guid(locations.LocationId), (changedAlcoholState.ToString().ToLower() == "true"), locationMenuId);

            return changedAlcoholState;
        }

        private WebDashboardDto ChangeDeviceStateForLocation(WebDashboardDto webDashboardDto, DeviceStatusDto deviceStatusDto)
        {
            bool state = deviceStatusDto.State;
            string loggedForUserId = deviceStatusDto.LoggedForUserId;

            webDashboardDto.DevicesStatus.ToList().ForEach(x =>
            {
                DeviceStatusDto locationDeviceStatusDto = new DeviceStatusDto { Device = x.Device, StatusType = x.StatusType, State = state, LoggedForUserId = loggedForUserId };
                x.PreferredStatus = RequestStatusChangeCommand(webDashboardDto.Locations.CompanyIdentifier, webDashboardDto.Locations, locationDeviceStatusDto);
            });

            return webDashboardDto;
        }

        private string RequestStatusChangeCommand(string companyId, Locations locations, DeviceStatusDto deviceStatusDto)
        {
            if (deviceStatusDto.StatusType == "onlineordering")
            {
                locations.IsOrderDeliveryEnabled = deviceStatusDto.State;
                locations.Update();
            }
            else if (deviceStatusDto.StatusType == "mobileapp")
            {
                /*
                if (Modules.GetDataBaseType(locations.CompanyId) != Modules.DataBaseType.Deli)
                {
                    string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                    Management mgt = new Management();
                    mgt.Url = serviceUrl;
                    mgt.UpdateMobileLocation(locations.CompanyIdentifier, locations.LocationIdentifier, deviceStatusDto.State, true);
                }
                */
            }
            else
            {
                XmlDocument xDoc = new XmlDocument();
                string message = "<REQUESTSTATUSCHANGE reqpcid='" + deviceStatusDto.Device + "' pcid='" + deviceStatusDto.Device + "' pcstatus='" +
                                 (deviceStatusDto.State ? "Idle" : "Offline") + "' />";
                xDoc.LoadXml(message);
                SendCommand(xDoc, companyId, locations.LocationIdentifier);
                Common.API.Dashboard.UpdateLocationStatusXML(companyId, locations.LocationIdentifier, deviceStatusDto.Device, deviceStatusDto.StatusType,
                    (deviceStatusDto.State ? "Idle" : "Offline"));
            }


            int restartActions = deviceStatusDto.State ? (int)RestartActions.Online : (int)RestartActions.Offline;
            RestartLogging.LogRestart(new Guid(locations.LocationId), deviceStatusDto.Device, restartActions, new Guid(deviceStatusDto.LoggedForUserId));

            return deviceStatusDto.State ? "Idle" : "Offline";
        }

        private bool GetAlcoholFlag(Common.API.Company company, string locationId)
        {
            string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(company, locationId);
            return MenuManagement.GetAlcoholFlag(company, new Guid(locationId), locationMenuId);
        }


        private string GetIframeLocationUrl(DeviceControlViewModel deviceControlViewModel)
        {
            
            return
                $@"<iframe id='deviceIframe' name='RestartDialogue' src='ForceUpdateDialogue.aspx?locationid={deviceControlViewModel.Location}&amp;" +
                        @"statusType=location'" +
                        @"frameborder='0' " +
                        @" style ='width: 100%; height: 100%; border: 0px; padding: 5px;' " +
                        @"onload='resizeIframe(this)'></iframe>";
        }

        private string GetIframeRestartUrl(DeviceControlViewModel deviceControlViewModel, string locationId)
        {
            string locationIdentifier = deviceControlViewModel.Location;
            string tmid = deviceControlViewModel.Device
                .Replace("(SECONDARY TM)", "")
                .Replace("(Secondary TM)", "")
                .Replace("(PRIMARY TM)", "")
                .Replace("(Primary TM)", "")
                .Trim();
            if (!string.IsNullOrEmpty(locationId)) { locationIdentifier = NEXTEP.Gateway.Common.API.Locations.GetLocation(locationId).LocationIdentifier.ToLower(); }
            if (deviceControlViewModel.StatusType == "__server")
            {
                return
                $@"<iframe id='deviceIframe' name='RestartDialogue' src='ActivateTM.aspx?locationid={locationId}&amp;tmid={tmid}&amp;" +
                     $@"statusType={deviceControlViewModel.StatusType.ToLower()}&amp;" +
                     $@"locationIdentifier={locationIdentifier}&amp;" +
                     $@"deviceStatus={deviceControlViewModel.DeviceStatusColor.ToLower()}' " +
                     @"frameborder='0' " +
                     @" style ='width: 100%; height: 100%; border: 0px;' " +
                     @"onload='resizeIframe(this)'></iframe>";
            }

            return
                $@"<iframe id='deviceIframe' name='RestartDialogue' src='RestartDialogue.aspx?" +
                     $@"locationid={locationIdentifier}&amp;" +
                     $@"device={deviceControlViewModel.Device.ToLower()}&amp;" +
                     $@"statusType={deviceControlViewModel.StatusType.ToLower()}&amp;" +
                     $@"locationIdentifier={locationId}&amp;' " +
                     @"frameborder='0' " +
                     @" style ='width: 100%; height: 100%; border: 0px;' " +
                     @"onload='resizeIframe(this)'></iframe>";
        }

        private string GetIframeNotesUrl(DeviceControlViewModel deviceControlViewModel, string locationId)
        {
            string locationIdentifier = deviceControlViewModel.Location;
            if (!string.IsNullOrEmpty(locationId)) { locationIdentifier = NEXTEP.Gateway.Common.API.Locations.GetLocation(locationId).LocationIdentifier.ToLower(); }
            return
               $@"<iframe id='notesIframe' src='LocationDeviceDialogue.aspx?" +
                     $@"locationid={locationIdentifier}&amp;" +
                     $@"device={deviceControlViewModel.Device.ToLower()}&amp;" +
                     $@"statusType={deviceControlViewModel.StatusType.ToLower()}' " +
                     @"frameborder='0' " +
                     @" style ='width: 100%; height: 100%; border: 0px;' " +
                     @"onload='resizeIframe(this)'></iframe>";
        }

        private string GetIframeLocationNotesUrl(DeviceControlViewModel deviceControlViewModel, string locationId)
        {
            string locationIdentifier = deviceControlViewModel.Location;
            if (!string.IsNullOrEmpty(locationId)) { locationIdentifier = NEXTEP.Gateway.Common.API.Locations.GetLocation(locationId).LocationIdentifier.ToLower(); }

            return $@"<iframe id='notesLocationIframe' src='LocationDialogue.aspx?" +
                    $@"locationid={locationIdentifier}&amp;" +
                    @"frameborder='0' " +
                    @" style ='width: 100%; height: 100%; border: 0px;' " +
                    @"onload='resizeIframe(this)'></iframe>";
        }

        private void SendCommand(XmlDocument xDoc, string companyId, string locationId)
        {
            Common.Utilities.LicensingUtility.SendCommand(companyId, locationId, xDoc.DocumentElement);
        }

        private bool LocationHasAlcohol(WebDashboardDto webDashboardDto, string locationId)
        {
            bool hasAlcohol = false;
            string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(Company.GetCompany(webDashboardDto.CompanyId), locationId);
            hasAlcohol = OrderProcess.OrderProcess.DoesAlcoholExist(Company.GetCompany(webDashboardDto.CompanyId), locationId, locationMenuId);

            if (hasAlcohol)
            {
                return true;
            }

            Parallel.ForEach(webDashboardDto.DevicesStatus, (deviceStatus, loopState) =>
            {
                if (deviceStatus.StatusType == "location" && OrderProcess.OrderProcess.DoesAlcoholExist(Company.GetCompany(webDashboardDto.CompanyId), locationId, locationMenuId))
                {
                    hasAlcohol = true;
                    loopState.Break();
                }
            });

            return hasAlcohol;
        }
    }

    public interface IControlPanelService
    {
        WebDashboardDto ChangeDeviceState(string companyId, Locations locations, DeviceStatusDto deviceStatusDto, string applicationType);
        WebDashboardDto GetControlPanel(string companyId, Locations locations, string applicationType);
        string GetIframeUrl(DeviceControlViewModel deviceControlViewModel, string locationId);
        WebDashboardDto RequestAlcoholChangeCommand(string companyId, Locations locations, string applicationType);
    }
}