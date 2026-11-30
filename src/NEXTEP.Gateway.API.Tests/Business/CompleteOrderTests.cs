using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Orders;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.API.Tests
{
    public class CompleteOrderTests
    {
        [Fact]
        public void GetOrderPayments_CompleteOrderWithMultipleSplitPaymentsAndDiscounts_PopulatesOrderPayments()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithMultipleSplitPaymentsAndDiscounts.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderPayment> completeOrders = completeOrder.GetOrderPayments();

            True(completeOrders.Count == 4);
        }

        [Fact] 
        public void GetOrderPayments_CompleteOrderWithCounterTender_PopulatesOrderPayments()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithCounterTender.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderPayment> payments = completeOrder.GetOrderPayments();
            True(payments.Count == 1);
            True(payments[0].AmountCharged == "7.65");
            True(payments[0].IsCounter == true);
            True(payments[0].IsCash == false);
            True(payments[0].IsCard == false);
            True(payments[0].IsLoyalty == false);
            True(payments[0].AccountName == string.Empty);
            True(payments[0].RemainingBalance == string.Empty);
            True(payments[0].AccountNumber == string.Empty);
            True(payments[0].Usage == string.Empty);
            True(payments[0].Name == string.Empty);
        }

        [Fact]
        public void GetOrderPayments_CompleteOrderWithCashTender_PopulatesOrderPayments()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithCashTender.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderPayment> payments = completeOrder.GetOrderPayments();
            True(payments.Count == 1);
            True(payments[0].AmountCharged == "7.65");
            True(payments[0].IsCash == true);
            True(payments[0].IsCounter == false);
            True(payments[0].IsCard == false);
            True(payments[0].IsLoyalty == false);
            True(payments[0].AccountName == string.Empty);
            True(payments[0].RemainingBalance == string.Empty);
            True(payments[0].AccountNumber == string.Empty);
            True(payments[0].Usage == string.Empty);
            True(payments[0].Name == string.Empty);
        }

        [Fact]
        public void GetOrderPayments_CompleteOrderWithLoyaltyTenderWithCardName_PopulatesOrderPayments()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithLoyaltyTenderWithCardName.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderPayment> payments = completeOrder.GetOrderPayments();
            True(payments.Count == 1);
            True(payments[0].AmountCharged == "28.650");
            True(payments[0].IsCash == false);
            True(payments[0].IsCounter == false);
            True(payments[0].IsCard == false);
            True(payments[0].IsLoyalty == true);
            True(payments[0].AccountName == "U");
            True(payments[0].RemainingBalance == string.Empty);
            True(payments[0].AccountNumber == "*****3643");
            True(payments[0].Usage == string.Empty);
            True(payments[0].Name == "Card Name");
        }

        [Fact]
        public void GetOrderPayments_CompleteOrderWithLoyaltyTenderWithoutCardNameWithLoyaltyName_PopulatesOrderPayments()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithLoyaltyTenderWithoutCardNameWithLoyaltyName.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderPayment> payments = completeOrder.GetOrderPayments();
            True(payments.Count == 1);
            True(payments[0].AmountCharged == "28.650");
            True(payments[0].IsCash == false);
            True(payments[0].IsCounter == false);
            True(payments[0].IsCard == false);
            True(payments[0].IsLoyalty == true);
            True(payments[0].AccountName == "U");
            True(payments[0].RemainingBalance == string.Empty);
            True(payments[0].AccountNumber == "*****3643");
            True(payments[0].Usage == string.Empty);
            True(payments[0].Name == "Loyalty Name");
        }

        [Fact]
        public void GetOrderPayments_CompleteOrderWithOtherTenderWithNameOnCardAndCardNumberAndTotalAmount_PopulatesOrderPayments()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithOtherTenderWithNameOnCardAndCardNumberAndTotalAmount.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderPayment> payments = completeOrder.GetOrderPayments();
            True(payments.Count == 1);
            True(payments[0].AmountCharged == "3.9900");
            True(payments[0].IsCash == false);
            True(payments[0].IsCounter == false);
            True(payments[0].IsCard == true);
            True(payments[0].IsLoyalty == false);
            True(payments[0].AccountName == "J");
            True(payments[0].RemainingBalance == "10.00");
            True(payments[0].AccountNumber == "************1234");
            True(payments[0].Usage == string.Empty);
            True(payments[0].Name == "VISA");
        }

        [Fact]
        public void GetOrderPayments_CompleteOrderWithOtherTenderWithAccountNameAndAccountNumberAndChargableAmount_PopulatesOrderPayments()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithOtherTenderWithAccountNameAndAccountNumberAndChargableAmount.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderPayment> payments = completeOrder.GetOrderPayments();
            True(payments.Count == 1);
            True(payments[0].AmountCharged == "3.9900");
            True(payments[0].IsCash == false);
            True(payments[0].IsCounter == false);
            True(payments[0].IsCard == false);
            True(payments[0].IsLoyalty == false);
            True(payments[0].AccountName == "Account Name");
            True(payments[0].RemainingBalance == "10.00");
            True(payments[0].AccountNumber == "6789");
            True(payments[0].Usage == "Other Usage");
            True(payments[0].Name == "Name OtherTender");
        }

        [Fact]
        public void GetDiscounts_CompleteOrderWithMultipleSplitPaymentsAndDiscounts_PopulatesOrderDiscount()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithMultipleSplitPaymentsAndDiscounts.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            List<OrderDiscount> discounts = completeOrder.GetDiscounts();
            List<OrderDiscount> orderedDiscounts = discounts.OrderBy(x => x.Name).ToList();
            True(orderedDiscounts.Count == 2);
            True(orderedDiscounts[0].Name == "AA Discount");
            True(orderedDiscounts[0].Amount == "2.50");
            True(orderedDiscounts[1].Name == "BB Discount");
            True(orderedDiscounts[1].Amount == "2.50");
        }

        [Fact]
        public void GetPersonName_CompleteOrderWithFullName_PopulatesPersonName()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithFullName.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            string personName = completeOrder.GetPersonName();
            True(personName == "john smith");
        }

        [Fact]
        public void GetLocationId_CompleteOrderWithLocationId_PopulatesLocationId()
        {
            XElement completeOrderXml = XElement.Parse(ReadResource("CompleteOrderWithFullName.xml"));
            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml.ToString());
            string locationId = completeOrder.GetLocationId();
            True(locationId == "WSHNBC01");
        }

        private string ReadResource(string name)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string resourcePath = name;

            resourcePath = assembly.GetManifestResourceNames()
                .Single(str => str.EndsWith(name));

            using (Stream stream = assembly.GetManifestResourceStream(resourcePath))
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
