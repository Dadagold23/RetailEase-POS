using NEXTEP.Gateway.Common.API;
using System.Text.RegularExpressions;
using Xunit;
using static Xunit.Assert;

namespace Common.API.Tests
{
    public class SoftwareVersionNumberTests
    {
        private SoftwareVersionNumber _version;

        public SoftwareVersionNumberTests()
        {
            _version = new SoftwareVersionNumber();
        }

        // display name is a lot of text on the one line, looks more cluttered.
        // maybe display name should be mandatory for a theory but not for a fact?

        [Theory(DisplayName = "CompareFeatureAndTMVersion(): Returns False: ")]
        [InlineData("8.0.19.1107", "")]
        [InlineData("", "8.0.19.1107")]
        public void TMorFeatureVersionIsEmptyString_ReturnFalse(string FeatureVersion, string TMVersion)
        {
            False(_version.CompareFeatureAndTMVersion(FeatureVersion, TMVersion));
        }

        [Theory(DisplayName = "CompareFeatureAndTMVersion(): Returns False: ")]
        [InlineData("AlphaTest", "8.0.19.1107")]
        [InlineData("8.0.19.1107", "AlphaTest")]
        public void TMorFeatureVersionIsInvalidInt32_ReturnFalse(string FeatureVersion, string TMVersion)
        {
            False(_version.CompareFeatureAndTMVersion(FeatureVersion, TMVersion));
        }        

        [Fact(DisplayName = "CompareFeatureAndTMVersion(): Both Have Vesion Number, TM Is Smaller. Return False.")]
        public void BothHaveVersionNumbesr_TMIsSmallerThanFeature_ReturnFalse()
        {
            False(_version.CompareFeatureAndTMVersion("8.0.19.1107", "7.0.19.1107"));
        }
        [Fact]
        public void BothHaveVersionNumbesr_TMIsSmallerThanFeature_ReturnFalses()
        {
            False(_version.CompareFeatureAndTMVersion("8.0.19.1107", "7.0.19.1107"));
        }
        [Fact(DisplayName = "CompareFeatureAndTMVersion(): Both Have Version Number, TM Is Greater. Return True.")]
        public void BothHaveVersionNumber_TMIsGreaterThanFeature_ReturnTrue()
        {
            True(_version.CompareFeatureAndTMVersion("7.0.19.1010", "8.0.19.1107"));
        }
        [Theory(DisplayName = "CompareFeatureAndTMVersion(): Disimilar length version numbers, TM is larger. Return True.")]
        [InlineData("7.0.19.1101", "8")]
        [InlineData("7.1", "8")]
        [InlineData("8", "8")]
        public void BothHaveVersionNumber_TMIsGreaterThanFeature_ReturnTrues(string featureVersion, string tmVersion)
        {
            True(_version.CompareFeatureAndTMVersion(featureVersion, tmVersion));
        }
    }
}
