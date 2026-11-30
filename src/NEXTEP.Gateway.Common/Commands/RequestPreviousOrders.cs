using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    public class RequestPreviousOrders : BaseCommand
    {
        public enum queryType
        {
            Undefined = 0,
            CreditCard = 1,
            Phone = 2,
            SMS = 3,
            Email = 4
        }
        //private static FaceRecog.CognitecFRClient frClient;

        public override void Parse()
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

                API.Logger.Publish(Log.LogLevel.Informational, "mynextep RPO: " + base.CommandXml.DocumentElement.OuterXml);

                OldCustomerProfiles.GetPreviousOrdersResults prevOrders = null;
                OldCustomerProfiles.CustomerProfiles cp = new OldCustomerProfiles.CustomerProfiles();
                
                int count;
                if (!int.TryParse(base.CommandXml.DocumentElement.GetAttribute("count"), out count))
                {
                    count = 6;
                }

                if (base.CommandXml.DocumentElement.HasAttribute("faceimage"))
                {
                    /*
                    // Search for the face 
                    API.Logger.Publish(Log.LogLevel.Informational, "\tFound a face in the message - searching...");
                    frClient = new FaceRecog.CognitecFRClient();

                    FaceRecog.SearchResult srslt = new FaceRecog.SearchResult();
                    srslt = frClient.FaceSearch(base.CommandXml.DocumentElement.GetAttribute("faceimage"));
                    API.Logger.Publish(Log.LogLevel.Informational, "FR Search Results:");
                    API.Logger.Publish(Log.LogLevel.Informational, "\tID: " + srslt.id.ToString());
                    API.Logger.Publish(Log.LogLevel.Informational, "\tScore: " + srslt.score.ToString());

                    if (srslt.score > .25d)
                    {
                        // A valid face was found, so use it...
                        API.Logger.Publish(Log.LogLevel.Informational, "\tFound a face in the database; searching for previous orders by face...");
                        prevOrders = cp.GetPreviousOrdersByCustId(srslt.id, 5, count, base.CompanyIdentifier);
                        try 
                        { 
                            if (prevOrders.Customer == null)
                            {
                                API.Logger.Publish(Log.LogLevel.Informational, "\tProblem - prevOrders.Customer is null.");
                            }
                        }
                        catch (Exception e) 
                        {
                            API.Logger.Publish(Log.LogLevel.Informational, "RPO error 1: " + e.ToString());
                        }
                    
                        try 
                        { 
                            if (prevOrders.PreviousOrders == null)
                            {
                                API.Logger.Publish(Log.LogLevel.Informational, "\tProblem - prevOrders.PreviousOrders is null.");
                            }
                            else
                            {
                                API.Logger.Publish(Log.LogLevel.Informational, "\tFound previous order with a face.");
                                foundPrevOrder = true;
                            }
                        }
                        catch (Exception e) 
                        {
                            API.Logger.Publish(Log.LogLevel.Informational, "RPO error 2: " + e.ToString());
                        }
                    }*/

                }

                if (!foundPrevOrder)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, "Previous order not found by face - continuing with search.");
                    // Get the rest of the parameters
                    //queryType _type = (queryType)Enum.Parse(typeof(queryType), base.CommandXml.DocumentElement.GetAttribute("custidsrc"));
                    //queryType _type = queryType.Phone;

                    // API.Logger.Publish(Log.LogLevel.Informational, "custidsrc as an int is " + ((int)_type).ToString());

                    string cardHash = base.CommandXml.DocumentElement.GetAttribute("cardhash");

                    string cardNumber = base.CommandXml.DocumentElement.GetAttribute("cardnumber");     // New CPFROT attribute
                    if (cardHash.Length == 0)
                    {
                        cardHash = cardNumber;
                    }

                    if (cardHash.Length > 0)
                    {
                        API.Logger.Publish(Log.LogLevel.Informational, "\tcardhash = " + cardHash);
                        prevOrders = cp.GetPreviousOrdersByCardHash(cardHash, count, base.CompanyIdentifier);

                        try
                        {
                            if (prevOrders.Customer == null)
                            {
                                API.Logger.Publish(Log.LogLevel.Informational, "\tProblem - prevOrders.Customer is null.");
                            }
                        }
                        catch (Exception e) 
                        {
                            API.Logger.Publish(Log.LogLevel.Informational, "RPO error 3: " + e.ToString());
                        }

                        try
                        {
                            if (prevOrders.PreviousOrders == null)
                            {
                                API.Logger.Publish(Log.LogLevel.Informational, "\tProblem - prevOrders.PreviousOrders is null.");
                            }
                            else
                            {
                                API.Logger.Publish(Log.LogLevel.Informational, "\tFound previous order with a card hash.");
                                foundPrevOrder = true;
                            }
                        }
                        catch (Exception e) 
                        {
                            API.Logger.Publish(Log.LogLevel.Informational, "RPO error 4: " + e.ToString());
                        }
                    }

                    if (!foundPrevOrder)
                    {
                        try
                        {
                            API.Logger.Publish(Log.LogLevel.Informational, "Previous order not found by face or card hash - continuing with customerId (phone or email).");

                            queryType _type = (queryType)Enum.Parse(typeof(queryType), base.CommandXml.DocumentElement.GetAttribute("custidsrc"));
                            API.Logger.Publish(Log.LogLevel.Informational, "\tcustidsrc is " + _type.ToString() + " or " + ((int)_type).ToString());
                            string custId = base.CommandXml.DocumentElement.GetAttribute("custid");
                            API.Logger.Publish(Log.LogLevel.Informational, "\tcustid is " + custId);

                            prevOrders = cp.GetPreviousOrdersByCustId(custId, (int)_type, count, base.CompanyIdentifier);
                            if ((prevOrders != null) && (prevOrders.Customer != null))
                            {
                                foundPrevOrder = true;
                            }
                        }
                        catch (Exception)
                        {
                            API.Logger.Publish(Log.LogLevel.Informational, "\tProblem finding previous orders using new methods (phone or email).");
                        }
                    }
                }

                base.ResultsWriter.WriteStartElement("PREVIOUSORDERS");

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

                        API.Logger.Publish(Log.LogLevel.Informational, "customerId for FaceThumbnail lookup: " + prevOrders.Customer.CustomerId.ToString());
                        OldCustomerProfiles.FaceThumbnail ftn = cp.GetFaceThumbnail(prevOrders.Customer.CustomerId);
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

                        API.Logger.Publish(Log.LogLevel.Informational, "About to GetOrderDetails using: ");
                        API.Logger.Publish(Log.LogLevel.Informational, "\tCompany ID: " + this.Company.CompanyId);
                        API.Logger.Publish(Log.LogLevel.Informational, "\tCustId from prevOrders.Customer: " + prevOrders.Customer.CustomerId.ToString());
                        API.Logger.Publish(Log.LogLevel.Informational, "\tOrder List: ");

                        DataTable dx = prevOrders.PreviousOrders;
                        foreach (DataRow rw in dx.Rows)
                        {
                            API.Logger.Publish(Log.LogLevel.Informational, "\t" + rw[0].ToString());
                        }

                        DataTable dtOrders = API.OrderManagement.GetOrderDetails(this.Company.CompanyId, prevOrders.PreviousOrders, true);

                        API.Logger.Publish(Log.LogLevel.Informational, "\tFound rows: " + dtOrders.Rows.Count.ToString());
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
                    else
                    {
                        //do nothing, no prev order data found.
                        API.Logger.Publish(Log.LogLevel.Informational, "\tError - no previous order data found, but foundPrevOrder was true.");
                    }
                }
                else
                {
                    API.Logger.Publish(Log.LogLevel.Informational, "\tNo previous orders found.");
                }

                ResultsWriter.WriteEndElement();            // PREVIOUSORDERS
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
        }
    }
}
