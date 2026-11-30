using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;
using NEXTEP.Gateway.Common.Refund;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
	public class AutoRefundJob : ScheduleJob
	{
		private IEnumerable<Company> GetKioskDBCompaniesList(Dictionary<string, Company> companies)
		{
			return companies.Values.Where(x => Modules.GetDataBaseTypeByCompanyIdentifier(x.CompanyIdentifier) == Modules.DataBaseType.Kiosk);
		}
		private void ProcessAutoRefundsForGal(Company company, ScheduleJobResult jobResult, string customerId, AutoRefund refund)
		{
			Parallel.ForEach(refund.GALTransactions, (galTrx) =>
			{
				if (galTrx.Transactions.Count > 0)
				{
					foreach (TransactionData trx in galTrx.Transactions)
					{
						ProcessAutoRefundCommand(company, jobResult, customerId, trx);
					}

					UpdateAccountsAndLogs(company, jobResult, galTrx);
				}
			});
		}
		private void ProcessAutoRefundCommand(Company company, ScheduleJobResult jobResult, string customerId, TransactionData trx)
		{
			Locations loc = Locations.GetLocation(company.CompanyId, trx.LocationNumber);
			string themeid = loc.Theme.ThemeName;

			StringBuilder sb = new StringBuilder();
			XmlWriterSettings settings = new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			};

			XmlWriter writer = XmlWriter.Create(sb, settings);
			WriteCommand(jobResult, trx, writer);
			writer.Close();

			LogMessage("Sending command to Licensing to perform Auto-Refund");
			LogMessage(sb.ToString());
			string commandResult = Common.Utilities.LicensingUtility.SendCommand(customerId, trx.LocationNumber, themeid, sb.ToString(), returnString: true);

			if (!string.IsNullOrWhiteSpace(commandResult))
			{
				LogCommandResult(trx, commandResult);
			}
			else
			{
				throw new AutoRefundJobException("Error: Command Result for PROCESSREFUND was null or whitespace.");
			}
		}
		private void UpdateAccountsAndLogs(Company company, ScheduleJobResult jobResult, GALTransaction galTrx)
		{
			RefundMessagingData messaging = new RefundMessagingData(company.CompanyIdentifier, galTrx, jobResult.ScheduleJobResultId);

			if (galTrx.IsFullyRefunded && galTrx.AllSucessfulTrx)
			{
				messaging.SubmitFullRefund();
			}
			else if (!galTrx.IsFullyRefunded && !galTrx.AllFailedTrx)
			{
				messaging.SubmitPartialRefund();
			}
			else if (galTrx.AllFailedTrx || galTrx.Transactions.Count <= 0)
			{
				messaging.SubmitFailedRefund();
			}
			else
			{
				LogMessage($"AutoRefunding job ResultId: [{messaging.JobResultId}] has met a unexpected condition for GALID [{messaging.GalId}]. Throwing error.");
				throw new AutoRefundJobException();
			}
		}

		private string FormatTime(System.Diagnostics.Stopwatch watch)
		{
			return string.Format("{0:00}:{1:00}:{2:00}.{3:00}",
									watch.Elapsed.Hours,
									watch.Elapsed.Minutes,
									watch.Elapsed.Seconds,
									watch.Elapsed.Milliseconds / 10);
		}
		private void WriteCommand(ScheduleJobResult jobResult, TransactionData trx, XmlWriter writer)
		{
			writer.WriteStartElement("PROCESSREFUND");
			writer.WriteAttributeString("isautorefund", "true");
			writer.WriteAttributeString("jobresultid", jobResult.ScheduleJobResultId.ToString());

			writer.WriteStartElement("TRANSACTION");
			writer.WriteAttributeString("GuestAccountLocalId", trx.GalID.ToString());
			writer.WriteAttributeString("Amount", trx.Amount.ToString());
			writer.WriteAttributeString("ReturnAmount", trx.ReturnAmount.ToString());
			writer.WriteAttributeString("MerchantId", trx.MerchantId);
			writer.WriteAttributeString("LocationId", trx.LocationId.ToString());
			writer.WriteAttributeString("LocationNumber", trx.LocationNumber);
			writer.WriteAttributeString("CardNumber", trx.CardNumber);
			writer.WriteAttributeString("ExpMonth", trx.ExpMonth);
			writer.WriteAttributeString("ExpYear", trx.ExpYear);
			writer.WriteAttributeString("CardType", trx.CardType);
			writer.WriteAttributeString("TransactionId", trx.Id);
			writer.WriteAttributeString("LocalTypeId", trx.LocalTypeId.ToString());
			writer.WriteAttributeString("TransactionType", trx.TransactionType);
			writer.WriteAttributeString("CreditCardLogId", trx.CreditCardLogId.ToString());
			writer.WriteAttributeString("LocationInsertDate", trx.LocationInsertDate.ToString());
			writer.WriteAttributeString("SystemLogTime", trx.SystemLogTime.ToString());
			writer.WriteAttributeString("LastResetAmount", trx.LastResetAmount.ToString());
			writer.WriteEndElement();

			writer.WriteEndElement();
		}
		private void LogCommandResult(TransactionData trx, string commandResult)
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(commandResult);

			try
			{
				XmlNode resultXml = doc.DocumentElement.SelectSingleNode("/RESULT/IORDERFASTRESPONSE/RESPONSE/PROCESSREFUNDRESULT");
				bool success = resultXml.Attributes["success"].Value == "true";
				string message = resultXml.Attributes["message"].Value;
				Guid logId = new Guid(resultXml.Attributes["cclogid"].Value);
				int galid = int.Parse(resultXml.Attributes["galid"].Value);
				trx.ReturnAmount = decimal.Parse(resultXml.Attributes["refundamt"].Value);
				decimal trxAmt = decimal.Parse(resultXml.Attributes["trxamt"].Value);
				string lastFour = resultXml.Attributes["lastfour"].Value;

				trx.SuccessfulTrx = Tuple.Create(success, message, logId);

				if (success && galid == trx.GalID)
				{
					LogMessage($"Successfully sent refund for transaction to the payment processor. " +
							   $"Command Message [{message}]. " +
							   $"GALID [{galid}], " +
							   $"amount refunded was [{trx.ReturnAmount}]. " +
							   $"Transaction total was [{(trxAmt - trx.ReturnAmount == 0 ? "FULLY" : "PARTIALLY")}] refunded. " +
							   $"CC LogId [{logId}] for " +
							   $"CC with Last Four ({lastFour}).");
				}
				else if (!success)
				{
					LogMessage($"Refunding transaction for GALID [{galid}] encountered a processor error.");
				}
				else
				{
					LogMessage($"Refunding transaction for GALID [{galid}] encountered a processor error.");
					throw new AutoRefundJobException();
				}
			}
			catch(Exception ex)
			{
				LogMessage(ex.Message);
			}
		}
		private void LogMessage(string message)
		{
			Logger.Publish(Log.LogLevel.Informational, message);
		}

		public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
		{
			LogMessage($"Starting AutoRefunding Job.");
			System.Diagnostics.Stopwatch jobWatch = new System.Diagnostics.Stopwatch();
			jobWatch.Start();

			ScheduleJobResult jobResult = new ScheduleJobResult(ScheduleJobId, ScheduleJobResultId);
			Dictionary<string, Company> companies = Company.GetAllCompaniesAsObjects();

			Parallel.ForEach(GetKioskDBCompaniesList(companies), company =>
			{
				LogMessage($"Starting AutoRefunding Process for [{company.CompanyIdentifier}]");
				
				System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
				watch.Start();

				try
				{
					string customerId = company.CompanyIdentifier;
					AutoRefund refund = new AutoRefund(customerId, new GuestAccountLocal());
					refund.CollectCloseAcctTrxData();

					if (string.IsNullOrWhiteSpace(refund.ErrorMessage))
					{
						LogMessage(refund.Message);
						ProcessAutoRefundsForGal(company, jobResult, customerId, refund);
					}
					else
					{
						LogMessage(refund.ErrorMessage);
					}
				}
				catch(Exception ex)
				{
					LogMessage(ex.Message);
				}
				finally
				{
					watch.Stop();
					LogMessage($"Completed AutoRefunding Process for [{company.CompanyIdentifier}]. Elapsed time: [{FormatTime(watch)}].");
				}
			});

			jobWatch.Stop();
			LogMessage($"Completed AutoRefunding Job. Job Result ID [{jobResult.ScheduleJobResultId}]. Elapsed time: [{FormatTime(jobWatch)}].");

			jobResult.Result = ResultType.Success;
			return jobResult;
		}

		private class AutoRefundJobException : Exception
		{
			public AutoRefundJobException() : base() { }
			public AutoRefundJobException(string message) : base(message) { }
		}
	}
}
