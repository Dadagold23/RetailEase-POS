using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class SuperRewardAccrual
    {
        public SuperRewardsData Data { get; set; }
        public SuperRewardAccrual(SuperRewardsData data)
        {
            Data = data;
        }
        public decimal CalculateAccruedPoints()
        {
            decimal accruedPoints = 0;
            List<XElement> pointOffers = Data.ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.PointsEarned).ToString()).ToList();
            List<XElement> multiplierOffers = Data.ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.PointsMultiplier).ToString()).ToList();
            List<XElement> specificPointOffers = Data.ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.SpecificPoints).ToString()).ToList();
            List<XElement> multiItemPurchases = Data.ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.MultiItemPurchase).ToString()).ToList();
            List<XElement> pointByItemOffers = Data.ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.PointsByItemAccrual).ToString()).ToList();
            Log.Logger.Publish(Log.LogLevel.Debug, "Super Rewards Program - Rewards Accrual or Reversal for Guest Account Local ID: " + Data.GuestAccountLocalId + " and orderIntId: " + Data.OrderIntId);
            XmlElement completeOrderXml = Data.OrderXml.SelectSingleNode("COMPLETEORDER") as XmlElement;
            XmlDocument originalOrder = new XmlDocument();
            if (completeOrderXml == null)
            {
                completeOrderXml = Data.OrderXml;
            }
            string locationId = string.Empty;
            DateTime orderDateTime;
            if (Data.IsReversal)
            {
                string originalOrderId = string.Empty;
                if (Data.OrderXml.Attributes["refund-order-id"] != null)
                {
                    originalOrderId = Data.OrderXml.Attributes["refund-order-id"].Value;
                }
                else
                {
                    originalOrderId = Data.OrderXml.Attributes["void-order-id"].Value;
                }
                //Get original Order from DB and get OrderDateTime.  orderXml only has dateTime of refund order, and not the order being refunded.
                string orderXML = OrderManagement.GetCompleteOrderXml(Data.CompanyCode, originalOrderId);
                originalOrder.LoadXml(orderXML);
                locationId = originalOrder.DocumentElement.GetAttribute("locationid");
                orderDateTime = DateTime.Parse(originalOrder.DocumentElement.SelectSingleNode("ORDER/ITEM").Attributes["createdate"].Value);
            }
            else
            {
                locationId = completeOrderXml.GetAttribute("locationid");
                orderDateTime = DateTime.Parse(Data.OrderXml.GetAttribute("order-datetime").ToString());
            }
            LocationSpecificRewards lsp = new LocationSpecificRewards(Data.GuestAccountLocalId, pointOffers, locationId);
            decimal pointsPerDollar = lsp.LocationPointsPerDollar();
            decimal locationMultiplier = lsp.LocationMultiplierForOrderTime(multiplierOffers, orderDateTime); //only will return if there is not an ID on the setting.
            XmlNodeList orderItems = null;
            if (Data.IsReversal)
            {
                //orderItems = .SelectNodes("ORDERITEM");
                if (completeOrderXml.Name == "ORDER")
                {
                    orderItems = originalOrder.SelectNodes("COMPLETEORDER/ORDER/ITEM");
                }
                else
                {
                    //orderItems = originalOrder.SelectNodes("COMPLETEORDER/ORDER/ITEM");
                    XmlNodeList refundItems = completeOrderXml.SelectNodes("REFUNDORDER/REFUNDORDERITEM");
                    XmlNodeList originalOrderItems = originalOrder.SelectNodes("COMPLETEORDER/ORDER/ITEM");
                    XmlDocument temp = new XmlDocument();
                    temp.LoadXml("<TempDocument />");
                    for (int i = 0; i < refundItems.Count; i++)
                    {
                        XElement refundItem = XElement.Parse(refundItems[i].OuterXml);
                        string quantity = refundItem.Attribute("refundquantity").Value;
                        string refundedOrderItemId = refundItem.Attribute("refundedorderitemid").Value;
                        XmlNode tempNode = originalOrder.SelectSingleNode("COMPLETEORDER/ORDER/ITEM[@uniqueorderitemid = '" + refundedOrderItemId + "']");
                        if (tempNode != null)
                        {
                            tempNode.Attributes["quantity"].Value = quantity.Replace("-", "");
                            tempNode = temp.ImportNode(tempNode, true);
                            temp.DocumentElement.AppendChild(tempNode);
                        }
                    }
                    orderItems = temp.SelectNodes("//ITEM");
                }
            }
            else
            {
                if (completeOrderXml.Name == "ORDER")
                {
                    orderItems = Data.OrderXml.SelectNodes("./ITEM");
                }
                else
                {
                    orderItems = Data.OrderXml.SelectNodes("COMPLETEORDER/ORDER/ITEM");
                }
            }
            if (orderItems != null)
            {
                foreach (XmlElement orderItem in orderItems)
                {
                    ItemSpecificRewards itemRewards = new ItemSpecificRewards();
                    decimal itemPoints = 0;
                    MultiPurchaseSettings multiSettings = new MultiPurchaseSettings();
                    //First check if the item has a specific point value attached.
                    if (specificPointOffers.Count > 0)
                    {
                        decimal specificPoints = itemRewards.ItemSpecificPoints(Data.GuestAccountLocalId, specificPointOffers, XElement.Parse(orderItem.OuterXml), locationId, orderDateTime);
                        decimal quantity = decimal.Parse(orderItem.GetAttribute("quantity"));

                        if (specificPoints > 0)
                        {
                            itemPoints = specificPoints * quantity;
                        }
                    }
                    if (multiItemPurchases.Count > 0)
                    {
                        multiSettings = multiSettings.GetMultiItemPurchaseExlusion(Data.GuestAccountLocalId, multiItemPurchases, XElement.Parse(orderItem.OuterXml), locationId, orderDateTime);
                        foreach (XElement multiItem in multiItemPurchases)
                        {
                            string id = multiItem.Attribute("id").Value;
                            XElement attribute = XElement.Parse(orderItem.OuterXml).Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                            if (attribute != null && Data.CommitAccrual)
                            {
                                int quantity = int.Parse(orderItem.GetAttribute("quantity"));
                                GuestAccountLocalItemActivity.AddUpdateItemActivity(Data.CompanyCode, Data.GuestAccountLocalId, id, quantity, DateTime.Now, multiSettings.startDate);
                            }
                        }
                    }
                    if (pointByItemOffers.Count > 0)//<SETTING type="7" id="CN6RLP" points="100" title="welness" location-type="1" dollars="1" />
                    {
                        XElement rewardIdSetting = XElement.Parse(orderItem.OuterXml).Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == "RewardsID");
                        if (rewardIdSetting != null)
                        {
                            List<string> rewardsIdFromItem = rewardIdSetting.Attribute("value")?.Value.Split(',').ToList();
                            foreach (XElement offer in pointByItemOffers)
                            {
                                foreach (string rewardId in rewardsIdFromItem)
                                {
                                    if (offer.Attribute("id").Value != null && offer.Attribute("id").Value == rewardId)
                                    {
                                        decimal points = decimal.TryParse(offer.Attribute("points").Value, out points) ? points : 0m;
                                        decimal dollars = decimal.TryParse(offer.Attribute("dollars").Value, out dollars) ? dollars : 0m;
                                        decimal ppd = 0;
                                        if (dollars > 0)
                                        {
                                            ppd = points / dollars;
                                        }
                                        decimal itemPrice = decimal.Parse(orderItem.GetAttribute("price"));
                                        decimal quantity = decimal.TryParse(orderItem.GetAttribute("quantity"), out quantity) ? quantity : 1m;
                                        foreach (XmlElement modifier in orderItem.SelectNodes("ITEM"))
                                        {
                                            decimal modifierPrice = decimal.Parse(modifier.GetAttribute("price"));
                                            decimal modifierQuantity = decimal.Parse(modifier.GetAttribute("modquantity"));
                                            itemPrice += (modifierPrice * modifierQuantity);
                                        }
                                        itemPoints += (itemPrice * ppd) * quantity;
                                    }
                                }
                            }
                        }
                    }
                    //Only if item does not have a specific value attached, calculate points based on multipliers.
                    //Exclude item only excludes the item from general rewards points accrual.
                    if (itemPoints == 0 && pointsPerDollar > 0 && !multiSettings.exclude)
                    {
                        int roundedItemPrice = 0;
                        //only will return if there is an ID on the setting.  end and start are not necessary but will be taken into consideration if they are available.
                        decimal itemMultiplier = itemRewards.ItemMultiplier(Data.GuestAccountLocalId, multiplierOffers, XElement.Parse(orderItem.OuterXml), locationId, orderDateTime);
                        decimal effectiveMultiplier = itemMultiplier * locationMultiplier;
                        decimal itemPrice = decimal.Parse(orderItem.GetAttribute("price"));
                        decimal quantity = decimal.Parse(orderItem.GetAttribute("quantity"));
                        foreach (XmlElement modifier in orderItem.SelectNodes("ITEM"))
                        {
                            decimal modifierPrice = decimal.Parse(modifier.GetAttribute("price"));
                            decimal modifierQuantity = decimal.Parse(modifier.GetAttribute("modquantity"));
                            itemPrice += (modifierPrice * modifierQuantity);
                        }
                        roundedItemPrice = (int)Math.Round(itemPrice, 0, MidpointRounding.AwayFromZero);
                        itemPoints = roundedItemPrice * pointsPerDollar * effectiveMultiplier * quantity;
                    }
                    accruedPoints += itemPoints;
                }
            }
            Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - Total points accrued: {accruedPoints} Guest Account Local ID: " + Data.GuestAccountLocalId + " and orderIntId: " + Data.OrderIntId);
            if (accruedPoints > 0)
            {
                if (Data.IsReversal)
                {
                    accruedPoints = accruedPoints * -1;
                }


                if (Data.CommitAccrual)
                {
                    try
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - falling into commit accrual Guest Account Local ID: " + Data.GuestAccountLocalId + " and orderIntId: " + Data.OrderIntId);
                        RewardsProgramManager.AdjustRewardsPoints(Data.CompanyCode, Data.GuestAccountLocalId, Data.OrderTenderId, accruedPoints);
                    }
                    catch(Exception ex)
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Accrual for Guest Account: {Data.GuestAccountLocalId} with orderIntId: {Data.OrderIntId}");
                        Log.Logger.Publish(Log.LogLevel.Informational, ex.Message);
                    }
                }
            }
            else
            {
                accruedPoints = 0;
            }
            return accruedPoints;
        }
    }
}
