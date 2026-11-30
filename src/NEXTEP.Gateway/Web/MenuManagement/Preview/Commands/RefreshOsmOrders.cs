using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class RefreshOsmOrders : XmlRequestCommand
    {
        public RefreshOsmOrders(XmlDocument xml)
            : base(xml)
        { }

        public override string Name
        {
            get
            {
                return "REFRESHOSMORDERS";
            }
        }


        protected override string Parse()
        {
            Random randomNumber = new Random();

            XElement result = new XElement("REFRESHOSMORDERSRESPONSE");
            XElement request = XElement.Parse(this._xml.OuterXml);

            //Default order count to 3 since we are hard coding 3 orders before the loop
            int orderCount = (request.Attribute("ordercount") != null) ? Int32.Parse(request.Attribute("ordercount").Value) : 3;
            string[] origins = { "Kiosk", "Pos", "NextepMobile" };
            string[] statuses = { "open", "started", "closed" };

            //origintext: Kiosk, Pos, NextepMobile
            //status: open, started, closed
            //timeremaing: 10
            //disabled: false
            //customer name: Customer
            //number: All must be unique and padded 01, 02, 03, etc

            result.Add(new XElement("ORDER",
                        new XAttribute("origintext", origins[0]),
                        new XAttribute("number", "01"),
                        new XAttribute("isopen", "true"),
                        new XAttribute("status", "open"),
                        new XAttribute("timeremaining", "10"),
                        new XAttribute("disabled", "")));

            result.Add(new XElement("ORDER",
                        new XAttribute("origintext", origins[1]),
                        new XAttribute("number", "02"),
                        new XAttribute("isopen", "true"),
                        new XAttribute("status", "started"),
                        new XAttribute("timeremaining", "10"),
                        new XAttribute("disabled", "")));

            result.Add(new XElement("ORDER",
                        new XAttribute("origintext", origins[2]),
                        new XAttribute("number", "03"),
                        new XAttribute("isopen", ""),
                        new XAttribute("status", "closed"),
                        new XAttribute("timeremaining", "10"),
                        new XAttribute("disabled", "")));

            for (int i = 4; i <= orderCount; i++)
            {
                int originIndex = randomNumber.Next(0, 2);
                int statusIndex = randomNumber.Next(0, 2);

                bool isOpen = (origins[originIndex] == "closed") ? false : true;

                result.Add(new XElement("ORDER",
                        new XAttribute("origintext", origins[originIndex]),
                        new XAttribute("origin", ""),
                        new XAttribute("number", i.ToString().PadLeft(2, '0')),
                        new XAttribute("isopen", isOpen),
                        new XAttribute("status", statuses[statusIndex]),
                        new XAttribute("timeremaining", "10"),
                        new XAttribute("disabled", "false")));
            }

            return result.ToString();
        }
    }
}