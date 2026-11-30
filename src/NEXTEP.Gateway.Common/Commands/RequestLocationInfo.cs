using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Data;
namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// returns information about the requested location.
    /// </summary>
    class RequestLocationInfo : BaseCommand
    {
        public override void Parse()
        {
            //sample return data:
            /*
             <LOCATION id="ZOU0002" name="#2 Zoup!" address1="29177 Northwestern Hwy." address2="" 
             * city="Southfield" state="MI" zip="48034" description="" direction="" 
             * phone="2487992800" fax="2487992882" email="zoup2@zoupco.net" >
                <ATTRIBUTE name="Distribute Center" value="Wixom" />
                <ATTRIBUTE name="Delivery Days" value="M,W,F" />
                </LOCATION>
                */

            string searchcriteria = CommandXml.DocumentElement.GetAttribute("searchcriteria");
            string returnall = CommandXml.DocumentElement.GetAttribute("returnall");
            ResultsWriter.WriteStartElement("LOCATIONS");

            if (returnall.ToLower() != "true")
            {
                WriteLocation(Location);
            }
            else
            {
                //write out all locations that are tied to this company.
                List<API.Locations> locations= API.Locations.GetAllLocationsForCompany(Company);
                foreach (API.Locations location in locations)
                {
                    if (location.SupportState == API.SupportStateType.Active &&(searchcriteria.Length == 0 || 
                        location.LocationIdentifier.IndexOf(searchcriteria) >= 0 ||
                        location.Name.IndexOf(searchcriteria) >= 0) ||
                        location.State == searchcriteria)
                    {
                        WriteLocation(location);
                    }
                }
            }

            ResultsWriter.WriteEndElement();
            ResultsWriter.Close();
        }

        private void WriteLocation(API.Locations location)
        {
            ResultsWriter.WriteStartElement("LOCATION");

            ResultsWriter.WriteAttributeString("id", location.LocationIdentifier);
            ResultsWriter.WriteAttributeString("address1", location.AddressLine1 ?? string.Empty);
            ResultsWriter.WriteAttributeString("address2", location.AddressLine2 ?? string.Empty);
            ResultsWriter.WriteAttributeString("city", location.City ?? string.Empty);
            ResultsWriter.WriteAttributeString("state", location.State ?? string.Empty);
            ResultsWriter.WriteAttributeString("zip", location.PostalCode ?? string.Empty);
            ResultsWriter.WriteAttributeString("description", location.Description ?? string.Empty);
            ResultsWriter.WriteAttributeString("direction", location.Directions ?? string.Empty);
            ResultsWriter.WriteAttributeString("phone", location.Phone ?? string.Empty);
            ResultsWriter.WriteAttributeString("fax", location.Fax ?? string.Empty);
            ResultsWriter.WriteAttributeString("email", location.Email ?? string.Empty);
            ResultsWriter.WriteAttributeString("name", location.Name ?? string.Empty);
            ResultsWriter.WriteAttributeString("theme", location.Theme.ThemeName ?? string.Empty);

            DataSet ds = location.GetAllAttributes();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                ResultsWriter.WriteStartElement("ATTRIBUTE");
                ResultsWriter.WriteAttributeString("name", dr["Name"].ToString());
                ResultsWriter.WriteAttributeString("value", dr["Value"].ToString());
                ResultsWriter.WriteEndElement();
            }

            ResultsWriter.WriteEndElement();
        }
    }
}
