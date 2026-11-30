using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
namespace NEXTEP.Gateway.Web.MenuManagement.Preview
{

    /// <summary>
    /// Just a hacked copy of NEXTEP.POP.Server.Data.Promotion
    /// This does not read from the xml file, but rather from the items loaded in memory
    /// It also sets baseprice AND price, as the preview is using baseprice for it's display.
    /// </summary>
    public class Promotion
	{
        public struct AvailabilityStruct
        {
            public Guid Id { get; set; }
            public DateTime From { get; set; }
            public DateTime To { get; set; }
        }

        public struct PromotionStruct
        {
            public Guid Id { get; set; }
            public string Availability { get; set; }
            public string Pricing { get; set; }
            public string Amount { get; set; }
            public bool ShowOnReceipt { get; set; }
            public XmlNodeList Items { get; set; }
        }
        private XmlDocument _xml = null;
        public  Promotion(XmlDocument XML)
        {
            _xml = XML;
        }


		public  string FileName
		{
			get
			{
				return "promotions.xml";
			}
		}

		public  string RootNodeName
		{
			get
			{
				return "PROMOTIONS";
			}
		}

		protected  bool IsBackupRequired
		{
			get
			{
				return false;
			}
		}

        protected  string RecoveryAttribute
        {
            get
            {
                return "promotion";
            }
        }



        public  Dictionary<string, PromotionStruct> GetPromotions(DateTime menuTime)
        {
            //load up promotions and parse out individual valid promotions
            Dictionary<string, AvailabilityStruct> availabilityDict = new Dictionary<string, AvailabilityStruct>();
            Dictionary<string, PromotionStruct> promotionDict = new Dictionary<string, PromotionStruct>();
            if (_xml != null && _xml.DocumentElement != null)
            {
                foreach (XmlElement availabilityObject in _xml.DocumentElement.SelectNodes("AVAILABILITY"))
                {
                    AvailabilityStruct availabilityItem = new AvailabilityStruct();
                    availabilityItem.Id = new Guid(availabilityObject.GetAttribute("id"));
                    availabilityItem.From = DateTime.Parse(availabilityObject.GetAttribute("from"));
                    availabilityItem.To = DateTime.Parse(availabilityObject.GetAttribute("to"));
                    bool addAvailability = true;
                    if (!(DateTime.Compare(menuTime, availabilityItem.From) >= 0 && DateTime.Compare(menuTime, availabilityItem.To) < 0))
                    {
                        addAvailability = false;
                    }
                    if (!String.IsNullOrEmpty(availabilityObject.GetAttribute("usetimeofday")) && (availabilityObject.GetAttribute("usetimeofday").ToLower() == "true"))
                    {
                        if (String.IsNullOrEmpty(availabilityObject.GetAttribute("timeofdayfrom")) || String.IsNullOrEmpty(availabilityObject.GetAttribute("timeofdayto")))
                        {
                            addAvailability = false;
                        }
                        else
                        {
                            TimeSpan timeOfDayFrom = DateTime.Parse(availabilityObject.GetAttribute("timeofdayfrom")).TimeOfDay;
                            TimeSpan timeOfDayTo = DateTime.Parse(availabilityObject.GetAttribute("timeofdayto")).TimeOfDay;
                            TimeSpan currentTimeOfDay = menuTime.TimeOfDay;
                            if (currentTimeOfDay < timeOfDayFrom || timeOfDayTo <= currentTimeOfDay)
                            {
                                addAvailability = false;
                            }
                        }
                    }

                    switch (menuTime.DayOfWeek)
                    {
                        case DayOfWeek.Monday:
                            if (!(String.IsNullOrEmpty(availabilityObject.GetAttribute("monday"))))
                            {
                                if (availabilityObject.GetAttribute("monday").ToLower() != "true")
                                {
                                    addAvailability = false;
                                }
                            }
                            break;
                        case DayOfWeek.Tuesday:
                            if (!(String.IsNullOrEmpty(availabilityObject.GetAttribute("tuesday"))))
                            {
                                if (availabilityObject.GetAttribute("tuesday").ToLower() != "true")
                                {
                                    addAvailability = false;
                                }
                            }
                            break;
                        case DayOfWeek.Wednesday:
                            if (!(String.IsNullOrEmpty(availabilityObject.GetAttribute("wednesday"))))
                            {
                                if (availabilityObject.GetAttribute("wednesday").ToLower() != "true")
                                {
                                    addAvailability = false;
                                }
                            }
                            break;
                        case DayOfWeek.Thursday:
                            if (!(String.IsNullOrEmpty(availabilityObject.GetAttribute("thursday"))))
                            {
                                if (availabilityObject.GetAttribute("thursday").ToLower() != "true")
                                {
                                    addAvailability = false;
                                }
                            }
                            break;
                        case DayOfWeek.Friday:
                            if (!(String.IsNullOrEmpty(availabilityObject.GetAttribute("friday"))))
                            {
                                if (availabilityObject.GetAttribute("friday").ToLower() != "true")
                                {
                                    addAvailability = false;
                                }
                            }
                            break;
                        case DayOfWeek.Saturday:
                            if (!(String.IsNullOrEmpty(availabilityObject.GetAttribute("saturday"))))
                            {
                                if (availabilityObject.GetAttribute("saturday").ToLower() != "true")
                                {
                                    addAvailability = false;
                                }
                            }
                            break;
                        case DayOfWeek.Sunday:
                            if (!(String.IsNullOrEmpty(availabilityObject.GetAttribute("sunday"))))
                            {
                                if (availabilityObject.GetAttribute("sunday").ToLower() != "true")
                                {
                                    addAvailability = false;
                                }
                            }
                            break;
                    }

                    if (addAvailability)
                    {
                        availabilityDict.Add(availabilityObject.GetAttribute("name"), availabilityItem);
                    }
                }
                foreach (XmlElement promotionObject in _xml.DocumentElement.SelectNodes("PROMOTION"))
                {
                    PromotionStruct promotionItem = new PromotionStruct();
                    promotionItem.Availability = promotionObject.GetAttribute("availability");
                    bool disabled = (!(String.IsNullOrEmpty(promotionObject.GetAttribute("disabled"))) && (promotionObject.GetAttribute("disabled") == "true"));
                    if (availabilityDict.ContainsKey(promotionItem.Availability) && !disabled)
                    {
                        promotionItem.Id = new Guid(promotionObject.GetAttribute("id"));
                        promotionItem.Pricing = promotionObject.GetAttribute("pricing");
                        promotionItem.Amount = promotionObject.GetAttribute("amount");
                        promotionItem.ShowOnReceipt = (promotionObject.GetAttribute("showonreceipt") == "true");
                        promotionItem.Items = promotionObject.SelectNodes("ITEM");

                        // check for duplicate keys before adding to the dictionary
                        if (!promotionDict.ContainsKey(promotionObject.GetAttribute("id")))
                        {
                            promotionDict.Add(promotionObject.GetAttribute("id"), promotionItem);
                        }
                    }
                }
            }

            return promotionDict;
        }

	}
}