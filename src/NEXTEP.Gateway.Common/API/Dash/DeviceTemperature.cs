using System;
using System.Xml;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.Dash
{
    /// <summary>
    /// Helper class for working with device temperatures.
    /// This is the interal temperature of a drive-thru kiosk, for example.
    /// </summary>
    public class DeviceTemperature
    {
        public bool TemperatureRangeValid { get; private set; }
        public double LowTemp { get; private set; }
        public double HighTemp { get; private set; }
        public double Temperature { get; private set; }
        public string ForeColor { get; private set; }
        public string BackColor { get; private set; }
        public string Device { get; private set; }
        public string TimeStamp { get; private set; }

        public DeviceTemperature(Locations location, string device, double temperature, string timestamp)
        {
            Temperature = temperature;
            LoadTemperatureSettings(location);
            
            Device = device;
            TimeStamp = timestamp;
        }

        private void LoadTemperatureSettings(Locations location)
        {
            TemperatureRangeValid = false;
            double lowTemp;
            double highTemp;

            Common.API.Configuration configAPI = new Common.API.Configuration(ConfigurationFileType.SystemXml, location);
            XmlDocument locationSystemXml = configAPI.Get();
            if (locationSystemXml != null)
            {
                XmlElement temperatureXml = (XmlElement)locationSystemXml.SelectSingleNode("//TEMPERATUREMONITOR");
                if (temperatureXml != null)
                {
                    if (Double.TryParse(temperatureXml.GetAttribute("low"), out lowTemp) && Double.TryParse(temperatureXml.GetAttribute("high"), out highTemp))
                    {
                        TemperatureRangeValid = true;
                        LowTemp = lowTemp;
                        HighTemp = highTemp;
                    }
                }
            }
            LoadDeviceColor();
        }


        public void LoadDeviceColor()
        {
            BackColor = "none";
            ForeColor = "black";
            if (TemperatureRangeValid)
            {
                ForeColor = "white";
                if (Temperature < LowTemp)
                {
                    BackColor = "blue";
                }
                else if (Temperature > HighTemp)
                {
                    BackColor = "red";
                }
                else
                {
                    BackColor = "green";
                }
            }
        }
    }
}
