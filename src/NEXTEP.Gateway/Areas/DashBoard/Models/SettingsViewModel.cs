using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NEXTEP.Gateway.Areas.DashBoard.Enums;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class SettingsViewModel
    {
        public Guid UserId { get; set; }
        public Guid PanelId { get; set; }
        public PanelTypes PanelType { get; set; }
        public string SettingName { get; set; }
        public string SettingValue { get; set; }
        [Required, MaxLength(2)]
        [Range(2, 20, ErrorMessage = "Enter a number between 2 and 20")]
        public string LogbookMessagesToDisplay { get; set; }
        [Required, MaxLength(2)]
        [Range(3, 10, ErrorMessage = "Enter a number between 3 and 10")]
        public string TopSellersRowsToDisplay { get; set; }
        [Required, MaxLength(2)]
        [Range(4, 24, ErrorMessage = "Enter a number between 4 and 24")]
        public string SalesByHourRowsToDisplay { get; set; }
    }
}