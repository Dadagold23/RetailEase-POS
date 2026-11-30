using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.NextepForms
{
	public partial class WorkAuthorization : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!Page.IsPostBack)
			{
				ddlCustomer.DataSource = Company.GetAllCompanies();
				ddlCustomer.DataValueField = "CompanyId";
				ddlCustomer.DataTextField = "Name";
				ddlCustomer.DataBind();

				waDate.SelectedDate = DateTime.Now;
				txtSubmitBy.Text = string.Format("{0} {1}", CurrentUser.FirstName, CurrentUser.LastName);
			}
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{

		}
		protected override NEXTEP.Gateway.Common.Enumerations.Permissions RequiredPermissionForView
		{
			get
			{
				return Common.Enumerations.Permissions.WorkAuthorizationForm_Access;
			}
		}

		protected string checkShipping()
		{
			if (chkShippingYes.Checked)
			{
				return "Yes";
			}
			else
			{
				return "No";
			}
		}

		protected string checkTravel()
		{
			if (chkTravelYes.Checked)
			{
				return "Yes";
			}
			else
			{
				return "No";
			}

		}

		protected string checkService()
		{
			if (chkServiceYes.Checked)
			{
				return "Yes";
			}
			else
			{
				return "No";
			}

		}

		protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ddlLocation.Items.Clear();
				List<Locations> companylocations = Locations.GetAllLocationsForCompany(Company.GetCompany(ddlCustomer.SelectedValue));

				companylocations.Sort(delegate(Locations l1, Locations l2)
				{ 
					return l1.Name.CompareTo(l2.Name); 
				});

				ddlLocation.DataSource = companylocations;
				ddlLocation.DataTextField = "Name";
				ddlLocation.DataValueField = "LocationIdentifier";
				ddlLocation.Items.Add("");
				ddlLocation.DataBind();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			double dHours;
			try
			{
				if (!double.TryParse(txtHours.Text, out dHours))
				{
					AddNotificationError("Please enter hours in a correct number format!");
					return;
				}

				string EmailTo = NEXTEP.Gateway.Common.Utilities.Email.WorkAuthorizationToEmail;

				if (string.IsNullOrEmpty(EmailTo))
				{
					AddNotificationError("No Recipient for Email!");
					return;
				}

				Locations selectedLocation = Locations.GetLocation(ddlCustomer.SelectedValue, ddlLocation.SelectedValue);

				int workAuthId = WorkAuthorizationLog(new Guid(ddlCustomer.SelectedValue), new Guid(selectedLocation.LocationId), TxtRMANum.Text, dHours.ToString(), new Guid(UserId), EmailTo, waDate.SelectedDate.ToString(),
											txtSubmitBy.Text, txtContactPersonInfo.Text, txtDescriptionOfWork.Text, txtHardwareNeeded.Text, chkShippingYes.Checked, chkTravelYes.Checked, txtSoftwareNeeded.Text,
											chkServiceYes.Checked, ddlTypeOfService.SelectedValue, ddlTypeofWorkAuthorization.SelectedValue, txtSpecialTerms.Text);

				if (workAuthId != 0)
				{

					MailMessage mMailMessage = new MailMessage();
					mMailMessage.From = new MailAddress(Server.HtmlEncode(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail));


					string[] emails = EmailTo.Split(',');

					foreach (string em in emails)
					{
						mMailMessage.To.Add(new MailAddress(em));
					}

					
					mMailMessage.Subject = string.Format("WA-{0}-{1:00000}", ddlLocation.SelectedValue, workAuthId);


					string[] messageBody = new string[17];
					messageBody[0] = string.Format("WA-{0}-{1:00000}", ddlLocation.SelectedValue, workAuthId);
					messageBody[1] = waDate.SelectedDate.Value.ToShortDateString();
					messageBody[2] = txtSubmitBy.Text;
					messageBody[3] = ddlCustomer.SelectedItem.Text;
					messageBody[4] = ddlLocation.SelectedValue;
                    messageBody[5] = TxtRMANum.Text;
					messageBody[6] = txtContactPersonInfo.Text;
					messageBody[7] = txtDescriptionOfWork.Text;
					messageBody[8] = txtHardwareNeeded.Text;
					messageBody[9] = checkShipping();
					messageBody[10] = checkTravel();
					messageBody[11] = txtSoftwareNeeded.Text;
					messageBody[12] = checkService();
					messageBody[13] = dHours.ToString();
					messageBody[14] = ddlTypeOfService.SelectedValue;
					messageBody[15] = ddlTypeofWorkAuthorization.SelectedValue;
					messageBody[16] = txtSpecialTerms.Text;

					string emailTemplate = Common.Utilities.EmailTemplateManager.GetTemplate(Common.Utilities.EmailTemplate.WorkAuthorizationForm).ToString();

					mMailMessage.Body = string.Format(emailTemplate, messageBody);

					mMailMessage.IsBodyHtml = true;
					SmtpClient mSmtpClient = new SmtpClient();

					mSmtpClient.Send(mMailMessage);
                    mSmtpClient.Dispose();


                    formpnl.Visible = false;
					donePnl.Visible = true;
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		public int WorkAuthorizationLog(Guid CompanyId, Guid LocationId, string RMANumber, string Hours, Guid UserId, string SendTo, string SubmitDate,
													string SubmitBy, string ContactPersonInfo, string DescriptionOfWork, string HardwareNeeded,
													 bool shipping, bool travel, string softwareNeeded, bool needservice, string typeOfService,
													string typeOfWorkAuthorization, string specialTerms)
		{

			SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
			try
			{
				SqlParameter[] prm = new SqlParameter[19];

				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = CompanyId;

				prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[1].Value = LocationId;

				prm[2] = new SqlParameter("@Hours", SqlDbType.VarChar);
				prm[2].Value = Hours;

				prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[3].Value = UserId;
				
				prm[4] = new SqlParameter("@SendTo", SqlDbType.VarChar);
				prm[4].Value = SendTo;

				prm[5] = new SqlParameter("@SubmitDate", SqlDbType.Date);
				prm[5].Value = SubmitDate;

				prm[6] = new SqlParameter("@SubmitBy", SqlDbType.VarChar);
				prm[6].Value = SubmitBy;

				prm[7] = new SqlParameter("@ContactPersonInfo", SqlDbType.VarChar);
				prm[7].Value = ContactPersonInfo;

				prm[8] = new SqlParameter("@DescriptionOfWork", SqlDbType.VarChar);
				prm[8].Value = DescriptionOfWork;

				prm[9] = new SqlParameter("@HardwareNeeded", SqlDbType.VarChar);
				prm[9].Value = HardwareNeeded;

				prm[10] = new SqlParameter("@ShippingNeeded", SqlDbType.Bit);
				prm[10].Value = shipping;

				prm[11] = new SqlParameter("@TravelNeeded", SqlDbType.Bit);
				prm[11].Value = travel;

				prm[12] = new SqlParameter("@SoftwareNeeded", SqlDbType.VarChar);
				prm[12].Value = softwareNeeded;

				prm[13] = new SqlParameter("@ServiceNeeded", SqlDbType.Bit);
				prm[13].Value = needservice;

				prm[14] = new SqlParameter("@typeOfService", SqlDbType.VarChar);
				prm[14].Value = typeOfService;

				prm[15] = new SqlParameter("@typeOfWorkAuthorization", SqlDbType.VarChar);
				prm[15].Value = typeOfWorkAuthorization;

				prm[16] = new SqlParameter("@specialTerms", SqlDbType.VarChar);
				prm[16].Value = specialTerms;


				prm[17] = new SqlParameter("@TimeStamp", SqlDbType.DateTime);
				prm[17].Value = DateTime.Now;

                prm[18] = new SqlParameter("@RMANumber", SqlDbType.VarChar);
                prm[18].Value = RMANumber;

				int workAuthId = (int)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "WorkAuthorization_Log", prm);
				return workAuthId;

			}
			catch (Exception ex)
			{
				HandleException(ex);
				return 0;
			}
			finally
			{
				sqlConn.Close();
			}

		}
	}
}