using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API.Scheduling;
namespace NEXTEP.Gateway.SchedulingServices
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtInfo.Text = string.Empty;

                //load up schedule info into the repeater
                ShowSchedulers();

                txtDay.SelectedDate = DateTime.Now.Date;
                ddlRunHour.SelectedValue = DateTime.Now.Hour.ToString();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ShowSchedulers();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            //reset schedulers
            GlobalScheduler.ResetAllSchedulers();
            txtInfo.Text = "Schedules Reset";
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        private void ShowSchedulers()
        {
            txtInfo.Text = "Active schedulers as of " + DateTime.Now.ToString("hh:mm:ss tt");

            try
            {
                rpSchedules.DataSource = GlobalScheduler.GetSchedulers()?.Values;
                rpSchedules.DataBind();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                throw;
            }
        }

        protected void btnForceRun_Click(object sender, EventArgs e)
        {
            if (txtDay.SelectedDate == null)
            {
                return;
            }

            Button but = (Button)sender;
            string id = but.CommandArgument;
            NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler scheduler = GlobalScheduler.GetSchedulers()?[int.Parse(id)];

            if (scheduler != null)
            {
                DateTime day = txtDay.SelectedDate.Value;
                day = day.AddHours(int.Parse(ddlRunHour.SelectedValue));

                scheduler.ForceJobsRun(day, false);
            }
        }

        protected void btnStopAll_Click(object sender, EventArgs e)
        {
            GlobalScheduler.StopAllSchedulers();
        }

        protected void btnRunOrphaned_Click(object sender, EventArgs e)
        {
            Button but = (Button)sender;
            string id = but.CommandArgument;
            NEXTEP.Gateway.Common.API.Scheduling.Schedulers.Scheduler scheduler = GlobalScheduler.GetSchedulers()?[int.Parse(id)];
            if (scheduler != null)
            {
                scheduler.ForceJobsRun(DateTime.Now, true);
            }
        }
    }
}