using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Log;
using System;
using System.Linq;

namespace NEXTEP.Gateway.Common.Refund
{
	public class RefundMessagingData
	{
		public int GaId { get; set; }
		public int GalId { get; set; }
		public int JobResultId { get; set; }
		public int TrxCnt { get; set; }
		public string CompanyIdentifier { get; set; }
		public string FName { get; set; }
		public string LName { get; set; }
		public string Email { get; set; }
		public string AcctNum { get; set; }
		public string Message { get; set; }
		public string SubjectType { get; set; }
		public string ReasonForFailure { get; set; }
		public decimal RefundAmt { get; set; }
		public decimal CurrentBal { get; set; }
		public GuestAccount GA { get; set; }
		public GuestAccountLocal GAL { get; set; }

		private void SendFullRefundEmail()
		{
			SubjectType = "fully";
			ReasonForFailure = string.Empty;

			SendSuccessRefundEmail();
		}
		private void SendPartialRefundEmail()
		{
			SubjectType = "partially";
			ReasonForFailure = "Couldn't fully refund the account. Please review logs and credit card logs.";

			SendSuccessRefundEmail();
			SendSupportEmail();
		}
		private void SendSuccessRefundEmail()
		{
			Message = $"We were able to {SubjectType} refund the account. A total of {RefundAmt:c}. The refund may take up to 5 business days to process, or longer.";
			SubjectType = "Sucessful";

			SendRefundEmail();
		}
		private void SendFailedRefundEmail()
		{
			SubjectType = "Failed";
			Message = "We were unable to refund the account.";

			SendRefundEmail();
			SendSupportEmail();
		}
		private void SendSupportEmail()
		{
			SubjectType = "Failed";
			Message = $"Failed refund attempt for: " +
						$"Guest Account [{GaId}], " +
						$"Email: [{Email}], " +
						$"The account has a current balance of [{CurrentBal:c}]. " +
						$"The total amount refunded for all transactions was [{RefundAmt:c}]. " +
						$"Refund failed with the message [{ReasonForFailure}]";

			Email = Properties.Settings.Default.NextepSupportEmail;
			FName = "NEXTEP";
			LName = "Support";

			SendRefundEmail();
		}
		private void SendRefundEmail()
		{
			string emailBody = Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.AutoRefund);
			string emailSubject = $"{SubjectType} Refund for Account [{FormatActNumber(AcctNum)}]";

			emailBody = emailBody.Replace("FNAME", FName);
			emailBody = emailBody.Replace("LNAME", LName);
			emailBody = emailBody.Replace("ACCOUNT_NUMBER", FormatActNumber(AcctNum));
			emailBody = emailBody.Replace("MESSAGE", Message);

			try
			{
				Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, Email, emailSubject, emailBody);
			}
			catch (Exception ex)
			{
				LogMessage(ex.Message);
				throw new Exception();
			}
		}
		private string FormatActNumber(string acctNum)
		{
			acctNum = acctNum.PadLeft(4, '0');
			acctNum = acctNum.Substring(acctNum.Length - 4);
			acctNum = acctNum.PadLeft(8, 'X');
			return acctNum;
		}
		
		private void LogBeforeActivity(string type)
		{
			string message = $"Submitting Activity record for [{type.ToUpper()}] refunding " +
							$"GALID [{GalId}], " +
							$"AcctNum [{AcctNum}], " +
							$"for the amount of [{RefundAmt:c}], " +
							$"from [{TrxCnt}] transaction(s). " +
							$"Current balance before activity record submitted is: [{CurrentBal}]. ";

			LogMessage(message);
		}
		private void LogAfterActivity()
		{
			CurrentBal = GAL.CallGetCurrentDecliningBalanceUsage(CompanyIdentifier, GalId);
			string message = $"AutoRefunding Job JobResultId [{JobResultId}], " +
							$"refunding GALID [{GalId}], " +
							$"AcctNum [{AcctNum}], " +
							$"for the amount of [{RefundAmt:c}], " +
							$"from [{TrxCnt}] transaction(s). " +
							$"Updated the GAL Current Balance to: [{CurrentBal}]";

			LogMessage(message);
		}
		private void SubmitGALActivity(string message)
		{
			GuestAccountLocalActivity.AddActivity(CompanyIdentifier, GalId, GuestAccountLocalActivityType.DecliningBalance_Refund, RefundAmt, message, ActivitySourceType.Portal, null, null, JobResultId);
		}
		private void LogMessage(string message)
		{
			Logger.Publish(Log.LogLevel.Informational, message);
		}

		public RefundMessagingData (string companyIdentifier, GALTransaction galTrx, int jobResultId)
		{
			GuestAccountLocal gal = GuestAccountLocal.GetById(companyIdentifier, galTrx.GalId);
			GuestAccount ga = GuestAccount.GetById(companyIdentifier, gal.GuestAccountId.ToString(), 0, false, false, false, string.Empty, string.Empty);

			GaId = ga.GuestAccountId;
			GalId = gal.GuestAccountLocalId;
			JobResultId = jobResultId;
			CompanyIdentifier = companyIdentifier;
			AcctNum = gal.AccountNumber;
			Email = ga.Email;
			FName = ga.FirstName;
			LName = ga.LastName;
			RefundAmt = galTrx.Transactions.Sum(trx => trx.ReturnAmount);
			TrxCnt = galTrx.Transactions.Count;
			CurrentBal = galTrx.CurrentBalance;
			GA = ga;
			GAL = gal;
		}

		public void SubmitFullRefund()
		{
			LogBeforeActivity("fully");
			SubmitGALActivity("Successfully refunded account.");
			LogAfterActivity();
			SendFullRefundEmail();
		}

		public void SubmitPartialRefund()
		{
			LogBeforeActivity("partially");
			SubmitGALActivity("Partially refunded account.");
			LogAfterActivity();
			SendPartialRefundEmail();
		}

		public void SubmitFailedRefund()
		{
			LogBeforeActivity("failed");
			SubmitGALActivity("Failed to refund account.");
			LogAfterActivity();
			SendFailedRefundEmail();
		}
	}
}
