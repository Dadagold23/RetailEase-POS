using System;
using NEXTEP.Gateway.Areas.DashBoard.Enums;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public interface IPanelViewModel
    {
        // Uniquely identify the panel.
        Guid PanelId { get; set; }

        // Guid for the location
        string LocationId { get; set; }
        // What location the panel is for (8 character code).
        string LocationIdentifier { get; set; }

        // The friendly location name for the panel.
        string LocationName { get; set; }

        // Type, e.g. ControlPanel
        PanelTypes PanelType { get; set; }

        // Name generated for the panel, e.g. DefaultControlPanel
        string Name { get; set; }

        // Title to be displayed on the page.
        string Title { get; set; }

        string TitleWithLocation { get; }

        /// <summary>
        /// What column it is in (left or right for example).
        /// </summary>
        DashBoard.Enums.PanelColumns Column { get; set; }

        // What position within that column.
        int Position { get; set; }

        // JSON config
        string JsonConfig { get; set; }

        bool IsAvailableToSelectedLocation { get; set; }
    }
}