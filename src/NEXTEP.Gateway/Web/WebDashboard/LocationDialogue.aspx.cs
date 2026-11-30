using System;
using System.Web.UI;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.WebDashboard
{
    public partial class LocationDialogue : BasePage
    {
        private string _locationIdentifier;
        private Guid _locationGuid;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Guard against non-NEXTEP users trying to navigate to this page directly.
                if (!CurrentUser.IsNEXTEPUser)
                {
                    throw new Exception("User is not a NEXTEP user, and tried to access the device dialogue.");
                }

                // Make sure all the query string parameters are given.
                _locationIdentifier = Request.QueryString["locationid"].ToString();
                if (String.IsNullOrEmpty(_locationIdentifier))
                {
                    throw new ArgumentException("Missing parameter in query string: locationIdentifier");
                }

                // Try and load the location from cache.
                Locations loc = Locations.GetLocation(CurrentCompany.CompanyId, _locationIdentifier);
                if (loc == null)
                {
                    string errorMessage = String.Format("ERROR: Could not find Revenue Center given in the cache. id is: {0}.", _locationIdentifier);
                    throw new Exception(errorMessage);
                }
                _locationGuid = new Guid(loc.LocationId);

                // Display the notes when the page first loads.
                if (!Page.IsPostBack)
                {
                    // Get all the notes for that location.
                    LocationNotes locationNotes = new LocationNotes(_locationGuid);
                    locationNotes.Load(); // load them from the database

                    // Bind the notes.
                    rptr.DataSource = locationNotes.ExistingLocationNotes;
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
        /// User clicked 'add note'.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAddNote_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNote.Text.Length > 0)
                {
                    string text = txtNote.Text;
                    Guid lastChangedUser = new Guid(this.CurrentUser.UserId);
                    LocationNote note = new LocationNote(_locationGuid, text, lastChangedUser);

                    bool result = note.Create();
                    if (!result)
                    {
                        throw new Exception("ERROR: Could not save note.");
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
        /// User clicked 'cancel' on the page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // This is handled in the client side JavaScript.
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
            LocationNote note = new LocationNote(noteId);
            note.Delete();
        }

        private void RefreshPage()
        {
            // Refresh the page by redirecting to itself.
            Response.Redirect(Request.RawUrl);
        }
    }
}