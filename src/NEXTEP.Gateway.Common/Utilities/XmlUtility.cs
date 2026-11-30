using System.Xml;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class XmlUtility
    {
        //Return the attribute value if it exists, otherwise return empty string.
        public static string GetAttributeValue(XmlNode node, string attributeName)
        {
            return (node != null && node.Attributes[attributeName] != null) ? node.Attributes[attributeName].Value.ToString() : string.Empty;
        }

        /// <summary>
        /// Check integrity of an XML string.
        /// </summary>
        /// <param name="xml"></param>
        /// <returns>True if it is valid; false if it is invalid.</returns>
        public static bool IsValidXml(string xml)
        {
            // Note: Microsoft SQL Server allows inserting empty string in an XML column, and a plain
            // text string without any tags. This might be considered valid to SQL, but it considered
            // invalid by this method.

             // For this method it is invalid if it is null, empty, or whitespace.
             // If the XML string can't be loaded with LoadXml, it is invalid.

            // Default the result to false.
            bool result = false;

            // Make sure it is not null or whitespace.
            if (!string.IsNullOrWhiteSpace(xml))
            {
                XmlDocument doc = new XmlDocument();
                try
                {
                    // Try to load the XML document from the specified string.
                    doc.LoadXml(xml);

                    // If it succeeds, it is probably valid XML.
                    result = true;
                }
                catch (XmlException)
                {
                    // .LoadXml throws an XmlException if there is a load or parse error in the XML.
                    result = false;
                }
            }

            // Return the result.
            return result;
        }

        /// <summary>
        /// An XmlDocument is valid if it is not null or empty.
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        public static bool IsValidXmlDoc(XmlDocument doc)
        {
            bool result = false;
            if (doc != null)
            {
                // If it has at least one node it is valid XML.
                result = doc.ChildNodes.Count >= 1;
            }
            return result;
        }

        public static object GetXMLPropertyValue(string property, XmlElement xml)
        {
            if (xml != null && !string.IsNullOrWhiteSpace(xml.GetAttribute(property)))
            {
                return xml.GetAttribute(property);
            }
            else
            {
                return null;
            }
        }

    }
}
