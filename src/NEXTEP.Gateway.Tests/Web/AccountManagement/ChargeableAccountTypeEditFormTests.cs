using Newtonsoft.Json.Linq;
using NEXTEP.Gateway.Web.AccountManagement;
using System.Linq;
using System.Xml.Linq;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Tests.Web.AccountManagement
{
    public class ChargeableAccountTypeEditFormTests
    {
        

        private ChargeableAccountTypeEditForm _caEditForm;
        private JObject _jSettings;
        private XElement _settingXml;

        private void SetupXmlSettings()
        {
            _settingXml = new XElement("SETTINGS");
            _settingXml.Add(new XAttribute("hassettings", "true"));
        }

        private void SetupJObjectSettings(string type)
        {
            _jSettings.Add("type", type);
            _jSettings.Add("id", "test");
            _jSettings.Add("points", "test");
            _jSettings.Add("title", "test");
            _jSettings.Add("locationType", "tes");
            _jSettings.Add("dollars", "test");
            _jSettings.Add("pointsMultiplier", "test");
            _jSettings.Add("beginHour", "test");
            _jSettings.Add("endHour", "test");
            _jSettings.Add("minRedeemDollars", "test");
            _jSettings.Add("multiPurchaseQuantity", "test");
            _jSettings.Add("multiPurchaseStartDate", "12/12/2019");
            _jSettings.Add("excludeFromPoints", "test");
        }

        public ChargeableAccountTypeEditFormTests()
        {
            _caEditForm = new ChargeableAccountTypeEditForm();
            _jSettings = new JObject();
        }

        //[Fact(DisplayName = "CreateRewardsSetting(): When we have a valid type and JSetting. List size of One.")]
        //public void RewardSettingTypeAndJObjectAreValid_XElementDecendantsSizeWillBeOne()
        //{
        //    SetupXmlSettings();
        //    SetupJObjectSettings("1");
        //    _settingXml.Add(_caEditForm.CreateRewardsSetting(_jSettings, "1"));
        //    Single(_settingXml.Descendants());
        //}

        [Fact(DisplayName = "CreateRewardSetting(): When we have any single valid type. Return Setting XML")]
        public void ValidRewardsSettingType_SettingHasValue_ReturnSettingXml()
        {
            SetupXmlSettings();
            string type = "test";
            _settingXml.Add(_caEditForm.CreateRewardsSetting(_jSettings, type));
            Equal($"<SETTING type=\"{type}\" />", _settingXml.Descendants("SETTING").First().ToString());
            Single(_settingXml.Descendants());
        }

        [Fact(DisplayName = "CreateRewardSetting(): When we have a set of settings. Return settings XML")]
        public void RewardsSettingIsTypeOne_ReturnSettingsXML_ForTypeOne()
        {
            SetupXmlSettings();
            SetupJObjectSettings("1");
            _settingXml.Add(_caEditForm.CreateRewardsSetting(_jSettings, "1"));
            Equal($"<SETTING type=\"1\" points=\"test\" />", _settingXml.Descendants("SETTING").First().ToString());
            Single(_settingXml.Descendants());
        }
    }
}
