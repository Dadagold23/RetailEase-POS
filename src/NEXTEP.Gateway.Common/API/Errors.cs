using System;
using System.Data;
using System.Configuration;
using System.Xml;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Common.API
{
    public class Errors : IDisposable
    {
        #region \\\\\ Properties \\\\\
        private bool disposed = false;
        #endregion

        #region \\\\\ Methods \\\\\
        public static string GetErrorCodeText(string xmlDocument, string errorCode)
        {
            XmlTextReader oReader = new XmlTextReader(xmlDocument);
            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.Load(oReader);

                XmlElement oElement = oDoc.DocumentElement;
                XmlNode oNode = oElement.SelectSingleNode("//error[@id='" + errorCode + "']");
                XmlAttribute oAttribute = oNode.Attributes["text"];
                return oAttribute.Value;
            }
            catch (Exception ex)
            {
                string test = ex.Message;
                return "An error has occurred. Please contact an administrator.";
            }
            finally
            {
                oReader.Close();
            }
        }
        #endregion

        #region \\\\\ Dispose \\\\\
        public void Dispose()
        {
            // dispose of the managed and unmanaged resources
            Dispose(true);

            // tell the GC that the Finalize process no longer needs
            // to be run for this object.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposeManagedResources)
        {
            // process only if mananged and unmanaged resources have
            // not been disposed of.
            if (!this.disposed)
            {
                if (disposeManagedResources)
                {
                    // dispose managed resources                    
                }
                // dispose unmanaged resources
                disposed = true;
            }
            else
            {
                // do nothing
            }
        }
        #endregion
    }
}
