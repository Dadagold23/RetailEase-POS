using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Xml;
using System.IO;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public sealed class CommandFactory
    {
        private static Dictionary<string, Type> commands;

        static CommandFactory()
        {
            commands = new Dictionary<string, Type>();
            commands.Add("CANCELORDER", typeof(CancelOrder));
            commands.Add("CALCULATETOTAL", typeof(CalculateTotal));
            commands.Add("COMPLETEORDER", typeof(CompleteOrder));
            commands.Add("CUSTOMERDISPLAY", typeof(CustomerDisplay));
            commands.Add("GETSTATES", typeof(GetStates));
            commands.Add("GETUPDATE", typeof(GetUpdate));
            commands.Add("WRITETOLOG", typeof(WriteToLog));
            commands.Add("KIOSKSTATUS", typeof(KioskStatus)); // updated for UX
            commands.Add("LOADMENU", typeof(LoadMenu));
            commands.Add("LOCATIONSTATUS", typeof(LocationStatus));
            commands.Add("LOCATIONTHEME", typeof(LocationTheme));
            commands.Add("LOGIN", typeof(Login));
            commands.Add("MENUBOARDUPDATED", typeof(MenuBoardUpdated));
            commands.Add("REQUESTLOYALTYSETTINGS", typeof(RequestLoyaltySettings));
            commands.Add("UPDATEORDERTYPE", typeof(UpdateOrderType));

            // Added for UX
            commands.Add("PREAMBLE", typeof(Preamble));
            commands.Add("CREATEORDER", typeof(CreateOrder));
            commands.Add("ADDTOORDER", typeof(AddToOrder));
            commands.Add("UPDATEQUANTITY", typeof(UpdateQuantity));
            commands.Add("SUBSTITUTEMODIFIER", typeof(SubstituteModifier));
            commands.Add("CONSOLIDATEORDER", typeof(ConsolidateOrder));
            commands.Add("REMOVEFROMORDER", typeof(RemoveFromOrder));
            commands.Add("REQUESTPREVIOUSORDERS", typeof(RequestPreviousOrders));

            // Added for UX Simulation
            commands.Add("ADDTENDER", typeof(AddTender));
            commands.Add("PROCESSORDER", typeof(ProcessOrder));

            // Added for UX DMD OSMs
            commands.Add("REFRESHOSMORDERS", typeof(RefreshOsmOrders));
        }

        public static XmlRequestCommand GetCommand(string xml)
        {
            try
            {
                // it is possible to receive a message of length zero because Ping messages are just '\0'.
                if (xml.Length > 0)
                {
                    XmlTextReader reader = new XmlTextReader(new StringReader(xml));
                    reader.WhitespaceHandling = WhitespaceHandling.None;

                    reader.MoveToContent();
                    string cmdName = reader.LocalName;

                    if (commands.ContainsKey(cmdName))
                    {
                        Type cmdType = (Type)commands[cmdName];
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(xml);
                        return (XmlRequestCommand)Activator.CreateInstance(cmdType, new object[] { xmlDoc });
                    }
                    else
                    {
                        Log.Logger.Publish( NEXTEP.Log.LogLevel.Informational, string.Format("CommandFactory.GetCommand() - {0} is an unknown command.", cmdName));
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
               Common.API.Logger.Publish(e);
                return null;
            }
        }
    }
}
