using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Enumerations
{
    public enum Permissions
    {
        None = 0, //no db entry for this.

        Support_Access = 1,

        CustomerMaintenance_Access = 100,
        CustomerMaintenance_SuperUser = 101,
        CustomerMaintenance_LocationServiceAgreement = 102,
        CustomerMaintenance_CustomerManagement = 103, //can add customer and edit certain attributes on customers
        CustomerMaintenance_Notifications = 104,
        WorkAuthorizationForm_Access = 105,
        CustomerMaintenance_PasswordPolicy = 106,
        CustomerMaintenance_Messages = 107,
        CustomerMaintenance_ApprovingUser = 108,
        CustomerMaintenance_DatabaseMaintenance = 109,
        CustomerMaintenance_LocationSales = 110,
        CustomerMaintenance_MenuLocking = 111,
        CustomerMaintenance_CrossMenuPublish = 112,
        CustomerMaintenance_PartialPublish = 113,

        InventoryManagement_Access = 200,
        InventoryManagement_InventoryClass = 201,
        InventoryManagement_InventoryResetException = 203,

        LaborManagement_EmployeeMaintenance = 301,
        LaborManagement_SecurityRolesandCapabilities = 302,
        LaborManagement_Positions = 303,
        LaborManagement_Scheduling = 304,
        LaborManagement_TimeEntry = 305,
        LaborManagement_OvertimeRules = 306,

        PurchaseOrderManagement_Access = 400,
        PurchaseOrderManagement_Email = 401,

        Mobile_Access = 500, //general iNEXTEP access

        MenuManagement_Access = 600,
        MenuManagement_PriceManagement = 601,
        MenuManagement_CorporateItems = 602,
        MenuManagement_ItemPOSIds = 603,
        MenuManagement_AdvancedPublishing = 604,
        MenuManagement_DeleteAllMenuItems = 605,
        MenuManagement_SaveAllMenus = 606,
        MenuManagement_PriceManagement_ChangePrice = 607,
        MenuManagement_ImportItems = 608,
        MenuManagement_PriveLevelMaintenance = 609,
        MenuManagement_EditItems = 610,
        MenuManagement_EnableDisableItems = 611,
        MenuManagement_EditMenuButtons = 612,
        MenuManagement_EditPrice = 613,
        MenuManagement_AdvancedUXPreviewer = 615,
        MenuManagement_ComboManagement = 616,
        MenuManagement_RevertAllCorporateOverrides = 617,
        MenuManagement_ClearPublishLocks = 618,
        MenuManagement_ImportChangePOSID = 619,
        MenuManagement_ItemDescriptions = 620,
        MenuManagement_AllowCorpPriceToOverrideLocalPrice = 621,
        MenuManagement_ThirdPartyMenuSync = 623,

        Reporting_Access = 700,
        Reporting_ExportPdf = 701,
        Reporting_ExportExcel = 702,
        Reporting_ExportWord = 703,

        Dashboard_Access = 800,
        Dashboard_LicenseKeyReset = 801,
        Dashboard_SecondaryTM = 802,
        Dashboard_InstallerPermissions = 803,
        Dashboard_Universal = 850,

        VendorManagement_Access = 900,
        SystemManagement_Access = 1000,
        SysMgt_Management_Access = 1001,
        SysMgt_ShowSavePayment_Access = 1005,
        TrainingMaterials_Access = 1100,
        Supplies_Access = 1200,
        CustomerManagement_Access = 1300,
        OrderManagement_Access = 1400,
        VoidOrder_Access=1401,

        LocationMaintenance_Access = 1500,
        LocationMaintenance_DrawerManagement_Access = 1501,
        Previews_Access = 1600,
        Diagnostics_Access = 1700,
        MediaManagement_Access = 1800,

        Promotions_Access = 1900,
        Promotions_Promotions = 1901,
        Promotions_Discounts = 1902,
        Promotions_AdvancedPublish = 1903,

        Resources_Access = 2000,

        Accounts_Access = 2100,
        Accounts_CustomerProfileLinking = 2101,
        Accounts_Import = 2102,
        Accounts_AccountTypeMaintenance = 2103,
        Accounts_ChargeableAccountMaintenance = 2104,
        Accounts_ChargeableAccountIncliningBalanceCredit = 2105,
        Accounts_ChargeableAccountDecliningBalanceAdjust = 2105,
        Accounts_ChargeableAccountTransfer = 2106,
        Accounts_ChargeableAccountRewardPointAdjust = 2107,
        Accounts_ChargeableAccountRewardPointReset = 2108,
        Accounts_RewardsRegistrationMaintenance = 2109,
        Accounts_ViewVouchers = 2110,
        Accounts_VoucherEmailSettings = 2111,

        MySystem_Access = 2200,
        MySystem_CustomerNotifications = 2201,
        MySystem_RevenueCenterPrivacyPolicy = 2202,
        MySystem_CompanyPrivacyPolicy = 2203,
        MySystem_ExternalIds = 2204,
        MySystem_PrintJobs = 2205,
        MySystem_OmsOrderRouting = 2206,
        MySystem_OsmOrderRouting = 2207,
        MySystem_PosButtonLayout = 2208,
        MySystem_SystemTextEditor = 2209,
        MySystem_TenderEditor = 2210,
        MySystem_OrderTypeEditor = 2211,
        MySystem_Tenders = 2212,

        WhitelistManagement_Access = 2300,

        Universal_Dashboard_Access = 2400,

        Software_Updates_Access = 2500,
        Software_Updates_Release_Management = 2501,

        MobileApp_AppView = 3001,
        MobileApp_AppEdit = 3002,
        MobileApp_AppAdd = 3003,
        MobileApp_ThemeAdd = 3004,
        MobileApp_ThemeEdit = 3005,
        MobileApp_RevenueCenterAdd = 3006,
        MobileApp_RevenueCenterEdit = 3007,

        MyLogBook_Access = 9002,
        LicenseKeyMaintenance = 9000,
        LicenseKeyCreation = 9001
    }


    public enum PermissionRights
    {
        None = -1,
        Full = 0,
        ReadOnly = 1
    }

    public enum AuthenticationType
    {
        Forms = 0,  //authenticate against the mynextep.net db
        Radius = 1, //authenticate against a radius server
        ActiveDirectory = 2, //authenticate against a domain controller
        FormsPlusDuo = 3,
        ActiveDirectoryAndOkta = 4,
        FormsAndOkta = 5
    }

    public enum PasswordStrength
    {
        Blank = 0,
        VeryWeak = 1,
        Weak = 2,
        Medium = 3,
        Strong = 4,
        VeryStrong = 5
    }

    public enum RewardsSettingType
    {
        PointsEarned = 1,
        PointsMultiplier = 2,
        CashOffers = 3,
        SpecificPoints = 4,
        MultiItemPurchase = 5,
        ItemOffers = 6,
        PointsByItemAccrual = 7,
        PointsByItemRedemption = 8
    }
    public enum RewardsLocationType
    {
        All = 1,
        Includes = 2,
        Excludes = 3
    }
    public enum MfaRequestType
    {
        Login = 1,
        ResetPassword = 2,
        ChangePassword = 3,
        NewDeviceLogin = 4
    }
}
