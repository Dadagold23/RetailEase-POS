using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class SaveItemRank : XmlRequestCommand
    {
        public SaveItemRank(XmlDocument xml)
            : base(xml)
        {
        }
        public override string Name
        {
            get { return "SAVEITEMRANK"; }
        }

        protected override string Parse()
        {
            return "";
        }
    }
}