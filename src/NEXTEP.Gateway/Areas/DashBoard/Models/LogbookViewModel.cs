using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NEXTEP.Gateway.Areas.DashBoard.Enums;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class LogbookViewModels : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public LogbookViewModels()
        {
            PanelType = PanelTypes.LogbookPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
            SettingsIds = new List<string> { "logbooksetting" };
        }
        public IEnumerable<string> SettingsIds { get; private set; }
        public IEnumerable<LogbookViewModel> Logbooks { get; set; }
        public bool IsAvailableToSelectedLocation { get; set; }
        public override bool HasSettings { get; set; } = true;
    }
    public class LogbookViewModel
    {
        public string LogbookEntryNote { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        [DisplayFormat(DataFormatString = "{0:g}")]
        public DateTime CreatedDate { get; set; }
    }
}
