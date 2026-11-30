using System;
using System.Net.Mail;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.IO;
using System.Text;
using System.Xml.Linq;
using System.Linq;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// This service will update the following tables with data from the Kiosks.
    /// Audit
    /// </summary>
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationAudits : System.Web.Services.WebService
    {

       
        [WebMethod]
        public Boolean UploadAudits(string companyIdentifier, string auditXMLData)
        {
            if (!PublicWSLogger.IsCallerAllowed(companyIdentifier, string.Empty, "LocationAudits", "UploadAudits"))
            {
                return true;
            }

            PublicWSLogger.LogWebService(companyIdentifier, string.Empty, "LocationAudits", "UploadAudits", false);
            /*
            return NEXTEP.Gateway.Common.API.AdminTool.AddAuditsFromXml(companyIdentifier, auditXMLData);
             */

            return true;
        }


		[WebMethod]
		public string GetConfigurationXmlForComparison(string locationId, string auditHeaderId1, string auditHeaderId2, string fileType, string configurationId)
		{
			try
			{
				Locations loc = Locations.GetLocation(locationId);

				DataRow row = Common.API.Configuration.GetConfigurationsForComparison(loc.CompanyId, locationId, auditHeaderId1, auditHeaderId2, configurationId);
				
				XDocument fileCompareDoc = new XDocument();

				XElement root = new XElement("FILES");
				fileCompareDoc.Add(root);

				XElement file1 = new XElement("FILE");
				file1.SetAttributeValue("filenumber", "1");
				file1.SetAttributeValue("auditheaderid", auditHeaderId1);

				if(!row.IsNull("publishtimestamp1"))
				{
					file1.SetAttributeValue("publishtimestamp", row["publishtimestamp1"].ToString());
				}
						
				if (!row.IsNull("configuration1"))
				{
					// remove all comments and add the config file to the return doc
					XDocument config1 = XDocument.Parse(row["configuration1"].ToString());
					config1.DescendantNodes().OfType<XComment>().Remove();

					if (fileType.ToLower() == "tmprofile")
					{
						XElement serverconfig =  config1.Root.Elements("FILE").Where(x =>
								x.Attribute("name").Value == "NEXTEP.POP.Server.Manager.exe.config").FirstOrDefault();

						if (serverconfig != null)
						{
							file1.Add(serverconfig);
						}

						XElement kioskconfig = config1.Root.Elements("FILE").Where(x => x.Attribute("name").Value == "kiosk.xml").FirstOrDefault();

						if (kioskconfig != null)
						{
							file1.Add(kioskconfig);
						}

						XElement paymentprofile = config1.Root.Elements("FILE").Where(x => x.Attribute("name").Value == "payment-profiles.xml").FirstOrDefault();

						if (paymentprofile != null)
						{
							file1.Add(paymentprofile);
						}
					}
					else
					{
						file1.Add(config1.Root);
					}



							
				}
				root.Add(file1);


				XElement file2 = new XElement("FILE");
				file2.SetAttributeValue("filenumber", "2");
				file2.SetAttributeValue("auditheaderid", auditHeaderId2);

				if (!row.IsNull("publishtimestamp2"))
				{
					file1.SetAttributeValue("publishtimestamp", row["publishtimestamp2"].ToString());
				}
						
				if (!row.IsNull("configuration2"))
				{
					// remove all comments and add the config file to the return doc
					XDocument config2 = XDocument.Parse(row["configuration2"].ToString());
					config2.DescendantNodes().OfType<XComment>().Remove();

					if (fileType.ToLower() == "tmprofile")
					{
						XElement serverconfig = config2.Root.Elements("FILE").Where(x =>
								x.Attribute("name").Value == "NEXTEP.POP.Server.Manager.exe.config").FirstOrDefault();

						if (serverconfig != null)
						{
							file2.Add(serverconfig);
						}

						XElement kioskconfig = config2.Root.Elements("FILE").Where(x => x.Attribute("name").Value == "kiosk.xml").FirstOrDefault();

						if (kioskconfig != null)
						{
							file2.Add(kioskconfig);
						}

						XElement paymentprofile = config2.Root.Elements("FILE").Where(x => x.Attribute("name").Value == "payment-profiles.xml").FirstOrDefault();

						if (paymentprofile != null)
						{
							file2.Add(paymentprofile);
						}
					}
					else
					{
						file2.Add(config2.Root);
					}
				}
				root.Add(file2);


				return fileCompareDoc.ToString();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return "";
			}
		}
       
    }
}
