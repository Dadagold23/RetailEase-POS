using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    public class CommandFactory
    {

        private static Dictionary<string, Type> _commands;

        static CommandFactory()
        {
            _commands = new Dictionary<string, Type>();
            LoadCommands();
        }

        private static void LoadCommands()
        {
            _commands.Add("LOCATIONSTATUS", typeof(LocationStatus));
            _commands.Add("SAVEITEMS", typeof(SaveItems));
            _commands.Add("SAVECOMBOS", typeof(SaveCombos));
            _commands.Add("PROCESSORDER", typeof(ProcessOrder));
            _commands.Add("PROCESSCLOCKINOUTLOG", typeof(ProcessClockInOutLog));
            _commands.Add("PROCESSDRIVERLOG", typeof(ProcessDriverLog));
            _commands.Add("SAVEADMINRESPONSE", typeof(SaveAdminResponse));
            _commands.Add("SAVECONFIGXMLRESPONSE", typeof(SaveConfigXmlResponse));

			_commands.Add("PUBLISHITEMRESPONSE", typeof(PublishItemResponse));
            _commands.Add("SYSTEMPUBLISHCOMPLETERESPONSE", typeof(SystemPublishCompleteResponse));

            _commands.Add("PROCESSITEMUPDATES", typeof(ProcessItemUpdates));
            _commands.Add("REQUESTINVENTORY", typeof(RequestInventory));
            _commands.Add("REQUESTLOCATIONINFO", typeof(RequestLocationInfo));
            _commands.Add("REQUESTLOCATIONXML", typeof(RequestLocationXml));

            _commands.Add("MYNEXTEPGETUSER", typeof(MyNextepGetUser));
            _commands.Add("MYNEXTEPUPDATEUSER", typeof(MyNextepUpdateUser));
            _commands.Add("MYNEXTEPVALIDATEUSER", typeof(MyNextepValidateUser));
            _commands.Add("REQUESTPREVIOUSORDERS", typeof(RequestPreviousOrders));

            _commands.Add("REQUESTITEMS", typeof(RequestItems));
            _commands.Add("SAVECONFIGURATION", typeof(SaveConfiguration));
            _commands.Add("SAVETMPROFILE", typeof(SaveTransactionManagerProfile));
            _commands.Add("MYNEXTEPGETEMPLOYEE", typeof(MyNextepGetEmployee));

			_commands.Add("MIGRATEDELIUSERS", typeof(MigrateDeliUsers));

            _commands.Add("IMPORTITEMS", typeof(ImportItems));
            _commands.Add("PROCESSPOSORDER", typeof(ProcessPOSOrder));
            _commands.Add("REQUESTORDERSTATUS", typeof(RequestOrderStatus));
            _commands.Add("SPECIALSINQUIRY", typeof(SpecialsInquiry));



            _commands.Add("REQUESTTRAININGVIDEOS", typeof(RequestTrainingVideos));
            _commands.Add("SENDEMAIL", typeof(SendEmail));
            _commands.Add("SENDSMS", typeof(SendSMS));
            _commands.Add("WRITECASHUPDATE", typeof(WriteCashUpdate));
            _commands.Add("WRITEIMPRESSIONS", typeof(WriteImpressions));
            _commands.Add("WRITELOCATIONAUDIT", typeof(WriteLocationAudit));
            _commands.Add("WRITELOCATIONEVENTS", typeof(WriteLocationEvents));

            _commands.Add("WRITEMSRSTATS", typeof(WriteMSRStats));
            _commands.Add("WRITEORDERTIME", typeof(WriteOrderTime));
            _commands.Add("UPDATEORDERSTATUS", typeof(UpdateOrderMaster));
            _commands.Add("PROCESSMERGEDFILE", typeof(ProcessMergedFile));

            _commands.Add("REQUESTLOCALREPORTDATA", typeof(RequestLocalReportData));
            _commands.Add("PROCESSDRAWERLOG", typeof(ProcessDrawerLog));

            _commands.Add("GETITEMS", typeof(GetItems));
            _commands.Add("REQUESTTRANSACTIONTYPESUMMARY", typeof(RequestTransactionTypeSummary));
            _commands.Add("CALCULATETOTALS", typeof(CalculateTotals));

            _commands.Add("WRITELOCATIONUSERS", typeof(WriteLocationUsers));

            _commands.Add("VALIDATECOUPON", typeof(ValidateCoupon));

            _commands.Add("PROCESSLOGINOUTLOG", typeof(ProcessLogInOutLog));
            _commands.Add("PROCESSOFFLINEORDER", typeof(ProcessOfflineOrder));

            _commands.Add("ITEMLOOKUP", typeof(ItemLookup));
            _commands.Add("ITEMREMOVED", typeof(ItemRemoved));

            _commands.Add("REQUESTLOCATIONLICENSE", typeof(RequestLocationLicense));

            _commands.Add("BUTTONTRACKING", typeof(ButtonTracking));
            _commands.Add("REQUESTSYSTEMRESTORE", typeof(RequestSystemRestore));
            _commands.Add("SYSTEMDIAGNOSTICS", typeof(SystemDiagnostics));
            _commands.Add("PROCESSLOGBOOK", typeof(ProcessLogbook));

            _commands.Add("REQUESTGUESTORDERS", typeof(RequestGuestOrders));

            _commands.Add("ACCOUNTLOOKUP", typeof(AccountLookup));
            _commands.Add("ACTIVATEACCOUNT", typeof(ActivateAccount));
            _commands.Add("REFUNDLOYALTY", typeof(RefundLoyalty));
            _commands.Add("PROCESSOFFLINEDEVICE", typeof(ProcessOfflineDevice));
            _commands.Add("VOIDGENERICTENDER", typeof(VoidGenericTender));
            _commands.Add("RESETLOCATIONCACHE", typeof(ResetLocationCache));
            _commands.Add("CHARGEABLEACCOUNTLOOKUP", typeof(ChargeableAccountLookup));
            _commands.Add("GETORDERTYPES", typeof(GetOrderTypes));
            _commands.Add("WEBHOOKTOKENCREATE", typeof(WebHookTokenCreate));
            _commands.Add("ROAMINGORDERSTATUS", typeof(RoamingOrderStatus));
            _commands.Add("TIMESLOTLOOKUP", typeof(TimeSlotLookup));
            _commands.Add("RUNENDOFDAY", typeof(RunEndOfDay));

            _commands.Add("SAVEFILE", typeof(SaveFile));
            _commands.Add("PUSHNOTIFICATION", typeof(PushNotification));
        }

        public static CommandResult ExecuteCommand(string customerId, string locationId, string themeId, string commandXml)
        {
            //grab the command from the factory and execute
            XmlDocument cmdXml = new XmlDocument();
            cmdXml.LoadXml(commandXml);
            string cmdName = cmdXml.DocumentElement.LocalName;

            if (_commands.ContainsKey(cmdName))
            {
                Type cmdType = (Type)_commands[cmdName];
                BaseCommand cmd = (BaseCommand)Activator.CreateInstance(cmdType);
                cmd.Init(customerId, locationId, themeId, commandXml);
                cmd.Parse();
                return cmd.GetCommandResult();
            }
            else
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Command not found: " + cmdName);
            }

            return null;
        }
    }
}
