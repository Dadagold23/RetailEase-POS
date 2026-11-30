using System;

namespace NEXTEP.Gateway.OrderProcess.Item
{
    public class AutoModifier
    {
        private string _name;
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }

        private string _posId;
        public string POSId
        {
            get
            {
                return _posId;
            }
            set
            {
                _posId = value;
            }
        }
    }
}