using System;
using System.Collections.Generic;
using System.Linq;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using WebGrease.Css.Extensions;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class ControlPanelViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel, IDeliPanel
    {
        public string CompanyId { get; set; }
        public Locations Locations { get; set; }
        public bool LocationIsEnabled { get; private set; }
        public bool AlcoholEnabled { get; set; }
        public string FormatedLocation => FormatLocation(Locations);
        public IEnumerable<Performance> PerformanceMetrics { get; set; }
        public IEnumerable<DeviceStatusViewModel> DevicesStatusViewModels { get; set; }
        public int SystemLoad { get; set; }
        public DateTime LastActivityDate { get; set; }
        public IDictionary<string, string> StatusCssClass { get; set; }
        public bool HasAlcohol { get; set; }
        private const string TM_STATUS_TYPE = "__server";
        public bool LocationNeedsAttention { get; set; }
        public bool LocationHasNotes { get; set; }
        public bool HasInstallerPermissions { get; set; }
        public bool IsNextepEmployee { get; set; }

        public ControlPanelViewModel()
        {
            PanelType = PanelTypes.ControlPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Left;
            Position = 0;
            JsonConfig = String.Empty;
            
            Users user = (Users)System.Web.HttpContext.Current.Session["User"];

            // If the user has the Installer Permissions then they will be able to view the lightning bolt button on the Control Panel
            HasInstallerPermissions = false;
            if(user != null && user.GetRights(Common.Enumerations.Permissions.Dashboard_InstallerPermissions) == Common.Enumerations.PermissionRights.Full)
            {
                HasInstallerPermissions = true;
            }

            IsNextepEmployee = (user != null && user.IsNEXTEPUser) ? true : false;
        }

        public void SetDeviceDisplays()
        {
            Common.API.Dashboard dash = new Common.API.Dashboard(Locations.LocationId);
            DevicesStatusViewModels.ToList().ForEach(model =>
            {
                model = SetDeviceDisplay(model);
                model.DeviceStatusDisplay = dash.GetDeviceStatus(Locations.LocationId, model.Device, model.StatusType, model.Status, model.PreferredStatus, model.AzureMynextepStatus, model.AzureLicensingStatus, model.AzurePublic1Status, model.AzurePublic2Status);
                model.ToggleButtonVisible = ToggleButtonVisible(model);
                model.CanBeEnabled = Common.API.Dashboard.IsDeviceEnablable(model.StatusType);
                //don't show child rows (will be printers, etc)
                model.ExcludeDevice = model.DeviceStatusDisplay.IsChild;
                if(model.StatusType == "onlineordering" || model.StatusType == "mobileapp")
                {
                    string urltoshow = Common.API.Themes.GetCompanyThemeSetting(this.CompanyId, this.Locations.Theme.ThemeName, Themes.CompanyThemeSettings.OnlineOrderingUrl);
                    urltoshow += $"?storeid={this.Locations.LocationIdentifier.ToUpper()}";
                    model.OnLineOrderUrl = urltoshow;
                };
            });

            //don't display excluded devices
            DevicesStatusViewModels = DevicesStatusViewModels.Where(model => !model.ExcludeDevice);
        }

        public void SetLocationState()
        {
            //location toggle button is enabled if all the locations are enabled.
            LocationIsEnabled = DevicesStatusViewModels.All(x => x.DeviceStatusDisplay.IsEnabled);

            return;
        }

        private DeviceStatusViewModel SetDeviceDisplay(DeviceStatusViewModel deviceStatusViewModel)
        {
            deviceStatusViewModel.DeviceDisplay = deviceStatusViewModel.Device;

            bool isActive = !string.IsNullOrEmpty(deviceStatusViewModel.ActiveTm) && deviceStatusViewModel.ActiveTm.ToLower() == bool.TrueString.ToLower();
            bool isPrimary = !string.IsNullOrEmpty(deviceStatusViewModel.PrimaryTm) && deviceStatusViewModel.PrimaryTm.ToLower() == bool.TrueString.ToLower();

            string status = deviceStatusViewModel.Status.ToLower();

            if (deviceStatusViewModel.StatusType == TM_STATUS_TYPE)
            {
                deviceStatusViewModel.Status = $"{deviceStatusViewModel.Status}-{(isPrimary ? "ptm" : "stm")}-{(isActive ? "active" : "inactive")}";

                return deviceStatusViewModel;
            }

            return deviceStatusViewModel;
        }

        private bool ToggleButtonVisible(DeviceStatusViewModel deviceStatusViewModel)
        {
            string statusType = deviceStatusViewModel.StatusType.ToLower();
            //don't show child rows (will be printers, etc)
            if (deviceStatusViewModel.DeviceStatusDisplay.IsChild)
            {
               return false;
            }

            if ((statusType == "kiosk") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "dmd") ||
                (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") ||
                (statusType == "etd") || (statusType == "retherm") || (statusType == "onlineordering") || (statusType == "mobileapp"))
            {
                return true;
            }

            return false;
        }



        private string FormatLocation(Locations loc)
        {
            if (loc == null) return string.Empty;

            string name = loc.Name;
            string city = loc.City + ", " + loc.State;
            name = name + " (" + city + ")";
            return name;
        }

        public bool IsAvailableToSelectedLocation { get; set; }
    }

    public class DeviceStatusViewModel
    {
        public string Device { get; set; }
        public string DeviceDisplay { get; set; }
        public bool ToggleButtonVisible { get; set; }
        public bool CanBeEnabled { get; set; }
        public bool ToggleButtonIsOn { get; set; }
        public Common.API.Dashboard.DeviceStatusDisplay DeviceStatusDisplay { get; set; }
        public string StatusType { get; set; }
        public string Status { get; set; }
        public string AzureMynextepStatus { get; set; }
        public string AzureLicensingStatus { get; set; }
        public string AzurePublic1Status { get; set; }
        public string AzurePublic2Status { get; set; }
        public string PreferredStatus { get; set; }
        public string Temperature { get; set; }
        public string TemperatureTime { get; set; }
        public string ActiveTm { get; set; }
        public string PrimaryTm { get; set; }
        public string SortValue { get; set; }
        public bool ExcludeDevice { get; set; }
        public bool DeviceNeedsAttention { get; set; }
        public bool DeviceHasNotes { get; set; }
        public string OnLineOrderUrl { get; set; }
    }


}