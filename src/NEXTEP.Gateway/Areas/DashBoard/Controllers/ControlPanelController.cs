using System;
using System.Xml.Linq;
using System.Web.Mvc;
using AutoMapper;
using NEXTEP.Gateway.Areas.DashBoard.Dashboard.Service;
using NEXTEP.Gateway.Areas.DashBoard.Models;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using NEXTEP.Gateway.Helpers;

namespace NEXTEP.Gateway.Areas.DashBoard.Controllers
{
    public class ControlPanelController : BaseController
    {
        private readonly IControlPanelService _controlPanelService;

        public ControlPanelController(IControlPanelService controlPanelService)
        {
            _controlPanelService = controlPanelService;
        }
        // POST: DashBoard/ControlPanel

        [HttpPut]
        public ActionResult DeviceStatus(DeviceStatusDto deviceStatusDto, string locationId)
        {
            if (locationId.Equals("undefined", StringComparison.OrdinalIgnoreCase)) { locationId = null; }
            // Get the location from the session by default.
            Common.API.Locations location = Locations;
            if (!String.IsNullOrEmpty(locationId))
            {
                location = Common.API.Locations.GetLocation(locationId);
            }
            deviceStatusDto.LoggedForUserId = UserId;
            WebDashboardDto webDashboardDto = _controlPanelService.ChangeDeviceState(CompanyId, location, deviceStatusDto, ((int)ApplicationType).ToString());

            return new JsonResult();
        }

        [HttpPut]
        public ActionResult AlcoholChange(string locationId)
        {
            Common.API.Locations location = Locations;
            if (!String.IsNullOrEmpty(locationId))
            {
                location = Common.API.Locations.GetLocation(locationId);
            }
            WebDashboardDto webDashboardDto = _controlPanelService.RequestAlcoholChangeCommand(CompanyId, location, ((int)ApplicationType).ToString());

            return new JsonResult();
        }

        [HttpPut]
        public ActionResult RequestStatusUpdate()
        {
            XDocument commandDoc = new XDocument();
            XElement rootelement = new XElement("REQUESTLOCATIONSTATUS");

            commandDoc.Add(rootelement);

            Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, CurrentLocation.Theme.ThemeName, commandDoc.ToString());

            return new JsonResult();
        }

        [HttpPost, ValidateHeaderAntiForgeryToken]
        public ActionResult ShowDeviceControlModal(DeviceControlViewModel deviceControlViewModel, string locationId)
        {
            //only Nextep users can add notes.
            if ((deviceControlViewModel.Action == "notes" || deviceControlViewModel.Action == "locationnotes") && !CurrentUser.IsNEXTEPUser) return null;

            Common.API.Locations location = Locations;
            if (!String.IsNullOrEmpty(locationId))
            {
                location = Common.API.Locations.GetLocation(locationId);
            }

            deviceControlViewModel.Location = location.LocationIdentifier;
            deviceControlViewModel.IframeUrl = _controlPanelService.GetIframeUrl(deviceControlViewModel, location.LocationId);
            
            return PartialView("../controlPanel/_DeviceControlModal", deviceControlViewModel);
        }

        protected override Permissions RequiredPermissionForView { get; }
        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            throw new NotImplementedException();
        }

    }
}