namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public enum GuestAccountLocalActivityType
    {
        /// <summary>
        /// used when paying off (adding funds) to an inclining balance type of chargeable account
        /// </summary>
        AccountCreated = 0,
        AccountLocked = 1,
        AccountArchived = 2,
        AccountActivated = 3,
        IncliningBalance_Payoff = 4,
        IncliningBalance_PartialPayoff = 5,

        OrderCharge = 6,

        DecliningBalance_Reset = 7, //manual reset of declining balance
        DecliningBalance_Reload = 8, //reload to increase the declining balance (reload from nextep mobile or POS)
        DecliningBalance_Refund = 9,
        DecliningBalance_ReloadFail = 17,

        AccountImport = 10,

        Rewards_OfferRedeemed = 11, //a redemption (tendering on an order) of a rewards offer... does affect inclining/declining balances
        Rewards_Accrual = 12, //tracks when account of usagetype 3 (rewards only) is used on an order. accrual only

        AccountTransfered = 13,
        RewardsActivated = 14,
        RewardsPointAdjustment = 15,
        RewardsPointReset = 16, // manual reset of rewards point balance
        RewardsSignUpBonus = 32, //Signup Bonus

        RewardsResendRegistration = 18, // rewards activation SMS was resent

        AccountDeactivated = 19,
        AccountAssigned = 20,
        AccountFundsTransferredCredit = 21,
        AccountFundsTransferredDebit = 22,

        AutoFundingEnabled = 30,
        AutoFundingDisabled = 31,
        AccountObfuscated = 33,

        DecliningBalance_AutoReload = 34,

        VoucherAdded = 35,
        VoucherDeactivated = 36,

        OptIn = 37,
        OptOut = 38
    }
}
