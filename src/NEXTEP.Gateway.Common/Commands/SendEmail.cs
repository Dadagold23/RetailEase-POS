namespace NEXTEP.Gateway.Common.Commands
{
    class SendEmail : BaseCommand
    {
        public override void Parse()
        {
            string fromaddress = CommandXml.DocumentElement.GetAttribute("fromaddress");

            //hack... for now. force no reply
            fromaddress = NEXTEP.Gateway.Common.Properties.Settings.Default.Default_From_Email; // "noreply@nextepsystems.com";

            string toaddress = CommandXml.DocumentElement.GetAttribute("toaddress");

            string subject = CommandXml.DocumentElement.GetAttribute("subject");
            string body = CommandXml.DocumentElement.GetAttribute("body");

            Log.Logger.Publish(Log.LogLevel.Informational, $"SendEmail location {this.CompanyIdentifier}/{this.LocationIdentifier} to: {toaddress}, subject: {subject} ");
            NEXTEP.Gateway.Common.Utilities.Email.SendEmail(fromaddress, toaddress, subject, body);
        }
    }
}
