using NEXTEP.Gateway.Common.API;
using System;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to determine if order is remote voidable.
    /// </summary>
    public class OrderRemoteVoidStatus
    {
        /// <summary>
        /// Check if this order is remote voidable.
        /// </summary>
        /// <returns>True if voidable, false if not voidable.</returns>
        public bool IsRemoteVoidable(OrderManagement orderManagement, decimal remoteVoidMaxOrderAge, DateTime orderDateTimeLimit)
        {
            try
            {
                if (orderManagement == null || string.IsNullOrWhiteSpace(orderManagement.OrderId) || !orderManagement.IsVoidable)
                {
                    return false;
                }

                if (orderDateTimeLimit > orderManagement.OrderDate.AddHours((double)remoteVoidMaxOrderAge))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }

            return true;
        }
    }
}