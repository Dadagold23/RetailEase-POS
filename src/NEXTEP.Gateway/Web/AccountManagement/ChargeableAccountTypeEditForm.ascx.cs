using NEXTEP.Gateway.Common.API.GuestAccounts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using NEXTEP.Common.Extensions;
using NEXTEP.Import;
using NEXTEP.Import.Exceptions;
using System.IO;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    /// <summary>
    /// this form is used to maintain chargeable account types
    /// </summary>
    public partial class ChargeableAccountTypeEditForm : WebControls.BaseUserControl
    {
        private object _dataItem = null;
        private static string _importCurrentLocationName = string.Empty;
        private static string _lastVisitedTab = string.Empty;

        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }

        override protected void OnInit(EventArgs e)
        {
            DataBinding += ChargeableAccountEditForm_DataBinding;
            base.OnInit(e);

            if (!string.IsNullOrEmpty(_lastVisitedTab))
            {
                hdnGuestAccountLocalTypeTab.Value = _lastVisitedTab;
            }
            else
            {
                hdnGuestAccountLocalTypeTab.Value = "GuestAccountLocalTypeDetailsTab";
            }
        }

        protected int GuestAccountLocalTypeId
        {
            get
            {
                int id = 0;
                if (ViewState["GuestAccountLocalTypeId"] != null)
                {
                    id = int.Parse(ViewState["GuestAccountLocalTypeId"].ToString());
                }

                return id;
            }
            set
            {
                ViewState["GuestAccountLocalTypeId"] = value.ToString();
            }
        }

        //Make sure to filter out any GAL Locations which the user is not privy to

        private void LoadImportFileTypeDDL()
        {
            ddlFileTypeImport.Items.Clear();
            ddlFileTypeImport.Items.Add(new ListItem(string.Empty, string.Empty));
            GuestAccountLocalTypeFileRule rules = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId).GetImportRules(CurrentCompany.CompanyIdentifier);
            if (rules != null)
            {
                foreach (XmlElement format in rules.RulesXml.DocumentElement.ChildNodes)
                {
                    ddlFileTypeImport.Items.Add(new ListItem(format.GetAttribute("name"), format.GetAttribute("name")));
                }
            }
        }

        private void LoadExportFileTypeDDL()
        {
            ddlFileTypeExport.Items.Clear();
            ddlFileTypeExport.Items.Add(new ListItem(string.Empty, string.Empty));
            GuestAccountLocalTypeFileRule rules = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId).GetExportRules(CurrentCompany.CompanyIdentifier);
            if (rules != null)
            {
                foreach (XmlElement format in rules.RulesXml.DocumentElement.ChildNodes)
                {
                    ddlFileTypeExport.Items.Add(new ListItem(format.GetAttribute("name"), format.GetAttribute("name")));
                }
            }
        }
        /// <summary>
        /// Pulls any rewards programs from the local db and puts them in the drop down menu. 
        /// </summary>
        private void LoadRewardsDropdown()
        {
            ddlRewardsProgram.Items.Clear();
            Common.Rewards.RewardsProgramManager.WriteAvailableRewardsProgramsToDropdown(ddlRewardsProgram, CurrentCompany.CompanyIdentifier, true);
            pnlChooseRewards.Visible = (ddlRewardsProgram.Items.Count > 1);
            
        }

        private void ChargeableAccountEditForm_DataBinding(object sender, EventArgs e)
        {
            //ShowUsageControls(null);
            object localTypeId = DataBinder.Eval(DataItem, "LocalTypeId");

            LoadRewardsDropdown();

            if (localTypeId != DBNull.Value)
            {
                tblGuestAccountLocalTypeRevenueCenters.Visible = true;
                tblGuestAccountLocalTypeSchedules.Visible = true;
                pnlGuestAccountLocalTypeReasonCodes.Visible = true;
                GuestAccountLocalTypeId = (int)localTypeId;
                btnSave.CommandName = "Update";
                tbDayparts.Visible = false;

                if (GuestAccountLocalType.IsALinkedSecondaryType(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId))
				{
                    tbLinkedAccountTypes.Visible = false;
                }
                else
				{
                    tbLinkedAccountTypes.Visible = true;
                }

                ViewState["id"] = Request.QueryString["id"];

                //load it up! 
                GuestAccountLocalType localType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
                txtName.Text = localType.Name;
                ddlUsage.SelectedIndex = (int)localType.UsageType;

                chkOptInOut.Checked = localType.RequireOptIn;
                cbAutoRefund.Checked = localType.RefundOnClose;
                divAutoRefund.Visible = false;

                ShowUsageControls();
                if (localType.UsageType == GuestAccountLocalUsageType.IncliningBalance)
                {
                    txtDailyTransactionLimit.Value = (int?)localType.DailyTransactionLimit;
                    txtIncBalanceLimit.Value = (double?)localType.UsageAmount;
                    txtIncDailyBalanceLimit.Value = (double?)localType.DailyUsageAmount;
                    NoDefaultLimitCheckbox.Checked = localType.NoDefaultLimit;
                    loadTypeDayParts();
                }
                else if (localType.UsageType == GuestAccountLocalUsageType.DecliningBalance)
                {
                    txtDecliningMax.Value = (double?)localType.UsageAmount;
                    divAutoRefund.Visible = true;
                }

                if (localType.UsageType == GuestAccountLocalUsageType.Voucher)
                {
                    locationsRadGrid.MasterTableView.GetColumn("voucherImportColumn").Visible = true;
                }
                else
                {
                    locationsRadGrid.MasterTableView.GetColumn("voucherImportColumn").Visible = false;
                }

                ddlUsage.Enabled = false;

                groupPrompt.UsageType = localType.UsageType;
                if (localType.GuestAccountLocalTypeGroupId != null)
                {
                    GuestAccountLocalTypeGroupId = localType.GuestAccountLocalTypeGroupId.Value;
                }
                else
                {
                    GuestAccountLocalTypeGroupId = 1;
                }

                LoadImportFileTypeDDL();
                LoadExportFileTypeDDL();
                if (!string.IsNullOrEmpty(localType.ImportFormat))
                {
                    if (ddlFileTypeImport.Items.FindByText(localType.ImportFormat.ToString()) != null)
                    {
                        ddlFileTypeImport.SelectedValue = localType.ImportFormat.ToString();
                    }
                }

                if (!string.IsNullOrEmpty(localType.ExportFormat))
                {
                    if (ddlFileTypeExport.Items.FindByText(localType.ExportFormat.ToString()) != null)
                    {
                        ddlFileTypeExport.SelectedValue = localType.ExportFormat.ToString();
                    }
                }

                 cbArchiveAccount.Checked = !localType.IsActive;    // display the opposite of the IsActive flag as we want to show if the account is archived (i.e. not active)

                if (localType.RewardsProgramId != null && localType.RewardsProgramId.Value >= 0)
                {
                    ddlRewardsProgram.SelectedValue = localType.RewardsProgramId.Value.ToString();
                }
                SignOnBonusInput.Text = localType.SignOnBonus.ToString();
                txtAccountPrefix.Text = localType.AccountPrefix;
                locationsRadGrid.Rebind();
                scheduleRadGrid.Rebind();
                rgReasonCode.Rebind();
                rgLinkedSecondaryAccountTypes.Rebind();
            }
            else
            {
                tblGuestAccountLocalTypeRevenueCenters.Visible = false;
                tblGuestAccountLocalTypeSchedules.Visible = false;
                pnlGuestAccountLocalTypeReasonCodes.Visible = false;
                tbDayparts.Visible = false;
                // new record! init everything
                ddlUsage.Enabled = true;
                GuestAccountLocalTypeId = 0;
                btnSave.CommandName = "PerformInsert";
                ShowUsageControls();
                locationsRadGrid.DataSource = new DataTable();
                scheduleRadGrid.DataSource = new DataTable();
                rgReasonCode.DataSource = new DataTable();
                rgLinkedSecondaryAccountTypes.DataSource = new DataTable();
            }

            ShowRewardsOptions();
            btnSave.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_AccountTypeMaintenance) == Common.Enumerations.PermissionRights.Full);
        }

        private void loadTypeDayParts()
		{
            tbDayparts.Visible = true;
            ActiveFromTime.SelectedTime = new TimeSpan(0, 0, 0);
            ActiveToTime.SelectedTime = new TimeSpan(23, 59, 59);
			Tuple<TimeSpan, TimeSpan> times = GuestAccountLocalType.GetDailyActiveTimes(GuestAccountLocalTypeId, CurrentCompany.CompanyIdentifier);
            if(times != null)
			{
                ActiveFromTime.SelectedTime = times.Item1;
                ActiveToTime.SelectedTime = times.Item2;
			}
        }

        protected void ddlUsage_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowUsageControls();
            groupPrompt.UsageType = (GuestAccountLocalUsageType)ddlUsage.SelectedIndex;
            groupPrompt.Reload();
        }

        private void ShowUsageControls()
        {
            tbInclining.Visible = false;
            pnlDeclining.Visible = false;
            pnlRewards.Visible = false;
            pnlChooseRewards.Visible = false;
            lblRewardProgramDetails.Visible = false;
            pnlAccountPrefix.Visible = false;
            tbOptInOut.Visible = false;

            switch (ddlUsage.SelectedIndex)
            {
                case 0: //open
                    pnlChooseRewards.Visible = true;
                    lblRewardProgramDetails.Visible = true;
                    break;
                case 1: //inclining balance
                    tbInclining.Visible = true;
                    pnlChooseRewards.Visible = true;
                    lblRewardProgramDetails.Visible = true;
                    tbOptInOut.Visible = true;
                    break;
                case 2: //declining balance
                    pnlDeclining.Visible = true;
                    pnlChooseRewards.Visible = true;
                    lblRewardProgramDetails.Visible = true;
                    tbOptInOut.Visible = true;
                    break;
                case 3: //rewards, no other options to show
                    pnlRewards.Visible = true;
                    pnlChooseRewards.Visible = true;
                    lblRewardProgramDetails.Visible = true;
                    break;
                case 4: //voucher
                    pnlAccountPrefix.Visible = true;
                    tbOptInOut.Visible = true;
                    break;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ddlChargeableAccountLocations.DataSource = Common.API.UserLocations.GetLocationsForCurrentUserAndCompany();
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnSave);
            base.MasterPage.MasterScriptManager.RegisterPostBackControl(btnCancel);
            pnlResults.Visible = false;
        }

        protected void upGuestAccountLocalType_Unload(object sender, EventArgs e)
        {
            System.Reflection.MethodInfo methodInfo = typeof(ScriptManager).GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
           .Where(i => i.Name.Equals("System.Web.UI.IScriptManagerInternal.RegisterUpdatePanel")).First();
            methodInfo.Invoke(ScriptManager.GetCurrent(Page),
                new object[] { sender as UpdatePanel });
        }

        public string GetValidationError()
        {
            if (Page.IsValid)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    return "Name is required";
                }
            }
            else
            {
                return "invalid";
            }

            return string.Empty;
        }

        public NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalType GetAccountType()
        {
            NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalType local = new Common.API.GuestAccounts.GuestAccountLocalType();

            GuestAccountLocalUsageType usageType = (GuestAccountLocalUsageType)ddlUsage.SelectedIndex;

            local.LocalTypeId = GuestAccountLocalTypeId;
            local.Name = txtName.Text;
            local.UsageType = usageType;
            local.GuestAccountLocalTypeGroupId = groupPrompt.GuestAccountLocalTypeGroupId;

            local.IsActive = !cbArchiveAccount.Checked;

            int? dailyTransactionLimit = null;
            decimal? usageAmount = null;
            decimal? dailyusageAmount = null;
            bool noDefaultLimit;
            switch (usageType)
            {
                case GuestAccountLocalUsageType.IncliningBalance:
                    dailyTransactionLimit = (int?)txtDailyTransactionLimit.Value;
                    if (dailyTransactionLimit != null && dailyTransactionLimit.Value <= 0)
                    {
                        dailyTransactionLimit = null;
                    }
                    usageAmount = (decimal?)txtIncBalanceLimit.Value;
                    dailyusageAmount = (decimal?)txtIncDailyBalanceLimit.Value;
                    noDefaultLimit = NoDefaultLimitCheckbox.Checked;
                    local.NoDefaultLimit = noDefaultLimit;
                    if (dailyusageAmount != null && dailyusageAmount.Value <= 0)
                    {
                        dailyusageAmount = null; //$0 is the same as no daily limit
                    }

                    if(ActiveFromTime.SelectedTime != null && ActiveToTime.SelectedTime != null)
					{
                        local.ActiveFromTime = (TimeSpan)ActiveFromTime.SelectedTime;
                        local.ActiveToTime = (TimeSpan)ActiveToTime.SelectedTime;
                    }                    

                    break;
                case GuestAccountLocalUsageType.DecliningBalance:
                    usageAmount = (decimal?)txtDecliningMax.Value;
                    local.RefundOnClose = cbAutoRefund.Checked;
                    break;
            }

            local.DailyTransactionLimit = dailyTransactionLimit;
            local.UsageAmount = usageAmount;
            local.DailyUsageAmount = dailyusageAmount;
            local.ImportFormat = ddlFileTypeImport.SelectedValue;
            local.ExportFormat = ddlFileTypeExport.SelectedValue;
            if (ddlRewardsProgram.SelectedIndex > 0)
            {
                local.RewardsProgramId = int.Parse(ddlRewardsProgram.SelectedValue);
                local.RewardsProgramSettings = SaveSettingsForRewardType(); 
            }
            else
            {
                local.RewardsProgramId = null;
                local.RewardsProgramSettings = null;
            }
            int sob = Int32.TryParse(SignOnBonusInput.Text, out sob) ? sob : 0;
            local.SignOnBonus = sob;
            local.AccountPrefix = txtAccountPrefix.Text;
            local.RequireOptIn = chkOptInOut.Checked;

            ValidateDates();

            //TODO: get the rewards settings...
            return local;
        }
        /// <summary>
        /// Returns correct settings xml to be saved for reward program.
        /// </summary>
        /// <returns></returns>
        private XElement SaveSettingsForRewardType()
        {
            XElement settings = new XElement("SETTINGS");
            switch (ddlRewardsProgram.SelectedValue)
            {
                case "0": //demo rewards
                    settings.SetAttributeValue("isdemo", "true");
                    break;
                case "1": //points to cash
                    settings.SetAttributeValue("perdollar", txtPoints_PerDollar.Value);
                    settings.SetAttributeValue("dollarperpoints", txtPoints_DollarPerPoints.Value);
                    settings.SetAttributeValue("minimumredemption", txtPoints_MinimumRedeption.Value);
                    break;
                case "2": //Configurable Accrual with Cash Redemption
                    string cashJsonSettings = txtCashJsonSettings.Text;
                    JArray cashSettingsObject = JArray.Parse(cashJsonSettings);
                    if (cashSettingsObject.Children().Count() > 0)
                    {
                        settings.Add(new XAttribute("hassettings", "true"));
                        foreach (JObject setting in cashSettingsObject.Children())
                        {
                            string type = (string)setting.SelectToken("type.val");
                            switch (type)
                            {
                                case "1":
                                    settings.Add(PointsEarnedSetting(setting, type));
                                    break;
                                case "2":
                                    settings.Add(PointsMultiplierSetting(setting, type));
                                    break;
                                case "3":
                                    settings.Add(CashRewardsSetting(setting, type));
                                    break;
                            }
                        }
                    }
                    break;
                case "3": //Configurable Accrual with Item Redemption
                case "100": //EXXON mobile
                    string itemJsonSettings = txtSettingsJSON.Text;
                    JArray itemSettingsObject = JArray.Parse(itemJsonSettings);
                    if (itemSettingsObject.Children().Count() > 0)
                    {
                        settings.Add(new XAttribute("hassettings", "true"));
                        foreach (JObject setting in itemSettingsObject.Children())
                        {
                            string type = (string)setting.SelectToken("type.val");
                            switch (type)
                            {
                                case "1":
                                    settings.Add(PointsEarnedSetting(setting, type));
                                    break;
                                case "2":
                                    settings.Add(PointsMultiplierSetting(setting, type));
                                    break;
                                case "3":
                                    settings.Add(RewardsSetting(setting, "3"));
                                    break;
                       }
                        }
                    }

                    break;
                case "4": //Super Rewards
                    string superJsonSettings = txtSuperJsonSettings.Text;
                    JArray superSettingsObject = JArray.Parse(superJsonSettings);
                    if (superSettingsObject.Children().Count() > 0)
                    {
                        settings.Add(new XAttribute("hassettings", "true"));
                        foreach (JObject setting in superSettingsObject.Children())
                        {
                            string type = (string)setting.SelectToken("type.val");
                            switch (type)
                            {
                                case "1":
                                    settings.Add(PointsEarnedSetting(setting, type));
                                    break;
                                case "2":
                                    settings.Add(PointsMultiplierSetting(setting, type));
                                    break;
                                case "3":
                                    settings.Add(CashRewardsSetting(setting, type));
                                    break;
                                case "4":
                                    settings.Add(PointsPerItemSetting(setting, type));
                                    break;
                                case "5":
                                    settings.Add(MultiPurchaseSetting(setting, type));
                                    break;
                                case "6":
                                    settings.Add(RewardsSetting(setting, type));
                                    break;
                                case "7":
                                    settings.Add(ItemBasedPointAccrualSetting(setting, type));
                                    break;
                                case "8":
                                    settings.Add(ItemBasedPointRedemptionSetting(setting, type));
                                    break;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return settings;
        }

        private void ValidateDates()
        {
            if (ActiveFromTime.SelectedTime > ActiveToTime.SelectedTime)
            {
                throw new Exception("Please make the \"From\" time earlier than the \"To\" time.");
            }
        }

        public XElement CreateRewardsSetting(JObject jSettings, string type)
        {
            XElement settingXml = new XElement("SETTING");
            settingXml.Add(new XAttribute("type", type));
            AddXAttributeFromToken("points", "points", jSettings, settingXml);
            
            //if (!string.IsNullOrEmpty((string)jSettings.SelectToken("dollars")))
            //    settingXml.Add(new XAttribute("dollars", (string)jSettings.SelectToken("dollars")));
            //if (!string.IsNullOrEmpty((string)jSettings.SelectToken("title")))
            //    settingXml.Add(new XAttribute("title", (string)jSettings.SelectToken("title")));
            //string locationType = SetRewardLocationType(jSettings, settingXml);
            //settingXml.Add(new XAttribute("location-type", locationType));
            return settingXml;
        }

        private void AddXAttributeFromToken(string tokenName, string xAttributeName, JObject jSettings, XElement settingXml)
        {
            if (!string.IsNullOrEmpty((string)jSettings.SelectToken(tokenName)))
                settingXml.Add(new XAttribute(xAttributeName, (string)jSettings.SelectToken(tokenName)));
        }

        private XElement ItemBasedPointRedemptionSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            if (jSetting.SelectToken("id") != null)
            {
                setting.Add(new XAttribute("id", (string)jSetting.SelectToken("id")));
            }
            setting.Add(new XAttribute("points", (string)jSetting.SelectToken("points")));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));
            string locationType = SetRewardLocationType(jSetting, setting);
            setting.Add(new XAttribute("location-type", locationType));
            setting.Add(new XAttribute("dollars", (string)jSetting.SelectToken("dollars")));
            setting.Add(new XAttribute("minRedeemDollars", (string)jSetting.SelectToken("minRedeemDollars")));
            return setting;
        }

        private XElement ItemBasedPointAccrualSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            if (jSetting.SelectToken("id") != null)
            {
                setting.Add(new XAttribute("id", (string)jSetting.SelectToken("id")));
            }
            setting.Add(new XAttribute("points", (string)jSetting.SelectToken("points")));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));
            string locationType = SetRewardLocationType(jSetting, setting);
            setting.Add(new XAttribute("location-type", locationType));
            setting.Add(new XAttribute("dollars", (string)jSetting.SelectToken("dollars")));
            return setting;
        }

        private XElement PointsEarnedSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            setting.Add(new XAttribute("points", (string)jSetting.SelectToken("points")));
            setting.Add(new XAttribute("dollars", (string)jSetting.SelectToken("dollars")));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));
            string locationType = SetRewardLocationType(jSetting, setting);
            setting.Add(new XAttribute("location-type", locationType));
            return setting;
        }

        private XElement PointsMultiplierSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            setting.Add(new XAttribute("points-multiplier", (string)jSetting.SelectToken("pointsMultiplier")));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));
            if (jSetting.SelectToken("id") != null)
            {
                setting.Add(new XAttribute("id", (string)jSetting.SelectToken("id")));
            }
            if(jSetting.SelectToken("beginHour") != null)
            {
                setting.Add(new XAttribute("begin-hour", (string)jSetting.SelectToken("beginHour")));
                setting.Add(new XAttribute("end-hour", (string)jSetting.SelectToken("endHour")));
            }
            string locationType = SetRewardLocationType(jSetting, setting);
            setting.Add(new XAttribute("location-type", locationType));
            return setting;
        }

        private XElement CashRewardsSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            setting.Add(new XAttribute("points", (string)jSetting.SelectToken("points")));
            setting.Add(new XAttribute("dollars", (string)jSetting.SelectToken("dollars")));
            setting.Add(new XAttribute("minRedeemDollars", (string)jSetting.SelectToken("minRedeemDollars")));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));
            string locationType = SetRewardLocationType(jSetting, setting);
            setting.Add(new XAttribute("location-type", locationType));
            return setting;
        }

        private XElement PointsPerItemSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            setting.Add(new XAttribute("points", (string)jSetting.SelectToken("points")));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));
            if (jSetting.SelectToken("id") != null)
            {
                //setting is based on an attribute
                setting.Add(new XAttribute("id", (string)jSetting.SelectToken("id")));
            }
            string locationType = SetRewardLocationType(jSetting, setting);
            setting.Add(new XAttribute("location-type", locationType));
            return setting;
        }

        private XElement MultiPurchaseSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            setting.Add(new XAttribute("multi-purchase-quantity", (string)jSetting.SelectToken("multiPurchaseQuantity")));
            string startDate = (string)jSetting.SelectToken("multiPurchaseStartDate");
            DateTime sDate;
            if (DateTime.TryParse(startDate, out sDate))
            {
                setting.Add(new XAttribute("multi-purchase-start-date", startDate));
            }
            else
            {
                throw new Exception("Please enter a Start Date in the format of mm/dd/yyyy");
            }
            setting.Add(new XAttribute("exclude-from-points", ((int)jSetting.SelectToken("excludeFromPoints")) == 1));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));

            if (jSetting.SelectToken("id") != null)
            {
                //setting is based on an attribute
                setting.Add(new XAttribute("id", (string)jSetting.SelectToken("id")));
            }
            string locationType = SetRewardLocationType(jSetting, setting);
            setting.Add(new XAttribute("location-type", locationType));
            return setting;
        }

        private XElement RewardsSetting(JObject jSetting, string type)
        {
            XElement setting = new XElement("SETTING");
            setting.Add(new XAttribute("type", type));
            setting.Add(new XAttribute("id", (string)jSetting.SelectToken("id")));
            setting.Add(new XAttribute("title", (string)jSetting.SelectToken("title")));
            setting.Add(new XAttribute("redeem-points", (string)jSetting.SelectToken("redeemPoints")));

            //If item redemption as part of Super Rewards
            if (type == "6")
            {
                string locationType = SetRewardLocationType(jSetting, setting);
                setting.Add(new XAttribute("location-type", locationType));
            }
            return setting;
        }

        /// <summary>
        /// Pulls reward program settings for the currently open guest account local type. Will return default settings if there are no settings saved. 
        /// </summary>
        /// <returns></returns>
        private XElement GetSettingsForRewardsType()
        {
            try
            {
                int rewardsProgramId = Int32.Parse(ddlRewardsProgram.SelectedValue);
                int guestAccountLocalTypeId = GuestAccountLocalTypeId;

                XElement programSettings = NEXTEP.Gateway.Common.Rewards.RewardsProgramManager.GetRewardsProgramDetails(CurrentCompany.CompanyIdentifier, rewardsProgramId, guestAccountLocalTypeId);


                if (programSettings != null && programSettings.HasAttributes)
                {
                    return programSettings;
                }

                XElement defaultSettings = NEXTEP.Gateway.Common.Rewards.RewardsProgramManager.GetRewardsProgramDefaults(CurrentCompany.CompanyIdentifier, rewardsProgramId);

                return defaultSettings;
            }
            catch
            {
                return new XElement("SETTINGS");
            }
        }

        public void SetLocalType()
        {
            if (GuestAccountLocalTypeGroupId < 1)
            {
                groupPrompt.GuestAccountLocalTypeGroupId = GuestAccountLocalTypeGroupId;
            }
        }

        private int GuestAccountLocalTypeGroupId
        {
            get
            {
                int id = 1;
                if (ViewState["GuestAccountLocalTypeGroupId"] != null)
                {
                    id = int.Parse(ViewState["GuestAccountLocalTypeGroupId"].ToString());
                }

                return id;
            }
            set
            {
                ViewState["GuestAccountLocalTypeGroupId"] = value.ToString();
            }
        }        
        protected void btnAddGuestAccountLocalTypeReasonCode_Click(object sender, EventArgs e)
        {
            searchReasonCode.Text = string.Empty;
            if (!string.IsNullOrWhiteSpace(txtRCCode.Text.Trim()) && !string.IsNullOrWhiteSpace(txtTextRC.Text.Trim()))
            {
                bool hasMatch = CheckforActiveMatchingReasonCodes(txtRCCode.Text.Trim());
                if (!hasMatch)
                    AddReasonCode();
                else
                    DisplayReasonCodeErrorMessage("Reason Codes must be unique");
                rgReasonCode.Rebind();
            }
            else
            {
                DisplayReasonCodeErrorMessage("can't submit blank values");
            }
        }

        protected void btnImportReasonCode_Click(object sender, EventArgs e)
        {
            tbodyReasonCode.Visible = false;
            tbodyImportReasonCode.Visible=true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            tbodyReasonCode.Visible = true;
            tbodyImportReasonCode.Visible = false;
        }

        protected void btnSearchReasonCode_Click(object sender, EventArgs e)
        {
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if (guestAccountLocalType != null)
            {
                List<GuestAccountLocalTypeReasonCode> ReasonCodes = guestAccountLocalType.SearchLocalTypeReasonCodes(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId, searchReasonCode.Text);
                rgReasonCode.DataSource = ReasonCodes;
                rgReasonCode.Rebind();
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            pnlResults.Visible = false;
        }

        protected void btnImportOk_Click(object sender, EventArgs e)
        {
            searchReasonCode.Text = string.Empty;
            lblImportProgress.Text = string.Empty;
            lblImportDuplicated.Text = string.Empty;
            lblImportErrors.Text = string.Empty;
            blImportErrors.Items.Clear();
            pnlResults.Visible = false;

            if (!Page.IsValid) return;

            try
            {
                string formatName = ddlFormat.SelectedValue.ToString();

                if (fileUpload.HasFile)
                {
                    string fileName = fileUpload.FileName;
                    Common.API.Logger.Publish(Log.LogLevel.Informational, "importing reasonCode from file: " + fileName);

                    string tempFileName = Common.Utilities.WebFilePathUtility.GetTempFileName(Session.SessionID, fileName, false);
                    fileUpload.SaveAs(tempFileName);
                    SourceFileType sourceFileType = SourceFileType.CSV;
                    char delimiterToPass = ',';

                    switch (ddlFormat.SelectedValue)
                    {
                        case "0":
                            sourceFileType = SourceFileType.CSV;
                            delimiterToPass = ',';
                            break;
                        case "1":
                            sourceFileType = SourceFileType.Tab;
                            delimiterToPass = '\t';
                            break;
                    }

                    var importResult = GuestAccountLocalType.ProcessReasonCodeImport(tempFileName, CurrentCompany.CompanyIdentifier, sourceFileType, Path.Combine(Server.MapPath("~"), "reasoncode-fields.xml"), GuestAccountLocalTypeId, CurrentUser, delimiterToPass);
                    
                    //Show import result on UI
                    foreach (KeyValuePair<int, string> kvp in importResult.ImportErrors)
                    {
                        LogImportError(kvp.Value, kvp.Key);
                    }

                    lblImportProgress.Text = $"Import complete. {importResult.SuccessCount} reason codes have been imported.";

                    if (importResult.DuplicatedReasonCodes.Count > 0)
                    {
                        var duplicatedMsg = $"{string.Join(" & ", importResult.DuplicatedReasonCodes.Select(item => $"'{item}'").ToList())}";
                        if (importResult.DuplicatedReasonCodes.Count > 1)
                        {
                            duplicatedMsg = $"These reason codes {duplicatedMsg} are duplicated with the existing records in system.";
                        }
                        else
                        {
                            duplicatedMsg = $"This reason code {duplicatedMsg} is duplicated with the existing record in system.";
                        }

                        lblImportDuplicated.Text =  duplicatedMsg;
                        lblImportDuplicated.Visible = true;
                    }

                    pnlResults.Visible = true;
                    blImportErrors.Visible = false;
                }
            }
            catch (ValidationException ex)
            {
                //show errors
                for (int i = 0; i < ex.Errors.Length; i++)
                {
                    blImportErrors.Items.Add(ex.Errors[i]);
                }

            }
            catch (System.Threading.ThreadAbortException)
            {
                //no biggie....
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);

                //show errors
                blImportErrors.Items.Add(ex.Message);

                if (ex.InnerException != null)
                {
                    blImportErrors.Items.Add(ex.InnerException.Message);
                }
            }

            if (blImportErrors.Items.Count > 0)
            {

                lblImportErrors.Text = "The following error(s) occurred:";
                pnlResults.Visible = true;
                blImportErrors.Visible = true;
                lblImportDuplicated.Visible = false;
            }
            rgReasonCode.Rebind();
        }

        private void LogImportError(string errorMsg, int line)
        {
            string msg = string.Format("Skipping import for row {0} - {1}", line, errorMsg);
            //blImportErrors.Items.Add(msg);
        }

        /// <summary>
        /// Will only provide template with split 'comma'
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            string csv = "Code,Description";
            string sampleCsv = "nxt-sample1,desc-sample1";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=ReasonCodeImportTemplate.csv");
            Response.Charset = "";
            Response.ContentType = "application/text";
            Response.Output.WriteLine(csv);
            Response.Output.WriteLine(sampleCsv);
            Response.Flush();
            Response.End();
        }

        /// <summary>
        /// Will check from DB whether the reason code is duplicated
        /// </summary>
        /// <param name="reasonCode">New add reason code with trimed value</param>
        /// <returns></returns>
        private bool CheckforActiveMatchingReasonCodes(string reasonCode)
        {
            bool hasMatch = false;
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if (guestAccountLocalType != null)
            {
                //Check from DB whether have duplicate reasoncode
                hasMatch = guestAccountLocalType.CheckReasonCodeExisting(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId, reasonCode);
            }
            return hasMatch;
        }
        private void AddReasonCode()
        {
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if (guestAccountLocalType != null)
            {
                guestAccountLocalType.AddReasonCode(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId, txtRCCode.Text.Trim(), txtTextRC.Text.Trim());
                lblRCCodeError.Visible = false;
                txtRCCode.Text = string.Empty;
                txtTextRC.Text = string.Empty;
            }
        }
        private void DisplayReasonCodeErrorMessage(string overrideText = "")
        {
            if (!string.IsNullOrWhiteSpace(overrideText))
                lblRCCodeError.Text = overrideText;
            lblRCCodeError.Visible = true;
        }
        protected void rgReasonCode_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if (guestAccountLocalType != null)
            {
                List<GuestAccountLocalTypeReasonCode> ReasonCodes = guestAccountLocalType.GetLocalTypeReasonCodes(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
                rgReasonCode.DataSource = ReasonCodes;
            }
        }
        protected void rgReasonCode_PreRender(object sender, EventArgs e)
        {
            if (rgReasonCode.MasterTableView.Items.Count == 0)
            {
                rgReasonCode.CssClass = "hideGrid";
            }
            else
            {
                rgReasonCode.CssClass = "";
            }
        }
        protected void rgReasonCode_ItemCommand(object sender, GridCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "ArchiveReasonCode":
                    GuestAccountLocalTypeReasonCode reasonCode = ConvertGridDataItemToReasonCode(e.Item as GridDataItem);
                    reasonCode.GuestAccountLocalTypeId = GuestAccountLocalTypeId;
                    reasonCode.IsArchived = true;
                    GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
                    UpdateGuestAccuntLocalTypeReasonCode(guestAccountLocalType, reasonCode);
                    rgReasonCode.Rebind();
                    break;
                case "Cancel":
                    break;
            }
        }
        private static GuestAccountLocalTypeReasonCode ConvertGridDataItemToReasonCode(GridDataItem selectedItem)
        {
            GuestAccountLocalTypeReasonCode reasonCode = new GuestAccountLocalTypeReasonCode();
            reasonCode.GuestAccountLocalTypeLocationReasonCodeId = int.Parse((selectedItem["GuestAccountLocalTypeLocationReasonCode"].FindControl("lblReasonCodeId") as Label).Text);
            reasonCode.Code = (selectedItem["codeColumn"].FindControl("lblRCCode") as Label).Text;
            reasonCode.Text = (selectedItem["textColumn"].FindControl("lblRCText") as Label).Text;
            return reasonCode;
        }
        private void UpdateGuestAccuntLocalTypeReasonCode(GuestAccountLocalType guestAccountLocalType, GuestAccountLocalTypeReasonCode reasonCode)
        {
            guestAccountLocalType.UpdateReasonCode(CurrentCompany.CompanyIdentifier, reasonCode);
        }

        protected void btnAddSecondaryAccountType_Click(object sender, EventArgs e)
		{
            if(!string.IsNullOrWhiteSpace(atpSearch.LocalTypeId.ToString()))
			{
                List<LinkedSecondaryLocalType> activeSecondaryTypes = ConvertRadGridToLinkedTypeList(rgLinkedSecondaryAccountTypes.MasterTableView.Items);
                if(IsAlreadyLinkedToSecondaryType(activeSecondaryTypes))
				{
                    DisplayLinkedAccountErrorMessage("Already linked to selected account type.");
                }
                else if(atpSearch.LocalTypeId == GuestAccountLocalTypeId)
				{
                    DisplayLinkedAccountErrorMessage("Cannot link a type to itself. Please select another type.");
                }
                else
				{
                    LinkToAccountType();
                }

                rgLinkedSecondaryAccountTypes.Rebind();
			}
            else
			{
                DisplayLinkedAccountErrorMessage("Can't add a blank value.");
            }
		}

        private List<LinkedSecondaryLocalType> ConvertRadGridToLinkedTypeList(GridDataItemCollection items)
		{
            List<LinkedSecondaryLocalType> list = new List<LinkedSecondaryLocalType>();
            foreach(GridDataItem type in items)
			{
                list.Add(ConvertGridDataItemToSecondaryLocalType(type));
			}
            return list;
		}

        protected bool IsAlreadyLinkedToSecondaryType(List<LinkedSecondaryLocalType> linkedSecondaryTypes)
		{
            bool hasMatch = false;
            foreach(LinkedSecondaryLocalType type in linkedSecondaryTypes)
			{
                if(!type.IsArchived && atpSearch.LocalTypeId == type.LocalTypeId)
				{
                    hasMatch = true;
				}
			}
            return hasMatch;
		}

        protected void rgLinkedSecondaryAccountTypes_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if(guestAccountLocalType != null)
			{
                List<LinkedSecondaryLocalType> secondaryLocalTypes = guestAccountLocalType.GetLinkedSecondaryLocalTypes(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
                rgLinkedSecondaryAccountTypes.DataSource = secondaryLocalTypes.Where(x => x.IsArchived == false).ToList();
            }
        }
        protected void rgLinkedSecondaryAccountTypes_PreRender(object sender, EventArgs e)
		{
            if(rgLinkedSecondaryAccountTypes.MasterTableView.Items.Count == 0)
			{
                rgLinkedSecondaryAccountTypes.CssClass = "hideGrid";
            }
            else
			{
                rgLinkedSecondaryAccountTypes.CssClass = "";
            }
		}
        protected void rgLinkedSecondaryAccountTypes_ItemCommand(object sender, GridCommandEventArgs e)
		{
            switch (e.CommandName)
            {
                case "ArchiveSecondaryAcctType":
                    LinkedSecondaryLocalType secondaryLocalType = ConvertGridDataItemToSecondaryLocalType(e.Item as GridDataItem);
                    secondaryLocalType.IsArchived = true;
                    GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
                    UpdateGuestAccountLinkedSecondaryType(guestAccountLocalType, secondaryLocalType);
                    rgLinkedSecondaryAccountTypes.Rebind();
                    break;
                case "Cancel":
                    break;
            }
		}

        private LinkedSecondaryLocalType ConvertGridDataItemToSecondaryLocalType(GridDataItem selectedItem)
		{
            LinkedSecondaryLocalType secondaryLocalType = new LinkedSecondaryLocalType();
            secondaryLocalType.LocalTypeId = int.Parse((selectedItem["GuestAccountLocalTypeSecondaryId"].FindControl("lblSecondaryId") as Label).Text);
            secondaryLocalType.Name = (selectedItem["secondaryNameColumn"].FindControl("lblSecondaryAccountTypeName") as Label).Text;
            return secondaryLocalType;
		}

        private void LinkToAccountType()
		{
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if(guestAccountLocalType != null)
			{
                guestAccountLocalType.LinkToAccountType(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId, (int)atpSearch.LocalTypeId);
                lblLinkedAcctError.Visible = false;
            }
		}

        private void UpdateGuestAccountLinkedSecondaryType(GuestAccountLocalType guestAccountLocalType, LinkedSecondaryLocalType secondaryLocalType)
		{
            guestAccountLocalType.UpdateLinkedSecondaryType(CurrentCompany.CompanyIdentifier, guestAccountLocalType.LocalTypeId, secondaryLocalType);
		}

        private void DisplayLinkedAccountErrorMessage(string overrideText = "")
		{
            if(!string.IsNullOrWhiteSpace(overrideText))
			{
                lblLinkedAcctError.Text = overrideText;
            }
            lblLinkedAcctError.Visible = true;
        }

        protected void locationsRadGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if (guestAccountLocalType != null)
            {
                DataTable dt = guestAccountLocalType.GetLocationsAndAutomationSchedule(CurrentCompany.CompanyIdentifier, "").Tables[0];
                DataTable usersDt = UserLocations.GetLocationsForCurrentUserAndCompany().Tables[0];

                List<Guid> userLocationIds = usersDt.AsEnumerable().Select(r => r.Field<Guid>("LocationId")).ToList();

                //Create a new datatable to store the filtered records for which the user has privileges to view/modify
                DataTable userLocationsDt = new DataTable();
                foreach (DataColumn dc in dt.Columns)
                {
                    userLocationsDt.Columns.Add(dc.ColumnName, dc.DataType);
                }

                foreach (DataRow dr in dt.Rows)
                {
                    if (userLocationIds.Contains(Guid.Parse(dr["LocationId"].ToString())))
                    {
                        //DataRow userDataRow = new DataRow(dr);
                        userLocationsDt.Rows.Add(dr.ItemArray);
                    }
                }

                locationsRadGrid.DataSource = userLocationsDt;                

            }

        }       

        protected void btnAddChargeableAccountLocation_Click(object sender, EventArgs e)
        {
            string selectedLocationId = ddlChargeableAccountLocations.SelectedValue;
            if (GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId).AddLocation(CurrentCompany.CompanyIdentifier, Guid.Parse(selectedLocationId)))
            {
                locationsRadGrid.Rebind();
            }
        }

        protected void locationsRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            GridDataItem item = e.Item as GridDataItem;
            if (item != null)
            {
                Label importScheduleId = item["importColumn"].FindControl("lblImportScheduled") as Label;
                Label importConfigureId = item["importColumn"].FindControl("lblImportConfigured") as Label;
                Image imgEditImportSchedule = item["importColumn"].FindControl("imgEditImportSchedule") as Image;


                Label exportScheduleId = item["exportColumn"].FindControl("lblExportScheduled") as Label;
                Label exportConfigureId = item["exportColumn"].FindControl("lblExportConfigured") as Label;
                Image imgEditExportSchedule = item["exportColumn"].FindControl("imgEditExportSchedule") as Image;

                Label voucherImportScheduleId = item["voucherImportColumn"].FindControl("lblVoucherImportScheduled") as Label;
                Label voucherImportConfigureId = item["voucherImportColumn"].FindControl("lblVoucherImportConfigured") as Label;
                Image imgEditVoucherImportSchedule = item["voucherImportColumn"].FindControl("imgEditVoucherImportSchedule") as Image;

                LinkButton lnkConfigureRevenueCenter = item["revenueCenterColumn"].FindControl("lnkConfigure") as LinkButton;
                ImageButton lnkDeleteRevenueCenter = item["deleteColumn"].FindControl("btnDeleteRevenueCenter") as ImageButton;

                //Import Settings
                if (!string.IsNullOrEmpty(importScheduleId.Text))
                {
                    imgEditImportSchedule.Visible = true;

                }
                else
                {
                    imgEditImportSchedule.Visible = false;
                }

                //Export Settings
                if (!string.IsNullOrEmpty(exportScheduleId.Text))
                {
                    imgEditExportSchedule.Visible = true;
                }
                else
                {
                    imgEditExportSchedule.Visible = false;
                }

                //Voucher Import Settings
                if (!string.IsNullOrEmpty(voucherImportScheduleId.Text))
                {
                    imgEditVoucherImportSchedule.Visible = true;

                }
                else
                {
                    imgEditVoucherImportSchedule.Visible = false;
                }

                if (!string.IsNullOrEmpty(exportConfigureId.Text) || !string.IsNullOrEmpty(importConfigureId.Text) || !string.IsNullOrEmpty(voucherImportConfigureId.Text))
                {
                    lnkDeleteRevenueCenter.Visible = false;
                }
            }
        }

        private bool _cancelEdit = false;
        protected void locationsRadGrid_ItemCommand(object sender, GridCommandEventArgs e)
        {
            switch(e.CommandName)
            {
                case "Update":
                    //exiting out of configuration settings panel by saving

                    break;
                case "Cancel":
                    //exiting out of configuration settings panel by cancelling

                    break;
                case "DeleteRevenueCenter":
                    RemoveRevenueCenter(int.Parse(e.CommandArgument.ToString()));
                    break;
                case "Edit":
                    if (e.Item.Edit)
                    {
                        _cancelEdit = true;
                    }

                    Control control = e.Item.Parent.NamingContainer;
                    
                    e.Item.OwnerTableView.IsItemInserted = false;

                    LinkButton currentButton = (LinkButton) e.CommandSource;
                    string currentLocationText = currentButton.Text;

                    if (_importCurrentLocationName != currentLocationText)
                    {
                        Account.ChargeableAccountTypeLocationSettingsEditForm.ClearTempImportFields();
                        Account.ChargeableAccountTypeLocationSettingsEditForm.ClearTempExportFields();
                        Account.ChargeableAccountTypeLocationSettingsEditForm.ClearTempVoucherImportFields();
                        _importCurrentLocationName = currentLocationText;
                    }

                    break;
                case "SaveAll":
                    locationsRadGrid.Rebind();
                    break;
                case "SaveSchedule":
                    locationsRadGrid.Rebind();
                    break;
            }
        }

        protected void locationsRadGrid_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (_cancelEdit && e.Item != null && e.Item.IsInEditMode)
            {
                e.Item.Edit = false;
            }
        }

        private void RemoveRevenueCenter(int guestAccountLocalTypeLocationId)
        {
            if (GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId)
                .RemoveLocation(CurrentCompany.CompanyIdentifier, guestAccountLocalTypeLocationId, GuestAccountLocalTypeLocation.Get(guestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier).LocationId.ToString()))
            {
                locationsRadGrid.Rebind();
            }
        }

        protected void btnLocationSearch_Click(object sender, EventArgs e)
        {
            locationsRadGrid.Rebind();
        }


        protected void scheduleRadGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            GuestAccountLocalType guestAccountLocalType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId);
            if (guestAccountLocalType != null)
            {
                DataTable dt = guestAccountLocalType.GetSchedules(CurrentCompany.CompanyIdentifier).Tables[0];
                scheduleRadGrid.DataSource = dt;
                hdnLocalTypeId.Value = GuestAccountLocalTypeId.ToString(); // weird desync issues with insert, placing localtypeid here
            }

        }

        private bool _scheduleCancelEdit = false;
        protected void scheduleRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {
            GridDataItem item = e.Item as GridDataItem;
            if (item != null)
            {
                LinkButton scheduleName = item["scheduleNameColumn"].FindControl("lnkConfigure") as LinkButton;
                HiddenField scheduleType = item["scheduleTypeColumn"].FindControl("lblScheduleType") as HiddenField;
                Label scheduleFileActionType = item["scheduleTypeColumn"].FindControl("lblScheduleFileActionType") as Label;
                HiddenField importScheduleId = item["scheduleColumn"].FindControl("lblScheduled") as HiddenField;
                Image imgEditScheduleSchedule = item["scheduleColumn"].FindControl("imgEditSchedule") as Image;

                if (string.IsNullOrEmpty(scheduleName.Text))
                {
                    scheduleName.Text = "*New Schedule";
                }

                if (!string.IsNullOrEmpty(scheduleType.Value))
                {
                    scheduleFileActionType.Text = ((FileActionType)Enum.Parse(typeof(FileActionType), scheduleType.Value, true)).GetDescription();
                }

                if (!string.IsNullOrEmpty(importScheduleId.Value))
                {
                    imgEditScheduleSchedule.Visible = true;
                }
                else
                {
                    imgEditScheduleSchedule.Visible = false;
                }
            }
        }

        protected void scheduleRadGrid_ItemCommand(object sender, GridCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "Update":
                    //exiting out of configuration settings panel by saving
                    // If it was a new schedule, remove edit mode due to radgrid most likely reorganizing the list
                    if (!string.IsNullOrEmpty((string)e.CommandArgument))
                    {
                        e.Item.Edit = false;
                    }
                    break;
                case "Cancel":
                    //exiting out of configuration settings panel by cancelling
                    // If it was a new schedule, go ahead and delete it and the link that was created as placeholders.
                    if (!string.IsNullOrEmpty((string)e.CommandArgument))
                    {
                        e.Item.Edit = false;
                        RemoveSchedule(int.Parse(e.CommandArgument.ToString()));
                    }
                    // clear out what was pending edit if we're canceling
                    Session["galtScheduleSettings"] = null;
                    break;
                case "DeleteSchedule":
                    RemoveSchedule(int.Parse(e.CommandArgument.ToString()));
                    break;
                case "Edit":
                    if (e.Item.Edit)
                    {
                        _scheduleCancelEdit = true;
                    }
                    else
                    {
                        Session["activeGaltId"] = GuestAccountLocalTypeId;
                        Session["activeGaltUsageType"] = ddlUsage.SelectedIndex;
                    }
                    break;
                case "SaveAll":
                    scheduleRadGrid.Rebind();
                    break;
                case "SaveSchedule":
                    scheduleRadGrid.Rebind();
                    break;
            }

            Session["ScheduleSettings"] = null;
        }

        protected void scheduleRadGrid_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (_scheduleCancelEdit && e.Item != null && e.Item.IsInEditMode)
            {
                e.Item.Edit = false;
            }
        }

        protected void btnAddSchedule_Click(object sender, EventArgs e)
        {
            if (GuestAccountLocalTypeScheduleSetting.CreateLink(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeId, int.Parse(ddlFileActionType.SelectedValue), string.Empty))
            {
                _scheduleCancelEdit = true;
                scheduleRadGrid.Rebind();
            }
        }        

        private void RemoveSchedule(int guestAccountLocalTypeScheduleSettingsId)
        {
            if (GuestAccountLocalTypeScheduleSetting.Delete(CurrentCompany.CompanyIdentifier, guestAccountLocalTypeScheduleSettingsId))
            {
                scheduleRadGrid.Rebind();
            }
        }

        protected void ddlRewardsProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowRewardsOptions();
        }
        /// <summary>
        /// Sets and shows correct div for reward program settings. 
        /// </summary>
        private void ShowRewardsOptions()
        {

            tbDemo.Visible = false;
            tbPointsToCash.Visible = false;
            tbConfigurableAccrualCashRedemption.Visible = false;
            tbConfigurableAccrualItemRedemption.Visible = false;
            tbSuperConfigurableRewards.Visible = false;
            tbSignOnBonus.Visible = false;

            XElement settings = GetSettingsForRewardsType();

            if (ddlRewardsProgram.Items.Count > 1)
            {
                //show and load the options for each type of rewards program that is supported.
                switch (ddlRewardsProgram.SelectedValue)
                {
                    case "0": //demo rewards
                        tbDemo.Visible = true;
                        break;
                    case "1": //points to cash
                        tbPointsToCash.Visible = true;
                        txtPoints_PerDollar.Value = Double.Parse(settings.Attribute("perdollar").Value);
                        txtPoints_DollarPerPoints.Value = Int32.Parse(settings.Attribute("dollarperpoints").Value);
                        txtPoints_MinimumRedeption.Value = Double.Parse(settings.Attribute("minimumredemption").Value);
                        break;
                    case "2": //Configurable Accrual with Cash Redemption
                        tbConfigurableAccrualCashRedemption.Visible = true;
                        XmlDocument docCash = new XmlDocument();
                        docCash.Load(settings.CreateReader());
                        string resultCash = new NEXTEP.Common.Utilities.JsonXmlConverter().XMLtoJSON(docCash, true);
                        List<Locations> locationListCash = Locations.GetAllLocationsForCompany(CurrentCompany);
                        JArray jLocationsCash = new JArray();
                        foreach (Locations location in locationListCash.OrderBy(loc => loc.LocationIdentifier))
                        {
                            jLocationsCash.Add(location.LocationIdentifier);
                        }

                        hdnConfigurableAccrualCashJson.Text = resultCash;
                        hdnConfigurableAccrualCashLocations.Text = jLocationsCash.ToString();
                        break;
                    case "3": //Configurable Accrual with Item Redemption
                    case "100": //EXXON mobile -- Left this here for backwards compatibility with already configured demo accounts with Item redemption.
                        tbConfigurableAccrualItemRedemption.Visible = true;
                        XmlDocument docItem = new XmlDocument();
                        docItem.Load(settings.CreateReader());
                        string resultItem = new NEXTEP.Common.Utilities.JsonXmlConverter().XMLtoJSON(docItem, true);
                        List<Locations> locationListItem =Locations.GetAllLocationsForCompany(CurrentCompany);
                        JArray jLocationsItem = new JArray();
                        foreach (Locations location in locationListItem.OrderBy(loc => loc.LocationIdentifier))
                        {
                            jLocationsItem.Add(location.LocationIdentifier);
                        }
                        
                        hdnConfigurableAccrualItemJson.Text = resultItem;
                        hdnConfigurableAccrualItemLocations.Text = jLocationsItem.ToString();
                        break;
                    case "4": // Advanced Rewards
                        tbSignOnBonus.Visible = true;
                        tbSuperConfigurableRewards.Visible = true;
                        XmlDocument docSuper = new XmlDocument();
                        docSuper.Load(settings.CreateReader());
                        string resultSuper = new NEXTEP.Common.Utilities.JsonXmlConverter().XMLtoJSON(docSuper, true);
                        List<Locations> locationListSuper = Locations.GetAllLocationsForCompany(CurrentCompany);
                        JArray jLocationsSuper = new JArray();
                        foreach (Locations location in locationListSuper.OrderBy(loc => loc.LocationIdentifier))
                        {
                            jLocationsSuper.Add(location.LocationIdentifier);
                        }
                        hdnSuperRewardsJson.Text = resultSuper;
                        hdnSuperRewardsLocations.Text = jLocationsSuper.ToString();
                        break;
                default:
                    break;
                }
            }
        }
        private string SetRewardLocationType(JObject jSetting, XElement setting)
        {
            string locationType = "1";

            JToken jLocationType = jSetting.SelectToken("locationType.val");
            if (jLocationType != null)
            {
                locationType = (string)jLocationType;
                if (locationType != "1")
                {
                    JToken jLocations = jSetting.SelectToken("locationsIncludedExcluded");
                    if (jLocations.Children().Count() > 0)
                    {
                        foreach (JToken jLocation in jLocations.Children())
                        {
                            XElement locElement = new XElement("LOCATION");
                            locElement.Add(new XAttribute("id", (string)jLocation));
                            setting.Add(locElement);
                        }
                    }
                    else
                    {
                        locationType = "1";
                    }
                }
            }

            return locationType;
        }

        public void NoDefaultLimitCheckbox_CheckedChange(object sender, EventArgs e)
        {
            
            txtIncBalanceLimit.Visible = ShowHideDefaultLimitInput(true);
        }

        public bool ShowHideDefaultLimitInput(bool isNoLimitEnabled)
        {
            if (isNoLimitEnabled)
            {
                return false;
            }
            return true;
        }
    }
}
