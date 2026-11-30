using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using NEXTEP.PriceFormula;
using System.Reflection;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ItemTotals
    {
        public string PosID { get; set; }
        public Totals Totals { get; set; }
        public int Quantity { get; set; }
    }

    public class CalculateTotalsResult
    {
        public CalculateTotalsResult()
        {
            this.ItemTotals = new List<ItemTotals>();
        }

        public Totals OrderTotals { get; set; }
        public List<ItemTotals> ItemTotals { get; set; }
    }

    public class CalculateTotals : BaseCommand
    {
        public enum ErrorCodes
        {
            GeneralError = 0,
            InvalidItem = 1,
            InvalidModifier = 2,
            AvailableDateInPast = 3,
            QuantityError = 4
        }

        public class GeneralErrorException : Exception {  }
        public class InvalidItemException : Exception { }
        public class InvalidModifierException : Exception { }
        public class AvailableDateInPastException : Exception { }
        public class QuantityErrorException : Exception { }


        public override void Parse()
        {
            API.Logger.Publish(Log.LogLevel.Informational, "CalculateTotals.Parse() - Calculating totals for " + base.CompanyIdentifier + " - " + base.LocationIdentifier);
            string errorMessage = string.Empty;

            try
            {
                string companyIdentifier = base.Company.CompanyIdentifier;
                API.Configuration config = new API.Configuration(ConfigurationFileType.TMProfile, Location);
                XmlDocument tmProfileXml = config.Get();
                XmlElement popServerConfig = tmProfileXml.DocumentElement.SelectSingleNode("./FILE[@name='NEXTEP.POP.Server.Manager.v452.exe.config']") as XmlElement;

                if(popServerConfig == null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, $"Missing Pop Server Config - TM Profile: {tmProfileXml?.OuterXml}");
                }

                //now try to find the right payment profile element based on the name
                XmlElement paymentProfileXml = tmProfileXml.DocumentElement.SelectSingleNode($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE[@name='API']") as XmlElement;
                if(paymentProfileXml == null)
                {
                    paymentProfileXml = tmProfileXml.DocumentElement.SelectSingleNode($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE[@name='Web']") as XmlElement;
                }

                if (paymentProfileXml != null)
                {
                    //step 1: Make sure that there items on the request.  If not, throw an error.
                    XmlNodeList itemNodes = CommandXml.DocumentElement.SelectNodes("ITEM");
                    if (itemNodes.Count == 0) { throw new GeneralErrorException(); }

                    // retrieve list of POSIDs for items and modifiers
                    List<string> POSIDsList = new List<string>();

                    foreach (XmlNode itemNode in itemNodes)
                    {
                        string currentItemPOSID = string.Empty;

                        try
                        {
                            currentItemPOSID = itemNode.Attributes["posid"].Value;
                        }
                        catch
                        {
                            currentItemPOSID = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(currentItemPOSID))
                        {
                            POSIDsList.Add(currentItemPOSID);

                            // loop thru modifier child nodes (if any)
                            foreach (XmlElement modifierNode in itemNode.ChildNodes)
                            {
                                string modPosid = string.Empty;

                                try
                                {
                                    modPosid = modifierNode.Attributes["posid"].Value;
                                }
                                catch
                                {
                                    modPosid = string.Empty;
                                }

                                if (!string.IsNullOrEmpty(modPosid))
                                {
                                    POSIDsList.Add(modPosid);
                                }
                            }
                        }
                    }

                    string itemsXMLString = string.Empty;
                    string dayPartsXmlString = string.Empty;

                    if (POSIDsList.Count > 0)
                    {
                        // query DB for items & dayparts XMLs
                        DataSet locationXMLs = LocationXMLs.GetItemsDayparts(Location.Company, Location.LocationId, POSIDsList);

                        if (locationXMLs.Tables.Count > 0 && locationXMLs.Tables[0].Rows.Count > 0)
                        {
                            DataRow dr = locationXMLs.Tables[0].Rows[0];

                            itemsXMLString = dr["itemsXml"].ToString();
                            dayPartsXmlString = dr["daypartsXml"].ToString();
                        }
                    }

                    XmlDocument itemsDoc = new XmlDocument();
                    itemsDoc.LoadXml(itemsXMLString);

                    DataTable sysSettingsConfig = API.Configuration.GetLatestPublishedConfiguration(companyIdentifier, Location.LocationIdentifier, ConfigurationFileType.SystemXml);
                    XmlDocument sysSettingsDoc = new XmlDocument();
                    if (sysSettingsConfig.Rows.Count > 0)
                    {
                        sysSettingsDoc.LoadXml(sysSettingsConfig.Rows[0]["Configuration"].ToString());
                    }
                    else
                    {
                        sysSettingsDoc.LoadXml("<SYSTEM><TENDERS /></SYSTEM>");
                    }

                    Order order = new Order(XDocument.Parse(itemsDoc.DocumentElement.OuterXml), XDocument.Parse(sysSettingsDoc.DocumentElement.OuterXml), XDocument.Parse(paymentProfileXml.OuterXml), KioskType.EOS, "mynextep",  OrderOriginType.Pos);

                    //step 2: Obtain the PFM for the TM


                    if (tmProfileXml.DocumentElement != null)
                    {

                        XmlElement priceFormulaElement = popServerConfig.SelectSingleNode("configuration/price-formula") as XmlElement;
                        if (priceFormulaElement != null)
                        {
                            CalculateTotalsResult result = new CalculateTotalsResult();
                            string pfAssembly = priceFormulaElement.GetAttribute("assembly");
                            string pfType = priceFormulaElement.GetAttribute("type"); 
                            DataTable combosConfig = API.Configuration.GetLatestPublishedConfiguration(companyIdentifier, Location.LocationIdentifier, ConfigurationFileType.CombosXml);
                            XmlDocument combosDoc = new XmlDocument();
                            if (combosConfig.Rows.Count > 0)
                            {
                                combosDoc.LoadXml(combosConfig.Rows[0]["Configuration"].ToString());
                            }

                            Assembly ac = Assembly.Load(pfAssembly);

                            XmlDocument menusDoc = new XmlDocument();
                            menusDoc.LoadXml("<MENUS />");

                            XmlDocument dayPartsDoc = new XmlDocument();
                            dayPartsDoc.LoadXml(dayPartsXmlString);

                            XmlDocument templatesDoc = new XmlDocument();
                            //string templatesXml = menu.TemplatesXml;
                            BasePriceFormula pfm = (BasePriceFormula)Activator.CreateInstance(ac.GetType(pfType), menusDoc.DocumentElement, itemsDoc.DocumentElement, dayPartsDoc.DocumentElement, sysSettingsDoc.DocumentElement, templatesDoc.DocumentElement, combosDoc.DocumentElement);

                            foreach (XmlNode item in itemNodes)
                            {
                                Order itemOrder = new Order(XDocument.Parse(itemsDoc.DocumentElement.OuterXml), XDocument.Parse(sysSettingsDoc.DocumentElement.OuterXml), XDocument.Parse(paymentProfileXml.OuterXml), KioskType.EOS, "mynextep", OrderOriginType.Pos);
                                XmlElement itemXml;
                                string posid = string.Empty;
                                int qty = 0;
                                bool isUpsell = false;
                                bool itemAdded = false;
                                try
                                {
                                    posid = item.Attributes["posid"].Value;
                                    itemXml = itemsDoc.DocumentElement.SelectSingleNode($"ITEM[@posid='{posid}']") as XmlElement;
                                    if (itemXml == null)
                                    {
                                        errorMessage = $"Item {posid} doesn't exist in Items.xml";
                                        throw new InvalidItemException();
                                    }
                                    else
                                    {
                                        bool.TryParse(itemXml.GetAttribute("upsellflag"), out isUpsell);
                                    }
                                }
                                catch (Exception)
                                {
                                    errorMessage = $"ITEM attribute 'posid' was not found in Items.xml: item '{item.OuterXml}'.";
                                    throw new InvalidItemException();
                                }

                                try
                                {
                                    int.TryParse(item.Attributes["quantity"].Value, out qty);
                                    if (qty <= 0)
                                    {
                                        errorMessage = $"ITEM attribute 'quantity' was not greater than 0.  Value provided: {qty}.";
                                        throw new Exception();
                                    }
                                }
                                catch (Exception)
                                {
                                    errorMessage = $"ITEM attribute 'quantity' was not found in item '{item.OuterXml}'.";
                                    throw new QuantityErrorException();
                                }


                                //Get price level from item xml
                                string priceLevel = item.Attributes["pricelevel"] != null ? item.Attributes["pricelevel"].Value : string.Empty;

                                //ADD ITEM TO THE ORDER
                                order.AddToOrder(XElement.Parse(itemXml.OuterXml), qty, -1, priceLevel, string.Empty, isUpsell, string.Empty);
                                itemOrder.AddToOrder(XElement.Parse(itemXml.OuterXml), qty, -1, priceLevel, string.Empty, isUpsell, string.Empty);
                                itemAdded = true;

                                if (item.HasChildNodes)
                                {
                                    foreach (XmlElement modifierNode in item.ChildNodes)
                                    {
                                        int modQty = 0;
                                        bool modIsUpsell = false;
                                        XmlElement modifierXml;
                                        try
                                        {
                                            posid = modifierNode.Attributes["posid"].Value;
                                            modifierXml = itemsDoc.DocumentElement.SelectSingleNode($"ITEM[@posid='{posid}']") as XmlElement;
                                            if (modifierXml == null || modifierNode.LocalName != "MODIFIER")
                                            {
                                                errorMessage = $"Item {posid} doesn't exist in Items.xml or element name is not MODIFIER.";
                                                throw new Exception();
                                            }
                                            else
                                            {
                                                bool.TryParse(modifierXml.GetAttribute("upsellflag"), out modIsUpsell);
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            errorMessage = $"MODIFIER attribute 'posid' was not found in item '{modifierNode.OuterXml}'.";
                                            throw new InvalidModifierException();
                                        }

                                        try
                                        {
                                            if (modifierXml != null)
                                            {
                                                int.TryParse(modifierNode.Attributes["quantity"].Value, out modQty);                                                

                                                if (modQty <= 0)
                                                {
                                                    errorMessage = $"ITEM attribute 'quantity' was not greater than 0.  Value provided: {modQty}.";
                                                    throw new Exception();
                                                }
                                                else
                                                {
                                                    //if the Quantity from the API call for a modifier is greater than 0. We need to set the mod quantity on the XML. This is how many of that modifier they purchanced. 
                                                    //We then need to set the Quantity to match the item quantity. 
                                                    modifierXml.SetAttribute("modquantity", modQty.ToString());
                                                    modifierXml.SetAttribute("quantity", qty.ToString());
                                                }
                                                
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            errorMessage = $"MODIFIER attribute 'quantity' was not found in item '{modifierNode.OuterXml}'.";
                                            throw new QuantityErrorException();
                                        }

                                        if (itemAdded)
                                        {
                                            //ADD MODIFIER TO THE ORDER
                                            order.AddToOrder(XElement.Parse(modifierXml.OuterXml), qty, -1, priceLevel, string.Empty, modIsUpsell, string.Empty, false, modQty, false, false);
                                            itemOrder.AddToOrder(XElement.Parse(modifierXml.OuterXml), qty, -1, priceLevel, string.Empty, modIsUpsell, string.Empty, false, modQty, false, false);
                                        }
                                    }
                                }

                                XmlDocument itemXDoc = new XmlDocument();
                                itemXDoc.LoadXml(itemOrder.ToXmlString());

                                itemXDoc.DocumentElement.RemoveAttribute("salestax");
                                itemXDoc.DocumentElement.RemoveAttribute("salesTax2");
                                itemXDoc.DocumentElement.RemoveAttribute("salesTax3");
                                itemXDoc.DocumentElement.RemoveAttribute("salesTax4");

                                itemOrder.Dispose();
                                itemOrder = null;

                                ItemTotals itemTotals = new ItemTotals();
                                itemTotals.PosID = posid;
                                itemTotals.Quantity = qty;
                                itemTotals.Totals = pfm.CalculateTotals(itemXDoc.DocumentElement);
                                result.ItemTotals.Add(itemTotals);

                                itemXDoc = null;
                            }

                            XmlDocument xDoc = new XmlDocument();
                            xDoc.LoadXml(order.ToXmlString());

                            xDoc.DocumentElement.RemoveAttribute("salestax");
                            xDoc.DocumentElement.RemoveAttribute("salesTax2");
                            xDoc.DocumentElement.RemoveAttribute("salesTax3");
                            xDoc.DocumentElement.RemoveAttribute("salesTax4");

                            Totals totals = pfm.CalculateTotals(xDoc.DocumentElement);
                            result.OrderTotals = totals;
                            WriteSuccess(result);
                        }
                    }
                }
                else
                {
                    errorMessage = $"Unable to locate payment-profile API or Web.";
                    throw new GeneralErrorException();
                }
            }
            catch(GeneralErrorException gex)
            {
                Logger.Publish(gex);
                WriteFailure(ErrorCodes.GeneralError, errorMessage);
            }
            catch(InvalidItemException iix)
            {
                Logger.Publish(iix);
                WriteFailure(ErrorCodes.InvalidItem, errorMessage);
            }
            catch (InvalidModifierException ime)
            {
                Logger.Publish(ime);
                WriteFailure(ErrorCodes.InvalidModifier, errorMessage);
            }
            catch(AvailableDateInPastException adipe)
            {
                Logger.Publish(adipe);
                WriteFailure(ErrorCodes.AvailableDateInPast, errorMessage);
            }
            catch(QuantityErrorException qee)
            {
                Logger.Publish(qee);
                WriteFailure(ErrorCodes.QuantityError, errorMessage);
            }
            catch (Exception ex)
            {

                Logger.Publish(ex);
                WriteFailure(ErrorCodes.GeneralError, "Unknown Error");
            }
        }

        private void WriteSuccess(CalculateTotalsResult totalsResult)
        {
            ResultsWriter.WriteStartElement("CALCULATEDTOTALS");

            ResultsWriter.WriteAttributeString("subtotal", totalsResult.OrderTotals.SubTotal.ToString());
            ResultsWriter.WriteAttributeString("salestax", totalsResult.OrderTotals.SalesTax.ToString());
            ResultsWriter.WriteAttributeString("salestax2", totalsResult.OrderTotals.SalesTax2.ToString());
            ResultsWriter.WriteAttributeString("salestax3", totalsResult.OrderTotals.SalesTax3.ToString());
            ResultsWriter.WriteAttributeString("salestax4", totalsResult.OrderTotals.SalesTax4.ToString());
            ResultsWriter.WriteAttributeString("amountdue", totalsResult.OrderTotals.AmountDue.ToString());

            foreach(ItemTotals itemTotals in totalsResult.ItemTotals)
            {
                ResultsWriter.WriteStartElement("ITEM");
                ResultsWriter.WriteAttributeString("posid", itemTotals.PosID.ToString());
                ResultsWriter.WriteAttributeString("quantity", itemTotals.Quantity.ToString());
                ResultsWriter.WriteAttributeString("subtotal", itemTotals.Totals.SubTotal.ToString());
                ResultsWriter.WriteAttributeString("salestax", itemTotals.Totals.SalesTax.ToString());
                ResultsWriter.WriteAttributeString("salestax2", itemTotals.Totals.SalesTax2.ToString());
                ResultsWriter.WriteAttributeString("salestax3", itemTotals.Totals.SalesTax3.ToString());
                ResultsWriter.WriteAttributeString("salestax4", itemTotals.Totals.SalesTax4.ToString());
                ResultsWriter.WriteAttributeString("amountdue", itemTotals.Totals.AmountDue.ToString());
                ResultsWriter.WriteEndElement();//ITEM
            }

            ResultsWriter.WriteEndElement();//CALCULATEDTOTALS
        }

        private void WriteFailure(ErrorCodes errorCode, string errorMessage)
        {
            SetErrorResult((int)errorCode, errorMessage);
        }
    }
}
