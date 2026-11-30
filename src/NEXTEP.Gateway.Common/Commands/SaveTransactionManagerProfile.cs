using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    class SaveTransactionManagerProfile : BaseCommand
    {
        public override void Parse()
        {
            //save the profile to the DB
            XmlElement profile = (XmlElement) CommandXml.DocumentElement.SelectSingleNode("./profile");
            if (profile == null)
            {
                profile = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./PROFILE");
            }

            // process the primary tm profile, if it is not null. otherwise, check to see if the secondary tm profile
            if (profile != null)
            {
                API.Configuration config = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, this.Location);
                config.Update(profile.OuterXml, "SaveTransactionManagerProfile Command", false); //do not need to set publish flag to true
            }
            else
            {
                profile = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./STMPROFILE");
                if (profile != null)
                {
                    API.Configuration config = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.STMProfile, this.Location);
                    config.Update(profile.OuterXml, "SaveTransactionManagerProfile Command - Secondary", false); //do not need to set publish flag to true

                    // if any locations exist in the primary tm, but they are missing from the secondary tm, return them in the results
                    // verify that the payment profile and server manager config are the same for the ptm and stm
                    List<API.StmDescrepancies> stmDescrepancies = Common.API.Configuration.CheckSecondaryTMForDescrepancies(this.Location.CompanyId, this.Location.LocationIdentifier);
                    List<string> missingLocations = new List<string>();
                    bool updatePaymentProfile = false;
                    bool updateServerManagerConfig = false;

                    if (stmDescrepancies.Count > 0)
                    {
                        // filter out the missing locations, and invalid xml files
                        foreach (API.StmDescrepancies stmDescrepancy in stmDescrepancies)
                        {
                            switch (stmDescrepancy.SettingName.ToLower())
                            {
                                case "location":
                                    if (stmDescrepancy.SettingId != string.Empty)
                                    {
                                        missingLocations.Add(stmDescrepancy.SettingId);
                                    }
                                    break;
                                case "paymentprofile":
                                    updatePaymentProfile = true;
                                    break;
                                case "configuration":
                                    updateServerManagerConfig = true;
                                    break;
                                default:
                                    break;
                            }
                        }
                        // create the resultsxml
                        ResultsWriter.WriteStartElement("STMDESCREPANCIES");
                        if (missingLocations.Count > 0)
                        {
                            // add missing locations
                            ResultsWriter.WriteStartElement("MISSINGLOCATIONS");
                            foreach (string loc in missingLocations)
                            {
                                if (loc.Length > 0)
                                {
                                    API.Locations locInfo = API.Locations.GetLocation(this.Location.CompanyId, loc);

                                    ResultsWriter.WriteStartElement("LOCATION");
                                    ResultsWriter.WriteAttributeString("id", locInfo.LocationId);
                                    ResultsWriter.WriteAttributeString("locnumber", locInfo.LocationIdentifier);
                                    ResultsWriter.WriteEndElement();
                                }
                            }
                            ResultsWriter.WriteEndElement();
                        }

                        // check if the primary tm profile needs to be returned due to an invalid payment profile or server manager config file
                        if (updatePaymentProfile || updateServerManagerConfig)
                        { 
                            API.Configuration primaryTMProfile = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, this.Location);
                            string tmProfileXml = primaryTMProfile.GetConfiguration();
                            if (tmProfileXml != null)
                            {
                                XmlDocument tmProfileXmlDoc = new XmlDocument();
                                tmProfileXmlDoc.LoadXml(tmProfileXml);

                                // add the primary tm xml, set the update values to true if the xml files need to be updated
                                ResultsWriter.WriteStartElement("PRIMARYTMPROFILE");
                                ResultsWriter.WriteAttributeString("updatepaymentprofile", updatePaymentProfile.ToString().ToLower());
                                ResultsWriter.WriteAttributeString("updateservermanagerconfig", updateServerManagerConfig.ToString().ToLower());
                                ResultsWriter.WriteRaw(tmProfileXmlDoc.DocumentElement.OuterXml);
                                ResultsWriter.WriteEndElement();
                            }
                        }
                        ResultsWriter.WriteEndElement();
                    }
                }
            }
        }
    }
}
