using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    class SaveConfiguration : BaseCommand
    {
        public override void Parse()
        {
            NEXTEP.Common.Enumerations.ConfigurationFileType fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml;

            if (string.IsNullOrEmpty(CommandXml.DocumentElement.GetAttribute("filetype")))
            {
                //save the configuration files to the db
                foreach (XmlNode child in CommandXml.DocumentElement.ChildNodes)
                {
                    bool save = false;
                    switch (child.Name.ToUpper())
                    {
                        case "KIOSKS":
                        case "DEVICES":
                            fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml;
                            save = true;
                            break;
                        case "SYSTEM":
                            fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml;
                            save = true;
                            break;
                        case "PRINTRULES":
                            fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.PrintJobs;
                            save = true;
                            break;
                        case "DISCOUNTS":
                            fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML;
                            save = true;
                            break;
                        case "PAYMENTBUTTONS":
                            // POS Payment Buttons.
                            fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.POSPaymentButtons;
                            save = true;
                            break;
                        case "LTOBUCKET":
                            // POS Payment Buttons.
                            fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.LTOBucket;
                            save = true;
                            break;
                        case "ENVIRONMENTS":
                            fileType = NEXTEP.Common.Enumerations.ConfigurationFileType.EnvironmentInfo;
                            save = true;
                            break;
                    }

                    if (save)
                    {
                        API.Configuration config = new API.Configuration(fileType, this.Location);
                        config.Update(child.OuterXml, "SaveConfiguration Command", false);
                    }
                }
            }
            else
            {
                API.Configuration config;
                NEXTEP.Common.Enumerations.ConfigurationFileType type = (NEXTEP.Common.Enumerations.ConfigurationFileType)NEXTEP.Common.Enumerations.ConfigurationFileType.Parse(typeof(NEXTEP.Common.Enumerations.ConfigurationFileType), CommandXml.DocumentElement.GetAttribute("filetype"));
                switch (type)
                {
                    case NEXTEP.Common.Enumerations.ConfigurationFileType.VerificationXML:
                        config = new API.Configuration(type, this.Location);
						config.Update(CommandXml.DocumentElement.SelectSingleNode("VERIFICATION").OuterXml, "SaveConfiguration Command", false);
                        break;
                }
            }
        }
    }
}
