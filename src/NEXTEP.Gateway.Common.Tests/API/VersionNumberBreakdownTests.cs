using NEXTEP.Gateway.Common.API;
using Xunit;
using static Xunit.Assert;

namespace Common.API.Tests.API
{
	public class VersionNumberBreakdownTests
	{
        private VersionNumberBreakdown _numberBreakdown;

        public VersionNumberBreakdownTests()
        {
            _numberBreakdown = new VersionNumberBreakdown();
        }

        [Theory(DisplayName = "VersionNumberIsInvalid(): invalid input returns null.")]
        [InlineData("a")]
        [InlineData("0")]
        public void WhenNotAValidInt32Input_ReturnNull(string versionNumber)
        {
            False(_numberBreakdown.IsValidVersionNumber(versionNumber));
        }

        [Theory(DisplayName = "Constructor(): Invalid version number sets properties to -1.")]
        [InlineData("a")]
        [InlineData("0")]
        public void WhenNotAValidInt32Input_ReturnWithNegativeOne(string versionNumber)
        {
            _numberBreakdown = new VersionNumberBreakdown(versionNumber);
            NotNull(_numberBreakdown);
            Equal(-1, _numberBreakdown.MajorVersion);
            Equal(-1, _numberBreakdown.MinorVersion);
            Equal(-1, _numberBreakdown.DecadeYear);
            Equal(-1, _numberBreakdown.MonthDay);
        }
        [Theory(DisplayName = "BreakdownVersionNumber(): Valid integer input. Single part version, returns breakdown.")]
        [InlineData("1")]
        [InlineData("12")]
        public void InputIsSingleInt_ReturnsBreakdownInitializedToZero(string versionNumber)
        {
            _numberBreakdown = new VersionNumberBreakdown(versionNumber);
            NotNull(_numberBreakdown);
            Equal(int.Parse(versionNumber), _numberBreakdown.MajorVersion);
            Equal(0, _numberBreakdown.MinorVersion);
            Equal(0, _numberBreakdown.DecadeYear);
            Equal(0, _numberBreakdown.MonthDay);
        }

        [Fact(DisplayName = "BreakdownVersionNumber(): Valid version is in two parts. returns breakdown.")]
        public void InputHasTwoParts_ReturnsMajorAndMinorVersion()
        {
            _numberBreakdown = new VersionNumberBreakdown("1.2");
            NotNull(_numberBreakdown);
            Equal(1, _numberBreakdown.MajorVersion);
            Equal(2, _numberBreakdown.MinorVersion);
            Equal(0, _numberBreakdown.DecadeYear);
            Equal(0, _numberBreakdown.MonthDay);
        }

        [Fact(DisplayName = "BreakdownVersionNumber(): Valid version is in three parts. returns breakdown.")]
        public void InputHasThreeParts_ReturnsMajorMinorDecadeYear()
        {
            _numberBreakdown = new VersionNumberBreakdown("1.2.3");
            NotNull(_numberBreakdown);
            Equal(1, _numberBreakdown.MajorVersion);
            Equal(2, _numberBreakdown.MinorVersion);
            Equal(3, _numberBreakdown.DecadeYear);
            Equal(0, _numberBreakdown.MonthDay);
        }

        [Fact(DisplayName = "BreakdownVersionNumber(): Valid version is in four parts. Returns breakdown.")]
        public void InputHasFourParts_ReturnsMajorMinorDecadeYearMonthDay()
        {
            _numberBreakdown = new VersionNumberBreakdown("1.2.3.4");
            NotNull(_numberBreakdown);
            Equal(1, _numberBreakdown.MajorVersion);
            Equal(2, _numberBreakdown.MinorVersion);
            Equal(3, _numberBreakdown.DecadeYear);
            Equal(4, _numberBreakdown.MonthDay);
        }

        [Fact(DisplayName = "FormatAsInteger(): Invalid version number. returns -1.")]
        public void VersionNumberIsInvalid_ReturnsNegativeOne()
        {
            _numberBreakdown = new VersionNumberBreakdown("0.0.0.0");
            Equal(-1, _numberBreakdown.FormatAsInteger());
        }
        [Theory(DisplayName = "FormatAsInteger(): Valid version number. returns valid integer with minimum magnitude 9.")]
        [InlineData("8.0.0.0", 800000000)]
        [InlineData("1.2.3.4", 102030004)]
        [InlineData("7.0.19.1101", 700191101)]
        public void VersionNumberIsValid_ReturnAFormattedInt(string version, int formattedNumber)
        {
            _numberBreakdown = new VersionNumberBreakdown(version);
            Equal(formattedNumber, _numberBreakdown.FormatAsInteger());
        }
    }
}
