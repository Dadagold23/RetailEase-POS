
using NEXTEP.Gateway.Web.MenuManagement;
using Xunit;
using static Xunit.Assert;

namespace Gateway.Web.Tests
{
    public class DMDTests
    {
        [Fact]
        public void WhenDMDIsUnassigned_ReturnTrue()
        {
            DMD dmd = new DMD();
            True(dmd.CanDisplayOnDevicePlaylist("", "unassigned", false));
        }
        [Theory]
        [InlineData("EMPTY.SWF", "test")]
        [InlineData("empty.swf", "test")]
        [InlineData("TEST.XML", "test")]
        [InlineData("test.xml", "test")]
        [InlineData("TEST.MP4", "DDMD")]
        [InlineData("test.mp4", "DDMD")]
        [InlineData("TEST.WEBM", "DDMD")]
        [InlineData("test.webm", "DDMD")]
        [InlineData("TEST.HTML", "DDMD")]
        [InlineData("test.html", "DDMD")]
        [InlineData("TEST.SWF", "DMD")]
        [InlineData("test.swf", "DMD")]
        public void WhenFileIsBad_ReturnFalse(string fileName, string deviceType)
        {
            DMD dmd = new DMD();
            False(dmd.CanDisplayOnDevicePlaylist(fileName, deviceType, false));
        }
        [Theory]
        [InlineData("test.png", "DDMD")]
        [InlineData("test.png", "DMD")]
        [InlineData("test.swf", "DDMD")]
        [InlineData("test.html", "DMD")]
        [InlineData("test.jpg", "DDMD")]
        [InlineData("test.jpg", "DMD")]
        public void WhenFileIsGood_ReturnTrue(string fileName, string deviceType)
        {
            DMD dmd = new DMD();
            True(dmd.CanDisplayOnDevicePlaylist(fileName, deviceType, false));
        }
    }
}
