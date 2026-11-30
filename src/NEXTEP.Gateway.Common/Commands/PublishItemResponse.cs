using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.Commands
{
    public class PublishItemResponse : BaseCommand
    {

        public override void Parse()
        {
            API.Logger.Publish(Log.LogLevel.Informational, string.Format("Publish Response received for company: {0}, location: {1}, commandxml: {2}", CompanyIdentifier, LocationIdentifier, CommandXmlString));
			try
			{
				string cat = CommandXml.DocumentElement.GetAttribute("publishitemcategory");
				string type = CommandXml.DocumentElement.GetAttribute("publishitemtype");
				PublishItemCategory ecat = (PublishItemCategory)Enum.Parse(typeof(PublishItemCategory), cat);
				PublishItemType etype = (PublishItemType)Enum.Parse(typeof(PublishItemType), type);

				PublishItemTracking.TrackPublishItemChange(Location.LocationId, ecat, etype, false);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
        }
    }
}