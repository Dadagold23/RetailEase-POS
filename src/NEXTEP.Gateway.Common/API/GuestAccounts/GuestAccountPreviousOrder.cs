using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountPreviousOrder
    {
        private List<string> _currentDayparts;
        private XmlDocument _completeOrderXml = null;
        private void AddGapoItemToPreviousOrder(GuestAccountPreviousOrderItem gapoItem, LocationPublishedItem publishedItem, string currentDevice)
        {
            bool isAdded = false;
            if (publishedItem != null && !isAdded && gapoItem.POSId == publishedItem.POSId && CheckDayPart(publishedItem) && CheckDeviceFilter(publishedItem, currentDevice))
            {
                if (GapoItemIsNotAlreadyInTheList(gapoItem))
                    GuestAccountPreviousOrderItems.Add(gapoItem);
            }
        }
        private bool GapoItemIsNotAlreadyInTheList(GuestAccountPreviousOrderItem gapoItem)
        {
            return GuestAccountPreviousOrderItems.Where(x => x == gapoItem).ToList().Count == 0;
        }
        private bool CheckDeviceFilter(LocationPublishedItem publishedItem, string currentDevice)
        {
            if (publishedItem.Devices == null || publishedItem.Devices.Count == 0)
                return true;

            return publishedItem.Devices.Contains(currentDevice);
        }
        private bool CheckDayPart(LocationPublishedItem publishedItem)
        {
            if (_currentDayparts == null || _currentDayparts.Count == 0)
            {
                return true;
            }
            return publishedItem.DayParts.Except(_currentDayparts).ToList().Count == 0;
        }
        private LocationPublishedItem GetMatchingPublishedMenuItem(List<LocationPublishedItem> publishedItems, XmlElement item)
        {
            return publishedItems.FirstOrDefault(x => x.POSId == item.GetAttribute("posid"));
        }

        public string OrderId { get; set; }
        public int OrderIntId { get; set; }
        public string OrderNumber { get; set; }
        public string CompleteOrder { get; set; }
        public DateTime OrderDateTime { get; set; }
        public List<GuestAccountPreviousOrderItem> GuestAccountPreviousOrderItems { get; set; }

        public void GetFilteredPreviousOrder(List<LocationPublishedItem> publishedItems, string currentDevice, List<string> currentDayparts)
        {
            _currentDayparts = currentDayparts;
            GuestAccountPreviousOrderItems = new List<GuestAccountPreviousOrderItem>();
            if (CompleteOrderXml != null)
            {
                foreach (XmlElement item in CompleteOrderXml.GetElementsByTagName("ITEM"))
                {
                    GuestAccountPreviousOrderItem gapoItem = new GuestAccountPreviousOrderItem(item);
                    if (!gapoItem.IsScanned && !gapoItem.IsWeighted && !gapoItem.IsAnOpenItem)
                    {
                        AddGapoItemToPreviousOrder(gapoItem, GetMatchingPublishedMenuItem(publishedItems, item), currentDevice);
                    }
                }
            }
            UpdateCompleteOrderXml();
        }

        public GuestAccountPreviousOrder(DataRow dr)
        {
            if (dr["OrderId"] != DBNull.Value)
            {
                OrderId = dr["OrderId"].ToString();
            }
            if (dr["OrderIntId"] != DBNull.Value)
            {
                OrderIntId = Convert.ToInt32(dr["OrderIntId"]);
            }
            if (dr["CompleteOrder"] != DBNull.Value)
            {
                CompleteOrder = dr["CompleteOrder"].ToString();
            }
            if (dr["OrderDateTime"] != DBNull.Value)
            {
                OrderDateTime = Convert.ToDateTime(dr["OrderDateTime"]);
            }
        }

        public GuestAccountPreviousOrder() { }

        public XmlDocument CompleteOrderXml
        {
            get
            {
                if (_completeOrderXml == null)
                {
                    if (!string.IsNullOrWhiteSpace(CompleteOrder))
                    {
                        _completeOrderXml = new XmlDocument();
                        _completeOrderXml.LoadXml(CompleteOrder);
                    }
                    else
                    {
                        return null;
                    }
                }

                return _completeOrderXml;            
            }
            set
            {
                _completeOrderXml = value;
            }
        }

        public void UpdateCompleteOrderXml()
        {
            if (OrderHasNoItems())
                return;

            CompleteOrderXml.SelectSingleNode("//ORDER").InnerXml = null;
            foreach(GuestAccountPreviousOrderItem item in GuestAccountPreviousOrderItems)
            {
                CompleteOrderXml.SelectSingleNode("//ORDER").InnerXml += item.ItemXml.OuterXml;
            }
        }

        public bool OrderHasNoItems()
        {
            if (GuestAccountPreviousOrderItems.Count == 0)
            {
                CompleteOrder = string.Empty;
                _completeOrderXml = null;
                return true;
            }
            return false;
        }

        public override bool Equals(object obj)
        {
            GuestAccountPreviousOrder order = (GuestAccountPreviousOrder)obj;

            bool isEqual = false;

            if (OrderId == order.OrderId &&
               OrderIntId == order.OrderIntId &&
               OrderNumber == order.OrderNumber &&
               CompleteOrder == order.CompleteOrder &&
               OrderDateTime == order.OrderDateTime &&
               GuestAccountPreviousOrderItems.Count == order.GuestAccountPreviousOrderItems.Count)
            {
                    isEqual = true;
            }

            return isEqual;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

    }
}
