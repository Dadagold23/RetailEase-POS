using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using static NEXTEP.Gateway.Common.Commands.RequestPreviousOrders;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class RequestPreviousOrders : XmlRequestCommand
    {
        private XmlWriter _resultsWriter = null;
        private StringBuilder _resultsBuilder = null;
        public RequestPreviousOrders(XmlDocument xml) : base(xml)
        {
        }

        public override string Name
        {
            get
            {
                return "REQUESTPREVIOUSORDERS";
            }
        }

        protected XmlWriter ResultsWriter
        {
            get
            {
                if (_resultsWriter == null)
                {
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    _resultsBuilder = new StringBuilder();
                    _resultsWriter = XmlTextWriter.Create(_resultsBuilder, settings);
                }

                return _resultsWriter;
            }
        }

        protected override string Parse()
        {
            bool foundPrevOrder = false;

            try
            {
                // 9/15/14 - This command should now come through as follows;
                //      REQUESTPREVIOUSORDERS cardhash='' custid='id' custidsrc='src' ordercount='oc' where
                //          * cardhash      - left blank (don't know what to do with this for now)
                //          * custid        - customer identifier, phone, email, etc.
                //          * custidsrc     - the type of the sent identifier (phone, email, etc.) See the defined type above
                //          * ordercount    - same as it ever was; number of orders to retrieve

                Common.OldCustomerProfiles.GetPreviousOrdersResults prevOrders = null;
                Common.OldCustomerProfiles.CustomerProfiles cp = new Common.OldCustomerProfiles.CustomerProfiles();

                int count;
                if (!int.TryParse(base._xml.DocumentElement.GetAttribute("count"), out count))
                {
                    count = 6;
                }

                if (base._xml.DocumentElement.HasAttribute("faceimage"))
                {

                }

                if (!foundPrevOrder)
                {
                    string cardHash = base._xml.DocumentElement.GetAttribute("cardhash");

                    string cardNumber = base._xml.DocumentElement.GetAttribute("cardnumber");     // New CPFROT attribute
                    if (cardHash.Length == 0)
                    {
                        cardHash = cardNumber;
                    }

                    if (cardHash.Length > 0)
                    {
                        prevOrders = cp.GetPreviousOrdersByCardHash(cardHash, count, base.CompanyIdentifier);

                        try
                        {
                            if (prevOrders.PreviousOrders != null)
                            {
                                foundPrevOrder = true;
                            }
                        }
                        catch (Exception e)
                        {

                        }
                    }

                    if (!foundPrevOrder)
                    {
                        try
                        {
                            queryType _type = (queryType)Enum.Parse(typeof(queryType), base._xml.DocumentElement.GetAttribute("custidsrc"));
                            string custId = base._xml.DocumentElement.GetAttribute("custid");

                            prevOrders = cp.GetPreviousOrdersByCustId(custId, (int)_type, count, base.CompanyIdentifier);
                            if ((prevOrders != null) && (prevOrders.Customer != null))
                            {
                                foundPrevOrder = true;
                            }
                        }
                        catch (Exception)
                        {

                        }
                    }
                }

                ResultsWriter.WriteStartElement("PREVIOUSORDERS");

                if (foundPrevOrder)
                {
                    if ((prevOrders != null) && (prevOrders.Customer != null))
                    {
                        //write out a node to represent the customer
                        ResultsWriter.WriteStartElement("CUSTOMER");
                        ResultsWriter.WriteAttributeString("firstname", prevOrders.Customer.FirstName ?? string.Empty);
                        ResultsWriter.WriteAttributeString("lastname", prevOrders.Customer.LastName ?? string.Empty);
                        ResultsWriter.WriteAttributeString("email", prevOrders.Customer.Email ?? string.Empty);
                        ResultsWriter.WriteAttributeString("phone", prevOrders.Customer.Phone ?? string.Empty);
                        ResultsWriter.WriteAttributeString("sms", prevOrders.Customer.SMSNumber ?? string.Empty);

                        // Adding new fields - MBC - 08/01/2014
                        ResultsWriter.WriteAttributeString("address1", prevOrders.Customer.Address1 ?? string.Empty);
                        ResultsWriter.WriteAttributeString("address2", prevOrders.Customer.Address2 ?? string.Empty);
                        ResultsWriter.WriteAttributeString("city", prevOrders.Customer.City ?? string.Empty);
                        ResultsWriter.WriteAttributeString("state", prevOrders.Customer.State ?? string.Empty);
                        ResultsWriter.WriteAttributeString("postalCode", prevOrders.Customer.PostalCode ?? string.Empty);
                        ResultsWriter.WriteAttributeString("notes", prevOrders.Customer.Notes ?? string.Empty);
                        ResultsWriter.WriteAttributeString("custIdSrc", prevOrders.Customer.CustIDSrc.ToString() ?? string.Empty);
                        ResultsWriter.WriteAttributeString("customerGuid", prevOrders.Customer.CustomerId.ToString());

                        Common.OldCustomerProfiles.FaceThumbnail ftn = cp.GetFaceThumbnail(prevOrders.Customer.CustomerId);
                        if (ftn != null)
                        {
                            ResultsWriter.WriteAttributeString("thumbnail64", ftn.Thumbnail);
                        }
                        else
                        {
                            ResultsWriter.WriteAttributeString("thumbnail64", "");
                        }

                        // End new fields

                        ResultsWriter.WriteEndElement();    // CUSTOMER

                        ResultsWriter.WriteStartElement("ORDERS");

                        DataTable dx = prevOrders.PreviousOrders;

                        DataTable dtOrders = Common.API.OrderManagement.GetOrderDetails(Company.GetCompanyFromCompanyIdentifier(CompanyIdentifier).CompanyId, prevOrders.PreviousOrders, true);

                        foreach (DataRow dr in dtOrders.Rows)
                        {
                            ResultsWriter.WriteStartElement("PREVIOUSORDER");
                            ResultsWriter.WriteAttributeString("orderid", (dr["OrderId"]).ToString());
                            ResultsWriter.WriteAttributeString("orderintid", (dr["OrderIntId"].ToString()));
                            ResultsWriter.WriteAttributeString("ordernumber", (dr["OrderNumber"]).ToString());
                            ResultsWriter.WriteAttributeString("date", ((DateTime)dr["FulfillmentDate"]).ToShortDateString());
                            ResultsWriter.WriteAttributeString("time", ((DateTime)dr["FulfillmentDate"]).ToShortTimeString());
                            XmlDocument completeDoc = new XmlDocument();
                            completeDoc.LoadXml(dr["CompleteOrder"].ToString());
                            ResultsWriter.WriteRaw(completeDoc.DocumentElement.SelectSingleNode("./ORDER").OuterXml);
                            ResultsWriter.WriteEndElement();
                        }

                        ResultsWriter.WriteEndElement();        // Order

                    }
                }

                ResultsWriter.WriteEndElement();            // PREVIOUSORDERS
            }
            catch (Exception ex)
            {

            }

            ResultsWriter.Close();
            return _resultsBuilder.ToString();
        }
    }
}