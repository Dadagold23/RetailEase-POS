using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Manages multiple location device notes that we are only reading, not changing/editing.
    /// Usually viewed from the dashboard.
    /// </summary>
    public class LocationDeviceNotesInfo
    {
        // The ones in the database currently. Made public for data binding.
        public List<LocationDeviceNote> ExistingLocationNotes {
            get; private set;
        }

        public LocationDeviceNotesInfo()
        {
            ExistingLocationNotes = new List<LocationDeviceNote>();
        }

        public void Add(LocationDeviceNote note)
        {
            if (note == null)
            {
                throw new ArgumentNullException(nameof(note));
            }
            ExistingLocationNotes.Add(note);
        }

        /// <summary>
        /// Return a list of all the notes.
        /// </summary>
        /// <returns></returns>
        public List<LocationDeviceNote> Get()
        {
            return ExistingLocationNotes;
        }
    }
}
