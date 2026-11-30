using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.Common.API;
using System;
using Xunit;

namespace NEXTEP.Gateway.API.Tests
{
    public class OrderRemoteVoidStatusTests
    {
        private decimal _remoteVoidMaxOrderAge = 24; 

        [Fact]
        public void IsRemoteVoidable_NullOrderManagement_ReturnsFalse()
        {
            OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();
            DateTime orderDateTimeLimit = GetStandardOrderDateTimeLimit();

            bool isRemoteVoidable = orderRemoteVoidStatus.IsRemoteVoidable(null, _remoteVoidMaxOrderAge, orderDateTimeLimit);

            Assert.False(isRemoteVoidable);
        }

        [Fact]
        public void IsRemoteVoidable_NullOrderId_ReturnsFalse()
        {
            OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();
            OrderManagement orderManagement = GetStandardOrderManagement();
            orderManagement.OrderId = null;
            DateTime orderDateTimeLimit = GetStandardOrderDateTimeLimit();

            bool isRemoteVoidable = orderRemoteVoidStatus.IsRemoteVoidable(orderManagement, _remoteVoidMaxOrderAge, orderDateTimeLimit);

            Assert.False(isRemoteVoidable);
        }

        [Fact]
        public void IsRemoteVoidable_EmptyOrderId_ReturnsFalse()
        {
            OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();
            OrderManagement orderManagement = GetStandardOrderManagement();
            orderManagement.OrderId = string.Empty;
            DateTime orderDateTimeLimit = GetStandardOrderDateTimeLimit();

            bool isRemoteVoidable = orderRemoteVoidStatus.IsRemoteVoidable(orderManagement, _remoteVoidMaxOrderAge, orderDateTimeLimit);

            Assert.False(isRemoteVoidable);
        }

        [Fact]
        public void IsRemoteVoidable_IsVoidFalse_ReturnsFalse()
        {
            OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();
            OrderManagement orderManagement = GetStandardOrderManagement();
            orderManagement.IsVoidable = false;
            DateTime orderDateTimeLimit = GetStandardOrderDateTimeLimit();

            bool isRemoteVoidable = orderRemoteVoidStatus.IsRemoteVoidable(orderManagement, _remoteVoidMaxOrderAge, orderDateTimeLimit);

            Assert.False(isRemoteVoidable);
        }

        [Fact]
        public void IsRemoteVoidable_OrderDateGreaterThanLimit_ReturnsFalse()
        {
            OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();
            OrderManagement orderManagement = GetStandardOrderManagement();
            
            //1 second more than 24 hours after the limit
            DateTime orderDateTimeLimit = new DateTime(2022, 10, 1, 10, 1, 2);

            bool isRemoteVoidable = orderRemoteVoidStatus.IsRemoteVoidable(orderManagement, _remoteVoidMaxOrderAge, orderDateTimeLimit);

            Assert.False(isRemoteVoidable);
        }

        [Fact]
        public void IsRemoteVoidable_ValidOrderToRemoteVoid_ReturnsTrue()
        {
            OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();
            OrderManagement orderManagement = GetStandardOrderManagement();
            DateTime orderDateTimeLimit = GetStandardOrderDateTimeLimit();

            bool isRemoteVoidable = orderRemoteVoidStatus.IsRemoteVoidable(orderManagement, _remoteVoidMaxOrderAge, orderDateTimeLimit);

            Assert.True(isRemoteVoidable);
        }

        private DateTime GetStandardOrderDateTimeLimit()
        {
            DateTime orderDateTimeLimit = new DateTime(2022, 10, 1, 10, 1, 1);
            return orderDateTimeLimit;
        }

        private OrderManagement GetStandardOrderManagement()
        {
            OrderManagement orderManagement = new OrderManagement
            {
                OrderId = "123",
                IsVoidable = true,
                OrderDate = new DateTime(2022, 9, 30, 10, 1, 1)
            };

            return orderManagement;
        }
    }
}
