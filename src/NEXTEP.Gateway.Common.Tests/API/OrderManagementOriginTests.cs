using NEXTEP.Gateway.Common.API;
using Xunit;
using static Xunit.Assert;

namespace Common.API.Tests.API
{
    public class OrderManagementOriginTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        [InlineData(7)]
        public void Get_ExpectedKiosk_ReturnsKiosk(int orderOriginId)
        {
            string origin = OrderManagementOrigin.Get(orderOriginId);

            True(origin == "Kiosk");
        }

        [Fact]
        public void Get_Web_ReturnsOnline()
        {
            string origin = OrderManagementOrigin.Get(3, "WEB");

            True(origin == "Online");
        }

        [Fact]
        public void Get_WebMixedCase_ReturnsOnline()
        {
            string origin = OrderManagementOrigin.Get(3, "wEb");

            True(origin == "Online");
        }

        [Fact]
        public void Get_NotWeb_ReturnsMobile()
        {
            string origin = OrderManagementOrigin.Get(3, "otherthanweb");

            True(origin == "Mobile");
        }

        [Theory]
        [InlineData(5)]
        public void Get_ExpectedPOS_ReturnsPOS(int orderOriginId)
        {
            string origin = OrderManagementOrigin.Get(orderOriginId);

            True(origin == "POS");
        }

        [Theory]
        [InlineData(99)]
        public void Get_InvalidOrigin_ReturnsEmptyString(int orderOriginId)
        {
            string origin = OrderManagementOrigin.Get(orderOriginId);

            True(origin == string.Empty);
        }
    }
}
