using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class BaseSoftwareUpdatesModel
    {        
        public enum EditMode : int
        {
            Create = 0,
            Read = 1 ,
            Update = 2,
            Delete = 3
        }

        public EditMode Mode { get; set; }
        public string ErrorMessage { get; set; }

        public BaseSoftwareUpdatesModel()
        {
            Mode = EditMode.Create;
            ErrorMessage = string.Empty;
        }

        public static DateTime FindNextWednesday()
        {
            DateTime nextWednesday = DateTime.Now;

            if (nextWednesday.DayOfWeek < DayOfWeek.Wednesday)
            {
                nextWednesday = nextWednesday.AddDays(DayOfWeek.Wednesday - nextWednesday.DayOfWeek);
            }
            else if (nextWednesday.DayOfWeek > DayOfWeek.Wednesday)
            {
                nextWednesday = nextWednesday.AddDays((DayOfWeek.Wednesday - nextWednesday.DayOfWeek) + 7);
            }
            else
            {
                nextWednesday = nextWednesday.AddDays(7);
            }

            return DateTime.Parse(nextWednesday.ToShortDateString()); // drop the time
        }
    }
}