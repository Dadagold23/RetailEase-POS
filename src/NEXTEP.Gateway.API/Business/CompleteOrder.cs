using NEXTEP.Gateway.API.Interfaces;
using NEXTEP.Gateway.API.Models.Orders;
using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to parse data from the complete order xml.
    /// </summary>
    public class CompleteOrder : ICompleteOrder
    {
        private readonly XDocument completeOrder;
        /// <summary>
        /// Helper class to retrieve values from complete order xml.
        /// </summary>
        /// <param name="completeOrderXml"></param>
        public CompleteOrder(string completeOrderXml)
        {
            completeOrder = XDocument.Parse(completeOrderXml);
        }

        /// <summary>
        /// Build collection of payments from the complete order xml.
        /// </summary>
        /// <returns>list of payments</returns>
        public List<OrderPayment> GetOrderPayments()
        {
            List<OrderPayment> orderPayments = new List<OrderPayment>();
            try
            {
                List<XElement> payments = completeOrder.Descendants("TENDERRESULT").ToList();

                foreach (XElement payment in payments)
                {
                    //Discounts are handled separately
                    if (payment.Elements("DISCOUNT").Count() > 0)
                    {
                        continue;
                    }

                    OrderPayment orderPayment = new OrderPayment
                    {
                        AccountName = string.Empty,
                        RemainingBalance = string.Empty,
                        AmountCharged = string.Empty,
                        AccountNumber = string.Empty,
                        Usage = string.Empty,
                        Name = string.Empty,
                        IsCard = false,
                        IsCounter = false,
                        IsLoyalty = false,
                        IsCash = false
                    };

                    string tenderType = payment.Attribute("tendertype").Value;

                    switch (tenderType)
                    {
                        case "counter":
                            orderPayment.AmountCharged = payment.Attribute("chargableamount").Value;
                            orderPayment.IsCounter = true;
                            break;

                        case "loyalty":
                            orderPayment.AmountCharged = payment.Attribute("chargableamount").Value;
                            orderPayment.AccountName = payment.Attribute("nameoncard").Value;
                            orderPayment.AccountNumber = payment.Attribute("cardnumber").Value;
                            string cardName = payment.Attribute("cardname").Value;
                            if (!string.IsNullOrEmpty(cardName))
                            {
                                orderPayment.Name = cardName;
                            }
                            else
                            {
                                orderPayment.Name = payment.Attribute("loyaltyname").Value;
                            }
                            orderPayment.IsLoyalty = true;
                            break;

                        case "cash":
                            orderPayment.AmountCharged = payment.Attribute("cashtendered").Value;
                            orderPayment.IsCash = true;
                            break;

                        default:
                            if (payment.Attribute("nameoncard") != null && !string.IsNullOrEmpty(payment.Attribute("nameoncard").Value))
                            {
                                orderPayment.AccountName = payment.Attribute("nameoncard").Value;
                                orderPayment.Name = payment.Attribute("cardtype").Value;
                            }
                            else if (payment.Attribute("accountname") != null && !string.IsNullOrEmpty(payment.Attribute("accountname").Value))
                            {
                                orderPayment.AccountName = payment.Attribute("accountname").Value;
                                orderPayment.Name = payment.Attribute("name").Value;
                            }

                            if (payment.Attribute("remaining") != null)
                            {
                                orderPayment.RemainingBalance = payment.Attribute("remaining").Value;
                            }

                            if (payment.Attribute("totalamount") != null && !string.IsNullOrEmpty(payment.Attribute("totalamount").Value))
                            {
                                orderPayment.AmountCharged = payment.Attribute("totalamount").Value;
                            }
                            else if (payment.Attribute("chargableamount") != null && !string.IsNullOrEmpty(payment.Attribute("chargableamount").Value))
                            {
                                orderPayment.AmountCharged = payment.Attribute("chargableamount").Value;
                            }

                            if (payment.Attribute("cardnumber") != null && !string.IsNullOrEmpty(payment.Attribute("cardnumber").Value))
                            {
                                orderPayment.AccountNumber = payment.Attribute("cardnumber").Value;
                                orderPayment.IsCard = true;
                            }
                            else if (payment.Attribute("accountnumber") != null && !string.IsNullOrEmpty(payment.Attribute("accountnumber").Value))
                            {
                                orderPayment.AccountNumber = payment.Attribute("accountnumber").Value;
                                orderPayment.IsCard = false;
                            }

                            if (payment.Attribute("usage") != null)
                            {
                                orderPayment.Usage = payment.Attribute("usage").Value;
                            }

                            break;
                    }
                    orderPayments.Add(orderPayment);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return orderPayments;
        }

        /// <summary>
        /// Build list of discounts from the complete order xml.
        /// </summary>
        /// <returns>list of discounts</returns>
        public List<OrderDiscount> GetDiscounts()
        {
            List<OrderDiscount> orderDiscounts = new List<OrderDiscount>();

            try
            {
                List<XElement> discountPayments = completeOrder.Descendants("TENDERRESULT")
                .Where(x => x.Attribute("tendertype").Value == "discount").ToList();

                foreach (XElement discountPayment in discountPayments)
                {
                    OrderDiscount orderDiscount = new OrderDiscount
                    {
                        Name = GetDiscountName(discountPayment),
                        Amount = discountPayment.Attribute("chargableamount").Value
                    };

                    orderDiscounts.Add(orderDiscount);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            
            return orderDiscounts;
        }

        private string GetDiscountName(XElement discountTenderResult)
        {
            string discountName = string.Empty;

            try
            {
                if (discountTenderResult.Elements("RECEIPTTEXT").Count() > 0)
                {
                    XElement discountTenderReceiptText = discountTenderResult.Elements("RECEIPTTEXT").First();
                    discountName = discountTenderReceiptText.Attribute("text").Value;
                }

                if (discountName == string.Empty)
                {
                    XElement discountTender = discountTenderResult.Elements("DISCOUNT").First();
                    discountName = discountTender.Attribute("name").Value;
                }

                if (discountName == string.Empty)
                {
                    discountName = "Discount";
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return discountName;
        }

        /// <summary>
        /// Get location identifier in the order.
        /// </summary>
        /// <returns></returns>
        public string GetLocationId()
        {
            string locationId = string.Empty;
            try
            {
                locationId = completeOrder.Root.Attribute("locationid").Value;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            return locationId;
        }

        /// <summary>
        /// Get name of person who placed order.
        /// </summary>
        /// <returns></returns>
        public string GetPersonName()
        {
            try
            {
                XElement customer = completeOrder.Root.Element("CUSTOMER");
                if (customer != null)
                {
                    string fullName = customer.Attribute("fullname").Value;
                   
                    if (!string.IsNullOrEmpty(fullName))
                    {
                        return fullName;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return string.Empty;
        }
    }
}