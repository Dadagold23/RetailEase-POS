
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace NEXTEP.Gateway.Web
{
    public class DeltaItemsForPublishing
    {
        private bool CannotFindDuplicateItem(string posid)
        {
            return CurrentTrackedList.Where(x => x.Contains($"posid=\"{posid}\"")).Count() <= 0;
        }
        private object GetXMLPropertyValue(string property, XmlElement xml)
        {
            if (xml != null && !string.IsNullOrWhiteSpace(xml.GetAttribute(property)))
                return xml.GetAttribute(property);
            else
                return null;
        }

        public List<string> SavedSessionList { get; set; }
        public List<string> CurrentTrackedList { get; set; }

        public DeltaItemsForPublishing(List<string> savedSessionList, List<string> currentTrackedList)
        {
            SavedSessionList = savedSessionList;
            CurrentTrackedList = currentTrackedList;
        }
        public List<string> GetUpdatedDeltaList()
        {
            if (SavedSessionList == null)
                return CurrentTrackedList;

            if (CurrentTrackedList == null)
                return SavedSessionList;

            if (SavedSessionList.Count == 0 && CurrentTrackedList.Count == 0)
                return null;

            List<string> combinedList = new List<string>();

            foreach (string item in SavedSessionList)
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(item);

                string sessionItemPosId = (string)GetXMLPropertyValue("posid", doc.DocumentElement);

                if (CannotFindDuplicateItem(sessionItemPosId))
                {
                    combinedList.Add(item);
                }
            }

            combinedList.AddRange(CurrentTrackedList);

            return combinedList;
        }
    }
}