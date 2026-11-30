using System;
using System.Xml;
using Newtonsoft.Json;

namespace NEXTEP.Gateway.Common.Utilities
{
    /// <summary>
    /// Utility class for converting JSON to XML, XML to JSON, and similar functions.
    /// </summary>
    public class JsonUtility
    {
        #region Constants
        
        // Exception strings in one spot for easy modification and exception lookup.
        private const string _EXCEPTION_JSON_TO_XML = "Exception converting JSON to XML.";
        private const string _EXCEPTION_XML_TO_JSON = "Exception converting XML to JSON.";
        
        #endregion
          
        /// <summary>
        /// Check integrity of a JSON string.
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public static bool IsValidJson(string json)
        {
            // Default the result to invalid JSON.
            bool result = false;

            // It is automatically invalid if the string is null or empty.
            // JSON must begin with { or [
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    // Try to deserialize the string.
                    JsonConvert.DeserializeObject<Object>(json);

                    // If it succeeds without an exception, it's probably valid JSON.
                    result = true;
                }
                catch (JsonException)
                {
                    // This is the exception thrown when an error occurs durring JSON serialization
                    // or deserialization.
                    result = false;
                }
            }

            // Return the result.
            return result;
        }

        /// <summary>
        /// Wrapper method for converting JSON to XML.
        /// Throws a ConversionException if there is any exception deserializing the JSON.
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public static XmlDocument JsonToXmlDoc(string json)
        {
            XmlDocument doc;
            try
            {
                // "Deserialized the XML node from a JSON string."
                doc = JsonConvert.DeserializeXmlNode(json);
            }
            catch (JsonSerializationException ex)
            {
                // "This exception is thrown when an error occurs during JSON serialization or deserialization."
                throw new JsonSerializationException(_EXCEPTION_JSON_TO_XML, ex);
            }
            return doc;
        }

        /// <summary>
        /// Wrapper method for converting XML to JSON.
        /// Throws a ConversionException if there is any exception serializing the JSON.
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        public static string XmlDocToJson(XmlDocument doc)
        {
            string json;
            try
            {
                // "Serializes the XML node to a JSON string."
                json = JsonConvert.SerializeXmlNode(doc);
            }
            catch (JsonSerializationException ex)
            {
                // "This exception is thrown when an error occurs during JSON serialization or deserialization."
                throw new JsonSerializationException(_EXCEPTION_XML_TO_JSON, ex);
            }
            return json;
        }
    }
}