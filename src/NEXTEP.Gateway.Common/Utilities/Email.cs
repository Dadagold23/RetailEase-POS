using System;
using System.Net.Mail;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class Email
    {
        public Email() { }

        public static string DefaultFromEmail
        {
            get
            {
                return NEXTEP.Gateway.Common.Properties.Settings.Default.Default_From_Email;
            }
        }

        public static string WorkAuthorizationToEmail
        {
            get
            {
                return NEXTEP.Gateway.Common.Properties.Settings.Default.Work_Authorization_ToEmail;
            }
        }

        public static void EmailPassword(string userName, string password)
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress(DefaultFromEmail);
            message.To.Add(userName);
            message.Subject = "mynextep.net password recovery";
            message.Body = "Please return to mynextep.net and log in using the following information." + Environment.NewLine + "User Name: " + userName + Environment.NewLine + "Password: " + password;
            message.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Send(message);
            smtp.Dispose();

            Log.Logger.Publish(Log.LogLevel.Informational, "Password reset email sent using IP {0}; from: {1}", smtp.Host, DefaultFromEmail);
        }

        public static void SendEmail(string fromAddress, string toAddress, string subject, string body, string ccAddress, Attachment attachment)
        {
            try
            {
                toAddress = UpdateAddress(toAddress);
                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromAddress);
                message.To.Add(toAddress);
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = true;
                message.Priority = MailPriority.Normal;
                if (attachment != null)
                {
                    message.Attachments.Add(attachment);
                }
                if (ccAddress != null)
                {
                    message.CC.Add(new MailAddress(ccAddress));
                }
                SmtpClient smtp = new SmtpClient();
                smtp.Send(message);
                smtp.Dispose();
            }
            catch (Exception ex)
            {
                API.Logger.Publish(Log.LogLevel.Informational, "Email.SendEmail - unable to send email to address: " + (toAddress ?? "NULL") + ", with subject: " + (subject ?? "NULL"));
                API.Logger.Publish(ex);
            }
        }

        public static void SendEmail(string fromAddress, string toAddress, string subject, string body, int numAttachments, List<Attachment> attachments, string ccAddress = null)
        {

            try
            {
                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromAddress);
                if (toAddress.Contains(","))
                {
                    foreach (string address in toAddress.Split(','))
                    {
                        message.To.Add(new MailAddress(UpdateAddress(address.Trim())));
                    }
                }
                else
                {
                    message.To.Add(new MailAddress(UpdateAddress(toAddress)));
                }
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = true;
                message.Priority = MailPriority.Normal;
                if (numAttachments > 0)
                {
                    if (attachments != null && attachments.Count > 0)
                    {
                        foreach (Attachment attachment in attachments)
                        {
                            message.Attachments.Add(attachment);
                        }
                    }
                }
                if (ccAddress != null)
                {
                    message.CC.Add(new MailAddress(ccAddress));
                }
                SmtpClient smtp = new SmtpClient();
                smtp.Send(message);
                smtp.Dispose();
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("NEXTEP.Gateway.Common.Utilities.Email.SendEmail - sent email to: {0}, with subject: {1}", (toAddress ?? "NULL"), (subject ?? "NULL")));
            }
            catch (Exception ex)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("NEXTEP.Gateway.Common.Utilities.Email.SendEmail - unable to send email to: {0}, with subject: {1}", (toAddress ?? "NULL"), (subject ?? "NULL")));
                API.Logger.Publish(ex);
            }
        }

        public static string UpdateAddress(string toAddress)
        {
            if (toAddress.EndsWith("@nextepsystems.com"))
            {
                toAddress = toAddress.Replace("@nextepsystems.com", "@sicom.com");
            }
            return toAddress;
        }

        public static void SendEmail(string fromAddress, string toAddress, string subject, string body, string ccAddress)
        {
            SendEmail(fromAddress, toAddress, subject, body, ccAddress, null);
        }

        public static void SendEmail(string fromAddress, string toAddress, string subject, string body)
        {
            SendEmail(fromAddress, toAddress, subject, body, null, null);
        }
    }
}
