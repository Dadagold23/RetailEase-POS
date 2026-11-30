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
    public class SaveConfigXmlResponse : BaseCommand
    {
        public override void Parse()
        {
			try
			{
				API.Logger.Publish(Log.LogLevel.Informational, string.Format("SaveConfigXmlResponse received for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));


				// NEW Publish Item Tracking Style
				int fileType = int.Parse(CommandXml.DocumentElement.GetAttribute("type")) + PublishItemTracking.CONFIGURATION_FILE_TYPE_ENUMERATION_TO_PUBLISH_ITEM_TYPE_ENUMERATION_CONVERSION_RATIO_NUMBER;
				PublishItemType pit = (PublishItemType)Enum.Parse(typeof(PublishItemType), fileType.ToString());
				PublishItemTracking.TrackPublishItemChange(Location.LocationId, PublishItemCategory.CongifurationData, pit, false);
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
        }
    }
}
