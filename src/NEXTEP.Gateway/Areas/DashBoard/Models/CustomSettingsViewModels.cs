using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class CustomSettingsViewModels
    {
        public IList<SettingsViewModel> SettingsViewModels { get; set; }
    }

}