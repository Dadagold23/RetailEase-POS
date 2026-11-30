using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class RssFeeds
    {
        /// <summary>
        /// Retuns the rss-feed.xml file for the given location
        /// </summary>
        public static string GetRssFeed(Locations loc)
        {
            Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
            Licensing.PublishSoftwareUpdate.FileTransferStream fts = update.DownloadLocationFile(loc.CompanyIdentifier, loc.LocationIdentifier, loc.Theme.ThemeName, "rss-feeds.xml");

            if (fts != null)
            {
                return System.Text.ASCIIEncoding.ASCII.GetString(fts.fileData);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetRssFeedList(Locations loc)
        {
            DataTable dt = new DataTable("RssFeeds");
            dt.Columns.Add("Name", Type.GetType("System.String"));

            string xml = GetRssFeed(loc);

            if (xml == null || xml.Length == 0)
            {
                return dt;
            }


            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);
            XmlNodeList feeds = doc.DocumentElement.SelectNodes("./RSSFEED");

            foreach (XmlNode feed in feeds)
            {
                string name = feed.Attributes["name"].Value;
                dt.Rows.Add(name);
            }

            return dt;
        }
    }
}
