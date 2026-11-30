using System;
using System.Xml;
using NEXTEP.Common.Ordering;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    /// <summary>
    /// ConsolidateOrder is called at the end of ordering to combine items that are the same.
    /// </summary>
    public class ConsolidateOrder : XmlRequestCommand
    {
        public ConsolidateOrder(XmlDocument xml)
            : base(xml)
        { }

        public override string Name
        {
            get
            {
                return "CONSOLIDATEORDER";
            }
        }


        protected override string Parse()
        {
            try
            {
                Order order = Utility.CurrentOrder;
                order.Consolidate();

                string result = "";
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                settings.ConformanceLevel = ConformanceLevel.Fragment;
                settings.CloseOutput = false;
                using (System.IO.StringWriter stringWriter = new System.IO.StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
                    {
                        writer.WriteStartElement("CONSOLIDATEORDERRESPONSE");
                        order.Write(writer);

                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            return "<CONSOLIDATEORDERRESPONSE></CONSOLIDATEORDERRESPONSE>";
        }
    }
}
