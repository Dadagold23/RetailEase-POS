namespace NEXTEP.Gateway.Common.API
{
    public static class OrderManagementOrigin
    {
        public static string Get(int orderOriginId, string orderPCId = "")
        {
            string origin = string.Empty;

            switch (orderOriginId)
            {
                case 0:
                case 6:
                case 7:
                    origin = "Kiosk";
                    break;
                case 3:
                    if (orderPCId.ToLower() == "web")
                    {
                        origin = "Online";
                    }
                    else if(orderPCId != string.Empty)
                    {
                        origin = "Mobile";
                    }
                    break;
                case 5:
                    origin = "POS";
                    break;
                default:
                    //will leave origin as string.empty
                    break;
            }
            return origin;
        }
    }
}
