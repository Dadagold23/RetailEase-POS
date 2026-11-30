using System;
using System.Web.UI;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.WebDashboard
{
    public partial class LocationDeviceDialogue : BasePage
    {
        // These come in from the query string.
        private string _locationIdentifier; // The location identifier is the short hand string, e.g. NXT000999
        private string _deviceID;  // The deviceID is also called the PCID.
        private Guid _locationGuid;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Guard against non-NEXTEP users trying to navigate to this page directly.
                if (!CurrentUser.IsNEXTEPUser)
                {
                    throw new Exception("User is not a NEXTEP user, and tried to access the location device dialogue.");
                }

                // Extract parameters from the query string.
                _locationIdentifier = Request.QueryString["locationid"];
                _deviceID = Request.QueryString["device"];
                if (String.IsNullOrEmpty(_locationIdentifier))
                {
                    throw new ArgumentException("Missing parameter in query string: locationIdentifier");
                }
                if (String.IsNullOrEmpty(_deviceID))
                {
                    throw new ArgumentException("Missing parameter in query string: deviceID");
                }

                // Try and load the location from cache.
                Locations loc = Locations.GetLocation(CurrentCompany.CompanyId, _locationIdentifier);
                if (loc == null)
                {
                    string errorMessage = String.Format("ERROR: Could not find location given in the cache. Location id is: {0}.", _locationIdentifier);
                    throw new Exception(errorMessage);
                }
                _locationGuid = new Guid(loc.LocationId);
                lblStatus.Visible = false;

                // When the page initially loads, try and show all the existing location device
                // information and notes by the location and pcid.
                if (!Page.IsPostBack) {

                    // Get all the info for that device.
                    string pcid = _deviceID.ToUpper();
                    LocationDevice locationDevice = new LocationDevice(_locationGuid, pcid);
                    locationDevice.Load();

                    if (locationDevice.HasNonNextepHardware)
                    {
                        lblStatus.Visible = true;
                    }

                    // Bind the notes.
                    rptr.DataSource = locationDevice.ChildNotes.Get();
                    rptr.DataBind();

                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// Set whether or not the user has permission to this view.
        /// </summary>
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            // The user must have Dashboard access to view this page, since it is integrated into the dashboard.
            get { return Common.Enumerations.Permissions.Dashboard_Access; }
        }

        /// <summary>
        /// If the page is readonly, they should not be able to save changes.
        /// </summary>
        /// <param name="rights"></param>
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnAddNote.Enabled = false;
            }
        }

        /// <summary>
        /// User clicked the 'cancel' button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // This is handled by the JavaScript on the client side.
        }

        /// <summary>
        /// User clicked the 'add note' button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAddNote_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNote.Text.Length > 0)
                {
                    // At this point, the query string has been parsed for location id and pcid.
                    string pcid = _deviceID.ToUpper();
                    Guid lastChangedUserGuid = new Guid(CurrentUser.UserId);
                    LocationDeviceNote locationNote = new LocationDeviceNote(_locationGuid, pcid, txtNote.Text, lastChangedUserGuid);
                        
                    bool noteCreated = locationNote.Create();
                    if (!noteCreated)
                    {
                        throw new Exception("Error creating a location device note!");
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            RefreshPage();

        }


        /// <summary>
        /// User clicked 'remove' next to a note.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (string key in Request.Form.Keys)
                {
                    if (key == "NoteIdToRemove")
                    {
                        string noteIdString = Request.Form["NoteIdToRemove"];
                        int noteId;
                        if (Int32.TryParse(noteIdString, out noteId))
                        {
                            RemoveNote(noteId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            RefreshPage();
        }

        private void RemoveNote(int noteId)
        {
            LocationDeviceNote note = new LocationDeviceNote(noteId);
            note.Delete();
        }

        private void RefreshPage()
        {
            // Refresh the page by redirecting to itself.
            Response.Redirect(Request.RawUrl);
        }
    }
}